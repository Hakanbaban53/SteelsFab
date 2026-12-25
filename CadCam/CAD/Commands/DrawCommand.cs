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
        private UcDrawingInputControlBase? ucDrawingInputControlBase_0;

        private bool bool_3 = true;

        private bool bool_4;
        private bool radiusSlotInputOpen;
        internal Task RadiusSlotCompletion { get; private set; } = Task.CompletedTask;

        private TextTool? textTool_0;

        public override bool CanCompleteExecution
        {
            get => bool_3; set => bool_3 = value;
        }

        public List<IDrawObject> NewAddedObjects { get; private set; } = [];

        public DrawCommand()
        {
            CaptureSnapPoint = true;
        }

        public DrawCommand(UcDrawingInputControlBase? ucDrawingInputControlBase1)
        {
            CaptureSnapPoint = true;
            ucDrawingInputControlBase_0 = ucDrawingInputControlBase1;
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
                    Method5(commandSenderType);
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
                    Method5(commandSenderType);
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
                    Method9(key);
                }
            }
        }

        public override void Complete()
        {
            Method9(Key.Enter);
        }

        public override void Cancel()
        {
            ucDrawingInputControlBase_0 = null;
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
            string string_ = CurrentCanvas.GetStatusBarMessage("SELECTSHAPE");
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Point:
                    string_ = CurrentCanvas.GetStatusBarMessage("POINT");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("SLOT");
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
                        string_ = string.Empty;
                        CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
                        if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
                        {
                            text = CurrentCanvas.GetStatusBarMessage("SELECT_CENTER_POINT");
                        }
                        break;
                    }
                case CommonEnums.EShape.Spline:
                    string_ = CurrentCanvas.GetStatusBarMessage("SPLINE");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("LINE");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("CIRCLE");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("ARC");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("RECTANGLE");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("ELLIPSE");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("POLYGON");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("ARC");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("ARC");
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
                string text2 = string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} {1}", CurrentCanvas.GetStatusBarMessage("TEMPORARY_TRACKING_STATUS"), CurrentCanvas.GetStatusBarMessage("OFF"));
                text = string.IsNullOrEmpty(text) ? text2 : $"{text} | {text2}";
            }
            CurrentCanvas.SetStatusBarMessage(string_, text);
        }

        private void Method0(IDrawObject idrawObject_0)
        {
            if (idrawObject_0?.ShapeParam.Layer is not { } layer)
            {
                return;
            }
            if (NewAddedObjects.Count < 50)
            {
                if (idrawObject_0 is OvalTool ovalTool)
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
                    NewAddedObjects.Add(idrawObject_0);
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

        private void Method_1()
        {
            if (CurrentCanvas.NewDrawingObject is { } drawingObject)
            {
                UnitPoint unitPoint_ = UnitPoint.Empty;
                UnitPoint mousePoint = MousePoint;
                switch (CurrentCanvas.CurrentShape)
                {
                    case CommonEnums.EShape.Arc2:
                    case CommonEnums.EShape.Arc3:
                        if (drawingObject.ShapeParam is not Arc3Parameter arc3Parameter)
                        {
                            return;
                        }
                        unitPoint_ = arc3Parameter.P1;
                        break;
                    case CommonEnums.EShape.Polygon:
                        if (drawingObject.ShapeParam is not PolygonParameter polygonParameter)
                        {
                            return;
                        }
                        unitPoint_ = polygonParameter.CenterPoint;
                        break;
                    case CommonEnums.EShape.Circle:
                        if (drawingObject.ShapeParam is not CircleParameter circleParameter)
                        {
                            return;
                        }
                        unitPoint_ = circleParameter.CenterPoint;
                        break;
                    case CommonEnums.EShape.Arc:
                        if (drawingObject.ShapeParam is not ArcParameter arcParameter)
                        {
                            return;
                        }
                        unitPoint_ = arcParameter.CenterPoint;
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
                CreateGuideLine(unitPoint_, mousePoint);
            }
        }

        private void Method2()
        {
            if (CurrentCanvas.NewDrawingObject is not { } drawingObject)
            {
                return;
            }
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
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
                            unitPoint_ = arc3Parameter2.CenterPoint;
                            unitPoint_2 = arc3Parameter2.P2;
                        }
                        else
                        {
                            unitPoint_2 = MousePoint;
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
                            unitPoint_2 = MousePoint;
                        }
                        else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                        {
                            unitPoint_ = arc3Parameter.P2;
                            unitPoint_2 = MousePoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle:
                case CommonEnums.EShape.Polygon:
                    unitPoint_2 = MousePoint;
                    break;
                case CommonEnums.EShape.Arc:
                    if (drawingObject is ArcTool { ArcParam: var arcParam } arcTool && !arcParam.CenterPoint.IsNaN)
                    {
                        switch (arcTool.PointToDraw)
                        {
                            case 1:
                            case 2:
                                unitPoint_2 = (!arcParam.StartPoint.IsNaN) ? arcParam.StartPoint : MousePoint;
                                break;
                            case 3:
                                unitPoint_2 = (!arcParam.EndPoint.IsNaN) ? arcParam.EndPoint : MousePoint;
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
            if (!unitPoint_.IsEmpty)
            {
                if (!unitPoint_2.IsEmpty)
                {
                    UpdateGuideLine(bool3: true, unitPoint_);
                    UpdateGuideLine(bool3: false, unitPoint_2);
                }
                else
                {
                    UpdateGuideLine(bool3: true, unitPoint_);
                }
            }
            else if (!unitPoint_2.IsEmpty)
            {
                UpdateGuideLine(bool3: false, unitPoint_2);
            }
        }

        private void Method3()
        {
            DeleteGuideLine();
            if (textTool_0 != null)
            {
                CurrentCanvas.DataModel.TemporaryLayer.DeleteObject(textTool_0);
                textTool_0 = null;
            }
        }

        private void Method4()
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

        private void Method5(CommandEnums.CommandSenderType commandSenderType_0)
        {
            switch (commandSenderType_0)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    Method6();
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    Method7();
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    Method8();
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
        }

        private void Method6()
        {
            if (radiusSlotInputOpen)
            {
                return;
            }

            bool_4 = false;
            Method4();
            if (CurrentCanvas.NewDrawingObject == null)
            {
                Method10();
            }
            else
            {
                Method_12();
            }
        }

        private void Method7()
        {
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.PolyLine:
                    {
                        if (CurrentCanvas.NewDrawingObject == null)
                        {
                            if (ucDrawingInputControlBase_0 != null)
                            {
                                MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                            }
                            CurrentCanvas.DoInvalidate();
                            return;
                        }
                        UnitPoint[] polylinePoints = CurrentCanvas.NewDrawingObject.GetPolylinePoints(isAllPoints: false);
                        UnitPoint unitPoint_ = polylinePoints[^2];
                        if (CurrentCanvas.CanDrawStraight)
                        {
                            MousePoint = CanvasCommandHelper.GetAngleSnapPoints(unitPoint_, MousePoint);
                        }
                        if (ucDrawingInputControlBase_0 != null)
                        {
                            MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        }
                        break;
                    }
                case CommonEnums.EShape.Polygon:
                    if (CurrentCanvas.NewDrawingObject == null)
                    {
                        if (ucDrawingInputControlBase_0 != null)
                        {
                            MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        }
                        CurrentCanvas.DoInvalidate();
                        return;
                    }
                    if (GuideLine != null && CurrentCanvas.CanDrawStraight)
                    {
                        MousePoint = CanvasCommandHelper.GetAngleSnapPoints(GuideLine.LineParam.StartPoint, MousePoint);
                    }
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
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
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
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
            Method2();
            CurrentCanvas.NewDrawingObject.OnMouseMove(CurrentCanvas, MousePoint);
            ucDrawingInputControlBase_0?.SynchronizeFromDrawingObject(CurrentCanvas.NewDrawingObject);
            CurrentCanvas.DoInvalidate();
        }

        private void Method8()
        {
            // MouseUp already resolved the pointer through CommonCanvas.GetMousePoint.
            // Re-acquiring here can use a stale render hover state and move the preview
            // to a temporary tracking point the cursor did not reach.
            if (CurrentCanvas.NewDrawingObject != null)
            {
                CurrentCanvas.NewDrawingObject.OnMouseUp(CurrentCanvas, MousePoint);
            }
            else if (bool_4)
            {
                bool_4 = false;
                CurrentCanvas.SetCommand(new DrawCommand(ucDrawingInputControlBase_0));
                CurrentCanvas.CurrentCommand.Execute();
            }
        }

        private void Method9(Key key_0)
        {
            if (key_0 == Key.Enter)
            {
                if (CurrentCanvas.NewDrawingObject == null)
                {
                    Method11(key_0);
                }
                else
                {
                    Method13(key_0);
                }
            }
        }

        private void Method10()
        {
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Polygon:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        UnitPoint mousePoint3 = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        if (!ucDrawingInputControlBase_0.CanStartOnMouseLeftButtonDown())
                        {
                            break;
                        }
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                        int polygonSides = CurrentCanvas.Other1 is int sideCount
                            ? sideCount : throw new InvalidOperationException("Polygon side count is not available.");
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, new PolygonParameter(mousePoint3, 0.0, polygonSides));
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, mousePoint3, CurrentCanvas.NewDrawingObject);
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
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        UnitPoint mousePoint2 = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, mousePoint2);
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, mousePoint2, CurrentCanvas.NewDrawingObject);
                    }
                    else
                    {
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                    }
                    CompleteFirstClick();
                    break;
                case CommonEnums.EShape.RectangleUsingHeightWidth:
                    Method15();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.LineUsingInputDialog:
                    Method14();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.CircleUsingInputDialog:
                    Method18();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.PolygonUsingInputDialog:
                    Method16();
                    CurrentOperationStatus = CommandEnums.CommandStatus.DrawWithInputDialog;
                    CurrentCanvas.SetCommand(new DrawCommand());
                    break;
                case CommonEnums.EShape.EllipseUsingInputDialog:
                    Method17();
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
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        UnitPoint mousePoint4 = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, mousePoint4);
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.DoInvalidate();
                        CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
                        CurrentCanvas.NewDrawingObject = null;
                        bool_4 = true;
                        ucDrawingInputControlBase_0.OnCompleteAndRepeateNew(CurrentCommandStatusExtended);
                    }
                    else
                    {
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.DoInvalidate();
                        CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
                        CurrentCanvas.NewDrawingObject = null;
                        bool_4 = true;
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
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        UnitPoint mousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, mousePoint);
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, mousePoint, CurrentCanvas.NewDrawingObject);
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
            Method_1();
            CurrentCanvas.DoInvalidate();
        }

        private void Method11(Key key_0)
        {
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Point:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Oval:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.RadiusSlot:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Spline:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Circle:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Rectangle:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Ellipse:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Polygon:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (key_0 == Key.Enter && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase_0.CanStartOnMouseLeftButtonDown())
                        {
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        }
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.PolyLine:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanStartOnKeyDown())
                        {
                            Method6();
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

        private void Method_12()
        {
            if (CurrentCanvas.NewDrawingObject == null)
            {
                return;
            }
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Oval:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Spline:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Circle:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Rectangle:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Ellipse:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        if (CurrentCommandStatusExtended is CommandEnums.CommandStatusExtended.Step2 or CommandEnums.CommandStatusExtended.Step3)
                        {
                            ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        }
                    }
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.PolyLine:
                    {
                        UnitPoint[] polylinePoints = CurrentCanvas.NewDrawingObject.GetPolylinePoints(isAllPoints: false);
                        UnitPoint unitPoint_ = polylinePoints[^2];
                        if (ucDrawingInputControlBase_0 != null)
                        {
                            if (CurrentCanvas.CanDrawStraight)
                            {
                                MousePoint = CanvasCommandHelper.GetAngleSnapPoints(unitPoint_, MousePoint);
                            }
                            if (!CurrentCanvas.CanDrawStraight && CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                            {
                                MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                            }
                            MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        }
                        else
                        {
                            if (CurrentCanvas.CanDrawStraight)
                            {
                                MousePoint = CanvasCommandHelper.GetAngleSnapPoints(unitPoint_, MousePoint);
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
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                    }
                    break;
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                        {
                            MousePoint = CurrentCanvas.SnapPoint.SnapPoint;
                        }
                        MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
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
                Method3();
            }
            switch (eDrawObjectMouseDown)
            {
                case CommonEnums.EDrawObjectMouseDown.Done:
                    CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                    Method21();
                    CurrentCanvas.SetCommand(new NoneCommand());
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                    break;
                case CommonEnums.EDrawObjectMouseDown.DoneRepeat:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
                        Method0(CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShapeAt(CurrentCanvas.CurrentShape, MousePoint);
                        _ = CurrentCanvas.NewDrawingObject.OnMouseDown(CurrentCanvas, MousePoint);
                        ucDrawingInputControlBase_0.OnCompleteAndRepeate(CurrentCommandStatusExtended);
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.ClearSnapPoint();
                        CurrentCanvas.DoInvalidate();
                    }
                    else
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                        CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
                        Method0(CurrentCanvas.NewDrawingObject);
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
                            if (ucDrawingInputControlBase_0 != null)
                            {
                                ucDrawingInputControlBase_0.OnContinue(CurrentCommandStatusExtended);
                                ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                            }
                            break;
                        case CommonEnums.EShape.Arc2:
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                            if (ucDrawingInputControlBase_0 != null && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                            {
                                ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                            }
                            break;
                        case CommonEnums.EShape.Arc3:
                            if (ucDrawingInputControlBase_0 != null && (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 || CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3))
                            {
                                ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
                            }
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                            break;
                        case CommonEnums.EShape.Arc:
                            {
                                ucDrawingInputControlBase_0?.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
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
                                ucDrawingInputControlBase_0?.OnContinue(CurrentCommandStatusExtended);
                                break;
                            }
                        case CommonEnums.EShape.Ellipse:
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                            ucDrawingInputControlBase_0?.OnContinue(CurrentCommandStatusExtended);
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
                        ovalTool.OvalParam.DrawingObjects.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.IsSelected = false;
                        });
                        CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, ovalTool.OvalParam.DrawingObjects);
                    }
                    else
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                    }
                    Method21();
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    ucDrawingInputControlBase_0?.OnCompleteAndRepeateNew(CurrentCommandStatusExtended);
                    bool_4 = true;
                    break;
                default:
                    break;
            }
        }

        private void Method13(Key key_0)
        {
            switch (CurrentCanvas.CurrentShape)
            {
                case CommonEnums.EShape.Spline:
                    if (ucDrawingInputControlBase_0 == null)
                    {
                        break;
                    }
                    ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                    if (ucDrawingInputControlBase_0.CanContinueOnKeyDown(CurrentCommandStatusExtended))
                    {
                        Method6();
                    }
                    else if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown() && CurrentCanvas.NewDrawingObject is SplineTool splineTool)
                    {
                        splineTool.OnKeyDown(CurrentCanvas, Key.Enter);
                        Method21();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                        ucDrawingInputControlBase_0?.OnCompleteAndRepeateNew(CurrentCommandStatusExtended);
                    }
                    break;
                case CommonEnums.EShape.Circle:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Rectangle:
                case CommonEnums.EShape.Oval:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Ellipse:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown() || ucDrawingInputControlBase_0.CanContinueOnKeyDown(CurrentCommandStatusExtended))
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.PolyLine:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
                        {
                            Method6();
                            break;
                        }
                        Method21();
                        ucDrawingInputControlBase_0 = null;
                        CurrentCanvas.SetCommand(new SelectCommand());
                    }
                    break;
                case CommonEnums.EShape.Polygon:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Arc2:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, key_0);
                        if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown() || ucDrawingInputControlBase_0.CanContinueOnKeyDown(CurrentCommandStatusExtended))
                        {
                            Method6();
                        }
                    }
                    break;
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc3:
                    if (ucDrawingInputControlBase_0 != null)
                    {
                        ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject, Key.Enter);
                        if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown() || ucDrawingInputControlBase_0.CanContinueOnKeyDown(CurrentCommandStatusExtended))
                        {
                            Method6();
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

        private void Method14()
        {
            LineInputDialog? dialogInput = DialogHelper.GetDialogInput(new LineInputDialog(MousePoint));
            if (dialogInput != null)
            {
                CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, new LineParameter(dialogInput.StartPoint, HitUtil.LineEndpoint(dialogInput.StartPoint, ConversionHelper.DegressToRadians(dialogInput.Angle), dialogInput.Length)));
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                Method21();
            }
        }

        private void Method15()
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
                Method21();
            }
        }

        private void Method16()
        {
            PolygonParameter? dialogInput = DialogHelper.GetDialogInput(new PolygonParameter(MousePoint, 100.0, 3));
            if (dialogInput != null)
            {
                int num = 360 / dialogInput.Sides;
                UnitPoint[] array = new UnitPoint[dialogInput.Sides];
                for (int i = 0; i < dialogInput.Sides; i++)
                {
                    double double_ = dialogInput.InclinedAngle + (i * num);
                    double double_2 = dialogInput.CenterPoint.XWhole + (dialogInput.Radius * Math.Cos(ConversionHelper.DegressToRadians(double_)));
                    double double_3 = dialogInput.CenterPoint.YWhole + (dialogInput.Radius * Math.Sin(ConversionHelper.DegressToRadians(double_)));
                    ref UnitPoint reference = ref array[i];
                    reference = new UnitPoint(double_2, double_3);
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
                Method21();
            }
        }

        private void Method17()
        {
            EllipseWithWidthHeight? dialogInput = DialogHelper.GetDialogInput(new EllipseWithWidthHeight(MousePoint, 100.0, 50.0));
            if (dialogInput != null)
            {
                CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, new EllipseParameter(dialogInput.StartPoint, dialogInput.Width / 2.0, dialogInput.Height / 2.0, 0.0));
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                Method21();
            }
        }

        private void Method18()
        {
            CircleParameter? dialogInput = DialogHelper.GetDialogInput(new CircleParameter(MousePoint, 100.0));
            if (dialogInput != null)
            {
                CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CurrentCanvas.CurrentShape, dialogInput);
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                Method21();
            }
        }

        private async Task DrawRadiusSlot()
        {
            if (ucDrawingInputControlBase_0 != null)
            {
                MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, CurrentCanvas.NewDrawingObject);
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
            Method20();
            if (present != null)
            {
                bool_4 = false;
            }
        }

        private void Method20()
        {
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.ClearSnapPoint();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            ucDrawingInputControlBase_0?.OnCompleteAndRepeateNew(CurrentCommandStatusExtended);
            bool_4 = true;
        }

        private void Method21()
        {
            if (CurrentCanvas.NewDrawingObject is not { } drawingObject)
            {
                return;
            }
            drawingObject.CompleteDrawingOperation();
            Method0(drawingObject);
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.ClearSnapPoint();
            CurrentCanvas.DoInvalidate();
        }

    }
}
