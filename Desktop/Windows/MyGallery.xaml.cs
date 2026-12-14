using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.Desktop;

public partial class MyGallery : WindowBase, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class146
	{
		public UcGalleryPart ucGalleryPart_0;

		public MyGallery myGallery_0;

		public bool method_0(UcGalleryPart ucGalleryPart_1)
		{
			return ucGalleryPart_1.FileName.ToLower() == ucGalleryPart_0.FileName.ToLower();
		}
	}

	public bool IsPerformOperation;

	private bool bool_0;

	[CompilerGenerated]
	private CommonEnums.eMyGalleryMode eMyGalleryMode_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private UcGalleryPart ucGalleryPart_0;

	[CompilerGenerated]
	private List<string> list_0;

	[CompilerGenerated]
	private List<UcGalleryPart> list_1;

	public CommonEnums.eMyGalleryMode MyGalleryMode
	{
		[CompilerGenerated]
		get
		{
			return eMyGalleryMode_0;
		}
		[CompilerGenerated]
		set
		{
			eMyGalleryMode_0 = value;
		}
	}

	public string MyGalleryFileName
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public UcGalleryPart SelectedPanel
	{
		[CompilerGenerated]
		get
		{
			return ucGalleryPart_0;
		}
		[CompilerGenerated]
		set
		{
			ucGalleryPart_0 = value;
		}
	}

	public List<string> SelectedShapesFileNames
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public List<UcGalleryPart> SelectedPanels
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = value;
		}
	}

	public MyGallery(CommonEnums.eMyGalleryMode eMyGalleryMode_1)
	{
		InitializeComponent();
		MyGalleryMode = eMyGalleryMode_1;
		method_2();
		method_1();
	}

	private void method_1()
	{
		switch (MyGalleryMode)
		{
		case CommonEnums.eMyGalleryMode.OPEN:
			btnEdit.Focus();
			break;
		case CommonEnums.eMyGalleryMode.SAVE:
			pnlSave.Visibility = Visibility.Visible;
			pnlEdit.Visibility = Visibility.Collapsed;
			txtFileName.Focus();
			break;
		case CommonEnums.eMyGalleryMode.OpenFromCAM:
			pnlSelect.Visibility = Visibility.Visible;
			pnlEdit.Visibility = Visibility.Collapsed;
			break;
		}
	}

	private void method_2()
	{
		string string_ = "*" + CommonFunction.GetUIMessage("CCA_FILE_EXT");
		if (!Directory.Exists(Common.MyGallery_Path))
		{
			Directory.CreateDirectory(Common.MyGallery_Path);
		}
		FileInfo[] files = FileManager.GetFiles(Common.MyGallery_Path, string_);
		foreach (FileInfo fileInfo in files)
		{
			UcGalleryPart ucGalleryPart = new UcGalleryPart(fileInfo.FullName);
			ucGalleryPart.MouseLeftButtonDown += method_3;
			ucGalleryPart.MouseDoubleClick += method_4;
			mainPanel.Children.Add(ucGalleryPart);
		}
	}

	private void method_3(object sender, MouseButtonEventArgs e)
	{
		UcGalleryPart ucGalleryPart_0 = sender as UcGalleryPart;
		SelectedPanel = ucGalleryPart_0;
		SelectedPanel.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, "ThemeSelected");
		MyGalleryFileName = Common.MyGallery_Path + ucGalleryPart_0.FileName;
		switch (MyGalleryMode)
		{
		case CommonEnums.eMyGalleryMode.OPEN:
			if (SelectedPanel != null)
			{
				foreach (UcGalleryPart child in mainPanel.Children)
				{
					child.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, "ThemeSurface");
				}
			}
			SelectedPanel = ucGalleryPart_0;
			MyGalleryFileName = Common.MyGallery_Path + SelectedPanel.FileName;
			SelectedPanel.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, "ThemeSelected");
			break;
		case CommonEnums.eMyGalleryMode.SAVE:
			txtFileName.Text = Path.GetFileNameWithoutExtension(ucGalleryPart_0.Name);
			break;
		case CommonEnums.eMyGalleryMode.OpenFromCAM:
		{
			if (SelectedPanels == null)
			{
				SelectedPanels = new List<UcGalleryPart>();
			}
			if (SelectedShapesFileNames == null)
			{
				SelectedShapesFileNames = new List<string>();
			}
			UcGalleryPart ucGalleryPart = SelectedPanels.Find((UcGalleryPart ucGalleryPart3) => ucGalleryPart3.FileName.ToLower() == ucGalleryPart_0.FileName.ToLower());
			string text = SelectedShapesFileNames.Find((string string_1) => string_1.ToLower() == MyGalleryFileName.ToLower());
			if (ucGalleryPart != null)
			{
				SelectedPanels.Remove(ucGalleryPart);
				ucGalleryPart_0.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, "ThemeSurface");
			}
			else
			{
				SelectedPanels.Add(ucGalleryPart_0);
			}
			foreach (UcGalleryPart selectedPanel in SelectedPanels)
			{
				selectedPanel.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, "ThemeSelected");
			}
			if (text != null)
			{
				SelectedShapesFileNames.Remove(text);
			}
			else
			{
				SelectedShapesFileNames.Add(MyGalleryFileName);
			}
			break;
		}
		}
	}

	private void method_4(object sender, MouseButtonEventArgs e)
	{
		SelectedPanel = sender as UcGalleryPart;
		MyGalleryFileName = Common.MyGallery_Path + SelectedPanel.FileName;
		switch (MyGalleryMode)
		{
		case CommonEnums.eMyGalleryMode.OPEN:
			IsPerformOperation = true;
			Close();
			break;
		case CommonEnums.eMyGalleryMode.OpenFromCAM:
			IsPerformOperation = true;
			Close();
			break;
		case CommonEnums.eMyGalleryMode.SAVE:
			break;
		}
	}

	private void btnSelect_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedPanel != null)
		{
			IsPerformOperation = true;
			Close();
		}
		else
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECT_FILE"), CommonFunction.GetUIMessage("SELECT_FILE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void btnSelectCancel_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, RoutedEventArgs e)
	{
		method_5();
	}

	private void method_5()
	{
		if (string.IsNullOrEmpty(txtFileName.Text))
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("ENTER_FILE_NAME"), CommonFunction.GetUIMessage("ENTER_FILE_NAME"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		string extension = Path.GetExtension(txtFileName.Text);
		if (extension.ToUpper() == CommonFunction.GetUIMessage("CCA_FILE_EXT"))
		{
			MyGalleryFileName = Common.MyGallery_Path + txtFileName.Text;
		}
		else
		{
			if (!(extension == string.Empty))
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("FILE_FORMAT"), CommonFunction.GetUIMessage("FILE_FORMAT"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			MyGalleryFileName = Common.MyGallery_Path + txtFileName.Text + CommonFunction.GetUIMessage("CCA_FILE_EXT");
		}
		IsPerformOperation = true;
		Close();
	}

	private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			Close();
		}
	}

	[CompilerGenerated]
	private bool method_6(string string_1)
	{
		return string_1.ToLower() == MyGalleryFileName.ToLower();
	}
}
