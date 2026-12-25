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
                List<string> list_2 = [];
                Dictionary<string, List<string>> dictionary_ = [];
                ManualNestingCollisionResult manualNestingCollisionResult = Collide(associatedCloseShape, shape, list_2, dictionary_);
                if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    return false;
                }
            }
            foreach (ShapesMatrixEntry shapesMatrixEntry in candidates)
            {
                CloseShapeTool associatedCloseShape2 = shapesMatrixEntry.AssociatedCloseShape;
                List<string> list_3 = [];
                Dictionary<string, List<string>> dictionary_2 = [];
                ManualNestingCollisionResult manualNestingCollisionResult2 = Collide(associatedCloseShape2, shape, list_3, dictionary_2);
                if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    continue;
                }
                if (!keepEdges && dictionary_2.Count > 0)
                {
                    List<CommonCutLine> list = [];
                    List<CommonCutLine> commonCutLines = [];
                    List<string> list_4 = [.. dictionary_2.Keys.Distinct()];
                    List<IDrawObject> source = [.. associatedCloseShape2.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => list_4.Contains(idrawObject_0.Id))];
                    List<string> list_5 = [.. dictionary_2.Values.SelectMany(result => result).Distinct()];
                    List<IDrawObject> source2 = [.. shape.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => list_5.Contains(idrawObject_0.Id))];
                    List<UnitPoint> list3 =
                    [
                        .. source.SelectMany(idrawObject_0 => idrawObject_0.ShapeParam.Points),
                        .. source2.SelectMany(idrawObject_0 => idrawObject_0.ShapeParam.Points),
                    ];
                    List<UnitPoint> source3 = [.. list3.Distinct(new UnitPointComparer(1E-05))];
                    list3 = [.. from unitPoint2 in source3
                             orderby unitPoint2.X, unitPoint2.Y
                             select unitPoint2];
                    UnitPoint unitPoint = list3.First();
                    UnitPoint[] unitPoint_0 = new UnitPoint[2];
                    unitPoint_0[0] = unitPoint;
                    foreach (UnitPoint item3 in list3.Skip(1))
                    {
                        unitPoint_0[1] = item3;
                        LineTool line = LineTool.GetLine(new LineParameter(unitPoint_0[0], unitPoint_0[1]));
                        bool flag = source.Cast<LineTool>().Any(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001) && LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001));
                        bool flag2;
                        bool boolean_ = (flag2 = source2.Cast<LineTool>().Any(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001) && LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001))) & flag;
                        if (flag)
                        {
                            list.Add(new CommonCutLine
                            {
                                Line = line,
                                Boolean_0 = boolean_
                            });
                        }
                        if (flag2)
                        {
                            commonCutLines.Add(new CommonCutLine
                            {
                                Line = line,
                                Boolean_0 = boolean_
                            });
                        }
                        unitPoint_0[0] = item3;
                    }
                    _ = shape.CloseShapeParam.DrawingObjects.RemoveAll(idrawObject_0 => list_5.Contains(idrawObject_0.Id));
                    shape.CloseShapeParam.DrawingObjects.AddRange(commonCutLines.Select(class1918_0 => class1918_0.Line));
                    foreach (string item4 in from class1918_0 in commonCutLines
                                             where class1918_0.Boolean_0
                                             select class1918_0.Line.Id)
                    {
                        _ = commonIds.Add(item4);
                    }
                    shape.ForceUpdate();
                    _ = shapesMatrixEntry.AllEdges.RemoveAll(edge_0 => list_4.Contains(edge_0.DrawObject.Id));
                    _ = shapesMatrixEntry.AssociatedCloseShape.CloseShapeParam.DrawingObjects.RemoveAll(idrawObject_0 => list_4.Contains(idrawObject_0.Id));
                    shapesMatrixEntry.AssociatedCloseShape.CloseShapeParam.DrawingObjects.AddRange(list.Select(class1918_0 => class1918_0.Line));
                    shapesMatrixEntry.CommonCutType.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects = shapesMatrixEntry.AssociatedCloseShape.CloseShapeParam.DrawingObjects;
                    shapesMatrixEntry.AllEdges.AddRange(list.Select(class1918_0 => new Edge(class1918_0.Line)));
                    foreach (string item5 in from class1918_0 in list
                                             where class1918_0.Boolean_0
                                             select class1918_0.Line.Id)
                    {
                        shapesMatrixEntry.AddCommonDrawObjId(item5);
                    }
                    shapesMatrixEntry.AssociatedCloseShape.ForceUpdate();
                }
                if (list_3.Count == 0)
                {
                    continue;
                }
                foreach (string item6 in list_3)
                {
                    _ = intersectedIds.Add(item6);
                }
                if (list_3.Count == 1 && !markSingle)
                {
                    int num = shape.CloseShapeParam.DrawingObjects.FindIndex(idrawObject_0 => idrawObject_0.Id.Equals(list_3.First(), StringComparison.Ordinal));
                    if (num > -1)
                    {
                        sameLineIds.Add(shape.CloseShapeParam.DrawingObjects[num].Id);
                    }
                    UnitPoint unitPoint_1 = shape.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.First();
                    UnitPoint unitPoint_2 = shape.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.Last();
                    int index = shapesMatrixEntry.AllEdges.FindIndex(edge => HasEnds(edge, unitPoint_1, unitPoint_2));
                    if (index > -1)
                    {
                        shapesMatrixEntry.AddCommonDrawObjId(shapesMatrixEntry.AllEdges[index].DrawObject.Id);
                    }
                    continue;
                }
                sameLineIds.AddRange(list_3);
                foreach (IDrawObject item7 in sameLineIds.SelectMany(value2 => shape.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.Id.Equals(value2, StringComparison.Ordinal))))
                {
                    LineTool lineTool = (LineTool)item7;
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
            RectangleF currentLocation2 = second.CurrentLocation;
            RectangleF rectangleF = currentLocation;
            rectangleF.Inflate(1.0, 1.0);
            RectangleF rectangleF2 = currentLocation2;
            rectangleF2.Inflate(1.0, 1.0);
            if (!rectangleF.IntersectsWith(rectangleF2))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            List<IShapeParameter> lineCurvesLight = first.LineCurvesLight;
            List<IShapeParameter> lineCurvesLight2 = second.LineCurvesLight;
            RectangleF rectangleF3 = RectangleF.Intersect(rectangleF, rectangleF2);
            rectangleF3.Inflate(1.0, 1.0);
            IReadOnlyList<IShapeParameter> list = ShapeIntersectionHelper.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight);
            IReadOnlyList<IShapeParameter> shapeParameters = ShapeIntersectionHelper.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight2);
            foreach (IShapeParameter item in list)
            {
                if (item is LightLineParameter lightLineParameter_)
                {
                    foreach (IShapeParameter item2 in shapeParameters)
                    {
                        if (item2 is LightLineParameter lightLineParameter_2)
                        {
                            switch (LineLine(lightLineParameter_, lightLineParameter_2, first))
                            {
                                case CommonCutGeometry.Overlapping when overlapIds != null:
                                    if (!overlapIds.TryGetValue(item.RequireOriginalDrawing().Id, out List<string>? value) || value == null)
                                    {
                                        value = [];
                                        overlapIds.Add(item.RequireOriginalDrawing().Id, value);
                                    }
                                    if (!value.Contains(item2.RequireOriginalDrawing().Id))
                                    {
                                        value.Add(item2.RequireOriginalDrawing().Id);
                                    }
                                    break;
                                case CommonCutGeometry.SameSegment:
                                    sameSegmentIds.Add(item2.RequireOriginalDrawing().Id);
                                    break;
                                case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                    {
                                        CollisionStatus collisionStatus_ = new(CollisionStatus.IntersectionStatus.Intersection);
                                        return CommonCutGeometry.ToNestingResult(collisionStatus_);
                                    }
                                case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                                case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                case IntersectionDetectionHelper.IntersectionResult.Parallel:
                                default:
                                    break;
                            }
                        }
                        else if (item2 is LightCurveParameter lightCurveParameter_)
                        {
                            CollisionStatus collisionStatus = CurveLine(lightCurveParameter_, lightLineParameter_, first);
                            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return CommonCutGeometry.ToNestingResult(collisionStatus);
                            }
                        }
                    }
                    continue;
                }
                if (item is not LightCurveParameter lightCurveParameter_2)
                {
                    continue;
                }
                foreach (IShapeParameter item3 in shapeParameters)
                {
                    if (item3 is LightLineParameter lightLineParameter_3)
                    {
                        CollisionStatus collisionStatus2 = CurveLine(lightCurveParameter_2, lightLineParameter_3, first);
                        if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return CommonCutGeometry.ToNestingResult(collisionStatus2);
                        }
                    }
                    else if (item3 is LightCurveParameter lightCurveParameter_3)
                    {
                        CollisionStatus collisionStatus3 = CurveCurve(lightCurveParameter_2, lightCurveParameter_3);
                        if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return CommonCutGeometry.ToNestingResult(collisionStatus3);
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
            UnitPoint unused1 = UnitPoint.Empty;
            UnitPoint unused2 = UnitPoint.Empty;
            int count = ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref first, ref second, ref unused1, ref unused2);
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
            UnitPoint point1 = UnitPoint.Empty;
            UnitPoint point2 = UnitPoint.Empty;
            UnitPoint unused1 = UnitPoint.Empty;
            UnitPoint unused2 = UnitPoint.Empty;
            int count = ShapeIntersectionHelper.CurveCurveIntersectionExtended(first, second, CommonConstants.IntersectionTestTolerance, ref point1, ref point2, ref unused1, ref unused2);
            if (count == -1)
            {
                return new CollisionStatus { Intersection = CollisionStatus.IntersectionStatus.IsInside };
            }
            UnitPoint[] crossings = count is 0 or 3 ? [] : count == 2 ? [point1, point2] : [point1];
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
            return shape.IsPointInside(point) && !shape.IsPointOn(point, bool0: true);
        }

        private static bool HasEnds(Edge edge, UnitPoint start, UnitPoint end)
        {
            return (edge.StartPoint.IsEqual(start) && edge.EndPoint.IsEqual(end)) || (edge.StartPoint.IsEqual(end) && edge.EndPoint.IsEqual(start));
        }
    }
}
