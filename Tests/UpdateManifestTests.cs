using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using SteelsFab.Data;
using Xunit;

namespace SteelsFab.Tests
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
            rsa.ImportFromPem(UpdateCatalog.ReadEmbeddedPublicKey());
            Assert.True(rsa.KeySize >= 2048);
        }

        [Fact]
        public async Task SignedCatalogSelectsAndVerifiesTheDesktopPayload()
        {
            byte[] catalogBytes = await File.ReadAllBytesAsync(FixturePath("updater.json"), TestContext.Current.CancellationToken).ConfigureAwait(true);
            UpdateCatalog catalog = UpdateCatalog.Parse(catalogBytes, FixturePublicKey);

            UpdateArtifact artifact = Assert.IsType<UpdateArtifact>(catalog.Find("linux-x64"));
            Assert.Equal("9.9.9", catalog.Version);
            Assert.Equal("fixture.deb", artifact.Asset);
            await catalog.VerifyPackageAsync(artifact, FixturePath("fixture.deb"), TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public void CatalogDoesNotOfferPortableOrUnsupportedAndroidTargets()
        {
            UpdateCatalog catalog = UpdateCatalog.Parse(File.ReadAllBytes(FixturePath("updater.json")), FixturePublicKey);

            Assert.Null(catalog.Find("portable-linux-x64"));
            Assert.Null(catalog.Find("android-arm64"));
            Assert.Null(catalog.Find("android-armv7"));
            Assert.Null(catalog.Find("android-x64"));
            Assert.Equal("linux-x64", Assert.Single(catalog.Artifacts.Keys));
        }

        [Fact]
        public async Task UpdateClientChecksGitHubCatalogAndDownloadsVerifiedAsset()
        {
            byte[] catalog = await File.ReadAllBytesAsync(FixturePath("updater.json"), TestContext.Current.CancellationToken).ConfigureAwait(true);
            byte[] payload = await File.ReadAllBytesAsync(FixturePath("fixture.deb"), TestContext.Current.CancellationToken).ConfigureAwait(true);
            using FixtureHandler handler = new(catalog, payload);
            using HttpClient http = new(handler, disposeHandler: false);
            UpdateClient client = new(new Uri("https://github.example/owner/repository"), http,
                FixturePublicKey);

            AvailableUpdate update = Assert.IsType<AvailableUpdate>(await client.CheckAsync("1.0.0", "linux-x64", includePrerelease: false, TestContext.Current.CancellationToken).ConfigureAwait(true));
            Assert.Equal("9.9.9", update.Version);
            string directory = Directory.CreateTempSubdirectory("steelsfab-update-").FullName;
            try
            {
                string path = await client.DownloadAsync(update, directory, cancellationToken: TestContext.Current.CancellationToken).ConfigureAwait(true);
                Assert.Equal(payload, await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken).ConfigureAwait(true));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void UpdateClientAllowsOnlyLoopbackHttpForManualServerEndpoints()
        {
            using FixtureHandler handler = new([], []);
            using HttpClient http = new(handler, disposeHandler: false);
            UpdateClient client = new(new Uri("https://github.example/owner/repository"), http,
                FixturePublicKey, new Uri("http://127.0.0.1:8765/repos/test/steelsfab/releases"));
            Assert.Equal("http://127.0.0.1:8765/repos/test/steelsfab/releases", client.ReleasesUri.ToString());
            _ = Assert.Throws<ArgumentException>(() => new UpdateClient(new Uri("https://github.example/owner/repository"), http,
                FixturePublicKey, new Uri("http://updates.example/releases")));
        }

        [Fact]
        public void UpdateInstallerCreatesNativeInstallerCommands()
        {
            string package = FixturePath("fixture.deb");
            static string Command(string target)
            {
                ProcessStartInfo process = UpdateInstaller.CreateStartInfo(FixturePath("fixture.deb"), target, "/apps/SteelsFab");
                return process.FileName + " " + (process.ArgumentList.Count > 0 ? string.Join(' ', process.ArgumentList) : process.Arguments);
            }

            Assert.Equal($"pkexec dpkg --install {package}", Command("linux-x64"));
            Assert.Equal($"pkexec rpm -U --oldpackage {package}", Command("linux-x64-rpm"));
            Assert.Equal($"pkexec pacman -U --noconfirm {package}", Command("linux-arm64-pacman"));
            Assert.Equal($"open {package}", Command("macos-arm64"));
            Assert.Equal($"{package} /SILENT /CLOSEAPPLICATIONS /RELAUNCH=1", Command("windows-x64"));
            Assert.Equal($"cmd.exe /c start \"\" /wait msiexec /i \"{package}\" /qb /norestart && start \"\" \"/apps/SteelsFab\"", Command("windows-x64-msi"));
            _ = Assert.Throws<ArgumentException>(() => Command("android-arm64"));
        }

        private sealed class FixtureHandler(byte[] catalog, byte[] payload) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return Task.FromResult(CreateResponse(request.RequestUri?.AbsolutePath ?? string.Empty));
            }

            private HttpResponseMessage CreateResponse(string path)
            {
                const string body = /*lang=json,strict*/ "[{\"tag_name\":\"v9.9.9\",\"draft\":false,\"prerelease\":false,\"html_url\":\"https://github.example/release\",\"assets\":[{\"name\":\"updater.json\",\"browser_download_url\":\"https://github.example/updater.json\"},{\"name\":\"fixture.deb\",\"browser_download_url\":\"https://github.example/fixture.deb\"}]}]";
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = path.EndsWith("/releases", StringComparison.Ordinal)
                        ? new StringContent(body, System.Text.Encoding.UTF8, "application/json")
                        : new ByteArrayContent(path.EndsWith("updater.json", StringComparison.Ordinal) ? catalog : payload)
                };
            }
        }
    }
}
