using System;
using System.IO;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.Platform.Storage;
using SteelsCAM.CadCam;
using SteelsCAM.Data;
using SteelsCAM.Pipe;
using System.Collections.Generic;

namespace SteelsCAM.Desktop
{
    internal sealed partial class PipeWorkspaceHeader : UserControl
    {
        internal PipeWorkspaceHeader(PipeWorkspace workspace, string moduleTitle, string closeEditor, string draftPending,
            string openDraft, string saveDraft)
        {
            InitializeComponent();
            DataContext = workspace;
            AutomationProperties.SetName(PipePageTabs, moduleTitle);
            AutomationProperties.SetName(PipeCloseButton, closeEditor);
            ToolTip.SetTip(PipeCloseButton, closeEditor);
            Resources["PipeDraftPending"] = draftPending;
            Resources["PipeOpenDraft"] = openDraft;
            Resources["PipeSaveDraft"] = saveDraft;
        }

        internal void SetButtonSize(double size)
        {
            PipeCatalogButton.Height = PipeOpenDraft.Height = PipeSaveDraft.Height = PipeCloseButton.Height = size;
            PipeCloseButton.Width = size;
        }

        private void PipePageTabs_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
            BringPipeTabIntoView();

        private void PipePageTabs_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (e.WidthChanged)
            {
                BringPipeTabIntoView();
            }
        }

        private void BringPipeTabIntoView() =>
            Dispatcher.UIThread.Post(() =>
            {
                if (PipePageTabs.SelectedItem is { } selected)
                {
                    PipePageTabs.ContainerFromItem(selected)?.BringIntoView();
                }
            }, DispatcherPriority.Loaded);

        private void PipeCloseEditor_Click(object sender, RoutedEventArgs e)
        {
            ((PipeWorkspace)DataContext).CloseSelectedPage();
            if (PipePageTabs.SelectedItem is { } page && PipePageTabs.ContainerFromItem(page) is TabItem selected)
            {
                selected.Focus();
            }
            else
            {
                PipeCatalogButton.Focus();
            }
        }

        private void PipeCatalogButton_Click(object sender, RoutedEventArgs e) =>
            ((PipeWorkspace)DataContext).ShowCatalog();

        private async void PipeOpenDraft_Click(object sender, RoutedEventArgs e)
        {
            if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanOpen: true } storage)
            {
                return;
            }

            IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = (string)Resources["PipeOpenDraft"],
                AllowMultiple = false,
                FileTypeFilter = [new FilePickerFileType((string)Resources["PipeOpenDraft"]) { Patterns = ["*.pipejob"] }]
            });
            if (files.Count == 0)
            {
                return;
            }

            try
            {
                await using Stream stream = await files[0].OpenReadAsync();
                string temporary = Path.Combine(Path.GetTempPath(), "steelscam-pipe-" + Guid.NewGuid().ToString("N") + ".pipejob");
                try
                {
                    await using (FileStream output = File.Create(temporary))
                    {
                        await stream.CopyToAsync(output);
                    }

                    ((PipeWorkspace)DataContext).OpenDraft(temporary, Path.GetFileNameWithoutExtension(files[0].Name));
                }
                finally
                {
                    File.Delete(temporary);
                }
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                DialogHelper.ShowMessage(TopLevel.GetTopLevel(this) as Window, error.Message, ProductIdentity.Name);
            }
        }

        private async void PipeSaveDraft_Click(object sender, RoutedEventArgs e)
        {
            if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanSave: true } storage)
            {
                return;
            }

            IStorageFile file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = (string)Resources["PipeSaveDraft"],
                SuggestedFileName = "pipe-draft.pipejob",
                DefaultExtension = "pipejob",
                FileTypeChoices = [new FilePickerFileType((string)Resources["PipeSaveDraft"]) { Patterns = ["*.pipejob"] }]
            });
            if (file == null)
            {
                return;
            }

            string temporary = Path.Combine(Path.GetTempPath(), "steelscam-pipe-" + Guid.NewGuid().ToString("N") + ".pipejob");
            try
            {
                ((PipeWorkspace)DataContext).SaveSelectedDraft(temporary);
                await using FileStream input = File.OpenRead(temporary);
                await using Stream output = await file.OpenWriteAsync();
                if (output.CanSeek)
                {
                    output.SetLength(0);
                }

                await input.CopyToAsync(output);
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                DialogHelper.ShowMessage(TopLevel.GetTopLevel(this) as Window, error.Message, ProductIdentity.Name);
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

        private void NavigateTabs(object sender, KeyEventArgs e)
        {
            if (e.Source is not TabItem || e.KeyModifiers != KeyModifiers.None || ItemCount == 0)
            {
                return;
            }

            int index = e.Key switch
            {
                Key.Left => Math.Max(0, SelectedIndex - 1),
                Key.Right => Math.Min(ItemCount - 1, SelectedIndex + 1),
                Key.Home => 0,
                Key.End => ItemCount - 1,
                _ => -1
            };
            if (index < 0)
            {
                return;
            }

            SelectedIndex = index;
            ContainerFromIndex(index)?.Focus(NavigationMethod.Directional);
            e.Handled = true;
        }
    }
}
