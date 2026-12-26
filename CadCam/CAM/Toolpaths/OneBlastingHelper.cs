using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal static class OneBlastingHelper
    {
        internal static void BuildOneBlastingContour(CloseShapeTool contour, CloseShapeTool bevelContour, BevelCuttingType bevelCuttingType)
        {
            if (contour == null || bevelContour == null || bevelCuttingType == BevelCuttingType.Side || bevelContour.CloseShapeParam.DrawingObjects.Count == 0 || bevelContour.CloseShapeParam.DrawingObjects.Count == 1)
            {
                return;
            }
            List<IDrawObject>? merged = bevelContour.CloseShapeParam.DrawingObjects.CloneWithSameId();
            ShapeHelper.ConvertArcToCurve(merged, keepIds: true);
            bool isOuterShape;
            CommonEnums.EArc3PDirection direction = (!(isOuterShape = contour.IsOuterShape)) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            List<IDrawObject> contourEdges = [];
            if (LoopHelper.HasLoops(contour))
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(contour, includeBevels: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, direction, keepIds: true);
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                _ = LoopHelper.DeleteLoopsAutomatic(closeShapeTool);
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                contourEdges = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            else
            {
                contourEdges = contour.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            contourEdges = ShapeHelper.ArrangeShapesInContinuousOrder(contourEdges, direction, keepIds: true);
            for (int i = 0; i < merged.Count; i++)
            {
                IDrawObject secondDrawObject = merged[i];
                if (secondDrawObject != null)
                {
                    IDrawObject? drawObject = contourEdges.FirstOrDefault(otherDrawObject => otherDrawObject.Id == secondDrawObject.Id);
                    if (drawObject != null)
                    {
                        ShapeHelper.OrderShape(drawObject, secondDrawObject);
                    }
                }
            }
            merged = MergeBevelAndContour(bevelCuttingType, merged, contourEdges);
            if (ConnectMergedContour(isOuterShape, contourEdges, merged, bevelCuttingType))
            {
                if (merged != null && merged.Count > 0)
                {
                    ShapeHelper.ConvertCurveToArc(merged, keepIds: true);
                }
                bevelContour.CloseShapeParam.DrawingObjects.Clear();
                bevelContour.CloseShapeParam.DrawingObjects.AddRange(merged ?? throw new UnreachableException("merged has no value."));
            }
        }

        private static bool ConnectMergedContour(bool isOuterShape, List<IDrawObject>? contourEdges, List<IDrawObject>? merged, BevelCuttingType bevelCuttingType)
        {
            if (contourEdges != null && merged != null && bevelCuttingType != BevelCuttingType.Side)
            {
                for (int i = 0; i < merged.Count; i++)
                {
                    IDrawObject drawObject = merged[i];
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape && drawObject.ShapeParam.IsGeneratedObject())
                    {
                        merged.RemoveAt(i);
                        i--;
                    }
                }
                if (GeneratedCurveAddRemoveHelper.ShouldRemoveTransitionsForBevel(bevelCuttingType, isOuterShape))
                {
                    GeneratedCurveAddRemoveHelper.RemoveGeneratedObjects(contourEdges);
                }
                for (int j = 0; j < merged.Count; j++)
                {
                    int num = j;
                    IDrawObject firstDrawObject = merged[num];
                    if (firstDrawObject == null)
                    {
                        continue;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(num, merged.Count);
                    if (nextIndex < 0)
                    {
                        continue;
                    }
                    IDrawObject secondDrawObject = merged[nextIndex];
                    if (secondDrawObject != null && (firstDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape || secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape) && (secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape || firstDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape) && !ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject))
                    {
                        CollisionStatus collisionStatus = CheckNeighbourIntersection(firstDrawObject, secondDrawObject);
                        IDrawObject? otherFirstDrawObject = contourEdges.FirstOrDefault(otherDrawObject => otherDrawObject.Id == firstDrawObject.Id || otherDrawObject.FamilyId == firstDrawObject.FamilyId);
                        IDrawObject? otherSecondDrawObject = contourEdges.FirstOrDefault(otherDrawObject => otherDrawObject.Id == secondDrawObject.Id || otherDrawObject.FamilyId == secondDrawObject.FamilyId);
                        if (otherFirstDrawObject != null && otherSecondDrawObject != null && (ShapeHelper.IsBetweenNeighbours(otherFirstDrawObject, otherSecondDrawObject, contourEdges) || collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection))
                        {
                            List<IDrawObject> neighbours = [otherFirstDrawObject, otherSecondDrawObject];
                            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(neighbours);
                            _ = JoinAtIntersection(direction, firstDrawObject, secondDrawObject);
                        }
                    }
                }
                CloseGaps(merged);
                if (ApplicationInfo.ApplicationMode != CommonEnums.EApplicationMode.PipeCam)
                {
                    ResolveOverlaps(ref merged);
                }
                _ = merged.RemoveAll(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape);
                return true;
            }
            return false;
        }

        private static CommonEnums.PointUpdateStrategy ChooseEndpointsToUpdate(IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint corner, CommonEnums.EArc3PDirection turn)
        {
            IDrawObject first = firstDrawObject.Clone();
            IDrawObject second = secondDrawObject.Clone();
            ShapeHelper.SetShapeEndPoint(first, corner, setStart: false);
            ShapeHelper.SetShapeEndPoint(second, corner, setStart: true);
            List<IDrawObject> pair = [first, second];
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(pair);
            if (direction == turn)
            {
                return CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint;
            }
            first = firstDrawObject.Clone();
            second = secondDrawObject.Clone();
            ShapeHelper.SetShapeEndPoint(first, corner, setStart: true);
            ShapeHelper.SetShapeEndPoint(second, corner, setStart: false);
            List<IDrawObject> reversedPair = [first, second];
            direction = ShapeHelper.GetDirection(reversedPair);
            return direction == turn
                ? CommonEnums.PointUpdateStrategy.UpdateStartPointAndEndPoint
                : CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint;
        }

        private static bool JoinAtIntersection(CommonEnums.EArc3PDirection direction, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool firstLineShape = (LineTool)firstDrawObject;
                    LineTool secondLine = (LineTool)secondDrawObject;
                    return JoinLines(firstLineShape, secondLine, direction);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool line = (LineTool)firstDrawObject;
                    CurveTool curveShape = (CurveTool)secondDrawObject;
                    return JoinLineToCurve(line, curveShape);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    CurveTool curve = (CurveTool)firstDrawObject;
                    LineTool otherLine = (LineTool)secondDrawObject;
                    return JoinCurveToLine(curve, otherLine);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool firstCurve = (CurveTool)firstDrawObject;
                    CurveTool secondCurve = (CurveTool)secondDrawObject;
                    return JoinCurves(firstCurve, secondCurve);
                }
                return false;
            }
            return false;
        }

        private static bool JoinLines(LineTool firstLine, LineTool secondLine, CommonEnums.EArc3PDirection direction)
        {
            double angle = LineHelper.AngleBetweenTwoLines(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            if ((angle % 180.0).EqualsInPrecision4(0.0))
            {
                return false;
            }
            UnitPoint corner = LineHelper.LinesIntersectPoint(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
            if (corner == UnitPoint.Empty)
            {
                return false;
            }
            if (ChooseEndpointsToUpdate(firstLine.Clone(), secondLine.Clone(), corner, direction) == CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint)
            {
                firstLine.LineParam.EndPoint = corner;
                secondLine.LineParam.StartPoint = corner;
            }
            else
            {
                firstLine.LineParam.StartPoint = corner;
                secondLine.LineParam.EndPoint = corner;
            }
            return true;
        }

        private static bool JoinLineToCurve(LineTool line, CurveTool curve)
        {
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            if (IntersectionHelper.CurveLineIntersection(curve, line, ref intersection, ref secondUnitPoint, nearLineEnd: true) != 0 && !(intersection == UnitPoint.Empty))
            {
                UnitPoint unitPoint = intersection;
                line.LineParam.EndPoint = unitPoint;
                curve.CurveParam.StartPoint = unitPoint;
                return true;
            }
            return false;
        }

        private static bool JoinCurveToLine(CurveTool curve, LineTool line)
        {
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            if (IntersectionHelper.CurveLineIntersection(curve, line, ref intersection, ref secondUnitPoint, nearLineEnd: false) != 0 && !(intersection == UnitPoint.Empty))
            {
                UnitPoint unitPoint = intersection;
                curve.CurveParam.EndPoint = unitPoint;
                line.LineParam.StartPoint = unitPoint;
                return true;
            }
            return false;
        }

        private static bool JoinCurves(CurveTool firstCurve, CurveTool secondCurve)
        {
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(firstCurve, secondCurve, ref intersection, ref secondUnitPoint) != 0 && !(intersection == UnitPoint.Empty))
            {
                UnitPoint unitPoint = intersection;
                if (ShapeHelper.IsObjectsConnected(firstCurve, secondCurve))
                {
                    double distanceTolerance = 0.01;
                    UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(firstCurve, secondCurve, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint != UnitPoint.Empty)
                    {
                        if (intersection.EqualsInPrecision(connectionPoint, distanceTolerance) && !secondUnitPoint.EqualsInPrecision(connectionPoint, distanceTolerance))
                        {
                            unitPoint = secondUnitPoint;
                        }
                        else if (secondUnitPoint.EqualsInPrecision(connectionPoint, distanceTolerance) && !intersection.EqualsInPrecision(connectionPoint, distanceTolerance))
                        {
                            unitPoint = intersection;
                        }
                    }
                    else
                    {
                        unitPoint = IntersectionHelper.ChooseCurveCurveIntersection(firstCurve, secondCurve, intersection, secondUnitPoint);
                    }
                }
                else
                {
                    unitPoint = IntersectionHelper.ChooseCurveCurveIntersection(firstCurve, secondCurve, intersection, secondUnitPoint);
                }
                if (unitPoint == UnitPoint.Empty)
                {
                    return false;
                }
                firstCurve.CurveParam.EndPoint = unitPoint;
                secondCurve.CurveParam.StartPoint = unitPoint;
                return true;
            }
            return false;
        }

        private static CollisionStatus CheckNeighbourIntersection(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus status = collisionStatus;
            IDrawObject first = firstDrawObject.Clone();
            IDrawObject second = secondDrawObject.Clone();
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && second.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool? lineTool = first as LineTool;
                LineTool? line = second as LineTool;
                UnitPoint unitPoint = LineHelper.LinesIntersectPoint((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint, (line ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.StartPoint, line.LineParam.EndPoint, isFirstSegmentOnly: false, isSecondSegmentOnly: false);
                if (unitPoint == UnitPoint.Empty)
                {
                    return status;
                }
                status.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            else if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && second.ObjectType == CommonEnums.EShape.Curve)
            {
                LineTool? firstLineShape = first as LineTool;
                CurveTool curveShape = (CurveTool)second;
                UnitPoint intersection = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveShape, firstLineShape, ref intersection, ref secondUnitPoint, nearLineEnd: true) == 0 || intersection == UnitPoint.Empty)
                {
                    return status;
                }
                status.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && second.ObjectType == CommonEnums.EShape.Line)
            {
                CurveTool? curve = first as CurveTool;
                LineTool? otherLine = second as LineTool;
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint otherSecondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curve, otherLine, ref firstUnitPoint, ref otherSecondUnitPoint, nearLineEnd: false) == 0 || firstUnitPoint == UnitPoint.Empty)
                {
                    return status;
                }
                status.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && second.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool? firstCurve = first as CurveTool;
                CurveTool secondCurve = (CurveTool)second;
                UnitPoint otherFirstUnitPoint = UnitPoint.Empty;
                UnitPoint thirdSecondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(firstCurve, secondCurve, ref otherFirstUnitPoint, ref thirdSecondUnitPoint) == 0 || otherFirstUnitPoint == UnitPoint.Empty)
                {
                    return status;
                }
                status.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return status;
        }

        private static List<IDrawObject>? MergeBevelAndContour(BevelCuttingType bevelCuttingType, List<IDrawObject> contourEdges, List<IDrawObject> bevelEdges)
        {
            if (contourEdges.IsNullOrEmpty())
            {
                return null;
            }
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in bevelEdges)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
                else
                {
                    item.ShapeParam.Bevel.IsTemp = true;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            item.ShapeParam.Bevel.TopAngle = 0.0;
                            item.ShapeParam.Bevel.TopHeight = 0.0;
                            break;
                        case BevelCuttingType.Bottom:
                            item.ShapeParam.Bevel.BottomAngle = 0.0;
                            item.ShapeParam.Bevel.BottomHeight = 0.0;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                item.OperationMode = new OperationInfo(CommonEnums.EOperationMode.OpenShape);
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(contourEdges);
            if (!loops.IsNullOrEmpty())
            {
                _ = contourEdges.RemoveAll(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            }
            for (int i = 0; i < bevelEdges.Count; i++)
            {
                IDrawObject edge = bevelEdges[i];
                Tuple<int, IDrawObject>? tuple = ShapeHelper.FindWithIndex(edge, contourEdges, IsSameFamily);
                if (tuple != null)
                {
                    bevelEdges[i] = tuple.Item2;
                    contourEdges.RemoveAt(tuple.Item1);
                }
            }
            for (int i = 0; i < bevelEdges.Count; i++)
            {
                IDrawObject drawObject = bevelEdges[i];
                if (drawObject != null && drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp && drawObject.ShapeParam.IsGeneratedObject())
                {
                    bevelEdges.RemoveAt(i);
                    i--;
                }
            }
            IEnumerable<IDrawObject> generated = contourEdges.Where(otherDrawObject => otherDrawObject.ShapeParam.IsGeneratedObject());
            if (!generated.IsNullOrEmpty())
            {
                foreach (IDrawObject generatedEdge in generated)
                {
                    if (generatedEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        continue;
                    }
                    List<int> indices = ShapeHelper.GetConnectedShapeIndices(generatedEdge, bevelEdges);
                    if (indices.IsNullOrEmpty())
                    {
                        continue;
                    }
                    int neighbour = indices.First();
                    IDrawObject neighbourEdge = bevelEdges[neighbour];
                    if (neighbourEdge != null)
                    {
                        int insertAt = -1;
                        insertAt = (!ShapeHelper.IsObjectsConnected(neighbourEdge, generatedEdge, fromStart: true)) ? ShapeHelper.GetNextIndex(neighbour, bevelEdges.Count) : neighbour;
                        if (insertAt >= 0)
                        {
                            bevelEdges.Insert(insertAt, generatedEdge);
                        }
                    }
                }
            }
            if (!loops.IsNullOrEmpty())
            {
                foreach (List<IDrawObject> loop in loops)
                {
                    IDrawObject loopStart = loop.First();
                    IDrawObject loopEnd = loop.Last();
                    List<int> connectedShapeIndices = ShapeHelper.GetConnectedShapeIndices(loopStart, bevelEdges);
                    if (connectedShapeIndices.IsNullOrEmpty())
                    {
                        connectedShapeIndices = ShapeHelper.GetConnectedShapeIndices(loopEnd, bevelEdges);
                        if (!connectedShapeIndices.IsNullOrEmpty())
                        {
                            bevelEdges.InsertRange(connectedShapeIndices.First(), loop);
                        }
                        continue;
                    }
                    int last = connectedShapeIndices.First();
                    int nextIndex = ShapeHelper.GetNextIndex(last, bevelEdges.Count);
                    if (nextIndex >= 0)
                    {
                        bevelEdges.InsertRange(nextIndex, loop);
                    }
                }
            }
            return bevelEdges;
        }

        private static bool IsSameFamily(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            return firstDrawObject.Id == secondDrawObject.Id || firstDrawObject.FamilyId == secondDrawObject.FamilyId;
        }

        private static void CloseGaps(List<IDrawObject> drawObjects)
        {
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(drawObject, drawObjects, skipLoops: false);
                if (drawObject == null || nextNonLoopShape == null || ShapeHelper.IsObjectsConnected(drawObject, nextNonLoopShape))
                {
                    continue;
                }
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                UnitPoint startPoint = ShapeHelper.GetStartPoint(nextNonLoopShape);
                if (IntersectionHelper.ContainsPointOnEdge(nextNonLoopShape, endPoint))
                {
                    if (nextNonLoopShape.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                    {
                        ShapeHelper.SetShapeEndPoint(nextNonLoopShape, endPoint, setStart: true);
                    }
                }
                else if (IntersectionHelper.ContainsPointOnEdge(drawObject, startPoint))
                {
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                    {
                        ShapeHelper.SetShapeEndPoint(drawObject, startPoint, setStart: false);
                    }
                }
                else
                {
                    LineTool line = LineTool.GetLine(new LineParameter(endPoint, startPoint));
                    line.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
                    int index = drawObjects.IndexOf(nextNonLoopShape);
                    drawObjects.Insert(index, line);
                }
            }
        }

        private static void ResolveOverlaps(ref List<IDrawObject> drawObjects)
        {
            bool changed = false;
            for (int i = 0; i < drawObjects.Count - 1; i++)
            {
                LineTool? firstLineShape = null;
                CurveTool? curveShape = null;
                IDrawObject drawObject = drawObjects[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        curveShape = curve;
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                        firstLineShape = (LineTool)drawObject;
                        break;
                    default:
                        break;
                }
                int num = (i + 1) % drawObjects.Count;
                for (int j = num; j < drawObjects.Count; j++)
                {
                    IDrawObject otherDrawObject = drawObjects[j];
                    changed = false;
                    UnitPoint intersection = UnitPoint.Empty;
                    UnitPoint unitPoint = UnitPoint.Empty;
                    HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
                    if (drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(firstLineShape, otherDrawObject, ref intersection, ref unitPoint, CommonConstants.ResolveTolerance);
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveShape, otherDrawObject, ref intersection, ref unitPoint, CommonConstants.ResolveTolerance);
                    }
                    switch (resolveIntersectionStatus)
                    {
                        case HitUtil.ResolveIntersectionStatus.ShapeClosed:
                            return;
                        case HitUtil.ResolveIntersectionStatus.NonIntersecting:
                        default:
                            continue;
                        case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
                            drawObjects.RemoveAt(i);
                            changed = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            drawObjects.RemoveAt(j);
                            changed = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (ShapeHelper.IsInnerPathShorter(drawObjects, i, j))
                            {
                                ShapeHelper.SetShapeEndPoint(drawObject, intersection, setStart: false);
                                ShapeHelper.SetShapeEndPoint(otherDrawObject, intersection, setStart: true);
                                for (int k = i + 1; k < j; k++)
                                {
                                    drawObjects.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                ShapeHelper.SetShapeEndPoint(drawObject, intersection, setStart: true);
                                ShapeHelper.SetShapeEndPoint(otherDrawObject, intersection, setStart: false);
                                if (i == 0 && j == drawObjects.Count - 1)
                                {
                                    break;
                                }
                                ShapeHelper.KeepShapesBetween(drawObjects, i, j);
                            }
                            changed = true;
                            break;
                    }
                    break;
                }
                if (changed)
                {
                    i = -1;
                }
            }
        }

        internal static void JoinSeparatedLines(List<IDrawObject> edges, List<IDrawObject> referenceEdges)
        {
            if (edges == null || referenceEdges == null)
            {
                return;
            }
            for (int i = 0; i < edges.Count; i++)
            {
                IDrawObject firstDrawObject = edges[i];
                if (firstDrawObject.ObjectType != CommonEnums.EShape.Line)
                {
                    continue;
                }
                int nextIndex = ShapeHelper.GetNextIndex(i, edges.Count);
                IDrawObject secondDrawObject = edges[nextIndex];
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    IDrawObject? drawObject = referenceEdges.FirstOrDefault(otherDrawObject => otherDrawObject.Id == firstDrawObject.Id || otherDrawObject.FamilyId == firstDrawObject.FamilyId);
                    IDrawObject? otherSecondDrawObject = referenceEdges.FirstOrDefault(otherDrawObject => otherDrawObject.Id == secondDrawObject.Id || otherDrawObject.FamilyId == secondDrawObject.FamilyId);
                    if (drawObject != null && otherSecondDrawObject != null && ShapeHelper.IsBetweenNeighbours(drawObject, otherSecondDrawObject, referenceEdges) && !ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject))
                    {
                        List<IDrawObject> pair = [drawObject, otherSecondDrawObject];
                        CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(pair);
                        _ = JoinLines((LineTool)firstDrawObject, (LineTool)secondDrawObject, direction);
                    }
                }
            }
        }

        internal static IDrawObject ExtendToNeighbourLines(IDrawObject shape, List<IDrawObject> referenceEdges)
        {
            if (shape.ObjectType == CommonEnums.EShape.Line)
            {
                IDrawObject? original = referenceEdges.FirstOrDefault(drawObject => drawObject.Id == shape.Id || drawObject.FamilyId == shape.FamilyId);
                if (original != null && original.ObjectType == CommonEnums.EShape.Line)
                {
                    IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(original, referenceEdges);
                    IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(original, referenceEdges);
                    LineTool extended = (LineTool)ShapeHelper.CloneDrawingObjectWithSameId(shape);
                    bool extendedStart = ExtendToNeighbourLine(extended, original, previousNonLoopShape, atStart: true);
                    bool extendedEnd = ExtendToNeighbourLine(extended, original, nextNonLoopShape, atStart: false);
                    return !extendedStart && !extendedEnd ? shape : extended;
                }
                return shape;
            }
            return shape;
        }

        private static bool ExtendToNeighbourLine(LineTool line, IDrawObject original, IDrawObject? neighbour, bool atStart)
        {
            if (neighbour != null && neighbour.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool? neighbourLine = ShapeHelper.CloneDrawingObjectWithSameId(neighbour) as LineTool;
                ShapeHelper.OrderShape(original, line);
                UnitPoint corner = LineHelper.LinesIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, (neighbourLine ?? throw new UnreachableException("neighbourLine has no value.")).LineParam.StartPoint, neighbourLine.LineParam.EndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: false);
                if (corner == UnitPoint.Empty)
                {
                    return false;
                }
                if (!IntersectionHelper.ContainsPointOnEdge(neighbourLine, corner))
                {
                    return false;
                }
                if (atStart)
                {
                    line.LineParam.StartPoint = corner;
                }
                else
                {
                    line.LineParam.EndPoint = corner;
                }
                return true;
            }
            return false;
        }

    }
}
