using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Input;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class DrawCommand : BaseCommand
    {
        private UcDrawingInputControlBase? ucDrawingInputControlBase;

        private bool flag = true;

        private bool previewPending;
        private bool radiusSlotInputOpen;
        internal Task RadiusSlotCompletion { get; private set; } = Task.CompletedTask;

        private TextTool? textTool;

        public override bool CanCompleteExecution
        {
            get => flag; set => flag = value;
        }

        public List<IDrawObject> NewAddedObjects { get; private set; } = [];

        public DrawCommand()
        {
            CaptureSnapPoint = true;
        }

        public DrawCommand(UcDrawingInputControlBase? otherUcDrawingInputControlBase)
        {
            CaptureSnapPoint = true;
            ucDrawingInputControlBase = otherUcDrawingInputControlBase;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (CurrentCanvas is CadCanvas)
                {
                    HandleMouse(commandSenderType);
                }
                ShowCommandStatus();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (CurrentCanvas is CadCanvas)
                {
                    HandleMouse(commandSenderType);
                }
                ShowCommandStatus();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (keySenderType == CommandEnums.KeySenderType.KeyDown)
                {
                    HandleKey(key);
                }
            }
        }

        public override void Complete()
        {
            HandleKey(Key.Enter);
        }

        public override void Cancel()
        {
            ucDrawingInputControlBase = null;
            // SetCommand calls Cancel on the previous command as part of the
            // transition. Keep this operation idempotent so the second call does
            // not clear the dirty flag that the first call set for the new objects.
            if (NewAddedObjects.Count > 0)
            {
                UpdateLayerGeometry();
            }
        }

        public override void ShowCommandStatus()
        {
            string text = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("SELECTSHAPE");
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Point:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("POINT");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_CENTER_POINT");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step2:
                        case CommandEnums.CommandStatusExtended.Step3:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Oval:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("SLOT");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_START_POINT");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_LENGHT_AND_WIDTH_VALUES");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.RadiusSlot:
                    {
                        statusBarMessage = string.Empty;
                        CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
                        if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
                        {
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_CENTER_POINT");
                        }
                        break;
                    }
                case CommonEnums.EShape.Spline:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("SPLINE");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_START_POINT");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_NEXT_POINT") + " (" + CurrentCanvas.GetStatusBarMessage("PRESS_ENTER_TO_END") + ")";
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step3:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Line:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("LINE");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_START_POINT");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_LENGTH_AND_ANGLE_VALUES");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_AND_ANGLE");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Circle:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("CIRCLE");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_CENTER_POINT");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_DIAMETER_OR_RADIUS_VALUES");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Arc:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("ARC");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_CENTER_POINT_OR_SELECT_WITH_MOUSE");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_RADIUS_VALUE");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_START_ANGLE_OR_SELECT_WITH_MOUSE");
                            break;
                        case CommandEnums.CommandStatusExtended.Step4:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_END_ANGLE_OR_SELECT_WITH_MOUSE");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Rectangle:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("RECTANGLE");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_START_POINT");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_LENGHT_AND_WIDTH_VALUES");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH_AND_ANGLE");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Ellipse:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("ELLIPSE");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_CENTER_POINT");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_MINOR_RADIUS");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_MAJOR_RADIUS");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Polygon:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("POLYGON");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_SIDES_QUANTITY");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_CENTER_POINT_OR_SELECT_WITH_MOUSE");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_RADIUS_VALUE");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Arc2:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("ARC");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_START_POINT_OR_SELECT_WITH_MOUSE");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_LENGTH_AND_ANGLE_VALUES");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_RADIUS_VALUE");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.Arc3:
                    statusBarMessage = CurrentCanvas.GetStatusBarMessage("ARC");
                    switch (CurrentCommandStatusExtended)
                    {
                        case CommandEnums.CommandStatusExtended.OperationFailed:
                            text = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                            break;
                        case CommandEnums.CommandStatusExtended.Step1:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_START_POINT_OR_SELECT_WITH_MOUSE");
                            break;
                        case CommandEnums.CommandStatusExtended.Step2:
                            text = CurrentCanvas.GetStatusBarMessage("ENTER_THE_LENGTH_AND_ANGLE_VALUES");
                            break;
                        case CommandEnums.CommandStatusExtended.Step3:
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_THE_END_POINT");
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.EShape.PolyLine or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            if (CurrentCanvas.ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable)
            {
                text = string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} | {1} {2}", text, CurrentCanvas.GetStatusBarMessage("TEMPORARY_TRACKING_STATUS"), CurrentCanvas.GetStatusBarMessage("ON"));
                text = string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} | {1} {2} ({3})", text, CurrentCanvas.GetStatusBarMessage("TEMPORARY_TRACKING_ACQUISITION_METHOD_STATUS"), CurrentCanvas.ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic ? CurrentCanvas.GetStatusBarMessage("AUTOMATIC_ACQUISITION") : CurrentCanvas.GetStatusBarMessage("SHIFT_TO_ACQUIRE"), CurrentCanvas.GetStatusBarMessage("TEMPORARY_TRACKING_ACQUISITION_METHOD_SHORT_CUT"));
            }
            else
            {
                string commandText = string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} {1}", CurrentCanvas.GetStatusBarMessage("TEMPORARY_TRACKING_STATUS"), CurrentCanvas.GetStatusBarMessage("OFF"));
                text = string.IsNullOrEmpty(text) ? commandText : $"{text} | {commandText}";
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, text);
        }

        private void RegisterNewObject(IDrawObject drawObject)
        {
            if (drawObject?.ShapeParam.Layer is not { } layer)
            {
                return;
            }
            if (NewAddedObjects.Count < 50)
            {
                if (drawObject is OvalTool ovalTool)
                {
                    if (ovalTool.OvalParam.DrawingObjects[0].ShapeParam.Layer is { } ovalLayer)
                    {
                        ovalLayer.IsDirty = false;
                    }
                    NewAddedObjects.AddRange(ovalTool.OvalParam.DrawingObjects);
                }
                else
                {
                    layer.IsDirty = false;
                    NewAddedObjects.Add(drawObject);
                }
            }
            else
            {
                NewAddedObjects = [];
            }
        }

        public void UpdateLayerGeometry()
        {
            CurrentCanvas.DataModel.ActiveLayer.IsDirty = NewAddedObjects.Count > 0;
            NewAddedObjects = [];
        }

        private void ShowGuideAfterClick()
        {
            if (CurrentCanvas.NewDrawingObject is { } drawingObject)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint mousePoint = MousePoint;
                switch (CurrentCanvas.CurrentShape)
                {
                    case CommonEnums.EShape.Arc2:
                    case CommonEnums.EShape.Arc3:
                        if (drawingObject.ShapeParam is not Arc3Parameter arc3Parameter)
                        {
                            return;
                        }
                        firstUnitPoint = arc3Parameter.P1;
                        break;
                    case CommonEnums.EShape.Polygon:
                        if (drawingObject.ShapeParam is not PolygonParameter polygonParameter)
                        {
                            return;
                        }
                        firstUnitPoint = polygonParameter.CenterPoint;
                        break;
                    case CommonEnums.EShape.Circle:
                        if (drawingObject.ShapeParam is not CircleParameter circleParameter)
                        {
                            return;
                        }
                        firstUnitPoint = circleParameter.CenterPoint;
                        break;
                    case CommonEnums.EShape.Arc:
                        if (drawingObject.ShapeParam is not ArcParameter arcParameter)
                        {
                            return;
                        }
                        firstUnitPoint = arcParameter.CenterPoint;
                        break;
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.PolyLine or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                CreateGuideLine(firstUnitPoint, mousePoint);
            }
        }

        private void ShowGuideWhileMoving()
        {
            if (CurrentCanvas.NewDrawingObject is not { } drawingObject)
            {
                return;
            }
            UnitPoint guidePoint = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Arc2:
                    {
                        if (drawingObject.ShapeParam is not Arc3Parameter arc3Parameter2)
                        {
                            break;
                        }
                        if (!arc3Parameter2.CenterPoint.IsNaN && !arc3Parameter2.P2.IsNaN)
                        {
                            guidePoint = arc3Parameter2.CenterPoint;
                            unitPoint = arc3Parameter2.P2;
                        }
                        else
                        {
                            unitPoint = MousePoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.Arc3:
                    {
                        if (drawingObject.ShapeParam is not Arc3Parameter arc3Parameter)
                        {
                            break;
                        }
                        if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
                        {
                            unitPoint = MousePoint;
                        }
                        else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                        {
                            guidePoint = arc3Parameter.P2;
                            unitPoint = MousePoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle:
                case CommonEnums.EShape.Polygon:
                    unitPoint = MousePoint;
                    break;
                case CommonEnums.EShape.Arc:
                    if (drawingObject is ArcTool { ArcParam: var arcParam } arcTool && !arcParam.CenterPoint.IsNaN)
                    {
                        switch (arcTool.PointToDraw)
                        {
                            case 1:
                            case 2:
                                unitPoint = (!arcParam.StartPoint.IsNaN) ? arcParam.StartPoint : MousePoint;
                                break;
                            case 3:
                                unitPoint = (!arcParam.EndPoint.IsNaN) ? arcParam.EndPoint : MousePoint;
                                break;
                            default:
                                break;
                        }
                    }
                    break;
                case CommonEnums.EShape.Line or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                    CommonEnums.EShape.PolyLine or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                    CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            if (!guidePoint.IsEmpty)
            {
                if (!unitPoint.IsEmpty)
                {
                    UpdateGuideLine(isTemporary: true, guidePoint);
                    UpdateGuideLine(isTemporary: false, unitPoint);
                }
                else
                {
                    UpdateGuideLine(isTemporary: true, guidePoint);
                }
            }
            else if (!unitPoint.IsEmpty)
            {
                UpdateGuideLine(isTemporary: false, unitPoint);
            }
        }

        private void RemoveTemporaryObjects()
        {
            DeleteGuideLine();
            if (textTool != null)
            {
                CurrentCanvas.DataModel.TemporaryLayer.DeleteObject(textTool);
                textTool = null;
            }
        }

        private void SnapToTrackedPoint()
        {
            List<UnitPoint>? list = TemporaryTrackSnapPointHelper.GetProjectedTrackingPoints(CurrentCanvas, hoveredOnly: true);
            if (list != null && list.Count != 0)
            {
                UnitPoint unitPoint = SnapPointHelper.FindNearestPoint(list, MousePoint);
                if (!(unitPoint == UnitPoint.Empty) && !(unitPoint == UnitPoint.Null))
                {
                    MousePoint = unitPoint;
                    TemporaryTrackSnapPointHelper.ClearProjectedTrackingPoints(CurrentCanvas);
                }
            }
        }

        private void HandleMouse(CommandEnums.CommandSenderType commandSenderType)
        {
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    HandleMouseDown();
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    HandleMouseMove();
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    HandleMouseUp();
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
        }

        private void HandleMouseDown()
        {
            if (radiusSlotInputOpen)
            {
                return;
            }

            previewPending = false;
            SnapToTrackedPoint();
            if (CurrentCanvas.NewDrawingObject == null)
            {
                StartShape();
            }
            else
            {
                ContinueShape();
            }
        }

        private void HandleMouseMove()
        {
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.PolyLine:
                    {
                        if (CurrentCanvas.NewDrawingObject == null)
                        {
                            if (ucDrawingInputControlBase != null)
                            {
                                MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                            }
                            CurrentCanvas.DoInvalidate();
                            return;
                        }
                        UnitPoint[] polylinePoints = CurrentCanvas.NewDrawingObject.GetPolylinePoints(isAllPoints: false);
                        UnitPoint firstUnitPoint = polylinePoints[^2];
                        if (CurrentCanvas.CanDrawStraight)
                        {
                            MousePoint = CanvasCommandHelper.GetAngleSnapPoints(firstUnitPoint, MousePoint);
                        }
                        if (ucDrawingInputControlBase != null)
                        {
                            MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        }
                        break;
                    }
                case CommonEnums.EShape.Polygon:
                    if (CurrentCanvas.NewDrawingObject == null)
                    {
                        if (ucDrawingInputControlBase != null)
                        {
                            MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        }
                        CurrentCanvas.DoInvalidate();
                        return;
                    }
                    if (GuideLine != null && CurrentCanvas.CanDrawStraight)
                    {
                        MousePoint = CanvasCommandHelper.GetAngleSnapPoints(GuideLine.LineParam.StartPoint, MousePoint);
                    }
                    if (ucDrawingInputControlBase != null)
                    {
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.RectangleUsingHeightWidth:
                case CommonEnums.EShape.LineUsingInputDialog:
                case CommonEnums.EShape.CircleUsingInputDialog:
                case CommonEnums.EShape.PolygonUsingInputDialog:
                case CommonEnums.EShape.EllipseUsingInputDialog:
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    break;
                case CommonEnums.EShape.Circle:
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Rectangle:
                case CommonEnums.EShape.Ellipse:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                case CommonEnums.EShape.Spline:
                case CommonEnums.EShape.Point:
                case CommonEnums.EShape.Oval:
                case CommonEnums.EShape.RadiusSlot:
                    if (ucDrawingInputControlBase != null)
                    {
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            if (CurrentCanvas.NewDrawingObject == null)
            {
                CurrentCanvas.DoInvalidate();
                return;
            }
            ShowGuideWhileMoving();
            CurrentCanvas.NewDrawingObject.OnMouseMove(CurrentCanvas, MousePoint);
            ucDrawingInputControlBase?.SynchronizeFromDrawingObject(CurrentCanvas.NewDrawingObject);
            CurrentCanvas.DoInvalidate();
        }

        private void HandleMouseUp()
        {
            // MouseUp already resolved the pointer through CommonCanvas.GetMousePoint.
            // Re-acquiring here can use a stale render hover state and move the preview
            // to a temporary tracking point the cursor did not reach.
            if (CurrentCanvas.NewDrawingObject != null)
            {
                CurrentCanvas.NewDrawingObject.OnMouseUp(CurrentCanvas, MousePoint);
            }
            else if (previewPending)
            {
                previewPending = false;
                CurrentCanvas.SetCommand(new DrawCommand(ucDrawingInputControlBase));
                CurrentCanvas.CurrentCommand.Execute();
            }
        }

        private void HandleKey(Key key)
        {
            if (key == Key.Enter)
            {
                if (CurrentCanvas.NewDrawingObject == null)
                {
                    HandleKeyBeforeDrawing(key);
                }
                else
                {
                    HandleKeyWhileDrawing(key);
                }
            }
        }

        private void StartShape()
        {
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Polygon:
                    if (ucDrawingInputControlBase != null)
                    {
                        UnitPoint otherMousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        if (!ucDrawingInputControlBase.CanStartOnMouseLeftButtonDown())
                        {
                            break;
                        }
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                        int polygonSides = CurrentCanvas.Other1 is int sideCount
                            ? sideCount : throw new InvalidOperationException("Polygon side count is not available.");
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, new PolygonParameter(otherMousePoint, 0.0, polygonSides));
                        ucDrawingInputControlBase.OnMouseLeftButtonDown(CurrentCommandStatusExtended, otherMousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    else
                    {
                        int polygonSides = CurrentCanvas.Other1 is int sideCount
                            ? sideCount : throw new InvalidOperationException("Polygon side count is not available.");
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, new PolygonParameter(MousePoint, 0.0, polygonSides));
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                    }
                    CompleteFirstClick();
                    break;
                case CommonEnums.EShape.Text:
                    CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, new TextParameter(MousePoint, CurrentCanvas.Other1?.ToString()?.Trim() ?? string.Empty));
                    CompleteFirstClick();
                    break;
                case CommonEnums.EShape.Arc2:
                    if (ucDrawingInputControlBase != null)
                    {
                        UnitPoint secondMousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, secondMousePoint);
                        ucDrawingInputControlBase.OnMouseLeftButtonDown(CurrentCommandStatusExtended, secondMousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    else
                    {
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                    }
                    CompleteFirstClick();
                    break;
                case CommonEnums.EShape.RectangleUsingHeightWidth:
                    CreateRectangleFromDialog();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.LineUsingInputDialog:
                    CreateLineFromDialog();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.CircleUsingInputDialog:
                    CreateCircleFromDialog();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.PolygonUsingInputDialog:
                    CreatePolygonFromDialog();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.EllipseUsingInputDialog:
                    CreateEllipseFromDialog();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.PolyLine or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                    CompleteFirstClick();
                    break;
                case CommonEnums.EShape.Point:
                    if (ucDrawingInputControlBase != null)
                    {
                        UnitPoint thirdMousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, thirdMousePoint);
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.DoInvalidate();
                        CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
                        CurrentCanvas.NewDrawingObject = null;
                        previewPending = true;
                        ucDrawingInputControlBase.OnCompleteAndRepeateNew(CurrentCommandStatusExtended);
                    }
                    else
                    {
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.DoInvalidate();
                        CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
                        CurrentCanvas.NewDrawingObject = null;
                        previewPending = true;
                    }
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Circle:
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Rectangle:
                case CommonEnums.EShape.Ellipse:
                case CommonEnums.EShape.Arc3:
                case CommonEnums.EShape.Spline:
                case CommonEnums.EShape.Oval:
                    if (ucDrawingInputControlBase != null)
                    {
                        UnitPoint mousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, mousePoint);
                        ucDrawingInputControlBase.OnMouseLeftButtonDown(CurrentCommandStatusExtended, mousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    else
                    {
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                    }
                    CompleteFirstClick();
                    break;
                case CommonEnums.EShape.RadiusSlot:
                    RadiusSlotCompletion = DrawRadiusSlot();
                    break;
            }
        }

        private void CompleteFirstClick()
        {
            _ = CurrentCanvas.NewDrawingObject!.OnMouseDown(CurrentCanvas, MousePoint);
            ShowGuideAfterClick();
            CurrentCanvas.DoInvalidate();
        }

        private void HandleKeyBeforeDrawing(Key key)
        {
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Point:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Oval:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.RadiusSlot:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Spline:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Circle:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Rectangle:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Ellipse:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Polygon:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (key == Key.Enter && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase.CanStartOnMouseLeftButtonDown())
                        {
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        }
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.PolyLine:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanStartOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
        }

        private void ContinueShape()
        {
            if (CurrentCanvas.NewDrawingObject == null)
            {
                return;
            }
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Oval:
                    if (ucDrawingInputControlBase != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Spline:
                    if (ucDrawingInputControlBase != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Circle:
                    if (ucDrawingInputControlBase != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Rectangle:
                    if (ucDrawingInputControlBase != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Ellipse:
                    if (ucDrawingInputControlBase != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        if (CurrentCommandStatusExtended is CommandEnums.CommandStatusExtended.Step2 or CommandEnums.CommandStatusExtended.Step3)
                        {
                            ucDrawingInputControlBase.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        }
                    }
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.PolyLine:
                    {
                        UnitPoint[] polylinePoints = CurrentCanvas.NewDrawingObject.GetPolylinePoints(isAllPoints: false);
                        UnitPoint firstUnitPoint = polylinePoints[^2];
                        if (ucDrawingInputControlBase != null)
                        {
                            if (CurrentCanvas.CanDrawStraight)
                            {
                                MousePoint = CanvasCommandHelper.GetAngleSnapPoints(firstUnitPoint, MousePoint);
                            }
                            if (!CurrentCanvas.CanDrawStraight && CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                            {
                                MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                            }
                            MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        }
                        else
                        {
                            if (CurrentCanvas.CanDrawStraight)
                            {
                                MousePoint = CanvasCommandHelper.GetAngleSnapPoints(firstUnitPoint, MousePoint);
                            }
                            if (!CurrentCanvas.CanDrawStraight && CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                            {
                                MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                            }
                        }
                        break;
                    }
                case CommonEnums.EShape.Polygon:
                    if (GuideLine != null && CurrentCanvas.CanDrawStraight)
                    {
                        MousePoint = CanvasCommandHelper.GetAngleSnapPoints(GuideLine.LineParam.StartPoint, MousePoint);
                    }
                    if (ucDrawingInputControlBase != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    if (ucDrawingInputControlBase != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                    CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                    CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                    CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                    CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            CommonEnums.EDrawObjectMouseDown eDrawObjectMouseDown = CurrentCanvas.NewDrawingObject.OnMouseDown(CurrentCanvas, MousePoint);
            if (eDrawObjectMouseDown != CommonEnums.EDrawObjectMouseDown.Continue)
            {
                RemoveTemporaryObjects();
            }
            switch (eDrawObjectMouseDown)
            {
                case CommonEnums.EDrawObjectMouseDown.Done:
                    CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                    CompleteShape();
                    CurrentCanvas.SetCommand(new NoneCommand());
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                    break;
                case CommonEnums.EDrawObjectMouseDown.DoneRepeat:
                    if (ucDrawingInputControlBase != null)
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
                        RegisterNewObject(CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                        _ = CurrentCanvas.NewDrawingObject.OnMouseDown(CurrentCanvas, MousePoint);
                        ucDrawingInputControlBase.OnCompleteAndRepeate(CurrentCommandStatusExtended);
                        ucDrawingInputControlBase.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.ClearSnapPoint();
                        CurrentCanvas.DoInvalidate();
                    }
                    else
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
                        RegisterNewObject(CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                        _ = CurrentCanvas.NewDrawingObject.OnMouseDown(CurrentCanvas, MousePoint);
                        CurrentCanvas.ClearSnapPoint();
                        CurrentCanvas.DoInvalidate();
                    }
                    break;
                case CommonEnums.EDrawObjectMouseDown.Continue:
                    switch (CurrentCanvas.CurrentShape)
                    {
                        case CommonEnums.EShape.Spline:
                            if (ucDrawingInputControlBase != null)
                            {
                                ucDrawingInputControlBase.OnContinue(CurrentCommandStatusExtended);
                                ucDrawingInputControlBase.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                            }
                            break;
                        case CommonEnums.EShape.Arc2:
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                            if (ucDrawingInputControlBase != null && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                            {
                                ucDrawingInputControlBase.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                            }
                            break;
                        case CommonEnums.EShape.Arc3:
                            if (ucDrawingInputControlBase != null && (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 || CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3))
                            {
                                ucDrawingInputControlBase.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                            }
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                            break;
                        case CommonEnums.EShape.Arc:
                            {
                                ucDrawingInputControlBase?.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                                if (CurrentCanvas.NewDrawingObject is not ArcTool arcTool)
                                {
                                    break;
                                }
                                switch (arcTool.PointToDraw)
                                {
                                    case 2:
                                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                                        break;
                                    case 3:
                                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step4);
                                        break;
                                    default:
                                        break;
                                }
                                ucDrawingInputControlBase?.OnContinue(CurrentCommandStatusExtended);
                                break;
                            }
                        case CommonEnums.EShape.Ellipse:
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                            ucDrawingInputControlBase?.OnContinue(CurrentCommandStatusExtended);
                            break;
                        case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                            CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                            CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                            CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                            CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                            CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                            CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
                            CommonEnums.EShape.RectangleUsingHeightWidth or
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
                    CurrentCanvas.DoInvalidate();
                    break;
                case CommonEnums.EDrawObjectMouseDown.DoneRepeatNew:
                    if (CurrentCanvas.NewDrawingObject is OvalTool ovalTool)
                    {
                        ovalTool.OvalParam.DrawingObjects.ForEach(drawObject =>
                        {
                            drawObject.IsSelected = false;
                        });
                        CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, ovalTool.OvalParam.DrawingObjects);
                    }
                    else
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                    }
                    CompleteShape();
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    ucDrawingInputControlBase?.OnCompleteAndRepeateNew(CurrentCommandStatusExtended);
                    previewPending = true;
                    break;
                default:
                    break;
            }
        }

        private void HandleKeyWhileDrawing(Key key)
        {
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Spline:
                    if (ucDrawingInputControlBase == null)
                    {
                        break;
                    }
                    ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                    if (ucDrawingInputControlBase.CanContinueOnKeyDown(CurrentCommandStatusExtended))
                    {
                        HandleMouseDown();
                    }
                    else if (ucDrawingInputControlBase.CanCompleteOnKeyDown() && CurrentCanvas.NewDrawingObject is SplineTool splineTool)
                    {
                        splineTool.OnKeyDown(CurrentCanvas, Key.Enter);
                        CompleteShape();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                        ucDrawingInputControlBase?.OnCompleteAndRepeateNew(CurrentCommandStatusExtended);
                    }
                    break;
                case CommonEnums.EShape.Circle:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase.CanCompleteOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Rectangle:
                case CommonEnums.EShape.Oval:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase.CanCompleteOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Ellipse:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanCompleteOnKeyDown() || ucDrawingInputControlBase.CanContinueOnKeyDown(CurrentCommandStatusExtended))
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.PolyLine:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase.CanCompleteOnKeyDown())
                        {
                            HandleMouseDown();
                            break;
                        }
                        CompleteShape();
                        ucDrawingInputControlBase = null;
                        SelectCommand selectCommand = new();
                        CurrentCanvas.SetCommand(selectCommand);
                        selectCommand.ShowCommandStatus();
                    }
                    break;
                case CommonEnums.EShape.Polygon:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase.CanCompleteOnKeyDown())
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Arc2:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key);
                        if (ucDrawingInputControlBase.CanCompleteOnKeyDown() || ucDrawingInputControlBase.CanContinueOnKeyDown(CurrentCommandStatusExtended))
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc3:
                    if (ucDrawingInputControlBase != null)
                    {
                        ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase.CanCompleteOnKeyDown() || ucDrawingInputControlBase.CanContinueOnKeyDown(CurrentCommandStatusExtended))
                        {
                            HandleMouseDown();
                        }
                    }
                    break;
                case CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                    CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                    CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                    CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                    CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                default:
                    break;
            }
        }

        private void CreateLineFromDialog()
        {
            LineInputDialog? dialogInput = DialogHelper.GetDialogInput(new LineInputDialog(MousePoint));
            if (dialogInput != null)
            {
                CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, new LineParameter(dialogInput.StartPoint, HitUtil.LineEndpoint(dialogInput.StartPoint, ConversionHelper.DegressToRadians(dialogInput.Angle), dialogInput.Length)));
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                CompleteShape();
            }
        }

        private void CreateRectangleFromDialog()
        {
            RectangleWithWidthHeight? dialogInput = DialogHelper.GetDialogInput(new RectangleWithWidthHeight(MousePoint));
            if (dialogInput != null)
            {
                RectangleParameter rectangleParameter = new(dialogInput.StartPoint, dialogInput.Width, dialogInput.Height)
                {
                    Angle = dialogInput.Angle
                };
                CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, rectangleParameter);
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                CompleteShape();
            }
        }

        private void CreatePolygonFromDialog()
        {
            PolygonParameter? dialogInput = DialogHelper.GetDialogInput(new PolygonParameter(MousePoint, 100.0, 3));
            if (dialogInput != null)
            {
                int num = 360 / dialogInput.Sides;
                UnitPoint[] array = new UnitPoint[dialogInput.Sides];
                for (int i = 0; i < dialogInput.Sides; i++)
                {
                    double vertexAngle = dialogInput.InclinedAngle + (i * num);
                    double vertexX = dialogInput.CenterPoint.XWhole + (dialogInput.Radius * Math.Cos(ConversionHelper.DegressToRadians(vertexAngle)));
                    double vertexY = dialogInput.CenterPoint.YWhole + (dialogInput.Radius * Math.Sin(ConversionHelper.DegressToRadians(vertexAngle)));
                    ref UnitPoint reference = ref array[i];
                    reference = new UnitPoint(vertexX, vertexY);
                }
                dialogInput.PolygonPoints = [.. array];
                dialogInput.PolygonPoints.Add(dialogInput.CenterPoint);
                if (ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, dialogInput) is not PolygonTool polygonTool)
                {
                    return;
                }
                CurrentCanvas.NewDrawingObject = polygonTool;
                polygonTool.PolygonParam.InclinedAngle = dialogInput.InclinedAngle;
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, polygonTool);
                CompleteShape();
            }
        }

        private void CreateEllipseFromDialog()
        {
            EllipseWithWidthHeight? dialogInput = DialogHelper.GetDialogInput(new EllipseWithWidthHeight(MousePoint, 100.0, 50.0));
            if (dialogInput != null)
            {
                CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, new EllipseParameter(dialogInput.StartPoint, dialogInput.Width / 2.0, dialogInput.Height / 2.0, 0.0));
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                CompleteShape();
            }
        }

        private void CreateCircleFromDialog()
        {
            CircleParameter? dialogInput = DialogHelper.GetDialogInput(new CircleParameter(MousePoint, 100.0));
            if (dialogInput != null)
            {
                CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, dialogInput);
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                CompleteShape();
            }
        }

        private async Task DrawRadiusSlot()
        {
            if (ucDrawingInputControlBase != null)
            {
                MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            CadCanvas canvas = (CadCanvas)CurrentCanvas;
            RadiusSlotParameter parameter = new(MousePoint);
            RadiusSlotInput form = new(parameter);
            Func<RadiusSlotInput, Task>? present = canvas.PresentRadiusSlotInput;
            if (present == null)
            {
                DialogHelper.ShowAvaloniaDialog(canvas.GetOwnerWindow(), new FrmRadiusSlotInputDialog(form));
            }
            else
            {
                radiusSlotInputOpen = true;
                try
                {
                    await present(form).ConfigureAwait(true);
                }
                finally
                {
                    radiusSlotInputOpen = false;
                }
                if (canvas.CurrentCommand != this)
                {
                    return;
                }
            }

            if (form.Accepted)
            {
                List<IDrawObject> shapes = RadiusSlotTool.GetRadiusSlot(parameter).RadiusSlotParameter.DrawingObjects;
                foreach (IDrawObject shape in shapes)
                {
                    shape.IsSelected = false;
                }

                canvas.DataModel.AddObjects(canvas.DataModel.ActiveLayer, shapes);
                canvas.DoInvalidate();
            }
            ResetForNextShape();
            if (present != null)
            {
                previewPending = false;
            }
        }

        private void ResetForNextShape()
        {
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.ClearSnapPoint();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            ucDrawingInputControlBase?.OnCompleteAndRepeateNew(CurrentCommandStatusExtended);
            previewPending = true;
        }

        private void CompleteShape()
        {
            if (CurrentCanvas.NewDrawingObject is not { } drawingObject)
            {
                return;
            }
            drawingObject.CompleteDrawingOperation();
            RegisterNewObject(drawingObject);
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.ClearSnapPoint();
            CurrentCanvas.DoInvalidate();
        }

    }
}
