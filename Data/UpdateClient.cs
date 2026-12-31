using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace SteelsFab.Data
{
    /// <summary>Reads the signed GitHub release catalog and downloads a verified package.</summary>
    public sealed partial class UpdateClient
    {
        private static readonly TimeSpan StallTimeout = TimeSpan.FromSeconds(60);
        private readonly HttpClient httpClient;
        private readonly string publicKeyPem;

        /// <summary>Creates a client for a release repository and optional request or verification dependencies.</summary>
        public UpdateClient(Uri repositoryUri, HttpClient? httpClient = null, string? publicKeyPem = null, Uri? releasesUri = null)
        {
            if (repositoryUri is null || !repositoryUri.IsAbsoluteUri || repositoryUri.Scheme != Uri.UriSchemeHttps)
            {
                throw new ArgumentException("The update repository must use HTTPS.", nameof(repositoryUri));
            }

            string[] segments = repositoryUri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length < 2)
            {
                throw new ArgumentException("The update repository must contain an owner and repository name.", nameof(repositoryUri));
            }

            this.httpClient = httpClient ?? new HttpClient();
            if (this.httpClient.DefaultRequestHeaders.UserAgent.Count == 0)
            {
                this.httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("SteelsFab", ProductIdentity.Version));
            }

            ReleasesUri = releasesUri ?? new Uri($"https://api.github.com/repos/{segments[0]}/{segments[1]}/releases?per_page=30");
            if (ReleasesUri.Scheme != Uri.UriSchemeHttps
                && !(ReleasesUri.Scheme == Uri.UriSchemeHttp && ReleasesUri.IsLoopback))
            {
                throw new ArgumentException("The update release endpoint must use HTTPS, except for localhost test endpoints.", nameof(releasesUri));
            }

            this.publicKeyPem = publicKeyPem ?? UpdateCatalog.ReadEmbeddedPublicKey();
        }

        /// <summary>Gets the release listing endpoint.</summary>
        public Uri ReleasesUri { get; }

        /// <summary>Creates a client from the product repository and optional configured endpoint.</summary>
        public static UpdateClient CreateDefault(HttpClient? httpClient = null)
        {
            Uri repository = ProductIdentity.RepositoryUri ?? throw new InvalidDataException("The product update repository is invalid.");
            string? endpoint = Environment.GetEnvironmentVariable("STEELSFAB_UPDATE_API_URL");
            _ = Uri.TryCreate(endpoint, UriKind.Absolute, out Uri? releases);
            return new UpdateClient(repository, httpClient, releasesUri: releases);
        }

        /// <summary>Finds a newer release with a verified manifest for the specified target.</summary>
        public async Task<AvailableUpdate?> CheckAsync(
            string currentVersion,
            string target,
            bool includePrerelease,
            CancellationToken cancellationToken = default)
        {
            SemanticVersion current = SemanticVersion.Parse(currentVersion);
            byte[] listing = await GetAsync(ReleasesUri, cancellationToken).ConfigureAwait(false);
            List<ReleaseDocument> releases = JsonSerializer.Deserialize(listing, UpdateClientJsonContext.Default.ListReleaseDocument) ?? [];
            foreach (ReleaseDocument release in releases
                .Where(item => !item.Draft && (includePrerelease || !item.Prerelease)
                    && SemanticVersion.TryParse(item.TagName?.TrimStart('v'), out SemanticVersion version)
                    && version.CompareTo(current) > 0)
                .OrderByDescending(item => SemanticVersion.Parse(item.TagName!.TrimStart('v'))))
            {
                ReleaseDocument item = release;
                string version = SemanticVersion.Parse(item.TagName!.TrimStart('v')).ToString();
                ReleaseAssetDocument? catalogAsset = item.Assets?.FirstOrDefault(asset => asset.Name == "updater.json");
                if (catalogAsset?.DownloadUrl is null)
                {
                    continue;
                }

                byte[] catalogBytes = await GetAsync(catalogAsset.DownloadUrl, cancellationToken).ConfigureAwait(false);
                UpdateCatalog catalog;
                try
                {
                    catalog = UpdateCatalog.Parse(catalogBytes, publicKeyPem);
                }
                catch (Exception error) when (error is InvalidDataException or CryptographicException or JsonException)
                {
                    continue;
                }
                if (catalog.Version != version)
                {
                    continue;
                }

                UpdateArtifact? artifact = catalog.Find(target);
                if (artifact is null)
                {
                    continue;
                }

                ReleaseAssetDocument? packageAsset = item.Assets?.FirstOrDefault(asset => asset.Name == artifact.Asset);
                if (packageAsset?.DownloadUrl is null)
                {
                    continue;
                }

                _ = Uri.TryCreate(item.HtmlUrl, UriKind.Absolute, out Uri? releaseUri);
                return new AvailableUpdate(version, releaseUri, packageAsset.DownloadUrl, artifact, catalog);
            }
            return null;
        }

        /// <summary>Downloads the package to the requested directory, or reuses the one that is already there, and verifies it.</summary>
        /// <param name="update">The update to download.</param>
        /// <param name="directory">The directory that holds only update packages. Packages of other versions are removed from it.</param>
        /// <param name="progress">Receives the number of bytes downloaded so far.</param>
        /// <param name="cancellationToken">Stops the download.</param>
        public async Task<string> DownloadAsync(AvailableUpdate update, string directory, IProgress<long>? progress = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(update);

            _ = Directory.CreateDirectory(directory);
            RemovePackages(directory, except: update.Artifact.Asset);
            if (await FindPackageAsync(update, directory, cancellationToken).ConfigureAwait(false) is { } downloaded)
            {
                return downloaded;
            }

            string path = Path.Combine(directory, update.Artifact.Asset);
            string temporary = path + ".download";
            try
            {
                await DownloadFileAsync(update, temporary, progress, cancellationToken).ConfigureAwait(false);
                await update.Catalog.VerifyPackageAsync(update.Artifact, temporary, cancellationToken).ConfigureAwait(false);
                File.Move(temporary, path, overwrite: true);
                return path;
            }
            finally
            {
                File.Delete(temporary);
            }
        }

        /// <summary>Finds the package of an update that was downloaded before, if it is still intact.</summary>
        public static async Task<string?> FindPackageAsync(AvailableUpdate update, string directory, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(update);

            string path = Path.Combine(directory, update.Artifact.Asset);
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                await update.Catalog.VerifyPackageAsync(update.Artifact, path, cancellationToken).ConfigureAwait(false);
                return path;
            }
            catch (CryptographicException)
            {
                return null;
            }
        }

        /// <summary>Removes downloaded packages that are no longer needed.</summary>
        public static void RemovePackages(string directory, string? except)
        {
            if (!Directory.Exists(directory))
            {
                return;
            }

            foreach (string file in Directory.EnumerateFiles(directory).Where(file => Path.GetFileName(file) != except))
            {
                try
                {
                    File.Delete(file);
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    // An installer may still be reading it; the next check tries again.
                    Trace.TraceWarning($"Unable to remove an old update: {error.Message}");
                }
            }
        }

        private async Task DownloadFileAsync(AvailableUpdate update, string path, IProgress<long>? progress, CancellationToken cancellationToken)
        {
            if (update.DownloadUri.Scheme != Uri.UriSchemeHttps && !update.DownloadUri.IsLoopback)
            {
                throw new InvalidDataException("The update package must be downloaded over HTTPS.");
            }

            // A slow connection may take as long as it needs, so only a stalled one is given up.
            using CancellationTokenSource stall = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            stall.CancelAfter(StallTimeout);
            try
            {
                using HttpResponseMessage response = await httpClient.GetAsync(update.DownloadUri, HttpCompletionOption.ResponseHeadersRead, stall.Token).ConfigureAwait(false);
                _ = response.EnsureSuccessStatusCode();
                using Stream source = await response.Content.ReadAsStreamAsync(stall.Token).ConfigureAwait(false);
                using FileStream destination = File.Create(path);
                byte[] buffer = new byte[128 * 1024];
                ulong total = 0;
                long reported = 0;
                int read;
                while ((read = await source.ReadAsync(buffer, stall.Token).ConfigureAwait(false)) > 0)
                {
                    stall.CancelAfter(StallTimeout);
                    total += (ulong)read;
                    if (total > update.Artifact.Size)
                    {
                        throw new InvalidDataException("The update package is larger than its manifest says.");
                    }

                    await destination.WriteAsync(buffer.AsMemory(0, read), stall.Token).ConfigureAwait(false);
                    if ((long)total - reported >= 256 * 1024 || total == update.Artifact.Size)
                    {
                        reported = (long)total;
                        progress?.Report(reported);
                    }
                }
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException("The update server stopped answering.");
            }
        }

        private async Task<byte[]> GetAsync(Uri uri, CancellationToken cancellationToken)
        {
            using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(StallTimeout);
            try
            {
                return await httpClient.GetByteArrayAsync(uri, timeout.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException("The update server did not answer.");
            }
        }

        private sealed class ReleaseDocument
        {
            [JsonPropertyName("tag_name")] public string? TagName { get; set; }
            [JsonPropertyName("draft")] public bool Draft { get; set; }
            [JsonPropertyName("prerelease")] public bool Prerelease { get; set; }
            [JsonPropertyName("html_url")] public string? HtmlUrl { get; set; }
            [JsonPropertyName("assets")] public List<ReleaseAssetDocument>? Assets { get; set; }
        }

        private sealed class ReleaseAssetDocument
        {
            [JsonPropertyName("name")] public string? Name { get; set; }
            [JsonPropertyName("browser_download_url")] public Uri? DownloadUrl { get; set; }
        }

        private readonly record struct SemanticVersion(int Major, int Minor, int Patch, string Prerelease) : IComparable<SemanticVersion>
        {
            public static SemanticVersion Parse(string value)
            {
                return TryParse(value, out SemanticVersion version)
                ? version
                : throw new FormatException($"Invalid version '{value}'.");
            }

            public static bool TryParse(string? value, out SemanticVersion version)
            {
                version = default;
                if (string.IsNullOrWhiteSpace(value))
                {
                    return false;
                }

                string[] parts = value.Split('-', 2);
                string[] numbers = parts[0].Split('.');
                if (numbers.Length != 3 || !int.TryParse(numbers[0], NumberStyles.None, CultureInfo.InvariantCulture, out int major)
                    || !int.TryParse(numbers[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minor)
                    || !int.TryParse(numbers[2], NumberStyles.None, CultureInfo.InvariantCulture, out int patch))
                {
                    return false;
                }

                version = new SemanticVersion(major, minor, patch, parts.Length == 2 ? parts[1] : string.Empty);
                return true;
            }
            public int CompareTo(SemanticVersion other)
            {
                int result = Major.CompareTo(other.Major);
                if (result != 0)
                {
                    return result;
                }

                result = Minor.CompareTo(other.Minor);
                if (result != 0)
                {
                    return result;
                }

                result = Patch.CompareTo(other.Patch);
                return result != 0
                    ? result
                    : Prerelease.Length == 0 && other.Prerelease.Length != 0
                    ? 1
                    : Prerelease.Length != 0 && other.Prerelease.Length == 0 ? -1 : ComparePrerelease(Prerelease, other.Prerelease);
            }

            // Numbers are compared as numbers, so beta.10 comes after beta.2.
            private static int ComparePrerelease(string left, string right)
            {
                string[] leftParts = left.Split('.');
                string[] rightParts = right.Split('.');
                for (int i = 0; i < Math.Min(leftParts.Length, rightParts.Length); i++)
                {
                    bool leftIsNumber = int.TryParse(leftParts[i], NumberStyles.None, CultureInfo.InvariantCulture, out int leftNumber);
                    bool rightIsNumber = int.TryParse(rightParts[i], NumberStyles.None, CultureInfo.InvariantCulture, out int rightNumber);
                    int result = leftIsNumber && rightIsNumber ? leftNumber.CompareTo(rightNumber)
                        : leftIsNumber != rightIsNumber ? (leftIsNumber ? -1 : 1)
                        : string.CompareOrdinal(leftParts[i], rightParts[i]);
                    if (result != 0)
                    {
                        return result;
                    }
                }

                return leftParts.Length.CompareTo(rightParts.Length);
            }

            public override string ToString()
            {
                return $"{Major}.{Minor}.{Patch}" + (Prerelease.Length == 0 ? string.Empty : $"-{Prerelease}");
            }
        }
        [JsonSerializable(typeof(List<ReleaseDocument>))]
        private sealed partial class UpdateClientJsonContext : JsonSerializerContext;

    }
    /// <summary>Identifies an available release and its verified downloadable artifact.</summary>
    /// <param name="Version">The release version.</param>
    /// <param name="ReleaseUri">The web page for the release, when provided.</param>
    /// <param name="DownloadUri">The package download URI.</param>
    /// <param name="Artifact">The package details from the signed manifest.</param>
    /// <param name="Catalog">The verified release catalog.</param>
    public sealed record AvailableUpdate(string Version, Uri? ReleaseUri, Uri DownloadUri, UpdateArtifact Artifact, UpdateCatalog Catalog);
}
