using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Localization;
using Format = SteelsFab.CadCam.Shared.Core.CommonEnums.FileExtension;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>
    /// The CAM export button. It exports in the remembered format, and its arrow changes that format and the target folder.
    /// </summary>
    internal partial class CamExportButton : UserControl
    {
        private static readonly (Format Format, string Name, string? Note, bool Warns)[] Formats =
        [
            (Format.ESSI, "Cam.ExportEssi", "Cam.ExportMachineProgram", false),
            (Format.ESSIPDF, "Cam.ExportEssiPdf", "Cam.ExportEssiPdfNote", false),
            (Format.NC, "Cam.ExportAjanNc", "Cam.ExportTorchCommands", false),
            (Format.GCODE, "Cam.ExportAjanCam", "Cam.ExportTorchCommands", false),
            (Format.XyGCode, "Cam.ExportPreview", "Cam.ExportPreviewWarning", true),
            (Format.PDF, "Cam.ExportPdf", null, false),
            (Format.EXCEL, "Cam.ExportExcel", null, false),
            (Format.DXF, "Cam.ExportDxf", null, false),
            (Format.LXD, "Cam.ExportLxd", null, false)
        ];

        private bool exportAfterPick;

        public CamExportButton()
        {
            InitializeComponent();
            Flyout options = (Flyout)Pick.Flyout!;
            options.Opening += (_, _) => FillOptions();
            options.Closed += (_, _) => exportAfterPick = false;
            Refresh();
        }

        internal event Action<Format>? ExportRequested;

        /// <summary>Whether there is anything to export. The format can be chosen either way.</summary>
        internal bool CanExport
        {
            set => Main.IsEnabled = value;
        }

        /// <summary>Updates the captions from the settings and the interface language.</summary>
        internal void Refresh()
        {
            string export = LocalizedText.GetRequired("Cam.Export");
            Format? format = Configuration.GetConfiguration().LastExportFormat;
            Caption.Text = format is { } chosen ? $"{export} · {FileManager.GetFileExtension(chosen)[1..]}" : export;
            AutomationProperties.SetName(Main, Caption.Text);
            AutomationProperties.SetName(Pick, LocalizedText.GetRequired("Cam.ExportOptions"));
            ToolTip.SetTip(Pick, LocalizedText.GetRequired("Cam.ExportOptions"));
        }

        /// <summary>Exports in the remembered format, or asks for one first.</summary>
        internal void Export()
        {
            if (Configuration.GetConfiguration().LastExportFormat is { } format)
            {
                ExportRequested?.Invoke(format);
                return;
            }

            Pick.Flyout!.ShowAt(Pick);
            exportAfterPick = true;
        }

        private void Main_Click(object? sender, RoutedEventArgs e)
        {
            Export();
        }

        private void FillOptions()
        {
            Configuration configuration = Configuration.GetConfiguration();
            Options.Children.Clear();
            Options.Children.Add(Note(LocalizedText.GetRequired("Cam.ExportRemembered")));
            foreach ((Format format, string name, string? note, bool warns) in Formats)
            {
                StackPanel content = new() { Children = { new TextBlock { Text = LocalizedText.GetRequired(name), TextWrapping = TextWrapping.Wrap } } };
                if (note != null)
                {
                    content.Children.Add(Note(LocalizedText.GetRequired(note), warns));
                }

                RadioButton choice = new()
                {
                    Classes = { "export-format" },
                    Content = content,
                    IsChecked = configuration.LastExportFormat == format
                };
                choice.Click += (_, _) => Choose(format);
                Options.Children.Add(choice);
            }

            // Without a window, the system asks for the folder at every export.
            FolderRow.Content = TopLevel.GetTopLevel(this) is Window ? CreateFolderRow(configuration) : null;
        }

        private DockPanel CreateFolderRow(Configuration configuration)
        {
            TextBlock folder = Note(configuration.ExportDirectoryPath);
            folder.TextWrapping = TextWrapping.NoWrap;
            folder.TextTrimming = TextTrimming.PrefixCharacterEllipsis;
            ToolTip.SetTip(folder, configuration.ExportDirectoryPath);
            Button change = new() { Classes = { "pill" }, Content = LocalizedText.GetRequired("Cam.ExportFolderChange") };
            change.Click += async (_, _) => await ChooseFolder().ConfigureAwait(true);
            DockPanel.SetDock(change, Dock.Right);
            return new DockPanel
            {
                Margin = new Thickness(8, 8, 0, 0),
                Children =
                {
                    change,
                    new StackPanel
                    {
                        VerticalAlignment = VerticalAlignment.Center,
                        Children = { new TextBlock { Text = LocalizedText.GetRequired("Cam.ExportFolder") }, folder }
                    }
                }
            };
        }

        private static TextBlock Note(string text, bool warns = false)
        {
            TextBlock note = new() { Text = text, FontSize = 11, TextWrapping = TextWrapping.Wrap };
            note[!TextBlock.ForegroundProperty] = note.GetResourceObservable(warns ? "ThemeDanger" : "ThemeMuted").ToBinding();
            return note;
        }

        private void Choose(Format format)
        {
            Configuration configuration = Configuration.GetConfiguration();
            configuration.LastExportFormat = format;
            Configuration.Save(configuration);
            Refresh();
            bool export = exportAfterPick;
            Pick.Flyout!.Hide();
            if (export)
            {
                ExportRequested?.Invoke(format);
            }
        }

        private async System.Threading.Tasks.Task ChooseFolder()
        {
            Pick.Flyout!.Hide();
            if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage)
            {
                return;
            }

            IReadOnlyList<IStorageFolder> folders = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = LocalizedText.GetRequired("Cam.ExportFolder"),
                SuggestedStartLocation = await storage.TryGetFolderFromPathAsync(Configuration.GetConfiguration().ExportDirectoryPath)
                    .ConfigureAwait(true)
            }).ConfigureAwait(true);
            if (folders.Count > 0 && folders[0].TryGetLocalPath() is { } path)
            {
                Configuration configuration = Configuration.GetConfiguration();
                configuration.ExportDirectoryPath = path;
                Configuration.Save(configuration);
            }
        }
    }
}
