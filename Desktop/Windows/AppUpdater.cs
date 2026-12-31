using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using SteelsFab.Data;
using SteelsFab.Data.CommonHelpers;
using SteelsFab.Data.Storage;

namespace SteelsFab.Desktop.Windows
{
    internal enum UpdateStage
    {
        Idle,
        Checking,
        UpToDate,
        CheckFailed,
        Available,
        Downloading,
        DownloadFailed,
        Downloaded,
        Installing,
        InstallCancelled,
        InstallFailed,
        PermissionNeeded,
        PackageRefused,
        InstallerOpened,
        Installed
    }

    /// <summary>Looks for updates, downloads and installs them. It outlives the update dialog, so a download goes on when that is closed.</summary>
    internal sealed class AppUpdater : IDisposable
    {
        private static readonly TimeSpan CheckInterval = TimeSpan.FromHours(4);
        private static readonly TimeSpan RetryInterval = TimeSpan.FromMinutes(10);

        private readonly UpdateClient client;
        private readonly string packageDirectory;
        private readonly Func<UpdateInstallation> detectInstallation;
        private readonly DispatcherTimer timer;
        private CancellationTokenSource? cancellation;
        private UpdateInstallation? installation;
        private string packagePath = string.Empty;

        internal AppUpdater(UpdateClient client, string? packageDirectory = null, Func<UpdateInstallation>? detectInstallation = null)
        {
            this.client = client;
            this.packageDirectory = packageDirectory ?? ApplicationPaths.DefaultOutputDirectory("Updates");
            this.detectInstallation = detectInstallation ?? (static () => UpdateInstallation.Current);
            Preference = UpdatePreference.Read();
            timer = new DispatcherTimer { Interval = CheckInterval };
            timer.Tick += (_, _) => _ = CheckInBackground();
        }

        internal event Action? Changed;

        /// <summary>Asks what to do with unsaved work before an installation that closes the application.</summary>
        internal Func<Task<bool>>? ConfirmInstall { get; set; }

        /// <summary>Closes the application and starts the given process after it has ended.</summary>
        internal Action<ProcessStartInfo>? CloseAndStart { get; set; }

        internal UpdateStage Stage { get; private set; }
        internal AvailableUpdate? Update { get; private set; }
        internal UpdatePreference Preference { get; private set; }
        internal string? FailureMessage { get; private set; }
        internal long DownloadedBytes { get; private set; }
        internal bool CanInstall => installation?.CanInstall != false;
        internal bool IsSupported => !string.IsNullOrEmpty(installation?.Target ?? "?");
        internal bool IsBusy => Stage is UpdateStage.Checking or UpdateStage.Downloading or UpdateStage.Installing;
        internal bool ShowsBadge => Update != null && Update.Version != Preference.SkippedVersion;

        internal void Start()
        {
            timer.Start();
            _ = CheckInBackground();
        }

        internal void SetPreference(UpdatePreference preference)
        {
            if (preference == Preference)
            {
                return;
            }

            bool channelChanged = preference.IncludePrerelease != Preference.IncludePrerelease;
            bool startsChecking = preference.AutoCheck && !Preference.AutoCheck;
            Preference = preference;
            try
            {
                preference.Save();
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(error);
            }

            Changed?.Invoke();
            if (channelChanged || startsChecking)
            {
                _ = CheckAsync();
            }
        }

        private async Task CheckInBackground()
        {
            if (Preference.AutoCheck && Stage is UpdateStage.Idle or UpdateStage.UpToDate or UpdateStage.CheckFailed or UpdateStage.Available or UpdateStage.Downloaded)
            {
                await CheckAsync(inBackground: true).ConfigureAwait(true);
            }
        }

        /// <summary>Looks for a newer version. A background check that fails keeps what is known and tries again sooner.</summary>
        internal async Task CheckAsync(bool inBackground = false)
        {
            if (IsBusy)
            {
                return;
            }

            UpdateStage previous = Stage;
            CancellationToken token = Begin(UpdateStage.Checking);
            try
            {
                installation ??= await Task.Run(detectInstallation, token).ConfigureAwait(true);
                AvailableUpdate? found = !IsSupported ? null : await client.CheckAsync(ProductIdentity.Version, installation.Target,
                    Preference.IncludePrerelease, token).ConfigureAwait(true);
                string? downloaded = found == null || !CanInstall ? null
                    : await UpdateClient.FindPackageAsync(found, packageDirectory, token).ConfigureAwait(true);
                Update = found;
                packagePath = downloaded ?? string.Empty;
                timer.Interval = CheckInterval;
                if (found == null)
                {
                    await Task.Run(() => UpdateClient.RemovePackages(packageDirectory, except: null), token).ConfigureAwait(true);
                }

                // Android ends the application when the user allows it to install packages, so a finished download is picked up again.
                SetStage(found == null ? UpdateStage.UpToDate : downloaded == null ? UpdateStage.Available : UpdateStage.Downloaded);
            }
            catch (OperationCanceledException)
            {
                SetStage(previous);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                timer.Interval = RetryInterval;
                if (inBackground)
                {
                    // Being offline is not an error worth a log entry every few minutes.
                    Trace.TraceWarning($"Unable to look for updates: {error.Message}");
                    SetStage(previous);
                }
                else
                {
                    Fail(UpdateStage.CheckFailed, error);
                }
            }
        }

