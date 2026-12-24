using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.DrawingDialogs;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.ExceptionHandling;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.CadCam.Shared.UndoRedo;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CommonResources;
using AvaloniaDispatcher = Avalonia.Threading.Dispatcher;
using DrawingKey = Avalonia.Input.Key;
using DrawingKeyModifiers = Avalonia.Input.KeyModifiers;
using SheetDimensions = SteelsCAM.CadCam.Shared.Graphics.Geometry.SizeF;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using netDxf.Units;
using Avalonia;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.CAD.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.Canvases
{
    internal abstract class CommonCanvas : ICanvas
    {
        private readonly object setShapesLock = new();

        public delegate void MouseLeftButtonUpCallBackDelegate();

        public delegate void DelegateSetDrawingInputControl(CommonEnums.eShape eShape0, CommonEnums.eCommandType eCommandType0, CommandEnums.CommandStatusExtended commandStatusExtended0);

        public delegate void DelegateSetOtherInputControl(CommonEnums.eCommandType eCommandType0, CommandEnums.CommandStatusExtended commandStatusExtended0);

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

        protected CommonEnums.eCommandType MCommandType { get; set; }

        protected PointF MMouseDownPoint;

        protected IDrawObject? MNewDrawingObject { get; set; }

        protected IDrawObject? currentBevelCamShape;


        public CommonEnums.eShape MCurrentShape { get; set; }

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

        [CompilerGenerated]
        private UnitPoint unitPoint_0;
        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [CompilerGenerated]
        private RectangleF rectangleF_1;

        public abstract CommonEnums.CanvasType Type { get; }

        public DrawingCanvasControl? DirectXCanvas { get; set; }

        public CommonEnums.eApplicationMode CurrentApplicationMode { get; set; }

        public CommonEnums.eCommandType ActiveCommandType => MCommandType;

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
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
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

        public CommonEnums.eShape CurrentShape
        {
            get => MCurrentShape; set => MCurrentShape = value;
        }

        [field: CompilerGenerated]
        public bool IsAnySnapPointActive
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public ISnapPoint? SuggestedSnapPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public SelectionRectangle? SelectionRectangle
        {
            get => MSelectionRectangle; set => MSelectionRectangle = value;
        }

        [field: CompilerGenerated]
        public CommonEnums.eOperationStatus CurrentOperationStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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

        public CommonEnums.eCommandType CommandType => MCommandType;

        public object? Other1
        {
            get => OtherValue; set => OtherValue = value;
        }

        public bool IsDirty { get; set; } = true;

        public Configuration ConfigurationSettings => ObjConfiguration;

        public PointF MouseDownPoint => MMouseDownPoint;

        public RectangleF CanvasRect => new(0.0, 0.0, MCanvasSize.Width, MCanvasSize.Height);

        [field: CompilerGenerated]
        public string NestingGroupId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = string.Empty;

        public RectangleF ViewPort
        {
            [CompilerGenerated]
            get => rectangleF_0; [CompilerGenerated]
            set => rectangleF_0 = value;
        }

        public CancellationToken CancellationToken { get; set; }

        public RectangleF CanvasRectangle
        {
            [CompilerGenerated]
            get => rectangleF_1; [CompilerGenerated]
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

        private bool Method0(ICommand icommand_2)
        {
            if ((icommand_2 is MoveCommand || icommand_2 is DeleteCommand || icommand_2 is CopyAsArrayByOptionCadCommand || icommand_2 is CopyAsArrayCadCommand || icommand_2 is CopyAsArrayCommand || icommand_2 is MirrorCadCommand || icommand_2 is MirrorCommand || icommand_2 is RotateCadCommand || icommand_2 is RotateCommand || icommand_2 is OffsetCadCommand || icommand_2 is ScaleCommand || icommand_2 is ExplodeCommand || icommand_2 is MarkCommand || icommand_2 is OpenShapeCommand || icommand_2 is CorrectContourCommand || icommand_2 is ConnectPartsAutomaticallyCommand || icommand_2 is DeletePartConnectionAllCommand || icommand_2 is CommonCutCommand || icommand_2 is AutoCommonCutPartCuttingCommand || icommand_2 is AutoLoopCommand || icommand_2 is DeleteLoopAllCommand || icommand_2 is DeleteMicroJointAllCommand || icommand_2 is MakePartGroupCommand || icommand_2 is CommonCutLeadPatternRemoveCommand) && DataModel.SelectedCount == 0)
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

        public void SetCurrentCommandPostfixResourceKey(string string4)
        {
            CurrentCommandPostfixKey = string4;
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
                    GuideTool.RemoveGuideFromCanvas(this, CommonEnums.eShape.CommonCutGuide);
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

        private void Method_1()
        {
            dataModel_0 = new DataModel();
            Method2();
            Method3();
            MCommandHelper = new CanvasCommandHelper(this);
        }

        private void Method2()
        {
            SetCommand(CommonEnums.eCommandType.Draw);
            MCurrentShape = CommonEnums.eShape.Line;
        }

        private static void Method3()
        {
            Method4();
        }

        private static void Method4()
        {
        }

        public void SetStatusBarMessage(string string4)
        {
            Dispatcher.EnsureUIThread(() =>
            {
                if (OperationStatus != null && string4 != null)
                {
                    string4 = (string4 == "IDLE_MODE") ? string.Empty : string4;
                    OperationStatus(string4.Trim());
                }
            });
        }

        public void SetStatusBarMessage(string string4, string string5)
        {
            string5 = (string5 == "IDLE_MODE") ? string.Empty : string5;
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
                            string5 = string.IsNullOrEmpty(string5.Trim()) ? text : $"{string5} | {text}";
                        }
                    }
                }
            }
            Dispatcher.EnsureUIThread(() =>
            {
                if (OperationStatus != null)
                {
                    string4 = string.Empty;
                    string5 = (!string.IsNullOrEmpty(string4)) ? $"{string4} : {string5}" : string5;
                    string5 ??= string.Empty;
                    OperationStatus(string5.Trim());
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

        public void SetDrawingShape(CommonEnums.eShape eShape0)
        {
            Focus();
            MNewDrawingObject = null;
            if (eShape0 == CommonEnums.eShape.Polygon)
            {
                PolygonSides polygonSides = new()
                {
                    Sides = 6
                };
                PolygonSides polygonSides2 = polygonSides;
                Other1 = polygonSides2.Sides;
            }
            if (eShape0 == CommonEnums.eShape.Text)
            {
                TextString selectedObject = new();
                FrmInputDialog dialog = new()
                {
                    SelectedObject = selectedObject
                };
                _ = dialog.ShowModal();
                if (!dialog.IsOkClicked)
                {
                    SetCommand(CommonEnums.eCommandType.Select);
                    CurrentCommand = new NoneCommand();
                    return;
                }
                selectedObject = (TextString)dialog.SelectedObject;
                Other1 = selectedObject.Text;
                if (string.IsNullOrEmpty(selectedObject.Text))
                {
                    SetCommand(CommonEnums.eCommandType.Select);
                    CurrentCommand = new NoneCommand();
                    return;
                }
            }
            if (MCurrentShape != eShape0 || MCommandType != CommonEnums.eCommandType.Draw)
            {
                MCurrentShape = eShape0;
                MNewDrawingObject = null;
                DataModel.RemoveSelectedObjects();
                DoInvalidate();
                SetCommand(CommonEnums.eCommandType.Draw);
            }
        }

        public void SetCommand(CommonEnums.eCommandType eCommandType0)
        {
            Focus();
            DirectXCanvas?.HideCursorToolTip();
            Method7(eCommandType0);
            if (((uint)CommandTypeToIgnore() & (uint)eCommandType0) == (uint)eCommandType0)
            {
                MCommandType = CommonEnums.eCommandType.None;
                HideDrawingInputControl?.Invoke();
                Method4();
                CommandChanged?.Invoke(this, EventArgs.Empty);
                return;
            }
            MCommandHelper?.HandleCancelMove();
            if (eCommandType0 != CommonEnums.eCommandType.Draw && eCommandType0 != CommonEnums.eCommandType.Select && eCommandType0 != CommonEnums.eCommandType.HorizontalDimension && eCommandType0 != CommonEnums.eCommandType.VerticalDimension && eCommandType0 != CommonEnums.eCommandType.DiagonalDimension && eCommandType0 != CommonEnums.eCommandType.EditNode && eCommandType0 != CommonEnums.eCommandType.AngularDimension && eCommandType0 != CommonEnums.eCommandType.DiameterDimension && eCommandType0 != CommonEnums.eCommandType.Trim && eCommandType0 != CommonEnums.eCommandType.Offset && eCommandType0 != CommonEnums.eCommandType.MeetLines && eCommandType0 != CommonEnums.eCommandType.LineToArc && eCommandType0 != CommonEnums.eCommandType.ZoomWindow && eCommandType0 != CommonEnums.eCommandType.Edit && eCommandType0 != CommonEnums.eCommandType.CorrectContours && eCommandType0 != CommonEnums.eCommandType.DrawRemnant && eCommandType0 != CommonEnums.eCommandType.DeleteLeadAndAutoGenerate && eCommandType0 != CommonEnums.eCommandType.ManualCuttingOrder && eCommandType0 != CommonEnums.eCommandType.ManualNesting && eCommandType0 != CommonEnums.eCommandType.GroupObjects && eCommandType0 != CommonEnums.eCommandType.ManualCuttingRepeatOnIdenticalParts && !Method16())
            {
                ShowMissingSelection();
                SetCommand(CommonEnums.eCommandType.Select);
                Method4();
                return;
            }
            if (eCommandType0 is CommonEnums.eCommandType.Select or CommonEnums.eCommandType.None)
            {
                if (eCommandType0 == CommonEnums.eCommandType.Select)
                {
                    ClearSnapPoint();
                }

                HideDrawingInputControl?.Invoke();
            }
            MCommandType = eCommandType0;
            Method4();
            MNewDrawingObject = null;
            DoInvalidate();
            CommandChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetCommand(ICommand icommand2)
        {
            DirectXCanvas?.HideCursorToolTip();
            Method6(icommand2);
            if (!Method0(icommand2))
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
                Method4();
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

        private void Method6(ICommand icommand_2)
        {
            if (this is CamCanvas camCanvas && icommand_2 is not BevelCommand && icommand_2 is not DeleteBevelCommand)
            {
                if (camCanvas.IsBevelEdgeSelectionModeOn)
                {
                    camCanvas.IsBevelEdgeSelectionModeOn = false;
                }
                CurrentBevelCamShape = null;
            }
        }

        private void Method7(CommonEnums.eCommandType eCommandType_0)
        {
            if (this is CamCanvas camCanvas && eCommandType_0 != CommonEnums.eCommandType.Bevel && eCommandType_0 != CommonEnums.eCommandType.DeleteBevel && camCanvas.IsBevelEdgeSelectionModeOn)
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
                        case CommonEnums.eShape.Line:
                            SetStatusBarMessage(GetStatusBarMessage("SELECT_START_POINT"));
                            break;
                        case CommonEnums.eShape.Circle:
                        case CommonEnums.eShape.Arc:
                        case CommonEnums.eShape.Ellipse:
                        case CommonEnums.eShape.Polygon:
                            SetStatusBarMessage(GetUIMessage("Select_Center_Point"));
                            break;
                        case CommonEnums.eShape.Rectangle:
                        case CommonEnums.eShape.PolyLine:
                        case CommonEnums.eShape.Text:
                        case CommonEnums.eShape.RectangleUsingHeightWidth:
                            SetStatusBarMessage(GetUIMessage("SELECT_FIRST_POINT"));
                            break;
                        case CommonEnums.eShape.ClosedShape or CommonEnums.eShape.LeadInLeadOut or
                            CommonEnums.eShape.CAMShape or CommonEnums.eShape.CuttingTool or
                            CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or CommonEnums.eShape.BezierCurve or
                            CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                            CommonEnums.eShape.Curve or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                            CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                            CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                            CommonEnums.eShape.PolygonUsingInputDialog or
                            CommonEnums.eShape.EllipseUsingInputDialog or CommonEnums.eShape.ErrorTool or
                            CommonEnums.eShape.Point or CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or
                            CommonEnums.eShape.CommonCutGuide or CommonEnums.eShape.CommonCutLeadGuide or
                            CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.JoinTool or
                            CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                            CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or
                            CommonEnums.eShape.Image or CommonEnums.eShape.TextMark:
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
                        case CommonEnums.eShape.Line or CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or
                            CommonEnums.eShape.Rectangle or CommonEnums.eShape.Ellipse or
                            CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or
                            CommonEnums.eShape.ClosedShape or CommonEnums.eShape.LeadInLeadOut or
                            CommonEnums.eShape.CAMShape or CommonEnums.eShape.CuttingTool or
                            CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or CommonEnums.eShape.BezierCurve or
                            CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                            CommonEnums.eShape.Curve or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                            CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                            CommonEnums.eShape.RectangleUsingStartPointEndPoint or CommonEnums.eShape.ErrorTool or
                            CommonEnums.eShape.Point or CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or
                            CommonEnums.eShape.CommonCutGuide or CommonEnums.eShape.CommonCutLeadGuide or
                            CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.JoinTool or
                            CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                            CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or
                            CommonEnums.eShape.Image or CommonEnums.eShape.TextMark:
                        default:
                            if (NewDrawingObject != null)
                            {
                                SetStatusBarMessage(NewDrawingObject.GetInfoAsString());
                            }
                            break;
                        case CommonEnums.eShape.RectangleUsingHeightWidth:
                        case CommonEnums.eShape.LineUsingInputDialog:
                            SetStatusBarMessage(CommonFunction.GetUIMessage("Select_Start_Point"));
                            break;
                        case CommonEnums.eShape.CircleUsingInputDialog:
                        case CommonEnums.eShape.PolygonUsingInputDialog:
                        case CommonEnums.eShape.EllipseUsingInputDialog:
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

        public void SetCurrentOperationStatus(CommonEnums.eOperationStatus eOperationStatus1)
        {
            CurrentOperationStatus = eOperationStatus1;
            SetStatusBarMessage(" ");
            switch (eOperationStatus1)
            {
                case CommonEnums.eOperationStatus.None:
                    SetStatusBarMessage(" ");
                    break;
                case CommonEnums.eOperationStatus.TrimExtendStarted:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
                    break;
                case CommonEnums.eOperationStatus.TrimExtendSelectObjects:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
                    break;
                case CommonEnums.eOperationStatus.TrimExtendSelectTrimToLine:
                    SetStatusBarMessage(GetUIMessage("TrimExtendSelectTrimToLine"));
                    break;
                case CommonEnums.eOperationStatus.OffsetStarted:
                case CommonEnums.eOperationStatus.OffsetSelectObjects:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectObjects"));
                    break;
                case CommonEnums.eOperationStatus.OffsetSelectOffsetValue:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetValue"));
                    break;
                case CommonEnums.eOperationStatus.OffsetSelectOffsetSide:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetSide"));
                    break;
                case CommonEnums.eOperationStatus.MeetLinesStarted:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
                    break;
                case CommonEnums.eOperationStatus.MeetLinesSelectLine1:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
                    break;
                case CommonEnums.eOperationStatus.MeetLinesSelectLine2:
                    SetStatusBarMessage(GetUIMessage("MeetLinesSelectSecondLine"));
                    break;
                case CommonEnums.eOperationStatus.LineToArcStarted:
                case CommonEnums.eOperationStatus.LineToArcSelectObjects:
                    SetStatusBarMessage(GetUIMessage("LineToArcSelectObjects"));
                    break;
                case CommonEnums.eOperationStatus.ZoomStarted:
                    SetStatusBarMessage(GetUIMessage("ZoomStarted"));
                    break;
                case CommonEnums.eOperationStatus.OffsetShapeStarted:
                case CommonEnums.eOperationStatus.OffsetShapeSelectObjects:
                    SetStatusBarMessage(GetUIMessage("OffsetShapeSelectObjects"));
                    break;
                case CommonEnums.eOperationStatus.OffsetShapeSelectOffsetSide:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetSide"));
                    break;
                case CommonEnums.eOperationStatus.OffsetShapeSelectOffsetValue:
                    SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetValue"));
                    break;
                case CommonEnums.eOperationStatus.CorrectContoursStarted:
                    Method11();
                    break;
                case CommonEnums.eOperationStatus.CorrectContoursSelectObjects:
                    SetStatusBarMessage(GetUIMessage("CorrectContoursSelectObjects"));
                    break;
                case CommonEnums.eOperationStatus.DeleteLeadsAndAutoGenerate:
                    SetStatusBarMessage(GetUIMessage("DeleteLeadInAndAutoGenerate"));
                    break;
                case CommonEnums.eOperationStatus.ManualCuttingOrder:
                    SetStatusBarMessage(GetUIMessage("ManualCuttingOrder"));
                    break;
                case CommonEnums.eOperationStatus.DimensionPoint1:
                    SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_FIRST_POINT"));
                    break;
                case CommonEnums.eOperationStatus.DimensionPoint2:
                    if (canvasOperationArgs_0 is MeasureDimensionOperationEventArgs dimensionPoint2Args)
                    {
                        SetStatusBarMessage(string.Format(CultureInfo.CurrentCulture, GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), dimensionPoint2Args.Data.Point1));
                    }
                    break;
                case CommonEnums.eOperationStatus.DimensionCalculate:
                    {
                        if (canvasOperationArgs_0 is not MeasureDimensionOperationEventArgs e)
                        {
                            break;
                        }
                        SetStatusBarMessage(string.Format(CultureInfo.CurrentCulture, GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SECOND_POINT") + ": {1}", e.Data.Point1, e.Data.Point2));
                        break;
                    }
                case CommonEnums.eOperationStatus.Select:
                case CommonEnums.eOperationStatus.Pan:
                case CommonEnums.eOperationStatus.Move:
                case CommonEnums.eOperationStatus.Draw:
                case CommonEnums.eOperationStatus.Edit:
                case CommonEnums.eOperationStatus.EditNode:
                case CommonEnums.eOperationStatus.Copy:
                case CommonEnums.eOperationStatus.Rotate:
                case CommonEnums.eOperationStatus.Scale:
                case (CommonEnums.eOperationStatus)10:
                case (CommonEnums.eOperationStatus)11:
                case (CommonEnums.eOperationStatus)12:
                case (CommonEnums.eOperationStatus)13:
                case (CommonEnums.eOperationStatus)14:
                case (CommonEnums.eOperationStatus)15:
                case (CommonEnums.eOperationStatus)16:
                case (CommonEnums.eOperationStatus)17:
                case (CommonEnums.eOperationStatus)18:
                case (CommonEnums.eOperationStatus)19:
                case (CommonEnums.eOperationStatus)20:
                case CommonEnums.eOperationStatus.TrimCompleted:
                case (CommonEnums.eOperationStatus)26:
                case (CommonEnums.eOperationStatus)27:
                case (CommonEnums.eOperationStatus)28:
                case (CommonEnums.eOperationStatus)29:
                case (CommonEnums.eOperationStatus)30:
                case CommonEnums.eOperationStatus.OffsetSelectionDone:
                case CommonEnums.eOperationStatus.LineToArcSelectionDone:
                case CommonEnums.eOperationStatus.OffsetShapeSelectionDone:
                case (CommonEnums.eOperationStatus)47:
                case (CommonEnums.eOperationStatus)48:
                case (CommonEnums.eOperationStatus)49:
                case (CommonEnums.eOperationStatus)50:
                case CommonEnums.eOperationStatus.CorrectContoursSelectionDone:
                case CommonEnums.eOperationStatus.RotateCAMShape:
                case CommonEnums.eOperationStatus.MoveLeadInLeadOut:
                case CommonEnums.eOperationStatus.DrawRemnant:
                    break;
                case CommonEnums.eOperationStatus.SelectObject1:
                case CommonEnums.eOperationStatus.SelectObject2:
                default:
                    break;
            }
        }

        private void Method8(object sender, EventArgs e)
        {
            foreach (IDrawObject selectedObject in DataModel.SelectedObjects)
            {
                ((CAMShapeTool)selectedObject).GroupId = -1;
            }
        }

        private void Method11()
        {
            switch (CurrentOperationStatus)
            {
                case CommonEnums.eOperationStatus.CorrectContoursStarted:
                    {
                        CorrectContoursOperationEventArgs e2 = new();
                        canvasOperationArgs_0 = e2;
                        CorrectContoursOperationData data = Smethod2(0.01);
                        e2.Data = data;
                        SetCurrentOperationStatus(CommonEnums.eOperationStatus.CorrectContoursSelectObjects);
                        DoInvalidate();
                        break;
                    }
                case CommonEnums.eOperationStatus.CorrectContoursSelectObjects:
                    SetCurrentOperationStatus(CommonEnums.eOperationStatus.CorrectContoursSelectObjects);
                    break;
                case CommonEnums.eOperationStatus.CorrectContoursSelectionDone:
                    if (canvasOperationArgs_0 is CorrectContoursOperationEventArgs e)
                    {
                        RunCorrectContours(e.Data.CorrectionTolerance, [.. DataModel.SelectedObjects], bool6: true);
                        DataModel.RemoveSelectedObjects();
                        SetCurrentOperationStatus(CommonEnums.eOperationStatus.None);
                        SetCommand(CommonEnums.eCommandType.Select);
                        DoInvalidate();
                    }
                    break;
                case CommonEnums.eOperationStatus.None or CommonEnums.eOperationStatus.Select or
                    CommonEnums.eOperationStatus.Pan or CommonEnums.eOperationStatus.Move or
                    CommonEnums.eOperationStatus.Draw or CommonEnums.eOperationStatus.Edit or
                    CommonEnums.eOperationStatus.EditNode or CommonEnums.eOperationStatus.Copy or
                    CommonEnums.eOperationStatus.Rotate or CommonEnums.eOperationStatus.Scale or
                    CommonEnums.eOperationStatus.TrimExtendStarted or
                    CommonEnums.eOperationStatus.TrimExtendSelectObjects or
                    CommonEnums.eOperationStatus.TrimExtendSelectTrimToLine or
                    CommonEnums.eOperationStatus.TrimCompleted or CommonEnums.eOperationStatus.OffsetStarted or
                    CommonEnums.eOperationStatus.OffsetSelectObjects or
                    CommonEnums.eOperationStatus.OffsetSelectOffsetValue or
                    CommonEnums.eOperationStatus.OffsetSelectOffsetSide or
                    CommonEnums.eOperationStatus.OffsetSelectionDone or
                    CommonEnums.eOperationStatus.MeetLinesStarted or
                    CommonEnums.eOperationStatus.MeetLinesSelectLine1 or
                    CommonEnums.eOperationStatus.MeetLinesSelectLine2 or
                    CommonEnums.eOperationStatus.LineToArcStarted or
                    CommonEnums.eOperationStatus.LineToArcSelectObjects or
                    CommonEnums.eOperationStatus.LineToArcSelectionDone or CommonEnums.eOperationStatus.ZoomStarted or
                    CommonEnums.eOperationStatus.OffsetShapeStarted or
                    CommonEnums.eOperationStatus.OffsetShapeSelectObjects or
                    CommonEnums.eOperationStatus.OffsetShapeSelectOffsetSide or
                    CommonEnums.eOperationStatus.OffsetShapeSelectOffsetValue or
                    CommonEnums.eOperationStatus.OffsetShapeSelectionDone or
                    CommonEnums.eOperationStatus.DeleteLeadsAndAutoGenerate or
                    CommonEnums.eOperationStatus.RotateCAMShape or CommonEnums.eOperationStatus.ManualCuttingOrder or
                    CommonEnums.eOperationStatus.MoveLeadInLeadOut or CommonEnums.eOperationStatus.DrawRemnant or
                    CommonEnums.eOperationStatus.DimensionPoint1 or CommonEnums.eOperationStatus.DimensionPoint2 or
                    CommonEnums.eOperationStatus.DimensionCalculate or CommonEnums.eOperationStatus.SelectObject1 or
                    CommonEnums.eOperationStatus.SelectObject2:
                default:
                    break;
            }
        }

        private static CorrectContoursOperationData Smethod2(double double_0)
        {
            CorrectContoursOperationData correctContoursOperationData = new()
            {
                CorrectionTolerance = double_0
            };
            CorrectContoursOperationData? dialogInput = DialogHelper.GetDialogInput(correctContoursOperationData);
            CorrectContoursOperationData? correctContoursOperationData2 = dialogInput;
            if (correctContoursOperationData2 == null)
            {
                CorrectContoursOperationData correctContoursOperationData3 = new()
                {
                    CorrectionTolerance = double_0
                };
                correctContoursOperationData2 = correctContoursOperationData3;
            }
            return correctContoursOperationData2;
        }

        private static List<ObjectForCorrectContour> Smethod3(IEnumerable<IDrawObject> ienumerable_0, double double_0)
        {
            List<ObjectForCorrectContour> list = [];
            List<ObjectForCorrectContour> list2 = [.. from idrawObject_0 in ienumerable_0
                                                   where !idrawObject_0.IsCloseShape
                                                   select new ObjectForCorrectContour
                                                   {
                                                       Shape = idrawObject_0,
                                                       StartPoint = idrawObject_0.ShapeParam.Points[0],
                                                       EndPoint = idrawObject_0.ShapeParam.Points[^1]
                                                   }];
            int num = list2.Count - 1;
            for (int num2 = 0; num2 <= num; num2++)
            {
                bool flag = false;
                for (int num3 = 0; num3 <= num; num3++)
                {
                    if (num2 != num3 && (UnitPoint.IsConnected(list2[num2].StartPoint, list2[num3].StartPoint, double_0) || UnitPoint.IsConnected(list2[num2].StartPoint, list2[num3].EndPoint, double_0)))
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    ObjectForCorrectContour objectForCorrectContour = list2[num2];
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
                    if (num4 == num5 || (!UnitPoint.IsConnected(list2[num4].EndPoint, list2[num5].StartPoint, double_0) && !UnitPoint.IsConnected(list2[num4].EndPoint, list2[num5].EndPoint, double_0)))
                    {
                        num5--;
                        continue;
                    }
                    flag = true;
                    break;
                }
                if (!flag)
                {
                    ObjectForCorrectContour objectForCorrectContour3 = list2[num4];
                    ObjectForCorrectContour objectForCorrectContour4 = new()
                    {
                        Shape = objectForCorrectContour3.Shape,
                        StartPoint = objectForCorrectContour3.StartPoint,
                        EndPoint = objectForCorrectContour3.EndPoint,
                        ChangeStartPoint = false,
                        Point = objectForCorrectContour3.EndPoint
                    };
                    ObjectForCorrectContour item2 = objectForCorrectContour4;
                    list.Add(item2);
                }
            }
            return list;
        }

        public void RunCorrectContours(double double0, IReadOnlyList<IDrawObject> list0, bool bool6)
        {
            List<ObjectForCorrectContour> list = Smethod3(list0, 0.5);
            List<MeetShapesPair> list2 = [];
            Dictionary<int, int> dictionary = [];
            int num = 0;
            while (true)
            {
                if (num < list.Count)
                {
                    if (dictionary.TryAdd(num, num))
                    {
                        ObjectForCorrectContour objectForCorrectContour = list[num];
                        double num2 = double.MinValue;
                        int num3 = -1;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (num == i || dictionary.ContainsKey(i))
                            {
                                continue;
                            }
                            ObjectForCorrectContour objectForCorrectContour2 = list[i];
                            if (UnitPoint.IsConnected(objectForCorrectContour.Point, objectForCorrectContour2.Point, double0))
                            {
                                double num4 = PointHelper.Distance(objectForCorrectContour.Point, objectForCorrectContour2.Point);
                                if (double.MinValue == num2 || num4 < num2)
                                {
                                    num3 = i;
                                    num2 = num4;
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
                        list2.Add(item);
                        dictionary.Add(num3, num3);
                    }
                    num++;
                    continue;
                }
                if (list2.Count == 0 && list.Count != 0)
                {
                    _ = Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    return;
                }
                bool flag = false;
                foreach (MeetShapesPair item2 in list2)
                {
                    if (!Method13(item2.First, item2.Second))
                    {
                        flag = true;
                    }
                }
                list2.Clear();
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

        private static bool Method13(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            return objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line
                ? Smethod7(objectForCorrectContour_0, objectForCorrectContour_1)
                : objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine
                ? Smethod8(objectForCorrectContour_0, objectForCorrectContour_1)
                : objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine
                ? Smethod9(objectForCorrectContour_0, objectForCorrectContour_1)
                : objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine
                ? Smethod9(objectForCorrectContour_1, objectForCorrectContour_0)
                : objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc
                ? Smethod5(objectForCorrectContour_0, objectForCorrectContour_1)
                : objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line
                ? Smethod5(objectForCorrectContour_1, objectForCorrectContour_0)
                : objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc
                ? Smethod6(objectForCorrectContour_0, objectForCorrectContour_1)
                : objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine
                ? Smethod6(objectForCorrectContour_1, objectForCorrectContour_0)
                : objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc && Smethod4(objectForCorrectContour_0, objectForCorrectContour_1);
        }

        private static bool Smethod4(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            if (objectForCorrectContour_0.Shape.ShapeParam is not ArcParameter arcParameter
                || objectForCorrectContour_1.Shape.ShapeParam is not ArcParameter arcParameter2)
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
                UnitPoint unitPoint2 = new(double_3, double_4);
                if (!unitPoint.IsEmpty && !unitPoint2.IsEmpty)
                {
                    UnitPoint unitPoint3 = objectForCorrectContour_0.ChangeStartPoint ? objectForCorrectContour_0.StartPoint : objectForCorrectContour_0.EndPoint;
                    double num2 = PointHelper.Distance(unitPoint3, unitPoint);
                    double num3 = PointHelper.Distance(unitPoint3, unitPoint2);
                    unitPoint3 = (num2 < num3) ? unitPoint : unitPoint2;
                    if (objectForCorrectContour_0.ChangeStartPoint)
                    {
                        arcParameter.StartPoint = unitPoint3;
                    }
                    else
                    {
                        arcParameter.EndPoint = unitPoint3;
                    }
                    arcParameter.UpdatePointFromRAndPoints();
                    if (objectForCorrectContour_1.ChangeStartPoint)
                    {
                        arcParameter2.StartPoint = unitPoint3;
                    }
                    else
                    {
                        arcParameter2.EndPoint = unitPoint3;
                    }
                    arcParameter2.UpdatePointFromRAndPoints();
                    return true;
                }
                return false;
            }
            return false;
        }

        private static bool Smethod5(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            if (objectForCorrectContour_0.Shape.ShapeParam is not LineParameter lineParameter
                || objectForCorrectContour_1.Shape.ShapeParam is not ArcParameter arcParameter)
            {
                return false;
            }
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4))
            {
                case 0:
                    return false;
                case 1:
                    if (objectForCorrectContour_0.ChangeStartPoint)
                    {
                        lineParameter.StartPoint = new UnitPoint(double_, double_2);
                    }
                    else
                    {
                        lineParameter.EndPoint = new UnitPoint(double_, double_2);
                    }
                    if (objectForCorrectContour_1.ChangeStartPoint)
                    {
                        arcParameter.StartPoint = new UnitPoint(double_, double_2);
                    }
                    else
                    {
                        arcParameter.EndPoint = new UnitPoint(double_, double_2);
                    }
                    arcParameter.UpdatePointFromRAndPoints();
                    break;
                case 2:
                    {
                        UnitPoint unitPoint_ = objectForCorrectContour_0.ChangeStartPoint ? objectForCorrectContour_0.StartPoint : objectForCorrectContour_0.EndPoint;
                        UnitPoint unitPoint = new(double_, double_2);
                        UnitPoint unitPoint2 = new(double_3, double_4);
                        double num = PointHelper.Distance(unitPoint, unitPoint_);
                        double num2 = PointHelper.Distance(unitPoint2, unitPoint_);
                        unitPoint_ = (num < num2) ? unitPoint : unitPoint2;
                        if (objectForCorrectContour_0.ChangeStartPoint)
                        {
                            lineParameter.StartPoint = unitPoint_;
                        }
                        else
                        {
                            lineParameter.EndPoint = unitPoint_;
                        }
                        if (objectForCorrectContour_1.ChangeStartPoint)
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

        private static bool Smethod6(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            if (objectForCorrectContour_0.Shape.ShapeParam is not PolyLineParameter polyLineParameter
                || objectForCorrectContour_1.Shape.ShapeParam is not ArcParameter arcParameter
                || polyLineParameter.Points.Length < 2)
            {
                return false;
            }
            UnitPoint[] points = polyLineParameter.Points;
            LineParameter lineParameter = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[1], polyLineParameter.Points[0]) : new LineParameter(polyLineParameter.Points[^2], polyLineParameter.Points[^1]);
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4))
            {
                case 0:
                    return false;
                case 1:
                    if (objectForCorrectContour_0.ChangeStartPoint)
                    {
                        ref UnitPoint reference = ref points[0];
                        reference = new UnitPoint(double_, double_2);
                    }
                    else
                    {
                        ref UnitPoint reference2 = ref points[^1];
                        reference2 = new UnitPoint(double_, double_2);
                    }
                    polyLineParameter.Points = points;
                    if (objectForCorrectContour_1.ChangeStartPoint)
                    {
                        arcParameter.StartPoint = new UnitPoint(double_, double_2);
                    }
                    else
                    {
                        arcParameter.EndPoint = new UnitPoint(double_, double_2);
                    }
                    arcParameter.UpdatePointFromRAndPoints();
                    break;
                case 2:
                    {
                        UnitPoint unitPoint_ = objectForCorrectContour_0.ChangeStartPoint ? lineParameter.StartPoint : lineParameter.EndPoint;
                        UnitPoint unitPoint = new(double_, double_2);
                        UnitPoint unitPoint2 = new(double_3, double_4);
                        double num = PointHelper.Distance(unitPoint, unitPoint_);
                        double num2 = PointHelper.Distance(unitPoint2, unitPoint_);
                        unitPoint_ = (num < num2) ? unitPoint : unitPoint2;
                        if (objectForCorrectContour_0.ChangeStartPoint)
                        {
                            points[0] = unitPoint_;
                        }
                        else
                        {
                            points[^1] = unitPoint_;
                        }
                        polyLineParameter.Points = points;
                        if (objectForCorrectContour_1.ChangeStartPoint)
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

        private static bool Smethod7(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            if (objectForCorrectContour_0.Shape.ShapeParam is not LineParameter lineParameter
                || objectForCorrectContour_1.Shape.ShapeParam is not LineParameter lineParameter2)
            {
                return false;
            }
            LineParameter lineParameter3 = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter lineParameter4 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint);
            UnitPoint unitPoint = new(lineParameter3.StartPoint);
            UnitPoint unitPoint_ = new(lineParameter3.EndPoint);
            UnitPoint unitPoint_2 = new(lineParameter4.StartPoint);
            UnitPoint unitPoint_3 = new(lineParameter4.EndPoint);
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
            if (unitPoint2 == UnitPoint.Empty)
            {
                UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool0: true, bool1: true);
                if (unitPoint3 == UnitPoint.Empty)
                {
                    return false;
                }
                lineParameter3.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
                lineParameter4.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
            }
            else
            {
                lineParameter3.AdjustEndPointsToInsterSection(unitPoint2, extendToStartPoint: false);
                lineParameter4.AdjustEndPointsToInsterSection(unitPoint2, extendToStartPoint: false);
            }
            if (objectForCorrectContour_0.ChangeStartPoint)
            {
                lineParameter.StartPoint = lineParameter3.EndPoint;
            }
            else
            {
                lineParameter.EndPoint = lineParameter3.EndPoint;
            }
            if (objectForCorrectContour_1.ChangeStartPoint)
            {
                lineParameter2.StartPoint = lineParameter4.EndPoint;
            }
            else
            {
                lineParameter2.EndPoint = lineParameter4.EndPoint;
            }
            return true;
        }

        private static bool Smethod8(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            if (objectForCorrectContour_0.Shape.ShapeParam is not PolyLineParameter polyLineParameter
                || objectForCorrectContour_1.Shape.ShapeParam is not PolyLineParameter polyLineParameter2
                || polyLineParameter.Points.Length < 2
                || polyLineParameter2.Points.Length < 2)
            {
                return false;
            }
            LineParameter lineParameter = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[^1], polyLineParameter.Points[^2]);
            LineParameter lineParameter2 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(polyLineParameter2.Points[0], polyLineParameter2.Points[1]) : new LineParameter(polyLineParameter2.Points[^1], polyLineParameter2.Points[^2]);
            LineParameter lineParameter3 = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter lineParameter4 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint);
            UnitPoint unitPoint = new(lineParameter3.StartPoint);
            UnitPoint unitPoint_ = new(lineParameter3.EndPoint);
            UnitPoint unitPoint_2 = new(lineParameter4.StartPoint);
            UnitPoint unitPoint_3 = new(lineParameter4.EndPoint);
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
            if (unitPoint2 == UnitPoint.Empty)
            {
                UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool0: true, bool1: true);
                if (unitPoint3 == UnitPoint.Empty)
                {
                    return false;
                }
                lineParameter3.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
                lineParameter4.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
            }
            else
            {
                lineParameter3.AdjustEndPointsToInsterSection(unitPoint2, extendToStartPoint: false);
                lineParameter4.AdjustEndPointsToInsterSection(unitPoint2, extendToStartPoint: false);
            }
            UnitPoint[] points = polyLineParameter.Points;
            if (objectForCorrectContour_0.ChangeStartPoint)
            {
                ref UnitPoint reference = ref points[0];
                reference = lineParameter3.EndPoint;
            }
            else
            {
                ref UnitPoint reference2 = ref points[^1];
                reference2 = lineParameter3.EndPoint;
            }
            polyLineParameter.Points = points;
            UnitPoint[] points2 = polyLineParameter2.Points;
            if (objectForCorrectContour_1.ChangeStartPoint)
            {
                ref UnitPoint reference3 = ref points2[0];
                reference3 = lineParameter4.EndPoint;
            }
            else
            {
                ref UnitPoint reference4 = ref points2[^1];
                reference4 = lineParameter4.EndPoint;
            }
            polyLineParameter2.Points = points2;
            return true;
        }

        private static bool Smethod9(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            if (objectForCorrectContour_0.Shape.ShapeParam is not LineParameter lineParameter
                || objectForCorrectContour_1.Shape.ShapeParam is not PolyLineParameter polyLineParameter
                || polyLineParameter.Points.Length < 2)
            {
                return false;
            }
            LineParameter lineParameter2 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[^1], polyLineParameter.Points[^2]);
            LineParameter lineParameter3 = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter lineParameter4 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint);
            UnitPoint unitPoint = new(lineParameter3.StartPoint);
            UnitPoint unitPoint_ = new(lineParameter3.EndPoint);
            UnitPoint unitPoint_2 = new(lineParameter4.StartPoint);
            UnitPoint unitPoint_3 = new(lineParameter4.EndPoint);
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
            if (unitPoint2 == UnitPoint.Empty)
            {
                UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool0: true, bool1: true);
                if (unitPoint3 == UnitPoint.Empty)
                {
                    return false;
                }
                lineParameter3.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
                lineParameter4.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
            }
            else
            {
                lineParameter3.AdjustEndPointsToInsterSection(unitPoint2, extendToStartPoint: false);
                lineParameter4.AdjustEndPointsToInsterSection(unitPoint2, extendToStartPoint: false);
            }
            if (objectForCorrectContour_0.ChangeStartPoint)
            {
                lineParameter.StartPoint = lineParameter3.EndPoint;
            }
            else
            {
                lineParameter.EndPoint = lineParameter3.EndPoint;
            }
            UnitPoint[] points = polyLineParameter.Points;
            if (objectForCorrectContour_1.ChangeStartPoint)
            {
                ref UnitPoint reference = ref points[0];
                reference = lineParameter4.EndPoint;
            }
            else
            {
                ref UnitPoint reference2 = ref points[polyLineParameter.Points.Length - 1];
                reference2 = lineParameter4.EndPoint;
            }
            polyLineParameter.Points = points;
            return true;
        }

        private void Method14()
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
                Method_1();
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

        private bool Method16()
        {
            return DataModel.SelectedCount > 0;
        }

        public void DeleteSelectedObjets()
        {
            if (!Method16())
            {
                ShowMissingSelection();
                SetCommand(CommonEnums.eCommandType.Select);
                return;
            }
            EventHandler? manualNestingPartRemoved = eventHandler_0;
            List<CAMShapeTool>? list = manualNestingPartRemoved is null
                ? null : [.. DataModel.SelectedObjects.Cast<CAMShapeTool>()];
            DataModel.DeleteSelectedObject(DataModel.ActiveLayer);
            manualNestingPartRemoved?.Invoke(list, EventArgs.Empty);
            MNewDrawingObject = null;
            SetCommand(CommonEnums.eCommandType.Select);
            DoInvalidate();
        }

        public virtual void ClearAll()
        {
            DataModel.DeleteAllObject();
            DataModel.UndoRedoBuffer.Clear();
            SetCommand(CommonEnums.eCommandType.Select);
        }

        public void SelectAll()
        {
            DataModel.AddAllToSelectedObjectList();
            if (MCommandType != CommonEnums.eCommandType.CorrectContours)
            {
                SetCommand(CommonEnums.eCommandType.Select);
            }
        }

        private void Method18(UnitPoint unitPoint_1, ref List<IDrawObject>? list_0, ref RectangleF rectangleF_2)
        {
            if (SelectionRectangle != null)
            {
                rectangleF_2 = SelectionRectangle.ScreenRect();
                RectangleF rectangleF = SelectionRectangle.Selection();
                CommonEnums.SelectionRectangleType type = SelectionRectangle.Type;
                list_0 = (rectangleF != RectangleF.Empty) ? DataModel.GetHitObjects(rectangleF, type) : dataModel_0.GetHitObjects(this, unitPoint_1);
                if (CommandType != CommonEnums.eCommandType.ZoomWindow && icommand_1 is not ZoomWindowCommand && !Method19())
                {
                    SelectionRectangle = null;
                }
            }
        }

        private bool Method19()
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
                Method20(rectangleF_);
            }
        }

        private void Method20(RectangleF rectangleF_2)
        {
            MCoOrdinateSystem.SetInitialRectangle(rectangleF_2);
            MCoOrdinateSystem.SetUnitRectangle(new RectangleF((0.0 - rectangleF_2.Width) / 2.0, (0.0 - rectangleF_2.Height) / 2.0, rectangleF_2.Width, rectangleF_2.Height));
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

        private void Method27(double double_0)
        {
            if (!Method16())
            {
                ShowMissingSelection();
                return;
            }
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes([.. DataModel.SelectedObjects], double_0);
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
            Method27(0.5);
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

        public static CAMShapeTool? CreateCAMShape(List<IDrawObject> list0)
        {
            CAMShapeTool? cAMShapeTool = null;
            ArgumentNullException.ThrowIfNull(list0);
            _ = list0.RemoveAll(idrawObject_0 => idrawObject_0.ObjectType is CommonEnums.eShape.MText or CommonEnums.eShape.Text or CommonEnums.eShape.Insert or CommonEnums.eShape.Dimension or CommonEnums.eShape.ErrorTool);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes([.. list0]);
            if (closedShapes.Count <= 0)
            {
                return cAMShapeTool;
            }
            try
            {
                CAMShapeTool cAMShapeTool2 = new(closedShapes, MarkingHelper.GetMarkingShapes(list0), OpenShapeHelper.GetOpenShapes(list0));
                return (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null) ? cAMShapeTool2 : cAMShapeTool;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return cAMShapeTool;
            }
        }

        internal bool SaveCadCommon(ref string string_4, out string? splineNotice, List<IDrawObject>? list_0 = null)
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
                if (list_0 == null)
                {
                    DataModel.Save(selectedFile);
                }
                else
                {
                    AddAssociatedDrawingDimensions(list_0);
                    DataModel.Save(selectedFile, list_0);
                }
                FileName = selectedFile;
                string_4 = selectedFile;
                splineNotice = DXFImportExportExtended.GetSplineSaveNotice(FileName, list_0 ?? DataModel.DrawingObjects);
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
            Size size = Class1276.GetCadImageSize(string4);
            SelectionRectangle imagePlacement = new(new UnitPoint(0.0, 0.0))
            {
                EndPoint = MousePoint + new UnitPoint(size.Width, size.Height)
            };
            SelectionRectangle = imagePlacement;
            if (File.Exists(string4))
            {
                if (Class1276.Smethod1(string4) && this is CadCanvas cadCanvas)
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
                DXFImportExportExtended importer = new(ConfigurationSettings.MeasurementUnit)
                {
                    CancellationToken_0 = cancellation.Token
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
                DXFImportExportExtended importer = new(ConfigurationSettings.MeasurementUnit);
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
                SetCommand(CommonEnums.eCommandType.Select);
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
            SetCommand(CommonEnums.eCommandType.Select);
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
                SetCommand(CommonEnums.eCommandType.Select);
                return false;
            }
            SetCommand(CommonEnums.eCommandType.Select);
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
            SetCommand(CommonEnums.eCommandType.Select);
        }

        public void SetShapes(List<IDrawObject> list0, bool bool6)
        {
            lock (setShapesLock)
            {
                ZoomNormal(bool6: false);
                bool canCapture = DataModel.UndoRedoBuffer.CanCapture;
                DataModel.UndoRedoBuffer.CanCapture = false;
                if (bool6)
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list0);
                    UnitPoint unitPoint_0 = default;
                    ref UnitPoint reference = ref unitPoint_0;
                    reference = new UnitPoint(0.0 - boundingRectangle.X, 0.0 - boundingRectangle.Y);
                    ArgumentNullException.ThrowIfNull(list0);
                    list0.ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.Move(unitPoint_0);
                    });
                    DataModel.AddObjects(DataModel.ActiveLayer, list0);
                }
                else
                {
                    DataModel.AddObjects(DataModel.ActiveLayer, list0);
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
            Method14();
        }

        internal void OnMouseMove(PointF position)
        {
            try
            {
                if (bool_4)
                {
                    UnitPoint unitPoint_ = CoOrdinateHelper.ToUnit(position);
                    UpdateMouseHoverList(unitPoint_);
                    unitPoint_ = Method38(unitPoint_);
                    MousePoint = unitPoint_;
                    CurrentCommand.Execute(MousePoint, CommandEnums.CommandSenderType.MouseMove);
                    bool hasSnapPointHover = DataModel.SnapPointLayer.Objects.Any(idrawObject_0 => idrawObject_0.IsMouseHover);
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
                    Method40();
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
            Method18(MousePoint, ref selectedObjects, ref rectangleF_);
            List<IDrawObject> hitList = selectedObjects ?? dataModel_0.GetHitObjects(this, MousePoint);
            if (this is CadCanvas)
            {
                _ = hitList.RemoveAll(shape => !shape.CanEditInCad);
            }

            if (this is CamCanvas)
            {
                List<CAMShapeTool> list = [.. DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()];
                List<IDrawObject> list2 = [.. hitList];
                hitList.Clear();
                for (int i = 0; i < list2.Count; i++)
                {
                    IDrawObject drawObject = list2[i];
                    if (drawObject is CAMShapeTool camshapeTool_0 && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                    {
                        List<CAMShapeTool> list_2 = [.. list.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)];
                        _ = list.RemoveAll(cAMShapeTool => list_2.Any(cAMShapeTool2 => cAMShapeTool2 == cAMShapeTool));
                        _ = hitList.RemoveAll(idrawObject_0 => list_2.Any(cAMShapeTool => cAMShapeTool == idrawObject_0));
                        hitList.AddRange(list_2);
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
            return Method38(pointerPoint);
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
                    SetCommand(new MoveCommand(CommonEnums.eCommandType.Move));
                }
            }
        }

        private bool Method31(DrawingKey key_0)
        {
            List<IDrawObject> list = [.. DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                return false;
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(DataModel.SelectedObjects.ToList());
            UnitPoint unitPoint = new(boundingRectangle.Left, boundingRectangle.Top);
            double num = 1.0 * CommonConstants.MMScan;
            double distance = key_0 is DrawingKey.Left or DrawingKey.Down ? 0.0 - num : num;
            UnitPoint offset;
            if (key_0 is DrawingKey.Left or DrawingKey.Right)
            {
                offset = new UnitPoint(distance, 0.0);
            }
            else if (key_0 is DrawingKey.Up or DrawingKey.Down)
            {
                offset = new UnitPoint(0.0, distance);
            }
            else
            {
                return false;
            }

            AllowDrop = false;
            SetCommand(new MoveCommand(CommonEnums.eCommandType.Move));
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
            if ((CurrentCommand is not DrawCommand || (MCurrentShape != CommonEnums.eShape.PolyLine && MCurrentShape != CommonEnums.eShape.PolyBezierCurve && MCurrentShape != CommonEnums.eShape.Spline)) && CurrentCommand is MoveCommand && modifiers == DrawingKeyModifiers.Control)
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
                    Method4();
                    DoInvalidate();
                    SetCommand(new NoneCommand());
                    SetCurrentOperationStatus(CommonEnums.eOperationStatus.None);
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
                            SetCommand(new MoveCommand(CommonEnums.eCommandType.Move));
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
                    return Method31(key);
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
            }
            return false;
        }

        public System.Drawing.SizeF GetMCanvasSizeInSizeF()
        {
            return new System.Drawing.SizeF((float)MCanvasSize.Width, (float)MCanvasSize.Height);
        }

        public void UpdateMouseHoverList(UnitPoint unitPoint1)
        {
            if (this is not CadCanvas)
            {
                return;
            }
            DataModel.ClearMouseHoverList();
            // RTree.Search already returns an empty list when there is no hit. Iterate
            // it once so every pointer move avoids the extra Any() enumeration.
            foreach (RTreeNode item in DataModel.ActiveLayer.RTree.Search(unitPoint1.XWhole, unitPoint1.YWhole, CoOrdinateSys.GetHitWidth()))
            {
                if (item.Data is not { } data)
                {
                    continue;
                }

                if (data.CanEditInCad && ShapeFinder.Smethod21(this, data, unitPoint1))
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
                    Method34(list, unitPoint_, isReverseRotate);
                }
                else
                {
                    Method33(list, unitPoint_, isReverseRotate);
                }
                DoInvalidate();
            }
        }

        private void Method33(List<IDrawObject> list_0, UnitPoint unitPoint_1, bool bool_6)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            double num = Common.RotationAngle;
            if (bool_6)
            {
                num = 0.0 - Common.RotationAngle;
            }
            Dictionary<CompositeDimensionTool, object?> dictionary = [];
            foreach (IDrawObject item in list_0)
            {
                item.RotateShape(num, unitPoint_1);
                item.UpdateInRTree();
            }
            List<CompositeDimensionTool>? allDimensionShapes = GetAllDimensionShapes();
            if (!allDimensionShapes.IsNullOrEmpty())
            {
                foreach (IDrawObject item2 in list_0)
                {
                    List<CompositeDimensionTool> list = DimensionHelper.FindAssociatedDimensions(item2, allDimensionShapes);
                    if (list.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (CompositeDimensionTool item3 in list)
                    {
                        if (!dictionary.ContainsKey(item3))
                        {
                            dictionary.Add(item3, null);
                        }
                    }
                }
                if (!dictionary.IsNullOrEmpty())
                {
                    foreach (CompositeDimensionTool key in dictionary.Keys)
                    {
                        key.RotateDimension(num, unitPoint_1);
                        key.UpdateInRTree();
                    }
                }
            }
            DataModel.UpdateRTree();
            DataModel.UndoRedoBuffer.StartNewCommandBunch();
            DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCAD(num, unitPoint_1, list_0));
            if (!dictionary.IsNullOrEmpty())
            {
                DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCompositeDimension(num, unitPoint_1, [.. dictionary.Keys]));
            }
            DataModel.UndoRedoBuffer.CompleteCommandBunch();
            dictionary.Clear();
        }

        private void Method34(List<IDrawObject> list_0, UnitPoint unitPoint_1, bool bool_6)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            MoveCommand? moveCommand = null;
            bool flag = false;
            if (this is CadCanvas && CurrentCommand is MoveCommand currentMoveCommand)
            {
                moveCommand = currentMoveCommand;
                CommonEnums.eCommandType parentCommandType = currentMoveCommand.ParentCommandType;
                if (parentCommandType is CommonEnums.eCommandType.Move or CommonEnums.eCommandType.Copy)
                {
                    flag = true;
                }
            }
            double num = Common.RotationAngle;
            if (bool_6)
            {
                num = 0.0 - Common.RotationAngle;
            }
            foreach (IDrawObject item in list_0)
            {
                item.RotateShape(num, unitPoint_1);
                if (flag)
                {
                    item.IsRotateObject = true;
                }
            }
            if (moveCommand != null)
            {
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(list_0));
                moveCommand.OffsetToMaintainReferencePointLocation = new UnitPoint(unitPoint_1.X - unitPoint.X, unitPoint_1.Y - unitPoint.Y);
                moveCommand.RotationAngle += num;
                moveCommand.RotationReferencePoint = unitPoint_1;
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
            Method35(SnapPoint);
            SnapPoint = null;
        }

        public void ClearSuggestedSnapPoint()
        {
            ClearSnapPoint();
            SuggestedSnapPoint = null;
        }

        private void Method35(ISnapPoint? isnapPoint_2)
        {
            if (isnapPoint_2 != null && isnapPoint_2.IsAcquired)
            {
                isnapPoint_2.IsAcquired = false;
                DirectXCanvas?.HideCursorImage();
            }
        }

        private ISnapPoint? Method36(UnitPoint unitPoint_1)
        {
            return SuggestedSnapPoint is { } suggested &&
                SnapPointHelper.IsInsideSnapArea(suggested.SnapPoint, unitPoint_1, CoOrdinateSys.CurrentSnapHitWidth)
                ? suggested : null;
        }

        private bool Method37()
        {
            return ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic && (ConfigurationSettings.SnapPointSettings.ExtensionSnapPointEnable || ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable);
        }

        private UnitPoint Method38(UnitPoint unitPoint_1)
        {
            if (!CurrentCommand.CaptureSnapPoint)
            {
                return unitPoint_1;
            }
            bool acquireSnap = false;
            bool retainNearbySnap = false;
            ISnapPoint? previousSnap = SnapPoint;
            double currentSnapHitWidth = CoOrdinateSys.CurrentSnapHitWidth;
            ISnapPoint? candidateSnap = null;
            SuggestedSnapPoint = null;
            SnapPointData? snapPointData = IsAnySnapPointActive ? FindSnapCandidate(unitPoint_1) : null;
            if (snapPointData?.SnapPoint is { } candidate)
            {
                SuggestedSnapPoint = candidate;
                candidateSnap = Method36(unitPoint_1);
                if (candidateSnap != null || snapPointData.Mode == CommonEnums.SnapPointMode.NonCalculative)
                {
                    SuggestedSnapPoint = null;
                }
            }
            ISnapPoint activeSnap = candidateSnap ??
                (SnapPointHelper.IsInsideSnapArea(OriginPoint, unitPoint_1, currentSnapHitWidth)
                    ? new OriginSnapPoint(OriginPoint)
                    : new GridSnapPoint(unitPoint_1));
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
                if (this is CadCanvas && Method37())
                {
                    TemporaryTrackSnapPointHelper.ToggleTrackingForSnap(this, activeSnap);
                }
            }
            else if (!retainNearbySnap)
            {
                Method35(previousSnap);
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
                List<IDrawObject> list2 = [];
                for (int i = 0; i < list.Count; i++)
                {
                    IDrawObject idrawObject_ = list[i];
                    List<CompositeDimensionTool> list3 = DimensionHelper.FindAssociatedDimensions(this, idrawObject_);
                    if (list3.IsNullOrEmpty())
                    {
                        continue;
                    }
                    if (list2.IsNullOrEmpty())
                    {
                        list2.AddRange(list3);
                    }
                    else
                    {
                        for (int j = 0; j < list3.Count; j++)
                        {
                            CompositeDimensionTool dimensionToolV7_0 = list3[j];
                            if (!list2.Exists(drawObject => drawObject == dimensionToolV7_0))
                            {
                                list2.Add(dimensionToolV7_0);
                            }
                        }
                    }
                    list.AddRange(list2);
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

        public void UpdateOriginPoint(UnitPoint unitPoint1)
        {
            Method39(unitPoint1);
        }

        public void SetDefaultOriginPoint()
        {
            Method39(DefaultOriginPoint);
        }

        public bool HasDefaultOriginPoint()
        {
            return OriginPoint.EqualsInPrecision4(DefaultOriginPoint);
        }

        private void Method39(UnitPoint unitPoint_1)
        {
            Dispatcher.EnsureUIThreadSync(() =>
            {
                OriginPoint = unitPoint_1;
                if (DirectXCanvas is CamCanvasControl camSurface)
                {
                    camSurface.SetRulerOrigin(unitPoint_1);
                }
            });
        }

        private void Method40()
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
