using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class OpenFileDialogWithPreview : Window, IDisposable
{
	private readonly WPFCamCanvas wpfcamCanvas_0;
	private readonly UcDesktopFolderBrowser wPFExplorerTree1;
	private UcSheetStockHolding ucSheetStockHolding_0;
	private bool closing;

	public List<string> SelectedFiles { get; } = new();
	public int MaterialThicknessId { get; set; }
	public List<SheetStockDetails> SelectedSSHFilesStockInfo { get; private set; }
	public Dictionary<CommonEnums.FileExtension, string> FileFilter { get; set; }

	public OpenFileDialogWithPreview() : this(CommonEnums.FileExtension.DXF)
	{
	}

	public OpenFileDialogWithPreview(params CommonEnums.FileExtension[] extensions)
		: this(null, extensions)
	{
	}

	public OpenFileDialogWithPreview(WPFCamCanvas canvas, params CommonEnums.FileExtension[] extensions)
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "openfiledialogwithpreview");
		wPFExplorerTree1 = new UcDesktopFolderBrowser();
		fileExplorerHost.Child = wPFExplorerTree1;
		wPFExplorerTree1.CancelRequested += CancelSelection;
		wpfcamCanvas_0 = canvas;
		FileFilter = FileManager.GetFilters(extensions);
		cmbFileTypes.ItemsSource = FileFilter;
		cmbFileTypes.SelectedIndex = 0;
		wPFExplorerTree1.SelectedItemChanged += RefreshFileList;
		wPFExplorerTree1.FileExplorer.OnFileDoubleClick += ActivateSelection;
		wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected += ActivateSelection;
		AppTheme.Changed += ThemeChanged;
		Closed += (_, _) =>
		{
			closing = true;
			AppTheme.Changed -= ThemeChanged;
		};
	}

	internal bool OpenForSelection(Window owner = null)
	{
		if (owner == null)
			DialogHelper.ShowAvaloniaDialog(ApplicationExtensions.BaseOwner, this);
		else
			DialogHelper.ShowOwnedAvaloniaDialog(owner, this);
		return SelectedFiles.Count > 0;
	}

	private async void btnOpen_Click(object sender, RoutedEventArgs e) => await ConfirmSelection();

	private void btnCancel_Click(object sender, RoutedEventArgs e) => CancelSelection();

	private void CancelSelection()
	{
		SelectedFiles.Clear();
		Close();
	}

	private void RefreshFileList()
	{
		if (cmbFileTypes.SelectedItem is KeyValuePair<CommonEnums.FileExtension, string> item && item.Key != CommonEnums.FileExtension.CCA)
			wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, FileManager.GetSearchPattern(item.Key));
	}

	private async void ActivateSelection() => await ConfirmSelection();

	private async Task ConfirmSelection()
	{
		if (closing || cmbFileTypes.SelectedItem is not KeyValuePair<CommonEnums.FileExtension, string> item)
			return;

		List<string> selection;
		if (item.Key == CommonEnums.FileExtension.CCA)
		{
			selection = ucSheetStockHolding_0?.GetSelectedSheets();
			if (selection == null)
				return;

			SelectedSSHFilesStockInfo = ucSheetStockHolding_0.SelectedSheetStockList;
			MaterialThicknessId = ucSheetStockHolding_0.GetMaterialThicknessId();
		}
		else
		{
			selection = wPFExplorerTree1.FileExplorer.SelectedFilePaths;
			if (selection == null || selection.Count == 0)
				return;

			var preview = wPFExplorerTree1.PreviewCompletion;
			await preview;
			if (closing || !Equals(cmbFileTypes.SelectedItem, item) || preview != wPFExplorerTree1.PreviewCompletion
				|| (item.Key != CommonEnums.FileExtension.IMAGE && !wPFExplorerTree1.PreviewHasDrawing))
				return;
		}

		foreach (string path in selection)
		{
			if (File.Exists(path) && !SelectedFiles.Contains(path))
				SelectedFiles.Add(path);
		}
		if (SelectedFiles.Count > 0)
		{
			Configuration configuration = Configuration.GetConfiguration();
			configuration.OpenFileDialogFolderPath = wPFExplorerTree1.SelectedImagePath;
			Configuration.Save(configuration);
			Configuration.ReadAndUpdateLastJobConfig();
		}
		Close();
	}

	private void cmbFileTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (cmbFileTypes.SelectedItem is not KeyValuePair<CommonEnums.FileExtension, string> item)
			return;

		bool showStock = item.Key == CommonEnums.FileExtension.CCA;
		fileExplorerHost.IsVisible = !showStock;
		spContainer.IsVisible = showStock;
		if (showStock)
		{
			if (ucSheetStockHolding_0 == null)
			{
				ucSheetStockHolding_0 = new UcSheetStockHolding(wpfcamCanvas_0);
				spContainer.Content = ucSheetStockHolding_0;
			}
		}
		else
		{
			RefreshFileList();
		}
	}

	private void WindowBase_ContentRendered(object sender, EventArgs e) =>
		wPFExplorerTree1.SetSelectedFilePath(Configuration.GetConfiguration().OpenFileDialogFolderPath);

	private void ThemeChanged(object sender, EventArgs e) => ucSheetStockHolding_0?.RenderPreview();

	public void Dispose()
	{
		if (IsVisible)
			Close();
		AppTheme.Changed -= ThemeChanged;
		ucSheetStockHolding_0?.Dispose();
		wPFExplorerTree1.CancelRequested -= CancelSelection;
		wPFExplorerTree1.SelectedItemChanged -= RefreshFileList;
		wPFExplorerTree1.FileExplorer.OnFileDoubleClick -= ActivateSelection;
		wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected -= ActivateSelection;
		wPFExplorerTree1.Dispose();
	}
}
