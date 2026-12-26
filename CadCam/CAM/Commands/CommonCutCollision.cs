using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAM.Commands
{
    /// <summary>How two part outlines touch, shared by the free and the rectangular common cut commands.</summary>
    internal static class CommonCutCollision
    {
        public static bool TrySplitSharedEdges(List<ShapesMatrixEntry> entries, CloseShapeTool shape, HashSet<string> intersectedIds, HashSet<string> commonIds, out List<string> sameLineIds, bool keepEdges, bool markSingle)
        {
            sameLineIds = [];
            RectangleF rectangleF = shape.BoundingBox;
            rectangleF.Inflate(1.0, 1.0);
            ShapesMatrixEntry[] candidates = [.. entries.Where(entry => entry.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF))];
            foreach (ShapesMatrixEntry item in candidates)
            {
                CloseShapeTool associatedCloseShape = item.AssociatedCloseShape;
                List<string> sameSegmentIds = [];
                Dictionary<string, List<string>> lookup = [];
                ManualNestingCollisionResult manualNestingCollisionResult = Collide(associatedCloseShape, shape, sameSegmentIds, lookup);
                if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    return false;
                }
            }
            foreach (ShapesMatrixEntry shapesMatrixEntry in candidates)
            {
                CloseShapeTool otherAssociatedCloseShape = shapesMatrixEntry.AssociatedCloseShape;
                List<string> otherSameSegmentIds = [];
                Dictionary<string, List<string>> overlapIds = [];
                ManualNestingCollisionResult otherManualNestingCollisionResult = Collide(otherAssociatedCloseShape, shape, otherSameSegmentIds, overlapIds);
                if (otherManualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    continue;
                }
                if (!keepEdges && overlapIds.Count > 0)
                {
                    List<CommonCutLine> list = [];
                    List<CommonCutLine> commonCutLines = [];
                    List<string> texts = [.. overlapIds.Keys.Distinct()];
                    List<IDrawObject> source = [.. otherAssociatedCloseShape.CloseShapeParam.DrawingObjects.Where(otherDrawObject => texts.Contains(otherDrawObject.Id))];
                    List<string> otherTexts = [.. overlapIds.Values.SelectMany(result => result).Distinct()];
                    List<IDrawObject> otherSource = [.. shape.CloseShapeParam.DrawingObjects.Where(secondDrawObject => otherTexts.Contains(secondDrawObject.Id))];
                    List<UnitPoint> unitPoints =
                    [
                        .. source.SelectMany(thirdDrawObject => thirdDrawObject.ShapeParam.Points),
                        .. otherSource.SelectMany(fourthDrawObject => fourthDrawObject.ShapeParam.Points),
                    ];
                    List<UnitPoint> secondSource = [.. unitPoints.Distinct(new UnitPointComparer(1E-05))];
                    unitPoints = [.. from point in secondSource
                             orderby point.X, point.Y
                             select point];
                    UnitPoint unitPoint = unitPoints.First();
                    UnitPoint[] otherUnitPoints = new UnitPoint[2];
                    otherUnitPoints[0] = unitPoint;
                    foreach (UnitPoint otherUnitPoint in unitPoints.Skip(1))
                    {
                        otherUnitPoints[1] = otherUnitPoint;
                        LineTool line = LineTool.GetLine(new LineParameter(otherUnitPoints[0], otherUnitPoints[1]));
                        bool flag = source.Cast<LineTool>().Any(otherLineTool => LineHelper.IsPointInLine(otherLineTool.LineParam, otherUnitPoints[0], 0.001) && LineHelper.IsPointInLine(otherLineTool.LineParam, otherUnitPoints[1], 0.001));
                        bool hasSharedLine;
                        bool isShared = (hasSharedLine = otherSource.Cast<LineTool>().Any(secondLineTool => LineHelper.IsPointInLine(secondLineTool.LineParam, otherUnitPoints[0], 0.001) && LineHelper.IsPointInLine(secondLineTool.LineParam, otherUnitPoints[1], 0.001))) & flag;
                        if (flag)
                        {
                            list.Add(new CommonCutLine
                            {
                                Line = line,
                                IsShared = isShared
                            });
                        }
                        if (hasSharedLine)
                        {
                            commonCutLines.Add(new CommonCutLine
                            {
                                Line = line,
                                IsShared = isShared
                            });
                        }
                        otherUnitPoints[0] = otherUnitPoint;
                    }
                    _ = shape.CloseShapeParam.DrawingObjects.RemoveAll(fifthDrawObject => otherTexts.Contains(fifthDrawObject.Id));
                    shape.CloseShapeParam.DrawingObjects.AddRange(commonCutLines.Select(commonCutLine => commonCutLine.Line));
                    foreach (string commonId in from otherCommonCutLine in commonCutLines
                                                where otherCommonCutLine.IsShared
                                                select otherCommonCutLine.Line.Id)
                    {
                        _ = commonIds.Add(commonId);
                    }
                    shape.ForceUpdate();
                    _ = shapesMatrixEntry.AllEdges.RemoveAll(otherEdge => texts.Contains(otherEdge.DrawObject.Id));
                    _ = shapesMatrixEntry.AssociatedCloseShape.CloseShapeParam.DrawingObjects.RemoveAll(sixthDrawObject => texts.Contains(sixthDrawObject.Id));
                    shapesMatrixEntry.AssociatedCloseShape.CloseShapeParam.DrawingObjects.AddRange(list.Select(secondCommonCutLine => secondCommonCutLine.Line));
                    shapesMatrixEntry.CommonCutType.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects = shapesMatrixEntry.AssociatedCloseShape.CloseShapeParam.DrawingObjects;
                    shapesMatrixEntry.AllEdges.AddRange(list.Select(thirdCommonCutLine => new Edge(thirdCommonCutLine.Line)));
                    foreach (string addedId in from fourthCommonCutLine in list
                                               where fourthCommonCutLine.IsShared
                                               select fourthCommonCutLine.Line.Id)
                    {
                        shapesMatrixEntry.AddCommonDrawObjId(addedId);
                    }
                    shapesMatrixEntry.AssociatedCloseShape.ForceUpdate();
                }
                if (otherSameSegmentIds.Count == 0)
                {
                    continue;
                }
                foreach (string otherSameSegmentId in otherSameSegmentIds)
                {
                    _ = intersectedIds.Add(otherSameSegmentId);
                }
                if (otherSameSegmentIds.Count == 1 && !markSingle)
                {
                    int num = shape.CloseShapeParam.DrawingObjects.FindIndex(seventhDrawObject => seventhDrawObject.Id.Equals(otherSameSegmentIds.First(), StringComparison.Ordinal));
                    if (num > -1)
                    {
                        sameLineIds.Add(shape.CloseShapeParam.DrawingObjects[num].Id);
                    }
                    UnitPoint otherStart = shape.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.First();
                    UnitPoint otherEnd = shape.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.Last();
                    int index = shapesMatrixEntry.AllEdges.FindIndex(edge => HasEnds(edge, otherStart, otherEnd));
                    if (index > -1)
                    {
                        shapesMatrixEntry.AddCommonDrawObjId(shapesMatrixEntry.AllEdges[index].DrawObject.Id);
                    }
                    continue;
                }
                sameLineIds.AddRange(otherSameSegmentIds);
                foreach (IDrawObject drawObject in sameLineIds.SelectMany(lineId => shape.CloseShapeParam.DrawingObjects.Where(eighthDrawObject => eighthDrawObject.Id.Equals(lineId, StringComparison.Ordinal))))
                {
                    LineTool lineTool = (LineTool)drawObject;
                    UnitPoint start = lineTool.LineParam.StartPoint;
                    UnitPoint end = lineTool.LineParam.EndPoint;
                    foreach (ShapesMatrixEntry entry in entries)
                    {
                        foreach (Edge edge in entry.AllEdges.Where(edge => HasEnds(edge, start, end)).ToList())
                        {
                            entry.AddCommonDrawObjId(edge.DrawObject.Id);
                            edge.IsAdded = true;
                        }
                    }
                }
            }
            return true;
        }

        public static ManualNestingCollisionResult Collide(CloseShapeTool first, CloseShapeTool second, List<string> sameSegmentIds, Dictionary<string, List<string>>? overlapIds)
        {
            RectangleF currentLocation = first.CurrentLocation;
            RectangleF otherCurrentLocation = second.CurrentLocation;
            RectangleF rectangleF = currentLocation;
            rectangleF.Inflate(1.0, 1.0);
            RectangleF inflatedLocation = otherCurrentLocation;
            inflatedLocation.Inflate(1.0, 1.0);
            if (!rectangleF.IntersectsWith(inflatedLocation))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            List<IShapeParameter> lineCurvesLight = first.LineCurvesLight;
            List<IShapeParameter> otherLineCurvesLight = second.LineCurvesLight;
            RectangleF rectangle = RectangleF.Intersect(rectangleF, inflatedLocation);
            rectangle.Inflate(1.0, 1.0);
            IReadOnlyList<IShapeParameter> list = ShapeIntersectionHelper.RectangleLineCurveIntersectionExtended(ref rectangle, lineCurvesLight);
            IReadOnlyList<IShapeParameter> shapeParameters = ShapeIntersectionHelper.RectangleLineCurveIntersectionExtended(ref rectangle, otherLineCurvesLight);
            foreach (IShapeParameter item in list)
            {
                if (item is LightLineParameter otherLightLineParameter)
                {
                    foreach (IShapeParameter shapeParameter in shapeParameters)
                    {
                        if (shapeParameter is LightLineParameter lightLineParameter)
                        {
                            switch (LineLine(otherLightLineParameter, lightLineParameter, first))
                            {
                                case CommonCutGeometry.Overlapping when overlapIds != null:
                                    if (!overlapIds.TryGetValue(item.RequireOriginalDrawing().Id, out List<string>? value) || value == null)
                                    {
                                        value = [];
                                        overlapIds.Add(item.RequireOriginalDrawing().Id, value);
                                    }
                                    if (!value.Contains(shapeParameter.RequireOriginalDrawing().Id))
                                    {
                                        value.Add(shapeParameter.RequireOriginalDrawing().Id);
                                    }
                                    break;
                                case CommonCutGeometry.SameSegment:
                                    sameSegmentIds.Add(shapeParameter.RequireOriginalDrawing().Id);
                                    break;
                                case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                    {
                                        CollisionStatus otherCollisionStatus = new(CollisionStatus.IntersectionStatus.Intersection);
                                        return CommonCutGeometry.ToNestingResult(otherCollisionStatus);
                                    }
                                case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                                case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                case IntersectionDetectionHelper.IntersectionResult.Parallel:
                                default:
                                    break;
                            }
                        }
                        else if (shapeParameter is LightCurveParameter otherLightCurveParameter)
                        {
                            CollisionStatus collisionStatus = CurveLine(otherLightCurveParameter, otherLightLineParameter, first);
                            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return CommonCutGeometry.ToNestingResult(collisionStatus);
                            }
                        }
                    }
                    continue;
                }
                if (item is not LightCurveParameter lightCurveParameter)
                {
                    continue;
                }
                foreach (IShapeParameter otherShapeParameter in shapeParameters)
                {
                    if (otherShapeParameter is LightLineParameter line)
                    {
                        CollisionStatus secondCollisionStatus = CurveLine(lightCurveParameter, line, first);
                        if (secondCollisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return CommonCutGeometry.ToNestingResult(secondCollisionStatus);
                        }
                    }
                    else if (otherShapeParameter is LightCurveParameter otherSecond)
                    {
                        CollisionStatus thirdCollisionStatus = CurveCurve(lightCurveParameter, otherSecond);
                        if (thirdCollisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return CommonCutGeometry.ToNestingResult(thirdCollisionStatus);
                        }
                    }
                }
            }
            bool isInside = first.CompareContourForNesting(second) is ContourRelation.Contains or ContourRelation.Within;
            return new ManualNestingCollisionResult(isInside
                ? IntersectionDetectionHelper.IntersectionResult.IsInside
                : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

        public static IntersectionDetectionHelper.IntersectionResult LineLine(LightLineParameter first, LightLineParameter second, CloseShapeTool shape)
        {
            UnitPoint crossing = UnitPoint.Empty;
            IntersectionDetectionHelper.IntersectionResult result = CommonCutGeometry.LineLineIntersection(first.Points[0], first.Points[1], second.Points[0], second.Points[1], ref crossing);
            if (crossing.IsEmpty || !first.Points.Concat(second.Points).Any(end => CommonCutGeometry.SamePoint(end, crossing, 0.001)))
            {
                return result;
            }
            // Meeting at an end only counts when the second line runs inside the shape.
            return IsStrictlyInside(shape, LineHelper.LineMidpoint(second.Points[0], second.Points[1]))
                ? IntersectionDetectionHelper.IntersectionResult.Intersection
                : CommonCutGeometry.Touching;
        }

        private static CollisionStatus CurveLine(LightCurveParameter curve, LightLineParameter line, CloseShapeTool shape)
        {
            UnitPoint first = UnitPoint.Empty;
            UnitPoint second = UnitPoint.Empty;
            UnitPoint unused = UnitPoint.Empty;
            UnitPoint otherUnused = UnitPoint.Empty;
            int count = ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref first, ref second, ref unused, ref otherUnused);
            UnitPoint[] crossings = count == 0 ? [] : count == 2 ? [first, second] : [first];
            return new CollisionStatus
            {
                Intersection = crossings.Any(Collides) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.NoIntersection
            };

            bool Collides(UnitPoint crossing)
            {
                bool IsAtCrossing(UnitPoint point)
                {
                    return CommonCutGeometry.SamePoint(point, crossing, CommonConstants.IntersectionTestTolerance);
                }

                // Meeting at an end only counts when the line runs inside the shape.
                return line.Points.Any(IsAtCrossing)
                    ? IsStrictlyInside(shape, line.Points.First(point => !IsAtCrossing(point)))
                    : !curve.Points.Any(IsAtCrossing) || IsStrictlyInside(shape, LineHelper.LineMidpoint(line.Points[0], line.Points[1]));
            }
        }

        private static CollisionStatus CurveCurve(LightCurveParameter first, LightCurveParameter second)
        {
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            UnitPoint unused = UnitPoint.Empty;
            UnitPoint otherUnused = UnitPoint.Empty;
            int count = ShapeIntersectionHelper.CurveCurveIntersectionExtended(first, second, CommonConstants.IntersectionTestTolerance, ref unitPoint, ref otherUnitPoint, ref unused, ref otherUnused);
            if (count == -1)
            {
                return new CollisionStatus { Intersection = CollisionStatus.IntersectionStatus.IsInside };
            }
            UnitPoint[] crossings = count is 0 or 3 ? [] : count == 2 ? [unitPoint, otherUnitPoint] : [unitPoint];
            // Arcs that only meet at an end of both do not collide.
            bool collides = crossings.Any(crossing => !(IsEnd(first, crossing) && IsEnd(second, crossing)));
            return new CollisionStatus
            {
                Intersection = collides ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.NoIntersection
            };
        }

        private static bool IsEnd(LightCurveParameter curve, UnitPoint point)
        {
            return new UnitPoint(curve.X1, curve.Y1).EqualsInPrecision(point, 0.01) || new UnitPoint(curve.X2, curve.Y2).EqualsInPrecision(point, 0.01);
        }

        private static bool IsStrictlyInside(CloseShapeTool shape, UnitPoint point)
        {
            return shape.IsPointInside(point) && !shape.IsPointOn(point, isAllPoints: true);
        }

        private static bool HasEnds(Edge edge, UnitPoint start, UnitPoint end)
        {
            return (edge.StartPoint.IsEqual(start) && edge.EndPoint.IsEqual(end)) || (edge.StartPoint.IsEqual(end) && edge.EndPoint.IsEqual(start));
        }
    }
}
