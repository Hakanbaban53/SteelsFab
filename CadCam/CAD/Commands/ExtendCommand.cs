using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class ExtendCommand : BaseCommand
    {
        private IDrawObject? idrawObject_0;

        private IDrawObject? idrawObject_1;

        private List<IDrawObject> CuttingObjects { get; set; }

        public override void Execute()
        {
            if (CanExecute())
            {
                Method10();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                ShowCommandStatus();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            ArgumentNullException.ThrowIfNull(hitList);
            if (CanExecute())
            {
                Method0(hitList, mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("EXTEND",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_THE_OBJECT_TO_BE_EXTENDED_TO"),
                (CommandEnums.CommandStatusExtended.Step2, "CLICK_ON_THE_OBJECT_TO_EXTEND"));
        }

        public ExtendCommand()
        {
            CuttingObjects = [];
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        private void Method0(List<IDrawObject> hits, UnitPoint mousePoint)
        {
            if (hits.Count == 0)
            {
                return;
            }

            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                IDrawObject drawObject = hits[0];
                if (!CuttingObjects.Contains(drawObject))
                {
                    CuttingObjects.Add(drawObject);
                    CurrentCanvas.DataModel.AddObjectToSelectedList(drawObject);
                    CurrentCanvas.DoInvalidate();
                }
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                MousePoint = mousePoint;
                IDrawObject target = hits[0];
                if (!CuttingObjects.Contains(target))
                {
                    ExtendTarget(target);
                }
            }
        }

        private void ExtendTarget(IDrawObject target)
        {
            if (target.IsCloseShape)
            {
                return;
            }
            List<IDrawObject> list = [];
            IDrawObject drawObject = target.Clone();
            drawObject.Id = target.Id;
            list.Add(drawObject);
            idrawObject_0 = null;
            idrawObject_1 = null;
            CuttingObjects = Method2(CuttingObjects);
            bool extended = target switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => Method7(curve),
                Arc3Tool { ObjectType: CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 } threePointArc => Method5(threePointArc),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => Method4(line),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => Method6(arc),
                EllipseTool { ObjectType: CommonEnums.EShape.Ellipse } ellipse => Method9(ellipse),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline => Method8(polyline),
                _ => false
            };
            if (extended)
            {
                target.UpdateInRTreeDirect();
                List<IDrawObject> drawObjects = [];
                IDrawObject otherDrawObject = target.Clone();
                otherDrawObject.Id = target.Id;
                drawObjects.Add(otherDrawObject);
                UndoRedoAdd item = new(CurrentCanvas.DataModel.ActiveLayer, drawObjects);
                UndoRedoRemove undoRedoRemove = new(CurrentCanvas.DataModel.ActiveLayer, list);
                List<IUndoRedoBase> undoRedoBases = [item, undoRedoRemove];
                List<IUndoRedoBase> otherUndoRedoBases = undoRedoBases;
                if (idrawObject_1 != null && idrawObject_0 != null)
                {
                    UndoRedoAdd undoRedoAdd = new(CurrentCanvas.DataModel.ActiveLayer, [idrawObject_0]);
                    UndoRedoRemove otherUndoRedoRemove = new(CurrentCanvas.DataModel.ActiveLayer, [idrawObject_1]);
                    otherUndoRedoBases.Add(undoRedoAdd);
                    otherUndoRedoBases.Add(otherUndoRedoRemove);
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBunch(otherUndoRedoBases));
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.DoInvalidate();
        }

        private static List<IDrawObject> Method2(IEnumerable<IDrawObject> cuttingObjects)
        {
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> list = [.. cuttingObjects];
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                switch (drawObject)
                {
                    case { ObjectType: CommonEnums.EShape.Curve }:
                        drawObjects.Add(drawObject);
                        continue;
                    case Arc3Tool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc3:
                        {
                            CurveTool curve = CurveTool.GetCurve(arc3.Arc3Param.GetCurveParameter());
                            drawObjects.Add(curve);
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        drawObjects.Add(drawObject);
                        continue;
                    case { ObjectType: CommonEnums.EShape.Circle }:
                        {
                            CircleParameter circleParameter_ = (CircleParameter)drawObject.ShapeParam;
                            drawObjects.Add(CircleTool.GetCircle(circleParameter_));
                            continue;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            CurveTool item = ArcHelper.ConvertArcToCurve(arc);
                            drawObjects.Add(item);
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Ellipse }:
                        drawObjects.Add(drawObject);
                        continue;
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        {
                            List<LineTool> otherLines = PolylineHelper.DividePolyLineToLines(drawObject.GetPolyLine());
                            otherLines.ForEach(drawObjects.Add);
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> unitPoints;
                if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                {
                    unitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                    unitPoints.Add(polylinePoints[0]);
                }
                else
                {
                    unitPoints = [.. polylinePoints.Distinct()];
                }
                List<IDrawObject> lines = PolyLineTool.GetLines(unitPoints);
                lines.ForEach(drawObjects.Add);
            }
            return drawObjects;
        }

        private void Method3(Dictionary<LineTool, UnitPoint> dictionary, UnitPoint unitPoint)
        {
            LineTool key = dictionary.FirstOrDefault(keyValuePair_0 => keyValuePair_0.Value.EqualsInPrecision4(unitPoint)).Key;
            if (key != null && !LineHelper.IsFloatingPointInLine(key.LineParam, unitPoint, CurrentCanvas.MCoOrdinateSystem.GetHitWidth()))
            {
                if (CurrentCanvas.DataModel.ActiveDrawingObjects.IndexOf(key) != -1)
                {
                    idrawObject_1 = key.Clone();
                    idrawObject_0 = key;
                }
                double double_ = LineHelper.LineAngle(key.LineParam.StartPoint, unitPoint);
                if (double_.Round().Equals(key.LineParam.Angle.Round()))
                {
                    key.LineParam.EndPoint = unitPoint;
                }
                else
                {
                    key.LineParam.StartPoint = unitPoint;
                }
            }
        }

        private bool Method4(LineTool drawObject)
        {
            List<UnitPoint> list = [];
            LineParameter lineParam = drawObject.LineParam;
            double intersectionTestTolerance = CommonConstants.IntersectionTestTolerance;
            Dictionary<LineTool, UnitPoint> dictionary = [];
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                switch (cuttingObject)
                {
                    case LineTool { ObjectType: CommonEnums.EShape.Line } line:
                        {
                            num = WillLineLineIntersect(line.LineParam, lineParam, ref iP, ref iP2);
                            if (num > 0)
                            {
                                _ = dictionary.TryAdd(line, iP);
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle }:
                        {
                            num = WillCircleLineIntersect(circle, lineParam, ref iP, ref iP2);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter }:
                    case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter }:
                        {
                            CurveParameter arc = cuttingObject.ShapeParam is ArcParameter arcParameter
                                ? arcParameter.GetCurveParameter()
                                : (CurveParameter)cuttingObject.ShapeParam;
                            num = WillCurveLineIntersect(arc, lineParam, intersectionTestTolerance, ref iP, ref iP2, isLineToExtend: true);
                            break;
                        }
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        {
                            List<UnitPoint> list_ = [];
                            num = Method11(ellipse, drawObject, ref list_);
                            if (num > 0)
                            {
                                list.AddRange(list_);
                                num = 0;
                            }
                            break;
                        }
                    default:
                        break;
                }
                if (num != 0)
                {
                    list.Add(iP);
                    if (num == 2)
                    {
                        list.Add(iP2);
                    }
                }
            }
            _ = list.RemoveAll(testPoint => LineHelper.IsFloatingPointInLine(lineParam, testPoint, intersectionTestTolerance));
            if (list.Count == 0)
            {
                return false;
            }
            if (PointHelper.Distance(lineParam.StartPoint, MousePoint) > PointHelper.Distance(MousePoint, lineParam.EndPoint))
            {
                _ = list.RemoveAll(unitPoint_0 => LineHelper.LineAngle(drawObject.LineParam.StartPoint, unitPoint_0).Round() != LineHelper.LineAngle(drawObject.LineParam.StartPoint, drawObject.LineParam.EndPoint).Round());
                list = [.. list.OrderBy(unitPoint_0 => PointHelper.Distance(drawObject.LineParam.EndPoint, unitPoint_0))];
                for (int num2 = 0; num2 < list.Count; num2++)
                {
                    UnitPoint unitPoint = list[num2];
                    if (!LineHelper.IsFloatingPointInLine(drawObject.LineParam, unitPoint, intersectionTestTolerance))
                    {
                        drawObject.LineParam.EndPoint = unitPoint;
                        break;
                    }
                }
                Method3(dictionary, drawObject.LineParam.EndPoint);
            }
            else
            {
                _ = list.RemoveAll(unitPoint_0 => LineHelper.LineAngle(drawObject.LineParam.EndPoint, unitPoint_0).Round() != LineHelper.LineAngle(drawObject.LineParam.EndPoint, drawObject.LineParam.StartPoint).Round());
                list = [.. list.OrderBy(unitPoint_0 => PointHelper.Distance(drawObject.LineParam.StartPoint, unitPoint_0))];
                for (int num3 = 0; num3 < list.Count; num3++)
                {
                    UnitPoint startPoint = list[num3];
                    if (!LineHelper.IsFloatingPointInLine(drawObject.LineParam, startPoint, intersectionTestTolerance))
                    {
                        drawObject.LineParam.StartPoint = startPoint;
                        break;
                    }
                }
                Method3(dictionary, drawObject.LineParam.StartPoint);
            }
            return true;
        }

        private bool Method5(Arc3Tool arc3Tool_0)
        {
            CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc3Tool_0.Arc3Param.GetCurveParameter());
            if (Method7(curveTool))
            {
                if (curveTool.CurveParam.Direction == arc3Tool_0.Arc3Param.Direction)
                {
                    arc3Tool_0.Arc3Param.StartAngle = curveTool.CurveParam.StartAngle;
                    arc3Tool_0.Arc3Param.EndAngle = curveTool.CurveParam.EndAngle;
                }
                else
                {
                    arc3Tool_0.Arc3Param.StartAngle = curveTool.CurveParam.EndAngle;
                    arc3Tool_0.Arc3Param.EndAngle = curveTool.CurveParam.StartAngle;
                }
                return true;
            }
            return false;
        }

        private bool Method6(ArcTool arc)
        {
            CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc.ArcParam.GetCurveParameter());
            if (Method7(curveTool))
            {
                if (curveTool.CurveParam.Direction == arc.ArcParam.Direction)
                {
                    arc.ArcParam.StartAngle = curveTool.CurveParam.StartAngle;
                    arc.ArcParam.EndAngle = curveTool.CurveParam.EndAngle;
                }
                else
                {
                    arc.ArcParam.StartAngle = curveTool.CurveParam.EndAngle;
                    arc.ArcParam.EndAngle = curveTool.CurveParam.StartAngle;
                }
                return true;
            }
            return false;
        }

        private bool Method7(CurveTool curveTool_0)
        {
            List<UnitPoint> list = [];
            CurveParameter selectedCurveParam = curveTool_0.CurveParam;
            double intersectionTestTolerance = CommonConstants.IntersectionTestTolerance;
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                switch (cuttingObject)
                {
                    case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line }:
                        {
                            num = WillCurveLineIntersect(curveTool_0.CurveParam, line, intersectionTestTolerance, ref iP, ref iP2, isLineToExtend: false);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle }:
                        {
                            num = WillCircleCurveIntersect(circle, curveTool_0.CurveParam, ref iP, ref iP2);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter }:
                    case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter }:
                        {
                            CurveParameter curve = cuttingObject.ShapeParam is ArcParameter arcParameter
                                ? arcParameter.GetCurveParameter()
                                : (CurveParameter)cuttingObject.ShapeParam;
                            num = WillCurveCurveIntersect(curve, curveTool_0.CurveParam, ref iP, ref iP2);
                            break;
                        }
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        {
                            List<UnitPoint> list_ = [];
                            num = Method11(ellipse, curveTool_0, ref list_);
                            if (num > 0)
                            {
                                list.AddRange(list_);
                                num = 0;
                            }
                            break;
                        }
                    default:
                        break;
                }
                if (num > 0 && (iP.IsEqual(selectedCurveParam.StartPoint) || iP.IsEqual(selectedCurveParam.EndPoint)))
                {
                    num--;
                    iP = iP2;
                }
                if (num > 0 && (iP2.IsEqual(selectedCurveParam.StartPoint) || iP2.IsEqual(selectedCurveParam.EndPoint)))
                {
                    num--;
                }
                if (num != 0)
                {
                    list.Add(iP);
                    if (num == 2)
                    {
                        list.Add(iP2);
                    }
                }
            }
            _ = list.RemoveAll(unitPoint => ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint));
            if (list.Count == 0)
            {
                return false;
            }
            List<double> list2 = [.. list.Select(secondUnitPoint => LineHelper.LineAngle(selectedCurveParam.CenterPoint, secondUnitPoint))];
            _ = list2.RemoveAll(angle => curveTool_0.CurveParam.IsAngleOnCurve(angle, intersectionTestTolerance));
            if (list2.Count == 0)
            {
                return false;
            }
            double lineAngle = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, MousePoint);
            CurveParameter curveParam = curveTool_0.CurveParam;
            double num3 = curveParam.StartAngle;
            double num4 = curveParam.EndAngle;
            double num5 = lineAngle;
            if (curveParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                if (num3 < num4)
                {
                    num3 += 360.0;
                }
                if (num5 < num4)
                {
                    num5 += 360.0;
                }
            }
            else
            {
                if (num4 < num3)
                {
                    num4 += 360.0;
                }
                if (num5 < num3)
                {
                    num5 += 360.0;
                }
            }
            if (Math.Abs(num5 - num3) < Math.Abs(num5 - num4))
            {
                CurveTool curveTool = (CurveTool)curveTool_0.Clone();
                curveTool.CurveParam.StartAngle = list2[0];
                for (int num6 = 1; num6 < list2.Count; num6++)
                {
                    double startAngle = list2[num6];
                    CurveTool otherCurve = (CurveTool)curveTool.Clone();
                    otherCurve.CurveParam.StartAngle = startAngle;
                    if (ArcHelper.GetCurveLenght(curveTool.CurveParam) > ArcHelper.GetCurveLenght(otherCurve.CurveParam))
                    {
                        curveTool.CurveParam.StartAngle = startAngle;
                    }
                }
                curveTool_0.CurveParam.StartAngle = curveTool.CurveParam.StartAngle;
                curveTool_0.CurveParam.UpdatePointFromRAndPoints();
            }
            else
            {
                CurveTool thirdCurve = (CurveTool)curveTool_0.Clone();
                thirdCurve.CurveParam.EndAngle = list2[0];
                for (int num7 = 1; num7 < list2.Count; num7++)
                {
                    double endAngle = list2[num7];
                    CurveTool fourthCurve = (CurveTool)thirdCurve.Clone();
                    fourthCurve.CurveParam.EndAngle = endAngle;
                    if (ArcHelper.GetCurveLenght(thirdCurve.CurveParam) > ArcHelper.GetCurveLenght(fourthCurve.CurveParam))
                    {
                        thirdCurve.CurveParam.EndAngle = endAngle;
                    }
                }
                curveTool_0.CurveParam.EndAngle = thirdCurve.CurveParam.EndAngle;
                curveTool_0.CurveParam.UpdatePointFromRAndPoints();
            }
            return true;
        }

        private bool Method8(PolyLineTool polyLine)
        {
            List<IDrawObject> list = [polyLine];
            List<IDrawObject> objectInLineCurveForm = TrimCommand.GetObjectInLineCurveForm(list);
            if (objectInLineCurveForm.FirstOrDefault() is LineTool firstLine && Method4(firstLine))
            {
                UnitPoint unitPoint = polyLine.PolyLineParam.Points[0];
                UnitPoint otherUnitPoint = firstLine.LineParam.StartPoint;
                UnitPoint endPoint = firstLine.LineParam.EndPoint;
                if (PointHelper.Distance(unitPoint, otherUnitPoint) < PointHelper.Distance(unitPoint, endPoint))
                {
                    otherUnitPoint = endPoint;
                }
                polyLine.PolyLineParam.Points[0] = otherUnitPoint;
                polyLine.PolyLineParam.SetPoint(0, otherUnitPoint);
                return true;
            }
            if (objectInLineCurveForm.LastOrDefault() is LineTool lastLine && Method4(lastLine))
            {
                UnitPoint firstUnitPoint = polyLine.PolyLineParam.Points.Last();
                UnitPoint startPoint = lastLine.LineParam.StartPoint;
                UnitPoint thirdUnitPoint = lastLine.LineParam.EndPoint;
                if (PointHelper.Distance(firstUnitPoint, startPoint) > PointHelper.Distance(firstUnitPoint, thirdUnitPoint))
                {
                    thirdUnitPoint = startPoint;
                }
                polyLine.PolyLineParam.Points[^1] = thirdUnitPoint;
                polyLine.PolyLineParam.SetPoint(polyLine.PolyLineParam.PolylinePoints.Count - 1, thirdUnitPoint);
                return true;
            }
            return false;
        }

        private bool Method9(EllipseTool ellipse)
        {
            EllipseTool ellipseTool = (EllipseTool)ellipse.Clone();
            ellipseTool.EllipseParam.StartAngleR = 0.0;
            ellipseTool.EllipseParam.EndAngleR = Math.PI * 2.0;
            List<UnitPoint> list = [];
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipseTool, cuttingObject, bool0: true, bool1: true);
                _ = intersectionPoint.RemoveAll(point => EllipseHelper.IsPointOnEllipse(ellipse.EllipseParam, point));
                list.AddRange(intersectionPoint);
            }
            if (list.Count == 0)
            {
                return false;
            }
            double angleOnEllipse = EllipseHelper.GetAngleOnEllipse(ellipse.EllipseParam, MousePoint);
            double double_0 = ellipse.EllipseParam.StartAngleR * (180.0 / Math.PI);
            double double_1 = ellipse.EllipseParam.EndAngleR * (180.0 / Math.PI);
            bool flag = false;
            if (Math.Abs(angleOnEllipse - double_0) > Math.Abs(angleOnEllipse - double_1))
            {
                flag = true;
            }
            List<double> list2 = [.. list.Select(mousePoint => EllipseHelper.GetAngleOnEllipse(ellipse.EllipseParam, mousePoint))];
            if (flag)
            {
                for (int num = 0; num < list2.Count; num++)
                {
                    double num2 = list2[num];
                    if (num2 < double_1)
                    {
                        num2 += 360.0;
                    }
                }
                double double_2 = list2.Min(num7 => Math.Abs(num7 - double_1));
                double num3 = list2.First(num7 => Math.Abs(num7 - double_1).EqualsInPrecision4(double_2));
                ellipse.EllipseParam.EndAngleR = num3 * (Math.PI / 180.0);
            }
            else
            {
                for (int index = 0; index < list2.Count; index++)
                {
                    double num5 = list2[index];
                    if (num5 > double_0)
                    {
                        num5 -= 360.0;
                    }
                }
                double double_3 = list2.Min(num7 => Math.Abs(double_0 - num7));
                double num6 = list2.First(num7 => Math.Abs(double_0 - num7).EqualsInPrecision4(double_3));
                ellipse.EllipseParam.StartAngleR = num6 * (Math.PI / 180.0);
            }
            return true;
        }

        private void Method10()
        {
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
        }

        private static int WillCurveLineIntersect(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, bool isLineToExtend)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            if (isLineToExtend)
            {
                if (num == 1)
                {
                    return !ArcHelper.IsPointOnCurve(arc, iP1, tolerance) ? 0 : 1;
                }
                int num2 = 0;
                if (ArcHelper.IsPointOnCurve(arc, iP1, tolerance))
                {
                    num2++;
                }
                else
                {
                    iP1 = iP2;
                }
                return num2 + (ArcHelper.IsPointOnCurve(arc, iP2, tolerance) ? 1 : 0);
            }
            if (num == 1)
            {
                return !LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0) ? 0 : 1;
            }
            int num3 = 0;
            if (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0))
            {
                num3++;
            }
            else
            {
                iP1 = iP2;
            }
            return num3 + (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, 0.0) ? 1 : 0);
        }

        private static int WillCircleLineIntersect(CircleParameter circle, LineParameter line, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            return 2;
        }

        private static int WillCircleCurveIntersect(CircleParameter circle, CurveParameter curve, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int result = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return result;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            return 2;
        }

        private static int WillLineLineIntersect(LineParameter line1, LineParameter lineToExtend, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(line1.StartPoint, line1.EndPoint, lineToExtend.StartPoint, lineToExtend.EndPoint, bool0: true, bool1: true);
            if (unitPoint == UnitPoint.Empty)
            {
                return 0;
            }
            iP1 = unitPoint;
            iP2 = unitPoint;
            return 1;
        }

        private static int WillCurveCurveIntersect(CurveParameter curve1, CurveParameter curveToExtend, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int num = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curve1.CenterPoint.XWhole, curve1.CenterPoint.YWhole, curve1.Radius, curveToExtend.CenterPoint.XWhole, curveToExtend.CenterPoint.YWhole, curveToExtend.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointOnCurve(curve1, iP1))
            {
                num++;
            }
            if (ArcHelper.IsPointOnCurve(curve1, iP2))
            {
                num++;
            }
            return num;
        }

        private static int Method11(EllipseTool ellipse, IDrawObject drawObject, ref List<UnitPoint> unitPoints)
        {
            unitPoints = EllipseHelper.GetIntersectionPoint(ellipse, drawObject, bool0: true, bool1: false);
            return unitPoints.Count;
        }
    }
}
