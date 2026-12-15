using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DialogResult = System.Windows.Forms.DialogResult;
using MessageBoxButtons = System.Windows.Forms.MessageBoxButtons;
using MessageBoxIcon = System.Windows.Forms.MessageBoxIcon;
using System.Windows.Media;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using SteelsCAM.Localization;
using AvImaging = Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Scene3D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CommonResources;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;
using Av = Avalonia.Controls;
using SheetComboBox = Avalonia.Controls.ComboBox;
using SheetTextBox = Avalonia.Controls.TextBox;
using SheetSelectionChangedEventArgs = Avalonia.Controls.SelectionChangedEventArgs;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcOptionDialog : UserControl, INotifyPropertyChanged
{
	public delegate void CloseWindowDelegate();

	private class Class2439 : INotifyPropertyChanged
	{
		[CompilerGenerated]
		private IDrawObject idrawObject_0;

		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private ExtraInfo extraInfo_0;

		public IDrawObject Part
		{
			[CompilerGenerated]
			get
			{
				return idrawObject_0;
			}
			[CompilerGenerated]
			set
			{
				idrawObject_0 = value;
			}
		}

		public string Title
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

		public ExtraInfo ExtraInfo
		{
			[CompilerGenerated]
			get
			{
				return extraInfo_0;
			}
			[CompilerGenerated]
			set
			{
				extraInfo_0 = value;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public string Note
		{
			get => ExtraInfo.Note;
			set
			{
				if (ExtraInfo.Note == value)
					return;
				ExtraInfo.Note = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Note)));
			}
		}

		public string Note1
		{
			get => ExtraInfo.Note1;
			set
			{
				if (ExtraInfo.Note1 == value)
					return;
				ExtraInfo.Note1 = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Note1)));
			}
		}

		public Class2439()
		{
			ExtraInfo = new ExtraInfo();
		}
	}

	[CompilerGenerated]
	private sealed class Class2440
	{
		public Configuration configuration_0;

		public UcOptionDialog ucOptionDialog_0;

		public bool method_0(KeyValuePair<int, double> keyValuePair_0)
		{
			return keyValuePair_0.Key == configuration_0.MaterialThicknessId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2442
	{
		public int int_0;

		public bool method_0(CommonEnums.OptionDialogTabs optionDialogTabs_0)
		{
			return optionDialogTabs_0 == (CommonEnums.OptionDialogTabs)int_0;
		}

		public bool method_1(CommonEnums.OptionDialogTabs optionDialogTabs_0)
		{
			return optionDialogTabs_0 == (CommonEnums.OptionDialogTabs)int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2443
	{
		public SinglePartInfo singlePartInfo_0;

		public bool method_0(Class2439 class2439_0)
		{
			return class2439_0.Part == singlePartInfo_0.Part;
		}
	}

	[CompilerGenerated]
	private sealed class Class2444
	{
		public Class2443 class2443_0;

		public string string_0;

		public bool method_0(NestingShape nestingShape_0)
		{
			return nestingShape_0.ShapeFilePath == string_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2445
	{
		public StringBuilder stringBuilder_0;

		public UcOptionDialog ucOptionDialog_0;

		public void method_0(char char_0)
		{
			stringBuilder_0.Append(ucOptionDialog_0.method_42(char_0));
		}
	}


	private const string string_0 = "starwars";

	private AvImaging.Bitmap pendingPdfLogo;

	private double double_0 = 1500.0 * CommonConstants.MMScan;

	private double double_1 = 3000.0 * CommonConstants.MMScan;

	private MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider_0;

	private MaterialAlternativeLeadSettingsDataProvider materialAlternativeLeadSettingsDataProvider_0;

	private bool bool_0;

	private bool bool_1;

	private StockSheetInfo stockSheetInfo_0;

	private bool bool_2;

	private bool bool_3;

	private bool bool_4;

	private bool bool_5;

	private bool bool_6;

	private EventHandler eventHandler_0;

	public CloseWindowDelegate CloseWindowHandler;

	private double double_2;

	private double double_3;

	private bool bool_7 = true;

	public char[] InvalidFileNameChar;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	private bool bool_9;

	[CompilerGenerated]
	private bool bool_10;

	[CompilerGenerated]
	private bool bool_11;

	[CompilerGenerated]
	private bool bool_12;

	[CompilerGenerated]
	private WPFCamCanvas wpfcamCanvas_0;

	[CompilerGenerated]
	private bool bool_13;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_0;

	[CompilerGenerated]
	private bool bool_14;

	[CompilerGenerated]
	private bool bool_15;

	[CompilerGenerated]
	private string string_2;

	[CompilerGenerated]
	private List<CommonEnums.OptionDialogTabs> list_0;

	[CompilerGenerated]
	private List<IPartInfo> list_1;

	[CompilerGenerated]
	private List<Class2439> list_2;

	[CompilerGenerated]
	private static Func<CommonEnums.OptionDialogTabs, CommonEnums.OptionDialogTabs> func_0;

	[CompilerGenerated]
	private static Predicate<CommonEnums.OptionDialogTabs> predicate_0;

	public bool IsShowBevelTopChanged
	{
		[CompilerGenerated]
		get
		{
			return bool_10;
		}
		[CompilerGenerated]
		private set
		{
			bool_10 = value;
		}
	}

	public bool IsShowBevelSideChanged
	{
		[CompilerGenerated]
		get
		{
			return bool_11;
		}
		[CompilerGenerated]
		private set
		{
			bool_11 = value;
		}
	}

	public bool IsShowBevelBottomChanged
	{
		[CompilerGenerated]
		get
		{
			return bool_12;
		}
		[CompilerGenerated]
		private set
		{
			bool_12 = value;
		}
	}

	public WPFCamCanvas CamCanvas
	{
		[CompilerGenerated]
		get
		{
			return wpfcamCanvas_0;
		}
		[CompilerGenerated]
		set
		{
			wpfcamCanvas_0 = value;
		}
	}

	public bool IsLeadSettingsDialog
	{
		[CompilerGenerated]
		get
		{
			return bool_13;
		}
		[CompilerGenerated]
		set
		{
			bool_13 = value;
		}
	}

	private CAMShapeTool _SheetCamShape
	{
		[CompilerGenerated]
		get
		{
			return camshapeTool_0;
		}
		[CompilerGenerated]
		set
		{
			camshapeTool_0 = value;
		}
	}

	private bool _CanGenerate3DSheet
	{
		[CompilerGenerated]
		get
		{
			return bool_14;
		}
		[CompilerGenerated]
		set
		{
			bool_14 = value;
		}
	}

	private int CurrentMachineId
	{
		get
		{
			if (cmbMachine.SelectedIndex != -1 && cmbMachine.SelectedItem != null)
			{
				return ((KeyValuePair<int, string>)cmbMachine.SelectedItem).Key;
			}
			return -1;
		}
	}

	private int CurrentMaterialId
	{
		get
		{
			if (cmbMateril.SelectedIndex != -1 && cmbMateril.SelectedItem != null)
			{
				return ((KeyValuePair<int, string>)cmbMateril.SelectedItem).Key;
			}
			return -1;
		}
	}

	private int CurrentMaterialTypeId
	{
		get
		{
			if (cmbMaterilType.SelectedIndex != -1 && cmbMaterilType.SelectedItem != null)
			{
				return ((KeyValuePair<int, string>)cmbMaterilType.SelectedItem).Key;
			}
			return -1;
		}
	}

	private int CurrentMaterialThicknessId
	{
		get
		{
			if (cmbThickness.SelectedIndex != -1 && cmbThickness.SelectedItem != null)
			{
				return ((KeyValuePair<int, double>)cmbThickness.SelectedItem).Key;
			}
			return -1;
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return tabControl.SelectedIndex;
		}
		set
		{
			tabControl.SelectedIndex = value;
		}
	}

	public ItemCollection TabControlItems => tabControl.Items;

	public bool IsContinuous
	{
		[CompilerGenerated]
		get
		{
			return bool_15;
		}
		[CompilerGenerated]
		set
		{
			bool_15 = value;
		}
	}

	public double DistanceBwShapes => ReadNumber(txtDistanceBetweenShapes.Text).Value;

	public double CuttingOffset => double.Parse(txtCuttingOffset.Text);

	public double SheetWidth
	{
		get
		{
			return double_2;
		}
		set
		{
			double_2 = value;
			OnPropertyChanged("SheetWidth");
		}
	}

	public double SheetHeight
	{
		get
		{
			return double_3;
		}
		set
		{
			double_3 = value;
			OnPropertyChanged("SheetHeight");
		}
	}

	public bool IsNewTorch
	{
		get
		{
			return bool_7;
		}
		set
		{
			bool_7 = value;
			OnPropertyChanged("IsNewTorch");
		}
	}

	public double SheetLeftMargin => double.Parse(txtSheetLeftMargin.Text);

	public double SheetRightMargin => double.Parse(txtSheetRightMargin.Text);

	public double SheetTopMargin => double.Parse(txtSheetTopMargin.Text);

	public double SheetBottomMargin => double.Parse(txtSheetBottomMargin.Text);

	private string currentLanguage
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	private List<CommonEnums.OptionDialogTabs> OptionDialogTabs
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

	private List<IPartInfo> mPartInfos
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

	private List<Class2439> mPartInfosList
	{
		[CompilerGenerated]
		get
		{
			return list_2;
		}
		[CompilerGenerated]
		set
		{
			list_2 = value;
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

	public event EventHandler SettingsChanged
	{
		add
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	private Av.CheckBox chbPartCuttingTime => pdfReportSettings.chbPartCuttingTime;
	private Av.CheckBox chbLeadInOutTime => pdfReportSettings.chbLeadInOutTime;
	private Av.CheckBox chbRapidTraverseTime => pdfReportSettings.chbRapidTraverseTime;
	private Av.CheckBox chbShowExtraCutting => pdfReportSettings.chbShowExtraCutting;
	private Av.CheckBox chbShowCost => pdfReportSettings.chbShowCost;
	private Av.CheckBox chbShowOnlyLeadGeneratedObjects => pdfReportSettings.chbShowOnlyLeadGeneratedObjects;
	private Av.CheckBox chbIsAddNumbersAllowed => pdfReportSettings.chbIsAddNumbersAllowed;
	private Av.CheckBox chbIsFillColorAllowed => pdfReportSettings.chbIsFillColorAllowed;
	private Av.CheckBox chbIsDrawToolPathAllowed => pdfReportSettings.chbIsDrawToolPathAllowed;
	private Av.CheckBox chbSavePdfSeparately => pdfReportSettings.chbSavePdfSeparately;
	private Av.CheckBox chbShowPartBarcode => pdfReportSettings.chbShowPartBarcode;
	private Av.CheckBox chbPdfShowTotalJobList => pdfReportSettings.chbPdfShowTotalJobList;
	private Av.CheckBox chbTotalCutList => pdfReportSettings.chbTotalCutList;
	private Av.TextBox txtCustomerName => pdfReportSettings.txtCustomerName;
	private CanvasColorPicker cpPdfNumberColor => pdfReportSettings.cpPdfNumberColor;
	private Av.Image imgLogo => pdfReportSettings.imgLogo;
	private Av.Button btnLogo => pdfReportSettings.btnLogo;
	private Av.DataGrid dgvShapeDetails => pdfReportSettings.dgvShapeDetails;
	private Av.CheckBox chbExPartCuttingTime => excelReportSettings.chbExPartCuttingTime;
	private Av.CheckBox chbExLeadInOutTime => excelReportSettings.chbExLeadInOutTime;
	private Av.CheckBox chbExRapidTraverseTime => excelReportSettings.chbExRapidTraverseTime;
	private Av.CheckBox chbExShowExtraCutting => excelReportSettings.chbExShowExtraCutting;
	private Av.CheckBox chbExShowCost => excelReportSettings.chbExShowCost;
	private Av.CheckBox chbExShowOnlyLeadGeneratedObjects => excelReportSettings.chbExShowOnlyLeadGeneratedObjects;
	private CanvasColorPicker cpExcelNumberColor => excelReportSettings.cpExcelNumberColor;
	private Av.CheckBox chbExIsAddNumbersAllowed => excelReportSettings.chbExIsAddNumbersAllowed;
	private Av.CheckBox chbExIsFillColorAllowed => excelReportSettings.chbExIsFillColorAllowed;
	private Av.CheckBox chbExIsDrawToolPathAllowed => excelReportSettings.chbExIsDrawToolPathAllowed;
	private Av.CheckBox chbSaveExcelSeparately => excelReportSettings.chbSaveExcelSeparately;
	private Av.CheckBox chbExShowPartBarcode => excelReportSettings.chbExShowPartBarcode;
	private Av.CheckBox chbExShowTotalJobList => excelReportSettings.chbExShowTotalJobList;
	private Av.CheckBox chbExTotalCutList => excelReportSettings.chbExTotalCutList;
	private Av.DataGrid dgvExShapeDetails => excelReportSettings.dgvExShapeDetails;
	private Av.ComboBox cmbLanguage => displaySettings.cmbLanguage;
	private Av.ComboBox cmbMeasurementUnit => displaySettings.cmbMeasurementUnit;
	private Av.ComboBox cmbRulerStyle => displaySettings.cmbRulerStyle;
	private Av.TextBox txtPointRadius => displaySettings.txtPointRadius;
	private Av.TextBox txtZoomFactor => displaySettings.txtZoomFactor;
	private Av.TextBox txtRotationAngle => displaySettings.txtRotationAngle;
	private Av.TextBox txtEssiDistanceTolerance => displaySettings.txtEssiDistanceTolerance;
	private Av.TextBox txtExportDirectoryPath => displaySettings.txtExportDirectoryPath;
	private Av.TextBox txtNestFileLocation => displaySettings.txtNestFileLocation;
	private Av.CheckBox chkShowRuler => displaySettings.chkShowRuler;
	private Av.CheckBox chkShowCrossHairLines => displaySettings.chkShowCrossHairLines;
	private Av.CheckBox chkIsFillPartsDisplay => displaySettings.chkIsFillPartsDisplay;
	private Av.CheckBox chkReverseZoom => displaySettings.chkReverseZoom;
	private CanvasColorPicker cpDwColor => displaySettings.cpDwColor;
	private CanvasColorPicker cpBGColor => displaySettings.cpBGColor;
	private CanvasColorPicker cpSelColor => displaySettings.cpSelColor;
	private CanvasColorPicker cpMarColor => displaySettings.cpMarColor;
	private CanvasColorPicker cpOpenShapeColor => displaySettings.cpOpenShapeColor;
	private CanvasColorPicker cpToolPathColor => displaySettings.cpToolPathColor;
	private CanvasColorPicker cpRemnantColor => displaySettings.cpRemnantColor;
	private CanvasColorPicker cpInvalidRemnantColor => displaySettings.cpInvalidRemnantColor;
	private CanvasColorPicker cpLeadInColor => displaySettings.cpLeadInColor;
	private CanvasColorPicker cpLeadOutColor => displaySettings.cpLeadOutColor;
	private CanvasColorPicker cpDimensionColor => displaySettings.cpDimensionColor;
	private CanvasColorPicker cpGuideLineColor => displaySettings.cpGuideLineColor;
	private CanvasColorPicker cpPiercingHoleColor => displaySettings.cpPiercingHoleColor;
	private CanvasColorPicker cpBevelPiercingHoleColor => displaySettings.cpBevelPiercingHoleColor;
	private CanvasColorPicker cpZeroPiercingHoleColor => displaySettings.cpZeroPiercingHoleColor;
	private CanvasColorPicker cpCrossHairLinesColor => displaySettings.cpCrossHairLinesColor;
	private CanvasColorPicker cpTopBevelColor => displaySettings.cpTopBevelColor;
	private CanvasColorPicker cpBottomBevelColor => displaySettings.cpBottomBevelColor;
	private CanvasColorPicker cpCutEdgeColor => displaySettings.cpCutEdgeColor;
	private CanvasColorPicker cpNotCutEdgeColor => displaySettings.cpNotCutEdgeColor;
	private Av.CheckBox cbVertexSnapPoint => objectSnapSettings.cbVertexSnapPoint;
	private Av.CheckBox cbMidSnapPoint => objectSnapSettings.cbMidSnapPoint;
	private Av.CheckBox cbIntersectSnapPoint => objectSnapSettings.cbIntersectSnapPoint;
	private Av.CheckBox cbCenterSnapPoint => objectSnapSettings.cbCenterSnapPoint;
	private Av.CheckBox cbQuadrantSnapPoint => objectSnapSettings.cbQuadrantSnapPoint;
	private Av.CheckBox cbDivisionSnapPoint => objectSnapSettings.cbDivisionSnapPoint;
	private Av.CheckBox cbPerpendicularSnapPoint => objectSnapSettings.cbPerpendicularSnapPoint;
	private Av.CheckBox cbTangentSnapPoint => objectSnapSettings.cbTangentSnapPoint;
	private Av.CheckBox cbNearestSnapPoint => objectSnapSettings.cbNearestSnapPoint;
	private Av.CheckBox cbNodeSnapPoint => objectSnapSettings.cbNodeSnapPoint;
	private Av.CheckBox cbTemporaryTrackSnapPoint => objectSnapSettings.cbTemporaryTrackSnapPoint;
	private Av.CheckBox cbExtensionSnapPoint => objectSnapSettings.cbExtensionSnapPoint;
	private Av.RadioButton rbAutomatic => objectSnapSettings.rbAutomatic;
	private Av.RadioButton rbShiftToAcquire => objectSnapSettings.rbShiftToAcquire;
	private Av.RadioButton rbTrackOrthogonalOnly => objectSnapSettings.rbTrackOrthogonalOnly;
	private Av.RadioButton rbTrackAllPolarAngles => objectSnapSettings.rbTrackAllPolarAngles;
	private Av.TextBox txtPolarDistance => objectSnapSettings.txtPolarDistance;
	private Av.TextBox txtIncrementAngle => objectSnapSettings.txtIncrementAngle;
	private Av.ListBox lbIncrementTrackAngles => objectSnapSettings.lbIncrementTrackAngles;
	private CanvasColorPicker cpSnapPointColor => objectSnapSettings.cpSnapPointColor;
	private CanvasColorPicker cpAcquiredSnapPointColor => objectSnapSettings.cpAcquiredSnapPointColor;
	private CanvasColorPicker cpTrackLineColor => objectSnapSettings.cpTrackLineColor;
	private UcLeadSettings leadSettings => leadInOutSettings.leadSettings;
	private Av.CheckBox chkUseOffsetFromDatabase => leadInOutSettings.chkUseOffsetFromDatabase;
	private Av.CheckBox chkAllowLeadInOutPointOutsideCanvas => leadInOutSettings.chkAllowLeadInOutPointOutsideCanvas;
	private Av.CheckBox chkZeroLeadInOut => leadInOutSettings.chkZeroLeadInOut;
	private Av.CheckBox chkManualLeadInput => leadInOutSettings.chkManualLeadInput;
	private Av.CheckBox chkUseLeadSettingsFromDB => leadInOutSettings.chkUseLeadSettingsFromDB;
	private Av.TextBox txtCuttingOffset => leadInOutSettings.txtCuttingOffset;
	private Av.NumericUpDown udLeadThickness => leadInOutSettings.udLeadThickness;
	private bool initialized;
	private CommonEnums.eApplicationMode CurrentApplicationMode { get; set; }
	private Av.RadioButton rbtnOuterStrategy1 => outerCuttingStrategySettings.rbtnOuterStrategy1;
	private Av.RadioButton rbtnOuterStrategy2 => outerCuttingStrategySettings.rbtnOuterStrategy2;
	private Av.RadioButton rbtnOuterStrategy3 => outerCuttingStrategySettings.rbtnOuterStrategy3;
	private Av.RadioButton rbtnOuterStrategy4 => outerCuttingStrategySettings.rbtnOuterStrategy4;
	private Av.RadioButton rbOuterXPlusYPlus => outerCuttingStrategySettings.rbOuterXPlusYPlus;
	private Av.RadioButton rbOuterXPlusYMinus => outerCuttingStrategySettings.rbOuterXPlusYMinus;
	private Av.RadioButton rbOuterXMinusYPlus => outerCuttingStrategySettings.rbOuterXMinusYPlus;
	private Av.RadioButton rbOuterXMinusYMinus => outerCuttingStrategySettings.rbOuterXMinusYMinus;
	private Av.RadioButton rbtnInnerStrategy1 => innerCuttingStrategySettings.rbtnInnerStrategy1;
	private Av.RadioButton rbtnInnerStrategy2 => innerCuttingStrategySettings.rbtnInnerStrategy2;
	private Av.RadioButton rbtnInnerStrategy3 => innerCuttingStrategySettings.rbtnInnerStrategy3;
	private Av.RadioButton rbtnInnerStrategy4 => innerCuttingStrategySettings.rbtnInnerStrategy4;
	private Av.RadioButton rbtnInnerStrategy5 => innerCuttingStrategySettings.rbtnInnerStrategy5;
	private Av.RadioButton rbInnerXPlusYPlus => innerCuttingStrategySettings.rbInnerXPlusYPlus;
	private Av.RadioButton rbInnerXPlusYMinus => innerCuttingStrategySettings.rbInnerXPlusYMinus;
	private Av.RadioButton rbInnerXMinusYPlus => innerCuttingStrategySettings.rbInnerXMinusYPlus;
	private Av.RadioButton rbInnerXMinusYMinus => innerCuttingStrategySettings.rbInnerXMinusYMinus;
	private Av.StackPanel pnlCommonCutStrategy => outerCuttingStrategySettings.pnlCommonCutStrategy;
	private Av.RadioButton rbtnPartCut => outerCuttingStrategySettings.rbtnPartCut;
	private Av.RadioButton rbtnSliceCut => outerCuttingStrategySettings.rbtnSliceCut;
	private Av.CheckBox chkGenerateLeadOppositeToCuttingStrategy => outerCuttingStrategySettings.chkGenerateLeadOppositeToCuttingStrategy;
	private Av.TextBox txtWorkDistance => bevelSettings.txtWorkDistance;
	private Av.CheckBox chkHeightControl => bevelSettings.chkHeightControl;
	private Av.CheckBox chkShowTopBevelObjects => bevelSettings.chkShowTopBevelObjects;
	private Av.CheckBox chkShowSideBevelObjects => bevelSettings.chkShowSideBevelObjects;
	private Av.CheckBox chkShowBottomBevelObjects => bevelSettings.chkShowBottomBevelObjects;
	private Av.CheckBox chkFillPartsWithColor => bevelSettings.chkFillPartsWithColor;
	private Av.RadioButton chkNewTorchType => bevelSettings.chkNewTorchType;
	private Av.RadioButton chkOldTorchType => bevelSettings.chkOldTorchType;
	private Av.ComboBox cmbSimulationKurf => simulationSettings.cmbSimulationKurf;
	private Av.TextBox txtEssiTolerance => simulationSettings.txtEssiTolerance;
	private Av.Grid grdPipeFields => simulationSettings.grdPipeFields;
	private Av.TextBox txtCAxis => simulationSettings.txtCAxis;
	private Av.TextBox txtDAxisMinvalue => simulationSettings.txtDAxisMinvalue;
	private Av.TextBox txtDAxisMaxvalue => simulationSettings.txtDAxisMaxvalue;
	private Av.TextBox txtSegmentLength => simulationSettings.txtSegmentLength;
	private Av.TextBox txtDAIBValue => simulationSettings.txtDAIBValue;
	private Av.CheckBox chkMergeLinesHavingSameDangle => simulationSettings.chkMergeLinesHavingSameDangle;
	private Av.TextBox txtConvertToArcsTolerance => toleranceSettings.txtConvertToArcsTolerance;
	private Av.TextBox txtDetectErrorTolerance => toleranceSettings.txtDetectErrorTolerance;
	private Av.TextBox txtReduceNodesTolerance => toleranceSettings.txtReduceNodesTolerance;
	private Av.CheckBox chkAddNumberCounterForFileName => fileNamingSettings.chkAddNumberCounterForFileName;
	private Av.CheckBox chkExcludeFirstfileFromCounting => fileNamingSettings.chkExcludeFirstfileFromCounting;
	private Av.TextBox txtFileCounter => fileNamingSettings.txtFileCounter;
	private Av.TextBox txtSymbolBetweenFileNameAndNumber => fileNamingSettings.txtSymbolBetweenFileNameAndNumber;
	private Av.TextBlock tbkInvalidFileNameChar => fileNamingSettings.tbkInvalidFileNameChar;
	private Uc3DPartPreview uc3DPartPreview => sheetSizeSettings.uc3DPartPreview;
	private SheetComboBox cmbMachine => sheetSizeSettings.cmbMachine;
	private SheetComboBox cmbMateril => sheetSizeSettings.cmbMateril;
	private SheetComboBox cmbMaterilType => sheetSizeSettings.cmbMaterilType;
	private SheetComboBox cmbThickness => sheetSizeSettings.cmbThickness;
	private SheetTextBox txtSheetWidth => sheetSizeSettings.txtSheetWidth;
	private SheetTextBox txtSheetHeight => sheetSizeSettings.txtSheetHeight;
	private SheetTextBox txtSheetTopMargin => sheetMarginSettings.txtSheetTopMargin;
	private SheetTextBox txtSheetBottomMargin => sheetMarginSettings.txtSheetBottomMargin;
	private SheetTextBox txtSheetLeftMargin => sheetMarginSettings.txtSheetLeftMargin;
	private SheetTextBox txtSheetRightMargin => sheetMarginSettings.txtSheetRightMargin;
	private SheetTextBox txtDistanceBetweenShapes => sheetMarginSettings.txtDistanceBetweenShapes;

	public UcOptionDialog()
	{
		InitializeComponent();
		btnLogo.Click += btnLogo_Click;
		objectSnapSettings.CanvasBackground = cpBGColor.Color;
		cpBGColor.ColorChanged += (_, _) => objectSnapSettings.CanvasBackground = cpBGColor.Color;
		cmbMeasurementUnit.SelectionChanged += cmbMeasurementUnit_SelectionChanged;
		displaySettings.btnExportDirctoryBrowse.Click += btnExportDirctoryBrowse_Click;
		displaySettings.btnNestFileLocation.Click += btnNestFileLocation_Click;
		chkIsFillPartsDisplay.IsCheckedChanged += (_, _) => chkFillPartsWithColor.IsChecked = chkIsFillPartsDisplay.IsChecked;
		objectSnapSettings.btnAddAngle.Click += btnAddAngle_Click;
		objectSnapSettings.btnDeleteAngle.Click += btnDeleteAngle_Click;
		chkUseOffsetFromDatabase.IsCheckedChanged += chkUseOffsetFromDatabase_Unchecked;
		chkZeroLeadInOut.IsCheckedChanged += chkZeroLeadInOut_Checked;
		chkManualLeadInput.IsCheckedChanged += chkManualLeadInput_Checked;
		chkUseLeadSettingsFromDB.IsCheckedChanged += chkUseLeadSettingsFromDB_Unchecked;
		chkFillPartsWithColor.IsCheckedChanged += (sender, args) =>
		{
			if (chkFillPartsWithColor.IsChecked == true)
				chkFillPartsWithColor_Checked(sender, new RoutedEventArgs());
			else
				chkFillPartsWithColor_Unchecked(sender, new RoutedEventArgs());
		};
		txtSymbolBetweenFileNameAndNumber.AddHandler(Av.TextBox.TextInputEvent,
			txtSymbolBetweenFileNameAndNumber_PreviewTextInput, Avalonia.Interactivity.RoutingStrategies.Tunnel);
		cmbMachine.SelectionChanged += cmbMachine_SelectionChanged;
		cmbMateril.SelectionChanged += cmbMateril_SelectionChanged;
		cmbMaterilType.SelectionChanged += cmbMaterilType_SelectionChanged;
		cmbThickness.SelectionChanged += cmbThickness_SelectionChanged;
		txtSheetWidth.TextChanging += SheetSizeChanged;
		txtSheetHeight.TextChanging += SheetSizeChanged;
		sheetSizeSettings.btnSheetStock.Click += btnSheetStock_Click;
		sheetSizeSettings.btnImportDxf.Click += btnImportDxf_Click;
		RefreshAvaloniaSettingsTheme(this, EventArgs.Empty);
		Loaded += (_, _) => AppTheme.Changed += RefreshAvaloniaSettingsTheme;
		Unloaded += (_, _) => AppTheme.Changed -= RefreshAvaloniaSettingsTheme;
		txtSheetHeight.Text = double_0.ToString();
		txtSheetWidth.Text = double_1.ToString();
		SheetHeight = double_0;
		SheetWidth = double_1;
		DataContext = this;
	}

	private void RefreshAvaloniaSettingsTheme(object sender, EventArgs args)
	{
		DialogHelper.ApplyThemeResources(this);
		uc3DPartPreview.RefreshTheme(System.Windows.Application.Current.TryFindResource);
	}

	public void SetLanguangeDictionary()
	{
		DialogHelper.ApplyLocalizedResources(this, "ucoptiondialog");
		leadSettings.RefreshLanguage();
		simulationSettings.Resources["MergeSameDAngle"] = LocalizedText.Get("Cam.MergeSameDAngle");
		fileNamingSettings.Resources["InvalidText"] = LocalizedText.Get("Common.InvalidText");
		if (cmbSimulationKurf.Items.FirstOrDefault() is Av.ComboBoxItem actualKerf)
			actualKerf.Content = OptionText("Real");
	}

	private static string OptionText(string key) => LocalizedText.Get("Wpf.ucoptiondialog." + key);

	private void method_0()
	{
		cmbMachine.ItemsSource = MachineMasterDataProvider.GetMachineMasterDataProvider().GetMachineMastersMachineNames();
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (initialized)
			return;
		initialized = true;
		SetLanguangeDictionary();
		bool_6 = false;
		if (CamCanvas != null)
		{
			CurrentApplicationMode = CamCanvas.CurrentApplicationMode;
		}
		materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
		materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
		method_0();
		method_25();
		method_26();
		method_6();
		txtSheetWidth.Text = SheetWidth.ToString(CultureInfo.InvariantCulture);
		txtSheetHeight.Text = SheetHeight.ToString(CultureInfo.InvariantCulture);
		cmbLanguage.SelectionChanged += cmbLanguage_SelectionChanged;
		method_2();
		method_41();
		_CanGenerate3DSheet = true;
		method_40(null);
		bool_6 = true;
		LoadAutosaveWorkspace();
	}

	private void method_1(bool visible)
	{
		tabSheetSize.IsVisible = visible;
		tabSheetMargins.IsVisible = visible;
		tabLeadInLeadOut.IsVisible = visible;
		tabDisplay.IsVisible = visible;
		tabPdfSettings.IsVisible = visible;
		tabOuterCuttingPathStrategy.IsVisible = visible;
		tabInnerCuttingPathStrategy.IsVisible = visible;
		tabObjectSnap.IsVisible = visible;
		tabBevelCut.IsVisible = visible;
		tabSheetPositionType.IsVisible = visible;
		tabTolerances.IsVisible = visible;
		tabFileManagement.IsVisible = visible;
		tabExcelSettings.IsVisible = visible;
	}

	private void method_2()
	{
		if (autosaveWorkspace || OptionDialogTabs == null)
			return;

		var selected = tabControl.SelectedIndex;
		btnBack.IsEnabled = Enumerable.Range(0, Math.Max(0, selected)).Any(IsTabAvailable);
		btnNext.IsEnabled = selected >= 0 && Enumerable.Range(selected + 1, tabControl.Items.Count - selected - 1).Any(IsTabAvailable);
		btnNext.IsDefault = btnNext.IsEnabled;
		btnUpdate.IsDefault = !btnNext.IsEnabled;
	}

	private bool IsTabAvailable(int index) => tabControl.Items[index] is TabItem { IsVisible: true, IsEnabled: true };

	public void LoadTabs(List<CommonEnums.OptionDialogTabs> list_3)
	{
		if (list_3 == null)
		{
			return;
		}
		method_1(false);
		List<CommonEnums.OptionDialogTabs> collection = list_3.OrderBy((CommonEnums.OptionDialogTabs optionDialogTabs_0) => optionDialogTabs_0).ToList();
		OptionDialogTabs = new List<CommonEnums.OptionDialogTabs>();
		OptionDialogTabs.AddRange(collection);
		foreach (CommonEnums.OptionDialogTabs optionDialogTab in OptionDialogTabs)
		{
			switch (optionDialogTab)
			{
			case CommonEnums.OptionDialogTabs.Display:
				tabDisplay.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.PDFSettings:
				tabPdfSettings.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.ExcelExportSetting:
				tabExcelSettings.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.ObjectSnap:
				tabObjectSnap.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.SheetSize:
				tabSheetSize.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.SheetMargins:
				tabSheetMargins.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.LeadInLeadOut:
				tabLeadInLeadOut.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.BevelCut:
				tabBevelCut.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy:
				tabOuterCuttingPathStrategy.IsVisible = true;
				pnlCommonCutStrategy.IsVisible = false;
				break;
			case CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy:
				tabInnerCuttingPathStrategy.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.SheetPosition:
				tabSheetPositionType.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.Tolerances:
				tabTolerances.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.FileManagement:
				tabFileManagement.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.CuttingPathStrategyWithCommonCut:
				tabOuterCuttingPathStrategy.IsVisible = true;
				pnlCommonCutStrategy.IsVisible = true;
				break;
			case CommonEnums.OptionDialogTabs.All:
				method_1(true);
				break;
			}
		}
		if (OptionDialogTabs.Count == 0)
			return;
		if (OptionDialogTabs.Exists((CommonEnums.OptionDialogTabs optionDialogTabs_0) => optionDialogTabs_0 == CommonEnums.OptionDialogTabs.All))
		{
			tabControl.SelectedIndex = 0;
			return;
		}
		CommonEnums.OptionDialogTabs optionDialogTabs = OptionDialogTabs.First();
		if (optionDialogTabs == CommonEnums.OptionDialogTabs.CuttingPathStrategyWithCommonCut)
		{
			tabControl.SelectedIndex = 8;
		}
		else
		{
			tabControl.SelectedIndex = (int)optionDialogTabs;
		}
	}

	public void MakeTabDisableForInput(int int_0)
	{
		TabItem tabItem = tabControl.Items[int_0] as TabItem;
		if (tabItem == tabSheetSize)
		{
			foreach (var field in new Avalonia.Controls.Control[] { txtSheetWidth, txtSheetHeight, cmbMachine, cmbMateril, cmbMaterilType, cmbThickness })
				field.IsEnabled = false;
			return;
		}
		if (tabItem == tabSheetMargins)
		{
			foreach (var field in new[] { txtSheetTopMargin, txtSheetBottomMargin, txtSheetLeftMargin, txtSheetRightMargin, txtDistanceBetweenShapes })
				field.IsEnabled = false;
			return;
		}
		if (tabItem?.Content is Control content)
			foreach (var field in content.GetLogicalDescendants().OfType<Control>())
				if (field is Av.TextBox or Av.ComboBox)
					field.IsEnabled = false;
	}

	public void MakeSheetOptionsDisable()
	{
		cmbMateril.IsEnabled = false;
		cmbMaterilType.IsEnabled = false;
		cmbThickness.IsEnabled = false;
	}

	public bool IsJobPreparation { get; set; }

	public bool TrySaveAllConfig()
	{
		if (!ValidateSheetMargins())
			return false;

		if (!Configuration.TryCommitSettings(() =>
		{
			Configuration draft = Configuration.Clone();
			CaptureSettings(draft);
			if (IsJobPreparation)
			{
				Configuration.CommitJobSettings(CommonEnums.eApplicationMode.CAM, draft);
			}
			else
			{
				Configuration.CommitApplicationSettings(draft);
				Configuration.ReadAndUpdateLastJobConfig();
				Configuration.UnitConversionForAllByCurrentUnit(draft.MeasurementUnit);
			}
		}))
		{
			return false;
		}
		if (!bool_0 && !bool_1)
		{
			StockManager.RemoveSelection();
		}
		else
		{
			StockManager.SelectedSheetInfo = stockSheetInfo_0;
		}
		return true;
	}

	public void SetToleranceValueInTextBox(double double_4)
	{
		txtDetectErrorTolerance.Text = double_4.ToString();
	}

	public void SetSimulationKerfValueInDropDown(Configuration configuration_0)
	{
		if (cmbSimulationKurf == null || cmbSimulationKurf.Items == null)
		{
			return;
		}
		if (configuration_0.SimulationKerf < 0.0)
		{
			if (configuration_0.IsLaserMachine)
			{
				cmbSimulationKurf.SelectedIndex = 3;
			}
			else
			{
				cmbSimulationKurf.SelectedIndex = 0;
			}
		}
		if (configuration_0.SimulationKerfIsReal)
		{
			cmbSimulationKurf.SelectedIndex = 0;
			return;
		}
		foreach (Av.ComboBoxItem item in cmbSimulationKurf.Items)
		{
			if (item.Content.ToString() == configuration_0.SimulationKerf.ToString())
			{
				cmbSimulationKurf.SelectedItem = item;
				break;
			}
		}
	}

	private void method_3()
	{
		cmbSimulationKurf.Items.Clear();
		var comboBoxItem = new Av.ComboBoxItem { Content = OptionText("Real") };
		cmbSimulationKurf.Items.Add(comboBoxItem);
		CommonEnums.eMeasurementUnit eMeasurementUnit_ = (CommonEnums.eMeasurementUnit)Enum.Parse(typeof(CommonEnums.eMeasurementUnit), cmbMeasurementUnit.SelectedItem.ToString());
		for (int i = 1; i < 6; i++)
		{
			var comboBoxItem2 = new Av.ComboBoxItem();
			comboBoxItem2.Content = ShapeHelper.GetConvertedSimulationKerf(i, eMeasurementUnit_).ToString();
			cmbSimulationKurf.Items.Add(comboBoxItem2);
		}
		comboBoxItem.IsSelected = true;
	}

	private double method_4()
	{
		double result = 0.0;
		if (cmbMaterilType.SelectedItem == null)
		{
			return result;
		}
		char[] array = ((KeyValuePair<int, string>)cmbMaterilType.SelectedItem).Value.ToString().ToCharArray();
		if (array != null && array.Length != 0)
		{
			string text = string.Empty;
			double result2;
			for (int i = 0; i < array.Length && double.TryParse(array[i].ToString(), out result2); i++)
			{
				text += array[i];
			}
			if (string.IsNullOrEmpty(text.Trim()))
			{
				return result;
			}
			return Convert.ToDouble(text);
		}
		return result;
	}

	private void CaptureSettings(Configuration configuration)
	{
		configuration.MachineId = CurrentMachineId;
		configuration.MaterialId = CurrentMaterialId;
		configuration.MaterialTypeId = CurrentMaterialTypeId;
		configuration.MaterialThicknessId = CurrentMaterialThicknessId;
		if (!IsJobPreparation)
		{
			configuration.AllowLeadOutsideSheet = chkAllowLeadInOutPointOutsideCanvas.IsChecked.Value;
			configuration.UseLeadSettingsFromDatabase = true;
			configuration.DoNotShowUseManualLeadInLeadOutSettingsWarning = bool_5;
			configuration.UseManualLeadInLeadOutSettings = chkManualLeadInput.IsChecked.Value;
			configuration.LeadInOutThickness = (double?)udLeadThickness.Value ?? configuration.LeadInOutThickness;
		}
		configuration.SheetLeftMargin = ReadNumber(txtSheetLeftMargin.Text).Value;
		configuration.SheetTopMargin = ReadNumber(txtSheetTopMargin.Text).Value;
		configuration.SheetRightMargin = ReadNumber(txtSheetRightMargin.Text).Value;
		configuration.SheetBottomMargin = ReadNumber(txtSheetBottomMargin.Text).Value;
		configuration.DistanceBetweenShapes = ReadNumber(txtDistanceBetweenShapes.Text).Value;
		configuration.SheetWidth = SheetWidth;
		configuration.SheetHeight = SheetHeight;
		if (chkUseOffsetFromDatabase.IsChecked == true)
		{
			configuration.CuttingOffset = txtCuttingOffset.Text.Trim().ConvertToDoubleSafe();
		}
		else
		{
			MaterialThickness materialThickness = new MaterialThickness();
			configuration.CuttingOffset = materialThickness.GetOffSetValueforSelectedThicknessId(configuration.MaterialThicknessId).ConvertToDouble();
		}
		configuration.UseOffsetFromDatabase = !chkUseOffsetFromDatabase.IsChecked.Value;
		configuration.GenerateLeadOppositeToCuttingStrategy = chkGenerateLeadOppositeToCuttingStrategy.IsChecked.Value;
		if (rbtnOuterStrategy2.IsChecked.Value)
		{
			configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy2;
		}
		else if (rbtnOuterStrategy3.IsChecked.Value)
		{
			configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy3;
		}
		else if (rbtnOuterStrategy4.IsChecked.Value)
		{
			configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy4;
		}
		else
		{
			configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy1;
		}
		if (rbOuterXPlusYPlus.IsChecked == true)
		{
			configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
			configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
		}
		else if (rbOuterXPlusYMinus.IsChecked == true)
		{
			configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
			configuration.YAxisDirection = CommonEnums.AxisDirection.Negetive;
		}
		else if (rbOuterXMinusYPlus.IsChecked == true)
		{
			configuration.XAxisDirection = CommonEnums.AxisDirection.Negetive;
			configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
		}
		else if (rbOuterXMinusYMinus.IsChecked == true)
		{
			configuration.XAxisDirection = CommonEnums.AxisDirection.Negetive;
			configuration.YAxisDirection = CommonEnums.AxisDirection.Negetive;
		}
		if (rbtnSliceCut.IsChecked == true)
		{
			configuration.CommonCutStrategy = CommonEnums.CommonCutType.SliceCut;
		}
		else if (rbtnPartCut.IsChecked == true)
		{
			configuration.CommonCutStrategy = CommonEnums.CommonCutType.PartByPartCut;
		}
		if (rbtnInnerStrategy2.IsChecked.Value)
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy2;
		}
		else if (rbtnInnerStrategy3.IsChecked.Value)
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy3;
		}
		else if (rbtnInnerStrategy4.IsChecked.Value)
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy4;
		}
		else if (rbtnInnerStrategy5.IsChecked.Value)
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy5;
		}
		else
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy1;
		}
		if (rbInnerXPlusYPlus.IsChecked == true)
		{
			configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Positive;
			configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Positive;
		}
		else if (rbInnerXPlusYMinus.IsChecked == true)
		{
			configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Positive;
			configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Negetive;
		}
		else if (rbInnerXMinusYPlus.IsChecked == true)
		{
			configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Negetive;
			configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Positive;
		}
		else if (rbInnerXMinusYMinus.IsChecked == true)
		{
			configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Negetive;
			configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Negetive;
		}
		if (IsJobPreparation)
		{
			if (cmbMachine.SelectedItem is KeyValuePair<int, string> machine)
			{
				configuration.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(machine.Value);
			}
			if (configuration.SimulationKerfIsReal)
			{
				configuration.SimulationKerf = configuration.CuttingOffset;
			}
			return;
		}
		configuration.DrawingColor = ReadPickerColor(cpDwColor);
		configuration.BackgroundColor = ReadPickerColor(cpBGColor);
		configuration.SelectedObjectColor = ReadPickerColor(cpSelColor);
		configuration.MarkingColor = ReadPickerColor(cpMarColor);
		configuration.OpenShapeColor = ReadPickerColor(cpOpenShapeColor);
		configuration.ToolPathColor = ReadPickerColor(cpToolPathColor);
		configuration.RemnantColor = ReadPickerColor(cpRemnantColor);
		configuration.InvalidRemnantColor = ReadPickerColor(cpInvalidRemnantColor);
		configuration.SnapPointColor = ReadPickerColor(cpSnapPointColor);
		configuration.AcquiredSnapPointColor = ReadPickerColor(cpAcquiredSnapPointColor);
		configuration.TrackLineColor = ReadPickerColor(cpTrackLineColor);
		configuration.LeadInColor = ReadPickerColor(cpLeadInColor);
		configuration.LeadOutColor = ReadPickerColor(cpLeadOutColor);
		configuration.DimensionColor = ReadPickerColor(cpDimensionColor);
		configuration.GuideLineColor = ReadPickerColor(cpGuideLineColor);
		configuration.PiercingHoleColor = ReadPickerColor(cpPiercingHoleColor);
		configuration.BevelPiercingHoleColor = ReadPickerColor(cpBevelPiercingHoleColor);
		configuration.ZeroPiercingHoleColor = ReadPickerColor(cpZeroPiercingHoleColor);
		configuration.CrossHairLinesColor = ReadPickerColor(cpCrossHairLinesColor);
		configuration.TopBevelColor = ReadPickerColor(cpTopBevelColor);
		configuration.BottomBevelColor = ReadPickerColor(cpBottomBevelColor);
		configuration.CutEdgeColor = ReadPickerColor(cpCutEdgeColor);
		configuration.NotCutEdgeColor = ReadPickerColor(cpNotCutEdgeColor);
		if (configuration.SnapPointSettings == null)
		{
			configuration.SnapPointSettings = new SnapPointSettings(bool_0: true);
		}
		configuration.SnapPointSettings.VertexSnapPointEnable = cbVertexSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.MidPointSnapPointEnable = cbMidSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.IntersectSnapPointEnable = cbIntersectSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.CenterSnapPointEnable = cbCenterSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.QuadrantSnapPointEnable = cbQuadrantSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.DivisionSnapPointEnable = cbDivisionSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.PerpendicularSnapPointEnable = cbPerpendicularSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.TangentSnapPointEnable = cbTangentSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.NearestSnapPointEnable = cbNearestSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.NodeSnapPointEnable = cbNodeSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.TemporaryTrackSnapPointEnable = cbTemporaryTrackSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.ExtensionSnapPointEnable = cbExtensionSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.IsAcquisitionModeAutomatic = rbAutomatic.IsChecked.Value;
		configuration.SnapPointSettings.TrackOrthogonallyOnly = rbTrackOrthogonalOnly.IsChecked.Value;
		configuration.SnapPointSettings.IncrementAngles = ((lbIncrementTrackAngles.Items == null || lbIncrementTrackAngles.Items.Count == 0) ? new List<double>() : lbIncrementTrackAngles.Items.Cast<double>().ToList());
		if (txtPolarDistance != null && !string.IsNullOrEmpty(txtPolarDistance.Text))
		{
			configuration.SnapPointSettings.PolarDistance = txtPolarDistance.Text.ConvertToDoubleSafe();
		}
		string previousPdfLogo = configuration.PdfExportSettings?.GetCustomerLogoLocalValue() ?? string.Empty;
		configuration.PdfExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
		configuration.PdfExportSettings.IsFillColorAllowed = chbIsFillColorAllowed.IsChecked ?? false;
		configuration.PdfExportSettings.IsDrawToolPathAllowed = chbIsDrawToolPathAllowed.IsChecked ?? false;
		configuration.PdfExportSettings.IsAddNumbersAllowed = chbIsAddNumbersAllowed.IsChecked ?? false;
		configuration.PdfExportSettings.ShowCuttingCost = chbShowCost.IsChecked ?? false;
		configuration.PdfExportSettings.ShowTotalCutList = chbTotalCutList.IsChecked ?? false;
		configuration.PdfExportSettings.ShowExtraCutting = chbShowExtraCutting.IsChecked ?? false;
		configuration.PdfExportSettings.ShowOnlyLeadGeneratedParts = chbShowOnlyLeadGeneratedObjects.IsChecked ?? false;
		configuration.PdfExportSettings.SavePdfSeparately = chbSavePdfSeparately.IsChecked ?? false;
		configuration.PdfExportSettings.ShowPartBarcodeCode = chbShowPartBarcode.IsChecked ?? false;
		configuration.PdfExportSettings.ShowPartCuttingTime = chbPartCuttingTime.IsChecked ?? false;
		configuration.PdfExportSettings.ShowLeadInOutCuttingTime = chbLeadInOutTime.IsChecked ?? false;
		configuration.PdfExportSettings.ShowRapidTraverseTime = chbRapidTraverseTime.IsChecked ?? false;
		configuration.PdfExportSettings.NumbersFillColor = ReadPickerColor(cpPdfNumberColor);
		configuration.PdfExportSettings.CustomerName = txtCustomerName.Text;
		configuration.PdfExportSettings.CustomerLogo = SaveSelectedPdfLogo(previousPdfLogo);
		configuration.PdfExportSettings.ShowTotalJobList = chbPdfShowTotalJobList.IsChecked ?? false;
		configuration.PdfExportSettings.IsAddNumberCounterForFileName = chkAddNumberCounterForFileName.IsChecked ?? true;
		configuration.PdfExportSettings.IsExcludeFirstFileFromCounting = chkExcludeFirstfileFromCounting.IsChecked ?? false;
		configuration.PdfExportSettings.FileCounterV7 = (string.IsNullOrEmpty(txtFileCounter.Text.Trim()) ? 1 : (Convert.ToInt32(txtFileCounter.Text.Trim()).Equals(0) ? 1 : Convert.ToInt32(txtFileCounter.Text.Trim())));
		configuration.PdfExportSettings.SymbolBetweenFileNameAndNumber = txtSymbolBetweenFileNameAndNumber.Text?.Trim() ?? string.Empty;
		configuration.ExcelExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
		configuration.ExcelExportSettings.IsFillColorAllowed = chbExIsFillColorAllowed.IsChecked ?? false;
		configuration.ExcelExportSettings.IsDrawToolPathAllowed = chbExIsDrawToolPathAllowed.IsChecked ?? false;
		configuration.ExcelExportSettings.IsAddNumbersAllowed = chbExIsAddNumbersAllowed.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowCuttingCost = chbExShowCost.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowTotalCutList = chbExTotalCutList.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowExtraCutting = chbExShowExtraCutting.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowOnlyLeadGeneratedParts = chbExShowOnlyLeadGeneratedObjects.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowPartBarcodeCode = chbExShowPartBarcode.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowPartCuttingTime = chbExPartCuttingTime.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowLeadInOutCuttingTime = chbExLeadInOutTime.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowRapidTraverseTime = chbExRapidTraverseTime.IsChecked ?? false;
		configuration.ExcelExportSettings.NumbersFillColor = ReadPickerColor(cpExcelNumberColor);
		configuration.ExcelExportSettings.ShowTotalJobList = chbExShowTotalJobList.IsChecked ?? false;
		configuration.ExcelExportSettings.SavePdfSeparately = chbSaveExcelSeparately.IsChecked ?? false;
		configuration.IsRulerVisible = chkShowRuler.IsChecked ?? false;
		configuration.IsCrossHairLinesVisible = chkShowCrossHairLines.IsChecked ?? false;
		configuration.IsReverseZoom = chkReverseZoom.IsChecked ?? false;
		configuration.RotationAngle = double.Parse(txtRotationAngle.Text);
		configuration.ExportDirectoryPath = ApplicationExtensions.NestedJobsDirectory(txtExportDirectoryPath.Text);
		configuration.SheetStockHoldingDirectoryPath = ApplicationExtensions.NestedJobsDirectory(txtNestFileLocation.Text.Trim());
		configuration.EssiDistanceTolerance = double.Parse(txtEssiDistanceTolerance.Text);
		configuration.PointRadius = double.Parse(txtPointRadius.Text);
		configuration.ZoomFactor = int.Parse(txtZoomFactor.Text);
		if (cmbRulerStyle.SelectedIndex == 0)
		{
			configuration.RulerStyle = CommonEnums.RulerStyle.Thin;
		}
		else if (cmbRulerStyle.SelectedIndex == 1)
		{
			configuration.RulerStyle = CommonEnums.RulerStyle.Thick;
		}
		configuration.BevelSetting.WorkDistance = Convert.ToDouble(txtWorkDistance.Text.Trim());
		configuration.BevelSetting.CuttingAmperage = method_4();
		configuration.BevelSetting.HeightControl = chkHeightControl.IsChecked.Value;
		configuration.ShowBevelTopObjects = chkShowTopBevelObjects.IsChecked ?? false;
		configuration.ShowBevelSideObjects = chkShowSideBevelObjects.IsChecked ?? false;
		configuration.ShowBevelBottomObjects = chkShowBottomBevelObjects.IsChecked ?? false;
		configuration.IsFillPartsWithColor = chkIsFillPartsDisplay.IsChecked ?? false;
		if (chkNewTorchType.IsChecked.Value)
		{
			configuration.IsNewTorch = true;
		}
		else
		{
			configuration.IsNewTorch = false;
		}
		configuration.EssiCodeXYTolerance = txtEssiTolerance.Text.Trim().ConvertToDoubleSafe().RoundToSmallPrecision();
		CommonEnums.eLanguare eLanguare = (CommonEnums.eLanguare)Enum.Parse(typeof(CommonEnums.eLanguare), cmbLanguage.SelectedValue.ToString());
		if (eLanguare != configuration.CurrentLanguage)
		{
			configuration.CurrentLanguage = eLanguare;
		}
		currentLanguage = cmbLanguage.SelectedValue.ToString();
		if (!configuration.DoNotUseMicroJointThicknessFromDatabase)
		{
			MaterialThickness materialThickness2 = new MaterialThickness();
			float microJointThicknessValueByThicknessIdAndTypeId = materialThickness2.GetMicroJointThicknessValueByThicknessIdAndTypeId(configuration.MaterialTypeId, configuration.MaterialThicknessId);
			configuration.MicroJointLength = microJointThicknessValueByThicknessIdAndTypeId;
		}
		method_39();
		if (cmbMachine.SelectedItem != null)
		{
			KeyValuePair<int, string> keyValuePair = (KeyValuePair<int, string>)cmbMachine.SelectedItem;
			if (!string.IsNullOrEmpty(keyValuePair.Value))
			{
				configuration.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(keyValuePair.Value.ToString());
			}
		}
		double cuttingOffset = configuration.CuttingOffset;
		double result = 0.0;
		object content = (cmbSimulationKurf.SelectedItem as Av.ComboBoxItem).Content;
		bool flag = double.TryParse(content.ToString(), out result);
		configuration.SimulationKerf = (flag ? result : cuttingOffset);
		configuration.SimulationKerfIsReal = !flag;
		configuration.ConvertToArcsTolerance = txtConvertToArcsTolerance.Text.ConvertToDoubleSafe();
		configuration.ToleranceValue = txtDetectErrorTolerance.Text.ConvertToDoubleSafe();
		configuration.ReduceNodesTolerance = txtReduceNodesTolerance.Text.ConvertToDoubleSafe();
		double num = txtCAxis.Text.Trim().ConvertToDoubleSafe();
		configuration.PipeCAxis = ((num < -90.0 || num > 450.0) ? (num % 360.0) : num);
		if (configuration.PipeCAxis < -90.0)
		{
			configuration.PipeCAxis = -90.0;
		}
		configuration.PipeMinDAxis = txtDAxisMinvalue.Text.Trim().ConvertToDoubleSafe();
		configuration.PipeMaxDAxis = txtDAxisMaxvalue.Text.Trim().ConvertToDoubleSafe();
		configuration.PipeSegmentLength = txtSegmentLength.Text.Trim().ConvertToDoubleSafe();
		configuration.PipeZeroLeadInOut = chkZeroLeadInOut.IsChecked ?? true;
		double num2 = txtDAIBValue.Text.Trim().ConvertToDoubleSafe();
		configuration.DAngleIncreaseByValue = ((num2 <= 0.0) ? configuration.DAngleIncreaseByValue : num2);
		configuration.MergeLinesHavingSameDAngle = chkMergeLinesHavingSameDangle.IsChecked ?? false;
		CommonEnums.eMeasurementUnit eMeasurementUnit = (CommonEnums.eMeasurementUnit)Enum.Parse(typeof(CommonEnums.eMeasurementUnit), cmbMeasurementUnit.SelectedItem.ToString());
		if (eMeasurementUnit != configuration.MeasurementUnit)
		{
			configuration.SetDraftMeasurementUnit(eMeasurementUnit);
			configuration.SimulationKerf = (flag ? result : configuration.CuttingOffset);
		}
		leadSettings.Save(configuration.UseManualLeadInLeadOutSettings);
		IsShowBevelTopChanged = bool_2 != configuration.ShowBevelTopObjects;
		IsShowBevelSideChanged = bool_3 != configuration.ShowBevelSideObjects;
		IsShowBevelBottomChanged = bool_4 != configuration.ShowBevelBottomObjects;
	}

	private void method_6()
	{
		Configuration configuration_0 = Configuration.Clone();
		bool flag = false;
		txtSheetLeftMargin.Text = configuration_0.SheetLeftMargin.ToString();
		txtSheetTopMargin.Text = configuration_0.SheetTopMargin.ToString();
		txtSheetRightMargin.Text = configuration_0.SheetRightMargin.ToString();
		txtSheetBottomMargin.Text = configuration_0.SheetBottomMargin.ToString();
		txtDistanceBetweenShapes.Text = configuration_0.DistanceBetweenShapes.ToString();
		cmbMachine.SelectedValue = configuration_0.MachineId;
		cmbMateril.SelectedValue = configuration_0.MaterialId;
		cmbMaterilType.SelectedValue = configuration_0.MaterialTypeId;
		if (cmbThickness.Items.OfType<KeyValuePair<int, double>>().Any((KeyValuePair<int, double> keyValuePair_0) => keyValuePair_0.Key == configuration_0.MaterialThicknessId))
		{
			cmbThickness.SelectedValue = configuration_0.MaterialThicknessId;
		}
		if (cmbMachine != null && (cmbMachine.SelectedValue == null || cmbMachine.SelectedIndex < 0) && cmbMachine.Items != null && cmbMachine.Items.Count > 0)
		{
			cmbMachine.SelectedIndex = 0;
		}
		leadSettings.Load(configuration_0.DefaultLeadSettings, configuration_0.AlternativeLeadSettings, configuration_0.MaterialThicknessId);
		chkAllowLeadInOutPointOutsideCanvas.IsChecked = configuration_0.AllowLeadOutsideSheet;
		if (!configuration_0.UseLeadSettingsFromDatabase)
		{
			configuration_0.UseLeadSettingsFromDatabase = true;
		}
		chkUseLeadSettingsFromDB.IsChecked = configuration_0.UseLeadSettingsFromDatabase;
		udLeadThickness.Value = (decimal)configuration_0.LeadInOutThickness;
		txtCuttingOffset.Text = Convert.ToString(configuration_0.CuttingOffset);
		txtCuttingOffset.IsEnabled = !configuration_0.UseOffsetFromDatabase;
		txtDAIBValue.Text = configuration_0.DAngleIncreaseByValue.ToString();
		chkMergeLinesHavingSameDangle.IsChecked = configuration_0.MergeLinesHavingSameDAngle;
		bool_5 = configuration_0.DoNotShowUseManualLeadInLeadOutSettingsWarning;
		chkUseOffsetFromDatabase.IsChecked = !configuration_0.UseOffsetFromDatabase;
		chkManualLeadInput.IsChecked = configuration_0.UseManualLeadInLeadOutSettings;
		if (!chkManualLeadInput.IsChecked.Value)
		{
			method_38(chkManualLeadInput.IsChecked.Value);
		}
		SheetWidth = configuration_0.SheetWidth.RoundToThreePrecision();
		SheetHeight = configuration_0.SheetHeight.RoundToThreePrecision();
		chkGenerateLeadOppositeToCuttingStrategy.IsChecked = configuration_0.GenerateLeadOppositeToCuttingStrategy;
		switch (configuration_0.CuttingStrategy)
		{
		case CommonEnums.CuttingStrategy.Strategy1:
			rbtnOuterStrategy1.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy2:
			rbtnOuterStrategy2.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy3:
			rbtnOuterStrategy3.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy4:
			rbtnOuterStrategy4.IsChecked = true;
			break;
		}
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			rbOuterXPlusYPlus.IsChecked = true;
		}
		else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Negetive)
		{
			rbOuterXPlusYMinus.IsChecked = true;
		}
		else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			rbOuterXMinusYPlus.IsChecked = true;
		}
		else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Negetive)
		{
			rbOuterXMinusYMinus.IsChecked = true;
		}
		if (configuration_0.CommonCutStrategy == CommonEnums.CommonCutType.SliceCut)
		{
			rbtnSliceCut.IsChecked = true;
		}
		else
		{
			rbtnPartCut.IsChecked = true;
		}
		switch (configuration_0.InnerCuttingStrategy)
		{
		case CommonEnums.CuttingStrategy.Strategy1:
			rbtnInnerStrategy1.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy2:
			rbtnInnerStrategy2.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy3:
			rbtnInnerStrategy3.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy4:
			rbtnInnerStrategy4.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy5:
			rbtnInnerStrategy5.IsChecked = true;
			break;
		}
		if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			rbInnerXPlusYPlus.IsChecked = true;
		}
		else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Negetive)
		{
			rbInnerXPlusYMinus.IsChecked = true;
		}
		else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			rbInnerXMinusYPlus.IsChecked = true;
		}
		else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Negetive)
		{
			rbInnerXMinusYMinus.IsChecked = true;
		}
		cpDwColor.Color = ToPickerColor(configuration_0.DrawingColor);
		cpBGColor.Color = ToPickerColor(configuration_0.BackgroundColor);
		cpSelColor.Color = ToPickerColor(configuration_0.SelectedObjectColor);
		cpMarColor.Color = ToPickerColor(configuration_0.MarkingColor);
		cpOpenShapeColor.Color = ToPickerColor(configuration_0.OpenShapeColor);
		cpToolPathColor.Color = ToPickerColor(configuration_0.ToolPathColor);
		cpRemnantColor.Color = ToPickerColor(configuration_0.RemnantColor);
		cpInvalidRemnantColor.Color = ToPickerColor(configuration_0.InvalidRemnantColor);
		cpSnapPointColor.Color = ToPickerColor(configuration_0.SnapPointColor);
		cpTrackLineColor.Color = ToPickerColor(configuration_0.TrackLineColor);
		cpAcquiredSnapPointColor.Color = ToPickerColor(configuration_0.AcquiredSnapPointColor);
		cpLeadInColor.Color = ToPickerColor(configuration_0.LeadInColor);
		cpLeadOutColor.Color = ToPickerColor(configuration_0.LeadOutColor);
		cpDimensionColor.Color = ToPickerColor(configuration_0.DimensionColor);
		cpGuideLineColor.Color = ToPickerColor(configuration_0.GuideLineColor);
		cpPiercingHoleColor.Color = ToPickerColor(configuration_0.PiercingHoleColor);
		cpBevelPiercingHoleColor.Color = ToPickerColor(configuration_0.BevelPiercingHoleColor);
		cpZeroPiercingHoleColor.Color = ToPickerColor(configuration_0.ZeroPiercingHoleColor);
		cpCrossHairLinesColor.Color = ToPickerColor(configuration_0.CrossHairLinesColor);
		cpTopBevelColor.Color = ToPickerColor(configuration_0.TopBevelColor);
		cpBottomBevelColor.Color = ToPickerColor(configuration_0.BottomBevelColor);
		cpCutEdgeColor.Color = ToPickerColor(configuration_0.CutEdgeColor);
		cpNotCutEdgeColor.Color = ToPickerColor(configuration_0.NotCutEdgeColor);
		chbIsFillColorAllowed.IsChecked = configuration_0.PdfExportSettings.IsFillColorAllowed;
		chbIsDrawToolPathAllowed.IsChecked = configuration_0.PdfExportSettings.IsDrawToolPathAllowed;
		chbIsAddNumbersAllowed.IsChecked = configuration_0.PdfExportSettings.IsAddNumbersAllowed;
		chbShowCost.IsChecked = configuration_0.PdfExportSettings.ShowCuttingCost;
		chbTotalCutList.IsChecked = configuration_0.PdfExportSettings.ShowTotalCutList;
		chbShowExtraCutting.IsChecked = configuration_0.PdfExportSettings.ShowExtraCutting;
		chbShowOnlyLeadGeneratedObjects.IsChecked = configuration_0.PdfExportSettings.ShowOnlyLeadGeneratedParts;
		chbSavePdfSeparately.IsChecked = configuration_0.PdfExportSettings.SavePdfSeparately;
		chbShowPartBarcode.IsChecked = configuration_0.PdfExportSettings.ShowPartBarcodeCode;
		chbPartCuttingTime.IsChecked = configuration_0.PdfExportSettings.ShowPartCuttingTime;
		chbLeadInOutTime.IsChecked = configuration_0.PdfExportSettings.ShowLeadInOutCuttingTime;
		chbRapidTraverseTime.IsChecked = configuration_0.PdfExportSettings.ShowRapidTraverseTime;
		cpPdfNumberColor.Color = ToPickerColor(configuration_0.PdfExportSettings.NumbersFillColor);
		txtCustomerName.Text = configuration_0.PdfExportSettings.CustomerName;
		pendingPdfLogo = null;
		ShowPdfLogoPreview(configuration_0.PdfExportSettings);
		chbPdfShowTotalJobList.IsChecked = configuration_0.PdfExportSettings.ShowTotalJobList;
		chkAddNumberCounterForFileName.IsChecked = configuration_0.PdfExportSettings.IsAddNumberCounterForFileName;
		chkExcludeFirstfileFromCounting.IsChecked = configuration_0.PdfExportSettings.IsExcludeFirstFileFromCounting;
		txtSymbolBetweenFileNameAndNumber.Text = configuration_0.PdfExportSettings.SymbolBetweenFileNameAndNumber;
		txtFileCounter.Text = configuration_0.PdfExportSettings.FileCounterV7.ToString();
		chbExIsFillColorAllowed.IsChecked = configuration_0.ExcelExportSettings.IsFillColorAllowed;
		chbExIsDrawToolPathAllowed.IsChecked = configuration_0.ExcelExportSettings.IsDrawToolPathAllowed;
		chbExIsAddNumbersAllowed.IsChecked = configuration_0.ExcelExportSettings.IsAddNumbersAllowed;
		chbExShowCost.IsChecked = configuration_0.ExcelExportSettings.ShowCuttingCost;
		chbExTotalCutList.IsChecked = configuration_0.ExcelExportSettings.ShowTotalCutList;
		chbExShowExtraCutting.IsChecked = configuration_0.ExcelExportSettings.ShowExtraCutting;
		chbExShowOnlyLeadGeneratedObjects.IsChecked = configuration_0.ExcelExportSettings.ShowOnlyLeadGeneratedParts;
		chbExShowPartBarcode.IsChecked = configuration_0.ExcelExportSettings.ShowPartBarcodeCode;
		chbExPartCuttingTime.IsChecked = configuration_0.ExcelExportSettings.ShowPartCuttingTime;
		chbExLeadInOutTime.IsChecked = configuration_0.ExcelExportSettings.ShowLeadInOutCuttingTime;
		chbExRapidTraverseTime.IsChecked = configuration_0.ExcelExportSettings.ShowRapidTraverseTime;
		cpExcelNumberColor.Color = ToPickerColor(configuration_0.ExcelExportSettings.NumbersFillColor);
		chbExShowTotalJobList.IsChecked = configuration_0.ExcelExportSettings.ShowTotalJobList;
		chbSaveExcelSeparately.IsChecked = configuration_0.ExcelExportSettings.SavePdfSeparately;
		chkIsFillPartsDisplay.IsChecked = configuration_0.IsFillPartsWithColor;
		chkShowRuler.IsChecked = configuration_0.IsRulerVisible;
		chkShowCrossHairLines.IsChecked = configuration_0.IsCrossHairLinesVisible;
		chkReverseZoom.IsChecked = configuration_0.IsReverseZoom;
		switch (configuration_0.RulerStyle)
		{
		case CommonEnums.RulerStyle.Thin:
			cmbRulerStyle.SelectedIndex = 0;
			break;
		case CommonEnums.RulerStyle.Thick:
			cmbRulerStyle.SelectedIndex = 1;
			break;
		}
		txtRotationAngle.Text = configuration_0.RotationAngle.ToString();
		txtExportDirectoryPath.Text = configuration_0.ExportDirectoryPath;
		txtNestFileLocation.Text = configuration_0.SheetStockHoldingDirectoryPath;
		txtEssiDistanceTolerance.Text = configuration_0.EssiDistanceTolerance.ToString();
		txtPointRadius.Text = configuration_0.PointRadius.ToString();
		txtZoomFactor.Text = configuration_0.ZoomFactor.ToString();
		cmbMeasurementUnit.SelectedIndex = configuration_0.MeasurementUnit.ConvertToInt16Safe();
		currentLanguage = configuration_0.CurrentLanguage.ToString();
		cmbLanguage.SelectedValue = currentLanguage;
		if (configuration_0.SnapPointSettings != null)
		{
			cbVertexSnapPoint.IsChecked = configuration_0.SnapPointSettings.VertexSnapPointEnable;
			cbMidSnapPoint.IsChecked = configuration_0.SnapPointSettings.MidPointSnapPointEnable;
			cbIntersectSnapPoint.IsChecked = configuration_0.SnapPointSettings.IntersectSnapPointEnable;
			cbCenterSnapPoint.IsChecked = configuration_0.SnapPointSettings.CenterSnapPointEnable;
			cbQuadrantSnapPoint.IsChecked = configuration_0.SnapPointSettings.QuadrantSnapPointEnable;
			cbDivisionSnapPoint.IsChecked = configuration_0.SnapPointSettings.DivisionSnapPointEnable;
			cbPerpendicularSnapPoint.IsChecked = configuration_0.SnapPointSettings.PerpendicularSnapPointEnable;
			cbTangentSnapPoint.IsChecked = configuration_0.SnapPointSettings.TangentSnapPointEnable;
			cbNearestSnapPoint.IsChecked = configuration_0.SnapPointSettings.NearestSnapPointEnable;
			cbNodeSnapPoint.IsChecked = configuration_0.SnapPointSettings.NodeSnapPointEnable;
			cbTemporaryTrackSnapPoint.IsChecked = configuration_0.SnapPointSettings.TemporaryTrackSnapPointEnable;
			cbExtensionSnapPoint.IsChecked = configuration_0.SnapPointSettings.ExtensionSnapPointEnable;
			if (configuration_0.SnapPointSettings.IsAcquisitionModeAutomatic)
			{
				rbAutomatic.IsChecked = true;
			}
			else
			{
				rbShiftToAcquire.IsChecked = true;
			}
			if (configuration_0.SnapPointSettings.TrackOrthogonallyOnly)
			{
				rbTrackOrthogonalOnly.IsChecked = true;
			}
			else
			{
				rbTrackAllPolarAngles.IsChecked = true;
			}
			List<double> incrementAngles = configuration_0.SnapPointSettings.IncrementAngles;
			if (incrementAngles != null && incrementAngles.Count > 0)
			{
				incrementAngles.Distinct().ToList().ForEach((double double_4) =>
				{
					lbIncrementTrackAngles.Items.Add(double_4);
				});
			}
			txtPolarDistance.Text = configuration_0.SnapPointSettings.PolarDistance.RoundToSmallPrecision().ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			method_36(bool_16: true);
			configuration_0.SnapPointSettings = new SnapPointSettings(bool_0: true)
			{
				VertexSnapPointEnable = cbVertexSnapPoint.IsChecked.Value,
				MidPointSnapPointEnable = cbMidSnapPoint.IsChecked.Value,
				IntersectSnapPointEnable = cbIntersectSnapPoint.IsChecked.Value,
				CenterSnapPointEnable = cbCenterSnapPoint.IsChecked.Value,
				QuadrantSnapPointEnable = cbQuadrantSnapPoint.IsChecked.Value,
				DivisionSnapPointEnable = cbDivisionSnapPoint.IsChecked.Value,
				PerpendicularSnapPointEnable = cbPerpendicularSnapPoint.IsChecked.Value,
				TangentSnapPointEnable = cbTangentSnapPoint.IsChecked.Value,
				NearestSnapPointEnable = cbNearestSnapPoint.IsChecked.Value,
				NodeSnapPointEnable = cbNodeSnapPoint.IsChecked.Value,
				TemporaryTrackSnapPointEnable = cbTemporaryTrackSnapPoint.IsChecked.Value,
				ExtensionSnapPointEnable = cbExtensionSnapPoint.IsChecked.Value,
				IsAcquisitionModeAutomatic = rbAutomatic.IsChecked.Value,
				TrackOrthogonallyOnly = rbTrackOrthogonalOnly.IsChecked.Value
			};
			List<double> incrementAngles2 = configuration_0.SnapPointSettings.IncrementAngles;
			if (incrementAngles2 != null && incrementAngles2.Count > 0)
			{
				incrementAngles2.Distinct().ToList().ForEach((double double_4) =>
				{
					lbIncrementTrackAngles.Items.Add(double_4);
				});
			}
			txtPolarDistance.Text = configuration_0.SnapPointSettings.PolarDistance.RoundToSmallPrecision().ToString(CultureInfo.InvariantCulture);
		}
		bool_2 = configuration_0.ShowBevelTopObjects;
		bool_3 = configuration_0.ShowBevelSideObjects;
		bool_4 = configuration_0.ShowBevelBottomObjects;
		txtWorkDistance.Text = configuration_0.BevelSetting.WorkDistance.ToString();
		chkHeightControl.IsChecked = configuration_0.BevelSetting.HeightControl;
		chkShowTopBevelObjects.IsChecked = configuration_0.ShowBevelTopObjects;
		chkShowSideBevelObjects.IsChecked = configuration_0.ShowBevelSideObjects;
		chkShowBottomBevelObjects.IsChecked = configuration_0.ShowBevelBottomObjects;
		chkFillPartsWithColor.IsChecked = configuration_0.IsFillPartsWithColor;
		if (configuration_0.IsNewTorch)
		{
			chkNewTorchType.IsChecked = true;
			chkOldTorchType.IsChecked = false;
		}
		else
		{
			chkOldTorchType.IsChecked = true;
			chkNewTorchType.IsChecked = false;
		}
		SetSimulationKerfValueInDropDown(configuration_0);
		txtEssiTolerance.Text = configuration_0.EssiCodeXYTolerance.RoundToSmallPrecision().ToString();
		txtCAxis.Text = configuration_0.PipeCAxis.RoundToThreePrecision().ToString();
		txtDAxisMinvalue.Text = configuration_0.PipeMinDAxis.RoundToThreePrecision().ToString();
		txtDAxisMaxvalue.Text = configuration_0.PipeMaxDAxis.RoundToThreePrecision().ToString();
		txtSegmentLength.Text = configuration_0.PipeSegmentLength.RoundToThreePrecision().ToString();
		chkZeroLeadInOut.IsChecked = configuration_0.PipeZeroLeadInOut;
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
		{
			grdPipeFields.IsVisible = true;
			chkZeroLeadInOut.IsVisible = true;
			method_37(!(chkZeroLeadInOut.IsChecked ?? true));
		}
		txtConvertToArcsTolerance.Text = configuration_0.ConvertToArcsTolerance.ToString();
		txtDetectErrorTolerance.Text = configuration_0.ToleranceValue.ToString();
		txtReduceNodesTolerance.Text = configuration_0.ReduceNodesTolerance.ToString();
		if (flag)
		{
			Configuration.Save(configuration_0);
		}
	}

	private bool method_10()
	{
		if (!tabLeadInLeadOut.IsVisible)
		{
			return true;
		}
		if (chkManualLeadInput.IsChecked == false)
		{
			return true;
		}
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam) && !chkManualLeadInput.IsEnabled)
		{
			return true;
		}
		double num = txtDistanceBetweenShapes.Text.Trim().ConvertToDoubleSafe();
		bool result = true;
		if (leadSettings.CheckLeadInLeadOutLength(num))
		{
			FrmLeadInLeadOutValidationErrorDialog frmLeadInLeadOutValidationErrorDialog = new FrmLeadInLeadOutValidationErrorDialog();
			DialogHelper.ShowOwnedAvaloniaDialog((Av.Window)Av.TopLevel.GetTopLevel(this), frmLeadInLeadOutValidationErrorDialog);
			result = frmLeadInLeadOutValidationErrorDialog.IsOkClicked;
		}
		else if (txtSheetLeftMargin.Text.Trim().ConvertToDoubleSafe() > num || txtSheetRightMargin.Text.Trim().ConvertToDoubleSafe() > num || txtSheetTopMargin.Text.Trim().ConvertToDoubleSafe() > num || txtSheetBottomMargin.Text.Trim().ConvertToDoubleSafe() > num)
		{
			FrmLeadInLeadOutValidationErrorDialog frmLeadInLeadOutValidationErrorDialog3 = new FrmLeadInLeadOutValidationErrorDialog();
			DialogHelper.ShowOwnedAvaloniaDialog((Av.Window)Av.TopLevel.GetTopLevel(this), frmLeadInLeadOutValidationErrorDialog3);
			result = frmLeadInLeadOutValidationErrorDialog3.IsOkClicked;
		}
		return result;
	}

	private void tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (autosaveWorkspace || e.Source != tabControl)
		{
			return;
		}
		method_2();
	}

	private void btnNext_Click(object sender, RoutedEventArgs e)
	{
		method_15(tabControl.SelectedIndex, forward: true);
	}

	private void btnBack_Click(object sender, RoutedEventArgs e)
	{
		method_15(tabControl.SelectedIndex, forward: false);
	}

	private void method_15(int selected, bool forward)
	{
		if (OptionDialogTabs == null || !method_16(selected))
			return;

		int step = forward ? 1 : -1;
		for (int index = selected + step; index >= 0 && index < tabControl.Items.Count; index += step)
		{
			if (!IsTabAvailable(index))
				continue;
			tabControl.SelectedIndex = index;
			return;
		}
	}

	private bool method_16(int int_0)
	{
		if (int_0 < 0)
		{
			return true;
		}
		object obj = tabControl.Items[int_0];
		if (obj == tabSheetSize)
			return method_17();
		return obj != tabSheetMargins || ValidateSheetMargins();
	}

	private bool method_17()
	{
		if (!tabSheetSize.IsVisible)
		{
			return true;
		}
		if (cmbMachine.SelectedIndex < 0)
		{
			Common.ShowMessage(string.Format("{0} {1}", OptionText("Machine").ToString(), OptionText("Required").ToString()), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (cmbMateril.SelectedIndex < 0)
		{
			Common.ShowMessage(string.Format("{0} {1}", OptionText("Material").ToString(), OptionText("Required").ToString()), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (cmbMaterilType.SelectedIndex < 0)
		{
			Common.ShowMessage(string.Format("{0} {1}", OptionText("MaterialType").ToString(), OptionText("Required").ToString()), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (cmbThickness.SelectedIndex < 0)
		{
			Common.ShowMessage(string.Format("{0} {1}", OptionText("Thickness").ToString(), OptionText("Required").ToString()), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (ReadSheetDimension(txtSheetWidth).Valid && ReadSheetDimension(txtSheetHeight).Valid)
			return true;

		Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_PROPERTY_VALUE_MESSAGE"),
			CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
		return false;
	}

	private bool ValidateSheetMargins()
	{
		foreach (var field in new[] { txtSheetTopMargin, txtSheetBottomMargin, txtSheetLeftMargin, txtSheetRightMargin, txtDistanceBetweenShapes })
		{
			bool valid = ReadNumber(field.Text).Valid;
			field.Classes.Set("invalid", !valid);
			if (!valid)
			{
				tabSheetMargins.IsSelected = true;
				DialogHelper.ReportInvalidNumber(field);
				return false;
			}
		}
		return true;
	}

	private bool method_18()
	{
		return true;
	}

	public void btnUpdate_Click(object sender, RoutedEventArgs e)
	{
		if (!method_17())
		{
			tabSheetSize.Focus();
		}
		else if (!tabLeadInLeadOut.IsVisible || method_10())
		{
			if (!IsContinuous && !TrySaveAllConfig())
			{
				return;
			}
			if (CloseWindowHandler != null)
			{
				CloseWindowHandler();
			}
			if (eventHandler_0 != null)
			{
				eventHandler_0(sender, e);
			}
		}
		else
		{
			tabLeadInLeadOut.IsSelected = true;
		}
	}

	private bool method_19(double double_4, double double_5)
	{
		return double_5 < double_4;
	}

	private bool method_20(double double_4)
	{
		return double_4 < 1.2;
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		if (CloseWindowHandler != null)
		{
			CloseWindowHandler();
		}
	}

	public void RevertLanguageSelection()
	{
		if (currentLanguage != cmbLanguage.SelectedValue as string)
		{
			cmbLanguage.SelectedValue = currentLanguage;
		}
	}

	private async void btnExportDirctoryBrowse_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e) =>
		await BrowseSettingsDirectoryAsync(txtExportDirectoryPath, "ExportDirectory", saveExportDirectory);

	private async void btnNestFileLocation_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e) =>
		await BrowseSettingsDirectoryAsync(txtNestFileLocation, "NestFileLocation", saveNestDirectory);

	private async Task BrowseSettingsDirectoryAsync(Av.TextBox field, string titleKey, Action save)
	{
		var storage = Av.TopLevel.GetTopLevel(displaySettings)?.StorageProvider;
		if (storage?.CanPickFolder != true)
			return;

		using var initial = Directory.Exists(field.Text) ? await storage.TryGetFolderFromPathAsync(field.Text) : null;
		var folders = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions
		{
			Title = OptionText(titleKey).ToString(),
			SuggestedStartLocation = initial
		});
		using var folder = folders.FirstOrDefault();
		if (folder?.TryGetLocalPath() is { } path && Directory.Exists(path))
		{
			field.Text = path;
			save?.Invoke();
		}
	}

	private void cmbMachine_SelectionChanged(object sender, SheetSelectionChangedEventArgs e)
	{
		if (CurrentMachineId >= 0)
		{
			cmbMateril.ItemsSource = MaterialMasterDataProvider.GetMaterialMasterDataProvider().GetMaterialMasterByMachineId(CurrentMachineId);
		}
		cmbMateril.SelectedIndex = 0;
	}

	private void cmbMateril_SelectionChanged(object sender, SheetSelectionChangedEventArgs e)
	{
		if (CurrentMaterialId >= 0)
		{
			cmbMaterilType.ItemsSource = MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetMaterialTypeNames(CurrentMaterialId);
		}
		cmbMaterilType.SelectedIndex = 0;
	}

	private void cmbMaterilType_SelectionChanged(object sender, SheetSelectionChangedEventArgs e)
	{
		if (CurrentMaterialId >= 0 && CurrentMaterialTypeId >= 0)
		{
			cmbThickness.ItemsSource = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider().GetMaterialThicknessValues(CurrentMaterialId, CurrentMaterialTypeId);
		}
		if (!bool_0)
		{
			cmbThickness.SelectedIndex = 0;
		}
		if (bool_0 && cmbMaterilType.SelectedValue != null)
		{
			method_24();
			cmbThickness.SelectedValue = stockSheetInfo_0.MaterialThicknessId;
			cmbThickness_SelectionChanged(cmbThickness, e);
			if (cmbThickness.SelectedValue == null)
			{
				cmbThickness.SelectedIndex = 0;
			}
		}
	}

	private void cmbThickness_SelectionChanged(object sender, SheetSelectionChangedEventArgs e)
	{
		if (cmbThickness.SelectedValue != null)
		{
			if (chkUseOffsetFromDatabase.IsChecked == true)
			{
				txtCuttingOffset.IsEnabled = true;
			}
			else
			{
				MaterialThickness materialThickness = new MaterialThickness();
				txtCuttingOffset.Text = materialThickness.GetOffSetValueforSelectedThicknessId(Convert.ToInt32(cmbThickness.SelectedValue)).ToString();
				txtCuttingOffset.IsEnabled = false;
			}
			method_21();
			method_40(_SheetCamShape);
		}
	}

	private void cmbLanguage_SelectionChanged(object sender, Av.SelectionChangedEventArgs e)
	{
		if (!autosaveWorkspace && cmbLanguage.SelectedItem is KeyValuePair<string, string> language)
		{
			ApplyOptionLanguage(language.Key);
		}
	}

	private void ApplyOptionLanguage(string language)
	{
		string name = "en-US";
		switch (language)
		{
		case "English":
			name = "en-US";
			break;
		case "Turkey":
			name = "tr-TR";
			break;
		case "Russian":
			name = "ru-RU";
			break;
		case "Hungarian":
			name = "hu-HU";
			break;
		case "Polish":
			name = "pl-PL";
			break;
		case "Arabic":
			name = "ar-AE";
			break;
		case "Portugese":
			name = "pt-PT";
			break;
		case "Spanish":
			name = "es-ES";
			break;
		case "German":
			name = "de-DE";
			break;
		}
		Thread.CurrentThread.CurrentUICulture = new CultureInfo(name);
		SetLanguangeDictionary();
	}

	private void chkUseLeadSettingsFromDB_Unchecked(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		Configuration configuration = Configuration.GetConfiguration();
		bool flag = chkUseLeadSettingsFromDB.IsChecked == false;
		leadSettings.IsUseFromDb = chkUseLeadSettingsFromDB.IsChecked ?? false;
		if (!flag && configuration.MaterialThicknessId > -1)
		{
			method_21();
		}
		else
		{
			leadSettings.UseManualLeadSetting();
		}
	}

	private void chkUseOffsetFromDatabase_Unchecked(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		if (cmbThickness.SelectedValue == null)
		{
			return;
		}
		if (chkUseOffsetFromDatabase.IsChecked == true)
		{
			if (bool_6)
			{
				object obj = OptionText("ThisWillCancelTheAutomaticKerfValueComingFromTheDatabase");
				DialogResult dialogResult = Common.ShowMessage(obj.ToString(), CustomResourceManager.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				if (dialogResult == DialogResult.Cancel)
				{
					chkUseOffsetFromDatabase.IsCheckedChanged -= chkUseOffsetFromDatabase_Unchecked;
					chkUseOffsetFromDatabase.IsChecked = false;
					chkUseOffsetFromDatabase.IsCheckedChanged += chkUseOffsetFromDatabase_Unchecked;
				}
				else
				{
					txtCuttingOffset.IsEnabled = true;
					txtCuttingOffset.Classes.Set("manual-kerf", true);
				}
			}
			else
			{
				txtCuttingOffset.IsEnabled = true;
				txtCuttingOffset.Classes.Set("manual-kerf", true);
			}
		}
		else
		{
			MaterialThickness materialThickness = new MaterialThickness();
			txtCuttingOffset.Text = materialThickness.GetOffSetValueByThicknessIdAndTypeId(Convert.ToInt32(cmbMaterilType.SelectedValue), Convert.ToInt32(cmbThickness.SelectedValue)).ToString();
			txtCuttingOffset.IsEnabled = false;
			txtCuttingOffset.Classes.Set("manual-kerf", false);
		}
	}

	private void method_21()
	{
		if (chkUseLeadSettingsFromDB.IsChecked != false)
		{
			leadSettings.MaterialThicknessId = cmbThickness.SelectedValue.ConvertToInt32Safe();
			leadSettings.UseLeadSettingFromDatabase();
		}
	}

	private async void btnSheetStock_Click(object sender, RoutedEventArgs e)
	{
		FrmStockSheetSelection frmStockSheetSelection = new FrmStockSheetSelection();
		await frmStockSheetSelection.ShowDialog((Av.Window)Av.TopLevel.GetTopLevel(this));
		if (frmStockSheetSelection.Accepted)
		{
			_CanGenerate3DSheet = false;
			bool_0 = true;
			stockSheetInfo_0 = frmStockSheetSelection.SelectedStockSheetInfo;
			txtSheetHeight.Text = stockSheetInfo_0.Height.ToString();
			txtSheetHeight.IsEnabled = false;
			txtSheetWidth.Text = stockSheetInfo_0.Width.ToString();
			txtSheetWidth.IsEnabled = false;
			cmbMachine.SelectedValue = stockSheetInfo_0.MachineId;
			MaterialMasterDataProvider.Flush();
			cmbMateril.ItemsSource = stockSheetInfo_0.GetMaterials();
			cmbMateril.SelectedValue = stockSheetInfo_0.MaterialId;
			MaterialTypeDataProvider.Flush();
			cmbMaterilType.ItemsSource = MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetMaterialTypeNames(CurrentMaterialId);
			Dictionary<int, string> dictionary_ = (Dictionary<int, string>)stockSheetInfo_0.method_1();
			int num = -1;
			int int_ = -1;
			num = method_22(dictionary_, out int_);
			if (num >= 0)
			{
				cmbMaterilType.SelectedIndex = num;
			}
			else
			{
				cmbMaterilType.SelectedValue = int_;
			}
			if (chkUseOffsetFromDatabase.IsChecked == true)
			{
				chkUseOffsetFromDatabase_Unchecked(chkUseOffsetFromDatabase, null);
			}
			if (chkUseLeadSettingsFromDB.IsChecked == true)
			{
				chkUseLeadSettingsFromDB_Unchecked(chkUseLeadSettingsFromDB, null);
			}
			List<UsedPortionTool> list = new List<UsedPortionTool>();
			if (stockSheetInfo_0 is StockUsedSheetInfo)
			{
				list = StockHelper.CreateUsedPortionTools(stockSheetInfo_0 as StockUsedSheetInfo);
			}
			RectangleF rectangleF = new RectangleF(0.0, 0.0 - stockSheetInfo_0.Height, stockSheetInfo_0.Width, stockSheetInfo_0.Height);
			RectangleGeometry rectangleGeometry = new RectangleGeometry(new System.Windows.Rect(rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height));
			rectangleGeometry.Transform = Display.CurrentTransform as Transform;
			Geometry geometry = rectangleGeometry;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					UsedPortionTool usedPortionTool = list[i];
					if (usedPortionTool != null)
					{
						Geometry geometry2 = usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.Clone();
						geometry2.Transform = Display.CurrentTransform as Transform;
						geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
					}
				}
			}
			if (!geometry.IsEmpty())
			{
				CAMShapeTool cAMShapeTool = RemnantHelper.smethod_60(geometry);
				if (cAMShapeTool != null)
				{
					_CanGenerate3DSheet = true;
					_SheetCamShape = cAMShapeTool;
					method_40(cAMShapeTool);
				}
			}
		}
		btnNext.Focus();
	}

	private int method_22(Dictionary<int, string> dictionary_0, out int int_0)
	{
		int_0 = -1;
		int result = -1;
		if (dictionary_0.Count > 0)
		{
			int num = (int_0 = dictionary_0.FirstOrDefault().Key);
			for (int i = 0; i < cmbMaterilType.Items.Count; i++)
			{
				if (((KeyValuePair<int, string>)cmbMaterilType.Items[i]).Key == num)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	private void btnImportDxf_Click(object sender, RoutedEventArgs e)
	{
		CAMShapeTool cAMShapeTool = null;
		CommonEnums.FileExtension[] fileExtension_ = new CommonEnums.FileExtension[1];
		using (OpenFileDialogWithPreview openFileDialogWithPreview = new OpenFileDialogWithPreview(fileExtension_))
		{
			if (!openFileDialogWithPreview.OpenForSelection(Av.TopLevel.GetTopLevel(this) as Av.Window))
			{
				return;
			}
			string text = openFileDialogWithPreview.SelectedFiles.First();
			List<CAMShapeTool> list = ImportDxfHelper.RetriveCamShapesFromFilePath(text);
			if (list == null || list.Count != 1)
			{
				method_23();
				return;
			}
			cAMShapeTool = list.First();
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				method_23();
				return;
			}
		}
		cAMShapeTool.CAMShapeParam.CommonCutObjects.Clear();
		cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
		cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
		UnitPoint offSet = new UnitPoint(0.0 - cAMShapeTool.BoundingBox.X, 0.0 - cAMShapeTool.BoundingBox.Y);
		cAMShapeTool.Move(offSet);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		RectangleF rectangleF = new RectangleF(0.0, 0.0 - cAMShapeTool.BoundingBox.Height, cAMShapeTool.BoundingBox.Width, cAMShapeTool.BoundingBox.Height);
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), rectangleF.Width, rectangleF.Height));
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
		if (closeShapeTool == null)
		{
			return;
		}
		List<CloseShapeTool> usedOuterCloseShapes = ImportDxfHelper.GetUsedOuterCloseShapes(closeShapeTool, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
		List<UsedPortionTool> list2 = new List<UsedPortionTool>();
		for (int i = 0; i < usedOuterCloseShapes.Count; i++)
		{
			CloseShapeTool closeShapeTool_ = usedOuterCloseShapes[i];
			UsedPortionTool item = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_, bool_0: true);
			list2.Add(item);
		}
		for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
		{
			CloseShapeTool closeShapeTool_2 = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
			UsedPortionTool item2 = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_2, bool_0: true);
			list2.Add(item2);
		}
		StockUsedSheetInfo stockUsedSheetInfo = new StockUsedSheetInfo();
		stockUsedSheetInfo.StockSheetInfoId = -1;
		stockUsedSheetInfo.MeasurementUnit = Configuration.GetConfiguration().MeasurementUnit;
		stockUsedSheetInfo.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2);
		StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
		RectangleGeometry rectangleGeometry = new RectangleGeometry(new System.Windows.Rect(rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height));
		rectangleGeometry.Transform = Display.CurrentTransform as Transform;
		Geometry geometry = rectangleGeometry;
		for (int k = 0; k < list2.Count; k++)
		{
			UsedPortionTool usedPortionTool = list2[k];
			if (usedPortionTool != null)
			{
				Geometry geometry2 = usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.Clone();
				geometry2.Transform = Display.CurrentTransform as Transform;
				geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
			}
		}
		stockUsedSheetInfo2.Height = geometry.Bounds.Height.Round(2);
		stockUsedSheetInfo2.Width = geometry.Bounds.Width.Round(2);
		stockUsedSheetInfo2.UsedPortionInfo = null;
		StockUsedPortionInfo stockUsedPortionInfo = (stockUsedSheetInfo2.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2));
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(stockUsedPortionInfo.UsedSheetDrawObjs.ToList());
		stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
		stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
		stockSheetInfo_0 = stockUsedSheetInfo2;
		_CanGenerate3DSheet = false;
		txtSheetHeight.Text = stockSheetInfo_0.Height.ToString();
		txtSheetHeight.IsEnabled = false;
		txtSheetWidth.Text = stockSheetInfo_0.Width.ToString();
		txtSheetWidth.IsEnabled = false;
		bool_1 = true;
		_SheetCamShape = cAMShapeTool;
		_CanGenerate3DSheet = true;
		method_40(cAMShapeTool);
	}

	private void method_23()
	{
		Common.ShowMessage(OptionText("FailedToAddDXFSheet").ToString(), OptionText("ImportDxf").ToString(), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	private void method_24()
	{
		if (cmbMaterilType.SelectedValue == null)
		{
			return;
		}
		MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
		int int_ = (int)cmbMaterilType.SelectedValue;
		DataView materialThicknesses = materialThicknessDataProvider.GetMaterialThicknesses(stockSheetInfo_0.MaterialId, int_);
		int materialThicknessId = stockSheetInfo_0.MaterialThicknessId;
		foreach (DataRowView item in materialThicknesses)
		{
			if (double.Parse(item["Thickness"].ToString()) == stockSheetInfo_0.MaterialThickness)
			{
				materialThicknessId = int.Parse(item["MaterialThicknessId"].ToString());
				break;
			}
		}
		stockSheetInfo_0.MaterialThicknessId = materialThicknessId;
	}

	private void method_25()
	{
		string[] names = Enum.GetNames(typeof(CommonEnums.eMeasurementUnit));
		foreach (string newItem in names)
		{
			cmbMeasurementUnit.Items.Add(newItem);
		}
	}

	private void method_26()
	{
		Configuration configuration = Configuration.GetConfiguration();
		_ = configuration.CurrentLanguage;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(CommonEnums.eLanguare.English.ToString(), OptionText("English"));
		dictionary.Add(CommonEnums.eLanguare.Russian.ToString(), OptionText("Russian"));
		dictionary.Add(CommonEnums.eLanguare.Turkey.ToString(), OptionText("Turkey"));
		dictionary.Add(CommonEnums.eLanguare.Polish.ToString(), OptionText("Polish"));
		dictionary.Add(CommonEnums.eLanguare.Hungarian.ToString(), OptionText("Hungarian"));
		dictionary.Add(CommonEnums.eLanguare.Spanish.ToString(), OptionText("Spanish"));
		dictionary.Add(CommonEnums.eLanguare.Portugese.ToString(), OptionText("Portugese"));
		dictionary.Add(CommonEnums.eLanguare.Arabic.ToString(), OptionText("Arabic"));
		dictionary.Add(CommonEnums.eLanguare.German.ToString(), OptionText("German"));
		cmbLanguage.ItemsSource = dictionary;
	}

	private void method_27()
	{
	}

	private async void btnLogo_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		try
		{
			var storage = Av.TopLevel.GetTopLevel(pdfReportSettings)?.StorageProvider;
			if (storage?.CanOpen != true)
				return;

			var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = OptionText("Logo").ToString(),
				FileTypeFilter = [new FilePickerFileType(OptionText("Logo").ToString())
				{
					Patterns = ["*.jpeg", "*.png", "*.jpg", "*.gif"]
				}]
			});
			using var file = files.FirstOrDefault();
			if (file == null)
				return;
			var image = ReadPdfLogo(file.TryGetLocalPath());
			if (autosaveWorkspace)
			{
				if (image == null)
				{
					SetSettingsStatus(SettingsText("Settings.UnreadableImage"), error: true);
					return;
				}
				using (image)
					SaveWorkspaceLogo(image);
			}
			else if (image != null)
			{
				pendingPdfLogo = image;
				ReplacePdfLogoPreview(image);
			}
		}
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
		}
	}

	private static AvImaging.Bitmap ReadPdfLogo(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
			return null;
		try
		{
			using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
			return new AvImaging.Bitmap(stream);
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException
			or FormatException or NotSupportedException or InvalidOperationException or System.Security.SecurityException)
		{
			return null;
		}
	}

	private void ShowPdfLogoPreview(PdfExportSettings settings) =>
		ReplacePdfLogoPreview(ReadPdfLogo(settings.GetCustomerLogoLocalValue()) ?? ReadPdfLogo(ApplicationExtensions.PdfReportLogo()));

	private void ReplacePdfLogoPreview(AvImaging.Bitmap bitmap)
	{
		var previous = imgLogo.Source as AvImaging.Bitmap;
		imgLogo.Source = bitmap;
		previous?.Dispose();
	}

	private string SaveSelectedPdfLogo(string previous)
	{
		if (pendingPdfLogo == null)
			return previous;

		string path = Path.Combine(ApplicationExtensions.PdfReportData(), "custom-report-logo.png");
		SteelsCAM.Data.Storage.AtomicUserFile.Update(path, () =>
			SteelsCAM.Data.Storage.AtomicUserFile.Replace(path, stream => pendingPdfLogo.Save(stream, AvImaging.PngBitmapEncoderOptions.Default)));
		pendingPdfLogo = null;
		return path;
	}

	private void method_36(bool bool_16)
	{
		cbVertexSnapPoint.IsChecked = bool_16;
		cbMidSnapPoint.IsChecked = bool_16;
		cbIntersectSnapPoint.IsChecked = bool_16;
		cbCenterSnapPoint.IsChecked = bool_16;
		cbQuadrantSnapPoint.IsChecked = bool_16;
		cbDivisionSnapPoint.IsChecked = bool_16;
		cbPerpendicularSnapPoint.IsChecked = bool_16;
		cbTangentSnapPoint.IsChecked = bool_16;
		cbTemporaryTrackSnapPoint.IsChecked = bool_16;
	}

	private void chkFillPartsWithColor_Checked(object sender, RoutedEventArgs e)
	{
		chkIsFillPartsDisplay.IsChecked = true;
		chkFillPartsWithColor.IsChecked = true;
	}

	private void chkFillPartsWithColor_Unchecked(object sender, RoutedEventArgs e)
	{
		chkIsFillPartsDisplay.IsChecked = false;
		chkFillPartsWithColor.IsChecked = false;
	}

	private void method_37(bool bool_16)
	{
		leadSettings.IsEnabled = bool_16;
		chkManualLeadInput.IsEnabled = bool_16;
		udLeadThickness.IsEnabled = bool_16;
	}

	private void chkZeroLeadInOut_Checked(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		bool flag = chkZeroLeadInOut.IsChecked ?? true;
		method_37(!flag);
	}

	private void chkManualLeadInput_Checked(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		if (chkManualLeadInput.IsChecked != true)
		{
			method_38(false);
			return;
		}

		bool_5 = false;
		if (bool_6)
		{
			object obj = OptionText("ThisWillCancelAutomaticLeadInLeadOut");
			DialogResult dialogResult = Common.ShowMessage(obj.ToString(), CustomResourceManager.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			if (dialogResult == DialogResult.Cancel)
			{
				chkManualLeadInput.IsCheckedChanged -= chkManualLeadInput_Checked;
				chkManualLeadInput.IsChecked = false;
				chkManualLeadInput.IsCheckedChanged += chkManualLeadInput_Checked;
				return;
			}
		}
		method_38(true);
	}

	private void method_38(bool bool_16)
	{
		chkUseLeadSettingsFromDB.IsEnabled = bool_16;
		leadSettings.IsEnabled = bool_16 && !workspaceUnitChanged;
		if (!autosaveWorkspace)
		{
			leadSettings.UpdateTextBoxBackground(bool_16);
		}
	}

	public void LoadPartInfo(List<IPartInfo> list_3)
	{
		if (list_3 == null)
		{
			return;
		}
		mPartInfos = list_3;
		mPartInfosList = new List<Class2439>();
		foreach (IPartInfo item in list_3)
		{
			if (item is SinglePartInfo singlePartInfo)
			{
				Class2439 @class = new Class2439();
				@class.Part = singlePartInfo.Part;
				@class.Title = singlePartInfo.Title;
				Class2439 class2 = @class;
				if (singlePartInfo.ExtraInfo != null)
				{
					class2.ExtraInfo.Note = singlePartInfo.ExtraInfo.Note;
					class2.ExtraInfo.Note1 = singlePartInfo.ExtraInfo.Note1;
				}
				mPartInfosList.Add(class2);
			}
		}
		dgvShapeDetails.ItemsSource = mPartInfosList;
		dgvExShapeDetails.ItemsSource = mPartInfosList;
		if (autosaveWorkspace)
			pdfReportSettings.pdfNotesSection.IsVisible = mPartInfosList.Count > 0;
	}

	private void method_39()
	{
		if (mPartInfos == null || mPartInfosList == null)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		foreach (IPartInfo mPartInfo in mPartInfos)
		{
			SinglePartInfo singlePartInfo_0 = mPartInfo as SinglePartInfo;
			if (singlePartInfo_0 == null)
			{
				continue;
			}
			Class2439 @class = mPartInfosList.FirstOrDefault((Class2439 class2439_0) => class2439_0.Part == singlePartInfo_0.Part);
			if (@class == null)
			{
				continue;
			}
			if (singlePartInfo_0.ExtraInfo == null)
			{
				singlePartInfo_0.ExtraInfo = new ExtraInfo();
			}
			if (@class.ExtraInfo != null)
			{
				singlePartInfo_0.ExtraInfo.Note = @class.ExtraInfo.Note;
				singlePartInfo_0.ExtraInfo.Note1 = @class.ExtraInfo.Note1;
			}
			if (!configuration.LastNestingShapes.IsNullOrEmpty())
			{
				string string_0 = (@class.Part as CAMShapeTool).Data as string;
				NestingShape nestingShape = configuration.LastNestingShapes.FirstOrDefault((NestingShape nestingShape_0) => nestingShape_0.ShapeFilePath == string_0);
				if (nestingShape != null && nestingShape.Notes != null)
				{
					nestingShape.Notes.Note = singlePartInfo_0.ExtraInfo.Note;
					nestingShape.Notes.Note1 = singlePartInfo_0.ExtraInfo.Note1;
				}
			}
		}
	}

	private static Avalonia.Media.Color ToPickerColor(Color color) =>
		Avalonia.Media.Color.FromArgb(color.A, color.R, color.G, color.B);

	private static Color ReadPickerColor(Av.ColorPicker picker)
	{
		var color = picker.Color;
		return Color.FromArgb(color.A, color.R, color.G, color.B);
	}

	private void btnAddAngle_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(txtIncrementAngle.Text))
			return;

		if (!double.TryParse(txtIncrementAngle.Text.Trim(), out double angle) || !double.IsFinite(angle))
		{
			DialogHelper.ReportInvalidNumber(txtIncrementAngle);
			return;
		}

		double normalized = angle % 360.0;
		if (normalized < 0.0)
			normalized = 360.0 - Math.Abs(normalized);

		DialogHelper.ClearInvalidNumber(txtIncrementAngle);
		var angles = lbIncrementTrackAngles.Items;
		if (angles.Contains(normalized))
		{
			Common.ShowMessage(OptionText("AngleAlreadyPresent").ToString(), CommonFunction.GetUIMessage("INVALID"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			var selected = lbIncrementTrackAngles.SelectedItems.Cast<object>().ToArray();
			var sorted = angles.Cast<double>().Append(normalized).OrderBy(value => value).ToArray();
			angles.Clear();
			foreach (double value in sorted)
				angles.Add(value);
			foreach (object value in selected)
				lbIncrementTrackAngles.SelectedItems.Add(value);
			saveAngleList?.Invoke();
		}
		txtIncrementAngle.Clear();
		txtIncrementAngle.Focus();
	}

	private void btnDeleteAngle_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		var selected = lbIncrementTrackAngles.SelectedItems.Cast<object>().ToArray();
		foreach (object value in selected)
			lbIncrementTrackAngles.Items.Remove(value);
		if (selected.Length > 0)
			saveAngleList?.Invoke();
	}

	private void cmbMeasurementUnit_SelectionChanged(object sender, Av.SelectionChangedEventArgs e)
	{
		bool wasSynchronizing = synchronizingSettings;
		synchronizingSettings = true;
		int selectedIndex = cmbSimulationKurf.SelectedIndex;
		try
		{
			method_3();
			if (selectedIndex > -1)
			{
				cmbSimulationKurf.SelectedIndex = selectedIndex;
			}
		}
		finally
		{
			synchronizingSettings = wasSynchronizing;
		}
	}

	private void method_40(CAMShapeTool camshapeTool_1)
	{
		if (!_CanGenerate3DSheet || CamCanvas == null || cmbThickness.SelectedItem == null)
		{
			return;
		}
		if (camshapeTool_1 == null)
		{
			var (widthValid, num) = ReadSheetDimension(txtSheetWidth);
			var (heightValid, num2) = ReadSheetDimension(txtSheetHeight);
			if (!widthValid || !heightValid)
			{
				return;
			}
			RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), num, num2));
			CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
			camshapeTool_1 = CAMShapeTool.CreateCAMShape(closeShapeTool_);
			if (camshapeTool_1 == null)
			{
				return;
			}
		}
		double value = ((KeyValuePair<int, double>)cmbThickness.SelectedItem).Value;
		uc3DPartPreview.SetPerspectiveCamera(new ViewportCamera(
			new(182.756f, -3103.562f, 2362.488f), new(-185.859f, 2768.987f, -2328.278f),
			new(0.005f, 0.664f, 0.8f), FieldOfView: 60));
		uc3DPartPreview.LoadPart(CamCanvas, new BevelOffsetInput
		{
			SideHeight = value,
			Mode = 2,
			Type = 3
		}, camshapeTool_1, value, null);
	}

	private void SheetSizeChanged(object sender, Avalonia.Controls.TextChangingEventArgs e)
	{
		var field = (SheetTextBox)sender;
		var (valid, value) = ReadSheetDimension(field);
		field.Classes.Set("invalid", !valid);
		if (!valid)
			return;

		if (field == txtSheetWidth)
			SheetWidth = value;
		else
			SheetHeight = value;
		method_40(_SheetCamShape);
	}

	private static (bool Valid, double Value) ReadSheetDimension(SheetTextBox field) =>
		ReadNumber(field.Text, double.Epsilon, Math.Ceiling(CommonConstants.GetMaximumSheetLength()));

	private void method_41()
	{
		InvalidFileNameChar = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder_0 = new StringBuilder();
		InvalidFileNameChar.ToList().ForEach((char char_0) =>
		{
			stringBuilder_0.Append(method_42(char_0));
		});
		tbkInvalidFileNameChar.Text = stringBuilder_0.ToString();
	}

	private string method_42(char char_0)
	{
		if (char.IsWhiteSpace(char_0))
		{
			return string.Empty;
		}
		return $"{char_0:c}";
	}

	private void txtSymbolBetweenFileNameAndNumber_PreviewTextInput(object sender, Avalonia.Input.TextInputEventArgs e)
	{
		if ((e.Text?.IndexOfAny(InvalidFileNameChar) ?? -1) >= 0)
		{
			e.Handled = true;
		}
	}

	public void OnPropertyChanged(string string_3)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_3));
		}
	}

	public void Dispose()
	{
		method_43();
		AppTheme.Changed -= RefreshAvaloniaSettingsTheme;
		ReplacePdfLogoPreview(null);
		pendingPdfLogo = null;
		uc3DPartPreview.Dispose();
		Preview3DBevelHelper.Dispose();
	}

	private void method_43()
	{
		if (cmbLanguage != null)
		{
			cmbLanguage.SelectionChanged -= cmbLanguage_SelectionChanged;
		}
		chkUseOffsetFromDatabase.IsCheckedChanged -= chkUseOffsetFromDatabase_Unchecked;
		chkZeroLeadInOut.IsCheckedChanged -= chkZeroLeadInOut_Checked;
		chkManualLeadInput.IsCheckedChanged -= chkManualLeadInput_Checked;
		chkUseLeadSettingsFromDB.IsCheckedChanged -= chkUseLeadSettingsFromDB_Unchecked;
	}


	[CompilerGenerated]
	private static CommonEnums.OptionDialogTabs smethod_1(CommonEnums.OptionDialogTabs optionDialogTabs_0)
	{
		return optionDialogTabs_0;
	}

	[CompilerGenerated]
	private static bool smethod_2(CommonEnums.OptionDialogTabs optionDialogTabs_0)
	{
		return optionDialogTabs_0 == CommonEnums.OptionDialogTabs.All;
	}
}
