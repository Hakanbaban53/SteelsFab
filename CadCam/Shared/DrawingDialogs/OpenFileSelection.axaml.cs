using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.DrawingDialogs;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class OpenFileSelection : UserControl, IDisposable
    {
        private sealed record FileTypeOption(string Value, string Pattern, bool IsStock = false, bool IsImage = false);

        private readonly CamCanvas? wpfcamCanvas_0;
        private readonly UcDesktopFolderBrowser wPFExplorerTree1;
        private UcSheetStockHolding? ucSheetStockHolding_0;
        private bool closing;
        private readonly bool fileSystemOnly;
        private string? selectedDocument;
        internal event Action? Finished;

        public List<string> SelectedFiles { get; } = [];
        public int MaterialThicknessId { get; set; }
        public List<SheetStockDetails>? SelectedSSHFilesStockInfo { get; private set; }

        public OpenFileSelection() : this(null, false, CommonEnums.FileExtension.DXF)
        {
        }

        internal OpenFileSelection(CamCanvas? canvas, bool fileSystemOnly, params CommonEnums.FileExtension[] extensions)
        {
            this.fileSystemOnly = fileSystemOnly;
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "openfiledialogwithpreview");
            wPFExplorerTree1 = new UcDesktopFolderBrowser
            {
                ShowLegacySheetPreview = extensions.Contains(CommonEnums.FileExtension.CCA) &&
                    extensions.Contains(CommonEnums.FileExtension.LegacyCca)
            };
            fileExplorerHost.Child = wPFExplorerTree1;
            wPFExplorerTree1.CancelRequested += CancelSelection;
            wpfcamCanvas_0 = canvas;
            List<FileTypeOption> filters = [.. (FileManager.GetFilters(extensions) ?? throw new UnreachableException("extensions has no value.")).Select(option => new FileTypeOption(option.Value,
                FileManager.GetSearchPattern(option.Key), canvas != null && !fileSystemOnly && option.Key == CommonEnums.FileExtension.CCA,
                option.Key == CommonEnums.FileExtension.IMAGE))];
            if (fileSystemOnly && filters.Count > 1)
            {
                filters.Insert(0, new FileTypeOption(LocalizedText.GetRequired("FileDialog.SupportedFiles"),
                    string.Join("|", filters.Select(option => option.Pattern))));
            }

            cmbFileTypes.ItemsSource = filters;
            cmbFileTypes.SelectedIndex = 0;
            wPFExplorerTree1.SelectedItemChanged += RefreshFileList;
            wPFExplorerTree1.FileExplorer.OnFileDoubleClick += ActivateSelection;
            wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected += ActivateSelection;
        }

        internal void OpenDirectory(string? directory, bool allowMultiple)
        {
            if (fileSystemOnly)
            {
                wPFExplorerTree1.SetSelectionMode(allowMultiple ? SelectionMode.Multiple : SelectionMode.Single);
                wPFExplorerTree1.OpenPath = OpenTypedFile;
            }
            wPFExplorerTree1.SetSelectedFilePath(directory ?? Configuration.GetConfiguration().OpenFileDialogFolderPath);
        }

        internal void PreviewDocument(string path)
        {
            selectedDocument = path;
            fileTypeLabel.IsVisible = cmbFileTypes.IsVisible = false;
            Classes.Add("touch");
            wPFExplorerTree1.PreviewDocument(path);
        }

        internal void FocusCancel()
        {
            _ = btnCancel.Focus();
        }

        private async void OnOpenClick(object sender, RoutedEventArgs e)
        {
            await ConfirmSelection().ConfigureAwait(true);
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            CancelSelection();
        }

        private void CancelSelection()
        {
            SelectedFiles.Clear();
            Finished?.Invoke();
        }

        private void RefreshFileList(object? sender = null, EventArgs? e = null)
        {
            if (cmbFileTypes.SelectedItem is FileTypeOption { IsStock: false } item)
            {
                wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, item.Pattern);
            }
        }

        private async void ActivateSelection()
        {
            await ConfirmSelection().ConfigureAwait(true);
        }

        private bool OpenTypedFile(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            if (!Path.IsPathRooted(path))
            {
                path = Path.Combine(wPFExplorerTree1.SelectedImagePath ?? string.Empty, path);
            }

            if (!File.Exists(path))
            {
                return false;
            }

            string extension = Path.GetExtension(path);
            if (cmbFileTypes.SelectedItem is not FileTypeOption item || !item.Pattern.Split('|')
                .Any(pattern => string.Equals(pattern.TrimStart('*'), extension, StringComparison.OrdinalIgnoreCase)))
            {
                Window? owner = TopLevel.GetTopLevel(this) as Window;
                _ = DialogHelper.ShowMessage(owner, CommonFunction.GetUIMessage("INVALID_OPERATION"), owner?.Title,
                    MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                return true;
            }
            path = Path.GetFullPath(path);
            AcceptSelection([path], Path.GetDirectoryName(path));
            return true;
        }

        private async Task ConfirmSelection()
        {
            if (closing || cmbFileTypes.SelectedItem is not FileTypeOption item)
            {
                return;
            }

            if (selectedDocument != null)
            {
                await wPFExplorerTree1.PreviewCompletion.ConfigureAwait(true);
                if (!closing)
                {
                    AcceptSelection([selectedDocument], null);
                }

                return;
            }

            List<string>? selection;
            if (item.IsStock)
            {
                selection = ucSheetStockHolding_0?.GetSelectedSheets();
                if (selection == null)
                {
                    return;
                }

                SelectedSSHFilesStockInfo = (ucSheetStockHolding_0 ?? throw new UnreachableException("ucSheetStockHolding_0 has no value.")).SelectedSheetStockList;
                MaterialThicknessId = ucSheetStockHolding_0.GetMaterialThicknessId();
            }
            else
            {
                selection = wPFExplorerTree1.FileExplorer.SelectedFilePaths;
                if (selection == null || selection.Count == 0)
                {
                    return;
                }

                if (!fileSystemOnly)
                {
                    Task preview = wPFExplorerTree1.PreviewCompletion;
                    await preview.ConfigureAwait(true);
                    if (closing || !Equals(cmbFileTypes.SelectedItem, item) || preview != wPFExplorerTree1.PreviewCompletion
                        || (!item.IsImage && !wPFExplorerTree1.PreviewHasDrawing))
                    {
                        return;
                    }
                }
            }

            AcceptSelection(selection, wPFExplorerTree1.SelectedImagePath);
        }

        private void AcceptSelection(List<string> selection, string? directory)
        {
            foreach (string path in selection)
            {
                if (File.Exists(path) && !SelectedFiles.Contains(path))
                {
                    SelectedFiles.Add(path);
                }
            }
            if (SelectedFiles.Count > 0 && directory != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                configuration.OpenFileDialogFolderPath = directory;
                Configuration.Save(configuration);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            Finished?.Invoke();
        }

        private void OnFileTypesSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFileTypes.SelectedItem is not FileTypeOption item)
            {
                return;
            }

            bool showStock = item.IsStock;
            fileExplorerHost.IsVisible = !showStock;
            spContainer.IsVisible = showStock;
            if (showStock)
            {
                if (wpfcamCanvas_0 is not { } canvas)
                {
                    return;
                }

                if (ucSheetStockHolding_0 == null)
                {
                    ucSheetStockHolding_0 = new UcSheetStockHolding(canvas);
                    spContainer.Content = ucSheetStockHolding_0;
                }
            }
            else
            {
                RefreshFileList();
            }
        }

        private void OpenDialog_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!e.WidthChanged)
            {
                return;
            }

            const double footerWidth = 480;
            bool compact = e.NewSize.Width < footerWidth;
            Grid.SetRow(openActions, compact ? 1 : 0);
            Grid.SetColumn(openActions, compact ? 0 : 2);
            Grid.SetColumnSpan(openActions, compact ? 3 : 1);
            openActions.Margin = compact ? new Thickness(0, 6, 0, 0) : default;
        }

        internal void Stop()
        {
            closing = true;
            AppTheme.Changed -= ThemeChanged;
            wPFExplorerTree1.CancelTask();
        }

        internal void Start()
        {
            AppTheme.Changed += ThemeChanged;
        }

        private void ThemeChanged(object? sender, EventArgs e)
        {
            ucSheetStockHolding_0?.RenderPreview();
        }

        public void Dispose()
        {
            Stop();
            ucSheetStockHolding_0?.Dispose();
            wPFExplorerTree1.CancelRequested -= CancelSelection;
            wPFExplorerTree1.OpenPath = null;
            wPFExplorerTree1.SelectedItemChanged -= RefreshFileList;
            wPFExplorerTree1.FileExplorer.OnFileDoubleClick -= ActivateSelection;
            wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected -= ActivateSelection;
            wPFExplorerTree1.Dispose();
        }
    }
}
