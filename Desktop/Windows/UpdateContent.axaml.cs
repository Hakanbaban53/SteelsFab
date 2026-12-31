using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using SteelsFab.Data.Storage;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>Shows what the updater is doing. The updater keeps working when this view is closed.</summary>
    internal partial class UpdateContent : UserControl
    {
        private readonly AppUpdater updater;
        private readonly bool restartsByItself = OperatingSystem.IsWindows();
        private bool refreshing;

        internal event Action? Finished;

        internal string Title => (string)Resources["UpdateTitle"]!;

        internal UpdateContent(AppUpdater updater)
        {
            this.updater = updater;
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "update");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Refresh();
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            updater.Changed += Refresh;
            Refresh();
            if (updater.Stage is UpdateStage.Idle or UpdateStage.UpToDate or UpdateStage.CheckFailed)
            {
                _ = updater.CheckAsync();
            }
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            updater.Changed -= Refresh;
            base.OnDetachedFromVisualTree(e);
        }

        internal void FocusAction()
        {
            _ = ActionButton.Focus();
        }

        private string Text(string key)
        {
            return Resources[key] as string ?? key;
        }

        private string Format(string key, object argument)
        {
            return string.Format(CultureInfo.CurrentCulture, Text(key), argument);
        }

        private void Refresh()
        {
            refreshing = true;
            UpdateStage stage = updater.Stage;
            AvailableUpdate? update = updater.Update;
            string version = update?.Version ?? ProductIdentity.Version;
            (StatusText.Text, StatusDetails.Text) = stage switch
            {
                UpdateStage.UpToDate when !updater.IsSupported => (Text("UnsupportedPlatform"), string.Empty),
                UpdateStage.UpToDate => (Text("NoUpdatesAvailable"), Format("UpToDateDetails", version)),
                UpdateStage.CheckFailed => (Text("UpdateCheckFailed"), updater.FailureMessage),
                UpdateStage.Available => (Format("UpdateAvailable", version),
                    updater.CanInstall ? Megabytes((long)update!.Artifact.Size) : Text("ManualInstall")),
                UpdateStage.Downloading => (Text("DownloadingUpdate"),
                    $"{Megabytes(updater.DownloadedBytes)} / {Megabytes((long)update!.Artifact.Size)}"),
                UpdateStage.DownloadFailed => (Text("UpdateDownloadFailed"), updater.FailureMessage),
                UpdateStage.Downloaded => (Text("UpdateDownloaded"), Format("AvailableVersion", version)),
                UpdateStage.Installing => (Text("InstallingUpdate"), string.Empty),
                UpdateStage.InstallCancelled => (Text("InstallCancelled"), Format("AvailableVersion", version)),
                UpdateStage.InstallFailed => (Text("UpdateInstallFailed"), updater.FailureMessage),
                UpdateStage.PermissionNeeded => (Text("PermissionNeeded"), Text("PermissionDetails")),
                UpdateStage.PackageRefused => (Text("UpdateInstallFailed"), Text("PackageRefused")),
                UpdateStage.InstallerOpened => (Text("InstallerOpened"), Text("InstallerDetails")),
                UpdateStage.Installed => (Text("UpdateInstalled"), Format("RestartDetails", version)),
                UpdateStage.Idle or UpdateStage.Checking or _ => (Text("CheckingForUpdates"), string.Empty)
            };
            StatusDetails.IsVisible = !string.IsNullOrEmpty(StatusDetails.Text);

            DownloadProgress.IsVisible = updater.IsBusy || stage == UpdateStage.Idle;
            DownloadProgress.IsIndeterminate = stage != UpdateStage.Downloading;
            DownloadProgress.Value = update == null ? 0 : (double)updater.DownloadedBytes / update.Artifact.Size;

            ReleaseLink.IsVisible = update != null;
            ReleaseLink.NavigateUri = update?.ReleaseUri;
            SkipVersion.IsVisible = update != null && !updater.IsBusy && stage != UpdateStage.Installed;
            SkipVersion.IsChecked = update != null && update.Version == updater.Preference.SkippedVersion;
            AutoCheck.IsChecked = updater.Preference.AutoCheck;
            IncludePrerelease.IsChecked = updater.Preference.IncludePrerelease;
            IncludePrerelease.IsEnabled = !updater.IsBusy;

            ActionButton.Content = Text(stage == UpdateStage.Downloading ? "CancelDownload"
                : CanDownloadNow ? "DownloadUpdate"
                : stage == UpdateStage.Installed ? "Restart"
                : !CanInstallNow ? "CheckForUpdates"
                : restartsByItself ? "InstallUpdate" : "Install");
            ActionButton.IsEnabled = stage is not (UpdateStage.Idle or UpdateStage.Checking or UpdateStage.Installing);
            refreshing = false;
        }

        private bool CanDownloadNow => updater.CanInstall && updater.Stage is UpdateStage.Available or UpdateStage.DownloadFailed;

        private bool CanInstallNow => updater.Stage is UpdateStage.Downloaded or UpdateStage.Installing or UpdateStage.InstallCancelled
            or UpdateStage.InstallFailed or UpdateStage.PermissionNeeded or UpdateStage.PackageRefused or UpdateStage.InstallerOpened;

        private void RunAction(object? sender, RoutedEventArgs e)
        {
            if (updater.Stage == UpdateStage.Downloading)
            {
                updater.Cancel();
            }
            else if (updater.Stage == UpdateStage.Installed)
            {
                updater.Restart();
            }
            else
            {
                _ = CanDownloadNow ? updater.DownloadAsync() : CanInstallNow ? updater.InstallAsync() : updater.CheckAsync();
            }
        }

        private void SavePreference(object? sender, RoutedEventArgs e)
        {
            if (refreshing)
            {
                return;
            }

            string? skipped = SkipVersion.IsChecked == true ? updater.Update?.Version
                : updater.Update?.Version == updater.Preference.SkippedVersion ? null : updater.Preference.SkippedVersion;
            updater.SetPreference(new UpdatePreference(AutoCheck.IsChecked == true, IncludePrerelease.IsChecked == true, skipped));
        }

        private void CloseDialog(object? sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private static string Megabytes(long bytes)
        {
            return string.Create(CultureInfo.CurrentCulture, $"{bytes / 1024d / 1024d:0.0} MB");
        }
    }
}
