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

        private void PipePageTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BringPipeTabIntoView();
        }

        private void PipePageTabs_SizeChanged(object sender, SizeChangedEventArgs e)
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

        private void PipeCloseEditor_Click(object sender, RoutedEventArgs e)
        {
            ((PipeWorkspace)DataContext).CloseSelectedPage();
            _ = PipePageTabs.SelectedItem is { } page && PipePageTabs.ContainerFromItem(page) is TabItem selected
                ? selected.Focus()
                : PipeCatalogButton.Focus();
        }

        private void PipeCatalogButton_Click(object sender, RoutedEventArgs e)
        {
            ((PipeWorkspace)DataContext).ShowCatalog();
        }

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
            }).ConfigureAwait(false);
            if (files.Count == 0)
            {
                return;
            }

            try
            {
                await using Stream stream = (await files[0].OpenReadAsync().ConfigureAwait(false)).ConfigureAwait(false).ConfigureAwait(false);
                string temporary = Path.Combine(Path.GetTempPath(), "steelscam-pipe-" + Guid.NewGuid().ToString("N") + ".pipejob");
                try
                {
                    await using (FileStream output = File.Create(temporary).ConfigureAwait(false).ConfigureAwait(false))
                    {
                        await stream.CopyToAsync(output).ConfigureAwait(false);
                    }

                    _ = ((PipeWorkspace)DataContext).OpenDraft(temporary, Path.GetFileNameWithoutExtension(files[0].Name));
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
            }).ConfigureAwait(false);
            if (file == null)
            {
                return;
            }

            string temporary = Path.Combine(Path.GetTempPath(), "steelscam-pipe-" + Guid.NewGuid().ToString("N") + ".pipejob");
            try
            {
                _ = ((PipeWorkspace)DataContext).SaveSelectedDraft(temporary);
                await using FileStream input = File.OpenRead(temporary).ConfigureAwait(false).ConfigureAwait(false);
                await using Stream output = (await file.OpenWriteAsync().ConfigureAwait(false)).ConfigureAwait(false).ConfigureAwait(false);
                if (output.CanSeek)
                {
                    output.SetLength(0);
                }

                await input.CopyToAsync(output).ConfigureAwait(false);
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
                Key.None => throw new NotImplementedException(),
                Key.Cancel => throw new NotImplementedException(),
                Key.Back => throw new NotImplementedException(),
                Key.Tab => throw new NotImplementedException(),
                Key.LineFeed => throw new NotImplementedException(),
                Key.Clear => throw new NotImplementedException(),
                Key.Return => throw new NotImplementedException(),
                Key.Pause => throw new NotImplementedException(),
                Key.CapsLock => throw new NotImplementedException(),
                Key.HangulMode => throw new NotImplementedException(),
                Key.JunjaMode => throw new NotImplementedException(),
                Key.FinalMode => throw new NotImplementedException(),
                Key.KanjiMode => throw new NotImplementedException(),
                Key.Escape => throw new NotImplementedException(),
                Key.ImeConvert => throw new NotImplementedException(),
                Key.ImeNonConvert => throw new NotImplementedException(),
                Key.ImeAccept => throw new NotImplementedException(),
                Key.ImeModeChange => throw new NotImplementedException(),
                Key.Space => throw new NotImplementedException(),
                Key.PageUp => throw new NotImplementedException(),
                Key.PageDown => throw new NotImplementedException(),
                Key.Up => throw new NotImplementedException(),
                Key.Down => throw new NotImplementedException(),
                Key.Select => throw new NotImplementedException(),
                Key.Print => throw new NotImplementedException(),
                Key.Execute => throw new NotImplementedException(),
                Key.Snapshot => throw new NotImplementedException(),
                Key.Insert => throw new NotImplementedException(),
                Key.Delete => throw new NotImplementedException(),
                Key.Help => throw new NotImplementedException(),
                Key.D0 => throw new NotImplementedException(),
                Key.D1 => throw new NotImplementedException(),
                Key.D2 => throw new NotImplementedException(),
                Key.D3 => throw new NotImplementedException(),
                Key.D4 => throw new NotImplementedException(),
                Key.D5 => throw new NotImplementedException(),
                Key.D6 => throw new NotImplementedException(),
                Key.D7 => throw new NotImplementedException(),
                Key.D8 => throw new NotImplementedException(),
                Key.D9 => throw new NotImplementedException(),
                Key.A => throw new NotImplementedException(),
                Key.B => throw new NotImplementedException(),
                Key.C => throw new NotImplementedException(),
                Key.D => throw new NotImplementedException(),
                Key.E => throw new NotImplementedException(),
                Key.F => throw new NotImplementedException(),
                Key.G => throw new NotImplementedException(),
                Key.H => throw new NotImplementedException(),
                Key.I => throw new NotImplementedException(),
                Key.J => throw new NotImplementedException(),
                Key.K => throw new NotImplementedException(),
                Key.L => throw new NotImplementedException(),
                Key.M => throw new NotImplementedException(),
                Key.N => throw new NotImplementedException(),
                Key.O => throw new NotImplementedException(),
                Key.P => throw new NotImplementedException(),
                Key.Q => throw new NotImplementedException(),
                Key.R => throw new NotImplementedException(),
                Key.S => throw new NotImplementedException(),
                Key.T => throw new NotImplementedException(),
                Key.U => throw new NotImplementedException(),
                Key.V => throw new NotImplementedException(),
                Key.W => throw new NotImplementedException(),
                Key.X => throw new NotImplementedException(),
                Key.Y => throw new NotImplementedException(),
                Key.Z => throw new NotImplementedException(),
                Key.LWin => throw new NotImplementedException(),
                Key.RWin => throw new NotImplementedException(),
                Key.Apps => throw new NotImplementedException(),
                Key.Sleep => throw new NotImplementedException(),
                Key.NumPad0 => throw new NotImplementedException(),
                Key.NumPad1 => throw new NotImplementedException(),
                Key.NumPad2 => throw new NotImplementedException(),
                Key.NumPad3 => throw new NotImplementedException(),
                Key.NumPad4 => throw new NotImplementedException(),
                Key.NumPad5 => throw new NotImplementedException(),
                Key.NumPad6 => throw new NotImplementedException(),
                Key.NumPad7 => throw new NotImplementedException(),
                Key.NumPad8 => throw new NotImplementedException(),
                Key.NumPad9 => throw new NotImplementedException(),
                Key.Multiply => throw new NotImplementedException(),
                Key.Add => throw new NotImplementedException(),
                Key.Separator => throw new NotImplementedException(),
                Key.Subtract => throw new NotImplementedException(),
                Key.Decimal => throw new NotImplementedException(),
                Key.Divide => throw new NotImplementedException(),
                Key.F1 => throw new NotImplementedException(),
                Key.F2 => throw new NotImplementedException(),
                Key.F3 => throw new NotImplementedException(),
                Key.F4 => throw new NotImplementedException(),
                Key.F5 => throw new NotImplementedException(),
                Key.F6 => throw new NotImplementedException(),
                Key.F7 => throw new NotImplementedException(),
                Key.F8 => throw new NotImplementedException(),
                Key.F9 => throw new NotImplementedException(),
                Key.F10 => throw new NotImplementedException(),
                Key.F11 => throw new NotImplementedException(),
                Key.F12 => throw new NotImplementedException(),
                Key.F13 => throw new NotImplementedException(),
                Key.F14 => throw new NotImplementedException(),
                Key.F15 => throw new NotImplementedException(),
                Key.F16 => throw new NotImplementedException(),
                Key.F17 => throw new NotImplementedException(),
                Key.F18 => throw new NotImplementedException(),
                Key.F19 => throw new NotImplementedException(),
                Key.F20 => throw new NotImplementedException(),
                Key.F21 => throw new NotImplementedException(),
                Key.F22 => throw new NotImplementedException(),
                Key.F23 => throw new NotImplementedException(),
                Key.F24 => throw new NotImplementedException(),
                Key.NumLock => throw new NotImplementedException(),
                Key.Scroll => throw new NotImplementedException(),
                Key.LeftShift => throw new NotImplementedException(),
                Key.RightShift => throw new NotImplementedException(),
                Key.LeftCtrl => throw new NotImplementedException(),
                Key.RightCtrl => throw new NotImplementedException(),
                Key.LeftAlt => throw new NotImplementedException(),
                Key.RightAlt => throw new NotImplementedException(),
                Key.BrowserBack => throw new NotImplementedException(),
                Key.BrowserForward => throw new NotImplementedException(),
                Key.BrowserRefresh => throw new NotImplementedException(),
                Key.BrowserStop => throw new NotImplementedException(),
                Key.BrowserSearch => throw new NotImplementedException(),
                Key.BrowserFavorites => throw new NotImplementedException(),
                Key.BrowserHome => throw new NotImplementedException(),
                Key.VolumeMute => throw new NotImplementedException(),
                Key.VolumeDown => throw new NotImplementedException(),
                Key.VolumeUp => throw new NotImplementedException(),
                Key.MediaNextTrack => throw new NotImplementedException(),
                Key.MediaPreviousTrack => throw new NotImplementedException(),
                Key.MediaStop => throw new NotImplementedException(),
                Key.MediaPlayPause => throw new NotImplementedException(),
                Key.LaunchMail => throw new NotImplementedException(),
                Key.SelectMedia => throw new NotImplementedException(),
                Key.LaunchApplication1 => throw new NotImplementedException(),
                Key.LaunchApplication2 => throw new NotImplementedException(),
                Key.OemSemicolon => throw new NotImplementedException(),
                Key.OemPlus => throw new NotImplementedException(),
                Key.OemComma => throw new NotImplementedException(),
                Key.OemMinus => throw new NotImplementedException(),
                Key.OemPeriod => throw new NotImplementedException(),
                Key.OemQuestion => throw new NotImplementedException(),
                Key.OemTilde => throw new NotImplementedException(),
                Key.AbntC1 => throw new NotImplementedException(),
                Key.AbntC2 => throw new NotImplementedException(),
                Key.OemOpenBrackets => throw new NotImplementedException(),
                Key.OemPipe => throw new NotImplementedException(),
                Key.OemCloseBrackets => throw new NotImplementedException(),
                Key.OemQuotes => throw new NotImplementedException(),
                Key.Oem8 => throw new NotImplementedException(),
                Key.OemBackslash => throw new NotImplementedException(),
                Key.ImeProcessed => throw new NotImplementedException(),
                Key.System => throw new NotImplementedException(),
                Key.OemAttn => throw new NotImplementedException(),
                Key.OemFinish => throw new NotImplementedException(),
                Key.DbeHiragana => throw new NotImplementedException(),
                Key.DbeSbcsChar => throw new NotImplementedException(),
                Key.DbeDbcsChar => throw new NotImplementedException(),
                Key.OemBackTab => throw new NotImplementedException(),
                Key.DbeNoRoman => throw new NotImplementedException(),
                Key.CrSel => throw new NotImplementedException(),
                Key.ExSel => throw new NotImplementedException(),
                Key.EraseEof => throw new NotImplementedException(),
                Key.Play => throw new NotImplementedException(),
                Key.DbeNoCodeInput => throw new NotImplementedException(),
                Key.NoName => throw new NotImplementedException(),
                Key.DbeEnterDialogConversionMode => throw new NotImplementedException(),
                Key.OemClear => throw new NotImplementedException(),
                Key.DeadCharProcessed => throw new NotImplementedException(),
                Key.FnLeftArrow => throw new NotImplementedException(),
                Key.FnRightArrow => throw new NotImplementedException(),
                Key.FnUpArrow => throw new NotImplementedException(),
                Key.FnDownArrow => throw new NotImplementedException(),
                Key.MediaHome => throw new NotImplementedException(),
                Key.MediaChannelList => throw new NotImplementedException(),
                Key.MediaChannelRaise => throw new NotImplementedException(),
                Key.MediaChannelLower => throw new NotImplementedException(),
                Key.MediaRecord => throw new NotImplementedException(),
                Key.MediaRed => throw new NotImplementedException(),
                Key.MediaGreen => throw new NotImplementedException(),
                Key.MediaYellow => throw new NotImplementedException(),
                Key.MediaBlue => throw new NotImplementedException(),
                Key.MediaMenu => throw new NotImplementedException(),
                Key.MediaMore => throw new NotImplementedException(),
                Key.MediaOption => throw new NotImplementedException(),
                Key.MediaInfo => throw new NotImplementedException(),
                Key.MediaSearch => throw new NotImplementedException(),
                Key.MediaSubtitle => throw new NotImplementedException(),
                Key.MediaTvGuide => throw new NotImplementedException(),
                Key.MediaPreviousChannel => throw new NotImplementedException(),
                _ => -1
            };
            if (index < 0)
            {
                return;
            }

            SelectedIndex = index;
            _ = (ContainerFromIndex(index)?.Focus(NavigationMethod.Directional));
            e.Handled = true;
        }
    }
}
