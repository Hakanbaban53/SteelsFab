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
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ExceptionHandling;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using AvaloniaDispatcher = Avalonia.Threading.Dispatcher;
using DrawingKey = Avalonia.Input.Key;
using DrawingKeyModifiers = Avalonia.Input.KeyModifiers;
using SheetDimensions = SteelsCAM.DrawingGeometry.SizeF;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using netDxf.Units;
using Avalonia;

namespace SteelsCAM.CadCam.Canvases
{
    public abstract class CommonCanvas : ICanvas
    {
        public delegate void MouseLeftButtonUpCallBackDelegate();

        public delegate void DelegateSetDrawingInputControl(CommonEnums.eShape eShape_0, CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0);

        public delegate void DelegateSetOtherInputControl(CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0);

        public delegate UcDrawingInputControlBase DelegateGetDrawingInputControl();

        public delegate void DelegateShowDrawingInputControl(UnitPoint point_0);

        public delegate void DelegateHideDrawingInputControl();


        public class ObjectForCorrectContour
        {
            public IDrawObject Shape;

            public UnitPoint StartPoint = UnitPoint.Empty;

            public UnitPoint EndPoint = UnitPoint.Empty;

            public UnitPoint Point = UnitPoint.Empty;

            public bool ChangeStartPoint;
        }

        public class MeetShapesPair
        {
            public ObjectForCorrectContour First;

            public ObjectForCorrectContour Second;
        }

        [CompilerGenerated]
        private sealed class Class2290
        {
            private sealed class Class2291
            {
                public Class2290 class2290_0;

                public CAMShapeTool camshapeTool_0;

                public bool method_0(CAMShapeTool camshapeTool_1)
                {
                    return camshapeTool_1 == camshapeTool_0;
                }
            }

            private sealed class Class2292
            {
                public Class2290 class2290_0;

                public IDrawObject idrawObject_0;

                public bool method_0(CAMShapeTool camshapeTool_0)
                {
                    return camshapeTool_0 == idrawObject_0;
                }
            }

            public CAMShapeTool camshapeTool_0;

            public List<CAMShapeTool> list_0;

            public bool method_0(CAMShapeTool camshapeTool_1)
            {
                return camshapeTool_1.CommoncutGroupId == camshapeTool_0.CommoncutGroupId;
            }

            public bool method_1(CAMShapeTool camshapeTool_1)
            {
                return list_0.Any((CAMShapeTool cAMShapeTool) => cAMShapeTool == camshapeTool_1);
            }
        }

        private MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate_0;

        public DelegateSetDrawingInputControl SetDrawingInputControl;

        public DelegateSetOtherInputControl SetOtherInputControl;

        public DelegateGetDrawingInputControl GetDrawingInputControl;

        public DelegateShowDrawingInputControl ShowDrawingInputControl;

        public DelegateHideDrawingInputControl HideDrawingInputControl;

        private ICommand icommand_0;

        private string string_0;

        private ICommand icommand_1;

        private string string_1;

        private bool bool_0;

        private bool bool_1;

        private DataModel dataModel_0;

        private string string_2 = "DEFAULT_FILE_NAME";

        private bool bool_2 = true;

        private bool bool_4 = true;
        private DateTime lastMouseMoveErrorUtc;

        protected CommonEnums.eCommandType MCommandType;

        protected PointF MMouseDownPoint;

        protected IDrawObject MNewDrawingObject;

        protected IDrawObject currentBevelCamShape;


        protected FrmInputDialog MFormInputDialog;

        public CommonEnums.eShape MCurrentShape;

        public CanvasCommandHelper MCommandHelper;

        public CoOrdinateHelper MCoOrdinateSystem;

        public object mOther1;

        public SheetDimensions MCanvasSize;


        public Configuration ObjConfiguration = Configuration.GetConfigurationCloned();

        public SelectionRectangle MSelectionRectangle;

        public ISnapPoint SnapPoint;

        public ResourceManager objResourceManager = CustomResourceManager.CResourceManager();

        public ResourceManager objStatusBarMessagesResourceManager = CustomResourceManager.StatusBarMessagesResourceManager();

        public CultureInfo CurrentUICulture = Thread.CurrentThread.CurrentUICulture;

        internal CanvasOperationArgs canvasOperationArgs_0;

        private EventHandler eventHandler_0;

        private EventHandler eventHandler_1;

        private EventHandler eventHandler_2;
        private bool suppressCommandChanged;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private bool bool_5;

        [CompilerGenerated]
        private ISnapPoint isnapPoint_1;

        [CompilerGenerated]
        private CommonEnums.eOperationStatus eOperationStatus_0;

        [CompilerGenerated]
        private string string_3;

        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [CompilerGenerated]
        private RectangleF rectangleF_1;

        public abstract CommonEnums.CanvasType Type { get; }

        public DrawingCanvasControl DirectXCanvas { get; set; }

        public CommonEnums.eApplicationMode CurrentApplicationMode { get; set; }

        public CommonEnums.eCommandType ActiveCommandType => MCommandType;

        public BevelCuttingSequence CuttingSequence { get; set; }

        private UnitPoint originPoint = new(0.0, 0.0);

        public UnitPoint DefaultOriginPoint => new(0.0, 0.0);

        public UnitPoint OriginPoint
        {
            get => Dispatcher.Invoke(() => originPoint);
            set
            {
                Dispatcher.VerifyAccess();
                originPoint = value;
            }
        }

        internal AvaloniaDispatcher Dispatcher => AvaloniaDispatcher.UIThread;
        public double Width { get; set; } = double.NaN;
        public double Height { get; set; } = double.NaN;
        public bool AllowDrop { get; set; }

        internal Avalonia.Controls.Window GetOwnerWindow() =>
            Dispatcher.Invoke(() => DirectXCanvas == null
                ? null : Avalonia.Controls.TopLevel.GetTopLevel(DirectXCanvas) as Avalonia.Controls.Window);

        internal DrawingKeyModifiers InputModifiers => DirectXCanvas?.CanvasD2D.InputModifiers ?? DrawingKeyModifiers.None;

        public ICommand PreviousCommand
        {
            get
            {
                return icommand_0;
            }
            protected set
            {
                icommand_0 = value;
            }
        }

