using SteelsFab.CadCam.Errors;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CommonResources;
using AvaloniaDispatcher = Avalonia.Threading.Dispatcher;
using DrawingKey = Avalonia.Input.Key;
using DrawingKeyModifiers = Avalonia.Input.KeyModifiers;
using SheetDimensions = SteelsFab.CadCam.Shared.Graphics.Geometry.SizeF;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using netDxf.Units;
using Avalonia;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Canvases
{
    internal abstract class CommonCanvas : ICanvas
    {
        private readonly object setShapesLock = new();

        public delegate void MouseLeftButtonUpCallBackDelegate();

        public delegate void DelegateSetDrawingInputControl(CommonEnums.EShape shape, CommonEnums.ECommandType commandType, CommandEnums.CommandStatusExtended commandStatusExtended);

        public delegate void DelegateSetOtherInputControl(CommonEnums.ECommandType commandType, CommandEnums.CommandStatusExtended commandStatusExtended);

        public delegate UcDrawingInputControlBase? DelegateGetDrawingInputControl();

        public delegate void DelegateShowDrawingInputControl(UnitPoint snapPoint);

        public delegate void DelegateHideDrawingInputControl();

        public class ObjectForCorrectContour
        {
            public required IDrawObject Shape { get; set; }

            public UnitPoint StartPoint = UnitPoint.Empty;

            public UnitPoint EndPoint = UnitPoint.Empty;

            public UnitPoint Point = UnitPoint.Empty;

            public bool ChangeStartPoint { get; set; }
        }

        public class MeetShapesPair
        {
            public required ObjectForCorrectContour First { get; set; }

            public required ObjectForCorrectContour Second { get; set; }
        }

        public DelegateSetDrawingInputControl? SetDrawingInputControl { get; set; }

        public DelegateSetOtherInputControl? SetOtherInputControl { get; set; }

        public DelegateGetDrawingInputControl? GetDrawingInputControl { get; set; }

        public DelegateShowDrawingInputControl? ShowDrawingInputControl { get; set; }

        public DelegateHideDrawingInputControl? HideDrawingInputControl { get; set; }
        private ICommand? otherCommand;
        private DataModel dataModel = new();
        private bool isFirstPaint = true;
        private DateTime lastMouseMoveErrorUtc;

        protected CommonEnums.ECommandType MCommandType { get; set; }

        protected PointF MMouseDownPoint;

        protected IDrawObject? MNewDrawingObject { get; set; }

        protected IDrawObject? currentBevelCamShape;

        public CommonEnums.EShape MCurrentShape { get; set; }

        public CanvasCommandHelper MCommandHelper { get; set; }

        public CoOrdinateHelper MCoOrdinateSystem { get; set; }

        public object? OtherValue { get; set; }

        public SheetDimensions MCanvasSize { get; set; }

        public Configuration ObjConfiguration { get; set; } = Configuration.GetConfigurationCloned();

        public SelectionRectangle? MSelectionRectangle { get; set; }

        public ISnapPoint? SnapPoint { get; set; }

        public ResourceManager UiResources { get; set; } = CustomResourceManager.CResourceManager();

        public ResourceManager StatusBarResources { get; set; } = CustomResourceManager.StatusBarMessagesResourceManager();

        public CultureInfo CurrentUICulture { get; set; } = Thread.CurrentThread.CurrentUICulture;

        internal CanvasOperationArgs? CanvasOperationArgs2;

        private bool suppressCommandChanged;

        private UnitPoint point;
        private RectangleF cachedCanvasRect;


        public abstract CommonEnums.CanvasType Type { get; }

        public DrawingCanvasControl? DirectXCanvas { get; set; }

        public CommonEnums.EApplicationMode CurrentApplicationMode { get; set; }

        public CommonEnums.ECommandType ActiveCommandType => MCommandType;

        public BevelCuttingSequence? CuttingSequence { get; set; }

        private UnitPoint originPoint = new(0.0, 0.0);

        public static UnitPoint DefaultOriginPoint => new(0.0, 0.0);

        public UnitPoint OriginPoint
        {
            get => Dispatcher.Invoke(() => originPoint);
            set
            {
                Dispatcher.VerifyAccess();
                originPoint = value;
            }
        }

        internal static AvaloniaDispatcher Dispatcher => AvaloniaDispatcher.UIThread;
        public double Width { get; set; } = double.NaN;
        public double Height { get; set; } = double.NaN;
        public bool AllowDrop { get; set; }

        internal Avalonia.Controls.Window? GetOwnerWindow()
        {
            DrawingCanvasControl? drawingCanvas = DirectXCanvas;
            return Dispatcher.Invoke(() => drawingCanvas is null
                ? null : Avalonia.Controls.TopLevel.GetTopLevel(drawingCanvas) as Avalonia.Controls.Window);
        }

        // Fingers have no Ctrl key: selecting several does what holding it does.
        internal DrawingKeyModifiers InputModifiers => IsMultiSelecting ? DrawingKeyModifiers.Control
            : DirectXCanvas?.CanvasD2D.InputModifiers ?? DrawingKeyModifiers.None;

        private bool multiSelecting;

        /// <summary>Whether each tap adds a shape to the selection or takes it out. Any command other than selecting ends it.</summary>
        internal bool IsMultiSelecting => multiSelecting && CurrentCommand is SelectCommand or NoneCommand;

        internal event EventHandler? MultiSelectingChanged;

        private void OnCommandChanged()
        {
            if (multiSelecting && !IsMultiSelecting)
            {
                multiSelecting = false;
                MultiSelectingChanged?.Invoke(this, EventArgs.Empty);
            }

            CommandChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Lets the next tap select again, where a selection has readied its move, and keeps what is selected.</summary>
        internal void ReturnToSelecting()
        {
            List<IDrawObject> selected = [.. DataModel.SelectedObjects];
            if (CurrentCommand is not SelectCommand)
            {
                SetCommand(new SelectCommand());
            }

            foreach (IDrawObject shape in selected.Where(shape => !DataModel.SelectedObjects.Contains(shape)))
            {
                DataModel.AddObjectToSelectedList(shape);
            }
        }

        internal void StartMultiSelect()
        {
            ReturnToSelecting();
            multiSelecting = true;
            MultiSelectingChanged?.Invoke(this, EventArgs.Empty);
            DoInvalidate();
        }

        /// <summary>Goes back to one shape per tap; what is selected stays so.</summary>
        internal void StopMultiSelect()
        {
            multiSelecting = false;
            SelectionRectangle = null;
            if (this is CamCanvas { IsBevelEdgeSelectionModeOn: false } && DataModel.SelectedCount > 0 && CurrentCommand is SelectCommand { ParentCommand: null })
            {
                // A CAM selection is ready to be moved, as after a single tap.
                SetCommand(new MoveCommand(CommonEnums.ECommandType.Move) { ReadiedBySelection = true });
            }

            MultiSelectingChanged?.Invoke(this, EventArgs.Empty);
            DoInvalidate();
        }

        internal void SelectAllShapes()
        {
            SelectAll();
            DoInvalidate();
        }

        public ICommand? PreviousCommand { get; protected set; }

        public ICommand CurrentCommand
        {
            get => otherCommand ??= new NoneCommand
            {
                CurrentCanvas = this,
                CurrentOperationStatus = CommandEnums.CommandStatus.None
            };
            set => SetCurrentCommand(value);
        }

        internal void ClearCurrentCommand()
        {
            SetCurrentCommand(null);
        }

        private void SetCurrentCommand(ICommand? command)
        {
            otherCommand = command;
            DirectXCanvas?.HideCursorToolTip();
            if (!suppressCommandChanged)
            {
                OnCommandChanged();
            }
        }

        public string CurrentCommandPostfixKey { get; protected set; } = string.Empty;

        public UnitPoint MousePoint
        {
            get => point;
            set => point = value;
        }

        public bool CanRotateWithInterval { get; set; }

        public bool CanDrawStraight { get; set; }

        private bool? straightBeforeShift;

        public IDrawObject? NewDrawingObject
        {
            get => MNewDrawingObject; set => MNewDrawingObject = value;
        }

        public IDrawObject? CurrentBevelCamShape
        {
            get => currentBevelCamShape; set => currentBevelCamShape = value;
        }

        public CommonEnums.EShape CurrentShape
        {
            get => MCurrentShape; set => MCurrentShape = value;
        }

        public bool IsAnySnapPointActive { get; private set; }

        public ISnapPoint? SuggestedSnapPoint { get; set; }

        public SelectionRectangle? SelectionRectangle
        {
            get => MSelectionRectangle; set => MSelectionRectangle = value;
        }

        public CommonEnums.EOperationStatus CurrentOperationStatus { get; set; }

        public CoOrdinateHelper CoOrdinateSys => MCoOrdinateSystem;

        public Action<string>? OperationStatus { get; set; }

        public string FileName { get; set; } = "DEFAULT_FILE_NAME";

        public IModel DataModel => dataModel;

        internal DataModel ExchangeDrawingModel(DataModel replacement)
        {
            DataModel previous = dataModel;
            dataModel = replacement;
            return previous;
        }

        public CommonEnums.ECommandType CommandType => MCommandType;

        public object? Other1
        {
            get => OtherValue; set => OtherValue = value;
        }

        public bool IsDirty { get; set; } = true;

        public Configuration ConfigurationSettings => ObjConfiguration;

        public PointF MouseDownPoint => MMouseDownPoint;

        public RectangleF CanvasRect => new(0.0, 0.0, MCanvasSize.Width, MCanvasSize.Height);

        public string NestingGroupId { get; set; } = string.Empty;

        public RectangleF ViewPort
        {
            get => cachedCanvasRect;
            set => cachedCanvasRect = value;
        }

        public CancellationToken CancellationToken { get; set; }

        public event MouseLeftButtonUpCallBackDelegate? HandleMouseLeftButtonUpCallBack;

        public event EventHandler? OnManualNestingPartRemoved;

        public event EventHandler? OnCanvasInvalidated;

        /// <summary>
        /// Raised after the active command has changed through the canvas command API.
        /// </summary>
        public event EventHandler? CommandChanged;

        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task<MessageBoxResult>>? PresentCommandDialog { get; set; }
        internal Func<PropertyGridForm, Task>? PresentPropertyGrid { get; set; }
        internal Func<InvalidCAxisWarning, Task>? PresentInvalidCAxisWarning { get; set; }

        internal async Task<bool> EditProperties(CommonEnums.PropertyGridUserControlType type, object input, bool useApplyButton = false)
        {
            PropertyGridForm form = new(type, input, useApplyButton);
            if (PresentPropertyGrid == null)
            {
                return new FrmPropertyGridDialog(form).ShowModal();
            }

            await PresentPropertyGrid(form).ConfigureAwait(true);
            return form.Accepted;
        }

        internal Task ShowCommandMessage(string message, string title, MessageBoxIcon icon)
        {
            return ShowCommandDialog(message, title, MessageBoxButtons.Ok, icon);
        }

        internal async Task<MessageBoxResult> ShowCommandDialog(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return AvaloniaDispatcher.UIThread.CheckAccess() ? await Present().ConfigureAwait(true) : await AvaloniaDispatcher.UIThread.InvokeAsync(Present).ConfigureAwait(true);
            Task<MessageBoxResult> Present()
            {
                if (PresentCommandDialog is { } present)
                {
                    return present(message, title, buttons, icon);
                }

                if (GetOwnerWindow() is { IsVisible: true } owner)
                {
                    // Let input handling and any command flyout dismissal finish before opening a native modal.
                    return AvaloniaDispatcher.UIThread.InvokeAsync(() => owner.IsVisible
                        ? DialogHelper.ShowOwnedMessageAsync(owner, message, title, buttons, icon)
                        : Task.FromResult(MessageBoxResult.Cancel), DispatcherPriority.Background);
                }
                return Task.FromResult(Common.ShowMessage(message, title, buttons, icon));
            }
        }

        private void ShowMissingSelection()
        {
            _ = ShowCommandMessage(GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
            GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
        }

        private bool RequireSelectionFor(ICommand command)
        {
            // In CAD there is nothing to explain when Delete is pressed with nothing selected.
            if (this is CadCanvas && command is DeleteCommand && DataModel.SelectedCount == 0)
            {
                OnCommandChanged(); // Unmarks the tool button.
                return false;
            }
            if ((command is MoveCommand || command is DeleteCommand || command is CopyAsArrayByOptionCadCommand || command is CopyAsArrayCadCommand || command is CopyAsArrayCommand || command is MirrorCadCommand || command is MirrorCommand || command is RotateCadCommand || command is RotateCommand || command is ScaleCommand || command is ExplodeCommand || command is MarkCommand || command is OpenShapeCommand || command is CorrectContourCommand || command is ConnectPartsAutomaticallyCommand || command is DeletePartConnectionAllCommand || command is CommonCutCommand || command is AutoCommonCutPartCuttingCommand || command is AutoLoopCommand || command is DeleteLoopAllCommand || command is DeleteMicroJointAllCommand || command is MakePartGroupCommand || command is CommonCutLeadPatternRemoveCommand) && DataModel.SelectedCount == 0)
            {
                CurrentCommand.Cancel();
                SetCommand(new NoneCommand());
                // Drawing goes on without a box to close: the hint sits in the status bar.
                if (this is CadCanvas)
                {
                    SetStatusBarMessage(GetUIMessage("SELECT_SHAPE"), GetUIMessage("SELECTION_ERROR_SELECTSHAPE"));
                }
                else
                {
                    ShowMissingSelection();
                }
                return false;
            }
            return true;
        }

        protected virtual void SetPreviousCommand(ICommand newCurrentCommand)
        {
        }

        public void SetCurrentCommandPostfixResourceKey(string currentCommandPostfixKey)
        {
            CurrentCommandPostfixKey = currentCommandPostfixKey;
        }

        public virtual void SetCurrentCommandFromPreviousCommand()
        {
        }

        public void RemoveUnnecessaryInformerLayerObjects()
        {
            if (this is not CadCanvas)
            {
                if (CurrentCommand is not CommonCutLeadPatternSelectionCommand)
                {
                    CommonCutLeadPatternSelectionHelper.ClearSelectionGuides(this);
                }
                if (CurrentCommand is not CommonCutBySelectionCommand)
                {
                    GuideTool.RemoveGuideFromCanvas(this, CommonEnums.EShape.CommonCutGuide);
                }
            }
        }

        protected CommonCanvas()
        {
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            FileName = GetUIMessage("DEFAULT_FILE_NAME");
            MCoOrdinateSystem = new CoOrdinateHelper(this);
            MCommandHelper = new CanvasCommandHelper(this);
        }

        public int CommandTypeToIgnore()
        {
            return 0;
        }

        public virtual ICommand? GetCurrentCommand()
        {
            return null;
        }

        private void InitializeCanvas()
        {
            dataModel = new DataModel();
            SelectDefaultCommand();
            MCommandHelper = new CanvasCommandHelper(this);
        }

        private void SelectDefaultCommand()
        {
            SetCommand(CommonEnums.ECommandType.Draw);
            MCurrentShape = CommonEnums.EShape.Line;
        }

        public void SetStatusBarMessage(string empty)
        {
            Dispatcher.EnsureUIThread(() =>
            {
                if (OperationStatus != null && empty != null)
                {
                    empty = (empty == "IDLE_MODE") ? string.Empty : empty;
                    OperationStatus(empty.Trim());
                }
            });
        }

        public void SetStatusBarMessage(string firstEmpty, string secondEmpty)
        {
            secondEmpty = (secondEmpty == "IDLE_MODE") ? string.Empty : secondEmpty;
            if (this is CamCanvas camCanvas)
            {
                CamCanvas? wPFCamCanvas = camCanvas;
                if (wPFCamCanvas.RemnantShape != null || !wPFCamCanvas.RemnantShapes.IsNullOrEmpty())
                {
                    double remnantSheetArea = camCanvas.RemnantSheetArea;
                    if (remnantSheetArea != -1.0)
                    {
                        string text = string.Format(CultureInfo.CurrentCulture, "{0}: {1}%", GetStatusBarMessage("REMNANT_SHEET_AREA"), remnantSheetArea);
                        if (!string.IsNullOrEmpty(text))
                        {
                            secondEmpty = string.IsNullOrEmpty(secondEmpty.Trim()) ? text : $"{secondEmpty} | {text}";
                        }
                    }
                }
            }
            Dispatcher.EnsureUIThread(() =>
            {
                if (OperationStatus != null)
                {
                    firstEmpty = string.Empty;
                    secondEmpty = (!string.IsNullOrEmpty(firstEmpty)) ? $"{firstEmpty} : {secondEmpty}" : secondEmpty;
                    secondEmpty ??= string.Empty;
                    OperationStatus(secondEmpty.Trim());
                }
            });
        }

        public void ClearStatusBarMessage()
        {
            Dispatcher.EnsureUIThread(() =>
            {
                OperationStatus?.Invoke(string.Empty);
            });
        }

        public void SetDrawingShape(CommonEnums.EShape shape)
        {
            Focus();
            MNewDrawingObject = null;
            if (shape == CommonEnums.EShape.Polygon)
            {
                PolygonSides polygonSides = new()
                {
                    Sides = 6
                };
                PolygonSides otherPolygonSides = polygonSides;
                Other1 = otherPolygonSides.Sides;
            }
            if (shape == CommonEnums.EShape.Text)
            {
                TextString selectedObject = new();
                FrmInputDialog dialog = new()
                {
                    SelectedObject = selectedObject
                };
                _ = dialog.ShowModal();
                if (!dialog.IsOkClicked)
                {
                    SetCommand(CommonEnums.ECommandType.Select);
                    CurrentCommand = new NoneCommand();
                    return;
                }
                selectedObject = (TextString)dialog.SelectedObject;
                Other1 = selectedObject.Text;
                if (string.IsNullOrEmpty(selectedObject.Text))
                {
                    SetCommand(CommonEnums.ECommandType.Select);
                    CurrentCommand = new NoneCommand();
                    return;
                }
            }
            if (MCurrentShape != shape || MCommandType != CommonEnums.ECommandType.Draw)
            {
                MCurrentShape = shape;
                MNewDrawingObject = null;
                DataModel.RemoveSelectedObjects();
                DoInvalidate();
                SetCommand(CommonEnums.ECommandType.Draw);
            }
        }

        public void SetCommand(CommonEnums.ECommandType commandType)
        {
            Focus();
            DirectXCanvas?.HideCursorToolTip();
            LeaveBevelEdgeSelectionForType(commandType);
            if (((uint)CommandTypeToIgnore() & (uint)commandType) == (uint)commandType)
            {
                MCommandType = CommonEnums.ECommandType.None;
                HideDrawingInputControl?.Invoke();
                OnCommandChanged();
                return;
            }
            MCommandHelper?.HandleCancelMove();
            if (commandType != CommonEnums.ECommandType.Draw && commandType != CommonEnums.ECommandType.Select && commandType != CommonEnums.ECommandType.HorizontalDimension && commandType != CommonEnums.ECommandType.VerticalDimension && commandType != CommonEnums.ECommandType.DiagonalDimension && commandType != CommonEnums.ECommandType.EditNode && commandType != CommonEnums.ECommandType.AngularDimension && commandType != CommonEnums.ECommandType.DiameterDimension && commandType != CommonEnums.ECommandType.Trim && commandType != CommonEnums.ECommandType.Offset && commandType != CommonEnums.ECommandType.MeetLines && commandType != CommonEnums.ECommandType.LineToArc && commandType != CommonEnums.ECommandType.ZoomWindow && commandType != CommonEnums.ECommandType.Edit && commandType != CommonEnums.ECommandType.CorrectContours && commandType != CommonEnums.ECommandType.DrawRemnant && commandType != CommonEnums.ECommandType.DeleteLeadAndAutoGenerate && commandType != CommonEnums.ECommandType.ManualCuttingOrder && commandType != CommonEnums.ECommandType.ManualNesting && commandType != CommonEnums.ECommandType.GroupObjects && commandType != CommonEnums.ECommandType.ManualCuttingRepeatOnIdenticalParts && !HasSelection())
            {
                ShowMissingSelection();
                SetCommand(CommonEnums.ECommandType.Select);
                return;
            }
            if (commandType is CommonEnums.ECommandType.Select or CommonEnums.ECommandType.None)
            {
                if (commandType == CommonEnums.ECommandType.Select)
                {
                    ClearSnapPoint();
                }

                HideDrawingInputControl?.Invoke();
            }
            MCommandType = commandType;
            MNewDrawingObject = null;
            DoInvalidate();
            OnCommandChanged();
        }

        public void SetCommand(ICommand command)
        {
            DirectXCanvas?.HideCursorToolTip();
            LeaveBevelEdgeSelectionFor(command);
            if (!RequireSelectionFor(command))
            {
                return;
            }
            bool flag = CurrentCommand is DrawCommand;
            SetPreviousCommand(command);
            if (DataModel != null)
            {
                if (DataModel.UndoRedoBuffer.IsCommandBunchStarted)
                {
                    DataModel.UndoRedoBuffer.FlushCommandBunch();
                }
                if (this is CamCanvas)
                {
                    if (command is NoneCommand or SelectCommand)
                    {
                        DataModel.BackgroundLayer.DeleteAll();
                        DataModel.TemporaryLayer.DeleteAll();
                    }
                    if (CurrentCommand is CopyAsArrayCommand)
                    {
                        CurrentCommand.Cancel();
                    }
                }
            }
            MCommandHelper.Reset();
            ArgumentNullException.ThrowIfNull(command);
            command.CurrentCanvas = this;
            if (command.CanExecute())
            {
                suppressCommandChanged = true;
                try
                {
                    CurrentCommand = command;
                }
                finally
                {
                    suppressCommandChanged = false;
                }
                NewDrawingObject = null;
                Focus();
                ClearSnapPoint();
                MNewDrawingObject = null;
                if (this is CamCanvas camCanvas)
                {
                    camCanvas.SelectedPanel?.SetStaticSheetImage();
                }
                if (!flag || CurrentCommand is not DrawCommand)
                {
                    TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(this);
                }
                SetCursorAndImage();
                RemoveUnnecessaryInformerLayerObjects();
                OnCommandChanged();
            }
        }

        private void LeaveBevelEdgeSelectionFor(ICommand command)
        {
            if (this is CamCanvas camCanvas && command is not BevelCommand && command is not DeleteBevelCommand)
            {
                if (camCanvas.IsBevelEdgeSelectionModeOn)
                {
                    camCanvas.IsBevelEdgeSelectionModeOn = false;
                }
                CurrentBevelCamShape = null;
            }
        }

        private void LeaveBevelEdgeSelectionForType(CommonEnums.ECommandType eCommandType)
        {
            if (this is CamCanvas camCanvas && eCommandType != CommonEnums.ECommandType.Bevel && eCommandType != CommonEnums.ECommandType.DeleteBevel && camCanvas.IsBevelEdgeSelectionModeOn)
            {
                camCanvas.IsBevelEdgeSelectionModeOn = false;
            }
        }

        public void SetCurrentOperationStatus(CommandEnums.CommandStatus commandStatus)
        {
            SetStatusBarMessage(" ");
            switch (commandStatus)
            {
                case CommandEnums.CommandStatus.None:
                    SetStatusBarMessage(" ");
                    break;
                case CommandEnums.CommandStatus.MeetLinesStarted:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
                    break;
                case CommandEnums.CommandStatus.MeetLinesSelectLine1:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
                    break;
                case CommandEnums.CommandStatus.MeetLinesSelectLine2:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectSecondLine"));
                    break;
                case CommandEnums.CommandStatus.TrimExtendStarted:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
                    break;
                case CommandEnums.CommandStatus.TrimExtendSelectObjects:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
                    break;
                case CommandEnums.CommandStatus.TrimExtendSelectTrimToLine:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectTrimToLine"));
                    break;
                case CommandEnums.CommandStatus.LineToArcStarted:
                case CommandEnums.CommandStatus.LineToArcSelectObjects:
                    SetStatusBarMessage(GetUIMessage("LineToArcSelectObjects"));
                    break;
                case CommandEnums.CommandStatus.DimensionPoint1:
                    SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_FIRST_POINT"));
                    break;
                case CommandEnums.CommandStatus.DimensionPoint2:
                    if (CanvasOperationArgs2 is MeasureDimensionOperationEventArgs dimensionPoint2Args)
                    {
                        SetStatusBarMessage(string.Format(CultureInfo.CurrentCulture, GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), dimensionPoint2Args.Data.Point1));
                    }
                    break;
                case CommandEnums.CommandStatus.DimensionCalculate:
                    {
                        if (CanvasOperationArgs2 is not MeasureDimensionOperationEventArgs e2)
                        {
                            break;
                        }
                        switch (e2.Data.DimensionType)
                        {
                            case CommonEnums.DimensionType.Horizontal:
                            case CommonEnums.DimensionType.Vertical:
                            case CommonEnums.DimensionType.Align:
                                SetStatusBarMessage(string.Format(CultureInfo.CurrentCulture, GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SECOND_POINT") + ": {1}", e2.Data.Point1, e2.Data.Point2));
                                break;
                            case CommonEnums.DimensionType.Diagonal:
                                break;
                            case CommonEnums.DimensionType.Angular:
                            case CommonEnums.DimensionType.Diameter:
                            case CommonEnums.DimensionType.Radius:
                            default:
                                break;
                        }
                        break;
                    }
                case CommandEnums.CommandStatus.ManualCuttingOrder:
                    SetStatusBarMessage(GetUIMessage("ManualCuttingOrder"));
                    break;
                case CommandEnums.CommandStatus.OffsetStarted:
                case CommandEnums.CommandStatus.OffsetSelectObjects:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectObjects"));
                    break;
                case CommandEnums.CommandStatus.OffsetSelectOffsetValue:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetValue"));
                    break;
                case CommandEnums.CommandStatus.OffsetSelectOffsetSide:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetSide"));
                    break;
                case CommandEnums.CommandStatus.DrawStart:
                    switch (MCurrentShape)
                    {
                        case CommonEnums.EShape.Line:
                            SetStatusBarMessage(GetStatusBarMessage("SELECT_START_POINT"));
                            break;
                        case CommonEnums.EShape.Circle:
                        case CommonEnums.EShape.Arc:
                        case CommonEnums.EShape.Ellipse:
                        case CommonEnums.EShape.Polygon:
                            SetStatusBarMessage(GetUIMessage("Select_Center_Point"));
                            break;
                        case CommonEnums.EShape.Rectangle:
                        case CommonEnums.EShape.PolyLine:
                        case CommonEnums.EShape.Text:
                        case CommonEnums.EShape.RectangleUsingHeightWidth:
                            SetStatusBarMessage(GetUIMessage("SELECT_FIRST_POINT"));
                            break;
                        case CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                            CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                            CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                            CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                            CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                            CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                            CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                            CommonEnums.EShape.PolygonUsingInputDialog or
                            CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                            CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                            CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                            CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                            CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                            CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                            CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                        default:
                            break;
                    }
                    break;
                case CommandEnums.CommandStatus.DrawMove:
                    if (NewDrawingObject != null)
                    {
                        SetStatusBarMessage(NewDrawingObject.GetInfoAsString());
                    }
                    break;
                case CommandEnums.CommandStatus.SelectMove:
                    if (DataModel.SelectedCount == 1)
                    {
                        SetStatusBarMessage(DataModel.SelectedObjects.First().GetInfoAsString());
                    }
                    break;
                case CommandEnums.CommandStatus.DeletedShape:
                    SetStatusBarMessage(GetUIMessage("Shape_Deleted"));
                    break;
                case CommandEnums.CommandStatus.AutoToolPathGenerated:
                    SetStatusBarMessage(GetUIMessage("Autotoolpath_Generated"));
                    break;
                case CommandEnums.CommandStatus.CleardToolPath:
                    SetStatusBarMessage(GetUIMessage("Toolpath_Cleared"));
                    break;
                case CommandEnums.CommandStatus.RotateSelectReferancePoint:
                    SetStatusBarMessage(GetUIMessage("Select_Referance_Point_To_Rotate"));
                    break;
                case CommandEnums.CommandStatus.Rotate:
                    SetStatusBarMessage(GetUIMessage("Object_Rotated"));
                    break;
                case CommandEnums.CommandStatus.DrawWithInputDialog:
                    switch (CurrentShape)
                    {
                        case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or
                            CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                            CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                            CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                            CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                            CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                            CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                            CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                            CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                            CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.ErrorTool or
                            CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                            CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                            CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                            CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                            CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                            CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                        default:
                            if (NewDrawingObject != null)
                            {
                                SetStatusBarMessage(NewDrawingObject.GetInfoAsString());
                            }
                            break;
                        case CommonEnums.EShape.RectangleUsingHeightWidth:
                        case CommonEnums.EShape.LineUsingInputDialog:
                            SetStatusBarMessage(CommonFunction.GetUIMessage("Select_Start_Point"));
                            break;
                        case CommonEnums.EShape.CircleUsingInputDialog:
                        case CommonEnums.EShape.PolygonUsingInputDialog:
                        case CommonEnums.EShape.EllipseUsingInputDialog:
                            SetStatusBarMessage(CommonFunction.GetUIMessage("Select_Center_Point"));
                            break;
                    }
                    break;
                case CommandEnums.CommandStatus.SLTextDrawingStarted:
                    SetStatusBarMessage(CommonFunction.GetUIMessage("Select_Start_Point"));
                    break;
                case CommandEnums.CommandStatus.ManuallyAutotoolpathForPart:
                    SetStatusBarMessage(GetUIMessage("ManuallyAutotoolpathForPart"));
                    break;
                case CommandEnums.CommandStatus.ImportDXFMove:
                    SetStatusBarMessage(GetUIMessage("Select_Location_To_Import_DXF"));
                    break;
                case CommandEnums.CommandStatus.ChamferLinesStarted:
                    SetStatusBarMessage(GetUIMessage("ChamferLines") + " : " + GetUIMessage("SelectFirstLine"));
                    break;
                case CommandEnums.CommandStatus.ChamferLinesSelectLine1:
                    SetStatusBarMessage(GetUIMessage("ChamferLines") + " : " + GetUIMessage("SelectSecondLine"));
                    break;
                case CommandEnums.CommandStatus.ChamferLinesSelectLine2:
                    SetStatusBarMessage(GetUIMessage("ChamferLines") + " : " + GetUIMessage("OperationCompleteSuccuess"));
                    break;
                case CommandEnums.CommandStatus.StepLinesStarted:
                    SetStatusBarMessage(GetUIMessage("StepLines") + " : " + GetUIMessage("SelectFirstLine"));
                    break;
                case CommandEnums.CommandStatus.StepLinesSelectLine1:
                    SetStatusBarMessage(GetUIMessage("StepLines") + " : " + GetUIMessage("SelectSecondLine"));
                    break;
                case CommandEnums.CommandStatus.StepLinesSelectLine2:
                    SetStatusBarMessage(GetUIMessage("StepLines") + " : " + GetUIMessage("OperationCompleteSuccuess"));
                    break;
                case CommandEnums.CommandStatus.RoundCornerLinesStarted:
                    SetStatusBarMessage(GetUIMessage("RoundLines") + " : " + GetUIMessage("SelectFirstLine"));
                    break;
                case CommandEnums.CommandStatus.RoundCornerLinesSelectLine1:
                    SetStatusBarMessage(GetUIMessage("RoundLines") + " : " + GetUIMessage("SelectSecondLine"));
                    break;
                case CommandEnums.CommandStatus.RoundCornerLinesSelectLine2:
                    SetStatusBarMessage(GetUIMessage("RoundLines") + " : " + GetUIMessage("OperationCompleteSuccuess"));
                    break;
                case CommandEnums.CommandStatus.ShapeDimensionStartSelect:
                    SetStatusBarMessage(GetUIMessage("SELECT_SHAPE"));
                    break;
                case CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManuallySelectShape1:
                    SetStatusBarMessage(CommonFunction.GetUIMessage("SELECT_FIRST_SHAPE"));
                    break;
                case CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManuallySelectShape2:
                    SetStatusBarMessage(CommonFunction.GetUIMessage("SELECT_SECOND_SHAPE"));
                    break;
                case CommandEnums.CommandStatus.SelectShapeToEditProperty:
                    SetStatusBarMessage(GetUIMessage("SELECT_SHAPE_TO_EDIT_PROPERTY"));
                    break;
                case CommandEnums.CommandStatus.OperationFailed:
                    SetStatusBarMessage(GetUIMessage("OPERATION_FAILED"));
                    break;
                case CommandEnums.CommandStatus.ExtendSpecifyCuttingEdges:
                    SetStatusBarMessage(GetUIMessage("ExtendSpecifyCuttingEdges"));
                    break;
                case CommandEnums.CommandStatus.ExtendSpecifySegmentToExtend:
                    SetStatusBarMessage(GetUIMessage("ExtendSpecifySegmentToExtend"));
                    break;
                case CommandEnums.CommandStatus.TrimSpecifyCuttingEdges:
                    SetStatusBarMessage(GetUIMessage("TrimSpecifyCuttingEdges"));
                    break;
                case CommandEnums.CommandStatus.TrimSpecifySegmentToTrim:
                    SetStatusBarMessage(GetUIMessage("TrimSpecifySegmentToTrim"));
                    break;
                case CommandEnums.CommandStatus.CommonCutEdgeSelect:
                    SetStatusBarMessage(GetUIMessage("SELECT_EDGE_TO_START"));
                    break;
                case CommandEnums.CommandStatus.CommonCutEdgeSelected:
                    SetStatusBarMessage(GetUIMessage("COMMONCUT_STARTED"));
                    break;
                case CommandEnums.CommandStatus.CopyAsArrayCadInit:
                    SetStatusBarMessage(GetUIMessage("SELECT_REFERENCE_POINT"));
                    break;
                case CommandEnums.CommandStatus.ScaleStarted:
                    SetStatusBarMessage(GetUIMessage("SELECT_REFERENCE_POINT"));
                    break;
                case CommandEnums.CommandStatus.SelectObject1:
                    SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_FIRST_OBJECT"));
                    break;
                case CommandEnums.CommandStatus.SelectObject2:
                    SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_SECOND_OBJECT"));
                    break;
                case CommandEnums.CommandStatus.SelectObject:
                    SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_OBJECT"));
                    break;
                case CommandEnums.CommandStatus.RotateCadInit:
                    SetStatusBarMessage(GetUIMessage("SELECT_REFERENCE_POINT"));
                    break;
                case CommandEnums.CommandStatus.RotateCadInited:
                    {
                        if (CanvasOperationArgs2 is not RotateCadOperationEventArgs e)
                        {
                            break;
                        }
                        SetStatusBarMessage(GetUIMessage("REFERENCE_POINT") + " = " + e.Data.ReferencePoint.X.RoundToThreePrecision() + " : " + e.Data.ReferencePoint.Y.RoundToThreePrecision() + " | " + GetUIMessage("ROTATION_ANGLE") + ": " + e.Data.RotationAngle);
                        break;
                    }
                case CommandEnums.CommandStatus.Select:
                case CommandEnums.CommandStatus.CopyStart:
                case CommandEnums.CommandStatus.CopyMove:
                case CommandEnums.CommandStatus.CopyEnd:
                case CommandEnums.CommandStatus.MoveStart:
                case CommandEnums.CommandStatus.Moving:
                case CommandEnums.CommandStatus.MoveEnd:
                case CommandEnums.CommandStatus.TrimCompleted:
                case CommandEnums.CommandStatus.LineToArcSelectionDone:
                case CommandEnums.CommandStatus.DimensionReset:
                case CommandEnums.CommandStatus.DeleteLeadsAndAutoGenerate:
                case CommandEnums.CommandStatus.CopyAsArrayStart:
                case CommandEnums.CommandStatus.CopyAsArrayMove:
                case CommandEnums.CommandStatus.CopyAsArrayEnd:
                case CommandEnums.CommandStatus.OffsetSelectionDone:
                case CommandEnums.CommandStatus.DrawEnd:
                case CommandEnums.CommandStatus.SelectStart:
                case CommandEnums.CommandStatus.SelectEnd:
                case CommandEnums.CommandStatus.MoveLeadInLeadOut:
                case CommandEnums.CommandStatus.RotateCamShape:
                case CommandEnums.CommandStatus.DrawRemnant:
                case CommandEnums.CommandStatus.ImportDXFStart:
                case CommandEnums.CommandStatus.ImportDXFEnd:
                case CommandEnums.CommandStatus.ModifyLeadCommandStartSelection:
                case CommandEnums.CommandStatus.ModifyLeadCommandStartEdit:
                case CommandEnums.CommandStatus.ModifyLeadCommandEndEdit:
                case CommandEnums.CommandStatus.CorrectContourCountContourAndNodes:
                case CommandEnums.CommandStatus.CorrectContourDoCorrection:
                case CommandEnums.CommandStatus.CopyAsArrayCadInited:
                case CommandEnums.CommandStatus.ScaleEnded:
                case CommandEnums.CommandStatus.MirrorCadInit:
                case CommandEnums.CommandStatus.MirrorCadInited:
                    break;
                default:
                    break;
            }
        }

        public void SetCurrentOperationStatus(CommonEnums.EOperationStatus operationStatus)
        {
            CurrentOperationStatus = operationStatus;
            SetStatusBarMessage(" ");
            switch (operationStatus)
            {
                case CommonEnums.EOperationStatus.None:
                    SetStatusBarMessage(" ");
                    break;
                case CommonEnums.EOperationStatus.TrimExtendStarted:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
                    break;
                case CommonEnums.EOperationStatus.TrimExtendSelectObjects:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
                    break;
                case CommonEnums.EOperationStatus.TrimExtendSelectTrimToLine:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectTrimToLine"));
                    break;
                case CommonEnums.EOperationStatus.OffsetStarted:
                case CommonEnums.EOperationStatus.OffsetSelectObjects:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectObjects"));
                    break;
                case CommonEnums.EOperationStatus.OffsetSelectOffsetValue:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetValue"));
                    break;
                case CommonEnums.EOperationStatus.OffsetSelectOffsetSide:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetSide"));
                    break;
                case CommonEnums.EOperationStatus.MeetLinesStarted:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
                    break;
                case CommonEnums.EOperationStatus.MeetLinesSelectLine1:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
                    break;
                case CommonEnums.EOperationStatus.MeetLinesSelectLine2:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectSecondLine"));
                    break;
                case CommonEnums.EOperationStatus.LineToArcStarted:
                case CommonEnums.EOperationStatus.LineToArcSelectObjects:
                    SetStatusBarMessage(GetUIMessage("LineToArcSelectObjects"));
                    break;
                case CommonEnums.EOperationStatus.ZoomStarted:
                    SetStatusBarMessage(GetUIMessage("ZoomStarted"));
                    break;
                case CommonEnums.EOperationStatus.OffsetShapeStarted:
                case CommonEnums.EOperationStatus.OffsetShapeSelectObjects:
                    SetStatusBarMessage(GetUIMessage("OffsetShapeSelectObjects"));
                    break;
                case CommonEnums.EOperationStatus.OffsetShapeSelectOffsetSide:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetSide"));
                    break;
                case CommonEnums.EOperationStatus.OffsetShapeSelectOffsetValue:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetValue"));
                    break;
                case CommonEnums.EOperationStatus.CorrectContoursStarted:
                    ContinueCanvasOperation();
                    break;
                case CommonEnums.EOperationStatus.CorrectContoursSelectObjects:
                    SetStatusBarMessage(GetUIMessage("CorrectContoursSelectObjects"));
                    break;
                case CommonEnums.EOperationStatus.DeleteLeadsAndAutoGenerate:
                    SetStatusBarMessage(GetUIMessage("DeleteLeadInAndAutoGenerate"));
                    break;
                case CommonEnums.EOperationStatus.ManualCuttingOrder:
                    SetStatusBarMessage(GetUIMessage("ManualCuttingOrder"));
                    break;
                case CommonEnums.EOperationStatus.DimensionPoint1:
                    SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_FIRST_POINT"));
                    break;
                case CommonEnums.EOperationStatus.DimensionPoint2:
                    if (CanvasOperationArgs2 is MeasureDimensionOperationEventArgs dimensionPoint2Args)
                    {
                        SetStatusBarMessage(string.Format(CultureInfo.CurrentCulture, GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), dimensionPoint2Args.Data.Point1));
                    }
                    break;
                case CommonEnums.EOperationStatus.DimensionCalculate:
                    {
                        if (CanvasOperationArgs2 is not MeasureDimensionOperationEventArgs e)
                        {
                            break;
                        }
                        SetStatusBarMessage(string.Format(CultureInfo.CurrentCulture, GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SECOND_POINT") + ": {1}", e.Data.Point1, e.Data.Point2));
                        break;
                    }
                case CommonEnums.EOperationStatus.Select:
                case CommonEnums.EOperationStatus.Pan:
                case CommonEnums.EOperationStatus.Move:
                case CommonEnums.EOperationStatus.Draw:
                case CommonEnums.EOperationStatus.Edit:
                case CommonEnums.EOperationStatus.EditNode:
                case CommonEnums.EOperationStatus.Copy:
                case CommonEnums.EOperationStatus.Rotate:
                case CommonEnums.EOperationStatus.Scale:
                case (CommonEnums.EOperationStatus)10:
                case (CommonEnums.EOperationStatus)11:
                case (CommonEnums.EOperationStatus)12:
                case (CommonEnums.EOperationStatus)13:
                case (CommonEnums.EOperationStatus)14:
                case (CommonEnums.EOperationStatus)15:
                case (CommonEnums.EOperationStatus)16:
                case (CommonEnums.EOperationStatus)17:
                case (CommonEnums.EOperationStatus)18:
                case (CommonEnums.EOperationStatus)19:
                case (CommonEnums.EOperationStatus)20:
                case CommonEnums.EOperationStatus.TrimCompleted:
                case (CommonEnums.EOperationStatus)26:
                case (CommonEnums.EOperationStatus)27:
                case (CommonEnums.EOperationStatus)28:
                case (CommonEnums.EOperationStatus)29:
                case (CommonEnums.EOperationStatus)30:
                case CommonEnums.EOperationStatus.OffsetSelectionDone:
                case CommonEnums.EOperationStatus.LineToArcSelectionDone:
                case CommonEnums.EOperationStatus.OffsetShapeSelectionDone:
                case (CommonEnums.EOperationStatus)47:
                case (CommonEnums.EOperationStatus)48:
                case (CommonEnums.EOperationStatus)49:
                case (CommonEnums.EOperationStatus)50:
                case CommonEnums.EOperationStatus.CorrectContoursSelectionDone:
                case CommonEnums.EOperationStatus.RotateCAMShape:
                case CommonEnums.EOperationStatus.MoveLeadInLeadOut:
                case CommonEnums.EOperationStatus.DrawRemnant:
                    break;
                case CommonEnums.EOperationStatus.SelectObject1:
                case CommonEnums.EOperationStatus.SelectObject2:
                default:
                    break;
            }
        }

        private void ContinueCanvasOperation()
        {
            switch (CurrentOperationStatus)
            {
                case CommonEnums.EOperationStatus.CorrectContoursStarted:
                    {
                        CorrectContoursOperationEventArgs e2 = new();
                        CanvasOperationArgs2 = e2;
                        CorrectContoursOperationData data = AskCorrectContoursOptions(0.01);
                        e2.Data = data;
                        SetCurrentOperationStatus(CommonEnums.EOperationStatus.CorrectContoursSelectObjects);
                        DoInvalidate();
                        break;
                    }
                case CommonEnums.EOperationStatus.CorrectContoursSelectObjects:
                    SetCurrentOperationStatus(CommonEnums.EOperationStatus.CorrectContoursSelectObjects);
                    break;
                case CommonEnums.EOperationStatus.CorrectContoursSelectionDone:
                    if (CanvasOperationArgs2 is CorrectContoursOperationEventArgs e)
                    {
                        RunCorrectContours(e.Data.CorrectionTolerance, [.. DataModel.SelectedObjects], isSilent: true);
                        DataModel.RemoveSelectedObjects();
                        SetCurrentOperationStatus(CommonEnums.EOperationStatus.None);
                        SetCommand(CommonEnums.ECommandType.Select);
                        DoInvalidate();
                    }
                    break;
                case CommonEnums.EOperationStatus.None or CommonEnums.EOperationStatus.Select or
                    CommonEnums.EOperationStatus.Pan or CommonEnums.EOperationStatus.Move or
                    CommonEnums.EOperationStatus.Draw or CommonEnums.EOperationStatus.Edit or
                    CommonEnums.EOperationStatus.EditNode or CommonEnums.EOperationStatus.Copy or
                    CommonEnums.EOperationStatus.Rotate or CommonEnums.EOperationStatus.Scale or
                    CommonEnums.EOperationStatus.TrimExtendStarted or
                    CommonEnums.EOperationStatus.TrimExtendSelectObjects or
                    CommonEnums.EOperationStatus.TrimExtendSelectTrimToLine or
                    CommonEnums.EOperationStatus.TrimCompleted or CommonEnums.EOperationStatus.OffsetStarted or
                    CommonEnums.EOperationStatus.OffsetSelectObjects or
                    CommonEnums.EOperationStatus.OffsetSelectOffsetValue or
                    CommonEnums.EOperationStatus.OffsetSelectOffsetSide or
                    CommonEnums.EOperationStatus.OffsetSelectionDone or
                    CommonEnums.EOperationStatus.MeetLinesStarted or
                    CommonEnums.EOperationStatus.MeetLinesSelectLine1 or
                    CommonEnums.EOperationStatus.MeetLinesSelectLine2 or
                    CommonEnums.EOperationStatus.LineToArcStarted or
                    CommonEnums.EOperationStatus.LineToArcSelectObjects or
                    CommonEnums.EOperationStatus.LineToArcSelectionDone or CommonEnums.EOperationStatus.ZoomStarted or
                    CommonEnums.EOperationStatus.OffsetShapeStarted or
                    CommonEnums.EOperationStatus.OffsetShapeSelectObjects or
                    CommonEnums.EOperationStatus.OffsetShapeSelectOffsetSide or
                    CommonEnums.EOperationStatus.OffsetShapeSelectOffsetValue or
                    CommonEnums.EOperationStatus.OffsetShapeSelectionDone or
                    CommonEnums.EOperationStatus.DeleteLeadsAndAutoGenerate or
                    CommonEnums.EOperationStatus.RotateCAMShape or CommonEnums.EOperationStatus.ManualCuttingOrder or
                    CommonEnums.EOperationStatus.MoveLeadInLeadOut or CommonEnums.EOperationStatus.DrawRemnant or
                    CommonEnums.EOperationStatus.DimensionPoint1 or CommonEnums.EOperationStatus.DimensionPoint2 or
                    CommonEnums.EOperationStatus.DimensionCalculate or CommonEnums.EOperationStatus.SelectObject1 or
                    CommonEnums.EOperationStatus.SelectObject2:
                default:
                    break;
            }
        }

        private static CorrectContoursOperationData AskCorrectContoursOptions(double correctionTolerance)
        {
            CorrectContoursOperationData correctContoursOperationData = new()
            {
                CorrectionTolerance = correctionTolerance
            };
            CorrectContoursOperationData? dialogInput = DialogHelper.GetDialogInput(correctContoursOperationData);
            CorrectContoursOperationData? otherCorrectContoursOperationData = dialogInput;
            if (otherCorrectContoursOperationData == null)
            {
                CorrectContoursOperationData secondCorrectContoursOperationData = new()
                {
                    CorrectionTolerance = correctionTolerance
                };
                otherCorrectContoursOperationData = secondCorrectContoursOperationData;
            }
            return otherCorrectContoursOperationData;
        }

        private static List<ObjectForCorrectContour> FindContourGaps(IEnumerable<IDrawObject> drawObjects, double correctionTolerance)
        {
            List<ObjectForCorrectContour> list = [];
            List<ObjectForCorrectContour> objectForCorrectContours = [.. from drawObject in drawObjects
                                                   where !drawObject.IsCloseShape
                                                   select new ObjectForCorrectContour
                                                   {
                                                       Shape = drawObject,
                                                       StartPoint = drawObject.ShapeParam.Points[0],
                                                       EndPoint = drawObject.ShapeParam.Points[^1]
                                                   }];
            int num = objectForCorrectContours.Count - 1;
            for (int index = 0; index <= num; index++)
            {
                bool flag = false;
                for (int candidateIndex = 0; candidateIndex <= num; candidateIndex++)
                {
                    if (index != candidateIndex && (UnitPoint.IsConnected(objectForCorrectContours[index].StartPoint, objectForCorrectContours[candidateIndex].StartPoint, correctionTolerance) || UnitPoint.IsConnected(objectForCorrectContours[index].StartPoint, objectForCorrectContours[candidateIndex].EndPoint, correctionTolerance)))
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    ObjectForCorrectContour objectForCorrectContour = objectForCorrectContours[index];
                    ObjectForCorrectContour secondObjectForCorrectContour = new()
                    {
                        Shape = objectForCorrectContour.Shape,
                        StartPoint = objectForCorrectContour.StartPoint,
                        EndPoint = objectForCorrectContour.EndPoint,
                        ChangeStartPoint = true,
                        Point = objectForCorrectContour.StartPoint
                    };
                    ObjectForCorrectContour item = secondObjectForCorrectContour;
                    list.Add(item);
                }
            }
            for (int reverseIndex = num; reverseIndex >= 0; reverseIndex--)
            {
                bool flag = false;
                int scanIndex = num;
                while (scanIndex >= 0)
                {
                    if (reverseIndex == scanIndex || (!UnitPoint.IsConnected(objectForCorrectContours[reverseIndex].EndPoint, objectForCorrectContours[scanIndex].StartPoint, correctionTolerance) && !UnitPoint.IsConnected(objectForCorrectContours[reverseIndex].EndPoint, objectForCorrectContours[scanIndex].EndPoint, correctionTolerance)))
                    {
                        scanIndex--;
                        continue;
                    }
                    flag = true;
                    break;
                }
                if (!flag)
                {
                    ObjectForCorrectContour thirdObjectForCorrectContour = objectForCorrectContours[reverseIndex];
                    ObjectForCorrectContour fourthObjectForCorrectContour = new()
                    {
                        Shape = thirdObjectForCorrectContour.Shape,
                        StartPoint = thirdObjectForCorrectContour.StartPoint,
                        EndPoint = thirdObjectForCorrectContour.EndPoint,
                        ChangeStartPoint = false,
                        Point = thirdObjectForCorrectContour.EndPoint
                    };
                    ObjectForCorrectContour otherObjectForCorrectContour = fourthObjectForCorrectContour;
                    list.Add(otherObjectForCorrectContour);
                }
            }
            return list;
        }

        public void RunCorrectContours(double correctionTolerance, IReadOnlyList<IDrawObject> drawObjects, bool isSilent)
        {
            List<ObjectForCorrectContour> list = FindContourGaps(drawObjects, 0.5);
            List<MeetShapesPair> meetShapesPairs = [];
            Dictionary<int, int> dictionary = [];
            int num = 0;
            while (true)
            {
                if (num < list.Count)
                {
                    if (dictionary.TryAdd(num, num))
                    {
                        ObjectForCorrectContour objectForCorrectContour = list[num];
                        double minValue = double.MinValue;
                        int gapIndex = -1;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (num == i || dictionary.ContainsKey(i))
                            {
                                continue;
                            }
                            ObjectForCorrectContour otherObjectForCorrectContour = list[i];
                            if (UnitPoint.IsConnected(objectForCorrectContour.Point, otherObjectForCorrectContour.Point, correctionTolerance))
                            {
                                double distance = PointHelper.Distance(objectForCorrectContour.Point, otherObjectForCorrectContour.Point);
                                if (double.MinValue == minValue || distance < minValue)
                                {
                                    gapIndex = i;
                                    minValue = distance;
                                }
                            }
                        }
                        if (gapIndex == -1)
                        {
                            break;
                        }
                        MeetShapesPair meetShapesPair = new()
                        {
                            First = objectForCorrectContour,
                            Second = list[gapIndex]
                        };
                        MeetShapesPair item = meetShapesPair;
                        meetShapesPairs.Add(item);
                        dictionary.Add(gapIndex, gapIndex);
                    }
                    num++;
                    continue;
                }
                if (meetShapesPairs.Count == 0 && list.Count != 0)
                {
                    _ = Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    return;
                }
                bool flag = false;
                foreach (MeetShapesPair otherMeetShapesPair in meetShapesPairs)
                {
                    if (!TryCloseGap(otherMeetShapesPair.First, otherMeetShapesPair.Second))
                    {
                        flag = true;
                    }
                }
                meetShapesPairs.Clear();
                dictionary.Clear();
                list.Clear();
                if (flag)
                {
                    _ = Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
                else if (isSilent)
                {
                    CheckClosedShape();
                }
                return;
            }
            _ = Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private static bool TryCloseGap(ObjectForCorrectContour firstObjectForCorrectContour, ObjectForCorrectContour secondObjectForCorrectContour)
        {
            return firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Line && secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Line
                ? CloseLineLineGap(firstObjectForCorrectContour, secondObjectForCorrectContour)
                : firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.PolyLine && secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.PolyLine
                ? ClosePolyLinePolyLineGap(firstObjectForCorrectContour, secondObjectForCorrectContour)
                : firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Line && secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.PolyLine
                ? CloseLinePolyLineGap(firstObjectForCorrectContour, secondObjectForCorrectContour)
                : secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Line && firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.PolyLine
                ? CloseLinePolyLineGap(secondObjectForCorrectContour, firstObjectForCorrectContour)
                : firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Line && secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Arc
                ? CloseLineArcGap(firstObjectForCorrectContour, secondObjectForCorrectContour)
                : firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Arc && secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Line
                ? CloseLineArcGap(secondObjectForCorrectContour, firstObjectForCorrectContour)
                : firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.PolyLine && secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Arc
                ? ClosePolyLineArcGap(firstObjectForCorrectContour, secondObjectForCorrectContour)
                : firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Arc && secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.PolyLine
                ? ClosePolyLineArcGap(secondObjectForCorrectContour, firstObjectForCorrectContour)
                : firstObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Arc && secondObjectForCorrectContour.Shape.ObjectType == CommonEnums.EShape.Arc && CloseArcArcGap(firstObjectForCorrectContour, secondObjectForCorrectContour);
        }

        private static bool CloseArcArcGap(ObjectForCorrectContour firstObjectForCorrectContour, ObjectForCorrectContour secondObjectForCorrectContour)
        {
            if (firstObjectForCorrectContour.Shape.ShapeParam is not ArcParameter arcParameter
                || secondObjectForCorrectContour.Shape.ShapeParam is not ArcParameter otherArcParameter)
            {
                return false;
            }
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.CircleCirlceIntersection(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, otherArcParameter.CenterPoint.X, otherArcParameter.CenterPoint.Y, otherArcParameter.Radius, ref intersectionX, ref intersectionY, ref secondX, ref secondY);
            if (num == 1)
            {
                UnitPoint unitPoint = new(intersectionX, intersectionY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (!unitPoint.IsEmpty && !secondUnitPoint.IsEmpty)
                {
                    UnitPoint firstUnitPoint = firstObjectForCorrectContour.ChangeStartPoint ? firstObjectForCorrectContour.StartPoint : firstObjectForCorrectContour.EndPoint;
                    double distanceToFirst = PointHelper.Distance(firstUnitPoint, unitPoint);
                    double distanceToSecond = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
                    firstUnitPoint = (distanceToFirst < distanceToSecond) ? unitPoint : secondUnitPoint;
                    if (firstObjectForCorrectContour.ChangeStartPoint)
                    {
                        arcParameter.StartPoint = firstUnitPoint;
                    }
                    else
                    {
                        arcParameter.EndPoint = firstUnitPoint;
                    }
                    arcParameter.UpdatePointFromRAndPoints();
                    if (secondObjectForCorrectContour.ChangeStartPoint)
                    {
                        otherArcParameter.StartPoint = firstUnitPoint;
                    }
                    else
                    {
                        otherArcParameter.EndPoint = firstUnitPoint;
                    }
                    otherArcParameter.UpdatePointFromRAndPoints();
                    return true;
                }
                return false;
            }
            return false;
        }

        private static bool CloseLineArcGap(ObjectForCorrectContour firstObjectForCorrectContour, ObjectForCorrectContour secondObjectForCorrectContour)
        {
            if (firstObjectForCorrectContour.Shape.ShapeParam is not LineParameter lineParameter
                || secondObjectForCorrectContour.Shape.ShapeParam is not ArcParameter arcParameter)
            {
                return false;
            }
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY))
            {
                case 0:
                    return false;
                case 1:
                    if (firstObjectForCorrectContour.ChangeStartPoint)
                    {
                        lineParameter.StartPoint = new UnitPoint(firstX, firstY);
                    }
                    else
                    {
                        lineParameter.EndPoint = new UnitPoint(firstX, firstY);
                    }
                    if (secondObjectForCorrectContour.ChangeStartPoint)
                    {
                        arcParameter.StartPoint = new UnitPoint(firstX, firstY);
                    }
                    else
                    {
                        arcParameter.EndPoint = new UnitPoint(firstX, firstY);
                    }
                    arcParameter.UpdatePointFromRAndPoints();
                    break;
                case 2:
                    {
                        UnitPoint secondUnitPoint = firstObjectForCorrectContour.ChangeStartPoint ? firstObjectForCorrectContour.StartPoint : firstObjectForCorrectContour.EndPoint;
                        UnitPoint unitPoint = new(firstX, firstY);
                        UnitPoint firstUnitPoint = new(secondX, secondY);
                        double num = PointHelper.Distance(unitPoint, secondUnitPoint);
                        double distance = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
                        secondUnitPoint = (num < distance) ? unitPoint : firstUnitPoint;
                        if (firstObjectForCorrectContour.ChangeStartPoint)
                        {
                            lineParameter.StartPoint = secondUnitPoint;
                        }
                        else
                        {
                            lineParameter.EndPoint = secondUnitPoint;
                        }
                        if (secondObjectForCorrectContour.ChangeStartPoint)
                        {
                            arcParameter.StartPoint = secondUnitPoint;
                        }
                        else
                        {
                            arcParameter.EndPoint = secondUnitPoint;
                        }
                        arcParameter.UpdatePointFromRAndPoints();
                        break;
                    }
                default:
                    break;
            }
            return true;
        }

        private static bool ClosePolyLineArcGap(ObjectForCorrectContour firstObjectForCorrectContour, ObjectForCorrectContour secondObjectForCorrectContour)
        {
            if (firstObjectForCorrectContour.Shape.ShapeParam is not PolyLineParameter polyLineParameter
                || secondObjectForCorrectContour.Shape.ShapeParam is not ArcParameter arcParameter
                || polyLineParameter.Points.Length < 2)
            {
                return false;
            }
            UnitPoint[] points = polyLineParameter.Points;
            LineParameter lineParameter = firstObjectForCorrectContour.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[1], polyLineParameter.Points[0]) : new LineParameter(polyLineParameter.Points[^2], polyLineParameter.Points[^1]);
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY))
            {
                case 0:
                    return false;
                case 1:
                    if (firstObjectForCorrectContour.ChangeStartPoint)
                    {
                        ref UnitPoint reference = ref points[0];
                        reference = new UnitPoint(firstX, firstY);
                    }
                    else
                    {
                        ref UnitPoint otherReference = ref points[^1];
                        otherReference = new UnitPoint(firstX, firstY);
                    }
                    polyLineParameter.Points = points;
                    if (secondObjectForCorrectContour.ChangeStartPoint)
                    {
                        arcParameter.StartPoint = new UnitPoint(firstX, firstY);
                    }
                    else
                    {
                        arcParameter.EndPoint = new UnitPoint(firstX, firstY);
                    }
                    arcParameter.UpdatePointFromRAndPoints();
                    break;
                case 2:
                    {
                        UnitPoint secondUnitPoint = firstObjectForCorrectContour.ChangeStartPoint ? lineParameter.StartPoint : lineParameter.EndPoint;
                        UnitPoint unitPoint = new(firstX, firstY);
                        UnitPoint firstUnitPoint = new(secondX, secondY);
                        double num = PointHelper.Distance(unitPoint, secondUnitPoint);
                        double distance = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
                        secondUnitPoint = (num < distance) ? unitPoint : firstUnitPoint;
                        if (firstObjectForCorrectContour.ChangeStartPoint)
                        {
                            points[0] = secondUnitPoint;
                        }
                        else
                        {
                            points[^1] = secondUnitPoint;
                        }
                        polyLineParameter.Points = points;
                        if (secondObjectForCorrectContour.ChangeStartPoint)
                        {
                            arcParameter.StartPoint = secondUnitPoint;
                        }
                        else
                        {
                            arcParameter.EndPoint = secondUnitPoint;
                        }
                        arcParameter.UpdatePointFromRAndPoints();
                        break;
                    }
                default:
                    break;
            }
            return true;
        }

        private static bool CloseLineLineGap(ObjectForCorrectContour firstObjectForCorrectContour, ObjectForCorrectContour secondObjectForCorrectContour)
        {
            if (firstObjectForCorrectContour.Shape.ShapeParam is not LineParameter lineParameter
                || secondObjectForCorrectContour.Shape.ShapeParam is not LineParameter otherLineParameter)
            {
                return false;
            }
            LineParameter thirdLineParameter = firstObjectForCorrectContour.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter fourthLineParameter = secondObjectForCorrectContour.ChangeStartPoint ? new LineParameter(otherLineParameter.EndPoint, otherLineParameter.StartPoint) : new LineParameter(otherLineParameter.StartPoint, otherLineParameter.EndPoint);
            UnitPoint unitPoint = new(thirdLineParameter.StartPoint);
            UnitPoint endPoint = new(thirdLineParameter.EndPoint);
            UnitPoint otherUnitPoint = new(fourthLineParameter.StartPoint);
            UnitPoint thirdUnitPoint = new(fourthLineParameter.EndPoint);
            UnitPoint intersectionPoint = LineHelper.LinesIntersectPoint(unitPoint, endPoint, otherUnitPoint, thirdUnitPoint);
            if (intersectionPoint == UnitPoint.Empty)
            {
                UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(unitPoint, endPoint, otherUnitPoint, thirdUnitPoint, requireOnFirst: true, requireOnSecond: true);
                if (apparentIntersectPoint == UnitPoint.Empty)
                {
                    return false;
                }
                thirdLineParameter.ExtendLineToPoint(apparentIntersectPoint, extendToStartPoint: false);
                fourthLineParameter.ExtendLineToPoint(apparentIntersectPoint, extendToStartPoint: false);
            }
            else
            {
                thirdLineParameter.AdjustEndPointsToInsterSection(intersectionPoint, extendToStartPoint: false);
                fourthLineParameter.AdjustEndPointsToInsterSection(intersectionPoint, extendToStartPoint: false);
            }
            if (firstObjectForCorrectContour.ChangeStartPoint)
            {
                lineParameter.StartPoint = thirdLineParameter.EndPoint;
            }
            else
            {
                lineParameter.EndPoint = thirdLineParameter.EndPoint;
            }
            if (secondObjectForCorrectContour.ChangeStartPoint)
            {
                otherLineParameter.StartPoint = fourthLineParameter.EndPoint;
            }
            else
            {
                otherLineParameter.EndPoint = fourthLineParameter.EndPoint;
            }
            return true;
        }

        private static bool ClosePolyLinePolyLineGap(ObjectForCorrectContour firstObjectForCorrectContour, ObjectForCorrectContour secondObjectForCorrectContour)
        {
            if (firstObjectForCorrectContour.Shape.ShapeParam is not PolyLineParameter polyLineParameter
                || secondObjectForCorrectContour.Shape.ShapeParam is not PolyLineParameter otherPolyLineParameter
                || polyLineParameter.Points.Length < 2
                || otherPolyLineParameter.Points.Length < 2)
            {
                return false;
            }
            LineParameter lineParameter = firstObjectForCorrectContour.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[^1], polyLineParameter.Points[^2]);
            LineParameter otherLineParameter = secondObjectForCorrectContour.ChangeStartPoint ? new LineParameter(otherPolyLineParameter.Points[0], otherPolyLineParameter.Points[1]) : new LineParameter(otherPolyLineParameter.Points[^1], otherPolyLineParameter.Points[^2]);
            LineParameter thirdLineParameter = firstObjectForCorrectContour.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter fourthLineParameter = secondObjectForCorrectContour.ChangeStartPoint ? new LineParameter(otherLineParameter.EndPoint, otherLineParameter.StartPoint) : new LineParameter(otherLineParameter.StartPoint, otherLineParameter.EndPoint);
            UnitPoint unitPoint = new(thirdLineParameter.StartPoint);
            UnitPoint endPoint = new(thirdLineParameter.EndPoint);
            UnitPoint otherUnitPoint = new(fourthLineParameter.StartPoint);
            UnitPoint thirdUnitPoint = new(fourthLineParameter.EndPoint);
            UnitPoint intersectionPoint = LineHelper.LinesIntersectPoint(unitPoint, endPoint, otherUnitPoint, thirdUnitPoint);
            if (intersectionPoint == UnitPoint.Empty)
            {
                UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(unitPoint, endPoint, otherUnitPoint, thirdUnitPoint, requireOnFirst: true, requireOnSecond: true);
                if (apparentIntersectPoint == UnitPoint.Empty)
                {
                    return false;
                }
                thirdLineParameter.ExtendLineToPoint(apparentIntersectPoint, extendToStartPoint: false);
                fourthLineParameter.ExtendLineToPoint(apparentIntersectPoint, extendToStartPoint: false);
            }
            else
            {
                thirdLineParameter.AdjustEndPointsToInsterSection(intersectionPoint, extendToStartPoint: false);
                fourthLineParameter.AdjustEndPointsToInsterSection(intersectionPoint, extendToStartPoint: false);
            }
            UnitPoint[] points = polyLineParameter.Points;
            if (firstObjectForCorrectContour.ChangeStartPoint)
            {
                ref UnitPoint reference = ref points[0];
                reference = thirdLineParameter.EndPoint;
            }
            else
            {
                ref UnitPoint otherReference = ref points[^1];
                otherReference = thirdLineParameter.EndPoint;
            }
            polyLineParameter.Points = points;
            UnitPoint[] otherPoints = otherPolyLineParameter.Points;
            if (secondObjectForCorrectContour.ChangeStartPoint)
            {
                ref UnitPoint secondReference = ref otherPoints[0];
                secondReference = fourthLineParameter.EndPoint;
            }
            else
            {
                ref UnitPoint thirdReference = ref otherPoints[^1];
                thirdReference = fourthLineParameter.EndPoint;
            }
            otherPolyLineParameter.Points = otherPoints;
            return true;
        }

        private static bool CloseLinePolyLineGap(ObjectForCorrectContour firstObjectForCorrectContour, ObjectForCorrectContour secondObjectForCorrectContour)
        {
            if (firstObjectForCorrectContour.Shape.ShapeParam is not LineParameter lineParameter
                || secondObjectForCorrectContour.Shape.ShapeParam is not PolyLineParameter polyLineParameter
                || polyLineParameter.Points.Length < 2)
            {
                return false;
            }
            LineParameter otherLineParameter = secondObjectForCorrectContour.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[^1], polyLineParameter.Points[^2]);
            LineParameter thirdLineParameter = firstObjectForCorrectContour.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter fourthLineParameter = secondObjectForCorrectContour.ChangeStartPoint ? new LineParameter(otherLineParameter.EndPoint, otherLineParameter.StartPoint) : new LineParameter(otherLineParameter.StartPoint, otherLineParameter.EndPoint);
            UnitPoint unitPoint = new(thirdLineParameter.StartPoint);
            UnitPoint endPoint = new(thirdLineParameter.EndPoint);
            UnitPoint otherUnitPoint = new(fourthLineParameter.StartPoint);
            UnitPoint thirdUnitPoint = new(fourthLineParameter.EndPoint);
            UnitPoint intersectionPoint = LineHelper.LinesIntersectPoint(unitPoint, endPoint, otherUnitPoint, thirdUnitPoint);
            if (intersectionPoint == UnitPoint.Empty)
            {
                UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(unitPoint, endPoint, otherUnitPoint, thirdUnitPoint, requireOnFirst: true, requireOnSecond: true);
                if (apparentIntersectPoint == UnitPoint.Empty)
                {
                    return false;
                }
                thirdLineParameter.ExtendLineToPoint(apparentIntersectPoint, extendToStartPoint: false);
                fourthLineParameter.ExtendLineToPoint(apparentIntersectPoint, extendToStartPoint: false);
            }
            else
            {
                thirdLineParameter.AdjustEndPointsToInsterSection(intersectionPoint, extendToStartPoint: false);
                fourthLineParameter.AdjustEndPointsToInsterSection(intersectionPoint, extendToStartPoint: false);
            }
            if (firstObjectForCorrectContour.ChangeStartPoint)
            {
                lineParameter.StartPoint = thirdLineParameter.EndPoint;
            }
            else
            {
                lineParameter.EndPoint = thirdLineParameter.EndPoint;
            }
            UnitPoint[] points = polyLineParameter.Points;
            if (secondObjectForCorrectContour.ChangeStartPoint)
            {
                ref UnitPoint reference = ref points[0];
                reference = fourthLineParameter.EndPoint;
            }
            else
            {
                ref UnitPoint otherReference = ref points[polyLineParameter.Points.Length - 1];
                otherReference = fourthLineParameter.EndPoint;
            }
            polyLineParameter.Points = points;
            return true;
        }

        private void InvalidateIfNotCad()
        {
            if (this is not CadCanvas)
            {
                DoInvalidate();
            }
        }

        internal void Focus()
        {
            Dispatcher.EnsureUIThread(() => DirectXCanvas?.CanvasD2D.Focus());
        }

        internal void Initialize()
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                InitializeCanvas();
            }
        }

        protected virtual void RotateShapesWithRightAngle(bool isReverseRotate)
        {
            List<IDrawObject> list = [.. MCommandHelper.Canvas.DataModel.SelectedObjects];
            RectangleLight? rectangleLight = null;
            UnitPoint empty = UnitPoint.Empty;
            if (list.Count > 0)
            {
                rectangleLight = RectangleHelper.GetBoundingRectangleLight(list);
                empty = new UnitPoint(rectangleLight.Left + (rectangleLight.Width / 2.0), rectangleLight.Top + (rectangleLight.Height / 2.0));
                if (isReverseRotate)
                {
                    MCommandHelper.HandleRotate(0.0 - Common.RotationAngle, empty, list);
                }
                else
                {
                    MCommandHelper.HandleRotate(Common.RotationAngle, empty, list);
                }
                MCommandHelper.Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                MCommandHelper.Canvas.DataModel.SetUndoRedoRotatedShapes([.. MCommandHelper.Canvas.DataModel.SelectedObjects.Select(drawObject => (drawObject is not CAMShapeTool camShape) ? drawObject.Id : camShape.UniqueID)], isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle, empty);
                DimensionUpdateHelper.ReferencePoint = empty;
                DimensionUpdateHelper.RotationAngle = isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle;
                MCommandHelper.Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            list = [.. MCommandHelper.Canvas.DataModel.BackgroundLayer.Objects.Where(otherDrawObject => otherDrawObject.IsSelected)];
            if (list.Count == 0)
            {
                DoInvalidate();
                return;
            }
            rectangleLight = RectangleHelper.GetBoundingRectangleLight(list);
            empty = new UnitPoint(rectangleLight.Left + (rectangleLight.Width / 2.0), rectangleLight.Top + (rectangleLight.Height / 2.0));
            if (isReverseRotate)
            {
                MCommandHelper.HandleRotate(0.0 - Common.RotationAngle, empty, list);
            }
            else
            {
                MCommandHelper.HandleRotate(Common.RotationAngle, empty, list);
            }
            DoInvalidate();
        }

        public virtual void SetSizeOfCanvas(SheetDimensions size)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(size.Width);
            ArgumentOutOfRangeException.ThrowIfNegative(size.Height);
            MCanvasSize = size;
        }

        private bool HasSelection()
        {
            return DataModel.SelectedCount > 0;
        }

        public void DeleteSelectedObjets()
        {
            if (!HasSelection())
            {
                ShowMissingSelection();
                SetCommand(CommonEnums.ECommandType.Select);
                return;
            }
            EventHandler? manualNestingPartRemoved = OnManualNestingPartRemoved;
            List<CAMShapeTool>? list = manualNestingPartRemoved is null
                ? null : [.. DataModel.SelectedObjects.Cast<CAMShapeTool>()];
            DataModel.DeleteSelectedObject(DataModel.ActiveLayer);
            manualNestingPartRemoved?.Invoke(list, EventArgs.Empty);
            MNewDrawingObject = null;
            SetCommand(CommonEnums.ECommandType.Select);
            DoInvalidate();
        }

        public virtual void ClearAll()
        {
            DataModel.DeleteAllObject();
            DataModel.UndoRedoBuffer.Clear();
            SetCommand(CommonEnums.ECommandType.Select);
        }

        public void SelectAll()
        {
            DataModel.AddAllToSelectedObjectList();
            if (MCommandType != CommonEnums.ECommandType.CorrectContours)
            {
                SetCommand(CommonEnums.ECommandType.Select);
            }
        }

        private void SelectHitObjects(UnitPoint unitPoint, ref List<IDrawObject>? drawObjects, ref RectangleF selectionBounds)
        {
            if (SelectionRectangle != null)
            {
                selectionBounds = SelectionRectangle.ScreenRect();
                RectangleF rectangleF = SelectionRectangle.Selection();
                CommonEnums.SelectionRectangleType type = SelectionRectangle.Type;
                drawObjects = (rectangleF != RectangleF.Empty) ? DataModel.GetHitObjects(rectangleF, type) : dataModel.GetHitObjects(this, unitPoint);
                if (CommandType != CommonEnums.ECommandType.ZoomWindow && otherCommand is not ZoomWindowCommand && !IsSelectingEdges())
                {
                    SelectionRectangle = null;
                }
            }
        }

        private bool IsSelectingEdges()
        {
            if (this is not CamCanvas wPFCamCanvas)
            {
                return false;
            }
            bool flag = wPFCamCanvas.CurrentCommand is SelectCommand { ParentCommand: SetEdgeCutModeCommand };
            return wPFCamCanvas.IsBevelEdgeSelectionModeOn || flag;
        }

        public void UpdateCanvasOnSizeChange()
        {
            RectangleF rectangleF = new(0.0, 0.0, MCanvasSize.Width, MCanvasSize.Height);
            if (!rectangleF.IsEmpty)
            {
                ResetViewRectangle(rectangleF);
            }
        }

        private void ResetViewRectangle(RectangleF rectangleF)
        {
            MCoOrdinateSystem.SetInitialRectangle(rectangleF);
            MCoOrdinateSystem.SetUnitRectangle(new RectangleF((0.0 - rectangleF.Width) / 2.0, (0.0 - rectangleF.Height) / 2.0, rectangleF.Width, rectangleF.Height));
        }

        public void ZoomNormal(bool keepSheetSize)
        {
            MCoOrdinateSystem.ZoomNormal();
            if (keepSheetSize)
            {
                DoInvalidate();
            }
        }

        public bool CanDrawNewDrawingObject()
        {
            return MNewDrawingObject != null;
        }

        public void DoInvalidate()
        {
            OnCanvasInvalidated?.Invoke(this, EventArgs.Empty);
        }

        public virtual void UpdateConfiguration()
        {
            ObjConfiguration = Configuration.GetConfiguration();
            SetSizeOfCanvas(new SheetDimensions(ObjConfiguration.SheetWidth, ObjConfiguration.SheetHeight));
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            WindowsInputLanguage.Apply(CurrentUICulture);
            DoInvalidate();
        }

        private void CreateClosedShapes(double toleranceValue)
        {
            if (!HasSelection())
            {
                ShowMissingSelection();
                return;
            }
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes([.. DataModel.SelectedObjects], toleranceValue);
            if (closedShapes.Count <= 0)
            {
                _ = Common.ShowMessage(GetUIMessage("CAM_SHAPE_CHECK_EEROR"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            DataModel.RemoveSelectedObjects();
            DataModel.DeselectedAllShapes();
            try
            {
                CAMShapeTool cAMShapeTool = new(closedShapes, MarkingHelper.GetMarkingShapes([.. DataModel.SelectedObjects]), OpenShapeHelper.GetOpenShapes([.. DataModel.SelectedObjects]));
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    _ = Common.ShowMessage(GetUIMessage("SHAPE_IS_CLOSED"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
            }
            catch (CustomException ex)
            {
                _ = ex.Shapes;
                _ = Common.ShowMessage(ex.Message, GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                _ = Common.ShowMessage(GetUIMessage("CAM_SHAPE_CHECK_EEROR"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        public void CheckClosedShape()
        {
            CreateClosedShapes(0.5);
        }

        public string GetUIMessage(string key)
        {
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            return UiResources.GetString(key, CurrentUICulture) ?? key;
        }

        public string GetStatusBarMessage(string key)
        {
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            return StatusBarResources.GetString(key, CurrentUICulture) ?? key;
        }

        public static CAMShapeTool? CreateCAMShape(List<IDrawObject> drawObjects)
        {
            CAMShapeTool? cAMShapeTool = null;
            ArgumentNullException.ThrowIfNull(drawObjects);
            _ = drawObjects.RemoveAll(drawObject => drawObject.ObjectType is CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes([.. drawObjects]);
            if (closedShapes.Count <= 0)
            {
                return cAMShapeTool;
            }
            try
            {
                CAMShapeTool camShapeTool = new(closedShapes, MarkingHelper.GetMarkingShapes(drawObjects), OpenShapeHelper.GetOpenShapes(drawObjects));
                return (camShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null) ? camShapeTool : cAMShapeTool;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return cAMShapeTool;
            }
        }

        internal bool SaveCadCommon(ref string targetPath, out string? splineNotice, List<IDrawObject>? drawObjects = null)
        {
            splineNotice = null;
            string? extension = Path.GetExtension(FileName)?.ToUpperInvariant();
            CommonEnums.FileExtension[] types = extension switch
            {
                ".PIPE" => [CommonEnums.FileExtension.PIPE, CommonEnums.FileExtension.DXF],
                ".CCA" => [CommonEnums.FileExtension.LegacyCca, CommonEnums.FileExtension.DXF],
                _ => [CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.LegacyCca]
            };
            bool hasExistingFile = File.Exists(FileName);
            string? directory = hasExistingFile ? Path.GetDirectoryName(FileName) : ConfigurationSettings.OpenFileDialogFolderPath;
            string name = extension == ".PIPE" || hasExistingFile ? Path.GetFileNameWithoutExtension(FileName) : string.Empty;
            string? selectedFile = FileManager.SelectSaveFile(directory ?? string.Empty, name, types);
            if (selectedFile == null)
            {
                return false;
            }
            try
            {
                if (drawObjects == null)
                {
                    DataModel.Save(selectedFile);
                }
                else
                {
                    AddAssociatedDrawingDimensions(drawObjects);
                    DataModel.Save(selectedFile, drawObjects);
                }
                FileName = selectedFile;
                targetPath = selectedFile;
                splineNotice = DxfImportExport.GetSplineSaveNotice(FileName, drawObjects ?? DataModel.DrawingObjects);
                return true;
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                ExceptionHelper.LogError(ex);
                _ = Common.ShowMessage(ex.Message, "CCA_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            return false;
        }

        internal void AddAssociatedDrawingDimensions(List<IDrawObject> shapes)
        {
            List<IDrawObject> dimensions = [.. shapes.SelectMany(shape => DimensionHelper.FindAssociatedDimensions(this, shape)).Except(shapes)];
            shapes.AddRange(dimensions);
        }

        public bool Save()
        {
            if (FileName == GetUIMessage("DEFAULT_FILE_NAME"))
            {
                SaveFileDialogWithPreview saveFileDialogWithPreview = new(CurrentApplicationMode, CommonEnums.FileExtension.CCA)
                {
                    FileName = FileName,
                    InitialDirectory = Path.GetDirectoryName(FileName) ?? string.Empty
                };
                using SaveFileDialogWithPreview otherSaveFileDialogWithPreview = saveFileDialogWithPreview;
                if (!otherSaveFileDialogWithPreview.ShowForSave())
                {
                    return false;
                }
                FileName = otherSaveFileDialogWithPreview.GetFilePath();
            }
            try
            {
                DataModel.Save(FileName);
                return true;
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                ExceptionHelper.LogError(ex);
                _ = Common.ShowMessage(ex.Message, "CCA_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            return false;
        }

        public void Open()
        {
            string? fileName = FileManager.SelectFile(CommonEnums.FileExtension.LegacyCca);
            if (fileName != null)
            {
                if (!File.Exists(fileName))
                {
                    _ = Common.ShowMessage("FILE_NOT_FOUND", "CCA_FILE_IMPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                DataModel.DeleteAllObject();
                try
                {
                    SetShapes(DataModel.Open(fileName), moveToOrigin: false);
                    DataModel.UndoRedoBuffer.Dirty = false;
                    IsDirty = false;
                }
                catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
                {
                    _ = Common.ShowMessage(ex.Message, "CCA_FILE_IMPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                FileName = fileName;
            }
            DoInvalidate();
        }

        public bool SaveDXF(bool isSaveAs)
        {
            if (!FileName.Contains(GetUIMessage("DXF_FILE_EXT"), StringComparison.Ordinal) || isSaveAs)
            {
                _ = Path.GetDirectoryName(FileName);
                _ = Path.GetFileName(FileName);
            }
            try
            {
                DataModel.Save(FileName);
                IsDirty = false;
                SetCommand(new SelectCommand());
                return true;
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                ExceptionHelper.LogError(ex);
                _ = Common.ShowMessage(ex.Message, "DXF_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            return false;
        }

        public void ReadImageFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                _ = Common.ShowMessage("DIRECTORY_PATH_ERROR", "IMAGE", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (!File.Exists(filePath))
            {
                _ = Common.ShowMessage("FILE_NOT_FOUND", "IMAGE", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            Size size = ImageFileHelper.GetCadImageSize(filePath);
            SelectionRectangle imagePlacement = new(new UnitPoint(0.0, 0.0))
            {
                EndPoint = MousePoint + new UnitPoint(size.Width, size.Height)
            };
            SelectionRectangle = imagePlacement;
            if (File.Exists(filePath))
            {
                if (ImageFileHelper.HasImageExtension(filePath) && this is CadCanvas cadCanvas)
                {
                    cadCanvas.AddCadImage(filePath, imagePlacement.Selection());
                }
                SelectionRectangle?.Reset();
                SetCommand(new NoneCommand());
                DoInvalidate();
            }
        }

        internal async Task<bool> ReadDXFAsync(string path, Func<RectangleF, DrawingUnits, DrawingUnits?>? resolveMissingUnits)
        {
            if (!AvaloniaDispatcher.UIThread.CheckAccess())
            {
                return await AvaloniaDispatcher.UIThread.InvokeAsync(() => ReadDXFAsync(path, resolveMissingUnits)).ConfigureAwait(true);
            }

            BusyIndicatorManager? progress = DirectXCanvas?.ProgressOverlay;
            if (CancellationToken.CanBeCanceled || progress?.IsBusy == true)
            {
                return false;
            }

            string title = CommonFunction.GetUIMessage("DXF_FILE_IMPORT");
            using CancellationTokenSource cancellation = new();
            void cancel(object? _1, EventArgs _2)
            {
                cancellation.Cancel();
            }

            IModel model = DataModel;
            IUndoRedoBase? undo = model.UndoRedoBuffer.GetLastUndoCommand();
            IUndoRedoBase? redo = model.UndoRedoBuffer.GetLastRedoCommand();
            string currentPath = FileName;
            try
            {
                CancellationToken = cancellation.Token;
                if (progress != null)
                {
                    progress.SetTitle(title);
                    progress.SetMessage(Path.GetFileName(path));
                    progress.OnCancel += cancel;
                    progress.IsIndeterminate = true;
                    progress.IsBusy = true;
                }
                DxfImportExport importer = new(ConfigurationSettings.MeasurementUnit)
                {
                    CancellationToken = cancellation.Token
                };
                List<IDrawObject> geometry = await Task.Run(() => importer.Open(path, reportInvalidFormat: true,
                    resolveMissingUnits == null ? null : (bounds, target) =>
                        AvaloniaDispatcher.UIThread.InvokeAsync(() =>
                        {
                            if (cancellation.IsCancellationRequested)
                            {
                                return null;
                            }

                            DrawingUnits? choice = resolveMissingUnits(bounds, target);
                            if (!choice.HasValue)
                            {
                                cancellation.Cancel();
                            }

                            return choice;
                        }).GetAwaiter().GetResult()),
                    cancellation.Token).ConfigureAwait(true);
                cancellation.Token.ThrowIfCancellationRequested();
                if (DataModel != model || FileName != currentPath || model.UndoRedoBuffer.GetLastUndoCommand() != undo ||
                    model.UndoRedoBuffer.GetLastRedoCommand() != redo)
                {
                    return false;
                }

                if (geometry.IsNullOrEmpty())
                {
                    _ = Common.ShowMessage("INVALID_OPERATION", title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return false;
                }
                ApplyOpenedDxf(path, geometry);
                return true;
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                return false;
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or FormatException or ArgumentException or NotSupportedException or InvalidOperationException or NotImplementedException)
            {
                ExceptionHelper.LogError(error);
                if (!cancellation.IsCancellationRequested)
                {
                    _ = Common.ShowMessage(error.Message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }

                return false;
            }
            finally
            {
                CancellationToken = default;
                if (progress != null)
                {
                    progress.OnCancel -= cancel;
                    progress.IsBusy = false;
                    progress.IsIndeterminate = false;
                }
            }
        }

        internal void ReadDXF(string path, Func<RectangleF, DrawingUnits, DrawingUnits?> resolveMissingUnits)
        {
            string title = CommonFunction.GetUIMessage("DXF_FILE_IMPORT");
            if (!File.Exists(path))
            {
                _ = Common.ShowMessage("FILE_NOT_FOUND", title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }

            try
            {
                bool cancelled = false;
                DxfImportExport importer = new(ConfigurationSettings.MeasurementUnit);
                List<IDrawObject> geometry = importer.Open(path, reportInvalidFormat: true, resolveMissingUnits == null ? null : ChooseUnits);
                if (cancelled)
                {
                    return;
                }

                if (geometry.IsNullOrEmpty())
                {
                    _ = Common.ShowMessage("INVALID_OPERATION", title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                ApplyOpenedDxf(path, geometry);

                DrawingUnits? ChooseUnits(RectangleF bounds, DrawingUnits target)
                {
                    DrawingUnits? chosen = resolveMissingUnits(bounds, target);
                    cancelled = chosen == null;
                    return chosen;
                }
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or FormatException or ArgumentException or NotSupportedException or InvalidOperationException or NotImplementedException)
            {
                ExceptionHelper.LogError(ex);
                _ = Common.ShowMessage(ex.Message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                SetCommand(CommonEnums.ECommandType.Select);
            }
        }

        private void ApplyOpenedDxf(string path, List<IDrawObject> geometry)
        {
            DataModel.DeleteAllObject();
            DataModel.UndoRedoBuffer.Clear();
            SetShapes(geometry, moveToOrigin: true);
            FileName = path;
            DataModel.UndoRedoBuffer.Dirty = false;
            IsDirty = false;
            UpdateCanvasOnSizeChange();
            SetCommand(CommonEnums.ECommandType.Select);
        }

        internal async Task<bool> ReadCcaAsync(string path, Func<Task<bool>>? confirmReplacement = null)
        {
            if (!AvaloniaDispatcher.UIThread.CheckAccess())
            {
                return await AvaloniaDispatcher.UIThread.InvokeAsync(() => ReadCcaAsync(path, confirmReplacement)).ConfigureAwait(true);
            }

            string title = GetUIMessage("CCA_FILE_IMPORT");
            if (!File.Exists(path))
            {
                await ShowCommandMessage(GetUIMessage("FILE_NOT_FOUND"), title, MessageBoxIcon.Error).ConfigureAwait(true);
                return false;
            }
            try
            {
                List<IDrawObject> geometry = new CCAImportExport().OpenDrawing(path);
                if (geometry.IsNullOrEmpty())
                {
                    await ShowCommandMessage(GetUIMessage("INVALID_OPERATION"), title, MessageBoxIcon.Error).ConfigureAwait(true);
                    return false;
                }
                if (confirmReplacement != null && !await confirmReplacement().ConfigureAwait(true))
                {
                    return false;
                }

                DataModel.DeleteAllObject();
                DataModel.UndoRedoBuffer.Clear();
                SetShapes(geometry, moveToOrigin: false);
                FileName = path;
                DataModel.UndoRedoBuffer.Dirty = false;
                IsDirty = false;
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or FormatException or ArgumentException or NotSupportedException or InvalidOperationException or ProtoBuf.ProtoException)
            {
                ExceptionHelper.LogError(ex);
                await ShowCommandMessage(ex.Message, title, MessageBoxIcon.Error).ConfigureAwait(true);
                SetCommand(CommonEnums.ECommandType.Select);
                return false;
            }
            SetCommand(CommonEnums.ECommandType.Select);
            return true;
        }

        public void ReadCCA(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }

            List<IDrawObject> geometry = new CCAImportExport().OpenDrawing(path);
            if (geometry.IsNullOrEmpty())
            {
                return;
            }

            DataModel.DeleteAllObject();
            DataModel.UndoRedoBuffer.Clear();
            SetShapes(geometry, moveToOrigin: false);
            FileName = path;
            DataModel.UndoRedoBuffer.Dirty = false;
            IsDirty = false;
            SetCommand(CommonEnums.ECommandType.Select);
        }

        public void SetShapes(List<IDrawObject> drawObjects, bool moveToOrigin)
        {
            lock (setShapesLock)
            {
                ZoomNormal(keepSheetSize: false);
                bool canCapture = DataModel.UndoRedoBuffer.CanCapture;
                DataModel.UndoRedoBuffer.CanCapture = false;
                if (moveToOrigin)
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
                    UnitPoint unitPoint = default;
                    ref UnitPoint reference = ref unitPoint;
                    reference = new UnitPoint(0.0 - boundingRectangle.X, 0.0 - boundingRectangle.Y);
                    ArgumentNullException.ThrowIfNull(drawObjects);
                    drawObjects.ForEach(drawObject =>
                    {
                        drawObject.Move(unitPoint);
                    });
                    DataModel.AddObjects(DataModel.ActiveLayer, drawObjects);
                }
                else
                {
                    DataModel.AddObjects(DataModel.ActiveLayer, drawObjects);
                }
                DataModel.UndoRedoBuffer.CanCapture = canCapture;
            }
        }

        public void DeselectShapes()
        {
            DataModel.DeselectedAllShapes();
        }

        internal virtual void OnMouseLeftButtonDownDoubleClick(PointF position)
        {
        }

        internal virtual bool OnMouseRightButtonDown(PointF position)
        {
            return false;
        }

        internal void OnMouseLeftButtonDown(PointF position)
        {
            Focus();
            MMouseDownPoint = position;
            MousePoint = GetMousePoint(MMouseDownPoint);
            IsDirty = true;
            CurrentCommand.Execute(MousePoint, CommandEnums.CommandSenderType.MouseDown);
            InvalidateIfNotCad();
        }

        internal void OnMouseMove(PointF position)
        {
            try
            {
                if (isFirstPaint)
                {
                    UnitPoint unitPoint = CoOrdinateHelper.ToUnit(position);
                    UpdateMouseHoverList(unitPoint);
                    unitPoint = ResolveSnapPoint(unitPoint);
                    MousePoint = unitPoint;
                    CurrentCommand.Execute(MousePoint, CommandEnums.CommandSenderType.MouseMove);
                    bool hasSnapPointHover = DataModel.SnapPointLayer.Objects.Any(drawObject => drawObject.IsMouseHover);
                    if (hasSnapPointHover)
                    {
                        DirectXCanvas?.HideCursorToolTip();
                    }
                    else if (this is CadCanvas cadCanvas && DirectXCanvas is { } drawingCanvas)
                    {
                        // The value panel already shows the point and the size of the shape being drawn.
                        bool panelShowsSize = drawingCanvas is CadCanvasControl { InputFollowsPointer: true } ||
                            ((NewDrawingObject != null || drawingCanvas.CanvasD2D.IsAimingByTouch) && drawingCanvas is CadCanvasControl { DrawingInputControl.IsVisible: true });
                        string? previewDetails = cadCanvas.GetDrawingPreviewDetails();
                        if (panelShowsSize)
                        {
                            drawingCanvas.HideCursorToolTip();
                        }
                        else if (!string.IsNullOrWhiteSpace(previewDetails))
                        {
                            drawingCanvas.ShowCursorToolTip(MousePoint, previewDetails);
                        }
                    }
                    ShowSnapInDrawingInput();
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                DateTime now = DateTime.UtcNow;
                if (now - lastMouseMoveErrorUtc >= TimeSpan.FromSeconds(1))
                {
                    lastMouseMoveErrorUtc = now;
                    ExceptionHelper.LogError(error);
                }
            }
        }

        internal void OnMouseLeftButtonUp(PointF position)
        {
            Focus();
            if (GetType().Name.Equals("SIMULATORCANVAS", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            List<IDrawObject>? selectedObjects = null;
            RectangleF rectangleF = RectangleF.Empty;
            MMouseDownPoint = position;
            MousePoint = GetMousePoint(MMouseDownPoint);
            SelectHitObjects(MousePoint, ref selectedObjects, ref rectangleF);
            List<IDrawObject> hitList = selectedObjects ?? dataModel.GetHitObjects(this, MousePoint);
            if (this is CadCanvas)
            {
                _ = hitList.RemoveAll(shape => !shape.CanEditInCad);
            }

            if (this is CamCanvas)
            {
                List<CAMShapeTool> list = [.. DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()];
                List<IDrawObject> drawObjects = [.. hitList];
                hitList.Clear();
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject is CAMShapeTool camShape && camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                    {
                        List<CAMShapeTool> camShapes = [.. list.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId)];
                        _ = list.RemoveAll(cAMShapeTool => camShapes.Any(camShapeTool => camShapeTool == cAMShapeTool));
                        _ = hitList.RemoveAll(otherDrawObject => camShapes.Any(cAMShapeTool => cAMShapeTool == otherDrawObject));
                        hitList.AddRange(camShapes);
                    }
                    else
                    {
                        hitList.Add(drawObject);
                    }
                }
            }
            CurrentCommand.Execute(MousePoint, hitList, CommandEnums.CommandSenderType.MouseUp);
            HandleMouseLeftButtonUpCallBack?.Invoke();
        }

        protected UnitPoint GetMousePoint(PointF pointF)
        {
            UnitPoint pointerPoint = CoOrdinateHelper.ToUnit(pointF);
            if (!CurrentCommand.CaptureSnapPoint)
            {
                return pointerPoint;
            }
            if (DataModel == null)
            {
                return pointerPoint;
            }

            // MouseUp can arrive without a final MouseMove event. Rebuild the hover
            // and snap state from the actual pointer position instead of reusing the
            // previous frame's SnapPoint.
            UpdateMouseHoverList(pointerPoint);
            return ResolveSnapPoint(pointerPoint);
        }

        internal void HandleDrawingKeyUp(DrawingKey key)
        {
            if (key is DrawingKey.LeftShift or DrawingKey.RightShift && straightBeforeShift is { } straight)
            {
                CanDrawStraight = straight;
                CanRotateWithInterval = false;
                straightBeforeShift = null;
                return;
            }

            if (key is not (DrawingKey.LeftCtrl or DrawingKey.RightCtrl))
            {
                return;
            }

            if (this is CadCanvas cadCanvas)
            {
                TemporaryTrackSnapPointHelper.ClearCrossHairLines(cadCanvas);
                DoInvalidate();
            }
            if (CurrentCommand is SelectCommand && this is CamCanvas camCanvas && DataModel.SelectedCount > 0)
            {
                SelectCommand? selectCommand = CurrentCommand as SelectCommand;
                if (camCanvas.IsBevelEdgeSelectionModeOn && selectCommand != null && selectCommand.ParentCommand == null)
                {
                    SetCommand(new BevelCommand());
                    CurrentCommand.Execute();
                }
                else if (selectCommand != null && selectCommand.ParentCommand != null && selectCommand.ParentCommand is DeleteBevelCommand)
                {
                    selectCommand.ParentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    selectCommand.ParentCommand.Execute();
                }
                else
                {
                    SetCommand(new MoveCommand(CommonEnums.ECommandType.Move));
                }
            }
        }

        private bool MoveSelectionByKey(DrawingKey key)
        {
            List<IDrawObject> list = [.. DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                return false;
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(DataModel.SelectedObjects.ToList());
            UnitPoint unitPoint = new(boundingRectangle.Left, boundingRectangle.Top);
            double num = 1.0 * CommonConstants.MMScan;
            double distance = key is DrawingKey.Left or DrawingKey.Down ? 0.0 - num : num;
            UnitPoint offset;
            if (key is DrawingKey.Left or DrawingKey.Right)
            {
                offset = new UnitPoint(distance, 0.0);
            }
            else if (key is DrawingKey.Up or DrawingKey.Down)
            {
                offset = new UnitPoint(0.0, distance);
            }
            else
            {
                return false;
            }

            AllowDrop = false;
            SetCommand(new MoveCommand(CommonEnums.ECommandType.Move));
            CurrentCommand.Execute(unitPoint, CommandEnums.CommandSenderType.MouseDown);
            UnitPoint mousePoint = unitPoint + offset;
            CurrentCommand.Execute(mousePoint, CommandEnums.CommandSenderType.MouseMove);
            CurrentCommand.Execute(mousePoint, CommandEnums.CommandSenderType.MouseDown);
            AllowDrop = true;
            if (this is CamCanvas)
            {
                list.ToList().ForEach(DataModel.AddObjectToSelectedList);
            }
            return true;
        }

        internal bool HandleDrawingKeyDown(DrawingKey key, DrawingKeyModifiers modifiers)
        {
            if ((CurrentCommand is not DrawCommand || (MCurrentShape != CommonEnums.EShape.PolyLine && MCurrentShape != CommonEnums.EShape.PolyBezierCurve && MCurrentShape != CommonEnums.EShape.Spline)) && CurrentCommand is MoveCommand && modifiers == DrawingKeyModifiers.Control)
            {
                SetCommand(new SelectCommand());
                CurrentCommand.Execute();
            }
            switch (key)
            {
                case DrawingKey.Escape:
                    DirectXCanvas?.HideCursorImage();
                    DirectXCanvas?.HideCursorToolTip();
                    HideDrawingInputControl?.Invoke();
                    CurrentCommand.Cancel();
                    SelectionRectangle = null;
                    DeselectShapes();
                    ClearSuggestedSnapPoint();
                    MNewDrawingObject = null;
                    MCommandHelper.HandleCancelMove();
                    DataModel.ClearMouseHoverList();
                    DoInvalidate();
                    SetCommand(new NoneCommand());
                    SetCurrentOperationStatus(CommonEnums.EOperationStatus.None);
                    Focus();
                    EnableMouseMove();
                    return true;
                case DrawingKey.Enter:
                    bool completedRemnant = false;
                    if (CurrentCommand is not TrimCommand and not ExtendCommand)
                    {
                        if (this is CamCanvas && CurrentCommand is RemnantCommand remnantCommand)
                        {
                            remnantCommand.CompleteCurrentRemnant();
                            completedRemnant = true;
                        }
                        CurrentCommand.Execute(MousePoint, CommandEnums.KeySenderType.KeyDown, key);
                    }
                    else
                    {
                        CurrentCommand.Execute();
                    }
                    return completedRemnant;
                case DrawingKey.A:
                    if (modifiers != DrawingKeyModifiers.Control)
                    {
                        break;
                    }
                    SelectAll();
                    if (this is CamCanvas camCanvas)
                    {
                        if (camCanvas.IsBevelEdgeSelectionModeOn)
                        {
                            SetCommand(new BevelCommand());
                            if (CurrentCommand is SelectCommand selectCommand)
                            {
                                selectCommand.ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                            }
                            CurrentCommand.Execute();
                        }
                        else if (!DataModel.SelectedObjects.IsNullOrEmpty())
                        {
                            SetCommand(new MoveCommand(CommonEnums.ECommandType.Move));
                        }
                        DoInvalidate();
                    }
                    return true;
                case DrawingKey.End:
                    RotateShapesOnKeyPress(isReverseRotate: true);
                    return true;
                case DrawingKey.Home:
                    RotateShapesOnKeyPress(isReverseRotate: false);
                    return true;
                case DrawingKey.Left:
                case DrawingKey.Up:
                case DrawingKey.Right:
                case DrawingKey.Down:
                    return MoveSelectionByKey(key);
                case DrawingKey.Delete:
                    {
                        DeleteCommand deleteCommand = new();
                        deleteCommand.OnManualNestingPartRemoved += OnManualNestingPartRemoved;
                        SetCommand(deleteCommand);
                        CurrentCommand.Execute();
                        SetCommand(new NoneCommand());
                        return true;
                    }
                case DrawingKey.D:
                    if (modifiers == DrawingKeyModifiers.Control)
                    {
                        if (CurrentCommand is TrimExtendCommand)
                        {
                            SetCurrentOperationStatus(CommandEnums.CommandStatus.TrimCompleted);
                            SetCommand(new NoneCommand());
                            return true;
                        }
                        else if (CurrentCommand is LineToArcCommand)
                        {
                            SetCurrentOperationStatus(CommandEnums.CommandStatus.LineToArcSelectionDone);
                            SetCommand(new NoneCommand());
                            return true;
                        }
                        else if (this is CadCanvas duplicator)
                        {
                            duplicator.DuplicateSelection();
                            return true;
                        }
                    }
                    break;
                case DrawingKey.F10:
                    TemporaryTrackSnapPointHelper.ToggleAutomaticAcquisitionForDrawing(this);
                    if (CurrentCommand is BaseCommand baseCommand)
                    {
                        baseCommand.ShowCommandStatus();
                    }
                    return true;
                case DrawingKey.LeftShift:
                case DrawingKey.RightShift:
                    // Held, not toggled: key repeat and the release leave F8 as it was.
                    if (this is CadCanvas && straightBeforeShift == null)
                    {
                        straightBeforeShift = CanDrawStraight;
                        CanRotateWithInterval = true;
                        CanDrawStraight = CurrentCommand is not RotateCadCommand;
                        if (!ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic)
                        {
                            TemporaryTrackSnapPointHelper.ToggleTrackingAtCursor(this, SnapPoint, MousePoint);
                        }
                    }
                    return true;
                case DrawingKey.LeftCtrl:
                case DrawingKey.RightCtrl:
                    if (this is CadCanvas cadCanvas && ConfigurationSettings.IsCrossHairLinesVisible)
                    {
                        TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(cadCanvas);
                        DoInvalidate();
                    }
                    break;
                case DrawingKey.F8:
                    if (this is CadCanvas)
                    {
                        CanDrawStraight = !CanDrawStraight;
                        CanRotateWithInterval = false;
                    }
                    else if (this is CamCanvas)
                    {
                        CanDrawStraight = !CanDrawStraight;
                    }
                    return true;
                case DrawingKey.F9:
                    TemporaryTrackSnapPointHelper.ToggleTemporaryTrackingForDrawing(this);
                    return true;
                case DrawingKey.None:
                    break;
                case DrawingKey.Cancel:
                    break;
                case DrawingKey.Back:
                    break;
                case DrawingKey.Tab:
                    break;
                case DrawingKey.LineFeed:
                    break;
                case DrawingKey.Clear:
                    break;
                case DrawingKey.Pause:
                    break;
                case DrawingKey.CapsLock:
                    break;
                case DrawingKey.HangulMode:
                    break;
                case DrawingKey.JunjaMode:
                    break;
                case DrawingKey.FinalMode:
                    break;
                case DrawingKey.KanjiMode:
                    break;
                case DrawingKey.ImeConvert:
                    break;
                case DrawingKey.ImeNonConvert:
                    break;
                case DrawingKey.ImeAccept:
                    break;
                case DrawingKey.ImeModeChange:
                    break;
                case DrawingKey.Space:
                    break;
                case DrawingKey.PageUp:
                    break;
                case DrawingKey.PageDown:
                    break;
                case DrawingKey.Select:
                    break;
                case DrawingKey.Print:
                    break;
                case DrawingKey.Execute:
                    break;
                case DrawingKey.Snapshot:
                    break;
                case DrawingKey.Insert:
                    break;
                case DrawingKey.Help:
                    break;
                case DrawingKey.D0:
                    break;
                case DrawingKey.D1:
                    break;
                case DrawingKey.D2:
                    break;
                case DrawingKey.D3:
                    break;
                case DrawingKey.D4:
                    break;
                case DrawingKey.D5:
                    break;
                case DrawingKey.D6:
                    break;
                case DrawingKey.D7:
                    break;
                case DrawingKey.D8:
                    break;
                case DrawingKey.D9:
                    break;
                case DrawingKey.B:
                    break;
                case DrawingKey.C:
                    if (modifiers == DrawingKeyModifiers.Control && this is CadCanvas copier)
                    {
                        copier.CopySelection();
                        return true;
                    }
                    break;
                case DrawingKey.E:
                    break;
                case DrawingKey.F:
                    break;
                case DrawingKey.G:
                    break;
                case DrawingKey.H:
                    break;
                case DrawingKey.I:
                    break;
                case DrawingKey.J:
                    break;
                case DrawingKey.K:
                    break;
                case DrawingKey.L:
                    break;
                case DrawingKey.M:
                    break;
                case DrawingKey.N:
                    break;
                case DrawingKey.O:
                    break;
                case DrawingKey.P:
                    break;
                case DrawingKey.Q:
                    break;
                case DrawingKey.R:
                    break;
                case DrawingKey.S:
                    break;
                case DrawingKey.T:
                    break;
                case DrawingKey.U:
                    break;
                case DrawingKey.V:
                    if (modifiers == DrawingKeyModifiers.Control && this is CadCanvas paster)
                    {
                        paster.Paste();
                        return true;
                    }
                    break;
                case DrawingKey.W:
                    break;
                case DrawingKey.X:
                    break;
                case DrawingKey.Y:
                    break;
                case DrawingKey.Z:
                    break;
                case DrawingKey.LWin:
                    break;
                case DrawingKey.RWin:
                    break;
                case DrawingKey.Apps:
                    break;
                case DrawingKey.Sleep:
                    break;
                case DrawingKey.NumPad0:
                    break;
                case DrawingKey.NumPad1:
                    break;
                case DrawingKey.NumPad2:
                    break;
                case DrawingKey.NumPad3:
                    break;
                case DrawingKey.NumPad4:
                    break;
                case DrawingKey.NumPad5:
                    break;
                case DrawingKey.NumPad6:
                    break;
                case DrawingKey.NumPad7:
                    break;
                case DrawingKey.NumPad8:
                    break;
                case DrawingKey.NumPad9:
                    break;
                case DrawingKey.Multiply:
                    break;
                case DrawingKey.Add:
                    break;
                case DrawingKey.Separator:
                    break;
                case DrawingKey.Subtract:
                    break;
                case DrawingKey.Decimal:
                    break;
                case DrawingKey.Divide:
                    break;
                case DrawingKey.F1:
                    break;
                case DrawingKey.F2:
                    break;
                case DrawingKey.F3:
                    break;
                case DrawingKey.F4:
                    break;
                case DrawingKey.F5:
                    break;
                case DrawingKey.F6:
                    break;
                case DrawingKey.F7:
                    break;
                case DrawingKey.F11:
                    break;
                case DrawingKey.F12:
                    break;
                case DrawingKey.F13:
                    break;
                case DrawingKey.F14:
                    break;
                case DrawingKey.F15:
                    break;
                case DrawingKey.F16:
                    break;
                case DrawingKey.F17:
                    break;
                case DrawingKey.F18:
                    break;
                case DrawingKey.F19:
                    break;
                case DrawingKey.F20:
                    break;
                case DrawingKey.F21:
                    break;
                case DrawingKey.F22:
                    break;
                case DrawingKey.F23:
                    break;
                case DrawingKey.F24:
                    break;
                case DrawingKey.NumLock:
                    break;
                case DrawingKey.Scroll:
                    break;
                case DrawingKey.LeftAlt:
                    break;
                case DrawingKey.RightAlt:
                    break;
                case DrawingKey.BrowserBack:
                    break;
                case DrawingKey.BrowserForward:
                    break;
                case DrawingKey.BrowserRefresh:
                    break;
                case DrawingKey.BrowserStop:
                    break;
                case DrawingKey.BrowserSearch:
                    break;
                case DrawingKey.BrowserFavorites:
                    break;
                case DrawingKey.BrowserHome:
                    break;
                case DrawingKey.VolumeMute:
                    break;
                case DrawingKey.VolumeDown:
                    break;
                case DrawingKey.VolumeUp:
                    break;
                case DrawingKey.MediaNextTrack:
                    break;
                case DrawingKey.MediaPreviousTrack:
                    break;
                case DrawingKey.MediaStop:
                    break;
                case DrawingKey.MediaPlayPause:
                    break;
                case DrawingKey.LaunchMail:
                    break;
                case DrawingKey.SelectMedia:
                    break;
                case DrawingKey.LaunchApplication1:
                    break;
                case DrawingKey.LaunchApplication2:
                    break;
                case DrawingKey.OemSemicolon:
                    break;
                case DrawingKey.OemPlus:
                    break;
                case DrawingKey.OemComma:
                    break;
                case DrawingKey.OemMinus:
                    break;
                case DrawingKey.OemPeriod:
                    break;
                case DrawingKey.OemQuestion:
                    break;
                case DrawingKey.OemTilde:
                    break;
                case DrawingKey.AbntC1:
                    break;
                case DrawingKey.AbntC2:
                    break;
                case DrawingKey.OemOpenBrackets:
                    break;
                case DrawingKey.OemPipe:
                    break;
                case DrawingKey.OemCloseBrackets:
                    break;
                case DrawingKey.OemQuotes:
                    break;
                case DrawingKey.Oem8:
                    break;
                case DrawingKey.OemBackslash:
                    break;
                case DrawingKey.ImeProcessed:
                    break;
                case DrawingKey.System:
                    break;
                case DrawingKey.OemAttn:
                    break;
                case DrawingKey.OemFinish:
                    break;
                case DrawingKey.DbeHiragana:
                    break;
                case DrawingKey.DbeSbcsChar:
                    break;
                case DrawingKey.DbeDbcsChar:
                    break;
                case DrawingKey.OemBackTab:
                    break;
                case DrawingKey.DbeNoRoman:
                    break;
                case DrawingKey.CrSel:
                    break;
                case DrawingKey.ExSel:
                    break;
                case DrawingKey.EraseEof:
                    break;
                case DrawingKey.Play:
                    break;
                case DrawingKey.DbeNoCodeInput:
                    break;
                case DrawingKey.NoName:
                    break;
                case DrawingKey.DbeEnterDialogConversionMode:
                    break;
                case DrawingKey.OemClear:
                    break;
                case DrawingKey.DeadCharProcessed:
                    break;
                case DrawingKey.FnLeftArrow:
                    break;
                case DrawingKey.FnRightArrow:
                    break;
                case DrawingKey.FnUpArrow:
                    break;
                case DrawingKey.FnDownArrow:
                    break;
                case DrawingKey.MediaHome:
                    break;
                case DrawingKey.MediaChannelList:
                    break;
                case DrawingKey.MediaChannelRaise:
                    break;
                case DrawingKey.MediaChannelLower:
                    break;
                case DrawingKey.MediaRecord:
                    break;
                case DrawingKey.MediaRed:
                    break;
                case DrawingKey.MediaGreen:
                    break;
                case DrawingKey.MediaYellow:
                    break;
                case DrawingKey.MediaBlue:
                    break;
                case DrawingKey.MediaMenu:
                    break;
                case DrawingKey.MediaMore:
                    break;
                case DrawingKey.MediaOption:
                    break;
                case DrawingKey.MediaInfo:
                    break;
                case DrawingKey.MediaSearch:
                    break;
                case DrawingKey.MediaSubtitle:
                    break;
                case DrawingKey.MediaTvGuide:
                    break;
                case DrawingKey.MediaPreviousChannel:
                    break;
                default:
                    break;
            }
            return false;
        }

        public System.Drawing.SizeF GetMCanvasSizeInSizeF()
        {
            return new System.Drawing.SizeF((float)MCanvasSize.Width, (float)MCanvasSize.Height);
        }

        public void UpdateMouseHoverList(UnitPoint unitPoint)
        {
            if (this is not CadCanvas)
            {
                return;
            }
            DataModel.ClearMouseHoverList();
            // RTree.Search already returns an empty list when there is no hit. Iterate
            // it once so every pointer move avoids the extra Any() enumeration.
            foreach (RTreeNode item in DataModel.ActiveLayer.RTree.Search(unitPoint.XWhole, unitPoint.YWhole, CoOrdinateSys.GetHitWidth()))
            {
                if (item.Data is not { } data)
                {
                    continue;
                }

                if (data.CanEditInCad && ShapeFinder.IsUnderPoint(this, data, unitPoint))
                {
                    DataModel.AddToMouseHoverList(data);
                }
            }
        }

        public List<CAMShapeTool> GetSelectedCAMShapes()
        {
            return [.. DataModel.SelectedObjects.OfType<CAMShapeTool>()];
        }

        protected virtual void RotateShapesOnKeyPress(bool isReverseRotate)
        {
            if (this is CadCanvas)
            {
                TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(this);
            }
            bool flag = false;
            List<IDrawObject> list = [.. MCommandHelper.Canvas.DataModel.SelectedObjects];
            if (list.IsNullOrEmpty())
            {
                flag = true;
                list = [.. MCommandHelper.Canvas.DataModel.BackgroundLayer.Objects.Where(drawObject => drawObject.IsSelected)];
            }
            if (!list.IsNullOrEmpty())
            {
                List<IDrawObject> drawObjects = [.. list.Where(otherDrawObject => otherDrawObject is not CompositeDimensionTool)];
                UnitPoint rotationReferencePoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(drawObjects));
                if (flag)
                {
                    RotateWithMoveCommand(list, rotationReferencePoint, isReverseRotate);
                }
                else
                {
                    RotateObjects(list, rotationReferencePoint, isReverseRotate);
                }
                DoInvalidate();
            }
        }

        private void RotateObjects(List<IDrawObject> drawObjects, UnitPoint unitPoint, bool isReverseRotate)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            double num = Common.RotationAngle;
            if (isReverseRotate)
            {
                num = 0.0 - Common.RotationAngle;
            }
            Dictionary<CompositeDimensionTool, object?> dictionary = [];
            foreach (IDrawObject item in drawObjects)
            {
                item.RotateShape(num, unitPoint);
                item.UpdateInRTree();
            }
            List<CompositeDimensionTool>? allDimensionShapes = GetAllDimensionShapes();
            if (!allDimensionShapes.IsNullOrEmpty())
            {
                foreach (IDrawObject drawObject in drawObjects)
                {
                    List<CompositeDimensionTool> list = DimensionHelper.FindAssociatedDimensions(drawObject, allDimensionShapes);
                    if (list.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (CompositeDimensionTool compositeDimension in list)
                    {
                        if (!dictionary.ContainsKey(compositeDimension))
                        {
                            dictionary.Add(compositeDimension, null);
                        }
                    }
                }
                if (!dictionary.IsNullOrEmpty())
                {
                    foreach (CompositeDimensionTool key in dictionary.Keys)
                    {
                        key.RotateDimension(num, unitPoint);
                        key.UpdateInRTree();
                    }
                }
            }
            DataModel.UpdateRTree();
            DataModel.UndoRedoBuffer.StartNewCommandBunch();
            DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCAD(num, unitPoint, drawObjects));
            if (!dictionary.IsNullOrEmpty())
            {
                DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCompositeDimension(num, unitPoint, [.. dictionary.Keys]));
            }
            DataModel.UndoRedoBuffer.CompleteCommandBunch();
            dictionary.Clear();
        }

        private void RotateWithMoveCommand(List<IDrawObject> drawObjects, UnitPoint rotationReferencePoint, bool isReverseRotate)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            MoveCommand? moveCommand = null;
            bool flag = false;
            if (this is CadCanvas && CurrentCommand is MoveCommand currentMoveCommand)
            {
                moveCommand = currentMoveCommand;
                CommonEnums.ECommandType parentCommandType = currentMoveCommand.ParentCommandType;
                if (parentCommandType is CommonEnums.ECommandType.Move or CommonEnums.ECommandType.Copy)
                {
                    flag = true;
                }
            }
            double num = Common.RotationAngle;
            if (isReverseRotate)
            {
                num = 0.0 - Common.RotationAngle;
            }
            foreach (IDrawObject item in drawObjects)
            {
                item.RotateShape(num, rotationReferencePoint);
                if (flag)
                {
                    item.IsRotateObject = true;
                }
            }
            if (moveCommand != null)
            {
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(drawObjects));
                moveCommand.OffsetToMaintainReferencePointLocation = new UnitPoint(rotationReferencePoint.X - unitPoint.X, rotationReferencePoint.Y - unitPoint.Y);
                moveCommand.RotationAngle += num;
                moveCommand.RotationReferencePoint = rotationReferencePoint;
                moveCommand.MousePointAtTypeOfRotation = MousePoint;
            }
        }

        public virtual void SetCursorAndImage()
        {
        }

        public virtual void SetCursor(CommonEnums.CursorType cursorType)
        {
        }

        public virtual CommonEnums.CursorType GetCursorType()
        {
            return CommonEnums.CursorType.None;
        }

        protected void SetCursorDx(CommonEnums.CursorType cursorType)
        {
            DirectXCanvas?.CanvasD2D?.SetCursor(cursorType);
        }

        public void SetSnapPointStatus()
        {
            IsAnySnapPointActive = ConfigurationSettings.SnapPointSettings.IsAnySnapPointActive();
        }

        public virtual SnapPointData? FindSnapCandidate(UnitPoint mousePoint)
        {
            return null;
        }

        public virtual CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
        {
            return CommonEnums.SnapPointMode.None;
        }

        public void ClearSnapPoint()
        {
            ReleaseSnapPoint(SnapPoint);
            SnapPoint = null;
        }

        public void ClearSuggestedSnapPoint()
        {
            ClearSnapPoint();
            SuggestedSnapPoint = null;
        }

        private void ReleaseSnapPoint(ISnapPoint? snapPoint)
        {
            if (snapPoint != null && snapPoint.IsAcquired)
            {
                snapPoint.IsAcquired = false;
                DirectXCanvas?.HideCursorImage();
            }
        }

        private ISnapPoint? SuggestedSnapAt(UnitPoint unitPoint)
        {
            return SuggestedSnapPoint is { } suggested &&
                SnapPointHelper.IsInsideSnapArea(suggested.SnapPoint, unitPoint, CoOrdinateSys.CurrentSnapHitWidth)
                ? suggested : null;
        }

        private bool UsesTemporarySnapPoints()
        {
            return ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic && (ConfigurationSettings.SnapPointSettings.ExtensionSnapPointEnable || ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable);
        }

        /// <summary>Grid steps apply only while geometry is placed, never to selection clicks, and follow the snap switch.</summary>
        private bool SnapsToGrid => IsAnySnapPointActive && this is CadCanvas &&
            CurrentCommand is DrawCommand or MoveCommand or EditDrawingNodesCommand;

        /// <summary>Rounds a point to the grid step unless it sits on an object snap or snapping is off.</summary>
        internal UnitPoint PlaceOnGrid(UnitPoint point)
        {
            return IsAnySnapPointActive && SnapPoint is null or { Type: CommonEnums.SnapPointType.GridSnapPoint }
                ? CoOrdinateSys.SnapToGrid(point)
                : point;
        }

        private UnitPoint ResolveSnapPoint(UnitPoint unitPoint)
        {
            if (!CurrentCommand.CaptureSnapPoint)
            {
                return unitPoint;
            }
            bool acquireSnap = false;
            bool retainNearbySnap = false;
            ISnapPoint? previousSnap = SnapPoint;
            double currentSnapHitWidth = CoOrdinateSys.CurrentSnapHitWidth;
            ISnapPoint? candidateSnap = null;
            SuggestedSnapPoint = null;
            if (this is CadCanvas guided)
            {
                guided.Guides = [];
            }
            SnapPointData? snapPointData = IsAnySnapPointActive ? FindSnapCandidate(unitPoint) : null;
            if (snapPointData?.SnapPoint is { } candidate)
            {
                SuggestedSnapPoint = candidate;
                candidateSnap = SuggestedSnapAt(unitPoint);
                if (candidateSnap != null || snapPointData.Mode == CommonEnums.SnapPointMode.NonCalculative)
                {
                    SuggestedSnapPoint = null;
                }
            }
            ISnapPoint activeSnap = candidateSnap ??
                (SnapPointHelper.IsInsideSnapArea(OriginPoint, unitPoint, currentSnapHitWidth)
                    ? new OriginSnapPoint(OriginPoint)
                    : new GridSnapPoint(this is CadCanvas cad && SnapsToGrid ? cad.PlaceFreePoint(unitPoint) : unitPoint));
            if (SnapPoint is { } currentSnap)
            {
                bool newSnapIsGrid = activeSnap.Type == CommonEnums.SnapPointType.GridSnapPoint;
                bool currentSnapIsGrid = currentSnap.Type == CommonEnums.SnapPointType.GridSnapPoint;
                retainNearbySnap = !newSnapIsGrid && !currentSnapIsGrid &&
                    SnapPointHelper.IsInsideSnapArea(currentSnap.SnapPoint, activeSnap.SnapPoint, currentSnapHitWidth);
                if (retainNearbySnap ||
                    (currentSnap.Type == activeSnap.Type && currentSnap.SnapPoint == activeSnap.SnapPoint))
                {
                    activeSnap = currentSnap;
                }
                else
                {
                    acquireSnap = !newSnapIsGrid && currentSnap.Type != activeSnap.Type;
                }
            }
            SnapPoint = activeSnap;
            UnitPoint snappedPoint = activeSnap.SnapPoint;
            if (acquireSnap)
            {
                if (DirectXCanvas is { } drawingCanvas)
                {
                    activeSnap.IsAcquired = true;
                    drawingCanvas.ShowCursorImage(activeSnap.SnapPoint, activeSnap.Text);
                }
                if (this is CadCanvas && UsesTemporarySnapPoints())
                {
                    TemporaryTrackSnapPointHelper.ToggleTrackingForSnap(this, activeSnap);
                }
            }
            else if (!retainNearbySnap)
            {
                ReleaseSnapPoint(previousSnap);
            }
            return snappedPoint;
        }

        public List<CompositeDimensionTool>? GetAllDimensionShapes()
        {
            return DataModel.DimensionLayer.Objects.IsNullOrEmpty()
                ? null
                : [.. DataModel.DimensionLayer.Objects.OfType<CompositeDimensionTool>()];
        }

        public List<IDrawObject>? GetAllImages()
        {
            return DataModel.ImageLayer.Objects.IsNullOrEmpty() ? null : [.. DataModel.ImageLayer.Objects];
        }

        public virtual List<IDrawObject> GetObjectsForFitToWindow()
        {
            List<IDrawObject> list = [];
            if (DataModel.SelectedCount > 0)
            {
                list = [.. DataModel.SelectedObjects];
                List<IDrawObject> drawObjects = [];
                for (int i = 0; i < list.Count; i++)
                {
                    IDrawObject otherDrawObject = list[i];
                    List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(this, otherDrawObject);
                    if (associatedDimensions.IsNullOrEmpty())
                    {
                        continue;
                    }
                    if (drawObjects.IsNullOrEmpty())
                    {
                        drawObjects.AddRange(associatedDimensions);
                    }
                    else
                    {
                        for (int j = 0; j < associatedDimensions.Count; j++)
                        {
                            CompositeDimensionTool compositeDimensionTool = associatedDimensions[j];
                            if (!drawObjects.Exists(drawObject => drawObject == compositeDimensionTool))
                            {
                                drawObjects.Add(compositeDimensionTool);
                            }
                        }
                    }
                    list.AddRange(drawObjects);
                }
            }
            else
            {
                list = GetAllLayerObjects();
            }
            return list;
        }

        public virtual List<IDrawObject> GetAllLayerObjects(params CommonEnums.CanvasLayers[] otherCanvasLayers)
        {
            List<IDrawObject> list = [];
            if (!otherCanvasLayers.Any(canvasLayers => canvasLayers == CommonEnums.CanvasLayers.DimensionLayer))
            {
                List<CompositeDimensionTool>? allDimensionShapes = GetAllDimensionShapes();
                if (!allDimensionShapes.IsNullOrEmpty())
                {
                    list.AddRange(allDimensionShapes);
                }
            }
            if (!otherCanvasLayers.Any(canvasLayers => canvasLayers == CommonEnums.CanvasLayers.ImageLayer))
            {
                List<IDrawObject>? allImages = GetAllImages();
                if (!allImages.IsNullOrEmpty())
                {
                    list.AddRange(allImages);
                }
            }
            list.AddRange(DataModel.DrawingObjects);
            return list;
        }

        public void UpdateOriginPoint(UnitPoint unitPoint)
        {
            SetOrigin(unitPoint);
        }

        public void SetDefaultOriginPoint()
        {
            SetOrigin(DefaultOriginPoint);
        }

        public bool HasDefaultOriginPoint()
        {
            return OriginPoint.EqualsInPrecision4(DefaultOriginPoint);
        }

        private void SetOrigin(UnitPoint originPoint)
        {
            Dispatcher.EnsureUIThreadSync(() =>
            {
                OriginPoint = originPoint;
                if (DirectXCanvas is CamCanvasControl camSurface)
                {
                    camSurface.SetRulerOrigin(originPoint);
                }
            });
        }

        private void ShowSnapInDrawingInput()
        {
            if (ShowDrawingInputControl != null && SnapPoint != null)
            {
                ShowDrawingInputControl(SnapPoint.SnapPoint);
            }
            else
            {
                HideDrawingInputControl?.Invoke();
            }
        }

        public void DisableMouseMove()
        {
            isFirstPaint = false;
        }

        public void EnableMouseMove()
        {
            isFirstPaint = true;
        }
    }
}
