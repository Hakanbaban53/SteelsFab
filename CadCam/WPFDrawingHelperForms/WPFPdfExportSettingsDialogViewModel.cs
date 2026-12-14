using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class WPFPdfExportSettingsDialogViewModel : INotifyPropertyChanged
{
	public delegate void CloseDialog(bool? nullable_0);

	private bool bool_0;

	private bool bool_1;

	private bool bool_2;

	private bool bool_3;

	private bool bool_4;

	private bool bool_5;

	private bool bool_6;

	private string string_0;

	private Color color_0;

	private ImageSource imageSource_0;

	private List<CAMShapeTool> list_0;

	private List<IDrawObject> list_1;

	private ToolPath toolPath_0;

	private SizeF sizeF_0;

	private CloseDialog closeDialog_0;

	public bool ExportToExcel;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	[CompilerGenerated]
	private System.Windows.Input.ICommand icommand_0;

	[CompilerGenerated]
	private System.Windows.Input.ICommand icommand_1;

	[CompilerGenerated]
	private System.Windows.Input.ICommand icommand_2;

	[CompilerGenerated]
	private RemnantTool remnantTool_0;

	[CompilerGenerated]
	private ObservableCollection<PdfExportPartInfos> observableCollection_0;

	[CompilerGenerated]
	private static Func<bool> func_0;

	[CompilerGenerated]
	private static Func<bool> func_1;

	[CompilerGenerated]
	private static Func<bool> func_2;

	[CompilerGenerated]
	private static Func<PdfExportPartInfos, IPartInfo> func_3;

	[CompilerGenerated]
	private static Func<PdfExportPartInfos, string> func_4;

	public bool ShowOnlyLeadGeneratedParts
	{
		get
		{
			return bool_6;
		}
		set
		{
			bool_6 = value;
			OnPropertyChanged("ShowOnlyLeadGeneratedParts");
			method_0();
		}
	}

	public bool IsFillColorAllowed
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
			OnPropertyChanged("IsFillColorAllowed");
			method_0();
		}
	}

	public bool IsDrawToolPathAllowed
	{
		get
		{
			return bool_1;
		}
		set
		{
			bool_1 = value;
			OnPropertyChanged("IsDrawToolPathAllowed");
			method_0();
		}
	}

	public Color NumbersFillColor
	{
		get
		{
			return color_0;
		}
		set
		{
			color_0 = value;
			OnPropertyChanged("NumbersFillColor");
			method_0();
		}
	}

	public bool IsAddNumbersAllowed
	{
		get
		{
			return bool_2;
		}
		set
		{
			bool_2 = value;
			OnPropertyChanged("IsAddNumbersAllowed");
			method_0();
		}
	}

	public bool ShowCuttingCost
	{
		get
		{
			return bool_3;
		}
		set
		{
			bool_3 = value;
			OnPropertyChanged("ShowCuttingCost");
		}
	}

	public bool ShowTotalCutList
	{
		get
		{
			return bool_4;
		}
		set
		{
			bool_4 = value;
			OnPropertyChanged("ShowTotalCutList");
		}
	}

	public bool ShowExtraCutting
	{
		get
		{
			return bool_5;
		}
		set
		{
			bool_5 = value;
			OnPropertyChanged("ShowExtraCutting");
		}
	}

	public string CustomerName
	{
		get
		{
			return string_0;
		}
		set
		{
			string_0 = value;
			OnPropertyChanged("CustomerName");
		}
	}

	public System.Windows.Input.ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return icommand_0;
		}
		[CompilerGenerated]
		private set
		{
			icommand_0 = value;
		}
	}

	public System.Windows.Input.ICommand ExportPdfCommand
	{
		[CompilerGenerated]
		get
		{
			return icommand_1;
		}
		[CompilerGenerated]
		private set
		{
			icommand_1 = value;
		}
	}

	public System.Windows.Input.ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return icommand_2;
		}
		[CompilerGenerated]
		private set
		{
			icommand_2 = value;
		}
	}

	public PdfExportSettings PdfExportSettings
	{
		get
		{
			PdfExportSettings defaultPdfExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
			defaultPdfExportSettings.IsAddNumbersAllowed = IsAddNumbersAllowed;
			defaultPdfExportSettings.IsDrawToolPathAllowed = IsDrawToolPathAllowed;
			defaultPdfExportSettings.IsFillColorAllowed = IsFillColorAllowed;
			defaultPdfExportSettings.NumbersFillColor = NumbersFillColor;
			defaultPdfExportSettings.ShowCuttingCost = ShowCuttingCost;
			defaultPdfExportSettings.ShowTotalCutList = ShowTotalCutList;
			defaultPdfExportSettings.ShowExtraCutting = ShowExtraCutting;
			defaultPdfExportSettings.CustomerName = CustomerName;
			defaultPdfExportSettings.PartNotes = PdfExportPartInfos.ToDictionary((PdfExportPartInfos pdfExportPartInfos_0) => pdfExportPartInfos_0.PartInfo, (PdfExportPartInfos pdfExportPartInfos_0) => pdfExportPartInfos_0.Note);
			defaultPdfExportSettings.ShowOnlyLeadGeneratedParts = ShowOnlyLeadGeneratedParts;
			return defaultPdfExportSettings;
		}
		set
		{
			IsAddNumbersAllowed = value.IsAddNumbersAllowed;
			IsDrawToolPathAllowed = value.IsDrawToolPathAllowed;
			IsFillColorAllowed = value.IsFillColorAllowed;
			NumbersFillColor = value.NumbersFillColor;
			ShowCuttingCost = value.ShowCuttingCost;
			ShowTotalCutList = value.ShowTotalCutList;
			ShowExtraCutting = value.ShowExtraCutting;
			CustomerName = value.CustomerName;
			ShowOnlyLeadGeneratedParts = value.ShowOnlyLeadGeneratedParts.Value;
		}
	}

	public ImageSource PdfImageSource
	{
		get
		{
			return imageSource_0;
		}
		set
		{
			imageSource_0 = value;
			OnPropertyChanged("PdfImageSource");
		}
	}

	public List<CAMShapeTool> CamShapes
	{
		get
		{
			return list_0;
		}
		set
		{
			list_0 = value;
			OnPropertyChanged("CamShapes");
			method_0();
		}
	}

	public List<IDrawObject> InformerObjs
	{
		get
		{
			return list_1;
		}
		set
		{
			list_1 = value;
			OnPropertyChanged("InformerObjs");
			method_0();
		}
	}

	public ToolPath LeadObject
	{
		get
		{
			return toolPath_0;
		}
		set
		{
			toolPath_0 = value;
			OnPropertyChanged("LeadObject");
			method_0();
		}
	}

	public RemnantTool RemnantShape
	{
		[CompilerGenerated]
		get
		{
			return remnantTool_0;
		}
		[CompilerGenerated]
		set
		{
			remnantTool_0 = value;
		}
	}

	public SizeF SheetSize
	{
		get
		{
			return sizeF_0;
		}
		set
		{
			sizeF_0 = value;
			OnPropertyChanged("SheetSize");
			method_0();
		}
	}

	public ObservableCollection<PdfExportPartInfos> PdfExportPartInfos
	{
		[CompilerGenerated]
		get
		{
			return observableCollection_0;
		}
		[CompilerGenerated]
		set
		{
			observableCollection_0 = value;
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

	public event CloseDialog ClosedDialog
	{
		add
		{
			CloseDialog closeDialog = closeDialog_0;
			CloseDialog closeDialog2;
			do
			{
				closeDialog2 = closeDialog;
				CloseDialog value2 = (CloseDialog)Delegate.Combine(closeDialog2, value);
				closeDialog = Interlocked.CompareExchange(ref closeDialog_0, value2, closeDialog2);
			}
			while ((object)closeDialog != closeDialog2);
		}
		remove
		{
			CloseDialog closeDialog = closeDialog_0;
			CloseDialog closeDialog2;
			do
			{
				closeDialog2 = closeDialog;
				CloseDialog value2 = (CloseDialog)Delegate.Remove(closeDialog2, value);
				closeDialog = Interlocked.CompareExchange(ref closeDialog_0, value2, closeDialog2);
			}
			while ((object)closeDialog != closeDialog2);
		}
	}

	public WPFPdfExportSettingsDialogViewModel()
	{
		if (!(bool)DesignerProperties.IsInDesignModeProperty.GetMetadata(typeof(DependencyObject)).DefaultValue)
		{
			PdfExportSettings defaultPdfExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
			IsFillColorAllowed = defaultPdfExportSettings.IsFillColorAllowed;
			IsDrawToolPathAllowed = defaultPdfExportSettings.IsDrawToolPathAllowed;
			IsAddNumbersAllowed = defaultPdfExportSettings.IsAddNumbersAllowed;
			ShowCuttingCost = defaultPdfExportSettings.ShowCuttingCost;
			ShowTotalCutList = defaultPdfExportSettings.ShowTotalCutList;
			ShowExtraCutting = defaultPdfExportSettings.ShowExtraCutting;
			CustomerName = defaultPdfExportSettings.CustomerName;
			PdfExportPartInfos = new ObservableCollection<PdfExportPartInfos>();
			ExportExcelCommand = new Class2447(method_1, () => true);
			ExportPdfCommand = new Class2447(method_2, () => true);
			CancelCommand = new Class2447(Cancel, () => true);
		}
	}

	private void method_0()
	{
		if (CamShapes != null && CamShapes.Count != 0)
		{
			PdfImageSource = WPFStaticCanvas.GetBitmapImageFromCamShapesForPdf(CamShapes, InformerObjs, LeadObject, RemnantShape, new Size(700.0, 300.0), SheetSize, PdfExportSettings, bool_0: false);
		}
	}

	private void method_1()
	{
		ExportToExcel = true;
		if (closeDialog_0 != null)
		{
			closeDialog_0(true);
		}
	}

	private void method_2()
	{
		if (closeDialog_0 != null)
		{
			closeDialog_0(true);
		}
	}

	private void Cancel()
	{
		if (closeDialog_0 != null)
		{
			closeDialog_0(false);
		}
	}

	public void OnPropertyChanged(string string_1)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_1));
		}
	}

	[CompilerGenerated]
	private static bool smethod_0()
	{
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_1()
	{
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_2()
	{
		return true;
	}

	[CompilerGenerated]
	private static IPartInfo smethod_3(PdfExportPartInfos pdfExportPartInfos_0)
	{
		return pdfExportPartInfos_0.PartInfo;
	}

	[CompilerGenerated]
	private static string smethod_4(PdfExportPartInfos pdfExportPartInfos_0)
	{
		return pdfExportPartInfos_0.Note;
	}
}
