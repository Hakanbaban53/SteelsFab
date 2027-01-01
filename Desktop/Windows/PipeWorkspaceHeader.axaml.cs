using SteelsFab.Pipe.Editors;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.Platform.Storage;
using SteelsFab.Data;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class PipeWorkspaceHeader : UserControl
    {
        internal PipeWorkspaceHeader(PipeWorkspace workspace, string moduleTitle, string closeEditor, string draftPending,
            string openDraft, string saveDraft)
        {
            InitializeComponent();
            DataContext = workspace;
            AutomationProperties.SetName(PipePageTabs, moduleTitle);
            Resources["PipeCloseEditor"] = closeEditor;
            Resources["PipeDraftPending"] = draftPending;
            Resources["PipeOpenDraft"] = openDraft;
            Resources["PipeSaveDraft"] = saveDraft;
            // Phones keep only the icon of the catalog button, to leave room for the tabs.
            SizeChanged += (_, e) => Classes.Set("narrow", e.NewSize.Width < 600);
            // The tabs scroll without a bar: the wheel moves them and a faded edge shows that more are there.
            PipePageTabs.AddHandler(ScrollViewer.ScrollChangedEvent, (_, e) => FadeClippedTabs(e.Source as ScrollViewer));
            PipePageTabs.AddHandler(PointerWheelChangedEvent, ScrollTabs, RoutingStrategies.Tunnel);
        }

        private void ScrollTabs(object? sender, PointerWheelEventArgs e)
        {
            if (PipePageTabs.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault() is { } scroll)
            {
                double delta = e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X;
                scroll.Offset = scroll.Offset.WithX(Math.Clamp(scroll.Offset.X - (delta * 60), 0, scroll.ScrollBarMaximum.X));
                e.Handled = true;
            }
        }

        private static void FadeClippedTabs(ScrollViewer? scroll)
        {
            if (scroll == null || scroll.Viewport.Width <= 0)
            {
                return;
            }

            bool left = scroll.Offset.X > 1;
            bool right = scroll.Offset.X < scroll.ScrollBarMaximum.X - 1;
            double fade = Math.Min(0.25, 28 / scroll.Viewport.Width);
            scroll.OpacityMask = left || right
                ? new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                    GradientStops =
                    {
                        new GradientStop(left ? Colors.Transparent : Colors.Black, 0),
                        new GradientStop(Colors.Black, fade),
                        new GradientStop(Colors.Black, 1 - fade),
                        new GradientStop(right ? Colors.Transparent : Colors.Black, 1)
                    }
                }
                : null;
        }

        internal void SetButtonSize(double size)
        {
            PipeCatalogButton.Height = PipeOpenDraft.Height = PipeSaveDraft.Height = size;
            PipeOpenDraft.Width = PipeSaveDraft.Width = size;
        }

        private void PipePageTabs_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            BringPipeTabIntoView();
        }

        private void PipePageTabs_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            if (e.WidthChanged)
            {
                BringPipeTabIntoView();
            }
        }

        private void BringPipeTabIntoView()
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (PipePageTabs.SelectedItem is { } selected)
                {
                    PipePageTabs.ContainerFromItem(selected)?.BringIntoView();
                }
            }, DispatcherPriority.Loaded);
        }

        private void PipeCloseEditor_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is not Control { DataContext: PipeWorkspace.Page page })
            {
                return;
            }

            ((PipeWorkspace)DataContext!).ClosePage(page);
            _ = PipePageTabs.SelectedItem is { } open && PipePageTabs.ContainerFromItem(open) is TabItem selected
                ? selected.Focus()
                : PipeCatalogButton.Focus();
        }

        private void PipeCatalogButton_Click(object? sender, RoutedEventArgs e)
        {
            ((PipeWorkspace)DataContext!).ShowCatalog();
        }

        private async void PipeOpenDraft_Click(object? sender, RoutedEventArgs e)
        {
            if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanOpen: true } storage)
            {
                return;
            }

            IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = (string)Resources["PipeOpenDraft"]!,
                AllowMultiple = false,
                FileTypeFilter = [new FilePickerFileType((string)Resources["PipeOpenDraft"]!) { Patterns = ["*.pipejob"] }]
            }).ConfigureAwait(true);
            if (files.Count == 0)
            {
                return;
            }

            try
            {
                Stream stream = await files[0].OpenReadAsync().ConfigureAwait(true);
                await using ConfiguredAsyncDisposable streamScope = stream.ConfigureAwait(true);
                string temporary = Path.Combine(Path.GetTempPath(), "steelsfab-pipe-" + Guid.NewGuid().ToString("N") + ".pipejob");
                try
                {
                    FileStream output = File.Create(temporary);
                    await using (output.ConfigureAwait(true))
                    {
                        await stream.CopyToAsync(output).ConfigureAwait(true);
                    }

                    _ = ((PipeWorkspace)DataContext!).OpenDraft(temporary, Path.GetFileNameWithoutExtension(files[0].Name));
                }
                finally
                {
                    File.Delete(temporary);
                }
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                _ = DialogHelper.ShowMessage(TopLevel.GetTopLevel(this) as Window, error.Message, ProductIdentity.Name);
            }
        }

        private async void PipeSaveDraft_Click(object? sender, RoutedEventArgs e)
        {
            if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanSave: true } storage)
            {
                return;
            }

            IStorageFile? file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = (string)Resources["PipeSaveDraft"]!,
                // Android adds the extension to this name, even when it is already there.
                SuggestedFileName = "pipe-draft",
                DefaultExtension = "pipejob",
                FileTypeChoices = [new FilePickerFileType((string)Resources["PipeSaveDraft"]!) { Patterns = ["*.pipejob"] }]
            }).ConfigureAwait(true);
            if (file == null)
            {
                return;
            }

            string temporary = Path.Combine(Path.GetTempPath(), "steelsfab-pipe-" + Guid.NewGuid().ToString("N") + ".pipejob");
            try
            {
                _ = ((PipeWorkspace)DataContext!).SaveSelectedDraft(temporary);
                FileStream input = File.OpenRead(temporary);
                await using ConfiguredAsyncDisposable inputScope = input.ConfigureAwait(true);
                Stream output = await file.OpenWriteAsync().ConfigureAwait(true);
                await using ConfiguredAsyncDisposable outputScope = output.ConfigureAwait(true);
                if (output.CanSeek)
                {
                    output.SetLength(0);
                }

                await input.CopyToAsync(output).ConfigureAwait(true);
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                _ = DialogHelper.ShowMessage(TopLevel.GetTopLevel(this) as Window, error.Message, ProductIdentity.Name);
            }
            finally
            {
                File.Delete(temporary);
            }
        }
    }

    internal sealed class WorkspaceTabs : TabControl
    {
        public WorkspaceTabs()
        {
            SelectionMode = SelectionMode.Single;
            AddHandler(KeyDownEvent, NavigateTabs, RoutingStrategies.Tunnel);
        }

        private void NavigateTabs(object? sender, KeyEventArgs e)
        {
            if (e.Source is not TabItem || e.KeyModifiers != KeyModifiers.None || ItemCount == 0)
            {
                return;
            }

            int index;
            if (e.Key == Key.Left)
            {
                index = Math.Max(0, SelectedIndex - 1);
            }
            else if (e.Key == Key.Right)
            {
                index = Math.Min(ItemCount - 1, SelectedIndex + 1);
            }
            else if (e.Key == Key.Home)
            {
                index = 0;
            }
            else if (e.Key == Key.End)
            {
                index = ItemCount - 1;
            }
            else
            {
                return;
            }

            SelectedIndex = index;
            _ = (ContainerFromIndex(index)?.Focus(NavigationMethod.Directional));
            e.Handled = true;
        }
    }
}
