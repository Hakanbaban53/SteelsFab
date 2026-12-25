using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ShapeIntersectionRemovalHelper
    {

        private enum BoundaryCheck
        {
            IntersectionOnly,
            Clearance,
            HoleClearance
        }

        private enum ManualNestingCheck
        {
            Standard,
            CopyAsArray,
            Inside,
            BevelContainment
        }

        public static ShapeIntersectionResult CheckAndRemoveCollisionQuicklyExtended(CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            RectangleF fixedBounds = closeShapeTool0.CurrentLocation;
            RectangleF movingBounds = closeShapeTool1.CurrentLocation;
            if (!fixedBounds.IntersectsWith(movingBounds))
            {
                return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect);
            }

            double clearance = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM ? 0.03 : 0.0394;
            CircleParameter? fixedCircle = GetLightCircle(closeShapeTool0);
            CircleParameter? movingCircle = GetLightCircle(closeShapeTool1);
            if (fixedCircle != null)
            {
                fixedCircle = OffsetCircle(fixedCircle, closeShapeTool0.DistanceOffset);
                if (movingCircle != null)
                {
                    movingCircle = OffsetCircle(movingCircle, closeShapeTool1.DistanceOffset);
                    CollisionStatus collision = ShapeIntersectionHelperExtended.CircleCircleIntersection(fixedCircle, movingCircle, clearance);
                    if (collision.Intersection == CollisionStatus.IntersectionStatus.IsInside)
                    {
                        collision.CollisionRemovalDistanceY = ShapeIntersectionHelperExtended.CircleCircleInsideRemovalVerticalDistance(fixedCircle, movingCircle, clearance);
                    }
                    return ToClearanceResult(collision);
                }
            }

            RectangleF overlap = GetInflatedOverlap(fixedBounds, movingBounds);
            IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, closeShapeTool0, fixedCircle);
            IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, closeShapeTool1, movingCircle);
            bool hasCircle = fixedCircle != null || movingCircle != null;
            if (FindBoundaryCollision(fixedBoundary, movingBoundary, BoundaryCheck.Clearance, clearance, hasCircle) is { } hit)
            {
                return ToClearanceResult(hit);
            }

            if (hasCircle)
            {
                if (!HasPolylinePointInside(closeShapeTool0, closeShapeTool1, fixedCircle) &&
                    !HasPolylinePointInside(closeShapeTool1, closeShapeTool0, movingCircle))
                {
                    return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect);
                }
                if (fixedCircle != null)
                {
                    double distance = ShapeIntersectionHelperExtended.CircleInsideRemovalVerticalDistanceExtended(fixedCircle, closeShapeTool1.LineCurvesLight);
                    return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsInSide, distance);
                }
                if (movingCircle != null)
                {
                    double distance = ShapeIntersectionHelperExtended.LineCurveInsideRemovalVerticalDistanceExtended(closeShapeTool0.LineCurvesLight, movingCircle);
                    return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsInSide, distance);
                }
            }
            else if (HasBoundaryPointInside(closeShapeTool0, movingBoundary) || HasBoundaryPointInside(closeShapeTool1, fixedBoundary))
            {
                double distance = ShapeIntersectionHelperExtended.LineCurveLineCurveInsideRemovalVerticalDistanceExtended(
                    closeShapeTool0.LineCurvesLight, closeShapeTool1.LineCurvesLight, fixedBounds.Bottom, clearance);
                return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsInSide, distance);
            }
            return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect);
        }

        public static ShapeIntersectionResult CheckAndRemoveCollisionInHolesQuicklyExtended(CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            RectangleF fixedBounds = closeShapeTool0.CurrentLocation;
            RectangleF movingBounds = closeShapeTool1.CurrentLocation;
            if (!fixedBounds.IntersectsWith(movingBounds))
            {
                return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect);
            }

            const double clearance = 1.0;
            CircleParameter? fixedCircle = GetSourceCircle(closeShapeTool0);
            CircleParameter? movingCircle = GetSourceCircle(closeShapeTool1);
            if (fixedCircle != null)
            {
                fixedCircle = OffsetCircle(fixedCircle, closeShapeTool0.GeometryOffset);
            }
            if (movingCircle != null)
            {
                movingCircle = OffsetCircle(movingCircle, closeShapeTool1.GeometryOffset);
            }
            if (fixedCircle != null && movingCircle != null)
            {
                return ToClearanceResult(ShapeIntersectionHelperExtended.CircleCircleInsideIntersection(fixedCircle, movingCircle, clearance));
            }

            RectangleF overlap = GetInflatedOverlap(fixedBounds, movingBounds);
            IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, closeShapeTool0, fixedCircle);
            IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, closeShapeTool1, movingCircle);
            if (FindBoundaryCollision(fixedBoundary, movingBoundary, BoundaryCheck.HoleClearance, clearance) is { } hit)
            {
                return ToClearanceResult(hit);
            }

            bool inside = (fixedCircle != null || movingCircle != null || IsFirstShapePointInside(closeShapeTool0, closeShapeTool1)) &&
                IsPointInside(closeShapeTool0, closeShapeTool1.CenterOfGravityPoint, fixedCircle);
            return new ShapeIntersectionResult(inside ? CommonEnums.EIntersectionResult.IsInSide : CommonEnums.EIntersectionResult.NotIntersect);
        }

        private static CircleParameter? GetLightCircle(CloseShapeTool contour)
        {
            return GetSourceCircle(contour) != null && contour.LineCurvesLight is [CircleParameter circle, ..] ? circle : null;
        }

        private static CircleParameter? GetSourceCircle(CloseShapeTool contour)
        {
            return contour.IsCircle && contour.CloseShapeParam.DrawingObjects is [{ ShapeParam: CircleParameter circle }, ..] ? circle : null;
        }

        private static CircleParameter OffsetCircle(CircleParameter circle, UnitPoint offset)
        {
            if (offset.IsZero)
            {
                return circle;
            }
            CircleParameter shifted = CircleParameter.NewCircle(circle);
            shifted.AddOffset(offset);
            return shifted;
        }

        private static RectangleF GetInflatedOverlap(RectangleF first, RectangleF second)
        {
            RectangleF overlap = RectangleF.Intersect(first, second);
            overlap.Inflate(1.0, 1.0);
            return overlap;
        }

        private static IReadOnlyList<IShapeParameter> GetBoundaryCandidates(RectangleF overlap, CloseShapeTool contour, CircleParameter? circle)
        {
            return circle != null
                ? [circle]
                : ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref overlap, contour.LineCurvesLight);
        }

        private static bool HasPolylinePointInside(CloseShapeTool boundary, CloseShapeTool tested, CircleParameter? boundaryCircle)
        {
            return tested.PolylinePoints is [UnitPoint point, ..] && IsPointInside(boundary, point, boundaryCircle);
        }

        private static bool IsFirstShapePointInside(CloseShapeTool boundary, CloseShapeTool tested,
            CircleParameter? boundaryCircle = null, CircleParameter? testedCircle = null)
        {
            if (tested.CloseShapeParam.DrawingObjects is not [{ ShapeParam.Points.Length: > 0 }, ..])
            {
                return false;
            }
            UnitPoint first = testedCircle != null && tested.CloseShapeParam.DrawingObjects is [CircleTool]
                ? testedCircle.CenterPoint
                : tested.FirstShapePoint;
            return IsPointInside(boundary, first, boundaryCircle);
        }

        private static bool IsPointInside(CloseShapeTool boundary, UnitPoint point, CircleParameter? circle)
        {
            return circle != null && boundary.CloseShapeParam.DrawingObjects is [CircleTool]
                ? CircleHelper.IsPointInsideCircle(circle, point)
                : boundary.IsPointInside(point);
        }

        private static bool HasBoundaryPointInside(CloseShapeTool boundary, IReadOnlyList<IShapeParameter> candidates)
        {
            return candidates.Any(candidate => candidate.Points is [UnitPoint point, ..] && boundary.IsPointInside(point));
        }

        private static CollisionStatus? FindBoundaryCollision(IReadOnlyList<IShapeParameter> fixedBoundary, IReadOnlyList<IShapeParameter> movingBoundary,
            BoundaryCheck check, double clearance = 0.0, bool includeContainment = false)
        {
            foreach (IShapeParameter fixedShape in fixedBoundary)
            {
                foreach (IShapeParameter movingShape in movingBoundary)
                {
                    CollisionStatus? status = check == BoundaryCheck.IntersectionOnly
                        ? IntersectBoundaryElements(fixedShape, movingShape)
                        : IntersectBoundaryElementsWithClearance(fixedShape, movingShape, clearance, check == BoundaryCheck.HoleClearance);
                    if (status?.Intersection == CollisionStatus.IntersectionStatus.Intersection ||
                        (includeContainment && status?.Intersection == CollisionStatus.IntersectionStatus.IsInside))
                    {
                        return status;
                    }
                }
            }
            return null;
        }

        private static CollisionStatus? IntersectBoundaryElements(IShapeParameter fixedShape, IShapeParameter movingShape)
        {
            return (fixedShape, movingShape) switch
            {
                (LightLineParameter line, LightLineParameter otherLine) => ShapeIntersectionHelperExtended.LineLineIntersectionOnly(line, otherLine),
                (LightLineParameter line, LightCurveParameter curve) => ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(line, curve),
                (LightCurveParameter curve, LightLineParameter line) => ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(curve, line),
                (LightCurveParameter curve, LightCurveParameter otherCurve) => ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(curve, otherCurve),
                (CircleParameter circle, LightLineParameter line) => ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circle, line),
                (CircleParameter circle, LightCurveParameter curve) => ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(circle, curve),
                (LightLineParameter line, CircleParameter circle) => ShapeIntersectionHelperExtended.LineCircleIntersectionOnly(line, circle),
                (LightCurveParameter curve, CircleParameter circle) => ShapeIntersectionHelperExtended.CurveCircleIntersectionOnly(curve, circle),
                _ => null
            };
        }

        private static CollisionStatus? IntersectBoundaryElementsWithClearance(IShapeParameter fixedShape, IShapeParameter movingShape, double clearance, bool inHole)
        {
            return (fixedShape, movingShape) switch
            {
                (LightLineParameter line, LightLineParameter otherLine) => ShapeIntersectionHelperExtended.LineLineIntersectionExtended(line, otherLine, clearance),
                (LightLineParameter line, LightCurveParameter curve) => ShapeIntersectionHelperExtended.LineCurveIntersectionExtended(line, curve, clearance),
                (LightCurveParameter curve, LightLineParameter line) => ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, line, clearance),
                (LightCurveParameter curve, LightCurveParameter otherCurve) => inHole
                    ? ShapeIntersectionHelperExtended.CurveCurveInsideIntersectionExtended(curve, otherCurve, clearance)
                    : ShapeIntersectionHelperExtended.CurveCurveIntersectionExtended(curve, otherCurve, clearance),
                (CircleParameter circle, LightLineParameter line) => ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circle, line, clearance),
                (CircleParameter circle, LightCurveParameter curve) => inHole
                    ? ShapeIntersectionHelperExtended.CircleCurveInsideIntersectionExtended(circle, curve, clearance)
                    : ShapeIntersectionHelperExtended.CircleCurveIntersectionExtended(circle, curve, clearance),
                (LightLineParameter line, CircleParameter circle) => ShapeIntersectionHelperExtended.LineCircleIntersectionExtended(line, circle, clearance),
                (LightCurveParameter curve, CircleParameter circle) => inHole
                    ? ShapeIntersectionHelperExtended.CurveCircleInsideIntersectionExtended(curve, circle, clearance)
                    : ShapeIntersectionHelperExtended.CurveCircleIntersectionExtended(curve, circle, clearance),
                _ => null
            };
        }

        private static ShapeIntersectionResult ToClearanceResult(CollisionStatus collision)
        {
            return collision.Intersection switch
            {
                CollisionStatus.IntersectionStatus.NoIntersection => new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect),
                CollisionStatus.IntersectionStatus.Intersection => new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsIntersect, collision.CollisionRemovalDistanceY),
                CollisionStatus.IntersectionStatus.IsInside => new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsInSide, collision.CollisionRemovalDistanceY),
                _ => new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsInSide, collision.CollisionRemovalDistanceY)
            };
        }

        public static ManualNestingCollisionResult ManualNestingCloseShapeIntersectsForCopyAsArray(CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1)
        {
            return CheckManualNestingCollision(closeShapeTool0, closeShapeTool1, ManualNestingCheck.CopyAsArray);
        }

        public static ManualNestingCollisionResult ManualNestingCloseShapeIntersects(CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1)
        {
            return CheckManualNestingCollision(closeShapeTool0, closeShapeTool1, ManualNestingCheck.Standard);
        }

        private static ManualNestingCollisionResult CheckManualNestingCollision(CloseShapeTool fixedContour, CloseShapeTool movingContour, ManualNestingCheck check)
        {
            ArgumentNullException.ThrowIfNull(fixedContour);
            ArgumentNullException.ThrowIfNull(movingContour);
            RectangleF fixedBounds = fixedContour.CurrentLocation;
            RectangleF movingBounds = movingContour.CurrentLocation;
            if (!fixedBounds.IntersectsWith(movingBounds))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }

            CircleParameter? fixedCircle = GetManualNestingCircle(fixedContour, check);
            CircleParameter? movingCircle = GetManualNestingCircle(movingContour, check);
            if (fixedCircle != null && movingCircle != null)
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.CheckIntersection(
                    fixedCircle.CenterPoint, fixedCircle.Radius, movingCircle.CenterPoint, movingCircle.Radius));
            }

            RectangleF overlap = GetInflatedOverlap(fixedBounds, movingBounds);
            IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, fixedContour, fixedCircle);
            IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, movingContour, movingCircle);
            bool hasCircle = fixedCircle != null || movingCircle != null;
            if (FindBoundaryCollision(fixedBoundary, movingBoundary, BoundaryCheck.IntersectionOnly,
                includeContainment: !hasCircle && check == ManualNestingCheck.Inside) is { } hit)
            {
                return ToNestingResult(hit);
            }

            bool inside = (hasCircle, check) switch
            {
                (true, _) or (_, ManualNestingCheck.CopyAsArray or ManualNestingCheck.BevelContainment) =>
                    IsFirstShapePointInside(fixedContour, movingContour, fixedCircle, movingCircle),
                (_, ManualNestingCheck.Inside) =>
                    HasBoundaryPointInside(fixedContour, movingBoundary) || HasBoundaryPointInside(movingContour, fixedBoundary),
                _ => IsFirstShapePointInside(fixedContour, movingContour) || IsFirstShapePointInside(movingContour, fixedContour)
            };
            return new ManualNestingCollisionResult(inside
                ? IntersectionDetectionHelper.IntersectionResult.IsInside
                : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

        private static CircleParameter? GetManualNestingCircle(CloseShapeTool contour, ManualNestingCheck check)
        {
            if (check != ManualNestingCheck.CopyAsArray)
            {
                return GetLightCircle(contour);
            }

            if (GetSourceCircle(contour) is not { } source)
            {
                return null;
            }
            CircleParameter copy = CircleParameter.NewCircle(source);
            copy.CenterPoint = contour.CenterOfGravityPoint;
            return copy;
        }

        private static CollisionStatus.IntersectionStatus Smethod1(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(closeShapeTool_0.BoundingBox);
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                List<IDrawObject> list = [];
                LineTool line = LineTool.GetLine(new LineParameter(unitPoint, ShapeHelper.GetStartPoint(drawingObject)));
                LineTool line2 = LineTool.GetLine(new LineParameter(ShapeHelper.GetEndPoint(drawingObject), unitPoint));
                list.Add(line);
                list.Add(drawingObject);
                list.Add(line2);
                CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(list, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return collisionStatus.Intersection;
                }
            }
            return CollisionStatus.IntersectionStatus.NoIntersection;
        }

        internal static ManualNestingCollisionResult CheckBevelContourContainment(CloseShapeTool fixedContour, CloseShapeTool movingContour)
        {
            return CheckManualNestingCollision(fixedContour, movingContour, ManualNestingCheck.BevelContainment);
        }

        public static ManualNestingCollisionResult ManualNestingInsideCloseShapeIntersects(CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1)
        {
            return CheckManualNestingCollision(closeShapeTool0, closeShapeTool1, ManualNestingCheck.Inside);
        }

        public static bool IsShapeIntersection(IReadOnlyList<CAMShapeTool> list0, IReadOnlyList<CAMShapeTool> list1)
        {
            return list1.Any(camshapeTool_0 => list0.Any(cAMShapeTool => ManualNestingCloseShapeIntersectsForCopyAsArray(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection));
        }

        public static bool IsShapeIntersection(IReadOnlyList<CloseShapeTool> list0, IReadOnlyList<CloseShapeTool> list1)
        {
            return list1.Any(closeShapeTool_0 => list0.Any(closeShapeTool_1 => ManualNestingCloseShapeIntersectsForCopyAsArray(closeShapeTool_1, closeShapeTool_0).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection));
        }

        private static ManualNestingCollisionResult ToNestingResult(CollisionStatus collisionStatus_0)
        {
            return collisionStatus_0.Intersection switch
            {
                CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection),
                CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection),
                CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside),
                _ => throw new ArgumentOutOfRangeException(nameof(collisionStatus_0)),
            };
        }

        public static bool LeadPointCloseShapeIntersectsOnly(CloseShapeTool closeShapeTool0, IShapeParameter ishapeParameter0, IShapeParameter ishapeParameter1)
        {
            ArgumentNullException.ThrowIfNull(ishapeParameter0);
            ArgumentNullException.ThrowIfNull(ishapeParameter1);
            IDrawObject item = ishapeParameter0 is LineParameter
                ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, ishapeParameter0)
                : (ishapeParameter0 is not ArcParameter) ? ShapeFactory.CreateShape(CommonEnums.EShape.Curve, ishapeParameter0) : ShapeFactory.CreateShape(CommonEnums.EShape.Arc, ishapeParameter0);
            IDrawObject item2 = ishapeParameter1 is LineParameter
                ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, ishapeParameter1)
                : (ishapeParameter1 is not ArcParameter) ? ShapeFactory.CreateShape(CommonEnums.EShape.Curve, ishapeParameter1) : ShapeFactory.CreateShape(CommonEnums.EShape.Arc, ishapeParameter1);
            List<IDrawObject> list = [item, item2];
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            return LeadPointCloseShapeIntersectsOnly(closeShapeTool0, ishapeParameter0, ishapeParameter1, boundingRectangle);
        }

        public static bool LeadPointCloseShapeIntersectsOnly(CloseShapeTool closeShapeTool0, IShapeParameter ishapeParameter0, IShapeParameter ishapeParameter1, RectangleF rectangleF0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(ishapeParameter0);
            ArgumentNullException.ThrowIfNull(ishapeParameter1);
            IReadOnlyList<IShapeParameter> list = GetBoundaryCandidates(rectangleF0, closeShapeTool0, GetSourceCircle(closeShapeTool0));
            return LeadPointCloseShapeIntersectsOnly(list, ishapeParameter0) || LeadPointCloseShapeIntersectsOnly(list, ishapeParameter1);
        }

        private static bool LeadPointCloseShapeIntersectsOnly(IReadOnlyList<IShapeParameter> shapeParameters, IShapeParameter leadObject)
        {
            IShapeParameter? moving = leadObject switch
            {
                LineParameter line => new LightLineParameter(line),
                CurveParameter curve => new LightCurveParameter(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius,
                    curve.StartPoint.XWhole, curve.StartPoint.YWhole, curve.EndPoint.XWhole, curve.EndPoint.YWhole,
                    curve.StartAngle, curve.EndAngle, CommonEnums.EArc3PDirection.kCCW),
                ArcParameter arc => arc.GetLightCurveParameter(),
                _ => null
            };
            return moving != null && FindBoundaryCollision(shapeParameters, [moving], BoundaryCheck.IntersectionOnly) != null;
        }

        public static ManualNestingCollisionResult ManualNestingCloseShapeIntersectsIncludingBevel(CloseShapeTool? closeShapeTool0, CloseShapeTool? closeShapeTool1, bool bool0, bool bool1)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            RectangleF currentLocation = closeShapeTool0.CurrentLocation;
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            RectangleF currentLocation2 = closeShapeTool1.CurrentLocation;
            if (!currentLocation.IntersectsWith(currentLocation2))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            closeShapeTool0.UpdateLightLineCurveObjects();
            closeShapeTool1.UpdateLightLineCurveObjects();
            CloseShapeTool closeShapeTool = closeShapeTool0;
            CloseShapeTool closeShapeTool2 = closeShapeTool1;
            if (LoopHelper.HasLoops(closeShapeTool0))
            {
                List<IDrawObject> list = [.. closeShapeTool0.CloseShapeParam.DrawingObjects];
                _ = list.RemoveAll(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
                if (list != null && list.Count > 0)
                {
                    CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(list)
                        ?? throw new InvalidOperationException("The intersected shape list must not be empty.");
                    closeShapeTool3.IsOuterShape = closeShapeTool0.IsOuterShape;
                    closeShapeTool = closeShapeTool3;
                    closeShapeTool.InvalidateContourRegion();
                }
            }
            if (LoopHelper.HasLoops(closeShapeTool1))
            {
                List<IDrawObject> list2 = [.. closeShapeTool1.CloseShapeParam.DrawingObjects];
                _ = list2.RemoveAll(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
                if (list2 != null && list2.Count > 0)
                {
                    CloseShapeTool closeShapeTool4 = CloseShapeTool.CreateCloseShapeFromShapes(list2)
                        ?? throw new InvalidOperationException("The intersected shape list must not be empty.");
                    closeShapeTool4.IsOuterShape = closeShapeTool0.IsOuterShape;
                    closeShapeTool2 = closeShapeTool4;
                    closeShapeTool2.InvalidateContourRegion();
                }
            }
            RectangleF overlap = GetInflatedOverlap(currentLocation, currentLocation2);
            CircleParameter? fixedCircle = GetLightCircle(closeShapeTool0);
            CircleParameter? movingCircle = GetLightCircle(closeShapeTool1);
            if (fixedCircle != null && movingCircle != null)
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.CheckIntersection(
                    fixedCircle.CenterPoint, fixedCircle.Radius, movingCircle.CenterPoint, movingCircle.Radius));
            }
            if (fixedCircle != null)
            {
                IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, closeShapeTool1, movingCircle);
                if (FindBoundaryCollision([fixedCircle], movingBoundary, BoundaryCheck.IntersectionOnly) is { } collision)
                {
                    return ToNestingResult(collision);
                }
                if (IsFirstShapePointInside(closeShapeTool, closeShapeTool1, fixedCircle) && !bool0 && !bool1)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (bool1)
                {
                    bool flag = false;
                    bool flag2 = false;
                    foreach (IDrawObject drawingObject in closeShapeTool1.CloseShapeParam.DrawingObjects)
                    {
                        if (!IsPointInside(closeShapeTool, drawingObject.ShapeParam.Points[0], fixedCircle))
                        {
                            flag2 = true;
                        }
                        else
                        {
                            flag = true;
                        }
                        if (flag2 && flag)
                        {
                            break;
                        }
                    }
                    if (flag2 && flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                    if (flag2 && !flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
                    }
                    if (!flag2 && flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            if (movingCircle != null)
            {
                IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, closeShapeTool0, fixedCircle);
                if (FindBoundaryCollision(fixedBoundary, [movingCircle], BoundaryCheck.IntersectionOnly) is { } collision)
                {
                    return ToNestingResult(collision);
                }
                if (!bool0 && !bool1 && (IsFirstShapePointInside(closeShapeTool, closeShapeTool1, testedCircle: movingCircle) ||
                    IsFirstShapePointInside(closeShapeTool2, closeShapeTool0, movingCircle)))
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (bool0)
                {
                    bool flag3 = false;
                    bool flag4 = false;
                    foreach (IDrawObject drawingObject2 in closeShapeTool0.CloseShapeParam.DrawingObjects)
                    {
                        if (!IsPointInside(closeShapeTool2, drawingObject2.ShapeParam.Points[0], movingCircle))
                        {
                            flag4 = true;
                        }
                        else
                        {
                            flag3 = true;
                        }
                        if (flag4 && flag3)
                        {
                            break;
                        }
                    }
                    if (flag4 && flag3)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                    if (flag4 && !flag3)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
                    }
                    if (!flag4 && flag3)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            IReadOnlyList<IShapeParameter> fixedCandidates = GetBoundaryCandidates(overlap, closeShapeTool0, null);
            IReadOnlyList<IShapeParameter> movingCandidates = GetBoundaryCandidates(overlap, closeShapeTool1, null);
            if (FindBoundaryCollision(fixedCandidates, movingCandidates, BoundaryCheck.IntersectionOnly) is { } hit)
            {
                return ToNestingResult(hit);
            }
            if (!bool0 && !bool1 && (closeShapeTool.IsPointInside(closeShapeTool1.FirstShapePoint) || closeShapeTool2.IsPointInside(closeShapeTool0.FirstShapePoint)))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
            }
            if (bool1)
            {
                bool flag5 = true;
                bool flag6 = false;
                foreach (IDrawObject drawingObject3 in closeShapeTool1.CloseShapeParam.DrawingObjects)
                {
                    if (!closeShapeTool.IsPointInside(drawingObject3.ShapeParam.Points[0]))
                    {
                        flag5 = false;
                    }
                    else
                    {
                        flag6 = true;
                    }
                }
                if (flag6 && !flag5)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                if (flag6 && flag5)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (bool0 && bool1)
                {
                    CollisionStatus.IntersectionStatus intersectionStatus = Smethod4(closeShapeTool0, closeShapeTool1, bool0, bool1);
                    if (intersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                }
            }
            else if (bool0)
            {
                bool flag7 = true;
                bool flag8 = false;
                foreach (IDrawObject drawingObject4 in closeShapeTool0.CloseShapeParam.DrawingObjects)
                {
                    if (!closeShapeTool2.IsPointInside(drawingObject4.ShapeParam.Points[0]))
                    {
                        flag7 = false;
                    }
                    else
                    {
                        flag8 = true;
                    }
                }
                if (flag8 && !flag7)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                if (flag8 && flag7)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (bool0 && bool1)
                {
                    CollisionStatus.IntersectionStatus intersectionStatus2 = Smethod4(closeShapeTool0, closeShapeTool1, bool0, bool1);
                    if (intersectionStatus2 == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                }
            }
            return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

        private static CollisionStatus.IntersectionStatus Smethod4(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, bool bool_0, bool bool_1)
        {
            if (bool_0 && bool_1)
            {
                CollisionStatus.IntersectionStatus intersectionStatus = Smethod1(closeShapeTool_0, closeShapeTool_1);
                CollisionStatus.IntersectionStatus intersectionStatus2 = Smethod1(closeShapeTool_1, closeShapeTool_0);
                return intersectionStatus != CollisionStatus.IntersectionStatus.Intersection && intersectionStatus2 != CollisionStatus.IntersectionStatus.Intersection
                    ? CollisionStatus.IntersectionStatus.NoIntersection
                    : CollisionStatus.IntersectionStatus.Intersection;
            }
            return CollisionStatus.IntersectionStatus.NoIntersection;
        }

        public static bool IsShapeIntersectionForCopyAsArray(IReadOnlyList<CloseShapeTool> list0, IReadOnlyList<CloseShapeTool> list1)
        {
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(list1);
            foreach (CloseShapeTool fixedContour in list1)
            {
                (CloseShapeTool primaryFixed, bool checkFixedOuter) = GetCopyContours(fixedContour);
                foreach (CloseShapeTool movingContour in list0)
                {
                    (CloseShapeTool primaryMoving, bool checkMovingOuter) = GetCopyContours(movingContour);
                    if (CopyContoursCollide(primaryFixed, primaryMoving, checkFixedOuter, checkMovingOuter) ||
                        (checkMovingOuter && CopyContoursCollide(primaryFixed, movingContour, checkFixedOuter, false)) ||
                        (checkFixedOuter && CopyContoursCollide(fixedContour, primaryMoving, false, checkMovingOuter)) ||
                        (checkFixedOuter && checkMovingOuter && CopyContoursCollide(fixedContour, movingContour, false, false)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool CheckIntersectionForBothCloseShapes(CloseShapeTool closeShapeTool0)
        {
            return BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool0);
        }

        private static (CloseShapeTool Primary, bool CheckOuter) GetCopyContours(CloseShapeTool contour)
        {
            return BevelShapeHelper.HasBevelCloseShape(contour, BevelCuttingType.Bottom) && contour.BottomBevelCloseShape is { } bottom
                ? (bottom, CheckIntersectionForBothCloseShapes(contour))
                : (contour, false);
        }

        private static bool CopyContoursCollide(CloseShapeTool fixedContour, CloseShapeTool movingContour, bool checkFixedOuter, bool checkMovingOuter)
        {
            return CheckCopyContainment(fixedContour, movingContour, checkFixedOuter, checkMovingOuter).IntersectionResult
                != IntersectionDetectionHelper.IntersectionResult.NoIntersection;
        }

        private static ManualNestingCollisionResult CheckCopyContainment(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, bool bool_0, bool bool_1)
        {
            RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
            RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
            if (!currentLocation.IntersectsWith(currentLocation2))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            RectangleF overlap = GetInflatedOverlap(currentLocation, currentLocation2);
            CircleParameter? fixedCircle = GetManualNestingCircle(closeShapeTool_0, ManualNestingCheck.CopyAsArray);
            CircleParameter? movingCircle = GetManualNestingCircle(closeShapeTool_1, ManualNestingCheck.CopyAsArray);
            if (fixedCircle != null && movingCircle != null)
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.CheckIntersection(
                    fixedCircle.CenterPoint, fixedCircle.Radius, movingCircle.CenterPoint, movingCircle.Radius));
            }
            if (fixedCircle != null)
            {
                IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, closeShapeTool_1, movingCircle);
                if (FindBoundaryCollision([fixedCircle], movingBoundary, BoundaryCheck.IntersectionOnly) is { } collision)
                {
                    return ToNestingResult(collision);
                }
                if (IsFirstShapePointInside(closeShapeTool_0, closeShapeTool_1, fixedCircle) && !bool_0 && !bool_1)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (bool_1)
                {
                    bool flag = false;
                    bool flag2 = false;
                    foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
                    {
                        if (!IsPointInside(closeShapeTool_0, drawingObject.ShapeParam.Points[0], fixedCircle))
                        {
                            flag2 = true;
                        }
                        else
                        {
                            flag = true;
                        }
                        if (flag2 && flag)
                        {
                            break;
                        }
                    }
                    if (flag2 && flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                    if (flag2 && !flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
                    }
                    if (!flag2 && flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            if (movingCircle != null)
            {
                IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, closeShapeTool_0, fixedCircle);
                if (FindBoundaryCollision(fixedBoundary, [movingCircle], BoundaryCheck.IntersectionOnly) is { } collision)
                {
                    return ToNestingResult(collision);
                }
                if (IsFirstShapePointInside(closeShapeTool_0, closeShapeTool_1, testedCircle: movingCircle) && !bool_0 && !bool_1)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (bool_0)
                {
                    bool flag3 = false;
                    bool flag4 = false;
                    foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                    {
                        if (!IsPointInside(closeShapeTool_1, drawingObject2.ShapeParam.Points[0], movingCircle))
                        {
                            flag4 = true;
                        }
                        else
                        {
                            flag3 = true;
                        }
                        if (flag4 && flag3)
                        {
                            break;
                        }
                    }
                    if (flag4 && flag3)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                    if (flag4 && !flag3)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
                    }
                    if (!flag4 && flag3)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            IReadOnlyList<IShapeParameter> fixedCandidates = GetBoundaryCandidates(overlap, closeShapeTool_0, null);
            IReadOnlyList<IShapeParameter> movingCandidates = GetBoundaryCandidates(overlap, closeShapeTool_1, null);
            if (FindBoundaryCollision(fixedCandidates, movingCandidates, BoundaryCheck.IntersectionOnly) is { } hit)
            {
                return ToNestingResult(hit);
            }
            if (!bool_0 && !bool_1 && (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint) || closeShapeTool_1.IsPointInside(closeShapeTool_0.FirstShapePoint)))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
            }
            if (bool_1)
            {
                bool flag5 = true;
                bool flag6 = false;
                foreach (IDrawObject drawingObject3 in closeShapeTool_1.CloseShapeParam.DrawingObjects)
                {
                    if (!closeShapeTool_0.IsPointInside(drawingObject3.ShapeParam.Points[0]))
                    {
                        flag5 = false;
                    }
                    else
                    {
                        flag6 = true;
                    }
                }
                if (flag6 && !flag5)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                if (flag6 && flag5)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (bool_0 && bool_1)
                {
                    CollisionStatus.IntersectionStatus intersectionStatus = Smethod4(closeShapeTool_0, closeShapeTool_1, bool_0, bool_1);
                    if (intersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                }
            }
            else if (bool_0)
            {
                bool flag7 = true;
                bool flag8 = false;
                foreach (IDrawObject drawingObject4 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                {
                    if (!closeShapeTool_1.IsPointInside(drawingObject4.ShapeParam.Points[0]))
                    {
                        flag7 = false;
                    }
                    else
                    {
                        flag8 = true;
                    }
                }
                if (flag8 && !flag7)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                if (flag8 && flag7)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (bool_0 && bool_1)
                {
                    CollisionStatus.IntersectionStatus intersectionStatus2 = Smethod4(closeShapeTool_0, closeShapeTool_1, bool_0, bool_1);
                    if (intersectionStatus2 == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                }
            }
            return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

    }
}
