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
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class OpenFileDialogWithPreview : Window, IDisposable
{
	private sealed record FileTypeOption(string Value, string Pattern, bool IsStock = false, bool IsImage = false);

	private readonly CamCanvas wpfcamCanvas_0;
	private readonly UcDesktopFolderBrowser wPFExplorerTree1;
	private UcSheetStockHolding ucSheetStockHolding_0;
	private bool closing;
	private readonly bool fileSystemOnly;
	private string initialDirectory;

	public List<string> SelectedFiles { get; } = new();
	public int MaterialThicknessId { get; set; }
	public List<SheetStockDetails> SelectedSSHFilesStockInfo { get; private set; }

	public OpenFileDialogWithPreview() : this(CommonEnums.FileExtension.DXF)
	{
	}

	public OpenFileDialogWithPreview(params CommonEnums.FileExtension[] extensions)
		: this(canvas: null, fileSystemOnly: false, extensions)
	{
	}

	public OpenFileDialogWithPreview(CamCanvas canvas, params CommonEnums.FileExtension[] extensions)
		: this(canvas, false, extensions)
	{
	}

	internal OpenFileDialogWithPreview(string directory, bool allowMultiple, params CommonEnums.FileExtension[] extensions)
		: this(canvas: null, fileSystemOnly: true, extensions)
	{
		initialDirectory = directory;
		wPFExplorerTree1.SetSelectionMode(allowMultiple ? SelectionMode.Multiple : SelectionMode.Single);
		wPFExplorerTree1.OpenPath = OpenTypedFile;
	}

	private OpenFileDialogWithPreview(CamCanvas canvas, bool fileSystemOnly, CommonEnums.FileExtension[] extensions)
	{
		this.fileSystemOnly = fileSystemOnly;
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "openfiledialogwithpreview");
		wPFExplorerTree1 = new UcDesktopFolderBrowser();
		fileExplorerHost.Child = wPFExplorerTree1;
		wPFExplorerTree1.CancelRequested += CancelSelection;
		wpfcamCanvas_0 = canvas;
		var filters = FileManager.GetFilters(extensions).Select(option => new FileTypeOption(option.Value,
			FileManager.GetSearchPattern(option.Key), !fileSystemOnly && option.Key == CommonEnums.FileExtension.CCA,
			option.Key == CommonEnums.FileExtension.IMAGE)).ToList();
		if (fileSystemOnly && filters.Count > 1)
			filters.Insert(0, new FileTypeOption(LocalizedText.Get("FileDialog.SupportedFiles"),
				string.Join("|", filters.Select(option => option.Pattern))));
		cmbFileTypes.ItemsSource = filters;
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
			DialogHelper.ShowAvaloniaDialog(null, this);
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
		if (cmbFileTypes.SelectedItem is FileTypeOption { IsStock: false } item)
			wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, item.Pattern);
	}

	private async void ActivateSelection() => await ConfirmSelection();

	private bool OpenTypedFile(string path)
	{
		if (string.IsNullOrEmpty(path))
			return false;
		if (!Path.IsPathRooted(path))
			path = Path.Combine(wPFExplorerTree1.SelectedImagePath ?? string.Empty, path);
		if (!File.Exists(path))
			return false;
		string extension = Path.GetExtension(path);
		if (cmbFileTypes.SelectedItem is not FileTypeOption item || !item.Pattern.Split('|')
			.Any(pattern => string.Equals(pattern.TrimStart('*'), extension, StringComparison.OrdinalIgnoreCase)))
		{
			DialogHelper.ShowMessage(this, CommonFunction.GetUIMessage("INVALID_OPERATION"), Title,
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
			return;

		List<string> selection;
		if (item.IsStock)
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

			if (!fileSystemOnly)
			{
				var preview = wPFExplorerTree1.PreviewCompletion;
				await preview;
				if (closing || !Equals(cmbFileTypes.SelectedItem, item) || preview != wPFExplorerTree1.PreviewCompletion
					|| (!item.IsImage && !wPFExplorerTree1.PreviewHasDrawing))
					return;
			}
		}

		AcceptSelection(selection, wPFExplorerTree1.SelectedImagePath);
	}

	private void AcceptSelection(List<string> selection, string directory)
	{
		foreach (string path in selection)
		{
			if (File.Exists(path) && !SelectedFiles.Contains(path))
				SelectedFiles.Add(path);
		}
		if (SelectedFiles.Count > 0)
		{
			Configuration configuration = Configuration.GetConfiguration();
			configuration.OpenFileDialogFolderPath = directory;
			Configuration.Save(configuration);
			Configuration.ReadAndUpdateLastJobConfig();
		}
		Close();
	}

	private void cmbFileTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (cmbFileTypes.SelectedItem is not FileTypeOption item)
			return;

		bool showStock = item.IsStock;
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
		wPFExplorerTree1.SetSelectedFilePath(initialDirectory ?? Configuration.GetConfiguration().OpenFileDialogFolderPath);

	private void OpenDialog_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (!e.WidthChanged)
			return;

		const double footerWidth = 480;
		bool compact = e.NewSize.Width < footerWidth;
		Grid.SetRow(openActions, compact ? 1 : 0);
		Grid.SetColumn(openActions, compact ? 0 : 2);
		Grid.SetColumnSpan(openActions, compact ? 3 : 1);
		openActions.Margin = compact ? new Thickness(0, 6, 0, 0) : default;
	}

	private void ThemeChanged(object sender, EventArgs e) => ucSheetStockHolding_0?.RenderPreview();

	public void Dispose()
	{
		if (IsVisible)
			Close();
		AppTheme.Changed -= ThemeChanged;
		ucSheetStockHolding_0?.Dispose();
		wPFExplorerTree1.CancelRequested -= CancelSelection;
		wPFExplorerTree1.OpenPath = null;
		wPFExplorerTree1.SelectedItemChanged -= RefreshFileList;
		wPFExplorerTree1.FileExplorer.OnFileDoubleClick -= ActivateSelection;
		wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected -= ActivateSelection;
		wPFExplorerTree1.Dispose();
	}
}
