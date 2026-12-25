using SteelsFab.CadCam.CAM.Canvases;
using System.IO.Compression;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        private readonly CamCanvas? wpfcamCanvas_0;
        private ObservableCollection<SheetStockDetails> observableCollection_0 = [];
        private CancellationTokenSource? archiveCancellation;
        private SheetStockDetails? sheetStockDetails_0;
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

        public UcSheetStockHolding(CamCanvas? canvas)
        {
            wpfcamCanvas_0 = canvas;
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

            sheetStockDetails_0 = selected;
            SelectedSheetStockList = [.. dgSheetStock.SelectedItems.OfType<SheetStockDetails>()];
            string directory = ApplicationExtensions.SheetStockHoldingDirectory();
            return [.. SelectedSheetStockList.Select(sheet => Path.Combine(directory, Path.GetFileName(sheet.RequireSheetFilePath())))];
        }

        public int GetMaterialThicknessId()
        {
            return sheetStockDetails_0?.MaterialThicknessId ?? -1;
        }

        private async Task Method0()
        {
            SetBusy(LocalizedText.Get("Common.PleaseWait"));
            try
            {
                List<SheetStockDetails> list = await Task.Run(Smethod0).ConfigureAwait(true);
                if (disposed)
                {
                    return;
                }

                observableCollection_0 = new ObservableCollection<SheetStockDetails>(list);
                dgSheetStock.ItemsSource = observableCollection_0;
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
            await Method0().ConfigureAwait(true);
        }

        private void OnMethod1(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: SheetStockDetails row })
            {
                dgSheetStock.SelectedItem = row;
            }

            Method2();
        }

        private void Method2()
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
            _ = observableCollection_0.Remove(selected);
            dgSheetStock.SelectedIndex = Math.Min(index, observableCollection_0.Count - 1);
        }

        private void OnSheetStockSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            sheetStockDetails_0 = dgSheetStock.SelectedItem as SheetStockDetails;
            previewSheet = null;
            if (PreviewSheet && sheetStockDetails_0 != null)
            {
                string path = Path.Combine(ApplicationExtensions.SheetStockHoldingDirectory(), Path.GetFileName(sheetStockDetails_0.RequireSheetFilePath()));
                if (SheetHelper.LoadSheet(path, out SheetInfo? sheet))
                {
                    if (sheet.ToolPath != null && wpfcamCanvas_0 != null)
                    {
                        sheet.ToolPath.ParentCamCanvas = wpfcamCanvas_0;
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
                Method2();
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
            noPreview.IsVisible = bitmap == null && sheetStockDetails_0 != null;
            previous?.Dispose();
        }

        private static List<SheetStockDetails> Smethod0()
        {
            DirectoryInfo directory = new(ApplicationExtensions.SheetStockHoldingDirectory());
            return [.. directory.GetFiles("*.ssh").OrderBy(file => file.LastWriteTime)
                .Where(file => File.Exists(file.FullName))
                .Select(file => Smethod1(file.FullName)).OfType<SheetStockDetails>()];
        }

        private static SheetStockDetails? Smethod1(string path)
        {
            return SerializationHelper.ProtoDeserialize<SheetStockDetails>(path);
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

                    Method6(staging, token);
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
                    SuggestedFileName = $"SheetStockHolding_{DateTime.Now:ddMMyyy_HHmmss}.zip",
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
                    await Method0().ConfigureAwait(true);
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

        private void Method6(string staging, CancellationToken cancellationToken)
        {
            string text = ApplicationExtensions.SheetStockHoldingDirectory();
            DirectoryInfo directoryInfo = new(staging);
            List<FileInfo> list = [.. directoryInfo.GetFiles(string.Format(System.Globalization.CultureInfo.CurrentCulture, "*{0}", ".SSH".ToLower(System.Globalization.CultureInfo.CurrentCulture)))];
            int num = 0;
            int count = list.Count;
            foreach (FileInfo item in list)
            {
                SheetStockDetails? sheetStockDetails = Smethod1(item.FullName);
                if (sheetStockDetails == null)
                {
                    num++;
                    continue;
                }
                string fileName = Path.GetFileName(item.FullName);
                cancellationToken.ThrowIfCancellationRequested();
                ReportProgress((num + 1) * 100.0 / count, fileName);
                string sheetFilePath = Path.GetFileName(sheetStockDetails.RequireSheetFilePath());
                string text4 = Path.Combine(staging, sheetFilePath);
                if (!File.Exists(text4))
                {
                    num++;
                    continue;
                }
                if (File.Exists(Path.Combine(text, sheetFilePath)))
                {
                    sheetFilePath = Method7(sheetFilePath, text);
                }
                string destFileName = Path.Combine(text, sheetFilePath);
                File.Copy(text4, destFileName);
                if (File.Exists(Path.Combine(text, fileName)))
                {
                    fileName = Method7(fileName, text);
                    sheetStockDetails.Code = Path.GetFileNameWithoutExtension(fileName);
                }
                sheetStockDetails.SheetFilePath = sheetFilePath;
                string text5 = Path.Combine(text, fileName);
                _ = SerializationHelper.ProtoSerialize(sheetStockDetails, text5);
                num++;
            }
        }

        private static string Method7(string string_1, string string_2)
        {
            int num = 1;
            string extension = Path.GetExtension(string_1);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_1);
            string text = Method8(1, fileNameWithoutExtension, extension);
            while (File.Exists(Path.Combine(string_2, text)))
            {
                num++;
                text = Method8(num, fileNameWithoutExtension, extension);
            }
            return text;
        }

        private static string Method8(int num, string fileNameWithoutExtension, string string_2)
        {
            return Path.ChangeExtension(fileNameWithoutExtension + "-" + num, string_2);
        }


    }
}
