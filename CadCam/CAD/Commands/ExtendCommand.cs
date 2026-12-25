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
                StartPicking();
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
            List<IDrawObject> before = [];
            IDrawObject copy = target.Clone();
            copy.Id = target.Id;
            before.Add(copy);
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
                List<IDrawObject> after = [];
                IDrawObject changedCopy = target.Clone();
                changedCopy.Id = target.Id;
                after.Add(changedCopy);
                UndoRedoAdd add = new(CurrentCanvas.DataModel.ActiveLayer, after);
                UndoRedoRemove remove = new(CurrentCanvas.DataModel.ActiveLayer, before);
                List<IUndoRedoBase> changes = [add, remove];
                List<IUndoRedoBase> otherUndoRedoBases = changes;
                if (originalCuttingLine != null && changedCuttingLine != null)
                {
                    UndoRedoAdd addCuttingLine = new(CurrentCanvas.DataModel.ActiveLayer, [changedCuttingLine]);
                    UndoRedoRemove removeCuttingLine = new(CurrentCanvas.DataModel.ActiveLayer, [originalCuttingLine]);
                    otherUndoRedoBases.Add(addCuttingLine);
                    otherUndoRedoBases.Add(removeCuttingLine);
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBunch(otherUndoRedoBases));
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
                    case { ObjectType: CommonEnums.EShape.Curve }:
                        edges.Add(drawObject);
                        continue;
                    case Arc3Tool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc3:
                        {
                            CurveTool curve = CurveTool.GetCurve(arc3.Arc3Param.GetCurveParameter());
                            edges.Add(curve);
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        edges.Add(drawObject);
                        continue;
                    case { ObjectType: CommonEnums.EShape.Circle }:
                        {
                            CircleParameter circle = (CircleParameter)drawObject.ShapeParam;
                            edges.Add(CircleTool.GetCircle(circle));
                            continue;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            CurveTool curve = ArcHelper.ConvertArcToCurve(arc);
                            edges.Add(curve);
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Ellipse }:
                        edges.Add(drawObject);
                        continue;
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        {
                            List<LineTool> sides = PolylineHelper.DividePolyLineToLines(drawObject.GetPolyLine());
                            sides.ForEach(edges.Add);
                            continue;
                        }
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
                List<IDrawObject> lines = PolyLineTool.GetLines(points);
                lines.ForEach(edges.Add);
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
                            List<UnitPoint> ellipseHits = [];
                            count = IntersectWithEllipse(ellipse, target, ref ellipseHits);
                            if (count > 0)
                            {
                                candidates.AddRange(ellipseHits);
                                count = 0;
                            }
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
            if (PointHelper.Distance(lineParam.StartPoint, MousePoint) > PointHelper.Distance(MousePoint, lineParam.EndPoint))
            {
                _ = candidates.RemoveAll(point => LineHelper.LineAngle(target.LineParam.StartPoint, point).Round() != LineHelper.LineAngle(target.LineParam.StartPoint, target.LineParam.EndPoint).Round());
                candidates = [.. candidates.OrderBy(point => PointHelper.Distance(target.LineParam.EndPoint, point))];
                for (int i = 0; i < candidates.Count; i++)
                {
                    UnitPoint point = candidates[i];
                    if (!LineHelper.IsFloatingPointInLine(target.LineParam, point, intersectionTestTolerance))
                    {
                        target.LineParam.EndPoint = point;
                        break;
                    }
                }
                ExtendCuttingLineTo(cuttingLines, target.LineParam.EndPoint);
            }
            else
            {
                _ = candidates.RemoveAll(point => LineHelper.LineAngle(target.LineParam.EndPoint, point).Round() != LineHelper.LineAngle(target.LineParam.EndPoint, target.LineParam.StartPoint).Round());
                candidates = [.. candidates.OrderBy(point => PointHelper.Distance(target.LineParam.StartPoint, point))];
                for (int i = 0; i < candidates.Count; i++)
                {
                    UnitPoint point = candidates[i];
                    if (!LineHelper.IsFloatingPointInLine(target.LineParam, point, intersectionTestTolerance))
                    {
                        target.LineParam.StartPoint = point;
                        break;
                    }
                }
                ExtendCuttingLineTo(cuttingLines, target.LineParam.StartPoint);
            }
            return true;
        }

        private bool ExtendArc3(Arc3Tool arc)
        {
            CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc.Arc3Param.GetCurveParameter());
            if (ExtendCurve(curve))
            {
                if (curve.CurveParam.Direction == arc.Arc3Param.Direction)
                {
                    arc.Arc3Param.StartAngle = curve.CurveParam.StartAngle;
                    arc.Arc3Param.EndAngle = curve.CurveParam.EndAngle;
                }
                else
                {
                    arc.Arc3Param.StartAngle = curve.CurveParam.EndAngle;
                    arc.Arc3Param.EndAngle = curve.CurveParam.StartAngle;
                }
                return true;
            }
            return false;
        }

        private bool ExtendArc(ArcTool arc)
        {
            CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc.ArcParam.GetCurveParameter());
            if (ExtendCurve(curve))
            {
                if (curve.CurveParam.Direction == arc.ArcParam.Direction)
                {
                    arc.ArcParam.StartAngle = curve.CurveParam.StartAngle;
                    arc.ArcParam.EndAngle = curve.CurveParam.EndAngle;
                }
                else
                {
                    arc.ArcParam.StartAngle = curve.CurveParam.EndAngle;
                    arc.ArcParam.EndAngle = curve.CurveParam.StartAngle;
                }
                return true;
            }
            return false;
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
                            List<UnitPoint> ellipseHits = [];
                            count = IntersectWithEllipse(ellipse, target, ref ellipseHits);
                            if (count > 0)
                            {
                                candidates.AddRange(ellipseHits);
                                count = 0;
                            }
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
                CurveTool shortest = (CurveTool)target.Clone();
                shortest.CurveParam.StartAngle = angles[0];
                for (int i = 1; i < angles.Count; i++)
                {
                    double startAngle = angles[i];
                    CurveTool candidate = (CurveTool)shortest.Clone();
                    candidate.CurveParam.StartAngle = startAngle;
                    if (ArcHelper.GetCurveLenght(shortest.CurveParam) > ArcHelper.GetCurveLenght(candidate.CurveParam))
                    {
                        shortest.CurveParam.StartAngle = startAngle;
                    }
                }
                target.CurveParam.StartAngle = shortest.CurveParam.StartAngle;
                target.CurveParam.UpdatePointFromRAndPoints();
            }
            else
            {
                CurveTool shortest = (CurveTool)target.Clone();
                shortest.CurveParam.EndAngle = angles[0];
                for (int i = 1; i < angles.Count; i++)
                {
                    double endAngle = angles[i];
                    CurveTool candidate = (CurveTool)shortest.Clone();
                    candidate.CurveParam.EndAngle = endAngle;
                    if (ArcHelper.GetCurveLenght(shortest.CurveParam) > ArcHelper.GetCurveLenght(candidate.CurveParam))
                    {
                        shortest.CurveParam.EndAngle = endAngle;
                    }
                }
                target.CurveParam.EndAngle = shortest.CurveParam.EndAngle;
                target.CurveParam.UpdatePointFromRAndPoints();
            }
            return true;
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
                List<UnitPoint> hits = EllipseHelper.GetIntersectionPoint(fullEllipse, cuttingObject, bool0: true, bool1: true);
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
            bool extendEnd = false;
            if (Math.Abs(mouseAngle - startAngle) > Math.Abs(mouseAngle - endAngle))
            {
                extendEnd = true;
            }
            List<double> angles = [.. candidates.Select(point => EllipseHelper.GetAngleOnEllipse(ellipse.EllipseParam, point))];
            if (extendEnd)
            {
                for (int i = 0; i < angles.Count; i++)
                {
                    double angle = angles[i];
                    if (angle < endAngle)
                    {
                        angle += 360.0;
                    }
                }
                double nearest = angles.Min(angle => Math.Abs(angle - endAngle));
                double newEnd = angles.First(angle => Math.Abs(angle - endAngle).EqualsInPrecision4(nearest));
                ellipse.EllipseParam.EndAngleR = newEnd * (Math.PI / 180.0);
            }
            else
            {
                for (int i = 0; i < angles.Count; i++)
                {
                    double angle = angles[i];
                    if (angle > startAngle)
                    {
                        angle -= 360.0;
                    }
                }
                double nearest = angles.Min(angle => Math.Abs(startAngle - angle));
                double newStart = angles.First(angle => Math.Abs(startAngle - angle).EqualsInPrecision4(nearest));
                ellipse.EllipseParam.StartAngleR = newStart * (Math.PI / 180.0);
            }
            return true;
        }

        private void StartPicking()
        {
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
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
            if (isLineToExtend)
            {
                if (count == 1)
                {
                    return !ArcHelper.IsPointOnCurve(arc, iP1, tolerance) ? 0 : 1;
                }
                int onArc = 0;
                if (ArcHelper.IsPointOnCurve(arc, iP1, tolerance))
                {
                    onArc++;
                }
                else
                {
                    iP1 = iP2;
                }
                return onArc + (ArcHelper.IsPointOnCurve(arc, iP2, tolerance) ? 1 : 0);
            }
            if (count == 1)
            {
                return !LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0) ? 0 : 1;
            }
            int onLine = 0;
            if (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0))
            {
                onLine++;
            }
            else
            {
                iP1 = iP2;
            }
            return onLine + (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, 0.0) ? 1 : 0);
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
            int count = 0;
            double x1 = 0.0;
            double y1 = 0.0;
            double x2 = 0.0;
            double y2 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curve1.CenterPoint.XWhole, curve1.CenterPoint.YWhole, curve1.Radius, curveToExtend.CenterPoint.XWhole, curveToExtend.CenterPoint.YWhole, curveToExtend.Radius, ref x1, ref y1, ref x2, ref y2) == 0)
            {
                return count;
            }
            iP1 = new UnitPoint(x1, y1);
            iP2 = new UnitPoint(x2, y2);
            if (ArcHelper.IsPointOnCurve(curve1, iP1))
            {
                count++;
            }
            if (ArcHelper.IsPointOnCurve(curve1, iP2))
            {
                count++;
            }
            return count;
        }

        private static int IntersectWithEllipse(EllipseTool ellipse, IDrawObject drawObject, ref List<UnitPoint> unitPoints)
        {
            unitPoints = EllipseHelper.GetIntersectionPoint(ellipse, drawObject, bool0: true, bool1: false);
            return unitPoints.Count;
        }
    }
}
