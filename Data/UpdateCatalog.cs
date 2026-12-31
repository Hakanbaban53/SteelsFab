using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace SteelsFab.Data
{
    /// <summary>Signed release metadata produced by the desktop release workflow.</summary>
    public sealed partial class UpdateCatalog
    {
        private readonly Dictionary<string, UpdateArtifact> artifacts;
        private readonly string publicKeyPem;

        private UpdateCatalog(string version, Dictionary<string, UpdateArtifact> artifacts, string publicKeyPem)
        {
            Version = version;
            this.artifacts = artifacts;
            this.publicKeyPem = publicKeyPem;
        }

        /// <summary>Gets the release version covered by the signed catalog.</summary>
        public string Version { get; }

        /// <summary>Gets the artifacts indexed by release target.</summary>
        public IReadOnlyDictionary<string, UpdateArtifact> Artifacts => artifacts;

        /// <summary>Reads the release verification key embedded at build time.</summary>
        public static string ReadEmbeddedPublicKey()
        {
            Assembly assembly = typeof(UpdateCatalog).Assembly;
            using Stream stream = assembly.GetManifestResourceStream("SteelsFab.Data.Updates.updater.pub")
                ?? throw new InvalidDataException("The update public key is missing.");
            using StreamReader reader = new(stream);
            return reader.ReadToEnd();
        }

        /// <summary>Reads and verifies the catalog and each signed update manifest.</summary>
        public static UpdateCatalog Parse(ReadOnlySpan<byte> bytes, string publicKeyPem)
        {
            CatalogDocument catalog = JsonSerializer.Deserialize(bytes, UpdateCatalogJsonContext.Default.CatalogDocument)
                ?? throw new InvalidDataException("The update catalog is empty.");
            if (catalog.SchemaVersion != 1 || string.IsNullOrWhiteSpace(catalog.Version)
                || catalog.Entries is null)
            {
                throw new InvalidDataException("The update catalog schema is invalid.");
            }

            Dictionary<string, UpdateArtifact> artifacts = new(StringComparer.Ordinal);
            foreach ((string target, SignedEntry entry) in catalog.Entries)
            {
                // A package kind added after this version was built must not stop its updates.
                if (!IsTarget(target))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(entry.Manifest) || string.IsNullOrWhiteSpace(entry.Signature))
                {
                    throw new InvalidDataException("The update catalog entry is unsigned.");
                }

                byte[] manifestBytes = DecodeBase64(entry.Manifest);
                VerifySignature(SHA256.HashData(manifestBytes), entry.Signature, publicKeyPem);
                ManifestDocument manifest = JsonSerializer.Deserialize(manifestBytes, UpdateCatalogJsonContext.Default.ManifestDocument)
                    ?? throw new InvalidDataException("The update manifest is empty.");
                ValidateManifest(catalog.Version, target, manifest);
                artifacts.Add(target, new UpdateArtifact(
                    manifest.Version,
                    manifest.Product,
                    manifest.Target,
                    manifest.Asset,
                    manifest.Size,
                    manifest.Sha256,
                    manifest.Signature));
            }
            return new UpdateCatalog(catalog.Version, artifacts, publicKeyPem);
        }

        /// <summary>Finds the artifact for a release target, when present.</summary>
        public UpdateArtifact? Find(string target)
        {
            return artifacts.GetValueOrDefault(target);
        }

        /// <summary>Verifies a downloaded package file against its authenticated manifest.</summary>
        public async Task VerifyPackageAsync(UpdateArtifact artifact, string path, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(artifact);

            using FileStream package = File.OpenRead(path);
            byte[] hash = await SHA256.HashDataAsync(package, cancellationToken).ConfigureAwait(false);
            if ((ulong)package.Length != artifact.Size
                || !string.Equals(Convert.ToHexString(hash), artifact.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                throw new CryptographicException("The update payload checksum does not match.");
            }

            VerifySignature(hash, artifact.Signature, publicKeyPem);
        }

        private static void ValidateManifest(string version, string target, ManifestDocument manifest)
        {
            if (manifest.SchemaVersion != 1 || manifest.Version != version || manifest.Product != "SteelsFab"
                || manifest.Target != target || string.IsNullOrWhiteSpace(manifest.Asset)
                || manifest.Size <= 0 || !IsSha256(manifest.Sha256) || string.IsNullOrWhiteSpace(manifest.Signature)
                || manifest.SignatureAlgorithm != "rsa-sha256" || manifest.Asset.Any(char.IsControl)
                || manifest.Asset.Contains('/', StringComparison.Ordinal) || manifest.Asset.Contains('\\', StringComparison.Ordinal) || manifest.Asset is "." or ".."
                || !IsAssetForTarget(manifest.Target, manifest.Asset))
            {
                throw new InvalidDataException("The update manifest identity is invalid.");
            }
        }

        private static bool IsTarget(string target)
        {
            return target is
            "windows-x64" or "windows-arm64" or "windows-x64-msi" or "windows-arm64-msi"
            or "linux-x64" or "linux-arm64" or "linux-x64-deb" or "linux-arm64-deb"
            or "linux-x64-rpm" or "linux-arm64-rpm" or "linux-x64-pacman" or "linux-arm64-pacman"
            or "macos-x64" or "macos-arm64"
            or "android-arm64";
        }

        private static bool IsAssetForTarget(string target, string asset)
        {
            return target switch
            {
                "windows-x64" or "windows-arm64" => asset.EndsWith(".exe", StringComparison.OrdinalIgnoreCase),
                "windows-x64-msi" or "windows-arm64-msi" => asset.EndsWith(".msi", StringComparison.OrdinalIgnoreCase),
                "linux-x64" or "linux-arm64" or "linux-x64-deb" or "linux-arm64-deb"
                    => asset.EndsWith(".deb", StringComparison.OrdinalIgnoreCase),
                "linux-x64-rpm" or "linux-arm64-rpm" => asset.EndsWith(".rpm", StringComparison.OrdinalIgnoreCase),
                "linux-x64-pacman" or "linux-arm64-pacman" => asset.EndsWith(".pkg.tar.zst", StringComparison.OrdinalIgnoreCase),
                "macos-x64" or "macos-arm64" => asset.EndsWith(".pkg", StringComparison.OrdinalIgnoreCase),
                "android-arm64" => asset.EndsWith(".apk", StringComparison.OrdinalIgnoreCase),
                _ => false
            };
        }

        private static bool IsSha256(string value)
        {
            return value.Length == 64 && value.All(Uri.IsHexDigit);
        }

        private static byte[] DecodeBase64(string value)
        {
            try
            {
                return Convert.FromBase64String(value);
            }
            catch (FormatException error)
            {
                throw new InvalidDataException("The update signature encoding is invalid.", error);
            }
        }

        private static void VerifySignature(byte[] sha256, string signature, string publicKeyPem)
        {
            using RSA rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem);
            if (!rsa.VerifyHash(sha256, DecodeBase64(signature), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
            {
                throw new CryptographicException("The update signature is invalid.");
            }
        }

        private sealed class CatalogDocument
        {
            [JsonPropertyName("schemaVersion")] public int SchemaVersion { get; set; }
            [JsonPropertyName("version")] public string Version { get; set; } = string.Empty;
            [JsonPropertyName("entries")] public Dictionary<string, SignedEntry>? Entries { get; set; }
        }

        private sealed class SignedEntry
        {
            [JsonPropertyName("manifest")] public string Manifest { get; set; } = string.Empty;
            [JsonPropertyName("signature")] public string Signature { get; set; } = string.Empty;
        }

        private sealed class ManifestDocument
        {
            [JsonPropertyName("schemaVersion")] public int SchemaVersion { get; set; }
            [JsonPropertyName("version")] public string Version { get; set; } = string.Empty;
            [JsonPropertyName("product")] public string Product { get; set; } = string.Empty;
            [JsonPropertyName("target")] public string Target { get; set; } = string.Empty;
            [JsonPropertyName("asset")] public string Asset { get; set; } = string.Empty;
            [JsonPropertyName("size")] public ulong Size { get; set; }
            [JsonPropertyName("sha256")] public string Sha256 { get; set; } = string.Empty;
            [JsonPropertyName("signature")] public string Signature { get; set; } = string.Empty;
            [JsonPropertyName("signatureAlgorithm")] public string SignatureAlgorithm { get; set; } = string.Empty;
        }
        [JsonSerializable(typeof(CatalogDocument))]
        [JsonSerializable(typeof(ManifestDocument))]
        private sealed partial class UpdateCatalogJsonContext : JsonSerializerContext;

    }

    /// <summary>Identifies a package and the integrity information recorded in its signed manifest.</summary>
    public sealed record UpdateArtifact(
        string Version,
        string Product,
        string Target,
        string Asset,
        ulong Size,
        string Sha256,
        string Signature);
}
