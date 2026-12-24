using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Rendering;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Key = Avalonia.Input.Key;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using Avalonia.Threading;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Sheets;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class MoveCommand : BaseCommand
    {
        private class Class2078
        {
            private UnitPoint unitPoint_0;

            private double double_0;

            private double double_1;

            public UnitPoint UnitPoint_0
            {
                get => unitPoint_0;
                set
                {
                    unitPoint_0 = value;
                    Double_0 = unitPoint_0.X;
                    Double_1 = unitPoint_0.Y;
                }
            }

            public double Double_0
            {
                get => unitPoint_0.X; set => unitPoint_0 = new UnitPoint(value.RoundToThreePrecision(), unitPoint_0.YWhole.RoundToThreePrecision());
            }

            public double Double_1
            {
                get => unitPoint_0.Y; set => unitPoint_0 = new UnitPoint(unitPoint_0.XWhole.RoundToThreePrecision(), value.RoundToThreePrecision());
            }

            [LocalizedDescription("Distance_Between")]
            [LocCategory("")]
            [LocalizedDisplayName("Distance_Between")]
            public double Double_2
            {
                get => double_0; set => double_0 = value.RoundToThreePrecision();
            }

            [LocalizedDisplayName("Angle")]
            [LocalizedDescription("Angle")]
            [LocCategory("")]
            public double Angle
            {
                get => double_1; set => double_1 = value.RoundToThreePrecision();
            }

            public Class2078()
            {
            }

            public Class2078(UnitPoint unitPoint_1, double double_2, double double_3)
            {
                unitPoint_0 = unitPoint_1;
                double_0 = double_2;
                double_1 = double_3;
            }
        }

        private CommonCanvas? wpfcommonCanvas_1;

        private UcDrawingInputControlBase? ucDrawingInputControlBase_0;

        private bool bool_3;

        private UnitPoint unitPoint_1 = UnitPoint.Empty;

        private UnitPoint unitPoint_2 = UnitPoint.Empty;

        public CrossSheetCommands? CrossSheetCommandHelper { get; set; }

        private EventHandler? eventHandler_0;

        private EventHandler? eventHandler_1;


        private EventHandler? eventHandler_3;
        [CompilerGenerated]
        private UnitPoint unitPoint_5;

        [CompilerGenerated]
        private UnitPoint unitPoint_6;

        [CompilerGenerated]
        private UnitPoint unitPoint_7;

        [field: CompilerGenerated]
        private bool MCanShowMoveCursor
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.eCommandType ParentCommandType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public MoveParameter CommandParam { get; set; }

        public override CommonCanvas CurrentCanvas
        {
            get => wpfcommonCanvas_1 ?? throw new InvalidOperationException("The move command is not attached to a canvas.");
            set
            {
                wpfcommonCanvas_1 = value;
                Method10();
            }
        }

        [field: CompilerGenerated]
        public double RotationAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint RotationReferencePoint
        {
            [CompilerGenerated]
            get => unitPoint_5; [CompilerGenerated]
            set => unitPoint_5 = value;
        }

        public UnitPoint MousePointAtTypeOfRotation
        {
            [CompilerGenerated]
            get => unitPoint_6; [CompilerGenerated]
            set => unitPoint_6 = value;
        }

        public UnitPoint OffsetToMaintainReferencePointLocation
        {
            [CompilerGenerated]
            get => unitPoint_7; [CompilerGenerated]
            set => unitPoint_7 = value;
        }

        public event EventHandler OnManualNestingPartCopied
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

        public event EventHandler OnGroupingCompleted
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

        public event EventHandler OnConnectedShapeFittingCompleted
        {
            add
            {
                EventHandler? eventHandler = eventHandler_3;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = eventHandler_3;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public MoveCommand(CommonEnums.eCommandType eCommandType1)
        {
            CaptureSnapPoint = true;
            CommandParam = new MoveParameter();
            ParentCommandType = eCommandType1;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public MoveCommand(CommonEnums.eCommandType eCommandType1, UcDrawingInputControlBase? ucDrawingInputControlBase1)
        {
            CommandParam = new MoveParameter();
            ParentCommandType = eCommandType1;
            CanCompleteExecution = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            ucDrawingInputControlBase_0 = ucDrawingInputControlBase1;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            if (!Method9())
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    Method0(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    Method_1(CommandParam.MousePoint);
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
            if (!Method9())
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
                    Method0(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    Method_1(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseDownRight:
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                    Method3(CommandParam.MousePoint);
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
            if (!Method9())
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
                    Method0(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    Method_1(CommandParam.MousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseDownRight:
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                    Method3(CommandParam.MousePoint);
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
                    Method2(key);
                }
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string string_2 = string.Empty;
            if (ParentCommandType == CommonEnums.eCommandType.Move)
            {
                string_2 = CurrentCanvas.GetStatusBarMessage("MOVESHAPE");
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.OperationFailed:
                        string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                        break;
                    case CommandEnums.CommandStatusExtended.Step1:
                        string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        string_ = CurrentCanvas.GetStatusBarMessage("RIGHT_CLICK_THE_MOUSE");
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_DISTANCE_AND_ANGLE");
                        break;
                    case CommandEnums.CommandStatusExtended.None:
                    case CommandEnums.CommandStatusExtended.Select:
                    case CommandEnums.CommandStatusExtended.EditProperty:
                    case CommandEnums.CommandStatusExtended.Step4:
                    default:
                        break;
                }
            }
            if (ParentCommandType == CommonEnums.eCommandType.Copy)
            {
                string_2 = CurrentCanvas.GetStatusBarMessage("COPYSHAPE");
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.OperationFailed:
                        string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                        break;
                    case CommandEnums.CommandStatusExtended.Step1:
                        string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        string_ = CurrentCanvas.GetStatusBarMessage("RIGHT_CLICK_THE_MOUSE");
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_DISTANCE_BETWEEN_ANGLE");
                        break;
                    case CommandEnums.CommandStatusExtended.None:
                    case CommandEnums.CommandStatusExtended.Select:
                    case CommandEnums.CommandStatusExtended.EditProperty:
                    case CommandEnums.CommandStatusExtended.Step4:
                    default:
                        break;
                }
            }
            CurrentCanvas.SetStatusBarMessage(string_2, string_);
        }

        public override void Complete()
        {
            Method2(Key.Enter);
        }

        public override void Cancel()
        {
            Method14();
        }

        public void ToggleRotation()
        {
            bool_3 = !bool_3;
            if (bool_3)
            {
                if (Method6())
                {
                    CurrentCanvas.SetCommand(new RotateCommand(bool4: true));
                    CurrentCanvas.SetCursor(CommonEnums.CursorType.Rotate);
                    return;
                }
                CurrentCanvas.SetCursor(CommonEnums.CursorType.Rotate);
                unitPoint_1 = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes));
                unitPoint_2 = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.CopyOfCAMShapes));
                CreateGuideLine(unitPoint_2, MousePoint);
                return;
            }
            MovingCamShapeData movingCamShapeData_0 = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData;
            CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, movingCamShapeData_0.Offset);
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, movingCamShapeData_0.ShadowOffset);
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            Method4();
            CurrentCanvas.SetCursor(CommonEnums.CursorType.Move);
            unitPoint_1 = UnitPoint.Empty;
            unitPoint_2 = UnitPoint.Empty;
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
            return bool_3;
        }

        public bool CanShowMoveCursor()
        {
            return MCanShowMoveCursor;
        }

        private void Method0(UnitPoint unitPoint_8)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                unitPoint_8 = Method15(unitPoint_8);
            }
            if (CurrentCanvas is CamCanvas)
            {
                Method7(unitPoint_8);
            }
            else
            {
                if (ucDrawingInputControlBase_0 != null)
                {
                    CommandParam.MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, CommandParam.MousePoint, null);
                }
                CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, ParentCommandType);
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (CurrentCanvas is CadCanvas)
                {
                    CreateGuideLine(CommandParam.MousePoint);
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                    ucDrawingInputControlBase_0?.OnMouseLeftButtonDown(CurrentCommandStatusExtended, CommandParam.MousePoint, null);
                }
            }
            else if ((CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 || CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3) && CurrentCanvas is CadCanvas)
            {
                if (ParentCommandType == CommonEnums.eCommandType.Move)
                {
                    DeleteGuideLine();
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                }
                ucDrawingInputControlBase_0?.OnCompleteAndRepeate(CurrentCommandStatusExtended);
            }
        }

        private void Method_1(UnitPoint unitPoint_8)
        {
            unitPoint_8 = Method15(unitPoint_8);
            if (CurrentCanvas is CamCanvas)
            {
                Method8(CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes, unitPoint_8);
                return;
            }
            if (ucDrawingInputControlBase_0 != null)
            {
                unitPoint_8 = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, unitPoint_8, null);
            }
            _ = CurrentCanvas.MCommandHelper.HandleMouseMoveForMoveQuick(unitPoint_8);
            UpdateGuideLine(bool3: false, unitPoint_8);
        }

        private void Method2(Key key_0)
        {
            if (key_0 == Key.Enter && ucDrawingInputControlBase_0 != null)
            {
                ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, CommandParam.MousePoint, null, Key.Enter);
                if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
                {
                    Method_1(CommandParam.MousePoint);
                    Method0(CommandParam.MousePoint);
                }
                else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase_0.CanStartOnKeyDown())
                {
                    UnitPoint mousePoint = CommandParam.MousePoint;
                    Method0(CommandParam.MousePoint);
                    Method_1(mousePoint);
                }
            }
        }

        private void Method3(UnitPoint unitPoint_8)
        {
            if ((ParentCommandType != CommonEnums.eCommandType.Copy && ParentCommandType != CommonEnums.eCommandType.Move) || CurrentCanvas is not CadCanvas)
            {
                return;
            }
            CurrentCanvas.MCommandHelper.OriginPoint = unitPoint_8;
            UnitPoint originPoint = CurrentCanvas.MCommandHelper.OriginPoint;
            UnitPoint unitPoint_9 = unitPoint_8;
            double num = PointHelper.Distance(originPoint, unitPoint_9);
            double double_ = LineHelper.LineAngle(originPoint, unitPoint_9);
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstOriginals);
            originPoint = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
            Class2078 gparam_ = new(originPoint, num, double_);
            Class2078? dialogInputV = DialogHelper.GetDialogInputV2(gparam_);
            if (dialogInputV == null)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                Method_1(unitPoint_9);
                return;
            }
            if (CurrentCanvas.MCommandHelper.LstOriginals.Count == 0 && (ParentCommandType == CommonEnums.eCommandType.Copy || ParentCommandType == CommonEnums.eCommandType.Move))
            {
                foreach (IDrawObject selectedObject in CurrentCanvas.DataModel.SelectedObjects)
                {
                    CurrentCanvas.MCommandHelper.LstOriginals.Add(selectedObject);
                    IDrawObject drawObject = selectedObject.Clone();
                    CurrentCanvas.MCommandHelper.LstCopy.Add(drawObject);
                    CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, drawObject);
                }
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                CurrentCanvas.MCommandHelper.OriginPoint = unitPoint_8;
            }
            boundingRectangle = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstOriginals);
            dialogInputV.UnitPoint_0 = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
            originPoint = dialogInputV.UnitPoint_0;
            CurrentCanvas.MCommandHelper.OriginPoint = originPoint;
            double_ = dialogInputV.Angle;
            num = dialogInputV.Double_2;
            double num2 = ConversionHelper.DegressToRadians(double_);
            unitPoint_9 = HitUtil.LineEndpointFloating(originPoint, num2, num, bool0: false);
            RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstCopy);
            UnitPoint unitPoint_10 = unitPoint_9 - new UnitPoint(boundingRectangle2.Left, boundingRectangle2.Top);
            CurrentCanvas.MCommandHelper.LstCopy.ForEach(idrawObject_0 =>
            {
                idrawObject_0.Move(unitPoint_10);
            });
            CommandParam.MousePoint = unitPoint_9;
            Method0(unitPoint_9);
        }

        private void Method4()
        {
            List<CAMShapeTool> shadowCopyOfCAMShapes = CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes;
            List<CAMShapeTool> copyOfCAMShapes = CurrentCanvas.MCommandHelper.CopyOfCAMShapes;
            _ = CommandParam.MousePoint;
            double rotationAngle = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
            if (CurrentCanvas is CamCanvas camCanvas)
            {
                RotationHelper.RotateParts(camCanvas, shadowCopyOfCAMShapes, rotationAngle, unitPoint_1, bool0: false);
                RotationHelper.RotateParts(camCanvas, copyOfCAMShapes, rotationAngle, unitPoint_2, bool0: false);
            }
        }

        private void Method5()
        {
            UnitPoint mousePoint = CommandParam.MousePoint;
            double rotationAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_1, mousePoint, 0.0));
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = rotationAngle;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = unitPoint_1;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = unitPoint_2;
            UpdateGuideLine(bool3: false, MousePoint);
        }

        private bool Method6()
        {
            return CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.Count == 0;
        }

        private void Method7(UnitPoint unitPoint_8)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.CrossSheetDragInProgress)
            {
                return;
            }

            if (wPFCamCanvas.AllowDrop && wPFCamCanvas.DirectXCanvas?.CanvasD2D.CurrentPointerPress is { } press)
            {
                wPFCamCanvas.CrossSheetDragInProgress = true;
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
                    wPFCamCanvas.CrossSheetDragInProgress = false;
                }
            }
            CrossSheetCommandHelper = ((CamCanvas)CurrentCanvas).CrossSheetCommandHelper;
            if (CrossSheetCommandHelper != null)
            {
                bool flag = CurrentCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesAcrossSheetsExtended(ref unitPoint_8, ParentCommandType, CrossSheetCommandHelper, wPFCamCanvas);
                if (CrossSheetCommandHelper.OperationStatus == CrossSheetCommands.Status.Completed)
                {
                    if (!SheetHelper.LoadSheet(CrossSheetCommandHelper.OriginSheetName, out SheetInfo? sheetInfo_0))
                    {
                        return;
                    }
                    List<CAMShapeTool> allCamShapes = sheetInfo_0.GetAllCamShapes() ?? [];
                    foreach (CAMShapeTool camshapeTool_0 in CrossSheetCommandHelper.Shapes)
                    {
                        _ = allCamShapes.RemoveAll(cAMShapeTool => cAMShapeTool.UniqueID == camshapeTool_0.UniqueID);
                    }
                    if (sheetInfo_0.ActiveLayer is not { } activeLayer)
                    {
                        return;
                    }

                    activeLayer.DeleteAll();
                    allCamShapes.ForEach(activeLayer.AddObject);
                    _ = SheetHelper.SaveSheet(sheetInfo_0);
                    CrossSheetCommandHelper = null;
                }
            }
            else
            {
                if (bool_3)
                {
                    ToggleRotation();
                }
                bool flag;
                if (!(flag = CurrentCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended([.. wPFCamCanvas.DataModel.SelectedObjects], ref unitPoint_8, ParentCommandType)))
                {
                    MCanShowMoveCursor = true;
                    wPFCamCanvas.SetCursor(CommonEnums.CursorType.Move);
                }
                else
                {
                    MCanShowMoveCursor = false;
                }
                if (flag)
                {
                    DeleteGuideLine();
                    wPFCamCanvas.DataModel.RemoveSelectedObjects();
                    if (ParentCommandType == CommonEnums.eCommandType.Copy)
                    {
                        if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry is TempCamLayerGeometry tempCamLayerGeometry)
                        {
                            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Method_1();
                            tempCamLayerGeometry.UpdateGeometry();
                        }
                        eventHandler_0?.Invoke(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, EventArgs.Empty);
                    }
                    else
                    {
                        if (ParentCommandType == CommonEnums.eCommandType.GroupObjects)
                        {
                            eventHandler_1?.Invoke(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, EventArgs.Empty);
                            return;
                        }
                        if (ParentCommandType == CommonEnums.eCommandType.ConnectObjects)
                        {
                            eventHandler_3?.Invoke(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, EventArgs.Empty);
                            return;
                        }
                        if (ParentCommandType == CommonEnums.eCommandType.Move)
                        {
                            CurrentCanvas.SetCommand(new SelectCommand());
                        }
                    }
                    if (wPFCamCanvas.ToolPath.Count > 0)
                    {
                        foreach (IDrawObject selectedObject in wPFCamCanvas.DataModel.SelectedObjects)
                        {
                            try
                            {
                                CAMShapeTool camshapeTool_1 = (CAMShapeTool)selectedObject;
                                if (camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().IsSelected)
                                {
                                    wPFCamCanvas.ToolPath.RemoveAll(leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().IsSelected && leadPoint_0.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().Id == camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().Id);
                                }
                            }
                            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                            {
                                ExceptionHelper.LogError(exception_);
                            }
                        }
                        if (ParentCommandType == CommonEnums.eCommandType.Move)
                        {
                            wPFCamCanvas.DataModel.RemoveSelectedObjects();
                        }
                    }
                    wPFCamCanvas.DataModel.UpdateRTree();
                }
            }
            wPFCamCanvas.DoInvalidate();
        }

        private void Method8(double double_3, UnitPoint unitPoint_8)
        {
            if (!bool_3)
            {
                _ = CurrentCanvas.MCommandHelper.HandleMouseMoveCAMShapeForMoveExtended(double_3, ref unitPoint_8);
            }
            else
            {
                Method5();
            }
        }

        private static bool Method9()
        {
            return true;
        }

        private void Method10()
        {
            if (CurrentCanvas is CadCanvas)
            {
                CaptureSnapPoint = true;
            }
        }

        private void Method14()
        {
            DeleteGuideLine();
            CurrentCanvas.DataModel.TemporaryLayer.DeleteAll();
            ucDrawingInputControlBase_0 = null;
        }

        private UnitPoint Method15(UnitPoint unitPoint_8)
        {
            if (CurrentCanvas.CanDrawStraight && !CurrentCanvas.MCommandHelper.OriginPoint.IsNullOrEmpty())
            {
                unitPoint_8 = CanvasCommandHelper.GetAngleSnapPoints(CurrentCanvas.MCommandHelper.OriginPoint, unitPoint_8);
                CommandParam.MousePoint = unitPoint_8;
            }
            return unitPoint_8;
        }
    }
}
