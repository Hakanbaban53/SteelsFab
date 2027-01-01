using SteelsFab.CadCam.CAM.Canvases;
using System.IO.Compression;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.Localization;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.Data;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal sealed partial class UcSheetStockHolding : UserControl, IDisposable
    {
        private readonly CamCanvas? camCanvas;
        private ObservableCollection<SheetStockDetails> stocks = [];
        private CancellationTokenSource? archiveCancellation;
        private SheetStockDetails? selectedStock;
        private SheetInfo? previewSheet;
        private bool initialized;
        private bool disposed;

        public bool CanDeleteRow { get; set; } = true;
        public bool PreviewSheet { get; set; } = true;
        public List<SheetStockDetails> SelectedSheetStockList { get; private set; } = [];
        internal bool IsBusy => busyIndicator.IsVisible;

        public UcSheetStockHolding() : this(null)
        {
        }

        // The grid finds these properties by name to edit and sort. Native AOT removes them unless they are listed here.
        [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(SheetStockDetails))]
        public UcSheetStockHolding(CamCanvas? canvas)
        {
            camCanvas = canvas;
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucsheetstockholding");
            Resources["NoDataFound"] = LocalizedText.Get("Wpf.ucdesktopfolderbrowser.NoDataFound");
            string[] headers = ["Name", "Material", "MaterialType", "Thickness", "Dimension", "Quantity", "Remnant"];
            for (int i = 0; i < headers.Length; i++)
            {
                dgSheetStock.Columns[i + 1].Header = ResourceText(headers[i]);
            }
        }

        private string ResourceText(string key)
        {
            return (string?)Resources[key] ?? string.Empty;
        }

        public List<string>? GetSelectedSheets()
        {
            if (dgSheetStock.SelectedItem is not SheetStockDetails selected || IsBusy)
            {
                return null;
            }

            selectedStock = selected;
            SelectedSheetStockList = [.. dgSheetStock.SelectedItems.OfType<SheetStockDetails>()];
            string directory = ApplicationExtensions.SheetStockHoldingDirectory();
            return [.. SelectedSheetStockList.Select(sheet => Path.Combine(directory, Path.GetFileName(sheet.RequireSheetFilePath())))];
        }

        public int GetMaterialThicknessId()
        {
            return selectedStock?.MaterialThicknessId ?? -1;
        }

        private async Task LoadStockListAsync()
        {
            SetBusy(LocalizedText.Get("Common.PleaseWait"));
            List<string> unreadable = [];
            try
            {
                List<SheetStockDetails> list = await Task.Run(() => ReadStockList(unreadable)).ConfigureAwait(true);
                if (disposed)
                {
                    return;
                }

                stocks = new ObservableCollection<SheetStockDetails>(list);
                dgSheetStock.ItemsSource = stocks;
                dgSheetStock.SelectedIndex = list.Count == 0 ? -1 : 0;
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
            }
            finally
            {
                if (!disposed)
                {
                    ResetBusy();
                }
            }
            if (unreadable.Count > 0 && !disposed)
            {
                _ = ShowMessage(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Drawing.NestingOpenFailed"), string.Join(", ", unreadable)),
                    ResourceText("SheetStockHolding"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
            }
        }

        private async void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            dgSheetStock.Columns[0].IsVisible = CanDeleteRow;
            gbPreview.IsVisible = PreviewSheet;
            btnImport.IsVisible = btnExport.IsVisible = PreviewSheet;
            await LoadStockListAsync().ConfigureAwait(true);
        }

        private void OnDeleteRowClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: SheetStockDetails row })
            {
                dgSheetStock.SelectedItem = row;
            }

            DeleteSelectedStock();
        }

        private void DeleteSelectedStock()
        {
            if (!CanDeleteRow || IsBusy || dgSheetStock.SelectedItem is not SheetStockDetails selected
                || ShowMessage(CommonFunction.GetUIMessage("DELETE_SHEET_ARE_YOU_SURE"), ResourceText("SheetStockHolding"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            int index = dgSheetStock.SelectedIndex;
            string directory = ApplicationExtensions.SheetStockHoldingDirectory();
            File.Delete(Path.Combine(directory, Path.GetFileName(selected.RequireSheetFilePath())));
            File.Delete(Path.Combine(directory, selected.Code + ".ssh"));
            _ = stocks.Remove(selected);
            dgSheetStock.SelectedIndex = Math.Min(index, stocks.Count - 1);
        }

        private void OnSheetStockSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            selectedStock = dgSheetStock.SelectedItem as SheetStockDetails;
            previewSheet = null;
            if (PreviewSheet && selectedStock != null)
            {
                string path = Path.Combine(ApplicationExtensions.SheetStockHoldingDirectory(), Path.GetFileName(selectedStock.RequireSheetFilePath()));
                if (SheetHelper.LoadSheet(path, out SheetInfo? sheet))
                {
                    if (sheet.ToolPath != null && camCanvas != null)
                    {
                        sheet.ToolPath.ParentCamCanvas = camCanvas;
                    }

                    previewSheet = sheet;
                }
            }
            RenderPreview();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                DeleteSelectedStock();
                e.Handled = true;
            }
        }

        private void Preview_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RenderPreview();
        }

        internal void RenderPreview()
        {
            Size size = previewViewport.Bounds.Size;
            if (previewSheet == null || size.Width <= 0 || size.Height <= 0)
            {
                SetPreviewBitmap(null);
                return;
            }
            try
            {
                double dpi = 96 * (TopLevel.GetTopLevel(this)?.RenderScaling ?? 1);
                SetPreviewBitmap(CanvasObjectDrawing.RenderSheetPreview(previewSheet, size, new Vector(dpi, dpi), Configuration.GetConfiguration()));
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                SetPreviewBitmap(null);
            }
        }

        private void SetPreviewBitmap(Bitmap? bitmap)
        {
            Bitmap? previous = imgPreviewCanvas.Source as Bitmap;
            imgPreviewCanvas.Source = bitmap;
            noPreview.IsVisible = bitmap == null && selectedStock != null;
            previous?.Dispose();
        }

        private static List<SheetStockDetails> ReadStockList(List<string> unreadable)
        {
            List<SheetStockDetails> stocks = [];
            foreach (FileInfo file in new DirectoryInfo(ApplicationExtensions.SheetStockHoldingDirectory()).GetFiles("*.ssh").OrderBy(file => file.LastWriteTime))
            {
                try
                {
                    if (ReadStockDetails(file.FullName) is { } stock)
                    {
                        stocks.Add(stock);
                    }
                }
                catch (InvalidDataException error)
                {
                    // Version 0.1.4 stored stock in another format. One such sheet must not hide the others.
                    ExceptionHelper.LogError(error);
                    unreadable.Add(Path.GetFileNameWithoutExtension(file.Name));
                }
            }
            return stocks;
        }

        private static SheetStockDetails? ReadStockDetails(string path)
        {
            return SerializationHelper.JsonDeserialize<SheetStockDetails>(path);
        }

        private async void OnImportClick(object sender, RoutedEventArgs e)
        {
            if (IsBusy)
            {
                return;
            }

            string title = ResourceText("Import");
            string? archive = null;
            string? temporaryArchive = null;
            if (TopLevel.GetTopLevel(this) is Window owner)
            {
                using OpenFileDialogWithPreview dialog = new(Configuration.GetConfiguration().OpenFileDialogFolderPath,
                    allowMultiple: false, CommonEnums.FileExtension.Zip)
                { Title = title };
                if (!dialog.OpenForSelection(owner) || disposed)
                {
                    return;
                }

                archive = dialog.SelectedFiles[0];
            }
            else
            {
                IStorageProvider? storage = TopLevel.GetTopLevel(this)?.StorageProvider;
                if (storage?.CanOpen != true)
                {
                    return;
                }

                IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = title,
                    AllowMultiple = false,
                    FileTypeFilter = [ArchiveFileType]
                }).ConfigureAwait(true);
                using IStorageFile? file = files.Count > 0 ? files[0] : null;
                if (file == null || !this.IsAttachedToVisualTree())
                {
                    return;
                }

                temporaryArchive = Path.Combine(Path.GetTempPath(), $"steelsfab-sheet-stock-{Guid.NewGuid():N}.zip");
                Stream input = await file.OpenReadAsync().ConfigureAwait(true);
                await using (input.ConfigureAwait(true))
                {
                    FileStream output = File.Create(temporaryArchive);
                    await using (output.ConfigureAwait(true))
                    {
                        await input.CopyToAsync(output).ConfigureAwait(true);
                    }
                }

                archive = temporaryArchive;
            }

            try
            {
                await RunArchiveOperation(ResourceText("ImportInProgress"), title, ResourceText("SheetStocksImported"), token =>
            {
                string staging = ApplicationPaths.TempSheetStocksDirectory(Guid.NewGuid().ToString("N"));
                try
                {
                    ZipFile.ExtractToDirectory(archive, staging, overwriteFiles: true);

                    ImportStocks(staging, token);
                }
                finally
                {
                    Directory.Delete(staging, recursive: true);
                }
            }, refresh: true).ConfigureAwait(true);
            }
            finally
            {
                if (temporaryArchive != null)
                {
                    File.Delete(temporaryArchive);
                }
            }
        }

        private async void OnExportClick(object sender, RoutedEventArgs e)
        {
            if (IsBusy)
            {
                return;
            }

            string title = ResourceText("Export");
            FileInfo[] files = new DirectoryInfo(ApplicationExtensions.SheetStockHoldingDirectory()).GetFiles();
            if (files.Length == 0)
            {
                _ = ShowMessage(ResourceText("NoSheetStocksFound"), title, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                return;
            }

            IStorageFile? target = null;
            string? archive = null;
            string? temporaryArchive = null;
            if (TopLevel.GetTopLevel(this) is Window owner)
            {
                using SaveFileDialogWithPreview dialog = new(CommonEnums.EApplicationMode.CAM, CommonEnums.FileExtension.Zip)
                {
                    Title = title,
                    FileName = $"SheetStockHolding_{DateTime.Now:ddMMyyy_HHmmss}.zip",
                    SelectPathOnly = true
                };
                if (!dialog.ShowForSave(owner) || disposed)
                {
                    return;
                }

                archive = dialog.GetFilePath();
            }
            else
            {
                IStorageProvider? storage = TopLevel.GetTopLevel(this)?.StorageProvider;
                if (storage?.CanSave != true)
                {
                    return;
                }

                target = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = title,
                    // Android adds the extension to this name, even when it is already there.
                    SuggestedFileName = $"SheetStockHolding_{DateTime.Now:ddMMyyy_HHmmss}",
                    DefaultExtension = "zip",
                    FileTypeChoices = [ArchiveFileType]
                }).ConfigureAwait(true);
                if (target == null || !this.IsAttachedToVisualTree())
                {
                    return;
                }

                temporaryArchive = Path.Combine(Path.GetTempPath(), $"steelsfab-sheet-stock-{Guid.NewGuid():N}.zip");
                archive = temporaryArchive;
            }

            try
            {
                await RunArchiveOperation(ResourceText("ExportInProgress"), title, ResourceText("SheetStocksExported"), token =>
            {
                using ZipArchive zip = new(File.Create(archive), ZipArchiveMode.Create);
                for (int i = 0; i < files.Length; i++)
                {
                    token.ThrowIfCancellationRequested();
                    ReportProgress((i + 1) * 100.0 / files.Length, files[i].Name);
                    _ = zip.CreateEntryFromFile(files[i].FullName, files[i].Name, CompressionLevel.Optimal);
                }
            }, refresh: false, afterOperation: target == null ? null : async () =>
            {
                FileStream input = File.OpenRead(archive);
                await using (input.ConfigureAwait(true))
                {
                    Stream output = await target.OpenWriteAsync().ConfigureAwait(true);
                    await using (output.ConfigureAwait(true))
                    {
                        if (output.CanSeek)
                        {
                            output.SetLength(0);
                        }

                        await input.CopyToAsync(output).ConfigureAwait(true);
                    }
                }
            }).ConfigureAwait(true);
            }
            finally
            {
                target?.Dispose();
                if (temporaryArchive != null)
                {
                    File.Delete(temporaryArchive);
                }
            }
        }

        private static FilePickerFileType ArchiveFileType => new(LocalizedText.Get("FileDialog.ZipArchive"))
        {
            Patterns = ["*.zip"],
            MimeTypes = ["application/zip", "application/x-zip-compressed"]
        };

        private async Task RunArchiveOperation(string status, string title, string completed,
            Action<CancellationToken> operation, bool refresh, Func<Task>? afterOperation = null)
        {
            using CancellationTokenSource cancellation = new();
            archiveCancellation = cancellation;
            SetBusy(status);
            try
            {
                await Task.Run(() => operation(cancellation.Token), cancellation.Token).ConfigureAwait(true);
                if (disposed)
                {
                    return;
                }

                if (afterOperation != null)
                {
                    await afterOperation().ConfigureAwait(true);
                }

                _ = ShowMessage(completed, title, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                if (refresh)
                {
                    await LoadStockListAsync().ConfigureAwait(true);
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                if (!disposed)
                {
                    _ = ShowMessage(CommonFunction.GetUIMessage("OperationCancelled"), title, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                archiveCancellation = null;
                if (!disposed)
                {
                    ResetBusy();
                }
            }
        }

        private void SetBusy(string? title)
        {
            busyTitle.Text = title;
            busyMessage.Text = string.Empty;
            busyProgress.Value = 0;
            busyProgress.IsIndeterminate = true;
            busyIndicator.IsVisible = true;
            dgSheetStock.IsEnabled = btnImport.IsEnabled = btnExport.IsEnabled = false;
        }

        private void ResetBusy()
        {
            busyIndicator.IsVisible = false;
            dgSheetStock.IsEnabled = btnImport.IsEnabled = btnExport.IsEnabled = true;
        }

        private void ReportProgress(double progress, string fileName)
        {
            Dispatcher.UIThread.Post(() =>
        {
            if (!disposed)
            {
                busyProgress.IsIndeterminate = false;
                busyProgress.Value = progress;
                busyMessage.Text = fileName;
            }
        });
        }

        private MessageBoxResult ShowMessage(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return TopLevel.GetTopLevel(this) is Window owner ? DialogHelper.ShowMessage(owner, message, title, buttons, icon)
                : Common.ShowMessage(message, title, buttons, icon);
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            archiveCancellation?.Cancel();
            archiveCancellation?.Dispose();
            archiveCancellation = null;
            dgSheetStock.SelectionChanged -= OnSheetStockSelectionChanged;
            SetPreviewBitmap(null);
        }

        private void ImportStocks(string staging, CancellationToken cancellationToken)
        {
            string stockDirectory = ApplicationExtensions.SheetStockHoldingDirectory();
            DirectoryInfo stagingDirectory = new(staging);
            List<FileInfo> descriptions = [.. stagingDirectory.GetFiles("*.ssh")];
            int processed = 0;
            int count = descriptions.Count;
            foreach (FileInfo description in descriptions)
            {
                SheetStockDetails? stock = ReadStockDetails(description.FullName);
                if (stock == null)
                {
                    processed++;
                    continue;
                }
                string fileName = Path.GetFileName(description.FullName);
                cancellationToken.ThrowIfCancellationRequested();
                ReportProgress((processed + 1) * 100.0 / count, fileName);
                string sheetName = Path.GetFileName(stock.RequireSheetFilePath());
                string stagedSheet = Path.Combine(staging, sheetName);
                if (!File.Exists(stagedSheet))
                {
                    processed++;
                    continue;
                }
                if (File.Exists(Path.Combine(stockDirectory, sheetName)))
                {
                    sheetName = UniqueFileName(sheetName, stockDirectory);
                }
                string target = Path.Combine(stockDirectory, sheetName);
                File.Copy(stagedSheet, target);
                if (File.Exists(Path.Combine(stockDirectory, fileName)))
                {
                    fileName = UniqueFileName(fileName, stockDirectory);
                    stock.Code = Path.GetFileNameWithoutExtension(fileName);
                }
                stock.SheetFilePath = sheetName;
                string descriptionPath = Path.Combine(stockDirectory, fileName);
                _ = SerializationHelper.JsonSerialize(stock, descriptionPath);
                processed++;
            }
        }

        private static string UniqueFileName(string fileName, string directory)
        {
            int number = 1;
            string extension = Path.GetExtension(fileName);
            string stem = Path.GetFileNameWithoutExtension(fileName);
            string candidate = NumberedFileName(1, stem, extension);
            while (File.Exists(Path.Combine(directory, candidate)))
            {
                number++;
                candidate = NumberedFileName(number, stem, extension);
            }
            return candidate;
        }

        private static string NumberedFileName(int number, string stem, string extension)
        {
            return Path.ChangeExtension(stem + "-" + number, extension);
        }
    }
}
