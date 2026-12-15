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
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Compat;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.Localization;
using DialogResult = System.Windows.Forms.DialogResult;
using MessageBoxButtons = System.Windows.Forms.MessageBoxButtons;
using MessageBoxIcon = System.Windows.Forms.MessageBoxIcon;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcSheetStockHolding : UserControl, IDisposable
{
	private static readonly FilePickerFileType ZipArchive = new("Zip Archive") { Patterns = ["*.zip"] };
	private readonly WPFCamCanvas wpfcamCanvas_0;
	private ObservableCollection<SheetStockDetails> observableCollection_0 = new();
	private CancellationTokenSource archiveCancellation;
	private SheetStockDetails sheetStockDetails_0;
	private SheetInfo previewSheet;
	private bool initialized;
	private bool disposed;

	public bool CanDeleteRow { get; set; } = true;
	public bool PreviewSheet { get; set; } = true;
	public List<SheetStockDetails> SelectedSheetStockList { get; private set; }
	internal bool IsBusy => busyIndicator.IsVisible;

	public UcSheetStockHolding() : this(null)
	{
	}

	public UcSheetStockHolding(WPFCamCanvas canvas)
	{
		wpfcamCanvas_0 = canvas;
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucsheetstockholding");
		Resources["NoDataFound"] = LocalizedText.Get("Wpf.ucdesktopfolderbrowser.NoDataFound");
		var headers = new[] { "Name", "Material", "MaterialType", "Thickness", "Dimension", "Quantity", "Remnant" };
		for (int i = 0; i < headers.Length; i++)
			dgSheetStock.Columns[i + 1].Header = ResourceText(headers[i]);
	}

	private string ResourceText(string key) => (string)Resources[key];

	public List<string> GetSelectedSheets()
	{
		if (dgSheetStock.SelectedItem is not SheetStockDetails selected || IsBusy)
			return null;

		sheetStockDetails_0 = selected;
		SelectedSheetStockList = dgSheetStock.SelectedItems.OfType<SheetStockDetails>().ToList();
		string directory = ApplicationExtensions.SheetStockHoldingDirectory();
		return SelectedSheetStockList.Select(sheet => Path.Combine(directory, Path.GetFileName(sheet.SheetFilePath))).ToList();
	}

	public int GetMaterialThicknessId() => sheetStockDetails_0?.MaterialThicknessId ?? -1;

	private async Task method_0()
	{
		SetBusy(LocalizedText.Get("Common.PleaseWait"));
		try
		{
			var list = await Task.Run(smethod_0);
			if (disposed)
				return;

			observableCollection_0 = new ObservableCollection<SheetStockDetails>(list);
			dgSheetStock.ItemsSource = observableCollection_0;
			dgSheetStock.SelectedIndex = list.Count == 0 ? -1 : 0;
		}
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
		}
		finally
		{
			if (!disposed)
				ResetBusy();
		}
	}

	private async void UserControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		if (initialized)
			return;
		initialized = true;
		dgSheetStock.Columns[0].IsVisible = CanDeleteRow;
		gbPreview.IsVisible = PreviewSheet;
		btnImport.IsVisible = btnExport.IsVisible = PreviewSheet;
		await method_0();
	}

	private void method_1(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: SheetStockDetails row })
			dgSheetStock.SelectedItem = row;
		method_2();
	}

	private void method_2()
	{
		if (!CanDeleteRow || IsBusy || dgSheetStock.SelectedItem is not SheetStockDetails selected
			|| ShowMessage(CommonFunction.GetUIMessage("DELETE_SHEET_ARE_YOU_SURE"), ResourceText("SheetStockHolding"),
				MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			return;

		int index = dgSheetStock.SelectedIndex;
		string directory = ApplicationExtensions.SheetStockHoldingDirectory();
		File.Delete(Path.Combine(directory, Path.GetFileName(selected.SheetFilePath)));
		File.Delete(Path.Combine(directory, selected.Code + ".ssh"));
		observableCollection_0.Remove(selected);
		dgSheetStock.SelectedIndex = Math.Min(index, observableCollection_0.Count - 1);
	}

	private void dgSheetStock_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		sheetStockDetails_0 = dgSheetStock.SelectedItem as SheetStockDetails;
		previewSheet = null;
		if (PreviewSheet && sheetStockDetails_0 != null)
		{
			string path = Path.Combine(ApplicationExtensions.SheetStockHoldingDirectory(), Path.GetFileName(sheetStockDetails_0.SheetFilePath));
			if (SheetHelper.LoadSheet(path, out var sheet))
			{
				if (sheet.ToolPath != null && wpfcamCanvas_0 != null)
					sheet.ToolPath.ParentCamCanvas = wpfcamCanvas_0;
				previewSheet = sheet;
			}
		}
		RenderPreview();
	}

	private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Delete)
		{
			method_2();
			e.Handled = true;
		}
	}

	private void Preview_SizeChanged(object sender, SizeChangedEventArgs e) => RenderPreview();

	internal void RenderPreview()
	{
		var size = previewViewport.Bounds.Size;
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
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
			string path = ApplicationExtensions.GetPartPreviewNotAvailableFileName();
			SetPreviewBitmap(File.Exists(path) ? new Bitmap(path) : null);
		}
	}

	private void SetPreviewBitmap(Bitmap bitmap)
	{
		var previous = imgPreviewCanvas.Source as Bitmap;
		imgPreviewCanvas.Source = bitmap;
		noPreview.IsVisible = bitmap == null && sheetStockDetails_0 != null;
		previous?.Dispose();
	}

	private static List<SheetStockDetails> smethod_0()
	{
		var directory = new DirectoryInfo(ApplicationExtensions.SheetStockHoldingDirectory());
		return directory.GetFiles("*.ssh").OrderBy(file => file.LastWriteTime)
			.Where(file => File.Exists(file.FullName))
			.Select(file => smethod_1(file.FullName)).Where(sheet => sheet != null).ToList();
	}

	private static SheetStockDetails smethod_1(string path) => SerializationHelper.ProtoDeserialize<SheetStockDetails>(path);

	private async void btnImport_Click(object sender, RoutedEventArgs e)
	{
		if (IsBusy || TopLevel.GetTopLevel(this) is not Window owner)
			return;

		string title = ResourceText("Import");
		var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = title,
			FileTypeFilter = [ZipArchive]
		});
		string archive = files.FirstOrDefault()?.TryGetLocalPath();
		if (archive == null || disposed)
			return;

		await RunArchiveOperation(ResourceText("ImportInProgress"), title, ResourceText("SheetStocksImported"), token =>
		{
			string staging = ApplicationExtensions.GetTempSheetStocksDirectoryPath(Guid.NewGuid().ToString("N"));
			try
			{
				using (var zip = new ZipFile(archive))
					zip.ExtractAll(staging, ExtractExistingFileAction.OverwriteSilently);
				method_6(staging, token);
			}
			finally
			{
				Directory.Delete(staging, recursive: true);
			}
		}, refresh: true);
	}

	private async void btnExport_Click(object sender, RoutedEventArgs e)
	{
		if (IsBusy || TopLevel.GetTopLevel(this) is not Window owner)
			return;

		string title = ResourceText("Export");
		var files = new DirectoryInfo(ApplicationExtensions.SheetStockHoldingDirectory()).GetFiles();
		if (files.Length == 0)
		{
			ShowMessage(ResourceText("NoSheetStocksFound"), title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}

		var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
		{
			Title = title,
			DefaultExtension = "zip",
			SuggestedFileName = $"SheetStockHolding_{DateTime.Now:ddMMyyy_HHmmss}.zip",
			FileTypeChoices = [ZipArchive],
			ShowOverwritePrompt = true
		});
		string archive = file?.TryGetLocalPath();
		if (archive == null || disposed)
			return;

		await RunArchiveOperation(ResourceText("ExportInProgress"), title, ResourceText("SheetStocksExported"), token =>
		{
			using var zip = new ZipFile();
			for (int i = 0; i < files.Length; i++)
			{
				token.ThrowIfCancellationRequested();
				ReportProgress((i + 1) * 100.0 / files.Length, files[i].Name);
				zip.AddFile(files[i].FullName, string.Empty);
			}
			zip.Save(archive);
		}, refresh: false);
	}

	private async Task RunArchiveOperation(string status, string title, string completed,
		Action<CancellationToken> operation, bool refresh)
	{
		using var cancellation = new CancellationTokenSource();
		archiveCancellation = cancellation;
		SetBusy(status);
		try
		{
			await Task.Run(() => operation(cancellation.Token), cancellation.Token);
			if (disposed)
				return;

			ShowMessage(completed, title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			if (refresh)
				await method_0();
		}
		catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
		{
		}
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
			if (!disposed)
				ShowMessage(CommonFunction.GetUIMessage("OperationCancelled"), title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		finally
		{
			archiveCancellation = null;
			if (!disposed)
				ResetBusy();
		}
	}

	private void SetBusy(string title)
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

	private void ReportProgress(double progress, string fileName) => Dispatcher.UIThread.Post(() =>
	{
		if (!disposed)
		{
			busyProgress.IsIndeterminate = false;
			busyProgress.Value = progress;
			busyMessage.Text = fileName;
		}
	});

	private DialogResult ShowMessage(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon) =>
		TopLevel.GetTopLevel(this) is Window owner ? DialogHelper.ShowMessage(owner, message, title, buttons, icon)
			: Common.ShowMessage(message, title, buttons, icon);

	public void Dispose()
	{
		if (disposed)
			return;
		disposed = true;
		archiveCancellation?.Cancel();
		dgSheetStock.SelectionChanged -= dgSheetStock_SelectionChanged;
		SetPreviewBitmap(null);
	}

	private void method_6(string string_1, CancellationToken cancellationToken)
	{
		string text = ApplicationExtensions.SheetStockHoldingDirectory();
		DirectoryInfo directoryInfo = new DirectoryInfo(string_1);
		List<FileInfo> list = directoryInfo.GetFiles(string.Format("*{0}", ".SSH".ToLower())).ToList();
		int num = 0;
		int count = list.Count;
		foreach (FileInfo item in list)
		{
			SheetStockDetails sheetStockDetails = smethod_1(item.FullName);
			if (sheetStockDetails == null)
			{
				num++;
				continue;
			}
			string text2 = Path.GetFileName(item.FullName);
			cancellationToken.ThrowIfCancellationRequested();
			ReportProgress((num + 1) * 100.0 / count, text2);
			string text3 = Path.GetFileName(sheetStockDetails.SheetFilePath);
			string text4 = Path.Combine(string_1, text3);
			if (!File.Exists(text4))
			{
				num++;
				continue;
			}
			if (File.Exists(Path.Combine(text, text3)))
			{
				text3 = method_7(text3, text);
			}
			string destFileName = Path.Combine(text, text3);
			File.Copy(text4, destFileName);
			if (File.Exists(Path.Combine(text, text2)))
			{
				text2 = method_7(text2, text);
				sheetStockDetails.Code = Path.GetFileNameWithoutExtension(text2);
			}
			sheetStockDetails.SheetFilePath = text3;
			string text5 = Path.Combine(text, text2);
			SerializationHelper.ProtoSerialize(sheetStockDetails, text5);
			num++;
		}
	}

	private string method_7(string string_1, string string_2)
	{
		int num = 1;
		string extension = Path.GetExtension(string_1);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_1);
		string text = method_8(1, fileNameWithoutExtension, extension);
		while (File.Exists(Path.Combine(string_2, text)))
		{
			num++;
			text = method_8(num, fileNameWithoutExtension, extension);
		}
		return text;
	}

	private string method_8(int int_0, string string_1, string string_2)
	{
		return Path.ChangeExtension(string_1 + "-" + int_0, string_2);
	}


}
