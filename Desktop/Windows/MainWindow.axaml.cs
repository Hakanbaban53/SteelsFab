using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Command;
using SteelsCAM.Appearance;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Controls.RulerControl;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Storage;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Localization;
using SteelsCAM.Simulator;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using DrawingKey = Avalonia.Input.Key;
using DrawingModifiers = Avalonia.Input.KeyModifiers;
using CanvasContextMenu = Avalonia.Controls.ContextMenu;
using CanvasMenuItem = Avalonia.Controls.MenuItem;
using SheetDimensions = SteelsCAM.DrawingGeometry.SizeF;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using Avalonia.Media;

namespace SteelsCAM.Desktop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            workspace.ConnectInput(this);
            Closing += workspace.ConfirmClosing;
            Closed += (_, _) => workspace.Dispose();
        }

        public MainWindow(string path) : this(path, verifyStartup: false)
        {
        }

        internal MainWindow(string path, bool verifyStartup) : this()
        {
            workspace.StartupFilePath = path;
            workspace.VerifyStartup = verifyStartup;
        }

        internal bool HasOpenedDrawing(string path) => workspace.HasOpenedDrawing(path);
    }

    public partial class MainWorkspace : UserControl, INotifyPropertyChanged, IDisposable
    {
        private List<UcSheetInfo> list_0;

        private bool bool_0;

        private IBusyIndicator ibusyIndicator_0;

        private IBusyIndicator ibusyIndicator_1;

        private Action repeatDrawingCommand;
        private CommandToolButton repeatDrawingCommandButton;
        private string repeatDrawingCommandResourceKey;

        private AddPart addPart_0;

        private bool bool_1 = true;

        private NestingTaskContext nestingTaskContext_0;

        private List<string> list_1;

        private UcPipeOptionDialog ucPipeOptionDialog_0;

        private UcDrawingInputControlBase ucDrawingInputControlBase_0;

        private CommonEnums.eLanguare eLanguare_0 = Configuration.GetConfiguration().CurrentLanguage;

        private CommonEnums.eMeasurementUnit eMeasurementUnit_0 = Configuration.GetConfiguration().MeasurementUnit;

        private Dictionary<SinglePartInfo, int> dictionary_0;

        private PropertyChangedEventHandler propertyChangedEventHandler_0;

        private string string_0;

        public static readonly StyledProperty<string> DistanceBwShapesProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(DistanceBwShapes), "0");

        public static readonly StyledProperty<string> LeftSheetMarginProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(LeftSheetMargin), "0");

        public static readonly StyledProperty<string> TopSheetMarginProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(TopSheetMargin), "0");

        public static readonly StyledProperty<string> RightSheetMarginProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(RightSheetMargin), "0");

        public static readonly StyledProperty<string> BottomSheetMarginProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(BottomSheetMargin), "0");

        public static readonly StyledProperty<CommonEnums.eApplicationMode> CurrentAppModeProperty =
            AvaloniaProperty.Register<MainWorkspace, CommonEnums.eApplicationMode>(nameof(CurrentAppMode));

        private bool startupDrawingTipHandled;
        [CompilerGenerated]
        private UcSheetInfo ucSheetInfo_0;

        [CompilerGenerated]
        private double double_4;

        public string SheetInfoToopTip
        {
            get
            {
                return string_0;
            }
            set
            {
                string_0 = value;
                method_0("SheetInfoToopTip");
            }
        }

        private string camJobSummary = string.Empty;
        private bool camPartSpacingError;
        private bool camPartSpacingApplying;

        public string CamJobSummary
        {
            get => camJobSummary;
            private set
            {
                camJobSummary = value;
                method_0(nameof(CamJobSummary));
            }
        }

        public bool CamPartSpacingError
        {
            get => camPartSpacingError;
            private set
            {
                camPartSpacingError = value;
                method_0(nameof(CamPartSpacingError));
            }
        }

        public string CamPanelUnit => CommonConstants.CurrentMeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? "in" : "mm";

        public bool IsPipeCamPanel => CurrentAppMode == CommonEnums.eApplicationMode.PipeCam;

        public string DistanceBwShapes
        {
            get
            {
                return GetValue(DistanceBwShapesProperty).ToString();
            }
            set
            {
                SetValue(DistanceBwShapesProperty, value);
                method_0(nameof(DistanceBwShapes));
                CamPartSpacingError = false;
            }
        }

        public string LeftSheetMargin
        {
            get
            {
                return GetValue(LeftSheetMarginProperty).ToString();
            }
            set
            {
                SetValue(LeftSheetMarginProperty, value);
            }
        }

        public string TopSheetMargin
        {
            get
            {
                return GetValue(TopSheetMarginProperty).ToString();
            }
            set
            {
                SetValue(TopSheetMarginProperty, value);
            }
        }

        public string RightSheetMargin
        {
            get
            {
                return GetValue(RightSheetMarginProperty).ToString();
            }
            set
            {
                SetValue(RightSheetMarginProperty, value);
            }
        }

        public string BottomSheetMargin
        {
            get
            {
                return GetValue(BottomSheetMarginProperty).ToString();
            }
            set
            {
                SetValue(BottomSheetMarginProperty, value);
            }
        }

        public CommonEnums.eApplicationMode CurrentAppMode
        {
            get
            {
                return GetValue(CurrentAppModeProperty);
            }
            set
            {
                SetValue(CurrentAppModeProperty, value);
            }
        }

        private ICommand CurrentCommand
        {
            get
            {
                if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
                {
                    return cadCanvas.CurrentCommand;
                }
                return camCanvas.CurrentCommand;
            }
        }

        public UcSheetInfo SelectedPanel
        {
            [CompilerGenerated]
            get
            {
                return ucSheetInfo_0;
            }
            [CompilerGenerated]
            set
            {
                ucSheetInfo_0 = value;
                method_0(nameof(SelectedPanel));
                method_0(nameof(CanAddCamPart));
            }
        }

        private double _ExistingPartSpacing
        {
            [CompilerGenerated]
            get
            {
                return double_4;
            }
            [CompilerGenerated]
            set
            {
                double_4 = value;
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

        private void method_0([CallerMemberName] string string_1 = "")
        {
            if (propertyChangedEventHandler_0 != null)
            {
                propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_1));
            }
        }

        private void method_1(ICommand icommand_0)
        {
            method_3();
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.DataModel.ClearTemporaryLayer();
                cadCanvas.SetCommand(icommand_0);
                method_286(cadCanvas.CurrentCommand);
            }
            else
            {
                camCanvas.SetCommand(icommand_0);
            }
            UpdateCommandCancellation();
        }

        private void method_2(ICommand icommand_0, CommonEnums.eShape eShape_0)
        {
            method_3();
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.DataModel.ClearTemporaryLayer();
                cadCanvas.SetDrawingShape(eShape_0);
                cadCanvas.SetCommand(icommand_0);
                cadCanvas.CurrentCommand.Execute();
                method_286(cadCanvas.CurrentCommand);
            }
            else
            {
                camCanvas.SetDrawingShape(eShape_0);
                camCanvas.SetCommand(icommand_0);
            }
        }

        private void method_3()
        {
            sideTools.ClearSelection();
            topTools.ClearSelection(CurrentAppMode == CommonEnums.eApplicationMode.CAD);
            CloseCommandDrawers();
            UpdateCommandCancellation();
        }

        private void CanvasCommandChanged(object sender, EventArgs e)
        {
            void UpdateCommandUi()
            {
                method_3();
                if (ReferenceEquals(sender, cadCanvas))
                {
                    method_286(cadCanvas.CurrentCommand);
                }

                UpdateInteractionModes();
            }

            if (Dispatcher.UIThread.CheckAccess())
            {
                UpdateCommandUi();
            }
            else
            {
                Dispatcher.UIThread.Post(UpdateCommandUi, DispatcherPriority.Normal);
            }
        }

        private readonly CadCanvasControl cadCanvasDx;
        private readonly CamCanvasControl camCanvasDx;
        private readonly UcBevelCuttingSequence ucBevelCuttingSequence;
        private UcImageOpacity ucImageOpacity => cadCanvasDx.ImageOpacityControl;
        private CanvasContextMenu canvasContextMenu;
        private readonly RulerControl hruler;
        private readonly RulerControl vruler;
        private PipeWorkspaceHeader pipeWorkspaceHeader;
        private Pipe.PipeWorkspace pipeWorkspace;
        private MainWindowRibbon ribbonMain1;
        private UpdateClient updateClient;
        private UpdateClient.AvailableUpdate availableUpdate;
        private CancellationTokenSource updateCancellation;
        private readonly MainWindowSideTools sideTools;
        private readonly MainWindowTopTools topTools;
        private readonly DrawingWorkspaceSurface drawingSurface;
        private readonly MainWindowLayout workspace = new();
        private CadCanvas cadCanvas = new();
        private CamCanvas camCanvas = new();

        private Window OwnerWindow => TopLevel.GetTopLevel(this) as Window;

        public MainWorkspace()
        {
            bool singleSurface = Application.Current?.ApplicationLifetime is IActivityApplicationLifetime;
            Content = singleSurface ? new Grid { Children = { workspace } } : workspace;
            Loaded += InitializeWorkspace;
            SizeChanged += UpdateResponsiveCommandLayout;
            SetInterfaceCulture(eLanguare_0);
            DialogHelper.ApplyLocalizedResources(this, "mainwindow");
            cadCanvas.Initialize();
            if (singleSurface)
            {
                cadCanvas.PresentProperties = ShowCadProperties;
                cadCanvas.PresentRadiusSlotInput = ShowRadiusSlotInput;
                cadCanvas.PresentCopyArrayInput = ShowCopyArrayInput;
                cadCanvas.PresentScaleInput = ShowScaleInput;
                cadCanvas.PresentCommandDialog = camCanvas.PresentCommandDialog = ShowWorkspaceMessage;
                cadCanvas.PresentPropertyGrid = camCanvas.PresentPropertyGrid = ShowPropertyGrid;
                cadCanvas.PresentInvalidCAxisWarning = camCanvas.PresentInvalidCAxisWarning = ShowInvalidCAxisWarning;
                camCanvas.PresentPartScope = ShowPartScope;
                camCanvas.PresentDeleteBevelInput = ShowDeleteBevelInput;
                camCanvas.PresentBevelInput = ShowBevelInput;
                camCanvas.PresentLoopSettings = ShowLoopSettings;
                camCanvas.PresentRemnantSavePreview = ShowRemnantSavePreview;
            }
            camCanvas.Initialize();
            sideTools = new MainWindowSideTools();
            sideTools.TouchShapeProperties.IsVisible = singleSurface;
            topTools = new MainWindowTopTools();
            cadCanvasDx = new CadCanvasControl { CurrentCanvas = cadCanvas };
            camCanvasDx = new CamCanvasControl { CurrentCanvas = camCanvas };
            camCanvasDx.SheetMirrorRequested += method_298;
            camCanvasDx.SheetRotationRequested += method_299;
            RefreshDrawingSurfaceResources();
            cadCanvas.DirectXCanvas = cadCanvasDx;
            camCanvas.DirectXCanvas = camCanvasDx;
            FontFamily rulerFont = Avalonia.Media.FontFamily.Default;
            camCanvasDx.FontFamily = rulerFont;
            hruler = new RulerControl(cadCanvasDx.CanvasD2D, enumOrientation.orHorizontal, rulerFont);
            vruler = new RulerControl(cadCanvasDx.CanvasD2D, enumOrientation.orVertical, rulerFont);
            drawingSurface = new DrawingWorkspaceSurface();
            drawingSurface.SetSurfaces(cadCanvasDx, camCanvasDx, hruler, vruler);
            workspace.DrawingSurfaceHost.Child = drawingSurface;
            ConnectWorkspaceFileDrops(workspace);
            ucBevelCuttingSequence = new UcBevelCuttingSequence { SaveCuttingSequenceOnSelectionChanged = true };
            topTools.bevelCuttingSequenceHost.Content = ucBevelCuttingSequence;
            InitializeStatusBar();
            cadCanvas.CommandChanged += CanvasCommandChanged;
            camCanvas.CommandChanged += CanvasCommandChanged;
            InitializeCamWorkspacePanel();
            InitializeResponsiveCommands();
            InitializeRibbon();
            list_0 = new List<UcSheetInfo>();
            cadCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.eApplicationMode.CAD);
            AppTheme.Changed += OnAppThemeChanged;
            method_24();
            method_27();
            method_29();
            cadCanvas.UpdateConfiguration();
            UpdateCanvasTheme();
            camCanvas.OnManualNestingPartRemoved += camCanvas_OnManualNestingPartRemoved;
            camCanvas.OnUpdateSheetPreview += method_80;
            ucBevelCuttingSequence.OnChangeCuttingSequence += method_4;
            Dispatcher.UIThread.Post(method_11, DispatcherPriority.ApplicationIdle);
            Configuration configuration = Configuration.GetConfiguration();
            string text = ApplicationPaths.EnsureUserDirectory(camCanvas.ConfigurationSettings.ExportDirectoryPath);
            if (text != camCanvas.ConfigurationSettings.ExportDirectoryPath)
            {
                camCanvas.ConfigurationSettings.ExportDirectoryPath = text;
                Configuration.Save(camCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            DataContext = this;
            cadCanvas.OnCanvasInvalidated += cadCanvas_OnCanvasInvalidated;
            cadCanvasDx.OnMeasurementChange += method_6;
            camCanvasDx.OnMeasurementChange += UpdateBottomZoom;
            cadCanvasDx.ViewportPanned += CadViewportPanned;
            SizeChanged += (_, args) => UpdateBottomPanelLayout(args.NewSize.Width, args.NewSize.Height);
            UpdateBottomPanelLayout(Bounds.Width, Bounds.Height);
            InitializeBottomPanel();
            camCanvas.OnCanvasInvalidated += camCanvas_OnCanvasInvalidated;
            UpdateSimulationAvailability();
            method_5();
            camCanvas.CuttingSequence = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(configuration.BevelSetting.BevelCuttingSequence[0], configuration.BevelSetting.BevelCuttingSequence[0].ToString()), new KeyValuePair<BevelCuttingType, string>(configuration.BevelSetting.BevelCuttingSequence[1], configuration.BevelSetting.BevelCuttingSequence[1].ToString()), new KeyValuePair<BevelCuttingType, string>(configuration.BevelSetting.BevelCuttingSequence[2], configuration.BevelSetting.BevelCuttingSequence[2].ToString()));
            topTools.btnCost.IsVisible = false;
        }

        internal void ConnectInput(Avalonia.Input.InputElement input)
        {
            input.AddHandler(KeyDownEvent, HandleWorkspaceKeyDown, RoutingStrategies.Tunnel);
            input.AddHandler(KeyUpEvent, HandleWorkspaceKeyUp, RoutingStrategies.Tunnel);
            if (input is Window window)
            {
                window.Deactivated += (_, _) => CloseCommandDrawers();
                window.Opened += (_, _) => ApplyResponsiveCommandLayout(Bounds.Width);
            }
        }

        public void Dispose()
        {
            cadCanvas.CommandChanged -= CanvasCommandChanged;
            camCanvas.CommandChanged -= CanvasCommandChanged;
            updateCancellation?.Cancel();
            updateCancellation?.Dispose();
            if (cadCanvas?.CancellationToken.CanBeCanceled == true)
            {
                cadCanvasDx.ProgressOverlay.Cancel();
            }

            AppTheme.Changed -= OnAppThemeChanged;
            ReleaseCadSaveDestination();
            cadCanvasDx.ProgressOverlay.IsBusy = false;
            camCanvasDx.ProgressOverlay.IsBusy = false;
            pipeWorkspace?.Dispose();
        }

        private void method_4(List<BevelCuttingType> list_2)
        {
            camCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence = list_2;
            Configuration.Save(camCanvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
        }

        private void RefreshBevelCuttingSequence()
        {
            DialogHelper.ApplyThemeResources(ucBevelCuttingSequence);
            ucBevelCuttingSequence.Configuration = camCanvas.ConfigurationSettings;
            ucBevelCuttingSequence.CuttingSequence = camCanvas.CuttingSequence;
            ucBevelCuttingSequence.UpdateControl();
        }

        private static readonly StyledProperty<bool> IsCamBusyProperty =
            AvaloniaProperty.Register<MainWorkspace, bool>(nameof(IsCamBusy));

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == CurrentAppModeProperty)
            {
                cadCanvas.CurrentApplicationMode = camCanvas.CurrentApplicationMode = CurrentAppMode;
                method_0(nameof(IsPipeCamPanel));
                RefreshCamSheetActionCaptions();
                ResetBottomCoordinates();
                UpdateBottomZoom();
                UpdateInteractionModes();
            }
            else if (change.Property == IsCamBusyProperty)
            {
                method_0(nameof(IsCamBusy));
                method_0(nameof(CanAddCamPart));
            }
        }

        private string TryFindText(string key) =>
            Resources.TryGetResource(key, ActualThemeVariant, out object value) ? value as string : null;

        private string FindText(string key) => TryFindText(key) ?? throw new KeyNotFoundException(key);

        public bool IsCamBusy => GetValue(IsCamBusyProperty);

        public bool CanAddCamPart => SelectedPanel != null && !IsCamBusy;

        private void method_5()
        {
            ibusyIndicator_0 = cadCanvasDx.ProgressOverlay;
            ibusyIndicator_1 = camCanvasDx.ProgressOverlay;
            camCanvasDx.ProgressOverlay.BusyChanged += (_, _) => SetValue(IsCamBusyProperty, ibusyIndicator_1.IsBusy);
            sideTools.btnAddPart.Bind(IsEnabledProperty,
                new Avalonia.Data.Binding(nameof(CanAddCamPart)) { Source = this });
        }

        private void method_6()
        {
            UpdateBottomZoom();
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                RefreshCadRulers();
                return;
            }
            camCanvas.DoInvalidate();
        }

        private void cadCanvas_OnCanvasInvalidated(object sender, EventArgs e)
        {
            if (cadCanvas.PresentProperties != null && Dispatcher.UIThread.CheckAccess())
            {
                sideTools.TouchShapeProperties.IsEnabled = cadCanvas.DataModel.SelectedCount > 0;
            }

            cadCanvasDx.DoInvalidate();
        }

        private void camCanvas_OnCanvasInvalidated(object sender, EventArgs e)
        {
            if (Dispatcher.UIThread.CheckAccess())
            {
                UpdateSimulationAvailability();
            }
            camCanvasDx.DoInvalidate();
        }

        private void UpdateSimulationAvailability()
        {
            topTools.btnSimulation.IsEnabled = camCanvas?.ToolPath?.Count > 1;
        }

        internal string StartupFilePath { private get; set; }

        internal bool VerifyStartup { private get; set; }

        private string startupNestingPath;

        internal bool HasOpenedDrawing(string path) => IsVisible &&
            (Path.GetExtension(path).Equals(".NEST", StringComparison.OrdinalIgnoreCase)
                ? startupNestingPath == path && CurrentAppMode == CommonEnums.eApplicationMode.CAM
                    && CamSheetsCount == 1 && camCanvas.MultiSheetFileNames.Count == 1
                    && SelectedPanel?.Name == camCanvas.CurrentSheetName
                : cadCanvas.FileName == path && cadCanvas.DataModel.ActiveDrawingObjects.Count > 0);

        private void InitializeWorkspace(object sender, RoutedEventArgs e)
        {
            Loaded -= InitializeWorkspace;
            if (string.IsNullOrWhiteSpace(StartupFilePath))
            {
                ribbonMain1.SelectedTabIndex = WorkspaceTabPreference.Read();
            }

            method_100(bool_6: true);
            TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(cadCanvas);
            ucImageOpacity.HandleImageOpacitySliderValueChanged += method_302;
            ucImageOpacity.HandleApplyResetImageOpacityDelegate += method_303;
            cadCanvas.HandleMouseLeftButtonUpCallBack += method_301;
            method_304();
            cadCanvasDx.CustomMouseMove += method_13;
            cadCanvasDx.OpenContextMenu = OpenCADContextMenu;
            camCanvasDx.CustomMouseMove += method_13;
            camCanvasDx.OpenContextMenu = OpenCAMContextMenu;
            BevelOffset.CurrentCanvas = camCanvas;
            Dispatcher.UIThread.Post(OpenInitialDrawing, DispatcherPriority.Loaded);
        }

        private async Task OpenStartupFile(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }
            string extension = Path.GetExtension(path).ToUpperInvariant();
            switch (extension)
            {
                case ".DXF":
                    if (VerifyStartup)
                    {
                        cadCanvas.ReadDXF(path, resolveMissingUnits: null);
                    }
                    else
                    {
                        await OpenCadDxf(path);
                    }

                    break;
                case ".NC":
                case ".CAM":
                case ".GCODE":
                    await ReadCadProgram(path);
                    break;
                case ".CCA":
                case ".NEST":
                    {
                        SheetInfo sheet = SheetHelper.LoadSheet(path);
                        if (sheet?.ActiveLayer == null || sheet.InformerLayer == null ||
                            !float.IsFinite(sheet.SheetSize.Width) || sheet.SheetSize.Width <= 0 ||
                            !float.IsFinite(sheet.SheetSize.Height) || sheet.SheetSize.Height <= 0)
                        {
                            if (extension == ".CCA")
                            {
                                await cadCanvas.ReadCcaAsync(path);
                                UpdateDocumentTitle();
                                method_17();
                            }
                            else if (!VerifyStartup)
                            {
                                await ShowCamJobMessage(string.Format(CultureInfo.CurrentCulture,
                            LocalizedText.Get("Drawing.NestingOpenFailed"), Path.GetFileName(path)),
                            CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION"), MessageBoxIcon.Warning);
                            }

                            break;
                        }
                        UcSheetInfo initialSelection = SelectedPanel;
                        UcSheetInfo unusedStartupSheet = CamSheetsCount == 1 && !camWorkspaceChanged &&
                            !camCanvas.DataModel.UndoRedoBuffer.Dirty && camCanvas.PartsCollection.Count == 0 &&
                            camCanvas.DataModel.DrawingObjects.Count == 0 ? initialSelection : null;
                        method_316(CommonEnums.eApplicationMode.CAM);
                        await OpenNestingSheets([sheet], camCanvas.ConfigurationSettings.MaterialThicknessId, [], unusedStartupSheet);
                        if (SelectedPanel != initialSelection)
                        {
                            startupNestingPath = path;
                        }

                        UpdateDocumentTitle();
                        method_17();
                        break;
                    }
            }
        }

        private void method_11()
        {
            try
            {
                DataSet dataSet = new MaterialMaster().FetchByMaterialID(camCanvas.ConfigurationSettings.MaterialId);
                if (dataSet.Tables[0].Rows.Count == 0)
                {
                    return;
                }
                string string_ = Convert.ToString(dataSet.Tables[0].Rows[0]["MaterialName"]);
                DataSet dataSet2 = new MaterialThickness().FetchByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId);
                if (dataSet2.Tables[0].Rows.Count == 0)
                {
                    return;
                }
                string string_2 = dataSet2.Tables[0].Rows[0]["Thickness"].ToString();
                DataSet dataSet3 = new MaterialType().FetchByMaterialTypeID(camCanvas.ConfigurationSettings.MaterialTypeId);
                if (dataSet3.Tables[0].Rows.Count != 0)
                {
                    string string_3 = Convert.ToString(dataSet3.Tables[0].Rows[0]["MaterialTypeName"]);
                    DataSet dataSet4 = new MachineMaster().FetchByMachineID(camCanvas.ConfigurationSettings.MachineId);
                    if (dataSet4.Tables[0].Rows.Count != 0)
                    {
                        string string_4 = dataSet4.Tables[0].Rows[0]["MachineType"].ToString();
                        method_182(string_4, string_, string_3, string_2);
                    }
                }
            }
            catch
            {
                CamJobSummary = string.Empty;
                SheetInfoToopTip = string.Empty;
            }
        }

        private void method_13(object sender, EventArgs e)
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    double double_3 = Math.Round(cadCanvasDx.CurrentCanvas.MousePoint.X, 3);
                    double double_4 = Math.Round(cadCanvasDx.CurrentCanvas.MousePoint.Y, 3);
                    method_14(double_3, double_4, cadCanvas.ConfigurationSettings.MeasurementUnit);
                    if (hruler.IsEffectivelyVisible)
                    {
                        hruler.InvalidateVisual();
                    }
                    if (vruler.IsEffectivelyVisible)
                    {
                        vruler.InvalidateVisual();
                    }
                }, DispatcherPriority.Input);
            }
            else
            {
                double double_ = Math.Round(camCanvasDx.MousePoint.X - camCanvasDx.SheetOriginPointOffset.X, 3);
                double double_2 = Math.Round(camCanvasDx.MousePoint.Y - camCanvasDx.SheetOriginPointOffset.Y, 3);
                method_14(double_, double_2, camCanvas.ConfigurationSettings.MeasurementUnit);
            }
        }

        private void method_14(double double_5, double double_6, CommonEnums.eMeasurementUnit eMeasurementUnit_1)
        {
            drawingStatusBar.SetCoordinates(double_5.ToString("0.###", CultureInfo.CurrentUICulture), double_6.ToString("0.###", CultureInfo.CurrentUICulture), eMeasurementUnit_1 == CommonEnums.eMeasurementUnit.INCH ? "in" : "mm");
        }

        private void RefreshCadRulers()
        {
            if (!hruler.IsEffectivelyVisible)
            {
                return;
            }
            hruler.InvalidateVisual();
            vruler.InvalidateVisual();
        }

        private void method_17()
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                if (cadCanvasDx.CanvasD2D.CanvasRenderTarget != null)
                {
                    cadCanvasDx.FitToWindow(cadCanvas.GetObjectsForFitToWindow());
                    cadCanvasDx.DoInvalidate();
                }
            }
            else if (camCanvasDx.CanvasD2D.CanvasRenderTarget != null)
            {
                camCanvasDx.FitToWindow(new RectangleF(0.0, 0.0, camCanvas.Width, camCanvas.Height));
                camCanvasDx.DoInvalidate();
            }
        }

        private void stbtnFitToWindow_Click(object sender, RoutedEventArgs e)
        {
            method_17();
        }

        private void stbtnZoomWindow_Click(object sender, RoutedEventArgs e)
        {
            ZoomWindowCommand icommand_ = new();
            method_1(icommand_);
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
            }
        }

        private void HandleWorkspaceKeyDown(object sender, Avalonia.Input.KeyEventArgs e)
        {
            if (cadCanvas?.CancellationToken.CanBeCanceled == true)
            {
                if (e.Key == DrawingKey.Escape)
                {
                    cadCanvasDx.ProgressOverlay.Cancel();
                }

                if (e.Key == DrawingKey.Escape || e.KeyModifiers.HasFlag(DrawingModifiers.Control))
                {
                    e.Handled = true;
                }

                return;
            }
            if (!workspace.IsEnabled)
            {
                return;
            }

            if (e.Key == DrawingKey.Escape)
            {
                DismissDrawingOverlays();
                e.Handled = CurrentAppMode == CommonEnums.eApplicationMode.CAD
                    ? cadCanvas.HandleDrawingKeyDown(DrawingKey.Escape, DrawingModifiers.None)
                    : camCanvas.HandleDrawingKeyDown(DrawingKey.Escape, DrawingModifiers.None);
                UpdateCommandCancellation();
                return;
            }

            bool drawingHasFocus = DrawingHasFocus(e.Source);
            if (drawingHasFocus)
            {
                (CurrentAppMode == CommonEnums.eApplicationMode.CAD ? cadCanvasDx.CanvasD2D : camCanvasDx.CanvasD2D)
                    .InputModifiers = e.KeyModifiers;
            }

            bool isWindowShortcut = e.KeyModifiers.HasFlag(DrawingModifiers.Control)
                || e.Key == DrawingKey.F4;
            if (!drawingHasFocus && !isWindowShortcut)
            {
                return;
            }

            if (camWorkspacePanel?.IsKeyboardFocusWithin == true)
            {
                return;
            }
            if (sideTools?.LeftCamAngle.IsKeyboardFocusWithin == true || topTools?.txtMicroJointLenght.IsKeyboardFocusWithin == true)
            {
                return;
            }
            if (IsPipeWorkspaceSelected)
            {
                return;
            }
            if (!drawingHasFocus && (e.Source is TextBox
                || e.Source is not Visual source || TopLevel.GetTopLevel(source) != TopLevel.GetTopLevel(this)))
            {
                return;
            }

            if (e.Key == DrawingKey.Z && e.KeyModifiers == DrawingModifiers.Control)
            {
                method_164();
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.Z)
            {
                if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
                {
                    if (cadCanvas.CurrentCommand is ZoomCommand)
                    {
                        method_1(new SelectCommand());
                    }
                    else
                    {
                        method_1(new ZoomCommand());
                    }
                }
                else if (camCanvas.CurrentCommand is ZoomCommand)
                {
                    method_1(new SelectCommand());
                }
                else
                {
                    method_1(new ZoomCommand());
                }
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.U && e.KeyModifiers == DrawingModifiers.Control)
            {
                method_164();
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.Y && e.KeyModifiers == DrawingModifiers.Control)
            {
                method_165();
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.R && e.KeyModifiers == DrawingModifiers.Control)
            {
                method_165();
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.F4)
            {
                btnShapeProperty_Click(this, null);
            }
            else if (e.Key == DrawingKey.N && e.KeyModifiers == DrawingModifiers.Control)
            {
                qabtnNew_Click(this, null);
            }
            else if (e.Key == DrawingKey.O && e.KeyModifiers == DrawingModifiers.Control)
            {
                qabtnOpen_Click(this, null);
            }
            else if (e.Key == DrawingKey.P && e.KeyModifiers == (DrawingModifiers.Control | DrawingModifiers.Shift))
            {
                qabtnPrint_Click(this, null);
            }
            else if (e.Key == DrawingKey.S && e.KeyModifiers == DrawingModifiers.Control)
            {
                qabtnSave_Click(this, null);
            }
            else if (e.Key == DrawingKey.S && e.KeyModifiers == (DrawingModifiers.Control | DrawingModifiers.Shift))
            {
                qabtnSaveAs_Click(this, null);
            }
            if (e.Key == DrawingKey.Enter)
            {
                e.Handled = false;
            }
            if (!e.Handled && drawingHasFocus && CurrentAppMode == CommonEnums.eApplicationMode.CAD
                && ucDrawingInputControlBase_0 != null && LeaveToDrawingEditor(e.Key))
            {
                return;
            }
            if (!e.Handled && drawingHasFocus)
            {
                if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
                {
                    e.Handled = cadCanvas.HandleDrawingKeyDown(e.Key, e.KeyModifiers);
                    if (e.Key == DrawingKey.Escape || e.Key == DrawingKey.Delete || (e.Key == DrawingKey.A && e.KeyModifiers == DrawingModifiers.Control))
                    {
                        method_304();
                    }
                    method_286(cadCanvas.CurrentCommand);
                    UpdateInteractionModes();
                }
                else
                {
                    e.Handled = camCanvas.HandleDrawingKeyDown(e.Key, e.KeyModifiers);
                    UpdateInteractionModes();
                }
                if (e.Key == DrawingKey.Escape)
                {
                    method_3();
                }

                if (e.Key == DrawingKey.Enter)
                {
                    e.Handled = true;
                }
            }
            if (e.Key == DrawingKey.PageUp && e.KeyModifiers == DrawingModifiers.Control)
            {
                topTools.btnTestSimulation.IsVisible = true;
            }
            else if (e.Key == DrawingKey.PageDown && e.KeyModifiers == DrawingModifiers.Control)
            {
                topTools.btnTestSimulation.IsVisible = false;
            }
        }

        private void DismissDrawingOverlays()
        {
            method_3();
            canvasContextMenu?.Close();
        }

        private bool DrawingHasFocus(object source) =>
            source is Visual visual &&
            (cadCanvasDx.IsVisualAncestorOf(visual) || camCanvasDx.IsVisualAncestorOf(visual)
             || visual == cadCanvasDx || visual == camCanvasDx);

        private static bool LeaveToDrawingEditor(DrawingKey key) => key is not
            (DrawingKey.F10 or DrawingKey.Enter or DrawingKey.Escape or DrawingKey.F8 or DrawingKey.F9
            or DrawingKey.LeftShift or DrawingKey.RightShift);

        private void HandleWorkspaceKeyUp(object sender, Avalonia.Input.KeyEventArgs e)
        {
            if (!workspace.IsEnabled)
            {
                return;
            }

            if (DrawingHasFocus(e.Source))
            {
                (CurrentAppMode == CommonEnums.eApplicationMode.CAD ? cadCanvasDx.CanvasD2D : camCanvasDx.CanvasD2D)
                    .InputModifiers = e.KeyModifiers;
                (CurrentAppMode == CommonEnums.eApplicationMode.CAD ? (CommonCanvas)cadCanvas : camCanvas)
                    .HandleDrawingKeyUp(e.Key);
                UpdateInteractionModes();
            }
        }

        private void method_24()
        {
            method_25();
            RefreshCadRulers();
        }

        private void method_25()
        {
            CommonEnums.RulerStyle rulerStyle = cadCanvas.ConfigurationSettings.RulerStyle;
            drawingSurface.SetRulerSize(method_28(rulerStyle));
            hruler.SetFontSize(rulerStyle);
            vruler.SetFontSize(rulerStyle);
        }

        private void method_27()
        {
            if (cadCanvas.SetDrawingInputControl == null)
            {
                CadCanvas wPFCadCanvas = cadCanvas;
                wPFCadCanvas.SetDrawingInputControl = (CommonCanvas.DelegateSetDrawingInputControl)Delegate.Combine(wPFCadCanvas.SetDrawingInputControl, new CommonCanvas.DelegateSetDrawingInputControl(method_280));
            }
            if (cadCanvas.SetOtherInputControl == null)
            {
                CadCanvas wPFCadCanvas2 = cadCanvas;
                wPFCadCanvas2.SetOtherInputControl = (CommonCanvas.DelegateSetOtherInputControl)Delegate.Combine(wPFCadCanvas2.SetOtherInputControl, new CommonCanvas.DelegateSetOtherInputControl(method_279));
            }
            if (cadCanvas.GetDrawingInputControl == null)
            {
                CadCanvas wPFCadCanvas3 = cadCanvas;
                wPFCadCanvas3.GetDrawingInputControl = (CommonCanvas.DelegateGetDrawingInputControl)Delegate.Combine(wPFCadCanvas3.GetDrawingInputControl, new CommonCanvas.DelegateGetDrawingInputControl(method_282));
            }
            if (cadCanvas.ShowDrawingInputControl == null)
            {
                CadCanvas wPFCadCanvas4 = cadCanvas;
                wPFCadCanvas4.ShowDrawingInputControl = (CommonCanvas.DelegateShowDrawingInputControl)Delegate.Combine(wPFCadCanvas4.ShowDrawingInputControl, new CommonCanvas.DelegateShowDrawingInputControl(method_284));
            }
            if (cadCanvas.HideDrawingInputControl == null)
            {
                CadCanvas wPFCadCanvas5 = cadCanvas;
                wPFCadCanvas5.HideDrawingInputControl = (CommonCanvas.DelegateHideDrawingInputControl)Delegate.Combine(wPFCadCanvas5.HideDrawingInputControl, new CommonCanvas.DelegateHideDrawingInputControl(method_285));
            }
        }

        private double method_28(CommonEnums.RulerStyle rulerStyle_0)
        {
            return rulerStyle_0 switch
            {
                CommonEnums.RulerStyle.Thin => 30.0,
                CommonEnums.RulerStyle.Thick => 50.0,
                _ => 50.0,
            };
        }

        private void method_29()
        {
            cadCanvas.SetCommand(new NoneCommand());
            cadCanvas.OperationStatus = UpdateStatusMessage;
            camCanvas.OperationStatus = UpdateStatusMessage;
            if (pnlMultiSheet.Children.Count == 0)
            {
                Configuration configuration = Configuration.GetConfiguration();
                SheetDimensions size_ = new(configuration.SheetWidth, configuration.SheetHeight);
                UcSheetInfo ucSheetInfo = method_72(size_);
                ucSheetInfo.IsSelected = true;
                SelectedPanel = ucSheetInfo;
                method_77(ucSheetInfo);
            }
        }

        private void btnLine_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Line, topTools.btnLine);
        }

        private void btnRectangle_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Rectangle, topTools.btnRectangle);
        }

        private void btnCircle_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Circle, topTools.btnCircle);
        }

        private void btnArc_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Arc, topTools.btnArc);
        }

        private void btnArc2_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Arc2, topTools.btnArc2);
        }

        private void btnArc3_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Arc3, topTools.btnArc3);
        }

        private void btnPolygon_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Polygon, topTools.btnPolygon);
        }

        private void btnPoint_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Point, topTools.btnPoint);
        }

        private void btnEllipse_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Ellipse, topTools.btnEllipse);
        }

        private void btnOval_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Oval, topTools.btnOval);
        }

        private void btnRadiusSlot_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.RadiusSlot, topTools.btnRadiusSlot);
        }

        private void method_32(CommonEnums.eShape eShape_0, CommandToolButton button)
        {
            method_311(button);
            method_280(eShape_0, CommonEnums.eCommandType.Draw);
            method_2(new DrawCommand(ucDrawingInputControlBase_0), eShape_0);
            cadCanvas.SetCurrentCommandPostfixResourceKey(button.HeaderResourceKey);
        }

        private void qabtnSelectShape_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnSelectShape);
            method_1(new SelectCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSelectShape.HeaderResourceKey);
        }

        private void qabtnCopyShape_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnCopyShape);
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                method_279(CommonEnums.eCommandType.Copy);
                method_1(new MoveCommand(CommonEnums.eCommandType.Copy, ucDrawingInputControlBase_0));
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnCopyShape.HeaderResourceKey);
            }
            else
            {
                MoveCommand moveCommand = new(CommonEnums.eCommandType.Copy);
                moveCommand.OnManualNestingPartCopied += method_87;
                method_1(moveCommand);
            }
        }

        private void qabtnDeleteShape_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnDeleteShape);
            method_1(new DeleteCommand(camCanvas_OnManualNestingPartRemoved));
            CurrentCommand.Execute();
            method_161();
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnDeleteShape.HeaderResourceKey);
                method_304();
            }
        }

        private void btnText_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnText);
            method_1(new TextCommand(TextCommand.TextToolsCommandType.TextTool));
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnText.HeaderResourceKey);
        }

        private void btnTextVector_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnTextVector);
            method_1(new TextToVectorCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnTextVector.HeaderResourceKey);
        }

        private void btnConvertToArcs_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnConvertToArcs);
            ConvertToArcsCommand convertToArcsCommandV = new(cadCanvas.ConfigurationSettings.ConvertToArcsTolerance, ibusyIndicator_0);
            method_1(convertToArcsCommandV);
            convertToArcsCommandV.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnConvertToArcs.HeaderResourceKey);
        }

        private void btnTrimExtended_Click(object sender, RoutedEventArgs e)
        {
            method_1(new TrimExtendCommand());
            camCanvas.SetCurrentOperationStatus(CommonEnums.eOperationStatus.TrimExtendStarted);
        }

        private void btnTrim_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnTrim);
            method_1(new TrimCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnTrim.HeaderResourceKey);
        }

        private void btnExtended_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnExtended);
            method_1(new ExtendCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnExtended.HeaderResourceKey);
        }

        private void btnScale_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnScale);
            method_1(new ScaleCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnScale.HeaderResourceKey);
        }

        private void btnChamferLines_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnChamferLines);
            method_1(new ChamferLinesCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnChamferLines.HeaderResourceKey);
        }

        private void btnStepLines_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnStepLines);
            method_1(new StepLinesCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnStepLines.HeaderResourceKey);
        }

        private void btnRoundCornerLines_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnRoundCornerLines);
            method_1(new RoundCornerCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnRoundCornerLines.HeaderResourceKey);
        }

        private void btnExplode_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnExplode);
            method_1(new ExplodeCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnExplode.HeaderResourceKey);
        }

        private void btnJoin_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnJoin);
            method_1(new JoinCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnJoin.HeaderResourceKey);
        }

        private void qabtnRotateWithAngleCAD_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnRotateWithAngleCAD);
            UcRotateInputControl input = new();
            RotateCadCommand command = new(input);
            if (cadCanvas.PresentPropertyGrid != null)
            {
                input.UseTouchAngleInput(async () =>
                {
                    if (!await command.EnterAngleAsync())
                    {
                        return;
                    }

                    method_3();
                    method_286(cadCanvas.CurrentCommand);
                    cadCanvas.ClearStatusBarMessage();
                });
            }

            ucDrawingInputControlBase_0 = input;
            method_281();
            method_1(command);
            CurrentCommand.Execute();
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnRotateWithAngleCAD.HeaderResourceKey);
            }
        }

        private void btnOffsetShape_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnOffsetShape);
            method_1(new OffsetCadCommand());
            cadCanvas.CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnOffsetShape.HeaderResourceKey);
        }

        private async void btnCheckShape_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnCheckShape);
            if (cadCanvas.DataModel.ActiveDrawingObjects.Count == 0)
            {
                string message = CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE");
                string title = CommonFunction.GetUIMessage("SELECT_SHAPE");
                if (OwnerWindow is { } owner)
                {
                    DialogHelper.ShowMessage(owner, message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else
                {
                    await ShowWorkspaceMessage(message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }

                method_161();
            }
            else
            {
                await ExamineContours();
                cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnCheckShape.HeaderResourceKey);
            }
        }

        private ContourErrorTool focusedContourIssue;

        private void FocusContourIssue(int direction)
        {
            HashSet<IDrawObject> drawing = new(cadCanvas.DataModel.ActiveDrawingObjects);
            ContourErrorTool[] issues = cadCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>()
                .Where(issue => (issue.InspectedSources ?? issue.ErrorParameter.ErrorDrawingObjects).Any(drawing.Contains))
                .OrderBy(issue => issue.GetRectangle().X).ThenBy(issue => issue.GetRectangle().Y)
                .ThenBy(issue => issue.ErrorToolType).ToArray();
            if (issues.Length == 0)
            {
                cadCanvas.SetStatusBarMessage(LocalizedText.Get("ContourCheck.NoIssues"));
                return;
            }

            int current = Array.IndexOf(issues, focusedContourIssue);
            int index = current < 0 ? (direction > 0 ? 0 : issues.Length - 1) : (current + direction + issues.Length) % issues.Length;
            focusedContourIssue = issues[index];
            RectangleF bounds = focusedContourIssue.GetRectangle();
            cadCanvasDx.FitToWindow(bounds);
            cadCanvas.DoInvalidate();
            string unit = cadCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? "in" : "mm";
            string issue = focusedContourIssue switch
            {
                ConnectionErrorTool { ConnectionErrorParameter.GapDistance: double gap } =>
                    string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("ContourCheck.Gap"), gap, unit),
                ConnectionErrorTool => LocalizedText.Get("ContourCheck.OpenEndpoint"),
                OverlapErrorTool { HasCoincidentEdges: true } => LocalizedText.Get("ContourCheck.Duplicate"),
                OverlapErrorTool => LocalizedText.Get("ContourCheck.Overlap"),
                _ when focusedContourIssue.ErrorToolType == ErrorToolType.Intersection => LocalizedText.Get("ContourCheck.Intersection"),
                _ => LocalizedText.Get("ContourCheck.Nesting")
            };
            UnitPoint location = focusedContourIssue switch
            {
                ConnectionErrorTool endpoint => endpoint.ConnectionErrorParameter.TargetPoint,
                OverlapErrorTool overlap => overlap.OverlapErrorParameter.OverlappingPoint,
                _ => new UnitPoint(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2)
            };
            IEnumerable<string> layers = (focusedContourIssue.InspectedSources ?? focusedContourIssue.ErrorParameter.ErrorDrawingObjects)
                .Select(shape => shape.DxfLayerName).Where(layer => !string.IsNullOrEmpty(layer)).Distinct(StringComparer.OrdinalIgnoreCase);
            string source = string.Join(", ", layers);
            string status = string.Format(CultureInfo.CurrentCulture, "{0}/{1} {2} · X {3:G6} Y {4:G6} {5}",
                index + 1, issues.Length, issue, location.XWhole, location.YWhole, unit);
            cadCanvas.SetStatusBarMessage(string.IsNullOrEmpty(source) ? status : status + " · " + source);
        }

        private async void btnCorrectContour_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnCorrectContour);
            CorrectContourCommand correctContourCommand = new(ibusyIndicator_0);
            correctContourCommand.Tolerance = cadCanvas.ConfigurationSettings.ReduceNodesTolerance;
            CorrectContourCommand correctContourCommand2 = correctContourCommand;
            TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
            method_326();
            nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
            nestingTaskContext_0.NestingProgressChanged += (double double_5, string string_1, string string_2) =>
            {
                if (!string.IsNullOrEmpty(string_1))
                {
                    ibusyIndicator_0.SetMessage(string_1);
                }
                if (!string.IsNullOrEmpty(string_2))
                {
                    ibusyIndicator_0.SetTitle(string_2);
                }
            };
            nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
            {
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    ibusyIndicator_0.IsBusy = false;
                });
            };
            nestingTaskContext_0.NestingCancelled += () =>
            {
                ibusyIndicator_0.IsBusy = false;
                cadCanvas.EnableMouseMove();
                method_59(CommonFunction.GetUIMessage("OperationCancelled"));
            };
            nestingTaskContext_0.NestingErrorOccured += (Exception exception_0) =>
            {
                ibusyIndicator_0.IsBusy = false;
                cadCanvas.EnableMouseMove();
                method_59(CommonFunction.GetUIMessage("OperationCancelled"));
                if (exception_0 != null)
                {
                    ExceptionHelper.LogError(exception_0);
                }
            };
            correctContourCommand2.CorrectContourTaskContext = nestingTaskContext_0;
            method_1(correctContourCommand2);
            if (!(cadCanvas.CurrentCommand is CorrectContourCommand))
            {
                return;
            }
            correctContourCommand2.CalculateContoursAndNodes();
            ReduceNodesInputParam reduceNodesInputParam = new();
            reduceNodesInputParam.NodesCount = correctContourCommand2.NodesCount;
            reduceNodesInputParam.ContoursCount = correctContourCommand2.ContourCount;
            reduceNodesInputParam.Tolerance = correctContourCommand2.Tolerance;
            if (!await cadCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.ReduceNodes, reduceNodesInputParam, useApplyButton: true))
            {
                cadCanvas.SetCommand(new SelectCommand());
                correctContourCommand2.ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
                return;
            }
            cadCanvas.ConfigurationSettings.ReduceNodesTolerance = reduceNodesInputParam.Tolerance;
            Configuration.Save(cadCanvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            correctContourCommand2.Tolerance = reduceNodesInputParam.Tolerance;
            correctContourCommand2.ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            ibusyIndicator_0.OnCancel -= ibusyIndicator_0_OnCancel;
            ibusyIndicator_0.OnCancel += ibusyIndicator_0_OnCancel;
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnCorrectContour.HeaderResourceKey);
        }

        private void ibusyIndicator_0_OnCancel(object sender, EventArgs e)
        {
            if (nestingTaskContext_0 != null)
            {
                nestingTaskContext_0.CancelTask();
            }
        }

        private void ibusyIndicator_1_OnCancel(object sender, EventArgs e)
        {
            if (nestingTaskContext_0 != null)
            {
                nestingTaskContext_0.CancelTask();
            }
        }

        private async Task ExamineContours()
        {
            cadCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("DETECT_ERROR_FIX_ERROR"));
            DetectErrorInputParam modifiedData = new() { Tolerance = camCanvas.ConfigurationSettings.ToleranceValue };
            DetectErrorInput input = new(modifiedData);
            Action<string, string, MessageBoxIcon> presentResult = null;
            if (OwnerWindow is { } owner)
            {
                FrmDetectErrorDialog dialog = new(input, modifiedData);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
            }
            else
            {
                input.UseTouchLayout();
                await ShowWorkspaceDialog(input, input.Title, handler => input.Finished += handler,
                    input.FocusTolerance, width: 450, compact: true);
                presentResult = PresentWorkspaceCommandMessage;
            }
            if (!input.IsOkClicked)
            {
                return;
            }

            CommandEnums.ErrorDisplayCommandType commandType = input.CommandType;
            if (commandType == CommandEnums.ErrorDisplayCommandType.Fix && cadCanvas.DataModel.SelectedCount == 0)
            {
                string message = CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE");
                string title = CommonFunction.GetUIMessage("SELECT_SHAPE");
                if (OwnerWindow is { } window)
                {
                    DialogHelper.ShowMessage(window, message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else
                {
                    await ShowWorkspaceMessage(message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }

                return;
            }
            camCanvas.ConfigurationSettings.ToleranceValue = modifiedData.Tolerance;
            Configuration.Save(cadCanvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            switch (commandType)
            {
                case CommandEnums.ErrorDisplayCommandType.Detect:
                    {
                        TaskScheduler taskScheduler_2 = TaskScheduler.FromCurrentSynchronizationContext();
                        method_326();
                        nestingTaskContext_0 = new NestingTaskContext(taskScheduler_2);
                        nestingTaskContext_0.NestingProgressChanged += (double double_5, string string_1, string string_2) =>
                        {
                            ibusyIndicator_0.SetProgress((int)double_5);
                            if (!string.IsNullOrEmpty(string_1))
                            {
                                ibusyIndicator_0.SetMessage(string_1);
                            }
                            if (!string.IsNullOrEmpty(string_2))
                            {
                                ibusyIndicator_0.SetTitle(string_2);
                            }
                        };
                        nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
                        {
                            Dispatcher.UIThread.EnsureUIThread(() =>
                            {
                                ibusyIndicator_0.IsBusy = false;
                            });
                        };
                        nestingTaskContext_0.NestingCancelled += () =>
                        {
                            ibusyIndicator_0.IsBusy = false;
                            cadCanvas.EnableMouseMove();
                            method_59(CommonFunction.GetUIMessage("OperationCancelled"));
                        };
                        nestingTaskContext_0.NestingErrorOccured += (Exception exception_0) =>
                        {
                            ibusyIndicator_0.IsBusy = false;
                            cadCanvas.EnableMouseMove();
                            method_59(CommonFunction.GetUIMessage("OperationCancelled"));
                            if (exception_0 != null)
                            {
                                ExceptionHelper.LogError(exception_0);
                            }
                        };
                        ibusyIndicator_0.OnCancel -= ibusyIndicator_0_OnCancel;
                        ibusyIndicator_0.OnCancel += ibusyIndicator_0_OnCancel;
                        DetectErrorCommand detectErrorCommand = new(modifiedData.Tolerance, ibusyIndicator_0);
                        detectErrorCommand.ErrorDisplayTaskContext = nestingTaskContext_0;
                        detectErrorCommand.PresentResult = presentResult;
                        DetectErrorCommand icommand_2 = detectErrorCommand;
                        method_1(icommand_2);
                        CurrentCommand.Execute();
                        break;
                    }
                case CommandEnums.ErrorDisplayCommandType.Fix:
                    {
                        TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
                        method_326();
                        nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
                        nestingTaskContext_0.NestingProgressChanged += (double double_5, string string_1, string string_2) =>
                        {
                            ibusyIndicator_0.SetProgress((int)double_5);
                            if (!string.IsNullOrEmpty(string_1))
                            {
                                ibusyIndicator_0.SetMessage(string_1);
                            }
                            if (!string.IsNullOrEmpty(string_2))
                            {
                                ibusyIndicator_0.SetTitle(string_2);
                            }
                        };
                        nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
                        {
                            Dispatcher.UIThread.EnsureUIThread(() =>
                            {
                                ibusyIndicator_0.IsBusy = false;
                            });
                        };
                        nestingTaskContext_0.NestingCancelled += () =>
                        {
                            ibusyIndicator_0.IsBusy = false;
                            cadCanvas.EnableMouseMove();
                            method_59(CommonFunction.GetUIMessage("OperationCancelled"));
                        };
                        nestingTaskContext_0.NestingErrorOccured += (Exception exception_0) =>
                        {
                            ibusyIndicator_0.IsBusy = false;
                            cadCanvas.EnableMouseMove();
                            method_59(CommonFunction.GetUIMessage("OperationCancelled"));
                            if (exception_0 != null)
                            {
                                ExceptionHelper.LogError(exception_0);
                            }
                        };
                        ibusyIndicator_0.OnCancel -= ibusyIndicator_0_OnCancel;
                        ibusyIndicator_0.OnCancel += ibusyIndicator_0_OnCancel;
                        FixErrorCommand fixErrorCommand = new(modifiedData.Tolerance, ibusyIndicator_0);
                        fixErrorCommand.ErrorDisplayTaskContext = nestingTaskContext_0;
                        fixErrorCommand.PresentResult = presentResult;
                        fixErrorCommand.ConfirmRepair = async text =>
                        {
                            string title = CommonFunction.GetUIMessage("FIX_ERROR");
                            MessageBoxResult answer = OwnerWindow is { } ownerWindow
                                ? await DialogHelper.ShowOwnedMessageAsync(ownerWindow, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                                : await ShowWorkspaceMessage(text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            return answer == MessageBoxResult.Yes;
                        };
                        FixErrorCommand icommand_ = fixErrorCommand;
                        method_1(icommand_);
                        CurrentCommand.Execute();
                        break;
                    }
            }
        }

        private void btnMarking_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnMarking);
            method_1(new MarkCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnMarking.HeaderResourceKey);
        }

        private void btnOpenShape_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnOpenShape);
            method_1(new OpenShapeCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnOpenShape.HeaderResourceKey);
        }

        private void qabtnSmartDimension_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnSmartDimension);
            method_1(new SmartDimensionCommand());
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSmartDimension.HeaderResourceKey);
            }
        }

        private void qabtnLinearDimension_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnSmartDimension);
            method_1(new LinearDimensionCommand());
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSmartDimension.HeaderResourceKey);
            }
        }

        private void qabtnHDimension_Click(object sender, RoutedEventArgs e)
        {
            DimensionCommand dimensionCommand = new(CommandEnums.CommandType.DimensionHorizontal);
            method_1(dimensionCommand);
            dimensionCommand.SetCurrentCommandStatusInitially();
        }

        private void qabtnVDimension_Click(object sender, RoutedEventArgs e)
        {
            DimensionCommand dimensionCommand = new(CommandEnums.CommandType.DimensionVertical);
            method_1(dimensionCommand);
            dimensionCommand.SetCurrentCommandStatusInitially();
        }

        private void qabtnAlignedDimension_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnAlignedDimension);
            method_1(new AlignDimensionCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnAlignedDimension.HeaderResourceKey);
        }

        private void qabtnAngularDimension_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnAngularDimension);
            method_1(new AngularDimensionCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnAngularDimension.HeaderResourceKey);
        }

        private void qabtnDiameterDimension_Click(object sender, RoutedEventArgs e)
        {
            DimensionCommand dimensionCommand = new(CommandEnums.CommandType.DimensionDiameter);
            method_1(dimensionCommand);
            dimensionCommand.SetCurrentCommandStatusInitially();
        }

        private void btnShapeDimension_Click(object sender, RoutedEventArgs e)
        {
            method_1(new ShapeDimensionCommand());
            cadCanvas.CurrentCommand.Execute();
        }

        private void qabtnMoveShape_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnMoveShape);
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                method_279(CommonEnums.eCommandType.Move);
                method_1(new MoveCommand(CommonEnums.eCommandType.Move, ucDrawingInputControlBase_0));
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnMoveShape.HeaderResourceKey);
            }
            else
            {
                method_1(new MoveCommand(CommonEnums.eCommandType.Move));
            }
        }

        private void InitializeRibbon()
        {
            ribbonMain1 = new MainWindowRibbon(() => btnAbout_Click(this, null));
            sideTools.UpdateRequested += (_, _) => _ = OpenUpdates();
            sideTools.ReportErrorRequested += (_, _) => ribbonMain1.OpenReportError();
            sideTools.AboutRequested += (_, _) => btnAbout_Click(this, null);
            ribbonMain1.UpdateRequested += (_, _) => _ = OpenUpdates();
            sideTools.ThemeSelected += ThemeMenu_Click;
            ribbonMain1.SelectedTabChanged += ribbonMain1_SelectedTabChanged;
            ribbonMain1.VisibilityChanged += (_, _) => UpdateTopCommandBarVisibility();
            ribbonMain1.ThemeSelected += ThemeMenu_Click;
            RefreshRibbonResources();
            workspace.RibbonHost.Child = ribbonMain1;
            TryInitializeUpdateClient();
        }

        private void TryInitializeUpdateClient()
        {
            try
            {
                updateClient = UpdateClient.CreateDefault();
                Dispatcher.UIThread.Post(() => _ = CheckForUpdatesSilently(), DispatcherPriority.Background);
            }
            catch (Exception error)
            {
                CommonHelpers.ExceptionHelper.LogError(error);
            }
        }

        private async Task CheckForUpdatesSilently()
        {
            if (updateClient == null || string.IsNullOrWhiteSpace(UpdateClient.GetCurrentTarget()))
            {
                return;
            }

            updateCancellation?.Cancel();
            updateCancellation = new CancellationTokenSource();
            try
            {
                availableUpdate = await updateClient.CheckAsync(ProductIdentity.Version, UpdateClient.GetCurrentTarget(),
                    cancellationToken: updateCancellation.Token).ConfigureAwait(true);
                ribbonMain1?.SetUpdateAvailable(availableUpdate != null);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                if (error is HttpRequestException { StatusCode: HttpStatusCode.NotFound })
                {
                    ribbonMain1?.SetUpdateAvailable(false);
                }
                else
                {
                    CommonHelpers.ExceptionHelper.LogError(error);
                }
            }
        }

        private async Task OpenUpdates()
        {
            if (updateClient == null)
            {
                TryInitializeUpdateClient();
            }

            if (updateClient == null)
            {
                return;
            }

            string target = UpdateClient.GetCurrentTarget();
            if (string.IsNullOrWhiteSpace(target))
            {
                DialogHelper.ShowMessage(OwnerWindow, LocalizedText.Get("Wpf.update.UnsupportedPlatform"), ProductIdentity.Name,
                    MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            if (OwnerWindow is { } owner)
            {
                UpdateWindow dialog = new(updateClient, target, availableUpdate);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
            }
            else
            {
                UpdateContent content = new(updateClient, target, availableUpdate);
                content.Classes.Add("touch");
                await ShowWorkspaceDialog(content, content.Title, handler => content.Finished += handler,
                    content.FocusCheckButton, width: 720);
            }
        }

        private bool IsPipeWorkspaceSelected => ribbonMain1?.IsPipeSelected == true;

        private void UpdateTopCommandBarVisibility() =>
            workspace.TopCommandBar.IsVisible = !ribbonMain1.IsMinimized && !IsPipeWorkspaceSelected;

        private void ribbonMain1_SelectedTabChanged(object sender, EventArgs e)
        {
            if (ribbonMain1 == null || cadCanvas == null || camCanvas == null)
            {
                return;
            }
            WorkspaceTabPreference.Save(ribbonMain1.SelectedTabIndex);
            if (cadBeforeCorrection != null && ribbonMain1.SelectedTabIndex != 0)
            {
                ribbonMain1.SelectedTabIndex = 0;
                return;
            }
            UpdateTopCommandBarVisibility();
            if (IsPipeWorkspaceSelected)
            {
                CloseCommandDrawers();
                if (pipeWorkspace == null)
                {
                    pipeWorkspace = new Pipe.PipeWorkspace(FindText("PipeCatalogTitle"))
                    {
                        TransferDevelopment = TransferPipeDevelopment,
                        PresentBranchEditor = ShowPipeBranchEditor
                    };
                    workspace.PipeHost.Child = pipeWorkspace;
                    PipeWorkspaceHeader header = new(pipeWorkspace, FindText("PipeModule"),
                        FindText("PipeCloseEditor"), FindText("PipeDraftPending"), FindText("LPB_Open"), FindText("LPB_SaveAs"));
                    pipeWorkspaceHeader = header;
                    header.SetButtonSize(commandLayout == CommandLayout.Desktop ? 32 : 44);
                    DialogHelper.ApplyThemeResources(header);
                    workspace.PipeWorkspaceHeaderHost.Child = header;
                }
                workspace.DrawingWorkspace.IsVisible = false;
                workspace.PipeWorkspacePanel.IsVisible = true;
                return;
            }
            int selectedIndex = ribbonMain1.SelectedTabIndex;
            if (selectedIndex != 0 && selectedIndex != 1)
            {
                return;
            }
            CommonEnums.eApplicationMode mode = selectedIndex == 0 ? CommonEnums.eApplicationMode.CAD : CommonEnums.eApplicationMode.CAM;
            bool modeChanged = mode != CurrentAppMode;
            bool returningFromPipe = workspace.PipeWorkspacePanel.IsVisible;
            workspace.PipeWorkspacePanel.IsVisible = false;
            if (returningFromPipe && !modeChanged)
            {
                workspace.DrawingWorkspace.IsVisible = true;
                return;
            }
            bool switchingToCam = modeChanged && mode == CommonEnums.eApplicationMode.CAM;
            ApplicationInfo.ApplicationMode = mode;
            bool resizeWasDisabled = DrawingCanvasSurface.DisableResize;
            if (switchingToCam)
            {
                DrawingCanvasSurface.DisableResize = true;
            }
            try
            {
                if (modeChanged)
                {
                    if (switchingToCam)
                    {
                        camCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(mode);
                    }
                    else
                    {
                        cadCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(mode);
                    }
                }
                ApplyRibbonMode(selectedIndex);
                workspace.DrawingWorkspace.IsVisible = true;
            }
            finally
            {
                if (switchingToCam)
                {
                    DrawingCanvasSurface.DisableResize = resizeWasDisabled;
                }
            }
            if (switchingToCam)
            {
                if (!topTools.btnBevelOperations.IsVisible)
                {
                    topTools.btnBevelOperations.Flyout.Hide();
                }
                DrawingCanvasSurface.InitializeRendering(camCanvas.DirectXCanvas.CanvasD2D);
                method_11();
            }
        }

        private void ApplyRibbonMode(int selectedIndex)
        {
            switch (selectedIndex)
            {
                case 0:
                    {
                        cadCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("IDLE_MODE"));
                        CurrentAppMode = CommonEnums.eApplicationMode.CAD;
                        drawingSurface.SetMode(cam: false);
                        UpdateBottomZoom();
                        RefreshCadRulers();
                        UpdateDocumentTitle();
                        UpdateLeftToolsForMode(isCam: false);
                        cadCanvas.SetCursorAndImage();
                        FocusDrawingInput();
                        method_100();
                        break;
                    }
                case 1:
                    {
                        camCanvas.SetStatusBarMessage(camCanvas.GetStatusBarMessage("IDLE_MODE"));
                        CurrentAppMode = CommonEnums.eApplicationMode.CAM;
                        drawingSurface.SetMode(cam: true);
                        UpdateBottomZoom();
                        if (camCanvas.DataModel.DrawingObjects.Count > 0)
                        {
                            method_134(bool_6: true);
                        }
                        else if (camCanvas.ActivePartsCollection.Count > 0)
                        {
                            method_134(bool_6: true);
                        }
                        else
                        {
                            method_134(bool_6: false);
                        }
                        UpdateDocumentTitle();
                        sideTools.qabtnRotateWithAngleCAM.IsEnabled = true;
                        sideTools.qabtnMakeGroup.IsEnabled = true;
                        sideTools.qabtnCopyAsArray.IsEnabled = true;
                        UpdateLeftToolsForMode(isCam: true);
                        camCanvas.SetCursorAndImage();
                        FocusDrawingInput();
                        method_100();
                        method_17();
                        break;
                    }
            }
        }

        private void UpdateLeftToolsForMode(bool isCam)
        {
            method_3();
            CloseCommandDrawers();
            bool pipeCam = ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam;
            sideTools.SetMode(isCam, pipeCam);
            sideTools.TouchShapeProperties.IsVisible = !isCam && cadCanvas.PresentProperties != null;
            topTools.SetMode(isCam);
            UpdateSimulationAvailability();
        }

        private enum CommandLayout { Desktop, Tablet, Phone }
        private CommandLayout commandLayout;

        private void InitializeResponsiveCommands()
        {
            sideTools.MenuOpened += (sender, _) =>
            {
                topTools.CloseMenus();
                if (ReferenceEquals(sender, sideTools.LeftRotateCam))
                {
                    sideTools.LeftCamAngle.Text = camCanvas.ConfigurationSettings.RotationAngle.ToString(CultureInfo.CurrentCulture);
                    sideTools.LeftCamAngleError.IsVisible = false;
                }
            };
            workspace.SideToolsHost.Child = sideTools;
            sideTools.RepeatedCommandHandler = TryCancelRepeatedTool;

            void BindCommand(CommandToolButton button, EventHandler<RoutedEventArgs> handler, bool closeMenus = true) =>
                sideTools.BindCommand(button, sender => handler(sender, new RoutedEventArgs()), closeMenus);

            BindCommand(sideTools.qabtnNew, qabtnNew_Click);
            BindCommand(sideTools.btnNewJob, btnNewJob_Click);
            BindCommand(sideTools.qabtnOpen, qabtnOpen_Click);
            BindCommand(sideTools.qabtnSave, qabtnSave_Click);
            BindCommand(sideTools.SendDrawingToCam, SendDrawingToCam_Click);
            BindCommand(sideTools.ExportGCode, ExportGCode_Click);
            BindCommand(sideTools.ApplyCadCorrection, async (_, _) => await FinishCadCorrection(true));
            BindCommand(sideTools.CancelCadCorrection, async (_, _) => await FinishCadCorrection(false));
            BindCommand(sideTools.qabtnSaveAs, qabtnSaveAs_Click);
            BindCommand(sideTools.qabtnPrint, qabtnPrint_Click);
            BindCommand(sideTools.qabtnUndo, qabtnUndo_Click);
            BindCommand(sideTools.qabtnRedo, qabtnRedo_Click);
            BindCommand(sideTools.qabtnSelectShape, qabtnSelectShape_Click);
            BindCommand(sideTools.qabtnMoveShape, qabtnMoveShape_Click);
            BindCommand(sideTools.qabtnCopyShape, qabtnCopyShape_Click);
            BindCommand(sideTools.qabtnDeleteShape, qabtnDeleteShape_Click);
            BindCommand(sideTools.TouchShapeProperties, btnShapeProperty_Click);
            BindCommand(sideTools.qabtnRotateWithAngleCAD, qabtnRotateWithAngleCAD_Click);
            BindCommand(sideTools.qabtnRotateWithAngleCAM, qabtnRotateWithAngleCAM_Click, closeMenus: false);
            BindCommand(sideTools.qabtnVMirrorCad, qabtnVMirrorCad_Click);
            BindCommand(sideTools.qabtnHMirror, qabtnHMirror_Click);
            BindCommand(sideTools.qabtnVMirror, qabtnVMirror_Click);
            BindCommand(sideTools.qabtnCopyAsArray, qabtnCopyAsArray_Click);
            BindCommand(sideTools.qabtnSmartDimension, qabtnSmartDimension_Click);
            BindCommand(sideTools.qabtnLinearDimension, qabtnLinearDimension_Click);
            BindCommand(sideTools.qabtnHDimension, qabtnHDimension_Click);
            BindCommand(sideTools.qabtnVDimension, qabtnVDimension_Click);
            BindCommand(sideTools.qabtnAlignedDimension, qabtnAlignedDimension_Click);
            BindCommand(sideTools.qabtnAngularDimension, qabtnAngularDimension_Click);
            BindCommand(sideTools.qabtnDiameterDimension, qabtnDiameterDimension_Click);
            BindCommand(sideTools.qabtnMark, qabtnMark_Click);
            BindCommand(sideTools.btnAddPart, btnAddPart_Click);
            BindCommand(sideTools.btnAutonestRemaningShape, btnAutonestRemaningShape_Click);
            BindCommand(sideTools.qabtnMakeGroup, qabtnMakeGroup_Click);
            BindCommand(sideTools.btnMoveOrigin, btnMoveOrigin_Click);
            BindCommand(sideTools.btnSaveSheetStock, btnSaveSheetStock_Click);
            BindCommand(sideTools.btnOpenSheetStock, btnOpenSheetStock_Click);
            BindCommand(sideTools.btnCutEdge, btnCutEdge_Click);
            BindCommand(sideTools.btnNotCutEdge, btnNotCutEdge_Click);
            BindCommand(sideTools.qabtnChangeCuttingDirection, qabtnChangeCuttingDirection_Click);
            BindCommand(sideTools.btnTextMarkCam, btnTextMarkCam_Click);
            BindCommand(sideTools.qabtnExit, qabtnExit_Click);
            sideTools.LeftCamAngle.KeyDown += (sender, args) =>
            {
                if (args.Key == DrawingKey.Enter)
                {
                    args.Handled = true;
                    qabtnRotateWithAngleCAM_Click(sender, new RoutedEventArgs());
                }
                else if (args.Key == DrawingKey.Escape)
                {
                    args.Handled = true;
                    sideTools.LeftRotateCam.Flyout.Hide();
                    sideTools.LeftRotateCam.Focus();
                }
            };
            workspace.TopCommandBar.Child = topTools;
            topTools.RepeatedCommandHandler = TryCancelRepeatedTool;
            topTools.MenuOpened += (sender, _) =>
            {
                sideTools.CloseMenus();
                if (ReferenceEquals(sender, topTools.btnBevelOperations))
                {
                    RefreshBevelCuttingSequence();
                }
            };

            void BindTopCommand(CommandToolButton button, EventHandler<RoutedEventArgs> handler) =>
                topTools.BindCommand(button, sender => handler(sender, new RoutedEventArgs()));

            BindTopCommand(topTools.btnLine, btnLine_Click);
            BindTopCommand(topTools.btnRectangle, btnRectangle_Click);
            BindTopCommand(topTools.btnCircle, btnCircle_Click);
            BindTopCommand(topTools.btnArc, btnArc_Click);
            BindTopCommand(topTools.btnArc2, btnArc2_Click);
            BindTopCommand(topTools.btnArc3, btnArc3_Click);
            BindTopCommand(topTools.btnSpline, btnSpline_Click);
            BindTopCommand(topTools.btnPolygon, btnPolygon_Click);
            BindTopCommand(topTools.btnPoint, btnPoint_Click);
            BindTopCommand(topTools.btnEllipse, btnEllipse_Click);
            BindTopCommand(topTools.btnOval, btnOval_Click);
            BindTopCommand(topTools.btnRadiusSlot, btnRadiusSlot_Click);
            BindTopCommand(topTools.btnTrim, btnTrim_Click);
            BindTopCommand(topTools.btnExtended, btnExtended_Click);
            BindTopCommand(topTools.btnOffsetShape, btnOffsetShape_Click);
            BindTopCommand(topTools.btnJoin, btnJoin_Click);
            BindTopCommand(topTools.btnScale, btnScale_Click);
            BindTopCommand(topTools.btnChamferLines, btnChamferLines_Click);
            BindTopCommand(topTools.btnStepLines, btnStepLines_Click);
            BindTopCommand(topTools.btnRoundCornerLines, btnRoundCornerLines_Click);
            BindTopCommand(topTools.btnExplode, btnExplode_Click);
            BindTopCommand(topTools.btnStandardShapeLib, btnStandardShapeLib_Click);
            BindTopCommand(topTools.btnText, btnText_Click);
            BindTopCommand(topTools.btnTextVector, btnTextVector_Click);
            BindTopCommand(topTools.btnMarking, btnMarking_Click);
            BindTopCommand(topTools.btnOpenShape, btnOpenShape_Click);
            BindTopCommand(topTools.btnCheckShape, btnCheckShape_Click);
            BindTopCommand(topTools.btnPreviousContourIssue, (_, _) => FocusContourIssue(-1));
            BindTopCommand(topTools.btnNextContourIssue, (_, _) => FocusContourIssue(1));
            BindTopCommand(topTools.btnCorrectContour, btnCorrectContour_Click);
            BindTopCommand(topTools.btnConvertToArcs, btnConvertToArcs_Click);
            BindTopCommand(topTools.TopCadSettings, method_188);
            BindTopCommand(topTools.btnTrimExtended, btnTrimExtended_Click);
            BindTopCommand(topTools.btnShapeProperty, btnShapeProperty_Click);
            BindTopCommand(topTools.btnHorizontalDimension, qabtnHDimension_Click);
            BindTopCommand(topTools.btnVerticalDimension, qabtnVDimension_Click);
            BindTopCommand(topTools.btnCADMirrorVertical, qabtnVMirror_Click);
            BindTopCommand(topTools.btnCADMirrorHorizontal, qabtnHMirror_Click);
            BindTopCommand(topTools.btnShapeDimension, btnShapeDimension_Click);
            BindTopCommand(topTools.btnAutoToolPah, btnAutoToolPah_Click);
            BindTopCommand(topTools.btnCleanToolPath, btnCleanToolPath_Click);
            BindTopCommand(topTools.btnManualCutOrer, btnManualCutOrer_Click);
            BindTopCommand(topTools.btnManualPartCutOrer, btnManualPartCutOrer_Click);
            BindTopCommand(topTools.btnModifyLeadWithDialog, btnModifyLeadWithDialog_Click);
            BindTopCommand(topTools.btnLeadSettings, btnLeadSettings_Click);
            BindTopCommand(topTools.btnRepeatOnIdenicalParts, btnRepeatOnIdenicalParts_Click);
            BindTopCommand(topTools.btnMoveLead, btnMoveLead_Click);
            BindTopCommand(topTools.btnToolPathCuttingStrategy, btnToolPathCuttingStrategy_Click);
            BindTopCommand(topTools.btnModifyLead, btnModifyLead_Click);
            BindTopCommand(topTools.btnConvertLead, btnConvertLead_Click);
            BindTopCommand(topTools.btnDeleteLead, btnDeleteLead_Click);
            BindTopCommand(topTools.btnConnectPartsAutomatically, btnConnectPartsAutomatically_Click);
            BindTopCommand(topTools.btnConnectPartsManually, btnConnectPartsManually_Click);
            BindTopCommand(topTools.btnDeleteConnectedParts, btnDeleteConnectedParts_Click);
            BindTopCommand(topTools.btnDeleteConnectedPartsAll, btnDeleteConnectedPartsAll_Click);
            BindTopCommand(topTools.btnAutoCommonCut, btnAutoCommonCut_Click);
            BindTopCommand(topTools.btnCommonCutBySelection, btnCommonCutBySelection_Click);
            BindTopCommand(topTools.btnRectangularCommonCut, btnRectangularCommonCut_Click);
            BindTopCommand(topTools.btnCommonCutExplode, btnCommonCutExplode_Click);
            BindTopCommand(topTools.btnCommonCutByPattern, btnCommonCutByPattern_Click);
            BindTopCommand(topTools.btnCommonCutByPatternPathRemove, btnCommonCutByPatternPathRemove_Click);
            BindTopCommand(topTools.btnCommonCutByPatternRemove, btnCommonCutByPatternRemove_Click);
            BindTopCommand(topTools.btnCommonCutBySelectionToolPath, btnCommonCutBySelectionToolPath_Click);
            BindTopCommand(topTools.btnCommonCut, btnCommonCut_Click);
            BindTopCommand(topTools.btnAutoCommonCutPartCutOrer, btnAutoCommonCutPartCutOrer_Click);
            BindTopCommand(topTools.btnManualCommonCutPartCutOrer, btnManualCommonCutPartCutOrer_Click);
            BindTopCommand(topTools.btnAutoRemnant, btnAutoRemnant_Click);
            BindTopCommand(topTools.btnManualRemnant, btnManualRemnant_Click);
            BindTopCommand(topTools.btnSaveRemnant, btnSaveRemnant_Click);
            BindTopCommand(topTools.btnDeleteRemnant, btnDeleteRemnant_Click);
            BindTopCommand(topTools.btnDeleteRemnantAll, btnDeleteRemnantAll_Click);
            BindTopCommand(topTools.btnMicroJoint, btnMicroJoint_Click);
            BindTopCommand(topTools.btnDeleteMicroJoint, btnDeleteMicroJoint_Click);
            BindTopCommand(topTools.btnDeleteMicroJointAll, btnDeleteMicroJointAll_Click);
            BindTopCommand(topTools.btnAutoLoop, btnAutoLoop_Click);
            BindTopCommand(topTools.btnManualLoop, btnManualLoop_Click);
            BindTopCommand(topTools.btnModifyLoop, btnModifyLoop_Click);
            BindTopCommand(topTools.btnDeleteLoop, btnDeleteLoop_Click);
            BindTopCommand(topTools.btnDeleteLoops, btnDeleteLoops_Click);
            BindTopCommand(topTools.btnBevel, btnBevel_Click);
            BindTopCommand(topTools.btnSelectBevelEdge, btnSelectBevelEdge_Click);
            BindTopCommand(topTools.btnManualCutOnlyBevelEdge, btnManualCutOnlyBevelEdge_Click);
            BindTopCommand(topTools.btnLastCutEdge, btnLastCutEdge_Click);
            BindTopCommand(topTools.btnBevelDelete, btnBevelDelete_Click);
            BindTopCommand(topTools.btnBevelPiercing, btnBevelPiercing_Click);
            BindTopCommand(topTools.btnExtendBevel, btnExtendBevel_Click);
            BindTopCommand(topTools.btnDeleteTextMark, btnDeleteTextMark_Click);
            BindTopCommand(topTools.btnSimulation, btnSimulation_Click);
            BindTopCommand(topTools.btnSimulationEssi, btnSimulationEssi_Click);
            BindTopCommand(topTools.btnStockManagment, btnStockManagment_Click);
            BindTopCommand(topTools.btnMaterialMgmt, btnMaterialMgmt_Click);
            BindTopCommand(topTools.btnCost, btnCost_Click);
            BindTopCommand(topTools.TopCamSettings, method_188);
            BindTopCommand(topTools.btnExportDirctoryBrowse, btnExportDirctoryBrowse_Click);
            BindTopCommand(topTools.btnTestSimulation, btnTestSimulation_Click);
            BindTopCommand(topTools.btnRotateShape, btnRotateShape_Click);
            BindTopCommand(topTools.btnRotateWithAngle, btnRotateWithAngle_Click);
            BindTopCommand(topTools.btnMirrorVertical, qabtnVMirror_Click);
            BindTopCommand(topTools.btnMirrorHorizontal, qabtnHMirror_Click);
            BindTopCommand(topTools.btnCopyAsArray, qabtnCopyAsArray_Click);
            BindTopCommand(topTools.btnMakeGroup, qabtnMakeGroup_Click);

            topTools.txtRotationAngle.TextInput += txtRotationAngle_PreviewTextInput;
            topTools.txtRotationAngle.LostFocus += (_, _) => txtRotationAngle_LostKeyboardFocus();
            topTools.txtMicroJointLenght.LostFocus += (_, _) => txtMicroJointLenght_LostKeyboardFocus();
            topTools.chkUseMicroJointThicknessFromDatabase.IsCheckedChanged += (sender, _) =>
                chkUseMicroJointThicknessFromDatabase_Unchecked(sender, new RoutedEventArgs());
        }

        private void ApplyResponsiveCommandLayout(double width)
        {
            if (width <= 0 || workspace == null)
            {
                return;
            }
            double phoneMaxWidth = Bounds.Height < 420 ? 640 : 690;
            CommandLayout next = width < phoneMaxWidth ? CommandLayout.Phone : width < 1220 ? CommandLayout.Tablet : CommandLayout.Desktop;
            bool desktop = next == CommandLayout.Desktop;
            bool phone = next == CommandLayout.Phone;
            sideTools.ApplyLayout(desktop, phone, width, Bounds.Height);
            topTools.ApplyLayout(desktop, phone, width, Bounds.Height);
            ribbonMain1?.SetCompact(!desktop);
            if (next == commandLayout)
            {
                return;
            }
            commandLayout = next;
            workspace.PlaceSideTools(phone);
            pipeWorkspaceHeader?.SetButtonSize(desktop ? 32 : 44);
        }

        private void CloseCommandDrawers()
        {
            topTools?.CloseMenus();
            sideTools?.CloseMenus();
        }

        private void method_44(IPartInfo ipartInfo_0, CamCanvas wpfcamCanvas_0)
        {
            if (ipartInfo_0.RemainingParts > 0 && !ipartInfo_0.Exclude)
            {
                ManualNesting.SetCommand(wpfcamCanvas_0);
                if (PartPanelHelper.LoadPartObjectsToCanvasForManualNesting(ipartInfo_0, wpfcamCanvas_0))
                {
                    ManualNesting.PartFile = ipartInfo_0.Data;
                    wpfcamCanvas_0.isManualNesting = true;
                    ManualNestingCommand manualNestingCommand = new();
                    manualNestingCommand.CurrentCanvas = wpfcamCanvas_0;
                    manualNestingCommand.OnManualNestingPartAdded = (EventHandler)Delegate.Combine(manualNestingCommand.OnManualNestingPartAdded, new EventHandler(method_85));
                    method_1(manualNestingCommand);
                }
            }
        }

        private void method_45(GroupedPartInfo groupedPartInfo_0, CamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_2 = null)
        {
            bool flag = false;
            if (!PartPanelHelper.IsValidGroupPartForNesting(groupedPartInfo_0, ref flag))
            {
                if (flag)
                {
                    DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else
                {
                    DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                method_161();
                return;
            }
            wpfcamCanvas_0.DataModel.DeselectedAllShapes();
            List<CAMShapeTool> list_3 = new();
            List<CAMShapeTool> list = list_2;
            if (list == null)
            {
                list = new CCAImportExport().OpenCamShapes(groupedPartInfo_0.Data);
                if (list == null)
                {
                    return;
                }
            }
            list.ForEach((CAMShapeTool camshapeTool_0) =>
            {
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                cAMShapeTool.UpdateMeasurementsAndLocation();
                list_3.Add(cAMShapeTool);
            });
            Configuration configuration = Configuration.GetConfiguration();
            RectangleLight boundingRectangleLightIncludingBevel = RectangleHelper.GetBoundingRectangleLightIncludingBevel(list_3);
            UnitPoint unitPoint_ = new(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
            UnitPoint offSet = new(configuration.SheetLeftMargin - boundingRectangleLightIncludingBevel.Left, configuration.SheetBottomMargin - boundingRectangleLightIncludingBevel.Top);
            foreach (CAMShapeTool item in list_3)
            {
                item.UpdateMeasurementsAndLocation();
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurementsAndLocation();
                item.IsSelected = true;
                wpfcamCanvas_0.DataModel.AddObjectToSelectedList(item);
            }
            MoveCommand moveCommand = new(CommonEnums.eCommandType.GroupObjects);
            moveCommand.OnGroupingCompleted += (object sender, EventArgs e) =>
            {
                if (sender != null)
                {
                    if (wpfcamCanvas_0.MCommandHelper.LastPartInfo is GroupedPartInfo groupedPartInfo)
                    {
                        groupedPartInfo.UpdateNestedPartQuantity(1, wpfcamCanvas_0.CurrentSheetReplicateCount);
                        ManualNesting.ClearAll();
                        List<CAMShapeTool> list2 = sender as List<CAMShapeTool>;
                        list2.ForEach((CAMShapeTool camshapeTool_0) =>
                        {
                            camshapeTool_0.UpdateMeasurementsAndLocation();
                        });
                        method_45(groupedPartInfo, wpfcamCanvas_0, list2);
                    }
                    else
                    {
                        ManualNesting.ClearAll();
                    }
                }
            };
            method_1(moveCommand);
            wpfcamCanvas_0.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(list_3.Cast<IDrawObject>().ToList(), ref unitPoint_, CommonEnums.eCommandType.GroupObjects, groupedPartInfo_0);
        }

        private void method_46(ConnectedPartInfo connectedPartInfo_0, CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0 = null)
        {
            bool flag = false;
            if (!PartPanelHelper.IsValidConnectedPartForNesting(connectedPartInfo_0, ref flag))
            {
                if (flag)
                {
                    DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else
                {
                    DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                method_161();
                return;
            }
            wpfcamCanvas_0.DataModel.DeselectedAllShapes();
            CAMShapeTool cAMShapeTool = null;
            if (camshapeTool_0 == null)
            {
                List<IDrawObject> list = new CCAImportExport().Open(connectedPartInfo_0.Data.ToString());
                cAMShapeTool = list[0].Clone() as CAMShapeTool;
            }
            else
            {
                cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
            }
            if (cAMShapeTool == null)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            RectangleF boundingBox = cAMShapeTool.BoundingBox;
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), boundingBox);
            cAMShapeTool.Move(cAMShapeTool.DistanceOffset);
            cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.IsSelected = true;
            wpfcamCanvas_0.DataModel.AddObjectToSelectedList(cAMShapeTool);
            MoveCommand moveCommand = new(CommonEnums.eCommandType.ConnectObjects);
            moveCommand.OnConnectedShapeFittingCompleted += (object sender, EventArgs e) =>
            {
                if (sender != null)
                {
                    if (wpfcamCanvas_0.MCommandHelper.LastPartInfo is ConnectedPartInfo connectedPartInfo)
                    {
                        connectedPartInfo.UpdateNestedPartQuantity(1, wpfcamCanvas_0.CurrentSheetReplicateCount);
                        ManualNesting.ClearAll();
                        CAMShapeTool cAMShapeTool2 = (sender as List<CAMShapeTool>)[0];
                        cAMShapeTool2.UpdateMeasurementsAndLocation();
                        method_46(connectedPartInfo, wpfcamCanvas_0, cAMShapeTool2);
                    }
                    else
                    {
                        ManualNesting.ClearAll();
                    }
                }
            };
            method_1(moveCommand);
            UnitPoint unitPoint_ = new(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
            wpfcamCanvas_0.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(new List<IDrawObject> { cAMShapeTool }, ref unitPoint_, CommonEnums.eCommandType.ConnectObjects, connectedPartInfo_0);
        }

        private void method_47(CommonCutPartInfo commonCutPartInfo_0, CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0 = null)
        {
            bool flag = false;
            if (!PartPanelHelper.IsValidCommonCutPartForNesting(commonCutPartInfo_0, ref flag))
            {
                if (flag)
                {
                    DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else
                {
                    DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                method_161();
                return;
            }
            wpfcamCanvas_0.DataModel.DeselectedAllShapes();
            CAMShapeTool cAMShapeTool = null;
            if (camshapeTool_0 == null)
            {
                List<IDrawObject> list = new CCAImportExport().Open(commonCutPartInfo_0.Data.ToString());
                cAMShapeTool = list[0].Clone() as CAMShapeTool;
            }
            else
            {
                cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
            }
            if (cAMShapeTool == null)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            RectangleF boundingBox = cAMShapeTool.BoundingBox;
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), boundingBox);
            cAMShapeTool.Move(cAMShapeTool.DistanceOffset);
            cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.IsSelected = true;
            wpfcamCanvas_0.DataModel.AddObjectToSelectedList(cAMShapeTool);
            MoveCommand moveCommand = new(CommonEnums.eCommandType.ConnectObjects);
            moveCommand.OnConnectedShapeFittingCompleted += (object sender, EventArgs e) =>
            {
                if (sender != null)
                {
                    if (wpfcamCanvas_0.MCommandHelper.LastPartInfo is CommonCutPartInfo commonCutPartInfo)
                    {
                        commonCutPartInfo.UpdateNestedPartQuantity(1, wpfcamCanvas_0.CurrentSheetReplicateCount);
                        ManualNesting.ClearAll();
                        CAMShapeTool cAMShapeTool2 = (sender as List<CAMShapeTool>)[0];
                        cAMShapeTool2.UpdateMeasurementsAndLocation();
                        method_47(commonCutPartInfo, wpfcamCanvas_0, cAMShapeTool2);
                    }
                    else
                    {
                        ManualNesting.ClearAll();
                    }
                }
            };
            method_1(moveCommand);
            UnitPoint unitPoint_ = new(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
            wpfcamCanvas_0.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(new List<IDrawObject> { cAMShapeTool }, ref unitPoint_, CommonEnums.eCommandType.ConnectObjects, commonCutPartInfo_0);
        }

        private void method_48(IPartInfo ipartInfo_0, bool bool_6 = false)
        {
            if (!bool_6)
            {
                ManualNesting.ClearAll();
                ManualNesting.SetSheetRectange(camCanvas);
            }
            if (ipartInfo_0 is SinglePartInfo)
            {
                method_44(ipartInfo_0, camCanvas);
            }
            else if (ipartInfo_0 is GroupedPartInfo)
            {
                method_45(ipartInfo_0 as GroupedPartInfo, camCanvas);
            }
            else if (ipartInfo_0 is ConnectedPartInfo)
            {
                method_46(ipartInfo_0 as ConnectedPartInfo, camCanvas);
            }
            else if (ipartInfo_0 is CommonCutPartInfo)
            {
                method_47(ipartInfo_0 as CommonCutPartInfo, camCanvas);
            }
            camCanvas.DoInvalidate();
        }

        private void method_49(IPartInfo ipartInfo_0)
        {
            method_48(ipartInfo_0);
        }

        private void method_50(IPartInfo ipartInfo_0)
        {
            if (ipartInfo_0 != null)
            {
                ipartInfo_0.IsVisible = false;
                camCanvas.ActivePartsCollection.Remove(ipartInfo_0);
            }
        }

        private void method_51(AddPart addPart_1, bool bool_6)
        {
            List<SinglePartInfo> added = [];
            List<AddPartDataGrid> selectedShapes = addPart_1.SelectedShapes;
            if (!camCanvas.IsAddPart)
            {
                camCanvas.PartsCollection.Clear();
            }
            for (int i = 0; i < selectedShapes.Count; i++)
            {
                AddPartDataGrid addPartDataGrid = selectedShapes[i];
                _ = addPartDataGrid.ShapeName;
                string string_0 = addPartDataGrid.FilePath;
                if (!File.Exists(string_0))
                {
                    continue;
                }
                bool flag = false;
                foreach (IPartInfo item in camCanvas.PartsCollection)
                {
                    if ((item != null || item is SinglePartInfo) && item.Data.Equals(string_0, StringComparison.InvariantCultureIgnoreCase))
                    {
                        item.TotalParts += addPartDataGrid.Quantity;
                        if (bool_6 && !camCanvas.IsCancelNesting)
                        {
                            item.NestedParts += addPartDataGrid.Quantity;
                        }
                        flag = true;
                        break;
                    }
                }
                if (flag)
                {
                    continue;
                }
                CAMShapeTool cAMShapeTool = addPartDataGrid.DrawingShapes.First() as CAMShapeTool;
                cAMShapeTool.RotateShape(0.0 - cAMShapeTool.RotationAngleAdjusted, cAMShapeTool.BoundingBoxCenter);
                CAMShapeTool cAMShapeTool2 = addPartDataGrid.OffsetDrawingShapes.First() as CAMShapeTool;
                cAMShapeTool2.RotateShape(0.0 - cAMShapeTool2.RotationAngleAdjusted, cAMShapeTool2.BoundingBoxCenter);
                SinglePartInfo singlePartInfo = PartPanelHelper.CreateSinglePart(cAMShapeTool, cAMShapeTool2, addPartDataGrid.Quantity, addPartDataGrid.ShapeName, string_0, addPartDataGrid.DrawingFillColor, addPartDataGrid.Notes);
                if (singlePartInfo == null)
                {
                    continue;
                }
                if (bool_6 && !camCanvas.IsCancelNesting)
                {
                    int num = Enumerable.Count(addPart_1.LstCAMShapes, (CAMShapeTool camshapeTool_0) => string.Equals(camshapeTool_0.Data.ToString(), string_0, StringComparison.InvariantCulture));
                    singlePartInfo.NestedParts = singlePartInfo.TotalParts - num;
                }
                camCanvas.PartsCollection.Add(singlePartInfo);
                added.Add(singlePartInfo);
            }
            if (!bool_6 && addPart_1.HasTransferredParts && added.Count > 0)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddParts(added));
            }
        }

        private async void btnNewJob_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAM)
            {
                await StartNewCamJob();
            }
            else
            {
                if (CurrentAppMode != CommonEnums.eApplicationMode.PipeCam)
                {
                    return;
                }
                if (addPart_0 != null)
                {
                    addPart_0 = null;
                }
                BevelOffset.ClearMaterialThicknessDetails();
                CommonCutLeadPatternSelectionHelper.ClearCommonCutPattern();
                ucPipeOptionDialog_0 = null;
                List<CommonEnums.PipeOptionDialogTabs> list3 = new();
                list3.Add(CommonEnums.PipeOptionDialogTabs.PipeSheetSize);
                list3.Add(CommonEnums.PipeOptionDialogTabs.PipeSheetMargins);
                list3.Add(CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy);
                list3.Add(CommonEnums.PipeOptionDialogTabs.PipeSimulation);
                List<CommonEnums.PipeOptionDialogTabs> list4 = list3;
                FrmPipeOptionDialog frmPipeOptionDialog_0 = new(list4)
                {
                    CamCanvas = camCanvas,
                    DialogMode = Mode.NewPipeJobDialog
                };
                Configuration configuration_1 = Configuration.Clone();
                frmPipeOptionDialog_0.SettingsChanged += async (object obj, EventArgs e2) =>
                {
                    ucPipeOptionDialog_0 = frmPipeOptionDialog_0.ucPipesOptionDialog;
                    method_100();
                    frmPipeOptionDialog_0.RemoveEventHandlers();
                    if (configuration_1.MeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
                    {
                        method_189(configuration_1.MeasurementUnit);
                    }
                    camCanvas.IsAddPart = false;
                    if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME")))
                    {
                        camCanvas.NewFile();
                    }
                    await method_53(configuration_1);
                    method_11();
                };
                if (OwnerWindow is { } owner)
                {
                    DialogHelper.ShowOwnedAvaloniaDialog(owner, frmPipeOptionDialog_0);
                }
                else
                {
                    frmPipeOptionDialog_0.ucPipesOptionDialog.IsContinuous = false;
                    frmPipeOptionDialog_0.ucPipesOptionDialog.CamCanvas = camCanvas;
                    await PresentHostedWindow(frmPipeOptionDialog_0);
                }
            }
        }

        private async void btnAddPart_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPanel == null || IsCamBusy)
            {
                return;
            }
            camWorkspacePanel.ShowParts();
            addPart_0 = null;
            AddPart addPart = new(camCanvas, camCanvas.PartsCollection.ToList()) { IsAddPart = true };
            await PresentExistingCamParts(addPart);
        }

        private async Task<bool> PresentExistingCamParts(AddPart addPart)
        {
            await ShowAddPart(addPart);
            if (!addPart.IsEditShape && addPart.LstCAMShapes is not { Count: > 0 })
            {
                return false;
            }

            camCanvas.IsAddPart = true;
            list_1 = new List<string>();
            camSheetBeforeNesting = camCanvas.CurrentSheetIndex;
            camCanvas.SelectedPanel = SelectedPanel;
            if (addPart.IsEditShape)
            {
                method_115(addPart);
            }
            else if (addPart.LstCAMShapes != null && addPart.LstCAMShapes.Count > 0)
            {
                if (camCanvas.PartsCollection.Count > 0)
                {
                    foreach (IPartInfo item2 in camCanvas.PartsCollection)
                    {
                        if (!(item2 is SinglePartInfo))
                        {
                            continue;
                        }
                        SinglePartInfo singlePartInfo_0 = item2 as SinglePartInfo;
                        string string_0 = singlePartInfo_0.Data.ToLowerInvariant();
                        addPart.LstCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                        {
                            if (camshapeTool_0.Data.ToString().Equals(string_0, StringComparison.InvariantCultureIgnoreCase))
                            {
                                camshapeTool_0.DrawingFillColor = singlePartInfo_0.DrawingFillColor;
                            }
                        });
                    }
                }
                camCanvas.SaveShapesToMultiSheetDirectory();
                Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
                camCanvas.MultiSheetFileNames.ForEach((string text) =>
                {
                    string item = SheetHelper.TakeSheetBackup(camCanvas, text);
                    list_1.Add(item);
                });
                camCanvas.LstCamShapes = camCanvas.GetCurrentCamShapes();
                method_54(addPart);
            }
            UpdateDocumentTitle();
            return true;
        }

        private async Task method_53(Configuration configuration_0)
        {
            try
            {
                if (nestingTaskContext_0 != null && nestingTaskContext_0.GetNestingTaskStaus() == TaskStatus.Running)
                {
                    DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("NESTING_IN_PROGRESS"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                AddPart addPart = new(camCanvas, camCanvas.PartsCollection.ToList());
                await ShowAddPart(addPart);
                switch (addPart.NestingType)
                {
                    default:
                        Configuration.TryCommitJobSettings(CurrentAppMode, configuration_0);
                        ucPipeOptionDialog_0 = null;
                        method_100();
                        break;
                    case CommonEnums.NestingAlgorithm.ManualNesting:
                    case CommonEnums.NestingAlgorithm.BestFitAutoNesting:
                    case CommonEnums.NestingAlgorithm.QuickFitAutoNesting:
                        if (addPart.LstCAMShapes != null && addPart.LstCAMShapes.Count > 0)
                        {
                            if (ucPipeOptionDialog_0 != null && ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
                            {
                                ucPipeOptionDialog_0 = null;
                                camCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.eApplicationMode.PipeCam);
                                method_100();
                            }
                            _ = camCanvas.IsAddPart;
                            if (!camCanvas.IsAddPart)
                            {
                                FileManager.DeleteFiles(ApplicationPaths.MultiSheetDirectory);
                                FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.GroupPartsDirectory);
                                FileManager.DeleteFiles(ApplicationPaths.GroupPartsDirectory);
                                pnlMultiSheet.Children.Clear();
                                camCanvas.DataModel.Clear();
                                camCanvas.ClearAll();
                            }
                            if (pnlMultiSheet.IsVisible)
                            {
                                pnlMultiSheet.IsVisible = false;
                            }
                            camCanvas.DoInvalidate();
                            method_54(addPart);
                        }
                        else
                        {
                            Configuration.TryCommitJobSettings(CurrentAppMode, configuration_0);
                            ucPipeOptionDialog_0 = null;
                            method_100();
                        }
                        break;
                    case CommonEnums.NestingAlgorithm.IsEditShape:
                        method_115(addPart);
                        break;
                    case CommonEnums.NestingAlgorithm.OpenNestFile:
                        if (!Configuration.TryCommitJobSettings(CurrentAppMode, configuration_0))
                        {
                            return;
                        }
                        method_106(new CommonEnums.FileExtension[2]
                        {
                        CommonEnums.FileExtension.CCA,
                        CommonEnums.FileExtension.ESSI
                        });
                        break;
                }
                UpdateDocumentTitle();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void method_54(AddPart addPart_1)
        {
            method_161();
            camCanvas.DisableMouseMove();
            SetInterfaceCulture(cadCanvas.ConfigurationSettings.CurrentLanguage);
            Stopwatch stopwatch = new();
            TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
            method_326();
            nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
            nestingTaskContext_0.NestingProgressChanged += method_56;
            nestingTaskContext_0.NestingCompleted += method_58;
            nestingTaskContext_0.NestingErrorOccured += method_55;
            nestingTaskContext_0.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(addPart_1, stopwatch);
            nestingTaskContext_0.OnResetProgressBar += () =>
            {
                Dispatcher.UIThread.EnsureUIThreadSync(() =>
                {
                    ibusyIndicator_1.Reset();
                });
            };
            switch (addPart_1.NestingType)
            {
                case CommonEnums.NestingAlgorithm.ManualNesting:
                    camCanvas.isManualNesting = true;
                    if (!camCanvas.IsAddPart)
                    {
                        camCanvas.MultiSheetFileNames.ForEach((string string_1) =>
                        {
                            if (File.Exists(string_1))
                            {
                                File.Delete(string_1);
                            }
                        });
                        camCanvas.MultiSheetFileNames.Clear();
                        UcSheetInfo ucSheetInfo = method_71();
                        camCanvas.MultiSheetFileNames.Add(ucSheetInfo.Name);
                        camCanvas.CurrentSheetIndex = 0;
                    }
                    method_60(addPart_1, TimeSpan.Zero);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
                case CommonEnums.NestingAlgorithm.QuickFitAutoNesting:
                    ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
                    ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
                    ibusyIndicator_1.IsBusy = true;
                    camCanvas.isManualNesting = false;
                    if (!camCanvas.IsAddPart)
                    {
                        camCanvas.SetDefaultOriginPoint();
                    }
                    foreach (NestingShapeGroup item in addPart_1.lstNestingShapeGroup)
                    {
                        List<CAMShapeTool> shapes = item.Shapes;
                        IPartInfo ipartInfo_0 = camCanvas.PartsCollection.FirstOrDefault((IPartInfo partInfo) => partInfo.Data.Equals(shapes[0].Data.ToString(), StringComparison.InvariantCulture));
                        if (ipartInfo_0 != null)
                        {
                            shapes.ForEach((CAMShapeTool camshapeTool_0) =>
                            {
                                camshapeTool_0.DrawingFillColor = ipartInfo_0.DrawingFillColor;
                            });
                        }
                    }
                    stopwatch.Start();
                    nestingTaskContext_0.StartNestingTask(() =>
                    {
                        if (ApplicationInfo.IsPipeCAM())
                        {
                            addPart_1.LstCAMShapes = NestingAlgorithmHelper.GetPipeNestingAlgorithm().StartNestingMain(addPart_1.lstNestingShapeGroup, addPart_1.LstCAMShapes, camCanvas, nestingTaskContext_0);
                        }
                        else
                        {
                            addPart_1.LstCAMShapes = NestingAlgorithmHelper.GetQuickNestingAlgorithm().StartNestingMain(addPart_1.lstNestingShapeGroup, addPart_1.LstCAMShapes, camCanvas, nestingTaskContext_0);
                        }
                    });
                    break;
            }
        }

        private void method_55(Exception exception_0)
        {
            ibusyIndicator_1.IsBusy = false;
            Dispatcher.UIThread.EnsureUIThread(() =>
            {
                sideTools.btnAutonestRemaningShape.IsEnabled = true;
            });
            camCanvas.EnableMouseMove();
            SetNestingFailure(exception_0);
            if (exception_0 != null)
            {
                ExceptionHelper.LogError(exception_0);
            }
        }

        private void method_56(double double_5, string string_1, string string_2)
        {
            method_57(double_5, string_1, string_2);
        }

        private void method_57(double double_5, string string_1, string string_2)
        {
            int num = Convert.ToInt32(double_5);
            if (num <= 100)
            {
                ibusyIndicator_1.SetProgress(num);
            }
            if (!string.IsNullOrEmpty(string_1))
            {
                ibusyIndicator_1.SetMessage(string_1);
            }
            if (!string.IsNullOrEmpty(string_2))
            {
                ibusyIndicator_1.SetTitle(string_2);
            }
        }

        private void method_58(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
        {
            ibusyIndicator_1.IsBusy = false;
            AddPart addPart_0 = nestingCompletedEventArgument_0.AddedCamShapes as AddPart;
            if (addPart_0 != null)
            {
                nestingCompletedEventArgument_0.StopWatch.Stop();
                camCanvas.EnableMouseMove();
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    method_60(addPart_0, nestingCompletedEventArgument_0.StopWatch.Elapsed, nestingCompletedEventArgument_0.IsOutOfSheet);
                }, DispatcherPriority.Send);
            }
        }

        private void method_59(string string_1)
        {
            Dispatcher.UIThread.Post(() => DialogHelper.ShowMessage(null, string_1), DispatcherPriority.Normal);
        }

        private void SetNestingResult(bool cancelled, bool outOfSheet = false, TimeSpan elapsed = default)
        {
            string key = cancelled ? "NESTING_CANCELED" : outOfSheet ? "SHAPE_OUT_OF_SHEET" : "NESTING_COMPLETED";
            string message = CommonFunction.GetUIMessage(key);
            camCanvas.SetStatusBarMessage(message);
            Debug.WriteLine($"{message} ({elapsed.TotalSeconds:F2} s)");
        }

        private void SetNestingFailure(Exception error)
        {
            if (error == null || nestingTaskContext_0?.CancellationToken.IsCancellationRequested == true)
            {
                SetNestingResult(cancelled: true);
            }
            else
            {
                camCanvas.SetStatusBarMessage(CommonFunction.GetUIMessage("OPERATION_FAILED"));
            }
        }

        private int camSheetBeforeNesting;

        private void method_60(AddPart addPart_1, TimeSpan timeSpan_0, bool outOfSheet = false)
        {
            bool_1 = false;
            method_134(bool_6: true);
            method_161();
            camCanvas.EnableMouseMove();
            if (!Directory.Exists(ApplicationPaths.MultiSheetDirectory))
            {
                addPart_1.Dispose();
                return;
            }
            bool flag = !camCanvas.isManualNesting;
            if (!camCanvas.isManualNesting && camCanvas.IsCancelNesting)
            {
                camCanvas.DataModel.DeleteAllObject();
                camCanvas.MultiSheetFileNames.ForEach(File.Delete);
                camCanvas.MultiSheetFileNames.Clear();
                if (camCanvas.IsAddPart && list_1 is { Count: > 0 })
                {
                    camCanvas.MultiSheetFileNames.AddRange(list_1);
                    camCanvas.CurrentSheetIndex = Math.Clamp(camSheetBeforeNesting, 0, list_1.Count - 1);
                    SheetHelper.LoadSheetToCanvas(list_1[camCanvas.CurrentSheetIndex], camCanvas);
                }
            }
            else if (list_1 != null)
            {
                list_1.ForEach(File.Delete);
                list_1.Clear();
            }
            List<string> list_0 = camCanvas.MultiSheetFileNames.ToList();
            Dispatcher.UIThread.Invoke(() =>
            {
                pnlMultiSheet.Children.Clear();
                if (list_0.Count == 0)
                {
                    Configuration configuration = Configuration.GetConfiguration();
                    new SheetDimensions(configuration.SheetWidth, configuration.SheetHeight);
                    method_71();
                    method_77(pnlMultiSheet.Children[0] as UcSheetInfo);
                }
                else
                {
                    method_73(list_0.ToArray());
                }
                pnlMultiSheet.IsVisible = true;
            });
            if (flag && camCanvas.IsCancelNesting)
            {
                camCanvas.IsCancelNesting = false;
                method_161();
                SetNestingResult(cancelled: true);
                addPart_1.DeleteUncommittedTransferFiles();
                addPart_1.Dispose();
                return;
            }
            method_51(addPart_1, flag);
            if (!flag)
            {
                List<TextMarkTool> remanantMarkingTexts = camCanvas.RemanantMarkingTexts;
                if (!camCanvas.IsAddPart)
                {
                    method_66();
                }
                camCanvas.RemanantMarkingTexts = remanantMarkingTexts;
                if (!camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    camCanvas.DataModel.ActiveLayer.IsDirty = true;
                    camCanvas.DoInvalidate();
                }
            }
            camWorkspaceChanged = true;
            if (flag)
            {
                if (ApplicationInfo.IsPipeCAM())
                {
                    camCanvas.DataModel.ActiveDrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.ShapeParam.SetDirty(isDirty: true);
                    });
                    camCanvas.DoInvalidate();
                }
            }
            addPart_1.Dispose();
            method_81();
            if (flag)
            {
                SetNestingResult(cancelled: false, outOfSheet, timeSpan_0);
            }
        }

        private void method_61()
        {
            if (camCanvas == null || camCanvas.PartsCollection.Count == 0 || !camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is SinglePartInfo).Cast<SinglePartInfo>().ToList()
                .Any((SinglePartInfo singlePartInfo_0) => singlePartInfo_0.RemainingParts > 0))
            {
                return;
            }
            sideTools.btnAutonestRemaningShape.IsEnabled = false;
            ibusyIndicator_1.IsBusy = true;
            camCanvas.IsAddPart = true;
            this.list_1 = new List<string>();
            camSheetBeforeNesting = camCanvas.CurrentSheetIndex;
            camCanvas.SelectedPanel = SelectedPanel;
            camCanvas.SaveShapesToMultiSheetDirectory();
            Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
            camCanvas.MultiSheetFileNames.ForEach((string string_1) =>
            {
                string item = SheetHelper.TakeSheetBackup(camCanvas, string_1);
                this.list_1.Add(item);
            });
            method_161();
            NestingHelper.ResetClass();
            camCanvas.DisableMouseMove();
            SetInterfaceCulture(cadCanvas.ConfigurationSettings.CurrentLanguage);
            List<CAMShapeTool> list_0 = new();
            List<NestingShapeGroup> list_1 = new();
            TaskScheduler taskScheduler_0 = TaskScheduler.FromCurrentSynchronizationContext();
            if (camCanvas.PartsCollection.Count <= 0)
            {
                return;
            }
            Task.Factory.StartNew(() =>
            {
                foreach (IPartInfo item2 in camCanvas.PartsCollection)
                {
                    if (item2 is SinglePartInfo)
                    {
                        SinglePartInfo singlePartInfo = item2 as SinglePartInfo;
                        if (!singlePartInfo.Exclude && singlePartInfo.RemainingParts != 0)
                        {
                            CAMShapeTool cAMShapeTool = singlePartInfo.Part.Clone() as CAMShapeTool;
                            cAMShapeTool.Data = singlePartInfo.Data;
                            Configuration configurationSettings = camCanvas.ConfigurationSettings;
                            double num = configurationSettings.SheetHeight - configurationSettings.SheetTopMargin - configurationSettings.SheetBottomMargin - configurationSettings.CuttingOffset;
                            double num2 = configurationSettings.SheetWidth - configurationSettings.SheetLeftMargin - configurationSettings.SheetRightMargin - configurationSettings.CuttingOffset;
                            cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool);
                            NestingShapeGroup item = new(cAMShapeTool, singlePartInfo.RemainingParts);
                            list_1.Add(item);
                            for (int i = singlePartInfo.NestedParts; i < singlePartInfo.TotalParts; i++)
                            {
                                list_0.Add(cAMShapeTool);
                            }
                        }
                    }
                }
            }).ContinueWith((Task task_0) =>
            {
                if (list_0.Count == 0)
                {
                    Dispatcher.UIThread.EnsureUIThreadSync(() =>
                    {
                        ibusyIndicator_1.IsBusy = false;
                        sideTools.btnAutonestRemaningShape.IsEnabled = true;
                    });
                }
                else
                {
                    Dispatcher.UIThread.EnsureUIThreadSync(() =>
                    {
                        method_326();
                    });
                    Stopwatch stopwatch = new();
                    nestingTaskContext_0 = new NestingTaskContext(taskScheduler_0);
                    nestingTaskContext_0.NestingProgressChanged += method_56;
                    nestingTaskContext_0.NestingCompleted += method_64;
                    nestingTaskContext_0.NestingErrorOccured += method_55;
                    nestingTaskContext_0.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(list_0, stopwatch);
                    nestingTaskContext_0.OnResetProgressBar += () =>
                    {
                        Dispatcher.UIThread.EnsureUIThreadSync(() =>
                        {
                            ibusyIndicator_1.Reset();
                        });
                    };
                    camCanvas.isManualNesting = false;
                    ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
                    ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
                    stopwatch.Start();
                    nestingTaskContext_0.StartNestingTask(() =>
                    {
                        NestingAlgorithmHelper.GetQuickNestingAlgorithm().StartNestingMain(list_1, list_0, camCanvas, nestingTaskContext_0);
                    });
                }
            });
        }

        private void method_63(Dictionary<SinglePartInfo, int> dictionary_1, NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
        {
            bool_1 = false;
            method_134(bool_6: true);
            method_161();
            camCanvas.EnableMouseMove();
            if (!Directory.Exists(ApplicationPaths.MultiSheetDirectory))
            {
                return;
            }
            bool flag = !camCanvas.isManualNesting;
            if (!camCanvas.isManualNesting && camCanvas.IsCancelNesting)
            {
                camCanvas.DataModel.DeleteAllObject();
                camCanvas.MultiSheetFileNames.ForEach(File.Delete);
                camCanvas.MultiSheetFileNames.Clear();
                if (camCanvas.IsAddPart)
                {
                    camCanvas.MultiSheetFileNames.AddRange(list_1);
                    camCanvas.CurrentSheetIndex = 0;
                    SheetHelper.LoadSheetToCanvas(list_1[camCanvas.CurrentSheetIndex], camCanvas);
                    DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString();
                    if (dictionary_0 != null && dictionary_0.Count > 0)
                    {
                        foreach (KeyValuePair<SinglePartInfo, int> item in dictionary_0)
                        {
                            item.Key.NestedParts = item.Value;
                        }
                        dictionary_0.Clear();
                    }
                }
            }
            else if (list_1 != null)
            {
                list_1.ForEach(File.Delete);
                list_1.Clear();
            }
            List<string> list_0 = camCanvas.MultiSheetFileNames.ToList();
            Dispatcher.UIThread.Invoke(() =>
            {
                pnlMultiSheet.Children.Clear();
                if (list_0.Count == 0)
                {
                    Configuration configuration = Configuration.GetConfiguration();
                    SheetDimensions size_ = new(configuration.SheetWidth, configuration.SheetHeight);
                    method_72(size_);
                    method_77(pnlMultiSheet.Children[0] as UcSheetInfo);
                }
                else
                {
                    method_73(list_0.ToArray());
                    if (list_0.Count > 0)
                    {
                        pnlMultiSheet.IsVisible = true;
                    }
                }
            });
            if (!nestingCompletedEventArgument_0.IsOutOfSheet && !camCanvas.IsCancelNesting)
            {
                foreach (IPartInfo ipartInfo_0 in camCanvas.PartsCollection)
                {
                    if (ipartInfo_0 is SinglePartInfo)
                    {
                        KeyValuePair<SinglePartInfo, int> keyValuePair = dictionary_1.SingleOrDefault((KeyValuePair<SinglePartInfo, int> keyValuePair_0) => keyValuePair_0.Key.Data.Equals(ipartInfo_0.Data, StringComparison.InvariantCultureIgnoreCase));
                        if (keyValuePair.Key != null)
                        {
                            ipartInfo_0.NestedParts += keyValuePair.Value;
                        }
                    }
                }
            }
            if (!flag)
            {
                List<TextMarkTool> remanantMarkingTexts = camCanvas.RemanantMarkingTexts;
                if (!camCanvas.IsAddPart)
                {
                    method_66();
                }
                camCanvas.RemanantMarkingTexts = remanantMarkingTexts;
                if (!camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    camCanvas.DataModel.ActiveLayer.IsDirty = true;
                    camCanvas.DoInvalidate();
                }
            }
            if (flag && camCanvas.IsCancelNesting)
            {
                camCanvas.IsCancelNesting = false;
                method_161();
                SetNestingResult(cancelled: true);
            }
            else if (flag)
            {
                camWorkspaceChanged = true;
                SetNestingResult(cancelled: false, nestingCompletedEventArgument_0.IsOutOfSheet,
                    nestingCompletedEventArgument_0.StopWatch.Elapsed);
            }
        }

        private void method_64(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
        {
            ibusyIndicator_1.IsBusy = false;
            if (nestingCompletedEventArgument_0.AddedCamShapes is List<CAMShapeTool> list)
            {
                nestingCompletedEventArgument_0.StopWatch.Stop();
                Dictionary<SinglePartInfo, int> dictionary_0 = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, camCanvas);
                camCanvas.EnableMouseMove();
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    method_63(dictionary_0, nestingCompletedEventArgument_0);
                    sideTools.btnAutonestRemaningShape.IsEnabled = true;
                }, DispatcherPriority.Send);
            }
        }

        private void method_65(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
        {
            ibusyIndicator_1.IsBusy = false;
            if (nestingCompletedEventArgument_0.AddedCamShapes is List<CAMShapeTool> list)
            {
                nestingCompletedEventArgument_0.StopWatch.Stop();
                Dictionary<SinglePartInfo, int> dictionary_0 = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, camCanvas);
                camCanvas.EnableMouseMove();
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    method_63(dictionary_0, nestingCompletedEventArgument_0);
                });
            }
        }

        private void method_66()
        {
            camCanvas.ClearAllExceptInformerLayer();
            ManualNesting.ClearAll();
            ManualNesting.SetCommand(camCanvas);
            ManualNesting.SetSheetRectange(camCanvas);
        }

        private async void AddCamSheet()
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                return;
            }

            Configuration configuration = Configuration.GetConfiguration();
            NewSheetInputParam sheet = new() { Height = configuration.SheetHeight, Width = configuration.SheetWidth };
            bool accepted;
            if (OwnerWindow is { } owner)
            {
                DrawingInputWindow dialog = new(sheet, showMouseInput: false, inlineActions: true);
                DialogHelper.ApplyDialogResources(dialog, "frminputdialogv2");
                dialog.Title = FindText("AddSheet");
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
                accepted = dialog.Accepted;
            }
            else
            {
                accepted = await EditNewCamSheet(sheet);
            }

            if (accepted)
            {
                method_68(sheet.SelectedStockSheetInfo, sheet.Width, sheet.Height);
            }
        }

        private async void btnStockManagment_Click(object sender, RoutedEventArgs e)
        {
            StockSheetInfo selected;
            if (OwnerWindow is { } owner)
            {
                FrmStockSheetSelection dialog = new();
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
                selected = dialog.Accepted ? dialog.SelectedStockSheetInfo : null;
            }
            else
            {
                selected = await SelectCamStockSheet();
            }
            if (selected != null)
            {
                method_68(selected, selected.Width, selected.Height);
                camCanvas.DoInvalidate();
            }
        }

        private void method_68(StockSheetInfo stockSheetInfo_0, double double_5, double double_6)
        {
            method_78();
            StockManager.RemoveSelection();
            camCanvas.StockSheetId = -1;
            camCanvas.IsStockSheetQtyUpdated = false;
            if (stockSheetInfo_0 != null)
            {
                StockManager.SelectedSheetInfo = stockSheetInfo_0;
            }
            SheetDimensions size = stockSheetInfo_0 == null ? new SheetDimensions(double_5, double_6)
                : new SheetDimensions(stockSheetInfo_0.Width, stockSheetInfo_0.Height);
            camCanvas.SetSizeOfCanvas(size);
            Configuration.ReadAndUpdateLastJobConfig();
            UcSheetInfo ucSheetInfo = method_71();
            camWorkspaceChanged = true;
            ucSheetInfo.SheetSize = size;
            method_79(ucSheetInfo);
            camCanvas.RebuildCanvasGeometry();
            camCanvas.CalculateRemnantSheetArea();
            list_0.Clear();
            StockManager.RemoveSelection();
            method_17();
        }

        private async Task DeleteSelectedCamSheets()
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD || IsCamBusy || SelectedPanel is not { } selectedSheet)
            {
                return;
            }

            CommonEnums.eApplicationMode mode = CurrentAppMode;
            UcSheetInfo[] otherSheets = bool_0 ? list_0.Where(sheet => sheet != selectedSheet).Distinct().ToArray() : [];
            int count = otherSheets.Length + 1;
            bool multiple = count > 1;
            string target = string.Format(CultureInfo.CurrentUICulture,
                FindText(multiple ? "CamDeleteSheetCount" : "CamDeleteSheetIndex"),
                multiple ? count : pnlMultiSheet.Children.IndexOf(selectedSheet) + 1);
            string prompt = camCanvas.GetUIMessage(multiple ? "DELETE_SHEETS_ARE_YOU_SURE" : "DELETE_SHEET_ARE_YOU_SURE");
            string title = camCanvas.GetUIMessage(multiple ? "DELETE_SHEETS" : "DELETE_SHEET");
            if (!await ConfirmSheetChange(prompt + Environment.NewLine + target, title, MessageBoxIcon.Question)
                || IsCamBusy || CurrentAppMode != mode || SelectedPanel != selectedSheet || !this.IsAttachedToVisualTree())
            {
                return;
            }

            List<(IPartInfo Part, int Copies)> partQuantities = new();
            foreach (UcSheetInfo sheet in otherSheets)
            {
                if (!SheetHelper.LoadSheet(sheet.Name, out SheetInfo sheetInfo))
                {
                    return;
                }

                foreach (CAMShapeTool shape in sheetInfo.ActiveLayer.Objects.Cast<CAMShapeTool>())
                {
                    IPartInfo part = PartPanelHelper.GetPartInfoFromData(Convert.ToString(shape.Data), camCanvas);
                    if (part == null)
                    {
                        return;
                    }

                    partQuantities.Add((part, sheetInfo.ReplicationCount));
                }
            }

            CommonCutLeadPatternSelectionHelper.DeleteCommonCutPattern(camCanvas, camCanvas.GetCurrentCamShapes());
            camWorkspaceChanged = true;
            foreach ((IPartInfo part, int copies) in partQuantities)
            {
                if (part.NestedParts != 0)
                {
                    part.UpdateNestedPartQuantity(-1, copies);
                }
            }
            foreach (UcSheetInfo sheet in otherSheets)
            {
                pnlMultiSheet.Children.Remove(sheet);
                camCanvas.MultiSheetFileNames.Remove(sheet.Name);
                FileManager.DeleteFile(sheet.Name);
            }
            pnlMultiSheet.Children.Remove(selectedSheet);
            camCanvas.MultiSheetFileNames.Remove(selectedSheet.Name);
            FileManager.DeleteFile(selectedSheet.Name);
            camCanvas_OnManualNestingPartRemoved(camCanvas.GetCurrentCamShapes(), null);
            camCanvas.ClearAll();
            list_0.Clear();
            bool_0 = false;

            if (pnlMultiSheet.Children.Count == 0)
            {
                Configuration configuration = Configuration.GetConfiguration();
                SheetDimensions size_ = new(configuration.SheetWidth, configuration.SheetHeight);
                UcSheetInfo ucSheetInfo = method_72(size_);
                ucSheetInfo.IsSelected = true;
                method_77(ucSheetInfo);
                camCanvas.RebuildCanvasGeometry();
                camCanvas.CalculateRemnantSheetArea();
            }
            else
            {
                UcSheetInfo ucSheetInfo_ = pnlMultiSheet.Children[pnlMultiSheet.Children.Count - 1] as UcSheetInfo;
                method_70(ucSheetInfo_);
                method_81();
            }
        }

        private void method_70(UcSheetInfo ucSheetInfo_1)
        {
            camWorkspaceChanged |= camCanvas.DataModel.UndoRedoBuffer.Dirty;
            if (SheetHelper.LoadSheetToCanvas(ucSheetInfo_1.Name, camCanvas))
            {
                camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                ManualNesting.SetSheetRectange(camCanvas);
                ucSheetInfo_1.IsSelected = true;
                SelectedPanel = ucSheetInfo_1;
                camCanvas.SelectedPanel = SelectedPanel;
                camCanvas.CurrentSheetName = SelectedPanel.Name;
                camCanvas.RebuildCanvasGeometry();
                camCanvas.CalculateRemnantSheetArea();
            }
        }

        private UcSheetInfo method_71()
        {
            camCanvas.ClearAll();
            camCanvas.CurrentSheetReplicateCount = 1;
            camCanvas.InitNewSheet();
            camCanvas.SetDefaultOriginPoint();
            string fileName = SheetHelper.GetFileName();
            SheetHelper.SaveEmptyObjectsToFile(fileName, camCanvas);
            UcSheetInfo ucSheetInfo = new(fileName, ref camCanvas);
            method_74(ucSheetInfo, fileName);
            pnlMultiSheet.Children.Add(ucSheetInfo);
            ucSheetInfo.SetDynamicSheetImage();
            return ucSheetInfo;
        }

        private UcSheetInfo method_72(SheetDimensions size_0)
        {
            string fileName = SheetHelper.GetFileName();
            SheetHelper.SaveEmptyObjectsToFile(fileName, new System.Drawing.SizeF((float)size_0.Width, (float)size_0.Height));
            UcSheetInfo ucSheetInfo = new(fileName, ref camCanvas);
            method_74(ucSheetInfo, fileName);
            pnlMultiSheet.Children.Add(ucSheetInfo);
            ucSheetInfo.SetDynamicSheetImage();
            return ucSheetInfo;
        }

        private void method_73(string[] string_1)
        {
            for (int i = 0; i < string_1.Length; i++)
            {
                string text = string_1[i];
                UcSheetInfo ucSheetInfo = new(text, ref camCanvas);
                method_74(ucSheetInfo, text);
                if (!string.IsNullOrEmpty(camCanvas.CurrentSheetName) && text == camCanvas.CurrentSheetName)
                {
                    SelectedPanel = ucSheetInfo;
                    ucSheetInfo.IsSelected = true;
                }
                else if (camCanvas.isManualNesting && !camCanvas.IsAddPart && i == string_1.Length - 1)
                {
                    SelectedPanel = ucSheetInfo;
                    ucSheetInfo.IsSelected = true;
                }
                pnlMultiSheet.Children.Add(ucSheetInfo);
            }
            camCanvas.SelectedPanel = SelectedPanel;
            SelectedPanel.SetDynamicSheetImage();
        }

        private void method_74(UcSheetInfo ucSheetInfo_1, string string_1)
        {
            if (ucSheetInfo_1 != null)
            {
                ucSheetInfo_1.Name = string_1;
                ucSheetInfo_1.SheetSelected += method_76;
                ucSheetInfo_1.SheetDragEnter += method_83;
                ucSheetInfo_1.SheetDragDrop += method_82;
                ucSheetInfo_1.SheetRepeatCountChanged += method_75;
            }
        }

        private void method_75(UcSheetInfo ucSheetInfo_1)
        {
            if (SelectedPanel == ucSheetInfo_1)
            {
                List<CAMShapeTool> list = camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().Distinct(new CAMShapeIDComparer()).ToList();
                int sheetRepeatCount = ucSheetInfo_1.SheetRepeatCount - camCanvas.CurrentSheetReplicateCount;
                camWorkspaceChanged |= sheetRepeatCount != 0;
                using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool> func = null;
                        CAMShapeTool camshapeTool_0 = enumerator.Current;
                        IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data.ToString(), camCanvas);
                        List<IDrawObject> drawingObjects = camCanvas.DataModel.DrawingObjects;
                        func = (IDrawObject idrawObject_0) => idrawObject_0.Id == camshapeTool_0.Id;
                        int quantity = drawingObjects.Where(func).Count();
                        partInfoFromData?.UpdateNestedPartQuantity(quantity, sheetRepeatCount);
                    }
                }
                camCanvas.CurrentSheetReplicateCount = ucSheetInfo_1.SheetRepeatCount;
                camCanvas.UpdateShapesToMultiSheetDirectory();
            }
            else
            {
                if (!SheetHelper.LoadSheet(ucSheetInfo_1.Name, out SheetInfo sheetInfo_))
                {
                    return;
                }
                int sheetRepeatCount2 = ucSheetInfo_1.SheetRepeatCount - sheetInfo_.ReplicationCount;
                List<CAMShapeTool> allCamShapes = sheetInfo_.GetAllCamShapes();
                List<CAMShapeTool> list2 = allCamShapes.Distinct(new CAMShapeIDComparer()).ToList();
                using (List<CAMShapeTool>.Enumerator enumerator2 = list2.GetEnumerator())
                {
                    while (enumerator2.MoveNext())
                    {
                        Func<CAMShapeTool, bool> func2 = null;
                        CAMShapeTool camshapeTool_1 = enumerator2.Current;
                        IPartInfo partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(camshapeTool_1.Data.ToString(), camCanvas);
                        func2 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id;
                        int quantity2 = allCamShapes.Where(func2).Count();
                        partInfoFromData2?.UpdateNestedPartQuantity(quantity2, sheetRepeatCount2);
                    }
                }
                sheetInfo_.ReplicationCount = ucSheetInfo_1.SheetRepeatCount;
                camWorkspaceChanged |= sheetRepeatCount2 != 0;
                SheetHelper.SaveSheet(sheetInfo_);
            }
        }

        private void method_76(UcSheetInfo ucSheetInfo_1, DrawingModifiers modifiers)
        {
            if (ucSheetInfo_1 == null)
            {
                return;
            }
            camCanvas.CrossSheetCommandHelper = null;
            if ((modifiers & DrawingModifiers.Control) == 0)
            {
                bool_0 = false;
                list_0.Clear();
                method_77(ucSheetInfo_1);
            }
            else if (ucSheetInfo_1 == SelectedPanel)
            {
                if (pnlMultiSheet.Children.Count != 1)
                {
                    ucSheetInfo_1.IsSelected = false;
                    UcSheetInfo ucSheetInfo;
                    if (list_0.Count > 0)
                    {
                        ucSheetInfo = list_0.Last();
                        list_0.Remove(ucSheetInfo);
                    }
                    else
                    {
                        ucSheetInfo = pnlMultiSheet.Children[pnlMultiSheet.Children.Count - 1] as UcSheetInfo;
                    }
                    method_70(ucSheetInfo);
                    method_81();
                    camCanvas.DoInvalidate();
                }
            }
            else if (list_0.Contains(ucSheetInfo_1))
            {
                list_0.Remove(ucSheetInfo_1);
                ucSheetInfo_1.IsSelected = false;
                if (list_0.Count == 1)
                {
                    method_79(list_0[0]);
                }
            }
            else
            {
                list_0.Add(ucSheetInfo_1);
                ucSheetInfo_1.IsSelected = true;
                bool_0 = true;
            }
        }

        private void method_77(UcSheetInfo ucSheetInfo_1)
        {
            method_78();
            method_79(ucSheetInfo_1);
            camCanvasDx.UpdateRuler();
            camCanvas.CalculateRemnantSheetArea();
            camCanvas.ClearStatusBarMessage();
        }

        private void method_78()
        {
            camWorkspaceChanged |= camCanvas.DataModel.UndoRedoBuffer.Dirty;
            if (SelectedPanel != null)
            {
                SelectedPanel.IsSelected = false;
            }
            List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
            for (int i = 0; i < currentCamShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = currentCamShapes[i];
                if (camCanvas.MCommandHelper.CopyOfCAMShapes.Contains(cAMShapeTool))
                {
                    camCanvas.DataModel.DeleteObject(cAMShapeTool);
                }
                cAMShapeTool.IsSelected = false;
            }
            if (ManualNesting.CurrentShape != null)
            {
                camCanvas.DataModel.DeleteObject(ManualNesting.CurrentShape);
            }
            camCanvas.DataModel.ClearAllRTree();
            camCanvas.SetCommand(CommonEnums.eCommandType.Select);
            SheetHelper.SaveSheet(camCanvas, SelectedPanel.Name);
            SelectedPanel.SetStaticSheetImage();
        }

        private void method_79(UcSheetInfo ucSheetInfo_1)
        {
            foreach (object child in pnlMultiSheet.Children)
            {
                UcSheetInfo ucSheetInfo = child as UcSheetInfo;
                ucSheetInfo.IsSelected = false;
            }
            SelectedPanel = ucSheetInfo_1;
            camCanvas.SelectedPanel = SelectedPanel;
            camCanvas.CurrentSheetName = SelectedPanel.Name;
            SelectedPanel.IsSelected = true;
            if (SheetHelper.LoadSheetToCanvas(SelectedPanel.Name, camCanvas))
            {
                camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                ManualNesting.SetSheetRectange(camCanvas);
                SelectedPanel.SheetRepeatCount = camCanvas.CurrentSheetReplicateCount;
                SelectedPanel.SetDynamicSheetImage();
                DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString();
                method_134(bool_6: true);
                method_81();
                camCanvas.DoInvalidate();
            }
        }

        private void method_80(object sender, UpdateSheetPreviewEventArgs e)
        {
            if (e.SheetIndexInPanel >= 0 && e.SheetIndexInPanel < pnlMultiSheet.Children.Count && pnlMultiSheet.Children[e.SheetIndexInPanel] is UcSheetInfo ucSheetInfo)
            {
                ucSheetInfo.SetDynamicSheetImage();
            }
        }

        private void method_81() =>
            camCanvasDx.SetSheetControlsVisible(!camCanvas.DataModel.InformerDrawingObjects.IsNullOrEmpty());

        private void method_82(UcSheetInfo ucSheetInfo_1)
        {
            if (camCanvas.CrossSheetCommandHelper != null)
            {
                method_77(ucSheetInfo_1);
                camCanvas.CrossSheetCommandHelper = null;
            }
        }

        private void method_83(UcSheetInfo ucSheetInfo_1)
        {
            method_84(ucSheetInfo_1);
        }

        private void method_84(UcSheetInfo ucSheetInfo_1)
        {
            if (ucSheetInfo_1 != null && SelectedPanel.Name == ucSheetInfo_1.Name)
            {
                return;
            }
            if (SelectedPanel != null)
            {
                SelectedPanel.IsSelected = false;
            }
            if (camCanvas.CrossSheetCommandHelper == null)
            {
                camCanvas.CrossSheetCommandHelper = new CrossSheetCommands
                {
                    OperationStatus = CrossSheetCommands.Status.InProgress,
                    OriginSheetName = SelectedPanel.Name,
                    ReplicationCount = camCanvas.CurrentSheetReplicateCount,
                    Shapes = camCanvas.DataModel.SelectedObjects.ToList().ConvertAll((IDrawObject idrawObject_0) => (CAMShapeTool)idrawObject_0)
                };
            }
            else if (camCanvas.CrossSheetCommandHelper.OriginSheetName == ucSheetInfo_1.Name)
            {
                camCanvas.CrossSheetCommandHelper = null;
                camCanvas.SetCommand(CommonEnums.eCommandType.Select);
            }
            camCanvas.DataModel.RemoveSelectedObjects();
            SheetHelper.SaveSheet(camCanvas, SelectedPanel.Name);
            SelectedPanel.SetStaticSheetImage();
            SelectedPanel = ucSheetInfo_1;
            SelectedPanel.IsSelected = true;
            camCanvas.ClearObjectsWithoutSelection();
            if (SheetHelper.LoadSheetToCanvas(SelectedPanel.Name, camCanvas))
            {
                ManualNesting.SetSheetRectange(camCanvas);
                bool_1 = false;
                method_134(bool_6: true);
                camCanvas.DoInvalidate();
                SelectedPanel.SetDynamicSheetImage();
            }
        }

        private void camCanvas_OnManualNestingPartRemoved(object sender, EventArgs e)
        {
            if (sender == null)
            {
                return;
            }
            List<CAMShapeTool> list = (List<CAMShapeTool>)sender;
            int num = 0;
            while (true)
            {
                if (num < list.Count)
                {
                    CAMShapeTool cAMShapeTool = list[num];
                    string text = Convert.ToString(cAMShapeTool.Data);
                    if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
                        if (partInfoFromData == null)
                        {
                            break;
                        }
                        if (partInfoFromData.NestedParts != 0)
                        {
                            partInfoFromData.UpdateNestedPartQuantity(-1, camCanvas.CurrentSheetReplicateCount);
                        }
                    }
                    else
                    {
                        foreach (CAMShapeTool participantCamShape in cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes)
                        {
                            text = Convert.ToString(participantCamShape.Data);
                            IPartInfo partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
                            if (partInfoFromData2 != null && partInfoFromData2.NestedParts != 0)
                            {
                                partInfoFromData2.UpdateNestedPartQuantity(-1, camCanvas.CurrentSheetReplicateCount);
                            }
                        }
                    }
                    num++;
                    continue;
                }
                camCanvas.MCommandHelper.HandleCancelMove();
                ManualNesting.ClearAll();
                break;
            }
        }

        private void method_85(object sender, EventArgs e)
        {
            IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(ManualNesting.PartFile, camCanvas);
            if (partInfoFromData != null && partInfoFromData.NestedParts != partInfoFromData.TotalParts)
            {
                partInfoFromData.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
            }
            camCanvas.LstCamShapes = camCanvas.GetCamShapes().ToList();
            if (partInfoFromData.RemainingParts > 0)
            {
                method_48(partInfoFromData, bool_6: true);
                return;
            }
            ManualNesting.ClearAll();
            camCanvas.LstCamShapes.ForEach((CAMShapeTool camshapeTool_0) =>
            {
                camshapeTool_0.IsSelected = false;
            });
            method_161();
        }

        private void method_86(object sender, EventArgs e)
        {
            List<IDrawObject> list = camCanvas.DataModel.SelectedObjects.ToList();
            int num = 0;
            while (true)
            {
                if (num < list.Count)
                {
                    CAMShapeTool cAMShapeTool = (CAMShapeTool)list[num];
                    string text = Convert.ToString(cAMShapeTool.Data);
                    IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
                    if (partInfoFromData != null)
                    {
                        if (partInfoFromData.NestedParts != 0)
                        {
                            partInfoFromData.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
                        }
                        num++;
                        continue;
                    }
                    break;
                }
                ManualNesting.ClearAll();
                break;
            }
        }

        private void method_87(object sender, EventArgs e)
        {
            if (sender == null)
            {
                return;
            }
            List<CAMShapeTool> list = (List<CAMShapeTool>)sender;
            int num = 0;
            while (true)
            {
                if (num < list.Count)
                {
                    CAMShapeTool cAMShapeTool = list[num];
                    string text = Convert.ToString(cAMShapeTool.Data);
                    IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
                    if (partInfoFromData != null)
                    {
                        partInfoFromData.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
                        num++;
                        continue;
                    }
                    break;
                }
                ManualNesting.ClearAll();
                break;
            }
        }

        private async void btnAutoToolPah_Click(object sender, RoutedEventArgs e)
        {
            if (!method_317())
            {
                return;
            }
            CommonEnums.SheetOperationMode selectedSheetOperationMode = await SelectToolPathScope();
            if (selectedSheetOperationMode == CommonEnums.SheetOperationMode.Cancel)
            {
                return;
            }
            using (new OverrideCursor(camCanvas))
            {
                method_1(new AutoToolPathCommand(selectedSheetOperationMode));
                CurrentCommand.Execute();
                bool_1 = true;
                method_134(bool_6: true);
                method_161();
            }
        }

        private void btnManualCutOrer_Click(object sender, RoutedEventArgs e)
        {
            method_2(new ManualToolPathCommand
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.ManualCuttingOrder
            }, CommonEnums.eShape.LeadInLeadOut);
            bool_1 = true;
            method_134(bool_6: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void btnManualPartCutOrer_Click(object sender, RoutedEventArgs e)
        {
            method_2(new ManuallyAutoToolPathForPartCommand
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.ManuallyAutotoolpathForPart
            }, CommonEnums.eShape.LeadInLeadOut);
            bool_1 = true;
            method_134(bool_6: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void btnManualCommonCutPartCutOrer_Click(object sender, RoutedEventArgs e)
        {
            method_2(new ManualCommonCutCuttingOrderCommand(), CommonEnums.eShape.LeadInLeadOut);
            bool_1 = true;
            method_134(bool_6: true);
        }

        private void btnAutoCommonCutPartCutOrer_Click(object sender, RoutedEventArgs e)
        {
            method_1(new AutoCommonCutPartCuttingCommand());
            CurrentCommand.Execute();
            bool_1 = true;
            method_134(bool_6: true);
        }

        private void btnDeleteLoop_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new DeleteLoopCommand());
        }

        private void btnDeleteLoops_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new DeleteLoopAllCommand());
            CurrentCommand.Execute();
        }

        private void btnManualLoop_Click(object sender, RoutedEventArgs e)
        {
            method_1(new ManualLoopCommand());
            CurrentCommand.Execute();
            bool_1 = true;
            method_134(bool_6: true);
        }

        private void btnAutoLoop_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new AutoLoopCommand());
            CurrentCommand.Execute();
            bool_1 = true;
            method_134(bool_6: true);
        }

        private void btnModifyLoop_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new ModifyLoopCommand());
            CurrentCommand.Execute();
        }

        private async void btnCleanToolPath_Click(object sender, RoutedEventArgs e)
        {
            if (!camCanvas.ToolPath.Any())
            {
                return;
            }
            CommonEnums.SheetOperationMode selectedSheetOperationMode = await SelectToolPathScope();
            if (selectedSheetOperationMode == CommonEnums.SheetOperationMode.Cancel)
            {
                return;
            }
            using (new OverrideCursor(camCanvas))
            {
                method_1(new ClearToolPathCommand(selectedSheetOperationMode));
                CurrentCommand.Execute();
                bool_1 = false;
                method_134(bool_6: true);
                LeadHelper.InitializeLeadValidationParameters(camCanvas);
            }
        }

        private async void btnToolPathCuttingStrategy_Click(object sender, RoutedEventArgs e)
        {
            if (!method_317())
            {
                return;
            }
            CommonEnums.SheetOperationMode scope = await SelectToolPathScope(marking: true);
            if (scope == CommonEnums.SheetOperationMode.Cancel)
            {
                return;
            }
            using (new OverrideCursor(camCanvas))
            {
                CommonEnums.CuttingPathStragtegyMode markingOrder = scope == CommonEnums.SheetOperationMode.Selected
                    ? CommonEnums.CuttingPathStragtegyMode.AllShapeMarkThenCut
                    : CommonEnums.CuttingPathStragtegyMode.AllSheetsmarkThenCut;
                method_1(new CuttingPathStrategyCommand(markingOrder));
                CurrentCommand.Execute();
                bool_1 = true;
                method_134(bool_6: true);
                method_161();
            }
        }

        private void btnRepeatOnIdenicalParts_Click(object sender, RoutedEventArgs e)
        {
            method_2(new RepeatLeadOnIdenticalPartsCommand(), CommonEnums.eShape.LeadInLeadOut);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void btnMoveLead_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.SetCurrentOperationStatus(CommonEnums.eOperationStatus.MoveLeadInLeadOut);
            method_2(new MoveLeadCommand(), CommonEnums.eShape.LeadInLeadOut);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void btnModifyLead_Click(object sender, RoutedEventArgs e)
        {
            method_1(new ModifyLeadParentCommand());
        }

        private void method_88(object sender, RoutedEventArgs e)
        {
            if (cadCanvas != null)
            {
                btnShapeProperty_Click(cadCanvas, null);
            }
        }

        private void btnSelectBevelEdge_Click(object sender, RoutedEventArgs e)
        {
            if (camCanvas != null)
            {
                if (!(camCanvas.CurrentCommand is SelectCommand))
                {
                    method_1(new SelectCommand());
                }
                else if (camCanvas.CurrentCommand is SelectCommand || camCanvas.CurrentCommand is SetEdgeCutModeCommand)
                {
                    (camCanvas.CurrentCommand as SelectCommand).ParentCommand = null;
                }
                camCanvas.IsBevelEdgeSelectionModeOn = !camCanvas.IsBevelEdgeSelectionModeOn;
            }
        }

        private void btnModifyLeadWithDialog_Click(object sender, RoutedEventArgs e)
        {
            method_1(new ModifyLeadWithDialogBoxOnCanvasCommand());
        }

        private void btnDeleteLead_Click(object sender, RoutedEventArgs e)
        {
            DeleteLeadInLeadOutCommand deleteLeadInLeadOutCommand = new();
            deleteLeadInLeadOutCommand.CurrentOperationStatus = CommandEnums.CommandStatus.DeleteLeadsAndAutoGenerate;
            DeleteLeadInLeadOutCommand icommand_ = deleteLeadInLeadOutCommand;
            method_2(icommand_, CommonEnums.eShape.LeadInLeadOut);
        }


        private void btnRotateShape_Click(object sender, RoutedEventArgs e)
        {
            method_1(new RotateCommand(bool_4: true));
        }

        private void btnRotateWithAngle_Click(object sender, RoutedEventArgs e)
        {
            method_1(new RotateCommand(bool_4: false));
            CurrentCommand.Execute();
            method_161();
        }

        private void qabtnRotateWithAngleCAM_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(sideTools.LeftCamAngle.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double angle)
                || double.IsNaN(angle) || double.IsInfinity(angle))
            {
                sideTools.LeftCamAngleError.IsVisible = true;
                sideTools.LeftCamAngle.Focus();
                return;
            }

            if (!camCanvas.ConfigurationSettings.RotationAngle.EqualsInPrecision4(angle))
            {
                camCanvas.ConfigurationSettings.RotationAngle = angle;
                Configuration.Save(camCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            sideTools.LeftCamAngleError.IsVisible = false;
            sideTools.CloseMenus();
            method_1(new RotateCommand(bool_4: false));
            CurrentCommand.Execute();
            method_161();
        }

        private void qabtnVMirrorCad_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnVMirrorCad);
            method_1(new MirrorCadCommand(CommonEnums.eFlipType.YFlip));
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnVMirrorCad.HeaderResourceKey);
        }

        private void qabtnVMirror_Click(object sender, RoutedEventArgs e)
        {
            MirrorCommand mirrorCommand = new(CommonEnums.eFlipType.XFlip);
            mirrorCommand.CurrentCanvas = camCanvas;
            mirrorCommand.Execute();
        }

        private void qabtnHMirror_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentAppMode != CommonEnums.eApplicationMode.CAM && CurrentAppMode != CommonEnums.eApplicationMode.PipeCam)
            {
                method_1(new MirrorCadCommand(CommonEnums.eFlipType.YFlip));
                CurrentCommand.Execute();
            }
            else
            {
                MirrorCommand mirrorCommand = new(CommonEnums.eFlipType.YFlip);
                mirrorCommand.CurrentCanvas = camCanvas;
                mirrorCommand.Execute();
            }
        }

        private void qabtnCopyAsArray_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentAppMode != CommonEnums.eApplicationMode.CAM && CurrentAppMode != CommonEnums.eApplicationMode.PipeCam)
            {
                method_311(sideTools.qabtnCopyAsArray);
                CopyAsArrayByOptionCadCommand icommand_ = new();
                method_1(icommand_);
                CurrentCommand.Execute();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnCopyAsArray.HeaderResourceKey);
            }
            else
            {
                CopyAsArrayCommand copyAsArrayCommand = new();
                copyAsArrayCommand.OnManualNestingPartCopyAsArray += method_86;
                method_1(copyAsArrayCommand);
                CurrentCommand.Execute();
            }
        }

        private void qabtnMakeGroup_Click(object sender, RoutedEventArgs e)
        {
            MakePartGroupCommand icommand_ = new();
            method_1(icommand_);
            CurrentCommand.Execute();
            method_161();
        }

        private void qabtnChangeCuttingDirection_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new ToggleCuttingDirectionCommand());
            CurrentCommand.Execute();
            method_134(bool_6: true);
        }

        private void btnCommonCutByPattern_Click(object sender, RoutedEventArgs e)
        {
            CommonCutLeadPatternSelectionCommand icommand_ = new();
            method_1(icommand_);
            camCanvas.DataModel.RemoveSelectedObjects();
        }

        private void btnCommonCutByPatternPathRemove_Click(object sender, RoutedEventArgs e)
        {
            CommonCutLeadPatternRemoveCommand commonCutLeadPatternRemoveCommand = new(bool_4: false);
            method_1(commonCutLeadPatternRemoveCommand);
            commonCutLeadPatternRemoveCommand.Execute();
        }

        private void btnCommonCutByPatternRemove_Click(object sender, RoutedEventArgs e)
        {
            CommonCutLeadPatternRemoveCommand commonCutLeadPatternRemoveCommand = new(bool_4: true);
            method_1(commonCutLeadPatternRemoveCommand);
            commonCutLeadPatternRemoveCommand.Execute();
            method_1(new NoneCommand());
        }

        private async void btnCommonCutExplode_Click(object sender, RoutedEventArgs e)
        {
            CommonCutBySelectionCommand command = new();
            method_1(command);
            await command.ExplodeSelectedCommoncutShapesAsync();
            if (camCanvas.CurrentCommand == command)
            {
                method_1(new NoneCommand());
            }
        }

        private async void btnCommonCutBySelectionToolPath_Click(object sender, RoutedEventArgs e)
        {
            List<CommonEnums.OptionDialogTabs> list = new();
            list.Add(CommonEnums.OptionDialogTabs.CuttingPathStrategyWithCommonCut);
            List<CommonEnums.OptionDialogTabs> list2 = list;
            await OpenOptions(FrmOptionDialog.CreateOptions(list2), "Settings");
        }

        private async void method_91(object sender, RoutedEventArgs e)
        {
            List<CommonEnums.OptionDialogTabs> list = new();
            list.Add(CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy);
            list.Add(CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy);
            List<CommonEnums.OptionDialogTabs> list2 = list;
            await OpenOptions(FrmOptionDialog.CreateOptions(list2), "CuttingStrategy");
        }

        private void btnCommonCutBySelection_Click(object sender, RoutedEventArgs e)
        {
            CommonCutBySelectionCommand icommand_ = new();
            method_1(icommand_);
            camCanvas.DataModel.RemoveSelectedObjects();
        }

        private void btnRectangularCommonCut_Click(object sender, RoutedEventArgs e)
        {
            RectangularCommonCutCommand rectangularCommonCutCommand = new();
            rectangularCommonCutCommand.AutoCommonCutEventHandler += method_92;
            method_1(rectangularCommonCutCommand);
            CurrentCommand.Execute();
        }

        private void btnCommonCut_Click(object sender, RoutedEventArgs e)
        {
            CommonCutCommand commonCutCommand = new();
            commonCutCommand.AutoCommonCutEventHandler += method_92;
            method_1(commonCutCommand);
            CurrentCommand.Execute();
        }

        private void method_92()
        {
            bool_1 = true;
            method_134(bool_6: true);
        }

        private async void btnAutoCommonCut_Click(object sender, RoutedEventArgs e)
        {
            if (camCanvas.PartsCollection.Count == 0)
            {
                return;
            }
            CommonCutSelection commonCutInput = new();
            if (OwnerWindow is { } owner)
            {
                CommonCutInput dialog = new(commonCutInput);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
            }
            else
            {
                commonCutInput.Classes.Add("touch");
                await ShowWorkspaceDialog(commonCutInput, LocalizedText.Get("Wpf.commoncutinput.CommonCutInput"),
                    handler => commonCutInput.Finished += handler, commonCutInput.FocusStrategy, width: 380, compact: true);
            }
            if (commonCutInput.SelectedCommonCutType == CommonEnums.CommonCutType.None)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            configuration.CommonCutStrategy = commonCutInput.SelectedCommonCutType;
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            List<NestingShapeGroup> list = new();
            double distanceBetweenShapes = configuration.DistanceBetweenShapes;
            double sheetWidth = configuration.SheetWidth;
            double sheetHeight = configuration.SheetHeight;
            CommonEnums.CommonCutType selectedCommonCutType = commonCutInput.SelectedCommonCutType;
            List<CAMShapeTool> list2 = new();
            List<IPartInfo> list3 = new();
            foreach (SinglePartInfo item3 in camCanvas.PartsCollection.OfType<SinglePartInfo>().ToList())
            {
                if (((IPartInfo)item3).RemainingParts < 2 || ((IPartInfo)item3).Exclude)
                {
                    continue;
                }
                CAMShapeTool cAMShapeTool = ((IPartInfo)item3).Part as CAMShapeTool;
                if (((IPartInfo)item3).Data == null)
                {
                    continue;
                }
                cAMShapeTool.Data = ((IPartInfo)item3).Data;
                AutomaticCommonCut automaticCommonCut = new();
                automaticCommonCut.CurrentCanvas = camCanvas;
                automaticCommonCut.SelectedCommonCutType = selectedCommonCutType;
                automaticCommonCut.ShapeToCommonCut = cAMShapeTool;
                AutomaticCommonCut automaticCommonCut2 = automaticCommonCut;
                automaticCommonCut2.Execute();
                if (automaticCommonCut2.CommonCutShape == null)
                {
                    continue;
                }
                int num = ((IPartInfo)item3).RemainingParts / 2;
                CAMShapeTool commonCutShape = automaticCommonCut2.CommonCutShape;
                NestingHelper.AddRotationsToRealShapes(commonCutShape);
                NestingShapeGroup item = new(commonCutShape, num, distanceBetweenShapes, new RectangleF(0.0, 0.0, sheetWidth, sheetHeight));
                list.Add(item);
                for (int i = 0; i < num; i++)
                {
                    list2.Add(automaticCommonCut2.CommonCutShape.Clone() as CAMShapeTool);
                }
                if (num != 0)
                {
                    int num2 = 1;
                    List<object> list4 = new();
                    int num3 = 2;
                    string item2 = cAMShapeTool.Data as string;
                    if (cAMShapeTool.CAMShapeParam.CommonCutObjects.Count > 0)
                    {
                        CommonCutPartInfo commonCutPartInfo = PartPanelHelper.GetPartInfoFromData(cAMShapeTool.Data as string, camCanvas) as CommonCutPartInfo;
                        num2 = commonCutPartInfo.ParentParts.Values.ElementAt(0);
                        item2 = commonCutPartInfo.ParentParts.Keys.Last().Data;
                    }
                    for (int j = 0; j < num3 * num2; j++)
                    {
                        list4.Add(item2);
                    }
                    CommonCutPartInfo commonCutPartInfo2 = PartPanelHelper.CreateCommonCutPart(automaticCommonCut2.CommonCutShape, list4, automaticCommonCut2.CommonCutTypes, camCanvas);
                    commonCutPartInfo2.NestedParts = num;
                    list3.Add(commonCutPartInfo2);
                }
            }
            list3.ForEach(camCanvas.PartsCollection.Add);
            method_93(list2, list);
        }

        private void method_93(List<CAMShapeTool> list_2, List<NestingShapeGroup> list_3)
        {
            camCanvas.IsAddPart = true;
            list_1 = new List<string>();
            camCanvas.SelectedPanel = SelectedPanel;
            camCanvas.SaveShapesToMultiSheetDirectory();
            Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
            camCanvas.MultiSheetFileNames.ForEach((string string_1) =>
            {
                string item = SheetHelper.TakeSheetBackup(camCanvas, string_1);
                list_1.Add(item);
            });
            method_161();
            SetInterfaceCulture(cadCanvas.ConfigurationSettings.CurrentLanguage);
            if (list_2.Count != 0)
            {
                camCanvas.DisableMouseMove();
                Stopwatch stopwatch = new();
                TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
                method_326();
                nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
                nestingTaskContext_0.NestingProgressChanged += method_56;
                nestingTaskContext_0.NestingCompleted += method_65;
                nestingTaskContext_0.NestingErrorOccured += method_55;
                nestingTaskContext_0.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(list_2, stopwatch);
                camCanvas.isManualNesting = false;
                stopwatch.Start();
                ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
                ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
                ibusyIndicator_1.IsBusy = true;
                nestingTaskContext_0.StartNestingTask(() =>
                {
                    NestingAlgorithmHelper.GetQuickNestingAlgorithm().StartNestingMain(list_3, list_2, camCanvas, nestingTaskContext_0);
                });
            }
        }

        private void btnDeleteConnectedParts_Click(object sender, RoutedEventArgs e)
        {
            method_1(new DeletePartConnectionCommand
            {
                CurrentCanvas = camCanvas
            });
        }

        private void btnConnectPartsManually_Click(object sender, RoutedEventArgs e)
        {
            ConnectPartsManuallyCommand connectPartsManuallyCommand = new();
            connectPartsManuallyCommand.CurrentCanvas = camCanvas;
            connectPartsManuallyCommand.CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape1;
            connectPartsManuallyCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            ConnectPartsManuallyCommand icommand_ = connectPartsManuallyCommand;
            method_1(icommand_);
            CurrentCommand.Execute();
        }

        private async void btnConnectPartsAutomatically_Click(object sender, RoutedEventArgs e)
        {
            if (camCanvas.DataModel.DrawingObjects.Count == 0)
            {
                return;
            }
            ConnectPartsAutomaticallyCommand connectPartsAutomaticallyCommand = new();
            connectPartsAutomaticallyCommand.CurrentCanvas = camCanvas;
            connectPartsAutomaticallyCommand.CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape1;
            connectPartsAutomaticallyCommand.SelectedShapes = camCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
            ConnectPartsAutomaticallyCommand connectPartsAutomaticallyCommand2 = connectPartsAutomaticallyCommand;
            if (!connectPartsAutomaticallyCommand2.CanExecute())
            {
                await camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                return;
            }
            method_1(connectPartsAutomaticallyCommand2);
            TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
            method_326();
            nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
            nestingTaskContext_0.NestingProgressChanged += method_56;
            nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
            {
                ibusyIndicator_1.IsBusy = false;
            };
            nestingTaskContext_0.NestingErrorOccured += (Exception exception_0) =>
            {
                ibusyIndicator_1.IsBusy = false;
                camCanvas.EnableMouseMove();
                method_59(CommonFunction.GetUIMessage("OperationCancelled"));
                if (exception_0 != null)
                {
                    ExceptionHelper.LogError(exception_0);
                }
            };
            ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
            ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
            nestingTaskContext_0.OnShowProgressbar = () =>
            {
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    ibusyIndicator_1.IsBusy = true;
                });
            };
            nestingTaskContext_0.OnHideProgressbar = () =>
            {
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    ibusyIndicator_1.IsBusy = false;
                });
            };
            connectPartsAutomaticallyCommand2.ConnectPartTaskContext = nestingTaskContext_0;
            CurrentCommand.Execute();
        }

        private void btnAutoRemnant_Click(object sender, RoutedEventArgs e)
        {
            using (new OverrideCursor(camCanvas))
            {
                camCanvas.ClearStatusBarMessage();
                method_1(new RemnantCommand(CommandEnums.CommandType.RemnantAuto));
                CurrentCommand.Execute();
                bool_1 = true;
                method_134(bool_6: true);
                method_161();
            }
        }

        private void btnManualRemnant_Click(object sender, RoutedEventArgs e)
        {
            method_1(new RemnantCommand(CommandEnums.CommandType.RemnantManual));
            CurrentCommand.Execute();
        }

        private async void btnSaveRemnant_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RemnantCommand command = new(CommandEnums.CommandType.RemnantSave);
            method_1(command);
            await command.ExecuteAsync();
            method_161();
        }

        private void btnDeleteRemnant_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new RemnantCommand(CommandEnums.CommandType.RemnantDelete));
        }

        private void btnDeleteRemnantAll_Click(object sender, RoutedEventArgs e)
        {
            using (new OverrideCursor(camCanvas))
            {
                camCanvas.ClearStatusBarMessage();
                method_1(new RemnantCommand(CommandEnums.CommandType.RemnantDeleteAll));
                CurrentCommand.Execute();
                method_161();
            }
        }

        private void btnDeleteTextMark_Click(object sender, RoutedEventArgs e)
        {
            method_1(new TextCommandCAM(TextCommand.TextToolsCommandType.TextTool, CommonEnums.TextMarkOperationType.DeleteTextMark));
        }

        private async void btnMaterialMgmt_Click(object sender, RoutedEventArgs e) => await OpenMaterialManagement();

        private void method_100(bool bool_6 = false)
        {
            try
            {
                Configuration configuration = Configuration.GetConfiguration();
                topTools.txtExportDirectoryPath.Text = configuration.ExportDirectoryPath;
                camCanvas.UpdateConfiguration();
                if (camCanvas.MCanvasSize.Height != configuration.SheetHeight || camCanvas.MCanvasSize.Width != configuration.SheetWidth)
                {
                    ManualNesting.SetSheetRectange(camCanvas);
                    if (SelectedPanel != null)
                    {
                        SelectedPanel.SheetSize = new SheetDimensions(camCanvas.MCanvasSize.Width, camCanvas.MCanvasSize.Height);
                    }
                }
                if (configuration.MeasurementUnit != eMeasurementUnit_0 || bool_6)
                {
                    method_162(configuration.MeasurementUnit);
                    eMeasurementUnit_0 = configuration.MeasurementUnit;
                }
                DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString();
                method_101(configuration);
                topTools.txtRotationAngle.Text = configuration.RotationAngle.ToString();
                drawingSurface.SetRulersVisible(configuration.IsRulerVisible);
                UpdateCanvasTheme();

                RefreshInterfaceLanguage();
                topTools.chkUseMicroJointThicknessFromDatabase.IsChecked = !configuration.DoNotUseMicroJointThicknessFromDatabase;
                topTools.txtMicroJointLenght.Text = Math.Round(configuration.MicroJointLength, (configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 2 : 3).ToString();
                topTools.txtMicroJointLenght.IsEnabled = configuration.DoNotUseMicroJointThicknessFromDatabase;
                cadCanvas.SetSnapPointStatus();
                camCanvas.SetSnapPointStatus();
                cadCanvasDx.UpdateFromConfigurationSettings(configuration);
                if (CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam)
                {
                    camCanvasDx.UpdateFromConfigurationSettings(configuration);
                }
                camCanvas.DoInvalidate();
                cadCanvas.DoInvalidate();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void method_101(Configuration configuration_0)
        {
            LeftSheetMargin = configuration_0.SheetLeftMargin.ToString();
            TopSheetMargin = configuration_0.SheetTopMargin.ToString();
            RightSheetMargin = configuration_0.SheetRightMargin.ToString();
            BottomSheetMargin = configuration_0.SheetBottomMargin.ToString();
        }

        private async void btnExportDirctoryBrowse_Click(object sender, RoutedEventArgs e)
        {
            Configuration configuration = Configuration.GetConfiguration();
            string title = LocalizedText.Get("Wpf.ucoptiondialog.ExportDirectory");
            string path = await DialogHelper.SelectDirectoryAsync(OwnerWindow, title, configuration.ExportDirectoryPath, allowNewFolder: false);
            if (Directory.Exists(path))
            {
                configuration.ExportDirectoryPath = path;
                topTools.txtExportDirectoryPath.Text = path;
                Configuration.Save(configuration);
            }
        }

        private async void btnLeadSettings_Click(object sender, RoutedEventArgs e)
        {
            List<CommonEnums.OptionDialogTabs> list = new();
            list.Add(CommonEnums.OptionDialogTabs.LeadInLeadOut);
            list.Add(CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy);
            list.Add(CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy);
            list.Add(CommonEnums.OptionDialogTabs.BevelCut);
            List<CommonEnums.OptionDialogTabs> list2 = list;
            await OpenOptions(FrmOptionDialog.CreateOptions(list2), "Settings");
        }

        private void LaunchSimulator(string path, bool temporaryJob = false)
        {
            if (Application.Current?.ApplicationLifetime is IActivityApplicationLifetime)
            {
                _ = LaunchSimulatorActivity(path, temporaryJob);
                return;
            }

            bool started = false;
            try
            {
                if (!File.Exists(ApplicationPaths.SimulatorExecutable) || !File.Exists(path))
                {
                    DialogHelper.ShowMessage(OwnerWindow, LocalizedText.Get("Program.SimulatorUnavailable"), ProductIdentity.Name);
                    return;
                }

                SimulatorArguments arguments = new(path, CultureInfo.CurrentUICulture.Name, temporaryJob, OpenFilePicker: false);
                using Process process = Process.Start(arguments.CreateStartInfo());
                started = process != null;
            }
            catch (Exception ex)
            {
                ExceptionHelper.LogError(ex);
                DialogHelper.ShowMessage(null, ex.Message, ProductIdentity.Name);
            }
            finally
            {
                if (temporaryJob && !started)
                {
                    ApplicationExtensions.DeleteTemporarySimulationJob(path);
                }
            }
        }

        private async Task LaunchSimulatorActivity(string path, bool temporaryJob)
        {
            try
            {
                if (!File.Exists(path))
                {
                    await ShowWorkspaceMessage(LocalizedText.Get("Program.SimulatorUnavailable"), ProductIdentity.Name,
                        MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }

                SimulationWorkspace view = new();
                view.Classes.Add("touch");
                view.LoadActivityDocument(Path.GetFileName(path), await File.ReadAllTextAsync(path));
                await ShowWorkspaceDialog(view, title: null, subscribeToFinish: _ => { }, focus: null, width: 1200);
            }
            catch (Exception exception)
            {
                ExceptionHelper.LogError(exception);
                await ShowWorkspaceMessage(LocalizedText.Get("Simulation.CannotOpenJob") + Environment.NewLine + exception.Message,
                    ProductIdentity.Name, MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            finally
            {
                if (temporaryJob)
                {
                    ApplicationExtensions.DeleteTemporarySimulationJob(path);
                }
            }
        }

        private void btnSimulation_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                return;
            }
            if (camCanvas.DataModel.DrawingObjects.Count == 0)
            {
                DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("NO_PARTS_AVAILABLE_ON_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (camCanvas.ToolPath.Count < 2 || !camCanvas.IsToolPathCurrent)
            {
                DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_SIMULATION"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            method_1(new SimulationCommand());
            CurrentCommand.Execute();
            SimulationCommand simulationCommand = (SimulationCommand)CurrentCommand;
            using (new OverrideCursor(camCanvas))
            {
                LaunchSimulator(simulationCommand.simulationFileName, temporaryJob: true);
                method_161();
            }
        }

        private void btnSimulationEssi_Click(object sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected)
            {
                return;
            }

            string file = FileManager.SelectFile(GCodeProgram.FileTypes);
            if (file == null)
            {
                return;
            }

            using (new OverrideCursor(camCanvas))
            {
                LaunchSimulator(file);
                method_161();
            }
        }

        private async void qabtnNew_Click(object sender, RoutedEventArgs e)
        {
            if (cadBeforeCorrection != null)
            {
                return;
            }

            await StartNewDocument();
        }

        private async void qabtnOpen_Click(object sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected || cadBeforeCorrection != null)
            {
                return;
            }

            method_311(sideTools.qabtnOpen);
            if (OwnerWindow == null)
            {
                if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
                {
                    await PickCadDrawing();
                }
                else if (!IsCamBusy)
                {
                    await OpenCamNestingDocument();
                }

                return;
            }
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnOpen.HeaderResourceKey);
            }

            method_106();
        }

        private void method_106(CommonEnums.FileExtension[] fileExtension_0 = null)
        {
            OpenFileCommand openFileCommand = new(fileExtension_0);
            openFileCommand.EssiImported += method_107;
            openFileCommand.OpenNesting += method_181;
            method_1(openFileCommand);
            openFileCommand.Execute();
            UpdateDocumentTitle();
            if (openFileCommand.CurrentCanvas is CamCanvas)
            {
                method_17();
                if ((openFileCommand.CurrentCanvas as CamCanvas).ToolPath.Count > 0)
                {
                    bool_1 = true;
                }
                method_134(bool_6: true);
            }
        }

        private void method_107(object sender, OpenFileCommand.EssiImportEventArgs e)
        {
            string fileName = e.FileName;
            bool isNewSheet = e.IsNewSheet;
            bool isAllowAddPartsToPanel = e.IsAllowAddPartsToPanel;
            bool_1 = true;
            UpdateSimulationAvailability();
            fileName = isNewSheet ? SheetHelper.GetFileName() : SelectedPanel.Name;
            camCanvas.CurrentSheetName = fileName;
            SheetHelper.SaveSheet(camCanvas);
            if (isNewSheet)
            {
                UcSheetInfo ucSheetInfo = new(fileName, ref camCanvas);
                method_74(ucSheetInfo, fileName);
                pnlMultiSheet.Children.Add(ucSheetInfo);
                SelectedPanel.SetStaticSheetImage();
                SelectedPanel.IsSelected = false;
                SelectedPanel = ucSheetInfo;
            }
            else
            {
                SelectedPanel.SheetSize = new SheetDimensions(camCanvas.MCanvasSize.Width, camCanvas.MCanvasSize.Height);
            }
            camCanvas.SelectedPanel = SelectedPanel;
            if (isAllowAddPartsToPanel)
            {
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    PartPanelHelper.LoadPartsToCamCanvas(camCanvas.GetCurrentCamShapes(), camCanvas, bool_0: false);
                });
            }
            SelectedPanel.IsSelected = true;
            SelectedPanel.SetDynamicSheetImage();
            UpdateDocumentTitle();
            method_17();
        }

        private async void qabtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected)
            {
                return;
            }

            method_311(sideTools.qabtnSave);
            if (OwnerWindow == null && CurrentAppMode == CommonEnums.eApplicationMode.CAD && cadBeforeCorrection == null)
            {
                await SaveCadFromToolbar(saveAs: false);
            }
            else
            {
                method_117();
            }

            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSave.HeaderResourceKey);
        }

        private async void qabtnSaveAs_Click(object sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected)
            {
                return;
            }

            method_311(sideTools.qabtnSaveAs);
            if (OwnerWindow == null && CurrentAppMode == CommonEnums.eApplicationMode.CAD && cadBeforeCorrection == null)
            {
                await SaveCadFromToolbar(saveAs: true);
            }
            else
            {
                method_118();
            }

            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSaveAs.HeaderResourceKey);
        }

        private void qabtnPrint_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnPrint);
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnPrint.HeaderResourceKey);
            PrintCommand command = new();
            if (OwnerWindow == null)
            {
                command.PresentPreview = preview => _ = ShowPrintPreview(preview);
            }

            method_1(command);
            CurrentCommand.Execute();
            method_161();
        }

        private void qabtnExit_Click(object sender, RoutedEventArgs e)
        {
            OwnerWindow?.Close();
        }

        private async Task StartNewDocument()
        {
            switch (CurrentAppMode)
            {
                case CommonEnums.eApplicationMode.CAD:
                    if (!await ConfirmCadReplacement(saveCurrentDxf: true) || IsPipeWorkspaceSelected ||
                        CurrentAppMode != CommonEnums.eApplicationMode.CAD || !this.IsAttachedToVisualTree())
                    {
                        return;
                    }

                    ResetCadDocument();
                    break;
                case CommonEnums.eApplicationMode.CAM:
                case CommonEnums.eApplicationMode.PipeCam:
                    await DeleteSelectedCamSheets();
                    break;
            }
            addPart_0 = null;
            UpdateDocumentTitle();
            MemoryManager.Clean();
        }


        private async void method_117()
        {
            if (cadBeforeCorrection != null)
            {
                await FinishCadCorrection(apply: true);
                return;
            }
            try
            {
                switch (CurrentAppMode)
                {
                    case CommonEnums.eApplicationMode.CAD:
                        {
                            TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
                            string text = Path.GetExtension(cadCanvas.FileName).ToUpperInvariant();
                            bool flag = false;
                            if (text == cadCanvas.GetUIMessage("DXF_FILE_EXT"))
                            {
                                flag = cadCanvas.SaveDXF(bool_6: true);
                            }
                            else if (text == cadCanvas.GetUIMessage("CCA_FILE_EXT"))
                            {
                                flag = cadCanvas.Save();
                            }
                            else
                            {
                                method_118();
                            }
                            if (flag)
                            {
                                cadCanvas.IsDirty = false;
                                string message = DXFImportExportExtended.GetSplineSaveNotice(cadCanvas.FileName, cadCanvas.DataModel.DrawingObjects)
                                    ?? CommonFunction.GetUIMessage("FILES_SAVED");
                                if (OwnerWindow is { } owner)
                                {
                                    DialogHelper.ShowMessage(owner, message, string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    await ShowWorkspaceMessage(message, FindText("LPB_Save"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                                }
                            }
                            break;
                        }
                    case CommonEnums.eApplicationMode.CAM:
                    case CommonEnums.eApplicationMode.PipeCam:
                        {
                            string text = Path.GetExtension(camCanvas.FileName).ToUpperInvariant();
                            if (text == camCanvas.GetUIMessage("ESSI_FILE_EXT"))
                            {
                                camCanvas.SaveEssi();
                                camCanvas.IsDirty = false;
                            }
                            else if (text == camCanvas.GetUIMessage("CCM_FILE_EXT"))
                            {
                                camCanvas.SaveCam();
                                camCanvas.IsDirty = false;
                            }
                            else
                            {
                                method_118();
                            }
                            break;
                        }
                }
                UpdateDocumentTitle();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private bool method_118()
        {
            if (cadBeforeCorrection != null)
            {
                return false;
            }

            bool flag = false;
            try
            {
                Configuration configuration = Configuration.GetConfiguration();
                switch (CurrentAppMode)
                {
                    case CommonEnums.eApplicationMode.CAD:
                        {
                            if (cadCanvas.DataModel.DrawingObjects.Count == 0)
                            {
                                return false;
                            }
                            string string_ = string.Empty;
                            string splineNotice = null;
                            TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
                            if (cadCanvas.DataModel.SelectedCount != 0)
                            {
                                IEnumerable<IDrawObject> selectedObjects = cadCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Image);
                                if (!selectedObjects.IsNullOrEmpty())
                                {
                                    flag = cadCanvas.SaveCadCommon(ref string_, out splineNotice, selectedObjects.ToList());
                                }
                            }
                            else
                            {
                                flag = cadCanvas.SaveCadCommon(ref string_, out splineNotice);
                            }
                            if (flag)
                            {
                                if (!string.IsNullOrEmpty(string_))
                                {
                                    string directoryName = Path.GetDirectoryName(string_);
                                    configuration.OpenFileDialogFolderPath = directoryName;
                                    Configuration.Save(configuration);
                                    Configuration.ReadAndUpdateLastJobConfig();
                                }
                                DialogHelper.ShowMessage(OwnerWindow, splineNotice ?? CommonFunction.GetUIMessage("FILES_SAVED"),
                                    string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                                cadCanvas.IsDirty = false;

                            }
                            break;
                        }
                    case CommonEnums.eApplicationMode.CAM:
                    case CommonEnums.eApplicationMode.PipeCam:
                        {
                            if (pnlMultiSheet.Children.Count == 0)
                            {
                                return false;
                            }
                            if (camCanvas.RemnantShapes != null && camCanvas.RemnantShapes.Count > 0)
                            {
                                List<RemnantTool> list = camCanvas.RemnantShapes.Where((RemnantTool remnantTool_0) => remnantTool_0.IsValidRemnant).ToList();
                                if (list != null && list.Count > 0)
                                {
                                    bool flag2 = false;
                                    if (Enumerable.Count(camCanvas.ToolPath, (LeadPoint leadPoint_0) => leadPoint_0 is RemnantLeadPoint) == 0)
                                    {
                                        flag2 = true;
                                    }
                                    if (!flag2)
                                    {
                                        foreach (RemnantTool item in list)
                                        {
                                            int num = camCanvas.ToolPath.FindLeadPointIndex(item);
                                            if (num == -1)
                                            {
                                                flag2 = true;
                                                break;
                                            }
                                        }
                                    }
                                    if (flag2)
                                    {
                                        MessageBoxResult dialogResult = DialogHelper.ShowMessage(OwnerWindow, string.Format("{0} {1}", CommonFunction.GetUIMessage("REMNANT_HAS_NO_TOOLPATH"), CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_IT")), CommonFunction.GetUIMessage("SAVE"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                        if (dialogResult != MessageBoxResult.Yes)
                                        {
                                            return false;
                                        }
                                    }
                                }
                            }
                            flag = SaveCamWorkspace(CurrentAppMode, closing: false);
                            break;
                        }
                }
                UpdateDocumentTitle();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return flag;
        }

        private void ResetCadDocument()
        {
            ReleaseCadSaveDestination();
            TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
            cadCanvas.CurrentCommand.Cancel();
            cadCanvas.DataModel.ClearAllRTree();
            cadCanvas.DataModel.DeleteAllObject();
            cadCanvas.DataModel.UndoRedoBuffer.Clear();
            cadCanvas.DataModel.UndoRedoBuffer.Dirty = false;
            cadCanvas.IsDirty = false;
            cadCanvas.SetCommand(new NoneCommand());
            cadCanvasDx.ResetToNew();
            cadCanvas.DoInvalidate();
            cadCanvas.FileName = cadCanvas.GetUIMessage("DEFAULT_FILE_NAME");
            method_304();
            method_17();
            IDrawObject.ResetToNewFile();
        }

        private void UpdateDocumentTitle()
        {
            if (OwnerWindow is not { } owner || CurrentAppMode == CommonEnums.eApplicationMode.PipeCad)
            {
                return;
            }

            string path = CurrentAppMode == CommonEnums.eApplicationMode.CAD ? cadCanvas.FileName : camCanvas.FileName;
            string productTitle = ProductIdentity.Name;
            owner.Title = string.IsNullOrEmpty(path) || path == camCanvas.GetUIMessage("DEFAULT_FILE_NAME")
                ? productTitle
                : $"{productTitle} - [{Path.GetFileName(path)}]";
        }

        private bool camWorkspaceChanged;

        internal void ConfirmClosing(object sender, WindowClosingEventArgs e)
        {
            if (cadBeforeCorrection != null)
            {
                e.Cancel = true;
                return;
            }
            if (ibusyIndicator_0?.IsBusy == true || IsCamBusy)
            {
                e.Cancel = DialogHelper.ShowMessage(OwnerWindow, FindText("AppCloseConfirmationMessageForPendingTask"),
                    ProductIdentity.Name, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != MessageBoxResult.Yes;
                return;
            }

            bool saveCad = cadCanvas.DataModel.UndoRedoBuffer.Dirty;
            bool saveCam = camWorkspaceChanged || camCanvas.DataModel.UndoRedoBuffer.Dirty;
            if (!saveCad && !saveCam)
            {
                return;
            }

            MessageBoxResult answer = DialogHelper.ShowMessage(OwnerWindow, FindText("AppCloseConfirmationMessage"),
                ProductIdentity.Name, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == MessageBoxResult.No)
            {
                return;
            }

            e.Cancel = true;
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                if (saveCad && !SaveCadOnClose())
                {
                    return;
                }
                CommonEnums.eApplicationMode camMode = CurrentAppMode == CommonEnums.eApplicationMode.PipeCam
                    ? CurrentAppMode : CommonEnums.eApplicationMode.CAM;
                e.Cancel = saveCam && !SaveCamWorkspace(camMode, closing: true);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private bool SaveCadOnClose(bool saveCurrentDxf = false)
        {
            TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
            string originalPath = cadCanvas.FileName;
            string savedPath = string.Empty;
            string splineNotice = null;
            bool saveInPlace = saveCurrentDxf && string.Equals(Path.GetExtension(originalPath), ".dxf", StringComparison.OrdinalIgnoreCase);
            bool saved = saveInPlace
                ? cadCanvas.SaveDXF(bool_6: true)
                : cadCanvas.SaveCadCommon(ref savedPath, out splineNotice);
            if (saved && saveInPlace)
            {
                splineNotice = DXFImportExportExtended.GetSplineSaveNotice(originalPath, cadCanvas.DataModel.DrawingObjects);
            }

            if (!saved)
            {
                cadCanvas.FileName = originalPath;
                return false;
            }
            if (splineNotice != null)
            {
                DialogHelper.ShowMessage(OwnerWindow, splineNotice, string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }

            cadCanvas.IsDirty = false;
            UpdateDocumentTitle();
            return true;
        }

        private bool SaveCamWorkspace(CommonEnums.eApplicationMode mode, bool closing)
        {
            SaveCamFileCommand command = new(mode)
            {
                WorkspaceOnly = closing,
                SaveNesting = name => SaveCamNesting(name, showSuccess: !closing),
                GCodeWritten = GCodeExportCompleted
            };
            camCanvas.SetCommand(command);
            command.Execute();
            if (command.WorkspaceSaved)
            {
                camWorkspaceChanged = false;
                camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                camCanvas.IsDirty = false;
            }
            return command.WorkspaceSaved;
        }

        private async void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            if (OwnerWindow is { } owner)
            {
                About dialog = new();
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
            }
            else
            {
                AboutContent about = new();
                about.Classes.Add("touch");
                await ShowWorkspaceDialog(about, about.Title,
                    handler => about.Finished += handler, about.FocusCloseButton, width: 440, compact: true);
            }
        }

        private void btnShapeProperty_Click(object sender, RoutedEventArgs e)
        {
            PropertyCommand propertyCommand = new(cadCanvas);
            method_1(propertyCommand);
            propertyCommand.Execute();
        }

        private void method_134(bool bool_6)
        {
            UpdateSimulationAvailability();
            if (bool_1)
            {
                topTools.btnAutoToolPah.IsEnabled = true;
                topTools.btnRepeatOnIdenicalParts.IsEnabled = true;
                topTools.btnMoveLead.IsEnabled = true;
                topTools.btnDeleteLead.IsEnabled = true;
            }
            else
            {
                topTools.btnAutoToolPah.IsEnabled = false;
                topTools.btnRepeatOnIdenicalParts.IsEnabled = false;
                topTools.btnMoveLead.IsEnabled = false;
                topTools.btnDeleteLead.IsEnabled = false;
            }
            sideTools.btnAutonestRemaningShape.IsEnabled = bool_6;
            topTools.btnAutoToolPah.IsEnabled = bool_6;
            topTools.btnManualCutOrer.IsEnabled = bool_6;
            topTools.btnManualPartCutOrer.IsEnabled = bool_6;
            topTools.btnCleanToolPath.IsEnabled = bool_6;
            topTools.btnMoveLead.IsEnabled = bool_6;
            topTools.btnDeleteLead.IsEnabled = bool_6;
            topTools.btnRepeatOnIdenicalParts.IsEnabled = bool_6;
            topTools.btnModifyLead.IsEnabled = bool_6;
            topTools.btnConvertLead.IsEnabled = bool_6;
            topTools.btnAutoRemnant.IsEnabled = bool_6;
            topTools.btnManualRemnant.IsEnabled = bool_6;
            topTools.btnDeleteRemnant.IsEnabled = bool_6;
            topTools.btnDeleteRemnantAll.IsEnabled = bool_6;
            topTools.btnSaveRemnant.IsEnabled = bool_6;
            topTools.btnManualCutOrer.IsEnabled = bool_6;
            topTools.btnManualPartCutOrer.IsEnabled = bool_6;
            topTools.btnConnectPartsAutomatically.IsEnabled = bool_6;
            topTools.btnConnectPartsManually.IsEnabled = bool_6;
            topTools.btnDeleteConnectedParts.IsEnabled = bool_6;
            topTools.btnDeleteConnectedPartsAll.IsEnabled = bool_6;
            topTools.btnCommonCut.IsEnabled = bool_6;
            topTools.btnAutoCommonCut.IsEnabled = bool_6;
            topTools.btnAutoCommonCutPartCutOrer.IsEnabled = bool_6;
            topTools.btnAutoLoop.IsEnabled = bool_6;
            topTools.btnManualLoop.IsEnabled = bool_6;
            topTools.btnDeleteLoop.IsEnabled = bool_6;
            topTools.btnDeleteLoops.IsEnabled = bool_6;
            topTools.btnMicroJoint.IsEnabled = bool_6;
            topTools.btnDeleteMicroJoint.IsEnabled = bool_6;
            topTools.btnDeleteMicroJointAll.IsEnabled = bool_6;
            topTools.btnCommonCutBySelection.IsEnabled = bool_6;
            topTools.btnCommonCutExplode.IsEnabled = bool_6;
            topTools.btnCommonCutByPattern.IsEnabled = bool_6;
            topTools.btnCommonCutByPatternPathRemove.IsEnabled = bool_6;
            topTools.btnCommonCutByPatternRemove.IsEnabled = bool_6;
            topTools.btnCommonCutBySelectionToolPath.IsEnabled = bool_6;
            topTools.btnRectangularCommonCut.IsEnabled = bool_6;
            topTools.btnBevel.IsEnabled = bool_6;
            topTools.btnBevelDelete.IsEnabled = bool_6;
            topTools.btnSelectBevelEdge.IsEnabled = bool_6;
            topTools.btnLastCutEdge.IsEnabled = bool_6;
            topTools.btnBevelPiercing.IsEnabled = bool_6;
            topTools.btnManualCutOnlyBevelEdge.IsEnabled = bool_6;
            topTools.btnModifyLoop.IsEnabled = bool_6;
            topTools.btnToolPathCuttingStrategy.IsEnabled = bool_6;
            if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME")))
            {
                string text = Path.GetExtension(camCanvas.FileName).ToUpperInvariant();
                if (text == camCanvas.GetUIMessage("ESSI_FILE_EXT"))
                {
                    topTools.btnRepeatOnIdenicalParts.IsEnabled = false;
                    topTools.btnMakeGroup.IsEnabled = false;
                }
            }
            topTools.btnDeleteTextMark.IsEnabled = bool_6;
        }

        private void ThemeMenu_Click(string mode)
        {
            try
            {
                AppTheme.Select(Enum.Parse<AppThemeMode>(mode));
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
                ExceptionHelper.LogError(ex);
            }
            ribbonMain1.UpdateThemeMenu(AppTheme.Mode.ToString());
        }

        private void RefreshRibbonResources()
        {
            FlowDirection flowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft
                ? Avalonia.Media.FlowDirection.RightToLeft : Avalonia.Media.FlowDirection.LeftToRight;
            topTools.FlowDirection = sideTools.FlowDirection = flowDirection;
            camWorkspacePanel.FlowDirection = drawingStatusBar.FlowDirection = flowDirection;
            DialogHelper.ApplyThemeResources(workspace);
            DialogHelper.ApplyThemeResources(ribbonMain1);
            DialogHelper.ApplyLocalizedResources(ribbonMain1, "mainwindow");
            DialogHelper.ApplyThemeResources(sideTools);
            DialogHelper.ApplyLocalizedResources(sideTools, "mainwindow");
            DialogHelper.ApplyThemeResources(topTools);
            DialogHelper.ApplyLocalizedResources(topTools, "mainwindow");
            topTools.RefreshTouchLabels();
            ribbonMain1.UpdateThemeMenu(AppTheme.Mode.ToString());
            ribbonMain1.UpdateVisibilityTooltip();
        }

        private void OnAppThemeChanged(object sender, EventArgs e)
        {
            RefreshRibbonResources();
            if (pipeWorkspaceHeader != null)
            {
                DialogHelper.ApplyThemeResources(pipeWorkspaceHeader);
            }

            DialogHelper.ApplyThemeResources(ucBevelCuttingSequence);
            RefreshDrawingSurfaceResources();
            UpdateCanvasTheme();
            RefreshStatusBarResources();
            RefreshCamWorkspaceResources();
            camPartStrip.RefreshPreviews();
            camSheetStrip.RefreshPreviews();
        }

        private void RefreshDrawingSurfaceResources()
        {
            DialogHelper.ApplyThemeResources(cadCanvasDx);
            DialogHelper.ApplyThemeResources(camCanvasDx);
            DialogHelper.ApplyLocalizedResources(camCanvasDx, "mainwindow");
            cadCanvasDx.ProgressOverlay.RefreshText();
            camCanvasDx.ProgressOverlay.RefreshText();
        }

        private void UpdateCanvasTheme()
        {
            Configuration cadSettings = cadCanvas.ConfigurationSettings;
            ThemeColors rulerPalette = new(AppTheme.IsDark);
            Color rulerBackground = Avalonia.Media.Color.FromUInt32(0xff000000 | rulerPalette.Surface);
            Color rulerForeground = Avalonia.Media.Color.FromUInt32(0xff000000 | rulerPalette.Muted);
            Color rulerTracking = CanvasTheme.Ink(cadSettings.CrossHairLinesColor, rulerBackground);
            Color rulerNegative = CanvasTheme.Ink(Avalonia.Media.Colors.Blue, rulerBackground);
            hruler.SetPalette(rulerBackground, rulerForeground, rulerTracking, rulerNegative);
            vruler.SetPalette(rulerBackground, rulerForeground, rulerTracking, rulerNegative);

            cadCanvasDx.RefreshTheme();
            camCanvasDx.RefreshTheme();
            cadCanvas.DoInvalidate();
            camCanvas.DoInvalidate();
        }

        private void RefreshInterfaceLanguage()
        {
            CommonEnums.eLanguare language = Configuration.GetConfiguration().CurrentLanguage;
            if (language == eLanguare_0)
            {
                return;
            }

            SetInterfaceCulture(language);
            cadCanvas.UpdateConfiguration();
            DialogHelper.ApplyLocalizedResources(this, "mainwindow");
            method_11();
            RefreshDrawingSurfaceResources();
            RefreshStatusBarResources();
            RefreshCamWorkspaceResources();
            RefreshBevelCuttingSequence();
            RefreshRibbonResources();
            ucImageOpacity.SetLanguangeDictionary();
            eLanguare_0 = language;
        }

        private void SetInterfaceCulture(CommonEnums.eLanguare eLanguare_1)
        {
            switch (eLanguare_1)
            {
                default:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
                    break;
                case CommonEnums.eLanguare.Turkey:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("tr-TR");
                    break;
                case CommonEnums.eLanguare.Russian:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU");
                    break;
                case CommonEnums.eLanguare.Hungarian:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("hu-HU");
                    break;
                case CommonEnums.eLanguare.Polish:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("pl-PL");
                    break;
                case CommonEnums.eLanguare.Arabic:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-AE");
                    break;
                case CommonEnums.eLanguare.Portugese:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("pt-PT");
                    break;
                case CommonEnums.eLanguare.Spanish:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");
                    break;
                case CommonEnums.eLanguare.German:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo("de-DE");
                    break;
            }
        }

        private async Task OpenCadDxf(string path)
        {
            if (await cadCanvas.ReadDXFAsync(path,
                (bounds, target) => OpenFileCommand.ResolveMissingDxfUnits(OwnerWindow, bounds, target)))
            {
                UpdateDocumentTitle();
                method_17();
            }
            FocusDrawingInput();
        }

        private void method_151(string string_1)
        {
            cadCanvas.ReadImageFile(string_1);
            UpdateDocumentTitle();
            method_17();
        }

        private void method_161()
        {
            method_1(new NoneCommand());
        }

        private void method_162(CommonEnums.eMeasurementUnit measurementUnit)
        {
            CommonEnums.eMeasurementUnit previousUnit = CommonConstants.CurrentMeasurementUnit;
            method_163(measurementUnit);
            Point origin = cadCanvasDx.PointToScreen(new Point(0, 0));
            switch (measurementUnit)
            {
                case CommonEnums.eMeasurementUnit.MM:
                    if (previousUnit == CommonEnums.eMeasurementUnit.INCH)
                    {
                        float scale = cadCanvasDx.GetZoomValue();
                        cadCanvasDx.Zoom((float)origin.X, (float)origin.Y, (1f - scale) / scale * 100f);
                    }
                    MaterialDataProvider.SetDbForMm();
                    break;
                case CommonEnums.eMeasurementUnit.INCH:
                    if (previousUnit == CommonEnums.eMeasurementUnit.MM)
                    {
                        cadCanvasDx.Zoom((float)origin.X, (float)origin.Y, 2540f);
                    }

                    MaterialDataProvider.SetDbForInch();
                    break;
            }
            cadCanvas.DoInvalidate();
            camCanvas.DoInvalidate();
        }

        private void method_163(CommonEnums.eMeasurementUnit eMeasurementUnit_1)
        {
            CommonConstants.Update(eMeasurementUnit_1);
            method_0(nameof(CamPanelUnit));
            if (camWorkspacePanel != null)
            {
                camWorkspacePanel.Resources["CamPanelUnit"] = CamPanelUnit;
            }
        }

        private void qabtnUndo_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnUndo);
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnUndo.HeaderResourceKey);
            }
            method_164();
        }

        private void qabtnRedo_Click(object sender, RoutedEventArgs e)
        {
            method_311(sideTools.qabtnRedo);
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnRedo.HeaderResourceKey);
            }
            method_165();
        }

        private void method_164()
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD && cadCanvas.CurrentCommand is DrawCommand)
            {
                (cadCanvas.CurrentCommand as DrawCommand).UpdateLayerGeometry();
                if (!cadCanvas.DataModel.CanUndo())
                {
                    return;
                }
                if (cadCanvas.DataModel.UndoRedoBuffer.GetLastUndoCommand() is UndoRedoAdd undoRedoAdd && cadCanvas.NewDrawingObject != null)
                {
                    IDrawObject firstDrawingObject = undoRedoAdd.GetFirstDrawingObject();
                    if (firstDrawingObject == null)
                    {
                        return;
                    }
                    UnitPoint point = firstDrawingObject.ShapeParam.Points.First();
                    cadCanvas.NewDrawingObject.ShapeParam.SetPoint(0, point);
                }
                TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
                cadCanvas.DataModel.DoUndo(cadCanvas);
                cadCanvas.DoInvalidate();
            }
            else
            {
                method_166(CommonEnums.eCommandType.Undo);
            }
        }

        private void method_165()
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD && cadCanvas.CurrentCommand is DrawCommand)
            {
                if (!cadCanvas.DataModel.CanRedo())
                {
                    return;
                }
                if (cadCanvas.DataModel.UndoRedoBuffer.GetLastRedoCommand() is UndoRedoAdd undoRedoAdd && cadCanvas.NewDrawingObject != null)
                {
                    IDrawObject firstDrawingObject = undoRedoAdd.GetFirstDrawingObject();
                    if (firstDrawingObject == null)
                    {
                        return;
                    }
                    UnitPoint point = firstDrawingObject.ShapeParam.Points.Last();
                    cadCanvas.NewDrawingObject.ShapeParam.SetPoint(0, point);
                }
                cadCanvas.DataModel.DoRedo(cadCanvas);
                cadCanvas.DoInvalidate();
            }
            else
            {
                method_166(CommonEnums.eCommandType.Redo);
            }
        }

        private void method_166(CommonEnums.eCommandType eCommandType_0)
        {
            method_1(new UndoRedoCommand(eCommandType_0));
            CurrentCommand.Execute();
            method_101(Configuration.GetConfiguration());
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam)
            {
                camCanvas.SetCurrentCommandFromPreviousCommand();
            }
        }

        private static bool smethod_3(string string_1)
        {
            int num = 0;
            while (true)
            {
                if (num < string_1.Length)
                {
                    char c = string_1[num];
                    if (c != '.' && !char.IsNumber(c))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return true;
            }
            return false;
        }

        private void txtRotationAngle_PreviewTextInput(object sender, Avalonia.Input.TextInputEventArgs e)
        {
            e.Handled = !smethod_3(e.Text);
        }

        private void txtRotationAngle_LostKeyboardFocus()
        {
            if (double.TryParse(topTools.txtRotationAngle.Text, out double result))
            {
                cadCanvas.ConfigurationSettings.RotationAngle = result;
                Configuration.Save(cadCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            else
            {
                topTools.txtRotationAngle.Text = cadCanvas.ConfigurationSettings.RotationAngle.ToString();
            }
        }

        private void txtMicroJointLenght_LostKeyboardFocus()
        {
            if (double.TryParse(topTools.txtMicroJointLenght.Text, out double result) && result > 0.0)
            {
                camCanvas.ConfigurationSettings.MicroJointLength = result;
                Configuration.Save(camCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            else
            {
                topTools.txtMicroJointLenght.Text = Math.Round(camCanvas.ConfigurationSettings.MicroJointLength, (camCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 2 : 3).ToString();
            }
        }

        private void btnAutonestRemaningShape_Click(object sender, RoutedEventArgs e)
        {
            method_61();
        }

        private void method_175(object sender, RoutedEventArgs e)
        {
            method_1(new RedefineSheetSizeCommand());
            CurrentCommand.Execute();
        }

        private void btnSaveSheetStock_Click(object sender, RoutedEventArgs e)
        {
        }

        private bool SaveCamNesting(string name, bool showSuccess)
        {
            if (!method_177(camCanvas, name))
            {
                DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return false;
            }
            if (showSuccess)
            {
                DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("SHEET_NESTING_SAVED"), "", MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            return true;
        }

        private bool method_177(CamCanvas canvas, string name)
        {
            string directory = ApplicationExtensions.SheetStockHoldingDirectory();
            Directory.CreateDirectory(directory);
            canvas.SaveShapesToMultiSheetDirectory();
            int activeIndex = canvas.CurrentSheetIndex;
            string previousGroup = canvas.NestingGroupId;
            bool multipleSheets = canvas.MultiSheetFileNames.Count > 1;
            try
            {
                canvas.NestingGroupId = Guid.NewGuid().ToString();
                for (int i = 0; i < canvas.MultiSheetFileNames.Count; i++)
                {
                    if (multipleSheets)
                    {
                        if (!SheetHelper.LoadSheet(canvas.MultiSheetFileNames[i], out SheetInfo sheet))
                        {
                            return false;
                        }
                        canvas.ClearAll();
                        SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
                        SheetHelper.SetCanvasSize(canvas, sheet);
                    }
                    string stockName = method_178(name, ".ssh", directory, i + 1);
                    if (!method_179(stockName, Path.Combine(directory, stockName + ".ssh"), canvas))
                    {
                        return false;
                    }
                }
                return true;
            }
            finally
            {
                if (multipleSheets)
                {
                    RestoreStockSaveSheet(canvas, activeIndex);
                }
                canvas.NestingGroupId = previousGroup;
            }
        }

        private static void RestoreStockSaveSheet(CamCanvas canvas, int index)
        {
            if (SheetHelper.LoadSheet(canvas.MultiSheetFileNames[index], out SheetInfo sheet))
            {
                canvas.ClearAll();
                SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
                SheetHelper.SetCanvasSize(canvas, sheet);
                canvas.DoInvalidate();
            }
        }

        private string method_178(string string_1, string string_2, string string_3, int int_1)
        {
            int num = 0;
            string text = (int_1 < 0) ? string_1 : (string_1 + "-" + int_1);
            string text2 = text;
            string path = Path.Combine(string_3, text2 + string_2);
            while (File.Exists(path))
            {
                num++;
                text2 = text + "-" + num;
                path = Path.Combine(string_3, text2 + string_2);
            }
            return text2;
        }

        private bool method_179(string stockName, string metadataPath, CamCanvas canvas)
        {
            Configuration settings = canvas.ConfigurationSettings;
            DataSet machine = new MachineMaster().FetchByMachineID(settings.MachineId);
            if (machine.Tables[0].Rows.Count == 0)
            {
                return false;
            }
            DataSet material = new MaterialMaster().FetchByMaterialID(settings.MaterialId);
            DataSet materialType = new MaterialType().FetchByMaterialTypeID(settings.MaterialTypeId);
            DataSet thickness = new MaterialThickness().FetchByMaterialThicknessID(settings.MaterialThicknessId);
            string nestPath = Path.Combine(Path.GetDirectoryName(metadataPath), Guid.NewGuid().ToString("N") + ".nest");
            SheetStockDetails stock = new()
            {
                MachineId = settings.MachineId,
                MachineName = machine.Tables[0].Rows[0]["MachineType"].ToString(),
                StockSheetId = canvas.StockSheetId,
                Code = stockName,
                Height = settings.SheetHeight,
                Width = settings.SheetWidth,
                MaterialId = settings.MaterialId,
                MaterialName = Convert.ToString(material.Tables[0].Rows[0]["MaterialName"]),
                MaterialTypeId = settings.MaterialTypeId,
                MaterialThicknessId = settings.MaterialThicknessId,
                MaterialTypeName = Convert.ToString(materialType.Tables[0].Rows[0]["MaterialTypeName"]),
                MaterialThicknessName = thickness.Tables[0].Rows[0]["Thickness"].ToString().ConvertToDoubleSafe(),
                MeasurementUnit = settings.MeasurementUnit,
                Quantity = canvas.CurrentSheetReplicateCount,
                SheetFilePath = Path.GetFileName(nestPath),
                IsRemnant = canvas.RemnantShape != null || !canvas.RemnantShapes.IsNullOrEmpty()
            };
            string temporaryMetadata = Path.ChangeExtension(nestPath, ".tmp");
            bool saved = false;
            try
            {
                if (!SheetHelper.SaveNestedSheet(canvas, nestPath) || !SerializationHelper.ProtoSerialize(stock, temporaryMetadata))
                {
                    return false;
                }
                File.Move(temporaryMetadata, metadataPath);
                saved = true;
                return true;
            }
            finally
            {
                if (!saved)
                {
                    File.Delete(temporaryMetadata);
                    File.Delete(nestPath);
                }
            }
        }

        private void btnOpenSheetStock_Click(object sender, RoutedEventArgs e)
        {
        }

        private async void method_181(object sender, OpenFileCommand.OpenNestingEventArgs e)
        {
            List<SheetInfo> sheets = e.SelectedFiles.Select(SheetHelper.LoadSheet).Where(sheet => sheet != null).ToList();
            await OpenNestingSheets(sheets, e.MaterialThicknessId, e.SelectedSSHFiles);
        }

        private async Task OpenNestingSheets(List<SheetInfo> sheets, int materialThicknessId, List<SheetStockDetails> selectedStock,
            UcSheetInfo unusedStartupSheet = null)
        {
            bool hasToolPathOrRemnants = sheets.Any(sheet =>
                sheet.ToolPath?.Count > 1 || sheet.RemnantTool != null || !sheet.RemnantTools.IsNullOrEmpty());
            bool flag2 = false;
            if (hasToolPathOrRemnants && !VerifyStartup)
            {
                string message = CommonFunction.GetUIMessage("DO_YOU_WANT_TO_LOAD_REMANT_TOOLPATH");
                string title = CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION");
                MessageBoxResult dialogResult = OwnerWindow is { } owner
                    ? DialogHelper.ShowMessage(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    : await ShowWorkspaceMessage(message, title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dialogResult == MessageBoxResult.Cancel)
                {
                    return;
                }

                if (dialogResult == MessageBoxResult.Yes)
                {
                    flag2 = true;
                }
            }
            foreach (SheetInfo item in sheets)
            {
                item.ApplyStoredContourOffsets();
                if (!flag2)
                {
                    item.RemnantTool = null;
                    item.RemnantTools = null;
                    item.ToolPath?.Clear();
                }
                if (!string.IsNullOrEmpty(item.NestingGroupId))
                {
                    bool flag3 = false;
                    if (camCanvas.PartsCollection.Count == 0)
                    {
                        method_183(selectedStock);
                    }
                    foreach (string multiSheetFileName in camCanvas.MultiSheetFileNames)
                    {
                        SheetHelper.LoadSheet(multiSheetFileName, out SheetInfo sheetInfo_2);
                        if (sheetInfo_2 == null || string.IsNullOrEmpty(sheetInfo_2.NestingGroupId) || !sheetInfo_2.NestingGroupId.Equals(item.NestingGroupId))
                        {
                            continue;
                        }
                        foreach (IPartInfo item2 in item.PartsColletion)
                        {
                            if (item2 is GroupedPartInfo)
                            {
                                continue;
                            }
                            foreach (IPartInfo item3 in camCanvas.PartsCollection)
                            {
                                if (!(item3 is GroupedPartInfo) && item3.Part.Id.Equals(item2.Part.Id))
                                {
                                    item3.NestedParts += item2.NestedParts * item.ReplicationCount;
                                }
                            }
                        }
                        flag3 = true;
                        break;
                    }
                    if (flag3)
                    {
                        method_184(camCanvas, item);
                    }
                    else
                    {
                        method_185(camCanvas, item, materialThicknessId);
                    }
                }
                else
                {
                    method_185(camCanvas, item, materialThicknessId);
                }
                SheetHelper.LoadSheetMarginsToCanvas(camCanvas, item);
                SheetHelper.LoadPartSpacingToCanvas(camCanvas, item);
                int num = 1;
                string path = camCanvas.MultiSheetFileNames.Count + 1 + ".CCM";
                string text = Path.Combine(ApplicationPaths.MultiSheetDirectory, path);
                while (File.Exists(text))
                {
                    num++;
                    path = camCanvas.MultiSheetFileNames.Count + num + ".CCM";
                    text = Path.Combine(ApplicationPaths.MultiSheetDirectory, path);
                }
                item.FileName = text;
                bool saved = SheetHelper.SaveSheet(item);
                if (unusedStartupSheet != null)
                {
                    if (!saved)
                    {
                        camCanvas.PartsCollection.Clear();
                        method_70(unusedStartupSheet);
                        if (!VerifyStartup)
                        {
                            await ShowCamJobMessage(CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"),
                                CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION"), MessageBoxIcon.Error);
                        }

                        return;
                    }
                    pnlMultiSheet.Children.Remove(unusedStartupSheet);
                    camCanvas.MultiSheetFileNames.Remove(unusedStartupSheet.Name);
                    FileManager.DeleteFile(unusedStartupSheet.Name);
                    SheetHelper.LoadUndoRedoBufferToCanvas(camCanvas, item);
                    camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                    unusedStartupSheet = null;
                }
                UcSheetInfo ucSheetInfo = new(text, ref camCanvas);
                method_74(ucSheetInfo, text);
                pnlMultiSheet.Children.Add(ucSheetInfo);
                SelectedPanel.IsSelected = false;
                SelectedPanel = ucSheetInfo;
                camCanvas.SelectedPanel = SelectedPanel;
                camCanvas.CurrentSheetName = SelectedPanel.Name;
                SelectedPanel.IsSelected = true;
                ManualNesting.SetSheetRectange(camCanvas);
                SelectedPanel.SheetRepeatCount = camCanvas.CurrentSheetReplicateCount;
                SelectedPanel.SetDynamicSheetImage();
                method_134(bool_6: true);
            }
            string machineType = MachineMasterDataProvider.GetMachineMasterDataProvider().GetMachineType(camCanvas.ConfigurationSettings.MachineId);
            camCanvas.ConfigurationSettings.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(machineType?.ToUpper() ?? string.Empty);
            camCanvas.CalculateRemnantSheetArea();
            method_81();
            method_161();
        }

        private void method_182(string string_1, string string_2, string string_3, string string_4)
        {
            string text = FindText("Machine");
            string text2 = FindText("Material");
            string text3 = FindText("MaterialType");
            string text4 = FindText("Thickness");
            if (double.TryParse(string_4, NumberStyles.Float, CultureInfo.InvariantCulture, out double thickness))
            {
                string_4 = thickness.ToString(CultureInfo.CurrentUICulture) + " " + CamPanelUnit;
            }
            CamJobSummary = string.Join(" · ", new[] { string_1, string_2, string_3, string_4 }
                .Where(value => !string.IsNullOrWhiteSpace(value)));
            SheetInfoToopTip = "  " + text + ": " + string_1 + Environment.NewLine + "  " + text2 + ": " + string_2 + Environment.NewLine + "  " + text3 + ": " + string_3 + Environment.NewLine + "  " + text4 + ": " + string_4;
        }

        private void method_183(List<SheetStockDetails> list_2)
        {
            CamJobSummary = string.Empty;
            SheetInfoToopTip = "";
            try
            {
                SheetStockDetails sheetStockDetails = list_2.FirstOrDefault();
                if (sheetStockDetails != null)
                {
                    string materialName = sheetStockDetails.MaterialName;
                    string string_ = sheetStockDetails.MaterialThicknessName.ToString();
                    string materialTypeName = sheetStockDetails.MaterialTypeName;
                    string string_2;
                    if (sheetStockDetails.MachineName == null)
                    {
                        MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
                        string machineId = materialMasterDataProvider.GetMachineId(sheetStockDetails.MaterialId);
                        int machineId2 = Convert.ToInt32(machineId);
                        MachineMasterDataProvider machineMasterDataProvider = MachineMasterDataProvider.GetMachineMasterDataProvider();
                        string_2 = machineMasterDataProvider.GetMachineType(machineId2);
                        sheetStockDetails.MachineId = machineId2;
                    }
                    else
                    {
                        string_2 = sheetStockDetails.MachineName;
                    }
                    method_182(string_2, materialName, materialTypeName, string_);
                    Configuration configuration = Configuration.GetConfiguration();
                    configuration.MaterialId = sheetStockDetails.MaterialId;
                    configuration.MaterialThicknessId = sheetStockDetails.MaterialThicknessId;
                    configuration.MaterialTypeId = sheetStockDetails.MaterialTypeId;
                    configuration.MachineId = sheetStockDetails.MachineId;
                    Configuration.Save(configuration);
                    Configuration.ReadAndUpdateLastJobConfig();
                }
            }
            catch
            {
                CamJobSummary = string.Empty;
                SheetInfoToopTip = string.Empty;
            }
        }

        private void method_184(CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0)
        {
            wpfcamCanvas_0.SaveShapesToMultiSheetDirectory();
            wpfcamCanvas_0.ClearAll();
            wpfcamCanvas_0.OriginPoint = sheetInfo_0.OriginPoint;
            wpfcamCanvas_0.NestingGroupId = sheetInfo_0.NestingGroupId;
            wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
            wpfcamCanvas_0.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
            List<CompositeDimensionTool> allDimensionShapes = sheetInfo_0.GetAllDimensionShapes();
            if (!allDimensionShapes.IsNullOrEmpty())
            {
                wpfcamCanvas_0.DataModel.DimensionLayer.AddObject(allDimensionShapes.Cast<IDrawObject>().ToList());
            }
            wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
            wpfcamCanvas_0.StockSheetId = sheetInfo_0.StockSheetId;
            SheetHelper.SetCanvasSize(wpfcamCanvas_0, sheetInfo_0);
            wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
            wpfcamCanvas_0.RebuildCanvasGeometry();
            wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
            foreach (IPartInfo ipartInfo_0 in sheetInfo_0.PartsColletion)
            {
                if (ipartInfo_0 is GroupedPartInfo)
                {
                    continue;
                }
                foreach (IPartInfo item in wpfcamCanvas_0.PartsCollection)
                {
                    if (item is GroupedPartInfo || !item.Part.Id.Equals(ipartInfo_0.Part.Id))
                    {
                        continue;
                    }
                    List<CAMShapeTool> list = (from camshapeTool_0 in wpfcamCanvas_0.GetCamShapes()
                                               where camshapeTool_0.Data != null && camshapeTool_0.Data.Equals(ipartInfo_0.Data)
                                               select camshapeTool_0).ToList();
                    foreach (CAMShapeTool item2 in list)
                    {
                        item2.Data = item.Data;
                    }
                    ipartInfo_0.Data = item.Data;
                }
            }
            method_186();
            wpfcamCanvas_0.DoInvalidate();
        }

        private void method_185(CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_1)
        {
            double num = Convert.ToDouble(new MaterialThickness().GetOffSetValueforSelectedThicknessId(int_1));
            if (wpfcamCanvas_0.MultiSheetFileNames.Count == 0)
            {
                pnlMultiSheet.Children.Clear();
            }
            else
            {
                wpfcamCanvas_0.SaveShapesToMultiSheetDirectory();
            }
            wpfcamCanvas_0.ClearAll();
            wpfcamCanvas_0.OriginPoint = sheetInfo_0.OriginPoint;
            wpfcamCanvas_0.NestingGroupId = sheetInfo_0.NestingGroupId;
            wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
            wpfcamCanvas_0.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
            List<CompositeDimensionTool> allDimensionShapes = sheetInfo_0.GetAllDimensionShapes();
            if (!allDimensionShapes.IsNullOrEmpty())
            {
                wpfcamCanvas_0.DataModel.DimensionLayer.AddObject(allDimensionShapes.Cast<IDrawObject>().ToList());
            }
            wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
            wpfcamCanvas_0.StockSheetId = sheetInfo_0.StockSheetId;
            SheetHelper.SetCanvasSize(wpfcamCanvas_0, sheetInfo_0);
            if (sheetInfo_0.PartsColletion != null)
            {
                PartPanelHelper.MergePartsCollection(sheetInfo_0.PartsColletion, wpfcamCanvas_0, num);
                wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
                wpfcamCanvas_0.RebuildCanvasGeometry();
                wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
            }
            method_186();
            wpfcamCanvas_0.DoInvalidate();
        }

        private void method_186()
        {
            List<UsedPortionTool> existingUsedPortionTools = RemnantHelper.GetExistingUsedPortionTools(camCanvas);
            List<RemnantTool> list = RemnantHelper.ResolveRemnants(null, camCanvas.RemnantShapes, existingUsedPortionTools, camCanvas.CanvasRect, camCanvas.ConfigurationSettings.LeadCuttingOffset);
            if (list == null || camCanvas.RemnantShapes == null)
            {
                return;
            }
            bool flag = false;
            ToolPath toolPath_0 = camCanvas.ToolPath;
            if (toolPath_0 != null)
            {
                List<LeadPoint> list_0 = toolPath_0.Where((LeadPoint leadPoint_0) => leadPoint_0 is RemnantLeadPoint).ToList();
                if (list_0 != null && list_0.Count > 0)
                {
                    flag = true;
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        list_0.ForEach((LeadPoint leadPoint_0) =>
                        {
                            toolPath_0.Remove(leadPoint_0);
                        });
                    });
                }
            }
            camCanvas.DeleteAllRemnant();
            camCanvas.AddRemnants(list);
            if (flag && camCanvas.RemnantShapes != null && camCanvas.RemnantShapes.Count > 0)
            {
                LeadHelper.InitializeLeadValidationParameters(camCanvas);
                LeadHelper.SetLeadValidationParameters();
                camCanvas.ToolPath.GenerateToolPathAsPerSequence();
            }
        }

        private async void btnCost_Click(object sender, RoutedEventArgs e) => await OpenConsumableCosts(OwnerWindow);

        private async void method_188(object sender, RoutedEventArgs e)
        {
            CommonEnums.eMeasurementUnit measurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit;
            bool isFillPartsWithColor = camCanvas.ConfigurationSettings.IsFillPartsWithColor;
            List<CommonEnums.OptionDialogTabs> list = new();
            list.Add(CommonEnums.OptionDialogTabs.Display);
            list.Add(CommonEnums.OptionDialogTabs.ObjectSnap);
            List<CommonEnums.OptionDialogTabs> list2 = list;
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam)
            {
                list2.Add(CommonEnums.OptionDialogTabs.PDFSettings);
                list2.Add(CommonEnums.OptionDialogTabs.LeadInLeadOut);
                list2.Add(CommonEnums.OptionDialogTabs.BevelCut);
                list2.Add(CommonEnums.OptionDialogTabs.SheetPosition);
                list2.Add(CommonEnums.OptionDialogTabs.FileManagement);
                list2.Add(CommonEnums.OptionDialogTabs.ExcelExportSetting);
            }
            list2.Add(CommonEnums.OptionDialogTabs.Tolerances);
            List<IPartInfo> list_ = camCanvas.ActivePartsCollection.ToList();
            UcOptionDialog options = FrmOptionDialog.CreateOptions(list2, list_, autosave: true);
            options.MakeSheetOptionsDisable();
            options.CamCanvas = CurrentAppMode is CommonEnums.eApplicationMode.CAM or CommonEnums.eApplicationMode.PipeCam
                ? camCanvas : null;
            CommonEnums.eMeasurementUnit eMeasurementUnit_0 = camCanvas.ConfigurationSettings.MeasurementUnit;
            void OnLanguageChanged(object sender, EventArgs args)
            {
                RefreshInterfaceLanguage();
                ucDrawingInputControlBase_0?.SetLanguangeDictionary();
            }
            void OnSettingsChanged(object sender, EventArgs args)
            {
                method_100();
                if (eMeasurementUnit_0 != Configuration.GetConfiguration().MeasurementUnit)
                {
                    method_189(eMeasurementUnit_0);
                }
                if (!cadCanvas.ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable)
                {
                    TemporaryTrackSnapPointHelper.ClearTemporaryTrackingPointsAndObjects(cadCanvas);
                }
                if (!cadCanvas.ConfigurationSettings.IsCrossHairLinesVisible)
                {
                    TemporaryTrackSnapPointHelper.ClearCrossHairLines(cadCanvas);
                }
                else
                {
                    TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(cadCanvas);
                }
                if (ucDrawingInputControlBase_0 != null)
                {
                    ucDrawingInputControlBase_0.SetLanguangeDictionary();
                }
                method_25();
                if (options.IsShowBevelSideChanged || options.IsShowBevelTopChanged || options.IsShowBevelBottomChanged)
                {
                    camCanvas.ToolPath.UpdateToolPathDrawing();
                    camCanvas.DataModel.ActiveLayer.IsDirty = true;
                }
                UpdateInteractionModes();
            }
            options.WorkspaceLanguageChanged += OnLanguageChanged;
            options.SettingsChanged += OnSettingsChanged;
            try
            {
                await OpenOptions(options, "Settings", autosave: true);
            }
            finally
            {
                options.WorkspaceLanguageChanged -= OnLanguageChanged;
                options.SettingsChanged -= OnSettingsChanged;
            }
            if ((CurrentAppMode != CommonEnums.eApplicationMode.CAM && CurrentAppMode != CommonEnums.eApplicationMode.PipeCam) || camCanvas == null)
            {
                return;
            }
            if (camCanvas.ToolPath != null)
            {
                camCanvas.ToolPath.UpdateToolPathDrawing();
            }
            if (measurementUnit != camCanvas.ConfigurationSettings.MeasurementUnit)
            {
                camCanvas.RebuildCanvasGeometry();
            }
            if (isFillPartsWithColor != camCanvas.ConfigurationSettings.IsFillPartsWithColor)
            {
                List<IPartInfo> list3 = camCanvas.PartsCollection.ToList();
                camCanvas.PartsCollection.Clear();
                list3.ForEach((IPartInfo ipartInfo_0) =>
                {
                    camCanvas.PartsCollection.Add(ipartInfo_0);
                });
            }
            if (SelectedPanel != null)
            {
                SelectedPanel.SetDynamicSheetImage();
            }
            camCanvas.DoInvalidate();
        }

        private void method_189(CommonEnums.eMeasurementUnit eMeasurementUnit_1)
        {
            try
            {
                double factorForMeasurementUnitConversion = ConversionHelper.GetFactorForMeasurementUnitConversion(eMeasurementUnit_1);
                if (pnlMultiSheet != null)
                {
                    foreach (object child in pnlMultiSheet.Children)
                    {
                        if (child is UcSheetInfo)
                        {
                            UcSheetInfo ucSheetInfo = child as UcSheetInfo;
                            ucSheetInfo.UpdateSheetSize(ucSheetInfo.SheetSize.Width * factorForMeasurementUnitConversion, ucSheetInfo.SheetSize.Height * factorForMeasurementUnitConversion);
                            string name = ucSheetInfo.Name;
                            if (SheetHelper.LoadSheet(name, out SheetInfo sheetInfo_) && sheetInfo_ != null)
                            {
                                sheetInfo_.SheetSize = new System.Drawing.SizeF((float)ucSheetInfo.SheetSize.Width, (float)ucSheetInfo.SheetSize.Height);
                                SheetHelper.SaveSheet(sheetInfo_);
                            }
                        }
                    }
                    return;
                }
                if (SelectedPanel != null)
                {
                    SelectedPanel.SetDynamicSheetImage();
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private async void btnStandardShapeLib_Click(object sender, RoutedEventArgs e)
        {
            method_311(topTools.btnStandardShapeLib);
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnStandardShapeLib.HeaderResourceKey);
                await InsertStandardPart();
            }
        }

        private async Task InsertStandardPart()
        {
            StandardPartGallery gallery = null;
            try
            {
                camCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("SHAPELIBRARY"), cadCanvas.GetStatusBarMessage("SELECT_SHAPE"));
                gallery = new StandardPartGallery(StandardPartWindowMode.CAD) { CurrentCanvas = cadCanvas };
                if (OwnerWindow is { } owner)
                {
                    await gallery.ShowInWindow(owner);
                    owner.Activate();
                }
                else
                {
                    await ShowStandardParts(gallery);
                }
                List<List<IDrawObject>> list = gallery.AddedParts.Select(part => part.DrawingShapes).ToList();
                if (list.IsNullOrEmpty())
                {
                    return;
                }
                cadCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                list.ForEach((List<IDrawObject> list_2) =>
                {
                    list_2.ForEach((IDrawObject idrawObject_0) =>
                    {
                        RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(cadCanvas.DataModel.DrawingObjects);
                        CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
                        RectangleF boundingBox = cAMShapeTool.BoundingBox;
                        UnitPoint unitPoint_ = new(boundingRectangle.X - boundingBox.X, boundingRectangle.Bottom - boundingBox.Top);
                        cAMShapeTool.MoveShape(unitPoint_);
                        cAMShapeTool.UpdateMeasurementsAndLocation();
                        List<CloseShapeTool> allCloseShapes = ShapeHelper.GetAllCloseShapes(cAMShapeTool.CAMShapeParam, CommonEnums.eArc3PDirection.kCW);
                        allCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
                        {
                            closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject drawObject) =>
                            {
                                drawObject.IsSelected = false;
                                cadCanvas.DataModel.AddObject(cadCanvas.DataModel.ActiveLayer, drawObject);
                            });
                        });
                    });
                });
                cadCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                method_17();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            finally
            {
                gallery?.DisposeResources();
                cadCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("IDLE_MODE"));
            }
        }

        private void CamAddSheet_Click(object sender, RoutedEventArgs e)
        {
            if (IsPipeCamPanel)
            {
                method_321(sender, e);
            }
            else
            {
                AddCamSheet();
            }
        }

        private void CamSheetSize_Click(object sender, RoutedEventArgs e)
        {
            if (IsPipeCamPanel)
            {
                method_322(sender, e);
            }
            else
            {
                method_175(sender, e);
            }
        }

        private async void CamSheetMargins_Click(object sender, RoutedEventArgs e) =>
            await EditCamSheetMargins(IsPipeCamPanel);

        private void CamCuttingStrategy_Click(object sender, RoutedEventArgs e)
        {
            if (IsPipeCamPanel)
            {
                method_325(sender, e);
            }
            else
            {
                method_91(sender, e);
            }
        }

        private void btnMicroJoint_Click(object sender, RoutedEventArgs e)
        {
            method_1(new MicroJointCommand());
        }

        private void btnDeleteMicroJoint_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new DeleteMicroJointCommand());
        }

        private void btnSpline_Click(object sender, RoutedEventArgs e)
        {
            method_32(CommonEnums.eShape.Spline, topTools.btnSpline);
        }

        private void btnDeleteMicroJointAll_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new DeleteMicroJointAllCommand());
            camCanvas.CurrentCommand.Execute();
        }

        private void btnDeleteConnectedPartsAll_Click(object sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            method_1(new DeletePartConnectionAllCommand());
            camCanvas.CurrentCommand.Execute();
        }

        public void OpenCADContextMenu()
        {
            canvasContextMenu?.Close();
            bool commandInProgress = CurrentCommand is not (null or NoneCommand or SelectCommand);
            cadCanvas.DisableMouseMove();
            OpenCanvasContextMenu(cadCanvasDx, method_203(commandInProgress), () =>
            {
                cadCanvas.EnableMouseMove();
                if (OwnerWindow?.IsActive != false)
                {
                    FocusDrawingInput();
                }
            });
        }

        public void OpenCAMContextMenu()
        {
            canvasContextMenu?.Close();
            if (CurrentCommand is null or MoveCommand or RotateCommand or ManualNestingCommand or CopyCommand or CopyAsArrayCommand or ZoomCommand)
            {
                return;
            }

            if (CurrentCommand is NoneCommand)
            {
                method_1(new SelectCommand());
            }

            bool hasToolPath = camCanvas.ToolPath.Any(point => point is not OriginLeadPoint);
            camCanvas.DisableMouseMove();
            OpenCanvasContextMenu(camCanvasDx, method_204(hasToolPath), camCanvas.EnableMouseMove);
        }

        private void OpenCanvasContextMenu(DrawingCanvasControl surface, CanvasContextMenu menu, Action onClose)
        {
            canvasContextMenu = menu;
            menu.Closed += (_, _) =>
            {
                if (canvasContextMenu == menu)
                {
                    canvasContextMenu = null;
                }

                onClose();
            };
            menu.Open(surface);
            if (!menu.IsOpen && canvasContextMenu == menu)
            {
                canvasContextMenu = null;
                onClose();
            }
        }

        private CanvasContextMenu CreateCanvasContextMenu()
        {
            CanvasContextMenu menu = new() { Placement = PlacementMode.Pointer };
            DialogHelper.ApplyThemeResources(menu);
            menu.Background = (Avalonia.Media.IBrush)menu.Resources["ThemeSurface"];
            menu.BorderBrush = (Avalonia.Media.IBrush)menu.Resources["ThemeBorder"];
            menu.Foreground = (Avalonia.Media.IBrush)menu.Resources["ThemeText"];
            return menu;
        }

        private void AddCanvasMenuItem(ItemsControl menu, object header, EventHandler<RoutedEventArgs> command,
            bool enabled = true, string iconName = null)
        {
            CanvasMenuItem item = new() { Header = header, IsEnabled = enabled };
            if (iconName != null && menu is CanvasContextMenu contextMenu)
            {
                item.Icon = new AvaloniaCommandIcon
                {
                    IconName = iconName,
                    Foreground = contextMenu.Foreground,
                    Width = 16,
                    Height = 16
                };
            }
            item.Click += (_, _) => Dispatcher.UIThread.Post(() => command(this, new RoutedEventArgs()), DispatcherPriority.Normal);
            menu.Items.Add(item);
        }

        private CanvasContextMenu method_203(bool commandInProgress)
        {
            CanvasContextMenu menu = CreateCanvasContextMenu();
            if (commandInProgress)
            {
                AddCanvasMenuItem(menu, FindText("Enter"), method_228, cadCanvas.CurrentCommand.CanCompleteExecution);
                AddCanvasMenuItem(menu, FindText("Cancel"), CancelCommand, cadCanvas.CurrentCommand.CanCancelExecution);
                menu.Items.Add(new Separator());
            }
            else if (repeatDrawingCommand != null && !string.IsNullOrEmpty(repeatDrawingCommandResourceKey))
            {
                string repeat = $"{FindText("Repeat")} {FindText(repeatDrawingCommandResourceKey)}".Trim();
                AddCanvasMenuItem(menu, repeat, method_229);
                menu.Items.Add(new Separator());
            }

            bool ready = !commandInProgress;
            AddCanvasMenuItem(menu, FindText("LPB_DeleteShape"), qabtnDeleteShape_Click, ready, "deletered");
            AddCanvasMenuItem(menu, FindText("ZoomWindowContextMenu"), stbtnZoomWindow_Click, ready, "zoomwindow");
            AddCanvasMenuItem(menu, FindText("Undo"), qabtnUndo_Click, ready, "undo");
            AddCanvasMenuItem(menu, FindText("Redo"), qabtnRedo_Click, ready, "redo");
            AddCanvasMenuItem(menu, FindText("LPB_MoveShape"), qabtnMoveShape_Click, ready, "move");
            AddCanvasMenuItem(menu, FindText("CopyShapeContextMenu"), qabtnCopyShape_Click, ready, "copy-shape");
            AddCanvasMenuItem(menu, FindText("LPB_RotateShape"), qabtnRotateWithAngleCAD_Click, ready, "rotate");
            AddCanvasMenuItem(menu, FindText("SmartDimensionContextMenu"), qabtnSmartDimension_Click, ready, "smart-dimensions");
            AddCanvasMenuItem(menu, FindText("Calculator"), method_231, ready, "calculator");
            menu.Items.Add(new Separator());
            object snapStatus = FindText(cadCanvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable ? "On" : "Off");
            AddCanvasMenuItem(menu, $"{FindText("ObjectSnap")} : {snapStatus}", method_230, ready);
            AddCanvasMenuItem(menu, FindText("Properties"), method_88, cadCanvas.DataModel.SelectedCount > 0);
            if (ready && cadCanvas.DataModel.SelectedCount > 0)
            {
                menu.Items.Add(CreateProductionRoleMenu());
            }

            if (cadBeforeCorrection != null)
            {
                AddCanvasMenuItem(menu, LocalizedText.Get("Workspace.ApplyCorrection"), async (_, _) => await FinishCadCorrection(true), ready);
                AddCanvasMenuItem(menu, LocalizedText.Get("Workspace.CancelCorrection"), async (_, _) => await FinishCadCorrection(false), ready);
            }
            else
            {
                AddCanvasMenuItem(menu, LocalizedText.Get(cadCanvas.DataModel.SelectedCount > 0
                    ? "Workspace.SendSelectionToCam" : "Workspace.SendDrawingToCam"), SendDrawingToCam_Click, ready);
            }

            return menu;
        }

        private CanvasContextMenu method_204(bool hasToolPath)
        {
            CanvasContextMenu menu = CreateCanvasContextMenu();
            method_205(menu);
            string selectionKey = camCanvas.IsBevelEdgeSelectionModeOn ? "SelectObject" : "SelectEdge";
            AddCanvasMenuItem(menu, FindText(selectionKey), btnSelectBevelEdge_Click, !hasToolPath, "mouse-right-click");
            AddCanvasMenuItem(menu, FindText("ExtendLead"), btnModifyLead_Click, hasToolPath, "modify-lead");
            AddCanvasMenuItem(menu, FindText("ConvertToLineArc"), method_235, hasToolPath, "convert-to-line-arc");
            AddCanvasMenuItem(menu, FindText("DeleteLeadInOut"), btnDeleteLead_Click, hasToolPath, "delete-lead");
            AddCanvasMenuItem(menu, FindText("LastCutEdge"), method_236, hasToolPath, "last-cut-edge");
            AddCanvasMenuItem(menu, FindText("OnlyEdgeBevel"), btnManualCutOnlyBevelEdge_Click, iconName: "bevel-edge-lead");
            if (SelectedCamPart() is { } part)
            {
                AddCanvasMenuItem(menu, LocalizedText.Get("Workspace.CopyOriginalToCad"), (_, _) => CopyCamPartToCad(part));
            }

            AddCanvasMenuItem(menu, LocalizedText.Get("Program.Export"), ExportGCode_Click, !IsCamBusy);
            if (lastGCodeOutputs.Count > 0)
            {
                CanvasMenuItem outputs = new() { Header = LocalizedText.Get("Program.SimulateOutput") };
                foreach (string path in lastGCodeOutputs)
                {
                    AddCanvasMenuItem(outputs, Path.GetFileName(path), (_, _) => LaunchSimulator(path), File.Exists(path));
                }

                menu.Items.Add(outputs);
            }
            return menu;
        }

        private void method_205(CanvasContextMenu menu)
        {
            if (!PartSelectionHelper.IsCommandEligible(camCanvas.CurrentCommand))
            {
                return;
            }

            CanvasMenuItem selectionMenu = new() { Header = FindText("SelectionMode") };
            AddCanvasMenuItem(selectionMenu, FindText("Part"), method_207);
            AddCanvasMenuItem(selectionMenu, FindText("Contour"), method_208);
            AddCanvasMenuItem(selectionMenu, FindText("Edge"), method_209);
            menu.Items.Add(selectionMenu);
            menu.Items.Add(new Separator());
        }

        private void method_207(object sender, RoutedEventArgs e)
        {
            PartSelectionHelper.ChangeSelectionMode(CommonEnums.SelectionMode.Part, camCanvas.CurrentCommand);
        }

        private void method_208(object sender, RoutedEventArgs e)
        {
            PartSelectionHelper.ChangeSelectionMode(CommonEnums.SelectionMode.Contour, camCanvas.CurrentCommand);
        }

        private void method_209(object sender, RoutedEventArgs e)
        {
            PartSelectionHelper.ChangeSelectionMode(CommonEnums.SelectionMode.Edge, camCanvas.CurrentCommand);
        }

        private async void method_221(object sender, RoutedEventArgs e)
        {
            if (camCanvas.PartsCollection.Count == 0)
            {
                return;
            }
            List<IPartInfo> list = camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => !ipartInfo_0.IsVisible).ToList();
            List<IPartInfo> list_ = camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0.IsVisible).ToList();
            FrmSortPartsDialog frmSortPartsDialog = new(list_, camCanvas.ConfigurationSettings);
            if (OwnerWindow is { } owner)
            {
                FrmSortPartsDialogWindow dialog = new(frmSortPartsDialog);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
            }
            else
            {
                frmSortPartsDialog.UseTouchLayout();
                frmSortPartsDialog.PresentEmbeddedEditPart = form => _ = PresentEditPartQuantity(form);
                await ShowWorkspaceDialog(frmSortPartsDialog, LocalizedText.Get("Wpf.frmsortpartsdialog.Title"),
                    handler => frmSortPartsDialog.Finished += handler, focus: null, width: 928);
            }
            if (!frmSortPartsDialog.Accepted)
            {
                return;
            }
            List<IPartInfo> sortedPartsCollection = frmSortPartsDialog.GetSortedPartsCollection();
            if (sortedPartsCollection == null || sortedPartsCollection.Count == 0)
            {
                return;
            }
            List<IPartInfo> deletedPartsCollection = frmSortPartsDialog.GetDeletedPartsCollection();
            camCanvas.SetPartSort(CamCanvas.PartSort.Manual);
            camCanvas.PartsCollection.Clear();
            sortedPartsCollection.ForEach((IPartInfo ipartInfo_0) =>
            {
                camCanvas.PartsCollection.Add(ipartInfo_0);
            });
            if (deletedPartsCollection != null && deletedPartsCollection.Count > 0)
            {
                deletedPartsCollection.ForEach((IPartInfo ipartInfo_0) =>
                {
                    ipartInfo_0.IsVisible = false;
                    camCanvas.PartsCollection.Add(ipartInfo_0);
                });
            }
            if (list != null && list.Count > 0)
            {
                list.ForEach((IPartInfo ipartInfo_0) =>
                {
                    camCanvas.PartsCollection.Add(ipartInfo_0);
                });
            }
            List<Tuple<string, string>> updatedPartsColorCollection = frmSortPartsDialog.GetUpdatedPartsColorCollection();
            if (updatedPartsColorCollection != null && updatedPartsColorCollection.Count > 0)
            {
                if (camCanvas.MultiSheetFileNames.Count > 1)
                {
                    for (int num = 0; num < camCanvas.MultiSheetFileNames.Count; num++)
                    {
                        string value = camCanvas.MultiSheetFileNames[num];
                        if (!camCanvas.SelectedPanel.Name.Equals(value, StringComparison.InvariantCultureIgnoreCase) && SheetHelper.LoadSheet(value, out SheetInfo sheetInfo_) && method_222(sheetInfo_.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList(), updatedPartsColorCollection))
                        {
                            SheetHelper.SaveSheet(sheetInfo_);
                        }
                    }
                }
                if (camCanvas.DataModel.ActiveDrawingObjects != null && camCanvas.DataModel.ActiveDrawingObjects.Count > 0)
                {
                    method_222(camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList(), updatedPartsColorCollection);
                }
            }
            SelectedPanel.SetDynamicSheetImage();
            camCanvas.DoInvalidate();
        }

        private bool method_222(List<CAMShapeTool> list_2, List<Tuple<string, string>> list_3)
        {
            if (list_2 != null && list_2.Count != 0)
            {
                bool result = false;
                for (int i = 0; i < list_3.Count; i++)
                {
                    Tuple<string, string> tuple_0 = list_3[i];
                    if (tuple_0 == null)
                    {
                        continue;
                    }
                    List<CAMShapeTool> list = list_2.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == tuple_0.Item1).ToList();
                    if (list != null && list.Count != 0)
                    {
                        list.ForEach((CAMShapeTool camshapeTool_0) =>
                        {
                            camshapeTool_0.DrawingFillColor = tuple_0.Item2;
                        });
                        result = true;
                    }
                }
                return result;
            }
            return false;
        }

        private void method_228(object sender, RoutedEventArgs e)
        {
            cadCanvas.CurrentCommand.Complete();
            cadCanvas.EnableMouseMove();
            method_286(cadCanvas.CurrentCommand);
        }

        private void method_229(object sender, RoutedEventArgs e)
        {
            RepeatDrawingCommand();
            cadCanvas.EnableMouseMove();
        }

        private void RepeatDrawingCommand()
        {
            if (repeatDrawingCommand == null)
            {
                return;
            }

            repeatDrawingCommandButton?.SetCurrentValue(Avalonia.Controls.Primitives.ToggleButton.IsCheckedProperty, false);
            repeatDrawingCommand();
        }

        private void CancelCommand(object sender, RoutedEventArgs e)
        {
            DismissDrawingOverlays();
            CommonCanvas canvas = CurrentAppMode == CommonEnums.eApplicationMode.CAD ? cadCanvas : camCanvas;
            canvas.HandleDrawingKeyDown(DrawingKey.Escape, DrawingModifiers.None);
            UpdateCommandCancellation();
            UpdateInteractionModes();
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                method_304();
                method_286(cadCanvas.CurrentCommand);
            }
            canvas.EnableMouseMove();
        }

        private bool TryCancelRepeatedTool(CommandToolButton button)
        {
            if (button.IsChecked != true || CurrentCommand?.CanCancelExecution != true
                || CurrentCommand is NoneCommand or SelectCommand or ZoomCommand)
            {
                return false;
            }

            CancelCommand(this, null);
            return true;
        }

        private void method_230(object sender, RoutedEventArgs e)
        {
            CommonCanvas canvas = CurrentAppMode == CommonEnums.eApplicationMode.CAD ? cadCanvas : camCanvas;
            canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = !canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable;
            Configuration.Save(canvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            canvas.SetSnapPointStatus();
            canvas.EnableMouseMove();
            UpdateInteractionModes();
        }

        private void method_231(object sender, RoutedEventArgs e)
        {
            if (!TryOpenCalculator())
            {
                DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("CALCULATOR_NOT_FOUND"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
            }
        }

        private static bool TryOpenCalculator()
        {
            string[] commands = OperatingSystem.IsWindows() ? ["calc.exe"]
                : OperatingSystem.IsMacOS() ? ["/usr/bin/open"] : ["gnome-calculator", "kcalc", "galculator", "mate-calc", "xcalc"];
            foreach (string command in commands)
            {
                ProcessStartInfo startInfo = new(command);
                if (OperatingSystem.IsMacOS())
                {
                    startInfo.ArgumentList.Add("-a");
                    startInfo.ArgumentList.Add("Calculator");
                }
                try
                {
                    using Process process = Process.Start(startInfo);
                    if (process != null)
                    {
                        return true;
                    }
                }
                catch (Win32Exception)
                {
                    // Try the next installed calculator.
                }
            }
            return false;
        }

        private void btnConvertLead_Click(object sender, RoutedEventArgs e)
        {
            method_235(sender, e);
        }

        private void method_235(object sender, RoutedEventArgs e)
        {
            ConvertLeadCommand icommand_ = new();
            method_2(icommand_, CommonEnums.eShape.LeadInLeadOut);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void btnLastCutEdge_Click(object sender, RoutedEventArgs e)
        {
            method_236(sender, e);
        }

        private void method_236(object sender, RoutedEventArgs e)
        {
            method_1(new LastCutEdgeCommand());
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void btnBevelPiercing_Click(object sender, RoutedEventArgs e)
        {
            method_237(sender, e);
        }

        private void method_237(object sender, RoutedEventArgs e)
        {
            method_1(new BevelPiercingCommand());
        }

        private async void btnBevel_Click(object sender, RoutedEventArgs e)
        {
            BevelCommand bevelCommand = new();
            method_1(bevelCommand);
            await bevelCommand.ApplyBevel();
            if (!bevelCommand.IsCanceled)
            {
                RefreshBevelCuttingSequence();
            }
        }

        private void btnBevelDelete_Click(object sender, RoutedEventArgs e)
        {
            method_1(new DeleteBevelCommand());
            camCanvas.CurrentCommand.Execute();
        }

        private void btnExtendBevel_Click(object sender, RoutedEventArgs e)
        {
            method_1(new ExtendBevelCommand());
        }

        private void btnManualCutOnlyBevelEdge_Click(object sender, RoutedEventArgs e)
        {
            method_1(new ManualBevelEdgeCutCommand());
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
            camCanvas.CurrentCommand.Execute();
            bool_1 = true;
        }

        private void btnCutEdge_Click(object sender, RoutedEventArgs e)
        {
            method_1(new SetEdgeCutModeCommand(bool_6: true));
            camCanvas.CurrentCommand.Execute();
        }

        private void btnNotCutEdge_Click(object sender, RoutedEventArgs e)
        {
            method_1(new SetEdgeCutModeCommand(bool_6: false));
            camCanvas.CurrentCommand.Execute();
        }

        private void btnMoveOrigin_Click(object sender, RoutedEventArgs e)
        {
            MoveOriginCommand moveOriginCommand = new();
            method_1(moveOriginCommand);
            moveOriginCommand.Execute();
        }

        private void chkUseMicroJointThicknessFromDatabase_Unchecked(object sender, RoutedEventArgs e)
        {
            if (topTools.chkUseMicroJointThicknessFromDatabase.IsChecked == true)
            {
                MaterialThickness materialThickness = new();
                float microJointThicknessValueByThicknessIdAndTypeId = materialThickness.GetMicroJointThicknessValueByThicknessIdAndTypeId(camCanvas.ConfigurationSettings.MaterialTypeId, camCanvas.ConfigurationSettings.MaterialThicknessId);
                topTools.txtMicroJointLenght.Text = microJointThicknessValueByThicknessIdAndTypeId.ToString();
                topTools.txtMicroJointLenght.IsEnabled = false;
                camCanvas.ConfigurationSettings.MicroJointLength = microJointThicknessValueByThicknessIdAndTypeId;
                camCanvas.ConfigurationSettings.DoNotUseMicroJointThicknessFromDatabase = false;
            }
            else
            {
                camCanvas.ConfigurationSettings.DoNotUseMicroJointThicknessFromDatabase = true;
                topTools.txtMicroJointLenght.IsEnabled = true;
            }
            if (ApplicationInfo.ApplicationMode != CommonEnums.eApplicationMode.CAD)
            {
                Configuration.Save(camCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
        }

        private async void OpenInitialDrawing()
        {
            string path = StartupFilePath;
            StartupFilePath = null;
            await OpenStartupFile(path);
            ShowStartupDrawingTip();
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
            {
                cadCanvasDx.FitToWindow(cadCanvas.DataModel.ActiveDrawingObjects);
            }
        }

        private void ShowStartupDrawingTip()
        {
            if (startupDrawingTipHandled || !IsVisible || OwnerWindow is not { } owner)
            {
                return;
            }
            startupDrawingTipHandled = true;
            if (IsPipeWorkspaceSelected)
            {
                return;
            }
            bool isCam = CurrentAppMode is CommonEnums.eApplicationMode.CAM or CommonEnums.eApplicationMode.PipeCam;
            CommonCanvas canvas = isCam ? camCanvas : cadCanvas;
            Configuration settings = canvas.ConfigurationSettings;
            if ((isCam ? settings.CAMMouseRightClickTipShow : settings.CADMouseRightClickTipShow) != true)
            {
                return;
            }
            DialogHelper.ShowOwnedAvaloniaDialog(owner, new UcMouseRightClickTip(canvas));
            if (isCam)
            {
                method_17();
            }
            owner.Focus();
        }

        private async Task EditCamSheetMargins(bool pipe)
        {
            if (IsCamBusy || SelectedPanel is not { } selectedSheet)
            {
                return;
            }

            Configuration configuration = Configuration.GetConfiguration();
            SheetMargins original = new()
            {
                Left = configuration.SheetLeftMargin,
                Right = configuration.SheetRightMargin,
                Top = pipe ? 0 : configuration.SheetTopMargin,
                Bottom = pipe ? 0 : configuration.SheetBottomMargin
            };
            SheetMargins draft = new() { Left = original.Left, Right = original.Right, Top = original.Top, Bottom = original.Bottom };
            CommonEnums.PropertyGridUserControlType type = pipe ? CommonEnums.PropertyGridUserControlType.PipeSheetMargins : CommonEnums.PropertyGridUserControlType.SheetMargins;
            if (!await camCanvas.EditProperties(type, draft) || SheetMarginsEqual(original, draft) || SelectedPanel != selectedSheet)
            {
                return;
            }

            List<CAMShapeTool> parts = camCanvas.GetCamShapes().ToList();
            UnitPoint offset = new(draft.Left - original.Left, draft.Top - original.Top);
            bool movesParts = offset != UnitPoint.Empty && offset != UnitPoint.Null && offset != new UnitPoint(0, 0);
            if (parts.Count > 0 && !PartsFitSheetMargins(draft, parts, offset, movesParts))
            {
                string prompt = $"{FindText("ShapeWillBeOutOfSheet")} {CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE")}";
                if (!await ConfirmSheetChange(prompt, FindText("InvalidSheetMargin"), MessageBoxIcon.Warning))
                {
                    return;
                }
            }
            if (IsCamBusy || SelectedPanel != selectedSheet || !this.IsAttachedToVisualTree())
            {
                return;
            }

            UndoRedoBuffer undo = camCanvas.DataModel.UndoRedoBuffer;
            undo.StartNewCommandBunch();
            try
            {
                if (parts.Count > 0)
                {
                    camCanvas.DeleteAllRemnant();
                    if (movesParts)
                    {
                        foreach (CAMShapeTool part in parts)
                        {
                            part.Move(offset);
                            if (camCanvas.ToolPath.Count > 1)
                            {
                                camCanvas.ToolPath.MoveLeadPoint(part, offset);
                            }
                            else
                            {
                                part.UpdateMeasurementsAndLocation();
                            }
                        }
                        undo.AddCommand(new UndoRedoMove(offset, parts));
                    }
                }
                foreach (UndoRedoSheetMargin command in UndoRedoSheetMargin.Changes(original, draft))
                {
                    undo.AddCommand(command);
                }
            }
            finally
            {
                undo.CompleteCommandBunch();
            }

            configuration.SheetLeftMargin = draft.Left;
            configuration.SheetRightMargin = draft.Right;
            if (!pipe)
            {
                configuration.SheetTopMargin = draft.Top;
                configuration.SheetBottomMargin = draft.Bottom;
            }
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            ManualNesting.SetSheetRectange(camCanvas);
            camCanvas.DoInvalidate();
        }

        private bool PartsFitSheetMargins(SheetMargins margins, List<CAMShapeTool> parts, UnitPoint offset, bool movesParts)
        {
            RectangleLight bounds = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(parts);
            RectangleTool partsRectangle = RectangleTool.GetRectangle(new RectangleParameter(
                new UnitPoint(bounds.Left, bounds.Top), new UnitPoint(bounds.Right, bounds.Bottom),
                new UnitPoint(bounds.Left, bounds.Bottom), new UnitPoint(bounds.Right, bounds.Top), 0));
            if (movesParts)
            {
                partsRectangle.Move(offset);
            }

            RectangleF canvas = camCanvas.CanvasRect;
            RectangleTool sheetRectangle = RectangleTool.GetRectangle(new RectangleParameter(
                new UnitPoint(canvas.X + margins.Left, canvas.Y + margins.Top),
                new UnitPoint(canvas.X + canvas.Width - margins.Right, canvas.Y + canvas.Height - margins.Bottom)));
            if (!sheetRectangle.GetRectangle().Contains(partsRectangle.GetRectangle()))
            {
                return false;
            }

            List<UsedPortionTool> usedPortions = camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
            if (usedPortions.Count == 0)
            {
                return true;
            }

            foreach (CAMShapeTool part in parts)
            {
                CloseShapeTool outer = ShapeHelper.CloneCloseShapeWithSameId(part.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true);
                bool hasBottomBevel = BevelShapeHelper.HasBevelCloseShape(outer, BevelCuttingType.Bottom);
                CloseShapeTool bottom = hasBottomBevel ? outer.BottomBevelCloseShape : null;
                bool bevelsIntersect = hasBottomBevel && ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(outer);
                if (movesParts)
                {
                    outer.Move(offset);
                    bottom?.Move(offset);
                }
                foreach (UsedPortionTool usedPortion in usedPortions)
                {
                    CloseShapeTool usedContour = usedPortion.CAMShapeParam.ClosedShapeOuterLayer;
                    if (CanvasCommandHelper.CheckIntersection(outer, bottom, usedContour, null, bevelsIntersect, hasBottomBevel,
                        bool_3: false, bool_4: false) != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private static bool SheetMarginsEqual(SheetMargins first, SheetMargins second) =>
            first.Top == second.Top && first.Left == second.Left && first.Right == second.Right && first.Bottom == second.Bottom;

        private async Task<bool> ConfirmSheetChange(string prompt, string title, MessageBoxIcon icon)
        {
            MessageBoxResult result = OwnerWindow is { } owner
                ? await DialogHelper.ShowOwnedMessageAsync(owner, prompt, title, MessageBoxButtons.YesNo, icon)
                : await ShowWorkspaceMessage(prompt, title, MessageBoxButtons.YesNo, icon);
            return result == MessageBoxResult.Yes;
        }

        internal static bool TryParseCamPartSpacing(string text, CultureInfo culture, out double value)
        {
            return (double.TryParse(text, NumberStyles.Float, culture, out value) ||
                double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) &&
                value >= 0 && !double.IsInfinity(value);
        }

        private void CommitCamPartSpacing(TextBox field)
        {
            if (camPartSpacingApplying)
            {
                return;
            }

            CamPartSpacingError = !TryParseCamPartSpacing(field.Text, CultureInfo.CurrentUICulture, out double spacing);
            if (CamPartSpacingError)
            {
                return;
            }

            double previousSpacing = Configuration.GetConfiguration().DistanceBetweenShapes;
            if (spacing != previousSpacing)
            {
                Configuration draft = Configuration.Clone();
                draft.DistanceBetweenShapes = spacing;
                camPartSpacingApplying = true;
                try
                {
                    if (!Configuration.TryCommitJobSettings(CurrentAppMode, draft))
                    {
                        field.SetCurrentValue(TextBox.TextProperty, DistanceBwShapes);
                        return;
                    }
                    _ExistingPartSpacing = previousSpacing;
                }
                finally
                {
                    camPartSpacingApplying = false;
                }
            }
            DistanceBwShapes = spacing.ToString(CultureInfo.CurrentUICulture);
            field.SetCurrentValue(TextBox.TextProperty, DistanceBwShapes);
        }

        private void method_279(CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0 = CommandEnums.CommandStatusExtended.Step1)
        {
            ucDrawingInputControlBase_0 = DrawingInputControlHelper.GetOtherInputControl(eCommandType_0, commandStatusExtended_0);
            method_281();
        }

        private void method_280(CommonEnums.eShape eShape_0, CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0 = CommandEnums.CommandStatusExtended.Step1)
        {
            ucDrawingInputControlBase_0 = DrawingInputControlHelper.GetDrawingInputControl(eShape_0, eCommandType_0, commandStatusExtended_0);
            method_281();
        }

        private void method_281()
        {
            cadCanvasDx.SetDrawingInput(ucDrawingInputControlBase_0);
            if (ucDrawingInputControlBase_0 != null)
            {
                Dispatcher.UIThread.Post(FocusDrawingInput, DispatcherPriority.Input);
            }
        }

        private void FocusDrawingInput()
        {
            if (Application.Current?.ApplicationLifetime is IActivityApplicationLifetime)
            {
                return;
            }

            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD && ucDrawingInputControlBase_0?.IsVisible == true)
            {
                ucDrawingInputControlBase_0.FocusInput();
            }
        }

        private void UpdateCommandCancellation()
        {
            ICommand command = CurrentCommand;
            bool canCancel = command?.CanCancelExecution == true && command is not (NoneCommand or SelectCommand or ZoomCommand);
            drawingStatusBar?.SetCommandCancellation(canCancel);
        }

        private UcDrawingInputControlBase method_282()
        {
            return ucDrawingInputControlBase_0;
        }

        private void method_284(UnitPoint point)
        {
            if (CurrentAppMode == CommonEnums.eApplicationMode.CAD
                && DrawingInputControlHelper.CanShowDrawingInputControl(cadCanvas.CurrentCommand))
            {
                cadCanvasDx.PositionDrawingInput(point);
            }
        }

        private void method_285()
        {
            if (ucDrawingInputControlBase_0 == null)
            {
                return;
            }

            ucDrawingInputControlBase_0 = null;
            cadCanvasDx.SetDrawingInput(null);
        }

        private void method_286(ICommand icommand_0)
        {
            if (!DrawingInputControlHelper.CanShowDrawingInputControl(icommand_0))
            {
                method_285();
            }
        }

        private void btnZoomWindowZoomIn_Click(object sender, RoutedEventArgs e)
        {
            DrawingCanvasControl surface = CurrentAppMode == CommonEnums.eApplicationMode.CAD ? cadCanvasDx : camCanvasDx;
            surface.ZoomAt(surface.LastMouseWheelPoint, zoomIn: true);
        }

        private void btnZoomWindowZoomOut_Click(object sender, RoutedEventArgs e)
        {
            DrawingCanvasControl surface = CurrentAppMode == CommonEnums.eApplicationMode.CAD ? cadCanvasDx : camCanvasDx;
            surface.ZoomAt(surface.LastMouseWheelPoint, zoomIn: false);
        }

        private void method_298(CommonEnums.eFlipType eFlipType_0)
        {
            using (new OverrideCursor(camCanvas))
            {
                List<UsedPortionTool> list = camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
                if (!list.IsNullOrEmpty())
                {
                    MirrorHelper.MirrorWholeSheet(eFlipType_0, camCanvas.CanvasRect, list, camCanvas.GetCurrentCamShapes(), camCanvas);
                    CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
                    ManualNesting.SetSheetRectange(camCanvas);
                    SelectedPanel.SetDynamicSheetImage();
                    if (method_300())
                    {
                        camCanvas.ClearSuggestedSnapPoint();
                        camCanvas.SetCommand(new NoneCommand());
                    }
                    camCanvas.DoInvalidate();
                }
            }
        }

        private void method_299(CommonEnums.eRotationDirection eRotationDirection_0)
        {
            using (new OverrideCursor(camCanvas))
            {
                List<UsedPortionTool> list = camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
                if (!list.IsNullOrEmpty())
                {
                    double num = (eRotationDirection_0 != CommonEnums.eRotationDirection.CW) ? 90.0 : (-90.0);
                    RotationHelper.RotateWholeSheet(num, camCanvas.CanvasRect, list, camCanvas.GetCurrentCamShapes(), camCanvas);
                    CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
                    camCanvas.SetSizeOfCanvas(new SheetDimensions(camCanvas.CanvasRect.Height, camCanvas.CanvasRect.Width));
                    camCanvas.RebuildCanvasGeometry();
                    SelectedPanel.SheetSize = new SheetDimensions(camCanvas.MCanvasSize.Width, camCanvas.MCanvasSize.Height);
                    ManualNesting.SetSheetRectange(camCanvas);
                    SelectedPanel.SetDynamicSheetImage();
                    if (method_300())
                    {
                        camCanvas.ClearSuggestedSnapPoint();
                        camCanvas.SetCommand(new NoneCommand());
                    }
                    camCanvas.DoInvalidate();
                }
            }
        }

        private bool method_300()
        {
            if (camCanvas.CurrentCommand is MoveOriginCommand)
            {
                return true;
            }
            return false;
        }

        private void method_301()
        {
            method_304();
        }

        private void method_302(double double_5)
        {
            method_308(double_5);
        }

        private void method_303(bool bool_6)
        {
            try
            {
                if (bool_6)
                {
                    method_309();
                    return;
                }
                method_310();
                method_307();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void method_304()
        {
            ucImageOpacity.IsVisible = method_306();
            method_307();
        }

        private bool method_306()
        {
            if (cadCanvas.DataModel.SelectedCount == 0)
            {
                return false;
            }
            if (!(cadCanvas.CurrentCommand is SelectCommand) && !(cadCanvas.CurrentCommand is MoveCommand))
            {
                return false;
            }
            if (cadCanvas.DataModel.SelectedObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Image))
            {
                return true;
            }
            return false;
        }

        private void method_307()
        {
            if (ucImageOpacity.IsVisible)
            {
                ImageTool imageTool = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().FirstOrDefault();
                if (imageTool != null)
                {
                    ucImageOpacity.SetSliderValue(imageTool.ImageParameter.Opacity);
                }
            }
        }

        private void method_308(double double_5)
        {
            List<ImageTool> list = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().ToList();
            if (!list.IsNullOrEmpty())
            {
                list.ForEach((ImageTool imageTool_0) =>
                {
                    imageTool_0.UpdateOpacity(double_5);
                });
                cadCanvas.DoInvalidate();
            }
        }

        private void method_309()
        {
            List<ImageTool> list = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().ToList();
            if (!list.IsNullOrEmpty())
            {
                list.ForEach((ImageTool imageTool_0) =>
                {
                    imageTool_0.CommitOpacity();
                });
                cadCanvas.DoInvalidate();
            }
        }

        private void method_310()
        {
            List<ImageTool> list = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().ToList();
            if (!list.IsNullOrEmpty())
            {
                list.ForEach((ImageTool imageTool_0) =>
                {
                    imageTool_0.ResetOpacity();
                });
                cadCanvas.DoInvalidate();
            }
        }

        private void method_311(CommandToolButton button)
        {
            repeatDrawingCommandButton = button;
            repeatDrawingCommandResourceKey = button.HeaderResourceKey;
            repeatDrawingCommand = button.InvokeClick;
            if (drawingStatusBar != null)
            {
                string label = !string.IsNullOrEmpty(button.HeaderResourceKey)
                    ? TryFindText(button.HeaderResourceKey)
                    : button.Header;
                string repeat = string.Join(" ", new[] { TryFindText("Repeat"), label }
                    .Where(text => !string.IsNullOrWhiteSpace(text)));
                drawingStatusBar.SetRepeatAction(repeat, RepeatDrawingCommand);
            }
        }

        private void UpdateResponsiveCommandLayout(object sender, SizeChangedEventArgs e)
        {
            ApplyResponsiveCommandLayout(e.NewSize.Width);
            if (e.WidthChanged)
            {
                ribbonMain1?.SetCompact(commandLayout != CommandLayout.Desktop);
            }
        }


        private void method_316(CommonEnums.eApplicationMode eApplicationMode_0)
        {
            switch (eApplicationMode_0)
            {
                case CommonEnums.eApplicationMode.CAD:
                case CommonEnums.eApplicationMode.PipeCad:
                    ribbonMain1.SelectedTabIndex = 0;
                    break;
                case CommonEnums.eApplicationMode.CAM:
                case CommonEnums.eApplicationMode.PipeCam:
                    if (ribbonMain1.SelectedTabIndex == 1)
                    {
                        ribbonMain1.SelectedTabIndex = -1;
                    }
                    ribbonMain1.SelectedTabIndex = 1;
                    break;
            }
        }

        private bool method_317()
        {
            return camCanvas.DataModel.ActiveDrawingObjects.Any();
        }

        private void method_318()
        {
            if (nestingTaskContext_0 == null)
            {
                return;
            }
            if (nestingTaskContext_0.NestingCompletedEventArg != null)
            {
                object addedCamShapes = nestingTaskContext_0.NestingCompletedEventArg.AddedCamShapes;
                if (addedCamShapes != null && addedCamShapes is AddPart && addedCamShapes is AddPart addPart)
                {
                    addPart.Dispose();
                }
            }
            nestingTaskContext_0.Dispose();
        }

        private void qabtnMark_Click(object sender, RoutedEventArgs e)
        {
            MarkingOptionCommand markingOptionCommand = new(CurrentAppMode);
            method_1(markingOptionCommand);
            markingOptionCommand.Execute();
        }

        private void method_321(object sender, RoutedEventArgs e)
        {
            Configuration configuration = Configuration.GetConfiguration();
            NewPipeSheetSize newPipeSheetSize = new();
            newPipeSheetSize.Diameter = configuration.PipeDiameter;
            newPipeSheetSize.Width = configuration.SheetWidth;
            NewPipeSheetSize gparam_ = newPipeSheetSize;
            gparam_ = DialogHelper.GetDialogInputV2(gparam_, bool_0: false);
            if (gparam_ != null)
            {
                SheetDimensions size = gparam_.GetSize();
                method_68(null, size.Width, size.Height);
            }
        }

        private void method_322(object sender, RoutedEventArgs e)
        {
            method_1(new PipeSheetSizeCommand());
            CurrentCommand.Execute();
        }

        private async void method_325(object sender, RoutedEventArgs e)
        {
            List<CommonEnums.PipeOptionDialogTabs> list = new();
            list.Add(CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy);
            List<CommonEnums.PipeOptionDialogTabs> list2 = list;
            FrmPipeOptionDialog frmPipeOptionDialog = new(list2);
            if (OwnerWindow is { } owner)
            {
                DialogHelper.ShowOwnedAvaloniaDialog(owner, frmPipeOptionDialog);
            }
            else
            {
                frmPipeOptionDialog.ucPipesOptionDialog.CamCanvas = camCanvas;
                await PresentHostedWindow(frmPipeOptionDialog);
            }
        }

        private void btnTextMarkCam_Click(object sender, RoutedEventArgs e)
        {
            method_1(new TextCommandCAM(TextCommand.TextToolsCommandType.VectorTextTool, CommonEnums.TextMarkOperationType.InsertTextMark));
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnText.HeaderResourceKey);
        }

        private void btnTestSimulation_Click(object sender, RoutedEventArgs e)
        {
            string file = FileManager.SelectFile(CommonEnums.FileExtension.ESSI);
            if (file != null)
            {
                new ExportEssiCommand().TestsimulationFile(file);
            }
        }

        private void method_326()
        {
            method_318();
        }
    }
}
