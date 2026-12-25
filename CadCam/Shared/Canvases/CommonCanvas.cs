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

        public delegate void DelegateSetDrawingInputControl(CommonEnums.EShape eShape0, CommonEnums.ECommandType eCommandType0, CommandEnums.CommandStatusExtended commandStatusExtended0);

        public delegate void DelegateSetOtherInputControl(CommonEnums.ECommandType eCommandType0, CommandEnums.CommandStatusExtended commandStatusExtended0);

        public delegate UcDrawingInputControlBase? DelegateGetDrawingInputControl();

        public delegate void DelegateShowDrawingInputControl(UnitPoint point0);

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

        private MouseLeftButtonUpCallBackDelegate? mouseLeftButtonUpCallBackDelegate_0;

        public DelegateSetDrawingInputControl? SetDrawingInputControl { get; set; }

        public DelegateSetOtherInputControl? SetOtherInputControl { get; set; }

        public DelegateGetDrawingInputControl? GetDrawingInputControl { get; set; }

        public DelegateShowDrawingInputControl? ShowDrawingInputControl { get; set; }

        public DelegateHideDrawingInputControl? HideDrawingInputControl { get; set; }
        private ICommand? icommand_1;
        private DataModel dataModel_0 = new();
        private bool bool_4 = true;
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

        internal CanvasOperationArgs? canvasOperationArgs_0;

        private EventHandler? eventHandler_0;

        private EventHandler? eventHandler_1;
        private bool suppressCommandChanged;

        private UnitPoint unitPoint_0;
        private RectangleF rectangleF_0;

        private RectangleF rectangleF_1;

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

        internal DrawingKeyModifiers InputModifiers => DirectXCanvas?.CanvasD2D.InputModifiers ?? DrawingKeyModifiers.None;

        public ICommand? PreviousCommand { get; protected set; }

        public ICommand CurrentCommand
        {
            get => icommand_1 ??= new NoneCommand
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
            icommand_1 = command;
            DirectXCanvas?.HideCursorToolTip();
            if (!suppressCommandChanged)
            {
                CommandChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public string CurrentCommandPostfixKey { get; protected set; } = string.Empty;

        public UnitPoint MousePoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public bool CanRotateWithInterval { get; set; }

        public bool CanDrawStraight { get; set; }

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

        public IModel DataModel => dataModel_0;

        internal DataModel ExchangeDrawingModel(DataModel replacement)
        {
            DataModel previous = dataModel_0;
            dataModel_0 = replacement;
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
            get => rectangleF_0;
            set => rectangleF_0 = value;
        }

        public CancellationToken CancellationToken { get; set; }

        public RectangleF CanvasRectangle
        {
            get => rectangleF_1;
            set => rectangleF_1 = value;
        }

        public event MouseLeftButtonUpCallBackDelegate HandleMouseLeftButtonUpCallBack
        {
            add
            {
                MouseLeftButtonUpCallBackDelegate? mouseLeftButtonUpCallBackDelegate = mouseLeftButtonUpCallBackDelegate_0;
                MouseLeftButtonUpCallBackDelegate? mouseLeftButtonUpCallBackDelegate2;
                do
                {
                    mouseLeftButtonUpCallBackDelegate2 = mouseLeftButtonUpCallBackDelegate;
                    MouseLeftButtonUpCallBackDelegate value2 = (MouseLeftButtonUpCallBackDelegate)Delegate.Combine(mouseLeftButtonUpCallBackDelegate2, value);
                    mouseLeftButtonUpCallBackDelegate = Interlocked.CompareExchange(ref mouseLeftButtonUpCallBackDelegate_0, value2, mouseLeftButtonUpCallBackDelegate2);
                }
                while ((object?)mouseLeftButtonUpCallBackDelegate != mouseLeftButtonUpCallBackDelegate2);
            }
            remove
            {
                MouseLeftButtonUpCallBackDelegate? mouseLeftButtonUpCallBackDelegate = mouseLeftButtonUpCallBackDelegate_0;
                MouseLeftButtonUpCallBackDelegate? mouseLeftButtonUpCallBackDelegate2;
                do
                {
                    mouseLeftButtonUpCallBackDelegate2 = mouseLeftButtonUpCallBackDelegate;
                    MouseLeftButtonUpCallBackDelegate? value2 = (MouseLeftButtonUpCallBackDelegate?)Delegate.Remove(mouseLeftButtonUpCallBackDelegate2, value);
                    mouseLeftButtonUpCallBackDelegate = Interlocked.CompareExchange(ref mouseLeftButtonUpCallBackDelegate_0, value2, mouseLeftButtonUpCallBackDelegate2);
                }
                while ((object?)mouseLeftButtonUpCallBackDelegate != mouseLeftButtonUpCallBackDelegate2);
            }
        }

        public event EventHandler OnManualNestingPartRemoved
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

        public event EventHandler OnCanvasInvalidated
        {
            add
            {
                EventHandler? eventHandler = eventHandler_1;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = eventHandler_1;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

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
            if ((command is MoveCommand || command is DeleteCommand || command is CopyAsArrayByOptionCadCommand || command is CopyAsArrayCadCommand || command is CopyAsArrayCommand || command is MirrorCadCommand || command is MirrorCommand || command is RotateCadCommand || command is RotateCommand || command is OffsetCadCommand || command is ScaleCommand || command is ExplodeCommand || command is MarkCommand || command is OpenShapeCommand || command is CorrectContourCommand || command is ConnectPartsAutomaticallyCommand || command is DeletePartConnectionAllCommand || command is CommonCutCommand || command is AutoCommonCutPartCuttingCommand || command is AutoLoopCommand || command is DeleteLoopAllCommand || command is DeleteMicroJointAllCommand || command is MakePartGroupCommand || command is CommonCutLeadPatternRemoveCommand) && DataModel.SelectedCount == 0)
            {
                CurrentCommand.Cancel();
                SetCommand(new NoneCommand());
                ShowMissingSelection();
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
            dataModel_0 = new DataModel();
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

        public void SetDrawingShape(CommonEnums.EShape eShape0)
        {
            Focus();
            MNewDrawingObject = null;
            if (eShape0 == CommonEnums.EShape.Polygon)
            {
                PolygonSides polygonSides = new()
                {
                    Sides = 6
                };
                PolygonSides polygonSides2 = polygonSides;
                Other1 = polygonSides2.Sides;
            }
            if (eShape0 == CommonEnums.EShape.Text)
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
            if (MCurrentShape != eShape0 || MCommandType != CommonEnums.ECommandType.Draw)
            {
                MCurrentShape = eShape0;
                MNewDrawingObject = null;
                DataModel.RemoveSelectedObjects();
                DoInvalidate();
                SetCommand(CommonEnums.ECommandType.Draw);
            }
        }

        public void SetCommand(CommonEnums.ECommandType eCommandType0)
        {
            Focus();
            DirectXCanvas?.HideCursorToolTip();
            LeaveBevelEdgeSelectionForType(eCommandType0);
            if (((uint)CommandTypeToIgnore() & (uint)eCommandType0) == (uint)eCommandType0)
            {
                MCommandType = CommonEnums.ECommandType.None;
                HideDrawingInputControl?.Invoke();
                CommandChanged?.Invoke(this, EventArgs.Empty);
                return;
            }
            MCommandHelper?.HandleCancelMove();
            if (eCommandType0 != CommonEnums.ECommandType.Draw && eCommandType0 != CommonEnums.ECommandType.Select && eCommandType0 != CommonEnums.ECommandType.HorizontalDimension && eCommandType0 != CommonEnums.ECommandType.VerticalDimension && eCommandType0 != CommonEnums.ECommandType.DiagonalDimension && eCommandType0 != CommonEnums.ECommandType.EditNode && eCommandType0 != CommonEnums.ECommandType.AngularDimension && eCommandType0 != CommonEnums.ECommandType.DiameterDimension && eCommandType0 != CommonEnums.ECommandType.Trim && eCommandType0 != CommonEnums.ECommandType.Offset && eCommandType0 != CommonEnums.ECommandType.MeetLines && eCommandType0 != CommonEnums.ECommandType.LineToArc && eCommandType0 != CommonEnums.ECommandType.ZoomWindow && eCommandType0 != CommonEnums.ECommandType.Edit && eCommandType0 != CommonEnums.ECommandType.CorrectContours && eCommandType0 != CommonEnums.ECommandType.DrawRemnant && eCommandType0 != CommonEnums.ECommandType.DeleteLeadAndAutoGenerate && eCommandType0 != CommonEnums.ECommandType.ManualCuttingOrder && eCommandType0 != CommonEnums.ECommandType.ManualNesting && eCommandType0 != CommonEnums.ECommandType.GroupObjects && eCommandType0 != CommonEnums.ECommandType.ManualCuttingRepeatOnIdenticalParts && !HasSelection())
            {
                ShowMissingSelection();
                SetCommand(CommonEnums.ECommandType.Select);
                return;
            }
            if (eCommandType0 is CommonEnums.ECommandType.Select or CommonEnums.ECommandType.None)
            {
                if (eCommandType0 == CommonEnums.ECommandType.Select)
                {
                    ClearSnapPoint();
                }

                HideDrawingInputControl?.Invoke();
            }
            MCommandType = eCommandType0;
            MNewDrawingObject = null;
            DoInvalidate();
            CommandChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetCommand(ICommand icommand2)
        {
            DirectXCanvas?.HideCursorToolTip();
            LeaveBevelEdgeSelectionFor(icommand2);
            if (!RequireSelectionFor(icommand2))
            {
                return;
            }
            bool flag = CurrentCommand is DrawCommand;
            SetPreviousCommand(icommand2);
            if (DataModel != null)
            {
                if (DataModel.UndoRedoBuffer.IsCommandBunchStarted)
                {
                    DataModel.UndoRedoBuffer.FlushCommandBunch();
                }
                if (this is CamCanvas)
                {
                    if (icommand2 is NoneCommand or SelectCommand)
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
            ArgumentNullException.ThrowIfNull(icommand2);
            icommand2.CurrentCanvas = this;
            if (icommand2.CanExecute())
            {
                suppressCommandChanged = true;
                try
                {
                    CurrentCommand = icommand2;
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
                CommandChanged?.Invoke(this, EventArgs.Empty);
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

        public void SetCurrentOperationStatus(CommandEnums.CommandStatus commandStatus0)
        {
            SetStatusBarMessage(" ");
            switch (commandStatus0)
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
                    if (canvasOperationArgs_0 is MeasureDimensionOperationEventArgs dimensionPoint2Args)
                    {
                        SetStatusBarMessage(string.Format(CultureInfo.CurrentCulture, GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), dimensionPoint2Args.Data.Point1));
                    }
                    break;
                case CommandEnums.CommandStatus.DimensionCalculate:
                    {
                        if (canvasOperationArgs_0 is not MeasureDimensionOperationEventArgs e2)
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
                        if (canvasOperationArgs_0 is not RotateCadOperationEventArgs e)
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

        public void SetCurrentOperationStatus(CommonEnums.EOperationStatus eOperationStatus1)
        {
            CurrentOperationStatus = eOperationStatus1;
            SetStatusBarMessage(" ");
            switch (eOperationStatus1)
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
                    if (canvasOperationArgs_0 is MeasureDimensionOperationEventArgs dimensionPoint2Args)
                    {
                        SetStatusBarMessage(string.Format(CultureInfo.CurrentCulture, GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), dimensionPoint2Args.Data.Point1));
                    }
                    break;
                case CommonEnums.EOperationStatus.DimensionCalculate:
                    {
                        if (canvasOperationArgs_0 is not MeasureDimensionOperationEventArgs e)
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

        private void ClearSelectedPartGroups(object sender, EventArgs e)
        {
            foreach (IDrawObject selectedObject in DataModel.SelectedObjects)
            {
                ((CAMShapeTool)selectedObject).GroupId = -1;
            }
        }

        private void ContinueCanvasOperation()
        {
            switch (CurrentOperationStatus)
            {
                case CommonEnums.EOperationStatus.CorrectContoursStarted:
                    {
                        CorrectContoursOperationEventArgs e2 = new();
                        canvasOperationArgs_0 = e2;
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
                    if (canvasOperationArgs_0 is CorrectContoursOperationEventArgs e)
                    {
                        RunCorrectContours(e.Data.CorrectionTolerance, [.. DataModel.SelectedObjects], bool6: true);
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
            CorrectContoursOperationData? correctContoursOperationData2 = dialogInput;
            if (correctContoursOperationData2 == null)
            {
                CorrectContoursOperationData correctContoursOperationData3 = new()
                {
                    CorrectionTolerance = correctionTolerance
                };
                correctContoursOperationData2 = correctContoursOperationData3;
            }
            return correctContoursOperationData2;
        }

        private static List<ObjectForCorrectContour> FindContourGaps(IEnumerable<IDrawObject> drawObjects, double correctionTolerance)
        {
            List<ObjectForCorrectContour> list = [];
            List<ObjectForCorrectContour> objectForCorrectContours = [.. from idrawObject_0 in drawObjects
                                                   where !idrawObject_0.IsCloseShape
                                                   select new ObjectForCorrectContour
                                                   {
                                                       Shape = idrawObject_0,
                                                       StartPoint = idrawObject_0.ShapeParam.Points[0],
                                                       EndPoint = idrawObject_0.ShapeParam.Points[^1]
                                                   }];
            int num = objectForCorrectContours.Count - 1;
            for (int num2 = 0; num2 <= num; num2++)
            {
                bool flag = false;
                for (int num3 = 0; num3 <= num; num3++)
                {
                    if (num2 != num3 && (UnitPoint.IsConnected(objectForCorrectContours[num2].StartPoint, objectForCorrectContours[num3].StartPoint, correctionTolerance) || UnitPoint.IsConnected(objectForCorrectContours[num2].StartPoint, objectForCorrectContours[num3].EndPoint, correctionTolerance)))
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    ObjectForCorrectContour objectForCorrectContour = objectForCorrectContours[num2];
                    ObjectForCorrectContour objectForCorrectContour2 = new()
                    {
                        Shape = objectForCorrectContour.Shape,
                        StartPoint = objectForCorrectContour.StartPoint,
                        EndPoint = objectForCorrectContour.EndPoint,
                        ChangeStartPoint = true,
                        Point = objectForCorrectContour.StartPoint
                    };
                    ObjectForCorrectContour item = objectForCorrectContour2;
                    list.Add(item);
                }
            }
            for (int num4 = num; num4 >= 0; num4--)
            {
                bool flag = false;
                int num5 = num;
                while (num5 >= 0)
                {
                    if (num4 == num5 || (!UnitPoint.IsConnected(objectForCorrectContours[num4].EndPoint, objectForCorrectContours[num5].StartPoint, correctionTolerance) && !UnitPoint.IsConnected(objectForCorrectContours[num4].EndPoint, objectForCorrectContours[num5].EndPoint, correctionTolerance)))
                    {
                        num5--;
                        continue;
                    }
                    flag = true;
                    break;
                }
                if (!flag)
                {
                    ObjectForCorrectContour objectForCorrectContour3 = objectForCorrectContours[num4];
                    ObjectForCorrectContour objectForCorrectContour4 = new()
                    {
                        Shape = objectForCorrectContour3.Shape,
                        StartPoint = objectForCorrectContour3.StartPoint,
                        EndPoint = objectForCorrectContour3.EndPoint,
                        ChangeStartPoint = false,
                        Point = objectForCorrectContour3.EndPoint
                    };
                    ObjectForCorrectContour otherObjectForCorrectContour = objectForCorrectContour4;
                    list.Add(otherObjectForCorrectContour);
                }
            }
            return list;
        }

        public void RunCorrectContours(double correctionTolerance, IReadOnlyList<IDrawObject> drawObjects, bool bool6)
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
                        int num3 = -1;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (num == i || dictionary.ContainsKey(i))
                            {
                                continue;
                            }
                            ObjectForCorrectContour objectForCorrectContour2 = list[i];
                            if (UnitPoint.IsConnected(objectForCorrectContour.Point, objectForCorrectContour2.Point, correctionTolerance))
                            {
                                double distance = PointHelper.Distance(objectForCorrectContour.Point, objectForCorrectContour2.Point);
                                if (double.MinValue == minValue || distance < minValue)
                                {
                                    num3 = i;
                                    minValue = distance;
                                }
                            }
                        }
                        if (num3 == -1)
                        {
                            break;
                        }
                        MeetShapesPair meetShapesPair = new()
                        {
                            First = objectForCorrectContour,
                            Second = list[num3]
                        };
                        MeetShapesPair item = meetShapesPair;
                        meetShapesPairs.Add(item);
                        dictionary.Add(num3, num3);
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
                else if (bool6)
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
                || secondObjectForCorrectContour.Shape.ShapeParam is not ArcParameter arcParameter2)
            {
                return false;
            }
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            int num = CircleHelper.CircleCirlceIntersection(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, arcParameter2.CenterPoint.X, arcParameter2.CenterPoint.Y, arcParameter2.Radius, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 1)
            {
                UnitPoint unitPoint = new(double_, double_2);
                UnitPoint secondUnitPoint = new(double_3, double_4);
                if (!unitPoint.IsEmpty && !secondUnitPoint.IsEmpty)
                {
                    UnitPoint firstUnitPoint = firstObjectForCorrectContour.ChangeStartPoint ? firstObjectForCorrectContour.StartPoint : firstObjectForCorrectContour.EndPoint;
                    double num2 = PointHelper.Distance(firstUnitPoint, unitPoint);
                    double num3 = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
                    firstUnitPoint = (num2 < num3) ? unitPoint : secondUnitPoint;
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
                        arcParameter2.StartPoint = firstUnitPoint;
                    }
                    else
                    {
                        arcParameter2.EndPoint = firstUnitPoint;
                    }
                    arcParameter2.UpdatePointFromRAndPoints();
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
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref firstY, ref secondX, ref secondY))
            {
                case 0:
                    return false;
                case 1:
                    if (firstObjectForCorrectContour.ChangeStartPoint)
                    {
                        lineParameter.StartPoint = new UnitPoint(double_, firstY);
                    }
                    else
                    {
                        lineParameter.EndPoint = new UnitPoint(double_, firstY);
                    }
                    if (secondObjectForCorrectContour.ChangeStartPoint)
                    {
                        arcParameter.StartPoint = new UnitPoint(double_, firstY);
                    }
                    else
                    {
                        arcParameter.EndPoint = new UnitPoint(double_, firstY);
                    }
                    arcParameter.UpdatePointFromRAndPoints();
                    break;
                case 2:
                    {
                        UnitPoint unitPoint_ = firstObjectForCorrectContour.ChangeStartPoint ? firstObjectForCorrectContour.StartPoint : firstObjectForCorrectContour.EndPoint;
                        UnitPoint unitPoint = new(double_, firstY);
                        UnitPoint firstUnitPoint = new(secondX, secondY);
                        double num = PointHelper.Distance(unitPoint, unitPoint_);
                        double distance = PointHelper.Distance(firstUnitPoint, unitPoint_);
                        unitPoint_ = (num < distance) ? unitPoint : firstUnitPoint;
                        if (firstObjectForCorrectContour.ChangeStartPoint)
                        {
                            lineParameter.StartPoint = unitPoint_;
                        }
                        else
                        {
                            lineParameter.EndPoint = unitPoint_;
                        }
                        if (secondObjectForCorrectContour.ChangeStartPoint)
                        {
                            arcParameter.StartPoint = unitPoint_;
                        }
                        else
                        {
                            arcParameter.EndPoint = unitPoint_;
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
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref firstY, ref secondX, ref secondY))
            {
                case 0:
                    return false;
                case 1:
                    if (firstObjectForCorrectContour.ChangeStartPoint)
                    {
                        ref UnitPoint reference = ref points[0];
                        reference = new UnitPoint(double_, firstY);
                    }
                    else
                    {
                        ref UnitPoint reference2 = ref points[^1];
                        reference2 = new UnitPoint(double_, firstY);
                    }
                    polyLineParameter.Points = points;
                    if (secondObjectForCorrectContour.ChangeStartPoint)
                    {
                        arcParameter.StartPoint = new UnitPoint(double_, firstY);
                    }
                    else
                    {
                        arcParameter.EndPoint = new UnitPoint(double_, firstY);
                    }
                    arcParameter.UpdatePointFromRAndPoints();
                    break;
                case 2:
                    {
                        UnitPoint unitPoint_ = firstObjectForCorrectContour.ChangeStartPoint ? lineParameter.StartPoint : lineParameter.EndPoint;
                        UnitPoint unitPoint = new(double_, firstY);
                        UnitPoint firstUnitPoint = new(secondX, secondY);
                        double num = PointHelper.Distance(unitPoint, unitPoint_);
                        double distance = PointHelper.Distance(firstUnitPoint, unitPoint_);
                        unitPoint_ = (num < distance) ? unitPoint : firstUnitPoint;
                        if (firstObjectForCorrectContour.ChangeStartPoint)
                        {
                            points[0] = unitPoint_;
                        }
                        else
                        {
                            points[^1] = unitPoint_;
                        }
                        polyLineParameter.Points = points;
                        if (secondObjectForCorrectContour.ChangeStartPoint)
                        {
                            arcParameter.StartPoint = unitPoint_;
                        }
                        else
                        {
                            arcParameter.EndPoint = unitPoint_;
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
            UnitPoint unitPoint_ = new(thirdLineParameter.EndPoint);
            UnitPoint otherUnitPoint = new(fourthLineParameter.StartPoint);
            UnitPoint thirdUnitPoint = new(fourthLineParameter.EndPoint);
            UnitPoint intersectionPoint = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, otherUnitPoint, thirdUnitPoint);
            if (intersectionPoint == UnitPoint.Empty)
            {
                UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, otherUnitPoint, thirdUnitPoint, bool0: true, bool1: true);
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
                || secondObjectForCorrectContour.Shape.ShapeParam is not PolyLineParameter polyLineParameter2
                || polyLineParameter.Points.Length < 2
                || polyLineParameter2.Points.Length < 2)
            {
                return false;
            }
            LineParameter lineParameter = firstObjectForCorrectContour.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[^1], polyLineParameter.Points[^2]);
            LineParameter otherLineParameter = secondObjectForCorrectContour.ChangeStartPoint ? new LineParameter(polyLineParameter2.Points[0], polyLineParameter2.Points[1]) : new LineParameter(polyLineParameter2.Points[^1], polyLineParameter2.Points[^2]);
            LineParameter thirdLineParameter = firstObjectForCorrectContour.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter fourthLineParameter = secondObjectForCorrectContour.ChangeStartPoint ? new LineParameter(otherLineParameter.EndPoint, otherLineParameter.StartPoint) : new LineParameter(otherLineParameter.StartPoint, otherLineParameter.EndPoint);
            UnitPoint unitPoint = new(thirdLineParameter.StartPoint);
            UnitPoint unitPoint_ = new(thirdLineParameter.EndPoint);
            UnitPoint otherUnitPoint = new(fourthLineParameter.StartPoint);
            UnitPoint thirdUnitPoint = new(fourthLineParameter.EndPoint);
            UnitPoint intersectionPoint = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, otherUnitPoint, thirdUnitPoint);
            if (intersectionPoint == UnitPoint.Empty)
            {
                UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, otherUnitPoint, thirdUnitPoint, bool0: true, bool1: true);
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
                ref UnitPoint reference2 = ref points[^1];
                reference2 = thirdLineParameter.EndPoint;
            }
            polyLineParameter.Points = points;
            UnitPoint[] points2 = polyLineParameter2.Points;
            if (secondObjectForCorrectContour.ChangeStartPoint)
            {
                ref UnitPoint reference3 = ref points2[0];
                reference3 = fourthLineParameter.EndPoint;
            }
            else
            {
                ref UnitPoint reference4 = ref points2[^1];
                reference4 = fourthLineParameter.EndPoint;
            }
            polyLineParameter2.Points = points2;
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
            UnitPoint unitPoint_ = new(thirdLineParameter.EndPoint);
            UnitPoint otherUnitPoint = new(fourthLineParameter.StartPoint);
            UnitPoint thirdUnitPoint = new(fourthLineParameter.EndPoint);
            UnitPoint intersectionPoint = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, otherUnitPoint, thirdUnitPoint);
            if (intersectionPoint == UnitPoint.Empty)
            {
                UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, otherUnitPoint, thirdUnitPoint, bool0: true, bool1: true);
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
                ref UnitPoint reference2 = ref points[polyLineParameter.Points.Length - 1];
                reference2 = fourthLineParameter.EndPoint;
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
                MCommandHelper.Canvas.DataModel.SetUndoRedoRotatedShapes([.. MCommandHelper.Canvas.DataModel.SelectedObjects.Select(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? idrawObject_0.Id : camShape.UniqueID)], isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle, empty);
                DimensionUpdateHelper.ReferencePoint = empty;
                DimensionUpdateHelper.RotationAngle = isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle;
                MCommandHelper.Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            list = [.. MCommandHelper.Canvas.DataModel.BackgroundLayer.Objects.Where(idrawObject_0 => idrawObject_0.IsSelected)];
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


        public virtual void SetSizeOfCanvas(SheetDimensions size0)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(size0.Width);
            ArgumentOutOfRangeException.ThrowIfNegative(size0.Height);
            MCanvasSize = size0;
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
            EventHandler? manualNestingPartRemoved = eventHandler_0;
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

        private void SelectHitObjects(UnitPoint unitPoint, ref List<IDrawObject>? drawObjects, ref RectangleF rectangleF_2)
        {
            if (SelectionRectangle != null)
            {
                rectangleF_2 = SelectionRectangle.ScreenRect();
                RectangleF rectangleF = SelectionRectangle.Selection();
                CommonEnums.SelectionRectangleType type = SelectionRectangle.Type;
                drawObjects = (rectangleF != RectangleF.Empty) ? DataModel.GetHitObjects(rectangleF, type) : dataModel_0.GetHitObjects(this, unitPoint);
                if (CommandType != CommonEnums.ECommandType.ZoomWindow && icommand_1 is not ZoomWindowCommand && !IsSelectingEdges())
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
            RectangleF rectangleF_ = new(0.0, 0.0, MCanvasSize.Width, MCanvasSize.Height);
            if (!rectangleF_.IsEmpty)
            {
                ResetViewRectangle(rectangleF_);
            }
        }

        private void ResetViewRectangle(RectangleF rectangleF)
        {
            MCoOrdinateSystem.SetInitialRectangle(rectangleF);
            MCoOrdinateSystem.SetUnitRectangle(new RectangleF((0.0 - rectangleF.Width) / 2.0, (0.0 - rectangleF.Height) / 2.0, rectangleF.Width, rectangleF.Height));
        }

        public void ZoomNormal(bool bool6)
        {
            MCoOrdinateSystem.ZoomNormal();
            if (bool6)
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
            eventHandler_1?.Invoke(this, EventArgs.Empty);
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

        public string GetUIMessage(string string4)
        {
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            return UiResources.GetString(string4, CurrentUICulture) ?? string4;
        }

        public string GetStatusBarMessage(string string4)
        {
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            return StatusBarResources.GetString(string4, CurrentUICulture) ?? string4;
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
                CAMShapeTool cAMShapeTool2 = new(closedShapes, MarkingHelper.GetMarkingShapes(drawObjects), OpenShapeHelper.GetOpenShapes(drawObjects));
                return (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null) ? cAMShapeTool2 : cAMShapeTool;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return cAMShapeTool;
            }
        }

        internal bool SaveCadCommon(ref string string_4, out string? splineNotice, List<IDrawObject>? drawObjects = null)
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
                string_4 = selectedFile;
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
                using SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview;
                if (!saveFileDialogWithPreview2.ShowForSave())
                {
                    return false;
                }
                FileName = saveFileDialogWithPreview2.GetFilePath();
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
                    SetShapes(DataModel.Open(fileName), bool6: false);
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

        public bool SaveDXF(bool bool6)
        {
            if (!FileName.Contains(GetUIMessage("DXF_FILE_EXT"), StringComparison.Ordinal) || bool6)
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

        public void ReadImageFile(string string4)
        {
            if (string.IsNullOrEmpty(string4))
            {
                _ = Common.ShowMessage("DIRECTORY_PATH_ERROR", "IMAGE", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (!File.Exists(string4))
            {
                _ = Common.ShowMessage("FILE_NOT_FOUND", "IMAGE", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            Size size = ImageFileHelper.GetCadImageSize(string4);
            SelectionRectangle imagePlacement = new(new UnitPoint(0.0, 0.0))
            {
                EndPoint = MousePoint + new UnitPoint(size.Width, size.Height)
            };
            SelectionRectangle = imagePlacement;
            if (File.Exists(string4))
            {
                if (ImageFileHelper.HasImageExtension(string4) && this is CadCanvas cadCanvas)
                {
                    cadCanvas.AddCadImage(string4, imagePlacement.Selection());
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
            SetShapes(geometry, bool6: true);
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
                SetShapes(geometry, bool6: false);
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
            SetShapes(geometry, bool6: false);
            FileName = path;
            DataModel.UndoRedoBuffer.Dirty = false;
            IsDirty = false;
            SetCommand(CommonEnums.ECommandType.Select);
        }

        public void SetShapes(List<IDrawObject> drawObjects, bool bool6)
        {
            lock (setShapesLock)
            {
                ZoomNormal(bool6: false);
                bool canCapture = DataModel.UndoRedoBuffer.CanCapture;
                DataModel.UndoRedoBuffer.CanCapture = false;
                if (bool6)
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
                if (bool_4)
                {
                    UnitPoint unitPoint_ = CoOrdinateHelper.ToUnit(position);
                    UpdateMouseHoverList(unitPoint_);
                    unitPoint_ = ResolveSnapPoint(unitPoint_);
                    MousePoint = unitPoint_;
                    CurrentCommand.Execute(MousePoint, CommandEnums.CommandSenderType.MouseMove);
                    bool hasSnapPointHover = DataModel.SnapPointLayer.Objects.Any(drawObject => drawObject.IsMouseHover);
                    if (hasSnapPointHover)
                    {
                        DirectXCanvas?.HideCursorToolTip();
                    }
                    else if (this is CadCanvas cadCanvas && DirectXCanvas is { } drawingCanvas)
                    {
                        string? previewDetails = cadCanvas.GetDrawingPreviewDetails();
                        if (!string.IsNullOrWhiteSpace(previewDetails))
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
            RectangleF rectangleF_ = RectangleF.Empty;
            MMouseDownPoint = position;
            MousePoint = GetMousePoint(MMouseDownPoint);
            SelectHitObjects(MousePoint, ref selectedObjects, ref rectangleF_);
            List<IDrawObject> hitList = selectedObjects ?? dataModel_0.GetHitObjects(this, MousePoint);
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
                        _ = list.RemoveAll(cAMShapeTool => camShapes.Any(cAMShapeTool2 => cAMShapeTool2 == cAMShapeTool));
                        _ = hitList.RemoveAll(idrawObject_0 => camShapes.Any(cAMShapeTool => cAMShapeTool == idrawObject_0));
                        hitList.AddRange(camShapes);
                    }
                    else
                    {
                        hitList.Add(drawObject);
                    }
                }
            }
            CurrentCommand.Execute(MousePoint, hitList, CommandEnums.CommandSenderType.MouseUp);
            mouseLeftButtonUpCallBackDelegate_0?.Invoke();
        }

        protected UnitPoint GetMousePoint(PointF pointF0)
        {
            UnitPoint pointerPoint = CoOrdinateHelper.ToUnit(pointF0);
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
            if (key is not (DrawingKey.LeftCtrl or DrawingKey.RightCtrl))
            {
                return;
            }

            if (this is CadCanvas && ConfigurationSettings.IsCrossHairLinesVisible)
            {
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
                        deleteCommand.OnManualNestingPartRemoved += eventHandler_0;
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
                    if (this is CadCanvas)
                    {
                        CanRotateWithInterval = !CanRotateWithInterval;
                        CanDrawStraight = false;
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
                list = [.. MCommandHelper.Canvas.DataModel.BackgroundLayer.Objects.Where(idrawObject_0 => idrawObject_0.IsSelected)];
            }
            if (!list.IsNullOrEmpty())
            {
                List<IDrawObject> list_ = [.. list.Where(idrawObject_0 => idrawObject_0 is not CompositeDimensionTool)];
                UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(list_));
                if (flag)
                {
                    RotateWithMoveCommand(list, unitPoint_, isReverseRotate);
                }
                else
                {
                    RotateObjects(list, unitPoint_, isReverseRotate);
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

        protected void SetCursorDx(CommonEnums.CursorType cursorType0)
        {
            DirectXCanvas?.CanvasD2D?.SetCursor(cursorType0);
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
                    : new GridSnapPoint(unitPoint));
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
                    IDrawObject idrawObject_ = list[i];
                    List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(this, idrawObject_);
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
                            CompositeDimensionTool dimensionToolV7_0 = associatedDimensions[j];
                            if (!drawObjects.Exists(drawObject => drawObject == dimensionToolV7_0))
                            {
                                drawObjects.Add(dimensionToolV7_0);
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

        public virtual List<IDrawObject> GetAllLayerObjects(params CommonEnums.CanvasLayers[] canvasLayers0)
        {
            List<IDrawObject> list = [];
            if (!canvasLayers0.Any(canvasLayers => canvasLayers == CommonEnums.CanvasLayers.DimensionLayer))
            {
                List<CompositeDimensionTool>? allDimensionShapes = GetAllDimensionShapes();
                if (!allDimensionShapes.IsNullOrEmpty())
                {
                    list.AddRange(allDimensionShapes);
                }
            }
            if (!canvasLayers0.Any(canvasLayers => canvasLayers == CommonEnums.CanvasLayers.ImageLayer))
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
            bool_4 = false;
        }

        public void EnableMouseMove()
        {
            bool_4 = true;
        }

    }
}
