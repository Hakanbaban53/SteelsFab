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
                SuggestedFileName = "pipe-draft.pipejob",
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

            int index = e.Key switch
            {
                Key.Left => Math.Max(0, SelectedIndex - 1),
                Key.Right => Math.Min(ItemCount - 1, SelectedIndex + 1),
                Key.Home => 0,
                Key.End => ItemCount - 1,
                Key.None
                    or Key.Cancel
                    or Key.Back
                    or Key.Tab
                    or Key.LineFeed
                    or Key.Clear
                    or Key.Return
                    or Key.Pause
                    or Key.CapsLock
                    or Key.HangulMode
                    or Key.JunjaMode
                    or Key.FinalMode
                    or Key.KanjiMode
                    or Key.Escape
                    or Key.ImeConvert
                    or Key.ImeNonConvert
                    or Key.ImeAccept
                    or Key.ImeModeChange
                    or Key.Space
                    or Key.PageUp
                    or Key.PageDown
                    or Key.Up
                    or Key.Down
                    or Key.Select
                    or Key.Print
                    or Key.Execute
                    or Key.Snapshot
                    or Key.Insert
                    or Key.Delete
                    or Key.Help
                    or Key.D0
                    or Key.D1
                    or Key.D2
                    or Key.D3
                    or Key.D4
                    or Key.D5
                    or Key.D6
                    or Key.D7
                    or Key.D8
                    or Key.D9
                    or Key.A
                    or Key.B
                    or Key.C
                    or Key.D
                    or Key.E
                    or Key.F
                    or Key.G
                    or Key.H
                    or Key.I
                    or Key.J
                    or Key.K
                    or Key.L
                    or Key.M
                    or Key.N
                    or Key.O
                    or Key.P
                    or Key.Q
                    or Key.R
                    or Key.S
                    or Key.T
                    or Key.U
                    or Key.V
                    or Key.W
                    or Key.X
                    or Key.Y
                    or Key.Z
                    or Key.LWin
                    or Key.RWin
                    or Key.Apps
                    or Key.Sleep
                    or Key.NumPad0
                    or Key.NumPad1
                    or Key.NumPad2
                    or Key.NumPad3
                    or Key.NumPad4
                    or Key.NumPad5
                    or Key.NumPad6
                    or Key.NumPad7
                    or Key.NumPad8
                    or Key.NumPad9
                    or Key.Multiply
                    or Key.Add
                    or Key.Separator
                    or Key.Subtract
                    or Key.Decimal
                    or Key.Divide
                    or Key.F1
                    or Key.F2
                    or Key.F3
                    or Key.F4
                    or Key.F5
                    or Key.F6
                    or Key.F7
                    or Key.F8
                    or Key.F9
                    or Key.F10
                    or Key.F11
                    or Key.F12
                    or Key.F13
                    or Key.F14
                    or Key.F15
                    or Key.F16
                    or Key.F17
                    or Key.F18
                    or Key.F19
                    or Key.F20
                    or Key.F21
                    or Key.F22
                    or Key.F23
                    or Key.F24
                    or Key.NumLock
                    or Key.Scroll
                    or Key.LeftShift
                    or Key.RightShift
                    or Key.LeftCtrl
                    or Key.RightCtrl
                    or Key.LeftAlt
                    or Key.RightAlt
                    or Key.BrowserBack
                    or Key.BrowserForward
                    or Key.BrowserRefresh
                    or Key.BrowserStop
                    or Key.BrowserSearch
                    or Key.BrowserFavorites
                    or Key.BrowserHome
                    or Key.VolumeMute
                    or Key.VolumeDown
                    or Key.VolumeUp
                    or Key.MediaNextTrack
                    or Key.MediaPreviousTrack
                    or Key.MediaStop
                    or Key.MediaPlayPause
                    or Key.LaunchMail
                    or Key.SelectMedia
                    or Key.LaunchApplication1
                    or Key.LaunchApplication2
                    or Key.OemSemicolon
                    or Key.OemPlus
                    or Key.OemComma
                    or Key.OemMinus
                    or Key.OemPeriod
                    or Key.OemQuestion
                    or Key.OemTilde
                    or Key.AbntC1
                    or Key.AbntC2
                    or Key.OemOpenBrackets
                    or Key.OemPipe
                    or Key.OemCloseBrackets
                    or Key.OemQuotes
                    or Key.Oem8
                    or Key.OemBackslash
                    or Key.ImeProcessed
                    or Key.System
                    or Key.OemAttn
                    or Key.OemFinish
                    or Key.DbeHiragana
                    or Key.DbeSbcsChar
                    or Key.DbeDbcsChar
                    or Key.OemBackTab
                    or Key.DbeNoRoman
                    or Key.CrSel
                    or Key.ExSel
                    or Key.EraseEof
                    or Key.Play
                    or Key.DbeNoCodeInput
                    or Key.NoName
                    or Key.DbeEnterDialogConversionMode
                    or Key.OemClear
                    or Key.DeadCharProcessed
                    or Key.FnLeftArrow
                    or Key.FnRightArrow
                    or Key.FnUpArrow
                    or Key.FnDownArrow
                    or Key.MediaHome
                    or Key.MediaChannelList
                    or Key.MediaChannelRaise
                    or Key.MediaChannelLower
                    or Key.MediaRecord
                    or Key.MediaRed
                    or Key.MediaGreen
                    or Key.MediaYellow
                    or Key.MediaBlue
                    or Key.MediaMenu
                    or Key.MediaMore
                    or Key.MediaOption
                    or Key.MediaInfo
                    or Key.MediaSearch
                    or Key.MediaSubtitle
                    or Key.MediaTvGuide
                    or Key.MediaPreviousChannel => -1,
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
