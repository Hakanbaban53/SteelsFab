using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class MicroJointCommand : BaseCommand
    {
        private class MicroJointShapes
        {
            public required List<IDrawObject> DrawingObjects { get; set; }

            public required List<IDrawObject> DrawObjects { get; set; }

            public required List<IDrawObject>? OtherDrawObjects { get; set; }

            public required CloseShapeTool ClosedShapeOuterLayer { get; set; }

            public required CAMShapeTool CamShape { get; set; }
        }

        private readonly double otherCurrentHitWidth = 0.01;

        public MicroJointCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CaptureSnapPoint)
            {
                CurrentCanvas.DoInvalidate();
            }
            ShowCommandStatus();
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CurrentCanvas is CamCanvas canvas && CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseUp)
            {
                HandleClick(canvas, mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_ANY_POINT_ON_THE_CUTTING_PATH"));
        }

        private void HandleClick(CamCanvas wPFCamCanvas, UnitPoint unitPoint)
        {
            double hitWidth = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint, includeBevels: false);
            if (@class?.HitObject is not CloseShapeTool closeShapeTool)
            {
                return;
            }
            LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(closeShapeTool);
            if (leadPoint == null && closeShapeTool.IsOuterShape)
            {
                leadPoint = wPFCamCanvas.ToolPath.FindSlicingLeadPoint(@class.CamShape);
            }
            if (leadPoint != null)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information);
                return;
            }
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, unitPoint, wPFCamCanvas, null, hitWidth, skipLoops: false);
            if (class2 == null || class2.SegmentIndex < 0)
            {
                return;
            }
            CloseShapeTool contour = class2.Contour;
            if (contour == null)
            {
                return;
            }
            IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects[class2.SegmentIndex];
            if (drawObject.ShapeParam.HasBevel())
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MICROJOINT_CAN_NOT_PERFORM_ON_BEVEL"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information);
                return;
            }
            List<CAMShapeTool> camShapes = [];
            if (closeShapeTool.CloseShapeParam.DrawingObjects.Any(otherDrawObject => otherDrawObject.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore))
            {
                if (!AddMicroJointToSimilarShapes(wPFCamCanvas, @class.CamShape, unitPoint, wPFCamCanvas.ConfigurationSettings.MicroJointLength, out camShapes))
                {
                    return;
                }
                @class.CamShape.ShapeParam.SetDirty(isDirty: true);
                if (!camShapes.IsNullOrEmpty())
                {
                    foreach (CAMShapeTool item in camShapes)
                    {
                        item.CAMShapeParam.SetDirty(isDirty: true);
                    }
                }
                CurrentCanvas.DoInvalidate();
            }
            else
            {
                double microJointLength = wPFCamCanvas.ConfigurationSettings.MicroJointLength;
                if (AddMicroJointToShape(wPFCamCanvas, @class.CamShape, closeShapeTool, unitPoint, microJointLength))
                {
                    closeShapeTool.InvalidateContourRegion();
                    @class.CamShape.ShapeParam.SetDirty(isDirty: true);
                    CurrentCanvas.DoInvalidate();
                }
            }
        }

        private bool AddMicroJointToShape(ICanvas canvas, CAMShapeTool camShape, CloseShapeTool closeShape, UnitPoint unitPoint, double microJointLength)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            if (drawingObjects.Any(drawObject => drawObject.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore))
            {
                return false;
            }
            if (ReplaceContourSegments(canvas, camShape, closeShape, drawingObjects, unitPoint, microJointLength))
            {
                closeShape.LineCurvesLight.Clear();
                closeShape.LineCurves.Clear();
                return true;
            }
            return false;
        }

        private bool AddMicroJointToSimilarShapes(CamCanvas camCanvas, CAMShapeTool camShape, UnitPoint unitPoint, double microJointLength, out List<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> source = [.. from CAMShapeTool cAMShapeTool in camCanvas.DataModel.DrawingObjects.Where(drawObject => drawObject is CAMShapeTool)
                                         where cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId
                                         select cAMShapeTool];
            camShapes = [.. source.Where(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(otherDrawObject => otherDrawObject.PointInObject(camCanvas, unitPoint)))];
            bool flag = false;
            List<MicroJointShapes> list = [];
            foreach (CAMShapeTool item in camShapes)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<IDrawObject> drawingObjects = closedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                List<IDrawObject> drawObjects = drawingObjects.CloneWithSameId();
                List<IDrawObject>? otherDrawObjects = SplitForMicroJoint(camCanvas, drawingObjects, unitPoint, microJointLength);
                list.Add(new MicroJointShapes
                {
                    DrawingObjects = drawingObjects,
                    DrawObjects = drawObjects,
                    OtherDrawObjects = otherDrawObjects,
                    ClosedShapeOuterLayer = closedShapeOuterLayer,
                    CamShape = item
                });
                if (otherDrawObjects == null)
                {
                    flag = true;
                    break;
                }
            }
            if (flag)
            {
                foreach (MicroJointShapes microJointShapes in list)
                {
                    microJointShapes.DrawingObjects.Clear();
                    microJointShapes.DrawingObjects.AddRange(microJointShapes.DrawObjects);
                }
                return false;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (MicroJointShapes otherMicroJointShapes in list)
            {
                UndoRedoMicroJoint undoRedoMicroJoint = new(otherMicroJointShapes.CamShape.UniqueID, otherMicroJointShapes.ClosedShapeOuterLayer.Id, otherMicroJointShapes.OtherDrawObjects ?? throw new UnreachableException("OtherDrawObjects has no value."), otherMicroJointShapes.DrawObjects);
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoMicroJoint);
                otherMicroJointShapes.ClosedShapeOuterLayer.LineCurvesLight.Clear();
                otherMicroJointShapes.ClosedShapeOuterLayer.LineCurves.Clear();
                otherMicroJointShapes.ClosedShapeOuterLayer.InvalidateContourRegion();
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            return true;
        }

        private bool ReplaceContourSegments(ICanvas canvas, CAMShapeTool camShape, CloseShapeTool closeShape, List<IDrawObject> drawingObjects, UnitPoint unitPoint, double microJointLength)
        {
            List<IDrawObject> list = drawingObjects.CloneWithSameId();
            List<IDrawObject>? drawObjects = SplitForMicroJoint(canvas, drawingObjects, unitPoint, microJointLength);
            if (drawObjects == null)
            {
                drawingObjects.Clear();
                drawingObjects.AddRange(list);
                return false;
            }
            UndoRedoMicroJoint undoRedoMicroJoint = new(camShape.UniqueID, closeShape.Id, drawObjects, list);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoMicroJoint);
            return true;
        }

        private bool CanTakeMicroJoint(IDrawObject drawObject)
        {
            bool result;
            if (!(result = MicroJointHelper.IsValidObjectToGenerateMicroJoint(drawObject)))
            {
                CurrentCanvas.SetStatusBarMessage(string.Empty);
                CurrentCanvas.SetStatusBarMessage(CommonFunction.GetUIMessage("MICRO_JOINT_NOT_VALID_AT_THIS_POINT"));
            }
            else
            {
                CurrentCanvas.SetStatusBarMessage(string.Empty);
                CurrentCanvas.SetStatusBarMessage(CurrentCanvas.GetStatusBarMessage("SELECT_ANY_POINT_ON_THE_CUTTING_PATH"));
            }
            return result;
        }

        private List<IDrawObject>? SplitForMicroJoint(ICanvas canvas, List<IDrawObject> drawingObjects, UnitPoint point, double microJointLength)
        {
            double num = microJointLength / 2.0;
            int splitIndex = -1;
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                if (drawObject is EllipseTool)
                {
                    List<IDrawObject> lines = PolyLineTool.GetLines(drawObject.GetPolylinePoints(isAllPoints: true));
                    if (drawingObjects.Count == i + 1)
                    {
                        drawingObjects.RemoveAt(i);
                        drawingObjects.AddRange(lines);
                    }
                    else
                    {
                        drawingObjects.RemoveAt(i);
                        drawingObjects.InsertRange(i, lines);
                    }
                    i += lines.Count;
                }
            }
            for (int j = 0; j < drawingObjects.Count; j++)
            {
                IDrawObject otherDrawObject = drawingObjects[j];
                if (CanTakeMicroJoint(otherDrawObject) && otherDrawObject.PointInObject(canvas, point))
                {
                    splitIndex = j;
                    break;
                }
            }
            int previousIndex;
            switch (splitIndex)
            {
                case -1:
                    return null;
                default:
                    previousIndex = splitIndex - 1;
                    break;
                case 0:
                    previousIndex = drawingObjects.Count - 1;
                    break;
            }
            int backIndex = previousIndex;
            IDrawObject secondDrawObject = drawingObjects[splitIndex];
            point = MicroJointEndPoint(secondDrawObject, point);
            List<IDrawObject> drawObjects = SplitAtPoint(secondDrawObject, ref point);
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            KeepContourDirection(drawingObjects[backIndex], ref drawObjects);
            drawingObjects.RemoveAt(splitIndex);
            drawingObjects.InsertRange(splitIndex, drawObjects);
            double remainingLength = num;
            int nextIndex = splitIndex + 1;
            if (drawObjects.Count == 1)
            {
                UnitPoint[] polylinePoints = drawingObjects[backIndex].GetPolylinePoints(isAllPoints: false);
                if (IsAtHit(polylinePoints.First(), point) || IsAtHit(polylinePoints.Last(), point))
                {
                    nextIndex = splitIndex;
                    splitIndex = backIndex;
                    backIndex = (splitIndex == 0) ? (drawingObjects.Count - 1) : (splitIndex - 1);
                }
            }
            double length = remainingLength;
            int stopIndex = 0;
            List<IDrawObject> list = [];
            for (int k = nextIndex; k < drawingObjects.Count; k++)
            {
                stopIndex = k;
                IDrawObject thirdDrawObject = drawingObjects[k];
                if (CanTakeMicroJoint(thirdDrawObject))
                {
                    double previousLength = LengthOf(thirdDrawObject);
                    remainingLength -= previousLength;
                    if (remainingLength <= 0.0)
                    {
                        break;
                    }
                    length -= previousLength;
                    nextIndex = k;
                    list.Add(thirdDrawObject);
                    continue;
                }
                return null;
            }
            if (remainingLength > 0.0)
            {
                nextIndex = 0;
                for (int l = 0; l < drawingObjects.Count; l++)
                {
                    stopIndex = l;
                    IDrawObject fourthDrawObject = drawingObjects[l];
                    if (CanTakeMicroJoint(fourthDrawObject))
                    {
                        double nextLength = LengthOf(fourthDrawObject);
                        remainingLength -= nextLength;
                        if (remainingLength <= 0.0)
                        {
                            break;
                        }
                        length -= nextLength;
                        nextIndex = l;
                        list.Add(fourthDrawObject);
                        continue;
                    }
                    return null;
                }
            }
            IDrawObject fifthDrawObject = drawingObjects[stopIndex];
            UnitPoint unitPoint = point;
            if (stopIndex != splitIndex + 1)
            {
                UnitPoint empty = UnitPoint.Empty;
                empty = (stopIndex != 0) ? SharedPoint(drawingObjects[stopIndex], drawingObjects[stopIndex - 1]) : SharedPoint(drawingObjects[stopIndex], drawingObjects.Last());
                if (!empty.IsEmpty && !empty.IsNaN && !empty.IsNull)
                {
                    unitPoint = empty;
                }
            }
            UnitPoint otherUnitPoint = FindMicroJointStart(drawingObjects[stopIndex], length, unitPoint);
            List<IDrawObject> otherDrawObjects = SplitAtPoint(drawingObjects[stopIndex], ref otherUnitPoint);
            backIndex = (stopIndex == 0) ? (drawingObjects.Count - 1) : (stopIndex - 1);
            KeepContourDirection(drawingObjects[backIndex], ref otherDrawObjects);
            if (otherDrawObjects.Count > 1)
            {
                UnitPoint[] otherPolylinePoints = otherDrawObjects[0].GetPolylinePoints(isAllPoints: false);
                if (!IsAtHit(otherPolylinePoints.First(), unitPoint) && !IsAtHit(otherPolylinePoints.Last(), unitPoint))
                {
                    otherDrawObjects[1].OperationMode = AsMicroJoint(otherDrawObjects[1].OperationMode);
                }
                else
                {
                    otherDrawObjects[0].OperationMode = AsMicroJoint(otherDrawObjects[0].OperationMode);
                }
            }
            drawingObjects.RemoveAt(stopIndex);
            drawingObjects.InsertRange(stopIndex, otherDrawObjects);
            if (stopIndex < splitIndex)
            {
                splitIndex++;
            }
            remainingLength = num;
            nextIndex = splitIndex;
            double backRemaining = remainingLength;
            int lastVisitedIndex = 0;
            int walkBackIndex = splitIndex;
            while (walkBackIndex > -1)
            {
                lastVisitedIndex = walkBackIndex;
                IDrawObject sixthDrawObject = drawingObjects[walkBackIndex];
                if (CanTakeMicroJoint(sixthDrawObject))
                {
                    double walkBackLength = LengthOf(sixthDrawObject);
                    remainingLength -= walkBackLength;
                    if (remainingLength <= 0.0)
                    {
                        break;
                    }
                    backRemaining -= walkBackLength;
                    nextIndex = walkBackIndex;
                    list.Add(sixthDrawObject);
                    walkBackIndex--;
                    continue;
                }
                return null;
            }
            if (remainingLength > 0.0)
            {
                nextIndex = drawingObjects.Count - 1;
                int walkForwardIndex = nextIndex;
                while (walkForwardIndex > -1)
                {
                    lastVisitedIndex = walkForwardIndex;
                    IDrawObject seventhDrawObject = drawingObjects[walkForwardIndex];
                    if (CanTakeMicroJoint(seventhDrawObject))
                    {
                        double walkForwardLength = LengthOf(seventhDrawObject);
                        remainingLength -= walkForwardLength;
                        if (remainingLength <= 0.0)
                        {
                            break;
                        }
                        backRemaining -= walkForwardLength;
                        nextIndex = walkForwardIndex;
                        list.Add(seventhDrawObject);
                        walkForwardIndex--;
                        continue;
                    }
                    return null;
                }
            }
            fifthDrawObject = drawingObjects[lastVisitedIndex];
            unitPoint = MicroJointEndPoint(fifthDrawObject, point);
            if (lastVisitedIndex != splitIndex)
            {
                UnitPoint otherEmpty = UnitPoint.Empty;
                otherEmpty = (lastVisitedIndex != drawingObjects.Count - 1) ? SharedPoint(drawingObjects[lastVisitedIndex], drawingObjects[lastVisitedIndex + 1]) : SharedPoint(drawingObjects[lastVisitedIndex], drawingObjects[0]);
                if (!otherEmpty.IsEmpty && !otherEmpty.IsNaN && !otherEmpty.IsNull)
                {
                    unitPoint = otherEmpty;
                }
            }
            otherUnitPoint = FindMicroJointStart(drawingObjects[lastVisitedIndex], backRemaining, unitPoint);
            otherDrawObjects = SplitAtPoint(drawingObjects[lastVisitedIndex], ref otherUnitPoint);
            backIndex = (lastVisitedIndex == 0) ? (drawingObjects.Count - 1) : (lastVisitedIndex - 1);
            KeepContourDirection(drawingObjects[backIndex], ref otherDrawObjects);
            if (otherDrawObjects.Count > 1)
            {
                UnitPoint[] secondPolylinePoints = otherDrawObjects[0].GetPolylinePoints(isAllPoints: false);
                if (!IsAtHit(secondPolylinePoints.First(), unitPoint) && !IsAtHit(secondPolylinePoints.Last(), unitPoint))
                {
                    otherDrawObjects[1].OperationMode = AsMicroJoint(otherDrawObjects[1].OperationMode);
                }
                else
                {
                    otherDrawObjects[0].OperationMode = AsMicroJoint(otherDrawObjects[0].OperationMode);
                }
            }
            drawingObjects.RemoveAt(lastVisitedIndex);
            drawingObjects.InsertRange(lastVisitedIndex, otherDrawObjects);
            list.ForEach(eighthDrawObject =>
            {
                eighthDrawObject.OperationMode = AsMicroJoint(eighthDrawObject.OperationMode);
            });
            return drawingObjects;
        }

        private static OperationInfo AsMicroJoint(OperationInfo operationMode)
        {
            OperationInfo operationInfo = operationMode.Clone();
            operationInfo.Mode = CommonEnums.EOperationMode.MicroJoint;
            return operationInfo;
        }

        private UnitPoint FindMicroJointStart(IDrawObject drawObject, double length, UnitPoint unitPoint)
        {
            UnitPoint result = UnitPoint.Empty;
            double currentHitWidth = CurrentCanvas.CoOrdinateSys.CurrentHitWidth;
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        if (AreWithinHitWidth(curveParameter.StartPoint, unitPoint, currentHitWidth))
                        {
                            double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveParameter.Radius, length);
                            double angle = curveParameter.StartAngle + arcSweepAngle;
                            if (!curveParameter.IsAngleOnCurve(angle, 0.1))
                            {
                                angle = curveParameter.StartAngle - arcSweepAngle;
                            }
                            double num = ConversionHelper.DegressToRadians(angle);
                            result = HitUtil.LineEndpointFloating(curveParameter.CenterPoint, num, curveParameter.Radius, roundToWhole: false);
                        }
                        else
                        {
                            double otherArcSweepAngle = ArcHelper.GetArcSweepAngle(curveParameter.Radius, length);
                            double otherAngle = curveParameter.EndAngle - otherArcSweepAngle;
                            if (!curveParameter.IsAngleOnCurve(otherAngle, 0.1))
                            {
                                otherAngle = curveParameter.EndAngle + otherArcSweepAngle;
                            }
                            double num = ConversionHelper.DegressToRadians(otherAngle);
                            result = HitUtil.LineEndpointFloating(curveParameter.CenterPoint, num, curveParameter.Radius, roundToWhole: false);
                        }
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        if (AreWithinHitWidth(lineParameter.StartPoint, unitPoint, currentHitWidth))
                        {
                            double num = LineHelper.LineAngleR(lineParameter.StartPoint, lineParameter.EndPoint, 0.0);
                            result = HitUtil.LineEndpointFloating(lineParameter.StartPoint, num, length, roundToWhole: false);
                        }
                        else
                        {
                            double num = LineHelper.LineAngleR(lineParameter.EndPoint, lineParameter.StartPoint, 0.0);
                            result = HitUtil.LineEndpointFloating(lineParameter.EndPoint, num, length, roundToWhole: false);
                        }
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                        if (AreWithinHitWidth(arcParameter.StartPoint, unitPoint, currentHitWidth))
                        {
                            double secondArcSweepAngle = ArcHelper.GetArcSweepAngle(arcParameter.Radius, length);
                            double num = ConversionHelper.DegressToRadians(secondArcSweepAngle + arcParameter.StartAngle);
                            result = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, num, arcParameter.Radius, roundToWhole: false);
                        }
                        else
                        {
                            double thirdArcSweepAngle = ArcHelper.GetArcSweepAngle(arcParameter.Radius, length);
                            double num = ConversionHelper.DegressToRadians(arcParameter.EndAngle - thirdArcSweepAngle);
                            result = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, num, arcParameter.Radius, roundToWhole: false);
                        }
                        break;
                    }
                case CommonEnums.EShape.PolyLine:
                    {
                        PolyLineParameter polyLineParameter = (PolyLineParameter)drawObject.ShapeParam;
                        List<UnitPoint> polylinePoints = polyLineParameter.PolylinePoints;
                        for (int i = 0; i < polylinePoints.Count - 1; i++)
                        {
                            UnitPoint otherUnitPoint = polylinePoints[i];
                            UnitPoint thirdUnitPoint = polylinePoints[i + 1];
                            double num;
                            if (!AreWithinHitWidth(otherUnitPoint, unitPoint, currentHitWidth))
                            {
                                if (AreWithinHitWidth(thirdUnitPoint, unitPoint, currentHitWidth))
                                {
                                    num = LineHelper.LineAngleR(thirdUnitPoint, otherUnitPoint, 0.0);
                                    result = HitUtil.LineEndpointFloating(thirdUnitPoint, num, length, roundToWhole: false);
                                    break;
                                }
                                continue;
                            }
                            num = LineHelper.LineAngleR(otherUnitPoint, thirdUnitPoint, 0.0);
                            result = HitUtil.LineEndpointFloating(otherUnitPoint, num, length, roundToWhole: false);
                            break;
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                    CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                    CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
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
            return result;
        }

        private List<IDrawObject> SplitAtPoint(IDrawObject otherDrawObject, ref UnitPoint unitPoint)
        {
            List<IDrawObject> list = [];
            IDrawObject? drawObject = null;
            IDrawObject? shape = null;
            switch (otherDrawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)otherDrawObject.ShapeParam;
                        double angle = LineHelper.LineAngle(curveParameter.CenterPoint, unitPoint);
                        unitPoint = HitUtil.LineEndpointFloating(curveParameter.CenterPoint, ConversionHelper.DegressToRadians(angle), curveParameter.Radius, roundToWhole: false);
                        if (!IsAtHit(unitPoint, curveParameter.StartPoint) && !IsAtHit(unitPoint, curveParameter.EndPoint))
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartPoint, unitPoint, curveParameter.Direction)
                            {
                                IsGenerated = curveParameter.IsGenerated
                            });
                            shape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, unitPoint, curveParameter.EndPoint, curveParameter.Direction)
                            {
                                IsGenerated = curveParameter.IsGenerated
                            });
                        }
                        else
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
                        }
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        LineParameter lineParameter = (LineParameter)otherDrawObject.ShapeParam;
                        UnitPoint startPoint = lineParameter.StartPoint;
                        UnitPoint endPoint = lineParameter.EndPoint;
                        unitPoint = LineHelper.NearestPointOnLineShortExtended(startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, unitPoint.XWhole, unitPoint.YWhole, isUnbounded: false);
                        if (!IsAtHit(unitPoint, lineParameter.StartPoint) && !IsAtHit(unitPoint, lineParameter.EndPoint))
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.StartPoint, unitPoint));
                            shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, lineParameter.EndPoint));
                        }
                        else
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)otherDrawObject.ShapeParam;
                        double lineAngle = LineHelper.LineAngle(circleParameter.CenterPoint, unitPoint);
                        double eAngle = lineAngle + 180.0;
                        drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(circleParameter.CenterPoint, circleParameter.Radius, lineAngle, eAngle));
                        shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(circleParameter.CenterPoint, circleParameter.Radius, eAngle, lineAngle));
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter = (ArcParameter)otherDrawObject.ShapeParam;
                        double angle = LineHelper.LineAngle(arcParameter.CenterPoint, unitPoint);
                        unitPoint = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, ConversionHelper.DegressToRadians(angle), arcParameter.Radius, roundToWhole: false);
                        if (!IsAtHit(unitPoint, arcParameter.StartPoint) && !IsAtHit(unitPoint, arcParameter.EndPoint))
                        {
                            if (ArcHelper.IsAngleOnArc(arcParameter, angle, 0.0))
                            {
                                drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, unitPoint, arcParameter.Direction, arcParameter.IsGenerated));
                                shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, unitPoint, arcParameter.EndPoint, arcParameter.Direction, arcParameter.IsGenerated));
                            }
                        }
                        else
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter);
                        }
                        break;
                    }
                case CommonEnums.EShape.PolyLine:
                    {
                        PolyLineParameter polyLineParameter = (PolyLineParameter)otherDrawObject.ShapeParam;
                        List<UnitPoint> polylinePoints = polyLineParameter.PolylinePoints;
                        double num = CurrentCanvas.CoOrdinateSys.GetHitWidth();
                        if (num > 3.0)
                        {
                            num = 3.0;
                        }
                        int splitIndex = -1;
                        for (int i = 0; i < polylinePoints.Count - 1; i++)
                        {
                            if (LineHelper.IsPointInLine(polylinePoints[i], polylinePoints[i + 1], unitPoint, num))
                            {
                                splitIndex = i + 1;
                                break;
                            }
                        }
                        if (splitIndex != -1)
                        {
                            if (!IsAtHit(unitPoint, polylinePoints.First()) && !IsAtHit(unitPoint, polylinePoints.Last()))
                            {
                                List<UnitPoint> points = [.. polylinePoints.Take(splitIndex)];
                                points.Add(unitPoint);
                                drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(points));
                                List<UnitPoint> unitPoints = [.. polylinePoints.Skip(splitIndex)];
                                unitPoints.Insert(0, unitPoint);
                                shape = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(unitPoints));
                            }
                            else
                            {
                                drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, polyLineParameter);
                            }
                        }
                        break;
                    }
                case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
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
            if (drawObject != null)
            {
                drawObject.OperationMode = new OperationInfo(otherDrawObject.OperationMode.Mode);
                if (otherDrawObject.ShapeParam.Bevel != null)
                {
                    drawObject.ShapeParam.Bevel = otherDrawObject.ShapeParam.Bevel.Clone();
                }
                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                list.Add(drawObject);
            }
            if (shape != null)
            {
                shape.OperationMode = new OperationInfo(otherDrawObject.OperationMode.Mode);
                if (otherDrawObject.ShapeParam.Bevel != null)
                {
                    shape.ShapeParam.Bevel = otherDrawObject.ShapeParam.Bevel.Clone();
                }
                shape.ShapeParam.CutEdgeNotCutEdgeInfo = otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                list.Add(shape);
            }
            return list;
        }

        private UnitPoint MicroJointEndPoint(IDrawObject drawObject, UnitPoint secondUnitPoint)
        {
            double num;
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        num = LineHelper.LineAngle(curveParameter.CenterPoint, secondUnitPoint);
                        secondUnitPoint = HitUtil.LineEndpointFloating(curveParameter.CenterPoint, ConversionHelper.DegressToRadians(num), curveParameter.Radius, roundToWhole: false);
                        if (!ArcHelper.IsPointOnCurve(curveParameter, secondUnitPoint, 0.0))
                        {
                            double startAngleDifference = Math.Abs(LineHelper.LineAngle(curveParameter.CenterPoint, curveParameter.StartPoint) - num);
                            double endAngleDifference = Math.Abs(LineHelper.LineAngle(curveParameter.CenterPoint, curveParameter.EndPoint) - num);
                            secondUnitPoint = (!startAngleDifference.LessThanInP4(endAngleDifference)) ? curveParameter.EndPoint : curveParameter.StartPoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        secondUnitPoint = LineHelper.NearestPointOnLine(lineParameter.StartPoint, lineParameter.EndPoint, secondUnitPoint);
                        if (!LineHelper.IsFloatingPointInLine(lineParameter, secondUnitPoint, 0.0001))
                        {
                            secondUnitPoint = (!PointHelper.Distance(lineParameter.StartPoint, secondUnitPoint).LessThanInP4(PointHelper.Distance(lineParameter.EndPoint, secondUnitPoint))) ? lineParameter.EndPoint : lineParameter.StartPoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        num = LineHelper.LineAngle(circleParameter.CenterPoint, secondUnitPoint);
                        secondUnitPoint = HitUtil.LineEndpointFloating(circleParameter.CenterPoint, ConversionHelper.DegressToRadians(num), circleParameter.Radius, roundToWhole: false);
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                        num = LineHelper.LineAngle(arcParameter.CenterPoint, secondUnitPoint);
                        secondUnitPoint = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, ConversionHelper.DegressToRadians(num), arcParameter.Radius, roundToWhole: false);
                        if (!ArcHelper.IsPointOnArc(arcParameter, secondUnitPoint, 0.0))
                        {
                            double startAngleGap = Math.Abs(LineHelper.LineAngle(arcParameter.CenterPoint, arcParameter.StartPoint) - num);
                            double endAngleGap = Math.Abs(LineHelper.LineAngle(arcParameter.CenterPoint, arcParameter.EndPoint) - num);
                            secondUnitPoint = (!startAngleGap.LessThanInP4(endAngleGap)) ? arcParameter.EndPoint : arcParameter.StartPoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.PolyLine:
                    {
                        PolyLineParameter polyLineParameter = (PolyLineParameter)drawObject.ShapeParam;
                        List<UnitPoint> polylinePoints = polyLineParameter.PolylinePoints;
                        for (int i = 0; i < polylinePoints.Count - 1; i++)
                        {
                            UnitPoint unitPoint = polylinePoints[i];
                            UnitPoint firstUnitPoint = polylinePoints[i + 1];
                            double currentHitWidth = CurrentCanvas.CoOrdinateSys.CurrentHitWidth;
                            if (LineHelper.IsPointInLine(unitPoint, firstUnitPoint, secondUnitPoint, currentHitWidth))
                            {
                                secondUnitPoint = LineHelper.NearestPointOnLine(unitPoint, firstUnitPoint, secondUnitPoint);
                                if (!LineHelper.IsFloatingPointInLine(unitPoint, firstUnitPoint, secondUnitPoint, 0.0))
                                {
                                    secondUnitPoint = (!PointHelper.Distance(unitPoint, secondUnitPoint).LessThanInP4(PointHelper.Distance(firstUnitPoint, secondUnitPoint))) ? firstUnitPoint : unitPoint;
                                }
                                break;
                            }
                        }
                        break;
                    }
                case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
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
            return secondUnitPoint;
        }

        private static double LengthOf(IDrawObject drawObject)
        {
            switch (drawObject)
            {
                case { ObjectType: CommonEnums.EShape.Curve }:
                    return ArcHelper.GetCurveLenght(drawObject.ShapeParam as CurveParameter);
                case { ObjectType: CommonEnums.EShape.Line }:
                    return ((LineParameter)drawObject.ShapeParam).Length;
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter? circleParameter = drawObject.ShapeParam as CircleParameter;
                        return Math.PI * 2.0 * (circleParameter ?? throw new UnreachableException("circleParameter has no value.")).Radius;
                    }
                case { ObjectType: CommonEnums.EShape.Arc }:
                    return ArcHelper.GetArcLenght(drawObject.ShapeParam as ArcParameter ?? throw new UnreachableException("ShapeParam has no value."));
                default:
                    return 0.0;
                case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                    {
                        List<LineTool> source = PolylineHelper.DividePolyLineToLines(polyLine);
                        return source.Sum(line => line.LineParam.Length);
                    }
            }
        }

        private static void KeepContourDirection(IDrawObject drawObject, ref List<IDrawObject> drawObjects)
        {
            if (!drawObject.IsCloseShape && drawObjects.Count >= 2)
            {
                UnitPoint[] unitPoints = drawObject.GetPolylinePoints(isAllPoints: false);
                UnitPoint[] polylinePoints = drawObjects[1].GetPolylinePoints(isAllPoints: false);
                if (polylinePoints.Any(unitPoint => AreWithinHitWidth(unitPoint, unitPoints.First(), 0.009) || AreWithinHitWidth(unitPoint, unitPoints.Last(), 0.009)))
                {
                    drawObjects.Reverse();
                }
            }
        }

        private static UnitPoint SharedPoint(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            UnitPoint[] polylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: false);
            UnitPoint[] otherPolylinePoints = secondDrawObject.GetPolylinePoints(isAllPoints: false);
            UnitPoint result = polylinePoints.First();
            UnitPoint firstUnitPoint = polylinePoints.Last();
            UnitPoint secondUnitPoint = otherPolylinePoints.First();
            UnitPoint unitPoint = otherPolylinePoints.Last();
            double num = PointHelper.Distance(result, secondUnitPoint);
            double distance = PointHelper.Distance(result, unitPoint);
            if (num > distance)
            {
                num = distance;
            }
            double pointDistance = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
            distance = PointHelper.Distance(firstUnitPoint, unitPoint);
            if (pointDistance > distance)
            {
                pointDistance = distance;
            }
            return !(num < pointDistance) ? firstUnitPoint : result;
        }

        private bool IsAtHit(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return AreWithinHitWidth(firstUnitPoint, secondUnitPoint, otherCurrentHitWidth);
        }

        private static bool AreWithinHitWidth(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double currentHitWidth)
        {
            return firstUnitPoint.IsConnected(secondUnitPoint, currentHitWidth);
        }

    }
}
