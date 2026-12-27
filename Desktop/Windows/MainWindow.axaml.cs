using SteelsFab.Simulator.Core;
using SteelsFab.CadCam;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Controls.RulerControl;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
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
using System.Threading;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.Appearance;
using SteelsFab.Data;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Storage;
using SteelsFab.Localization;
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
using SheetDimensions = SteelsFab.CadCam.Shared.Graphics.Geometry.SizeF;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.Desktop.Windows
{
    internal partial class MainWindow : Window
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

        internal Task InitialDrawingOpened => workspace.InitialDrawingOpened;

        internal bool HasOpenedDrawing(string path)
        {
            return workspace.HasOpenedDrawing(path);
        }
    }

    internal sealed partial class MainWorkspace : UserControl, INotifyPropertyChanged, IDisposable
    {
        private readonly List<UcSheetInfo> ucSheetInfos;

        private bool isMultiSheetSelected;

        private readonly TaskCompletionSource initialDrawingOpened = new();

        /// <summary>Completes once the drawing given at startup has been read, or its reading has failed.</summary>
        internal Task InitialDrawingOpened => initialDrawingOpened.Task;

        private BusyIndicatorManager? busyIndicatorManager;
        private ConvertToArcsCommand? convertToArcs;

        private BusyIndicatorManager otherBusyIndicatorManager = null!;

        private Action? repeatDrawingCommand;
        private CommandToolButton? repeatDrawingCommandButton;
        private string repeatDrawingCommandResourceKey = null!;

        private AddPart? otherAddPart;

        private bool canEditToolPath = true;

        private NestingTaskContext? nestingTaskContext;

        private List<string>? texts;

        private UcPipeOptionDialog? ucPipeOptionDialog;

        private UcDrawingInputControlBase? ucDrawingInputControlBase;

        private CommonEnums.ELanguare currentLanguage = Configuration.GetConfiguration().CurrentLanguage;

        private CommonEnums.EMeasurementUnit otherMeasurementUnit = Configuration.GetConfiguration().MeasurementUnit;

        private string sheetInfoToolTip = null!;

        public static readonly StyledProperty<string> DistanceBwShapesProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(DistanceBwShapes), "0");

        public static readonly StyledProperty<string> LeftSheetMarginProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(LeftSheetMargin), "0");

        public static readonly StyledProperty<string> TopSheetMarginProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(TopSheetMargin), "0");

        public static readonly StyledProperty<string> RightSheetMarginProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(RightSheetMargin), "0");

        public static readonly StyledProperty<string> BottomSheetMarginProperty = AvaloniaProperty.Register<MainWorkspace, string>(nameof(BottomSheetMargin), "0");

        internal static readonly StyledProperty<CommonEnums.EApplicationMode> CurrentAppModeProperty =
            AvaloniaProperty.Register<MainWorkspace, CommonEnums.EApplicationMode>(nameof(CurrentAppMode));

        private bool startupDrawingTipHandled;
        private UcSheetInfo otherUcSheetInfo = null!;

        public string SheetInfoToopTip
        {
            get => sheetInfoToolTip;
            set
            {
                sheetInfoToolTip = value;
                NotifyPropertyChanged(nameof(SheetInfoToopTip));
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
                NotifyPropertyChanged(nameof(CamJobSummary));
                ScheduleCamState();
            }
        }

        public bool CamPartSpacingError
        {
            get => camPartSpacingError;
            private set
            {
                camPartSpacingError = value;
                NotifyPropertyChanged(nameof(CamPartSpacingError));
                camOverlay?.ShowSpacingError(value);
            }
        }

        public static string CamPanelUnit => CommonConstants.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "in" : "mm";

        public bool IsPipeCamPanel => CurrentAppMode == CommonEnums.EApplicationMode.PipeCam;

        public string DistanceBwShapes
        {
            get => GetValue(DistanceBwShapesProperty).ToString();
            set
            {
                _ = SetValue(DistanceBwShapesProperty, value);
                NotifyPropertyChanged(nameof(DistanceBwShapes));
                CamPartSpacingError = false;
                ScheduleCamState();
            }
        }

        public string LeftSheetMargin
        {
            get => GetValue(LeftSheetMarginProperty).ToString(); set => _ = SetValue(LeftSheetMarginProperty, value);
        }

        public string TopSheetMargin
        {
            get => GetValue(TopSheetMarginProperty).ToString(); set => _ = SetValue(TopSheetMarginProperty, value);
        }

        public string RightSheetMargin
        {
            get => GetValue(RightSheetMarginProperty).ToString(); set => _ = SetValue(RightSheetMarginProperty, value);
        }

        public string BottomSheetMargin
        {
            get => GetValue(BottomSheetMarginProperty).ToString(); set => _ = SetValue(BottomSheetMarginProperty, value);
        }

        internal CommonEnums.EApplicationMode CurrentAppMode
        {
            get => GetValue(CurrentAppModeProperty); set => _ = SetValue(CurrentAppModeProperty, value);
        }

        private ICommand CurrentCommand => CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvas.CurrentCommand : camCanvas.CurrentCommand;

        internal UcSheetInfo SelectedPanel
        {
            get => otherUcSheetInfo;
            set
            {
                otherUcSheetInfo = value;
                NotifyPropertyChanged(nameof(SelectedPanel));
                NotifyPropertyChanged(nameof(CanAddCamPart));
                ScheduleCamState();
            }
        }

        public new event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void RunCommand(ICommand command)
        {
            ResetToolSelection();
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.DataModel.ClearTemporaryLayer();
                cadCanvas.SetCommand(command);
                HideInputControlForCommand(cadCanvas.CurrentCommand);
            }
            else
            {
                camCanvas.SetCommand(command);
            }
            UpdateCommandCancellation();
        }

        private void RunDrawingCommand(ICommand command, CommonEnums.EShape eShape)
        {
            ResetToolSelection();
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.DataModel.ClearTemporaryLayer();
                cadCanvas.SetDrawingShape(eShape);
                cadCanvas.SetCommand(command);
                cadCanvas.CurrentCommand.Execute();
                HideInputControlForCommand(cadCanvas.CurrentCommand);
            }
            else
            {
                camCanvas.SetDrawingShape(eShape);
                camCanvas.SetCommand(command);
            }
        }

        private void ResetToolSelection()
        {
            sideTools.ClearSelection();
            topTools.ClearSelection(CurrentAppMode == CommonEnums.EApplicationMode.CAD);
            CloseCommandDrawers();
            UpdateCommandCancellation();
        }

        private void CanvasCommandChanged(object? sender, EventArgs e)
        {
            void UpdateCommandUi()
            {
                ResetToolSelection();
                if (ReferenceEquals(sender, cadCanvas))
                {
                    HideInputControlForCommand(cadCanvas.CurrentCommand);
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
        private UcImageOpacity ImageOpacity => cadCanvasDx.ImageOpacityControl;
        private CanvasContextMenu? canvasContextMenu;
        private readonly RulerControl hruler;
        private readonly RulerControl vruler;
        private PipeWorkspaceHeader? pipeWorkspaceHeader;
        private Pipe.Editors.PipeWorkspace? pipeWorkspace;
        private MainWindowRibbon? ribbonMain;
        private UpdateClient? updateClient;
        private AvailableUpdate? availableUpdate;
        private CancellationTokenSource? updateCancellation;
        private readonly MainWindowSideTools sideTools;
        private readonly MainWindowTopTools topTools;
        private readonly DrawingWorkspaceSurface drawingSurface;
        private readonly MainWindowLayout workspace = new();
        private readonly CadCanvas cadCanvas = new();
        private CamCanvas camCanvas = new();

        private Window OwnerWindow => (TopLevel.GetTopLevel(this) as Window)!;

        public MainWorkspace()
        {
            bool singleSurface = Application.Current?.ApplicationLifetime is IActivityApplicationLifetime;
            Content = singleSurface ? new Grid { Children = { workspace } } : workspace;
            Loaded += InitializeWorkspace;
            SizeChanged += UpdateResponsiveCommandLayout;
            SetInterfaceCulture(currentLanguage);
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
                DialogHelper.PresentInline = (text, title, icon) => _ = ShowWorkspaceMessage(text, title, MessageBoxButtons.Ok, icon);
            }
            camCanvas.Initialize();
            sideTools = new MainWindowSideTools();
            sideTools.TouchShapeProperties.IsVisible = singleSurface;
            topTools = new MainWindowTopTools();
            cadCanvasDx = new CadCanvasControl { CurrentCanvas = cadCanvas };
            camCanvasDx = new CamCanvasControl { CurrentCanvas = camCanvas };
            camCanvasDx.SheetMirrorRequested += MirrorSheet;
            camCanvasDx.SheetRotationRequested += RotateSheet;
            RefreshDrawingSurfaceResources();
            cadCanvas.DirectXCanvas = cadCanvasDx;
            camCanvas.DirectXCanvas = camCanvasDx;
            FontFamily rulerFont = FontFamily.Default;
            camCanvasDx.FontFamily = rulerFont;
            hruler = new RulerControl(cadCanvasDx.CanvasD2D, RulerOrientation.orHorizontal, rulerFont);
            vruler = new RulerControl(cadCanvasDx.CanvasD2D, RulerOrientation.orVertical, rulerFont);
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
            ucSheetInfos = [];
            cadCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.EApplicationMode.CAD);
            AppTheme.Changed += OnAppThemeChanged;
            RefreshRulers();
            AttachCadCanvasCallbacks();
            InitializeCanvases();
            cadCanvas.UpdateConfiguration();
            UpdateCanvasTheme();
            camCanvas.OnManualNestingPartRemoved += CamCanvas_OnManualNestingPartRemoved;
            camCanvas.OnUpdateSheetPreview += UpdateSheetPreview;
            ucBevelCuttingSequence.OnChangeCuttingSequence += SaveBevelCuttingSequence;
            Dispatcher.UIThread.Post(ShowMaterialSummary, DispatcherPriority.ApplicationIdle);
            Configuration configuration = Configuration.GetConfiguration();
            string text = ApplicationPaths.EnsureUserDirectory(camCanvas.ConfigurationSettings.ExportDirectoryPath);
            if (text != camCanvas.ConfigurationSettings.ExportDirectoryPath)
            {
                camCanvas.ConfigurationSettings.ExportDirectoryPath = text;
                Configuration.Save(camCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            DataContext = this;
            cadCanvas.OnCanvasInvalidated += CadCanvas_OnCanvasInvalidated;
            cadCanvasDx.OnMeasurementChange += RefreshViewAfterZoom;
            camCanvasDx.OnMeasurementChange += UpdateBottomZoom;
            // The parts panel takes much of a phone screen; refit so opening it does not hide part of the sheet.
            camCanvasDx.SizeChanged += (_, _) =>
            {
                if (commandLayout == CommandLayout.Phone && CurrentAppMode != CommonEnums.EApplicationMode.CAD)
                {
                    Dispatcher.UIThread.Post(FitCanvasToWindow, DispatcherPriority.Background);
                }
            };
            cadCanvasDx.ViewportPanned += CadViewportPanned;
            SizeChanged += (_, args) => UpdateBottomPanelLayout(args.NewSize.Width, args.NewSize.Height);
            UpdateBottomPanelLayout(Bounds.Width, Bounds.Height);
            InitializeBottomPanel();
            camCanvas.OnCanvasInvalidated += CamCanvas_OnCanvasInvalidated;
            UpdateSimulationAvailability();
            AttachBusyIndicators();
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
            nestingTaskContext?.Dispose();
            convertToArcs?.Dispose();
            GC.SuppressFinalize(this);
        }

        private void SaveBevelCuttingSequence(List<BevelCuttingType> bevelCuttingSequence)
        {
            camCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence = bevelCuttingSequence;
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
                NotifyPropertyChanged(nameof(IsPipeCamPanel));
                RefreshCamSheetActionCaptions();
                ResetBottomCoordinates();
                UpdateBottomZoom();
                UpdateInteractionModes();
            }
            else if (change.Property == IsCamBusyProperty)
            {
                NotifyPropertyChanged(nameof(IsCamBusy));
                NotifyPropertyChanged(nameof(CanAddCamPart));
            }
        }

        private string TryFindText(string key)
        {
            return (Resources.TryGetResource(key, ActualThemeVariant, out object? value) ? value as string : null)!;
        }

        private string FindText(string key)
        {
            return TryFindText(key) ?? throw new KeyNotFoundException(key);
        }

        public bool IsCamBusy => GetValue(IsCamBusyProperty);

        public bool CanAddCamPart => SelectedPanel != null && !IsCamBusy;

        private void AttachBusyIndicators()
        {
            busyIndicatorManager = cadCanvasDx.ProgressOverlay;
            otherBusyIndicatorManager = camCanvasDx.ProgressOverlay;
            camCanvasDx.ProgressOverlay.BusyChanged += (_, _) => SetValue(IsCamBusyProperty, otherBusyIndicatorManager.IsBusy);
            _ = sideTools.btnAddPart.Bind(IsEnabledProperty,
                new Avalonia.Data.Binding(nameof(CanAddCamPart)) { Source = this });
        }

        private void RefreshViewAfterZoom()
        {
            UpdateBottomZoom();
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                RefreshCadRulers();
                return;
            }
            camCanvas.DoInvalidate();
        }

        private void CadCanvas_OnCanvasInvalidated(object? sender, EventArgs e)
        {
            if (cadCanvas.PresentProperties != null && Dispatcher.UIThread.CheckAccess())
            {
                sideTools.TouchShapeProperties.IsEnabled = cadCanvas.DataModel.SelectedCount > 0;
            }

            cadCanvasDx.DoInvalidate();
        }

        private void CamCanvas_OnCanvasInvalidated(object? sender, EventArgs e)
        {
            if (Dispatcher.UIThread.CheckAccess())
            {
                UpdateSimulationAvailability();
                ScheduleCamState();
            }
            camCanvasDx.DoInvalidate();
        }

        private void UpdateSimulationAvailability()
        {
            topTools.btnSimulation.IsEnabled = camCanvas?.ToolPath?.Count > 1;
            camWorkspacePanel?.SetSimulationAvailable(topTools.btnSimulation.IsEnabled);
        }

        internal string? StartupFilePath { private get; set; }

        internal bool VerifyStartup { private get; set; }

        private string startupNestingPath = null!;

        internal bool HasOpenedDrawing(string path)
        {
            return IsVisible &&
            (Path.GetExtension(path).Equals(".NEST", StringComparison.OrdinalIgnoreCase)
                ? startupNestingPath == path && CurrentAppMode == CommonEnums.EApplicationMode.CAM
                    && CamSheetsCount == 1 && camCanvas.MultiSheetFileNames.Count == 1
                    && SelectedPanel?.Name == camCanvas.CurrentSheetName
                : cadCanvas.FileName == path && cadCanvas.DataModel.ActiveDrawingObjects.Count > 0);
        }

        private void InitializeWorkspace(object? sender, RoutedEventArgs e)
        {
            Loaded -= InitializeWorkspace;
            if (string.IsNullOrWhiteSpace(StartupFilePath))
            {
                ribbonMain!.SelectedTabIndex = WorkspaceTabPreference.Read();
            }

            ApplyConfigurationToCanvas(flag: true);
            TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(cadCanvas);
            ImageOpacity.HandleImageOpacitySliderValueChanged += PreviewImageOpacity;
            ImageOpacity.HandleApplyResetImageOpacityDelegate += FinishImageOpacity;
            cadCanvas.HandleMouseLeftButtonUpCallBack += RefreshImageOpacity;
            cadCanvas.HandleMouseLeftButtonUpCallBack += ReturnToDrawingInput;
            UpdateImageOpacityPanel();
            cadCanvasDx.CustomMouseMove += CanvasMouseMoved;
            cadCanvasDx.OpenContextMenu = OpenCADContextMenu;
            camCanvasDx.CustomMouseMove += CanvasMouseMoved;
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
                        _ = await cadCanvas.ReadDXFAsync(path, resolveMissingUnits: null).ConfigureAwait(true);
                    }
                    else
                    {
                        await OpenCadDxf(path).ConfigureAwait(true);
                    }

                    break;
                case ".NC":
                case ".CAM":
                case ".GCODE":
                    await ReadCadProgram(path).ConfigureAwait(true);
                    break;
                case ".CCA":
                case ".NEST":
                    {
                        SheetInfo? sheet = SheetHelper.LoadSheet(path);
                        if (sheet?.ActiveLayer == null || sheet.InformerLayer == null ||
                            !float.IsFinite(sheet.SheetSize.Width) || sheet.SheetSize.Width <= 0 ||
                            !float.IsFinite(sheet.SheetSize.Height) || sheet.SheetSize.Height <= 0)
                        {
                            if (extension == ".CCA")
                            {
                                _ = await cadCanvas.ReadCcaAsync(path).ConfigureAwait(true);
                                UpdateDocumentTitle();
                                FitCanvasToWindow();
                            }
                            else if (!VerifyStartup)
                            {
                                await ShowCamJobMessage(string.Format(CultureInfo.CurrentCulture,
                            LocalizedText.Get("Drawing.NestingOpenFailed")!, Path.GetFileName(path)),
                            CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION"), MessageBoxIcon.Warning).ConfigureAwait(true);
                            }

                            break;
                        }
                        UcSheetInfo initialSelection = SelectedPanel;
                        UcSheetInfo? unusedStartupSheet = CamSheetsCount == 1 && !camWorkspaceChanged &&
                            !camCanvas.DataModel.UndoRedoBuffer.Dirty && camCanvas.PartsCollection.Count == 0 &&
                            camCanvas.DataModel.DrawingObjects.Count == 0 ? initialSelection : null;
                        SelectRibbonTab(CommonEnums.EApplicationMode.CAM);
                        await OpenNestingSheets([sheet], camCanvas.ConfigurationSettings.MaterialThicknessId, [], unusedStartupSheet!).ConfigureAwait(true);
                        if (SelectedPanel != initialSelection)
                        {
                            startupNestingPath = path;
                        }

                        UpdateDocumentTitle();
                        FitCanvasToWindow();
                        break;
                    }
                default:
                    break;
            }
        }

        private void ShowMaterialSummary()
        {
            try
            {
                DataSet dataSet = MaterialMaster.FetchByMaterialID(camCanvas.ConfigurationSettings.MaterialId);
                if (dataSet.Tables[0].Rows.Count == 0)
                {
                    return;
                }
                string? text = Convert.ToString(dataSet.Tables[0].Rows[0]["MaterialName"], CultureInfo.CurrentCulture);
                DataSet otherDataSet = MaterialThickness.FetchByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId);
                if (otherDataSet.Tables[0].Rows.Count == 0)
                {
                    return;
                }
                string? thicknessText = otherDataSet.Tables[0].Rows[0]["Thickness"].ToString();
                DataSet secondDataSet = MaterialType.FetchByMaterialTypeID(camCanvas.ConfigurationSettings.MaterialTypeId);
                if (secondDataSet.Tables[0].Rows.Count != 0)
                {
                    string? materialTypeName = Convert.ToString(secondDataSet.Tables[0].Rows[0]["MaterialTypeName"], CultureInfo.CurrentCulture);
                    DataSet thirdDataSet = MachineMaster.FetchByMachineID(camCanvas.ConfigurationSettings.MachineId);
                    if (thirdDataSet.Tables[0].Rows.Count != 0)
                    {
                        string? machineTypeName = thirdDataSet.Tables[0].Rows[0]["MachineType"].ToString();
                        ShowSheetStockSummary(machineTypeName!, text, materialTypeName, thicknessText!);
                    }
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                CamJobSummary = string.Empty;
                SheetInfoToopTip = string.Empty;
            }
        }

        private void CanvasMouseMoved(object? sender, EventArgs e)
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    double value = Math.Round(cadCanvasDx.CurrentCanvas.MousePoint.X, 3);
                    double roundedMousePointY = Math.Round(cadCanvasDx.CurrentCanvas.MousePoint.Y, 3);
                    ShowCoordinates(value, roundedMousePointY, cadCanvas.ConfigurationSettings.MeasurementUnit);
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
                double roundedDeltaX = Math.Round(camCanvasDx.MousePoint.X - camCanvasDx.SheetOriginPointOffset.X, 3);
                double roundedDeltaY = Math.Round(camCanvasDx.MousePoint.Y - camCanvasDx.SheetOriginPointOffset.Y, 3);
                ShowCoordinates(roundedDeltaX, roundedDeltaY, camCanvas.ConfigurationSettings.MeasurementUnit);
            }
        }

        private void ShowCoordinates(double value, double roundedPointY, CommonEnums.EMeasurementUnit eMeasurementUnit)
        {
            drawingStatusBar!.SetCoordinates(value.ToString("0.###", CultureInfo.CurrentUICulture.NumberFormat), roundedPointY.ToString("0.###", CultureInfo.CurrentUICulture.NumberFormat), eMeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "in" : "mm");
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

        private void FitCanvasToWindow()
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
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

        private void StatusFitToWindow_Click(object? sender, RoutedEventArgs e)
        {
            FitCanvasToWindow();
        }

        private void StatusZoomWindow_Click(object? sender, RoutedEventArgs e)
        {
            ZoomWindowCommand zoomWindowCommand = new();
            RunCommand(zoomWindowCommand);
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
            }
        }

        private void HandleWorkspaceKeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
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
            // The pipe editors handle their own keys; the hidden drawing must not take Escape from them.
            if (!workspace.IsEnabled || IsPipeWorkspaceSelected)
            {
                return;
            }

            if (e.Key == DrawingKey.Escape)
            {
                DismissDrawingOverlays();
                e.Handled = CurrentAppMode == CommonEnums.EApplicationMode.CAD
                    ? cadCanvas!.HandleDrawingKeyDown(DrawingKey.Escape, DrawingModifiers.None)
                    : camCanvas.HandleDrawingKeyDown(DrawingKey.Escape, DrawingModifiers.None);
                UpdateCommandCancellation();
                return;
            }

            bool drawingHasFocus = DrawingHasFocus(e.Source!);
            if (drawingHasFocus)
            {
                (CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvasDx.CanvasD2D : camCanvasDx.CanvasD2D)
                    .InputModifiers = e.KeyModifiers;
            }

            bool isWindowShortcut = e.KeyModifiers.HasFlag(DrawingModifiers.Control)
                || e.Key == DrawingKey.F4;
            if (!drawingHasFocus && !isWindowShortcut)
            {
                return;
            }

            if (camWorkspacePanel?.IsKeyboardFocusWithin == true || cadCanvasDx.IsTypingSelectionValue)
            {
                return;
            }
            if (sideTools?.LeftCamAngle.IsKeyboardFocusWithin == true || topTools?.txtMicroJointLenght.IsKeyboardFocusWithin == true)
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
                Undo();
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.Z)
            {
                if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
                {
                    if (cadCanvas!.CurrentCommand is ZoomCommand)
                    {
                        RunCommand(new SelectCommand());
                    }
                    else
                    {
                        RunCommand(new ZoomCommand());
                    }
                }
                else if (camCanvas.CurrentCommand is ZoomCommand)
                {
                    RunCommand(new SelectCommand());
                }
                else
                {
                    RunCommand(new ZoomCommand());
                }
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.U && e.KeyModifiers == DrawingModifiers.Control)
            {
                Undo();
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.Y && e.KeyModifiers == DrawingModifiers.Control)
            {
                Redo();
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.R && e.KeyModifiers == DrawingModifiers.Control)
            {
                Redo();
                e.Handled = true;
            }
            else if (e.Key == DrawingKey.F4)
            {
                ShapePropertyButton_Click(this, null!);
            }
            else if (e.Key == DrawingKey.N && e.KeyModifiers == DrawingModifiers.Control)
            {
                QuickAccessNew_Click(this, null!);
            }
            else if (e.Key == DrawingKey.O && e.KeyModifiers == DrawingModifiers.Control)
            {
                QuickAccessOpen_Click(this, null!);
            }
            else if (e.Key == DrawingKey.P && e.KeyModifiers == (DrawingModifiers.Control | DrawingModifiers.Shift))
            {
                QuickAccessPrint_Click(this, null!);
            }
            else if (e.Key == DrawingKey.S && e.KeyModifiers == DrawingModifiers.Control)
            {
                QuickAccessSave_Click(this, null!);
            }
            else if (e.Key == DrawingKey.S && e.KeyModifiers == (DrawingModifiers.Control | DrawingModifiers.Shift))
            {
                QuickAccessSaveAs_Click(this, null!);
            }
            if (e.Key == DrawingKey.Enter)
            {
                e.Handled = false;
            }
            // A letter starts its tool, also from a value box: those take numbers only.
            if (!e.Handled && drawingHasFocus && CurrentAppMode == CommonEnums.EApplicationMode.CAD
                && e.KeyModifiers == DrawingModifiers.None && e.Source is not TextBox or DrawingNumericTextBox
                && StartToolByKey(e.Key))
            {
                e.Handled = true;
                return;
            }
            if (!e.Handled && drawingHasFocus && CurrentAppMode == CommonEnums.EApplicationMode.CAD
                && ucDrawingInputControlBase != null && LeaveToDrawingEditor(e.Key))
            {
                return;
            }
            if (!e.Handled && drawingHasFocus)
            {
                if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
                {
                    e.Handled = cadCanvas!.HandleDrawingKeyDown(e.Key, e.KeyModifiers);
                    if (e.Key == DrawingKey.Escape || e.Key == DrawingKey.Delete || (e.Key == DrawingKey.A && e.KeyModifiers == DrawingModifiers.Control))
                    {
                        UpdateImageOpacityPanel();
                    }
                    HideInputControlForCommand(cadCanvas.CurrentCommand);
                    UpdateInteractionModes();
                }
                else
                {
                    e.Handled = camCanvas.HandleDrawingKeyDown(e.Key, e.KeyModifiers);
                    UpdateInteractionModes();
                }
                if (e.Key == DrawingKey.Escape)
                {
                    ResetToolSelection();
                }

                if (e.Key == DrawingKey.Enter)
                {
                    e.Handled = true;
                }
            }
            if (e.Key == DrawingKey.PageUp && e.KeyModifiers == DrawingModifiers.Control)
            {
                topTools!.btnTestSimulation.IsVisible = true;
            }
            else if (e.Key == DrawingKey.PageDown && e.KeyModifiers == DrawingModifiers.Control)
            {
                topTools!.btnTestSimulation.IsVisible = false;
            }
        }

        /// <summary>The tool keys that design programs share.</summary>
        private bool StartToolByKey(DrawingKey key)
        {
            Dictionary<DrawingKey, EventHandler<RoutedEventArgs>> tools = new()
            {
                [DrawingKey.V] = QuickAccessSelectShape_Click,
                [DrawingKey.L] = LineButton_Click,
                [DrawingKey.R] = RectangleButton_Click,
                [DrawingKey.O] = CircleButton_Click,
                [DrawingKey.A] = ArcButton_Click,
                [DrawingKey.T] = TextButton_Click,
                [DrawingKey.X] = TrimButton_Click,
                [DrawingKey.F] = OffsetShapeButton_Click
            };
            if (!tools.TryGetValue(key, out EventHandler<RoutedEventArgs>? start))
            {
                return false;
            }
            start(this, new RoutedEventArgs());
            return true;
        }

        private void DismissDrawingOverlays()
        {
            ResetToolSelection();
            canvasContextMenu?.Close();
        }

        private bool DrawingHasFocus(object source)
        {
            return source is Visual visual &&
            (cadCanvasDx.IsVisualAncestorOf(visual) || camCanvasDx.IsVisualAncestorOf(visual)
             || visual == cadCanvasDx || visual == camCanvasDx);
        }

        private static bool LeaveToDrawingEditor(DrawingKey key)
        {
            return key is not
            (DrawingKey.F10 or DrawingKey.Enter or DrawingKey.Escape or DrawingKey.F8 or DrawingKey.F9
            or DrawingKey.LeftShift or DrawingKey.RightShift);
        }

        private void HandleWorkspaceKeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            if (!workspace.IsEnabled)
            {
                return;
            }

            if (DrawingHasFocus(e.Source!))
            {
                (CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvasDx.CanvasD2D : camCanvasDx.CanvasD2D)
                    .InputModifiers = e.KeyModifiers;
                (CurrentAppMode == CommonEnums.EApplicationMode.CAD ? (CommonCanvas)cadCanvas : camCanvas)
                    .HandleDrawingKeyUp(e.Key);
                UpdateInteractionModes();
            }
        }

        private void RefreshRulers()
        {
            ApplyRulerStyle();
            RefreshCadRulers();
        }

        private void ApplyRulerStyle()
        {
            CommonEnums.RulerStyle rulerStyle = cadCanvas.ConfigurationSettings.RulerStyle;
            drawingSurface.SetRulerSize(RulerSize(rulerStyle));
            hruler.SetFontSize(rulerStyle);
            vruler.SetFontSize(rulerStyle);
        }

        private void AttachCadCanvasCallbacks()
        {
            if (cadCanvas.SetDrawingInputControl == null)
            {
                CadCanvas wPFCadCanvas = cadCanvas;
                wPFCadCanvas.SetDrawingInputControl = (CommonCanvas.DelegateSetDrawingInputControl)Delegate.Combine(wPFCadCanvas.SetDrawingInputControl, new CommonCanvas.DelegateSetDrawingInputControl(ShowShapeInputControl));
            }
            if (cadCanvas.SetOtherInputControl == null)
            {
                CadCanvas otherCadCanvas = cadCanvas;
                otherCadCanvas.SetOtherInputControl = (CommonCanvas.DelegateSetOtherInputControl)Delegate.Combine(otherCadCanvas.SetOtherInputControl, new CommonCanvas.DelegateSetOtherInputControl(ShowOtherInputControl));
            }
            if (cadCanvas.GetDrawingInputControl == null)
            {
                CadCanvas secondCadCanvas = cadCanvas;
                secondCadCanvas.GetDrawingInputControl = (CommonCanvas.DelegateGetDrawingInputControl)Delegate.Combine(secondCadCanvas.GetDrawingInputControl, new CommonCanvas.DelegateGetDrawingInputControl(ActiveInputControl));
            }
            if (cadCanvas.ShowDrawingInputControl == null)
            {
                CadCanvas thirdCadCanvas = cadCanvas;
                thirdCadCanvas.ShowDrawingInputControl = (CommonCanvas.DelegateShowDrawingInputControl)Delegate.Combine(thirdCadCanvas.ShowDrawingInputControl, new CommonCanvas.DelegateShowDrawingInputControl(ShowInputControl));
            }
            if (cadCanvas.HideDrawingInputControl == null)
            {
                CadCanvas fourthCadCanvas = cadCanvas;
                fourthCadCanvas.HideDrawingInputControl = (CommonCanvas.DelegateHideDrawingInputControl)Delegate.Combine(fourthCadCanvas.HideDrawingInputControl, new CommonCanvas.DelegateHideDrawingInputControl(HideInputControl));
            }
        }

        private static double RulerSize(CommonEnums.RulerStyle rulerStyle)
        {
            return rulerStyle switch
            {
                CommonEnums.RulerStyle.Thin => 30.0,
                CommonEnums.RulerStyle.Thick => 50.0,
                _ => 50.0,
            };
        }

        private void InitializeCanvases()
        {
            cadCanvas.SetCommand(new NoneCommand());
            cadCanvas.OperationStatus = UpdateStatusMessage;
            camCanvas.OperationStatus = UpdateStatusMessage;
            if (pnlMultiSheet!.Children.Count == 0)
            {
                Configuration configuration = Configuration.GetConfiguration();
                SheetDimensions sizeF = new(configuration.SheetWidth, configuration.SheetHeight);
                UcSheetInfo ucSheetInfo = AddSheetWithSize(sizeF);
                ucSheetInfo.IsSelected = true;
                SelectedPanel = ucSheetInfo;
                ActivateSheet(ucSheetInfo);
            }
        }

        private void LineButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Line, topTools.btnLine);
        }

        private void RectangleButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Rectangle, topTools.btnRectangle);
        }

        private void CircleButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Circle, topTools.btnCircle);
        }

        private void ArcButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Arc, topTools.btnArc);
        }

        private void Arc2Button_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Arc2, topTools.btnArc2);
        }

        private void Arc3Button_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Arc3, topTools.btnArc3);
        }

        private void PolygonButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Polygon, topTools.btnPolygon);
        }

        private void PointButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Point, topTools.btnPoint);
        }

        private void EllipseButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Ellipse, topTools.btnEllipse);
        }

        private void OvalButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Oval, topTools.btnOval);
        }

        private void RadiusSlotButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.RadiusSlot, topTools.btnRadiusSlot);
        }

        private void StartDrawingShape(CommonEnums.EShape eShape, CommandToolButton button)
        {
            RememberRepeatCommand(button);
            UcDrawingInputControlBase? input = DrawingInputControlHelper.GetDrawingInputControl(eShape, CommonEnums.ECommandType.Draw, CommandEnums.CommandStatusExtended.Step1);
            RunDrawingCommand(new DrawCommand(input), eShape);
            // Attach after the command starts: leaving the previous command hides the input panel.
            ucDrawingInputControlBase = input;
            AttachInputControl();
            cadCanvas.SetCurrentCommandPostfixResourceKey(button.HeaderResourceKey);
        }

        private void QuickAccessSelectShape_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnSelectShape);
            RunCommand(new SelectCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSelectShape.HeaderResourceKey);
        }

        private void QuickAccessCopyShape_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnCopyShape);
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                ShowOtherInputControl(CommonEnums.ECommandType.Copy);
                RunCommand(new MoveCommand(CommonEnums.ECommandType.Copy, ucDrawingInputControlBase));
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnCopyShape.HeaderResourceKey);
            }
            else
            {
                MoveCommand moveCommand = new(CommonEnums.ECommandType.Copy);
                moveCommand.OnManualNestingPartCopied += ManualNestingShapesRestored;
                RunCommand(moveCommand);
            }
        }

        private void QuickAccessDeleteShape_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnDeleteShape);
            RunCommand(new DeleteCommand(CamCanvas_OnManualNestingPartRemoved));
            CurrentCommand.Execute();
            CancelActiveCommand();
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnDeleteShape.HeaderResourceKey);
                UpdateImageOpacityPanel();
            }
        }

        private void TextButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnText);
            RunCommand(new TextCommand(TextCommand.TextToolsCommandType.TextTool));
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnText.HeaderResourceKey);
        }

        private void TextVectorButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnTextVector);
            RunCommand(new TextToVectorCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnTextVector.HeaderResourceKey);
        }

        private void ConvertToArcsButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnConvertToArcs);
            RunCommand(convertToArcs = new ConvertToArcsCommand(cadCanvas.ConfigurationSettings.ConvertToArcsTolerance, busyIndicatorManager!));
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnConvertToArcs.HeaderResourceKey);
        }

        private void TrimExtendedButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new TrimExtendCommand());
            camCanvas.SetCurrentOperationStatus(CommonEnums.EOperationStatus.TrimExtendStarted);
        }

        private void TrimButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnTrim);
            RunCommand(new TrimCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnTrim.HeaderResourceKey);
        }

        private void ExtendedButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnExtended);
            RunCommand(new ExtendCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnExtended.HeaderResourceKey);
        }

        private void ScaleButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnScale);
            RunCommand(new ScaleCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnScale.HeaderResourceKey);
        }

        private void ChamferLinesButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnChamferLines);
            RunCommand(new ChamferLinesCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnChamferLines.HeaderResourceKey);
        }

        private void StepLinesButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnStepLines);
            RunCommand(new StepLinesCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnStepLines.HeaderResourceKey);
        }

        private void RoundCornerLinesButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnRoundCornerLines);
            RunCommand(new RoundCornerCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnRoundCornerLines.HeaderResourceKey);
        }

        private void ExplodeButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnExplode);
            RunCommand(new ExplodeCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnExplode.HeaderResourceKey);
        }

        private void JoinButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnJoin);
            RunCommand(new JoinCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnJoin.HeaderResourceKey);
        }

        private void QuickAccessRotateWithAngleCAD_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnRotateWithAngleCAD);
            UcRotateInputControl input = new();
            RotateCadCommand command = new(input);
            if (cadCanvas.PresentPropertyGrid != null)
            {
                input.UseTouchAngleInput(async () =>
                {
                    if (!await command.EnterAngleAsync().ConfigureAwait(true))
                    {
                        return;
                    }

                    ResetToolSelection();
                    HideInputControlForCommand(cadCanvas.CurrentCommand);
                    cadCanvas.ClearStatusBarMessage();
                });
            }

            ucDrawingInputControlBase = input;
            AttachInputControl();
            RunCommand(command);
            CurrentCommand.Execute();
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnRotateWithAngleCAD.HeaderResourceKey);
            }
        }

        private void OffsetShapeButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnOffsetShape);
            RunCommand(new OffsetCadCommand());
            cadCanvas.CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnOffsetShape.HeaderResourceKey);
        }

        private async void CheckShapeButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnCheckShape);
            if (cadCanvas.DataModel.ActiveDrawingObjects.Count == 0)
            {
                string message = CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE");
                string title = CommonFunction.GetUIMessage("SELECT_SHAPE");
                _ = OwnerWindow is { } owner
                    ? DialogHelper.ShowMessage(owner, message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error)
                    : await ShowWorkspaceMessage(message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);

                CancelActiveCommand();
            }
            else
            {
                await ExamineContours().ConfigureAwait(true);
                cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnCheckShape.HeaderResourceKey);
            }
        }

        private ContourErrorTool focusedContourIssue = null!;

        private void FocusContourIssue(int direction)
        {
            HashSet<IDrawObject> drawing = [.. cadCanvas.DataModel.ActiveDrawingObjects];
            ContourErrorTool[] issues = [.. cadCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>()
                .Where(issue => (issue.InspectedSources ?? issue.ErrorParameter.ErrorDrawingObjects).Any(drawing.Contains))
                .OrderBy(issue => issue.GetRectangle().X).ThenBy(issue => issue.GetRectangle().Y)
                .ThenBy(issue => issue.ErrorToolType)];
            if (issues.Length == 0)
            {
                cadCanvas.SetStatusBarMessage(LocalizedText.Get("ContourCheck.NoIssues")!);
                return;
            }

            int current = Array.IndexOf(issues, focusedContourIssue);
            int index = current < 0 ? (direction > 0 ? 0 : issues.Length - 1) : (current + direction + issues.Length) % issues.Length;
            focusedContourIssue = issues[index];
            RectangleF bounds = focusedContourIssue.GetRectangle();
            cadCanvasDx.FitToWindow(bounds);
            cadCanvas.DoInvalidate();
            string unit = cadCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "in" : "mm";
            string? issue = focusedContourIssue switch
            {
                ConnectionErrorTool { ConnectionErrorParameter.GapDistance: double gap } =>
                    string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("ContourCheck.Gap")!, gap, unit),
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
                _ => new UnitPoint(bounds.X + (bounds.Width / 2), bounds.Y + (bounds.Height / 2))
            };
            IEnumerable<string> layers = (focusedContourIssue.InspectedSources ?? focusedContourIssue.ErrorParameter.ErrorDrawingObjects)
                .Select(shape => shape.DxfLayerName).OfType<string>().Where(layer => layer.Length != 0).Distinct(StringComparer.OrdinalIgnoreCase);
            string source = string.Join(", ", layers);
            string status = string.Format(CultureInfo.CurrentCulture, "{0}/{1} {2} · X {3:G6} Y {4:G6} {5}",
                index + 1, issues.Length, issue, location.XWhole, location.YWhole, unit);
            cadCanvas.SetStatusBarMessage(string.IsNullOrEmpty(source) ? status : status + " · " + source);
        }

        private async void CorrectContourButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnCorrectContour);
            CorrectContourCommand correctContourCommand = new(busyIndicatorManager!)
            {
                Tolerance = cadCanvas.ConfigurationSettings.ReduceNodesTolerance
            };
            CorrectContourCommand otherCorrectContourCommand = correctContourCommand;
            TaskScheduler taskScheduler = TaskScheduler.FromCurrentSynchronizationContext();
            ReleaseNestingResult();
            nestingTaskContext = new NestingTaskContext();
            nestingTaskContext.NestingProgressChanged += (value, text, progressTitle) =>
            {
                if (!string.IsNullOrEmpty(text))
                {
                    busyIndicatorManager!.SetMessage(text);
                }
                if (!string.IsNullOrEmpty(progressTitle))
                {
                    busyIndicatorManager!.SetTitle(progressTitle);
                }
            };
            nestingTaskContext.NestingCompleted += nestingCompletedEventArgument =>
            {
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    busyIndicatorManager!.IsBusy = false;
                });
            };
            nestingTaskContext.NestingCancelled += () =>
            {
                busyIndicatorManager!.IsBusy = false;
                cadCanvas.EnableMouseMove();
                ShowNestingMessage(CommonFunction.GetUIMessage("OperationCancelled"));
            };
            nestingTaskContext.NestingErrorOccured += exception =>
            {
                busyIndicatorManager!.IsBusy = false;
                cadCanvas.EnableMouseMove();
                ShowNestingMessage(CommonFunction.GetUIMessage("OperationCancelled"));
                if (exception != null)
                {
                    ExceptionHelper.LogError(exception);
                }
            };
            otherCorrectContourCommand.CorrectContourTaskContext = nestingTaskContext;
            RunCommand(otherCorrectContourCommand);
            if (cadCanvas.CurrentCommand is not CorrectContourCommand)
            {
                return;
            }
            otherCorrectContourCommand.CalculateContoursAndNodes();
            ReduceNodesInputParam reduceNodesInputParam = new()
            {
                NodesCount = otherCorrectContourCommand.NodesCount,
                ContoursCount = otherCorrectContourCommand.ContourCount,
                Tolerance = otherCorrectContourCommand.Tolerance
            };
            if (!await cadCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.ReduceNodes, reduceNodesInputParam, useApplyButton: true).ConfigureAwait(true))
            {
                cadCanvas.SetCommand(new SelectCommand());
                otherCorrectContourCommand.ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
                return;
            }
            cadCanvas.ConfigurationSettings.ReduceNodesTolerance = reduceNodesInputParam.Tolerance;
            Configuration.Save(cadCanvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            otherCorrectContourCommand.Tolerance = reduceNodesInputParam.Tolerance;
            otherCorrectContourCommand.ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            busyIndicatorManager!.OnCancel -= IbusyIndicator_0_OnCancel;
            busyIndicatorManager.OnCancel += IbusyIndicator_0_OnCancel;
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnCorrectContour.HeaderResourceKey);
        }

        private void IbusyIndicator_0_OnCancel(object? sender, EventArgs e)
        {
            nestingTaskContext?.CancelTask();
        }

        private void IbusyIndicator_1_OnCancel(object? sender, EventArgs e)
        {
            nestingTaskContext?.CancelTask();
        }

        private async Task ExamineContours()
        {
            cadCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("DETECT_ERROR_FIX_ERROR"));
            DetectErrorInputParam modifiedData = new() { Tolerance = camCanvas.ConfigurationSettings.ToleranceValue };
            DetectErrorInput input = new(modifiedData);
            Action<string, string, MessageBoxIcon>? presentResult = null;
            if (OwnerWindow is { } owner)
            {
                FrmDetectErrorDialog dialog = new(input);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            else
            {
                input.UseTouchLayout();
                await ShowWorkspaceDialog(input, input.Title, handler => input.Finished += handler,
                    input.FocusTolerance, width: 450, compact: true).ConfigureAwait(true);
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
                _ = OwnerWindow is { } window
                    ? DialogHelper.ShowMessage(window, message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error)
                    : await ShowWorkspaceMessage(message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);

                return;
            }
            camCanvas.ConfigurationSettings.ToleranceValue = modifiedData.Tolerance;
            Configuration.Save(cadCanvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            switch (commandType)
            {
                case CommandEnums.ErrorDisplayCommandType.Detect:
                    {
                        TaskScheduler taskScheduler = TaskScheduler.FromCurrentSynchronizationContext();
                        ReleaseNestingResult();
                        nestingTaskContext = new NestingTaskContext();
                        nestingTaskContext.NestingProgressChanged += (value, progressMessage, progressTitle) =>
                        {
                            busyIndicatorManager!.SetProgress((int)value);
                            if (!string.IsNullOrEmpty(progressMessage))
                            {
                                busyIndicatorManager.SetMessage(progressMessage);
                            }
                            if (!string.IsNullOrEmpty(progressTitle))
                            {
                                busyIndicatorManager.SetTitle(progressTitle);
                            }
                        };
                        nestingTaskContext.NestingCompleted += nestingCompletedEventArgument =>
                        {
                            Dispatcher.UIThread.EnsureUIThread(() =>
                            {
                                busyIndicatorManager!.IsBusy = false;
                            });
                        };
                        nestingTaskContext.NestingCancelled += () =>
                        {
                            busyIndicatorManager!.IsBusy = false;
                            cadCanvas.EnableMouseMove();
                            ShowNestingMessage(CommonFunction.GetUIMessage("OperationCancelled"));
                        };
                        nestingTaskContext.NestingErrorOccured += exception =>
                        {
                            busyIndicatorManager!.IsBusy = false;
                            cadCanvas.EnableMouseMove();
                            ShowNestingMessage(CommonFunction.GetUIMessage("OperationCancelled"));
                            if (exception != null)
                            {
                                ExceptionHelper.LogError(exception);
                            }
                        };
                        busyIndicatorManager!.OnCancel -= IbusyIndicator_0_OnCancel;
                        busyIndicatorManager.OnCancel += IbusyIndicator_0_OnCancel;
                        DetectErrorCommand detectErrorCommand = new(modifiedData.Tolerance, busyIndicatorManager)
                        {
                            ErrorDisplayTaskContext = nestingTaskContext,
                            PresentResult = presentResult
                        };
                        DetectErrorCommand otherDetectErrorCommand = detectErrorCommand;
                        RunCommand(otherDetectErrorCommand);
                        CurrentCommand.Execute();
                        break;
                    }
                case CommandEnums.ErrorDisplayCommandType.Fix:
                    {
                        TaskScheduler otherTaskScheduler = TaskScheduler.FromCurrentSynchronizationContext();
                        ReleaseNestingResult();
                        nestingTaskContext = new NestingTaskContext();
                        nestingTaskContext.NestingProgressChanged += (progressValue, sheetMessage, sheetTitle) =>
                        {
                            busyIndicatorManager!.SetProgress((int)progressValue);
                            if (!string.IsNullOrEmpty(sheetMessage))
                            {
                                busyIndicatorManager.SetMessage(sheetMessage);
                            }
                            if (!string.IsNullOrEmpty(sheetTitle))
                            {
                                busyIndicatorManager.SetTitle(sheetTitle);
                            }
                        };
                        nestingTaskContext.NestingCompleted += otherNestingCompletedEventArgument =>
                        {
                            Dispatcher.UIThread.EnsureUIThread(() =>
                            {
                                busyIndicatorManager!.IsBusy = false;
                            });
                        };
                        nestingTaskContext.NestingCancelled += () =>
                        {
                            busyIndicatorManager!.IsBusy = false;
                            cadCanvas.EnableMouseMove();
                            ShowNestingMessage(CommonFunction.GetUIMessage("OperationCancelled"));
                        };
                        nestingTaskContext.NestingErrorOccured += otherException =>
                        {
                            busyIndicatorManager!.IsBusy = false;
                            cadCanvas.EnableMouseMove();
                            ShowNestingMessage(CommonFunction.GetUIMessage("OperationCancelled"));
                            if (otherException != null)
                            {
                                ExceptionHelper.LogError(otherException);
                            }
                        };
                        busyIndicatorManager!.OnCancel -= IbusyIndicator_0_OnCancel;
                        busyIndicatorManager.OnCancel += IbusyIndicator_0_OnCancel;
                        FixErrorCommand fixErrorCommand = new(modifiedData.Tolerance, busyIndicatorManager)
                        {
                            ErrorDisplayTaskContext = nestingTaskContext,
                            PresentResult = presentResult,
                            ConfirmRepair = async text =>
                                {
                                    string title = CommonFunction.GetUIMessage("FIX_ERROR");
                                    MessageBoxResult answer = OwnerWindow is { } ownerWindow
                                        ? await DialogHelper.ShowOwnedMessageAsync(ownerWindow, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question).ConfigureAwait(true)
                                        : await ShowWorkspaceMessage(text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question).ConfigureAwait(true);
                                    return answer == MessageBoxResult.Yes;
                                }
                        };
                        FixErrorCommand otherFixErrorCommand = fixErrorCommand;
                        RunCommand(otherFixErrorCommand);
                        CurrentCommand.Execute();
                        break;
                    }
                default:
                    break;
            }
        }

        private void MarkingButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnMarking);
            RunCommand(new MarkCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnMarking.HeaderResourceKey);
        }

        private void OpenShapeButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnOpenShape);
            RunCommand(new OpenShapeCommand());
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnOpenShape.HeaderResourceKey);
        }

        private void QuickAccessSmartDimension_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnSmartDimension);
            RunCommand(new SmartDimensionCommand());
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSmartDimension.HeaderResourceKey);
            }
        }

        private void QuickAccessLinearDimension_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnSmartDimension);
            RunCommand(new LinearDimensionCommand());
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSmartDimension.HeaderResourceKey);
            }
        }

        private void QuickAccessHDimension_Click(object? sender, RoutedEventArgs e)
        {
            DimensionCommand dimensionCommand = new(CommandEnums.CommandType.DimensionHorizontal);
            RunCommand(dimensionCommand);
            dimensionCommand.SetCurrentCommandStatusInitially();
        }

        private void QuickAccessVDimension_Click(object? sender, RoutedEventArgs e)
        {
            DimensionCommand dimensionCommand = new(CommandEnums.CommandType.DimensionVertical);
            RunCommand(dimensionCommand);
            dimensionCommand.SetCurrentCommandStatusInitially();
        }

        private void QuickAccessAlignedDimension_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnAlignedDimension);
            RunCommand(new AlignDimensionCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnAlignedDimension.HeaderResourceKey);
        }

        private void QuickAccessAngularDimension_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnAngularDimension);
            RunCommand(new AngularDimensionCommand());
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnAngularDimension.HeaderResourceKey);
        }

        private void QuickAccessDiameterDimension_Click(object? sender, RoutedEventArgs e)
        {
            DimensionCommand dimensionCommand = new(CommandEnums.CommandType.DimensionDiameter);
            RunCommand(dimensionCommand);
            dimensionCommand.SetCurrentCommandStatusInitially();
        }

        private void ShapeDimensionButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new ShapeDimensionCommand());
            cadCanvas.CurrentCommand.Execute();
        }

        private void QuickAccessMoveShape_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnMoveShape);
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                ShowOtherInputControl(CommonEnums.ECommandType.Move);
                RunCommand(new MoveCommand(CommonEnums.ECommandType.Move, ucDrawingInputControlBase));
                cadCanvas.EnableMouseMove();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnMoveShape.HeaderResourceKey);
            }
            else
            {
                RunCommand(new MoveCommand(CommonEnums.ECommandType.Move));
            }
        }

        private void InitializeRibbon()
        {
            ribbonMain = new MainWindowRibbon(() => AboutButton_Click(this, null!));
            sideTools.UpdateRequested += (_, _) => _ = OpenUpdates();
            sideTools.ReportErrorRequested += (_, _) => ribbonMain.OpenReportError();
            sideTools.AboutRequested += (_, _) => AboutButton_Click(this, null!);
            ribbonMain.UpdateRequested += (_, _) => _ = OpenUpdates();
            sideTools.ThemeSelected += ThemeMenu_Click;
            ribbonMain.SelectedTabChanged += RibbonMain1_SelectedTabChanged;
            ribbonMain.VisibilityChanged += (_, _) => UpdateTopCommandBarVisibility();
            ribbonMain.ThemeSelected += ThemeMenu_Click;
            RefreshRibbonResources();
            workspace.RibbonHost.Child = ribbonMain;
            TryInitializeUpdateClient();
        }

        private void TryInitializeUpdateClient()
        {
            try
            {
                updateClient = UpdateClient.CreateDefault();
                Dispatcher.UIThread.Post(() => _ = CheckForUpdatesSilently(), DispatcherPriority.Background);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                Data.CommonHelpers.ExceptionHelper.LogError(error);
            }
        }

        private async Task CheckForUpdatesSilently()
        {
            if (updateClient == null || string.IsNullOrWhiteSpace(UpdateClient.GetCurrentTarget()))
            {
                return;
            }

            CancelUpdateCheck();
            updateCancellation = new CancellationTokenSource();
            try
            {
                availableUpdate = await updateClient.CheckAsync(ProductIdentity.Version, UpdateClient.GetCurrentTarget(),
                    cancellationToken: updateCancellation.Token).ConfigureAwait(true);
                ribbonMain?.SetUpdateAvailable(availableUpdate != null);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                if (error is HttpRequestException { StatusCode: HttpStatusCode.NotFound })
                {
                    ribbonMain?.SetUpdateAvailable(false);
                }
                else
                {
                    Data.CommonHelpers.ExceptionHelper.LogError(error);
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
                _ = DialogHelper.ShowMessage(OwnerWindow, LocalizedText.Get("Wpf.update.UnsupportedPlatform"), ProductIdentity.Name,
                    MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            if (OwnerWindow is { } owner)
            {
                UpdateWindow dialog = new(updateClient, target, availableUpdate);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            else
            {
                using UpdateContent content = new(updateClient, target, availableUpdate);
                content.Classes.Add("touch");
                await ShowWorkspaceDialog(content, content.Title, handler => content.Finished += handler,
                    content.FocusCheckButton, width: 720).ConfigureAwait(true);
            }
        }

        private bool IsPipeWorkspaceSelected => ribbonMain?.IsPipeSelected == true;

        private void UpdateTopCommandBarVisibility()
        {
            // A wide CAD window shows the short tool strip; More brings the full panels back beside it.
            bool rail = commandLayout == CommandLayout.Desktop && ribbonMain!.SelectedTabIndex == 0;
            bool full = !rail || cadToolRail!.More.IsChecked == true;
            if (cadToolRail != null)
            {
                cadToolRail.IsVisible = rail;
                sideTools.IsVisible = full;
            }
            workspace.TopCommandBar.IsVisible = full && !ribbonMain!.IsMinimized && !IsPipeWorkspaceSelected;
        }

        private void RibbonMain1_SelectedTabChanged(object? sender, EventArgs e)
        {
            if (ribbonMain == null || cadCanvas == null || camCanvas == null)
            {
                return;
            }
            WorkspaceTabPreference.Save(ribbonMain.SelectedTabIndex);
            if (cadBeforeCorrection != null && ribbonMain.SelectedTabIndex != 0)
            {
                ribbonMain.SelectedTabIndex = 0;
                return;
            }
            UpdateTopCommandBarVisibility();
            if (IsPipeWorkspaceSelected)
            {
                CloseCommandDrawers();
                if (pipeWorkspace == null)
                {
                    pipeWorkspace = new Pipe.Editors.PipeWorkspace(FindText("PipeCatalogTitle"))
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
            int selectedIndex = ribbonMain.SelectedTabIndex;
            if (selectedIndex is not 0 and not 1)
            {
                return;
            }
            CommonEnums.EApplicationMode mode = selectedIndex == 0 ? CommonEnums.EApplicationMode.CAD : CommonEnums.EApplicationMode.CAM;
            bool modeChanged = mode != CurrentAppMode;
            bool returningFromPipe = workspace.PipeWorkspacePanel.IsVisible;
            workspace.PipeWorkspacePanel.IsVisible = false;
            if (returningFromPipe && !modeChanged)
            {
                workspace.DrawingWorkspace.IsVisible = true;
                return;
            }
            bool switchingToCam = modeChanged && mode == CommonEnums.EApplicationMode.CAM;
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
                    topTools.btnBevelOperations.Flyout!.Hide();
                }
                DrawingCanvasSurface.InitializeRendering(camCanvas.DirectXCanvas!.CanvasD2D);
                ShowMaterialSummary();
            }
        }

        // Each mode brings its own saved job settings, but the open sheet keeps the size it was loaded or edited with.
        private void RestoreOpenSheetSize()
        {
            if (SelectedPanel is null)
            {
                return;
            }

            Configuration configuration = Configuration.GetConfiguration();
            configuration.SheetWidth = SelectedPanel.SheetSize.Width;
            configuration.SheetHeight = SelectedPanel.SheetSize.Height;
        }

        private void ApplyRibbonMode(int selectedIndex)
        {
            switch (selectedIndex)
            {
                case 0:
                    {
                        cadCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("IDLE_MODE"));
                        CurrentAppMode = CommonEnums.EApplicationMode.CAD;
                        drawingSurface.SetMode(isCam: false);
                        UpdateBottomZoom();
                        RefreshCadRulers();
                        UpdateDocumentTitle();
                        UpdateLeftToolsForMode(isCam: false);
                        cadCanvas.SetCursorAndImage();
                        FocusDrawingInput();
                        ApplyConfigurationToCanvas();
                        break;
                    }
                case 1:
                    {
                        camCanvas.SetStatusBarMessage(camCanvas.GetStatusBarMessage("IDLE_MODE"));
                        CurrentAppMode = CommonEnums.EApplicationMode.CAM;
                        drawingSurface.SetMode(isCam: true);
                        UpdateBottomZoom();
                        if (camCanvas.DataModel.DrawingObjects.Count > 0)
                        {
                            UpdateToolPathButtons(isEnabled: true);
                        }
                        else if (camCanvas.ActivePartsCollection.Count > 0)
                        {
                            UpdateToolPathButtons(isEnabled: true);
                        }
                        else
                        {
                            UpdateToolPathButtons(isEnabled: false);
                        }
                        UpdateDocumentTitle();
                        sideTools.qabtnRotateWithAngleCAM.IsEnabled = true;
                        sideTools.qabtnMakeGroup.IsEnabled = true;
                        sideTools.qabtnCopyAsArray.IsEnabled = true;
                        UpdateLeftToolsForMode(isCam: true);
                        camCanvas.SetCursorAndImage();
                        FocusDrawingInput();
                        RestoreOpenSheetSize();
                        ApplyConfigurationToCanvas();
                        FitCanvasToWindow();
                        break;
                    }
                default:
                    break;
            }
        }

        private void UpdateLeftToolsForMode(bool isCam)
        {
            ResetToolSelection();
            CloseCommandDrawers();
            bool pipeCam = ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam;
            sideTools.SetMode(isCam, pipeCam);
            sideTools.TouchShapeProperties.IsVisible = !isCam && cadCanvas.PresentProperties != null;
            topTools.SetMode(isCam);
            UpdateSimulationAvailability();
        }

        private enum CommandLayout { Desktop, Tablet, Phone }
        private CommandLayout commandLayout;
        private CadToolRail? cadToolRail;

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
            cadToolRail = new CadToolRail(
                sideTools.qabtnSelectShape, sideTools.qabtnMoveShape, sideTools.qabtnDeleteShape, null,
                topTools.btnRectangle, topTools.btnCircle, topTools.btnLine, topTools.btnArc,
                topTools.btnStandardShapeLib, topTools.btnText, null,
                topTools.btnTrim, topTools.btnOffsetShape, null,
                sideTools.qabtnUndo, sideTools.qabtnRedo, sideTools.qabtnSave)
            { IsVisible = false };
            sideTools.AddPhoneDrawTools(topTools.btnRectangle, topTools.btnCircle, topTools.btnLine);
            topTools.PhoneHistory = [sideTools.qabtnUndo, sideTools.qabtnRedo];
            cadToolRail.More.Click += (_, _) =>
            {
                cadToolRail.More.IsChecked = cadToolRail.More.IsChecked != true;
                UpdateTopCommandBarVisibility();
            };
            // A dock panel, so the side tools still fill the width when the phone puts them at the bottom.
            Avalonia.Controls.DockPanel.SetDock(cadToolRail, Avalonia.Controls.Dock.Left);
            workspace.SideToolsHost.Child = new Avalonia.Controls.DockPanel { Children = { cadToolRail, sideTools } };
            sideTools.RepeatedCommandHandler = TryCancelRepeatedTool;

            void BindCommand(CommandToolButton button, EventHandler<RoutedEventArgs> handler, bool closeMenus = true)
            {
                sideTools.BindCommand(button, sender => handler(sender, new RoutedEventArgs()), closeMenus);
            }

            BindCommand(sideTools.qabtnNew, QuickAccessNew_Click);
            BindCommand(sideTools.btnNewJob, NewJobButton_Click);
            BindCommand(sideTools.qabtnOpen, QuickAccessOpen_Click);
            BindCommand(sideTools.qabtnSave, QuickAccessSave_Click);
            BindCommand(sideTools.SendDrawingToCam, SendDrawingToCam_Click);
            BindCommand(sideTools.ExportGCode, (_, _) => camWorkspacePanel!.Export.Export());
            BindCommand(sideTools.ApplyCadCorrection, async (_, _) => await FinishCadCorrection(true).ConfigureAwait(true));
            BindCommand(sideTools.CancelCadCorrection, async (_, _) => await FinishCadCorrection(false).ConfigureAwait(true));
            BindCommand(sideTools.qabtnSaveAs, QuickAccessSaveAs_Click);
            BindCommand(sideTools.qabtnPrint, QuickAccessPrint_Click);
            BindCommand(sideTools.qabtnUndo, QuickAccessUndo_Click);
            BindCommand(sideTools.qabtnRedo, QuickAccessRedo_Click);
            BindCommand(sideTools.qabtnSelectShape, QuickAccessSelectShape_Click);
            BindCommand(sideTools.qabtnMoveShape, QuickAccessMoveShape_Click);
            BindCommand(sideTools.qabtnCopyShape, QuickAccessCopyShape_Click);
            BindCommand(sideTools.qabtnDeleteShape, QuickAccessDeleteShape_Click);
            BindCommand(sideTools.TouchShapeProperties, ShapePropertyButton_Click);
            BindCommand(sideTools.qabtnRotateWithAngleCAD, QuickAccessRotateWithAngleCAD_Click);
            BindCommand(sideTools.qabtnRotateWithAngleCAM, QuickAccessRotateWithAngleCAM_Click, closeMenus: false);
            BindCommand(sideTools.qabtnVMirrorCad, QuickAccessVMirrorCad_Click);
            BindCommand(sideTools.qabtnHMirror, QuickAccessHMirror_Click);
            BindCommand(sideTools.qabtnVMirror, QuickAccessVMirror_Click);
            BindCommand(sideTools.qabtnCopyAsArray, QuickAccessCopyAsArray_Click);
            BindCommand(sideTools.qabtnSmartDimension, QuickAccessSmartDimension_Click);
            BindCommand(sideTools.qabtnLinearDimension, QuickAccessLinearDimension_Click);
            BindCommand(sideTools.qabtnHDimension, QuickAccessHDimension_Click);
            BindCommand(sideTools.qabtnVDimension, QuickAccessVDimension_Click);
            BindCommand(sideTools.qabtnAlignedDimension, QuickAccessAlignedDimension_Click);
            BindCommand(sideTools.qabtnAngularDimension, QuickAccessAngularDimension_Click);
            BindCommand(sideTools.qabtnDiameterDimension, QuickAccessDiameterDimension_Click);
            BindCommand(sideTools.qabtnMark, QuickAccessMark_Click);
            BindCommand(sideTools.btnAddPart, AddPartButton_Click);
            BindCommand(sideTools.BottomAddPart, AddPartButton_Click);
            BindCommand(sideTools.BottomToolPath, AutoToolPahButton_Click);
            BindCommand(sideTools.BottomSimulation, SimulationButton_Click);
            BindCommand(sideTools.btnAutonestRemaningShape, AutonestRemaningShapeButton_Click);
            BindCommand(sideTools.qabtnMakeGroup, QuickAccessMakeGroup_Click);
            BindCommand(sideTools.btnMoveOrigin, MoveOriginButton_Click);
            BindCommand(sideTools.btnSaveSheetStock, SaveSheetStockButton_Click);
            BindCommand(sideTools.btnOpenSheetStock, OpenSheetStockButton_Click);
            BindCommand(sideTools.btnCutEdge, CutEdgeButton_Click);
            BindCommand(sideTools.btnNotCutEdge, NotCutEdgeButton_Click);
            BindCommand(sideTools.qabtnChangeCuttingDirection, QuickAccessChangeCuttingDirection_Click);
            BindCommand(sideTools.btnTextMarkCam, TextMarkCamButton_Click);
            BindCommand(sideTools.qabtnExit, QuickAccessExit_Click);
            sideTools.LeftCamAngle.KeyDown += (sender, args) =>
            {
                if (args.Key == DrawingKey.Enter)
                {
                    args.Handled = true;
                    QuickAccessRotateWithAngleCAM_Click(sender, new RoutedEventArgs());
                }
                else if (args.Key == DrawingKey.Escape)
                {
                    args.Handled = true;
                    sideTools.LeftRotateCam.Flyout!.Hide();
                    _ = sideTools.LeftRotateCam.Focus();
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

            void BindTopCommand(CommandToolButton button, EventHandler<RoutedEventArgs> handler)
            {
                topTools.BindCommand(button, sender => handler(sender, new RoutedEventArgs()));
            }

            BindTopCommand(topTools.btnLine, LineButton_Click);
            BindTopCommand(topTools.btnRectangle, RectangleButton_Click);
            BindTopCommand(topTools.btnCircle, CircleButton_Click);
            BindTopCommand(topTools.btnArc, ArcButton_Click);
            BindTopCommand(topTools.btnArc2, Arc2Button_Click);
            BindTopCommand(topTools.btnArc3, Arc3Button_Click);
            BindTopCommand(topTools.btnSpline, SplineButton_Click);
            BindTopCommand(topTools.btnPolygon, PolygonButton_Click);
            BindTopCommand(topTools.btnPoint, PointButton_Click);
            BindTopCommand(topTools.btnEllipse, EllipseButton_Click);
            BindTopCommand(topTools.btnOval, OvalButton_Click);
            BindTopCommand(topTools.btnRadiusSlot, RadiusSlotButton_Click);
            BindTopCommand(topTools.btnTrim, TrimButton_Click);
            BindTopCommand(topTools.btnExtended, ExtendedButton_Click);
            BindTopCommand(topTools.btnOffsetShape, OffsetShapeButton_Click);
            BindTopCommand(topTools.btnJoin, JoinButton_Click);
            BindTopCommand(topTools.btnScale, ScaleButton_Click);
            BindTopCommand(topTools.btnChamferLines, ChamferLinesButton_Click);
            BindTopCommand(topTools.btnStepLines, StepLinesButton_Click);
            BindTopCommand(topTools.btnRoundCornerLines, RoundCornerLinesButton_Click);
            BindTopCommand(topTools.btnExplode, ExplodeButton_Click);
            BindTopCommand(topTools.btnStandardShapeLib, StandardShapeLibButton_Click);
            BindTopCommand(topTools.btnText, TextButton_Click);
            BindTopCommand(topTools.btnTextVector, TextVectorButton_Click);
            BindTopCommand(topTools.btnMarking, MarkingButton_Click);
            BindTopCommand(topTools.btnOpenShape, OpenShapeButton_Click);
            BindTopCommand(topTools.btnCheckShape, CheckShapeButton_Click);
            BindTopCommand(topTools.btnPreviousContourIssue, (_, _) => FocusContourIssue(-1));
            BindTopCommand(topTools.btnNextContourIssue, (_, _) => FocusContourIssue(1));
            BindTopCommand(topTools.btnCorrectContour, CorrectContourButton_Click);
            BindTopCommand(topTools.btnConvertToArcs, ConvertToArcsButton_Click);
            BindTopCommand(topTools.TopCadSettings, OpenGeneralOptions);
            BindTopCommand(topTools.btnTrimExtended, TrimExtendedButton_Click);
            BindTopCommand(topTools.btnShapeProperty, ShapePropertyButton_Click);
            BindTopCommand(topTools.btnHorizontalDimension, QuickAccessHDimension_Click);
            BindTopCommand(topTools.btnVerticalDimension, QuickAccessVDimension_Click);
            BindTopCommand(topTools.btnCADMirrorVertical, QuickAccessVMirror_Click);
            BindTopCommand(topTools.btnCADMirrorHorizontal, QuickAccessHMirror_Click);
            BindTopCommand(topTools.btnShapeDimension, ShapeDimensionButton_Click);
            BindTopCommand(topTools.btnAutoToolPah, AutoToolPahButton_Click);
            BindTopCommand(topTools.btnCleanToolPath, CleanToolPathButton_Click);
            BindTopCommand(topTools.btnManualCutOrer, ManualCutOrerButton_Click);
            BindTopCommand(topTools.btnManualPartCutOrer, ManualPartCutOrerButton_Click);
            BindTopCommand(topTools.btnModifyLeadWithDialog, ModifyLeadWithDialogButton_Click);
            BindTopCommand(topTools.btnLeadSettings, LeadSettingsButton_Click);
            BindTopCommand(topTools.btnRepeatOnIdenicalParts, RepeatOnIdenicalPartsButton_Click);
            BindTopCommand(topTools.btnMoveLead, MoveLeadButton_Click);
            BindTopCommand(topTools.btnToolPathCuttingStrategy, ToolPathCuttingStrategyButton_Click);
            BindTopCommand(topTools.btnModifyLead, ModifyLeadButton_Click);
            BindTopCommand(topTools.btnConvertLead, ConvertLeadButton_Click);
            BindTopCommand(topTools.btnDeleteLead, DeleteLeadButton_Click);
            BindTopCommand(topTools.btnConnectPartsAutomatically, ConnectPartsAutomaticallyButton_Click);
            BindTopCommand(topTools.btnConnectPartsManually, ConnectPartsManuallyButton_Click);
            BindTopCommand(topTools.btnDeleteConnectedParts, DeleteConnectedPartsButton_Click);
            BindTopCommand(topTools.btnDeleteConnectedPartsAll, DeleteConnectedPartsAllButton_Click);
            BindTopCommand(topTools.btnAutoCommonCut, AutoCommonCutButton_Click);
            BindTopCommand(topTools.btnCommonCutBySelection, CommonCutBySelectionButton_Click);
            BindTopCommand(topTools.btnRectangularCommonCut, RectangularCommonCutButton_Click);
            BindTopCommand(topTools.btnCommonCutExplode, CommonCutExplodeButton_Click);
            BindTopCommand(topTools.btnCommonCutByPattern, CommonCutByPatternButton_Click);
            BindTopCommand(topTools.btnCommonCutByPatternPathRemove, CommonCutByPatternPathRemoveButton_Click);
            BindTopCommand(topTools.btnCommonCutByPatternRemove, CommonCutByPatternRemoveButton_Click);
            BindTopCommand(topTools.btnCommonCutBySelectionToolPath, CommonCutBySelectionToolPathButton_Click);
            BindTopCommand(topTools.btnCommonCut, CommonCutButton_Click);
            BindTopCommand(topTools.btnAutoCommonCutPartCutOrer, AutoCommonCutPartCutOrerButton_Click);
            BindTopCommand(topTools.btnManualCommonCutPartCutOrer, ManualCommonCutPartCutOrerButton_Click);
            BindTopCommand(topTools.btnAutoRemnant, AutoRemnantButton_Click);
            BindTopCommand(topTools.btnManualRemnant, ManualRemnantButton_Click);
            BindTopCommand(topTools.btnSaveRemnant, SaveRemnantButton_Click);
            BindTopCommand(topTools.btnDeleteRemnant, DeleteRemnantButton_Click);
            BindTopCommand(topTools.btnDeleteRemnantAll, DeleteRemnantAllButton_Click);
            BindTopCommand(topTools.btnMicroJoint, MicroJointButton_Click);
            BindTopCommand(topTools.btnDeleteMicroJoint, DeleteMicroJointButton_Click);
            BindTopCommand(topTools.btnDeleteMicroJointAll, DeleteMicroJointAllButton_Click);
            BindTopCommand(topTools.btnAutoLoop, AutoLoopButton_Click);
            BindTopCommand(topTools.btnManualLoop, ManualLoopButton_Click);
            BindTopCommand(topTools.btnModifyLoop, ModifyLoopButton_Click);
            BindTopCommand(topTools.btnDeleteLoop, DeleteLoopButton_Click);
            BindTopCommand(topTools.btnDeleteLoops, DeleteLoopsButton_Click);
            BindTopCommand(topTools.btnBevel, BevelButton_Click);
            BindTopCommand(topTools.btnSelectBevelEdge, SelectBevelEdgeButton_Click);
            BindTopCommand(topTools.btnManualCutOnlyBevelEdge, ManualCutOnlyBevelEdgeButton_Click);
            BindTopCommand(topTools.btnLastCutEdge, LastCutEdgeButton_Click);
            BindTopCommand(topTools.btnBevelDelete, BevelDeleteButton_Click);
            BindTopCommand(topTools.btnBevelPiercing, BevelPiercingButton_Click);
            BindTopCommand(topTools.btnExtendBevel, ExtendBevelButton_Click);
            BindTopCommand(topTools.btnDeleteTextMark, DeleteTextMarkButton_Click);
            BindTopCommand(topTools.btnSimulation, SimulationButton_Click);
            BindTopCommand(topTools.btnSimulationEssi, SimulationEssiButton_Click);
            BindTopCommand(topTools.btnStockManagement, StockManagementButton_Click);
            BindTopCommand(topTools.btnMaterialMgmt, MaterialMgmtButton_Click);
            BindTopCommand(topTools.btnCost, CostButton_Click);
            BindTopCommand(topTools.TopCamSettings, OpenGeneralOptions);
            BindTopCommand(topTools.btnExportDirctoryBrowse, ExportDirctoryBrowseButton_Click);
            BindTopCommand(topTools.btnTestSimulation, TestSimulationButton_Click);
            BindTopCommand(topTools.btnRotateShape, RotateShapeButton_Click);
            BindTopCommand(topTools.btnRotateWithAngle, RotateWithAngleButton_Click);
            BindTopCommand(topTools.btnMirrorVertical, QuickAccessVMirror_Click);
            BindTopCommand(topTools.btnMirrorHorizontal, QuickAccessHMirror_Click);
            BindTopCommand(topTools.btnCopyAsArray, QuickAccessCopyAsArray_Click);
            BindTopCommand(topTools.btnMakeGroup, QuickAccessMakeGroup_Click);

            topTools.txtRotationAngle.TextInput += RotationAngleBox_PreviewTextInput;
            topTools.txtRotationAngle.LostFocus += (_, _) => RotationAngleBox_LostKeyboardFocus();
            topTools.txtMicroJointLenght.LostFocus += (_, _) => MicroJointLenghtBox_LostKeyboardFocus();
            topTools.chkUseMicroJointThicknessFromDatabase.IsCheckedChanged += (sender, _) =>
                UseMicroJointThicknessFromDatabaseCheckBox_Unchecked(sender, new RoutedEventArgs());
        }

        private void ApplyResponsiveCommandLayout(double width)
        {
            if (width <= 0 || workspace == null)
            {
                return;
            }
            double phoneMaxWidth = Bounds.Height < 420 ? 640 : 690;
            // Desktop targets are too small for fingers, so a wide Android screen keeps the tablet layout.
            bool touchOnly = Application.Current?.ApplicationLifetime is IActivityApplicationLifetime;
            CommandLayout next = width < phoneMaxWidth ? CommandLayout.Phone : touchOnly || width < 1220 ? CommandLayout.Tablet : CommandLayout.Desktop;
            bool desktop = next == CommandLayout.Desktop;
            bool phone = next == CommandLayout.Phone;
            sideTools.ApplyLayout(desktop, phone, width, Bounds.Height);
            topTools.ApplyLayout(desktop, phone, width, Bounds.Height);
            ribbonMain?.SetCompact(!desktop);
            if (next == commandLayout)
            {
                return;
            }
            commandLayout = next;
            if (ribbonMain != null)
            {
                UpdateTopCommandBarVisibility();
            }
            ApplyCamLayout(Bounds.Height);
            workspace.PlaceSideTools(phone);
            pipeWorkspaceHeader?.SetButtonSize(desktop ? 32 : 44);
        }

        private void CloseCommandDrawers()
        {
            topTools?.CloseMenus();
            sideTools?.CloseMenus();
        }

        private void NestSinglePartManually(IPartInfo partInfo, CamCanvas camCanvas)
        {
            if (partInfo.RemainingParts > 0 && !partInfo.Exclude)
            {
                ManualNesting.SetCommand(camCanvas);
                if (PartPanelHelper.LoadPartObjectsToCanvasForManualNesting(partInfo, camCanvas))
                {
                    ManualNesting.PartFile = partInfo.Data!;
                    camCanvas.isManualNesting = true;
                    ManualNestingCommand manualNestingCommand = new()
                    {
                        CurrentCanvas = camCanvas
                    };
                    manualNestingCommand.OnManualNestingPartAdded = (EventHandler)Delegate.Combine(manualNestingCommand.OnManualNestingPartAdded, new EventHandler(ManualNestingPartPlaced));
                    RunCommand(manualNestingCommand);
                }
            }
        }

        private void NestGroupedPartManually(GroupedPartInfo otherGroupedPartInfo, CamCanvas camCanvas, List<CAMShapeTool>? camShapes = null)
        {
            bool flag = false;
            if (!PartPanelHelper.IsValidGroupPartForNesting(otherGroupedPartInfo, ref flag))
            {
                _ = flag
                    ? DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error)
                    : DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CancelActiveCommand();
                return;
            }
            camCanvas.DataModel.DeselectedAllShapes();
            List<CAMShapeTool> otherCamShapes = [];
            List<CAMShapeTool>? list = camShapes;
            if (list == null)
            {
                list = CCAImportExport.OpenCamShapes(otherGroupedPartInfo.Data!);
                if (list == null)
                {
                    return;
                }
            }
            list.ForEach(camShape =>
            {
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
                cAMShapeTool.UpdateMeasurementsAndLocation();
                otherCamShapes.Add(cAMShapeTool);
            });
            Configuration configuration = Configuration.GetConfiguration();
            RectangleLight boundingRectangleLightIncludingBevel = RectangleHelper.GetBoundingRectangleLightIncludingBevel(otherCamShapes);
            UnitPoint unitPoint = new(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
            UnitPoint offSet = new(configuration.SheetLeftMargin - boundingRectangleLightIncludingBevel.Left, configuration.SheetBottomMargin - boundingRectangleLightIncludingBevel.Top);
            foreach (CAMShapeTool item in otherCamShapes)
            {
                item.UpdateMeasurementsAndLocation();
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurementsAndLocation();
                item.IsSelected = true;
                camCanvas.DataModel.AddObjectToSelectedList(item);
            }
            MoveCommand moveCommand = new(CommonEnums.ECommandType.GroupObjects);
            moveCommand.OnGroupingCompleted += (sender, e) =>
            {
                if (sender != null)
                {
                    if (camCanvas.MCommandHelper.LastPartInfo is GroupedPartInfo groupedPartInfo)
                    {
                        groupedPartInfo.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
                        ManualNesting.ClearAll();
                        List<CAMShapeTool>? groupedShapes = sender as List<CAMShapeTool>;
                        groupedShapes!.ForEach(otherCamShape =>
                        {
                            otherCamShape.UpdateMeasurementsAndLocation();
                        });
                        NestGroupedPartManually(groupedPartInfo, camCanvas, groupedShapes);
                    }
                    else
                    {
                        ManualNesting.ClearAll();
                    }
                }
            };
            RunCommand(moveCommand);
            _ = camCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended([.. otherCamShapes.Cast<IDrawObject>()], ref unitPoint, CommonEnums.ECommandType.GroupObjects, otherGroupedPartInfo);
        }

        private void NestConnectedPartManually(ConnectedPartInfo otherConnectedPartInfo, CamCanvas camCanvas, CAMShapeTool? camShape = null)
        {
            bool flag = false;
            if (!PartPanelHelper.IsValidConnectedPartForNesting(otherConnectedPartInfo, ref flag))
            {
                _ = flag
                    ? DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error)
                    : DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CancelActiveCommand();
                return;
            }
            camCanvas.DataModel.DeselectedAllShapes();
            CAMShapeTool? cAMShapeTool = null;
            if (camShape == null)
            {
                List<IDrawObject> list = new CCAImportExport().Open(otherConnectedPartInfo.Data!.ToString());
                cAMShapeTool = (list[0].Clone() as CAMShapeTool)!;
            }
            else
            {
                cAMShapeTool = (camShape.Clone() as CAMShapeTool)!;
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
            camCanvas.DataModel.AddObjectToSelectedList(cAMShapeTool);
            MoveCommand moveCommand = new(CommonEnums.ECommandType.ConnectObjects);
            moveCommand.OnConnectedShapeFittingCompleted += (sender, e) =>
            {
                if (sender != null)
                {
                    if (camCanvas.MCommandHelper.LastPartInfo is ConnectedPartInfo connectedPartInfo)
                    {
                        connectedPartInfo.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
                        ManualNesting.ClearAll();
                        CAMShapeTool camShapeTool = (sender as List<CAMShapeTool>)![0];
                        camShapeTool.UpdateMeasurementsAndLocation();
                        NestConnectedPartManually(connectedPartInfo, camCanvas, camShapeTool);
                    }
                    else
                    {
                        ManualNesting.ClearAll();
                    }
                }
            };
            RunCommand(moveCommand);
            UnitPoint unitPoint = new(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
            _ = camCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended([cAMShapeTool], ref unitPoint, CommonEnums.ECommandType.ConnectObjects, otherConnectedPartInfo);
        }

        private void NestCommonCutPartManually(CommonCutPartInfo otherCommonCutPartInfo, CamCanvas camCanvas, CAMShapeTool? camShape = null)
        {
            bool flag = false;
            if (!PartPanelHelper.IsValidCommonCutPartForNesting(otherCommonCutPartInfo, ref flag))
            {
                _ = flag
                    ? DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error)
                    : DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CancelActiveCommand();
                return;
            }
            camCanvas.DataModel.DeselectedAllShapes();
            CAMShapeTool? cAMShapeTool = null;
            if (camShape == null)
            {
                List<IDrawObject> list = new CCAImportExport().Open(otherCommonCutPartInfo.Data!.ToString());
                cAMShapeTool = (list[0].Clone() as CAMShapeTool)!;
            }
            else
            {
                cAMShapeTool = (camShape.Clone() as CAMShapeTool)!;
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
            camCanvas.DataModel.AddObjectToSelectedList(cAMShapeTool);
            MoveCommand moveCommand = new(CommonEnums.ECommandType.ConnectObjects);
            moveCommand.OnConnectedShapeFittingCompleted += (sender, e) =>
            {
                if (sender != null)
                {
                    if (camCanvas.MCommandHelper.LastPartInfo is CommonCutPartInfo commonCutPartInfo)
                    {
                        commonCutPartInfo.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
                        ManualNesting.ClearAll();
                        CAMShapeTool camShapeTool = (sender as List<CAMShapeTool>)![0];
                        camShapeTool.UpdateMeasurementsAndLocation();
                        NestCommonCutPartManually(commonCutPartInfo, camCanvas, camShapeTool);
                    }
                    else
                    {
                        ManualNesting.ClearAll();
                    }
                }
            };
            RunCommand(moveCommand);
            UnitPoint unitPoint = new(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
            _ = camCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended([cAMShapeTool], ref unitPoint, CommonEnums.ECommandType.ConnectObjects, otherCommonCutPartInfo);
        }

        private void StartManualNesting(IPartInfo partInfo, bool flag = false)
        {
            if (!flag)
            {
                ManualNesting.ClearAll();
                ManualNesting.SetSheetRectange(camCanvas);
            }
            if (partInfo is SinglePartInfo)
            {
                NestSinglePartManually(partInfo, camCanvas);
            }
            else if (partInfo is GroupedPartInfo)
            {
                NestGroupedPartManually((partInfo as GroupedPartInfo)!, camCanvas);
            }
            else if (partInfo is ConnectedPartInfo)
            {
                NestConnectedPartManually((partInfo as ConnectedPartInfo)!, camCanvas);
            }
            else if (partInfo is CommonCutPartInfo)
            {
                NestCommonCutPartManually((partInfo as CommonCutPartInfo)!, camCanvas);
            }
            camCanvas.DoInvalidate();
        }

        private void NestPartManually(IPartInfo partInfo)
        {
            StartManualNesting(partInfo);
        }

        private void HidePart(IPartInfo partInfo)
        {
            if (partInfo != null)
            {
                partInfo.IsVisible = false;
                _ = camCanvas.ActivePartsCollection.Remove(partInfo);
            }
        }

        private void AddSelectedParts(AddPart addPart, bool isAutoNesting)
        {
            List<SinglePartInfo> added = [];
            List<AddPartDataGrid> selectedShapes = addPart.SelectedShapes;
            if (!camCanvas.IsAddPart)
            {
                camCanvas.PartsCollection.Clear();
            }
            for (int i = 0; i < selectedShapes.Count; i++)
            {
                AddPartDataGrid addPartDataGrid = selectedShapes[i];
                _ = addPartDataGrid.ShapeName;
                string filePath = addPartDataGrid.FilePath;
                if (!File.Exists(filePath))
                {
                    continue;
                }
                bool flag = false;
                foreach (IPartInfo item in camCanvas.PartsCollection)
                {
                    if ((item != null || item is SinglePartInfo) && item.Data!.Equals(filePath, StringComparison.OrdinalIgnoreCase))
                    {
                        item.TotalParts += addPartDataGrid.Quantity;
                        if (isAutoNesting && !camCanvas.IsCancelNesting)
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
                CAMShapeTool cAMShapeTool = (CAMShapeTool)addPartDataGrid.DrawingShapes.First();
                cAMShapeTool.RotateShape(0.0 - cAMShapeTool.RotationAngleAdjusted, cAMShapeTool.BoundingBoxCenter);
                CAMShapeTool camShapeTool = (CAMShapeTool)addPartDataGrid.OffsetDrawingShapes.First();
                camShapeTool.RotateShape(0.0 - camShapeTool.RotationAngleAdjusted, camShapeTool.BoundingBoxCenter);
                SinglePartInfo? singlePartInfo = PartPanelHelper.CreateSinglePart(cAMShapeTool, camShapeTool, addPartDataGrid.Quantity, addPartDataGrid.ShapeName, filePath, addPartDataGrid.DrawingFillColor, addPartDataGrid.Notes);
                if (singlePartInfo == null)
                {
                    continue;
                }
                if (isAutoNesting && !camCanvas.IsCancelNesting)
                {
                    int num = Enumerable.Count(addPart.LstCAMShapes, camShape => string.Equals(camShape.Data!.ToString(), filePath, StringComparison.Ordinal));
                    singlePartInfo.NestedParts = singlePartInfo.TotalParts - num;
                }
                camCanvas.PartsCollection.Add(singlePartInfo);
                added.Add(singlePartInfo);
            }
            if (!isAutoNesting && addPart.HasTransferredParts && added.Count > 0)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddParts(added));
            }
        }

        private async void NewJobButton_Click(object? sender, RoutedEventArgs e)
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAM)
            {
                _ = await StartNewCamJob().ConfigureAwait(true);
            }
            else
            {
                if (CurrentAppMode != CommonEnums.EApplicationMode.PipeCam)
                {
                    return;
                }
                if (otherAddPart != null)
                {
                    otherAddPart = null;
                }
                BevelOffset.ClearMaterialThicknessDetails();
                CommonCutLeadPatternSelectionHelper.ClearCommonCutPattern();
                ucPipeOptionDialog = null;
                List<CommonEnums.PipeOptionDialogTabs> pipeOptionDialogTabsList =
                [
                    CommonEnums.PipeOptionDialogTabs.PipeSheetSize,
                    CommonEnums.PipeOptionDialogTabs.PipeSheetMargins,
                    CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy,
                    CommonEnums.PipeOptionDialogTabs.PipeSimulation,
                ];
                List<CommonEnums.PipeOptionDialogTabs> pipeOptionTabs = pipeOptionDialogTabsList;
                FrmPipeOptionDialog frmPipeOptionDialog = new(pipeOptionTabs)
                {
                    CamCanvas = camCanvas,
                    DialogMode = Mode.NewPipeJobDialog
                };
                Configuration configuration = Configuration.Clone();
                frmPipeOptionDialog.SettingsChanged += async (obj, e2) =>
                {
                    ucPipeOptionDialog = frmPipeOptionDialog.ucPipesOptionDialog;
                    ApplyConfigurationToCanvas();
                    frmPipeOptionDialog.RemoveEventHandlers();
                    if (configuration.MeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
                    {
                        ConvertSheetUnits(configuration.MeasurementUnit);
                    }
                    camCanvas.IsAddPart = false;
                    if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME"), StringComparison.Ordinal))
                    {
                        camCanvas.NewFile();
                    }
                    await StartNesting(configuration).ConfigureAwait(true);
                    ShowMaterialSummary();
                };
                if (OwnerWindow is { } owner)
                {
                    DialogHelper.ShowOwnedAvaloniaDialog(owner, frmPipeOptionDialog);
                }
                else
                {
                    frmPipeOptionDialog.ucPipesOptionDialog.IsContinuous = false;
                    frmPipeOptionDialog.ucPipesOptionDialog.CamCanvas = camCanvas;
                    await PresentHostedWindow(frmPipeOptionDialog).ConfigureAwait(true);
                }
            }
        }

        private async void AddPartButton_Click(object? sender, RoutedEventArgs e)
        {
            if (SelectedPanel == null || IsCamBusy)
            {
                return;
            }
            camWorkspacePanel!.ShowParts();
            otherAddPart = null;
            AddPart addPart = new(camCanvas, [.. camCanvas.PartsCollection]) { IsAddPart = true };
            _ = await PresentExistingCamParts(addPart).ConfigureAwait(true);
        }

        private async Task<bool> PresentExistingCamParts(AddPart addPart)
        {
            await ShowAddPart(addPart).ConfigureAwait(true);
            if (!addPart.IsEditShape && addPart.LstCAMShapes is not { Count: > 0 })
            {
                return false;
            }

            camCanvas.IsAddPart = true;
            texts = [];
            camSheetBeforeNesting = camCanvas.CurrentSheetIndex;
            camCanvas.SelectedPanel = SelectedPanel;
            if (addPart.IsEditShape)
            {
                EditPartDrawing(addPart);
            }
            else if (addPart.LstCAMShapes != null && addPart.LstCAMShapes.Count > 0)
            {
                if (camCanvas.PartsCollection.Count > 0)
                {
                    foreach (IPartInfo partInfo in camCanvas.PartsCollection)
                    {
                        if (partInfo is not SinglePartInfo)
                        {
                            continue;
                        }
                        SinglePartInfo singlePartInfo = (SinglePartInfo)partInfo;
                        string partData = singlePartInfo.Data!;
                        addPart.LstCAMShapes.ForEach(camShape =>
                        {
                            if (camShape.Data!.ToString()!.Equals(partData, StringComparison.OrdinalIgnoreCase))
                            {
                                camShape.DrawingFillColor = singlePartInfo.DrawingFillColor;
                            }
                        });
                    }
                }
                camCanvas.SaveShapesToMultiSheetDirectory();
                _ = Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
                camCanvas.MultiSheetFileNames.ForEach(text =>
                {
                    string item = SheetHelper.TakeSheetBackup(camCanvas, text);
                    texts.Add(item);
                });
                camCanvas.LstCamShapes = camCanvas.GetCurrentCamShapes();
                NestAddedParts(addPart);
            }
            UpdateDocumentTitle();
            return true;
        }

        private async Task StartNesting(Configuration configuration)
        {
            try
            {
                if (nestingTaskContext != null && nestingTaskContext.GetNestingTaskStaus() == TaskStatus.Running)
                {
                    _ = DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("NESTING_IN_PROGRESS"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                AddPart addPart = new(camCanvas, [.. camCanvas.PartsCollection]);
                await ShowAddPart(addPart).ConfigureAwait(true);
                switch (addPart.NestingType)
                {
                    case CommonEnums.NestingAlgorithm.Cancel:
                    default:
                        _ = Configuration.TryCommitJobSettings(CurrentAppMode, configuration);
                        ucPipeOptionDialog = null;
                        ApplyConfigurationToCanvas();
                        break;
                    case CommonEnums.NestingAlgorithm.ManualNesting:
                    case CommonEnums.NestingAlgorithm.BestFitAutoNesting:
                    case CommonEnums.NestingAlgorithm.QuickFitAutoNesting:
                        if (addPart.LstCAMShapes != null && addPart.LstCAMShapes.Count > 0)
                        {
                            if (ucPipeOptionDialog != null && ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
                            {
                                ucPipeOptionDialog = null;
                                camCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.EApplicationMode.PipeCam);
                                ApplyConfigurationToCanvas();
                            }
                            _ = camCanvas.IsAddPart;
                            if (!camCanvas.IsAddPart)
                            {
                                FileManager.DeleteFiles(ApplicationPaths.MultiSheetDirectory);
                                FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.GroupPartsDirectory);
                                FileManager.DeleteFiles(ApplicationPaths.GroupPartsDirectory);
                                pnlMultiSheet!.Children.Clear();
                                camCanvas.DataModel.Clear();
                                camCanvas.ClearAll();
                            }
                            if (pnlMultiSheet!.IsVisible)
                            {
                                pnlMultiSheet.IsVisible = false;
                            }
                            camCanvas.DoInvalidate();
                            NestAddedParts(addPart);
                        }
                        else
                        {
                            _ = Configuration.TryCommitJobSettings(CurrentAppMode, configuration);
                            ucPipeOptionDialog = null;
                            ApplyConfigurationToCanvas();
                        }
                        break;
                    case CommonEnums.NestingAlgorithm.IsEditShape:
                        EditPartDrawing(addPart);
                        break;
                    case CommonEnums.NestingAlgorithm.OpenNestFile:
                        if (!Configuration.TryCommitJobSettings(CurrentAppMode, configuration))
                        {
                            return;
                        }
                        OpenDrawingFile(
                        [
                        CommonEnums.FileExtension.CCA,
                        CommonEnums.FileExtension.ESSI
                        ]);
                        break;
                }
                UpdateDocumentTitle();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private void NestAddedParts(AddPart addPart)
        {
            CancelActiveCommand();
            camCanvas.DisableMouseMove();
            SetInterfaceCulture(cadCanvas.ConfigurationSettings.CurrentLanguage);
            Stopwatch stopwatch = new();
            TaskScheduler taskScheduler = TaskScheduler.FromCurrentSynchronizationContext();
            ReleaseNestingResult();
            nestingTaskContext = new NestingTaskContext();
            nestingTaskContext.NestingProgressChanged += NestingProgressed;
            nestingTaskContext.NestingCompleted += AddedPartsNestingCompleted;
            nestingTaskContext.NestingErrorOccured += HandleNestingError;
            nestingTaskContext.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(addPart, stopwatch);
            nestingTaskContext.OnResetProgressBar += () =>
            {
                Dispatcher.UIThread.EnsureUIThreadSync(() =>
                {
                    otherBusyIndicatorManager.Reset();
                });
            };
            switch (addPart.NestingType)
            {
                case CommonEnums.NestingAlgorithm.ManualNesting:
                    camCanvas.isManualNesting = true;
                    if (!camCanvas.IsAddPart)
                    {
                        camCanvas.MultiSheetFileNames.ForEach(text =>
                        {
                            if (File.Exists(text))
                            {
                                File.Delete(text);
                            }
                        });
                        camCanvas.MultiSheetFileNames.Clear();
                        UcSheetInfo ucSheetInfo = AddNewSheet();
                        camCanvas.MultiSheetFileNames.Add(ucSheetInfo.Name);
                        camCanvas.CurrentSheetIndex = 0;
                    }
                    ShowNestedSheets(addPart, TimeSpan.Zero);
                    break;
                case CommonEnums.NestingAlgorithm.Cancel:
                case CommonEnums.NestingAlgorithm.BestFitAutoNesting:
                case CommonEnums.NestingAlgorithm.IsEditShape:
                case CommonEnums.NestingAlgorithm.OpenNestFile:
                default:
                    throw new ArgumentOutOfRangeException(nameof(addPart), addPart.NestingType, null);
                case CommonEnums.NestingAlgorithm.QuickFitAutoNesting:
                    otherBusyIndicatorManager.OnCancel -= IbusyIndicator_1_OnCancel;
                    otherBusyIndicatorManager.OnCancel += IbusyIndicator_1_OnCancel;
                    otherBusyIndicatorManager.IsBusy = true;
                    camCanvas.isManualNesting = false;
                    if (!camCanvas.IsAddPart)
                    {
                        camCanvas.SetDefaultOriginPoint();
                    }
                    foreach (NestingShapeGroup item in addPart.NestingShapeGroupList)
                    {
                        List<CAMShapeTool> shapes = item.Shapes;
                        IPartInfo? otherPartInfo = camCanvas.PartsCollection.FirstOrDefault(partInfo => partInfo.Data!.Equals(shapes[0].Data!.ToString(), StringComparison.Ordinal));
                        if (otherPartInfo != null)
                        {
                            shapes.ForEach(camShape =>
                            {
                                camShape.DrawingFillColor = otherPartInfo.DrawingFillColor;
                            });
                        }
                    }
                    stopwatch.Start();
                    nestingTaskContext.StartNestingTask(() =>
                    {
                        addPart.LstCAMShapes = ApplicationInfo.IsPipeCAM()
                            ? NestingAlgorithmHelper.GetPipeNestingAlgorithm().StartNestingMain(addPart.NestingShapeGroupList, addPart.LstCAMShapes, camCanvas, nestingTaskContext)
                            : NestingAlgorithmHelper.GetQuickNestingAlgorithm().StartNestingMain(addPart.NestingShapeGroupList, addPart.LstCAMShapes, camCanvas, nestingTaskContext);
                    });
                    break;
            }
        }

        private void HandleNestingError(Exception exception)
        {
            otherBusyIndicatorManager.IsBusy = false;
            Dispatcher.UIThread.EnsureUIThread(() =>
            {
                sideTools.btnAutonestRemaningShape.IsEnabled = true;
            });
            camCanvas.EnableMouseMove();
            SetNestingFailure(exception);
            if (exception != null)
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private void NestingProgressed(double value, string? text, string? progressTitle)
        {
            ShowNestingProgress(value, text, progressTitle);
        }

        private void ShowNestingProgress(double value, string? text, string? progressTitle)
        {
            int num = Convert.ToInt32(value);
            if (num <= 100)
            {
                otherBusyIndicatorManager.SetProgress(num);
            }
            if (!string.IsNullOrEmpty(text))
            {
                otherBusyIndicatorManager.SetMessage(text);
            }
            if (!string.IsNullOrEmpty(progressTitle))
            {
                otherBusyIndicatorManager.SetTitle(progressTitle);
            }
        }

        private void AddedPartsNestingCompleted(NestingTaskContext.NestingCompletedEventArgument? nestingCompletedEventArgument)
        {
            otherBusyIndicatorManager.IsBusy = false;
            if (nestingCompletedEventArgument?.AddedCamShapes is AddPart addPart)
            {
                nestingCompletedEventArgument.StopWatch.Stop();
                camCanvas.EnableMouseMove();
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    ShowNestedSheets(addPart, nestingCompletedEventArgument.StopWatch.Elapsed, nestingCompletedEventArgument.IsOutOfSheet);
                }, DispatcherPriority.Send);
            }
        }

        private static void ShowNestingMessage(string text)
        {
            Dispatcher.UIThread.Post(() => DialogHelper.ShowMessage(null, text), DispatcherPriority.Normal);
        }

        private void SetNestingResult(bool cancelled, bool outOfSheet = false, TimeSpan elapsed = default)
        {
            string key = cancelled ? "NESTING_CANCELED" : outOfSheet ? "SHAPE_OUT_OF_SHEET" : "NESTING_COMPLETED";
            string message = CommonFunction.GetUIMessage(key);
            camCanvas.SetStatusBarMessage(message);
            // The status bar has one short line, which cuts off why nothing was placed.
            if (outOfSheet && !cancelled && OwnerWindow is { } owner)
            {
                _ = DialogHelper.ShowOwnedMessageAsync(owner, message, null, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
            }
            Debug.WriteLine($"{message} ({elapsed.TotalSeconds:F2} s)");
        }

        private void SetNestingFailure(Exception error)
        {
            if (error == null || nestingTaskContext?.CancellationToken.IsCancellationRequested == true)
            {
                SetNestingResult(cancelled: true);
            }
            else
            {
                camCanvas.SetStatusBarMessage(CommonFunction.GetUIMessage("OPERATION_FAILED"));
            }
        }

        private int camSheetBeforeNesting;

        private void ShowNestedSheets(AddPart addPart, TimeSpan timeSpan, bool outOfSheet = false)
        {
            canEditToolPath = false;
            UpdateToolPathButtons(isEnabled: true);
            CancelActiveCommand();
            camCanvas.EnableMouseMove();
            if (!Directory.Exists(ApplicationPaths.MultiSheetDirectory))
            {
                addPart.Dispose();
                return;
            }
            bool flag = !camCanvas.isManualNesting;
            if (!camCanvas.isManualNesting && camCanvas.IsCancelNesting)
            {
                camCanvas.DataModel.DeleteAllObject();
                camCanvas.MultiSheetFileNames.ForEach(File.Delete);
                camCanvas.MultiSheetFileNames.Clear();
                if (camCanvas.IsAddPart && texts is { Count: > 0 })
                {
                    camCanvas.MultiSheetFileNames.AddRange(texts);
                    camCanvas.CurrentSheetIndex = Math.Clamp(camSheetBeforeNesting, 0, texts.Count - 1);
                    _ = SheetHelper.LoadSheetToCanvas(texts[camCanvas.CurrentSheetIndex], camCanvas);
                }
            }
            else if (texts != null)
            {
                texts.ForEach(File.Delete);
                texts.Clear();
            }
            List<string> otherTexts = [.. camCanvas.MultiSheetFileNames];
            Dispatcher.UIThread.Invoke(() =>
            {
                pnlMultiSheet!.Children.Clear();
                if (otherTexts.Count == 0)
                {
                    Configuration configuration = Configuration.GetConfiguration();
                    _ = new SheetDimensions(configuration.SheetWidth, configuration.SheetHeight);
                    _ = AddNewSheet();
                    ActivateSheet((pnlMultiSheet.Children[0] as UcSheetInfo)!);
                }
                else
                {
                    AddSheetsFromFiles([.. otherTexts]);
                }
                pnlMultiSheet.IsVisible = true;
            });
            if (flag && camCanvas.IsCancelNesting)
            {
                camCanvas.IsCancelNesting = false;
                CancelActiveCommand();
                SetNestingResult(cancelled: true);
                addPart.DeleteUncommittedTransferFiles();
                addPart.Dispose();
                return;
            }
            AddSelectedParts(addPart, flag);
            if (!flag)
            {
                List<TextMarkTool>? remanantMarkingTexts = camCanvas.RemanantMarkingTexts;
                if (!camCanvas.IsAddPart)
                {
                    ResetManualNesting();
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
                    camCanvas.DataModel.ActiveDrawingObjects.ForEach(drawObject =>
                    {
                        drawObject.ShapeParam.SetDirty(isDirty: true);
                    });
                    camCanvas.DoInvalidate();
                }
            }
            addPart.Dispose();
            UpdateSheetControls();
            if (flag)
            {
                SetNestingResult(cancelled: false, outOfSheet, timeSpan);
            }
        }

        private void NestRemainingParts()
        {
            if (camCanvas == null || camCanvas.PartsCollection.Count == 0 || !camCanvas.PartsCollection.OfType<SinglePartInfo>().ToList()
                .Any(otherSinglePartInfo => otherSinglePartInfo.RemainingParts > 0))
            {
                return;
            }
            sideTools.btnAutonestRemaningShape.IsEnabled = false;
            otherBusyIndicatorManager.IsBusy = true;
            camCanvas.IsAddPart = true;
            this.texts = [];
            camSheetBeforeNesting = camCanvas.CurrentSheetIndex;
            camCanvas.SelectedPanel = SelectedPanel;
            camCanvas.SaveShapesToMultiSheetDirectory();
            _ = Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
            camCanvas.MultiSheetFileNames.ForEach(text =>
            {
                string item = SheetHelper.TakeSheetBackup(camCanvas, text);
                this.texts.Add(item);
            });
            CancelActiveCommand();
            NestingHelper.ClearRotationCache();
            camCanvas.DisableMouseMove();
            SetInterfaceCulture(cadCanvas.ConfigurationSettings.CurrentLanguage);
            List<CAMShapeTool> lstCloseShapes = [];
            List<NestingShapeGroup> lstNestingShapeGroup = [];
            TaskScheduler taskScheduler = TaskScheduler.FromCurrentSynchronizationContext();
            if (camCanvas.PartsCollection.Count <= 0)
            {
                return;
            }
            _ = Task.Factory.StartNew(() =>
            {
                foreach (IPartInfo partInfo in camCanvas.PartsCollection)
                {
                    if (partInfo is SinglePartInfo)
                    {
                        SinglePartInfo? singlePartInfo = partInfo as SinglePartInfo;
                        if (!singlePartInfo!.Exclude && singlePartInfo.RemainingParts != 0)
                        {
                            CAMShapeTool cAMShapeTool = (CAMShapeTool)singlePartInfo.Part!.Clone();
                            cAMShapeTool.Data = singlePartInfo.Data;
                            Configuration configurationSettings = camCanvas.ConfigurationSettings;
                            double num = configurationSettings.SheetHeight - configurationSettings.SheetTopMargin - configurationSettings.SheetBottomMargin - configurationSettings.CuttingOffset;
                            double usableWidth = configurationSettings.SheetWidth - configurationSettings.SheetLeftMargin - configurationSettings.SheetRightMargin - configurationSettings.CuttingOffset;
                            cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool);
                            NestingShapeGroup item = new(cAMShapeTool, singlePartInfo.RemainingParts);
                            lstNestingShapeGroup.Add(item);
                            for (int i = singlePartInfo.NestedParts; i < singlePartInfo.TotalParts; i++)
                            {
                                lstCloseShapes.Add(cAMShapeTool);
                            }
                        }
                    }
                }
            }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Current).ContinueWith(task =>
            {
                if (lstCloseShapes.Count == 0)
                {
                    Dispatcher.UIThread.EnsureUIThreadSync(() =>
                    {
                        otherBusyIndicatorManager.IsBusy = false;
                        sideTools.btnAutonestRemaningShape.IsEnabled = true;
                    });
                }
                else
                {
                    Dispatcher.UIThread.EnsureUIThreadSync(() =>
                    {
                        ReleaseNestingResult();
                    });
                    Stopwatch stopwatch = new();
                    nestingTaskContext = new NestingTaskContext();
                    nestingTaskContext.NestingProgressChanged += NestingProgressed;
                    nestingTaskContext.NestingCompleted += RemainingNestingCompleted;
                    nestingTaskContext.NestingErrorOccured += HandleNestingError;
                    nestingTaskContext.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(lstCloseShapes, stopwatch);
                    nestingTaskContext.OnResetProgressBar += () =>
                    {
                        Dispatcher.UIThread.EnsureUIThreadSync(() =>
                        {
                            otherBusyIndicatorManager.Reset();
                        });
                    };
                    camCanvas.isManualNesting = false;
                    otherBusyIndicatorManager.OnCancel -= IbusyIndicator_1_OnCancel;
                    otherBusyIndicatorManager.OnCancel += IbusyIndicator_1_OnCancel;
                    stopwatch.Start();
                    nestingTaskContext.StartNestingTask(() =>
                    {
                        _ = NestingAlgorithmHelper.GetQuickNestingAlgorithm().StartNestingMain(lstNestingShapeGroup, lstCloseShapes, camCanvas, nestingTaskContext);
                    });
                }
            }, TaskScheduler.Current);
        }

        private void ShowRemainingNestedSheets(Dictionary<SinglePartInfo, int> lookup, NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument)
        {
            canEditToolPath = false;
            UpdateToolPathButtons(isEnabled: true);
            CancelActiveCommand();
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
                    camCanvas.MultiSheetFileNames.AddRange(texts!);
                    camCanvas.CurrentSheetIndex = 0;
                    _ = SheetHelper.LoadSheetToCanvas(texts![camCanvas.CurrentSheetIndex], camCanvas);
                    DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString(CultureInfo.CurrentCulture);
                }
            }
            else if (texts != null)
            {
                texts.ForEach(File.Delete);
                texts.Clear();
            }
            List<string> otherTexts = [.. camCanvas.MultiSheetFileNames];
            Dispatcher.UIThread.Invoke(() =>
            {
                pnlMultiSheet!.Children.Clear();
                if (otherTexts.Count == 0)
                {
                    Configuration configuration = Configuration.GetConfiguration();
                    SheetDimensions sizeF = new(configuration.SheetWidth, configuration.SheetHeight);
                    _ = AddSheetWithSize(sizeF);
                    ActivateSheet((pnlMultiSheet.Children[0] as UcSheetInfo)!);
                }
                else
                {
                    AddSheetsFromFiles([.. otherTexts]);
                    if (otherTexts.Count > 0)
                    {
                        pnlMultiSheet.IsVisible = true;
                    }
                }
            });
            if (!nestingCompletedEventArgument.IsOutOfSheet && !camCanvas.IsCancelNesting)
            {
                foreach (IPartInfo partInfo in camCanvas.PartsCollection)
                {
                    if (partInfo is SinglePartInfo)
                    {
                        KeyValuePair<SinglePartInfo, int> keyValuePair = lookup.SingleOrDefault(entry => entry.Key.Data!.Equals(partInfo.Data, StringComparison.OrdinalIgnoreCase));
                        if (keyValuePair.Key != null)
                        {
                            partInfo.NestedParts += keyValuePair.Value;
                        }
                    }
                }
            }
            if (!flag)
            {
                List<TextMarkTool>? remanantMarkingTexts = camCanvas.RemanantMarkingTexts;
                if (!camCanvas.IsAddPart)
                {
                    ResetManualNesting();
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
                CancelActiveCommand();
                SetNestingResult(cancelled: true);
            }
            else if (flag)
            {
                camWorkspaceChanged = true;
                SetNestingResult(cancelled: false, nestingCompletedEventArgument.IsOutOfSheet,
                    nestingCompletedEventArgument.StopWatch.Elapsed);
            }
        }

        private void RemainingNestingCompleted(NestingTaskContext.NestingCompletedEventArgument? nestingCompletedEventArgument)
        {
            otherBusyIndicatorManager.IsBusy = false;
            if (nestingCompletedEventArgument?.AddedCamShapes is List<CAMShapeTool> list)
            {
                nestingCompletedEventArgument.StopWatch.Stop();
                Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, camCanvas);
                camCanvas.EnableMouseMove();
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    ShowRemainingNestedSheets(singlePartInfosFromCamShapes, nestingCompletedEventArgument);
                    sideTools.btnAutonestRemaningShape.IsEnabled = true;
                }, DispatcherPriority.Send);
            }
        }

        private void RemainingSheetsNestingCompleted(NestingTaskContext.NestingCompletedEventArgument? nestingCompletedEventArgument)
        {
            otherBusyIndicatorManager.IsBusy = false;
            if (nestingCompletedEventArgument?.AddedCamShapes is List<CAMShapeTool> list)
            {
                nestingCompletedEventArgument.StopWatch.Stop();
                Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, camCanvas);
                camCanvas.EnableMouseMove();
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    ShowRemainingNestedSheets(singlePartInfosFromCamShapes, nestingCompletedEventArgument);
                });
            }
        }

        private void ResetManualNesting()
        {
            camCanvas.ClearAllExceptInformerLayer();
            ManualNesting.ClearAll();
            ManualNesting.SetCommand(camCanvas);
            ManualNesting.SetSheetRectange(camCanvas);
        }

        private async void AddCamSheet()
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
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
                await dialog.ShowDialog(owner).ConfigureAwait(true);
                accepted = dialog.Accepted;
            }
            else
            {
                accepted = await EditNewCamSheet(sheet).ConfigureAwait(true);
            }

            if (accepted)
            {
                LoadStockSheet(sheet.SelectedStockSheetInfo, sheet.Width, sheet.Height);
            }
        }

        private async void StockManagementButton_Click(object? sender, RoutedEventArgs e)
        {
            StockSheetInfo? selected;
            if (OwnerWindow is { } owner)
            {
                FrmStockSheetSelection dialog = new();
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
                selected = dialog.Accepted ? dialog.SelectedStockSheetInfo : null;
            }
            else
            {
                selected = await SelectCamStockSheet().ConfigureAwait(true);
            }
            if (selected != null)
            {
                LoadStockSheet(selected, selected.Width, selected.Height);
                camCanvas.DoInvalidate();
            }
        }

        private void LoadStockSheet(StockSheetInfo? stockSheetInfo, double value, double sheetHeight)
        {
            SaveActiveSheet();
            StockManager.RemoveSelection();
            camCanvas.StockSheetId = -1;
            camCanvas.IsStockSheetQtyUpdated = false;
            if (stockSheetInfo != null)
            {
                StockManager.SelectedSheetInfo = stockSheetInfo;
            }
            SheetDimensions size = stockSheetInfo == null ? new SheetDimensions(value, sheetHeight)
                : new SheetDimensions(stockSheetInfo.Width, stockSheetInfo.Height);
            camCanvas.SetSizeOfCanvas(size);
            Configuration.ReadAndUpdateLastJobConfig();
            UcSheetInfo ucSheetInfo = AddNewSheet();
            camWorkspaceChanged = true;
            ucSheetInfo.SheetSize = size;
            MarkSheetSelected(ucSheetInfo);
            camCanvas.RebuildCanvasGeometry();
            camCanvas.CalculateRemnantSheetArea();
            ucSheetInfos.Clear();
            StockManager.RemoveSelection();
            FitCanvasToWindow();
        }

        private async Task DeleteSelectedCamSheets()
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD || IsCamBusy || SelectedPanel is not { } selectedSheet)
            {
                return;
            }

            CommonEnums.EApplicationMode mode = CurrentAppMode;
            UcSheetInfo[] otherSheets = isMultiSheetSelected ? [.. ucSheetInfos.Where(sheet => sheet != selectedSheet).Distinct()] : [];
            int count = otherSheets.Length + 1;
            bool multiple = count > 1;
            string target = string.Format(CultureInfo.CurrentUICulture.NumberFormat,
                FindText(multiple ? "CamDeleteSheetCount" : "CamDeleteSheetIndex"),
                multiple ? count : pnlMultiSheet!.Children.IndexOf(selectedSheet) + 1);
            string prompt = camCanvas.GetUIMessage(multiple ? "DELETE_SHEETS_ARE_YOU_SURE" : "DELETE_SHEET_ARE_YOU_SURE");
            string title = camCanvas.GetUIMessage(multiple ? "DELETE_SHEETS" : "DELETE_SHEET");
            if (!await ConfirmSheetChange(prompt + Environment.NewLine + target, title, MessageBoxIcon.Question).ConfigureAwait(true)
                || IsCamBusy || CurrentAppMode != mode || SelectedPanel != selectedSheet || !this.IsAttachedToVisualTree())
            {
                return;
            }

            List<(IPartInfo Part, int Copies)> partQuantities = [];
            foreach (UcSheetInfo sheet in otherSheets)
            {
                if (!SheetHelper.LoadSheet(sheet.Name, out SheetInfo? sheetInfo))
                {
                    return;
                }

                foreach (CAMShapeTool shape in sheetInfo.ActiveLayer!.Objects.Cast<CAMShapeTool>())
                {
                    IPartInfo? part = PartPanelHelper.GetPartInfoFromData(Convert.ToString(shape.Data, CultureInfo.CurrentCulture), camCanvas);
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
                _ = pnlMultiSheet!.Children.Remove(sheet);
                _ = camCanvas.MultiSheetFileNames.Remove(sheet.Name);
                FileManager.DeleteFile(sheet.Name);
            }
            _ = pnlMultiSheet!.Children.Remove(selectedSheet);
            _ = camCanvas.MultiSheetFileNames.Remove(selectedSheet.Name);
            FileManager.DeleteFile(selectedSheet.Name);
            CamCanvas_OnManualNestingPartRemoved(camCanvas.GetCurrentCamShapes(), null!);
            camCanvas.ClearAll();
            ucSheetInfos.Clear();
            isMultiSheetSelected = false;

            if (pnlMultiSheet.Children.Count == 0)
            {
                Configuration configuration = Configuration.GetConfiguration();
                SheetDimensions sizeF = new(configuration.SheetWidth, configuration.SheetHeight);
                UcSheetInfo ucSheetInfo = AddSheetWithSize(sizeF);
                ucSheetInfo.IsSelected = true;
                ActivateSheet(ucSheetInfo);
                camCanvas.RebuildCanvasGeometry();
                camCanvas.CalculateRemnantSheetArea();
            }
            else
            {
                UcSheetInfo? otherUcSheetInfo = pnlMultiSheet.Children[^1] as UcSheetInfo;
                SelectSheet(otherUcSheetInfo!);
                UpdateSheetControls();
            }
        }

        private void SelectSheet(UcSheetInfo selectedPanel)
        {
            camWorkspaceChanged |= camCanvas.DataModel.UndoRedoBuffer.Dirty;
            if (SheetHelper.LoadSheetToCanvas(selectedPanel.Name, camCanvas))
            {
                camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                ManualNesting.SetSheetRectange(camCanvas);
                selectedPanel.IsSelected = true;
                SelectedPanel = selectedPanel;
                camCanvas.SelectedPanel = SelectedPanel;
                camCanvas.CurrentSheetName = SelectedPanel.Name;
                camCanvas.RebuildCanvasGeometry();
                camCanvas.CalculateRemnantSheetArea();
            }
        }

        private UcSheetInfo AddNewSheet()
        {
            camCanvas.ClearAll();
            camCanvas.CurrentSheetReplicateCount = 1;
            camCanvas.InitNewSheet();
            camCanvas.SetDefaultOriginPoint();
            string fileName = SheetHelper.GetFileName();
            SheetHelper.SaveEmptyObjectsToFile(fileName, camCanvas);
            UcSheetInfo ucSheetInfo = new(fileName, ref camCanvas);
            AttachSheetPanel(ucSheetInfo, fileName);
            pnlMultiSheet!.Children.Add(ucSheetInfo);
            ucSheetInfo.SetDynamicSheetImage();
            return ucSheetInfo;
        }

        private UcSheetInfo AddSheetWithSize(SheetDimensions sizeF)
        {
            string fileName = SheetHelper.GetFileName();
            SheetHelper.SaveEmptyObjectsToFile(fileName, new System.Drawing.SizeF((float)sizeF.Width, (float)sizeF.Height));
            UcSheetInfo ucSheetInfo = new(fileName, ref camCanvas);
            AttachSheetPanel(ucSheetInfo, fileName);
            pnlMultiSheet!.Children.Add(ucSheetInfo);
            ucSheetInfo.SetDynamicSheetImage();
            return ucSheetInfo;
        }

        private void AddSheetsFromFiles(string[] texts)
        {
            for (int i = 0; i < texts.Length; i++)
            {
                string text = texts[i];
                UcSheetInfo ucSheetInfo = new(text, ref camCanvas);
                AttachSheetPanel(ucSheetInfo, text);
                if (!string.IsNullOrEmpty(camCanvas.CurrentSheetName) && text == camCanvas.CurrentSheetName)
                {
                    SelectedPanel = ucSheetInfo;
                    ucSheetInfo.IsSelected = true;
                }
                else if (camCanvas.isManualNesting && !camCanvas.IsAddPart && i == texts.Length - 1)
                {
                    SelectedPanel = ucSheetInfo;
                    ucSheetInfo.IsSelected = true;
                }
                pnlMultiSheet!.Children.Add(ucSheetInfo);
            }
            camCanvas.SelectedPanel = SelectedPanel;
            SelectedPanel.SetDynamicSheetImage();
        }

        private void AttachSheetPanel(UcSheetInfo ucSheetInfo, string name)
        {
            if (ucSheetInfo != null)
            {
                ucSheetInfo.Name = name;
                ucSheetInfo.SheetSelected += SheetClicked;
                ucSheetInfo.SheetDragEnter += SheetDraggedOver;
                ucSheetInfo.SheetDragDrop += SheetDropped;
                ucSheetInfo.SheetRepeatCountChanged += ChangeSheetRepeatCount;
            }
        }

        private void ChangeSheetRepeatCount(UcSheetInfo ucSheetInfo)
        {
            if (SelectedPanel == ucSheetInfo)
            {
                List<CAMShapeTool> list = [.. camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().Distinct(new CAMShapeIDComparer())];
                int sheetRepeatCount = ucSheetInfo.SheetRepeatCount - camCanvas.CurrentSheetReplicateCount;
                camWorkspaceChanged |= sheetRepeatCount != 0;
                using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool>? func = null;
                        CAMShapeTool current = enumerator.Current;
                        IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(current.Data!.ToString(), camCanvas);
                        List<IDrawObject> drawingObjects = camCanvas.DataModel.DrawingObjects;
                        func = drawObject => drawObject.Id == current.Id;
                        int quantity = drawingObjects.Count(func);
                        partInfoFromData?.UpdateNestedPartQuantity(quantity, sheetRepeatCount);
                    }
                }
                camCanvas.CurrentSheetReplicateCount = ucSheetInfo.SheetRepeatCount;
                camCanvas.UpdateShapesToMultiSheetDirectory();
            }
            else
            {
                if (!SheetHelper.LoadSheet(ucSheetInfo.Name, out SheetInfo? sheetInfo))
                {
                    return;
                }
                int otherSheetRepeatCount = ucSheetInfo.SheetRepeatCount - sheetInfo.ReplicationCount;
                List<CAMShapeTool>? allCamShapes = sheetInfo.GetAllCamShapes();
                List<CAMShapeTool> camShapeTools = [.. allCamShapes!.Distinct(new CAMShapeIDComparer())];
                using (List<CAMShapeTool>.Enumerator otherEnumerator = camShapeTools.GetEnumerator())
                {
                    while (otherEnumerator.MoveNext())
                    {
                        Func<CAMShapeTool, bool>? otherFunc = null;
                        CAMShapeTool camShape = otherEnumerator.Current;
                        IPartInfo? otherPartInfoFromData = PartPanelHelper.GetPartInfoFromData(camShape.Data!.ToString(), camCanvas);
                        otherFunc = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                        int otherQuantity = allCamShapes!.Count(otherFunc);
                        otherPartInfoFromData?.UpdateNestedPartQuantity(otherQuantity, otherSheetRepeatCount);
                    }
                }
                sheetInfo.ReplicationCount = ucSheetInfo.SheetRepeatCount;
                camWorkspaceChanged |= otherSheetRepeatCount != 0;
                _ = SheetHelper.SaveSheet(sheetInfo);
            }
        }

        private void SheetClicked(UcSheetInfo otherUcSheetInfo, DrawingModifiers modifiers)
        {
            if (otherUcSheetInfo == null)
            {
                return;
            }
            camCanvas.CrossSheetCommandHelper = null;
            if ((modifiers & DrawingModifiers.Control) == 0)
            {
                isMultiSheetSelected = false;
                ucSheetInfos.Clear();
                ActivateSheet(otherUcSheetInfo);
            }
            else if (otherUcSheetInfo == SelectedPanel)
            {
                if (pnlMultiSheet!.Children.Count != 1)
                {
                    otherUcSheetInfo.IsSelected = false;
                    UcSheetInfo ucSheetInfo;
                    if (ucSheetInfos.Count > 0)
                    {
                        ucSheetInfo = ucSheetInfos.Last();
                        _ = ucSheetInfos.Remove(ucSheetInfo);
                    }
                    else
                    {
                        ucSheetInfo = (pnlMultiSheet.Children[^1] as UcSheetInfo)!;
                    }
                    SelectSheet(ucSheetInfo!);
                    UpdateSheetControls();
                    camCanvas.DoInvalidate();
                }
            }
            else if (ucSheetInfos.Contains(otherUcSheetInfo))
            {
                _ = ucSheetInfos.Remove(otherUcSheetInfo);
                otherUcSheetInfo.IsSelected = false;
                if (ucSheetInfos.Count == 1)
                {
                    MarkSheetSelected(ucSheetInfos[0]);
                }
            }
            else
            {
                ucSheetInfos.Add(otherUcSheetInfo);
                otherUcSheetInfo.IsSelected = true;
                isMultiSheetSelected = true;
            }
        }

        private void ActivateSheet(UcSheetInfo ucSheetInfo)
        {
            SaveActiveSheet();
            MarkSheetSelected(ucSheetInfo);
            camCanvasDx.UpdateRuler();
            camCanvas.CalculateRemnantSheetArea();
            camCanvas.ClearStatusBarMessage();
        }

        private void SaveActiveSheet()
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
            camCanvas.SetCommand(CommonEnums.ECommandType.Select);
            _ = SheetHelper.SaveSheet(camCanvas, SelectedPanel!.Name);
            SelectedPanel.SetStaticSheetImage();
        }

        private void MarkSheetSelected(UcSheetInfo selectedPanel)
        {
            foreach (object child in pnlMultiSheet!.Children)
            {
                UcSheetInfo ucSheetInfo = (UcSheetInfo)child;
                ucSheetInfo.IsSelected = false;
            }
            SelectedPanel = selectedPanel;
            camCanvas.SelectedPanel = SelectedPanel;
            camCanvas.CurrentSheetName = SelectedPanel.Name;
            SelectedPanel.IsSelected = true;
            if (SheetHelper.LoadSheetToCanvas(SelectedPanel.Name, camCanvas))
            {
                camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                ManualNesting.SetSheetRectange(camCanvas);
                SelectedPanel.SheetRepeatCount = camCanvas.CurrentSheetReplicateCount;
                SelectedPanel.SetDynamicSheetImage();
                DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString(CultureInfo.CurrentCulture);
                UpdateToolPathButtons(isEnabled: true);
                UpdateSheetControls();
                camCanvas.DoInvalidate();
            }
        }

        private void UpdateSheetPreview(object? sender, UpdateSheetPreviewEventArgs e)
        {
            if (e.SheetIndexInPanel >= 0 && e.SheetIndexInPanel < pnlMultiSheet!.Children.Count && pnlMultiSheet.Children[e.SheetIndexInPanel] is UcSheetInfo ucSheetInfo)
            {
                ucSheetInfo.SetDynamicSheetImage();
            }
        }

        private void UpdateSheetControls()
        {
            camCanvasDx.SetSheetControlsVisible(!camCanvas.DataModel.InformerDrawingObjects.IsNullOrEmpty());
        }

        private void SheetDropped(UcSheetInfo ucSheetInfo)
        {
            if (camCanvas.CrossSheetCommandHelper != null)
            {
                ActivateSheet(ucSheetInfo);
                camCanvas.CrossSheetCommandHelper = null;
            }
        }

        private void SheetDraggedOver(UcSheetInfo ucSheetInfo)
        {
            SwitchSheetForDrag(ucSheetInfo);
        }

        private void SwitchSheetForDrag(UcSheetInfo ucSheetInfo)
        {
            if (ucSheetInfo != null && SelectedPanel.Name == ucSheetInfo.Name)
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
                    OriginSheetName = SelectedPanel!.Name,
                    ReplicationCount = camCanvas.CurrentSheetReplicateCount,
                    Shapes = camCanvas.DataModel.SelectedObjects.ToList().ConvertAll(drawObject => (CAMShapeTool)drawObject)
                };
            }
            else if (camCanvas.CrossSheetCommandHelper.OriginSheetName == ucSheetInfo!.Name)
            {
                camCanvas.CrossSheetCommandHelper = null;
                camCanvas.SetCommand(CommonEnums.ECommandType.Select);
            }
            camCanvas.DataModel.RemoveSelectedObjects();
            _ = SheetHelper.SaveSheet(camCanvas, SelectedPanel!.Name);
            SelectedPanel.SetStaticSheetImage();
            SelectedPanel = ucSheetInfo!;
            SelectedPanel!.IsSelected = true;
            camCanvas.ClearObjectsWithoutSelection();
            if (SheetHelper.LoadSheetToCanvas(SelectedPanel.Name, camCanvas))
            {
                ManualNesting.SetSheetRectange(camCanvas);
                canEditToolPath = false;
                UpdateToolPathButtons(isEnabled: true);
                camCanvas.DoInvalidate();
                SelectedPanel.SetDynamicSheetImage();
            }
        }

        private void CamCanvas_OnManualNestingPartRemoved(object? sender, EventArgs e)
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
                    string? text = Convert.ToString(cAMShapeTool.Data, CultureInfo.CurrentCulture);
                    if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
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
                        foreach (CAMShapeTool participantCamShape in cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes!)
                        {
                            text = Convert.ToString(participantCamShape.Data, CultureInfo.CurrentCulture)!;
                            IPartInfo? otherPartInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
                            if (otherPartInfoFromData != null && otherPartInfoFromData.NestedParts != 0)
                            {
                                otherPartInfoFromData.UpdateNestedPartQuantity(-1, camCanvas.CurrentSheetReplicateCount);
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

        private void ManualNestingPartPlaced(object? sender, EventArgs e)
        {
            IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(ManualNesting.PartFile, camCanvas);
            if (partInfoFromData != null && partInfoFromData.NestedParts != partInfoFromData.TotalParts)
            {
                partInfoFromData.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
            }
            camCanvas.LstCamShapes = [.. camCanvas.GetCamShapes()];
            if (partInfoFromData!.RemainingParts > 0)
            {
                StartManualNesting(partInfoFromData, flag: true);
                return;
            }
            ManualNesting.ClearAll();
            camCanvas.LstCamShapes.ForEach(camShape =>
            {
                camShape.IsSelected = false;
            });
            CancelActiveCommand();
        }

        private void ManualNestingPartsRemoved(object? sender, EventArgs e)
        {
            List<IDrawObject> list = [.. camCanvas.DataModel.SelectedObjects];
            int num = 0;
            while (true)
            {
                if (num < list.Count)
                {
                    CAMShapeTool cAMShapeTool = (CAMShapeTool)list[num];
                    string? text = Convert.ToString(cAMShapeTool.Data, CultureInfo.CurrentCulture);
                    IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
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

        private void ManualNestingShapesRestored(object? sender, EventArgs e)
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
                    string? text = Convert.ToString(cAMShapeTool.Data, CultureInfo.CurrentCulture);
                    IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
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

        private async void AutoToolPahButton_Click(object? sender, RoutedEventArgs e)
        {
            if (!HasSheetShapes())
            {
                return;
            }
            CommonEnums.SheetOperationMode selectedSheetOperationMode = await SelectToolPathScope().ConfigureAwait(true);
            if (selectedSheetOperationMode == CommonEnums.SheetOperationMode.Cancel)
            {
                return;
            }
            using (new OverrideCursor(camCanvas))
            {
                RunCommand(new AutoToolPathCommand(selectedSheetOperationMode));
                CurrentCommand.Execute();
                canEditToolPath = true;
                UpdateToolPathButtons(isEnabled: true);
                CancelActiveCommand();
            }
        }

        private void ManualCutOrerButton_Click(object? sender, RoutedEventArgs e)
        {
            RunDrawingCommand(new ManualToolPathCommand
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.ManualCuttingOrder
            }, CommonEnums.EShape.LeadInLeadOut);
            canEditToolPath = true;
            UpdateToolPathButtons(isEnabled: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void ManualPartCutOrerButton_Click(object? sender, RoutedEventArgs e)
        {
            RunDrawingCommand(new ManuallyAutoToolPathForPartCommand
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.ManuallyAutotoolpathForPart
            }, CommonEnums.EShape.LeadInLeadOut);
            canEditToolPath = true;
            UpdateToolPathButtons(isEnabled: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void ManualCommonCutPartCutOrerButton_Click(object? sender, RoutedEventArgs e)
        {
            RunDrawingCommand(new ManualCommonCutCuttingOrderCommand(), CommonEnums.EShape.LeadInLeadOut);
            canEditToolPath = true;
            UpdateToolPathButtons(isEnabled: true);
        }

        private void AutoCommonCutPartCutOrerButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new AutoCommonCutPartCuttingCommand());
            CurrentCommand.Execute();
            canEditToolPath = true;
            UpdateToolPathButtons(isEnabled: true);
        }

        private void DeleteLoopButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new DeleteLoopCommand());
        }

        private void DeleteLoopsButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new DeleteLoopAllCommand());
            CurrentCommand.Execute();
        }

        private void ManualLoopButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new ManualLoopCommand());
            CurrentCommand.Execute();
            canEditToolPath = true;
            UpdateToolPathButtons(isEnabled: true);
        }

        private void AutoLoopButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new AutoLoopCommand());
            CurrentCommand.Execute();
            canEditToolPath = true;
            UpdateToolPathButtons(isEnabled: true);
        }

        private void ModifyLoopButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new ModifyLoopCommand());
            CurrentCommand.Execute();
        }

        private async void CleanToolPathButton_Click(object? sender, RoutedEventArgs e)
        {
            if (camCanvas.ToolPath.Count == 0)
            {
                return;
            }
            CommonEnums.SheetOperationMode selectedSheetOperationMode = await SelectToolPathScope().ConfigureAwait(true);
            if (selectedSheetOperationMode == CommonEnums.SheetOperationMode.Cancel)
            {
                return;
            }
            using (new OverrideCursor(camCanvas))
            {
                RunCommand(new ClearToolPathCommand(selectedSheetOperationMode));
                CurrentCommand.Execute();
                canEditToolPath = false;
                UpdateToolPathButtons(isEnabled: true);
                LeadHelper.InitializeLeadValidationParameters(camCanvas);
            }
        }

        private async void ToolPathCuttingStrategyButton_Click(object? sender, RoutedEventArgs e)
        {
            if (!HasSheetShapes())
            {
                return;
            }
            CommonEnums.SheetOperationMode scope = await SelectToolPathScope(marking: true).ConfigureAwait(true);
            if (scope == CommonEnums.SheetOperationMode.Cancel)
            {
                return;
            }
            using (new OverrideCursor(camCanvas))
            {
                CommonEnums.CuttingPathStragtegyMode markingOrder = scope == CommonEnums.SheetOperationMode.Selected
                    ? CommonEnums.CuttingPathStragtegyMode.AllShapeMarkThenCut
                    : CommonEnums.CuttingPathStragtegyMode.AllSheetsmarkThenCut;
                RunCommand(new CuttingPathStrategyCommand(markingOrder));
                CurrentCommand.Execute();
                canEditToolPath = true;
                UpdateToolPathButtons(isEnabled: true);
                CancelActiveCommand();
            }
        }

        private void RepeatOnIdenicalPartsButton_Click(object? sender, RoutedEventArgs e)
        {
            RunDrawingCommand(new RepeatLeadOnIdenticalPartsCommand(), CommonEnums.EShape.LeadInLeadOut);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void MoveLeadButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.SetCurrentOperationStatus(CommonEnums.EOperationStatus.MoveLeadInLeadOut);
            RunDrawingCommand(new MoveLeadCommand(), CommonEnums.EShape.LeadInLeadOut);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void ModifyLeadButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new ModifyLeadParentCommand());
        }

        private void ShowCadShapeProperties(object? sender, RoutedEventArgs e)
        {
            if (cadCanvas != null)
            {
                ShapePropertyButton_Click(cadCanvas, null!);
            }
        }

        private void SelectBevelEdgeButton_Click(object? sender, RoutedEventArgs e)
        {
            if (camCanvas != null)
            {
                if (camCanvas.CurrentCommand is not SelectCommand)
                {
                    RunCommand(new SelectCommand());
                }
                else if (camCanvas.CurrentCommand is SelectCommand or SetEdgeCutModeCommand)
                {
                    ((SelectCommand)camCanvas.CurrentCommand).ParentCommand = null;
                }
                camCanvas.IsBevelEdgeSelectionModeOn = !camCanvas.IsBevelEdgeSelectionModeOn;
            }
        }

        private void ModifyLeadWithDialogButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new ModifyLeadWithDialogBoxOnCanvasCommand());
        }

        private void DeleteLeadButton_Click(object? sender, RoutedEventArgs e)
        {
            DeleteLeadInLeadOutCommand deleteLeadInLeadOutCommand = new()
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.DeleteLeadsAndAutoGenerate
            };
            DeleteLeadInLeadOutCommand otherDeleteLeadInLeadOutCommand = deleteLeadInLeadOutCommand;
            RunDrawingCommand(otherDeleteLeadInLeadOutCommand, CommonEnums.EShape.LeadInLeadOut);
        }


        private void RotateShapeButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new RotateCommand(isRotateWithMouse: true));
        }

        private void RotateWithAngleButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new RotateCommand(isRotateWithMouse: false));
            CurrentCommand.Execute();
            CancelActiveCommand();
        }

        private void QuickAccessRotateWithAngleCAM_Click(object? sender, RoutedEventArgs e)
        {
            if (!double.TryParse(sideTools.LeftCamAngle.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double angle)
                || double.IsNaN(angle) || double.IsInfinity(angle))
            {
                sideTools.LeftCamAngleError.IsVisible = true;
                _ = sideTools.LeftCamAngle.Focus();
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
            RunCommand(new RotateCommand(isRotateWithMouse: false));
            CurrentCommand.Execute();
            CancelActiveCommand();
        }

        private void QuickAccessVMirrorCad_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnVMirrorCad);
            RunCommand(new MirrorCadCommand(CommonEnums.EFlipType.YFlip));
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnVMirrorCad.HeaderResourceKey);
        }

        private void QuickAccessVMirror_Click(object? sender, RoutedEventArgs e)
        {
            MirrorCommand mirrorCommand = new(CommonEnums.EFlipType.XFlip)
            {
                CurrentCanvas = camCanvas
            };
            mirrorCommand.Execute();
        }

        private void QuickAccessHMirror_Click(object? sender, RoutedEventArgs e)
        {
            if (CurrentAppMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
            {
                RunCommand(new MirrorCadCommand(CommonEnums.EFlipType.YFlip));
                CurrentCommand.Execute();
            }
            else
            {
                MirrorCommand mirrorCommand = new(CommonEnums.EFlipType.YFlip)
                {
                    CurrentCanvas = camCanvas
                };
                mirrorCommand.Execute();
            }
        }

        private void QuickAccessCopyAsArray_Click(object? sender, RoutedEventArgs e)
        {
            if (CurrentAppMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
            {
                RememberRepeatCommand(sideTools.qabtnCopyAsArray);
                CopyAsArrayByOptionCadCommand copyAsArrayByOptionCadCommand = new();
                RunCommand(copyAsArrayByOptionCadCommand);
                CurrentCommand.Execute();
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnCopyAsArray.HeaderResourceKey);
            }
            else
            {
                CopyAsArrayCommand copyAsArrayCommand = new();
                copyAsArrayCommand.OnManualNestingPartCopyAsArray += ManualNestingPartsRemoved;
                RunCommand(copyAsArrayCommand);
                CurrentCommand.Execute();
            }
        }

        private void QuickAccessMakeGroup_Click(object? sender, RoutedEventArgs e)
        {
            MakePartGroupCommand makePartGroupCommand = new();
            RunCommand(makePartGroupCommand);
            CurrentCommand.Execute();
            CancelActiveCommand();
        }

        private void QuickAccessChangeCuttingDirection_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new ToggleCuttingDirectionCommand());
            CurrentCommand.Execute();
            UpdateToolPathButtons(isEnabled: true);
        }

        private void CommonCutByPatternButton_Click(object? sender, RoutedEventArgs e)
        {
            CommonCutLeadPatternSelectionCommand commonCutLeadPatternSelectionCommand = new();
            RunCommand(commonCutLeadPatternSelectionCommand);
            camCanvas.DataModel.RemoveSelectedObjects();
        }

        private void CommonCutByPatternPathRemoveButton_Click(object? sender, RoutedEventArgs e)
        {
            CommonCutLeadPatternRemoveCommand commonCutLeadPatternRemoveCommand = new(removePattern: false);
            RunCommand(commonCutLeadPatternRemoveCommand);
            commonCutLeadPatternRemoveCommand.Execute();
        }

        private void CommonCutByPatternRemoveButton_Click(object? sender, RoutedEventArgs e)
        {
            CommonCutLeadPatternRemoveCommand commonCutLeadPatternRemoveCommand = new(removePattern: true);
            RunCommand(commonCutLeadPatternRemoveCommand);
            commonCutLeadPatternRemoveCommand.Execute();
            RunCommand(new NoneCommand());
        }

        private async void CommonCutExplodeButton_Click(object? sender, RoutedEventArgs e)
        {
            CommonCutBySelectionCommand command = new();
            RunCommand(command);
            await command.ExplodeSelectedCommoncutShapesAsync().ConfigureAwait(true);
            if (camCanvas.CurrentCommand == command)
            {
                RunCommand(new NoneCommand());
            }
        }

        private async void CommonCutBySelectionToolPathButton_Click(object? sender, RoutedEventArgs e)
        {
            List<CommonEnums.OptionDialogTabs> list = [CommonEnums.OptionDialogTabs.CuttingPathStrategyWithCommonCut];
            List<CommonEnums.OptionDialogTabs> tabs = list;
            await OpenOptions(FrmOptionDialog.CreateOptions(tabs), "Settings").ConfigureAwait(true);
        }

        private async void OpenCuttingStrategyOptions(object? sender, RoutedEventArgs e)
        {
            List<CommonEnums.OptionDialogTabs> list =
            [
                CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy,
                CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy,
            ];
            List<CommonEnums.OptionDialogTabs> tabs = list;
            await OpenOptions(FrmOptionDialog.CreateOptions(tabs), "CuttingStrategy").ConfigureAwait(true);
        }

        private void CommonCutBySelectionButton_Click(object? sender, RoutedEventArgs e)
        {
            CommonCutBySelectionCommand commonCutBySelectionCommand = new();
            RunCommand(commonCutBySelectionCommand);
            camCanvas.DataModel.RemoveSelectedObjects();
        }

        private void RectangularCommonCutButton_Click(object? sender, RoutedEventArgs e)
        {
            RectangularCommonCutCommand rectangularCommonCutCommand = new();
            RunCommand(rectangularCommonCutCommand);
            CurrentCommand.Execute();
        }

        private void CommonCutButton_Click(object? sender, RoutedEventArgs e)
        {
            CommonCutCommand commonCutCommand = new();
            commonCutCommand.AutoCommonCutEventHandler += EnableToolPathTools;
            RunCommand(commonCutCommand);
            CurrentCommand.Execute();
        }

        private void EnableToolPathTools()
        {
            canEditToolPath = true;
            UpdateToolPathButtons(isEnabled: true);
        }

        private async void AutoCommonCutButton_Click(object? sender, RoutedEventArgs e)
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
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            else
            {
                commonCutInput.Classes.Add("touch");
                await ShowWorkspaceDialog(commonCutInput, LocalizedText.Get("Wpf.commoncutinput.CommonCutInput"),
                    handler => commonCutInput.Finished += handler, commonCutInput.FocusStrategy, width: 380, compact: true).ConfigureAwait(true);
            }
            if (commonCutInput.SelectedCommonCutType == CommonEnums.CommonCutType.None)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            configuration.CommonCutStrategy = commonCutInput.SelectedCommonCutType;
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            List<NestingShapeGroup> list = [];
            double distanceBetweenShapes = configuration.DistanceBetweenShapes;
            double sheetWidth = configuration.SheetWidth;
            double sheetHeight = configuration.SheetHeight;
            CommonEnums.CommonCutType selectedCommonCutType = commonCutInput.SelectedCommonCutType;
            List<CAMShapeTool> lstCloseShapes = [];
            List<IPartInfo> partInfos = [];
            foreach (SinglePartInfo singlePart in camCanvas.PartsCollection.OfType<SinglePartInfo>().ToList())
            {
                if (((IPartInfo)singlePart).RemainingParts < 2 || ((IPartInfo)singlePart).Exclude)
                {
                    continue;
                }
                CAMShapeTool? cAMShapeTool = ((IPartInfo)singlePart).Part as CAMShapeTool;
                if (((IPartInfo)singlePart).Data == null)
                {
                    continue;
                }
                cAMShapeTool!.Data = ((IPartInfo)singlePart).Data;
                AutomaticCommonCut automaticCommonCut = new()
                {
                    CurrentCanvas = camCanvas,
                    SelectedCommonCutType = selectedCommonCutType,
                    ShapeToCommonCut = cAMShapeTool
                };
                AutomaticCommonCut otherAutomaticCommonCut = automaticCommonCut;
                otherAutomaticCommonCut.Execute();
                if (otherAutomaticCommonCut.CommonCutShape == null)
                {
                    continue;
                }
                int num = ((IPartInfo)singlePart).RemainingParts / 2;
                CAMShapeTool commonCutShape = otherAutomaticCommonCut.CommonCutShape;
                NestingHelper.AddRotationsToRealShapes(commonCutShape);
                NestingShapeGroup item = new(commonCutShape, num);
                list.Add(item);
                for (int i = 0; i < num; i++)
                {
                    lstCloseShapes.Add((otherAutomaticCommonCut.CommonCutShape.Clone() as CAMShapeTool)!);
                }
                if (num != 0)
                {
                    int parentPartCount = 1;
                    List<object> commonCutParts = [];
                    int partsPerGroup = 2;
                    string? partData = cAMShapeTool.Data as string;
                    if (cAMShapeTool.CAMShapeParam.CommonCutObjects.Count > 0)
                    {
                        CommonCutPartInfo? commonCutPartInfo = PartPanelHelper.GetPartInfoFromData(cAMShapeTool.Data as string, camCanvas) as CommonCutPartInfo;
                        parentPartCount = commonCutPartInfo!.ParentParts!.Values.ElementAt(0);
                        partData = commonCutPartInfo.ParentParts.Keys.Last().Data!;
                    }
                    for (int j = 0; j < partsPerGroup * parentPartCount; j++)
                    {
                        commonCutParts.Add(partData!);
                    }
                    CommonCutPartInfo otherCommonCutPartInfo = PartPanelHelper.CreateCommonCutPart(otherAutomaticCommonCut.CommonCutShape, commonCutParts, otherAutomaticCommonCut.CommonCutTypes, camCanvas);
                    otherCommonCutPartInfo.NestedParts = num;
                    partInfos.Add(otherCommonCutPartInfo);
                }
            }
            partInfos.ForEach(camCanvas.PartsCollection.Add);
            AddNestedSheets(lstCloseShapes, list);
        }

        private void AddNestedSheets(List<CAMShapeTool> lstCloseShapes, List<NestingShapeGroup> lstNestingShapeGroup)
        {
            camCanvas.IsAddPart = true;
            texts = [];
            camCanvas.SelectedPanel = SelectedPanel;
            camCanvas.SaveShapesToMultiSheetDirectory();
            _ = Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
            camCanvas.MultiSheetFileNames.ForEach(text =>
            {
                string item = SheetHelper.TakeSheetBackup(camCanvas, text);
                texts.Add(item);
            });
            CancelActiveCommand();
            SetInterfaceCulture(cadCanvas.ConfigurationSettings.CurrentLanguage);
            if (lstCloseShapes.Count != 0)
            {
                camCanvas.DisableMouseMove();
                Stopwatch stopwatch = new();
                TaskScheduler taskScheduler = TaskScheduler.FromCurrentSynchronizationContext();
                ReleaseNestingResult();
                nestingTaskContext = new NestingTaskContext();
                nestingTaskContext.NestingProgressChanged += NestingProgressed;
                nestingTaskContext.NestingCompleted += RemainingSheetsNestingCompleted;
                nestingTaskContext.NestingErrorOccured += HandleNestingError;
                nestingTaskContext.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(lstCloseShapes, stopwatch);
                camCanvas.isManualNesting = false;
                stopwatch.Start();
                otherBusyIndicatorManager.OnCancel -= IbusyIndicator_1_OnCancel;
                otherBusyIndicatorManager.OnCancel += IbusyIndicator_1_OnCancel;
                otherBusyIndicatorManager.IsBusy = true;
                nestingTaskContext.StartNestingTask(() =>
                {
                    _ = NestingAlgorithmHelper.GetQuickNestingAlgorithm().StartNestingMain(lstNestingShapeGroup, lstCloseShapes, camCanvas, nestingTaskContext);
                });
            }
        }

        private void DeleteConnectedPartsButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new DeletePartConnectionCommand
            {
                CurrentCanvas = camCanvas
            });
        }

        private void ConnectPartsManuallyButton_Click(object? sender, RoutedEventArgs e)
        {
            ConnectPartsManuallyCommand connectPartsManuallyCommand = new()
            {
                CurrentCanvas = camCanvas,
                CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManuallySelectShape1,
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1
            };
            ConnectPartsManuallyCommand otherConnectPartsManuallyCommand = connectPartsManuallyCommand;
            RunCommand(otherConnectPartsManuallyCommand);
            CurrentCommand.Execute();
        }

        private async void ConnectPartsAutomaticallyButton_Click(object? sender, RoutedEventArgs e)
        {
            if (camCanvas.DataModel.DrawingObjects.Count == 0)
            {
                return;
            }
            ConnectPartsAutomaticallyCommand connectPartsAutomaticallyCommand = new()
            {
                CurrentCanvas = camCanvas,
                CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManuallySelectShape1,
                SelectedShapes = [.. camCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()]
            };
            ConnectPartsAutomaticallyCommand otherConnectPartsAutomaticallyCommand = connectPartsAutomaticallyCommand;
            if (!otherConnectPartsAutomaticallyCommand.CanExecute())
            {
                await camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
                return;
            }
            RunCommand(otherConnectPartsAutomaticallyCommand);
            TaskScheduler taskScheduler = TaskScheduler.FromCurrentSynchronizationContext();
            ReleaseNestingResult();
            nestingTaskContext = new NestingTaskContext();
            nestingTaskContext.NestingProgressChanged += NestingProgressed;
            nestingTaskContext.NestingCompleted += nestingCompletedEventArgument =>
            {
                otherBusyIndicatorManager.IsBusy = false;
            };
            nestingTaskContext.NestingErrorOccured += exception =>
            {
                otherBusyIndicatorManager.IsBusy = false;
                camCanvas.EnableMouseMove();
                ShowNestingMessage(CommonFunction.GetUIMessage("OperationCancelled"));
                if (exception != null)
                {
                    ExceptionHelper.LogError(exception);
                }
            };
            otherBusyIndicatorManager.OnCancel -= IbusyIndicator_1_OnCancel;
            otherBusyIndicatorManager.OnCancel += IbusyIndicator_1_OnCancel;
            nestingTaskContext.SetShowProgressBarCallback(() =>
            {
                Dispatcher.UIThread.EnsureUIThread(() =>
                {
                    otherBusyIndicatorManager.IsBusy = true;
                });
            });
            otherConnectPartsAutomaticallyCommand.ConnectPartTaskContext = nestingTaskContext;
            CurrentCommand.Execute();
        }

        private void AutoRemnantButton_Click(object? sender, RoutedEventArgs e)
        {
            using (new OverrideCursor(camCanvas))
            {
                camCanvas.ClearStatusBarMessage();
                RunCommand(new RemnantCommand(CommandEnums.CommandType.RemnantAuto));
                CurrentCommand.Execute();
                canEditToolPath = true;
                UpdateToolPathButtons(isEnabled: true);
                CancelActiveCommand();
            }
        }

        private void ManualRemnantButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new RemnantCommand(CommandEnums.CommandType.RemnantManual));
            CurrentCommand.Execute();
        }

        private async void SaveRemnantButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RemnantCommand command = new(CommandEnums.CommandType.RemnantSave);
            RunCommand(command);
            await command.ExecuteAsync().ConfigureAwait(true);
            CancelActiveCommand();
        }

        private void DeleteRemnantButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new RemnantCommand(CommandEnums.CommandType.RemnantDelete));
        }

        private void DeleteRemnantAllButton_Click(object? sender, RoutedEventArgs e)
        {
            using (new OverrideCursor(camCanvas))
            {
                camCanvas.ClearStatusBarMessage();
                RunCommand(new RemnantCommand(CommandEnums.CommandType.RemnantDeleteAll));
                CurrentCommand.Execute();
                CancelActiveCommand();
            }
        }

        private void DeleteTextMarkButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new TextCommandCAM(TextCommand.TextToolsCommandType.TextTool, CommonEnums.TextMarkOperationType.DeleteTextMark));
        }

        private async void MaterialMgmtButton_Click(object? sender, RoutedEventArgs e)
        {
            await OpenMaterialManagement().ConfigureAwait(true);
        }

        private void ApplyConfigurationToCanvas(bool flag = false)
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
                if (configuration.MeasurementUnit != otherMeasurementUnit || flag)
                {
                    ChangeMeasurementUnit(configuration.MeasurementUnit);
                    otherMeasurementUnit = configuration.MeasurementUnit;
                }
                DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString(CultureInfo.CurrentCulture);
                ShowSheetMargins(configuration);
                topTools.txtRotationAngle.Text = configuration.RotationAngle.ToString(CultureInfo.CurrentCulture);
                drawingSurface.SetRulersVisible(configuration.IsRulerVisible);
                UpdateCanvasTheme();

                RefreshInterfaceLanguage();
                topTools.chkUseMicroJointThicknessFromDatabase.IsChecked = !configuration.DoNotUseMicroJointThicknessFromDatabase;
                topTools.txtMicroJointLenght.Text = Math.Round(configuration.MicroJointLength, (configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 2 : 3).ToString(CultureInfo.CurrentCulture);
                topTools.txtMicroJointLenght.IsEnabled = configuration.DoNotUseMicroJointThicknessFromDatabase;
                cadCanvas.SetSnapPointStatus();
                camCanvas.SetSnapPointStatus();
                cadCanvasDx.UpdateFromConfigurationSettings(configuration);
                if (CurrentAppMode is CommonEnums.EApplicationMode.CAM or CommonEnums.EApplicationMode.PipeCam)
                {
                    camCanvasDx.UpdateFromConfigurationSettings(configuration);
                }
                camCanvas.DoInvalidate();
                cadCanvas.DoInvalidate();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private void ShowSheetMargins(Configuration configuration)
        {
            LeftSheetMargin = configuration.SheetLeftMargin.ToString(CultureInfo.CurrentCulture);
            TopSheetMargin = configuration.SheetTopMargin.ToString(CultureInfo.CurrentCulture);
            RightSheetMargin = configuration.SheetRightMargin.ToString(CultureInfo.CurrentCulture);
            BottomSheetMargin = configuration.SheetBottomMargin.ToString(CultureInfo.CurrentCulture);
        }

        private async void ExportDirctoryBrowseButton_Click(object? sender, RoutedEventArgs e)
        {
            if (OwnerWindow is not { } owner)
            {
                return;
            }

            Configuration configuration = Configuration.GetConfiguration();
            string title = LocalizedText.Get("Wpf.ucoptiondialog.ExportDirectory") ?? ProductIdentity.Name;
            string? path = await DialogHelper.SelectDirectoryAsync(owner, title, configuration.ExportDirectoryPath, allowNewFolder: false).ConfigureAwait(true);
            if (Directory.Exists(path))
            {
                configuration.ExportDirectoryPath = path;
                topTools.txtExportDirectoryPath.Text = path;
                Configuration.Save(configuration);
            }
        }

        private async void LeadSettingsButton_Click(object? sender, RoutedEventArgs e)
        {
            List<CommonEnums.OptionDialogTabs> list =
            [
                CommonEnums.OptionDialogTabs.LeadInLeadOut,
                CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy,
                CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy,
                CommonEnums.OptionDialogTabs.BevelCut,
            ];
            List<CommonEnums.OptionDialogTabs> tabs = list;
            await OpenOptions(FrmOptionDialog.CreateOptions(tabs), "Settings").ConfigureAwait(true);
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
                    _ = DialogHelper.ShowMessage(OwnerWindow, LocalizedText.Get("Program.SimulatorUnavailable"), ProductIdentity.Name);
                    return;
                }

                SimulatorArguments arguments = new(path, CultureInfo.CurrentUICulture.Name, temporaryJob, OpenFilePicker: false);
                using Process? process = Process.Start(arguments.CreateStartInfo());
                started = process != null;
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                ExceptionHelper.LogError(ex);
                _ = DialogHelper.ShowMessage(null, ex.Message, ProductIdentity.Name);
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
                    _ = await ShowWorkspaceMessage(LocalizedText.Get("Program.SimulatorUnavailable")!, ProductIdentity.Name,
                        MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
                    return;
                }

                SimulationWorkspace view = new();
                view.Classes.Add("touch");
                view.LoadActivityDocument(Path.GetFileName(path), await File.ReadAllTextAsync(path).ConfigureAwait(true));
                await ShowWorkspaceDialog(view, title: null, subscribeToFinish: _ => { }, focus: null!, width: 1200).ConfigureAwait(true);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                _ = await ShowWorkspaceMessage(LocalizedText.Get("Simulation.CannotOpenJob") + Environment.NewLine + exception.Message,
                    ProductIdentity.Name, MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }
            finally
            {
                if (temporaryJob)
                {
                    ApplicationExtensions.DeleteTemporarySimulationJob(path);
                }
            }
        }

        private async Task SimulatePickedProgram()
        {
            if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanOpen: true } storage)
            {
                return;
            }

            try
            {
                IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    FileTypeFilter = [FilePickerFileTypes.All]
                }).ConfigureAwait(true);
                if (files.Count == 0)
                {
                    return;
                }

                using IStorageFile file = files[0];
                using Stream input = await file.OpenReadAsync().ConfigureAwait(true);
                using StreamReader reader = new(input);
                DirectoryInfo folder = Directory.CreateTempSubdirectory();
                try
                {
                    string path = Path.Combine(folder.FullName, Path.GetFileName(file.Name));
                    await File.WriteAllTextAsync(path, await reader.ReadToEndAsync().ConfigureAwait(true)).ConfigureAwait(true);
                    await LaunchSimulatorActivity(path, temporaryJob: false).ConfigureAwait(true);
                }
                finally
                {
                    folder.Delete(recursive: true);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(exception);
                _ = await ShowWorkspaceMessage(LocalizedText.Get("Simulation.CannotOpenJob") + Environment.NewLine + exception.Message,
                    ProductIdentity.Name, MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }
        }

        private void SimulationButton_Click(object? sender, RoutedEventArgs e)
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                return;
            }
            if (camCanvas.DataModel.DrawingObjects.Count == 0)
            {
                _ = DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("NO_PARTS_AVAILABLE_ON_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (camCanvas.ToolPath.Count < 2 || !camCanvas.IsToolPathCurrent)
            {
                _ = DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_SIMULATION"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            RunCommand(new SimulationCommand());
            CurrentCommand.Execute();
            SimulationCommand simulationCommand = (SimulationCommand)CurrentCommand;
            using (new OverrideCursor(camCanvas))
            {
                LaunchSimulator(simulationCommand.SimulationFileName, temporaryJob: true);
                CancelActiveCommand();
            }
        }

        private async void SimulationEssiButton_Click(object? sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected)
            {
                return;
            }

            if (OwnerWindow == null)
            {
                await SimulatePickedProgram().ConfigureAwait(true);
                return;
            }

            string? file = FileManager.SelectFile(GCodeProgram.FileTypes);
            if (file == null)
            {
                return;
            }

            using (new OverrideCursor(camCanvas))
            {
                LaunchSimulator(file);
                CancelActiveCommand();
            }
        }

        private async void QuickAccessNew_Click(object? sender, RoutedEventArgs e)
        {
            if (cadBeforeCorrection != null)
            {
                return;
            }

            await StartNewDocument().ConfigureAwait(true);
        }

        private async void QuickAccessOpen_Click(object? sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected || cadBeforeCorrection != null)
            {
                return;
            }

            RememberRepeatCommand(sideTools.qabtnOpen);
            if (OwnerWindow == null)
            {
                if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
                {
                    await PickCadDrawing().ConfigureAwait(true);
                }
                else if (!IsCamBusy)
                {
                    await OpenCamNestingDocument().ConfigureAwait(true);
                }

                return;
            }
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnOpen.HeaderResourceKey);
            }

            OpenDrawingFile();
        }

        private void OpenDrawingFile(CommonEnums.FileExtension[]? fileExtensions = null)
        {
            OpenFileCommand openFileCommand = new(fileExtensions!);
            openFileCommand.EssiImported += ImportEssiFile;
            openFileCommand.OpenNesting += OpenNestingFiles;
            RunCommand(openFileCommand);
            openFileCommand.Execute();
            UpdateDocumentTitle();
            if (openFileCommand.CurrentCanvas is CamCanvas)
            {
                FitCanvasToWindow();
                if (((CamCanvas)openFileCommand.CurrentCanvas).ToolPath.Count > 0)
                {
                    canEditToolPath = true;
                }
                UpdateToolPathButtons(isEnabled: true);
            }
        }

        private void ImportEssiFile(object? sender, OpenFileCommand.EssiImportEventArgs e)
        {
            string? fileName = e.FileName;
            bool isNewSheet = e.IsNewSheet;
            bool isAllowAddPartsToPanel = e.IsAllowAddPartsToPanel;
            canEditToolPath = true;
            UpdateSimulationAvailability();
            fileName = isNewSheet ? SheetHelper.GetFileName() : SelectedPanel.Name;
            camCanvas.CurrentSheetName = fileName;
            _ = SheetHelper.SaveSheet(camCanvas);
            if (isNewSheet)
            {
                UcSheetInfo ucSheetInfo = new(fileName, ref camCanvas);
                AttachSheetPanel(ucSheetInfo, fileName);
                pnlMultiSheet!.Children.Add(ucSheetInfo);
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
                    PartPanelHelper.LoadPartsToCamCanvas(camCanvas.GetCurrentCamShapes(), camCanvas, isReplacing: false);
                });
            }
            SelectedPanel.IsSelected = true;
            SelectedPanel.SetDynamicSheetImage();
            UpdateDocumentTitle();
            FitCanvasToWindow();
        }

        private async void QuickAccessSave_Click(object? sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected)
            {
                return;
            }

            RememberRepeatCommand(sideTools.qabtnSave);
            if (OwnerWindow == null && CurrentAppMode == CommonEnums.EApplicationMode.CAD && cadBeforeCorrection == null)
            {
                await SaveCadFromToolbar(saveAs: false).ConfigureAwait(true);
            }
            else
            {
                CorrectContour();
            }

            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSave.HeaderResourceKey);
        }

        private async void QuickAccessSaveAs_Click(object? sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected)
            {
                return;
            }

            RememberRepeatCommand(sideTools.qabtnSaveAs);
            if (OwnerWindow == null && CurrentAppMode == CommonEnums.EApplicationMode.CAD && cadBeforeCorrection == null)
            {
                await SaveCadFromToolbar(saveAs: true).ConfigureAwait(true);
            }
            else
            {
                _ = SaveCurrentDocument();
            }

            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnSaveAs.HeaderResourceKey);
        }

        private void QuickAccessPrint_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnPrint);
            cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnPrint.HeaderResourceKey);
            PrintCommand command = new();
            if (OwnerWindow == null)
            {
                command.PresentPreview = preview => _ = ShowPrintPreview(preview);
            }

            RunCommand(command);
            CurrentCommand.Execute();
            CancelActiveCommand();
        }

        private void QuickAccessExit_Click(object? sender, RoutedEventArgs e)
        {
            OwnerWindow?.Close();
        }

        private async Task StartNewDocument()
        {
            switch (CurrentAppMode)
            {
                case CommonEnums.EApplicationMode.CAD:
                    if (!await ConfirmCadReplacement(saveCurrentDxf: true).ConfigureAwait(true) || IsPipeWorkspaceSelected ||
                        CurrentAppMode != CommonEnums.EApplicationMode.CAD || !this.IsAttachedToVisualTree())
                    {
                        return;
                    }

                    ResetCadDocument();
                    break;
                case CommonEnums.EApplicationMode.CAM:
                case CommonEnums.EApplicationMode.PipeCam:
                    await DeleteSelectedCamSheets().ConfigureAwait(true);
                    break;
                case CommonEnums.EApplicationMode.PipeCad:
                default:
                    break;
            }
            otherAddPart = null;
            UpdateDocumentTitle();
            MemoryManager.Clean();
        }


        private async void CorrectContour()
        {
            if (cadBeforeCorrection != null)
            {
                await FinishCadCorrection(apply: true).ConfigureAwait(true);
                return;
            }
            try
            {
                switch (CurrentAppMode)
                {
                    case CommonEnums.EApplicationMode.CAD:
                        {
                            TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
                            string text = Path.GetExtension(cadCanvas.FileName).ToUpperInvariant();
                            bool flag = false;
                            if (text == cadCanvas.GetUIMessage("DXF_FILE_EXT"))
                            {
                                flag = cadCanvas.SaveDXF(isSaveAs: true);
                            }
                            else if (text == cadCanvas.GetUIMessage("CCA_FILE_EXT"))
                            {
                                flag = cadCanvas.Save();
                            }
                            else
                            {
                                _ = SaveCurrentDocument();
                            }
                            if (flag)
                            {
                                cadCanvas.IsDirty = false;
                                string message = DxfImportExport.GetSplineSaveNotice(cadCanvas.FileName, cadCanvas.DataModel.DrawingObjects)
                                    ?? CommonFunction.GetUIMessage("FILES_SAVED");
                                _ = OwnerWindow is { } owner
                                    ? DialogHelper.ShowMessage(owner, message, string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information)
                                    : await ShowWorkspaceMessage(message, FindText("LPB_Save"), MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(true);
                            }
                            break;
                        }
                    case CommonEnums.EApplicationMode.CAM:
                    case CommonEnums.EApplicationMode.PipeCam:
                        {
                            // Android cannot write back to the opened file by path, so it always asks where to save.
                            string text = OwnerWindow == null ? string.Empty : Path.GetExtension(camCanvas.FileName).ToUpperInvariant();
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
                                _ = SaveCurrentDocument();
                            }
                            break;
                        }
                    case CommonEnums.EApplicationMode.PipeCad:
                    default:
                        break;
                }
                UpdateDocumentTitle();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private bool SaveCurrentDocument()
        {
            if (cadBeforeCorrection != null)
            {
                return false;
            }

            if (OwnerWindow == null && CurrentAppMode != CommonEnums.EApplicationMode.CAD)
            {
                _ = SaveCamWithStorage();
                return false;
            }

            bool flag = false;
            try
            {
                Configuration configuration = Configuration.GetConfiguration();
                switch (CurrentAppMode)
                {
                    case CommonEnums.EApplicationMode.CAD:
                        {
                            if (cadCanvas.DataModel.DrawingObjects.Count == 0)
                            {
                                return false;
                            }
                            string text = string.Empty;
                            string? splineNotice = null;
                            TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
                            if (cadCanvas.DataModel.SelectedCount != 0)
                            {
                                IEnumerable<IDrawObject> selectedObjects = cadCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Image);
                                if (!selectedObjects.IsNullOrEmpty())
                                {
                                    flag = cadCanvas.SaveCadCommon(ref text, out splineNotice!, [.. selectedObjects]);
                                }
                            }
                            else
                            {
                                flag = cadCanvas.SaveCadCommon(ref text, out splineNotice!);
                            }
                            if (flag)
                            {
                                if (!string.IsNullOrEmpty(text))
                                {
                                    string? directoryName = Path.GetDirectoryName(text);
                                    configuration.OpenFileDialogFolderPath = directoryName!;
                                    Configuration.Save(configuration);
                                    Configuration.ReadAndUpdateLastJobConfig();
                                }
                                _ = DialogHelper.ShowMessage(OwnerWindow, splineNotice ?? CommonFunction.GetUIMessage("FILES_SAVED"),
                                    string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                                cadCanvas.IsDirty = false;

                            }
                            break;
                        }
                    case CommonEnums.EApplicationMode.CAM:
                    case CommonEnums.EApplicationMode.PipeCam:
                        {
                            if (pnlMultiSheet!.Children.Count == 0)
                            {
                                return false;
                            }
                            if (IsRemnantToolPathMissing() && DialogHelper.ShowMessage(OwnerWindow, RemnantWithoutToolPathQuestion(),
                                    CommonFunction.GetUIMessage("SAVE"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != MessageBoxResult.Yes)
                            {
                                return false;
                            }
                            flag = SaveCamWorkspace(CurrentAppMode, closing: false);
                            break;
                        }
                    case CommonEnums.EApplicationMode.PipeCad:
                    default:
                        break;
                }
                UpdateDocumentTitle();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return flag;
        }

        private bool IsRemnantToolPathMissing()
        {
            List<RemnantTool> remnants = [.. camCanvas.RemnantShapes?.Where(remnant => remnant.IsValidRemnant) ?? []];
            return remnants.Count > 0 && (!camCanvas.ToolPath.Any(leadPoint => leadPoint is RemnantLeadPoint) ||
                remnants.Any(remnant => camCanvas.ToolPath.FindLeadPointIndex(remnant) == -1));
        }

        private static string RemnantWithoutToolPathQuestion()
        {
            return string.Format(CultureInfo.CurrentCulture, "{0} {1}", CommonFunction.GetUIMessage("REMNANT_HAS_NO_TOOLPATH"),
                CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_IT"));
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
            UpdateImageOpacityPanel();
            FitCanvasToWindow();
            IDrawObject.ResetToNewFile();
        }

        private void UpdateDocumentTitle()
        {
            if (OwnerWindow is not { } owner || CurrentAppMode == CommonEnums.EApplicationMode.PipeCad)
            {
                return;
            }

            string path = CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvas.FileName : camCanvas.FileName;
            string productTitle = ProductIdentity.Name;
            owner.Title = string.IsNullOrEmpty(path) || path == camCanvas.GetUIMessage("DEFAULT_FILE_NAME")
                ? productTitle
                : $"{productTitle} - [{Path.GetFileName(path)}]";
        }

        private bool camWorkspaceChanged;

        internal void ConfirmClosing(object? sender, WindowClosingEventArgs e)
        {
            if (cadBeforeCorrection != null)
            {
                e.Cancel = true;
                return;
            }
            if (busyIndicatorManager?.IsBusy == true || IsCamBusy)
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
                CommonEnums.EApplicationMode camMode = CurrentAppMode == CommonEnums.EApplicationMode.PipeCam
                    ? CurrentAppMode : CommonEnums.EApplicationMode.CAM;
                e.Cancel = saveCam && !SaveCamWorkspace(camMode, closing: true);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private bool SaveCadOnClose(bool saveCurrentDxf = false)
        {
            TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
            string originalPath = cadCanvas.FileName;
            string savedPath = string.Empty;
            string? splineNotice = null;
            bool saveInPlace = saveCurrentDxf && string.Equals(Path.GetExtension(originalPath), ".dxf", StringComparison.OrdinalIgnoreCase);
            bool saved = saveInPlace
                ? cadCanvas.SaveDXF(isSaveAs: true)
                : cadCanvas.SaveCadCommon(ref savedPath, out splineNotice);
            if (saved && saveInPlace)
            {
                splineNotice = DxfImportExport.GetSplineSaveNotice(originalPath, cadCanvas.DataModel.DrawingObjects);
            }

            if (!saved)
            {
                cadCanvas.FileName = originalPath;
                return false;
            }
            if (splineNotice != null)
            {
                _ = DialogHelper.ShowMessage(OwnerWindow, splineNotice, string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }

            cadCanvas.IsDirty = false;
            UpdateDocumentTitle();
            return true;
        }

        private bool SaveCamWorkspace(CommonEnums.EApplicationMode mode, bool closing)
        {
            SaveCamFileCommand command = new(mode)
            {
                WorkspaceOnly = closing,
                SaveNesting = name => SaveCamNesting(name, showSuccess: !closing),
                ProgramsWritten = ShowExportedFiles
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

        private async void AboutButton_Click(object? sender, RoutedEventArgs e)
        {
            if (OwnerWindow is { } owner)
            {
                About dialog = new();
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            else
            {
                AboutContent about = new();
                about.Classes.Add("touch");
                await ShowWorkspaceDialog(about, about.Title,
                    handler => about.Finished += handler, about.FocusCloseButton, width: 440, compact: true).ConfigureAwait(true);
            }
        }

        private void ShapePropertyButton_Click(object? sender, RoutedEventArgs e)
        {
            PropertyCommand propertyCommand = new(cadCanvas);
            RunCommand(propertyCommand);
            propertyCommand.Execute();
        }

        private void UpdateToolPathButtons(bool isEnabled)
        {
            UpdateSimulationAvailability();
            if (canEditToolPath)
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
            sideTools.btnAutonestRemaningShape.IsEnabled = isEnabled;
            topTools.btnAutoToolPah.IsEnabled = isEnabled;
            topTools.btnManualCutOrer.IsEnabled = isEnabled;
            topTools.btnManualPartCutOrer.IsEnabled = isEnabled;
            topTools.btnCleanToolPath.IsEnabled = isEnabled;
            topTools.btnMoveLead.IsEnabled = isEnabled;
            topTools.btnDeleteLead.IsEnabled = isEnabled;
            topTools.btnRepeatOnIdenicalParts.IsEnabled = isEnabled;
            topTools.btnModifyLead.IsEnabled = isEnabled;
            topTools.btnConvertLead.IsEnabled = isEnabled;
            topTools.btnAutoRemnant.IsEnabled = isEnabled;
            topTools.btnManualRemnant.IsEnabled = isEnabled;
            topTools.btnDeleteRemnant.IsEnabled = isEnabled;
            topTools.btnDeleteRemnantAll.IsEnabled = isEnabled;
            topTools.btnSaveRemnant.IsEnabled = isEnabled;
            topTools.btnManualCutOrer.IsEnabled = isEnabled;
            topTools.btnManualPartCutOrer.IsEnabled = isEnabled;
            topTools.btnConnectPartsAutomatically.IsEnabled = isEnabled;
            topTools.btnConnectPartsManually.IsEnabled = isEnabled;
            topTools.btnDeleteConnectedParts.IsEnabled = isEnabled;
            topTools.btnDeleteConnectedPartsAll.IsEnabled = isEnabled;
            topTools.btnCommonCut.IsEnabled = isEnabled;
            topTools.btnAutoCommonCut.IsEnabled = isEnabled;
            topTools.btnAutoCommonCutPartCutOrer.IsEnabled = isEnabled;
            topTools.btnAutoLoop.IsEnabled = isEnabled;
            topTools.btnManualLoop.IsEnabled = isEnabled;
            topTools.btnDeleteLoop.IsEnabled = isEnabled;
            topTools.btnDeleteLoops.IsEnabled = isEnabled;
            topTools.btnMicroJoint.IsEnabled = isEnabled;
            topTools.btnDeleteMicroJoint.IsEnabled = isEnabled;
            topTools.btnDeleteMicroJointAll.IsEnabled = isEnabled;
            topTools.btnCommonCutBySelection.IsEnabled = isEnabled;
            topTools.btnCommonCutExplode.IsEnabled = isEnabled;
            topTools.btnCommonCutByPattern.IsEnabled = isEnabled;
            topTools.btnCommonCutByPatternPathRemove.IsEnabled = isEnabled;
            topTools.btnCommonCutByPatternRemove.IsEnabled = isEnabled;
            topTools.btnCommonCutBySelectionToolPath.IsEnabled = isEnabled;
            topTools.btnRectangularCommonCut.IsEnabled = isEnabled;
            topTools.btnBevel.IsEnabled = isEnabled;
            topTools.btnBevelDelete.IsEnabled = isEnabled;
            topTools.btnSelectBevelEdge.IsEnabled = isEnabled;
            topTools.btnLastCutEdge.IsEnabled = isEnabled;
            topTools.btnBevelPiercing.IsEnabled = isEnabled;
            topTools.btnManualCutOnlyBevelEdge.IsEnabled = isEnabled;
            topTools.btnModifyLoop.IsEnabled = isEnabled;
            topTools.btnToolPathCuttingStrategy.IsEnabled = isEnabled;
            if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME"), StringComparison.Ordinal))
            {
                string text = Path.GetExtension(camCanvas.FileName).ToUpperInvariant();
                if (text == camCanvas.GetUIMessage("ESSI_FILE_EXT"))
                {
                    topTools.btnRepeatOnIdenicalParts.IsEnabled = false;
                    topTools.btnMakeGroup.IsEnabled = false;
                }
            }
            topTools.btnDeleteTextMark.IsEnabled = isEnabled;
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
            ribbonMain!.UpdateThemeMenu(AppTheme.Mode.ToString());
        }

        private void RefreshRibbonResources()
        {
            FlowDirection flowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft
                ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            topTools.FlowDirection = sideTools.FlowDirection = flowDirection;
            camWorkspacePanel!.FlowDirection = drawingStatusBar!.FlowDirection = flowDirection;
            DialogHelper.ApplyThemeResources(workspace);
            DialogHelper.ApplyThemeResources(ribbonMain!);
            DialogHelper.ApplyLocalizedResources(ribbonMain!, "mainwindow");
            DialogHelper.ApplyThemeResources(sideTools);
            DialogHelper.ApplyLocalizedResources(sideTools, "mainwindow");
            DialogHelper.ApplyThemeResources(topTools);
            DialogHelper.ApplyLocalizedResources(topTools, "mainwindow");
            topTools.RefreshTouchLabels();
            ribbonMain!.UpdateThemeMenu(AppTheme.Mode.ToString());
            ribbonMain.UpdateVisibilityTooltip();
        }

        private void OnAppThemeChanged(object? sender, EventArgs e)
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
            camPartStrip!.RefreshPreviews();
            camSheetStrip!.RefreshPreviews();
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
            Color rulerBackground = Color.FromUInt32(0xff000000 | rulerPalette.Surface);
            Color rulerForeground = Color.FromUInt32(0xff000000 | rulerPalette.Muted);
            Color rulerTracking = CanvasTheme.Ink(cadSettings.CrossHairLinesColor, rulerBackground);
            Color rulerNegative = CanvasTheme.Ink(Colors.Blue, rulerBackground);
            hruler.SetPalette(rulerBackground, rulerForeground, rulerTracking, rulerNegative);
            vruler.SetPalette(rulerBackground, rulerForeground, rulerTracking, rulerNegative);

            cadCanvasDx.RefreshTheme();
            camCanvasDx.RefreshTheme();
            cadCanvas.DoInvalidate();
            camCanvas.DoInvalidate();
        }

        private void RefreshInterfaceLanguage()
        {
            CommonEnums.ELanguare language = Configuration.GetConfiguration().CurrentLanguage;
            if (language == currentLanguage)
            {
                return;
            }

            SetInterfaceCulture(language);
            cadCanvas.UpdateConfiguration();
            DialogHelper.ApplyLocalizedResources(this, "mainwindow");
            ShowMaterialSummary();
            RefreshDrawingSurfaceResources();
            RefreshStatusBarResources();
            RefreshCamWorkspaceResources();
            RefreshBevelCuttingSequence();
            RefreshRibbonResources();
            ImageOpacity.SetLanguangeDictionary();
            currentLanguage = language;
        }

        private static void SetInterfaceCulture(CommonEnums.ELanguare language)
        {
            CultureInfo.CurrentUICulture = CommonFunction.GetInterfaceCulture(language);
        }

        private async Task OpenCadDxf(string path)
        {
            if (await cadCanvas.ReadDXFAsync(path,
                (bounds, target) => OpenFileCommand.ResolveMissingDxfUnits(OwnerWindow, bounds, target)).ConfigureAwait(true))
            {
                UpdateDocumentTitle();
                FitCanvasToWindow();
            }
            FocusDrawingInput();
        }

        private void LoadImage(string text)
        {
            cadCanvas.ReadImageFile(text);
            UpdateDocumentTitle();
            FitCanvasToWindow();
        }

        private void CancelActiveCommand()
        {
            RunCommand(new NoneCommand());
        }

        private void ChangeMeasurementUnit(CommonEnums.EMeasurementUnit measurementUnit)
        {
            CommonEnums.EMeasurementUnit previousUnit = CommonConstants.CurrentMeasurementUnit;
            SetMeasurementUnit(measurementUnit);
            Point origin = cadCanvasDx.PointToScreen(new Point(0, 0));
            switch (measurementUnit)
            {
                case CommonEnums.EMeasurementUnit.MM:
                    if (previousUnit == CommonEnums.EMeasurementUnit.INCH)
                    {
                        float scale = cadCanvasDx.GetZoomValue();
                        cadCanvasDx.Zoom((float)origin.X, (float)origin.Y, (1f - scale) / scale * 100f);
                    }
                    MaterialDataProvider.SetDbForMm();
                    break;
                case CommonEnums.EMeasurementUnit.INCH:
                    if (previousUnit == CommonEnums.EMeasurementUnit.MM)
                    {
                        cadCanvasDx.Zoom((float)origin.X, (float)origin.Y, 2540f);
                    }

                    MaterialDataProvider.SetDbForInch();
                    break;
                default:
                    break;
            }
            cadCanvas.DoInvalidate();
            camCanvas.DoInvalidate();
        }

        private void SetMeasurementUnit(CommonEnums.EMeasurementUnit measurementUnit)
        {
            CommonConstants.Update(measurementUnit);
            NotifyPropertyChanged(nameof(CamPanelUnit));
            if (camWorkspacePanel != null)
            {
                camWorkspacePanel.Resources["CamPanelUnit"] = CamPanelUnit;
            }
        }

        private void QuickAccessUndo_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnUndo);
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnUndo.HeaderResourceKey);
            }
            Undo();
        }

        private void QuickAccessRedo_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(sideTools.qabtnRedo);
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnRedo.HeaderResourceKey);
            }
            Redo();
        }

        private void Undo()
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD && cadCanvas.CurrentCommand is DrawCommand)
            {
                ((DrawCommand)cadCanvas.CurrentCommand).UpdateLayerGeometry();
                if (!cadCanvas.DataModel.CanUndo())
                {
                    return;
                }
                if (cadCanvas.DataModel.UndoRedoBuffer.GetLastUndoCommand() is UndoRedoAdd undoRedoAdd && cadCanvas.NewDrawingObject != null)
                {
                    IDrawObject? firstDrawingObject = undoRedoAdd.GetFirstDrawingObject();
                    if (firstDrawingObject == null)
                    {
                        return;
                    }
                    UnitPoint point = firstDrawingObject.ShapeParam.Points.First();
                    cadCanvas.NewDrawingObject.ShapeParam.SetPoint(0, point);
                }
                TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
                _ = cadCanvas.DataModel.DoUndo(cadCanvas);
                cadCanvas.DoInvalidate();
            }
            else
            {
                RunUndoRedo(CommonEnums.ECommandType.Undo);
            }
        }

        private void Redo()
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD && cadCanvas.CurrentCommand is DrawCommand)
            {
                if (!cadCanvas.DataModel.CanRedo())
                {
                    return;
                }
                if (cadCanvas.DataModel.UndoRedoBuffer.GetLastRedoCommand() is UndoRedoAdd undoRedoAdd && cadCanvas.NewDrawingObject != null)
                {
                    IDrawObject? firstDrawingObject = undoRedoAdd.GetFirstDrawingObject();
                    if (firstDrawingObject == null)
                    {
                        return;
                    }
                    UnitPoint point = firstDrawingObject.ShapeParam.Points.Last();
                    cadCanvas.NewDrawingObject.ShapeParam.SetPoint(0, point);
                }
                _ = cadCanvas.DataModel.DoRedo(cadCanvas);
                cadCanvas.DoInvalidate();
            }
            else
            {
                RunUndoRedo(CommonEnums.ECommandType.Redo);
            }
        }

        private void RunUndoRedo(CommonEnums.ECommandType eCommandType)
        {
            RunCommand(new UndoRedoCommand(eCommandType));
            CurrentCommand.Execute();
            ShowSheetMargins(Configuration.GetConfiguration());
            if (CurrentAppMode is CommonEnums.EApplicationMode.CAM or CommonEnums.EApplicationMode.PipeCam)
            {
                camCanvas.SetCurrentCommandFromPreviousCommand();
            }
        }

        private static bool IsNumberText(string text)
        {
            int num = 0;
            while (true)
            {
                if (num < text.Length)
                {
                    char c = text[num];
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

        private void RotationAngleBox_PreviewTextInput(object? sender, Avalonia.Input.TextInputEventArgs e)
        {
            e.Handled = !IsNumberText(e.Text!);
        }

        private void RotationAngleBox_LostKeyboardFocus()
        {
            if (double.TryParse(topTools.txtRotationAngle.Text, out double result))
            {
                cadCanvas.ConfigurationSettings.RotationAngle = result;
                Configuration.Save(cadCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            else
            {
                topTools.txtRotationAngle.Text = cadCanvas.ConfigurationSettings.RotationAngle.ToString(CultureInfo.CurrentCulture);
            }
        }

        private void MicroJointLenghtBox_LostKeyboardFocus()
        {
            if (double.TryParse(topTools.txtMicroJointLenght.Text, out double result) && result > 0.0)
            {
                camCanvas.ConfigurationSettings.MicroJointLength = result;
                Configuration.Save(camCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            else
            {
                topTools.txtMicroJointLenght.Text = Math.Round(camCanvas.ConfigurationSettings.MicroJointLength, (camCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 2 : 3).ToString(CultureInfo.CurrentCulture);
            }
        }

        private void AutonestRemaningShapeButton_Click(object? sender, RoutedEventArgs e)
        {
            NestRemainingParts();
        }

        private void RedefineSheetSize(object? sender, RoutedEventArgs e)
        {
            RunCommand(new RedefineSheetSizeCommand());
            CurrentCommand.Execute();
        }

        private void SaveSheetStockButton_Click(object? sender, RoutedEventArgs e)
        {
        }

        private bool SaveCamNesting(string name, bool showSuccess)
        {
            if (!SaveSheetStock(camCanvas, name))
            {
                _ = DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return false;
            }
            if (showSuccess)
            {
                _ = DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("SHEET_NESTING_SAVED"), "", MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            return true;
        }

        private static bool SaveSheetStock(CamCanvas canvas, string name)
        {
            string directory = ApplicationExtensions.SheetStockHoldingDirectory();
            _ = Directory.CreateDirectory(directory);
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
                        if (!SheetHelper.LoadSheet(canvas.MultiSheetFileNames[i], out SheetInfo? sheet))
                        {
                            return false;
                        }
                        canvas.ClearAll();
                        SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
                        SheetHelper.SetCanvasSize(canvas, sheet);
                    }
                    string stockName = UniqueStockName(name, ".ssh", directory, i + 1);
                    if (!SaveStockDetails(stockName, Path.Combine(directory, stockName + ".ssh"), canvas))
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
            if (SheetHelper.LoadSheet(canvas.MultiSheetFileNames[index], out SheetInfo? sheet))
            {
                canvas.ClearAll();
                SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
                SheetHelper.SetCanvasSize(canvas, sheet);
                canvas.DoInvalidate();
            }
        }

        private static string UniqueStockName(string name, string extension, string directory, int sheetNumber)
        {
            int num = 0;
            string text = (sheetNumber < 0) ? name : (name + "-" + sheetNumber);
            string candidateName = text;
            string path = Path.Combine(directory, candidateName + extension);
            while (File.Exists(path))
            {
                num++;
                candidateName = text + "-" + num;
                path = Path.Combine(directory, candidateName + extension);
            }
            return candidateName;
        }

        private static bool SaveStockDetails(string stockName, string metadataPath, CamCanvas canvas)
        {
            Configuration settings = canvas.ConfigurationSettings;
            DataSet machine = MachineMaster.FetchByMachineID(settings.MachineId);
            if (machine.Tables[0].Rows.Count == 0)
            {
                return false;
            }
            DataSet material = MaterialMaster.FetchByMaterialID(settings.MaterialId);
            DataSet materialType = MaterialType.FetchByMaterialTypeID(settings.MaterialTypeId);
            DataSet thickness = MaterialThickness.FetchByMaterialThicknessID(settings.MaterialThicknessId);
            string nestPath = Path.Combine(Path.GetDirectoryName(metadataPath)!, Guid.NewGuid().ToString("N") + ".nest");
            SheetStockDetails stock = new()
            {
                MachineId = settings.MachineId,
                MachineName = machine.Tables[0].Rows[0]["MachineType"].ToString(),
                StockSheetId = canvas.StockSheetId,
                Code = stockName,
                Height = settings.SheetHeight,
                Width = settings.SheetWidth,
                MaterialId = settings.MaterialId,
                MaterialName = Convert.ToString(material.Tables[0].Rows[0]["MaterialName"], CultureInfo.CurrentCulture),
                MaterialTypeId = settings.MaterialTypeId,
                MaterialThicknessId = settings.MaterialThicknessId,
                MaterialTypeName = Convert.ToString(materialType.Tables[0].Rows[0]["MaterialTypeName"], CultureInfo.CurrentCulture),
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

        private void OpenSheetStockButton_Click(object? sender, RoutedEventArgs e)
        {
        }

        private async void OpenNestingFiles(object? sender, OpenFileCommand.OpenNestingEventArgs e)
        {
            List<SheetInfo> sheets = [.. e.SelectedFiles.Select(SheetHelper.LoadSheet).OfType<SheetInfo>()];
            await OpenNestingSheets(sheets, e.MaterialThicknessId, e.SelectedSSHFiles!).ConfigureAwait(true);
        }

        private async Task OpenNestingSheets(List<SheetInfo> sheets, int materialThicknessId, List<SheetStockDetails> selectedStock,
            UcSheetInfo? unusedStartupSheet = null)
        {
            bool hasToolPathOrRemnants = sheets.Any(sheet =>
                sheet.ToolPath?.Count > 1 || sheet.RemnantTool != null || !sheet.RemnantTools.IsNullOrEmpty());
            bool keepRemnants = false;
            if (hasToolPathOrRemnants && !VerifyStartup)
            {
                string message = CommonFunction.GetUIMessage("DO_YOU_WANT_TO_LOAD_REMANT_TOOLPATH");
                string title = CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION");
                MessageBoxResult dialogResult = OwnerWindow is { } owner
                    ? DialogHelper.ShowMessage(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    : await ShowWorkspaceMessage(message, title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question).ConfigureAwait(true);
                if (dialogResult == MessageBoxResult.Cancel)
                {
                    return;
                }

                if (dialogResult == MessageBoxResult.Yes)
                {
                    keepRemnants = true;
                }
            }
            foreach (SheetInfo item in sheets)
            {
                item.ApplyStoredContourOffsets();
                if (!keepRemnants)
                {
                    item.RemnantTool = null;
                    item.RemnantTools = null;
                    item.ToolPath?.Clear();
                }
                if (!string.IsNullOrEmpty(item.NestingGroupId))
                {
                    bool isSheetFound = false;
                    if (camCanvas.PartsCollection.Count == 0)
                    {
                        ShowStockDetails(selectedStock);
                    }
                    foreach (string multiSheetFileName in camCanvas.MultiSheetFileNames)
                    {
                        _ = SheetHelper.LoadSheet(multiSheetFileName, out SheetInfo? sheetInfo);
                        if (sheetInfo == null || string.IsNullOrEmpty(sheetInfo.NestingGroupId) || !sheetInfo.NestingGroupId.Equals(item.NestingGroupId, StringComparison.Ordinal))
                        {
                            continue;
                        }
                        foreach (IPartInfo nestedPartInfo in item.PartsColletion!)
                        {
                            if (nestedPartInfo is GroupedPartInfo)
                            {
                                continue;
                            }
                            foreach (IPartInfo canvasPartInfo in camCanvas.PartsCollection)
                            {
                                if (canvasPartInfo is not GroupedPartInfo && canvasPartInfo.Part!.Id.Equals(nestedPartInfo.Part!.Id, StringComparison.Ordinal))
                                {
                                    canvasPartInfo.NestedParts += nestedPartInfo.NestedParts * item.ReplicationCount;
                                }
                            }
                        }
                        isSheetFound = true;
                        break;
                    }
                    if (isSheetFound)
                    {
                        LoadSheetInfoToCanvas(camCanvas, item);
                    }
                    else
                    {
                        LoadNestingSheet(camCanvas, item, materialThicknessId);
                    }
                }
                else
                {
                    LoadNestingSheet(camCanvas, item, materialThicknessId);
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
                        SelectSheet(unusedStartupSheet);
                        if (!VerifyStartup)
                        {
                            await ShowCamJobMessage(CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"),
                                CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION"), MessageBoxIcon.Error).ConfigureAwait(true);
                        }

                        return;
                    }
                    _ = pnlMultiSheet!.Children.Remove(unusedStartupSheet);
                    _ = camCanvas.MultiSheetFileNames.Remove(unusedStartupSheet.Name);
                    FileManager.DeleteFile(unusedStartupSheet.Name);
                    SheetHelper.LoadUndoRedoBufferToCanvas(camCanvas, item);
                    camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                    unusedStartupSheet = null!;
                }
                UcSheetInfo ucSheetInfo = new(text, ref camCanvas);
                AttachSheetPanel(ucSheetInfo, text);
                pnlMultiSheet!.Children.Add(ucSheetInfo);
                SelectedPanel.IsSelected = false;
                SelectedPanel = ucSheetInfo;
                camCanvas.SelectedPanel = SelectedPanel;
                camCanvas.CurrentSheetName = SelectedPanel.Name;
                SelectedPanel.IsSelected = true;
                ManualNesting.SetSheetRectange(camCanvas);
                SelectedPanel.SheetRepeatCount = camCanvas.CurrentSheetReplicateCount;
                SelectedPanel.SetDynamicSheetImage();
                UpdateToolPathButtons(isEnabled: true);
            }
            string machineType = MachineMasterDataProvider.GetMachineType(camCanvas.ConfigurationSettings.MachineId);
            camCanvas.ConfigurationSettings.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(machineType?.ToUpper(CultureInfo.CurrentCulture) ?? string.Empty);
            camCanvas.CalculateRemnantSheetArea();
            UpdateSheetControls();
            CancelActiveCommand();
        }

        private void ShowSheetStockSummary(string machineType, string? materialName, string? materialTypeName, string thicknessText)
        {
            string text = FindText("Machine");
            string materialLabel = FindText("Material");
            string materialTypeLabel = FindText("MaterialType");
            string thicknessLabel = FindText("Thickness");
            if (double.TryParse(thicknessText, NumberStyles.Float, CultureInfo.InvariantCulture, out double thickness))
            {
                thicknessText = thickness.ToString(CultureInfo.CurrentUICulture.NumberFormat) + " " + CamPanelUnit;
            }
            CamJobSummary = string.Join(" · ", new[] { machineType, materialName, materialTypeName, thicknessText }
                .Where(value => !string.IsNullOrWhiteSpace(value)));
            SheetInfoToopTip = "  " + text + ": " + machineType + Environment.NewLine + "  " + materialLabel + ": " + materialName + Environment.NewLine + "  " + materialTypeLabel + ": " + materialTypeName + Environment.NewLine + "  " + thicknessLabel + ": " + thicknessText;
        }

        private void ShowStockDetails(List<SheetStockDetails> selectedStock)
        {
            CamJobSummary = string.Empty;
            SheetInfoToopTip = "";
            try
            {
                SheetStockDetails? sheetStockDetails = selectedStock.FirstOrDefault();
                if (sheetStockDetails != null)
                {
                    string? materialName = sheetStockDetails.MaterialName;
                    string text = sheetStockDetails.MaterialThicknessName.ToString(CultureInfo.CurrentCulture);
                    string? materialTypeName = sheetStockDetails.MaterialTypeName;
                    string machineType;
                    if (sheetStockDetails.MachineName == null)
                    {
                        MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
                        string machineId = MaterialMasterDataProvider.GetMachineId(sheetStockDetails.MaterialId);
                        int otherMachineId = Convert.ToInt32(machineId, CultureInfo.CurrentCulture);
                        machineType = MachineMasterDataProvider.GetMachineType(otherMachineId);
                        sheetStockDetails.MachineId = otherMachineId;
                    }
                    else
                    {
                        machineType = sheetStockDetails.MachineName;
                    }
                    ShowSheetStockSummary(machineType, materialName, materialTypeName, text);
                    Configuration configuration = Configuration.GetConfiguration();
                    configuration.MaterialId = sheetStockDetails.MaterialId;
                    configuration.MaterialThicknessId = sheetStockDetails.MaterialThicknessId;
                    configuration.MaterialTypeId = sheetStockDetails.MaterialTypeId;
                    configuration.MachineId = sheetStockDetails.MachineId;
                    Configuration.Save(configuration);
                    Configuration.ReadAndUpdateLastJobConfig();
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                CamJobSummary = string.Empty;
                SheetInfoToopTip = string.Empty;
            }
        }

        private void LoadSheetInfoToCanvas(CamCanvas camCanvas, SheetInfo sheetInfo)
        {
            camCanvas.SaveShapesToMultiSheetDirectory();
            camCanvas.ClearAll();
            camCanvas.OriginPoint = sheetInfo.OriginPoint;
            camCanvas.NestingGroupId = sheetInfo.NestingGroupId!;
            camCanvas.DataModel.ActiveLayer.AddObject([.. sheetInfo.ActiveLayer!.Objects]);
            camCanvas.DataModel.InformerLayer.AddObject([.. sheetInfo.InformerLayer!.Objects]);
            List<CompositeDimensionTool>? allDimensionShapes = sheetInfo.GetAllDimensionShapes();
            if (!allDimensionShapes.IsNullOrEmpty())
            {
                camCanvas.DataModel.DimensionLayer.AddObject([.. allDimensionShapes.Cast<IDrawObject>()]);
            }
            camCanvas.CurrentSheetReplicateCount = sheetInfo.ReplicationCount;
            camCanvas.StockSheetId = sheetInfo.StockSheetId;
            SheetHelper.SetCanvasSize(camCanvas, sheetInfo);
            camCanvas.LoadRemnantFromSheetInfo(sheetInfo);
            camCanvas.RebuildCanvasGeometry();
            camCanvas.ToolPath = sheetInfo.ToolPath;
            foreach (IPartInfo partInfo in sheetInfo.PartsColletion!)
            {
                if (partInfo is GroupedPartInfo)
                {
                    continue;
                }
                foreach (IPartInfo item in camCanvas.PartsCollection)
                {
                    if (item is GroupedPartInfo || !item.Part!.Id.Equals(partInfo.Part!.Id, StringComparison.Ordinal))
                    {
                        continue;
                    }
                    List<CAMShapeTool> list = [.. from camShape in camCanvas.GetCamShapes()
                                               where camShape.Data != null && camShape.Data.Equals(partInfo.Data)
                                               select camShape];
                    foreach (CAMShapeTool loadedShape in list)
                    {
                        loadedShape.Data = item.Data;
                    }
                    partInfo.Data = item.Data;
                }
            }
            SaveRemnants();
            camCanvas.DoInvalidate();
        }

        private void LoadNestingSheet(CamCanvas camCanvas, SheetInfo sheetInfo, int materialThicknessId)
        {
            double num = Convert.ToDouble(MaterialThickness.GetOffSetValueforSelectedThicknessId(materialThicknessId));
            if (camCanvas.MultiSheetFileNames.Count == 0)
            {
                pnlMultiSheet!.Children.Clear();
            }
            else
            {
                camCanvas.SaveShapesToMultiSheetDirectory();
            }
            camCanvas.ClearAll();
            camCanvas.OriginPoint = sheetInfo.OriginPoint;
            camCanvas.NestingGroupId = sheetInfo.NestingGroupId!;
            camCanvas.DataModel.ActiveLayer.AddObject([.. sheetInfo.ActiveLayer!.Objects]);
            camCanvas.DataModel.InformerLayer.AddObject([.. sheetInfo.InformerLayer!.Objects]);
            List<CompositeDimensionTool>? allDimensionShapes = sheetInfo.GetAllDimensionShapes();
            if (!allDimensionShapes.IsNullOrEmpty())
            {
                camCanvas.DataModel.DimensionLayer.AddObject([.. allDimensionShapes.Cast<IDrawObject>()]);
            }
            camCanvas.CurrentSheetReplicateCount = sheetInfo.ReplicationCount;
            camCanvas.StockSheetId = sheetInfo.StockSheetId;
            SheetHelper.SetCanvasSize(camCanvas, sheetInfo);
            if (sheetInfo.PartsColletion != null)
            {
                PartPanelHelper.MergePartsCollection(sheetInfo.PartsColletion, camCanvas, num);
                camCanvas.LoadRemnantFromSheetInfo(sheetInfo);
                camCanvas.RebuildCanvasGeometry();
                camCanvas.ToolPath = sheetInfo.ToolPath;
            }
            SaveRemnants();
            camCanvas.DoInvalidate();
        }

        private void SaveRemnants()
        {
            List<UsedPortionTool>? existingUsedPortionTools = RemnantHelper.GetExistingUsedPortionTools(camCanvas);
            List<RemnantTool>? list = RemnantHelper.ResolveRemnants(null, camCanvas.RemnantShapes, existingUsedPortionTools, camCanvas.CanvasRect, camCanvas.ConfigurationSettings.LeadCuttingOffset);
            if (list == null || camCanvas.RemnantShapes == null)
            {
                return;
            }
            bool flag = false;
            ToolPath toolPath = camCanvas.ToolPath;
            if (toolPath != null)
            {
                List<LeadPoint> leadPoints = [.. toolPath.Where(leadPoint => leadPoint is RemnantLeadPoint)];
                if (leadPoints != null && leadPoints.Count > 0)
                {
                    flag = true;
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        leadPoints.ForEach(otherLeadPoint =>
                        {
                            _ = toolPath.Remove(otherLeadPoint);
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

        private async void CostButton_Click(object? sender, RoutedEventArgs e)
        {
            await OpenConsumableCosts(OwnerWindow).ConfigureAwait(true);
        }

        private async void OpenGeneralOptions(object? sender, RoutedEventArgs e)
        {
            CommonEnums.EMeasurementUnit measurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit;
            bool isFillPartsWithColor = camCanvas.ConfigurationSettings.IsFillPartsWithColor;
            List<CommonEnums.OptionDialogTabs> list = [CommonEnums.OptionDialogTabs.Display, CommonEnums.OptionDialogTabs.ObjectSnap];
            List<CommonEnums.OptionDialogTabs> tabs = list;
            if (CurrentAppMode is CommonEnums.EApplicationMode.CAM or CommonEnums.EApplicationMode.PipeCam)
            {
                tabs.Add(CommonEnums.OptionDialogTabs.PDFSettings);
                tabs.Add(CommonEnums.OptionDialogTabs.LeadInLeadOut);
                tabs.Add(CommonEnums.OptionDialogTabs.BevelCut);
                tabs.Add(CommonEnums.OptionDialogTabs.SheetPosition);
                tabs.Add(CommonEnums.OptionDialogTabs.FileManagement);
                tabs.Add(CommonEnums.OptionDialogTabs.ExcelExportSetting);
            }
            tabs.Add(CommonEnums.OptionDialogTabs.Tolerances);
            List<IPartInfo> parts = [.. camCanvas.ActivePartsCollection];
            UcOptionDialog options = FrmOptionDialog.CreateOptions(tabs, parts, autosave: true);
            options.MakeSheetOptionsDisable();
            options.CamCanvas = CurrentAppMode is CommonEnums.EApplicationMode.CAM or CommonEnums.EApplicationMode.PipeCam
                ? camCanvas : null;
            CommonEnums.EMeasurementUnit otherMeasurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit;
            void OnLanguageChanged(object? sender, EventArgs args)
            {
                RefreshInterfaceLanguage();
                ucDrawingInputControlBase?.SetLanguangeDictionary();
            }
            void OnSettingsChanged(object? sender, EventArgs args)
            {
                ApplyConfigurationToCanvas();
                if (otherMeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
                {
                    ConvertSheetUnits(otherMeasurementUnit);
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
                ucDrawingInputControlBase?.SetLanguangeDictionary();
                ApplyRulerStyle();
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
                await OpenOptions(options, "Settings", autosave: true).ConfigureAwait(true);
            }
            finally
            {
                options.WorkspaceLanguageChanged -= OnLanguageChanged;
                options.SettingsChanged -= OnSettingsChanged;
            }
            if ((CurrentAppMode != CommonEnums.EApplicationMode.CAM && CurrentAppMode != CommonEnums.EApplicationMode.PipeCam) || camCanvas == null)
            {
                return;
            }
            camCanvas.ToolPath?.UpdateToolPathDrawing();
            if (measurementUnit != camCanvas.ConfigurationSettings.MeasurementUnit)
            {
                camCanvas.RebuildCanvasGeometry();
            }
            if (isFillPartsWithColor != camCanvas.ConfigurationSettings.IsFillPartsWithColor)
            {
                List<IPartInfo> partInfos = [.. camCanvas.PartsCollection];
                camCanvas.PartsCollection.Clear();
                partInfos.ForEach(camCanvas.PartsCollection.Add);
            }
            SelectedPanel?.SetDynamicSheetImage();
            camCanvas.DoInvalidate();
        }

        private void ConvertSheetUnits(CommonEnums.EMeasurementUnit eMeasurementUnit)
        {
            try
            {
                double factorForMeasurementUnitConversion = ConversionHelper.GetFactorForMeasurementUnitConversion(eMeasurementUnit);
                if (pnlMultiSheet != null)
                {
                    foreach (object child in pnlMultiSheet.Children)
                    {
                        if (child is UcSheetInfo ucSheetInfo)
                        {
                            ucSheetInfo.UpdateSheetSize(ucSheetInfo.SheetSize.Width * factorForMeasurementUnitConversion, ucSheetInfo.SheetSize.Height * factorForMeasurementUnitConversion);
                            string name = ucSheetInfo.Name;
                            if (SheetHelper.LoadSheet(name, out SheetInfo? sheetInfo) && sheetInfo != null)
                            {
                                sheetInfo.SheetSize = new System.Drawing.SizeF((float)ucSheetInfo.SheetSize.Width, (float)ucSheetInfo.SheetSize.Height);
                                _ = SheetHelper.SaveSheet(sheetInfo);
                            }
                        }
                    }
                    return;
                }
                SelectedPanel?.SetDynamicSheetImage();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private async void StandardShapeLibButton_Click(object? sender, RoutedEventArgs e)
        {
            RememberRepeatCommand(topTools.btnStandardShapeLib);
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnStandardShapeLib.HeaderResourceKey);
                await InsertStandardPart().ConfigureAwait(true);
            }
        }

        private async Task InsertStandardPart()
        {
            StandardPartGallery? gallery = null;
            try
            {
                camCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("SHAPELIBRARY"), cadCanvas.GetStatusBarMessage("SELECT_SHAPE"));
                gallery = new StandardPartGallery(StandardPartWindowMode.CAD) { CurrentCanvas = cadCanvas };
                if (OwnerWindow is { } owner)
                {
                    await gallery.ShowInWindow(owner).ConfigureAwait(true);
                    owner.Activate();
                }
                else
                {
                    await ShowStandardParts(gallery).ConfigureAwait(true);
                }
                List<List<IDrawObject>> list = [.. gallery.AddedParts.Select(part => part.DrawingShapes)];
                if (list.IsNullOrEmpty())
                {
                    return;
                }
                cadCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                list.ForEach(drawObjects =>
                {
                    drawObjects.ForEach(otherDrawObject =>
                    {
                        RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(cadCanvas.DataModel.DrawingObjects);
                        CAMShapeTool cAMShapeTool = (CAMShapeTool)otherDrawObject;
                        RectangleF boundingBox = cAMShapeTool.BoundingBox;
                        UnitPoint unitPoint = new(boundingRectangle.X - boundingBox.X, boundingRectangle.Bottom - boundingBox.Top);
                        cAMShapeTool.MoveShape(unitPoint);
                        cAMShapeTool.UpdateMeasurementsAndLocation();
                        List<CloseShapeTool> allCloseShapes = ShapeHelper.GetAllCloseShapes(cAMShapeTool.CAMShapeParam, CommonEnums.EArc3PDirection.kCW);
                        allCloseShapes.ForEach(contour =>
                        {
                            contour.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                            {
                                drawObject.IsSelected = false;
                                cadCanvas.DataModel.AddObject(cadCanvas.DataModel.ActiveLayer, drawObject);
                            });
                        });
                    });
                });
                cadCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                FitCanvasToWindow();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            finally
            {
                gallery?.DisposeResources();
                cadCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("IDLE_MODE"));
            }
        }

        private void CamAddSheet_Click(object? sender, RoutedEventArgs e)
        {
            if (IsPipeCamPanel)
            {
                NewPipeSheet(sender, e);
            }
            else
            {
                AddCamSheet();
            }
        }

        private void CamSheetSize_Click(object? sender, RoutedEventArgs e)
        {
            if (IsPipeCamPanel)
            {
                ChangePipeSheetSize(sender, e);
            }
            else
            {
                RedefineSheetSize(sender, e);
            }
        }

        private async void CamSheetMargins_Click(object? sender, RoutedEventArgs e)
        {
            await EditCamSheetMargins(IsPipeCamPanel).ConfigureAwait(true);
        }

        private void CamCuttingStrategy_Click(object? sender, RoutedEventArgs e)
        {
            if (IsPipeCamPanel)
            {
                OpenPipeCuttingOptions(sender, e);
            }
            else
            {
                OpenCuttingStrategyOptions(sender, e);
            }
        }

        private void MicroJointButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new MicroJointCommand());
        }

        private void DeleteMicroJointButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new DeleteMicroJointCommand());
        }

        private void SplineButton_Click(object? sender, RoutedEventArgs e)
        {
            StartDrawingShape(CommonEnums.EShape.Spline, topTools.btnSpline);
        }

        private void DeleteMicroJointAllButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new DeleteMicroJointAllCommand());
            camCanvas.CurrentCommand.Execute();
        }

        private void DeleteConnectedPartsAllButton_Click(object? sender, RoutedEventArgs e)
        {
            camCanvas.ClearStatusBarMessage();
            RunCommand(new DeletePartConnectionAllCommand());
            camCanvas.CurrentCommand.Execute();
        }

        public void OpenCADContextMenu()
        {
            canvasContextMenu?.Close();
            bool commandInProgress = CurrentCommand is not (null or NoneCommand or SelectCommand);
            cadCanvas.DisableMouseMove();
            OpenCanvasContextMenu(cadCanvasDx, ShowCadContextMenu(commandInProgress), () =>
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
            if (CurrentCommand is null or MoveCommand or RotateCommand or ManualNestingCommand or CopyAsArrayCommand or ZoomCommand)
            {
                return;
            }

            if (CurrentCommand is NoneCommand)
            {
                RunCommand(new SelectCommand());
            }

            bool hasToolPath = camCanvas.ToolPath.Any(point => point is not OriginLeadPoint);
            camCanvas.DisableMouseMove();
            OpenCanvasContextMenu(camCanvasDx, ShowCamContextMenu(hasToolPath), camCanvas.EnableMouseMove);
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

        private static CanvasContextMenu CreateCanvasContextMenu()
        {
            CanvasContextMenu menu = new() { Placement = PlacementMode.Pointer };
            DialogHelper.ApplyThemeResources(menu);
            menu.Background = (IBrush)menu.Resources["ThemeSurface"]!;
            menu.BorderBrush = (IBrush)menu.Resources["ThemeBorder"]!;
            menu.Foreground = (IBrush)menu.Resources["ThemeText"]!;
            return menu;
        }

        private void AddCanvasMenuItem(ItemsControl menu, object header, EventHandler<RoutedEventArgs> command,
            bool enabled = true, string? iconName = null)
        {
            CanvasMenuItem item = new() { Header = header, IsEnabled = enabled };
            if (iconName != null && menu is CanvasContextMenu contextMenu)
            {
                item.Icon = new AvaloniaCommandIcon
                {
                    IconName = iconName,
                    Foreground = contextMenu.Foreground!,
                    Width = 16,
                    Height = 16
                };
            }
            item.Click += (_, _) => Dispatcher.UIThread.Post(() => command(this, new RoutedEventArgs()), DispatcherPriority.Normal);
            _ = menu.Items.Add(item);
        }

        private CanvasContextMenu ShowCadContextMenu(bool commandInProgress)
        {
            CanvasContextMenu menu = CreateCanvasContextMenu();
            if (commandInProgress)
            {
                AddCanvasMenuItem(menu, FindText("Enter"), CompleteCadCommand, cadCanvas.CurrentCommand.CanCompleteExecution);
                AddCanvasMenuItem(menu, FindText("Cancel"), CancelCommand, cadCanvas.CurrentCommand.CanCancelExecution);
                _ = menu.Items.Add(new Separator());
            }
            else if (repeatDrawingCommand != null && !string.IsNullOrEmpty(repeatDrawingCommandResourceKey))
            {
                string repeat = $"{FindText("Repeat")} {FindText(repeatDrawingCommandResourceKey)}".Trim();
                AddCanvasMenuItem(menu, repeat, RepeatLastCommand);
                _ = menu.Items.Add(new Separator());
            }

            bool ready = !commandInProgress;
            AddCanvasMenuItem(menu, FindText("LPB_DeleteShape"), QuickAccessDeleteShape_Click, ready, "deletered");
            AddCanvasMenuItem(menu, FindText("ZoomWindowContextMenu"), StatusZoomWindow_Click, ready, "zoomwindow");
            AddCanvasMenuItem(menu, FindText("Undo"), QuickAccessUndo_Click, ready, "undo");
            AddCanvasMenuItem(menu, FindText("Redo"), QuickAccessRedo_Click, ready, "redo");
            AddCanvasMenuItem(menu, FindText("LPB_MoveShape"), QuickAccessMoveShape_Click, ready, "move");
            AddCanvasMenuItem(menu, FindText("CopyShapeContextMenu"), QuickAccessCopyShape_Click, ready, "copy-shape");
            AddCanvasMenuItem(menu, FindText("LPB_RotateShape"), QuickAccessRotateWithAngleCAD_Click, ready, "rotate");
            AddCanvasMenuItem(menu, FindText("SmartDimensionContextMenu"), QuickAccessSmartDimension_Click, ready, "smart-dimensions");
            AddCanvasMenuItem(menu, FindText("Calculator"), OpenCalculator, ready, "calculator");
            _ = menu.Items.Add(new Separator());
            object snapStatus = FindText(cadCanvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable ? "On" : "Off");
            AddCanvasMenuItem(menu, $"{FindText("ObjectSnap")} : {snapStatus}", ToggleSnapPoints, ready);
            AddCanvasMenuItem(menu, FindText("Properties"), ShowCadShapeProperties, cadCanvas.DataModel.SelectedCount > 0);
            if (ready && cadCanvas.DataModel.SelectedCount > 0)
            {
                _ = menu.Items.Add(CreateProductionRoleMenu());
            }

            if (cadBeforeCorrection != null)
            {
                AddCanvasMenuItem(menu, LocalizedText.Get("Workspace.ApplyCorrection")!, async (_, _) => await FinishCadCorrection(true).ConfigureAwait(true), ready);
                AddCanvasMenuItem(menu, LocalizedText.Get("Workspace.CancelCorrection")!, async (_, _) => await FinishCadCorrection(false).ConfigureAwait(true), ready);
            }
            else
            {
                AddCanvasMenuItem(menu, LocalizedText.GetRequired(cadCanvas.DataModel.SelectedCount > 0
                    ? "Workspace.SendSelectionToCam" : "Workspace.SendDrawingToCam"), SendDrawingToCam_Click, ready);
            }

            return menu;
        }

        private CanvasContextMenu ShowCamContextMenu(bool hasToolPath)
        {
            CanvasContextMenu menu = CreateCanvasContextMenu();
            string selectionKey = camCanvas.IsBevelEdgeSelectionModeOn ? "SelectObject" : "SelectEdge";
            AddCanvasMenuItem(menu, FindText(selectionKey), SelectBevelEdgeButton_Click, !hasToolPath, "mouse-right-click");
            AddCanvasMenuItem(menu, FindText("ExtendLead"), ModifyLeadButton_Click, hasToolPath, "modify-lead");
            AddCanvasMenuItem(menu, FindText("ConvertToLineArc"), ConvertLead, hasToolPath, "convert-to-line-arc");
            AddCanvasMenuItem(menu, FindText("DeleteLeadInOut"), DeleteLeadButton_Click, hasToolPath, "delete-lead");
            AddCanvasMenuItem(menu, FindText("LastCutEdge"), SelectLastCutEdge, hasToolPath, "last-cut-edge");
            AddCanvasMenuItem(menu, FindText("OnlyEdgeBevel"), ManualCutOnlyBevelEdgeButton_Click, iconName: "bevel-edge-lead");
            if (SelectedCamPart() is { } part)
            {
                AddCanvasMenuItem(menu, LocalizedText.Get("Workspace.CopyOriginalToCad")!, (_, _) => CopyCamPartToCad(part));
            }

            AddCanvasMenuItem(menu, LocalizedText.Get("Cam.Export")!, (_, _) => camWorkspacePanel!.Export.Export(), !IsCamBusy);
            if (lastGCodeOutputs.Count > 0)
            {
                CanvasMenuItem outputs = new() { Header = LocalizedText.Get("Program.SimulateOutput") };
                foreach (string path in lastGCodeOutputs)
                {
                    AddCanvasMenuItem(outputs, Path.GetFileName(path), (_, _) => LaunchSimulator(path), File.Exists(path));
                }

                _ = menu.Items.Add(outputs);
            }
            return menu;
        }

        private async void ToggleHiddenParts(object? sender, RoutedEventArgs e)
        {
            if (camCanvas.PartsCollection.Count == 0)
            {
                return;
            }
            List<IPartInfo> list = [.. camCanvas.PartsCollection.Where(partInfo => !partInfo.IsVisible)];
            List<IPartInfo> partInfos = [.. camCanvas.PartsCollection.Where(otherPartInfo => otherPartInfo.IsVisible)];
            FrmSortPartsDialog frmSortPartsDialog = new(partInfos, camCanvas.ConfigurationSettings);
            if (OwnerWindow is { } owner)
            {
                FrmSortPartsDialogWindow dialog = new(frmSortPartsDialog);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            else
            {
                frmSortPartsDialog.UseTouchLayout();
                frmSortPartsDialog.PresentEmbeddedEditPart = form => _ = PresentEditPartQuantity(form);
                await ShowWorkspaceDialog(frmSortPartsDialog, LocalizedText.Get("Wpf.frmsortpartsdialog.Title"),
                    handler => frmSortPartsDialog.Finished += handler, focus: null!, width: 928).ConfigureAwait(true);
            }
            if (!frmSortPartsDialog.Accepted)
            {
                return;
            }
            List<IPartInfo>? sortedPartsCollection = frmSortPartsDialog.GetSortedPartsCollection();
            if (sortedPartsCollection == null || sortedPartsCollection.Count == 0)
            {
                return;
            }
            List<IPartInfo>? deletedPartsCollection = frmSortPartsDialog.GetDeletedPartsCollection();
            camCanvas.SetPartSort(CamCanvas.PartSort.Manual);
            camCanvas.PartsCollection.Clear();
            sortedPartsCollection.ForEach(camCanvas.PartsCollection.Add);
            if (deletedPartsCollection != null && deletedPartsCollection.Count > 0)
            {
                deletedPartsCollection.ForEach(secondPartInfo =>
                {
                    secondPartInfo.IsVisible = false;
                    camCanvas.PartsCollection.Add(secondPartInfo);
                });
            }
            if (list != null && list.Count > 0)
            {
                list.ForEach(camCanvas.PartsCollection.Add);
            }
            List<Tuple<string, string>>? updatedPartsColorCollection = frmSortPartsDialog.GetUpdatedPartsColorCollection();
            if (updatedPartsColorCollection != null && updatedPartsColorCollection.Count > 0)
            {
                if (camCanvas.MultiSheetFileNames.Count > 1)
                {
                    for (int num = 0; num < camCanvas.MultiSheetFileNames.Count; num++)
                    {
                        string value = camCanvas.MultiSheetFileNames[num];
                        if (!string.Equals(camCanvas.SelectedPanel?.Name, value, StringComparison.OrdinalIgnoreCase) && SheetHelper.LoadSheet(value, out SheetInfo? sheetInfo) && ContainsAnyShapePair([.. sheetInfo.ActiveLayer!.Objects.OfType<CAMShapeTool>()], updatedPartsColorCollection))
                        {
                            _ = SheetHelper.SaveSheet(sheetInfo);
                        }
                    }
                }
                if (camCanvas.DataModel.ActiveDrawingObjects != null && camCanvas.DataModel.ActiveDrawingObjects.Count > 0)
                {
                    _ = ContainsAnyShapePair([.. camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()], updatedPartsColorCollection);
                }
            }
            SelectedPanel.SetDynamicSheetImage();
            camCanvas.DoInvalidate();
        }

        private static bool ContainsAnyShapePair(List<CAMShapeTool> camShapes, List<Tuple<string, string>> pairs)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                bool result = false;
                for (int i = 0; i < pairs.Count; i++)
                {
                    Tuple<string, string> pair = pairs[i];
                    if (pair == null)
                    {
                        continue;
                    }
                    List<CAMShapeTool> list = [.. camShapes.Where(camShape => camShape.Id == pair.Item1)];
                    if (list != null && list.Count != 0)
                    {
                        list.ForEach(otherCamShape =>
                        {
                            otherCamShape.DrawingFillColor = pair.Item2;
                        });
                        result = true;
                    }
                }
                return result;
            }
            return false;
        }

        private void CompleteCadCommand(object? sender, RoutedEventArgs e)
        {
            cadCanvas.CurrentCommand.Complete();
            cadCanvas.EnableMouseMove();
            HideInputControlForCommand(cadCanvas.CurrentCommand);
        }

        private void RepeatLastCommand(object? sender, RoutedEventArgs e)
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

        private void CancelCommand(object? sender, RoutedEventArgs e)
        {
            DismissDrawingOverlays();
            CommonCanvas canvas = CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvas : camCanvas;
            _ = canvas.HandleDrawingKeyDown(DrawingKey.Escape, DrawingModifiers.None);
            UpdateCommandCancellation();
            UpdateInteractionModes();
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
            {
                UpdateImageOpacityPanel();
                HideInputControlForCommand(cadCanvas.CurrentCommand);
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

            CancelCommand(this, null!);
            return true;
        }

        private void ToggleSnapPoints(object? sender, RoutedEventArgs e)
        {
            CommonCanvas canvas = CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvas : camCanvas;
            canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = !canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable;
            Configuration.Save(canvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            canvas.SetSnapPointStatus();
            canvas.EnableMouseMove();
            UpdateInteractionModes();
        }

        private void OpenCalculator(object? sender, RoutedEventArgs e)
        {
            if (!TryOpenCalculator())
            {
                _ = DialogHelper.ShowMessage(null, CommonFunction.GetUIMessage("CALCULATOR_NOT_FOUND"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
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
                    using Process? process = Process.Start(startInfo);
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

        private void ConvertLeadButton_Click(object? sender, RoutedEventArgs e)
        {
            ConvertLead(sender, e);
        }

        private void ConvertLead(object? sender, RoutedEventArgs e)
        {
            ConvertLeadCommand convertLeadCommand = new();
            RunDrawingCommand(convertLeadCommand, CommonEnums.EShape.LeadInLeadOut);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void LastCutEdgeButton_Click(object? sender, RoutedEventArgs e)
        {
            SelectLastCutEdge(sender, e);
        }

        private void SelectLastCutEdge(object? sender, RoutedEventArgs e)
        {
            RunCommand(new LastCutEdgeCommand());
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
        }

        private void BevelPiercingButton_Click(object? sender, RoutedEventArgs e)
        {
            SetBevelPiercing(sender, e);
        }

        private void SetBevelPiercing(object? sender, RoutedEventArgs e)
        {
            RunCommand(new BevelPiercingCommand());
        }

        private async void BevelButton_Click(object? sender, RoutedEventArgs e)
        {
            BevelCommand bevelCommand = new();
            RunCommand(bevelCommand);
            await bevelCommand.ApplyBevel().ConfigureAwait(true);
            if (!bevelCommand.IsCanceled)
            {
                RefreshBevelCuttingSequence();
            }
        }

        private void BevelDeleteButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new DeleteBevelCommand());
            camCanvas.CurrentCommand.Execute();
        }

        private void ExtendBevelButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new ExtendBevelCommand());
        }

        private void ManualCutOnlyBevelEdgeButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new ManualBevelEdgeCutCommand());
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
            camCanvas.CurrentCommand.Execute();
            canEditToolPath = true;
        }

        private void CutEdgeButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new SetEdgeCutModeCommand(marksCutEdge: true));
            camCanvas.CurrentCommand.Execute();
        }

        private void NotCutEdgeButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new SetEdgeCutModeCommand(marksCutEdge: false));
            camCanvas.CurrentCommand.Execute();
        }

        private void MoveOriginButton_Click(object? sender, RoutedEventArgs e)
        {
            MoveOriginCommand moveOriginCommand = new();
            RunCommand(moveOriginCommand);
            moveOriginCommand.Execute();
        }

        private void UseMicroJointThicknessFromDatabaseCheckBox_Unchecked(object? sender, RoutedEventArgs e)
        {
            if (topTools.chkUseMicroJointThicknessFromDatabase.IsChecked == true)
            {
                float microJointThicknessValueByThicknessIdAndTypeId = MaterialThickness.GetMicroJointThicknessValueByThicknessIdAndTypeId(camCanvas.ConfigurationSettings.MaterialTypeId, camCanvas.ConfigurationSettings.MaterialThicknessId);
                topTools.txtMicroJointLenght.Text = microJointThicknessValueByThicknessIdAndTypeId.ToString(CultureInfo.CurrentCulture);
                topTools.txtMicroJointLenght.IsEnabled = false;
                camCanvas.ConfigurationSettings.MicroJointLength = microJointThicknessValueByThicknessIdAndTypeId;
                camCanvas.ConfigurationSettings.DoNotUseMicroJointThicknessFromDatabase = false;
            }
            else
            {
                camCanvas.ConfigurationSettings.DoNotUseMicroJointThicknessFromDatabase = true;
                topTools.txtMicroJointLenght.IsEnabled = true;
            }
            if (ApplicationInfo.ApplicationMode != CommonEnums.EApplicationMode.CAD)
            {
                Configuration.Save(camCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
        }

        private async void OpenInitialDrawing()
        {
            string? path = StartupFilePath;
            StartupFilePath = null!;
            try
            {
                await OpenStartupFile(path!).ConfigureAwait(true);
            }
            finally
            {
                // Signalled before the tip, which is modal and waits for the user.
                initialDrawingOpened.SetResult();
            }
            ShowStartupDrawingTip();
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD)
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
            bool isCam = CurrentAppMode is CommonEnums.EApplicationMode.CAM or CommonEnums.EApplicationMode.PipeCam;
            CommonCanvas canvas = isCam ? camCanvas : cadCanvas;
            Configuration settings = canvas.ConfigurationSettings;
            if ((isCam ? settings.CAMMouseRightClickTipShow : settings.CADMouseRightClickTipShow) != true)
            {
                return;
            }
            DialogHelper.ShowOwnedAvaloniaDialog(owner, new UcMouseRightClickTip(canvas));
            if (isCam)
            {
                FitCanvasToWindow();
            }
            _ = owner.Focus();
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
            if (!await camCanvas.EditProperties(type, draft).ConfigureAwait(true) || SheetMarginsEqual(original, draft) || SelectedPanel != selectedSheet)
            {
                return;
            }

            List<CAMShapeTool> parts = [.. camCanvas.GetCamShapes()];
            UnitPoint offset = new(draft.Left - original.Left, draft.Top - original.Top);
            bool movesParts = offset != UnitPoint.Empty && offset != UnitPoint.Null && offset != new UnitPoint(0, 0);
            if (parts.Count > 0 && !PartsFitSheetMargins(draft, parts, offset, movesParts))
            {
                string prompt = $"{FindText("ShapeWillBeOutOfSheet")} {CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE")}";
                if (!await ConfirmSheetChange(prompt, FindText("InvalidSheetMargin"), MessageBoxIcon.Warning).ConfigureAwait(true))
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

            List<UsedPortionTool> usedPortions = [.. camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            if (usedPortions.Count == 0)
            {
                return true;
            }

            foreach (CAMShapeTool part in parts)
            {
                CloseShapeTool? outer = ShapeHelper.CloneCloseShapeWithSameId(part.CAMShapeParam.ClosedShapeOuterLayer, includeBevels: true);
                bool hasBottomBevel = BevelShapeHelper.HasBevelCloseShape(outer, BevelCuttingType.Bottom);
                CloseShapeTool? bottom = hasBottomBevel ? outer!.BottomBevelCloseShape : null;
                bool bevelsIntersect = hasBottomBevel && ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(outer!);
                if (movesParts)
                {
                    outer!.Move(offset);
                    bottom?.Move(offset);
                }
                foreach (UsedPortionTool usedPortion in usedPortions)
                {
                    CloseShapeTool? usedContour = usedPortion.CAMShapeParam.ClosedShapeOuterLayer;
                    if (CanvasCommandHelper.CheckIntersection(outer!, bottom, usedContour, null, bevelsIntersect, hasBottomBevel,
                        checkBothSideShapes: false, fixedHasBottomBevel: false) != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private static bool SheetMarginsEqual(SheetMargins first, SheetMargins second)
        {
            return first.Top == second.Top && first.Left == second.Left && first.Right == second.Right && first.Bottom == second.Bottom;
        }

        private async Task<bool> ConfirmSheetChange(string prompt, string title, MessageBoxIcon icon)
        {
            MessageBoxResult result = OwnerWindow is { } owner
                ? await DialogHelper.ShowOwnedMessageAsync(owner, prompt, title, MessageBoxButtons.YesNo, icon).ConfigureAwait(true)
                : await ShowWorkspaceMessage(prompt, title, MessageBoxButtons.YesNo, icon).ConfigureAwait(true);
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

            CamPartSpacingError = !TryParseCamPartSpacing(field.Text!, CultureInfo.CurrentUICulture, out double spacing);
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
                }
                finally
                {
                    camPartSpacingApplying = false;
                }
            }
            DistanceBwShapes = spacing.ToString(CultureInfo.CurrentUICulture.NumberFormat);
            field.SetCurrentValue(TextBox.TextProperty, DistanceBwShapes);
        }

        private void ShowOtherInputControl(CommonEnums.ECommandType eCommandType, CommandEnums.CommandStatusExtended commandStatusExtended = CommandEnums.CommandStatusExtended.Step1)
        {
            ucDrawingInputControlBase = DrawingInputControlHelper.GetOtherInputControl(eCommandType);
            AttachInputControl();
        }

        private void ShowShapeInputControl(CommonEnums.EShape eShape, CommonEnums.ECommandType eCommandType, CommandEnums.CommandStatusExtended commandStatusExtended = CommandEnums.CommandStatusExtended.Step1)
        {
            ucDrawingInputControlBase = DrawingInputControlHelper.GetDrawingInputControl(eShape, eCommandType, commandStatusExtended);
            AttachInputControl();
        }

        private void AttachInputControl()
        {
            cadCanvasDx.SetDrawingInput(ucDrawingInputControlBase);
            if (ucDrawingInputControlBase != null)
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

            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD && ucDrawingInputControlBase?.IsVisible == true)
            {
                ucDrawingInputControlBase.FocusInput();
            }
        }

        /// <summary>A click on the drawing takes focus from the value fields; typing should keep going to them.</summary>
        private void ReturnToDrawingInput()
        {
            if (cadCanvas.CurrentCommand is DrawCommand)
            {
                FocusDrawingInput();
            }
        }

        private void UpdateCommandCancellation()
        {
            ICommand command = CurrentCommand;
            bool canCancel = command?.CanCancelExecution == true && command is not (NoneCommand or SelectCommand or ZoomCommand);
            drawingStatusBar?.SetCommandCancellation(canCancel);
        }

        private UcDrawingInputControlBase? ActiveInputControl()
        {
            return ucDrawingInputControlBase;
        }

        private void ShowInputControl(UnitPoint point)
        {
            if (CurrentAppMode == CommonEnums.EApplicationMode.CAD
                && DrawingInputControlHelper.CanShowDrawingInputControl(cadCanvas.CurrentCommand))
            {
                cadCanvasDx.ShowDrawingInput();
            }
        }

        private void HideInputControl()
        {
            if (ucDrawingInputControlBase == null)
            {
                return;
            }

            ucDrawingInputControlBase = null;
            cadCanvasDx.SetDrawingInput(null);
        }

        private void HideInputControlForCommand(ICommand command)
        {
            if (!DrawingInputControlHelper.CanShowDrawingInputControl(command))
            {
                HideInputControl();
            }
        }

        private void ZoomWindowZoomInButton_Click(object? sender, RoutedEventArgs e)
        {
            DrawingCanvasControl surface = CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvasDx : camCanvasDx;
            surface.ZoomAt(surface.LastMouseWheelPoint, zoomIn: true);
        }

        private void ZoomWindowZoomOutButton_Click(object? sender, RoutedEventArgs e)
        {
            DrawingCanvasControl surface = CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvasDx : camCanvasDx;
            surface.ZoomAt(surface.LastMouseWheelPoint, zoomIn: false);
        }

        private void MirrorSheet(CommonEnums.EFlipType eFlipType)
        {
            using (new OverrideCursor(camCanvas))
            {
                List<UsedPortionTool> list = [.. camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
                if (!list.IsNullOrEmpty())
                {
                    MirrorHelper.MirrorWholeSheet(eFlipType, camCanvas.CanvasRect, list, camCanvas.GetCurrentCamShapes(), camCanvas);
                    CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
                    ManualNesting.SetSheetRectange(camCanvas);
                    SelectedPanel.SetDynamicSheetImage();
                    if (IsMovingOrigin())
                    {
                        camCanvas.ClearSuggestedSnapPoint();
                        camCanvas.SetCommand(new NoneCommand());
                    }
                    camCanvas.DoInvalidate();
                }
            }
        }

        private void RotateSheet(CommonEnums.ERotationDirection eRotationDirection)
        {
            using (new OverrideCursor(camCanvas))
            {
                List<UsedPortionTool> list = [.. camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
                if (!list.IsNullOrEmpty())
                {
                    double num = (eRotationDirection != CommonEnums.ERotationDirection.CW) ? 90.0 : (-90.0);
                    RotationHelper.RotateWholeSheet(num, camCanvas.CanvasRect, list, camCanvas.GetCurrentCamShapes(), camCanvas);
                    CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
                    camCanvas.SetSizeOfCanvas(new SheetDimensions(camCanvas.CanvasRect.Height, camCanvas.CanvasRect.Width));
                    camCanvas.RebuildCanvasGeometry();
                    SelectedPanel.SheetSize = new SheetDimensions(camCanvas.MCanvasSize.Width, camCanvas.MCanvasSize.Height);
                    ManualNesting.SetSheetRectange(camCanvas);
                    SelectedPanel.SetDynamicSheetImage();
                    if (IsMovingOrigin())
                    {
                        camCanvas.ClearSuggestedSnapPoint();
                        camCanvas.SetCommand(new NoneCommand());
                    }
                    camCanvas.DoInvalidate();
                }
            }
        }

        private bool IsMovingOrigin()
        {
            return camCanvas.CurrentCommand is MoveOriginCommand;
        }

        private void RefreshImageOpacity()
        {
            UpdateImageOpacityPanel();
        }

        private void PreviewImageOpacity(double value)
        {
            SetImageOpacity(value);
        }

        private void FinishImageOpacity(bool flag)
        {
            try
            {
                if (flag)
                {
                    CommitImageOpacity();
                    return;
                }
                ResetImageOpacity();
                ShowSelectedImageOpacity();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private void UpdateImageOpacityPanel()
        {
            ImageOpacity.IsVisible = IsImageSelected();
            ShowSelectedImageOpacity();
        }

        private bool IsImageSelected()
        {
            return cadCanvas.DataModel.SelectedCount != 0 && cadCanvas.CurrentCommand is SelectCommand or MoveCommand && cadCanvas.DataModel.SelectedObjects.Any(drawObject => drawObject.ObjectType == CommonEnums.EShape.Image);
        }

        private void ShowSelectedImageOpacity()
        {
            if (ImageOpacity.IsVisible)
            {
                ImageTool? imageTool = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().FirstOrDefault();
                if (imageTool != null)
                {
                    ImageOpacity.SetSliderValue(imageTool.ImageParameter.Opacity);
                }
            }
        }

        private void SetImageOpacity(double opacity)
        {
            List<ImageTool> list = [.. cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>()];
            if (!list.IsNullOrEmpty())
            {
                list.ForEach(imageTool =>
                {
                    imageTool.UpdateOpacity(opacity);
                });
                cadCanvas.DoInvalidate();
            }
        }

        private void CommitImageOpacity()
        {
            List<ImageTool> list = [.. cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>()];
            if (!list.IsNullOrEmpty())
            {
                list.ForEach(imageTool =>
                {
                    imageTool.CommitOpacity();
                });
                cadCanvas.DoInvalidate();
            }
        }

        private void ResetImageOpacity()
        {
            List<ImageTool> list = [.. cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>()];
            if (!list.IsNullOrEmpty())
            {
                list.ForEach(imageTool =>
                {
                    imageTool.ResetOpacity();
                });
                cadCanvas.DoInvalidate();
            }
        }

        private void RememberRepeatCommand(CommandToolButton button)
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

        private void UpdateResponsiveCommandLayout(object? sender, SizeChangedEventArgs e)
        {
            ApplyResponsiveCommandLayout(e.NewSize.Width);
            if (e.WidthChanged)
            {
                ribbonMain?.SetCompact(commandLayout != CommandLayout.Desktop);
            }
        }


        private void SelectRibbonTab(CommonEnums.EApplicationMode eApplicationMode)
        {
            switch (eApplicationMode)
            {
                case CommonEnums.EApplicationMode.CAD:
                case CommonEnums.EApplicationMode.PipeCad:
                    ribbonMain!.SelectedTabIndex = 0;
                    break;
                case CommonEnums.EApplicationMode.CAM:
                case CommonEnums.EApplicationMode.PipeCam:
                    if (ribbonMain!.SelectedTabIndex == 1)
                    {
                        ribbonMain.SelectedTabIndex = -1;
                    }
                    ribbonMain.SelectedTabIndex = 1;
                    break;
                default:
                    break;
            }
        }

        private bool HasSheetShapes()
        {
            return camCanvas.DataModel.ActiveDrawingObjects.Count != 0;
        }

        private void DisposeNestingResult()
        {
            if (nestingTaskContext == null)
            {
                return;
            }
            if (nestingTaskContext.NestingCompletedEventArg != null)
            {
                object? addedCamShapes = nestingTaskContext.NestingCompletedEventArg.AddedCamShapes;
                if (addedCamShapes is not null and AddPart and AddPart addPart)
                {
                    addPart.Dispose();
                }
            }
            nestingTaskContext.Dispose();
        }

        private void QuickAccessMark_Click(object? sender, RoutedEventArgs e)
        {
            MarkingOptionCommand markingOptionCommand = new(CurrentAppMode);
            RunCommand(markingOptionCommand);
            markingOptionCommand.Execute();
        }

        private void NewPipeSheet(object? sender, RoutedEventArgs e)
        {
            Configuration configuration = Configuration.GetConfiguration();
            NewPipeSheetSize newPipeSheetSize = new()
            {
                Diameter = configuration.PipeDiameter,
                Width = configuration.SheetWidth
            };
            NewPipeSheetSize? otherNewPipeSheetSize = newPipeSheetSize;
            otherNewPipeSheetSize = DialogHelper.GetDialogInputV2(otherNewPipeSheetSize, showDescription: false);
            if (otherNewPipeSheetSize != null)
            {
                SheetDimensions size = otherNewPipeSheetSize.GetSize();
                LoadStockSheet(null, size.Width, size.Height);
            }
        }

        private void ChangePipeSheetSize(object? sender, RoutedEventArgs e)
        {
            RunCommand(new PipeSheetSizeCommand());
            CurrentCommand.Execute();
        }

        private async void OpenPipeCuttingOptions(object? sender, RoutedEventArgs e)
        {
            List<CommonEnums.PipeOptionDialogTabs> list = [CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy];
            List<CommonEnums.PipeOptionDialogTabs> pipeOptionDialogTabsList = list;
            FrmPipeOptionDialog frmPipeOptionDialog = new(pipeOptionDialogTabsList);
            if (OwnerWindow is { } owner)
            {
                DialogHelper.ShowOwnedAvaloniaDialog(owner, frmPipeOptionDialog);
            }
            else
            {
                frmPipeOptionDialog.ucPipesOptionDialog.CamCanvas = camCanvas;
                await PresentHostedWindow(frmPipeOptionDialog).ConfigureAwait(true);
            }
        }

        private void TextMarkCamButton_Click(object? sender, RoutedEventArgs e)
        {
            RunCommand(new TextCommandCAM(TextCommand.TextToolsCommandType.VectorTextTool, CommonEnums.TextMarkOperationType.InsertTextMark));
            CurrentCommand.Execute();
            cadCanvas.SetCurrentCommandPostfixResourceKey(topTools.btnText.HeaderResourceKey);
        }

        private void TestSimulationButton_Click(object? sender, RoutedEventArgs e)
        {
            string? file = FileManager.SelectFile(CommonEnums.FileExtension.ESSI);
            if (file != null)
            {
                ExportEssiCommand.TestsimulationFile(file);
            }
        }

        private void ReleaseNestingResult()
        {
            DisposeNestingResult();
        }

        private void CancelUpdateCheck()
        {
            updateCancellation?.Cancel();
        }
    }
}
