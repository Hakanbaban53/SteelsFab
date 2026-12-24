using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.Data;

namespace SteelsCAM.Desktop.Windows
{
    internal partial class UpdateContent : UserControl, IDisposable
    {
        private readonly UpdateClient client;
        private readonly string target;
        private AvailableUpdate? availableUpdate;
        private string downloadedPackage = null!;
        private CancellationTokenSource? cancellation;

        internal event Action? Finished;
        internal event Action? InstallRequested;

        internal string Title => (string)Resources["UpdateTitle"]!;

        internal UpdateContent(UpdateClient client, string target, AvailableUpdate? availableUpdate = null)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            this.target = target ?? string.Empty;
            this.availableUpdate = availableUpdate;
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "update");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            TargetText.Text = string.IsNullOrWhiteSpace(target) ? Text("UnsupportedPlatform") : target;
            if (ProductIdentity.RepositoryUri is { } repository)
            {
                ReleaseLink.NavigateUri = new Uri(repository.AbsoluteUri.TrimEnd('/') + "/releases", UriKind.Absolute);
            }

            if (availableUpdate != null)
            {
                ShowAvailableUpdate(availableUpdate);
            }
        }

        internal void FocusCheckButton()
        {
            _ = CheckButton.Focus();
        }

        private string Text(string key)
        {
            return Resources[key] as string ?? key;
        }

        private void SetStatus(string titleKey, string? details = null)
        {
            StatusText.Text = Text(titleKey);
            StatusDetails.Text = details ?? string.Empty;
        }

        private async void CheckForUpdates(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(target))
            {
                SetStatus("UnsupportedPlatform");
                return;
            }
            cancellation?.Cancel();
            cancellation = new CancellationTokenSource();
            CheckButton.IsEnabled = false;
            AvailableCard.IsVisible = false;
            DownloadProgress.IsVisible = true;
            SetStatus("CheckingForUpdates", Text("UpdateServerHint"));
            try
            {
                availableUpdate = await client.CheckAsync(ProductIdentity.Version, target, cancellationToken: cancellation.Token).ConfigureAwait(true);
                if (availableUpdate == null)
                {
                    SetStatus("NoUpdatesAvailable", string.Format(CultureInfo.CurrentUICulture.NumberFormat, Text("UpToDateDetails"), ProductIdentity.Version));
                }
                else
                {
                    ShowAvailableUpdate(availableUpdate);
                }
            }
            catch (OperationCanceledException)
            {
                SetStatus("UpdateCheckCancelled");
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                Data.CommonHelpers.ExceptionHelper.LogError(error);
                SetStatus("UpdateCheckFailed", error.Message);
            }
            finally
            {
                DownloadProgress.IsVisible = false;
                CheckButton.IsEnabled = true;
            }
        }

        private void ShowAvailableUpdate(AvailableUpdate update)
        {
            AvailableCard.IsVisible = true;
            AvailableVersionText.Text = string.Format(CultureInfo.CurrentUICulture.NumberFormat, Text("AvailableVersion"), update.Version);
            PackageText.Text = $"{update.Artifact.Asset} · {FormatSize(update.Artifact.Size)}";
            ChecksumText.Text = string.Format(CultureInfo.CurrentUICulture.NumberFormat, Text("Checksum"), update.Artifact.Sha256);
            SetStatus("UpdateReady", Text("UpdateReadyDetails"));
            if (update.ReleaseUri is { } release)
            {
                ReleaseLink.NavigateUri = release;
            }
        }

        private async void DownloadUpdate(object? sender, RoutedEventArgs e)
        {
            if (availableUpdate == null)
            {
                return;
            }

            DownloadButton.IsEnabled = false;
            DownloadProgress.IsVisible = true;
            SetStatus("DownloadingUpdate", availableUpdate.Artifact.Asset);
            cancellation?.Cancel();
            cancellation = new CancellationTokenSource();
            try
            {
                string directory = ApplicationPaths.DefaultOutputDirectory("Updates");
                downloadedPackage = await client.DownloadAsync(availableUpdate, directory, cancellation.Token).ConfigureAwait(true);
                InstallButton.IsVisible = true;
                SetStatus("UpdateDownloaded", downloadedPackage);
            }
            catch (OperationCanceledException)
            {
                SetStatus("UpdateDownloadCancelled");
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                Data.CommonHelpers.ExceptionHelper.LogError(error);
                SetStatus("UpdateDownloadFailed", error.Message);
            }
            finally
            {
                DownloadProgress.IsVisible = false;
                DownloadButton.IsEnabled = true;
            }
        }

        private void InstallUpdate(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(downloadedPackage) || availableUpdate == null)
            {
                return;
            }

            try
            {
                _ = Process.Start(UpdateInstaller.CreateStartInfo(downloadedPackage, availableUpdate.Artifact.Target));
                InstallRequested?.Invoke();
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                Data.CommonHelpers.ExceptionHelper.LogError(error);
                SetStatus("UpdateInstallFailed", error.Message);
            }
        }

        private void CloseDialog(object? sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private static string FormatSize(ulong bytes)
        {
            return bytes switch
            {
                >= 1024 * 1024 => $"{bytes / 1024d / 1024d:0.0} MB",
                >= 1024 => $"{bytes / 1024d:0.0} KB",
                _ => $"{bytes} B"
            };
        }

        protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
        {
            Dispose();
            base.OnDetachedFromVisualTree(e);
        }

        public void Dispose()
        {
            cancellation?.Cancel();
            cancellation?.Dispose();
            cancellation = null;
        }
    }
}
