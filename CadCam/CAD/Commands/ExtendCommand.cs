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
        private IDrawObject? changedCuttingLine;

        private IDrawObject? originalCuttingLine;

        private List<IDrawObject> CuttingObjects { get; set; }

        public override void Execute()
        {
            if (CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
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
                HandleClick(hitList, mousePoint);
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

        private void HandleClick(List<IDrawObject> hits, UnitPoint mousePoint)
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
            IDrawObject copy = target.Clone();
            copy.Id = target.Id;
            List<IDrawObject> before = [copy];
            changedCuttingLine = null;
            originalCuttingLine = null;
            CuttingObjects = BreakIntoSimpleEdges(CuttingObjects);
            bool extended = target switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => ExtendCurve(curve),
                Arc3Tool { ObjectType: CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 } threePointArc => ExtendArc3(threePointArc),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => ExtendLine(line),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => ExtendArc(arc),
                EllipseTool { ObjectType: CommonEnums.EShape.Ellipse } ellipse => ExtendEllipse(ellipse),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline => ExtendPolyLine(polyline),
                _ => false
            };
            if (extended)
            {
                target.UpdateInRTreeDirect();
                IDrawObject changedCopy = target.Clone();
                changedCopy.Id = target.Id;
                List<IUndoRedoBase> changes =
                [
                    new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [changedCopy]),
                    new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, before)
                ];
                if (originalCuttingLine != null && changedCuttingLine != null)
                {
                    changes.Add(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [changedCuttingLine]));
                    changes.Add(new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, [originalCuttingLine]));
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBunch(changes));
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.DoInvalidate();
        }

        private static List<IDrawObject> BreakIntoSimpleEdges(IEnumerable<IDrawObject> cuttingObjects)
        {
            List<IDrawObject> edges = [];
            List<IDrawObject> sources = [.. cuttingObjects];
            for (int i = 0; i < sources.Count; i++)
            {
                IDrawObject drawObject = sources[i];
                switch (drawObject)
                {
                    case { ObjectType: CommonEnums.EShape.Curve or CommonEnums.EShape.Line or CommonEnums.EShape.Ellipse }:
                        edges.Add(drawObject);
                        continue;
                    case Arc3Tool otherArc when otherArc.ObjectType == CommonEnums.EShape.Arc3:
                        edges.Add(CurveTool.GetCurve(otherArc.Arc3Param.GetCurveParameter()));
                        continue;
                    case { ObjectType: CommonEnums.EShape.Circle }:
                        edges.Add(CircleTool.GetCircle((CircleParameter)drawObject.ShapeParam));
                        continue;
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        edges.Add(ArcHelper.ConvertArcToCurve(arc));
                        continue;
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        PolylineHelper.DividePolyLineToLines(drawObject.GetPolyLine()).ForEach(edges.Add);
                        continue;
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> points;
                if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                {
                    points = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                    points.Add(polylinePoints[0]);
                }
                else
                {
                    points = [.. polylinePoints.Distinct()];
                }
                PolyLineTool.GetLines(points).ForEach(edges.Add);
            }
            return edges;
        }

        private void ExtendCuttingLineTo(Dictionary<LineTool, UnitPoint> cuttingLines, UnitPoint point)
        {
            LineTool cutter = cuttingLines.FirstOrDefault(pair => pair.Value.EqualsInPrecision4(point)).Key;
            if (cutter != null && !LineHelper.IsFloatingPointInLine(cutter.LineParam, point, CurrentCanvas.MCoOrdinateSystem.GetHitWidth()))
            {
                if (CurrentCanvas.DataModel.ActiveDrawingObjects.IndexOf(cutter) != -1)
                {
                    originalCuttingLine = cutter.Clone();
                    changedCuttingLine = cutter;
                }
                double angle = LineHelper.LineAngle(cutter.LineParam.StartPoint, point);
                if (angle.Round().Equals(cutter.LineParam.Angle.Round()))
                {
                    cutter.LineParam.EndPoint = point;
                }
                else
                {
                    cutter.LineParam.StartPoint = point;
                }
            }
        }

        private bool ExtendLine(LineTool target)
        {
            List<UnitPoint> candidates = [];
            LineParameter lineParam = target.LineParam;
            double intersectionTestTolerance = CommonConstants.IntersectionTestTolerance;
            Dictionary<LineTool, UnitPoint> cuttingLines = [];
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int count = 0;
                UnitPoint first = UnitPoint.Null;
                UnitPoint second = UnitPoint.Null;
                switch (cuttingObject)
                {
                    case LineTool { ObjectType: CommonEnums.EShape.Line } line:
                        {
                            count = WillLineLineIntersect(line.LineParam, lineParam, ref first, ref second);
                            if (count > 0)
                            {
                                _ = cuttingLines.TryAdd(line, first);
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle }:
                        {
                            count = WillCircleLineIntersect(circle, lineParam, ref first, ref second);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter }:
                    case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter }:
                        {
                            CurveParameter arc = cuttingObject.ShapeParam is ArcParameter arcParameter
                                ? arcParameter.GetCurveParameter()
                                : (CurveParameter)cuttingObject.ShapeParam;
                            count = WillCurveLineIntersect(arc, lineParam, intersectionTestTolerance, ref first, ref second, isLineToExtend: true);
                            break;
                        }
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        {
                            candidates.AddRange(EllipseHelper.GetIntersectionPoint(ellipse, target, onEllipseOnly: true, onShapeOnly: false));
                            break;
                        }
                    default:
                        break;
                }
                if (count != 0)
                {
                    candidates.Add(first);
                    if (count == 2)
                    {
                        candidates.Add(second);
                    }
                }
            }
            _ = candidates.RemoveAll(testPoint => LineHelper.IsFloatingPointInLine(lineParam, testPoint, intersectionTestTolerance));
            if (candidates.Count == 0)
            {
                return false;
            }
            // The end nearer to the click moves, the other one stays.
            bool moveEnd = PointHelper.Distance(lineParam.StartPoint, MousePoint) > PointHelper.Distance(MousePoint, lineParam.EndPoint);
            UnitPoint fixedPoint = moveEnd ? lineParam.StartPoint : lineParam.EndPoint;
            UnitPoint movingPoint = moveEnd ? lineParam.EndPoint : lineParam.StartPoint;
            double direction = LineHelper.LineAngle(fixedPoint, movingPoint).Round();
            _ = candidates.RemoveAll(point => LineHelper.LineAngle(fixedPoint, point).Round() != direction);
            foreach (UnitPoint point in candidates.OrderBy(point => PointHelper.Distance(movingPoint, point)))
            {
                if (!LineHelper.IsFloatingPointInLine(lineParam, point, intersectionTestTolerance))
                {
                    if (moveEnd)
                    {
                        lineParam.EndPoint = point;
                    }
                    else
                    {
                        lineParam.StartPoint = point;
                    }
                    break;
                }
            }
            ExtendCuttingLineTo(cuttingLines, moveEnd ? lineParam.EndPoint : lineParam.StartPoint);
            return true;
        }

        private bool ExtendArc3(Arc3Tool arc)
        {
            if (ExtendedAsCurve(arc.Arc3Param.GetCurveParameter()) is not CurveParameter curve)
            {
                return false;
            }
            bool sameDirection = curve.Direction == arc.Arc3Param.Direction;
            arc.Arc3Param.StartAngle = sameDirection ? curve.StartAngle : curve.EndAngle;
            arc.Arc3Param.EndAngle = sameDirection ? curve.EndAngle : curve.StartAngle;
            return true;
        }

        private bool ExtendArc(ArcTool arc)
        {
            if (ExtendedAsCurve(arc.ArcParam.GetCurveParameter()) is not CurveParameter curve)
            {
                return false;
            }
            bool sameDirection = curve.Direction == arc.ArcParam.Direction;
            arc.ArcParam.StartAngle = sameDirection ? curve.StartAngle : curve.EndAngle;
            arc.ArcParam.EndAngle = sameDirection ? curve.EndAngle : curve.StartAngle;
            return true;
        }

        private CurveParameter? ExtendedAsCurve(CurveParameter source)
        {
            CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, source);
            return ExtendCurve(curve) ? curve.CurveParam : null;
        }

        private bool ExtendCurve(CurveTool target)
        {
            List<UnitPoint> candidates = [];
            CurveParameter targetCurve = target.CurveParam;
            double intersectionTestTolerance = CommonConstants.IntersectionTestTolerance;
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int count = 0;
                UnitPoint first = UnitPoint.Null;
                UnitPoint second = UnitPoint.Null;
                switch (cuttingObject)
                {
                    case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line }:
                        {
                            count = WillCurveLineIntersect(target.CurveParam, line, intersectionTestTolerance, ref first, ref second, isLineToExtend: false);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle }:
                        {
                            count = WillCircleCurveIntersect(circle, target.CurveParam, ref first, ref second);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter }:
                    case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter }:
                        {
                            CurveParameter curve = cuttingObject.ShapeParam is ArcParameter arcParameter
                                ? arcParameter.GetCurveParameter()
                                : (CurveParameter)cuttingObject.ShapeParam;
                            count = WillCurveCurveIntersect(curve, target.CurveParam, ref first, ref second);
                            break;
                        }
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        {
                            candidates.AddRange(EllipseHelper.GetIntersectionPoint(ellipse, target, onEllipseOnly: true, onShapeOnly: false));
                            break;
                        }
                    default:
                        break;
                }
                if (count > 0 && (first.IsEqual(targetCurve.StartPoint) || first.IsEqual(targetCurve.EndPoint)))
                {
                    count--;
                    first = second;
                }
                if (count > 0 && (second.IsEqual(targetCurve.StartPoint) || second.IsEqual(targetCurve.EndPoint)))
                {
                    count--;
                }
                if (count != 0)
                {
                    candidates.Add(first);
                    if (count == 2)
                    {
                        candidates.Add(second);
                    }
                }
            }
            _ = candidates.RemoveAll(point => ArcHelper.IsPointOnCurve(target.CurveParam, point));
            if (candidates.Count == 0)
            {
                return false;
            }
            List<double> angles = [.. candidates.Select(point => LineHelper.LineAngle(targetCurve.CenterPoint, point))];
            _ = angles.RemoveAll(angle => target.CurveParam.IsAngleOnCurve(angle, intersectionTestTolerance));
            if (angles.Count == 0)
            {
                return false;
            }
            double mouseAngle = LineHelper.LineAngle(target.CurveParam.CenterPoint, MousePoint);
            CurveParameter curveParam = target.CurveParam;
            double start = curveParam.StartAngle;
            double end = curveParam.EndAngle;
            double mouse = mouseAngle;
            if (curveParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                if (start < end)
                {
                    start += 360.0;
                }
                if (mouse < end)
                {
                    mouse += 360.0;
                }
            }
            else
            {
                if (end < start)
                {
                    end += 360.0;
                }
                if (mouse < start)
                {
                    mouse += 360.0;
                }
            }
            if (Math.Abs(mouse - start) < Math.Abs(mouse - end))
            {
                target.CurveParam.StartAngle = ShortestAngle(target, angles, (curve, angle) => curve.StartAngle = angle);
            }
            else
            {
                target.CurveParam.EndAngle = ShortestAngle(target, angles, (curve, angle) => curve.EndAngle = angle);
            }
            target.CurveParam.UpdatePointFromRAndPoints();
            return true;
        }

        // The candidate angle that gives the shortest curve when written to one end.
        private static double ShortestAngle(CurveTool target, List<double> angles, Action<CurveParameter, double> setAngle)
        {
            CurveTool shortest = (CurveTool)target.Clone();
            setAngle(shortest.CurveParam, angles[0]);
            double result = angles[0];
            foreach (double angle in angles.Skip(1))
            {
                CurveTool candidate = (CurveTool)shortest.Clone();
                setAngle(candidate.CurveParam, angle);
                if (ArcHelper.GetCurveLenght(shortest.CurveParam) > ArcHelper.GetCurveLenght(candidate.CurveParam))
                {
                    setAngle(shortest.CurveParam, angle);
                    result = angle;
                }
            }
            return result;
        }

        private bool ExtendPolyLine(PolyLineTool polyLine)
        {
            List<IDrawObject> shapes = [polyLine];
            List<IDrawObject> segments = TrimCommand.GetObjectInLineCurveForm(shapes);
            if (segments.FirstOrDefault() is LineTool firstLine && ExtendLine(firstLine))
            {
                UnitPoint vertex = polyLine.PolyLineParam.Points[0];
                UnitPoint newEnd = firstLine.LineParam.StartPoint;
                UnitPoint endPoint = firstLine.LineParam.EndPoint;
                if (PointHelper.Distance(vertex, newEnd) < PointHelper.Distance(vertex, endPoint))
                {
                    newEnd = endPoint;
                }
                polyLine.PolyLineParam.Points[0] = newEnd;
                polyLine.PolyLineParam.SetPoint(0, newEnd);
                return true;
            }
            if (segments.LastOrDefault() is LineTool lastLine && ExtendLine(lastLine))
            {
                UnitPoint vertex = polyLine.PolyLineParam.Points.Last();
                UnitPoint startPoint = lastLine.LineParam.StartPoint;
                UnitPoint newEnd = lastLine.LineParam.EndPoint;
                if (PointHelper.Distance(vertex, startPoint) > PointHelper.Distance(vertex, newEnd))
                {
                    newEnd = startPoint;
                }
                polyLine.PolyLineParam.Points[^1] = newEnd;
                polyLine.PolyLineParam.SetPoint(polyLine.PolyLineParam.PolylinePoints.Count - 1, newEnd);
                return true;
            }
            return false;
        }

        private bool ExtendEllipse(EllipseTool ellipse)
        {
            EllipseTool fullEllipse = (EllipseTool)ellipse.Clone();
            fullEllipse.EllipseParam.StartAngleR = 0.0;
            fullEllipse.EllipseParam.EndAngleR = Math.PI * 2.0;
            List<UnitPoint> candidates = [];
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                List<UnitPoint> hits = EllipseHelper.GetIntersectionPoint(fullEllipse, cuttingObject, onEllipseOnly: true, onShapeOnly: true);
                _ = hits.RemoveAll(point => EllipseHelper.IsPointOnEllipse(ellipse.EllipseParam, point));
                candidates.AddRange(hits);
            }
            if (candidates.Count == 0)
            {
                return false;
            }
            double mouseAngle = EllipseHelper.GetAngleOnEllipse(ellipse.EllipseParam, MousePoint);
            double startAngle = ellipse.EllipseParam.StartAngleR * (180.0 / Math.PI);
            double endAngle = ellipse.EllipseParam.EndAngleR * (180.0 / Math.PI);
            List<double> angles = [.. candidates.Select(point => EllipseHelper.GetAngleOnEllipse(ellipse.EllipseParam, point))];
            // The arc runs counterclockwise from start to end, and either may lie past the 0/360 seam.
            static double Sweep(double from, double to)
            {
                return (((to - from) % 360.0) + 360.0) % 360.0;
            }
            static double Separation(double first, double second)
            {
                return Math.Min(Sweep(first, second), Sweep(second, first));
            }
            bool extendEnd = Separation(mouseAngle, startAngle) > Separation(mouseAngle, endAngle);
            double newAngle = extendEnd
                ? angles.MinBy(angle => Sweep(endAngle, angle))
                : angles.MinBy(angle => Sweep(angle, startAngle));
            if (extendEnd)
            {
                ellipse.EllipseParam.EndAngleR = newAngle * (Math.PI / 180.0);
            }
            else
            {
                ellipse.EllipseParam.StartAngleR = newAngle * (Math.PI / 180.0);
            }
            return true;
        }

        private static int WillCurveLineIntersect(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, bool isLineToExtend)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int count = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (count == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(firstX, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            UnitPoint second = iP2;
            Func<UnitPoint, bool> isOnOther = isLineToExtend
                ? point => ArcHelper.IsPointOnCurve(arc, point, tolerance)
                : point => LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, point, 0.0);
            if (count == 1)
            {
                return isOnOther(iP1) ? 1 : 0;
            }
            int onOther = 0;
            if (isOnOther(iP1))
            {
                onOther++;
            }
            else
            {
                iP1 = second;
            }
            return onOther + (isOnOther(second) ? 1 : 0);
        }

        private static int WillCircleLineIntersect(CircleParameter circle, LineParameter line, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int count = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (count == 0)
            {
                return count;
            }
            iP1 = new UnitPoint(firstX, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            return 2;
        }

        private static int WillCircleCurveIntersect(CircleParameter circle, CurveParameter curve, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int result = 0;
            double x1 = 0.0;
            double y1 = 0.0;
            double x2 = 0.0;
            double y2 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, ref x1, ref y1, ref x2, ref y2) == 0)
            {
                return result;
            }
            iP1 = new UnitPoint(x1, y1);
            iP2 = new UnitPoint(x2, y2);
            return 2;
        }

        private static int WillLineLineIntersect(LineParameter line, LineParameter lineToExtend, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(line.StartPoint, line.EndPoint, lineToExtend.StartPoint, lineToExtend.EndPoint, requireOnFirst: true, requireOnSecond: true);
            if (unitPoint == UnitPoint.Empty)
            {
                return 0;
            }
            iP1 = unitPoint;
            iP2 = unitPoint;
            return 1;
        }

        private static int WillCurveCurveIntersect(CurveParameter curve, CurveParameter curveToExtend, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int count = 0;
            double x1 = 0.0;
            double y1 = 0.0;
            double x2 = 0.0;
            double y2 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, curveToExtend.CenterPoint.XWhole, curveToExtend.CenterPoint.YWhole, curveToExtend.Radius, ref x1, ref y1, ref x2, ref y2) == 0)
            {
                return count;
            }
            iP1 = new UnitPoint(x1, y1);
            iP2 = new UnitPoint(x2, y2);
            if (ArcHelper.IsPointOnCurve(curve, iP1))
            {
                count++;
            }
            if (ArcHelper.IsPointOnCurve(curve, iP2))
            {
                count++;
            }
            return count;
        }
    }
}
