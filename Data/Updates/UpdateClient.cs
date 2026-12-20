using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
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

        public UpdateClient(Uri repositoryUri, HttpClient httpClient = null, string publicKeyPem = null, Uri releasesUri = null)
        {
            if (repositoryUri is null || repositoryUri.Scheme != Uri.UriSchemeHttps)
            {
                throw new ArgumentException("The update repository must use HTTPS.", nameof(repositoryUri));
            }

            string[] segments = repositoryUri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length < 2)
            {
                throw new ArgumentException("The update repository must contain an owner and repository name.", nameof(repositoryUri));
            }

            this.httpClient = httpClient ?? new HttpClient();
            if (!this.httpClient.DefaultRequestHeaders.UserAgent.Any())
            {
                this.httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("SteelsCAM", ProductIdentity.Version));
            }

            ReleasesUri = releasesUri ?? new Uri($"https://api.github.com/repos/{segments[0]}/{segments[1]}/releases?per_page=30");
            if (ReleasesUri.Scheme != Uri.UriSchemeHttps
                && !(ReleasesUri.Scheme == Uri.UriSchemeHttp && ReleasesUri.IsLoopback))
            {
                throw new ArgumentException("The update release endpoint must use HTTPS, except for localhost test endpoints.", nameof(releasesUri));
            }

            this.publicKeyPem = publicKeyPem ?? UpdateCatalog.EmbeddedPublicKey;
        }

        public Uri ReleasesUri { get; }

        public static string GetCurrentTarget()
        {
            string overrideTarget = Environment.GetEnvironmentVariable("STEELSCAM_UPDATE_TARGET");
            if (!string.IsNullOrWhiteSpace(overrideTarget))
            {
                return overrideTarget;
            }

            string architecture = System.Runtime.InteropServices.RuntimeInformation.OSArchitecture switch
            {
                System.Runtime.InteropServices.Architecture.Arm64 => "arm64",
                System.Runtime.InteropServices.Architecture.X86 => throw new NotImplementedException(),
                System.Runtime.InteropServices.Architecture.X64 => throw new NotImplementedException(),
                System.Runtime.InteropServices.Architecture.Arm => throw new NotImplementedException(),
                System.Runtime.InteropServices.Architecture.Wasm => throw new NotImplementedException(),
                System.Runtime.InteropServices.Architecture.S390x => throw new NotImplementedException(),
                System.Runtime.InteropServices.Architecture.LoongArch64 => throw new NotImplementedException(),
                System.Runtime.InteropServices.Architecture.Armv6 => throw new NotImplementedException(),
                System.Runtime.InteropServices.Architecture.Ppc64le => throw new NotImplementedException(),
                System.Runtime.InteropServices.Architecture.RiscV64 => throw new NotImplementedException(),
                _ => "x64"
            };
            if (OperatingSystem.IsWindows())
            {
                return $"windows-{architecture}";
            }

            if (OperatingSystem.IsLinux())
            {
                return $"linux-{architecture}-deb";
            }

            return OperatingSystem.IsMacOS() ? $"macos-{architecture}" : string.Empty;
        }

        public static UpdateClient CreateDefault(HttpClient httpClient = null)
        {
            if (!Uri.TryCreate(ProductIdentity.RepositoryUrl, UriKind.Absolute, out Uri repository))
            {
                throw new InvalidDataException("The product update repository is invalid.");
            }

            string endpoint = Environment.GetEnvironmentVariable("STEELSCAM_UPDATE_API_URL");
            Uri releases = Uri.TryCreate(endpoint, UriKind.Absolute, out Uri configured) ? configured : null;
            return new UpdateClient(repository, httpClient, releasesUri: releases);
        }

        public async Task<AvailableUpdate> CheckAsync(string currentVersion, string target, CancellationToken cancellationToken = default)
        {
            return await CheckAsync(currentVersion, target, includePrerelease: false, cancellationToken).ConfigureAwait(false);
        }

        public async Task<AvailableUpdate> CheckAsync(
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
                ReleaseAssetDocument catalogAsset = item.Assets?.FirstOrDefault(asset => asset.Name == "updater.json");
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

                UpdateArtifact artifact = catalog.Find(target);
                if (artifact is null)
                {
                    continue;
                }

                ReleaseAssetDocument packageAsset = item.Assets?.FirstOrDefault(asset => asset.Name == artifact.Asset);
                if (packageAsset?.DownloadUrl is null)
                {
                    continue;
                }

                return new AvailableUpdate(version, item.HtmlUrl ?? string.Empty, packageAsset.DownloadUrl, artifact, catalog);
            }
            return null;
        }

        public async Task<string> DownloadAsync(AvailableUpdate update, string directory, CancellationToken cancellationToken = default)
        {
            if (update is null)
            {
                throw new ArgumentNullException(nameof(update));
            }

            byte[] bytes = await httpClient.GetByteArrayAsync(update.DownloadUri, cancellationToken).ConfigureAwait(false);
            update.Catalog.VerifyPayload(update.Artifact, bytes);
            _ = Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, update.Artifact.Asset);
            string temporary = path + ".download";
            await File.WriteAllBytesAsync(temporary, bytes, cancellationToken).ConfigureAwait(false);
            File.Move(temporary, path, overwrite: true);
            return path;
        }

        public sealed record AvailableUpdate(string Version, string ReleaseUrl, Uri DownloadUri, UpdateArtifact Artifact, UpdateCatalog Catalog);

        private sealed class ReleaseDocument
        {
            [JsonPropertyName("tag_name")] public string TagName { get; set; }
            [JsonPropertyName("draft")] public bool Draft { get; set; }
            [JsonPropertyName("prerelease")] public bool Prerelease { get; set; }
            [JsonPropertyName("html_url")] public string HtmlUrl { get; set; }
            [JsonPropertyName("assets")] public List<ReleaseAssetDocument> Assets { get; set; }
        }

        private sealed class ReleaseAssetDocument
        {
            [JsonPropertyName("name")] public string Name { get; set; }
            [JsonPropertyName("browser_download_url")] public Uri DownloadUrl { get; set; }
        }

        private readonly record struct SemanticVersion(int Major, int Minor, int Patch, string Prerelease) : IComparable<SemanticVersion>
        {
            public static SemanticVersion Parse(string value)
            {
                return TryParse(value, out SemanticVersion version)
                ? version
                : throw new FormatException($"Invalid version '{value}'.");
            }

            public static bool TryParse(string value, out SemanticVersion version)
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
                if (result != 0)
                {
                    return result;
                }

                if (Prerelease.Length == 0 && other.Prerelease.Length != 0)
                {
                    return 1;
                }

                return Prerelease.Length != 0 && other.Prerelease.Length == 0 ? -1 : string.CompareOrdinal(Prerelease, other.Prerelease);
            }
            public override string ToString()
            {
                return $"{Major}.{Minor}.{Patch}" + (Prerelease.Length == 0 ? string.Empty : $"-{Prerelease}");
            }
        }
    }
}