        internal async Task DownloadAsync()
        {
            if (IsBusy || Update is not { } update || !CanInstall)
            {
                return;
            }

            DownloadedBytes = 0;
            CancellationToken token = Begin(UpdateStage.Downloading);
            Progress<long> progress = new(bytes =>
            {
                if (Stage == UpdateStage.Downloading)
                {
                    DownloadedBytes = bytes;
                    Changed?.Invoke();
                }
            });
            try
            {
                packagePath = await client.DownloadAsync(update, packageDirectory, progress, token).ConfigureAwait(true);
                SetStage(UpdateStage.Downloaded);
            }
            catch (OperationCanceledException)
            {
                SetStage(UpdateStage.Available);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                Fail(UpdateStage.DownloadFailed, error);
            }
        }

        internal void Cancel()
        {
            cancellation?.Cancel();
        }

        internal async Task InstallAsync()
        {
            if (IsBusy || Update is not { } update || packagePath.Length == 0)
            {
                return;
            }

            try
            {
                if (!File.Exists(packagePath))
                {
                    // Android may empty the package folder at any time.
                    await DownloadAsync().ConfigureAwait(true);
                    if (Stage != UpdateStage.Downloaded)
                    {
                        return;
                    }
                }

                if (UpdateInstaller.AndroidInstaller is { } androidInstaller)
                {
                    if (ConfirmInstall == null || await ConfirmInstall().ConfigureAwait(true))
                    {
                        AndroidInstallResult answer = androidInstaller(packagePath);
                        SetStage(answer == AndroidInstallResult.Opened ? UpdateStage.InstallerOpened
                            : answer == AndroidInstallResult.PermissionNeeded ? UpdateStage.PermissionNeeded : UpdateStage.PackageRefused);
                    }

                    return;
                }

                ProcessStartInfo installer = UpdateInstaller.CreateStartInfo(packagePath, update.Artifact.Target, Environment.ProcessPath ?? string.Empty);
                if (!OperatingSystem.IsLinux())
                {
                    // These installers replace files that are in use, so they start once the application has closed.
                    CloseAndStart?.Invoke(installer);
                    return;
                }

                SetStage(UpdateStage.Installing);
                using Process process = Process.Start(installer) ?? throw new InvalidOperationException("The package installer did not start.");
                await process.WaitForExitAsync().ConfigureAwait(true);
                // pkexec answers 126 when the password prompt is dismissed.
                if (process.ExitCode is 0 or 126)
                {
                    SetStage(process.ExitCode == 0 ? UpdateStage.Installed : UpdateStage.InstallCancelled);
                    return;
                }

                throw new InvalidOperationException($"{installer.ArgumentList[0]}: {process.ExitCode}");
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                Fail(UpdateStage.InstallFailed, error);
            }
        }

        internal void Restart()
        {
            if (Environment.ProcessPath is { } executable)
            {
                CloseAndStart?.Invoke(new ProcessStartInfo(executable) { UseShellExecute = false });
            }
        }

        private CancellationToken Begin(UpdateStage stage)
        {
            cancellation?.Dispose();
            cancellation = new CancellationTokenSource();
            SetStage(stage);
            return cancellation.Token;
        }

        private void Fail(UpdateStage stage, Exception error)
        {
            ExceptionHelper.LogError(error);
            FailureMessage = error is Win32Exception or HttpRequestException or TimeoutException or IOException or InvalidOperationException
                ? error.Message : null;
            SetStage(stage);
        }

        private void SetStage(UpdateStage stage)
        {
            Stage = stage;
            Changed?.Invoke();
        }

        public void Dispose()
        {
            timer.Stop();
            Changed = null;
            cancellation?.Cancel();
            cancellation?.Dispose();
            cancellation = null;
        }
    }
}
