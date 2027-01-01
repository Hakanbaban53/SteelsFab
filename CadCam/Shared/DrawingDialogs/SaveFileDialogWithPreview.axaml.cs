using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.Localization;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.Data;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal sealed partial class SaveFileDialogWithPreview : Window, IDisposable
    {
        private readonly Dictionary<CommonEnums.FileExtension, string> fileNames = [];
        private UcDesktopFolderBrowser? fileBrowser;
        private string? stockDirectory;
        private bool isBlankSheet;
        private string? initialDirectory;
        private string? mFilePath;
        private bool accepted;
        private SheetInfo? previewSheet;
        private Configuration? previewConfiguration;
        private bool previewRotated;

        public Func<SaveFileDialogWithPreview, bool>? FuncCustomConfirmSave { get; set; }
        public bool IsExecuteDefaultConfirmSave { get; set; } = true;
        internal bool SelectPathOnly { get; init; }
        public bool ExportEssiOnly { get; private set; }
        public CommonEnums.EApplicationMode ApplicationMode { get; }
        private Dictionary<CommonEnums.FileExtension, string> FileFilter { get; }

        public string FileName
        {
            get => txtFileName.Text ?? string.Empty;
            set => txtFileName.Text = value;
        }

        public string? InitialDirectory
        {
            get => initialDirectory;
            set
            {
                if (Directory.Exists(value))
                {
                    initialDirectory = value;
                }
            }
        }

        public SaveFileDialogWithPreview() : this(CommonEnums.EApplicationMode.CAD, CommonEnums.FileExtension.DXF)
        {
        }

        public SaveFileDialogWithPreview(CommonEnums.EApplicationMode applicationMode, params CommonEnums.FileExtension[] fileExtension)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyDialogResources(this, "savefiledialogwithpreview");
            Resources["NoDataFound"] = LocalizedText.Get("Wpf.ucdesktopfolderbrowser.NoDataFound");
            txtFileName.TextChanged += (_, _) => UpdateSaveAvailability();
            AppTheme.Changed += ThemeChanged;
            Closed += (_, _) => AppTheme.Changed -= ThemeChanged;
            ApplicationMode = applicationMode;
            FileFilter = FileManager.GetFilters(fileExtension) ?? throw new UnreachableException("FileFilter has no value.");
            if (FileFilter.ContainsKey(CommonEnums.FileExtension.ESSIPDF))
            {
                FileFilter[CommonEnums.FileExtension.ESSIPDF] = "ESSI + PDF (*.MPG, *.PDF)";
            }
            if (FileFilter.ContainsKey(CommonEnums.FileExtension.ESSI))
            {
                FileFilter[CommonEnums.FileExtension.ESSI] = "ESSI (*.MPG)";
            }
            SetInitialDirectory();
        }

        internal CommonEnums.FileExtension? SelectedFormat { get; private set; }

        public string GetFilePath()
        {
            return mFilePath ?? throw new UnreachableException("mFilePath has no value.");
        }

        internal void SetConfirmedFilePath(string path)
        {
            mFilePath = path;
        }

        internal bool ShowForSave(Window? owner = null)
        {
            DialogHelper.ShowAvaloniaDialog(owner, this);
            return accepted;
        }

        internal void SetOutputPreview(SheetInfo sheet, string? sheetSize = null)
        {
            SetOutputPreview(sheet, Configuration.GetConfiguration(), false, sheetSize);
        }

        internal void SetOutputPreview(CamCanvas canvas)
        {
            Configuration settings = canvas.ConfigurationSettings;
            SetOutputPreview(SheetHelper.GetSheetForPreview(canvas, canvas.CanvasRect.Size), settings,
                settings.SheetPosition == CommonEnums.SheetPosition.Type2, null);
        }

        private void SetOutputPreview(SheetInfo sheet, Configuration settings, bool rotated, string? sheetSize)
        {
            previewSheet = sheet;
            previewConfiguration = settings;
            previewRotated = rotated;
            outputPreviewPanel.IsVisible = true;
            UpdateLayout(ClientSize);
            outputPreviewSize.Text = sheetSize;
            outputPreviewSize.IsVisible = !string.IsNullOrEmpty(sheetSize);
        }

        internal void SetStockDestination(string directory, bool blankSheet)
        {
            stockDirectory = directory ?? string.Empty;
            isBlankSheet = blankSheet;
        }

        public void Dispose()
        {
            if (IsVisible)
            {
                Close();
            }

            AppTheme.Changed -= ThemeChanged;
            if (fileBrowser != null)
            {
                fileBrowser.SelectedItemChanged -= RefreshFileList;
                fileBrowser.OnFileExplorerSelectionChanged -= OnFileExplorerSelectionChanged;
                fileBrowser.CancelRequested -= Close;
                fileBrowser.Dispose();
                fileBrowserHost.Content = null;
                fileBrowser = null;
            }
            SetPreviewBitmap(null);
        }

        private void SaveDialog_Loaded(object sender, RoutedEventArgs e)
        {
            if (SelectedFormat.HasValue)
            {
                return;
            }
            if (UsesStockLibrary(CommonEnums.FileExtension.CCA) && FileFilter.ContainsKey(CommonEnums.FileExtension.CCA))
            {
                FileFilter[CommonEnums.FileExtension.CCA] = ResourceText("NestingSaveFileType");
                nestingDestination.Text = stockDirectory;
                if (isBlankSheet)
                {
                    nestingDescription.Text = ResourceText("BlankSheetSaveDescription");
                }
            }
            cmbFileTypes.ItemsSource = FileFilter;
            cmbFileTypes.IsVisible = FileFilter.Count != 1;
            singleFileType.IsVisible = !cmbFileTypes.IsVisible;
            if (FileFilter.Count == 1)
            {
                singleFileType.Text = FileFilter.Values.First();
            }

            CommonEnums.FileExtension preferredFormat = Configuration.GetConfiguration().DefaultSaveFileTypeExtension;
            KeyValuePair<CommonEnums.FileExtension, string> initialFormat = !SelectPathOnly && FileFilter.TryGetValue(preferredFormat, out string? label)
                ? new KeyValuePair<CommonEnums.FileExtension, string>(preferredFormat, label)
                : FileFilter.FirstOrDefault();
            cmbFileTypes.SelectedItem = initialFormat;
            if (!SelectPathOnly && SelectedFormat is CommonEnums.FileExtension format && !UsesStockLibrary(format))
            {
                SetInitialFilePostFix();
            }
        }

        private void SaveDialog_ContentRendered(object sender, EventArgs e)
        {
            _ = txtFileName.Focus();
            txtFileName.SelectAll();
        }

        private void SaveDialog_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateLayout(e.NewSize);
        }

        private void UpdateLayout(Size size)
        {
            bool compact = size.Width < 660;
            bool hasPreview = outputPreviewPanel.IsVisible;
            bool scrollPreview = hasPreview && compact && size.Height < 440;
            previewScroll.VerticalScrollBarVisibility = scrollPreview ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
            previewLayout.Height = scrollPreview ? 320 : double.NaN;
            GridLength previewSize = new(0.55, GridUnitType.Star);
            previewLayout.ColumnDefinitions[1].Width = hasPreview && !compact ? previewSize : new GridLength(0);
            previewLayout.RowDefinitions[1].Height = hasPreview && compact ? previewSize : new GridLength(0);
            Grid.SetColumn(outputPreviewPanel, compact ? 0 : 1);
            Grid.SetRow(outputPreviewPanel, compact ? 1 : 0);
            outputPreviewPanel.Margin = compact ? new Thickness(0, 8, 0, 0) : new Thickness(10, 0, 0, 0);

            Grid.SetColumn(saveActions, compact ? 0 : 2);
            Grid.SetColumnSpan(saveActions, compact ? 2 : 1);
            Grid.SetRow(saveActions, compact ? 2 : 1);
            saveActions.Margin = compact ? new Thickness(0, 8, 0, 0) : new Thickness(16, 8, 0, 0);
        }

        private void OutputPreview_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RenderOutputPreview();
        }

        private void ThemeChanged(object? sender, EventArgs e)
        {
            RenderOutputPreview();
        }

        private void RenderOutputPreview()
        {
            Size size = outputPreviewViewport.Bounds.Size;
            if (previewSheet == null || previewConfiguration == null || size.Width <= 0 || size.Height <= 0)
            {
                return;
            }

            try
            {
                Vector dpi = new(96 * RenderScaling, 96 * RenderScaling);
                SetPreviewBitmap(CanvasObjectDrawing.RenderSheetPreview(previewSheet, size, dpi, previewConfiguration, previewRotated));
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                SetPreviewBitmap(null);
            }
        }

        private void SetPreviewBitmap(Bitmap? bitmap)
        {
            Bitmap? previous = outputPreview.Source as Bitmap;
            outputPreview.Source = bitmap;
            outputNoData.IsVisible = bitmap == null;
            previous?.Dispose();
        }

        internal string ResourceText(string key)
        {
            return DialogHelper.FindLocalizedResource(this, key) ?? string.Empty;
        }

        private void UpdateSaveAvailability()
        {
            btnSave.IsEnabled = SelectedFormat.HasValue && FileName.Trim().Length > 0;
        }

        private bool UsesStockLibrary(CommonEnums.FileExtension format)
        {
            return format == CommonEnums.FileExtension.CCA && stockDirectory != null;
        }

        private static bool IsCutOutput(CommonEnums.FileExtension format)
        {
            return format is CommonEnums.FileExtension.ESSIPDF or CommonEnums.FileExtension.ESSI
                or CommonEnums.FileExtension.NC or CommonEnums.FileExtension.PDF
                or CommonEnums.FileExtension.GCODE or CommonEnums.FileExtension.XyGCode;
        }

        private static CommonEnums.FileExtension FileNameGroup(CommonEnums.FileExtension format)
        {
            return IsCutOutput(format) ? CommonEnums.FileExtension.ESSI : format == CommonEnums.FileExtension.CCA
                ? CommonEnums.FileExtension.CCA : CommonEnums.FileExtension.DXF;
        }

        private void OnFileTypesSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFileTypes.SelectedItem is not KeyValuePair<CommonEnums.FileExtension, string> item)
            {
                return;
            }
            if (SelectedFormat is CommonEnums.FileExtension previousFormat)
            {
                fileNames[FileNameGroup(previousFormat)] = FileName;
            }
            else
            {
                string initialName = FileManager.GetFileNameWithoutExtension(FileName);
                fileNames[CommonEnums.FileExtension.DXF] = initialName;
                fileNames[CommonEnums.FileExtension.ESSI] = initialName;
                fileNames[CommonEnums.FileExtension.CCA] = string.IsNullOrWhiteSpace(initialName) && stockDirectory != null
                    ? ResourceText("NestingDefaultName") : initialName;
            }
            SelectedFormat = item.Key;
            ExportEssiOnly = item.Key is CommonEnums.FileExtension.ESSI or CommonEnums.FileExtension.NC;
            bool saveToStock = UsesStockLibrary(item.Key);
            nestingPanel.IsVisible = saveToStock;
            fileBrowserHost.IsVisible = !saveToStock;
            Title = ResourceText(saveToStock ? "NestingSaveTitle" : "TitleSave");
            fileNameLabel.Content = ResourceText(saveToStock ? "NestingStockName" : "FileName");
            FileName = fileNames[FileNameGroup(item.Key)];
            UpdateSaveAvailability();
            _ = txtFileName.Focus();
            if (!saveToStock)
            {
                EnsureFileBrowser();
                RefreshFileList();
            }
        }

        private void EnsureFileBrowser()
        {
            if (fileBrowser != null)
            {
                return;
            }
            fileBrowser = new UcDesktopFolderBrowser { ShowPreview = false, AllowFolderOperations = true };
            fileBrowser.CancelRequested += Close;
            fileBrowserHost.Content = fileBrowser;
            fileBrowser.SetSelectedFilePath(Directory.Exists(initialDirectory) ? initialDirectory
                : ApplicationPaths.DefaultUserDirectory());
            fileBrowser.SelectedItemChanged += RefreshFileList;
            fileBrowser.OnFileExplorerSelectionChanged += OnFileExplorerSelectionChanged;
        }

        private void RefreshFileList(object? sender = null, EventArgs? e = null)
        {
            if (SelectedFormat is CommonEnums.FileExtension format && !UsesStockLibrary(format))
            {
                (fileBrowser ?? throw new UnreachableException("fileBrowser has no value.")).FileExplorer.BindFiles(fileBrowser.SelectedImagePath, FileManager.GetSearchPattern(format));
            }
        }

        public void OnFileExplorerSelectionChanged()
        {
            if (!string.IsNullOrEmpty((fileBrowser ?? throw new UnreachableException("fileBrowser has no value.")).FileExplorer.SelectedFilePath))
            {
                string fileName = Path.GetFileName(fileBrowser.FileExplorer.SelectedFilePath);
                if (!string.IsNullOrEmpty(fileName))
                {
                    FileName = fileName;
                    _ = txtFileName.Focus();
                }
            }
        }

        private void OnSaveClick(object sender, RoutedEventArgs e)
        {
            string fileName = FileName.Trim();
            if (fileName.Length == 0)
            {
                return;
            }
            if (fileName is "." or ".." || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                _ = DialogHelper.ShowMessage(this, ResourceText("InvalidSaveFileName"), Title,
                    MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                _ = txtFileName.Focus();
                return;
            }
            if (SelectedFormat is not CommonEnums.FileExtension format)
            {
                return;
            }
            bool saveToStock = UsesStockLibrary(format);
            string directory = string.Empty;
            if (!saveToStock && !(fileBrowser ?? throw new UnreachableException("fileBrowser has no value.")).TryGetCurrentDirectory(out directory))
            {
                return;
            }
            string extension = FileManager.GetFileExtension(format).Trim();
            if (!string.Equals(Path.GetExtension(fileName), extension, StringComparison.OrdinalIgnoreCase))
            {
                fileName += extension;
            }
            mFilePath = Path.Combine(directory, fileName);
            if (format == CommonEnums.FileExtension.DXF)
            {
                mFilePath = FileManager.GetDxfPath(mFilePath);
            }
            if (saveToStock || ConfirmSave())
            {
                // The XY preview has no torch commands, so it never becomes the default.
                if (!SelectPathOnly && format != CommonEnums.FileExtension.XyGCode)
                {
                    Configuration configuration = Configuration.GetConfiguration();
                    configuration.DefaultSaveFileTypeExtension = format;
                    Configuration.Save(configuration);
                    Configuration.ReadAndUpdateLastJobConfig();
                }
                accepted = true;
                Close();
            }
        }

        private bool ConfirmSave()
        {
            if (IsExecuteDefaultConfirmSave)
            {
                bool pathOnly = SelectPathOnly || SelectedFormat is CommonEnums.FileExtension.XyGCode
                    or CommonEnums.FileExtension.GCODE or CommonEnums.FileExtension.NC;
                if (string.IsNullOrEmpty(mFilePath))
                {
                    return true;
                }
                if (!File.Exists(mFilePath))
                {
                    return pathOnly || TryCreateFile(mFilePath);
                }
                string fileName = Path.GetFileName(mFilePath);
                string message = $"{fileName} {ResourceText("FileAlreadyExists")}{Environment.NewLine}{ResourceText("DoYouWantToReplaceIt")}";
                MessageBoxResult dialogResult = DialogHelper.ShowMessage(this, message, ResourceText("ConfirmSave"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, noIsCancel: true);
                return dialogResult == MessageBoxResult.Yes && (pathOnly || TryCreateFile(mFilePath));
            }
            return FuncCustomConfirmSave != null && FuncCustomConfirmSave(this);
        }

        private bool TryCreateFile(string mFilePath)
        {
            try
            {
                using StreamWriter streamWriter = new(new FileStream(mFilePath, FileMode.Create, FileAccess.Write));
                streamWriter.Close();
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                _ = DialogHelper.ShowMessage(this, string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", mFilePath, Environment.NewLine, ResourceText("UnauthorizedAccessException")), ResourceText("ConfirmSave"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
            return false;
        }

        private void SetInitialDirectory()
        {
            Configuration configuration = Configuration.GetConfiguration();
            if (ApplicationMode == CommonEnums.EApplicationMode.CAD)
            {
                initialDirectory = configuration.OpenFileDialogFolderPath;
            }
            else if (ApplicationMode == CommonEnums.EApplicationMode.CAM)
            {
                initialDirectory = configuration.ExportDirectoryPath;
            }
            DataContext = this;
        }

        public void SetInitialFilePostFix()
        {
            Configuration configuration = Configuration.GetConfiguration();
            if ((ApplicationMode == CommonEnums.EApplicationMode.CAM || ApplicationMode == CommonEnums.EApplicationMode.PipeCam) && configuration != null && configuration.PdfExportSettings.IsAddNumberCounterForFileName && !configuration.PdfExportSettings.IsExcludeFirstFileFromCounting && !FileName.EndsWith(configuration.PdfExportSettings.FileCounterV7.ToString(CultureInfo.CurrentCulture), StringComparison.Ordinal))
            {
                FileName = $"{txtFileName.Text}{configuration.PdfExportSettings.FileCounterV7}";
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
