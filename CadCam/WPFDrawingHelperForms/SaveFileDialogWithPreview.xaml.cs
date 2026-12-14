using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class SaveFileDialogWithPreview : WindowBase, IDisposable, INotifyPropertyChanged, IComponentConnector
{
	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	private string string_0 = string.Empty;

	private List<string> list_0 = new List<string>();

	private Dictionary<CommonEnums.FileExtension, string> dictionary_0 = FileManager.GetFilters(CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.ESSI, CommonEnums.FileExtension.NC);

	private UcDesktopFolderBrowser fileBrowser;
	private readonly Dictionary<CommonEnums.FileExtension, string> fileNames = new();
	private CommonEnums.FileExtension? selectedFormat;
	private string stockDirectory;
	private bool isBlankSheet;

	private Action<UcPreviewImage> renderOutputPreview;

	public Func<SaveFileDialogWithPreview, bool> FuncCustomConfirmSave;

	public bool IsExecuteDefaultConfirmSave = true;

	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private string string_4;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private string string_5;

	[CompilerGenerated]
	private CommonEnums.eApplicationMode eApplicationMode_0;

	public bool ExportEssiOnly
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	public string FileName
	{
		get
		{
			return string_0;
		}
		set
		{
			string_0 = value;
			method_11("FileName");
		}
	}

	private string mInitialDirectory
	{
		[CompilerGenerated]
		get
		{
			return string_4;
		}
		[CompilerGenerated]
		set
		{
			string_4 = value;
		}
	}

	public string InitialDirectory
	{
		get
		{
			return mInitialDirectory;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && Directory.Exists(value))
			{
				mInitialDirectory = value;
			}
		}
	}

	public List<string> SelectedFiles => list_0;

	public int MaterialThicknessId
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public Dictionary<CommonEnums.FileExtension, string> FileFilter
	{
		get
		{
			return dictionary_0;
		}
		set
		{
			dictionary_0 = value;
		}
	}

	private string mFilePath
	{
		[CompilerGenerated]
		get
		{
			return string_5;
		}
		[CompilerGenerated]
		set
		{
			string_5 = value;
		}
	}

	public CommonEnums.eApplicationMode ApplicationMode
	{
		[CompilerGenerated]
		get
		{
			return eApplicationMode_0;
		}
		[CompilerGenerated]
		set
		{
			eApplicationMode_0 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	public SaveFileDialogWithPreview(CommonEnums.eApplicationMode eApplicationMode_1, params CommonEnums.FileExtension[] fileExtension_1)
	{
		InitializeComponent();
		ApplicationMode = eApplicationMode_1;
		dictionary_0 = FileManager.GetFilters(fileExtension_1);
		if (dictionary_0.ContainsKey(CommonEnums.FileExtension.ESSI_PDF))
		{
			dictionary_0[CommonEnums.FileExtension.ESSI_PDF] = "ESSI + PDF (*.MPG, *.PDF)";
		}
		if (dictionary_0.ContainsKey(CommonEnums.FileExtension.ESSI))
		{
			dictionary_0[CommonEnums.FileExtension.ESSI] = "ESSI (*.MPG)";
		}
		method_5();
	}

	public string GetFilePath()
	{
		return mFilePath;
	}

	internal void SetOutputPreview(Action<UcPreviewImage> renderPreview, string sheetSize = null)
	{
		renderOutputPreview = renderPreview;
		previewColumn.Width = new GridLength(0.55, GridUnitType.Star);
		outputPreviewPanel.Visibility = Visibility.Visible;
		if (!string.IsNullOrEmpty(sheetSize))
		{
			outputPreviewSize.Text = sheetSize;
			outputPreviewSize.Visibility = Visibility.Visible;
		}
	}

	internal void SetStockDestination(string directory, bool blankSheet)
	{
		stockDirectory = directory ?? string.Empty;
		isBlankSheet = blankSheet;
	}

	public void Dispose()
	{
		if (fileBrowser != null)
		{
			fileBrowser.SelectedItemChanged -= RefreshFileList;
			fileBrowser.OnFileExplorerSelectionChanged -= wpfFileExplorer_OnSelectionChanged;
			fileBrowser.Dispose();
			fileBrowser = null;
		}
		outputPreview.Dispose();
		Close();
	}

	private void SaveDialog_Loaded(object sender, RoutedEventArgs e)
	{
		if (selectedFormat.HasValue)
		{
			return;
		}
		if (UsesStockLibrary(CommonEnums.FileExtension.CCA) && FileFilter.ContainsKey(CommonEnums.FileExtension.CCA))
		{
			FileFilter[CommonEnums.FileExtension.CCA] = FindResource("NestingSaveFileType").ToString();
			nestingDestination.Text = stockDirectory;
			if (isBlankSheet)
			{
				nestingDescription.SetResourceReference(TextBlock.TextProperty, "BlankSheetSaveDescription");
			}
		}
		cmbFileTypes.ItemsSource = FileFilter;
		var preferredFormat = Configuration.GetConfiguration().DefaultSaveFileTypeExtension;
		var initialFormat = FileFilter.TryGetValue(preferredFormat, out string label)
			? new KeyValuePair<CommonEnums.FileExtension, string>(preferredFormat, label)
			: FileFilter.FirstOrDefault();
		cmbFileTypes.SelectedItem = initialFormat;
		if (selectedFormat is CommonEnums.FileExtension format && !UsesStockLibrary(format))
		{
			SetInitialFilePostFix();
		}
	}

	private void SaveDialog_ContentRendered(object sender, EventArgs e)
	{
		txtFileName.Focus();
		txtFileName.SelectAll();
	}

	private void OutputPreview_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue && renderOutputPreview != null)
		{
			// The preview renderer needs the pane's arranged size.
			Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(() =>
			{
				if (outputPreview is { IsVisible: true, ActualWidth: > 0, ActualHeight: > 0 })
				{
					renderOutputPreview(outputPreview);
				}
			}));
		}
	}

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
				? FindResource("NestingDefaultName").ToString() : initialName;
		}
		selectedFormat = item.Key;
		ExportEssiOnly = item.Key is CommonEnums.FileExtension.ESSI or CommonEnums.FileExtension.NC;
		bool saveToStock = UsesStockLibrary(item.Key);
		nestingPanel.Visibility = saveToStock ? Visibility.Visible : Visibility.Collapsed;
		fileBrowserHost.Visibility = saveToStock ? Visibility.Collapsed : Visibility.Visible;
		SetResourceReference(TitleProperty, saveToStock ? "NestingSaveTitle" : "TitleSave");
		fileNameLabel.SetResourceReference(ContentControl.ContentProperty, saveToStock ? "NestingStockName" : "FileName");
		FileName = fileNames[FileNameGroup(item.Key)];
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
		fileBrowserHost.Content = fileBrowser;
		fileBrowser.SetSelectedFilePath(Directory.Exists(mInitialDirectory) ? mInitialDirectory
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
		string fileName = txtFileName.Text.Trim();
		if (fileName.Length == 0)
		{
			return;
		}
		if (fileName is "." or ".." || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			Common.ShowMessage(this, FindResource("InvalidSaveFileName").ToString(), Title,
				MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
			Configuration configuration = Configuration.GetConfiguration();
			configuration.DefaultSaveFileTypeExtension = format;
			Configuration.Save(configuration);
			Configuration.ReadAndUpdateLastJobConfig();
			DialogResult = true;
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
				if (method_4(mFilePath))
				{
					return true;
				}
				return false;
			}
			string fileName = Path.GetFileName(mFilePath);
			DialogResult dialogResult = Common.ShowMessage(this, string.Format("{0} {1}", fileName, FindResource("FileAlreadyExists")) + Environment.NewLine + FindResource("DoYouWantToReplaceIt").ToString(), FindResource("ConfirmSave").ToString(), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
			if (dialogResult == System.Windows.Forms.DialogResult.Yes && method_4(mFilePath))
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
			Common.ShowMessage(this, string.Format("{0} {1} {2}", string_6, Environment.NewLine, FindResource("UnauthorizedAccessException")), FindResource("ConfirmSave").ToString(), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
			mInitialDirectory = configuration.OpenFileDialogFolderPath;
		}
		else if (ApplicationMode == CommonEnums.eApplicationMode.CAM)
		{
			mInitialDirectory = configuration.ExportDirectoryPath;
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

	private void method_11(string string_6)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_6));
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_12(Type type_0, string string_6)
	{
		return Delegate.CreateDelegate(type_0, this, string_6);
	}
}
