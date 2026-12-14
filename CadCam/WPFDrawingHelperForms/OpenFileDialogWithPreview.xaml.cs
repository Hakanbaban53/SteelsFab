using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class OpenFileDialogWithPreview : WindowBase, IDisposable, IComponentConnector
{
	private List<string> list_0 = new List<string>();

	private Dictionary<CommonEnums.FileExtension, string> dictionary_0 = FileManager.GetFilters(CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.ESSI, CommonEnums.FileExtension.NC);

	private WPFCamCanvas wpfcamCanvas_0;

	private UcSheetStockHolding ucSheetStockHolding_0;

	private bool bool_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private List<SheetStockDetails> list_1;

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

	public List<SheetStockDetails> SelectedSSHFilesStockInfo
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		private set
		{
			list_1 = value;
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

	public OpenFileDialogWithPreview(params CommonEnums.FileExtension[] fileExtension_0)
	{
		try
		{
			InitializeComponent();
		}
		catch (Exception)
		{
		}
		try
		{
			dictionary_0 = FileManager.GetFilters(fileExtension_0);
			cmbFileTypes.ItemsSource = FileFilter;
			method_1();
		}
		catch (Exception)
		{
		}
	}

	public OpenFileDialogWithPreview(WPFCamCanvas wpfcamCanvas_1, params CommonEnums.FileExtension[] fileExtension_0)
	{
		try
		{
			InitializeComponent();
		}
		catch (Exception)
		{
		}
		try
		{
			dictionary_0 = FileManager.GetFilters(fileExtension_0);
			wpfcamCanvas_0 = wpfcamCanvas_1;
			cmbFileTypes.ItemsSource = FileFilter;
			method_1();
		}
		catch (Exception)
		{
		}
	}

	private void btnOpen_Click(object sender, RoutedEventArgs e)
	{
		method_4();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		wPFExplorerTree1.imgPreview.SetPreview("");
		list_0.Clear();
		Close();
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		base.OnPreviewKeyDown(e);
		switch (e.Key)
		{
		case Key.Escape:
			e.Handled = true;
			list_0.Clear();
			Close();
			break;
		case Key.Return:
			e.Handled = true;
			method_4();
			break;
		}
	}

	private void method_1()
	{
		cmbFileTypes.SelectedIndex = 0;
		UcDesktopFolderBrowser ucDesktopFolderBrowser = wPFExplorerTree1;
		ucDesktopFolderBrowser.SelectedItemChanged = (UcDesktopFolderBrowser.delSelectedItemChanged)Delegate.Combine(ucDesktopFolderBrowser.SelectedItemChanged, new UcDesktopFolderBrowser.delSelectedItemChanged(method_2));
		wPFExplorerTree1.FileExplorer.OnFileDoubleClick += method_3;
	}

	private void method_2()
	{
		object selectedItem = cmbFileTypes.SelectedItem;
		if (selectedItem != null)
		{
			KeyValuePair<CommonEnums.FileExtension, string> keyValuePair = (KeyValuePair<CommonEnums.FileExtension, string>)selectedItem;
			wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, FileManager.GetSearchPattern(keyValuePair.Key));
		}
	}

	private void method_3()
	{
		list_0.Clear();
		if (!wPFExplorerTree1.imgPreview.DrawingObjects.IsNullOrEmpty())
		{
			method_6(wPFExplorerTree1.FileExplorer.SelectedFilePath);
		}
		if (!wPFExplorerTree1.IsPreviewReady)
		{
			wPFExplorerTree1.CancelTask();
		}
		method_5();
	}

	private void method_4()
	{
		object selectedItem = cmbFileTypes.SelectedItem;
		if (selectedItem == null)
		{
			return;
		}
		CommonEnums.FileExtension key = ((KeyValuePair<CommonEnums.FileExtension, string>)selectedItem).Key;
		string fileExtension = FileManager.GetFileExtension(key);
		if (!(fileExtension == ".CCA") && !(fileExtension == ".NEST"))
		{
			if (wPFExplorerTree1.FileExplorer.SelectedFilePaths == null || wPFExplorerTree1.FileExplorer.SelectedFilePaths.Count == 0
				|| (key != CommonEnums.FileExtension.IMAGE && wPFExplorerTree1.imgPreview.DrawingObjects.IsNullOrEmpty()))
			{
				return;
			}
			wPFExplorerTree1.FileExplorer.SelectedFilePaths.ForEach((string string_0) =>
			{
				method_6(string_0);
			});
		}
		else
		{
			if (ucSheetStockHolding_0 == null)
			{
				return;
			}
			List<string> selectedSheets = ucSheetStockHolding_0.GetSelectedSheets();
			if (selectedSheets == null)
			{
				return;
			}
			SelectedSSHFilesStockInfo = ucSheetStockHolding_0.SelectedSheetStockList;
			MaterialThicknessId = ucSheetStockHolding_0.GetMaterialThicknessId();
			selectedSheets.ForEach((string string_0) =>
			{
				method_6(string_0);
			});
		}
		method_5();
	}

	private void method_5()
	{
		if (list_0.Count > 0)
		{
			DialogResult = true;
			Configuration configuration = Configuration.GetConfiguration();
			configuration.OpenFileDialogFolderPath = wPFExplorerTree1.SelectedImagePath;
			Configuration.Save(configuration);
			Configuration.ReadAndUpdateLastJobConfig();
		}
		Close();
	}

	private void method_6(string string_0)
	{
		if (File.Exists(string_0) && !list_0.Contains(string_0))
		{
			list_0.Add(string_0);
		}
	}

	public void Dispose()
	{
		method_9();
		Close();
	}

	private void cmbFileTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object selectedItem = cmbFileTypes.SelectedItem;
		if (selectedItem != null)
		{
			KeyValuePair<CommonEnums.FileExtension, string> keyValuePair = (KeyValuePair<CommonEnums.FileExtension, string>)selectedItem;
			if (keyValuePair.Key == CommonEnums.FileExtension.CCA)
			{
				method_7();
				return;
			}
			method_8();
			wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, FileManager.GetSearchPattern(keyValuePair.Key));
		}
	}

	private void WindowBase_ContentRendered(object sender, EventArgs e)
	{
		wPFExplorerTree1.SetSelectedFilePath(Configuration.GetConfiguration().OpenFileDialogFolderPath);
	}

	private void method_7()
	{
		wPFExplorerTree1.Visibility = Visibility.Collapsed;
		spContainer.Visibility = Visibility.Visible;
		if (ucSheetStockHolding_0 == null)
		{
			ucSheetStockHolding_0 = new UcSheetStockHolding(wpfcamCanvas_0);
			spContainer.Children.Add(ucSheetStockHolding_0);
		}
	}

	private void method_8()
	{
		wPFExplorerTree1.Visibility = Visibility.Visible;
		spContainer.Visibility = Visibility.Collapsed;
	}

	private void method_9()
	{
		if (ucSheetStockHolding_0 != null)
		{
			ucSheetStockHolding_0.Dispose();
			ucSheetStockHolding_0 = null;
		}
		if (wPFExplorerTree1 != null)
		{
			UcDesktopFolderBrowser ucDesktopFolderBrowser = wPFExplorerTree1;
			ucDesktopFolderBrowser.SelectedItemChanged = (UcDesktopFolderBrowser.delSelectedItemChanged)Delegate.Remove(ucDesktopFolderBrowser.SelectedItemChanged, new UcDesktopFolderBrowser.delSelectedItemChanged(method_2));
			wPFExplorerTree1.FileExplorer.OnFileDoubleClick -= method_3;
			wPFExplorerTree1.Dispose();
			wPFExplorerTree1 = null;
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_10(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private void method_11(string string_0)
	{
		method_6(string_0);
	}

	[CompilerGenerated]
	private void method_12(string string_0)
	{
		method_6(string_0);
	}
}