        public ICommand CurrentCommand
        {
            get
            {
                return icommand_1 ?? (icommand_1 = new NoneCommand
                {
                    CurrentCanvas = this,
                    CurrentOperationStatus = CommandEnums.CommandStatus.None
                });
            }
            set
            {
                icommand_1 = value;
                DirectXCanvas?.HideCursorToolTip();
                if (!suppressCommandChanged)
                {
                    CommandChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public string CurrentCommandPostfixKey
        {
            get
            {
                return string_1;
            }
            protected set
            {
                string_1 = value;
            }
        }

        public UnitPoint MousePoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public bool CanRotateWithInterval
        {
            get
            {
                return bool_0;
            }
            set
            {
                bool_0 = value;
            }
        }

        public bool CanDrawStraight
        {
            get
            {
                return bool_1;
            }
            set
            {
                bool_1 = value;
            }
        }

        public IDrawObject NewDrawingObject
        {
            get
            {
                return MNewDrawingObject;
            }
            set
            {
                MNewDrawingObject = value;
            }
        }

        public IDrawObject CurrentBevelCamShape
        {
            get
            {
                return currentBevelCamShape;
            }
            set
            {
                currentBevelCamShape = value;
            }
        }

        public CommonEnums.eShape CurrentShape
        {
            get
            {
                return MCurrentShape;
            }
            set
            {
                MCurrentShape = value;
            }
        }

        public bool IsAnySnapPointActive
        {
            [CompilerGenerated]
            get
            {
                return bool_5;
            }
            [CompilerGenerated]
            private set
            {
                bool_5 = value;
            }
        }

        public ISnapPoint SuggestedSnapPoint
        {
            [CompilerGenerated]
            get
            {
                return isnapPoint_1;
            }
            [CompilerGenerated]
            set
            {
                isnapPoint_1 = value;
            }
        }

        public SelectionRectangle SelectionRectangle
        {
            get
            {
                return MSelectionRectangle;
            }
            set
            {
                MSelectionRectangle = value;
            }
        }

        public CommonEnums.eOperationStatus CurrentOperationStatus
        {
            [CompilerGenerated]
            get
            {
                return eOperationStatus_0;
            }
            [CompilerGenerated]
            set
            {
                eOperationStatus_0 = value;
            }
        }

        public CoOrdinateHelper CoOrdinateSys => MCoOrdinateSystem;

        public Action<string> OperationStatus { get; set; }

        public string FileName
        {
            get
            {
                return string_2;
            }
            set
            {
                string_2 = value;
            }
        }

        public IModel DataModel => dataModel_0;

        internal DataModel ExchangeDrawingModel(DataModel replacement)
        {
            DataModel previous = dataModel_0;
            dataModel_0 = replacement;
            return previous;
        }

        public CommonEnums.eCommandType CommandType => MCommandType;

        public object Other1
        {
            get
            {
                return mOther1;
            }
            set
            {
                mOther1 = value;
            }
        }

        public bool IsDirty
        {
            get
            {
                return bool_2;
            }
            set
            {
                bool_2 = value;
            }
        }

        public Configuration ConfigurationSettings => ObjConfiguration;

        public PointF MouseDownPoint => MMouseDownPoint;

        public RectangleF CanvasRect => new(0.0, 0.0, MCanvasSize.Width, MCanvasSize.Height);

        public string NestingGroupId
        {
            [CompilerGenerated]
            get
            {
                return string_3;
            }
            [CompilerGenerated]
            set
            {
                string_3 = value;
            }
        }

        public RectangleF ViewPort
        {
            [CompilerGenerated]
            get
            {
                return rectangleF_0;
            }
            [CompilerGenerated]
            set
            {
                rectangleF_0 = value;
            }
        }

        public CancellationToken CancellationToken { get; set; }

        public RectangleF CanvasRectangle
        {
            [CompilerGenerated]
            get
            {
                return rectangleF_1;
            }
            [CompilerGenerated]
            set
            {
                rectangleF_1 = value;
            }
        }

        public event MouseLeftButtonUpCallBackDelegate HandleMouseLeftButtonUpCallBack
        {
            add
            {
                MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate = mouseLeftButtonUpCallBackDelegate_0;
                MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate2;
                do
                {
                    mouseLeftButtonUpCallBackDelegate2 = mouseLeftButtonUpCallBackDelegate;
                    MouseLeftButtonUpCallBackDelegate value2 = (MouseLeftButtonUpCallBackDelegate)Delegate.Combine(mouseLeftButtonUpCallBackDelegate2, value);
                    mouseLeftButtonUpCallBackDelegate = Interlocked.CompareExchange(ref mouseLeftButtonUpCallBackDelegate_0, value2, mouseLeftButtonUpCallBackDelegate2);
                }
                while ((object)mouseLeftButtonUpCallBackDelegate != mouseLeftButtonUpCallBackDelegate2);
            }
            remove
            {
                MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate = mouseLeftButtonUpCallBackDelegate_0;
                MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate2;
                do
                {
                    mouseLeftButtonUpCallBackDelegate2 = mouseLeftButtonUpCallBackDelegate;
                    MouseLeftButtonUpCallBackDelegate value2 = (MouseLeftButtonUpCallBackDelegate)Delegate.Remove(mouseLeftButtonUpCallBackDelegate2, value);
                    mouseLeftButtonUpCallBackDelegate = Interlocked.CompareExchange(ref mouseLeftButtonUpCallBackDelegate_0, value2, mouseLeftButtonUpCallBackDelegate2);
                }
                while ((object)mouseLeftButtonUpCallBackDelegate != mouseLeftButtonUpCallBackDelegate2);
            }
        }

        public event EventHandler OnManualNestingPartRemoved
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

        public event EventHandler OnCanvasInvalidated
        {
            add
            {
                EventHandler eventHandler = eventHandler_1;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler eventHandler = eventHandler_1;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
        }

        /// <summary>
        /// Raised after the active command has changed through the canvas command API.
        /// </summary>
        public event EventHandler CommandChanged;

        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task<MessageBoxResult>> PresentCommandDialog { get; set; }
        internal Func<PropertyGridForm, Task> PresentPropertyGrid { get; set; }
        internal Func<InvalidCAxisWarning, Task> PresentInvalidCAxisWarning { get; set; }

        internal async Task<bool> EditProperties(CommonEnums.PropertyGridUserControlType type, object input, bool useApplyButton = false)
        {
            PropertyGridForm form = new(type, input, useApplyButton);
            if (PresentPropertyGrid == null)
            {
                return new FrmPropertyGridDialog(form).ShowModal();
            }

            await PresentPropertyGrid(form);
            return form.Accepted;
        }

        internal Task ShowCommandMessage(string message, string title, MessageBoxIcon icon) =>
            ShowCommandDialog(message, title, MessageBoxButtons.Ok, icon);

        internal async Task<MessageBoxResult> ShowCommandDialog(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            if (AvaloniaDispatcher.UIThread.CheckAccess())
            {
                return await Present();
            }

            return await AvaloniaDispatcher.UIThread.InvokeAsync(Present);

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

        private void ShowMissingSelection() => _ = ShowCommandMessage(GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
            GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);

        private bool method_0(ICommand icommand_2)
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

        public void SetCurrentCommandPostfixResourceKey(string string_4)
        {
            CurrentCommandPostfixKey = string_4;
        }

        public virtual void SetCurrentCommandFromPreviousCommand()
        {
        }

        public void RemoveUnnecessaryInformerLayerObjects()
        {
            if (!(this is CadCanvas))
            {
                if (!(CurrentCommand is CommonCutLeadPatternSelectionCommand))
                {
                    GuideTool.RemoveGuideFromCanvas(this, CommonEnums.eShape.CommonCutLeadGuide);
                }
                if (!(CurrentCommand is CommonCutBySelectionCommand))
                {
                    GuideTool.RemoveGuideFromCanvas(this, CommonEnums.eShape.CommonCutGuide);
                }
            }
        }

        public CommonCanvas()
        {
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            string_2 = GetUIMessage("DEFAULT_FILE_NAME");
            MCoOrdinateSystem = new CoOrdinateHelper(this);
        }

        public int CommandTypeToIgnore()
        {
            return 0;
        }

        public virtual ICommand GetCurrentCommand()
        {
            return null;
        }

        private void method_1()
        {
            dataModel_0 = new DataModel();
            method_2();
            method_3();
            MCommandHelper = new CanvasCommandHelper(this);
        }

        private void method_2()
        {
            SetCommand(CommonEnums.eCommandType.Draw);
            MCurrentShape = CommonEnums.eShape.Line;
        }

        private void method_3()
        {
            method_4();
        }

        private void method_4()
        {
        }

        public void SetStatusBarMessage(string string_4)
        {
            Dispatcher.EnsureUIThread(() =>
            {
                if (OperationStatus != null && string_4 != null)
                {
                    string_4 = (string_4 == "IDLE_MODE") ? string.Empty : string_4;
                    OperationStatus(string_4.Trim());
                }
            });
        }

        public void SetStatusBarMessage(string string_4, string string_5)
        {
            string_5 = (string_5 == "IDLE_MODE") ? string.Empty : string_5;
            if (this is CamCanvas)
            {
                CamCanvas wPFCamCanvas = this as CamCanvas;
                if (wPFCamCanvas.RemnantShape != null || !wPFCamCanvas.RemnantShapes.IsNullOrEmpty())
                {
                    double remnantSheetArea = (this as CamCanvas).RemnantSheetArea;
                    if (remnantSheetArea != -1.0)
                    {
                        string text = string.Format("{0}: {1}%", GetStatusBarMessage("REMNANT_SHEET_AREA"), remnantSheetArea);
                        if (!string.IsNullOrEmpty(text))
                        {
                            if (string.IsNullOrEmpty(string_5.Trim()))
                            {
                                string_5 = text;
                            }
                            else
                            {
                                string_5 = $"{string_5} | {text}";
                            }
                        }
                    }
                }
            }
            Dispatcher.EnsureUIThread(() =>
            {
                if (OperationStatus != null)
                {
                    string_4 = string.Empty;
                    string_5 = (!string.IsNullOrEmpty(string_4)) ? $"{string_4} : {string_5}" : string_5;
                    if (string_5 == null)
                    {
                        string_5 = string.Empty;
                    }
                    OperationStatus(string_5.Trim());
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

        public void SetDrawingShape(CommonEnums.eShape eShape_0)
        {
            Focus();
            MNewDrawingObject = null;
            if (eShape_0 == CommonEnums.eShape.Polygon)
            {
                PolygonSides polygonSides = new();
                polygonSides.Sides = 6;
                PolygonSides polygonSides2 = polygonSides;
                Other1 = polygonSides2.Sides;
            }
            if (eShape_0 == CommonEnums.eShape.Text)
            {
                TextString selectedObject = new();
                MFormInputDialog = new FrmInputDialog
                {
                    SelectedObject = selectedObject
                };
                MFormInputDialog.ShowModal();
                if (!MFormInputDialog.IsOkClicked)
                {
                    SetCommand(CommonEnums.eCommandType.Select);
                    CurrentCommand = new NoneCommand();
                    return;
                }
                selectedObject = (TextString)MFormInputDialog.SelectedObject;
                Other1 = selectedObject.Text;
                if (string.IsNullOrEmpty(selectedObject.Text))
                {
                    SetCommand(CommonEnums.eCommandType.Select);
                    CurrentCommand = new NoneCommand();
                    return;
                }
            }
            if (MCurrentShape != eShape_0 || MCommandType != CommonEnums.eCommandType.Draw)
            {
                MCurrentShape = eShape_0;
                MNewDrawingObject = null;
                DataModel.RemoveSelectedObjects();
                DoInvalidate();
                SetCommand(CommonEnums.eCommandType.Draw);
            }
        }

        public void SetCommand(CommonEnums.eCommandType eCommandType_0)
        {
            Focus();
            DirectXCanvas?.HideCursorToolTip();
            method_7(eCommandType_0);
            if (((uint)CommandTypeToIgnore() & (uint)eCommandType_0) == (uint)eCommandType_0)
            {
                MCommandType = CommonEnums.eCommandType.None;
                HideDrawingInputControl?.Invoke();
                method_4();
                CommandChanged?.Invoke(this, EventArgs.Empty);
                return;
            }
            if (MCommandHelper != null)
            {
                MCommandHelper.HandleCancelMove();
            }
            if (eCommandType_0 != CommonEnums.eCommandType.Draw && eCommandType_0 != CommonEnums.eCommandType.Select && eCommandType_0 != CommonEnums.eCommandType.HorizontalDimension && eCommandType_0 != CommonEnums.eCommandType.VerticalDimension && eCommandType_0 != CommonEnums.eCommandType.DiagonalDimension && eCommandType_0 != CommonEnums.eCommandType.EditNode && eCommandType_0 != CommonEnums.eCommandType.AngularDimension && eCommandType_0 != CommonEnums.eCommandType.DiameterDimension && eCommandType_0 != CommonEnums.eCommandType.Trim && eCommandType_0 != CommonEnums.eCommandType.Offset && eCommandType_0 != CommonEnums.eCommandType.MeetLines && eCommandType_0 != CommonEnums.eCommandType.LineToArc && eCommandType_0 != CommonEnums.eCommandType.ZoomWindow && eCommandType_0 != CommonEnums.eCommandType.Edit && eCommandType_0 != CommonEnums.eCommandType.CorrectContours && eCommandType_0 != CommonEnums.eCommandType.DrawRemnant && eCommandType_0 != CommonEnums.eCommandType.DeleteLeadAndAutoGenerate && eCommandType_0 != CommonEnums.eCommandType.ManualCuttingOrder && eCommandType_0 != CommonEnums.eCommandType.ManualNesting && eCommandType_0 != CommonEnums.eCommandType.GroupObjects && eCommandType_0 != CommonEnums.eCommandType.ManualCuttingRepeatOnIdenticalParts && !method_16())
            {
                ShowMissingSelection();
                SetCommand(CommonEnums.eCommandType.Select);
                method_4();
                return;
            }
            if (eCommandType_0 is CommonEnums.eCommandType.Select or CommonEnums.eCommandType.None)
            {
                if (eCommandType_0 == CommonEnums.eCommandType.Select)
                {
                    ClearSnapPoint();
                }

                HideDrawingInputControl?.Invoke();
            }
            MCommandType = eCommandType_0;
            method_4();
            MNewDrawingObject = null;
            DoInvalidate();
            CommandChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetCommand(ICommand icommand_2)
        {
            DirectXCanvas?.HideCursorToolTip();
            method_6(icommand_2);
            if (!method_0(icommand_2))
            {
                return;
            }
            bool flag = CurrentCommand is DrawCommand;
            SetPreviousCommand(icommand_2);
            if (DataModel != null)
            {
                if (DataModel.UndoRedoBuffer.IsCommandBunchStarted)
                {
                    DataModel.UndoRedoBuffer.FlushCommandBunch();
                }
                if (this is CamCanvas)
                {
                    if (icommand_2 is NoneCommand || icommand_2 is SelectCommand)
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
            icommand_2.CurrentCanvas = this;
            if (icommand_2.CanExecute())
            {
                suppressCommandChanged = true;
                try
                {
                    CurrentCommand = icommand_2;
                }
                finally
                {
                    suppressCommandChanged = false;
                }
                NewDrawingObject = null;
                Focus();
                ClearSnapPoint();
                method_4();
                MNewDrawingObject = null;
                if (this is CamCanvas)
                {
                    (this as CamCanvas).SelectedPanel?.SetStaticSheetImage();
                }
                if (!flag || !(CurrentCommand is DrawCommand))
                {
                    TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(this);
                }
                SetCursorAndImage();
                RemoveUnnecessaryInformerLayerObjects();
                CommandChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void method_6(ICommand icommand_2)
        {
            if (this is CamCanvas && !(icommand_2 is BevelCommand) && !(icommand_2 is DeleteBevelCommand))
            {
                if ((this as CamCanvas).IsBevelEdgeSelectionModeOn)
                {
                    (this as CamCanvas).IsBevelEdgeSelectionModeOn = false;
                }
                CurrentBevelCamShape = null;
            }
        }

        private void method_7(CommonEnums.eCommandType eCommandType_0)
        {
            if (this is CamCanvas && eCommandType_0 != CommonEnums.eCommandType.Bevel && eCommandType_0 != CommonEnums.eCommandType.DeleteBevel && (this as CamCanvas).IsBevelEdgeSelectionModeOn)
            {
                (this as CamCanvas).IsBevelEdgeSelectionModeOn = false;
            }
        }

        public void SetCurrentOperationStatus(CommandEnums.CommandStatus commandStatus_0)
        {
            SetStatusBarMessage(" ");
            switch (commandStatus_0)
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
                    SetStatusBarMessage(string.Format(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), ((MeasureDimensionOperationEventArgs)canvasOperationArgs_0).Data.Point1));
                    break;
                case CommandEnums.CommandStatus.DimensionCalculate:
                    {
                        MeasureDimensionOperationEventArgs e2 = (MeasureDimensionOperationEventArgs)canvasOperationArgs_0;
                        switch (e2.Data.DimensionType)
                        {
                            case CommonEnums.DimensionType.Horizontal:
                            case CommonEnums.DimensionType.Vertical:
                            case CommonEnums.DimensionType.Align:
                                SetStatusBarMessage(string.Format(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SECOND_POINT") + ": {1}", e2.Data.Point1, e2.Data.Point2));
                                break;
                            case CommonEnums.DimensionType.Diagonal:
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
                case CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape1:
                    SetStatusBarMessage(CommonFunction.GetUIMessage("SELECT_FIRST_SHAPE"));
                    break;
                case CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape2:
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
                        RotateCadOperationEventArgs e = (RotateCadOperationEventArgs)canvasOperationArgs_0;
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
                case CommandEnums.CommandStatus.CorrectContour_CountContourAndNodes:
                case CommandEnums.CommandStatus.CorrectContour_DoCorrection:
                case CommandEnums.CommandStatus.CopyAsArrayCadInited:
                case CommandEnums.CommandStatus.ScaleEnded:
                case CommandEnums.CommandStatus.MirrorCadInit:
                case CommandEnums.CommandStatus.MirrorCadInited:
                    break;
            }
        }

        public void SetCurrentOperationStatus(CommonEnums.eOperationStatus eOperationStatus_1)
        {
            CurrentOperationStatus = eOperationStatus_1;
            SetStatusBarMessage(" ");
            switch (eOperationStatus_1)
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
                    method_11();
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
                    SetStatusBarMessage(string.Format(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), ((MeasureDimensionOperationEventArgs)canvasOperationArgs_0).Data.Point1));
                    break;
                case CommonEnums.eOperationStatus.DimensionCalculate:
                    {
                        MeasureDimensionOperationEventArgs e = (MeasureDimensionOperationEventArgs)canvasOperationArgs_0;
                        SetStatusBarMessage(string.Format(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SECOND_POINT") + ": {1}", e.Data.Point1, e.Data.Point2));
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
            }
        }

        private void method_8(object sender, EventArgs e)
        {
            foreach (IDrawObject selectedObject in DataModel.SelectedObjects)
            {
                ((CAMShapeTool)selectedObject).GroupId = -1;
            }
        }

        private void method_11()
        {
            switch (CurrentOperationStatus)
            {
                case CommonEnums.eOperationStatus.CorrectContoursStarted:
                    {
                        canvasOperationArgs_0 = new CorrectContoursOperationEventArgs();
                        CorrectContoursOperationEventArgs e2 = canvasOperationArgs_0 as CorrectContoursOperationEventArgs;
                        CorrectContoursOperationData data = smethod_2(0.01);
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
                        RunCorrectContours(e.Data.CorrectionTolerance, DataModel.SelectedObjects.ToList(), bool_6: true);
                        DataModel.RemoveSelectedObjects();
                        SetCurrentOperationStatus(CommonEnums.eOperationStatus.None);
                        SetCommand(CommonEnums.eCommandType.Select);
                        DoInvalidate();
                    }
                    break;
            }
        }

        private static CorrectContoursOperationData smethod_2(double double_0)
        {
            CorrectContoursOperationData correctContoursOperationData = new();
            correctContoursOperationData.CorrectionTolerance = double_0;
            CorrectContoursOperationData dialogInput = DialogHelper.GetDialogInput(correctContoursOperationData);
            CorrectContoursOperationData correctContoursOperationData2 = dialogInput;
            if (correctContoursOperationData2 == null)
            {
                CorrectContoursOperationData correctContoursOperationData3 = new();
                correctContoursOperationData3.CorrectionTolerance = double_0;
                correctContoursOperationData2 = correctContoursOperationData3;
            }
            return correctContoursOperationData2;
        }

        private static List<ObjectForCorrectContour> smethod_3(IEnumerable<IDrawObject> ienumerable_0, double double_0)
        {
            List<ObjectForCorrectContour> list = new();
            List<ObjectForCorrectContour> list2 = (from idrawObject_0 in ienumerable_0
                                                   where !idrawObject_0.IsCloseShape
                                                   select new ObjectForCorrectContour
                                                   {
                                                       Shape = idrawObject_0,
                                                       StartPoint = idrawObject_0.ShapeParam.Points[0],
                                                       EndPoint = idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1]
                                                   }).ToList();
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

        public void RunCorrectContours(double double_0, List<IDrawObject> list_0, bool bool_6)
        {
            List<ObjectForCorrectContour> list = smethod_3(list_0, 0.5);
            List<MeetShapesPair> list2 = new();
            Dictionary<int, int> dictionary = new();
            int num = 0;
            while (true)
            {
                if (num < list.Count)
                {
                    if (!dictionary.ContainsKey(num))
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
                            if (UnitPoint.IsConnected(objectForCorrectContour.Point, objectForCorrectContour2.Point, double_0))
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
                        dictionary.Add(num, num);
                        dictionary.Add(num3, num3);
                    }
                    num++;
                    continue;
                }
                if (list2.Count == 0 && list.Count != 0)
                {
                    Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    return;
                }
                bool flag = false;
                foreach (MeetShapesPair item2 in list2)
                {
                    if (!method_13(item2.First, item2.Second))
                    {
                        flag = true;
                    }
                }
                list2.Clear();
                dictionary.Clear();
                list.Clear();
                if (flag)
                {
                    Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
                else if (bool_6)
                {
                    CheckClosedShape();
                }
                return;
            }
            Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private bool method_13(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line)
            {
                return smethod_7(objectForCorrectContour_0, objectForCorrectContour_1);
            }
            if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
            {
                return smethod_8(objectForCorrectContour_0, objectForCorrectContour_1);
            }
            if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
            {
                return smethod_9(objectForCorrectContour_0, objectForCorrectContour_1);
            }
            if (objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine)
            {
                return smethod_9(objectForCorrectContour_1, objectForCorrectContour_0);
            }
            if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
            {
                return smethod_5(objectForCorrectContour_0, objectForCorrectContour_1);
            }
            if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line)
            {
                return smethod_5(objectForCorrectContour_1, objectForCorrectContour_0);
            }
            if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
            {
                return smethod_6(objectForCorrectContour_0, objectForCorrectContour_1);
            }
            if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
            {
                return smethod_6(objectForCorrectContour_1, objectForCorrectContour_0);
            }
            if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
            {
                return smethod_4(objectForCorrectContour_0, objectForCorrectContour_1);
            }
            return false;
        }

        private static bool smethod_4(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            ArcParameter arcParameter = objectForCorrectContour_0.Shape.ShapeParam as ArcParameter;
            ArcParameter arcParameter2 = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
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

        private static bool smethod_5(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
            ArcParameter arcParameter = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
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
            }
            return true;
        }

        private static bool smethod_6(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            PolyLineParameter polyLineParameter = objectForCorrectContour_0.Shape.ShapeParam as PolyLineParameter;
            ArcParameter arcParameter = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
            UnitPoint[] points = polyLineParameter.Points;
            LineParameter lineParameter = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[1], polyLineParameter.Points[0]) : new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 2], polyLineParameter.Points[polyLineParameter.Points.Length - 1]);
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
                        ref UnitPoint reference2 = ref points[points.Length - 1];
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
                            points[points.Length - 1] = unitPoint_;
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
            }
            return true;
        }

        private static bool smethod_7(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
            LineParameter lineParameter2 = objectForCorrectContour_1.Shape.ShapeParam as LineParameter;
            LineParameter lineParameter3 = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter lineParameter4 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint);
            UnitPoint unitPoint = new(lineParameter3.StartPoint);
            UnitPoint unitPoint_ = new(lineParameter3.EndPoint);
            UnitPoint unitPoint_2 = new(lineParameter4.StartPoint);
            UnitPoint unitPoint_3 = new(lineParameter4.EndPoint);
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
            if (unitPoint2 == UnitPoint.Empty)
            {
                UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool_0: true, bool_1: true);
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

        private static bool smethod_8(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            PolyLineParameter polyLineParameter = objectForCorrectContour_0.Shape.ShapeParam as PolyLineParameter;
            LineParameter lineParameter = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 1], polyLineParameter.Points[polyLineParameter.Points.Length - 2]);
            PolyLineParameter polyLineParameter2 = objectForCorrectContour_1.Shape.ShapeParam as PolyLineParameter;
            LineParameter lineParameter2 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(polyLineParameter2.Points[0], polyLineParameter2.Points[1]) : new LineParameter(polyLineParameter2.Points[polyLineParameter2.Points.Length - 1], polyLineParameter2.Points[polyLineParameter2.Points.Length - 2]);
            LineParameter lineParameter3 = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter lineParameter4 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint);
            UnitPoint unitPoint = new(lineParameter3.StartPoint);
            UnitPoint unitPoint_ = new(lineParameter3.EndPoint);
            UnitPoint unitPoint_2 = new(lineParameter4.StartPoint);
            UnitPoint unitPoint_3 = new(lineParameter4.EndPoint);
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
            if (unitPoint2 == UnitPoint.Empty)
            {
                UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool_0: true, bool_1: true);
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
                ref UnitPoint reference2 = ref points[points.Length - 1];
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
                ref UnitPoint reference4 = ref points2[points2.Length - 1];
                reference4 = lineParameter4.EndPoint;
            }
            polyLineParameter2.Points = points2;
            return true;
        }

        private static bool smethod_9(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
        {
            LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
            PolyLineParameter polyLineParameter = objectForCorrectContour_1.Shape.ShapeParam as PolyLineParameter;
            LineParameter lineParameter2 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 1], polyLineParameter.Points[polyLineParameter.Points.Length - 2]);
            LineParameter lineParameter3 = objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint);
            LineParameter lineParameter4 = objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint);
            UnitPoint unitPoint = new(lineParameter3.StartPoint);
            UnitPoint unitPoint_ = new(lineParameter3.EndPoint);
            UnitPoint unitPoint_2 = new(lineParameter4.StartPoint);
            UnitPoint unitPoint_3 = new(lineParameter4.EndPoint);
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
            if (unitPoint2 == UnitPoint.Empty)
            {
                UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool_0: true, bool_1: true);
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

        private void method_14()
        {
            if (!(this is CadCanvas))
            {
                DoInvalidate();
            }
        }

        internal void Focus() => Dispatcher.EnsureUIThread(() => DirectXCanvas?.CanvasD2D.Focus());

        internal void Initialize()
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                method_1();
            }
        }

        protected virtual void RotateShapesWithRightAngle(bool isReverseRotate)
        {
            List<IDrawObject> list = MCommandHelper.mCanvas.DataModel.SelectedObjects.ToList();
            RectangleLight rectangleLight = null;
            UnitPoint empty = UnitPoint.Empty;
            if (list.Count > 0)
            {
                rectangleLight = RectangleHelper.GetBoundingRectangleLight(list);
                empty = new UnitPoint(rectangleLight.Left + rectangleLight.Width / 2.0, rectangleLight.Top + rectangleLight.Height / 2.0);
                if (isReverseRotate)
                {
                    MCommandHelper.HandleRotate(0.0 - Common.RotationAngle, empty, list);
                }
                else
                {
                    MCommandHelper.HandleRotate(Common.RotationAngle, empty, list);
                }
                MCommandHelper.mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                MCommandHelper.mCanvas.DataModel.SetUndoRedoRotatedShapes(MCommandHelper.mCanvas.DataModel.SelectedObjects.Select((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id : (idrawObject_0 as CAMShapeTool).UniqueID).ToList(), isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle, empty);
                DimensionUpdateHelper.ReferencePoint = empty;
                DimensionUpdateHelper.RotationAngle = isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle;
                DimensionUpdateHelper.UpdateDimensions(MCommandHelper.mCanvas, MCommandHelper.mCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate);
                MCommandHelper.mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            list = MCommandHelper.mCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected).ToList();
            if (list.Count == 0)
            {
                DoInvalidate();
                return;
            }
            rectangleLight = RectangleHelper.GetBoundingRectangleLight(list);
            empty = new UnitPoint(rectangleLight.Left + rectangleLight.Width / 2.0, rectangleLight.Top + rectangleLight.Height / 2.0);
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


        public virtual void SetSizeOfCanvas(SheetDimensions size_0)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(size_0.Width);
            ArgumentOutOfRangeException.ThrowIfNegative(size_0.Height);
            MCanvasSize = size_0;
        }

        private bool method_16()
        {
            return DataModel.SelectedCount > 0;
        }

        public void DeleteSelectedObjets()
        {
            if (!method_16())
            {
                ShowMissingSelection();
                SetCommand(CommonEnums.eCommandType.Select);
                return;
            }
            bool flag = false;
            List<CAMShapeTool> list = null;
            if (eventHandler_0 != null)
            {
                list = new List<CAMShapeTool>();
                foreach (CAMShapeTool selectedObject in DataModel.SelectedObjects)
                {
                    list.Add(selectedObject);
                }
                flag = true;
            }
            DataModel.DeleteSelectedObject(DataModel.ActiveLayer);
            if (flag)
            {
                eventHandler_0(list, null);
            }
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

        private void method_18(UnitPoint unitPoint_1, ref List<IDrawObject> list_0, ref RectangleF rectangleF_2)
        {
            if (SelectionRectangle != null)
            {
                rectangleF_2 = SelectionRectangle.ScreenRect();
                RectangleF rectangleF = SelectionRectangle.Selection();
                CommonEnums.SelectionRectangleType type = SelectionRectangle.Type;
                list_0 = (rectangleF != RectangleF.Empty) ? DataModel.GetHitObjects(rectangleF, type) : dataModel_0.GetHitObjects(this, unitPoint_1);
                if (CommandType != CommonEnums.eCommandType.ZoomWindow && !(icommand_1 is ZoomWindowCommand) && !method_19())
                {
                    SelectionRectangle = null;
                }
            }
        }

        private bool method_19()
        {
            if (!(this is CamCanvas wPFCamCanvas))
            {
                return false;
            }
            bool flag = false;
            if (wPFCamCanvas.CurrentCommand is SelectCommand)
            {
                SelectCommand selectCommand = wPFCamCanvas.CurrentCommand as SelectCommand;
                flag = selectCommand.ParentCommand != null && selectCommand.ParentCommand is SetEdgeCutModeCommand;
            }
            if (!wPFCamCanvas.IsBevelEdgeSelectionModeOn && !flag)
            {
                return false;
            }
            return true;
        }

        public void UpdateCanvasOnSizeChange()
        {
            RectangleF rectangleF_ = new(0.0, 0.0, MCanvasSize.Width, MCanvasSize.Height);
            if (!rectangleF_.IsEmpty)
            {
                method_20(rectangleF_);
            }
        }

        private void method_20(RectangleF rectangleF_2)
        {
            MCoOrdinateSystem.SetInitialRectangle(rectangleF_2);
            MCoOrdinateSystem.SetUnitRectangle(new RectangleF((0.0 - rectangleF_2.Width) / 2.0, (0.0 - rectangleF_2.Height) / 2.0, rectangleF_2.Width, rectangleF_2.Height));
        }

        public void ZoomNormal(bool bool_6)
        {
            MCoOrdinateSystem.ZoomNormal();
            if (bool_6)
            {
                DoInvalidate();
            }
        }

        public bool CanDrawNewDrawingObject()
        {
            if (MNewDrawingObject == null)
            {
                return false;
            }
            return true;
        }

        public void DoInvalidate()
        {
            if (eventHandler_1 != null)
            {
                eventHandler_1(this, null);
            }
        }

        public virtual void UpdateConfiguration()
        {
            ObjConfiguration = Configuration.GetConfiguration();
            SetSizeOfCanvas(new SheetDimensions(ObjConfiguration.SheetWidth, ObjConfiguration.SheetHeight));
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            WindowsInputLanguage.Apply(CurrentUICulture);
            DoInvalidate();
        }

        private void method_27(double double_0)
        {
            if (!method_16())
            {
                ShowMissingSelection();
                return;
            }
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(new List<IDrawObject>(DataModel.SelectedObjects), double_0);
            if (closedShapes.Count <= 0)
            {
                Common.ShowMessage(GetUIMessage("CAM_SHAPE_CHECK_EEROR"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            DataModel.RemoveSelectedObjects();
            DataModel.DeselectedAllShapes();
            try
            {
                CAMShapeTool cAMShapeTool = new(closedShapes, MarkingHelper.GetMarkingShapes(DataModel.SelectedObjects.ToList()), OpenShapeHelper.GetOpenShapes(DataModel.SelectedObjects.ToList()));
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    Common.ShowMessage(GetUIMessage("SHAPE_IS_CLOSED"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
            }
            catch (CustomException ex)
            {
                _ = ex.Shapes;
                Common.ShowMessage(ex.Message, GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                Common.ShowMessage(GetUIMessage("CAM_SHAPE_CHECK_EEROR"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        public void CheckClosedShape()
        {
            method_27(0.5);
        }

        public string GetUIMessage(string string_4)
        {
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            return objResourceManager.GetString(string_4, CurrentUICulture);
        }

        public string GetStatusBarMessage(string string_4)
        {
            CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            return objStatusBarMessagesResourceManager.GetString(string_4, CurrentUICulture);
        }

        public CAMShapeTool CreateCAMShape(List<IDrawObject> list_0)
        {
            CAMShapeTool cAMShapeTool = null;
            list_0.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(new List<IDrawObject>(list_0));
            if (closedShapes.Count <= 0)
            {
                return cAMShapeTool;
            }
            try
            {
                CAMShapeTool cAMShapeTool2 = new(closedShapes, MarkingHelper.GetMarkingShapes(list_0), OpenShapeHelper.GetOpenShapes(list_0));
                return (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null) ? cAMShapeTool2 : cAMShapeTool;
            }
            catch (Exception)
            {
                return cAMShapeTool;
            }
        }

        internal bool SaveCadCommon(ref string string_4, out string splineNotice, List<IDrawObject> list_0 = null)
        {
            splineNotice = null;
            string extension = Path.GetExtension(FileName)?.ToUpperInvariant();
            CommonEnums.FileExtension[] types = extension switch
            {
                ".PIPE" => new[] { CommonEnums.FileExtension.PIPE, CommonEnums.FileExtension.DXF },
                ".CCA" => new[] { CommonEnums.FileExtension.LegacyCca, CommonEnums.FileExtension.DXF },
                _ => new[] { CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.LegacyCca }
            };
            bool hasExistingFile = File.Exists(FileName);
            string directory = hasExistingFile ? Path.GetDirectoryName(FileName) : ConfigurationSettings.OpenFileDialogFolderPath;
            string name = extension == ".PIPE" || hasExistingFile ? Path.GetFileNameWithoutExtension(FileName) : string.Empty;
            string selectedFile = FileManager.SelectSaveFile(directory, name, types);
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
            catch (Exception ex)
            {
                ExceptionHelper.LogError(ex);
                Common.ShowMessage(ex.Message, "CCA_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            return false;
        }

        internal void AddAssociatedDrawingDimensions(List<IDrawObject> shapes)
        {
            List<IDrawObject> dimensions = shapes.SelectMany(shape => DimensionHelper.FindAssociatedDimensions(this, shape))
                .Except(shapes).ToList();
            shapes.AddRange(dimensions);
        }

        public bool Save()
        {
            if (FileName == GetUIMessage("DEFAULT_FILE_NAME"))
            {
                SaveFileDialogWithPreview saveFileDialogWithPreview = new(CurrentApplicationMode, CommonEnums.FileExtension.CCA);
                saveFileDialogWithPreview.FileName = FileName;
                saveFileDialogWithPreview.InitialDirectory = Path.GetDirectoryName(FileName);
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
            catch (Exception ex)
            {
                ExceptionHelper.LogError(ex);
                Common.ShowMessage(ex.Message, "CCA_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            return false;
        }

        public void Open()
        {
            string fileName = FileManager.SelectFile(CommonEnums.FileExtension.LegacyCca);
            if (fileName != null)
            {
                if (!File.Exists(fileName))
                {
                    Common.ShowMessage("FILE_NOT_FOUND", "CCA_FILE_IMPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                DataModel.DeleteAllObject();
                try
                {
                    SetShapes(DataModel.Open(fileName), bool_6: false);
                    DataModel.UndoRedoBuffer.Dirty = false;
                    IsDirty = false;
                }
                catch (Exception ex)
                {
                    Common.ShowMessage(ex.Message, "CCA_FILE_IMPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                FileName = fileName;
            }
            DoInvalidate();
        }

        public bool SaveDXF(bool bool_6)
        {
            if (!FileName.Contains(GetUIMessage("DXF_FILE_EXT")) || bool_6)
            {
                Path.GetDirectoryName(FileName);
                Path.GetFileName(FileName);
            }
            try
            {
                DataModel.Save(FileName);
                IsDirty = false;
                SetCommand(new SelectCommand());
                return true;
            }
            catch (Exception ex)
            {
                ExceptionHelper.LogError(ex);
                Common.ShowMessage(ex.Message, "DXF_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            return false;
        }

        public void ReadImageFile(string string_4)
        {
            if (string.IsNullOrEmpty(string_4))
            {
                Common.ShowMessage("DIRECTORY_PATH_ERROR", "IMAGE", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (!File.Exists(string_4))
            {
                Common.ShowMessage("FILE_NOT_FOUND", "IMAGE", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            Size size = Class1276.GetCadImageSize(string_4);
            SelectionRectangle = new SelectionRectangle(new UnitPoint(0.0, 0.0))
            {
                EndPoint = MousePoint + new UnitPoint(size.Width, size.Height)
            };
            if (File.Exists(string_4))
            {
                if (Class1276.smethod_1(string_4))
                {
                    (this as CadCanvas).AddCadImage(string_4, SelectionRectangle.Selection());
                }
                if (SelectionRectangle != null)
                {
                    SelectionRectangle.Reset();
                }
                SetCommand(new NoneCommand());
                DoInvalidate();
            }
        }

        internal async Task<bool> ReadDXFAsync(string path, Func<RectangleF, DrawingUnits, DrawingUnits?> resolveMissingUnits)
        {
            BusyIndicatorManager progress = DirectXCanvas?.ProgressOverlay;
            if (CancellationToken.CanBeCanceled || progress?.IsBusy == true)
            {
                return false;
            }

            string title = CommonFunction.GetUIMessage("DXF_FILE_IMPORT");
            using CancellationTokenSource cancellation = new();
            EventHandler cancel = (_, _) => cancellation.Cancel();
            IModel model = DataModel;
            IUndoRedoBase undo = model.UndoRedoBuffer.GetLastUndoCommand();
            IUndoRedoBase redo = model.UndoRedoBuffer.GetLastRedoCommand();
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

                            global::netDxf.Units.DrawingUnits? choice = resolveMissingUnits(bounds, target);
                            if (!choice.HasValue)
                            {
                                cancellation.Cancel();
                            }

                            return choice;
                        }).GetAwaiter().GetResult()),
                    cancellation.Token);
                cancellation.Token.ThrowIfCancellationRequested();
                if (DataModel != model || FileName != currentPath || model.UndoRedoBuffer.GetLastUndoCommand() != undo ||
                    model.UndoRedoBuffer.GetLastRedoCommand() != redo)
                {
                    return false;
                }

                if (geometry.IsNullOrEmpty())
                {
                    Common.ShowMessage("INVALID_OPERATION", title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return false;
                }
                ApplyOpenedDxf(path, geometry);
                return true;
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                return false;
            }
            catch (Exception error)
            {
                ExceptionHelper.LogError(error);
                if (!cancellation.IsCancellationRequested)
                {
                    Common.ShowMessage(error.Message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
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
                Common.ShowMessage("FILE_NOT_FOUND", title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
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
                    Common.ShowMessage("INVALID_OPERATION", title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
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
            catch (Exception ex)
            {
                ExceptionHelper.LogError(ex);
                Common.ShowMessage(ex.Message, title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
                SetCommand(CommonEnums.eCommandType.Select);
            }
        }

        private void ApplyOpenedDxf(string path, List<IDrawObject> geometry)
        {
            DataModel.DeleteAllObject();
            DataModel.UndoRedoBuffer.Clear();
            SetShapes(geometry, bool_6: true);
            FileName = path;
            DataModel.UndoRedoBuffer.Dirty = false;
            IsDirty = false;
            UpdateCanvasOnSizeChange();
            SetCommand(CommonEnums.eCommandType.Select);
        }

        internal async Task<bool> ReadCcaAsync(string path, Func<Task<bool>> confirmReplacement = null)
        {
            string title = GetUIMessage("CCA_FILE_IMPORT");
            if (!File.Exists(path))
            {
                await ShowCommandMessage(GetUIMessage("FILE_NOT_FOUND"), title, MessageBoxIcon.Error);
                return false;
            }
            try
            {
                List<IDrawObject> geometry = new CCAImportExport().OpenDrawing(path);
                if (geometry.IsNullOrEmpty())
                {
                    await ShowCommandMessage(GetUIMessage("INVALID_OPERATION"), title, MessageBoxIcon.Error);
                    return false;
                }
                if (confirmReplacement != null && !await confirmReplacement())
                {
                    return false;
                }

                DataModel.DeleteAllObject();
                DataModel.UndoRedoBuffer.Clear();
                SetShapes(geometry, bool_6: false);
                FileName = path;
                DataModel.UndoRedoBuffer.Dirty = false;
                IsDirty = false;
            }
            catch (Exception ex)
            {
                ExceptionHelper.LogError(ex);
                await ShowCommandMessage(ex.Message, title, MessageBoxIcon.Error);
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
            SetShapes(geometry, bool_6: false);
            FileName = path;
            DataModel.UndoRedoBuffer.Dirty = false;
            IsDirty = false;
            SetCommand(CommonEnums.eCommandType.Select);
        }

        public void SetShapes(List<IDrawObject> list_0, bool bool_6)
        {
            lock (this)
            {
                ZoomNormal(bool_6: false);
                bool canCapture = DataModel.UndoRedoBuffer.CanCapture;
                DataModel.UndoRedoBuffer.CanCapture = false;
                if (bool_6)
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
                    UnitPoint unitPoint_0 = default;
                    ref UnitPoint reference = ref unitPoint_0;
                    reference = new UnitPoint(0.0 - boundingRectangle.X, 0.0 - boundingRectangle.Y);
                    list_0.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(unitPoint_0);
                    });
                    DataModel.AddObjects(DataModel.ActiveLayer, list_0);
                }
                else
                {
                    DataModel.AddObjects(DataModel.ActiveLayer, list_0);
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
            method_14();
        }

        internal void OnMouseMove(PointF position)
        {
            try
            {
                if (bool_4)
                {
                    UnitPoint unitPoint_ = MCoOrdinateSystem.ToUnit(position);
                    UpdateMouseHoverList(unitPoint_);
                    unitPoint_ = method_38(unitPoint_);
                    MousePoint = unitPoint_;
                    CurrentCommand.Execute(MousePoint, CommandEnums.CommandSenderType.MouseMove);
                    bool hasSnapPointHover = DataModel.SnapPointLayer.Objects.Any((IDrawObject idrawObject_0) => idrawObject_0.IsMouseHover);
                    if (hasSnapPointHover)
                    {
                        DirectXCanvas?.HideCursorToolTip();
                    }
                    else if (this is CadCanvas cadCanvas && DirectXCanvas != null)
                    {
                        string previewDetails = cadCanvas.GetDrawingPreviewDetails();
                        if (!string.IsNullOrWhiteSpace(previewDetails))
                        {
                            DirectXCanvas.ShowCursorToolTip(MousePoint, previewDetails);
                        }
                    }
                    method_40();
                }
            }
            catch (Exception error)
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
            if (GetType().Name.ToUpper() == "SIMULATORCANVAS")
            {
                return;
            }
            List<IDrawObject> list_ = null;
            RectangleF rectangleF_ = RectangleF.Empty;
            MMouseDownPoint = position;
            MousePoint = GetMousePoint(MMouseDownPoint);
            method_18(MousePoint, ref list_, ref rectangleF_);
            if (list_ == null)
            {
                list_ = dataModel_0.GetHitObjects(this, MousePoint);
            }
            if (this is CadCanvas)
            {
                list_?.RemoveAll(shape => !shape.CanEditInCad);
            }

            if (this is CamCanvas && list_ != null)
            {
                List<CAMShapeTool> list = DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
                List<IDrawObject> list2 = list_.ToList();
                list_.Clear();
                for (int i = 0; i < list2.Count; i++)
                {
                    IDrawObject drawObject = list2[i];
                    CAMShapeTool camshapeTool_0 = drawObject as CAMShapeTool;
                    if (camshapeTool_0 != null && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                    {
                        List<CAMShapeTool> list_2 = list.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                        list.RemoveAll((CAMShapeTool cAMShapeTool) => list_2.Any((CAMShapeTool cAMShapeTool2) => cAMShapeTool2 == cAMShapeTool));
                        list_.RemoveAll((IDrawObject idrawObject_0) => list_2.Any((CAMShapeTool cAMShapeTool) => cAMShapeTool == idrawObject_0));
                        list_.AddRange(list_2);
                    }
                    else
                    {
                        list_.Add(drawObject);
                    }
                }
            }
            CurrentCommand.Execute(MousePoint, list_, CommandEnums.CommandSenderType.MouseUp);
            if (mouseLeftButtonUpCallBackDelegate_0 != null)
            {
                mouseLeftButtonUpCallBackDelegate_0();
            }
        }

        protected UnitPoint GetMousePoint(PointF pointF_0)
        {
            UnitPoint pointerPoint = MCoOrdinateSystem.ToUnit(pointF_0);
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
            return method_38(pointerPoint);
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
            if (CurrentCommand is SelectCommand && this is CamCanvas && DataModel.SelectedCount > 0)
            {
                SelectCommand selectCommand = CurrentCommand as SelectCommand;
                if ((this as CamCanvas).IsBevelEdgeSelectionModeOn && selectCommand != null && selectCommand.ParentCommand == null)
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

        private bool method_31(DrawingKey key_0)
        {
            List<IDrawObject> list = DataModel.SelectedObjects.ToList();
            if (list.Count == 0)
            {
                return false;
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(DataModel.SelectedObjects.ToList());
            UnitPoint unitPoint = new(boundingRectangle.Left, boundingRectangle.Top);
            double double_ = 0.0;
            double double_2 = 0.0;
            double num = 1.0 * CommonConstants.MMScan;
            switch (key_0)
            {
                default:
                    return false;
                case DrawingKey.Left:
                    double_ = 0.0 - num;
                    break;
                case DrawingKey.Up:
                    double_2 = num;
                    break;
                case DrawingKey.Right:
                    double_ = num;
                    break;
                case DrawingKey.Down:
                    double_2 = 0.0 - num;
                    break;
            }
            AllowDrop = false;
            SetCommand(new MoveCommand(CommonEnums.eCommandType.Move));
            CurrentCommand.Execute(unitPoint, CommandEnums.CommandSenderType.MouseDown);
            UnitPoint mousePoint = unitPoint + new UnitPoint(double_, double_2);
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
            if ((!(CurrentCommand is DrawCommand) || (MCurrentShape != CommonEnums.eShape.PolyLine && MCurrentShape != CommonEnums.eShape.PolyBezierCurve && MCurrentShape != CommonEnums.eShape.Spline)) && CurrentCommand is MoveCommand && modifiers == DrawingKeyModifiers.Control)
            {
                SetCommand(new SelectCommand());
                CurrentCommand.Execute();
            }
            switch (key)
            {
                case DrawingKey.Escape:
                    DirectXCanvas?.HideCursorImage();
                    DirectXCanvas?.HideCursorToolTip();
                    if (HideDrawingInputControl != null)
                    {
                        HideDrawingInputControl();
                    }
                    CurrentCommand.Cancel();
                    SelectionRectangle = null;
                    DeselectShapes();
                    ClearSuggestedSnapPoint();
                    MNewDrawingObject = null;
                    MCommandHelper.HandleCancelMove();
                    DataModel.ClearMouseHoverList();
                    method_4();
                    DoInvalidate();
                    SetCommand(new NoneCommand());
                    SetCurrentOperationStatus(CommonEnums.eOperationStatus.None);
                    Focus();
                    EnableMouseMove();
                    return true;
                case DrawingKey.Enter:
                    bool completedRemnant = false;
                    if (!(CurrentCommand is TrimCommand) && !(CurrentCommand is ExtendCommand))
                    {
                        if (this is CamCanvas && CurrentCommand is RemnantCommand)
                        {
                            RemnantCommand remnantCommand = CurrentCommand as RemnantCommand;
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
                    if (this is CamCanvas)
                    {
                        if ((this as CamCanvas).IsBevelEdgeSelectionModeOn)
                        {
                            SetCommand(new BevelCommand());
                            (CurrentCommand as SelectCommand).ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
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
                    return method_31(key);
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
                    TemporaryTrackSnapPointHelper.smethod_8(this);
                    (CurrentCommand as BaseCommand).ShowCommandStatus();
                    return true;
                case DrawingKey.LeftShift:
                case DrawingKey.RightShift:
                    if (this is CadCanvas)
                    {
                        CanRotateWithInterval = !CanRotateWithInterval;
                        CanDrawStraight = false;
                        if (!ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic)
                        {
                            TemporaryTrackSnapPointHelper.smethod_1(this, SnapPoint, MousePoint);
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
                    TemporaryTrackSnapPointHelper.smethod_0(this);
                    return true;
            }
            return false;
        }

        public System.Drawing.SizeF GetMCanvasSizeInSizeF()
        {
            return new System.Drawing.SizeF((float)MCanvasSize.Width, (float)MCanvasSize.Height);
        }

        public void UpdateMouseHoverList(UnitPoint unitPoint_1)
        {
            if (!(this is CadCanvas))
            {
                return;
            }
            DataModel.ClearMouseHoverList();
            // RTree.Search already returns an empty list when there is no hit. Iterate
            // it once so every pointer move avoids the extra Any() enumeration.
            foreach (RTreeNode item in DataModel.ActiveLayer.RTree.Search(unitPoint_1.XWhole, unitPoint_1.YWhole, CoOrdinateSys.GetHitWidth()))
            {
                IDrawObject data = item.Data;
                if (data.CanEditInCad && ShapeFinder.smethod_21(this, data, unitPoint_1))
                {
                    DataModel.AddToMouseHoverList(data);
                }
            }
        }

        public List<CAMShapeTool> GetSelectedCAMShapes()
        {
            return DataModel.SelectedObjects.Where((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool).Cast<CAMShapeTool>().ToList();
        }

        protected virtual void RotateShapesOnKeyPress(bool isReverseRotate)
        {
            if (this is CadCanvas)
            {
                TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(this);
            }
            bool flag = false;
            List<IDrawObject> list = MCommandHelper.mCanvas.DataModel.SelectedObjects.ToList();
            if (list.IsNullOrEmpty())
            {
                flag = true;
                list = MCommandHelper.mCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected).ToList();
            }
            if (!list.IsNullOrEmpty())
            {
                List<IDrawObject> list_ = list.Where((IDrawObject idrawObject_0) => !(idrawObject_0 is CompositeDimensionTool)).ToList();
                UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(list_));
                if (flag)
                {
                    method_34(list, unitPoint_, isReverseRotate);
                }
                else
                {
                    method_33(list, unitPoint_, isReverseRotate);
                }
                DoInvalidate();
            }
        }

        private void method_33(List<IDrawObject> list_0, UnitPoint unitPoint_1, bool bool_6)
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
            Dictionary<CompositeDimensionTool, object> dictionary = new();
            foreach (IDrawObject item in list_0)
            {
                item.RotateShape(num, unitPoint_1);
                item.UpdateInRTree();
            }
            List<CompositeDimensionTool> allDimensionShapes = GetAllDimensionShapes();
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
                DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCompositeDimension(num, unitPoint_1, dictionary.Keys.ToList()));
            }
            DataModel.UndoRedoBuffer.CompleteCommandBunch();
            dictionary.Clear();
        }

        private void method_34(List<IDrawObject> list_0, UnitPoint unitPoint_1, bool bool_6)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            MoveCommand moveCommand = null;
            bool flag = false;
            if (this is CadCanvas && CurrentCommand is MoveCommand)
            {
                moveCommand = CurrentCommand as MoveCommand;
                CommonEnums.eCommandType parentCommandType = moveCommand.ParentCommandType;
                if (parentCommandType == CommonEnums.eCommandType.Move || parentCommandType == CommonEnums.eCommandType.Copy)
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

        protected void SetCursorDx(CommonEnums.CursorType cursorType_0)
        {
            DirectXCanvas?.CanvasD2D?.SetCursor(cursorType_0);
        }

        public void SetSnapPointStatus()
        {
            IsAnySnapPointActive = ConfigurationSettings.SnapPointSettings.IsAnySnapPointActive();
        }

        public virtual SnapPointData GetSnapPoint(UnitPoint mousePoint)
        {
            return null;
        }

        public virtual CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
        {
            return CommonEnums.SnapPointMode.None;
        }

        public void ClearSnapPoint()
        {
            method_35(SnapPoint);
            SnapPoint = null;
        }

        public void ClearSuggestedSnapPoint()
        {
            ClearSnapPoint();
            SuggestedSnapPoint = null;
        }

        private void method_35(ISnapPoint isnapPoint_2)
        {
            if (isnapPoint_2 != null && isnapPoint_2.IsAcquired)
            {
                isnapPoint_2.IsAcquired = false;
                DirectXCanvas?.HideCursorImage();
            }
        }

        private ISnapPoint method_36(UnitPoint unitPoint_1)
        {
            if (SuggestedSnapPoint == null)
            {
                return null;
            }

            if (SnapPointHelper.smethod_0(SuggestedSnapPoint.SnapPoint, unitPoint_1, CoOrdinateSys.CurrentSnapHitWidth))
            {
                return SuggestedSnapPoint;
            }
            return null;
        }

        private bool method_37()
        {
            if (ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic && (ConfigurationSettings.SnapPointSettings.ExtensionSnapPointEnable || ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable))
            {
                return true;
            }
            return false;
        }

        private UnitPoint method_38(UnitPoint unitPoint_1)
        {
            if (!CurrentCommand.CaptureSnapPoint)
            {
                return unitPoint_1;
            }
            bool flag = false;
            bool flag2 = false;
            ISnapPoint snapPoint = SnapPoint;
            double currentSnapHitWidth = CoOrdinateSys.CurrentSnapHitWidth;
            CommonEnums.eApplicationMode eApplicationMode = (!(this is CadCanvas)) ? CommonEnums.eApplicationMode.CAM : CommonEnums.eApplicationMode.CAD;
            ISnapPoint snapPoint2 = null;
            SuggestedSnapPoint = null;
            SnapPointData snapPointData = IsAnySnapPointActive ? GetSnapPoint(unitPoint_1) : null;
            if (snapPointData != null)
            {
                SuggestedSnapPoint = snapPointData.SnapPoint;
                snapPoint2 = method_36(unitPoint_1);
                if (snapPoint2 != null)
                {
                    SuggestedSnapPoint = null;
                }
                if (snapPointData.Mode == CommonEnums.SnapPointMode.NonCalculative)
                {
                    SuggestedSnapPoint = null;
                }
            }
            if (snapPoint2 == null)
            {
                snapPoint2 = (!SnapPointHelper.smethod_0(OriginPoint, unitPoint_1, currentSnapHitWidth)) ? new GridSnapPoint(unitPoint_1) : ((SnapPointBase)new OriginSnapPoint(OriginPoint));
            }
            if (SnapPoint != null)
            {
                if (snapPoint2 != null)
                {
                    bool flag3 = snapPoint2.Type == CommonEnums.SnapPointType.GridSnapPoint;
                    bool flag4 = SnapPoint.Type == CommonEnums.SnapPointType.GridSnapPoint;
                    if (!flag3 && !flag4 && SnapPointHelper.smethod_0(SnapPoint.SnapPoint, snapPoint2.SnapPoint, currentSnapHitWidth))
                    {
                        flag2 = true;
                        snapPoint2 = SnapPoint;
                    }
                    if (snapPoint2.Type == SnapPoint.Type)
                    {
                        if (snapPoint2.SnapPoint != SnapPoint.SnapPoint)
                        {
                            SnapPoint = snapPoint2;
                        }
                    }
                    else
                    {
                        if (!flag3)
                        {
                            flag = true;
                        }
                        SnapPoint = snapPoint2;
                    }
                }
                else
                {
                    SnapPoint = snapPoint2;
                }
            }
            else
            {
                SnapPoint = snapPoint2;
            }
            unitPoint_1 = SnapPoint.SnapPoint;
            if (flag)
            {
                if (DirectXCanvas != null)
                {
                    SnapPoint.IsAcquired = true;
                    DirectXCanvas.ShowCursorImage(SnapPoint.SnapPoint, SnapPoint.Text);
                }
                if (eApplicationMode == CommonEnums.eApplicationMode.CAD && method_37())
                {
                    TemporaryTrackSnapPointHelper.smethod_2(this, SnapPoint);
                }
            }
            else if (!flag2)
            {
                method_35(snapPoint);
            }
            return unitPoint_1;
        }

        public List<CompositeDimensionTool> GetAllDimensionShapes()
        {
            if (DataModel.DimensionLayer.Objects.IsNullOrEmpty())
            {
                return null;
            }
            return DataModel.DimensionLayer.Objects.OfType<CompositeDimensionTool>().ToList();
        }

        public List<IDrawObject> GetAllImages()
        {
            if (DataModel.ImageLayer.Objects.IsNullOrEmpty())
            {
                return null;
            }
            return DataModel.ImageLayer.Objects.ToList();
        }

        public virtual List<IDrawObject> GetObjectsForFitToWindow()
        {
            List<IDrawObject> list = new();
            if (DataModel.SelectedCount > 0)
            {
                list = DataModel.SelectedObjects.ToList();
                List<IDrawObject> list2 = new();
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
                            if (!list2.Exists((IDrawObject drawObject) => drawObject == dimensionToolV7_0))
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

        public virtual List<IDrawObject> GetAllLayerObjects(params CommonEnums.CanvasLayers[] canvasLayers_0)
        {
            List<IDrawObject> list = new();
            if (!canvasLayers_0.Any((CommonEnums.CanvasLayers canvasLayers) => canvasLayers == CommonEnums.CanvasLayers.DimensionLayer))
            {
                List<CompositeDimensionTool> allDimensionShapes = GetAllDimensionShapes();
                if (!allDimensionShapes.IsNullOrEmpty())
                {
                    list.AddRange(allDimensionShapes);
                }
            }
            if (!canvasLayers_0.Any((CommonEnums.CanvasLayers canvasLayers) => canvasLayers == CommonEnums.CanvasLayers.ImageLayer))
            {
                List<IDrawObject> allImages = GetAllImages();
                if (!allImages.IsNullOrEmpty())
                {
                    list.AddRange(allImages);
                }
            }
            list.AddRange(DataModel.DrawingObjects);
            return list;
        }

        public void UpdateOriginPoint(UnitPoint unitPoint_1)
        {
            method_39(unitPoint_1);
        }

        public void SetDefaultOriginPoint()
        {
            method_39(DefaultOriginPoint);
        }

        public bool HasDefaultOriginPoint()
        {
            return OriginPoint.EqualsInPrecision4(DefaultOriginPoint);
        }

        private void method_39(UnitPoint unitPoint_1)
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

        private void method_40()
        {
            if (ShowDrawingInputControl != null && SnapPoint != null)
            {
                ShowDrawingInputControl(SnapPoint.SnapPoint);
            }
            else if (HideDrawingInputControl != null)
            {
                HideDrawingInputControl();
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
