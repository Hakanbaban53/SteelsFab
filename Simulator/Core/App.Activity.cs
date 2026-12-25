using SteelsFab.CadCam.Shared.Core;
using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using ExceptionHelper = SteelsFab.Data.CommonHelpers.ExceptionHelper;
using SteelsFab.Localization;
using System.Collections.Generic;

namespace SteelsFab.Simulator.Core
{
    internal sealed partial class App
    {
        internal static Func<string, string, Task>? ActivityShareHandler { get; set; }
        private static string? pendingActivityPath;
        internal static event Action<string>? ActivityFileReceived;

        internal static void SetActivityFilePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            if (ActivityFileReceived is { } handler)
            {
                Dispatcher.UIThread.Post(() => handler(path));
            }
            else
            {
                pendingActivityPath = path;
            }
        }

        internal static string? ConsumeActivityFilePath()
        {
            string? path = pendingActivityPath;
            pendingActivityPath = null;
            return path;
        }

        private static ContentControl CreateActivityView()
        {
            string openLabel = LocalizedText.GetRequired("Wpf.openfiledialogwithpreview.Open");
            ContentControl host = new();
            ActivityInsets.ApplyTo(host);
            TopLevel? topLevel = null;
            host.Loaded += (_, _) =>
            {
                topLevel = TopLevel.GetTopLevel(host);
                topLevel!.BackRequested += CloseInspector;
            };
            host.Unloaded += (_, _) => topLevel!.BackRequested -= CloseInspector;
            ActivityFileReceived += OpenActivityFile;
            host.Unloaded += (_, _) => ActivityFileReceived -= OpenActivityFile;
            ShowWorkspace();
            if (ConsumeActivityFilePath() is { } initialPath)
            {
                Dispatcher.UIThread.Post(() => OpenActivityFile(initialPath));
            }

            return host;

            void CloseInspector(object? sender, RoutedEventArgs e)
            {
                if (host.Content is SimulationWorkspace { Controller: not null } workspace && workspace.TryCloseInspector())
                {
                    e.Handled = true;
                }
            }

            void ShowWorkspace(SimulationDocument? document = null)
            {
                SimulationWorkspace workspace = new();
                workspace.SetShareHandler(ActivityShareHandler);
                SimulationHeader header = workspace.Header;
                header.OpenJob.Content = openLabel;
                header.OpenJob.IsVisible = true;
                header.OpenJob.Click += SelectJob;
                workspace.Viewport.IsVisible = workspace.PlaybackControls.IsVisible = document != null;
                header.HeaderMetadata.IsVisible = document != null;
                if (document != null)
                {
                    workspace.LoadActivityDocument(document);
                }

                host.Content = workspace;
            }

            async void OpenActivityFile(string path)
            {
                try
                {
                    string contents = await File.ReadAllTextAsync(path).ConfigureAwait(true);
                    ShowWorkspace(SimulationController.ReadDocument(Path.GetFileName(path), contents));
                }
                catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
                {
                    ExceptionHelper.LogError(exception);
                    if (host.Content is SimulationWorkspace workspace)
                    {
                        workspace.Header.JobError.Text = LocalizedText.Get("Simulation.CannotOpenJob") + Environment.NewLine + exception.Message;
                        workspace.Header.JobError.IsVisible = true;
                    }
                }
                finally
                {
                    try { File.Delete(path); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }

            async void SelectJob(object? sender, RoutedEventArgs e)
            {
                SimulationWorkspace workspace = (SimulationWorkspace)host.Content!;
                SimulationHeader header = workspace.Header;
                header.OpenJob.IsEnabled = false;
                header.JobError.IsVisible = false;
                try
                {
                    IReadOnlyList<IStorageFile> selected = await topLevel!.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                    {
                        Title = openLabel,
                        FileTypeFilter = [new FilePickerFileType(LocalizedText.Get("Program.FileTypes"))
                        {
                            Patterns = ["*.mpg", "*.nc", "*.cam", "*.gcode"],
                            MimeTypes = ["video/mpeg", "application/octet-stream", "text/plain"]
                        }]
                    }).ConfigureAwait(true);
                    if (selected.Count == 0 || !host.IsLoaded)
                    {
                        return;
                    }

                    using IStorageFile file = selected[0];
                    using StreamReader reader = new(await file.OpenReadAsync().ConfigureAwait(true));
                    SimulationDocument document = SimulationController.ReadDocument(file.Name, await reader.ReadToEndAsync().ConfigureAwait(true));
                    if (host.IsLoaded)
                    {
                        ShowWorkspace(document);
                    }
                }
                catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
                {
                    ExceptionHelper.LogError(exception);
                    header.JobError.Text = LocalizedText.Get("Simulation.CannotOpenJob") + Environment.NewLine + exception.Message;
                    header.JobError.IsVisible = true;
                }
                finally
                {
                    header.OpenJob.IsEnabled = true;
                    if (host.IsLoaded && ReferenceEquals(host.Content, workspace))
                    {
                        _ = header.OpenJob.Focus();
                    }
                }
            }

        }
    }
}
