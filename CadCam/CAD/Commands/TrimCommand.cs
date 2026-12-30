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

        internal List<IDrawObject> RemovalPreview { get; } = [];

        public override void Cancel()
        {
            ClearPreview();
        }

        public override void Complete()
        {
            ClearPreview();
        }

        private void ClearPreview()
        {
            RemovalPreview.Clear();
            CurrentCanvas?.DoInvalidate();
        }

        private void UpdatePreview(UnitPoint mousePoint)
        {
            RemovalPreview.Clear();
            MousePoint = mousePoint;
            IDrawObject? target = CurrentCanvas.DataModel.GetHitObjects(CurrentCanvas, mousePoint).FirstOrDefault();
            if (target != null)
            {
                CuttingObjects = GetObjectInLineCurveForm([.. CurrentCanvas.DataModel.DrawingObjects.Where(shape => shape != target)]);
                double hitWidth = CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth;
                switch (target)
                {
                    case LineTool { ObjectType: CommonEnums.EShape.Line } line:
                        List<LineParameter> lines = SplitLine(line);
                        if (lines.Count > 1 && lines.FirstOrDefault(part => LineHelper.IsPointInLine(part, mousePoint, hitWidth)) is { } linePart)
                        {
                            RemovalPreview.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, linePart));
                        }
                        break;
                    case Arc3Tool { ObjectType: CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 } arc3:
                        List<Arc3Parameter> arc3Parts = SplitArc3(arc3);
                        if (arc3Parts.Count > 1 && arc3Parts.FirstOrDefault(part => ArcHelper.IsPointOnArc(part.GetArcParameter(), mousePoint, hitWidth)) is { } arc3Part)
                        {
                            RemovalPreview.Add(ShapeFactory.CreateShape(arc3.ObjectType, arc3Part));
                        }
                        break;
                    case RectangleTool { ObjectType: CommonEnums.EShape.Rectangle }:
                    case EllipseTool { ObjectType: CommonEnums.EShape.Ellipse }:
                    case PolygonTool { ObjectType: CommonEnums.EShape.Polygon }:
                        TrimLinearContour(target.Clone(), previewOnly: true);
                        break;
                    case PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline:
                        TrimPolyLine((PolyLineTool)polyline.Clone(), previewOnly: true);
                        break;
                    case SplineTool { ObjectType: CommonEnums.EShape.Spline } spline:
                        TrimSpline((SplineTool)spline.Clone(), previewOnly: true);
                        break;
                    default:
                        List<ArcParameter> arcs = target switch
                        {
                            CircleTool { ObjectType: CommonEnums.EShape.Circle } circle => SplitCircle(circle),
                            ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => SplitArc(arc),
                            CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => SplitCurve(curve),
                            _ => []
                        };
                        if (arcs.Count > 1 && arcs.FirstOrDefault(part => ArcHelper.IsPointOnArc(part, mousePoint, hitWidth)) is { } arcPart)
                        {
                            RemovalPreview.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcPart));
                        }
                        break;
                }
            }
            foreach (IDrawObject piece in RemovalPreview)
            {
                piece.SetMouseHover(true);
            }
            CurrentCanvas.DoInvalidate();
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseMove)
            {
                UpdatePreview(mousePoint);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            ArgumentNullException.ThrowIfNull(hitList);
            if (CanExecute())
            {
                ClearPreview();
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

        private void TrimSpline(SplineTool splineTool, bool previewOnly = false)
        {
            List<UnitPoint> splinePoints = splineTool.SplineParam.SplinePoints;
            PolyLineTool polyLine = PolyLineTool.GetPolyLine([.. splinePoints]);
            List<IDrawObject> list = [polyLine];
            List<IDrawObject> drawObjects = CorrectContourCommand.CorrectShapesForCam(list);
            List<IDrawObject> otherDrawObjects = [.. GetObjectInLineCurveForm(drawObjects)];
            TrimPolyLineSegments(otherDrawObjects, polyLine, splineTool, previewOnly);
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
                    LineParameter otherShapeParam = new(otherLineParameters[0].StartPoint, otherLineParameters.Last().EndPoint);
                    LineTool thirdShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherShapeParam);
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
            List<Arc3Parameter> leadingParts = [.. list.Take(num)];
            List<Arc3Parameter> trailingParts = [.. list.Skip(num + 1)];
            if (leadingParts.Count == 0 && trailingParts.Count == 0)
            {
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(arc3Tool);
            List<IDrawObject> secondDrawObjects = [arc3Tool];
            List<IDrawObject> firstDrawObjects = [];
            double radius = list[0].Radius;
            UnitPoint centerPoint = list[0].CenterPoint;
            if (leadingParts.Count > 0)
            {
                if (leadingParts.Count == 1)
                {
                    Arc3Tool arc3Tool2 = (Arc3Tool)ShapeFactory.CreateShape(objectType, leadingParts[0]);
                    CurrentCanvas.DataModel.AddObject(arc3Tool2);
                    arc3Tool2.IsSelected = false;
                    firstDrawObjects.Add(arc3Tool2);
                }
                else
                {
                    Arc3Parameter shapeParam = new(arc3Tool.Arc3Param.Arc3Type, centerPoint, radius, leadingParts[0].StartAngle, leadingParts.Last().EndAngle, leadingParts[0].Direction);
                    Arc3Tool arc3Tool3 = (Arc3Tool)ShapeFactory.CreateShape(objectType, shapeParam);
                    CurrentCanvas.DataModel.AddObject(arc3Tool3);
                    arc3Tool3.IsSelected = false;
                    firstDrawObjects.Add(arc3Tool3);
                }
            }
            if (trailingParts.Count > 0)
            {
                if (trailingParts.Count == 1)
                {
                    Arc3Tool arc3Tool4 = (Arc3Tool)ShapeFactory.CreateShape(objectType, trailingParts[0]);
                    CurrentCanvas.DataModel.AddObject(arc3Tool4);
                    arc3Tool4.IsSelected = false;
                    firstDrawObjects.Add(arc3Tool4);
                }
                else
                {
                    Arc3Parameter otherShapeParam = new(arc3Tool.Arc3Param.Arc3Type, centerPoint, radius, trailingParts[0].StartAngle, trailingParts.Last().EndAngle, trailingParts[0].Direction);
                    Arc3Tool arc3Tool5 = (Arc3Tool)ShapeFactory.CreateShape(objectType, otherShapeParam);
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
                    ArcTool otherArcTool = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParam);
                    CurrentCanvas.DataModel.AddObject(otherArcTool);
                    otherArcTool.IsSelected = false;
                    firstDrawObjects.Add(otherArcTool);
                }
            }
            if (otherArcParameters.Count > 0)
            {
                if (otherArcParameters.Count == 1)
                {
                    ArcTool secondArcTool = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, otherArcParameters[0]);
                    CurrentCanvas.DataModel.AddObject(secondArcTool);
                    secondArcTool.IsSelected = false;
                    firstDrawObjects.Add(secondArcTool);
                }
                else
                {
                    ArcParameter otherShapeParam = new(centerPoint, radius, otherArcParameters[0].StartAngle, otherArcParameters.Last().EndAngle);
                    ArcTool thirdArcTool = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, otherShapeParam);
                    CurrentCanvas.DataModel.AddObject(thirdArcTool);
                    thirdArcTool.IsSelected = false;
                    firstDrawObjects.Add(thirdArcTool);
                }
            }
            RecordReplacement(firstDrawObjects, secondDrawObjects);
            CurrentCanvas.DoInvalidate();
        }

        private void TrimLinearContour(IDrawObject target, bool previewOnly = false)
        {
            List<IDrawObject> segments = GetObjectInLineCurveForm([target]);
            if (segments.Count < 2 || segments.Any(segment => segment is not LineTool))
            {
                return;
            }
            List<UnitPoint> points = [.. segments.Cast<LineTool>().Select(line => line.LineParam.StartPoint)];
            points.Add(points[0]);
            PolyLineTool polyline = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(points));
            TrimPolyLineSegments(segments, polyline, target, previewOnly);
        }

        private void TrimPolyLine(PolyLineTool polyLineTool, bool previewOnly = false)
        {
            List<IDrawObject> list = [polyLineTool];
            List<IDrawObject> drawObjects = list;
            List<IDrawObject> otherDrawObjects = [.. GetObjectInLineCurveForm(drawObjects)];
            TrimPolyLineSegments(otherDrawObjects, polyLineTool, polyLineTool, previewOnly);
        }

        private void TrimPolyLineSegments(List<IDrawObject> drawObjects, PolyLineTool polyLine, IDrawObject target, bool previewOnly = false)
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
            // Preserve the original pieces before the wraparound selection removes any.
            List<LineTool>? previewSegments = previewOnly ? [.. lines] : null;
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
            int previousCutIndex = num;
            for (int backIndex = num - 1; backIndex >= 0; backIndex--)
            {
                LineTool line = lines[backIndex];
                if (!line.LineParam.IsConnected(thirdLine.LineParam, CommonConstants.MeetTolerance))
                {
                    break;
                }
                if (polyLine.PolyLineParam.Points.Any(firstUnitPoint => IsSamePoint(firstUnitPoint, thirdLine.LineParam.StartPoint)))
                {
                    if (IsSamePoint(line.LineParam.StartPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(otherFirstUnitPoint => IsSamePoint(otherFirstUnitPoint, line.LineParam.StartPoint)))
                    {
                        thirdLine = line;
                        previousCutIndex = backIndex;
                        continue;
                    }
                    if (IsSamePoint(line.LineParam.EndPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(secondFirstUnitPoint => IsSamePoint(secondFirstUnitPoint, line.LineParam.EndPoint)))
                    {
                        thirdLine = line;
                        previousCutIndex = backIndex;
                        continue;
                    }
                }
                if (!polyLine.PolyLineParam.Points.Any(thirdFirstUnitPoint => IsSamePoint(thirdFirstUnitPoint, thirdLine.LineParam.EndPoint)))
                {
                    break;
                }
                if (IsSamePoint(line.LineParam.StartPoint, thirdLine.LineParam.EndPoint) && polyLine.PolyLineParam.Points.Any(lineStart => lineStart.IsEqual(line.LineParam.StartPoint)) && polyLine.PolyLineParam.Points.Any(lineEnd => lineEnd.IsEqual(line.LineParam.StartPoint)))
                {
                    thirdLine = line;
                    previousCutIndex = backIndex;
                    continue;
                }
                if (!IsSamePoint(line.LineParam.EndPoint, thirdLine.LineParam.EndPoint) || !polyLine.PolyLineParam.Points.Any(fourthFirstUnitPoint => IsSamePoint(fourthFirstUnitPoint, line.LineParam.EndPoint)))
                {
                    break;
                }
                thirdLine = line;
                previousCutIndex = backIndex;
            }
            if (previousCutIndex == 0)
            {
                for (int afterIndex = lines.Count - 1; afterIndex > previousCutIndex; afterIndex--)
                {
                    LineTool secondLine = lines[afterIndex];
                    if (!secondLine.LineParam.IsConnected(thirdLine.LineParam, CommonConstants.MeetTolerance))
                    {
                        break;
                    }
                    if (polyLine.PolyLineParam.Points.Any(fifthFirstUnitPoint => IsSamePoint(fifthFirstUnitPoint, thirdLine.LineParam.StartPoint)))
                    {
                        if (IsSamePoint(secondLine.LineParam.StartPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(sixthFirstUnitPoint => IsSamePoint(sixthFirstUnitPoint, secondLine.LineParam.StartPoint)))
                        {
                            thirdLine = lines[afterIndex];
                            lines.RemoveAt(afterIndex);
                            continue;
                        }
                        if (IsSamePoint(secondLine.LineParam.EndPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(seventhFirstUnitPoint => IsSamePoint(seventhFirstUnitPoint, secondLine.LineParam.EndPoint)))
                        {
                            thirdLine = lines[afterIndex];
                            lines.RemoveAt(afterIndex);
                            continue;
                        }
                    }
                    if (!polyLine.PolyLineParam.Points.Any(eighthFirstUnitPoint => IsSamePoint(eighthFirstUnitPoint, thirdLine.LineParam.EndPoint)))
                    {
                        break;
                    }
                    if (IsSamePoint(secondLine.LineParam.StartPoint, thirdLine.LineParam.EndPoint) && polyLine.PolyLineParam.Points.Any(ninthFirstUnitPoint => IsSamePoint(ninthFirstUnitPoint, secondLine.LineParam.StartPoint)))
                    {
                        thirdLine = lines[afterIndex];
                        lines.RemoveAt(afterIndex);
                        continue;
                    }
                    if (!IsSamePoint(secondLine.LineParam.EndPoint, thirdLine.LineParam.EndPoint) || !polyLine.PolyLineParam.Points.Any(tenthFirstUnitPoint => IsSamePoint(tenthFirstUnitPoint, secondLine.LineParam.EndPoint)))
                    {
                        break;
                    }
                    thirdLine = lines[afterIndex];
                    lines.RemoveAt(afterIndex);
                }
            }
            if (num > lines.Count - 1)
            {
                return;
            }
            int nextCutIndex = num;
            thirdLine = lines[num];
            for (int forwardIndex = num + 1; forwardIndex < lines.Count; forwardIndex++)
            {
                LineTool fifthLine = lines[forwardIndex];
                if (!fifthLine.LineParam.IsConnected(thirdLine.LineParam, CommonConstants.MeetTolerance))
                {
                    break;
                }
                if (polyLine.PolyLineParam.Points.Any(eleventhFirstUnitPoint => IsSamePoint(eleventhFirstUnitPoint, thirdLine.LineParam.StartPoint)))
                {
                    if (IsSamePoint(fifthLine.LineParam.StartPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(twelfthFirstUnitPoint => IsSamePoint(twelfthFirstUnitPoint, fifthLine.LineParam.StartPoint)))
                    {
                        thirdLine = fifthLine;
                        nextCutIndex = forwardIndex;
                        continue;
                    }
                    if (IsSamePoint(fifthLine.LineParam.EndPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint14 => IsSamePoint(firstUnitPoint14, fifthLine.LineParam.EndPoint)))
                    {
                        thirdLine = fifthLine;
                        nextCutIndex = forwardIndex;
                        continue;
                    }
                }
                if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint15 => IsSamePoint(firstUnitPoint15, thirdLine.LineParam.EndPoint)))
                {
                    break;
                }
                if (IsSamePoint(fifthLine.LineParam.StartPoint, thirdLine.LineParam.EndPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint16 => IsSamePoint(firstUnitPoint16, fifthLine.LineParam.StartPoint)))
                {
                    thirdLine = fifthLine;
                    nextCutIndex = forwardIndex;
                    continue;
                }
                if (!IsSamePoint(fifthLine.LineParam.EndPoint, thirdLine.LineParam.EndPoint) || !polyLine.PolyLineParam.Points.Any(firstUnitPoint17 => IsSamePoint(firstUnitPoint17, fifthLine.LineParam.EndPoint)))
                {
                    break;
                }
                thirdLine = fifthLine;
                nextCutIndex = forwardIndex;
            }
            if (nextCutIndex == lines.Count - 1)
            {
                int headIndex;
                for (headIndex = 0; headIndex < previousCutIndex; headIndex++)
                {
                    LineTool sixthLine = lines[headIndex];
                    if (!sixthLine.LineParam.IsConnected(thirdLine.LineParam, CommonConstants.MeetTolerance))
                    {
                        break;
                    }
                    if (polyLine.PolyLineParam.Points.Any(firstUnitPoint18 => IsSamePoint(firstUnitPoint18, thirdLine.LineParam.StartPoint)))
                    {
                        if (IsSamePoint(sixthLine.LineParam.StartPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint19 => IsSamePoint(firstUnitPoint19, sixthLine.LineParam.StartPoint)))
                        {
                            thirdLine = lines[headIndex];
                            lines.RemoveAt(headIndex);
                            if (previousCutIndex > headIndex)
                            {
                                previousCutIndex--;
                            }
                            headIndex--;
                            continue;
                        }
                        if (IsSamePoint(sixthLine.LineParam.EndPoint, thirdLine.LineParam.StartPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint20 => IsSamePoint(firstUnitPoint20, sixthLine.LineParam.EndPoint)))
                        {
                            thirdLine = lines[headIndex];
                            lines.RemoveAt(headIndex);
                            if (previousCutIndex > headIndex)
                            {
                                previousCutIndex--;
                            }
                            headIndex--;
                            continue;
                        }
                    }
                    if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint21 => IsSamePoint(firstUnitPoint21, thirdLine.LineParam.EndPoint)))
                    {
                        break;
                    }
                    if (IsSamePoint(sixthLine.LineParam.StartPoint, thirdLine.LineParam.EndPoint) && polyLine.PolyLineParam.Points.Any(firstUnitPoint22 => IsSamePoint(firstUnitPoint22, sixthLine.LineParam.StartPoint)))
                    {
                        thirdLine = lines[headIndex];
                        lines.RemoveAt(headIndex);
                        if (previousCutIndex > headIndex)
                        {
                            previousCutIndex--;
                        }
                        headIndex--;
                        continue;
                    }
                    if (!IsSamePoint(sixthLine.LineParam.EndPoint, thirdLine.LineParam.EndPoint) || !polyLine.PolyLineParam.Points.Any(firstUnitPoint23 => IsSamePoint(firstUnitPoint23, sixthLine.LineParam.EndPoint)))
                    {
                        break;
                    }
                    thirdLine = lines[headIndex];
                    lines.RemoveAt(headIndex);
                    if (previousCutIndex > headIndex)
                    {
                        previousCutIndex--;
                    }
                    headIndex--;
                }
                nextCutIndex = lines.Count - 1;
            }
            List<UnitPoint> unitPoints = [];
            for (int tailIndex = 0; tailIndex < previousCutIndex; tailIndex++)
            {
                LineTool fourthLine = lines[tailIndex];
                unitPoints.Add(fourthLine.LineParam.StartPoint);
                if (tailIndex == previousCutIndex - 1)
                {
                    unitPoints.Add(fourthLine.LineParam.EndPoint);
                }
            }
            int otherIndex;
            for (otherIndex = 1; otherIndex < unitPoints.Count - 1; otherIndex++)
            {
                if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint24 => IsSamePoint(firstUnitPoint24, unitPoints[otherIndex])))
                {
                    unitPoints.RemoveAt(otherIndex);
                    otherIndex--;
                }
            }
            List<UnitPoint> otherUnitPoints = [];
            for (int restIndex = nextCutIndex + 1; restIndex < lines.Count; restIndex++)
            {
                LineTool otherLineTool = lines[restIndex];
                otherUnitPoints.Add(otherLineTool.LineParam.StartPoint);
                if (restIndex == lines.Count - 1)
                {
                    otherUnitPoints.Add(otherLineTool.LineParam.EndPoint);
                }
            }
            int secondIndex;
            for (secondIndex = 1; secondIndex < otherUnitPoints.Count - 1; secondIndex++)
            {
                if (!polyLine.PolyLineParam.Points.Any(firstUnitPoint25 => IsSamePoint(firstUnitPoint25, otherUnitPoints[secondIndex])))
                {
                    otherUnitPoints.RemoveAt(secondIndex);
                    secondIndex--;
                }
            }
            if (unitPoints.Count != 0 || otherUnitPoints.Count != 0)
            {
                if (previewSegments != null)
                {
                    // Use the exact same cut indices as the edit, without touching the model.
                    IEnumerable<LineTool> kept = lines.Take(previousCutIndex).Concat(lines.Skip(nextCutIndex + 1));
                    RemovalPreview.AddRange(previewSegments.Except(kept));
                }
                else
                {
                    ReplaceWithPolyLines([unitPoints, otherUnitPoints], target);
                }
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
                _ = unitPoints.RemoveAll(otherPoints => otherPoints.Count == 0);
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
                        PolyLineParameter otherShapeParam = new(points);
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, otherShapeParam);
                        CurrentCanvas.DataModel.AddObject(drawObject);
                        drawObject.IsSelected = false;
                        drawObjects.Add(drawObject);
                    }
                }
            }
            RecordReplacement(drawObjects, list);
            CurrentCanvas.DoInvalidate();
        }

        internal static List<IDrawObject> GetObjectInLineCurveForm(IEnumerable<IDrawObject> items)
        {
            IEnumerable<IShapeParameter> lineCurvesLightWeightWithoutOrder = CloseShapeTool.GetLineCurvesLightWeightWithoutOrder(items.ToList().GetFilterCloseShapeIDrawObjects());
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
            List<Arc3Parameter> splitArcs = [];
            CommonEnums.EArc3Type arc3Type = arc3Tool.Arc3Param.Arc3Type;
            for (int i = 0; i < list.Count; i++)
            {
                ArcParameter param = list[i];
                Arc3Parameter item = ArcHelper.ConvertArcParamToArc3Param(arc3Type, param);
                splitArcs.Add(item);
            }
            return splitArcs;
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
            List<double> intersectionAngles = [.. list.Select(unitPoint => LineHelper.LineAngle(selectedCurveParam.CenterPoint, unitPoint))];
            if (intersectionAngles.Count == 0)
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
            double startAngle = arcParameter.StartAngle.Round(2);
            double endAngle = arcParameter.EndAngle.Round(2);
            for (int index = 0; index < intersectionAngles.Count; index++)
            {
                double currentAngle = intersectionAngles[index].Round(2);
                if (currentAngle < startAngle && currentAngle + 360.0 <= endAngle)
                {
                    intersectionAngles[index] += 360.0;
                }
            }
            List<double> sortedAngles = [.. intersectionAngles.OrderBy(angle => angle)];
            double minArcLength = 0.019;
            if (sortedAngles[0].Round(2) == arcParameter.StartAngle.Round(2))
            {
                double firstAngle = sortedAngles[0];
                if (firstAngle > arcParameter.StartAngle)
                {
                    double arcLenght = ArcHelper.GetArcLenght(new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartAngle, firstAngle));
                    if (arcLenght.RoundToThreePrecision() > minArcLength)
                    {
                        sortedAngles.Insert(0, arcParameter.StartAngle);
                    }
                    else
                    {
                        sortedAngles[0] = arcParameter.StartAngle;
                    }
                }
            }
            else
            {
                sortedAngles.Insert(0, arcParameter.StartAngle);
            }
            if (sortedAngles.Last().Round(2) == arcParameter.EndAngle.Round(2))
            {
                double lastAngle = sortedAngles.Last();
                if (lastAngle < arcParameter.EndAngle)
                {
                    double otherArcLenght = ArcHelper.GetArcLenght(new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, lastAngle, arcParameter.EndAngle));
                    if (otherArcLenght.RoundToThreePrecision() > minArcLength)
                    {
                        sortedAngles.Add(arcParameter.EndAngle);
                    }
                    else
                    {
                        sortedAngles[^1] = arcParameter.EndAngle;
                    }
                }
            }
            else
            {
                sortedAngles.Add(arcParameter.EndAngle);
            }
            for (int angleIndex = 0; angleIndex < sortedAngles.Count - 1; angleIndex++)
            {
                double sAngle = sortedAngles[angleIndex];
                double eAngle = sortedAngles[angleIndex + 1];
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
            List<double> otherSource = [.. source.OrderBy(angle => angle)];
            otherSource = [.. otherSource.Distinct()];
            double sAngle;
            double eAngle;
            for (int index = 0; index < otherSource.Count - 1; index++)
            {
                sAngle = otherSource[index];
                eAngle = otherSource[index + 1];
                if (sAngle % 360.0 != eAngle % 360.0)
                {
                    arcParameters.Add(new ArcParameter(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, sAngle, eAngle));
                }
            }
            sAngle = otherSource.Last();
            eAngle = otherSource.First();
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
