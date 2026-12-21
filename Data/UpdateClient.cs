using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace SteelsCAM.Data
{
    /// <summary>Reads the signed GitHub release catalog and downloads a verified package.</summary>
    public sealed class UpdateClient
    {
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
                this.httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("SteelsCAM", ProductIdentity.Version));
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

        /// <summary>Gets the release target for the current platform, if supported.</summary>
        public static string GetCurrentTarget()
        {
            string? overrideTarget = Environment.GetEnvironmentVariable("STEELSCAM_UPDATE_TARGET");
            if (!string.IsNullOrWhiteSpace(overrideTarget))
            {
                return overrideTarget;
            }

            Architecture machine = RuntimeInformation.OSArchitecture;
            string? architecture = machine == Architecture.Arm64 ? "arm64" : machine == Architecture.X64 ? "x64" : null;
            return architecture is null
                ? string.Empty
                : OperatingSystem.IsWindows()
                ? $"windows-{architecture}"
                : OperatingSystem.IsLinux() ? $"linux-{architecture}-deb" : OperatingSystem.IsMacOS() ? $"macos-{architecture}" : string.Empty;
        }

        /// <summary>Creates a client from the product repository and optional configured endpoint.</summary>
        public static UpdateClient CreateDefault(HttpClient? httpClient = null)
        {
            Uri repository = ProductIdentity.RepositoryUri ?? throw new InvalidDataException("The product update repository is invalid.");
            string? endpoint = Environment.GetEnvironmentVariable("STEELSCAM_UPDATE_API_URL");
            _ = Uri.TryCreate(endpoint, UriKind.Absolute, out Uri? releases);
            return new UpdateClient(repository, httpClient, releasesUri: releases);
        }

        /// <summary>Finds a newer release with a verified manifest for the specified target.</summary>
        public async Task<AvailableUpdate?> CheckAsync(string currentVersion, string target, CancellationToken cancellationToken = default)
        {
            return await CheckAsync(currentVersion, target, includePrerelease: false, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>Finds a newer release with a verified manifest for the specified target.</summary>
        public async Task<AvailableUpdate?> CheckAsync(
            string currentVersion,
            string target,
            bool includePrerelease,
            CancellationToken cancellationToken = default)
        {
            SemanticVersion current = SemanticVersion.Parse(currentVersion);
            using Stream stream = await httpClient.GetStreamAsync(ReleasesUri, cancellationToken).ConfigureAwait(false);
            List<ReleaseDocument> releases = await JsonSerializer.DeserializeAsync<List<ReleaseDocument>>(stream, cancellationToken: cancellationToken).ConfigureAwait(false)
                ?? [];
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

                byte[] catalogBytes = await httpClient.GetByteArrayAsync(catalogAsset.DownloadUrl, cancellationToken).ConfigureAwait(false);
                UpdateCatalog catalog;
                try
                {
                    catalog = UpdateCatalog.Parse(catalogBytes, publicKeyPem);
                }
                catch (Exception error) when (error is InvalidDataException or System.Security.Cryptography.CryptographicException or JsonException)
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

        /// <summary>Downloads and verifies the package before moving it to the requested directory.</summary>
        public async Task<string> DownloadAsync(AvailableUpdate update, string directory, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(update);

            byte[] bytes = await httpClient.GetByteArrayAsync(update.DownloadUri, cancellationToken).ConfigureAwait(false);
            update.Catalog.VerifyPayload(update.Artifact, bytes);
            _ = Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, update.Artifact.Asset);
            string temporary = path + ".download";
            await File.WriteAllBytesAsync(temporary, bytes, cancellationToken).ConfigureAwait(false);
            File.Move(temporary, path, overwrite: true);
            return path;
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
                    : Prerelease.Length != 0 && other.Prerelease.Length == 0 ? -1 : string.CompareOrdinal(Prerelease, other.Prerelease);
            }
            public override string ToString()
            {
                return $"{Major}.{Minor}.{Patch}" + (Prerelease.Length == 0 ? string.Empty : $"-{Prerelease}");
            }
        }
    }
    /// <summary>Identifies an available release and its verified downloadable artifact.</summary>
    /// <param name="Version">The release version.</param>
    /// <param name="ReleaseUri">The web page for the release, when provided.</param>
    /// <param name="DownloadUri">The package download URI.</param>
    /// <param name="Artifact">The package details from the signed manifest.</param>
    /// <param name="Catalog">The verified release catalog.</param>
    public sealed record AvailableUpdate(string Version, Uri? ReleaseUri, Uri DownloadUri, UpdateArtifact Artifact, UpdateCatalog Catalog);
}
