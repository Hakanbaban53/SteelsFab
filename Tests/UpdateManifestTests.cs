using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using SteelsCAM.Data;
using Xunit;

namespace SteelsCAM.Tests
{
    public sealed class UpdateManifestTests
    {
        private static string FixturePath(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, "Fixtures", "Updates", name);
        }

        private static string FixturePublicKey => File.ReadAllText(FixturePath("public.pem"));

        [Fact]
        public void ProductionUpdatePublicKeyIsAValidRsaKey()
        {
            using RSA rsa = RSA.Create();
            rsa.ImportFromPem(UpdateCatalog.EmbeddedPublicKey);
            Assert.True(rsa.KeySize >= 2048);
        }

        [Fact]
        public void SignedCatalogSelectsAndVerifiesTheDesktopPayload()
        {
            byte[] catalogBytes = File.ReadAllBytes(FixturePath("updater.json"));
            byte[] payload = File.ReadAllBytes(FixturePath("fixture.deb"));
            UpdateCatalog catalog = UpdateCatalog.Parse(catalogBytes, FixturePublicKey);

            UpdateArtifact artifact = Assert.IsType<UpdateArtifact>(catalog.Find("linux-x64"));
            Assert.Equal("9.9.9", catalog.Version);
            Assert.Equal("fixture.deb", artifact.Asset);
            catalog.VerifyPayload(artifact, payload);
        }

        [Fact]
        public void TamperedPayloadIsRejected()
        {
            UpdateCatalog catalog = UpdateCatalog.Parse(File.ReadAllBytes(FixturePath("updater.json")), FixturePublicKey);
            UpdateArtifact artifact = Assert.IsType<UpdateArtifact>(catalog.Find("linux-x64"));
            byte[] payload = File.ReadAllBytes(FixturePath("fixture.deb"));
            payload[0] ^= 1;

            _ = Assert.ThrowsAny<CryptographicException>(() => catalog.VerifyPayload(artifact, payload));
        }

        [Fact]
        public void CatalogDoesNotOfferPortableOrUnsupportedAndroidTargets()
        {
            UpdateCatalog catalog = UpdateCatalog.Parse(File.ReadAllBytes(FixturePath("updater.json")), FixturePublicKey);

            Assert.Null(catalog.Find("portable-linux-x64"));
            Assert.Null(catalog.Find("android-arm64"));
            Assert.Null(catalog.Find("android-armv7"));
            Assert.Null(catalog.Find("android-x64"));
            Assert.Equal(new[] { "linux-x64" }, catalog.Artifacts.Keys.ToArray());
        }

        [Fact]
        public async Task UpdateClientChecksGitHubCatalogAndDownloadsVerifiedAsset()
        {
            byte[] catalog = File.ReadAllBytes(FixturePath("updater.json"));
            byte[] payload = File.ReadAllBytes(FixturePath("fixture.deb"));
            using HttpClient http = new(new FixtureHandler(catalog, payload));
            UpdateClient client = new(new Uri("https://github.example/owner/repository"), http,
                FixturePublicKey);

            UpdateClient.AvailableUpdate update = await client.CheckAsync("1.0.0", "linux-x64", TestContext.Current.CancellationToken);
            Assert.NotNull(update);
            Assert.Equal("9.9.9", update.Version);
            string directory = Directory.CreateTempSubdirectory("steelscam-update-").FullName;
            try
            {
                string path = await client.DownloadAsync(update, directory, TestContext.Current.CancellationToken);
                Assert.Equal(payload, File.ReadAllBytes(path));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void UpdateClientAllowsOnlyLoopbackHttpForManualServerEndpoints()
        {
            using HttpClient http = new(new FixtureHandler([], []));
            UpdateClient client = new(new Uri("https://github.example/owner/repository"), http,
                FixturePublicKey, new Uri("http://127.0.0.1:8765/repos/test/steelscam/releases"));
            Assert.Equal("http://127.0.0.1:8765/repos/test/steelscam/releases", client.ReleasesUri.ToString());
            _ = Assert.Throws<ArgumentException>(() => new UpdateClient(new Uri("https://github.example/owner/repository"), http,
                FixturePublicKey, new Uri("http://updates.example/releases")));
        }

        [Fact]
        public void UpdateInstallerCreatesNativeInstallerCommands()
        {
            string directory = Directory.CreateTempSubdirectory("steelscam-installer-").FullName;
            try
            {
                string deb = Path.Combine(directory, "update.deb");
                File.WriteAllBytes(deb, [1]);
                ProcessStartInfo startInfo = UpdateInstaller.CreateStartInfo(deb, "linux-x64");
                Assert.Equal("pkexec", startInfo.FileName);
                Assert.Equal(new[] { "dpkg", "--install", deb }, startInfo.ArgumentList);
                _ = Assert.Throws<ArgumentException>(() => UpdateInstaller.CreateStartInfo(deb, "android-arm64"));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void UpdateInstallerCreatesRpmPacmanAndMsiCommands()
        {
            string directory = Directory.CreateTempSubdirectory("steelscam-installer-").FullName;
            try
            {
                string rpm = Path.Combine(directory, "update.rpm");
                File.WriteAllBytes(rpm, [1]);
                ProcessStartInfo rpmInfo = UpdateInstaller.CreateStartInfo(rpm, "linux-x64-rpm");
                Assert.Equal(new[] { "rpm", "-U", "--oldpackage", rpm }, rpmInfo.ArgumentList);

                string pacman = Path.Combine(directory, "update.pkg.tar.zst");
                File.WriteAllBytes(pacman, [1]);
                ProcessStartInfo pacmanInfo = UpdateInstaller.CreateStartInfo(pacman, "linux-arm64-pacman");
                Assert.Equal(new[] { "pacman", "-U", "--noconfirm", pacman }, pacmanInfo.ArgumentList);

                string msi = Path.Combine(directory, "update.msi");
                File.WriteAllBytes(msi, [1]);
                ProcessStartInfo msiInfo = UpdateInstaller.CreateStartInfo(msi, "windows-x64-msi");
                Assert.Equal("msiexec", msiInfo.FileName);
                Assert.Equal(new[] { "/i", msi, "/qn", "/norestart" }, msiInfo.ArgumentList);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        private sealed class FixtureHandler(byte[] catalog, byte[] payload) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                string body;
                string contentType = "application/json";
                if (request.RequestUri.AbsolutePath.EndsWith("/releases", StringComparison.Ordinal))
                {
                    body = /*lang=json,strict*/ "[{\"tag_name\":\"v9.9.9\",\"draft\":false,\"prerelease\":false,\"html_url\":\"https://github.example/release\",\"assets\":[{\"name\":\"updater.json\",\"browser_download_url\":\"https://github.example/updater.json\"},{\"name\":\"fixture.deb\",\"browser_download_url\":\"https://github.example/fixture.deb\"}]}]";
                }
                else if (request.RequestUri.AbsolutePath.EndsWith("updater.json", StringComparison.Ordinal))
                {
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(catalog) });
                }
                else
                {
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(payload) });
                }
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(body, System.Text.Encoding.UTF8, contentType)
                });
            }
        }
    }
}
