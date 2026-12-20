using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using SteelsCAM.Localization;
using AvImaging = Avalonia.Media.Imaging;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Scene3D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CommonResources;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Storage;
using SteelsCAM.DrawingGeometry;
using Av = Avalonia.Controls;
using SheetComboBox = Avalonia.Controls.ComboBox;
using SheetTextBox = Avalonia.Controls.TextBox;
using SheetSelectionChangedEventArgs = Avalonia.Controls.SelectionChangedEventArgs;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using Avalonia;
using Avalonia.Media.Imaging;
using SkiaSharp;

namespace SteelsCAM.CadCam.DrawingDialogs
{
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
                    {
                        return;
                    }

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
                    {
                        return;
                    }

                    ExtraInfo.Note1 = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Note1)));
                }
            }

            public Class2439()
            {
                ExtraInfo = new ExtraInfo();
            }
        }

        private AvImaging.Bitmap pendingPdfLogo;

        private double double_0 = 1500.0 * CommonConstants.MMScan;

        private double double_1 = 3000.0 * CommonConstants.MMScan;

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
        [CompilerGenerated]
        private bool bool_10;

        [CompilerGenerated]
        private bool bool_11;

        [CompilerGenerated]
        private bool bool_12;

        [CompilerGenerated]
        private CamCanvas wpfcamCanvas_0;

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

        public CamCanvas CamCanvas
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

        private CheckBox chbPartCuttingTime => pdfReportSettings.chbPartCuttingTime;
        private CheckBox chbLeadInOutTime => pdfReportSettings.chbLeadInOutTime;
        private CheckBox chbRapidTraverseTime => pdfReportSettings.chbRapidTraverseTime;
        private CheckBox chbShowExtraCutting => pdfReportSettings.chbShowExtraCutting;
        private CheckBox chbShowCost => pdfReportSettings.chbShowCost;
        private CheckBox chbShowOnlyLeadGeneratedObjects => pdfReportSettings.chbShowOnlyLeadGeneratedObjects;
        private CheckBox chbIsAddNumbersAllowed => pdfReportSettings.chbIsAddNumbersAllowed;
        private CheckBox chbIsFillColorAllowed => pdfReportSettings.chbIsFillColorAllowed;
        private CheckBox chbIsDrawToolPathAllowed => pdfReportSettings.chbIsDrawToolPathAllowed;
        private CheckBox chbSavePdfSeparately => pdfReportSettings.chbSavePdfSeparately;
        private CheckBox chbShowPartBarcode => pdfReportSettings.chbShowPartBarcode;
        private CheckBox chbPdfShowTotalJobList => pdfReportSettings.chbPdfShowTotalJobList;
        private CheckBox chbTotalCutList => pdfReportSettings.chbTotalCutList;
        private SheetTextBox txtCustomerName => pdfReportSettings.txtCustomerName;
        private CanvasColorPicker cpPdfNumberColor => pdfReportSettings.cpPdfNumberColor;
        private Image imgLogo => pdfReportSettings.imgLogo;
        private Button btnLogo => pdfReportSettings.btnLogo;
        private DataGrid dgvShapeDetails => pdfReportSettings.dgvShapeDetails;
        private CheckBox chbExPartCuttingTime => excelReportSettings.chbExPartCuttingTime;
        private CheckBox chbExLeadInOutTime => excelReportSettings.chbExLeadInOutTime;
        private CheckBox chbExRapidTraverseTime => excelReportSettings.chbExRapidTraverseTime;
        private CheckBox chbExShowExtraCutting => excelReportSettings.chbExShowExtraCutting;
        private CheckBox chbExShowCost => excelReportSettings.chbExShowCost;
        private CheckBox chbExShowOnlyLeadGeneratedObjects => excelReportSettings.chbExShowOnlyLeadGeneratedObjects;
        private CanvasColorPicker cpExcelNumberColor => excelReportSettings.cpExcelNumberColor;
        private CheckBox chbExIsAddNumbersAllowed => excelReportSettings.chbExIsAddNumbersAllowed;
        private CheckBox chbExIsFillColorAllowed => excelReportSettings.chbExIsFillColorAllowed;
        private CheckBox chbExIsDrawToolPathAllowed => excelReportSettings.chbExIsDrawToolPathAllowed;
        private CheckBox chbSaveExcelSeparately => excelReportSettings.chbSaveExcelSeparately;
        private CheckBox chbExShowPartBarcode => excelReportSettings.chbExShowPartBarcode;
        private CheckBox chbExShowTotalJobList => excelReportSettings.chbExShowTotalJobList;
        private CheckBox chbExTotalCutList => excelReportSettings.chbExTotalCutList;
        private DataGrid dgvExShapeDetails => excelReportSettings.dgvExShapeDetails;
        private SheetComboBox cmbLanguage => displaySettings.cmbLanguage;
        private SheetComboBox cmbMeasurementUnit => displaySettings.cmbMeasurementUnit;
        private SheetComboBox cmbRulerStyle => displaySettings.cmbRulerStyle;
        private SheetTextBox txtPointRadius => displaySettings.txtPointRadius;
        private SheetTextBox txtZoomFactor => displaySettings.txtZoomFactor;
        private SheetTextBox txtRotationAngle => displaySettings.txtRotationAngle;
        private SheetTextBox txtEssiDistanceTolerance => displaySettings.txtEssiDistanceTolerance;
        private SheetTextBox txtExportDirectoryPath => displaySettings.txtExportDirectoryPath;
        private SheetTextBox txtNestFileLocation => displaySettings.txtNestFileLocation;
        private CheckBox chkShowRuler => displaySettings.chkShowRuler;
        private CheckBox chkShowCrossHairLines => displaySettings.chkShowCrossHairLines;
        private CheckBox chkIsFillPartsDisplay => displaySettings.chkIsFillPartsDisplay;
        private CheckBox chkReverseZoom => displaySettings.chkReverseZoom;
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
        private CheckBox cbVertexSnapPoint => objectSnapSettings.cbVertexSnapPoint;
        private CheckBox cbMidSnapPoint => objectSnapSettings.cbMidSnapPoint;
        private CheckBox cbIntersectSnapPoint => objectSnapSettings.cbIntersectSnapPoint;
        private CheckBox cbCenterSnapPoint => objectSnapSettings.cbCenterSnapPoint;
        private CheckBox cbQuadrantSnapPoint => objectSnapSettings.cbQuadrantSnapPoint;
        private CheckBox cbDivisionSnapPoint => objectSnapSettings.cbDivisionSnapPoint;
        private CheckBox cbPerpendicularSnapPoint => objectSnapSettings.cbPerpendicularSnapPoint;
        private CheckBox cbTangentSnapPoint => objectSnapSettings.cbTangentSnapPoint;
        private CheckBox cbNearestSnapPoint => objectSnapSettings.cbNearestSnapPoint;
        private CheckBox cbNodeSnapPoint => objectSnapSettings.cbNodeSnapPoint;
        private CheckBox cbTemporaryTrackSnapPoint => objectSnapSettings.cbTemporaryTrackSnapPoint;
        private CheckBox cbExtensionSnapPoint => objectSnapSettings.cbExtensionSnapPoint;
        private RadioButton rbAutomatic => objectSnapSettings.rbAutomatic;
        private RadioButton rbShiftToAcquire => objectSnapSettings.rbShiftToAcquire;
        private RadioButton rbTrackOrthogonalOnly => objectSnapSettings.rbTrackOrthogonalOnly;
        private RadioButton rbTrackAllPolarAngles => objectSnapSettings.rbTrackAllPolarAngles;
        private SheetTextBox txtPolarDistance => objectSnapSettings.txtPolarDistance;
        private SheetTextBox txtIncrementAngle => objectSnapSettings.txtIncrementAngle;
        private ListBox lbIncrementTrackAngles => objectSnapSettings.lbIncrementTrackAngles;
        private CanvasColorPicker cpSnapPointColor => objectSnapSettings.cpSnapPointColor;
        private CanvasColorPicker cpAcquiredSnapPointColor => objectSnapSettings.cpAcquiredSnapPointColor;
        private CanvasColorPicker cpTrackLineColor => objectSnapSettings.cpTrackLineColor;
        private UcLeadSettings leadSettings => leadInOutSettings.leadSettings;
        private CheckBox chkUseOffsetFromDatabase => leadInOutSettings.chkUseOffsetFromDatabase;
        private CheckBox chkAllowLeadInOutPointOutsideCanvas => leadInOutSettings.chkAllowLeadInOutPointOutsideCanvas;
        private CheckBox chkZeroLeadInOut => leadInOutSettings.chkZeroLeadInOut;
        private CheckBox chkManualLeadInput => leadInOutSettings.chkManualLeadInput;
        private CheckBox chkUseLeadSettingsFromDB => leadInOutSettings.chkUseLeadSettingsFromDB;
        private SheetTextBox txtCuttingOffset => leadInOutSettings.txtCuttingOffset;
        private NumericUpDown udLeadThickness => leadInOutSettings.udLeadThickness;
        private bool initialized;
        private CommonEnums.eApplicationMode CurrentApplicationMode { get; set; }
        private RadioButton rbtnOuterStrategy1 => outerCuttingStrategySettings.rbtnOuterStrategy1;
        private RadioButton rbtnOuterStrategy2 => outerCuttingStrategySettings.rbtnOuterStrategy2;
        private RadioButton rbtnOuterStrategy3 => outerCuttingStrategySettings.rbtnOuterStrategy3;
        private RadioButton rbtnOuterStrategy4 => outerCuttingStrategySettings.rbtnOuterStrategy4;
        private RadioButton rbOuterXPlusYPlus => outerCuttingStrategySettings.rbOuterXPlusYPlus;
        private RadioButton rbOuterXPlusYMinus => outerCuttingStrategySettings.rbOuterXPlusYMinus;
        private RadioButton rbOuterXMinusYPlus => outerCuttingStrategySettings.rbOuterXMinusYPlus;
        private RadioButton rbOuterXMinusYMinus => outerCuttingStrategySettings.rbOuterXMinusYMinus;
        private RadioButton rbtnInnerStrategy1 => innerCuttingStrategySettings.rbtnInnerStrategy1;
        private RadioButton rbtnInnerStrategy2 => innerCuttingStrategySettings.rbtnInnerStrategy2;
        private RadioButton rbtnInnerStrategy3 => innerCuttingStrategySettings.rbtnInnerStrategy3;
        private RadioButton rbtnInnerStrategy4 => innerCuttingStrategySettings.rbtnInnerStrategy4;
        private RadioButton rbtnInnerStrategy5 => innerCuttingStrategySettings.rbtnInnerStrategy5;
        private RadioButton rbInnerXPlusYPlus => innerCuttingStrategySettings.rbInnerXPlusYPlus;
        private RadioButton rbInnerXPlusYMinus => innerCuttingStrategySettings.rbInnerXPlusYMinus;
        private RadioButton rbInnerXMinusYPlus => innerCuttingStrategySettings.rbInnerXMinusYPlus;
        private RadioButton rbInnerXMinusYMinus => innerCuttingStrategySettings.rbInnerXMinusYMinus;
        private StackPanel pnlCommonCutStrategy => outerCuttingStrategySettings.pnlCommonCutStrategy;
        private RadioButton rbtnPartCut => outerCuttingStrategySettings.rbtnPartCut;
        private RadioButton rbtnSliceCut => outerCuttingStrategySettings.rbtnSliceCut;
        private CheckBox chkGenerateLeadOppositeToCuttingStrategy => outerCuttingStrategySettings.chkGenerateLeadOppositeToCuttingStrategy;
        private SheetTextBox txtWorkDistance => bevelSettings.txtWorkDistance;
        private CheckBox chkHeightControl => bevelSettings.chkHeightControl;
        private CheckBox chkShowTopBevelObjects => bevelSettings.chkShowTopBevelObjects;
        private CheckBox chkShowSideBevelObjects => bevelSettings.chkShowSideBevelObjects;
        private CheckBox chkShowBottomBevelObjects => bevelSettings.chkShowBottomBevelObjects;
        private CheckBox chkFillPartsWithColor => bevelSettings.chkFillPartsWithColor;
        private RadioButton chkNewTorchType => bevelSettings.chkNewTorchType;
        private RadioButton chkOldTorchType => bevelSettings.chkOldTorchType;
        private SheetComboBox cmbSimulationKurf => simulationSettings.cmbSimulationKurf;
        private SheetTextBox txtEssiTolerance => simulationSettings.txtEssiTolerance;
        private Grid grdPipeFields => simulationSettings.grdPipeFields;
        private SheetTextBox txtCAxis => simulationSettings.txtCAxis;
        private SheetTextBox txtDAxisMinvalue => simulationSettings.txtDAxisMinvalue;
        private SheetTextBox txtDAxisMaxvalue => simulationSettings.txtDAxisMaxvalue;
        private SheetTextBox txtSegmentLength => simulationSettings.txtSegmentLength;
        private SheetTextBox txtDAIBValue => simulationSettings.txtDAIBValue;
        private CheckBox chkMergeLinesHavingSameDangle => simulationSettings.chkMergeLinesHavingSameDangle;
        private SheetTextBox txtConvertToArcsTolerance => toleranceSettings.txtConvertToArcsTolerance;
        private SheetTextBox txtDetectErrorTolerance => toleranceSettings.txtDetectErrorTolerance;
        private SheetTextBox txtReduceNodesTolerance => toleranceSettings.txtReduceNodesTolerance;
        private CheckBox chkAddNumberCounterForFileName => fileNamingSettings.chkAddNumberCounterForFileName;
        private CheckBox chkExcludeFirstfileFromCounting => fileNamingSettings.chkExcludeFirstfileFromCounting;
        private SheetTextBox txtFileCounter => fileNamingSettings.txtFileCounter;
        private SheetTextBox txtSymbolBetweenFileNameAndNumber => fileNamingSettings.txtSymbolBetweenFileNameAndNumber;
        private TextBlock tbkInvalidFileNameChar => fileNamingSettings.tbkInvalidFileNameChar;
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
                {
                    chkFillPartsWithColor_Checked(sender, new RoutedEventArgs());
                }
                else
                {
                    chkFillPartsWithColor_Unchecked(sender, new RoutedEventArgs());
                }
            };
            txtSymbolBetweenFileNameAndNumber.AddHandler(TextInputEvent,
                txtSymbolBetweenFileNameAndNumber_PreviewTextInput, RoutingStrategies.Tunnel);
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
            uc3DPartPreview.RefreshTheme();
        }

        public void SetLanguangeDictionary()
        {
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "ucoptiondialog");
            leadSettings.RefreshLanguage();
            displaySettings.RefreshLanguage();
            simulationSettings.Resources["MergeSameDAngle"] = LocalizedText.Get("Cam.MergeSameDAngle");
            fileNamingSettings.Resources["InvalidText"] = LocalizedText.Get("Common.InvalidText");
            if (cmbSimulationKurf.Items.FirstOrDefault() is ComboBoxItem actualKerf)
            {
                actualKerf.Content = OptionText("Real");
            }
        }

        private static string OptionText(string key) => LocalizedText.Get("Wpf.ucoptiondialog." + key);

        private void method_0()
        {
            cmbMachine.ItemsSource = MachineMasterDataProvider.GetMachineMasterDataProvider().GetMachineMastersMachineNames();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            SetLanguangeDictionary();
            bool_6 = false;
            if (CamCanvas != null)
            {
                CurrentApplicationMode = CamCanvas.CurrentApplicationMode;
            }
            _ = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
            _ = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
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
            {
                return;
            }

            int selected = tabControl.SelectedIndex;
            btnBack.IsEnabled = Enumerable.Range(0, Math.Max(0, selected)).Any(IsTabAvailable);
            btnNext.IsEnabled = selected >= 0 && Enumerable.Range(selected + 1, tabControl.Items.Count - selected - 1).Any(IsTabAvailable);
            btnNext.IsDefault = btnNext.IsEnabled;
            btnUpdate.IsDefault = !btnNext.IsEnabled;
        }

        private void SettingsSizeChanged(object sender, SizeChangedEventArgs e)
        {
            tabControl.Classes.Set("narrow", e.NewSize.Width < 700);
            tabControl.Classes.Set("wide-short", e.NewSize.Width >= 500 && e.NewSize.Height < 360);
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
            {
                return;
            }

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

        public void MakeSheetOptionsDisable()
        {
            cmbMateril.IsEnabled = false;
            cmbMaterilType.IsEnabled = false;
            cmbThickness.IsEnabled = false;
        }

        public bool IsJobPreparation { get; set; }
        internal Configuration PreparedJob { get; private set; }
        internal StockSheetInfo PreparedStock => (bool_0 || bool_1) ? stockSheetInfo_0 : null;
        internal Func<Task<StockSheetInfo>> SelectJobStock { get; set; }
        internal Func<Func<string, bool>, Task> ImportJobSheet { get; set; }

        public bool TrySaveAllConfig()
        {
            if (!ValidateSheetMargins())
            {
                return false;
            }

            Configuration draft = Configuration.Clone();
            if (IsJobPreparation)
            {
                CaptureSettings(draft);
                PreparedJob = draft;
                return true;
            }

            if (!Configuration.TryCommitSettings(() =>
            {
                CaptureSettings(draft);
                Configuration.CommitApplicationSettings(draft);
                Configuration.ReadAndUpdateLastJobConfig();
                Configuration.UnitConversionForAllByCurrentUnit(draft.MeasurementUnit);
                if (tabDisplay.IsVisible && displaySettings.RenderingMode != SceneRenderingPreference.Read())
                {
                    SceneRenderingPreference.Save(displaySettings.RenderingMode);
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
            foreach (ComboBoxItem item in cmbSimulationKurf.Items)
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
            ComboBoxItem comboBoxItem = new() { Content = OptionText("Real") };
            cmbSimulationKurf.Items.Add(comboBoxItem);
            CommonEnums.eMeasurementUnit eMeasurementUnit_ = (CommonEnums.eMeasurementUnit)Enum.Parse(typeof(CommonEnums.eMeasurementUnit), cmbMeasurementUnit.SelectedItem.ToString());
            for (int i = 1; i < 6; i++)
            {
                ComboBoxItem comboBoxItem2 = new();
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
                for (int i = 0; i < array.Length && double.TryParse(array[i].ToString(), out _); i++)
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
                MaterialThickness materialThickness = new();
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
            configuration.DrawingColor = cpDwColor.Color;
            configuration.BackgroundColor = cpBGColor.Color;
            configuration.SelectedObjectColor = cpSelColor.Color;
            configuration.MarkingColor = cpMarColor.Color;
            configuration.OpenShapeColor = cpOpenShapeColor.Color;
            configuration.ToolPathColor = cpToolPathColor.Color;
            configuration.RemnantColor = cpRemnantColor.Color;
            configuration.InvalidRemnantColor = cpInvalidRemnantColor.Color;
            configuration.SnapPointColor = cpSnapPointColor.Color;
            configuration.AcquiredSnapPointColor = cpAcquiredSnapPointColor.Color;
            configuration.TrackLineColor = cpTrackLineColor.Color;
            configuration.LeadInColor = cpLeadInColor.Color;
            configuration.LeadOutColor = cpLeadOutColor.Color;
            configuration.DimensionColor = cpDimensionColor.Color;
            configuration.GuideLineColor = cpGuideLineColor.Color;
            configuration.PiercingHoleColor = cpPiercingHoleColor.Color;
            configuration.BevelPiercingHoleColor = cpBevelPiercingHoleColor.Color;
            configuration.ZeroPiercingHoleColor = cpZeroPiercingHoleColor.Color;
            configuration.CrossHairLinesColor = cpCrossHairLinesColor.Color;
            configuration.TopBevelColor = cpTopBevelColor.Color;
            configuration.BottomBevelColor = cpBottomBevelColor.Color;
            configuration.CutEdgeColor = cpCutEdgeColor.Color;
            configuration.NotCutEdgeColor = cpNotCutEdgeColor.Color;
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
            configuration.SnapPointSettings.IncrementAngles = (lbIncrementTrackAngles.Items == null || lbIncrementTrackAngles.Items.Count == 0) ? new List<double>() : lbIncrementTrackAngles.Items.Cast<double>().ToList();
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
            configuration.PdfExportSettings.NumbersFillColor = cpPdfNumberColor.Color;
            configuration.PdfExportSettings.CustomerName = txtCustomerName.Text;
            configuration.PdfExportSettings.CustomerLogo = SaveSelectedPdfLogo(previousPdfLogo);
            configuration.PdfExportSettings.ShowTotalJobList = chbPdfShowTotalJobList.IsChecked ?? false;
            configuration.PdfExportSettings.IsAddNumberCounterForFileName = chkAddNumberCounterForFileName.IsChecked ?? true;
            configuration.PdfExportSettings.IsExcludeFirstFileFromCounting = chkExcludeFirstfileFromCounting.IsChecked ?? false;
            configuration.PdfExportSettings.FileCounterV7 = string.IsNullOrEmpty(txtFileCounter.Text.Trim()) ? 1 : (Convert.ToInt32(txtFileCounter.Text.Trim()).Equals(0) ? 1 : Convert.ToInt32(txtFileCounter.Text.Trim()));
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
            configuration.ExcelExportSettings.NumbersFillColor = cpExcelNumberColor.Color;
            configuration.ExcelExportSettings.ShowTotalJobList = chbExShowTotalJobList.IsChecked ?? false;
            configuration.ExcelExportSettings.SavePdfSeparately = chbSaveExcelSeparately.IsChecked ?? false;
            configuration.IsRulerVisible = chkShowRuler.IsChecked ?? false;
            configuration.IsCrossHairLinesVisible = chkShowCrossHairLines.IsChecked ?? false;
            configuration.IsReverseZoom = chkReverseZoom.IsChecked ?? false;
            configuration.RotationAngle = double.Parse(txtRotationAngle.Text);
            configuration.ExportDirectoryPath = ApplicationPaths.EnsureUserDirectory(txtExportDirectoryPath.Text);
            configuration.SheetStockHoldingDirectoryPath = ApplicationPaths.EnsureUserDirectory(txtNestFileLocation.Text.Trim());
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
                MaterialThickness materialThickness2 = new();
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
            object content = (cmbSimulationKurf.SelectedItem as ComboBoxItem).Content;
            double result;
            bool flag = double.TryParse(content.ToString(), out result);
            configuration.SimulationKerf = flag ? result : cuttingOffset;
            configuration.SimulationKerfIsReal = !flag;
            configuration.ConvertToArcsTolerance = txtConvertToArcsTolerance.Text.ConvertToDoubleSafe();
            configuration.ToleranceValue = txtDetectErrorTolerance.Text.ConvertToDoubleSafe();
            configuration.ReduceNodesTolerance = txtReduceNodesTolerance.Text.ConvertToDoubleSafe();
            double num = txtCAxis.Text.Trim().ConvertToDoubleSafe();
            configuration.PipeCAxis = (num < -90.0 || num > 450.0) ? (num % 360.0) : num;
            if (configuration.PipeCAxis < -90.0)
            {
                configuration.PipeCAxis = -90.0;
            }
            configuration.PipeMinDAxis = txtDAxisMinvalue.Text.Trim().ConvertToDoubleSafe();
            configuration.PipeMaxDAxis = txtDAxisMaxvalue.Text.Trim().ConvertToDoubleSafe();
            configuration.PipeSegmentLength = txtSegmentLength.Text.Trim().ConvertToDoubleSafe();
            configuration.PipeZeroLeadInOut = chkZeroLeadInOut.IsChecked ?? true;
            double num2 = txtDAIBValue.Text.Trim().ConvertToDoubleSafe();
            configuration.DAngleIncreaseByValue = (num2 <= 0.0) ? configuration.DAngleIncreaseByValue : num2;
            configuration.MergeLinesHavingSameDAngle = chkMergeLinesHavingSameDangle.IsChecked ?? false;
            CommonEnums.eMeasurementUnit eMeasurementUnit = (CommonEnums.eMeasurementUnit)Enum.Parse(typeof(CommonEnums.eMeasurementUnit), cmbMeasurementUnit.SelectedItem.ToString());
            if (eMeasurementUnit != configuration.MeasurementUnit)
            {
                configuration.SetDraftMeasurementUnit(eMeasurementUnit);
                configuration.SimulationKerf = flag ? result : configuration.CuttingOffset;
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
            cpDwColor.Color = configuration_0.DrawingColor;
            cpBGColor.Color = configuration_0.BackgroundColor;
            cpSelColor.Color = configuration_0.SelectedObjectColor;
            cpMarColor.Color = configuration_0.MarkingColor;
            cpOpenShapeColor.Color = configuration_0.OpenShapeColor;
            cpToolPathColor.Color = configuration_0.ToolPathColor;
            cpRemnantColor.Color = configuration_0.RemnantColor;
            cpInvalidRemnantColor.Color = configuration_0.InvalidRemnantColor;
            cpSnapPointColor.Color = configuration_0.SnapPointColor;
            cpTrackLineColor.Color = configuration_0.TrackLineColor;
            cpAcquiredSnapPointColor.Color = configuration_0.AcquiredSnapPointColor;
            cpLeadInColor.Color = configuration_0.LeadInColor;
            cpLeadOutColor.Color = configuration_0.LeadOutColor;
            cpDimensionColor.Color = configuration_0.DimensionColor;
            cpGuideLineColor.Color = configuration_0.GuideLineColor;
            cpPiercingHoleColor.Color = configuration_0.PiercingHoleColor;
            cpBevelPiercingHoleColor.Color = configuration_0.BevelPiercingHoleColor;
            cpZeroPiercingHoleColor.Color = configuration_0.ZeroPiercingHoleColor;
            cpCrossHairLinesColor.Color = configuration_0.CrossHairLinesColor;
            cpTopBevelColor.Color = configuration_0.TopBevelColor;
            cpBottomBevelColor.Color = configuration_0.BottomBevelColor;
            cpCutEdgeColor.Color = configuration_0.CutEdgeColor;
            cpNotCutEdgeColor.Color = configuration_0.NotCutEdgeColor;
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
            cpPdfNumberColor.Color = configuration_0.PdfExportSettings.NumbersFillColor;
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
            cpExcelNumberColor.Color = configuration_0.ExcelExportSettings.NumbersFillColor;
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

        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task<MessageBoxResult>> PresentOptionMessage { get; set; }
        internal Func<Task<bool>> ConfirmLeadSpacing { get; set; }
        private bool applying;

        private Task<bool> ValidateLeadSpacing()
        {
            if (!tabLeadInLeadOut.IsVisible || chkManualLeadInput.IsChecked == false
                || (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam && !chkManualLeadInput.IsEnabled))
            {
                return Task.FromResult(true);
            }

            double spacing = txtDistanceBetweenShapes.Text.Trim().ConvertToDoubleSafe();
            if (!leadSettings.CheckLeadInLeadOutLength(spacing)
                && txtSheetLeftMargin.Text.Trim().ConvertToDoubleSafe() <= spacing
                && txtSheetRightMargin.Text.Trim().ConvertToDoubleSafe() <= spacing
                && txtSheetTopMargin.Text.Trim().ConvertToDoubleSafe() <= spacing
                && txtSheetBottomMargin.Text.Trim().ConvertToDoubleSafe() <= spacing)
            {
                return Task.FromResult(true);
            }

            if (ConfirmLeadSpacing != null)
            {
                return this.IsAttachedToVisualTree() ? ConfirmLeadSpacing() : Task.FromResult(false);
            }

            if (TopLevel.GetTopLevel(this) is not Window owner)
            {
                return Task.FromResult(false);
            }

            FrmLeadInLeadOutValidationErrorDialog dialog = new();
            DialogHelper.ShowOwnedAvaloniaDialog(owner, dialog);
            return Task.FromResult(dialog.IsOkClicked);
        }

        private Task<MessageBoxResult> ShowOptionMessage(string message, string title, MessageBoxIcon icon) =>
            PresentOptionMessage?.Invoke(message, title, MessageBoxButtons.Ok, icon) ??
                Task.FromResult(Common.ShowMessage(message, title, MessageBoxButtons.Ok, icon));

        private void tabControl_SelectionChanged(object sender, SheetSelectionChangedEventArgs e)
        {
            if (autosaveWorkspace || e.Source != tabControl)
            {
                return;
            }
            method_2();
        }

        private async void btnNext_Click(object sender, RoutedEventArgs e) => await NavigateOptions(forward: true);

        private async void btnBack_Click(object sender, RoutedEventArgs e) => await NavigateOptions(forward: false);

        private async Task NavigateOptions(bool forward)
        {
            if (applying || OptionDialogTabs == null)
            {
                return;
            }

            applying = true;
            try
            {
                int selected = tabControl.SelectedIndex;
                if (selected >= 0 && (tabControl.Items[selected] == tabSheetSize && !await ValidateJobSheet()
                    || tabControl.Items[selected] == tabSheetMargins && !ValidateSheetMargins()))
                {
                    return;
                }

                int step = forward ? 1 : -1;
                for (int index = selected + step; index >= 0 && index < tabControl.Items.Count; index += step)
                {
                    if (!IsTabAvailable(index))
                    {
                        continue;
                    }

                    tabControl.SelectedIndex = index;
                    return;
                }
            }
            finally
            {
                applying = false;
            }
        }

        private async Task<bool> ValidateJobSheet()
        {
            if (!tabSheetSize.IsVisible)
            {
                return true;
            }

            foreach ((SheetComboBox picker, string key) in new[] { (cmbMachine, "Machine"), (cmbMateril, "Material"),
                (cmbMaterilType, "MaterialType"), (cmbThickness, "Thickness") })
            {
                if (picker.SelectedIndex >= 0)
                {
                    continue;
                }

                tabSheetSize.IsSelected = true;
                await ShowOptionMessage($"{OptionText(key)} {OptionText("Required")}", CommonFunction.GetUIMessage("Warning"), MessageBoxIcon.Error);
                picker.Focus();
                return false;
            }
            foreach (SheetTextBox field in new[] { txtSheetWidth, txtSheetHeight })
            {
                if (ReadSheetDimension(field).Valid)
                {
                    continue;
                }

                tabSheetSize.IsSelected = true;
                await ShowOptionMessage(CommonFunction.GetUIMessage("INVALID_PROPERTY_VALUE_MESSAGE"), CommonFunction.GetUIMessage("Warning"), MessageBoxIcon.Warning);
                DialogHelper.ReportInvalidNumber(field);
                return false;
            }
            return true;
        }

        private bool ValidateSheetMargins()
        {
            foreach (SheetTextBox field in new[] { txtSheetTopMargin, txtSheetBottomMargin, txtSheetLeftMargin, txtSheetRightMargin, txtDistanceBetweenShapes })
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

        public async void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (applying)
            {
                return;
            }

            applying = true;
            try
            {
                if (!await ValidateJobSheet())
                {
                    return;
                }

                if (!await ValidateLeadSpacing())
                {
                    tabLeadInLeadOut.IsSelected = true;
                    return;
                }
                if (!IsContinuous && !TrySaveAllConfig())
                {
                    return;
                }

                CloseWindowHandler?.Invoke();
                eventHandler_0?.Invoke(sender, e);
            }
            finally
            {
                applying = false;
            }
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

        private async void btnExportDirctoryBrowse_Click(object sender, RoutedEventArgs e) =>
            await BrowseSettingsDirectoryAsync(txtExportDirectoryPath, "ExportDirectory", saveExportDirectory);

        private async void btnNestFileLocation_Click(object sender, RoutedEventArgs e) =>
            await BrowseSettingsDirectoryAsync(txtNestFileLocation, "NestFileLocation", saveNestDirectory);

        private async Task BrowseSettingsDirectoryAsync(SheetTextBox field, string titleKey, Action save)
        {
            string title = OptionText(titleKey);
            string path;
            if (TopLevel.GetTopLevel(this) is Window owner)
            {
                path = await DialogHelper.SelectDirectoryAsync(owner, title, field.Text);
            }
            else
            {
                IStorageProvider storage = TopLevel.GetTopLevel(this)?.StorageProvider;
                if (storage?.CanPickFolder != true)
                {
                    return;
                }

                IReadOnlyList<IStorageFolder> folders = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = title });
                if (folders.Count == 0 || !this.IsAttachedToVisualTree())
                {
                    return;
                }

                using IStorageFolder folder = folders[0];
                path = folder.TryGetLocalPath();
                if (path == null || !Directory.Exists(path))
                {
                    SetSettingsStatus(SettingsText("Settings.DirectoryNotLocal"), error: true);
                    return;
                }
            }
            if (Directory.Exists(path))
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
                    MaterialThickness materialThickness = new();
                    txtCuttingOffset.Text = materialThickness.GetOffSetValueforSelectedThicknessId(Convert.ToInt32(cmbThickness.SelectedValue)).ToString();
                    txtCuttingOffset.IsEnabled = false;
                }
                method_21();
                method_40(_SheetCamShape);
            }
        }

        private void cmbLanguage_SelectionChanged(object sender, SheetSelectionChangedEventArgs e)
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

        private void chkUseLeadSettingsFromDB_Unchecked(object sender, RoutedEventArgs e)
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

        private async void chkUseOffsetFromDatabase_Unchecked(object sender, RoutedEventArgs e)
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
                    MessageBoxResult dialogResult = await ShowOptionMessage(obj.ToString(), CustomResourceManager.GetUIMessage("Warning"), MessageBoxIcon.Warning);
                    if (dialogResult == MessageBoxResult.Cancel)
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
                MaterialThickness materialThickness = new();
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
            StockSheetInfo selected;
            if (SelectJobStock != null)
            {
                selected = await SelectJobStock();
            }
            else if (TopLevel.GetTopLevel(this) is Window owner)
            {
                FrmStockSheetSelection dialog = new();
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
                selected = dialog.Accepted ? dialog.SelectedStockSheetInfo : null;
            }
            else
            {
                return;
            }

            if (selected != null)
            {
                _CanGenerate3DSheet = false;
                bool_0 = true;
                bool_1 = false;
                stockSheetInfo_0 = selected;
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
                int int_;
                int num = method_22(dictionary_, out int_);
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
                List<UsedPortionTool> list = new();
                if (stockSheetInfo_0 is StockUsedSheetInfo)
                {
                    list = StockHelper.CreateUsedPortionTools(stockSheetInfo_0 as StockUsedSheetInfo);
                }
                Rect sheet = new(0, -stockSheetInfo_0.Height, stockSheetInfo_0.Width, stockSheetInfo_0.Height);
                using SKPath remaining = RemnantHelper.CreateStockBoundary(sheet, list);
                if (!remaining.IsEmpty)
                {
                    CAMShapeTool cAMShapeTool = RemnantHelper.CreateCamShapeFromStock(remaining);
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
                int num = int_0 = dictionary_0.FirstOrDefault().Key;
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

        private async void btnImportDxf_Click(object sender, RoutedEventArgs e)
        {
            if (ImportJobSheet != null)
            {
                await ImportJobSheet(TryImportJobSheet);
                return;
            }
            if (TopLevel.GetTopLevel(this) is not Window owner)
            {
                return;
            }

            using OpenFileDialogWithPreview dialog = new(CommonEnums.FileExtension.DXF);
            DialogHelper.FitToWorkingArea(owner, dialog);
            await dialog.ShowDialog(owner);
            if (dialog.SelectedFiles.Count > 0 && !TryImportJobSheet(dialog.SelectedFiles[0]))
            {
                await ShowOptionMessage(OptionText("FailedToAddDXFSheet"), OptionText("ImportDxf"), MessageBoxIcon.Warning);
            }
        }

        private bool TryImportJobSheet(string path)
        {
            List<CAMShapeTool> shapes = ImportDxfHelper.RetriveCamShapesFromFilePath(path);
            if (shapes is not { Count: 1 } || shapes[0].CAMShapeParam.ClosedShapeOuterLayer == null)
            {
                return false;
            }

            CAMShapeTool cAMShapeTool = shapes[0];
            cAMShapeTool.CAMShapeParam.CommonCutObjects.Clear();
            cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
            cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
            UnitPoint offSet = new(0.0 - cAMShapeTool.BoundingBox.X, 0.0 - cAMShapeTool.BoundingBox.Y);
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            RectangleF rectangleF = new(0.0, 0.0 - cAMShapeTool.BoundingBox.Height, cAMShapeTool.BoundingBox.Width, cAMShapeTool.BoundingBox.Height);
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), rectangleF.Width, rectangleF.Height));
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
            if (closeShapeTool == null)
            {
                return false;
            }
            List<CloseShapeTool> usedOuterCloseShapes = ImportDxfHelper.GetUsedOuterCloseShapes(closeShapeTool, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
            List<UsedPortionTool> list2 = new();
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
            StockUsedSheetInfo stockUsedSheetInfo = new();
            stockUsedSheetInfo.StockSheetInfoId = -1;
            stockUsedSheetInfo.MeasurementUnit = Configuration.GetConfiguration().MeasurementUnit;
            stockUsedSheetInfo.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2);
            StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
            Rect sheet = new(rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
            using SKPath remaining = RemnantHelper.CreateStockBoundary(sheet, list2);
            SKRect bounds = remaining.TightBounds;
            stockUsedSheetInfo2.Height = Math.Round(bounds.Height, 2);
            stockUsedSheetInfo2.Width = Math.Round(bounds.Width, 2);
            stockUsedSheetInfo2.UsedPortionInfo = null;
            StockUsedPortionInfo stockUsedPortionInfo = stockUsedSheetInfo2.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2);
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(stockUsedPortionInfo.UsedSheetDrawObjs.ToList());
            stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
            stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
            stockSheetInfo_0 = stockUsedSheetInfo2;
            _CanGenerate3DSheet = false;
            txtSheetHeight.Text = stockSheetInfo_0.Height.ToString();
            txtSheetHeight.IsEnabled = false;
            txtSheetWidth.Text = stockSheetInfo_0.Width.ToString();
            txtSheetWidth.IsEnabled = false;
            bool_0 = false;
            bool_1 = true;
            _SheetCamShape = cAMShapeTool;
            _CanGenerate3DSheet = true;
            method_40(cAMShapeTool);
            return true;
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
            Dictionary<string, string> dictionary = new();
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

        private async void btnLogo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AvImaging.Bitmap image;
                if (TopLevel.GetTopLevel(this) is Window owner)
                {
                    using OpenFileDialogWithPreview dialog = new(Configuration.GetConfiguration().OpenFileDialogFolderPath,
                        allowMultiple: false, CommonEnums.FileExtension.LogoImage)
                    {
                        Title = OptionText("Logo")
                    };
                    if (!dialog.OpenForSelection(owner))
                    {
                        return;
                    }

                    image = ReadPdfLogo(dialog.SelectedFiles[0]);
                }
                else
                {
                    IStorageProvider storage = TopLevel.GetTopLevel(this)?.StorageProvider;
                    if (storage?.CanOpen != true)
                    {
                        return;
                    }

                    IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
                    {
                        Title = OptionText("Logo"),
                        FileTypeFilter = [FilePickerFileTypes.ImageAll]
                    });
                    if (files.Count == 0 || !this.IsAttachedToVisualTree())
                    {
                        return;
                    }

                    using IStorageFile item = files[0];
                    await using Stream stream = await item.OpenReadAsync();
                    image = ReadPdfLogo(stream);
                }
                if (autosaveWorkspace)
                {
                    if (image == null)
                    {
                        SetSettingsStatus(SettingsText("Settings.UnreadableImage"), error: true);
                        return;
                    }
                    using (image)
                    {
                        SaveWorkspaceLogo(image);
                    }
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
            {
                return null;
            }

            try
            {
                using FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
                return ReadPdfLogo(stream);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException
                or FormatException or NotSupportedException or InvalidOperationException or System.Security.SecurityException)
            {
                return null;
            }
        }

        private static AvImaging.Bitmap ReadPdfLogo(Stream stream)
        {
            try
            {
                return new AvImaging.Bitmap(stream);
            }
            catch (Exception error) when (error is IOException or ArgumentException or FormatException
                or NotSupportedException or InvalidOperationException)
            {
                return null;
            }
        }


        private void ShowPdfLogoPreview(PdfExportSettings settings) =>
            ReplacePdfLogoPreview(ReadPdfLogo(settings.GetCustomerLogoLocalValue()) ?? ReadPdfLogo(ApplicationPaths.ReportLogo));

        private void ReplacePdfLogoPreview(AvImaging.Bitmap bitmap)
        {
            Bitmap previous = imgLogo.Source as AvImaging.Bitmap;
            imgLogo.Source = bitmap;
            previous?.Dispose();
        }

        private string SaveSelectedPdfLogo(string previous)
        {
            if (pendingPdfLogo == null)
            {
                return previous;
            }

            string path = Path.Combine(ApplicationPaths.ReportDataDirectory, "custom-report-logo.png");
            AtomicUserFile.Update(path, () =>
                AtomicUserFile.Replace(path, stream => pendingPdfLogo.Save(stream, AvImaging.PngBitmapEncoderOptions.Default)));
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

        private void chkZeroLeadInOut_Checked(object sender, RoutedEventArgs e)
        {
            bool flag = chkZeroLeadInOut.IsChecked ?? true;
            method_37(!flag);
        }

        private async void chkManualLeadInput_Checked(object sender, RoutedEventArgs e)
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
                MessageBoxResult dialogResult = await ShowOptionMessage(obj.ToString(), CustomResourceManager.GetUIMessage("Warning"), MessageBoxIcon.Warning);
                if (dialogResult == MessageBoxResult.Cancel)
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
                    Class2439 @class = new();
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
            {
                pdfReportSettings.pdfNotesSection.IsVisible = mPartInfosList.Count > 0;
            }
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

        private async void btnAddAngle_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtIncrementAngle.Text))
            {
                return;
            }

            if (!double.TryParse(txtIncrementAngle.Text.Trim(), out double angle) || !double.IsFinite(angle))
            {
                DialogHelper.ReportInvalidNumber(txtIncrementAngle);
                return;
            }

            double normalized = angle % 360.0;
            if (normalized < 0.0)
            {
                normalized = 360.0 - Math.Abs(normalized);
            }

            DialogHelper.ClearInvalidNumber(txtIncrementAngle);
            ItemCollection angles = lbIncrementTrackAngles.Items;
            if (angles.Contains(normalized))
            {
                await ShowOptionMessage(OptionText("AngleAlreadyPresent"), CommonFunction.GetUIMessage("INVALID"), MessageBoxIcon.Warning);
            }
            else
            {
                object[] selected = lbIncrementTrackAngles.SelectedItems.Cast<object>().ToArray();
                double[] sorted = angles.Cast<double>().Append(normalized).OrderBy(value => value).ToArray();
                angles.Clear();
                foreach (double value in sorted)
                {
                    angles.Add(value);
                }

                foreach (object value in selected)
                {
                    lbIncrementTrackAngles.SelectedItems.Add(value);
                }

                saveAngleList?.Invoke();
            }
            txtIncrementAngle.Clear();
            txtIncrementAngle.Focus();
        }

        private void btnDeleteAngle_Click(object sender, RoutedEventArgs e)
        {
            object[] selected = lbIncrementTrackAngles.SelectedItems.Cast<object>().ToArray();
            foreach (object value in selected)
            {
                lbIncrementTrackAngles.Items.Remove(value);
            }

            if (selected.Length > 0)
            {
                saveAngleList?.Invoke();
            }
        }

        private void cmbMeasurementUnit_SelectionChanged(object sender, SheetSelectionChangedEventArgs e)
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
                (bool widthValid, double num) = ReadSheetDimension(txtSheetWidth);
                (bool heightValid, double num2) = ReadSheetDimension(txtSheetHeight);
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

        private void SheetSizeChanged(object sender, TextChangingEventArgs e)
        {
            SheetTextBox field = (SheetTextBox)sender;
            (bool valid, double value) = ReadSheetDimension(field);
            field.Classes.Set("invalid", !valid);
            if (!valid)
            {
                return;
            }

            if (field == txtSheetWidth)
            {
                SheetWidth = value;
            }
            else
            {
                SheetHeight = value;
            }

            method_40(_SheetCamShape);
        }

        private static (bool Valid, double Value) ReadSheetDimension(SheetTextBox field) =>
            ReadNumber(field.Text, double.Epsilon, Math.Ceiling(CommonConstants.GetMaximumSheetLength()));

        private void method_41()
        {
            InvalidFileNameChar = Path.GetInvalidFileNameChars();
            StringBuilder stringBuilder_0 = new();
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


    }
}
