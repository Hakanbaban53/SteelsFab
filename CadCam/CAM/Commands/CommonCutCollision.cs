using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAM.Commands
{
    /// <summary>How two part outlines touch, shared by the free and the rectangular common cut commands.</summary>
    internal static class CommonCutCollision
    {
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

    }
}
