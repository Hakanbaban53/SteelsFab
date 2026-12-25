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
            public required List<IDrawObject> List_0 { get; set; }

            public required List<IDrawObject> List_1 { get; set; }

            public required List<IDrawObject>? List_2 { get; set; }

            public required CloseShapeTool CloseShapeTool_0 { get; set; }

            public required CAMShapeTool CAMShapeTool_0 { get; set; }
        }

        private readonly double double_0 = 0.01;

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
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint, bool_0: false);
            if (@class?.IDrawObject_0 is not CloseShapeTool closeShapeTool)
            {
                return;
            }
            LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(closeShapeTool);
            if (leadPoint == null && closeShapeTool.IsOuterShape)
            {
                leadPoint = wPFCamCanvas.ToolPath.FindSlicingLeadPoint(@class.CAMShapeTool_0);
            }
            if (leadPoint != null)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information);
                return;
            }
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, unitPoint, wPFCamCanvas, null, hitWidth, bool_0: false);
            if (class2 == null || class2.Int32_0 < 0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            if (closeShapeTool_ == null)
            {
                return;
            }
            IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects[class2.Int32_0];
            if (drawObject.ShapeParam.HasBevel())
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MICROJOINT_CAN_NOT_PERFORM_ON_BEVEL"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information);
                return;
            }
            List<CAMShapeTool> list_ = [];
            if (closeShapeTool.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore))
            {
                if (!AddMicroJointToSimilarShapes(wPFCamCanvas, @class.CAMShapeTool_0, unitPoint, wPFCamCanvas.ConfigurationSettings.MicroJointLength, out list_))
                {
                    return;
                }
                @class.CAMShapeTool_0.ShapeParam.SetDirty(isDirty: true);
                if (!list_.IsNullOrEmpty())
                {
                    foreach (CAMShapeTool item in list_)
                    {
                        item.CAMShapeParam.SetDirty(isDirty: true);
                    }
                }
                CurrentCanvas.DoInvalidate();
            }
            else
            {
                double microJointLength = wPFCamCanvas.ConfigurationSettings.MicroJointLength;
                if (AddMicroJointToShape(wPFCamCanvas, @class.CAMShapeTool_0, closeShapeTool, unitPoint, microJointLength))
                {
                    closeShapeTool.InvalidateContourRegion();
                    @class.CAMShapeTool_0.ShapeParam.SetDirty(isDirty: true);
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
            List<CAMShapeTool> source = [.. from CAMShapeTool cAMShapeTool in camCanvas.DataModel.DrawingObjects.Where(idrawObject_0 => idrawObject_0 is CAMShapeTool)
                                         where cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId
                                         select cAMShapeTool];
            camShapes = [.. source.Where(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.PointInObject(camCanvas, unitPoint)))];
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
                    List_0 = drawingObjects,
                    List_1 = drawObjects,
                    List_2 = otherDrawObjects,
                    CloseShapeTool_0 = closedShapeOuterLayer,
                    CAMShapeTool_0 = item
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
                    microJointShapes.List_0.Clear();
                    microJointShapes.List_0.AddRange(microJointShapes.List_1);
                }
                return false;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (MicroJointShapes otherMicroJointShapes in list)
            {
                UndoRedoMicroJoint iundoRedoBase_ = new(otherMicroJointShapes.CAMShapeTool_0.UniqueID, otherMicroJointShapes.CloseShapeTool_0.Id, otherMicroJointShapes.List_2 ?? throw new UnreachableException("List_2 has no value."), otherMicroJointShapes.List_1);
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                otherMicroJointShapes.CloseShapeTool_0.LineCurvesLight.Clear();
                otherMicroJointShapes.CloseShapeTool_0.LineCurves.Clear();
                otherMicroJointShapes.CloseShapeTool_0.InvalidateContourRegion();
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
            UndoRedoMicroJoint iundoRedoBase_ = new(camShape.UniqueID, closeShape.Id, drawObjects, list);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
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

        private List<IDrawObject>? SplitForMicroJoint(ICanvas canvas, List<IDrawObject> drawingObjects, UnitPoint unitPoint_1, double microJointLength)
        {
            double num = microJointLength / 2.0;
            int num2 = -1;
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
                if (CanTakeMicroJoint(otherDrawObject) && otherDrawObject.PointInObject(canvas, unitPoint_1))
                {
                    num2 = j;
                    break;
                }
            }
            int num3;
            switch (num2)
            {
                case -1:
                    return null;
                default:
                    num3 = num2 - 1;
                    break;
                case 0:
                    num3 = drawingObjects.Count - 1;
                    break;
            }
            int num4 = num3;
            IDrawObject idrawObject_ = drawingObjects[num2];
            unitPoint_1 = MicroJointEndPoint(idrawObject_, unitPoint_1);
            List<IDrawObject> drawObjects = SplitAtPoint(idrawObject_, ref unitPoint_1);
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            KeepContourDirection(drawingObjects[num4], ref drawObjects);
            drawingObjects.RemoveAt(num2);
            drawingObjects.InsertRange(num2, drawObjects);
            double num5 = num;
            int num6 = num2 + 1;
            if (drawObjects.Count == 1)
            {
                UnitPoint[] polylinePoints = drawingObjects[num4].GetPolylinePoints(isAllPoints: false);
                if (IsAtHit(polylinePoints.First(), unitPoint_1) || IsAtHit(polylinePoints.Last(), unitPoint_1))
                {
                    num6 = num2;
                    num2 = num4;
                    num4 = (num2 == 0) ? (drawingObjects.Count - 1) : (num2 - 1);
                }
            }
            double num7 = num5;
            int num8 = 0;
            List<IDrawObject> list = [];
            for (int k = num6; k < drawingObjects.Count; k++)
            {
                num8 = k;
                IDrawObject thirdDrawObject = drawingObjects[k];
                if (CanTakeMicroJoint(thirdDrawObject))
                {
                    double num9 = LengthOf(thirdDrawObject);
                    num5 -= num9;
                    if (num5 <= 0.0)
                    {
                        break;
                    }
                    num7 -= num9;
                    num6 = k;
                    list.Add(thirdDrawObject);
                    continue;
                }
                return null;
            }
            if (num5 > 0.0)
            {
                num6 = 0;
                for (int l = 0; l < drawingObjects.Count; l++)
                {
                    num8 = l;
                    IDrawObject fourthDrawObject = drawingObjects[l];
                    if (CanTakeMicroJoint(fourthDrawObject))
                    {
                        double num10 = LengthOf(fourthDrawObject);
                        num5 -= num10;
                        if (num5 <= 0.0)
                        {
                            break;
                        }
                        num7 -= num10;
                        num6 = l;
                        list.Add(fourthDrawObject);
                        continue;
                    }
                    return null;
                }
            }
            IDrawObject drawObject5 = drawingObjects[num8];
            UnitPoint unitPoint = unitPoint_1;
            if (num8 != num2 + 1)
            {
                UnitPoint empty = UnitPoint.Empty;
                empty = (num8 != 0) ? SharedPoint(drawingObjects[num8], drawingObjects[num8 - 1]) : SharedPoint(drawingObjects[num8], drawingObjects.Last());
                if (!empty.IsEmpty && !empty.IsNaN && !empty.IsNull)
                {
                    unitPoint = empty;
                }
            }
            UnitPoint otherUnitPoint = FindMicroJointStart(drawingObjects[num8], num7, unitPoint);
            List<IDrawObject> otherDrawObjects = SplitAtPoint(drawingObjects[num8], ref otherUnitPoint);
            num4 = (num8 == 0) ? (drawingObjects.Count - 1) : (num8 - 1);
            KeepContourDirection(drawingObjects[num4], ref otherDrawObjects);
            if (otherDrawObjects.Count > 1)
            {
                UnitPoint[] polylinePoints2 = otherDrawObjects[0].GetPolylinePoints(isAllPoints: false);
                if (!IsAtHit(polylinePoints2.First(), unitPoint) && !IsAtHit(polylinePoints2.Last(), unitPoint))
                {
                    otherDrawObjects[1].OperationMode = AsMicroJoint(otherDrawObjects[1].OperationMode);
                }
                else
                {
                    otherDrawObjects[0].OperationMode = AsMicroJoint(otherDrawObjects[0].OperationMode);
                }
            }
            drawingObjects.RemoveAt(num8);
            drawingObjects.InsertRange(num8, otherDrawObjects);
            if (num8 < num2)
            {
                num2++;
            }
            num5 = num;
            num6 = num2;
            double num11 = num5;
            int num12 = 0;
            int num13 = num2;
            while (num13 > -1)
            {
                num12 = num13;
                IDrawObject drawObject6 = drawingObjects[num13];
                if (CanTakeMicroJoint(drawObject6))
                {
                    double num14 = LengthOf(drawObject6);
                    num5 -= num14;
                    if (num5 <= 0.0)
                    {
                        break;
                    }
                    num11 -= num14;
                    num6 = num13;
                    list.Add(drawObject6);
                    num13--;
                    continue;
                }
                return null;
            }
            if (num5 > 0.0)
            {
                num6 = drawingObjects.Count - 1;
                int num15 = num6;
                while (num15 > -1)
                {
                    num12 = num15;
                    IDrawObject drawObject7 = drawingObjects[num15];
                    if (CanTakeMicroJoint(drawObject7))
                    {
                        double num16 = LengthOf(drawObject7);
                        num5 -= num16;
                        if (num5 <= 0.0)
                        {
                            break;
                        }
                        num11 -= num16;
                        num6 = num15;
                        list.Add(drawObject7);
                        num15--;
                        continue;
                    }
                    return null;
                }
            }
            drawObject5 = drawingObjects[num12];
            unitPoint = MicroJointEndPoint(drawObject5, unitPoint_1);
            if (num12 != num2)
            {
                UnitPoint empty2 = UnitPoint.Empty;
                empty2 = (num12 != drawingObjects.Count - 1) ? SharedPoint(drawingObjects[num12], drawingObjects[num12 + 1]) : SharedPoint(drawingObjects[num12], drawingObjects[0]);
                if (!empty2.IsEmpty && !empty2.IsNaN && !empty2.IsNull)
                {
                    unitPoint = empty2;
                }
            }
            otherUnitPoint = FindMicroJointStart(drawingObjects[num12], num11, unitPoint);
            otherDrawObjects = SplitAtPoint(drawingObjects[num12], ref otherUnitPoint);
            num4 = (num12 == 0) ? (drawingObjects.Count - 1) : (num12 - 1);
            KeepContourDirection(drawingObjects[num4], ref otherDrawObjects);
            if (otherDrawObjects.Count > 1)
            {
                UnitPoint[] polylinePoints3 = otherDrawObjects[0].GetPolylinePoints(isAllPoints: false);
                if (!IsAtHit(polylinePoints3.First(), unitPoint) && !IsAtHit(polylinePoints3.Last(), unitPoint))
                {
                    otherDrawObjects[1].OperationMode = AsMicroJoint(otherDrawObjects[1].OperationMode);
                }
                else
                {
                    otherDrawObjects[0].OperationMode = AsMicroJoint(otherDrawObjects[0].OperationMode);
                }
            }
            drawingObjects.RemoveAt(num12);
            drawingObjects.InsertRange(num12, otherDrawObjects);
            list.ForEach(drawObject8 =>
            {
                drawObject8.OperationMode = AsMicroJoint(drawObject8.OperationMode);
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
                            double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(curveParameter.Radius, length);
                            double angle2 = curveParameter.EndAngle - arcSweepAngle2;
                            if (!curveParameter.IsAngleOnCurve(angle2, 0.1))
                            {
                                angle2 = curveParameter.EndAngle + arcSweepAngle2;
                            }
                            double num = ConversionHelper.DegressToRadians(angle2);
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
                            double arcSweepAngle3 = ArcHelper.GetArcSweepAngle(arcParameter.Radius, length);
                            double num = ConversionHelper.DegressToRadians(arcSweepAngle3 + arcParameter.StartAngle);
                            result = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, num, arcParameter.Radius, roundToWhole: false);
                        }
                        else
                        {
                            double arcSweepAngle4 = ArcHelper.GetArcSweepAngle(arcParameter.Radius, length);
                            double num = ConversionHelper.DegressToRadians(arcParameter.EndAngle - arcSweepAngle4);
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

        private List<IDrawObject> SplitAtPoint(IDrawObject idrawObject_0, ref UnitPoint unitPoint)
        {
            List<IDrawObject> list = [];
            IDrawObject? drawObject = null;
            IDrawObject? shape = null;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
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
                        LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
                        UnitPoint startPoint = lineParameter.StartPoint;
                        UnitPoint endPoint = lineParameter.EndPoint;
                        unitPoint = LineHelper.NearestPointOnLineShortExtended(startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, unitPoint.XWhole, unitPoint.YWhole, bool0: false);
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
                        CircleParameter circleParameter = (CircleParameter)idrawObject_0.ShapeParam;
                        double lineAngle = LineHelper.LineAngle(circleParameter.CenterPoint, unitPoint);
                        double num4 = lineAngle + 180.0;
                        drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(circleParameter.CenterPoint, circleParameter.Radius, lineAngle, num4));
                        shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(circleParameter.CenterPoint, circleParameter.Radius, num4, lineAngle));
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter = (ArcParameter)idrawObject_0.ShapeParam;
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
                        PolyLineParameter polyLineParameter = (PolyLineParameter)idrawObject_0.ShapeParam;
                        List<UnitPoint> polylinePoints = polyLineParameter.PolylinePoints;
                        double num = CurrentCanvas.CoOrdinateSys.GetHitWidth();
                        if (num > 3.0)
                        {
                            num = 3.0;
                        }
                        int num2 = -1;
                        for (int i = 0; i < polylinePoints.Count - 1; i++)
                        {
                            if (LineHelper.IsPointInLine(polylinePoints[i], polylinePoints[i + 1], unitPoint, num))
                            {
                                num2 = i + 1;
                                break;
                            }
                        }
                        if (num2 != -1)
                        {
                            if (!IsAtHit(unitPoint, polylinePoints.First()) && !IsAtHit(unitPoint, polylinePoints.Last()))
                            {
                                List<UnitPoint> points = [.. polylinePoints.Take(num2)];
                                points.Add(unitPoint);
                                drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(points));
                                List<UnitPoint> unitPoints = [.. polylinePoints.Skip(num2)];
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
                drawObject.OperationMode = new OperationInfo(idrawObject_0.OperationMode.Mode);
                if (idrawObject_0.ShapeParam.Bevel != null)
                {
                    drawObject.ShapeParam.Bevel = idrawObject_0.ShapeParam.Bevel.Clone();
                }
                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                list.Add(drawObject);
            }
            if (shape != null)
            {
                shape.OperationMode = new OperationInfo(idrawObject_0.OperationMode.Mode);
                if (idrawObject_0.ShapeParam.Bevel != null)
                {
                    shape.ShapeParam.Bevel = idrawObject_0.ShapeParam.Bevel.Clone();
                }
                shape.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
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
                            double double_ = Math.Abs(LineHelper.LineAngle(curveParameter.CenterPoint, curveParameter.StartPoint) - num);
                            double double_2 = Math.Abs(LineHelper.LineAngle(curveParameter.CenterPoint, curveParameter.EndPoint) - num);
                            secondUnitPoint = (!double_.LessThanInP4(double_2)) ? curveParameter.EndPoint : curveParameter.StartPoint;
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
                            double double_3 = Math.Abs(LineHelper.LineAngle(arcParameter.CenterPoint, arcParameter.StartPoint) - num);
                            double double_4 = Math.Abs(LineHelper.LineAngle(arcParameter.CenterPoint, arcParameter.EndPoint) - num);
                            secondUnitPoint = (!double_3.LessThanInP4(double_4)) ? arcParameter.EndPoint : arcParameter.StartPoint;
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
            UnitPoint[] polylinePoints2 = secondDrawObject.GetPolylinePoints(isAllPoints: false);
            UnitPoint result = polylinePoints.First();
            UnitPoint result2 = polylinePoints.Last();
            UnitPoint unitPoint_ = polylinePoints2.First();
            UnitPoint unitPoint = polylinePoints2.Last();
            double num = PointHelper.Distance(result, unitPoint_);
            double num2 = PointHelper.Distance(result, unitPoint);
            if (num > num2)
            {
                num = num2;
            }
            double num3 = PointHelper.Distance(result2, unitPoint_);
            num2 = PointHelper.Distance(result2, unitPoint);
            if (num3 > num2)
            {
                num3 = num2;
            }
            return !(num < num3) ? result2 : result;
        }

        private bool IsAtHit(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return AreWithinHitWidth(firstUnitPoint, secondUnitPoint, double_0);
        }

        private static bool AreWithinHitWidth(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double currentHitWidth)
        {
            return firstUnitPoint.IsConnected(secondUnitPoint, currentHitWidth);
        }

    }
}
