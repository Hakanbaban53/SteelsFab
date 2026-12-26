using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class TrimCommand : BaseCommand
    {
        private List<IDrawObject> CuttingObjects { get; set; }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            ArgumentNullException.ThrowIfNull(hitList);
            if (CanExecute())
            {
                TrimAt(hitList, mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("TRIM",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_UNWANTED_OBJECTS"));
        }

        public TrimCommand()
        {
            CuttingObjects = [];
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        private void TrimAt(List<IDrawObject> hits, UnitPoint mousePoint)
        {
            if (hits.Count > 0)
            {
                MousePoint = mousePoint;
                IDrawObject target = hits[0];
                CuttingObjects = [.. CurrentCanvas.DataModel.DrawingObjects];
                _ = CuttingObjects.Remove(target);
                if (!CuttingObjects.Contains(target))
                {
                    CurrentCanvas.DataModel.RemoveFromSelectedObjectList(target);
                    CurrentCanvas.DataModel.ClearMouseHoverList();
                    TrimTarget(target);
                }
            }
        }

        private void TrimTarget(IDrawObject target)
        {
            CuttingObjects = GetObjectInLineCurveForm(CuttingObjects);
            switch (target)
            {
                case LineTool { ObjectType: CommonEnums.EShape.Line } line:
                    TrimLine(line);
                    break;
                case RectangleTool { ObjectType: CommonEnums.EShape.Rectangle }:
                case EllipseTool { ObjectType: CommonEnums.EShape.Ellipse }:
                case PolygonTool { ObjectType: CommonEnums.EShape.Polygon }:
                    TrimLinearContour(target);
                    break;
                case PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline:
                    TrimPolyLine(polyline);
                    break;
                case Arc3Tool { ObjectType: CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 } threePointArc:
                    TrimArc3(threePointArc);
                    break;
                case CircleTool { ObjectType: CommonEnums.EShape.Circle } circle:
                    TrimArcSegments(circle, SplitCircle(circle));
                    break;
                case ArcTool { ObjectType: CommonEnums.EShape.Arc } arc:
                    TrimArcSegments(arc, SplitArc(arc));
                    break;
                case CurveTool { ObjectType: CommonEnums.EShape.Curve } curve:
                    TrimArcSegments(curve, SplitCurve(curve));
                    break;
                case SplineTool { ObjectType: CommonEnums.EShape.Spline } spline:
                    TrimSpline(spline);
                    break;
                default:
                    break;
            }
        }

        private void TrimSpline(SplineTool splineTool)
        {
            List<UnitPoint> splinePoints = splineTool.SplineParam.SplinePoints;
            PolyLineTool polyLine = PolyLineTool.GetPolyLine([.. splinePoints]);
            List<IDrawObject> list = [polyLine];
            List<IDrawObject> drawObjects = CorrectContourCommand.CorrectShapesForCam(list);
            List<IDrawObject> drawObjects7 = [.. GetObjectInLineCurveForm(drawObjects)];
            TrimPolyLineSegments(drawObjects7, polyLine, splineTool);
        }

        private void TrimLine(LineTool target)
        {
            List<LineParameter> list = SplitLine(target);
            if (list.Count == 0)
            {
                return;
            }
            int num = -1;
            for (int i = 0; i < list.Count; i++)
            {
                LineParameter line = list[i];
                if (LineHelper.IsPointInLine(line, MousePoint, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth))
                {
                    num = i;
                    break;
                }
            }
            if (num < 0)
            {
                return;
            }
            List<LineParameter> lineParameters = [.. list.Take(num)];
            List<LineParameter> otherLineParameters = [.. list.Skip(num + 1)];
            if (lineParameters.Count == 0 && otherLineParameters.Count == 0)
            {
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(target);
            List<IDrawObject> secondDrawObjects = [target];
            List<IDrawObject> firstDrawObjects = [];
            if (lineParameters.Count > 0)
            {
                if (lineParameters.Count == 1)
                {
                    LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameters[0]);
                    CurrentCanvas.DataModel.AddObject(lineTool);
                    lineTool.IsSelected = false;
                    firstDrawObjects.Add(lineTool);
                }
                else
                {
                    LineParameter shapeParam = new(lineParameters[0].StartPoint, lineParameters.Last().EndPoint);
                    LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam);
                    CurrentCanvas.DataModel.AddObject(shape);
                    shape.IsSelected = false;
                    firstDrawObjects.Add(shape);
                }
            }
            if (otherLineParameters.Count > 0)
            {
                if (otherLineParameters.Count == 1)
                {
                    LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherLineParameters[0]);
                    CurrentCanvas.DataModel.AddObject(otherShape);
                    otherShape.IsSelected = false;
                    firstDrawObjects.Add(otherShape);
                }
                else
                {
                    LineParameter shapeParam2 = new(otherLineParameters[0].StartPoint, otherLineParameters.Last().EndPoint);
                    LineTool thirdShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam2);
                    CurrentCanvas.DataModel.AddObject(thirdShape);
                    thirdShape.IsSelected = false;
                    firstDrawObjects.Add(thirdShape);
                }
            }
            RecordReplacement(firstDrawObjects, secondDrawObjects);
            CurrentCanvas.DoInvalidate();
        }

        private void TrimArc3(Arc3Tool arc3Tool)
        {
            CommonEnums.EShape objectType = arc3Tool.ObjectType;
            List<Arc3Parameter> list = SplitArc3(arc3Tool);
            if (list.Count == 0)
            {
                return;
            }
            int num = -1;
            for (int i = 0; i < list.Count; i++)
            {
                Arc3Parameter arc3Parameter = list[i];
                double currentHitWidth = CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth;
                if (ArcHelper.IsPointOnArc(arc3Parameter.GetArcParameter(), MousePoint, currentHitWidth))
                {
                    num = i;
                    break;
                }
            }
            if (num < 0)
            {
                return;
            }
            List<Arc3Parameter> list2 = [.. list.Take(num)];
            List<Arc3Parameter> list3 = [.. list.Skip(num + 1)];
            if (list2.Count == 0 && list3.Count == 0)
            {
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(arc3Tool);
            List<IDrawObject> secondDrawObjects = [arc3Tool];
            List<IDrawObject> firstDrawObjects = [];
            double radius = list[0].Radius;
            UnitPoint centerPoint = list[0].CenterPoint;
            if (list2.Count > 0)
            {
                if (list2.Count == 1)
                {
                    Arc3Tool arc3Tool2 = (Arc3Tool)ShapeFactory.CreateShape(objectType, list2[0]);
                    CurrentCanvas.DataModel.AddObject(arc3Tool2);
                    arc3Tool2.IsSelected = false;
                    firstDrawObjects.Add(arc3Tool2);
                }
                else
                {
                    Arc3Parameter shapeParam = new(arc3Tool.Arc3Param.Arc3Type, centerPoint, radius, list2[0].StartAngle, list2.Last().EndAngle, list2[0].Direction);
                    Arc3Tool arc3Tool3 = (Arc3Tool)ShapeFactory.CreateShape(objectType, shapeParam);
                    CurrentCanvas.DataModel.AddObject(arc3Tool3);
                    arc3Tool3.IsSelected = false;
                    firstDrawObjects.Add(arc3Tool3);
                }
            }
            if (list3.Count > 0)
            {
                if (list3.Count == 1)
                {
                    Arc3Tool arc3Tool4 = (Arc3Tool)ShapeFactory.CreateShape(objectType, list3[0]);
                    CurrentCanvas.DataModel.AddObject(arc3Tool4);
                    arc3Tool4.IsSelected = false;
                    firstDrawObjects.Add(arc3Tool4);
                }
                else
                {
                    Arc3Parameter shapeParam2 = new(arc3Tool.Arc3Param.Arc3Type, centerPoint, radius, list3[0].StartAngle, list3.Last().EndAngle, list3[0].Direction);
                    Arc3Tool arc3Tool5 = (Arc3Tool)ShapeFactory.CreateShape(objectType, shapeParam2);
                    CurrentCanvas.DataModel.AddObject(arc3Tool5);
                    arc3Tool5.IsSelected = false;
                    firstDrawObjects.Add(arc3Tool5);
                }
            }
            RecordReplacement(firstDrawObjects, secondDrawObjects);
            CurrentCanvas.DoInvalidate();
        }

        private void TrimArcSegments(IDrawObject target, List<ArcParameter> list)
        {
            if (list.Count == 0)
            {
                return;
            }
            int num = -1;
            for (int i = 0; i < list.Count; i++)
            {
                ArcParameter arc = list[i];
                double currentHitWidth = CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth;
                if (ArcHelper.IsPointOnArc(arc, MousePoint, currentHitWidth))
                {
                    num = i;
                    break;
                }
            }
            if (num < 0)
            {
                return;
            }
            List<ArcParameter> arcParameters = [.. list.Take(num)];
            List<ArcParameter> otherArcParameters = [.. list.Skip(num + 1)];
            if (arcParameters.Count == 0 && otherArcParameters.Count == 0)
            {
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(target);
            List<IDrawObject> secondDrawObjects = [target];
            List<IDrawObject> firstDrawObjects = [];
            double radius = list[0].Radius;
            UnitPoint centerPoint = list[0].CenterPoint;
            if (arcParameters.Count > 0)
            {
                if (arcParameters.Count == 1)
                {
                    ArcTool arcTool = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameters[0]);
                    CurrentCanvas.DataModel.AddObject(arcTool);
                    arcTool.IsSelected = false;
                    firstDrawObjects.Add(arcTool);
                }
                else
                {
                    ArcParameter shapeParam = new(centerPoint, radius, arcParameters[0].StartAngle, arcParameters.Last().EndAngle);
                    ArcTool arcTool2 = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParam);
                    CurrentCanvas.DataModel.AddObject(arcTool2);
                    arcTool2.IsSelected = false;
                    firstDrawObjects.Add(arcTool2);
                }
            }
            if (otherArcParameters.Count > 0)
            {
                if (otherArcParameters.Count == 1)
                {
                    ArcTool arcTool3 = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, otherArcParameters[0]);
                    CurrentCanvas.DataModel.AddObject(arcTool3);
                    arcTool3.IsSelected = false;
                    firstDrawObjects.Add(arcTool3);
                }
                else
                {
                    ArcParameter shapeParam2 = new(centerPoint, radius, otherArcParameters[0].StartAngle, otherArcParameters.Last().EndAngle);
                    ArcTool arcTool4 = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParam2);
                    CurrentCanvas.DataModel.AddObject(arcTool4);
                    arcTool4.IsSelected = false;
                    firstDrawObjects.Add(arcTool4);
                }
            }
            RecordReplacement(firstDrawObjects, secondDrawObjects);
            CurrentCanvas.DoInvalidate();
        }

        private void TrimLinearContour(IDrawObject target)
        {
            List<IDrawObject> segments = GetObjectInLineCurveForm([target]);
            if (segments.Count < 2 || segments.Any(segment => segment is not LineTool))
            {
                return;
            }
            List<UnitPoint> points = [.. segments.Cast<LineTool>().Select(line => line.LineParam.StartPoint)];
            points.Add(points[0]);
            PolyLineTool polyline = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(points));
            TrimPolyLineSegments(segments, polyline, target);
        }

        private void TrimPolyLine(PolyLineTool polyLineTool)
        {
            List<IDrawObject> list = [polyLineTool];
            List<IDrawObject> drawObjects = list;
            List<IDrawObject> drawObjects7 = [.. GetObjectInLineCurveForm(drawObjects)];
            TrimPolyLineSegments(drawObjects7, polyLineTool, polyLineTool);
        }

        private void TrimPolyLineSegments(List<IDrawObject> drawObjects, PolyLineTool polyLine, IDrawObject target)
        {
            ShapeHelper.ArrangeShapesInStartEndFormat(ref drawObjects);
            List<LineParameter> list = [];
            foreach (IDrawObject segment in drawObjects)
            {
                if (segment is not LineTool lineTool)
                {
                    return;
                }

                List<LineParameter> lineParameters = SplitLine(lineTool);
                if (lineParameters.Count == 0)
                {
                    list.Add(lineTool.LineParam);
                }
                else
                {
                    list.AddRange(lineParameters);
                }
            }
            if (list.Count < 2)
            {
                return;
            }
            List<LineTool> lines = [.. list.Select(parameter => (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, parameter))];
            int num = -1;
            for (int index = 0; index < lines.Count; index++)
            {
                LineTool otherLine = lines[index];
                if (otherLine.GetPointInShape(CurrentCanvas, MousePoint))
                {
                    num = index;
                    break;
                }
            }
            if (num == -1)
            {
                return;
            }
            LineTool thirdLine = lines[num];
            int num3 = num;
            for (int num4 = num - 1; num4 >= 0; num4--)
            {
                LineTool line = lines[num4];
                if (!line.LineParam.IsConnected(thirdLine.LineParam, CommonConstants.MeetTolerance))
                {
                    break;
                }
                if (polyLine.PolyLineParam.Points.Any(firstUnitPoint => IsSamePoint(firstUnitPoint, thirdLine.LineParam.StartPoint)))
                {
                    if (IsSamePoint(line.LineParam.StartPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint2 => IsSamePoint(firstUnitPoint2, line.LineParam.StartPoint)))
                    {
                        thirdLine = line;
                        num3 = num4;
                        continue;
                    }
                    if (IsSamePoint(line.LineParam.EndPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint3 => IsSamePoint(firstUnitPoint3, line.LineParam.EndPoint)))
                    {
                        thirdLine = line;
                        num3 = num4;
                        continue;
                    }
                }
                if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint4 => IsSamePoint(firstUnitPoint4, thirdLine.LineParam.EndPoint)))
                {
                    break;
                }
                if (IsSamePoint(line.LineParam.StartPoint, thirdLine.LineParam.EndPoint) && polyLine.PolyLineParam.Points.Any(point4 => point4.IsEqual(line.LineParam.StartPoint)) && polyLine.PolyLineParam.Points.Any(point5 => point5.IsEqual(line.LineParam.StartPoint)))
                {
                    thirdLine = line;
                    num3 = num4;
                    continue;
                }
                if (!IsSamePoint(line.LineParam.EndPoint, thirdLine.LineParam.EndPoint) || !polyLine.PolyLineParam.Points.Any(firstUnitPoint5 => IsSamePoint(firstUnitPoint5, line.LineParam.EndPoint)))
                {
                    break;
                }
                thirdLine = line;
                num3 = num4;
            }
            if (num3 == 0)
            {
                for (int num5 = lines.Count - 1; num5 > num3; num5--)
                {
                    LineTool line2 = lines[num5];
                    if (!line2.LineParam.IsConnected(thirdLine.LineParam, CommonConstants.MeetTolerance))
                    {
                        break;
                    }
                    if (polyLine.PolyLineParam.Points.Any(firstUnitPoint6 => IsSamePoint(firstUnitPoint6, thirdLine.LineParam.StartPoint)))
                    {
                        if (IsSamePoint(line2.LineParam.StartPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint7 => IsSamePoint(firstUnitPoint7, line2.LineParam.StartPoint)))
                        {
                            thirdLine = lines[num5];
                            lines.RemoveAt(num5);
                            continue;
                        }
                        if (IsSamePoint(line2.LineParam.EndPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint8 => IsSamePoint(firstUnitPoint8, line2.LineParam.EndPoint)))
                        {
                            thirdLine = lines[num5];
                            lines.RemoveAt(num5);
                            continue;
                        }
                    }
                    if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint9 => IsSamePoint(firstUnitPoint9, thirdLine.LineParam.EndPoint)))
                    {
                        break;
                    }
                    if (IsSamePoint(line2.LineParam.StartPoint, thirdLine.LineParam.EndPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint10 => IsSamePoint(firstUnitPoint10, line2.LineParam.StartPoint)))
                    {
                        thirdLine = lines[num5];
                        lines.RemoveAt(num5);
                        continue;
                    }
                    if (!IsSamePoint(line2.LineParam.EndPoint, thirdLine.LineParam.EndPoint) || !polyLine.PolyLineParam.Points.Any(firstUnitPoint11 => IsSamePoint(firstUnitPoint11, line2.LineParam.EndPoint)))
                    {
                        break;
                    }
                    thirdLine = lines[num5];
                    lines.RemoveAt(num5);
                }
            }
            if (num > lines.Count - 1)
            {
                return;
            }
            int num6 = num;
            thirdLine = lines[num];
            for (int num7 = num + 1; num7 < lines.Count; num7++)
            {
                LineTool line3 = lines[num7];
                if (!line3.LineParam.IsConnected(thirdLine.LineParam, CommonConstants.MeetTolerance))
                {
                    break;
                }
                if (polyLine.PolyLineParam.Points.Any(firstUnitPoint12 => IsSamePoint(firstUnitPoint12, thirdLine.LineParam.StartPoint)))
                {
                    if (IsSamePoint(line3.LineParam.StartPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint13 => IsSamePoint(firstUnitPoint13, line3.LineParam.StartPoint)))
                    {
                        thirdLine = line3;
                        num6 = num7;
                        continue;
                    }
                    if (IsSamePoint(line3.LineParam.EndPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint14 => IsSamePoint(firstUnitPoint14, line3.LineParam.EndPoint)))
                    {
                        thirdLine = line3;
                        num6 = num7;
                        continue;
                    }
                }
                if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint15 => IsSamePoint(firstUnitPoint15, thirdLine.LineParam.EndPoint)))
                {
                    break;
                }
                if (IsSamePoint(line3.LineParam.StartPoint, thirdLine.LineParam.EndPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint16 => IsSamePoint(firstUnitPoint16, line3.LineParam.StartPoint)))
                {
                    thirdLine = line3;
                    num6 = num7;
                    continue;
                }
                if (!IsSamePoint(line3.LineParam.EndPoint, thirdLine.LineParam.EndPoint) || !polyLine.PolyLineParam.Points.Any(firstUnitPoint17 => IsSamePoint(firstUnitPoint17, line3.LineParam.EndPoint)))
                {
                    break;
                }
                thirdLine = line3;
                num6 = num7;
            }
            if (num6 == lines.Count - 1)
            {
                int num8;
                for (num8 = 0; num8 < num3; num8++)
                {
                    LineTool line4 = lines[num8];
                    if (!line4.LineParam.IsConnected(thirdLine.LineParam, CommonConstants.MeetTolerance))
                    {
                        break;
                    }
                    if (polyLine.PolyLineParam.Points.Any(firstUnitPoint18 => IsSamePoint(firstUnitPoint18, thirdLine.LineParam.StartPoint)))
                    {
                        if (IsSamePoint(line4.LineParam.StartPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint19 => IsSamePoint(firstUnitPoint19, line4.LineParam.StartPoint)))
                        {
                            thirdLine = lines[num8];
                            lines.RemoveAt(num8);
                            if (num3 > num8)
                            {
                                num3--;
                            }
                            num8--;
                            continue;
                        }
                        if (IsSamePoint(line4.LineParam.EndPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint20 => IsSamePoint(firstUnitPoint20, line4.LineParam.EndPoint)))
                        {
                            thirdLine = lines[num8];
                            lines.RemoveAt(num8);
                            if (num3 > num8)
                            {
                                num3--;
                            }
                            num8--;
                            continue;
                        }
                    }
                    if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint21 => IsSamePoint(firstUnitPoint21, thirdLine.LineParam.EndPoint)))
                    {
                        break;
                    }
                    if (IsSamePoint(line4.LineParam.StartPoint, thirdLine.LineParam.EndPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint22 => IsSamePoint(firstUnitPoint22, line4.LineParam.StartPoint)))
                    {
                        thirdLine = lines[num8];
                        lines.RemoveAt(num8);
                        if (num3 > num8)
                        {
                            num3--;
                        }
                        num8--;
                        continue;
                    }
                    if (!IsSamePoint(line4.LineParam.EndPoint, thirdLine.LineParam.EndPoint) || !polyLine.PolyLineParam.Points.Any(firstUnitPoint23 => IsSamePoint(firstUnitPoint23, line4.LineParam.EndPoint)))
                    {
                        break;
                    }
                    thirdLine = lines[num8];
                    lines.RemoveAt(num8);
                    if (num3 > num8)
                    {
                        num3--;
                    }
                    num8--;
                }
                num6 = lines.Count - 1;
            }
            List<UnitPoint> unitPoints = [];
            for (int num9 = 0; num9 < num3; num9++)
            {
                LineTool fourthLine = lines[num9];
                unitPoints.Add(fourthLine.LineParam.StartPoint);
                if (num9 == num3 - 1)
                {
                    unitPoints.Add(fourthLine.LineParam.EndPoint);
                }
            }
            int index3;
            for (index3 = 1; index3 < unitPoints.Count - 1; index3++)
            {
                if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint24 => IsSamePoint(firstUnitPoint24, unitPoints[index3])))
                {
                    unitPoints.RemoveAt(index3);
                    index3--;
                }
            }
            List<UnitPoint> otherUnitPoints = [];
            for (int num10 = num6 + 1; num10 < lines.Count; num10++)
            {
                LineTool lineTool4 = lines[num10];
                otherUnitPoints.Add(lineTool4.LineParam.StartPoint);
                if (num10 == lines.Count - 1)
                {
                    otherUnitPoints.Add(lineTool4.LineParam.EndPoint);
                }
            }
            int index4;
            for (index4 = 1; index4 < otherUnitPoints.Count - 1; index4++)
            {
                if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint25 => IsSamePoint(firstUnitPoint25, otherUnitPoints[index4])))
                {
                    otherUnitPoints.RemoveAt(index4);
                    index4--;
                }
            }
            if (unitPoints.Count != 0 || otherUnitPoints.Count != 0)
            {
                ReplaceWithPolyLines([unitPoints, otherUnitPoints], target);
            }
        }

        private void ReplaceWithPolyLines(IEnumerable<List<UnitPoint>> pointsList, IDrawObject target)
        {
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(target);
            List<IDrawObject> list = [target];
            List<IDrawObject> drawObjects = [];
            if (target is EllipseTool { ObjectType: CommonEnums.EShape.Ellipse } ellipse)
            {
                EllipseParameter ellipseParameter = ellipse.EllipseParam;
                UnitPoint centerPoint = ellipseParameter.CenterPoint;
                List<List<UnitPoint>> unitPoints = [.. pointsList];
                _ = unitPoints.RemoveAll(points3 => points3.Count == 0);
                if (unitPoints.Count > 1)
                {
                    List<UnitPoint> otherUnitPoints = unitPoints.Last();
                    List<UnitPoint> thirdUnitPoints = unitPoints.First();
                    if (otherUnitPoints.Last().IsConnected(thirdUnitPoints.First()))
                    {
                        otherUnitPoints.AddRange(thirdUnitPoints);
                        unitPoints.RemoveAt(0);
                    }
                }
                foreach (List<UnitPoint> item in unitPoints)
                {
                    if (item.Count != 0)
                    {
                        double num = LineHelper.LineAngle(centerPoint, item.First());
                        double lineAngle = LineHelper.LineAngle(centerPoint, item.Last());
                        if (num.Round() != lineAngle.Round())
                        {
                            double startAngleR = (num - ellipseParameter.Angle) * (Math.PI / 180.0);
                            double endangleR = (lineAngle - ellipseParameter.Angle) * (Math.PI / 180.0);
                            EllipseParameter shapeParam = new(centerPoint, ellipseParameter.XRadius, ellipseParameter.YRadius, ellipseParameter.Angle, startAngleR, endangleR);
                            EllipseTool ellipseTool = (EllipseTool)ShapeFactory.CreateShape(CommonEnums.EShape.Ellipse, shapeParam);
                            CurrentCanvas.DataModel.AddObject(ellipseTool);
                            ellipseTool.IsSelected = false;
                            drawObjects.Add(ellipseTool);
                        }
                    }
                }
            }
            else
            {
                foreach (List<UnitPoint> points in pointsList)
                {
                    if (points.Count != 0)
                    {
                        PolyLineParameter shapeParam2 = new(points);
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam2);
                        CurrentCanvas.DataModel.AddObject(drawObject);
                        drawObject.IsSelected = false;
                        drawObjects.Add(drawObject);
                    }
                }
            }
            RecordReplacement(drawObjects, list);
            CurrentCanvas.DoInvalidate();
        }

        internal static List<IDrawObject> GetObjectInLineCurveForm(IEnumerable<IDrawObject> ienumerable0)
        {
            IEnumerable<IShapeParameter> lineCurvesLightWeightWithoutOrder = CloseShapeTool.GetLineCurvesLightWeightWithoutOrder(ienumerable0.ToList().GetFilterCloseShapeIDrawObjects());
            List<IDrawObject> list = [];
            foreach (IShapeParameter shapeParameter in lineCurvesLightWeightWithoutOrder)
            {
                if (shapeParameter is LineParameter lineParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                    list.Add(item);
                }
                else if (shapeParameter is LightLineParameter lightLineParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1), new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2)));
                    list.Add(item);
                }
                else if (shapeParameter is ArcParameter arcParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter);
                    list.Add(item);
                }
                else if (shapeParameter is Arc3Parameter arc3Parameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Arc3, arc3Parameter);
                    list.Add(item);
                }
                else if (shapeParameter is CurveParameter curveParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
                    list.Add(item);
                }
                else if (shapeParameter is LightCurveParameter lightCurveParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, lightCurveParameter.GetCurveParameter());
                    list.Add(item);
                }
                else if (shapeParameter is CircleParameter circleParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, circleParameter);
                    list.Add(item);
                }
            }
            return list;
        }

        private List<LineParameter> SplitLine(LineTool line)
        {
            List<UnitPoint> list = [];
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                UnitPoint ciP = UnitPoint.Null;
                UnitPoint ciP2 = UnitPoint.Null;
                switch (cuttingObject)
                {
                    case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter lineParameter }:
                        {
                            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, lineParameter.StartPoint, lineParameter.EndPoint);
                            if (unitPoint == UnitPoint.Empty)
                            {
                                if (LineHelper.IsPointInLine(line.LineParam, lineParameter.StartPoint, CommonConstants.IntersectionTestTolerance))
                                {
                                    unitPoint = lineParameter.StartPoint;
                                }
                                else
                                {
                                    if (!LineHelper.IsPointInLine(line.LineParam, lineParameter.EndPoint, CommonConstants.IntersectionTestTolerance))
                                    {
                                        break;
                                    }
                                    unitPoint = lineParameter.EndPoint;
                                }
                            }
                            if (!IsSamePoint(unitPoint, line.LineParam.StartPoint) && !IsSamePoint(unitPoint, line.LineParam.EndPoint))
                            {
                                num = 1;
                                iP = unitPoint;
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle }:
                        {
                            num = IntersectionHelper.CircleLineIntersection(circle, line.LineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter }:
                    case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter }:
                        {
                            CurveParameter arc = cuttingObject.ShapeParam is ArcParameter cutterArc
                                ? cutterArc.GetCurveParameter()
                                : (CurveParameter)cuttingObject.ShapeParam;
                            num = IntersectionHelper.CurveLineIntersection(arc, line.LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                            if (num > 0 && (IsSamePoint(iP, line.LineParam.StartPoint) || IsSamePoint(iP, line.LineParam.EndPoint)))
                            {
                                num--;
                                iP = iP2;
                            }
                            if (num > 0 && (IsSamePoint(iP2, line.LineParam.StartPoint) || IsSamePoint(iP2, line.LineParam.EndPoint)))
                            {
                                num--;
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
            List<LineParameter> lineParameters = [];
            List<UnitPoint> unitPoints = [.. list.OrderBy(secondUnitPoint => PointHelper.Distance(line.LineParam.StartPoint, secondUnitPoint))];
            unitPoints.Insert(0, line.LineParam.StartPoint);
            unitPoints.Add(line.LineParam.EndPoint);
            for (int index = 0; index < unitPoints.Count - 1; index++)
            {
                UnitPoint p = unitPoints[index];
                UnitPoint p2 = unitPoints[index + 1];
                lineParameters.Add(new LineParameter(p, p2));
            }
            return lineParameters;
        }

        private List<ArcParameter> SplitArc(ArcTool arc)
        {
            CurveTool shape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc.ArcParam.GetCurveParameter());
            return SplitCurve(shape);
        }

        private List<Arc3Parameter> SplitArc3(Arc3Tool arc3Tool)
        {
            CurveTool shape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc3Tool.Arc3Param.GetCurveParameter());
            List<ArcParameter> list = SplitCurve(shape);
            List<Arc3Parameter> list2 = [];
            CommonEnums.EArc3Type arc3Type = arc3Tool.Arc3Param.Arc3Type;
            for (int i = 0; i < list.Count; i++)
            {
                ArcParameter param = list[i];
                Arc3Parameter item = ArcHelper.ConvertArcParamToArc3Param(arc3Type, param);
                list2.Add(item);
            }
            return list2;
        }

        private List<ArcParameter> SplitCurve(CurveTool curve)
        {
            List<UnitPoint> list = [];
            CurveParameter selectedCurveParam = curve.CurveParam;
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                UnitPoint c = UnitPoint.Null;
                UnitPoint c2 = UnitPoint.Null;
                switch (cuttingObject)
                {
                    case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter lineParameter }:
                        {
                            num = IntersectionHelper.CurveLineIntersection(selectedCurveParam, lineParameter, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                            if (num != 0)
                            {
                                break;
                            }
                            iP = UnitPoint.Null;
                            iP2 = UnitPoint.Null;
                            if (ArcHelper.IsPointOnCurve(selectedCurveParam, lineParameter.StartPoint))
                            {
                                iP = lineParameter.StartPoint;
                                num = 1;
                            }
                            if (ArcHelper.IsPointOnCurve(selectedCurveParam, lineParameter.EndPoint))
                            {
                                if (num == 0)
                                {
                                    iP = lineParameter.EndPoint;
                                    num++;
                                }
                                else
                                {
                                    iP2 = lineParameter.EndPoint;
                                    num++;
                                }
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter second }:
                        {
                            num = IntersectionHelper.CurveCircleIntersection(selectedCurveParam, second, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter }:
                    case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter }:
                        {
                            CurveParameter first = cuttingObject.ShapeParam is ArcParameter cutterArc
                                ? cutterArc.GetCurveParameter()
                                : (CurveParameter)cuttingObject.ShapeParam;
                            num = IntersectionHelper.CurveCurveIntersection(first, selectedCurveParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                            break;
                        }
                    default:
                        break;
                }
                if (num > 0 && (IsSamePoint(iP, selectedCurveParam.StartPoint) || IsSamePoint(iP, selectedCurveParam.EndPoint)))
                {
                    num--;
                    iP = iP2;
                }
                if (num > 0 && (IsSamePoint(iP2, selectedCurveParam.StartPoint) || IsSamePoint(iP2, selectedCurveParam.EndPoint)))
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
            List<ArcParameter> arcParameters = [];
            List<double> list3 = [.. list.Select(unitPoint => LineHelper.LineAngle(selectedCurveParam.CenterPoint, unitPoint))];
            if (list3.Count == 0)
            {
                return arcParameters;
            }
            ArcParameter arcParameter = (selectedCurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? new ArcParameter(selectedCurveParam.CenterPoint, selectedCurveParam.Radius, selectedCurveParam.EndAngle, selectedCurveParam.StartAngle) : new ArcParameter(selectedCurveParam.CenterPoint, selectedCurveParam.Radius, selectedCurveParam.StartAngle, selectedCurveParam.EndAngle);
            if (arcParameter.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                arcParameter.Direction = CommonEnums.EArc3PDirection.kCCW;
            }
            if (arcParameter.EndAngle < arcParameter.StartAngle)
            {
                arcParameter.EndAngle += 360.0;
            }
            double num2 = arcParameter.StartAngle.Round(2);
            double num3 = arcParameter.EndAngle.Round(2);
            for (int index = 0; index < list3.Count; index++)
            {
                double num5 = list3[index].Round(2);
                if (num5 < num2 && num5 + 360.0 <= num3)
                {
                    list3[index] += 360.0;
                }
            }
            List<double> list4 = [.. list3.OrderBy(value6 => value6)];
            double num6 = 0.019;
            if (list4[0].Round(2) == arcParameter.StartAngle.Round(2))
            {
                double num7 = list4[0];
                if (num7 > arcParameter.StartAngle)
                {
                    double arcLenght = ArcHelper.GetArcLenght(new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartAngle, num7));
                    if (arcLenght.RoundToThreePrecision() > num6)
                    {
                        list4.Insert(0, arcParameter.StartAngle);
                    }
                    else
                    {
                        list4[0] = arcParameter.StartAngle;
                    }
                }
            }
            else
            {
                list4.Insert(0, arcParameter.StartAngle);
            }
            if (list4.Last().Round(2) == arcParameter.EndAngle.Round(2))
            {
                double num8 = list4.Last();
                if (num8 < arcParameter.EndAngle)
                {
                    double arcLenght2 = ArcHelper.GetArcLenght(new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, num8, arcParameter.EndAngle));
                    if (arcLenght2.RoundToThreePrecision() > num6)
                    {
                        list4.Add(arcParameter.EndAngle);
                    }
                    else
                    {
                        list4[^1] = arcParameter.EndAngle;
                    }
                }
            }
            else
            {
                list4.Add(arcParameter.EndAngle);
            }
            for (int num9 = 0; num9 < list4.Count - 1; num9++)
            {
                double sAngle = list4[num9];
                double eAngle = list4[num9 + 1];
                arcParameters.Add(new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, sAngle, eAngle));
            }
            return arcParameters;
        }

        private List<ArcParameter> SplitCircle(CircleTool circle)
        {
            List<UnitPoint> list = [];
            CircleParameter selectedCircleParam = circle.CircleParam;
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                UnitPoint c = UnitPoint.Null;
                UnitPoint c2 = UnitPoint.Null;
                switch (cuttingObject)
                {
                    case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter lineParameter }:
                        {
                            num = IntersectionHelper.CircleLineIntersection(selectedCircleParam, lineParameter, ref iP, ref iP2, ref c, ref c2);
                            if (num != 0)
                            {
                                break;
                            }
                            if (CircleHelper.IsPointInCircle(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, lineParameter.StartPoint, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth))
                            {
                                iP = lineParameter.StartPoint;
                                num++;
                            }
                            if (CircleHelper.IsPointInCircle(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, lineParameter.EndPoint, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth))
                            {
                                if (num == 0)
                                {
                                    iP = lineParameter.EndPoint;
                                    num++;
                                }
                                else
                                {
                                    iP2 = lineParameter.EndPoint;
                                    num++;
                                }
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter movingCircle }:
                        {
                            num = IntersectionHelper.CircleCircleIntersection(selectedCircleParam, movingCircle, ref iP, ref iP2);
                            if (num > 0)
                            {
                                num = 2;
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter }:
                    case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter }:
                        {
                            CurveParameter first = cuttingObject.ShapeParam is ArcParameter cutterArc
                                ? cutterArc.GetCurveParameter()
                                : (CurveParameter)cuttingObject.ShapeParam;
                            num = IntersectionHelper.CurveCircleIntersection(first, selectedCircleParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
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
            List<ArcParameter> arcParameters = [];
            if (list.Count < 2)
            {
                return arcParameters;
            }
            List<double> source = [.. list.Select(unitPoint => LineHelper.LineAngle(selectedCircleParam.CenterPoint, unitPoint))];
            List<double> source2 = [.. source.OrderBy(value6 => value6)];
            source2 = [.. source2.Distinct()];
            double sAngle;
            double eAngle;
            for (int index = 0; index < source2.Count - 1; index++)
            {
                sAngle = source2[index];
                eAngle = source2[index + 1];
                if (sAngle % 360.0 != eAngle % 360.0)
                {
                    arcParameters.Add(new ArcParameter(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, sAngle, eAngle));
                }
            }
            sAngle = source2.Last();
            eAngle = source2.First();
            if (sAngle > eAngle)
            {
                eAngle += 360.0;
            }
            arcParameters.Add(new ArcParameter(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, sAngle, eAngle));
            return arcParameters;
        }

        private static bool IsSamePoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return firstUnitPoint.IsConnected(secondUnitPoint, CommonConstants.IntersectionTestTolerance);
        }

        private void RecordReplacement(List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = true;
            UndoRedoAdd item = new(CurrentCanvas.DataModel.ActiveLayer, firstDrawObjects);
            UndoRedoRemove undoRedoRemove = new(CurrentCanvas.DataModel.ActiveLayer, secondDrawObjects);
            List<IUndoRedoBase> list = [item, undoRedoRemove];
            List<IUndoRedoBase> undoRedoBases = list;
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBunch(undoRedoBases));
        }

    }
}
