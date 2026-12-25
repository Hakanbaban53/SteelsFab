using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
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
using SteelsFab.Localization;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.Data;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Storage;
using SheetComboBox = Avalonia.Controls.ComboBox;
using SheetTextBox = Avalonia.Controls.TextBox;
using SheetSelectionChangedEventArgs = Avalonia.Controls.SelectionChangedEventArgs;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using Avalonia;
using Avalonia.Media.Imaging;
using SkiaSharp;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcOptionDialog : UserControl, INotifyPropertyChanged
    {
        public delegate void CloseWindowDelegate();

        private class PartInfoItem : INotifyPropertyChanged
        {
            [field: CompilerGenerated]
            public IDrawObject? Part
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string? Title
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public ExtraInfo ExtraInfo
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public event PropertyChangedEventHandler? PropertyChanged;

            public string? Note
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

            public string? Note1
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

            public PartInfoItem()
            {
                ExtraInfo = new ExtraInfo();
            }
        }

        private Bitmap? pendingPdfLogo;

        private readonly double double_0 = 1500.0 * CommonConstants.MMScan;

        private readonly double double_1 = 3000.0 * CommonConstants.MMScan;

        private bool bool_0;

        private bool bool_1;

        private StockSheetInfo? stockSheetInfo_0;

        private bool bool_2;

        private bool bool_3;

        private bool bool_4;

        private bool bool_5;

        private bool bool_6;

        private EventHandler? eventHandler_0;

        public CloseWindowDelegate? CloseWindowHandler { get; set; }

        private double double_2;

        private double double_3;

        private bool bool_7 = true;


        [field: CompilerGenerated]
        public bool IsShowBevelTopChanged
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public bool IsShowBevelSideChanged
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public bool IsShowBevelBottomChanged
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public CamCanvas? CamCanvas
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CAMShapeTool? SheetCamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private bool CanGenerate3DSheet
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private int CurrentMachineId => CmbMachine.SelectedIndex != -1 && CmbMachine.SelectedItem != null
                    ? ((KeyValuePair<int, string>)CmbMachine.SelectedItem).Key
                    : -1;

        private int CurrentMaterialId => CmbMateril.SelectedIndex != -1 && CmbMateril.SelectedItem != null
                    ? ((KeyValuePair<int, string>)CmbMateril.SelectedItem).Key
                    : -1;

        private int CurrentMaterialTypeId => CmbMaterilType.SelectedIndex != -1 && CmbMaterilType.SelectedItem != null
                    ? ((KeyValuePair<int, string>)CmbMaterilType.SelectedItem).Key
                    : -1;

        private int CurrentMaterialThicknessId => CmbThickness.SelectedIndex != -1 && CmbThickness.SelectedItem != null
                    ? ((KeyValuePair<int, double>)CmbThickness.SelectedItem).Key
                    : -1;

        public int SelectedTabIndex
        {
            get => tabControl.SelectedIndex; set => tabControl.SelectedIndex = value;
        }

        [field: CompilerGenerated]
        public bool IsContinuous
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public double DistanceBwShapes => ReadNumber(TxtDistanceBetweenShapes.Text).Value;

        public double CuttingOffset => ReadNumber(TxtCuttingOffset.Text).Value;

        public double SheetWidth
        {
            get => double_2;
            set
            {
                double_2 = value;
                OnPropertyChanged("SheetWidth");
            }
        }

        public double SheetHeight
        {
            get => double_3;
            set
            {
                double_3 = value;
                OnPropertyChanged("SheetHeight");
            }
        }

        public bool IsNewTorch
        {
            get => bool_7;
            set
            {
                bool_7 = value;
                OnPropertyChanged("IsNewTorch");
            }
        }

        public double SheetLeftMargin => ReadNumber(TxtSheetLeftMargin.Text).Value;

        public double SheetRightMargin => ReadNumber(TxtSheetRightMargin.Text).Value;

        public double SheetTopMargin => ReadNumber(TxtSheetTopMargin.Text).Value;

        public double SheetBottomMargin => ReadNumber(TxtSheetBottomMargin.Text).Value;

        [field: CompilerGenerated]
        private string? CurrentLanguage
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<CommonEnums.OptionDialogTabs>? OptionDialogTabs
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<IPartInfo>? MPartInfos
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<PartInfoItem>? MPartInfosList
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public new event PropertyChangedEventHandler? PropertyChanged;

        public event EventHandler SettingsChanged
        {
            add
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        private CheckBox ChbPartCuttingTime => pdfReportSettings.chbPartCuttingTime;
        private CheckBox ChbLeadInOutTime => pdfReportSettings.chbLeadInOutTime;
        private CheckBox ChbRapidTraverseTime => pdfReportSettings.chbRapidTraverseTime;
        private CheckBox ChbShowExtraCutting => pdfReportSettings.chbShowExtraCutting;
        private CheckBox ChbShowCost => pdfReportSettings.chbShowCost;
        private CheckBox ChbShowOnlyLeadGeneratedObjects => pdfReportSettings.chbShowOnlyLeadGeneratedObjects;
        private CheckBox ChbIsAddNumbersAllowed => pdfReportSettings.chbIsAddNumbersAllowed;
        private CheckBox ChbIsFillColorAllowed => pdfReportSettings.chbIsFillColorAllowed;
        private CheckBox ChbIsDrawToolPathAllowed => pdfReportSettings.chbIsDrawToolPathAllowed;
        private CheckBox ChbSavePdfSeparately => pdfReportSettings.chbSavePdfSeparately;
        private CheckBox ChbShowPartBarcode => pdfReportSettings.chbShowPartBarcode;
        private CheckBox ChbPdfShowTotalJobList => pdfReportSettings.chbPdfShowTotalJobList;
        private CheckBox ChbTotalCutList => pdfReportSettings.chbTotalCutList;
        private SheetTextBox TxtCustomerName => pdfReportSettings.txtCustomerName;
        private CanvasColorPicker CpPdfNumberColor => pdfReportSettings.cpPdfNumberColor;
        private Image ImgLogo => pdfReportSettings.imgLogo;
        private Button BtnLogo => pdfReportSettings.btnLogo;
        private DataGrid DgvShapeDetails => pdfReportSettings.dgvShapeDetails;
        private CheckBox ChbExPartCuttingTime => excelReportSettings.chbExPartCuttingTime;
        private CheckBox ChbExLeadInOutTime => excelReportSettings.chbExLeadInOutTime;
        private CheckBox ChbExRapidTraverseTime => excelReportSettings.chbExRapidTraverseTime;
        private CheckBox ChbExShowExtraCutting => excelReportSettings.chbExShowExtraCutting;
        private CheckBox ChbExShowCost => excelReportSettings.chbExShowCost;
        private CheckBox ChbExShowOnlyLeadGeneratedObjects => excelReportSettings.chbExShowOnlyLeadGeneratedObjects;
        private CanvasColorPicker CpExcelNumberColor => excelReportSettings.cpExcelNumberColor;
        private CheckBox ChbExIsAddNumbersAllowed => excelReportSettings.chbExIsAddNumbersAllowed;
        private CheckBox ChbExIsFillColorAllowed => excelReportSettings.chbExIsFillColorAllowed;
        private CheckBox ChbExIsDrawToolPathAllowed => excelReportSettings.chbExIsDrawToolPathAllowed;
        private CheckBox ChbSaveExcelSeparately => excelReportSettings.chbSaveExcelSeparately;
        private CheckBox ChbExShowPartBarcode => excelReportSettings.chbExShowPartBarcode;
        private CheckBox ChbExShowTotalJobList => excelReportSettings.chbExShowTotalJobList;
        private CheckBox ChbExTotalCutList => excelReportSettings.chbExTotalCutList;
        private DataGrid DgvExShapeDetails => excelReportSettings.dgvExShapeDetails;
        private SheetComboBox CmbLanguage => displaySettings.cmbLanguage;
        private SheetComboBox CmbMeasurementUnit => displaySettings.cmbMeasurementUnit;
        private SheetComboBox CmbRulerStyle => displaySettings.cmbRulerStyle;
        private SheetTextBox TxtPointRadius => displaySettings.txtPointRadius;
        private SheetTextBox TxtZoomFactor => displaySettings.txtZoomFactor;
        private SheetTextBox TxtRotationAngle => displaySettings.txtRotationAngle;
        private SheetTextBox TxtEssiDistanceTolerance => displaySettings.txtEssiDistanceTolerance;
        private SheetTextBox TxtExportDirectoryPath => displaySettings.txtExportDirectoryPath;
        private SheetTextBox TxtNestFileLocation => displaySettings.txtNestFileLocation;
        private CheckBox ChkShowRuler => displaySettings.chkShowRuler;
        private CheckBox ChkShowCrossHairLines => displaySettings.chkShowCrossHairLines;
        private CheckBox ChkIsFillPartsDisplay => displaySettings.chkIsFillPartsDisplay;
        private CheckBox ChkReverseZoom => displaySettings.chkReverseZoom;
        private CanvasColorPicker CpDwColor => displaySettings.cpDwColor;
        private CanvasColorPicker CpBGColor => displaySettings.cpBGColor;
        private CanvasColorPicker CpSelColor => displaySettings.cpSelColor;
        private CanvasColorPicker CpMarColor => displaySettings.cpMarColor;
        private CanvasColorPicker CpOpenShapeColor => displaySettings.cpOpenShapeColor;
        private CanvasColorPicker CpToolPathColor => displaySettings.cpToolPathColor;
        private CanvasColorPicker CpRemnantColor => displaySettings.cpRemnantColor;
        private CanvasColorPicker CpInvalidRemnantColor => displaySettings.cpInvalidRemnantColor;
        private CanvasColorPicker CpLeadInColor => displaySettings.cpLeadInColor;
        private CanvasColorPicker CpLeadOutColor => displaySettings.cpLeadOutColor;
        private CanvasColorPicker CpDimensionColor => displaySettings.cpDimensionColor;
        private CanvasColorPicker CpGuideLineColor => displaySettings.cpGuideLineColor;
        private CanvasColorPicker CpPiercingHoleColor => displaySettings.cpPiercingHoleColor;
        private CanvasColorPicker CpBevelPiercingHoleColor => displaySettings.cpBevelPiercingHoleColor;
        private CanvasColorPicker CpZeroPiercingHoleColor => displaySettings.cpZeroPiercingHoleColor;
        private CanvasColorPicker CpCrossHairLinesColor => displaySettings.cpCrossHairLinesColor;
        private CanvasColorPicker CpTopBevelColor => displaySettings.cpTopBevelColor;
        private CanvasColorPicker CpBottomBevelColor => displaySettings.cpBottomBevelColor;
        private CanvasColorPicker CpCutEdgeColor => displaySettings.cpCutEdgeColor;
        private CanvasColorPicker CpNotCutEdgeColor => displaySettings.cpNotCutEdgeColor;
        private CheckBox CbVertexSnapPoint => objectSnapSettings.cbVertexSnapPoint;
        private CheckBox CbMidSnapPoint => objectSnapSettings.cbMidSnapPoint;
        private CheckBox CbIntersectSnapPoint => objectSnapSettings.cbIntersectSnapPoint;
        private CheckBox CbCenterSnapPoint => objectSnapSettings.cbCenterSnapPoint;
        private CheckBox CbQuadrantSnapPoint => objectSnapSettings.cbQuadrantSnapPoint;
        private CheckBox CbDivisionSnapPoint => objectSnapSettings.cbDivisionSnapPoint;
        private CheckBox CbPerpendicularSnapPoint => objectSnapSettings.cbPerpendicularSnapPoint;
        private CheckBox CbTangentSnapPoint => objectSnapSettings.cbTangentSnapPoint;
        private CheckBox CbNearestSnapPoint => objectSnapSettings.cbNearestSnapPoint;
        private CheckBox CbNodeSnapPoint => objectSnapSettings.cbNodeSnapPoint;
        private CheckBox CbTemporaryTrackSnapPoint => objectSnapSettings.cbTemporaryTrackSnapPoint;
        private CheckBox CbExtensionSnapPoint => objectSnapSettings.cbExtensionSnapPoint;
        private RadioButton RbAutomatic => objectSnapSettings.rbAutomatic;
        private RadioButton RbShiftToAcquire => objectSnapSettings.rbShiftToAcquire;
        private RadioButton RbTrackOrthogonalOnly => objectSnapSettings.rbTrackOrthogonalOnly;
        private RadioButton RbTrackAllPolarAngles => objectSnapSettings.rbTrackAllPolarAngles;
        private SheetTextBox TxtPolarDistance => objectSnapSettings.txtPolarDistance;
        private SheetTextBox TxtIncrementAngle => objectSnapSettings.txtIncrementAngle;
        private ListBox LbIncrementTrackAngles => objectSnapSettings.lbIncrementTrackAngles;
        private CanvasColorPicker CpSnapPointColor => objectSnapSettings.cpSnapPointColor;
        private CanvasColorPicker CpAcquiredSnapPointColor => objectSnapSettings.cpAcquiredSnapPointColor;
        private CanvasColorPicker CpTrackLineColor => objectSnapSettings.cpTrackLineColor;
        private UcLeadSettings LeadSettings => leadInOutSettings.leadSettings;
        private CheckBox ChkUseOffsetFromDatabase => leadInOutSettings.chkUseOffsetFromDatabase;
        private CheckBox ChkAllowLeadInOutPointOutsideCanvas => leadInOutSettings.chkAllowLeadInOutPointOutsideCanvas;
        private CheckBox ChkZeroLeadInOut => leadInOutSettings.chkZeroLeadInOut;
        private CheckBox ChkManualLeadInput => leadInOutSettings.chkManualLeadInput;
        private CheckBox ChkUseLeadSettingsFromDB => leadInOutSettings.chkUseLeadSettingsFromDB;
        private SheetTextBox TxtCuttingOffset => leadInOutSettings.txtCuttingOffset;
        private NumericUpDown UdLeadThickness => leadInOutSettings.udLeadThickness;
        private bool initialized;
        private CommonEnums.EApplicationMode CurrentApplicationMode { get; set; }
        private RadioButton RbtnOuterStrategy1 => outerCuttingStrategySettings.rbtnOuterStrategy1;
        private RadioButton RbtnOuterStrategy2 => outerCuttingStrategySettings.rbtnOuterStrategy2;
        private RadioButton RbtnOuterStrategy3 => outerCuttingStrategySettings.rbtnOuterStrategy3;
        private RadioButton RbtnOuterStrategy4 => outerCuttingStrategySettings.rbtnOuterStrategy4;
        private RadioButton RbOuterXPlusYPlus => outerCuttingStrategySettings.rbOuterXPlusYPlus;
        private RadioButton RbOuterXPlusYMinus => outerCuttingStrategySettings.rbOuterXPlusYMinus;
        private RadioButton RbOuterXMinusYPlus => outerCuttingStrategySettings.rbOuterXMinusYPlus;
        private RadioButton RbOuterXMinusYMinus => outerCuttingStrategySettings.rbOuterXMinusYMinus;
        private RadioButton RbtnInnerStrategy1 => innerCuttingStrategySettings.rbtnInnerStrategy1;
        private RadioButton RbtnInnerStrategy2 => innerCuttingStrategySettings.rbtnInnerStrategy2;
        private RadioButton RbtnInnerStrategy3 => innerCuttingStrategySettings.rbtnInnerStrategy3;
        private RadioButton RbtnInnerStrategy4 => innerCuttingStrategySettings.rbtnInnerStrategy4;
        private RadioButton RbtnInnerStrategy5 => innerCuttingStrategySettings.rbtnInnerStrategy5;
        private RadioButton RbInnerXPlusYPlus => innerCuttingStrategySettings.rbInnerXPlusYPlus;
        private RadioButton RbInnerXPlusYMinus => innerCuttingStrategySettings.rbInnerXPlusYMinus;
        private RadioButton RbInnerXMinusYPlus => innerCuttingStrategySettings.rbInnerXMinusYPlus;
        private RadioButton RbInnerXMinusYMinus => innerCuttingStrategySettings.rbInnerXMinusYMinus;
        private StackPanel PnlCommonCutStrategy => outerCuttingStrategySettings.pnlCommonCutStrategy;
        private RadioButton RbtnPartCut => outerCuttingStrategySettings.rbtnPartCut;
        private RadioButton RbtnSliceCut => outerCuttingStrategySettings.rbtnSliceCut;
        private CheckBox ChkGenerateLeadOppositeToCuttingStrategy => outerCuttingStrategySettings.chkGenerateLeadOppositeToCuttingStrategy;
        private SheetTextBox TxtWorkDistance => bevelSettings.txtWorkDistance;
        private CheckBox ChkHeightControl => bevelSettings.chkHeightControl;
        private CheckBox ChkShowTopBevelObjects => bevelSettings.chkShowTopBevelObjects;
        private CheckBox ChkShowSideBevelObjects => bevelSettings.chkShowSideBevelObjects;
        private CheckBox ChkShowBottomBevelObjects => bevelSettings.chkShowBottomBevelObjects;
        private CheckBox ChkFillPartsWithColor => bevelSettings.chkFillPartsWithColor;
        private RadioButton ChkNewTorchType => bevelSettings.chkNewTorchType;
        private RadioButton ChkOldTorchType => bevelSettings.chkOldTorchType;
        private SheetComboBox CmbSimulationKurf => simulationSettings.cmbSimulationKurf;
        private SheetTextBox TxtEssiTolerance => simulationSettings.txtEssiTolerance;
        private Grid GrdPipeFields => simulationSettings.grdPipeFields;
        private SheetTextBox TxtCAxis => simulationSettings.txtCAxis;
        private SheetTextBox TxtDAxisMinvalue => simulationSettings.txtDAxisMinvalue;
        private SheetTextBox TxtDAxisMaxvalue => simulationSettings.txtDAxisMaxvalue;
        private SheetTextBox TxtSegmentLength => simulationSettings.txtSegmentLength;
        private SheetTextBox TxtDAIBValue => simulationSettings.txtDAIBValue;
        private CheckBox ChkMergeLinesHavingSameDangle => simulationSettings.chkMergeLinesHavingSameDangle;
        private SheetTextBox TxtConvertToArcsTolerance => toleranceSettings.txtConvertToArcsTolerance;
        private SheetTextBox TxtDetectErrorTolerance => toleranceSettings.txtDetectErrorTolerance;
        private SheetTextBox TxtReduceNodesTolerance => toleranceSettings.txtReduceNodesTolerance;
        private CheckBox ChkAddNumberCounterForFileName => fileNamingSettings.chkAddNumberCounterForFileName;
        private CheckBox ChkExcludeFirstfileFromCounting => fileNamingSettings.chkExcludeFirstfileFromCounting;
        private SheetTextBox TxtFileCounter => fileNamingSettings.txtFileCounter;
        private SheetTextBox TxtSymbolBetweenFileNameAndNumber => fileNamingSettings.txtSymbolBetweenFileNameAndNumber;
        private TextBlock TbkInvalidFileNameChar => fileNamingSettings.tbkInvalidFileNameChar;
        private Uc3DPartPreview Uc3DPartPreview => sheetSizeSettings.uc3DPartPreview;
        private SheetComboBox CmbMachine => sheetSizeSettings.cmbMachine;
        private SheetComboBox CmbMateril => sheetSizeSettings.cmbMateril;
        private SheetComboBox CmbMaterilType => sheetSizeSettings.cmbMaterilType;
        private SheetComboBox CmbThickness => sheetSizeSettings.cmbThickness;
        private SheetTextBox TxtSheetWidth => sheetSizeSettings.txtSheetWidth;
        private SheetTextBox TxtSheetHeight => sheetSizeSettings.txtSheetHeight;
        private SheetTextBox TxtSheetTopMargin => sheetMarginSettings.txtSheetTopMargin;
        private SheetTextBox TxtSheetBottomMargin => sheetMarginSettings.txtSheetBottomMargin;
        private SheetTextBox TxtSheetLeftMargin => sheetMarginSettings.txtSheetLeftMargin;
        private SheetTextBox TxtSheetRightMargin => sheetMarginSettings.txtSheetRightMargin;
        private SheetTextBox TxtDistanceBetweenShapes => sheetMarginSettings.txtDistanceBetweenShapes;

        public UcOptionDialog()
        {
            InitializeComponent();
            BtnLogo.Click += BtnLogoClick;
            objectSnapSettings.CanvasBackground = CpBGColor.Color;
            CpBGColor.ColorChanged += (_, _) => objectSnapSettings.CanvasBackground = CpBGColor.Color;
            CmbMeasurementUnit.SelectionChanged += CmbMeasurementUnitSelectionChanged;
            displaySettings.btnExportDirctoryBrowse.Click += OnBrowseExportDirectoryClicked;
            displaySettings.btnNestFileLocation.Click += OnBrowseNestDirectoryClicked;
            ChkIsFillPartsDisplay.IsCheckedChanged += (_, _) => ChkFillPartsWithColor.IsChecked = ChkIsFillPartsDisplay.IsChecked;
            objectSnapSettings.btnAddAngle.Click += OnAddAngleClicked;
            objectSnapSettings.btnDeleteAngle.Click += OnDeleteAngleClicked;
            ChkUseOffsetFromDatabase.IsCheckedChanged += ChkUseOffsetFromDatabaseUnchecked;
            ChkZeroLeadInOut.IsCheckedChanged += ChkZeroLeadInOutChecked;
            ChkManualLeadInput.IsCheckedChanged += ChkManualLeadInputChecked;
            ChkUseLeadSettingsFromDB.IsCheckedChanged += ChkUseLeadSettingsFromDBUnchecked;
            ChkFillPartsWithColor.IsCheckedChanged += (sender, args) =>
            {
                if (ChkFillPartsWithColor.IsChecked == true)
                {
                    OnFillPartsWithColorChecked(sender, new RoutedEventArgs());
                }
                else
                {
                    ChkFillPartsWithColorUnchecked(sender, new RoutedEventArgs());
                }
            };
            TxtSymbolBetweenFileNameAndNumber.AddHandler(TextInputEvent,
                TxtSymbolBetweenFileNameAndNumberPreviewTextInput, RoutingStrategies.Tunnel);
            CmbMachine.SelectionChanged += OnMachineSelectionChanged;
            CmbMateril.SelectionChanged += OnMaterialSelectionChanged;
            CmbMaterilType.SelectionChanged += OnMaterialTypeSelectionChanged;
            CmbThickness.SelectionChanged += OnThicknessSelectionChanged;
            TxtSheetWidth.TextChanging += SheetSizeChanged;
            TxtSheetHeight.TextChanging += SheetSizeChanged;
            sheetSizeSettings.btnSheetStock.Click += OnSheetStockClicked;
            sheetSizeSettings.btnImportDxf.Click += OnImportDxfClicked;
            RefreshAvaloniaSettingsTheme(this, EventArgs.Empty);
            Loaded += (_, _) => AppTheme.Changed += RefreshAvaloniaSettingsTheme;
            Unloaded += (_, _) => AppTheme.Changed -= RefreshAvaloniaSettingsTheme;
            TxtSheetHeight.Text = double_0.ToString(CultureInfo.CurrentCulture);
            TxtSheetWidth.Text = double_1.ToString(CultureInfo.CurrentCulture);
            SheetHeight = double_0;
            SheetWidth = double_1;
            DataContext = this;
        }

        private void RefreshAvaloniaSettingsTheme(object? sender, EventArgs args)
        {
            DialogHelper.ApplyThemeResources(this);
            Uc3DPartPreview.RefreshTheme();
        }

        public void SetLanguangeDictionary()
        {
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "ucoptiondialog");
            LeadSettings.RefreshLanguage();
            displaySettings.RefreshLanguage();
            simulationSettings.Resources["MergeSameDAngle"] = LocalizedText.Get("Cam.MergeSameDAngle");
            fileNamingSettings.Resources["InvalidText"] = LocalizedText.Get("Common.InvalidText");
            if (CmbSimulationKurf.Items is { Count: > 0 } kerfItems && kerfItems[0] is ComboBoxItem actualKerf)
            {
                actualKerf.Content = OptionText("Real");
            }
        }

        private static string OptionText(string key)
        {
            return LocalizedText.Get("Wpf.ucoptiondialog." + key) ?? key;
        }

        private void LoadMachineChoices()
        {
            CmbMachine.ItemsSource = MachineMasterDataProvider.GetMachineMastersMachineNames();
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
            _ = MaterialLeadSettingsDataProvider.Instance;
            _ = MaterialAlternativeLeadSettingsDataProvider.Instance;
            LoadMachineChoices();
            Method25();
            Method26();
            Method6();
            TxtSheetWidth.Text = SheetWidth.ToString(CultureInfo.InvariantCulture);
            TxtSheetHeight.Text = SheetHeight.ToString(CultureInfo.InvariantCulture);
            CmbLanguage.SelectionChanged += CmbLanguageSelectionChanged;
            Method2();
            Method41();
            CanGenerate3DSheet = true;
            Method40(null);
            bool_6 = true;
            LoadAutosaveWorkspace();
        }

        private void SetOptionTabsVisible(bool visible)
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

        private void Method2()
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

        private bool IsTabAvailable(int index)
        {
            return tabControl.Items[index] is TabItem { IsVisible: true, IsEnabled: true };
        }

        public void LoadTabs(IReadOnlyList<CommonEnums.OptionDialogTabs>? list3)
        {
            if (list3 == null)
            {
                return;
            }
            SetOptionTabsVisible(false);
            List<CommonEnums.OptionDialogTabs> collection = [.. list3.OrderBy(optionDialogTabs_0 => optionDialogTabs_0)];
            OptionDialogTabs = [.. collection];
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
                        PnlCommonCutStrategy.IsVisible = false;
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
                        PnlCommonCutStrategy.IsVisible = true;
                        break;
                    case CommonEnums.OptionDialogTabs.All:
                        SetOptionTabsVisible(true);
                        break;
                    default:
                        break;
                }
            }
            if (OptionDialogTabs.Count == 0)
            {
                return;
            }

            if (OptionDialogTabs.Exists(optionDialogTabs_0 => optionDialogTabs_0 == CommonEnums.OptionDialogTabs.All))
            {
                tabControl.SelectedIndex = 0;
                return;
            }
            CommonEnums.OptionDialogTabs optionDialogTabs = OptionDialogTabs.First();
            tabControl.SelectedIndex = optionDialogTabs == CommonEnums.OptionDialogTabs.CuttingPathStrategyWithCommonCut ? 8 : (int)optionDialogTabs;
        }

        public void MakeSheetOptionsDisable()
        {
            CmbMateril.IsEnabled = false;
            CmbMaterilType.IsEnabled = false;
            CmbThickness.IsEnabled = false;
        }

        public bool IsJobPreparation { get; set; }
        internal Configuration? PreparedJob { get; private set; }
        internal StockSheetInfo? PreparedStock => (bool_0 || bool_1) ? stockSheetInfo_0 : null;
        internal Func<Task<StockSheetInfo?>>? SelectJobStock { get; set; }
        internal Func<Func<string, bool>, Task>? ImportJobSheet { get; set; }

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

        public void SetSimulationKerfValueInDropDown(Configuration configuration0)
        {
            if (CmbSimulationKurf == null || CmbSimulationKurf.Items == null)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(configuration0);
            if (configuration0.SimulationKerf < 0.0)
            {
                CmbSimulationKurf.SelectedIndex = configuration0.IsLaserMachine ? 3 : 0;
            }
            if (configuration0.SimulationKerfIsReal)
            {
                CmbSimulationKurf.SelectedIndex = 0;
                return;
            }
            foreach (ComboBoxItem item in CmbSimulationKurf.Items.Cast<ComboBoxItem>())
            {
                if (item.Content?.ToString() == configuration0.SimulationKerf.ToString(CultureInfo.CurrentCulture))
                {
                    CmbSimulationKurf.SelectedItem = item;
                    break;
                }
            }
        }

        private void Method3()
        {
            CmbSimulationKurf.Items.Clear();
            ComboBoxItem comboBoxItem = new() { Content = OptionText("Real") };
            _ = CmbSimulationKurf.Items.Add(comboBoxItem);
            CommonEnums.EMeasurementUnit eMeasurementUnit_ = Enum.Parse<CommonEnums.EMeasurementUnit>((CmbMeasurementUnit.SelectedItem ?? throw new UnreachableException("SelectedItem has no value.")).ToString() ?? string.Empty);
            for (int i = 1; i < 6; i++)
            {
                ComboBoxItem comboBoxItem2 = new()
                {
                    Content = ShapeHelper.GetConvertedSimulationKerf(i, eMeasurementUnit_).ToString(CultureInfo.CurrentCulture)
                };
                _ = CmbSimulationKurf.Items.Add(comboBoxItem2);
            }
            comboBoxItem.IsSelected = true;
        }

        private double Method4()
        {
            double result = 0.0;
            if (CmbMaterilType.SelectedItem == null)
            {
                return result;
            }
            char[] array = ((KeyValuePair<int, string>)CmbMaterilType.SelectedItem).Value.ToString().ToCharArray();
            if (array != null && array.Length != 0)
            {
                string text = string.Empty;
                for (int i = 0; i < array.Length && double.TryParse(array[i].ToString(), out _); i++)
                {
                    text += array[i];
                }
                return string.IsNullOrEmpty(text.Trim()) ? result : Convert.ToDouble(text, CultureInfo.CurrentCulture);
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
                configuration.AllowLeadOutsideSheet = ChkAllowLeadInOutPointOutsideCanvas.IsChecked == true;
                configuration.UseLeadSettingsFromDatabase = true;
                configuration.DoNotShowUseManualLeadInLeadOutSettingsWarning = bool_5;
                configuration.UseManualLeadInLeadOutSettings = ChkManualLeadInput.IsChecked == true;
                configuration.LeadInOutThickness = (double?)UdLeadThickness.Value ?? configuration.LeadInOutThickness;
            }
            configuration.SheetLeftMargin = ReadNumber(TxtSheetLeftMargin.Text).Value;
            configuration.SheetTopMargin = ReadNumber(TxtSheetTopMargin.Text).Value;
            configuration.SheetRightMargin = ReadNumber(TxtSheetRightMargin.Text).Value;
            configuration.SheetBottomMargin = ReadNumber(TxtSheetBottomMargin.Text).Value;
            configuration.DistanceBetweenShapes = ReadNumber(TxtDistanceBetweenShapes.Text).Value;
            configuration.SheetWidth = SheetWidth;
            configuration.SheetHeight = SheetHeight;
            bool useManualOffset = ChkUseOffsetFromDatabase.IsChecked == true;
            configuration.CuttingOffset = useManualOffset
                ? (TxtCuttingOffset.Text?.Trim()).ConvertToDoubleSafe()
                : MaterialThickness.GetOffSetValueforSelectedThicknessId(configuration.MaterialThicknessId).ConvertToDouble();
            configuration.UseOffsetFromDatabase = !useManualOffset;
            configuration.GenerateLeadOppositeToCuttingStrategy = ChkGenerateLeadOppositeToCuttingStrategy.IsChecked == true;
            configuration.CuttingStrategy = RbtnOuterStrategy2.IsChecked == true
                ? CommonEnums.CuttingStrategy.Strategy2
                : RbtnOuterStrategy3.IsChecked == true
                    ? CommonEnums.CuttingStrategy.Strategy3
                    : RbtnOuterStrategy4.IsChecked == true ? CommonEnums.CuttingStrategy.Strategy4 : CommonEnums.CuttingStrategy.Strategy1;
            if (RbOuterXPlusYPlus.IsChecked == true)
            {
                configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
                configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
            }
            else if (RbOuterXPlusYMinus.IsChecked == true)
            {
                configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
                configuration.YAxisDirection = CommonEnums.AxisDirection.Negetive;
            }
            else if (RbOuterXMinusYPlus.IsChecked == true)
            {
                configuration.XAxisDirection = CommonEnums.AxisDirection.Negetive;
                configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
            }
            else if (RbOuterXMinusYMinus.IsChecked == true)
            {
                configuration.XAxisDirection = CommonEnums.AxisDirection.Negetive;
                configuration.YAxisDirection = CommonEnums.AxisDirection.Negetive;
            }
            if (RbtnSliceCut.IsChecked == true)
            {
                configuration.CommonCutStrategy = CommonEnums.CommonCutType.SliceCut;
            }
            else if (RbtnPartCut.IsChecked == true)
            {
                configuration.CommonCutStrategy = CommonEnums.CommonCutType.PartByPartCut;
            }
            configuration.InnerCuttingStrategy = RbtnInnerStrategy2.IsChecked == true
                ? CommonEnums.CuttingStrategy.Strategy2
                : RbtnInnerStrategy3.IsChecked == true
                    ? CommonEnums.CuttingStrategy.Strategy3
                    : RbtnInnerStrategy4.IsChecked == true
                    ? CommonEnums.CuttingStrategy.Strategy4
                    : RbtnInnerStrategy5.IsChecked == true ? CommonEnums.CuttingStrategy.Strategy5 : CommonEnums.CuttingStrategy.Strategy1;
            if (RbInnerXPlusYPlus.IsChecked == true)
            {
                configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Positive;
                configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Positive;
            }
            else if (RbInnerXPlusYMinus.IsChecked == true)
            {
                configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Positive;
                configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Negetive;
            }
            else if (RbInnerXMinusYPlus.IsChecked == true)
            {
                configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Negetive;
                configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Positive;
            }
            else if (RbInnerXMinusYMinus.IsChecked == true)
            {
                configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Negetive;
                configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Negetive;
            }
            if (IsJobPreparation)
            {
                if (CmbMachine.SelectedItem is KeyValuePair<int, string> machine)
                {
                    configuration.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(machine.Value);
                }
                if (configuration.SimulationKerfIsReal)
                {
                    configuration.SimulationKerf = configuration.CuttingOffset;
                }
                return;
            }
            configuration.DrawingColor = CpDwColor.Color;
            configuration.BackgroundColor = CpBGColor.Color;
            configuration.SelectedObjectColor = CpSelColor.Color;
            configuration.MarkingColor = CpMarColor.Color;
            configuration.OpenShapeColor = CpOpenShapeColor.Color;
            configuration.ToolPathColor = CpToolPathColor.Color;
            configuration.RemnantColor = CpRemnantColor.Color;
            configuration.InvalidRemnantColor = CpInvalidRemnantColor.Color;
            configuration.SnapPointColor = CpSnapPointColor.Color;
            configuration.AcquiredSnapPointColor = CpAcquiredSnapPointColor.Color;
            configuration.TrackLineColor = CpTrackLineColor.Color;
            configuration.LeadInColor = CpLeadInColor.Color;
            configuration.LeadOutColor = CpLeadOutColor.Color;
            configuration.DimensionColor = CpDimensionColor.Color;
            configuration.GuideLineColor = CpGuideLineColor.Color;
            configuration.PiercingHoleColor = CpPiercingHoleColor.Color;
            configuration.BevelPiercingHoleColor = CpBevelPiercingHoleColor.Color;
            configuration.ZeroPiercingHoleColor = CpZeroPiercingHoleColor.Color;
            configuration.CrossHairLinesColor = CpCrossHairLinesColor.Color;
            configuration.TopBevelColor = CpTopBevelColor.Color;
            configuration.BottomBevelColor = CpBottomBevelColor.Color;
            configuration.CutEdgeColor = CpCutEdgeColor.Color;
            configuration.NotCutEdgeColor = CpNotCutEdgeColor.Color;
            configuration.SnapPointSettings ??= new SnapPointSettings(bool0: true);
            configuration.SnapPointSettings.VertexSnapPointEnable = CbVertexSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.MidPointSnapPointEnable = CbMidSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.IntersectSnapPointEnable = CbIntersectSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.CenterSnapPointEnable = CbCenterSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.QuadrantSnapPointEnable = CbQuadrantSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.DivisionSnapPointEnable = CbDivisionSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.PerpendicularSnapPointEnable = CbPerpendicularSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.TangentSnapPointEnable = CbTangentSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.NearestSnapPointEnable = CbNearestSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.NodeSnapPointEnable = CbNodeSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.TemporaryTrackSnapPointEnable = CbTemporaryTrackSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.ExtensionSnapPointEnable = CbExtensionSnapPoint.IsChecked == true;
            configuration.SnapPointSettings.IsAcquisitionModeAutomatic = RbAutomatic.IsChecked == true;
            configuration.SnapPointSettings.TrackOrthogonallyOnly = RbTrackOrthogonalOnly.IsChecked == true;
            configuration.SnapPointSettings.IncrementAngles = (LbIncrementTrackAngles.Items == null || LbIncrementTrackAngles.Items.Count == 0) ? [] : [.. LbIncrementTrackAngles.Items.Cast<double>()];
            if (TxtPolarDistance != null && !string.IsNullOrEmpty(TxtPolarDistance.Text))
            {
                configuration.SnapPointSettings.PolarDistance = TxtPolarDistance.Text.ConvertToDoubleSafe();
            }
            string previousPdfLogo = configuration.PdfExportSettings?.GetCustomerLogoLocalValue() ?? string.Empty;
            configuration.PdfExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
            configuration.PdfExportSettings.IsFillColorAllowed = ChbIsFillColorAllowed.IsChecked ?? false;
            configuration.PdfExportSettings.IsDrawToolPathAllowed = ChbIsDrawToolPathAllowed.IsChecked ?? false;
            configuration.PdfExportSettings.IsAddNumbersAllowed = ChbIsAddNumbersAllowed.IsChecked ?? false;
            configuration.PdfExportSettings.ShowCuttingCost = ChbShowCost.IsChecked ?? false;
            configuration.PdfExportSettings.ShowTotalCutList = ChbTotalCutList.IsChecked ?? false;
            configuration.PdfExportSettings.ShowExtraCutting = ChbShowExtraCutting.IsChecked ?? false;
            configuration.PdfExportSettings.ShowOnlyLeadGeneratedParts = ChbShowOnlyLeadGeneratedObjects.IsChecked ?? false;
            configuration.PdfExportSettings.SavePdfSeparately = ChbSavePdfSeparately.IsChecked ?? false;
            configuration.PdfExportSettings.ShowPartBarcodeCode = ChbShowPartBarcode.IsChecked ?? false;
            configuration.PdfExportSettings.ShowPartCuttingTime = ChbPartCuttingTime.IsChecked ?? false;
            configuration.PdfExportSettings.ShowLeadInOutCuttingTime = ChbLeadInOutTime.IsChecked ?? false;
            configuration.PdfExportSettings.ShowRapidTraverseTime = ChbRapidTraverseTime.IsChecked ?? false;
            configuration.PdfExportSettings.NumbersFillColor = CpPdfNumberColor.Color;
            configuration.PdfExportSettings.CustomerName = TxtCustomerName.Text ?? string.Empty;
            configuration.PdfExportSettings.CustomerLogo = SaveSelectedPdfLogo(previousPdfLogo);
            configuration.PdfExportSettings.ShowTotalJobList = ChbPdfShowTotalJobList.IsChecked ?? false;
            configuration.PdfExportSettings.IsAddNumberCounterForFileName = ChkAddNumberCounterForFileName.IsChecked ?? true;
            configuration.PdfExportSettings.IsExcludeFirstFileFromCounting = ChkExcludeFirstfileFromCounting.IsChecked ?? false;
            configuration.PdfExportSettings.FileCounterV7 = string.IsNullOrEmpty((TxtFileCounter.Text ?? throw new UnreachableException("Text has no value.")).Trim()) ? 1 : (Convert.ToInt32(TxtFileCounter.Text.Trim(), CultureInfo.CurrentCulture).Equals(0) ? 1 : Convert.ToInt32(TxtFileCounter.Text.Trim(), CultureInfo.CurrentCulture));
            configuration.PdfExportSettings.SymbolBetweenFileNameAndNumber = TxtSymbolBetweenFileNameAndNumber.Text?.Trim() ?? string.Empty;
            configuration.ExcelExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
            configuration.ExcelExportSettings.IsFillColorAllowed = ChbExIsFillColorAllowed.IsChecked ?? false;
            configuration.ExcelExportSettings.IsDrawToolPathAllowed = ChbExIsDrawToolPathAllowed.IsChecked ?? false;
            configuration.ExcelExportSettings.IsAddNumbersAllowed = ChbExIsAddNumbersAllowed.IsChecked ?? false;
            configuration.ExcelExportSettings.ShowCuttingCost = ChbExShowCost.IsChecked ?? false;
            configuration.ExcelExportSettings.ShowTotalCutList = ChbExTotalCutList.IsChecked ?? false;
            configuration.ExcelExportSettings.ShowExtraCutting = ChbExShowExtraCutting.IsChecked ?? false;
            configuration.ExcelExportSettings.ShowOnlyLeadGeneratedParts = ChbExShowOnlyLeadGeneratedObjects.IsChecked ?? false;
            configuration.ExcelExportSettings.ShowPartBarcodeCode = ChbExShowPartBarcode.IsChecked ?? false;
            configuration.ExcelExportSettings.ShowPartCuttingTime = ChbExPartCuttingTime.IsChecked ?? false;
            configuration.ExcelExportSettings.ShowLeadInOutCuttingTime = ChbExLeadInOutTime.IsChecked ?? false;
            configuration.ExcelExportSettings.ShowRapidTraverseTime = ChbExRapidTraverseTime.IsChecked ?? false;
            configuration.ExcelExportSettings.NumbersFillColor = CpExcelNumberColor.Color;
            configuration.ExcelExportSettings.ShowTotalJobList = ChbExShowTotalJobList.IsChecked ?? false;
            configuration.ExcelExportSettings.SavePdfSeparately = ChbSaveExcelSeparately.IsChecked ?? false;
            configuration.IsRulerVisible = ChkShowRuler.IsChecked ?? false;
            configuration.IsCrossHairLinesVisible = ChkShowCrossHairLines.IsChecked ?? false;
            configuration.IsReverseZoom = ChkReverseZoom.IsChecked ?? false;
            configuration.RotationAngle = double.Parse(TxtRotationAngle.Text ?? string.Empty, CultureInfo.CurrentCulture);
            configuration.ExportDirectoryPath = ApplicationPaths.EnsureUserDirectory(TxtExportDirectoryPath.Text);
            configuration.SheetStockHoldingDirectoryPath = ApplicationPaths.EnsureUserDirectory((TxtNestFileLocation.Text ?? throw new UnreachableException("Text has no value.")).Trim());
            configuration.EssiDistanceTolerance = double.Parse(TxtEssiDistanceTolerance.Text ?? string.Empty, CultureInfo.CurrentCulture);
            configuration.PointRadius = double.Parse(TxtPointRadius.Text ?? string.Empty, CultureInfo.CurrentCulture);
            configuration.ZoomFactor = int.Parse(TxtZoomFactor.Text ?? string.Empty, CultureInfo.CurrentCulture);
            if (CmbRulerStyle.SelectedIndex == 0)
            {
                configuration.RulerStyle = CommonEnums.RulerStyle.Thin;
            }
            else if (CmbRulerStyle.SelectedIndex == 1)
            {
                configuration.RulerStyle = CommonEnums.RulerStyle.Thick;
            }
            configuration.BevelSetting.WorkDistance = Convert.ToDouble((TxtWorkDistance.Text ?? throw new UnreachableException("Text has no value.")).Trim(), CultureInfo.CurrentCulture);
            configuration.BevelSetting.CuttingAmperage = Method4();
            configuration.BevelSetting.HeightControl = ChkHeightControl.IsChecked == true;
            configuration.ShowBevelTopObjects = ChkShowTopBevelObjects.IsChecked ?? false;
            configuration.ShowBevelSideObjects = ChkShowSideBevelObjects.IsChecked ?? false;
            configuration.ShowBevelBottomObjects = ChkShowBottomBevelObjects.IsChecked ?? false;
            configuration.IsFillPartsWithColor = ChkIsFillPartsDisplay.IsChecked ?? false;
            configuration.IsNewTorch = ChkNewTorchType.IsChecked == true;
            configuration.EssiCodeXYTolerance = (TxtEssiTolerance.Text ?? throw new UnreachableException("Text has no value.")).Trim().ConvertToDoubleSafe().RoundToSmallPrecision();
            CommonEnums.ELanguare eLanguare = Enum.Parse<CommonEnums.ELanguare>((CmbLanguage.SelectedValue ?? throw new UnreachableException("SelectedValue has no value.")).ToString() ?? string.Empty);
            if (eLanguare != configuration.CurrentLanguage)
            {
                configuration.CurrentLanguage = eLanguare;
            }
            CurrentLanguage = CmbLanguage.SelectedValue.ToString();
            if (!configuration.DoNotUseMicroJointThicknessFromDatabase)
            {
                float microJointThicknessValueByThicknessIdAndTypeId = MaterialThickness.GetMicroJointThicknessValueByThicknessIdAndTypeId(configuration.MaterialTypeId, configuration.MaterialThicknessId);
                configuration.MicroJointLength = microJointThicknessValueByThicknessIdAndTypeId;
            }
            Method39();
            if (CmbMachine.SelectedItem != null)
            {
                KeyValuePair<int, string> keyValuePair = (KeyValuePair<int, string>)CmbMachine.SelectedItem;
                if (!string.IsNullOrEmpty(keyValuePair.Value))
                {
                    configuration.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(keyValuePair.Value.ToString());
                }
            }
            double cuttingOffset = configuration.CuttingOffset;
            object? content = (CmbSimulationKurf.SelectedItem as ComboBoxItem)?.Content;
            bool flag = double.TryParse(content?.ToString(), CultureInfo.CurrentCulture, out double result);
            configuration.SimulationKerf = flag ? result : cuttingOffset;
            configuration.SimulationKerfIsReal = !flag;
            configuration.ConvertToArcsTolerance = TxtConvertToArcsTolerance.Text.ConvertToDoubleSafe();
            configuration.ToleranceValue = TxtDetectErrorTolerance.Text.ConvertToDoubleSafe();
            configuration.ReduceNodesTolerance = TxtReduceNodesTolerance.Text.ConvertToDoubleSafe();
            double num = (TxtCAxis.Text ?? throw new UnreachableException("Text has no value.")).Trim().ConvertToDoubleSafe();
            configuration.PipeCAxis = (num is < -90.0 or > 450.0) ? (num % 360.0) : num;
            if (configuration.PipeCAxis < -90.0)
            {
                configuration.PipeCAxis = -90.0;
            }
            configuration.PipeMinDAxis = (TxtDAxisMinvalue.Text ?? throw new UnreachableException("Text has no value.")).Trim().ConvertToDoubleSafe();
            configuration.PipeMaxDAxis = (TxtDAxisMaxvalue.Text ?? throw new UnreachableException("Text has no value.")).Trim().ConvertToDoubleSafe();
            configuration.PipeSegmentLength = (TxtSegmentLength.Text ?? throw new UnreachableException("Text has no value.")).Trim().ConvertToDoubleSafe();
            configuration.PipeZeroLeadInOut = ChkZeroLeadInOut.IsChecked ?? true;
            double num2 = (TxtDAIBValue.Text ?? throw new UnreachableException("Text has no value.")).Trim().ConvertToDoubleSafe();
            configuration.DAngleIncreaseByValue = (num2 <= 0.0) ? configuration.DAngleIncreaseByValue : num2;
            configuration.MergeLinesHavingSameDAngle = ChkMergeLinesHavingSameDangle.IsChecked ?? false;
            CommonEnums.EMeasurementUnit eMeasurementUnit = Enum.Parse<CommonEnums.EMeasurementUnit>((CmbMeasurementUnit.SelectedItem ?? throw new UnreachableException("SelectedItem has no value.")).ToString() ?? string.Empty);
            if (eMeasurementUnit != configuration.MeasurementUnit)
            {
                configuration.SetDraftMeasurementUnit(eMeasurementUnit);
                configuration.SimulationKerf = flag ? result : configuration.CuttingOffset;
            }
            LeadSettings.Save(configuration.UseManualLeadInLeadOutSettings);
            IsShowBevelTopChanged = bool_2 != configuration.ShowBevelTopObjects;
            IsShowBevelSideChanged = bool_3 != configuration.ShowBevelSideObjects;
            IsShowBevelBottomChanged = bool_4 != configuration.ShowBevelBottomObjects;
        }

        private void Method6()
        {
            Configuration configuration_0 = Configuration.Clone();
            bool flag = false;
            TxtSheetLeftMargin.Text = configuration_0.SheetLeftMargin.ToString(CultureInfo.CurrentCulture);
            TxtSheetTopMargin.Text = configuration_0.SheetTopMargin.ToString(CultureInfo.CurrentCulture);
            TxtSheetRightMargin.Text = configuration_0.SheetRightMargin.ToString(CultureInfo.CurrentCulture);
            TxtSheetBottomMargin.Text = configuration_0.SheetBottomMargin.ToString(CultureInfo.CurrentCulture);
            TxtDistanceBetweenShapes.Text = configuration_0.DistanceBetweenShapes.ToString(CultureInfo.CurrentCulture);
            CmbMachine.SelectedValue = configuration_0.MachineId;
            CmbMateril.SelectedValue = configuration_0.MaterialId;
            CmbMaterilType.SelectedValue = configuration_0.MaterialTypeId;
            if (CmbThickness.Items.OfType<KeyValuePair<int, double>>().Any(keyValuePair_0 => keyValuePair_0.Key == configuration_0.MaterialThicknessId))
            {
                CmbThickness.SelectedValue = configuration_0.MaterialThicknessId;
            }
            if (CmbMachine != null && (CmbMachine.SelectedValue == null || CmbMachine.SelectedIndex < 0) && CmbMachine.Items != null && CmbMachine.Items.Count > 0)
            {
                CmbMachine.SelectedIndex = 0;
            }
            LeadSettings.Load(configuration_0.DefaultLeadSettings, configuration_0.AlternativeLeadSettings, configuration_0.MaterialThicknessId);
            ChkAllowLeadInOutPointOutsideCanvas.IsChecked = configuration_0.AllowLeadOutsideSheet;
            if (!configuration_0.UseLeadSettingsFromDatabase)
            {
                configuration_0.UseLeadSettingsFromDatabase = true;
            }
            ChkUseLeadSettingsFromDB.IsChecked = configuration_0.UseLeadSettingsFromDatabase;
            UdLeadThickness.Value = (decimal)configuration_0.LeadInOutThickness;
            TxtCuttingOffset.Text = Convert.ToString(configuration_0.CuttingOffset, CultureInfo.CurrentCulture);
            TxtCuttingOffset.IsEnabled = !configuration_0.UseOffsetFromDatabase;
            TxtDAIBValue.Text = configuration_0.DAngleIncreaseByValue.ToString(CultureInfo.CurrentCulture);
            ChkMergeLinesHavingSameDangle.IsChecked = configuration_0.MergeLinesHavingSameDAngle;
            bool_5 = configuration_0.DoNotShowUseManualLeadInLeadOutSettingsWarning;
            ChkUseOffsetFromDatabase.IsChecked = !configuration_0.UseOffsetFromDatabase;
            ChkManualLeadInput.IsChecked = configuration_0.UseManualLeadInLeadOutSettings;
            if (ChkManualLeadInput.IsChecked != true)
            {
                Method38(false);
            }
            SheetWidth = configuration_0.SheetWidth.RoundToThreePrecision();
            SheetHeight = configuration_0.SheetHeight.RoundToThreePrecision();
            ChkGenerateLeadOppositeToCuttingStrategy.IsChecked = configuration_0.GenerateLeadOppositeToCuttingStrategy;
            switch (configuration_0.CuttingStrategy)
            {
                case CommonEnums.CuttingStrategy.Strategy1:
                    RbtnOuterStrategy1.IsChecked = true;
                    break;
                case CommonEnums.CuttingStrategy.Strategy2:
                    RbtnOuterStrategy2.IsChecked = true;
                    break;
                case CommonEnums.CuttingStrategy.Strategy3:
                    RbtnOuterStrategy3.IsChecked = true;
                    break;
                case CommonEnums.CuttingStrategy.Strategy4:
                    RbtnOuterStrategy4.IsChecked = true;
                    break;
                case CommonEnums.CuttingStrategy.Strategy5:
                default:
                    break;
            }
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                RbOuterXPlusYPlus.IsChecked = true;
            }
            else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Negetive)
            {
                RbOuterXPlusYMinus.IsChecked = true;
            }
            else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                RbOuterXMinusYPlus.IsChecked = true;
            }
            else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Negetive)
            {
                RbOuterXMinusYMinus.IsChecked = true;
            }
            if (configuration_0.CommonCutStrategy == CommonEnums.CommonCutType.SliceCut)
            {
                RbtnSliceCut.IsChecked = true;
            }
            else
            {
                RbtnPartCut.IsChecked = true;
            }
            switch (configuration_0.InnerCuttingStrategy)
            {
                case CommonEnums.CuttingStrategy.Strategy1:
                    RbtnInnerStrategy1.IsChecked = true;
                    break;
                case CommonEnums.CuttingStrategy.Strategy2:
                    RbtnInnerStrategy2.IsChecked = true;
                    break;
                case CommonEnums.CuttingStrategy.Strategy3:
                    RbtnInnerStrategy3.IsChecked = true;
                    break;
                case CommonEnums.CuttingStrategy.Strategy4:
                    RbtnInnerStrategy4.IsChecked = true;
                    break;
                case CommonEnums.CuttingStrategy.Strategy5:
                    RbtnInnerStrategy5.IsChecked = true;
                    break;
                default:
                    break;
            }
            if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                RbInnerXPlusYPlus.IsChecked = true;
            }
            else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Negetive)
            {
                RbInnerXPlusYMinus.IsChecked = true;
            }
            else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                RbInnerXMinusYPlus.IsChecked = true;
            }
            else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Negetive)
            {
                RbInnerXMinusYMinus.IsChecked = true;
            }
            CpDwColor.Color = configuration_0.DrawingColor;
            CpBGColor.Color = configuration_0.BackgroundColor;
            CpSelColor.Color = configuration_0.SelectedObjectColor;
            CpMarColor.Color = configuration_0.MarkingColor;
            CpOpenShapeColor.Color = configuration_0.OpenShapeColor;
            CpToolPathColor.Color = configuration_0.ToolPathColor;
            CpRemnantColor.Color = configuration_0.RemnantColor;
            CpInvalidRemnantColor.Color = configuration_0.InvalidRemnantColor;
            CpSnapPointColor.Color = configuration_0.SnapPointColor;
            CpTrackLineColor.Color = configuration_0.TrackLineColor;
            CpAcquiredSnapPointColor.Color = configuration_0.AcquiredSnapPointColor;
            CpLeadInColor.Color = configuration_0.LeadInColor;
            CpLeadOutColor.Color = configuration_0.LeadOutColor;
            CpDimensionColor.Color = configuration_0.DimensionColor;
            CpGuideLineColor.Color = configuration_0.GuideLineColor;
            CpPiercingHoleColor.Color = configuration_0.PiercingHoleColor;
            CpBevelPiercingHoleColor.Color = configuration_0.BevelPiercingHoleColor;
            CpZeroPiercingHoleColor.Color = configuration_0.ZeroPiercingHoleColor;
            CpCrossHairLinesColor.Color = configuration_0.CrossHairLinesColor;
            CpTopBevelColor.Color = configuration_0.TopBevelColor;
            CpBottomBevelColor.Color = configuration_0.BottomBevelColor;
            CpCutEdgeColor.Color = configuration_0.CutEdgeColor;
            CpNotCutEdgeColor.Color = configuration_0.NotCutEdgeColor;
            ChbIsFillColorAllowed.IsChecked = configuration_0.PdfExportSettings.IsFillColorAllowed;
            ChbIsDrawToolPathAllowed.IsChecked = configuration_0.PdfExportSettings.IsDrawToolPathAllowed;
            ChbIsAddNumbersAllowed.IsChecked = configuration_0.PdfExportSettings.IsAddNumbersAllowed;
            ChbShowCost.IsChecked = configuration_0.PdfExportSettings.ShowCuttingCost;
            ChbTotalCutList.IsChecked = configuration_0.PdfExportSettings.ShowTotalCutList;
            ChbShowExtraCutting.IsChecked = configuration_0.PdfExportSettings.ShowExtraCutting;
            ChbShowOnlyLeadGeneratedObjects.IsChecked = configuration_0.PdfExportSettings.ShowOnlyLeadGeneratedParts;
            ChbSavePdfSeparately.IsChecked = configuration_0.PdfExportSettings.SavePdfSeparately;
            ChbShowPartBarcode.IsChecked = configuration_0.PdfExportSettings.ShowPartBarcodeCode;
            ChbPartCuttingTime.IsChecked = configuration_0.PdfExportSettings.ShowPartCuttingTime;
            ChbLeadInOutTime.IsChecked = configuration_0.PdfExportSettings.ShowLeadInOutCuttingTime;
            ChbRapidTraverseTime.IsChecked = configuration_0.PdfExportSettings.ShowRapidTraverseTime;
            CpPdfNumberColor.Color = configuration_0.PdfExportSettings.NumbersFillColor;
            TxtCustomerName.Text = configuration_0.PdfExportSettings.CustomerName;
            pendingPdfLogo = null;
            ShowPdfLogoPreview(configuration_0.PdfExportSettings);
            ChbPdfShowTotalJobList.IsChecked = configuration_0.PdfExportSettings.ShowTotalJobList;
            ChkAddNumberCounterForFileName.IsChecked = configuration_0.PdfExportSettings.IsAddNumberCounterForFileName;
            ChkExcludeFirstfileFromCounting.IsChecked = configuration_0.PdfExportSettings.IsExcludeFirstFileFromCounting;
            TxtSymbolBetweenFileNameAndNumber.Text = configuration_0.PdfExportSettings.SymbolBetweenFileNameAndNumber;
            TxtFileCounter.Text = configuration_0.PdfExportSettings.FileCounterV7.ToString(CultureInfo.CurrentCulture);
            ChbExIsFillColorAllowed.IsChecked = configuration_0.ExcelExportSettings.IsFillColorAllowed;
            ChbExIsDrawToolPathAllowed.IsChecked = configuration_0.ExcelExportSettings.IsDrawToolPathAllowed;
            ChbExIsAddNumbersAllowed.IsChecked = configuration_0.ExcelExportSettings.IsAddNumbersAllowed;
            ChbExShowCost.IsChecked = configuration_0.ExcelExportSettings.ShowCuttingCost;
            ChbExTotalCutList.IsChecked = configuration_0.ExcelExportSettings.ShowTotalCutList;
            ChbExShowExtraCutting.IsChecked = configuration_0.ExcelExportSettings.ShowExtraCutting;
            ChbExShowOnlyLeadGeneratedObjects.IsChecked = configuration_0.ExcelExportSettings.ShowOnlyLeadGeneratedParts;
            ChbExShowPartBarcode.IsChecked = configuration_0.ExcelExportSettings.ShowPartBarcodeCode;
            ChbExPartCuttingTime.IsChecked = configuration_0.ExcelExportSettings.ShowPartCuttingTime;
            ChbExLeadInOutTime.IsChecked = configuration_0.ExcelExportSettings.ShowLeadInOutCuttingTime;
            ChbExRapidTraverseTime.IsChecked = configuration_0.ExcelExportSettings.ShowRapidTraverseTime;
            CpExcelNumberColor.Color = configuration_0.ExcelExportSettings.NumbersFillColor;
            ChbExShowTotalJobList.IsChecked = configuration_0.ExcelExportSettings.ShowTotalJobList;
            ChbSaveExcelSeparately.IsChecked = configuration_0.ExcelExportSettings.SavePdfSeparately;
            ChkIsFillPartsDisplay.IsChecked = configuration_0.IsFillPartsWithColor;
            ChkShowRuler.IsChecked = configuration_0.IsRulerVisible;
            ChkShowCrossHairLines.IsChecked = configuration_0.IsCrossHairLinesVisible;
            ChkReverseZoom.IsChecked = configuration_0.IsReverseZoom;
            switch (configuration_0.RulerStyle)
            {
                case CommonEnums.RulerStyle.Thin:
                    CmbRulerStyle.SelectedIndex = 0;
                    break;
                case CommonEnums.RulerStyle.Thick:
                    CmbRulerStyle.SelectedIndex = 1;
                    break;
                default:
                    break;
            }
            TxtRotationAngle.Text = configuration_0.RotationAngle.ToString(CultureInfo.CurrentCulture);
            TxtExportDirectoryPath.Text = configuration_0.ExportDirectoryPath;
            TxtNestFileLocation.Text = configuration_0.SheetStockHoldingDirectoryPath;
            TxtEssiDistanceTolerance.Text = configuration_0.EssiDistanceTolerance.ToString(CultureInfo.CurrentCulture);
            TxtPointRadius.Text = configuration_0.PointRadius.ToString(CultureInfo.CurrentCulture);
            TxtZoomFactor.Text = configuration_0.ZoomFactor.ToString(CultureInfo.CurrentCulture);
            CmbMeasurementUnit.SelectedIndex = configuration_0.MeasurementUnit.ConvertToInt16Safe();
            CurrentLanguage = configuration_0.CurrentLanguage.ToString();
            CmbLanguage.SelectedValue = CurrentLanguage;
            if (configuration_0.SnapPointSettings != null)
            {
                CbVertexSnapPoint.IsChecked = configuration_0.SnapPointSettings.VertexSnapPointEnable;
                CbMidSnapPoint.IsChecked = configuration_0.SnapPointSettings.MidPointSnapPointEnable;
                CbIntersectSnapPoint.IsChecked = configuration_0.SnapPointSettings.IntersectSnapPointEnable;
                CbCenterSnapPoint.IsChecked = configuration_0.SnapPointSettings.CenterSnapPointEnable;
                CbQuadrantSnapPoint.IsChecked = configuration_0.SnapPointSettings.QuadrantSnapPointEnable;
                CbDivisionSnapPoint.IsChecked = configuration_0.SnapPointSettings.DivisionSnapPointEnable;
                CbPerpendicularSnapPoint.IsChecked = configuration_0.SnapPointSettings.PerpendicularSnapPointEnable;
                CbTangentSnapPoint.IsChecked = configuration_0.SnapPointSettings.TangentSnapPointEnable;
                CbNearestSnapPoint.IsChecked = configuration_0.SnapPointSettings.NearestSnapPointEnable;
                CbNodeSnapPoint.IsChecked = configuration_0.SnapPointSettings.NodeSnapPointEnable;
                CbTemporaryTrackSnapPoint.IsChecked = configuration_0.SnapPointSettings.TemporaryTrackSnapPointEnable;
                CbExtensionSnapPoint.IsChecked = configuration_0.SnapPointSettings.ExtensionSnapPointEnable;
                if (configuration_0.SnapPointSettings.IsAcquisitionModeAutomatic)
                {
                    RbAutomatic.IsChecked = true;
                }
                else
                {
                    RbShiftToAcquire.IsChecked = true;
                }
                if (configuration_0.SnapPointSettings.TrackOrthogonallyOnly)
                {
                    RbTrackOrthogonalOnly.IsChecked = true;
                }
                else
                {
                    RbTrackAllPolarAngles.IsChecked = true;
                }
                List<double> incrementAngles = configuration_0.SnapPointSettings.IncrementAngles;
                if (incrementAngles != null && incrementAngles.Count > 0)
                {
                    incrementAngles.Distinct().ToList().ForEach(double_4 =>
                    {
                        _ = LbIncrementTrackAngles.Items.Add(double_4);
                    });
                }
                TxtPolarDistance.Text = configuration_0.SnapPointSettings.PolarDistance.RoundToSmallPrecision().ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                Method36(bool_16: true);
                configuration_0.SnapPointSettings = new SnapPointSettings(bool0: true)
                {
                    VertexSnapPointEnable = CbVertexSnapPoint.IsChecked == true,
                    MidPointSnapPointEnable = CbMidSnapPoint.IsChecked == true,
                    IntersectSnapPointEnable = CbIntersectSnapPoint.IsChecked == true,
                    CenterSnapPointEnable = CbCenterSnapPoint.IsChecked == true,
                    QuadrantSnapPointEnable = CbQuadrantSnapPoint.IsChecked == true,
                    DivisionSnapPointEnable = CbDivisionSnapPoint.IsChecked == true,
                    PerpendicularSnapPointEnable = CbPerpendicularSnapPoint.IsChecked == true,
                    TangentSnapPointEnable = CbTangentSnapPoint.IsChecked == true,
                    NearestSnapPointEnable = CbNearestSnapPoint.IsChecked == true,
                    NodeSnapPointEnable = CbNodeSnapPoint.IsChecked == true,
                    TemporaryTrackSnapPointEnable = CbTemporaryTrackSnapPoint.IsChecked == true,
                    ExtensionSnapPointEnable = CbExtensionSnapPoint.IsChecked == true,
                    IsAcquisitionModeAutomatic = RbAutomatic.IsChecked == true,
                    TrackOrthogonallyOnly = RbTrackOrthogonalOnly.IsChecked == true
                };
                List<double> incrementAngles2 = configuration_0.SnapPointSettings.IncrementAngles;
                if (incrementAngles2 != null && incrementAngles2.Count > 0)
                {
                    incrementAngles2.Distinct().ToList().ForEach(double_4 =>
                    {
                        _ = LbIncrementTrackAngles.Items.Add(double_4);
                    });
                }
                TxtPolarDistance.Text = configuration_0.SnapPointSettings.PolarDistance.RoundToSmallPrecision().ToString(CultureInfo.InvariantCulture);
            }
            bool_2 = configuration_0.ShowBevelTopObjects;
            bool_3 = configuration_0.ShowBevelSideObjects;
            bool_4 = configuration_0.ShowBevelBottomObjects;
            TxtWorkDistance.Text = configuration_0.BevelSetting.WorkDistance.ToString(CultureInfo.CurrentCulture);
            ChkHeightControl.IsChecked = configuration_0.BevelSetting.HeightControl;
            ChkShowTopBevelObjects.IsChecked = configuration_0.ShowBevelTopObjects;
            ChkShowSideBevelObjects.IsChecked = configuration_0.ShowBevelSideObjects;
            ChkShowBottomBevelObjects.IsChecked = configuration_0.ShowBevelBottomObjects;
            ChkFillPartsWithColor.IsChecked = configuration_0.IsFillPartsWithColor;
            if (configuration_0.IsNewTorch)
            {
                ChkNewTorchType.IsChecked = true;
                ChkOldTorchType.IsChecked = false;
            }
            else
            {
                ChkOldTorchType.IsChecked = true;
                ChkNewTorchType.IsChecked = false;
            }
            SetSimulationKerfValueInDropDown(configuration_0);
            TxtEssiTolerance.Text = configuration_0.EssiCodeXYTolerance.RoundToSmallPrecision().ToString(CultureInfo.CurrentCulture);
            TxtCAxis.Text = configuration_0.PipeCAxis.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture);
            TxtDAxisMinvalue.Text = configuration_0.PipeMinDAxis.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture);
            TxtDAxisMaxvalue.Text = configuration_0.PipeMaxDAxis.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture);
            TxtSegmentLength.Text = configuration_0.PipeSegmentLength.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture);
            ChkZeroLeadInOut.IsChecked = configuration_0.PipeZeroLeadInOut;
            if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
            {
                GrdPipeFields.IsVisible = true;
                ChkZeroLeadInOut.IsVisible = true;
                Method37(!(ChkZeroLeadInOut.IsChecked ?? true));
            }
            TxtConvertToArcsTolerance.Text = configuration_0.ConvertToArcsTolerance.ToString(CultureInfo.CurrentCulture);
            TxtDetectErrorTolerance.Text = configuration_0.ToleranceValue.ToString(CultureInfo.CurrentCulture);
            TxtReduceNodesTolerance.Text = configuration_0.ReduceNodesTolerance.ToString(CultureInfo.CurrentCulture);
            if (flag)
            {
                Configuration.Save(configuration_0);
            }
        }

        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task<MessageBoxResult>>? PresentOptionMessage { get; set; }
        internal Func<Task<bool>>? ConfirmLeadSpacing { get; set; }
        private bool applying;

        private Task<bool> ValidateLeadSpacing()
        {
            if (!tabLeadInLeadOut.IsVisible || ChkManualLeadInput.IsChecked != true
                || (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam && !ChkManualLeadInput.IsEnabled))
            {
                return Task.FromResult(true);
            }

            double spacing = (TxtDistanceBetweenShapes.Text?.Trim()).ConvertToDoubleSafe();
            if (!LeadSettings.CheckLeadInLeadOutLength(spacing)
                && (TxtSheetLeftMargin.Text?.Trim()).ConvertToDoubleSafe() <= spacing
                && (TxtSheetRightMargin.Text?.Trim()).ConvertToDoubleSafe() <= spacing
                && (TxtSheetTopMargin.Text?.Trim()).ConvertToDoubleSafe() <= spacing
                && (TxtSheetBottomMargin.Text?.Trim()).ConvertToDoubleSafe() <= spacing)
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

        private Task<MessageBoxResult> ShowOptionMessage(string message, string title, MessageBoxIcon icon)
        {
            return PresentOptionMessage?.Invoke(message, title, MessageBoxButtons.Ok, icon) ??
                Task.FromResult(Common.ShowMessage(message, title, MessageBoxButtons.Ok, icon));
        }

        private void OnSettingsTabChanged(object sender, SheetSelectionChangedEventArgs e)
        {
            if (autosaveWorkspace || e.Source != tabControl)
            {
                return;
            }
            Method2();
        }

        private async void OnNextClicked(object sender, RoutedEventArgs e)
        {
            await NavigateOptions(forward: true).ConfigureAwait(true);
        }

        private async void OnBackClicked(object sender, RoutedEventArgs e)
        {
            await NavigateOptions(forward: false).ConfigureAwait(true);
        }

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
                if (selected >= 0 && ((tabControl.Items[selected] == tabSheetSize && !await ValidateJobSheet().ConfigureAwait(true))
                    || (tabControl.Items[selected] == tabSheetMargins && !ValidateSheetMargins())))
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

            foreach ((SheetComboBox picker, string key) in new[] { (CmbMachine, "Machine"), (CmbMateril, "Material"),
                (CmbMaterilType, "MaterialType"), (CmbThickness, "Thickness") })
            {
                if (picker.SelectedIndex >= 0)
                {
                    continue;
                }

                tabSheetSize.IsSelected = true;
                _ = await ShowOptionMessage($"{OptionText(key)} {OptionText("Required")}", CommonFunction.GetUIMessage("Warning"), MessageBoxIcon.Error).ConfigureAwait(true);
                _ = picker.Focus();
                return false;
            }
            foreach (SheetTextBox field in new[] { TxtSheetWidth, TxtSheetHeight })
            {
                if (ReadSheetDimension(field).Valid)
                {
                    continue;
                }

                tabSheetSize.IsSelected = true;
                _ = await ShowOptionMessage(CommonFunction.GetUIMessage("INVALID_PROPERTY_VALUE_MESSAGE"), CommonFunction.GetUIMessage("Warning"), MessageBoxIcon.Warning).ConfigureAwait(true);
                DialogHelper.ReportInvalidNumber(field);
                return false;
            }
            return true;
        }

        private bool ValidateSheetMargins()
        {
            foreach (SheetTextBox field in new[] { TxtSheetTopMargin, TxtSheetBottomMargin, TxtSheetLeftMargin, TxtSheetRightMargin, TxtDistanceBetweenShapes })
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

        public async void OnApplyClicked(object sender, RoutedEventArgs e)
        {
            if (applying)
            {
                return;
            }

            applying = true;
            try
            {
                if (!await ValidateJobSheet().ConfigureAwait(true))
                {
                    return;
                }

                if (!await ValidateLeadSpacing().ConfigureAwait(true))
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

        private void OnCancelClicked(object sender, RoutedEventArgs e)
        {
            CloseWindowHandler?.Invoke();
        }

        public void RevertLanguageSelection()
        {
            if (CurrentLanguage != (CmbLanguage.SelectedValue as string))
            {
                CmbLanguage.SelectedValue = CurrentLanguage;
            }
        }

        private async void OnBrowseExportDirectoryClicked(object? sender, RoutedEventArgs e)
        {
            await BrowseSettingsDirectoryAsync(TxtExportDirectoryPath, "ExportDirectory", saveExportDirectory).ConfigureAwait(true);
        }

        private async void OnBrowseNestDirectoryClicked(object? sender, RoutedEventArgs e)
        {
            await BrowseSettingsDirectoryAsync(TxtNestFileLocation, "NestFileLocation", saveNestDirectory).ConfigureAwait(true);
        }

        private async Task BrowseSettingsDirectoryAsync(SheetTextBox field, string titleKey, Action? save)
        {
            string title = OptionText(titleKey);
            string? path;
            if (TopLevel.GetTopLevel(this) is Window owner)
            {
                path = await DialogHelper.SelectDirectoryAsync(owner, title, field.Text).ConfigureAwait(true);
            }
            else
            {
                IStorageProvider? storage = TopLevel.GetTopLevel(this)?.StorageProvider;
                if (storage?.CanPickFolder != true)
                {
                    return;
                }

                IReadOnlyList<IStorageFolder> folders = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = title }).ConfigureAwait(true);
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

        private void OnMachineSelectionChanged(object? sender, SheetSelectionChangedEventArgs e)
        {
            if (CurrentMachineId >= 0)
            {
                CmbMateril.ItemsSource = MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(CurrentMachineId);
            }
            CmbMateril.SelectedIndex = 0;
        }

        private void OnMaterialSelectionChanged(object? sender, SheetSelectionChangedEventArgs e)
        {
            if (CurrentMaterialId >= 0)
            {
                CmbMaterilType.ItemsSource = MaterialTypeDataProvider.Instance.GetMaterialTypeNames(CurrentMaterialId);
            }
            CmbMaterilType.SelectedIndex = 0;
        }

        private void OnMaterialTypeSelectionChanged(object? sender, SheetSelectionChangedEventArgs e)
        {
            if (CurrentMaterialId >= 0 && CurrentMaterialTypeId >= 0)
            {
                CmbThickness.ItemsSource = MaterialThicknessDataProvider.Instance.GetMaterialThicknessValues(CurrentMaterialId, CurrentMaterialTypeId);
            }
            if (!bool_0)
            {
                CmbThickness.SelectedIndex = 0;
            }
            if (bool_0 && CmbMaterilType.SelectedValue != null)
            {
                Method24();
                CmbThickness.SelectedValue = (stockSheetInfo_0 ?? throw new UnreachableException("stockSheetInfo_0 has no value.")).MaterialThicknessId;
                OnThicknessSelectionChanged(CmbThickness, e);
                if (CmbThickness.SelectedValue == null)
                {
                    CmbThickness.SelectedIndex = 0;
                }
            }
        }

        private void OnThicknessSelectionChanged(object? sender, SheetSelectionChangedEventArgs e)
        {
            if (CmbThickness.SelectedValue != null)
            {
                if (ChkUseOffsetFromDatabase.IsChecked == true)
                {
                    TxtCuttingOffset.IsEnabled = true;
                }
                else
                {
                    TxtCuttingOffset.Text = MaterialThickness.GetOffSetValueforSelectedThicknessId(
                        Convert.ToInt32(CmbThickness.SelectedValue, CultureInfo.CurrentCulture)).ToString(CultureInfo.CurrentCulture);
                    TxtCuttingOffset.IsEnabled = false;
                }
                Method21();
                Method40(SheetCamShape);
            }
        }

        private void CmbLanguageSelectionChanged(object? sender, SheetSelectionChangedEventArgs e)
        {
            if (!autosaveWorkspace && CmbLanguage.SelectedItem is KeyValuePair<string, string> language)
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
                default:
                    break;
            }
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(name);
            SetLanguangeDictionary();
        }

        private void ChkUseLeadSettingsFromDBUnchecked(object? sender, RoutedEventArgs? e)
        {
            Configuration configuration = Configuration.GetConfiguration();
            bool flag = ChkUseLeadSettingsFromDB.IsChecked == false;
            LeadSettings.IsUseFromDb = ChkUseLeadSettingsFromDB.IsChecked ?? false;
            if (!flag && configuration.MaterialThicknessId > -1)
            {
                Method21();
            }
            else
            {
                LeadSettings.UseManualLeadSetting();
            }
        }

        private async void ChkUseOffsetFromDatabaseUnchecked(object? sender, RoutedEventArgs? e)
        {
            if (CmbThickness.SelectedValue == null)
            {
                return;
            }
            if (ChkUseOffsetFromDatabase.IsChecked == true)
            {
                if (bool_6)
                {
                    object obj = OptionText("ThisWillCancelTheAutomaticKerfValueComingFromTheDatabase");
                    MessageBoxResult dialogResult = await ShowOptionMessage(obj.ToString() ?? string.Empty, LocalizedText.GetRequired("Messages.Warning"), MessageBoxIcon.Warning).ConfigureAwait(true);
                    if (dialogResult == MessageBoxResult.Cancel)
                    {
                        ChkUseOffsetFromDatabase.IsCheckedChanged -= ChkUseOffsetFromDatabaseUnchecked;
                        ChkUseOffsetFromDatabase.IsChecked = false;
                        ChkUseOffsetFromDatabase.IsCheckedChanged += ChkUseOffsetFromDatabaseUnchecked;
                    }
                    else
                    {
                        TxtCuttingOffset.IsEnabled = true;
                        TxtCuttingOffset.Classes.Set("manual-kerf", true);
                    }
                }
                else
                {
                    TxtCuttingOffset.IsEnabled = true;
                    TxtCuttingOffset.Classes.Set("manual-kerf", true);
                }
            }
            else
            {
                TxtCuttingOffset.Text = MaterialThickness.GetOffSetValueByThicknessIdAndTypeId(CurrentMaterialTypeId, CurrentMaterialThicknessId).ToString(CultureInfo.CurrentCulture);
                TxtCuttingOffset.IsEnabled = false;
                TxtCuttingOffset.Classes.Set("manual-kerf", false);
            }
        }

        private void Method21()
        {
            if (ChkUseLeadSettingsFromDB.IsChecked != false)
            {
                LeadSettings.MaterialThicknessId = CmbThickness.SelectedValue.ConvertToInt32Safe();
                LeadSettings.UseLeadSettingFromDatabase();
            }
        }

        private async void OnSheetStockClicked(object? sender, RoutedEventArgs e)
        {
            StockSheetInfo? selected;
            if (SelectJobStock != null)
            {
                selected = await SelectJobStock().ConfigureAwait(true);
            }
            else if (TopLevel.GetTopLevel(this) is Window owner)
            {
                FrmStockSheetSelection dialog = new();
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
                selected = dialog.Accepted ? dialog.SelectedStockSheetInfo : null;
            }
            else
            {
                return;
            }

            if (selected != null)
            {
                CanGenerate3DSheet = false;
                bool_0 = true;
                bool_1 = false;
                stockSheetInfo_0 = selected;
                TxtSheetHeight.Text = stockSheetInfo_0.Height.ToString(CultureInfo.CurrentCulture);
                TxtSheetHeight.IsEnabled = false;
                TxtSheetWidth.Text = stockSheetInfo_0.Width.ToString(CultureInfo.CurrentCulture);
                TxtSheetWidth.IsEnabled = false;
                CmbMachine.SelectedValue = stockSheetInfo_0.MachineId;
                MaterialMasterDataProvider.Flush();
                CmbMateril.ItemsSource = stockSheetInfo_0.GetMaterials();
                CmbMateril.SelectedValue = stockSheetInfo_0.MaterialId;
                MaterialTypeDataProvider.Flush();
                CmbMaterilType.ItemsSource = MaterialTypeDataProvider.Instance.GetMaterialTypeNames(CurrentMaterialId);
                Dictionary<int, string> dictionary_ = (Dictionary<int, string>)stockSheetInfo_0.Method_1();
                int num = Method22(dictionary_, out int int_);
                if (num >= 0)
                {
                    CmbMaterilType.SelectedIndex = num;
                }
                else
                {
                    CmbMaterilType.SelectedValue = int_;
                }
                if (ChkUseOffsetFromDatabase.IsChecked == true)
                {
                    ChkUseOffsetFromDatabaseUnchecked(ChkUseOffsetFromDatabase, null);
                }
                if (ChkUseLeadSettingsFromDB.IsChecked == true)
                {
                    ChkUseLeadSettingsFromDBUnchecked(ChkUseLeadSettingsFromDB, null);
                }
                List<UsedPortionTool> list = [];
                if (selected is StockUsedSheetInfo usedSheet)
                {
                    list = StockHelper.CreateUsedPortionTools(usedSheet);
                }
                Rect sheet = new(0, -stockSheetInfo_0.Height, stockSheetInfo_0.Width, stockSheetInfo_0.Height);
                using SKPath remaining = RemnantHelper.CreateStockBoundary(sheet, list);
                if (!remaining.IsEmpty)
                {
                    CAMShapeTool? cAMShapeTool = RemnantHelper.CreateCamShapeFromStock(remaining);
                    if (cAMShapeTool != null)
                    {
                        CanGenerate3DSheet = true;
                        SheetCamShape = cAMShapeTool;
                        Method40(cAMShapeTool);
                    }
                }
            }
            _ = btnNext.Focus();
        }

        private int Method22(Dictionary<int, string> dictionary_0, out int int_0)
        {
            int_0 = -1;
            int result = -1;
            if (dictionary_0.Count > 0)
            {
                int num = int_0 = dictionary_0.FirstOrDefault().Key;
                for (int i = 0; i < CmbMaterilType.Items.Count; i++)
                {
                    if (CmbMaterilType.Items[i] is KeyValuePair<int, string> material && material.Key == num)
                    {
                        result = i;
                        break;
                    }
                }
            }
            return result;
        }

        private async void OnImportDxfClicked(object? sender, RoutedEventArgs e)
        {
            if (ImportJobSheet != null)
            {
                await ImportJobSheet(TryImportJobSheet).ConfigureAwait(true);
                return;
            }
            if (TopLevel.GetTopLevel(this) is not Window owner)
            {
                return;
            }

            using OpenFileDialogWithPreview dialog = new(CommonEnums.FileExtension.DXF);
            DialogHelper.FitToWorkingArea(owner, dialog);
            await dialog.ShowDialog(owner).ConfigureAwait(true);
            if (dialog.SelectedFiles.Count > 0 && !TryImportJobSheet(dialog.SelectedFiles[0]))
            {
                _ = await ShowOptionMessage(OptionText("FailedToAddDXFSheet"), OptionText("ImportDxf"), MessageBoxIcon.Warning).ConfigureAwait(true);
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
            IReadOnlyList<CloseShapeTool> usedOuterCloseShapes = ImportDxfHelper.GetUsedOuterCloseShapes(closeShapeTool, cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
            List<UsedPortionTool> list2 = [];
            for (int i = 0; i < usedOuterCloseShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = usedOuterCloseShapes[i];
                UsedPortionTool item = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_, bool0: true);
                list2.Add(item);
            }
            for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
            {
                CloseShapeTool closeShapeTool_2 = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
                UsedPortionTool item2 = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_2, bool0: true);
                list2.Add(item2);
            }
            StockUsedSheetInfo stockUsedSheetInfo = new()
            {
                StockSheetInfoId = -1,
                MeasurementUnit = Configuration.GetConfiguration().MeasurementUnit,
                UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2)
            };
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
            CanGenerate3DSheet = false;
            TxtSheetHeight.Text = stockSheetInfo_0.Height.ToString(CultureInfo.CurrentCulture);
            TxtSheetHeight.IsEnabled = false;
            TxtSheetWidth.Text = stockSheetInfo_0.Width.ToString(CultureInfo.CurrentCulture);
            TxtSheetWidth.IsEnabled = false;
            bool_0 = false;
            bool_1 = true;
            SheetCamShape = cAMShapeTool;
            CanGenerate3DSheet = true;
            Method40(cAMShapeTool);
            return true;
        }

        private void Method24()
        {
            if (CmbMaterilType.SelectedValue == null)
            {
                return;
            }
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
            int int_ = (int)CmbMaterilType.SelectedValue;
            DataView materialThicknesses = materialThicknessDataProvider.GetMaterialThicknesses((stockSheetInfo_0 ?? throw new UnreachableException("stockSheetInfo_0 has no value.")).MaterialId, int_);
            int materialThicknessId = stockSheetInfo_0.MaterialThicknessId;
            foreach (DataRowView item in materialThicknesses)
            {
                if (double.Parse(item["Thickness"].ToString() ?? string.Empty, CultureInfo.CurrentCulture) == stockSheetInfo_0.MaterialThickness)
                {
                    materialThicknessId = int.Parse(item["MaterialThicknessId"].ToString() ?? string.Empty, CultureInfo.CurrentCulture);
                    break;
                }
            }
            stockSheetInfo_0.MaterialThicknessId = materialThicknessId;
        }

        private void Method25()
        {
            string[] names = Enum.GetNames<CommonEnums.EMeasurementUnit>();
            foreach (string newItem in names)
            {
                _ = CmbMeasurementUnit.Items.Add(newItem);
            }
        }

        private void Method26()
        {
            Configuration configuration = Configuration.GetConfiguration();
            _ = configuration.CurrentLanguage;
            Dictionary<string, string> dictionary = new()
            {
                { CommonEnums.ELanguare.English.ToString(), OptionText("English") },
                { CommonEnums.ELanguare.Russian.ToString(), OptionText("Russian") },
                { CommonEnums.ELanguare.Turkey.ToString(), OptionText("Turkey") },
                { CommonEnums.ELanguare.Polish.ToString(), OptionText("Polish") },
                { CommonEnums.ELanguare.Hungarian.ToString(), OptionText("Hungarian") },
                { CommonEnums.ELanguare.Spanish.ToString(), OptionText("Spanish") },
                { CommonEnums.ELanguare.Portugese.ToString(), OptionText("Portugese") },
                { CommonEnums.ELanguare.Arabic.ToString(), OptionText("Arabic") },
                { CommonEnums.ELanguare.German.ToString(), OptionText("German") }
            };
            CmbLanguage.ItemsSource = dictionary;
        }

        private async void BtnLogoClick(object? sender, RoutedEventArgs e)
        {
            Bitmap? image = null;
            try
            {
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
                    IStorageProvider? storage = TopLevel.GetTopLevel(this)?.StorageProvider;
                    if (storage?.CanOpen != true)
                    {
                        return;
                    }

                    IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
                    {
                        Title = OptionText("Logo"),
                        FileTypeFilter = [FilePickerFileTypes.ImageAll]
                    }).ConfigureAwait(true);
                    if (files.Count == 0 || !this.IsAttachedToVisualTree())
                    {
                        return;
                    }

                    using IStorageFile item = files[0];
                    Stream stream = await item.OpenReadAsync().ConfigureAwait(true);
                    await using (stream.ConfigureAwait(true))
                    {
                        image = ReadPdfLogo(stream);
                    }
                }
                if (autosaveWorkspace)
                {
                    if (image == null)
                    {
                        SetSettingsStatus(SettingsText("Settings.UnreadableImage"), error: true);
                        return;
                    }
                    SaveWorkspaceLogo(image);
                }
                else if (image != null)
                {
                    ReplacePdfLogoPreview(image);
                    pendingPdfLogo = image;
                    image = null;
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
            }
            finally
            {
                image?.Dispose();
            }
        }

        private static Bitmap? ReadPdfLogo(string path)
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

        private static Bitmap? ReadPdfLogo(Stream stream)
        {
            try
            {
                return new Bitmap(stream);
            }
            catch (Exception error) when (error is IOException or ArgumentException or FormatException
                or NotSupportedException or InvalidOperationException)
            {
                return null;
            }
        }


        private void ShowPdfLogoPreview(PdfExportSettings settings)
        {
            ReplacePdfLogoPreview(ReadPdfLogo(settings.GetCustomerLogoLocalValue()) ?? ReadPdfLogo(ApplicationPaths.ReportLogo));
        }

        private void ReplacePdfLogoPreview(Bitmap? bitmap)
        {
            Bitmap? previous = ImgLogo.Source as Bitmap;
            ImgLogo.Source = bitmap;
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
                AtomicUserFile.Replace(path, stream => pendingPdfLogo.Save(stream, PngBitmapEncoderOptions.Default)));
            pendingPdfLogo = null;
            return path;
        }

        private void Method36(bool bool_16)
        {
            CbVertexSnapPoint.IsChecked = bool_16;
            CbMidSnapPoint.IsChecked = bool_16;
            CbIntersectSnapPoint.IsChecked = bool_16;
            CbCenterSnapPoint.IsChecked = bool_16;
            CbQuadrantSnapPoint.IsChecked = bool_16;
            CbDivisionSnapPoint.IsChecked = bool_16;
            CbPerpendicularSnapPoint.IsChecked = bool_16;
            CbTangentSnapPoint.IsChecked = bool_16;
            CbTemporaryTrackSnapPoint.IsChecked = bool_16;
        }

        private void OnFillPartsWithColorChecked(object? sender, RoutedEventArgs e)
        {
            ChkIsFillPartsDisplay.IsChecked = true;
            ChkFillPartsWithColor.IsChecked = true;
        }

        private void ChkFillPartsWithColorUnchecked(object? sender, RoutedEventArgs e)
        {
            ChkIsFillPartsDisplay.IsChecked = false;
            ChkFillPartsWithColor.IsChecked = false;
        }

        private void Method37(bool bool_16)
        {
            LeadSettings.IsEnabled = bool_16;
            ChkManualLeadInput.IsEnabled = bool_16;
            UdLeadThickness.IsEnabled = bool_16;
        }

        private void ChkZeroLeadInOutChecked(object? sender, RoutedEventArgs e)
        {
            bool flag = ChkZeroLeadInOut.IsChecked ?? true;
            Method37(!flag);
        }

        private async void ChkManualLeadInputChecked(object? sender, RoutedEventArgs e)
        {
            if (ChkManualLeadInput.IsChecked != true)
            {
                Method38(false);
                return;
            }

            bool_5 = false;
            if (bool_6)
            {
                object obj = OptionText("ThisWillCancelAutomaticLeadInLeadOut");
                MessageBoxResult dialogResult = await ShowOptionMessage(obj.ToString() ?? string.Empty, LocalizedText.GetRequired("Messages.Warning"), MessageBoxIcon.Warning).ConfigureAwait(true);
                if (dialogResult == MessageBoxResult.Cancel)
                {
                    ChkManualLeadInput.IsCheckedChanged -= ChkManualLeadInputChecked;
                    ChkManualLeadInput.IsChecked = false;
                    ChkManualLeadInput.IsCheckedChanged += ChkManualLeadInputChecked;
                    return;
                }
            }
            Method38(true);
        }

        private void Method38(bool bool_16)
        {
            ChkUseLeadSettingsFromDB.IsEnabled = bool_16;
            LeadSettings.IsEnabled = bool_16 && !workspaceUnitChanged;
            if (!autosaveWorkspace)
            {
                LeadSettings.UpdateTextBoxBackground(bool_16);
            }
        }

        public void LoadPartInfo(List<IPartInfo>? list3)
        {
            if (list3 == null)
            {
                return;
            }
            MPartInfos = list3;
            MPartInfosList = [];
            foreach (IPartInfo item in list3)
            {
                if (item is SinglePartInfo singlePartInfo)
                {
                    PartInfoItem @class = new()
                    {
                        Part = singlePartInfo.Part,
                        Title = singlePartInfo.Title
                    };
                    PartInfoItem class2 = @class;
                    if (singlePartInfo.ExtraInfo != null)
                    {
                        class2.ExtraInfo.Note = singlePartInfo.ExtraInfo.Note;
                        class2.ExtraInfo.Note1 = singlePartInfo.ExtraInfo.Note1;
                    }
                    MPartInfosList.Add(class2);
                }
            }
            DgvShapeDetails.ItemsSource = MPartInfosList;
            DgvExShapeDetails.ItemsSource = MPartInfosList;
            if (autosaveWorkspace)
            {
                pdfReportSettings.pdfNotesSection.IsVisible = MPartInfosList.Count > 0;
            }
        }

        private void Method39()
        {
            if (MPartInfos == null || MPartInfosList == null)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            foreach (IPartInfo mPartInfo in MPartInfos)
            {
                if (mPartInfo is not SinglePartInfo singlePartInfo_0)
                {
                    continue;
                }
                PartInfoItem? @class = MPartInfosList.FirstOrDefault(class2439_0 => class2439_0.Part == singlePartInfo_0.Part);
                if (@class == null)
                {
                    continue;
                }
                singlePartInfo_0.ExtraInfo ??= new ExtraInfo();
                if (@class.ExtraInfo != null)
                {
                    singlePartInfo_0.ExtraInfo.Note = @class.ExtraInfo.Note;
                    singlePartInfo_0.ExtraInfo.Note1 = @class.ExtraInfo.Note1;
                }
                if (!configuration.LastNestingShapes.IsNullOrEmpty())
                {
                    string? string_0 = ((@class.Part as CAMShapeTool) ?? throw new UnreachableException("Part has no value.")).Data as string;
                    NestingShape? nestingShape = configuration.LastNestingShapes.FirstOrDefault(nestingShape_0 => nestingShape_0.ShapeFilePath == string_0);
                    if (nestingShape != null && nestingShape.Notes != null)
                    {
                        nestingShape.Notes.Note = singlePartInfo_0.ExtraInfo.Note;
                        nestingShape.Notes.Note1 = singlePartInfo_0.ExtraInfo.Note1;
                    }
                }
            }
        }

        private async void OnAddAngleClicked(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TxtIncrementAngle.Text))
            {
                return;
            }

            if (!double.TryParse(TxtIncrementAngle.Text.Trim(), out double angle) || !double.IsFinite(angle))
            {
                DialogHelper.ReportInvalidNumber(TxtIncrementAngle);
                return;
            }

            double normalized = angle % 360.0;
            if (normalized < 0.0)
            {
                normalized = 360.0 - Math.Abs(normalized);
            }

            DialogHelper.ClearInvalidNumber(TxtIncrementAngle);
            ItemCollection angles = LbIncrementTrackAngles.Items;
            if (angles.Contains(normalized))
            {
                _ = await ShowOptionMessage(OptionText("AngleAlreadyPresent"), CommonFunction.GetUIMessage("INVALID"), MessageBoxIcon.Warning).ConfigureAwait(true);
            }
            else
            {
                object[] selected = [.. (LbIncrementTrackAngles.SelectedItems ?? throw new UnreachableException("SelectedItems has no value.")).Cast<object>()];
                double[] sorted = [.. angles.Cast<double>().Append(normalized).OrderBy(value => value)];
                angles.Clear();
                foreach (double value in sorted)
                {
                    _ = angles.Add(value);
                }

                foreach (object value in selected)
                {
                    _ = LbIncrementTrackAngles.SelectedItems.Add(value);
                }

                saveAngleList?.Invoke();
            }
            TxtIncrementAngle.Clear();
            _ = TxtIncrementAngle.Focus();
        }

        private void OnDeleteAngleClicked(object? sender, RoutedEventArgs e)
        {
            object[] selected = [.. (LbIncrementTrackAngles.SelectedItems ?? throw new UnreachableException("SelectedItems has no value.")).Cast<object>()];
            foreach (object value in selected)
            {
                _ = LbIncrementTrackAngles.Items.Remove(value);
            }

            if (selected.Length > 0)
            {
                saveAngleList?.Invoke();
            }
        }

        private void CmbMeasurementUnitSelectionChanged(object? sender, SheetSelectionChangedEventArgs e)
        {
            bool wasSynchronizing = synchronizingSettings;
            synchronizingSettings = true;
            int selectedIndex = CmbSimulationKurf.SelectedIndex;
            try
            {
                Method3();
                if (selectedIndex > -1)
                {
                    CmbSimulationKurf.SelectedIndex = selectedIndex;
                }
            }
            finally
            {
                synchronizingSettings = wasSynchronizing;
            }
        }

        private void Method40(CAMShapeTool? camshapeTool_1)
        {
            if (!CanGenerate3DSheet || CamCanvas == null || CmbThickness.SelectedItem == null)
            {
                return;
            }
            if (camshapeTool_1 == null)
            {
                (bool widthValid, double num) = ReadSheetDimension(TxtSheetWidth);
                (bool heightValid, double num2) = ReadSheetDimension(TxtSheetHeight);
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
            double value = ((KeyValuePair<int, double>)CmbThickness.SelectedItem).Value;
            Uc3DPartPreview.SetPerspectiveCamera(new ViewportCamera(
                new(182.756f, -3103.562f, 2362.488f), new(-185.859f, 2768.987f, -2328.278f),
                new(0.005f, 0.664f, 0.8f), FieldOfView: 60));
            Uc3DPartPreview.LoadPart(CamCanvas, new BevelOffsetInput
            {
                SideHeight = value,
                Mode = 2,
                Type = 3
            }, camshapeTool_1, value, null);
        }

        private void SheetSizeChanged(object? sender, TextChangingEventArgs e)
        {
            if (sender is not SheetTextBox field)
            {
                return;
            }

            (bool valid, double value) = ReadSheetDimension(field);
            field.Classes.Set("invalid", !valid);
            if (!valid)
            {
                return;
            }

            if (field == TxtSheetWidth)
            {
                SheetWidth = value;
            }
            else
            {
                SheetHeight = value;
            }

            Method40(SheetCamShape);
        }

        private static (bool Valid, double Value) ReadSheetDimension(SheetTextBox field)
        {
            return ReadNumber(field.Text, double.Epsilon, Math.Ceiling(CommonConstants.GetMaximumSheetLength()));
        }

        private void Method41()
        {
            StringBuilder stringBuilder_0 = new();
            Path.GetInvalidFileNameChars().ToList().ForEach(char_0 =>
            {
                _ = stringBuilder_0.Append(Method42(char_0));
            });
            TbkInvalidFileNameChar.Text = stringBuilder_0.ToString();
        }

        private static string Method42(char char_0)
        {
            return char.IsWhiteSpace(char_0) ? string.Empty : $"{char_0:c}";
        }

        private void TxtSymbolBetweenFileNameAndNumberPreviewTextInput(object? sender, Avalonia.Input.TextInputEventArgs e)
        {
            if ((e.Text?.IndexOfAny(Path.GetInvalidFileNameChars()) ?? -1) >= 0)
            {
                e.Handled = true;
            }
        }

        public void OnPropertyChanged(string string3)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string3));
        }

        public void Dispose()
        {
            Method43();
            AppTheme.Changed -= RefreshAvaloniaSettingsTheme;
            ReplacePdfLogoPreview(null);
            pendingPdfLogo = null;
            Uc3DPartPreview.Dispose();
            Preview3DBevelHelper.Dispose();
        }

        private void Method43()
        {
            if (CmbLanguage != null)
            {
                CmbLanguage.SelectionChanged -= CmbLanguageSelectionChanged;
            }
            ChkUseOffsetFromDatabase.IsCheckedChanged -= ChkUseOffsetFromDatabaseUnchecked;
            ChkZeroLeadInOut.IsCheckedChanged -= ChkZeroLeadInOutChecked;
            ChkManualLeadInput.IsCheckedChanged -= ChkManualLeadInputChecked;
            ChkUseLeadSettingsFromDB.IsCheckedChanged -= ChkUseLeadSettingsFromDBUnchecked;
        }


    }
}
