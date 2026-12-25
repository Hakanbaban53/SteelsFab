using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Rendering;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Threading;
using Key = Avalonia.Input.Key;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using Avalonia.Threading;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Sheets;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MoveCommand : BaseCommand
    {
        private class MoveInput
        {
            private UnitPoint unitPoint;

            private double distance;

            private double angle;

            public UnitPoint Origin
            {
                get => unitPoint;
                set
                {
                    unitPoint = value;
                    X = unitPoint.X;
                    Y = unitPoint.Y;
                }
            }

            public double X
            {
                get => unitPoint.X; set => unitPoint = new UnitPoint(value.RoundToThreePrecision(), unitPoint.YWhole.RoundToThreePrecision());
            }

            public double Y
            {
                get => unitPoint.Y; set => unitPoint = new UnitPoint(unitPoint.XWhole.RoundToThreePrecision(), value.RoundToThreePrecision());
            }

            [LocalizedDescription("Distance_Between")]
            [LocCategory("")]
            [LocalizedDisplayName("Distance_Between")]
            public double Distance
            {
                get => distance; set => distance = value.RoundToThreePrecision();
            }

            [LocalizedDisplayName("Angle")]
            [LocalizedDescription("Angle")]
            [LocCategory("")]
            public double Angle
            {
                get => angle; set => angle = value.RoundToThreePrecision();
            }

            public MoveInput()
            {
            }

            public MoveInput(UnitPoint origin, double distance, double angle)
            {
                unitPoint = origin;
                this.distance = distance;
                this.angle = angle;
            }
        }

        private CommonCanvas? commonCanvas;

        private UcDrawingInputControlBase? inputControl;

        private bool rotating;

        private UnitPoint shadowRotationCenter = UnitPoint.Empty;

        private UnitPoint rotationCenter = UnitPoint.Empty;

        public CrossSheetCommands? CrossSheetCommandHelper { get; set; }

        private EventHandler? manualNestingPartCopied;

        private EventHandler? groupingCompleted;


        private EventHandler? connectedShapeFittingCompleted;
        private UnitPoint rotationReferencePoint;

        private UnitPoint mousePointAtTypeOfRotation;

        private UnitPoint referencePointOffset;

        private bool MCanShowMoveCursor { get; set; }

        public CommonEnums.ECommandType ParentCommandType { get; set; }

        public MoveParameter CommandParam { get; set; }

        public override CommonCanvas CurrentCanvas
        {
            get => commonCanvas ?? throw new InvalidOperationException("The move command is not attached to a canvas.");
            set
            {
                commonCanvas = value;
                EnableSnapOnCadCanvas();
            }
        }

        public double RotationAngle { get; set; }

        public UnitPoint RotationReferencePoint
        {
            get => rotationReferencePoint;
            set => rotationReferencePoint = value;
        }

        public UnitPoint MousePointAtTypeOfRotation
        {
            get => mousePointAtTypeOfRotation;
            set => mousePointAtTypeOfRotation = value;
        }

        public UnitPoint OffsetToMaintainReferencePointLocation
        {
            get => referencePointOffset;
            set => referencePointOffset = value;
        }

        public event EventHandler OnManualNestingPartCopied
        {
            add
            {
                EventHandler? eventHandler = manualNestingPartCopied;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref manualNestingPartCopied, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = manualNestingPartCopied;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref manualNestingPartCopied, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public event EventHandler OnGroupingCompleted
        {
            add
            {
                EventHandler? eventHandler = groupingCompleted;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref groupingCompleted, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = groupingCompleted;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref groupingCompleted, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public event EventHandler OnConnectedShapeFittingCompleted
        {
            add
            {
                EventHandler? eventHandler = connectedShapeFittingCompleted;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref connectedShapeFittingCompleted, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = connectedShapeFittingCompleted;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref connectedShapeFittingCompleted, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public MoveCommand(CommonEnums.ECommandType parentCommandType)
        {
            CaptureSnapPoint = true;
            CommandParam = new MoveParameter();
            ParentCommandType = parentCommandType;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public MoveCommand(CommonEnums.ECommandType parentCommandType, UcDrawingInputControlBase? inputControl)
        {
            CommandParam = new MoveParameter();
            ParentCommandType = parentCommandType;
            CanCompleteExecution = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            this.inputControl = inputControl;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            if (!HasSelection())
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    HandleClick(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    HandleMouseMove(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            if (!HasSelection())
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CommandParam.MousePoint = mousePoint;
            MousePoint = mousePoint;
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    HandleClick(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    HandleMouseMove(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseDownRight:
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                    PromptForDistanceAndAngle(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseUp:
                default:
                    break;
            }
            CurrentCanvas.DoInvalidate();
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            if (!HasSelection())
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CommandParam.MousePoint = mousePoint;
            MousePoint = mousePoint;
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    HandleClick(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    HandleMouseMove(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseDownRight:
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                    PromptForDistanceAndAngle(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseUp:
                default:
                    break;
            }
            CurrentCanvas.DoInvalidate();
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key)
        {
            if (CanExecute())
            {
                CommandParam.MousePoint = mousePoint;
                MousePoint = mousePoint;
                if (keySenderType == CommandEnums.KeySenderType.KeyDown)
                {
                    HandleKey(key);
                }
            }
        }

        public override void ShowCommandStatus()
        {
            string message = string.Empty;
            string title = string.Empty;
            if (ParentCommandType == CommonEnums.ECommandType.Move)
            {
                title = CurrentCanvas.GetStatusBarMessage("MOVESHAPE");
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.OperationFailed:
                        message = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                        break;
                    case CommandEnums.CommandStatusExtended.Step1:
                        message = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        message = CurrentCanvas.GetStatusBarMessage("RIGHT_CLICK_THE_MOUSE");
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        message = CurrentCanvas.GetStatusBarMessage("INPUT_DISTANCE_AND_ANGLE");
                        break;
                    case CommandEnums.CommandStatusExtended.None:
                    case CommandEnums.CommandStatusExtended.Select:
                    case CommandEnums.CommandStatusExtended.EditProperty:
                    case CommandEnums.CommandStatusExtended.Step4:
                    default:
                        break;
                }
            }
            if (ParentCommandType == CommonEnums.ECommandType.Copy)
            {
                title = CurrentCanvas.GetStatusBarMessage("COPYSHAPE");
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.OperationFailed:
                        message = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                        break;
                    case CommandEnums.CommandStatusExtended.Step1:
                        message = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        message = CurrentCanvas.GetStatusBarMessage("RIGHT_CLICK_THE_MOUSE");
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        message = CurrentCanvas.GetStatusBarMessage("INPUT_DISTANCE_BETWEEN_ANGLE");
                        break;
                    case CommandEnums.CommandStatusExtended.None:
                    case CommandEnums.CommandStatusExtended.Select:
                    case CommandEnums.CommandStatusExtended.EditProperty:
                    case CommandEnums.CommandStatusExtended.Step4:
                    default:
                        break;
                }
            }
            CurrentCanvas.SetStatusBarMessage(title, message);
        }

        public override void Complete()
        {
            HandleKey(Key.Enter);
        }

        public override void Cancel()
        {
            CleanUp();
        }

        public void ToggleRotation()
        {
            rotating = !rotating;
            if (rotating)
            {
                if (HasNoShadowCopies())
                {
                    CurrentCanvas.SetCommand(new RotateCommand(bool4: true));
                    CurrentCanvas.SetCursor(CommonEnums.CursorType.Rotate);
                    return;
                }
                CurrentCanvas.SetCursor(CommonEnums.CursorType.Rotate);
                shadowRotationCenter = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes));
                rotationCenter = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.CopyOfCAMShapes));
                CreateGuideLine(rotationCenter, MousePoint);
                return;
            }
            MovingCamShapeData movingCamShapeData = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData;
            CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach(camShape =>
            {
                CanvasCommandHelper.MoveExceptOuter(camShape, movingCamShapeData.Offset);
                camShape.UpdateMeasurementsAndLocation();
            });
            CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach(camShape =>
            {
                CanvasCommandHelper.MoveExceptOuter(camShape, movingCamShapeData.ShadowOffset);
                camShape.UpdateMeasurementsAndLocation();
            });
            ApplyRotationToCopies();
            CurrentCanvas.SetCursor(CommonEnums.CursorType.Move);
            shadowRotationCenter = UnitPoint.Empty;
            rotationCenter = UnitPoint.Empty;
            DeleteGuideLine();
            if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry is TempCamLayerGeometry tempCamLayerGeometry)
            {
                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Method_1();
                tempCamLayerGeometry.UpdateGeometry();
            }
            CurrentCanvas.DoInvalidate();
        }

        public bool InRotationMode()
        {
            return rotating;
        }

        public bool CanShowMoveCursor()
        {
            return MCanShowMoveCursor;
        }

        private void HandleClick(UnitPoint unitPoint)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                unitPoint = SnapToAngle(unitPoint);
            }
            if (CurrentCanvas is CamCanvas)
            {
                HandleCamClick(unitPoint);
            }
            else
            {
                if (inputControl != null)
                {
                    CommandParam.MousePoint = inputControl.GetMousePoint(CurrentCommandStatusExtended, CommandParam.MousePoint, null);
                }
                CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, ParentCommandType);
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (CurrentCanvas is CadCanvas)
                {
                    CreateGuideLine(CommandParam.MousePoint);
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                    inputControl?.OnMouseLeftButtonDown(CurrentCommandStatusExtended, CommandParam.MousePoint, null);
                }
            }
            else if ((CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 || CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3) && CurrentCanvas is CadCanvas)
            {
                if (ParentCommandType == CommonEnums.ECommandType.Move)
                {
                    DeleteGuideLine();
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                }
                inputControl?.OnCompleteAndRepeate(CurrentCommandStatusExtended);
            }
        }

        private void HandleMouseMove(UnitPoint unitPoint)
        {
            unitPoint = SnapToAngle(unitPoint);
            if (CurrentCanvas is CamCanvas)
            {
                HandleCamMouseMove(CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes, unitPoint);
                return;
            }
            if (inputControl != null)
            {
                unitPoint = inputControl.GetMousePoint(CurrentCommandStatusExtended, unitPoint, null);
            }
            _ = CurrentCanvas.MCommandHelper.HandleMouseMoveForMoveQuick(unitPoint);
            UpdateGuideLine(bool3: false, unitPoint);
        }

        private void HandleKey(Key key)
        {
            if (key == Key.Enter && inputControl != null)
            {
                inputControl.OnKeyDown(CurrentCommandStatusExtended, CommandParam.MousePoint, null, Key.Enter);
                if (inputControl.CanCompleteOnKeyDown())
                {
                    HandleMouseMove(CommandParam.MousePoint);
                    HandleClick(CommandParam.MousePoint);
                }
                else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && inputControl.CanStartOnKeyDown())
                {
                    UnitPoint mousePoint = CommandParam.MousePoint;
                    HandleClick(CommandParam.MousePoint);
                    HandleMouseMove(mousePoint);
                }
            }
        }

        private void PromptForDistanceAndAngle(UnitPoint clickPoint)
        {
            if ((ParentCommandType != CommonEnums.ECommandType.Copy && ParentCommandType != CommonEnums.ECommandType.Move) || CurrentCanvas is not CadCanvas)
            {
                return;
            }
            CurrentCanvas.MCommandHelper.OriginPoint = clickPoint;
            UnitPoint originPoint = CurrentCanvas.MCommandHelper.OriginPoint;
            UnitPoint mousePoint = clickPoint;
            double distance = PointHelper.Distance(originPoint, mousePoint);
            double degrees = LineHelper.LineAngle(originPoint, mousePoint);
            RectangleF originalBounds = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstOriginals);
            originPoint = new UnitPoint(originalBounds.Left, originalBounds.Top);
            MoveInput input = new(originPoint, distance, degrees);
            MoveInput? result = DialogHelper.GetDialogInputV2(input);
            if (result == null)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                HandleMouseMove(mousePoint);
                return;
            }
            if (CurrentCanvas.MCommandHelper.LstOriginals.Count == 0 && (ParentCommandType == CommonEnums.ECommandType.Copy || ParentCommandType == CommonEnums.ECommandType.Move))
            {
                foreach (IDrawObject selectedObject in CurrentCanvas.DataModel.SelectedObjects)
                {
                    CurrentCanvas.MCommandHelper.LstOriginals.Add(selectedObject);
                    IDrawObject drawObject = selectedObject.Clone();
                    CurrentCanvas.MCommandHelper.LstCopy.Add(drawObject);
                    CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, drawObject);
                }
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                CurrentCanvas.MCommandHelper.OriginPoint = clickPoint;
            }
            originalBounds = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstOriginals);
            result.Origin = new UnitPoint(originalBounds.Left, originalBounds.Top);
            originPoint = result.Origin;
            CurrentCanvas.MCommandHelper.OriginPoint = originPoint;
            degrees = result.Angle;
            distance = result.Distance;
            double radians = ConversionHelper.DegressToRadians(degrees);
            mousePoint = HitUtil.LineEndpointFloating(originPoint, radians, distance, roundToWhole: false);
            RectangleF copyBounds = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstCopy);
            UnitPoint offset = mousePoint - new UnitPoint(copyBounds.Left, copyBounds.Top);
            CurrentCanvas.MCommandHelper.LstCopy.ForEach(copy =>
            {
                copy.Move(offset);
            });
            CommandParam.MousePoint = mousePoint;
            HandleClick(mousePoint);
        }

        private void ApplyRotationToCopies()
        {
            List<CAMShapeTool> shadowCopyOfCAMShapes = CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes;
            List<CAMShapeTool> copyOfCAMShapes = CurrentCanvas.MCommandHelper.CopyOfCAMShapes;
            _ = CommandParam.MousePoint;
            double rotationAngle = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
            if (CurrentCanvas is CamCanvas camCanvas)
            {
                RotationHelper.RotateParts(camCanvas, shadowCopyOfCAMShapes, rotationAngle, shadowRotationCenter, bool0: false);
                RotationHelper.RotateParts(camCanvas, copyOfCAMShapes, rotationAngle, rotationCenter, bool0: false);
            }
        }

        private void UpdateRotationAngle()
        {
            UnitPoint mousePoint = CommandParam.MousePoint;
            double rotationAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(shadowRotationCenter, mousePoint, 0.0));
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = rotationAngle;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = shadowRotationCenter;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = rotationCenter;
            UpdateGuideLine(bool3: false, MousePoint);
        }

        private bool HasNoShadowCopies()
        {
            return CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.Count == 0;
        }

        private void HandleCamClick(UnitPoint unitPoint)
        {
            CamCanvas camCanvasView = (CamCanvas)CurrentCanvas;
            if (camCanvasView.CrossSheetDragInProgress)
            {
                return;
            }

            if (camCanvasView.AllowDrop && camCanvasView.DirectXCanvas?.CanvasD2D.CurrentPointerPress is { } press)
            {
                camCanvasView.CrossSheetDragInProgress = true;
                Avalonia.Input.DataTransfer? pending = new();
                try
                {
                    pending.Add(Avalonia.Input.DataTransferItem.Create(CrossSheetCommands.DragFormat, [1]));
                    Task<Avalonia.Input.DragDropEffects> drag = Avalonia.Input.DragDrop.DoDragDropAsync(press, pending, Avalonia.Input.DragDropEffects.Link);
                    // The drag operation owns the data from here on.
                    pending = null;
                    if (!drag.IsCompleted)
                    {
                        DispatcherFrame frame = new();
                        drag.GetAwaiter().OnCompleted(() => frame.Continue = false);
                        Dispatcher.UIThread.PushFrame(frame);
                    }
                    _ = drag.GetAwaiter().GetResult();
                }
                finally
                {
                    ((IDisposable?)pending)?.Dispose();
                    camCanvasView.CrossSheetDragInProgress = false;
                }
            }
            CrossSheetCommandHelper = ((CamCanvas)CurrentCanvas).CrossSheetCommandHelper;
            if (CrossSheetCommandHelper != null)
            {
                bool flag = CurrentCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesAcrossSheetsExtended(ref unitPoint, ParentCommandType, CrossSheetCommandHelper, camCanvasView);
                if (CrossSheetCommandHelper.OperationStatus == CrossSheetCommands.Status.Completed)
                {
                    if (!SheetHelper.LoadSheet(CrossSheetCommandHelper.OriginSheetName, out SheetInfo? sheetInfo))
                    {
                        return;
                    }
                    List<CAMShapeTool> allCamShapes = sheetInfo.GetAllCamShapes() ?? [];
                    foreach (CAMShapeTool camShape in CrossSheetCommandHelper.Shapes)
                    {
                        _ = allCamShapes.RemoveAll(cAMShapeTool => cAMShapeTool.UniqueID == camShape.UniqueID);
                    }
                    if (sheetInfo.ActiveLayer is not { } activeLayer)
                    {
                        return;
                    }

                    activeLayer.DeleteAll();
                    allCamShapes.ForEach(activeLayer.AddObject);
                    _ = SheetHelper.SaveSheet(sheetInfo);
                    CrossSheetCommandHelper = null;
                }
            }
            else
            {
                if (rotating)
                {
                    ToggleRotation();
                }
                bool flag;
                if (!(flag = CurrentCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended([.. camCanvasView.DataModel.SelectedObjects], ref unitPoint, ParentCommandType)))
                {
                    MCanShowMoveCursor = true;
                    camCanvasView.SetCursor(CommonEnums.CursorType.Move);
                }
                else
                {
                    MCanShowMoveCursor = false;
                }
                if (flag)
                {
                    DeleteGuideLine();
                    camCanvasView.DataModel.RemoveSelectedObjects();
                    if (ParentCommandType == CommonEnums.ECommandType.Copy)
                    {
                        if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry is TempCamLayerGeometry tempCamLayerGeometry)
                        {
                            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Method_1();
                            tempCamLayerGeometry.UpdateGeometry();
                        }
                        manualNestingPartCopied?.Invoke(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, EventArgs.Empty);
                    }
                    else
                    {
                        if (ParentCommandType == CommonEnums.ECommandType.GroupObjects)
                        {
                            groupingCompleted?.Invoke(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, EventArgs.Empty);
                            return;
                        }
                        if (ParentCommandType == CommonEnums.ECommandType.ConnectObjects)
                        {
                            connectedShapeFittingCompleted?.Invoke(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, EventArgs.Empty);
                            return;
                        }
                        if (ParentCommandType == CommonEnums.ECommandType.Move)
                        {
                            CurrentCanvas.SetCommand(new SelectCommand());
                        }
                    }
                    if (camCanvasView.ToolPath.Count > 0)
                    {
                        foreach (IDrawObject selectedObject in camCanvasView.DataModel.SelectedObjects)
                        {
                            try
                            {
                                CAMShapeTool otherCamShape = (CAMShapeTool)selectedObject;
                                if (otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsSelected)
                                {
                                    camCanvasView.ToolPath.RemoveAll(leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().IsSelected && leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().Id == otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id);
                                }
                            }
                            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                            {
                                ExceptionHelper.LogError(caught);
                            }
                        }
                        if (ParentCommandType == CommonEnums.ECommandType.Move)
                        {
                            camCanvasView.DataModel.RemoveSelectedObjects();
                        }
                    }
                    camCanvasView.DataModel.UpdateRTree();
                }
            }
            camCanvasView.DoInvalidate();
        }

        private void HandleCamMouseMove(double distanceBetweenShapes, UnitPoint unitPoint)
        {
            if (!rotating)
            {
                _ = CurrentCanvas.MCommandHelper.HandleMouseMoveCAMShapeForMoveExtended(distanceBetweenShapes, ref unitPoint);
            }
            else
            {
                UpdateRotationAngle();
            }
        }

        private static bool HasSelection()
        {
            return true;
        }

        private void EnableSnapOnCadCanvas()
        {
            if (CurrentCanvas is CadCanvas)
            {
                CaptureSnapPoint = true;
            }
        }

        private void CleanUp()
        {
            DeleteGuideLine();
            CurrentCanvas.DataModel.TemporaryLayer.DeleteAll();
            inputControl = null;
        }

        private UnitPoint SnapToAngle(UnitPoint mousePoint)
        {
            if (CurrentCanvas.CanDrawStraight && !CurrentCanvas.MCommandHelper.OriginPoint.IsNullOrEmpty())
            {
                mousePoint = CanvasCommandHelper.GetAngleSnapPoints(CurrentCanvas.MCommandHelper.OriginPoint, mousePoint);
                CommandParam.MousePoint = mousePoint;
            }
            return mousePoint;
        }
    }
}
