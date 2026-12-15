using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class SaveFileDialogWithPreview : Window, IDisposable
{
	private readonly Dictionary<CommonEnums.FileExtension, string> fileNames = new();
	private CommonEnums.FileExtension? selectedFormat;
	private UcDesktopFolderBrowser fileBrowser;
	private string stockDirectory;
	private bool isBlankSheet;
	private string initialDirectory;
	private string mFilePath;
	private bool accepted;
	private SheetInfo previewSheet;
	private Configuration previewConfiguration;
	private bool previewRotated;

	public Func<SaveFileDialogWithPreview, bool> FuncCustomConfirmSave;
	public bool IsExecuteDefaultConfirmSave = true;
	internal bool SelectPathOnly { get; init; }
	public bool ExportEssiOnly { get; private set; }
	public CommonEnums.eApplicationMode ApplicationMode { get; }
	private Dictionary<CommonEnums.FileExtension, string> FileFilter { get; }

	public string FileName
	{
		get => txtFileName.Text ?? string.Empty;
		set => txtFileName.Text = value;
	}

	public string InitialDirectory
	{
		get => initialDirectory;
		set
		{
			if (Directory.Exists(value))
				initialDirectory = value;
		}
	}

	public SaveFileDialogWithPreview() : this(CommonEnums.eApplicationMode.CAD, CommonEnums.FileExtension.DXF)
	{
	}

	public SaveFileDialogWithPreview(CommonEnums.eApplicationMode eApplicationMode_1, params CommonEnums.FileExtension[] fileExtension_1)
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "savefiledialogwithpreview");
		Resources["NoDataFound"] = LocalizedText.Get("Wpf.ucdesktopfolderbrowser.NoDataFound");
		txtFileName.TextChanged += (_, _) => UpdateSaveAvailability();
		AppTheme.Changed += ThemeChanged;
		Closed += (_, _) => AppTheme.Changed -= ThemeChanged;
		ApplicationMode = eApplicationMode_1;
		FileFilter = FileManager.GetFilters(fileExtension_1);
		if (FileFilter.ContainsKey(CommonEnums.FileExtension.ESSI_PDF))
		{
			FileFilter[CommonEnums.FileExtension.ESSI_PDF] = "ESSI + PDF (*.MPG, *.PDF)";
		}
		if (FileFilter.ContainsKey(CommonEnums.FileExtension.ESSI))
		{
			FileFilter[CommonEnums.FileExtension.ESSI] = "ESSI (*.MPG)";
		}
		method_5();
	}

	public string GetFilePath()
	{
		return mFilePath;
	}

	internal bool ShowForSave(Window owner = null)
	{
		DialogHelper.ShowAvaloniaDialog(owner, this);
		return accepted;
	}

	internal void SetOutputPreview(SheetInfo sheet, string sheetSize = null) =>
		SetOutputPreview(sheet, Configuration.GetConfiguration(), false, sheetSize);

	internal void SetOutputPreview(WPFCamCanvas canvas)
	{
		var settings = canvas.ConfigurationSettings;
		SetOutputPreview(SheetHelper.GetSheetForPreview(canvas, canvas.CanvasRect.Size), settings,
			settings.SheetPosition == CommonEnums.SheetPosition.Type2, null);
	}

	private void SetOutputPreview(SheetInfo sheet, Configuration settings, bool rotated, string sheetSize)
	{
		previewSheet = sheet;
		previewConfiguration = settings;
		previewRotated = rotated;
		previewLayout.ColumnDefinitions[1].Width = new GridLength(0.55, GridUnitType.Star);
		outputPreviewPanel.IsVisible = true;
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
			Close();

		AppTheme.Changed -= ThemeChanged;
		if (fileBrowser != null)
		{
			fileBrowser.SelectedItemChanged -= RefreshFileList;
			fileBrowser.OnFileExplorerSelectionChanged -= wpfFileExplorer_OnSelectionChanged;
			fileBrowser.CancelRequested -= Close;
			fileBrowser.Dispose();
			fileBrowserHost.Content = null;
			fileBrowser = null;
		}
		SetPreviewBitmap(null);
	}

	private void SaveDialog_Loaded(object sender, RoutedEventArgs e)
	{
		if (selectedFormat.HasValue)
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
			singleFileType.Text = FileFilter.Values.First();
		var preferredFormat = Configuration.GetConfiguration().DefaultSaveFileTypeExtension;
		var initialFormat = !SelectPathOnly && FileFilter.TryGetValue(preferredFormat, out string label)
			? new KeyValuePair<CommonEnums.FileExtension, string>(preferredFormat, label)
			: FileFilter.FirstOrDefault();
		cmbFileTypes.SelectedItem = initialFormat;
		if (!SelectPathOnly && selectedFormat is CommonEnums.FileExtension format && !UsesStockLibrary(format))
		{
			SetInitialFilePostFix();
		}
	}

	private void SaveDialog_ContentRendered(object sender, EventArgs e)
	{
		txtFileName.Focus();
		txtFileName.SelectAll();
	}

	private void OutputPreview_SizeChanged(object sender, SizeChangedEventArgs e) => RenderOutputPreview();

	private void ThemeChanged(object sender, EventArgs e) => RenderOutputPreview();

	private void RenderOutputPreview()
	{
		var size = outputPreviewViewport.Bounds.Size;
		if (previewSheet == null || size.Width <= 0 || size.Height <= 0)
			return;

		try
		{
			var dpi = new Vector(96 * RenderScaling, 96 * RenderScaling);
			SetPreviewBitmap(CanvasObjectDrawing.RenderSheetPreview(previewSheet, size, dpi, previewConfiguration, previewRotated));
		}
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
			var path = ApplicationExtensions.GetPartPreviewNotAvailableFileName();
			SetPreviewBitmap(File.Exists(path) ? new Bitmap(path) : null);
		}
	}

	private void SetPreviewBitmap(Bitmap bitmap)
	{
		var previous = outputPreview.Source as Bitmap;
		outputPreview.Source = bitmap;
		outputNoData.IsVisible = bitmap == null;
		previous?.Dispose();
	}

	internal string ResourceText(string key) => (string)Resources[key];

	private void UpdateSaveAvailability() => btnSave.IsEnabled = selectedFormat.HasValue && FileName.Trim().Length > 0;

	private bool UsesStockLibrary(CommonEnums.FileExtension format) =>
		format == CommonEnums.FileExtension.CCA && stockDirectory != null;

	private static bool IsCutOutput(CommonEnums.FileExtension format) =>
		format is CommonEnums.FileExtension.ESSI_PDF or CommonEnums.FileExtension.ESSI
			or CommonEnums.FileExtension.NC or CommonEnums.FileExtension.PDF;

	private static CommonEnums.FileExtension FileNameGroup(CommonEnums.FileExtension format) =>
		IsCutOutput(format) ? CommonEnums.FileExtension.ESSI : format == CommonEnums.FileExtension.CCA
			? CommonEnums.FileExtension.CCA : CommonEnums.FileExtension.DXF;

	private void cmbFileTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (cmbFileTypes.SelectedItem is not KeyValuePair<CommonEnums.FileExtension, string> item)
		{
			return;
		}
		if (selectedFormat is CommonEnums.FileExtension previousFormat)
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
		selectedFormat = item.Key;
		ExportEssiOnly = item.Key is CommonEnums.FileExtension.ESSI or CommonEnums.FileExtension.NC;
		bool saveToStock = UsesStockLibrary(item.Key);
		nestingPanel.IsVisible = saveToStock;
		fileBrowserHost.IsVisible = !saveToStock;
		Title = ResourceText(saveToStock ? "NestingSaveTitle" : "TitleSave");
		fileNameLabel.Content = ResourceText(saveToStock ? "NestingStockName" : "FileName");
		FileName = fileNames[FileNameGroup(item.Key)];
		UpdateSaveAvailability();
		txtFileName.Focus();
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
			: Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
		fileBrowser.SelectedItemChanged += RefreshFileList;
		fileBrowser.OnFileExplorerSelectionChanged += wpfFileExplorer_OnSelectionChanged;
	}

	private void RefreshFileList()
	{
		if (selectedFormat is CommonEnums.FileExtension format && !UsesStockLibrary(format))
		{
			fileBrowser.FileExplorer.BindFiles(fileBrowser.SelectedImagePath, FileManager.GetSearchPattern(format));
		}
	}

	public void wpfFileExplorer_OnSelectionChanged()
	{
		if (!string.IsNullOrEmpty(fileBrowser.FileExplorer.SelectedFilePath))
		{
			string fileName = Path.GetFileName(fileBrowser.FileExplorer.SelectedFilePath);
			if (!string.IsNullOrEmpty(fileName))
			{
				FileName = fileName;
				txtFileName.Focus();
			}
		}
	}

	private void btnSave_Click(object sender, RoutedEventArgs e)
	{
		string fileName = FileName.Trim();
		if (fileName.Length == 0)
		{
			return;
		}
		if (fileName is "." or ".." || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			DialogHelper.ShowMessage(this, ResourceText("InvalidSaveFileName"), Title,
				MessageBoxButtons.Ok, MessageBoxIcon.Warning);
			txtFileName.Focus();
			return;
		}
		if (selectedFormat is not CommonEnums.FileExtension format)
		{
			return;
		}
		bool saveToStock = UsesStockLibrary(format);
		string directory = string.Empty;
		if (!saveToStock && !fileBrowser.TryGetCurrentDirectory(out directory))
		{
			return;
		}
		string extension = FileManager.GetFileExtension(format).Trim();
		if (!string.Equals(Path.GetExtension(fileName), extension, StringComparison.OrdinalIgnoreCase))
		{
			fileName += extension;
		}
		mFilePath = Path.Combine(directory, fileName);
		if (saveToStock || method_3())
		{
			if (!SelectPathOnly)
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

	private bool method_3()
	{
		if (IsExecuteDefaultConfirmSave)
		{
			if (string.IsNullOrEmpty(mFilePath))
			{
				return true;
			}
			if (!File.Exists(mFilePath))
			{
				if (SelectPathOnly || method_4(mFilePath))
				{
					return true;
				}
				return false;
			}
			string fileName = Path.GetFileName(mFilePath);
			MessageBoxResult dialogResult = DialogHelper.ShowMessage(this, string.Format("{0} {1}", fileName, ResourceText("FileAlreadyExists")) + Environment.NewLine + ResourceText("DoYouWantToReplaceIt"), ResourceText("ConfirmSave"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (dialogResult == MessageBoxResult.Yes && (SelectPathOnly || method_4(mFilePath)))
			{
				return true;
			}
			return false;
		}
		if (FuncCustomConfirmSave != null)
		{
			return FuncCustomConfirmSave(this);
		}
		return false;
	}

	private bool method_4(string string_6)
	{
		try
		{
			using (StreamWriter streamWriter = new StreamWriter(new FileStream(string_6, FileMode.Create, FileAccess.Write)))
			{
				streamWriter.Close();
			}
			return true;
		}
		catch (UnauthorizedAccessException)
		{
			DialogHelper.ShowMessage(this, string.Format("{0} {1} {2}", string_6, Environment.NewLine, ResourceText("UnauthorizedAccessException")), ResourceText("ConfirmSave"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void method_5()
	{
		Configuration configuration = Configuration.GetConfiguration();
		if (ApplicationMode == CommonEnums.eApplicationMode.CAD)
		{
			initialDirectory = configuration.OpenFileDialogFolderPath;
		}
		else if (ApplicationMode == CommonEnums.eApplicationMode.CAM)
		{
			initialDirectory = configuration.ExportDirectoryPath;
		}
		DataContext = this;
	}

	public void SetInitialFilePostFix()
	{
		Configuration configuration = Configuration.GetConfiguration();
		if ((ApplicationMode == CommonEnums.eApplicationMode.CAM || ApplicationMode == CommonEnums.eApplicationMode.PipeCam) && configuration != null && configuration.PdfExportSettings.IsAddNumberCounterForFileName && !configuration.PdfExportSettings.IsExcludeFirstFileFromCounting && !FileName.EndsWith(configuration.PdfExportSettings.FileCounterV7.ToString()))
		{
			FileName = $"{txtFileName.Text}{configuration.PdfExportSettings.FileCounterV7}";
		}
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();
}
