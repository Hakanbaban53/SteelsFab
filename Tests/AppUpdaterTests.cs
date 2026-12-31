using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.Data;
using SteelsFab.Data.Storage;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class AppUpdaterTests
    {
        [Fact]
        public async Task DownloadReportsProgressAndIsReusedOnlyWhileItIsIntact()
        {
            using ReleaseServer server = new("9.9.9", "android-arm64");
            await InDirectory(async directory =>
            {
                AvailableUpdate update = Assert.IsType<AvailableUpdate>(await server.Client.CheckAsync("0.1.3", "android-arm64", includePrerelease: false, TestContext.Current.CancellationToken).ConfigureAwait(true));
                await File.WriteAllTextAsync(Path.Combine(directory, "SteelsFab-0.1.0.apk"), "old", TestContext.Current.CancellationToken).ConfigureAwait(true);
                RecordingProgress progress = new();
                string path = await server.Client.DownloadAsync(update, directory, progress, TestContext.Current.CancellationToken).ConfigureAwait(true);
                Assert.Equal(server.Payload, await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken).ConfigureAwait(true));
                Assert.Equal(server.Payload.Length, progress.Last);
                Assert.Equal([path], Directory.GetFiles(directory));

                _ = await server.Client.DownloadAsync(update, directory, cancellationToken: TestContext.Current.CancellationToken).ConfigureAwait(true);
                Assert.Equal(1, server.PackageRequests);

                await File.WriteAllTextAsync(path, "damaged", TestContext.Current.CancellationToken).ConfigureAwait(true);
                _ = await server.Client.DownloadAsync(update, directory, cancellationToken: TestContext.Current.CancellationToken).ConfigureAwait(true);
                Assert.Equal(2, server.PackageRequests);
            }).ConfigureAwait(true);
        }

        [Fact]
        public async Task TamperedOrOversizedPackageIsNotKept()
        {
            using ReleaseServer server = new("9.9.9", "android-arm64");
            await InDirectory(async directory =>
            {
                AvailableUpdate update = Assert.IsType<AvailableUpdate>(await server.Client.CheckAsync("0.1.3", "android-arm64", includePrerelease: false, TestContext.Current.CancellationToken).ConfigureAwait(true));
                server.Payload[5] ^= 1;
                _ = await Assert.ThrowsAsync<CryptographicException>(() => server.Client.DownloadAsync(update, directory, cancellationToken: TestContext.Current.CancellationToken)).ConfigureAwait(true);
                server.Payload = new byte[server.Payload.Length + 1];
                _ = await Assert.ThrowsAsync<InvalidDataException>(() => server.Client.DownloadAsync(update, directory, cancellationToken: TestContext.Current.CancellationToken)).ConfigureAwait(true);
                Assert.Empty(Directory.GetFiles(directory));
            }).ConfigureAwait(true);
        }

        /// <summary>A release may carry a package kind that did not exist when this version was built.</summary>
        [Fact]
        public async Task UnknownPackageKindDoesNotHideTheRelease()
        {
            using ReleaseServer server = new("9.9.9", "android-arm64", "linux-riscv64-flatpak");
            Assert.NotNull(await server.Client.CheckAsync("0.1.3", "android-arm64", includePrerelease: false, TestContext.Current.CancellationToken).ConfigureAwait(true));
            Assert.Null(await server.Client.CheckAsync("0.1.3", "linux-riscv64-flatpak", includePrerelease: false, TestContext.Current.CancellationToken).ConfigureAwait(true));
        }

        [Theory]
        [InlineData("1.0.0-beta.2", "1.0.0-beta.10", true)]
        [InlineData("1.0.0-beta.10", "1.0.0-beta.2", false)]
        [InlineData("1.0.0-beta.10", "1.0.0-rc", true)]
        [InlineData("1.0.0-rc.1", "1.0.0", true)]
        [InlineData("1.0.0", "1.0.0-rc.1", false)]
        public async Task PreviewVersionsAreOrderedByNumber(string current, string released, bool offered)
        {
            using ReleaseServer server = new(released, "android-arm64");
            Assert.Equal(offered, await server.Client.CheckAsync(current, "android-arm64", includePrerelease: true, TestContext.Current.CancellationToken).ConfigureAwait(true) != null);
        }

        [Fact]
        public void EachInstallationGetsItsOwnPackage()
        {
            static bool None(string manager, string option, string path)
            {
                return false;
            }

            const string program = "/opt/steelsfab/SteelsFab";
            Assert.Equal(new UpdateInstallation("linux-x64-deb", true), UpdateInstallation.ForLinux("x64", program, (manager, _, _) => manager == "dpkg-query"));
            Assert.Equal(new UpdateInstallation("linux-x64-rpm", true), UpdateInstallation.ForLinux("x64", program, (manager, _, _) => manager == "rpm"));
            Assert.Equal(new UpdateInstallation("linux-arm64-pacman", true), UpdateInstallation.ForLinux("arm64", program, (manager, _, _) => manager == "pacman"));
            Assert.False(UpdateInstallation.ForLinux("x64", "/home/user/SteelsFab", None).CanInstall);
            Assert.Equal(new UpdateInstallation("android-arm64", true), UpdateInstallation.ForAndroid("arm64"));
            Assert.Empty(UpdateInstallation.ForAndroid("x64").Target);
            Assert.True(UpdateInstallation.ForMacOs("arm64", "/Applications/SteelsFab.app/Contents/MacOS/SteelsFab").CanInstall);
            Assert.False(UpdateInstallation.ForMacOs("arm64", "/Users/user/SteelsFab").CanInstall);

            string local = Path.GetTempPath();
            string setup = Path.Combine(local, "Programs", "SteelsFab");
            bool HasUninstaller(string path)
            {
                return path == Path.Combine(setup, "unins000.exe");
            }

            Assert.Equal(new UpdateInstallation("windows-x64", true), UpdateInstallation.ForWindows("x64", Path.Combine(setup, "SteelsFab.exe"), local, HasUninstaller));
            Assert.Equal(new UpdateInstallation("windows-x64-msi", true), UpdateInstallation.ForWindows("x64", Path.Combine(local, "SteelsFab", "SteelsFab.exe"), local, HasUninstaller));
            Assert.False(UpdateInstallation.ForWindows("x64", Path.Combine(local, "build", "SteelsFab.exe"), local, HasUninstaller).CanInstall);
        }

        [Fact]
        public void PreferenceIsSavedAndADamagedOneFallsBackToTheDefaults()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-updates-");
            try
            {
                string path = Path.Combine(directory.FullName, "updates.json");
                Assert.Equal(new UpdatePreference(), UpdatePreference.Read(path));
                UpdatePreference saved = new(AutoCheck: false, IncludePrerelease: true, SkippedVersion: "9.9.9");
                saved.Save(path);
                Assert.Equal(saved, UpdatePreference.Read(path));
                File.WriteAllText(path, "{");
                Assert.Equal(new UpdatePreference(), UpdatePreference.Read(path));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>The way of an update on Android: found, downloaded, permission asked, handed to the installer.</summary>
        [Fact]
        public Task AndroidUpdateGoesFromTheDialogToTheInstaller()
        {
            return OnUpdater(["android-arm64"], async (server, updater, content) =>
            {
                Button action = content.FindControl<Button>("ActionButton")!;
                await Until(() => updater.Stage == UpdateStage.Available).ConfigureAwait(true);
                Assert.True(updater.ShowsBadge);

                Press(action);
                await Until(() => updater.Stage == UpdateStage.Downloaded).ConfigureAwait(true);

                Queue<AndroidInstallResult> answers = new([AndroidInstallResult.PermissionNeeded, AndroidInstallResult.Refused, AndroidInstallResult.Opened]);
                List<string> packages = [];
                bool confirmed = false;
                updater.ConfirmInstall = () => Task.FromResult(confirmed);
                UpdateInstaller.AndroidInstaller = path =>
                {
                    packages.Add(path);
                    return answers.Dequeue();
                };
                try
                {
                    Press(action);
                    Settle();
                    Assert.Empty(packages);
                    Assert.Equal(UpdateStage.Downloaded, updater.Stage);

                    confirmed = true;
                    foreach (UpdateStage expected in new[] { UpdateStage.PermissionNeeded, UpdateStage.PackageRefused, UpdateStage.InstallerOpened })
                    {
                        Press(action);
                        await Until(() => updater.Stage == expected).ConfigureAwait(true);
                    }
                }
                finally
                {
                    UpdateInstaller.AndroidInstaller = null;
                }

                Assert.All(packages, path => Assert.Equal(server.Payload, File.ReadAllBytes(path)));
                Assert.Equal(3, packages.Count);

                // Android has closed the application meanwhile; the next check finds the download again.
                await updater.CheckAsync().ConfigureAwait(true);
                Assert.Equal(UpdateStage.Downloaded, updater.Stage);
                Assert.Equal(1, server.PackageRequests);
            });
        }

        [Fact]
        public Task SkippedVersionLosesItsBadgeAndAFailedCheckKeepsTheUpdate()
        {
            return OnUpdater(["android-arm64"], async (server, updater, content) =>
            {
                await Until(() => updater.Stage == UpdateStage.Available).ConfigureAwait(true);
                CheckBox skip = content.FindControl<CheckBox>("SkipVersion")!;
                skip.IsChecked = true;
                Assert.False(updater.ShowsBadge);
                skip.IsChecked = false;
                Assert.True(updater.ShowsBadge);

                server.Offline = true;
                await updater.CheckAsync(inBackground: true).ConfigureAwait(true);
                Assert.Equal(UpdateStage.Available, updater.Stage);
                Assert.True(updater.ShowsBadge);
                await updater.CheckAsync().ConfigureAwait(true);
                Assert.Equal(UpdateStage.CheckFailed, updater.Stage);
            });
        }

        [Fact]
        public Task PlatformWithoutAPackageIsToldSo()
        {
            return OnUpdater(["windows-x64"], async (_, updater, content) =>
            {
                await Until(() => updater.Stage == UpdateStage.UpToDate).ConfigureAwait(true);
                Assert.False(updater.ShowsBadge);
                Assert.False(content.FindControl<CheckBox>("SkipVersion")!.IsVisible);
            });
        }

        private static Task OnUpdater(string[] released, Func<ReleaseServer, AppUpdater, UpdateContent, Task> test)
        {
            return RunOnUiThread(async () =>
            {
                using ReleaseServer server = new("9.9.9", released);
                await InDirectory(async directory =>
                {
                    using AppUpdater updater = new(server.Client, directory, () => new UpdateInstallation("android-arm64", CanInstall: true));
                    updater.SetPreference(new UpdatePreference(AutoCheck: false));
                    UpdateContent content = new(updater);
                    Window window = new() { Content = content, Width = 412, Height = 880 };
                    window.Show();
                    try
                    {
                        await test(server, updater, content).ConfigureAwait(true);
                    }
                    finally
                    {
                        window.Close();
                        // Turning the automatic check on through the updater would start one, which reads the package while the directory is deleted.
                        new UpdatePreference().Save();
                        Assert.False(updater.IsBusy);
                    }
                }).ConfigureAwait(true);
            });
        }

        private static async Task RunOnUiThread(Func<Task> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                await test().ConfigureAwait(true);
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static async Task InDirectory(Func<string, Task> test)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-updates-");
            try
            {
                await test(directory.FullName).ConfigureAwait(true);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        private static async Task Until(Func<bool> reached)
        {
            for (int i = 0; i < 500 && !reached(); i++)
            {
                await Task.Delay(10, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }

            Settle();
            Assert.True(reached());
        }

        private static void Press(Button button)
        {
            button.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        }

        private static void Settle()
        {
            Dispatcher.UIThread.RunJobs();
        }

        private sealed class RecordingProgress : IProgress<long>
        {
            public long Last { get; private set; }

            public void Report(long value)
            {
                Last = value;
            }
        }

        /// <summary>A release signed with a key of its own.</summary>
        private sealed class ReleaseServer : HttpMessageHandler
        {
            private readonly string version;
            private readonly byte[] catalog;
            private readonly HttpClient http;

            internal ReleaseServer(string version, params string[] targets)
            {
                this.version = version;
                Payload = RandomNumberGenerator.GetBytes(600_000);
                using RSA rsa = RSA.Create(2048);
                Dictionary<string, object> entries = [];
                foreach (string target in targets)
                {
                    byte[] manifest = JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object>
                    {
                        ["schemaVersion"] = 1,
                        ["version"] = version,
                        ["product"] = "SteelsFab",
                        ["target"] = target,
                        ["asset"] = target.StartsWith("windows", StringComparison.Ordinal) ? "package.exe" : "package.apk",
                        ["size"] = Payload.Length,
                        ["sha256"] = Convert.ToHexString(SHA256.HashData(Payload)),
                        ["signatureAlgorithm"] = "rsa-sha256",
                        ["signature"] = Sign(rsa, Payload)
                    });
                    entries[target] = new Dictionary<string, string>
                    {
                        ["manifest"] = Convert.ToBase64String(manifest),
                        ["signature"] = Sign(rsa, manifest)
                    };
                }

                catalog = JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object>
                {
                    ["schemaVersion"] = 1,
                    ["version"] = version,
                    ["entries"] = entries
                });
                http = new HttpClient(this, disposeHandler: false);
                Client = new UpdateClient(new Uri("https://github.example/owner/repository"), http, rsa.ExportSubjectPublicKeyInfoPem());
            }

            internal UpdateClient Client { get; }
            internal byte[] Payload { get; set; }
            internal int PackageRequests { get; private set; }
            internal bool Offline { get; set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return Offline ? throw new HttpRequestException("offline") : Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(Answer(request.RequestUri!.AbsolutePath))
                });
            }

            private byte[] Answer(string path)
            {
                if (path.EndsWith("/releases", StringComparison.Ordinal))
                {
                    string preview = version.Contains('-', StringComparison.Ordinal) ? "true" : "false";
                    return Encoding.UTF8.GetBytes($$"""
                        [{"tag_name":"v{{version}}","draft":false,"prerelease":{{preview}},"html_url":"https://github.example/release","assets":[
                        {"name":"updater.json","browser_download_url":"https://github.example/updater.json"},
                        {"name":"package.apk","browser_download_url":"https://github.example/package.apk"},
                        {"name":"package.exe","browser_download_url":"https://github.example/package.exe"}]}]
                        """);
                }

                if (path == "/updater.json")
                {
                    return catalog;
                }

                PackageRequests++;
                return Payload;
            }

            private static string Sign(RSA rsa, byte[] data)
            {
                return Convert.ToBase64String(rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
            }

            protected override void Dispose(bool disposing)
            {
                http.Dispose();
                base.Dispose(disposing);
            }
        }
    }
}
