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

        public static ShapeIntersectionResult CheckAndRemoveCollisionQuicklyExtended(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ArgumentNullException.ThrowIfNull(firstCloseShape);
            ArgumentNullException.ThrowIfNull(secondCloseShape);
            RectangleF fixedBounds = firstCloseShape.CurrentLocation;
            RectangleF movingBounds = secondCloseShape.CurrentLocation;
            if (!fixedBounds.IntersectsWith(movingBounds))
            {
                return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect);
            }

            double clearance = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM ? 0.03 : 0.0394;
            CircleParameter? fixedCircle = GetLightCircle(firstCloseShape);
            CircleParameter? movingCircle = GetLightCircle(secondCloseShape);
            if (fixedCircle != null)
            {
                fixedCircle = OffsetCircle(fixedCircle, firstCloseShape.DistanceOffset);
                if (movingCircle != null)
                {
                    movingCircle = OffsetCircle(movingCircle, secondCloseShape.DistanceOffset);
                    CollisionStatus collision = ShapeIntersectionHelper.CircleCircleIntersection(fixedCircle, movingCircle, clearance);
                    if (collision.Intersection == CollisionStatus.IntersectionStatus.IsInside)
                    {
                        collision.CollisionRemovalDistanceY = ShapeIntersectionHelper.CircleCircleInsideRemovalVerticalDistance(fixedCircle, movingCircle, clearance);
                    }
                    return ToClearanceResult(collision);
                }
            }

            RectangleF overlap = GetInflatedOverlap(fixedBounds, movingBounds);
            IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, firstCloseShape, fixedCircle);
            IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, secondCloseShape, movingCircle);
            bool hasCircle = fixedCircle != null || movingCircle != null;
            if (FindBoundaryCollision(fixedBoundary, movingBoundary, BoundaryCheck.Clearance, clearance, hasCircle) is { } hit)
            {
                return ToClearanceResult(hit);
            }

            if (hasCircle)
            {
                if (!HasPolylinePointInside(firstCloseShape, secondCloseShape, fixedCircle) &&
                    !HasPolylinePointInside(secondCloseShape, firstCloseShape, movingCircle))
                {
                    return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect);
                }
                if (fixedCircle != null)
                {
                    double distance = ShapeIntersectionHelper.CircleInsideRemovalVerticalDistanceExtended(fixedCircle, secondCloseShape.LineCurvesLight);
                    return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsInSide, distance);
                }
                if (movingCircle != null)
                {
                    double distance = ShapeIntersectionHelper.LineCurveInsideRemovalVerticalDistanceExtended(firstCloseShape.LineCurvesLight, movingCircle);
                    return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsInSide, distance);
                }
            }
            else if (HasBoundaryPointInside(firstCloseShape, movingBoundary) || HasBoundaryPointInside(secondCloseShape, fixedBoundary))
            {
                double distance = ShapeIntersectionHelper.LineCurveLineCurveInsideRemovalVerticalDistanceExtended(
                    firstCloseShape.LineCurvesLight, secondCloseShape.LineCurvesLight, fixedBounds.Bottom, clearance);
                return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.IsInSide, distance);
            }
            return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect);
        }

        public static ShapeIntersectionResult CheckAndRemoveCollisionInHolesQuicklyExtended(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ArgumentNullException.ThrowIfNull(firstCloseShape);
            ArgumentNullException.ThrowIfNull(secondCloseShape);
            RectangleF fixedBounds = firstCloseShape.CurrentLocation;
            RectangleF movingBounds = secondCloseShape.CurrentLocation;
            if (!fixedBounds.IntersectsWith(movingBounds))
            {
                return new ShapeIntersectionResult(CommonEnums.EIntersectionResult.NotIntersect);
            }

            const double clearance = 1.0;
            CircleParameter? fixedCircle = GetSourceCircle(firstCloseShape);
            CircleParameter? movingCircle = GetSourceCircle(secondCloseShape);
            if (fixedCircle != null)
            {
                fixedCircle = OffsetCircle(fixedCircle, firstCloseShape.GeometryOffset);
            }
            if (movingCircle != null)
            {
                movingCircle = OffsetCircle(movingCircle, secondCloseShape.GeometryOffset);
            }
            if (fixedCircle != null && movingCircle != null)
            {
                return ToClearanceResult(ShapeIntersectionHelper.CircleCircleInsideIntersection(fixedCircle, movingCircle, clearance));
            }

            RectangleF overlap = GetInflatedOverlap(fixedBounds, movingBounds);
            IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, firstCloseShape, fixedCircle);
            IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, secondCloseShape, movingCircle);
            if (FindBoundaryCollision(fixedBoundary, movingBoundary, BoundaryCheck.HoleClearance, clearance) is { } hit)
            {
                return ToClearanceResult(hit);
            }

            bool inside = (fixedCircle != null || movingCircle != null || IsFirstShapePointInside(firstCloseShape, secondCloseShape)) &&
                IsPointInside(firstCloseShape, secondCloseShape.CenterOfGravityPoint, fixedCircle);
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
                : ShapeIntersectionHelper.RectangleLineCurveIntersectionExtended(ref overlap, contour.LineCurvesLight);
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
                (LightLineParameter line, LightLineParameter otherLine) => ShapeIntersectionHelper.LineLineIntersectionOnly(line, otherLine),
                (LightLineParameter line, LightCurveParameter curve) => ShapeIntersectionHelper.LineCurveIntersectionOnly(line, curve),
                (LightCurveParameter curve, LightLineParameter line) => ShapeIntersectionHelper.CurveLineIntersectionOnly(curve, line),
                (LightCurveParameter curve, LightCurveParameter otherCurve) => ShapeIntersectionHelper.CurveCurveIntersectionOnly(curve, otherCurve),
                (CircleParameter circle, LightLineParameter line) => ShapeIntersectionHelper.CircleLineIntersectionOnly(circle, line),
                (CircleParameter circle, LightCurveParameter curve) => ShapeIntersectionHelper.CircleCurveIntersectionOnly(circle, curve),
                (LightLineParameter line, CircleParameter circle) => ShapeIntersectionHelper.LineCircleIntersectionOnly(line, circle),
                (LightCurveParameter curve, CircleParameter circle) => ShapeIntersectionHelper.CurveCircleIntersectionOnly(curve, circle),
                _ => null
            };
        }

        private static CollisionStatus? IntersectBoundaryElementsWithClearance(IShapeParameter fixedShape, IShapeParameter movingShape, double clearance, bool inHole)
        {
            return (fixedShape, movingShape) switch
            {
                (LightLineParameter line, LightLineParameter otherLine) => ShapeIntersectionHelper.LineLineIntersectionExtended(line, otherLine, clearance),
                (LightLineParameter line, LightCurveParameter curve) => ShapeIntersectionHelper.LineCurveIntersectionExtended(line, curve, clearance),
                (LightCurveParameter curve, LightLineParameter line) => ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, line, clearance),
                (LightCurveParameter curve, LightCurveParameter otherCurve) => inHole
                    ? ShapeIntersectionHelper.CurveCurveInsideIntersectionExtended(curve, otherCurve, clearance)
                    : ShapeIntersectionHelper.CurveCurveIntersectionExtended(curve, otherCurve, clearance),
                (CircleParameter circle, LightLineParameter line) => ShapeIntersectionHelper.CircleLineIntersectionExtended(circle, line, clearance),
                (CircleParameter circle, LightCurveParameter curve) => inHole
                    ? ShapeIntersectionHelper.CircleCurveInsideIntersectionExtended(circle, curve, clearance)
                    : ShapeIntersectionHelper.CircleCurveIntersectionExtended(circle, curve, clearance),
                (LightLineParameter line, CircleParameter circle) => ShapeIntersectionHelper.LineCircleIntersectionExtended(line, circle, clearance),
                (LightCurveParameter curve, CircleParameter circle) => inHole
                    ? ShapeIntersectionHelper.CurveCircleInsideIntersectionExtended(curve, circle, clearance)
                    : ShapeIntersectionHelper.CurveCircleIntersectionExtended(curve, circle, clearance),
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

        public static ManualNestingCollisionResult ManualNestingCloseShapeIntersectsForCopyAsArray(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            return CheckManualNestingCollision(firstCloseShape, secondCloseShape, ManualNestingCheck.CopyAsArray);
        }

        public static ManualNestingCollisionResult ManualNestingCloseShapeIntersects(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            return CheckManualNestingCollision(firstCloseShape, secondCloseShape, ManualNestingCheck.Standard);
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

        private static CollisionStatus.IntersectionStatus CheckContainment(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(firstCloseShape.BoundingBox);
            foreach (IDrawObject drawingObject in firstCloseShape.CloseShapeParam.DrawingObjects)
            {
                List<IDrawObject> list = [];
                LineTool line = LineTool.GetLine(new LineParameter(unitPoint, ShapeHelper.GetStartPoint(drawingObject)));
                LineTool otherLine = LineTool.GetLine(new LineParameter(ShapeHelper.GetEndPoint(drawingObject), unitPoint));
                list.Add(line);
                list.Add(drawingObject);
                list.Add(otherLine);
                CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(list, secondCloseShape.CloseShapeParam.DrawingObjects);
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

        public static ManualNestingCollisionResult ManualNestingInsideCloseShapeIntersects(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            return CheckManualNestingCollision(firstCloseShape, secondCloseShape, ManualNestingCheck.Inside);
        }

        public static bool IsShapeIntersection(IReadOnlyList<CAMShapeTool> firstCamShapes, IReadOnlyList<CAMShapeTool> secondCamShapes)
        {
            return secondCamShapes.Any(camShape => firstCamShapes.Any(cAMShapeTool => ManualNestingCloseShapeIntersectsForCopyAsArray(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection));
        }

        public static bool IsShapeIntersection(IReadOnlyList<CloseShapeTool> firstCloseShapes, IReadOnlyList<CloseShapeTool> secondCloseShapes)
        {
            return secondCloseShapes.Any(secondCloseShape => firstCloseShapes.Any(firstCloseShape => ManualNestingCloseShapeIntersectsForCopyAsArray(firstCloseShape, secondCloseShape).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection));
        }

        private static ManualNestingCollisionResult ToNestingResult(CollisionStatus collisionStatus)
        {
            return collisionStatus.Intersection switch
            {
                CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection),
                CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection),
                CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside),
                _ => throw new ArgumentOutOfRangeException(nameof(collisionStatus)),
            };
        }

        public static bool LeadPointCloseShapeIntersectsOnly(CloseShapeTool closeShape, IShapeParameter shapeParameter, IShapeParameter otherShapeParameter)
        {
            ArgumentNullException.ThrowIfNull(shapeParameter);
            ArgumentNullException.ThrowIfNull(otherShapeParameter);
            IDrawObject item = shapeParameter is LineParameter
                ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParameter)
                : (shapeParameter is not ArcParameter) ? ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParameter) : ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParameter);
            IDrawObject drawObject = otherShapeParameter is LineParameter
                ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherShapeParameter)
                : (otherShapeParameter is not ArcParameter) ? ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParameter) : ShapeFactory.CreateShape(CommonEnums.EShape.Arc, otherShapeParameter);
            List<IDrawObject> list = [item, drawObject];
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            return LeadPointCloseShapeIntersectsOnly(closeShape, shapeParameter, otherShapeParameter, boundingRectangle);
        }

        public static bool LeadPointCloseShapeIntersectsOnly(CloseShapeTool closeShape, IShapeParameter shapeParameter, IShapeParameter otherShapeParameter, RectangleF overlap)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            ArgumentNullException.ThrowIfNull(shapeParameter);
            ArgumentNullException.ThrowIfNull(otherShapeParameter);
            IReadOnlyList<IShapeParameter> list = GetBoundaryCandidates(overlap, closeShape, GetSourceCircle(closeShape));
            return LeadPointCloseShapeIntersectsOnly(list, shapeParameter) || LeadPointCloseShapeIntersectsOnly(list, otherShapeParameter);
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

        public static ManualNestingCollisionResult ManualNestingCloseShapeIntersectsIncludingBevel(CloseShapeTool? offsettedPart, CloseShapeTool? closeShape, bool checkFixedOuter, bool checkMovingOuter)
        {
            ArgumentNullException.ThrowIfNull(offsettedPart);
            RectangleF currentLocation = offsettedPart.CurrentLocation;
            ArgumentNullException.ThrowIfNull(closeShape);
            RectangleF otherCurrentLocation = closeShape.CurrentLocation;
            if (!currentLocation.IntersectsWith(otherCurrentLocation))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            offsettedPart.UpdateLightLineCurveObjects();
            closeShape.UpdateLightLineCurveObjects();
            CloseShapeTool closeShapeTool = offsettedPart;
            CloseShapeTool boundary = closeShape;
            if (LoopHelper.HasLoops(offsettedPart))
            {
                List<IDrawObject> list = [.. offsettedPart.CloseShapeParam.DrawingObjects];
                _ = list.RemoveAll(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
                if (list != null && list.Count > 0)
                {
                    CloseShapeTool otherCloseShape = CloseShapeTool.CreateCloseShapeFromShapes(list)
                        ?? throw new InvalidOperationException("The intersected shape list must not be empty.");
                    otherCloseShape.IsOuterShape = offsettedPart.IsOuterShape;
                    closeShapeTool = otherCloseShape;
                    closeShapeTool.InvalidateContourRegion();
                }
            }
            if (LoopHelper.HasLoops(closeShape))
            {
                List<IDrawObject> drawObjects = [.. closeShape.CloseShapeParam.DrawingObjects];
                _ = drawObjects.RemoveAll(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
                if (drawObjects != null && drawObjects.Count > 0)
                {
                    CloseShapeTool thirdCloseShape = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects)
                        ?? throw new InvalidOperationException("The intersected shape list must not be empty.");
                    thirdCloseShape.IsOuterShape = offsettedPart.IsOuterShape;
                    boundary = thirdCloseShape;
                    boundary.InvalidateContourRegion();
                }
            }
            RectangleF overlap = GetInflatedOverlap(currentLocation, otherCurrentLocation);
            CircleParameter? fixedCircle = GetLightCircle(offsettedPart);
            CircleParameter? movingCircle = GetLightCircle(closeShape);
            if (fixedCircle != null && movingCircle != null)
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.CheckIntersection(
                    fixedCircle.CenterPoint, fixedCircle.Radius, movingCircle.CenterPoint, movingCircle.Radius));
            }
            if (fixedCircle != null)
            {
                IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, closeShape, movingCircle);
                if (FindBoundaryCollision([fixedCircle], movingBoundary, BoundaryCheck.IntersectionOnly) is { } collision)
                {
                    return ToNestingResult(collision);
                }
                if (IsFirstShapePointInside(closeShapeTool, closeShape, fixedCircle) && !checkFixedOuter && !checkMovingOuter)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (checkMovingOuter)
                {
                    bool flag = false;
                    bool hasOutsidePoint = false;
                    foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
                    {
                        if (!IsPointInside(closeShapeTool, drawingObject.ShapeParam.Points[0], fixedCircle))
                        {
                            hasOutsidePoint = true;
                        }
                        else
                        {
                            flag = true;
                        }
                        if (hasOutsidePoint && flag)
                        {
                            break;
                        }
                    }
                    if (hasOutsidePoint && flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                    if (hasOutsidePoint && !flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
                    }
                    if (!hasOutsidePoint && flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            if (movingCircle != null)
            {
                IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, offsettedPart, fixedCircle);
                if (FindBoundaryCollision(fixedBoundary, [movingCircle], BoundaryCheck.IntersectionOnly) is { } collision)
                {
                    return ToNestingResult(collision);
                }
                if (!checkFixedOuter && !checkMovingOuter && (IsFirstShapePointInside(closeShapeTool, closeShape, testedCircle: movingCircle) ||
                    IsFirstShapePointInside(boundary, offsettedPart, movingCircle)))
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (checkFixedOuter)
                {
                    bool hasInnerPoint = false;
                    bool hasOuterPoint = false;
                    foreach (IDrawObject otherDrawingObject in offsettedPart.CloseShapeParam.DrawingObjects)
                    {
                        if (!IsPointInside(boundary, otherDrawingObject.ShapeParam.Points[0], movingCircle))
                        {
                            hasOuterPoint = true;
                        }
                        else
                        {
                            hasInnerPoint = true;
                        }
                        if (hasOuterPoint && hasInnerPoint)
                        {
                            break;
                        }
                    }
                    if (hasOuterPoint && hasInnerPoint)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                    if (hasOuterPoint && !hasInnerPoint)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
                    }
                    if (!hasOuterPoint && hasInnerPoint)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            IReadOnlyList<IShapeParameter> fixedCandidates = GetBoundaryCandidates(overlap, offsettedPart, null);
            IReadOnlyList<IShapeParameter> movingCandidates = GetBoundaryCandidates(overlap, closeShape, null);
            if (FindBoundaryCollision(fixedCandidates, movingCandidates, BoundaryCheck.IntersectionOnly) is { } hit)
            {
                return ToNestingResult(hit);
            }
            if (!checkFixedOuter && !checkMovingOuter && (closeShapeTool.IsPointInside(closeShape.FirstShapePoint) || boundary.IsPointInside(offsettedPart.FirstShapePoint)))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
            }
            if (checkMovingOuter)
            {
                bool isMovingAllInside = true;
                bool hasMovingInside = false;
                foreach (IDrawObject secondDrawingObject in closeShape.CloseShapeParam.DrawingObjects)
                {
                    if (!closeShapeTool.IsPointInside(secondDrawingObject.ShapeParam.Points[0]))
                    {
                        isMovingAllInside = false;
                    }
                    else
                    {
                        hasMovingInside = true;
                    }
                }
                if (hasMovingInside && !isMovingAllInside)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                if (hasMovingInside && isMovingAllInside)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (checkFixedOuter && checkMovingOuter)
                {
                    CollisionStatus.IntersectionStatus intersectionStatus = CheckMutualContainment(offsettedPart, closeShape, checkFixedOuter, checkMovingOuter);
                    if (intersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                }
            }
            else if (checkFixedOuter)
            {
                bool isFixedAllInside = true;
                bool hasFixedInside = false;
                foreach (IDrawObject thirdDrawingObject in offsettedPart.CloseShapeParam.DrawingObjects)
                {
                    if (!boundary.IsPointInside(thirdDrawingObject.ShapeParam.Points[0]))
                    {
                        isFixedAllInside = false;
                    }
                    else
                    {
                        hasFixedInside = true;
                    }
                }
                if (hasFixedInside && !isFixedAllInside)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                if (hasFixedInside && isFixedAllInside)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (checkFixedOuter && checkMovingOuter)
                {
                    CollisionStatus.IntersectionStatus otherIntersectionStatus = CheckMutualContainment(offsettedPart, closeShape, checkFixedOuter, checkMovingOuter);
                    if (otherIntersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                }
            }
            return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

        private static CollisionStatus.IntersectionStatus CheckMutualContainment(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, bool checkFixedOuter, bool checkMovingOuter)
        {
            if (checkFixedOuter && checkMovingOuter)
            {
                CollisionStatus.IntersectionStatus intersectionStatus = CheckContainment(firstCloseShape, secondCloseShape);
                CollisionStatus.IntersectionStatus otherIntersectionStatus = CheckContainment(secondCloseShape, firstCloseShape);
                return intersectionStatus != CollisionStatus.IntersectionStatus.Intersection && otherIntersectionStatus != CollisionStatus.IntersectionStatus.Intersection
                    ? CollisionStatus.IntersectionStatus.NoIntersection
                    : CollisionStatus.IntersectionStatus.Intersection;
            }
            return CollisionStatus.IntersectionStatus.NoIntersection;
        }

        public static bool IsShapeIntersectionForCopyAsArray(IReadOnlyList<CloseShapeTool> firstCloseShapes, IReadOnlyList<CloseShapeTool> secondCloseShapes)
        {
            ArgumentNullException.ThrowIfNull(firstCloseShapes);
            ArgumentNullException.ThrowIfNull(secondCloseShapes);
            foreach (CloseShapeTool fixedContour in secondCloseShapes)
            {
                (CloseShapeTool primaryFixed, bool checkFixedOuter) = GetCopyContours(fixedContour);
                foreach (CloseShapeTool movingContour in firstCloseShapes)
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

        public static bool CheckIntersectionForBothCloseShapes(CloseShapeTool closeShape)
        {
            return BevelShapeHelper.IsBevelAppliedOnEdges(closeShape);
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

        private static ManualNestingCollisionResult CheckCopyContainment(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, bool checkFixedOuter, bool checkMovingOuter)
        {
            RectangleF currentLocation = firstCloseShape.CurrentLocation;
            RectangleF otherCurrentLocation = secondCloseShape.CurrentLocation;
            if (!currentLocation.IntersectsWith(otherCurrentLocation))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            RectangleF overlap = GetInflatedOverlap(currentLocation, otherCurrentLocation);
            CircleParameter? fixedCircle = GetManualNestingCircle(firstCloseShape, ManualNestingCheck.CopyAsArray);
            CircleParameter? movingCircle = GetManualNestingCircle(secondCloseShape, ManualNestingCheck.CopyAsArray);
            if (fixedCircle != null && movingCircle != null)
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.CheckIntersection(
                    fixedCircle.CenterPoint, fixedCircle.Radius, movingCircle.CenterPoint, movingCircle.Radius));
            }
            if (fixedCircle != null)
            {
                IReadOnlyList<IShapeParameter> movingBoundary = GetBoundaryCandidates(overlap, secondCloseShape, movingCircle);
                if (FindBoundaryCollision([fixedCircle], movingBoundary, BoundaryCheck.IntersectionOnly) is { } collision)
                {
                    return ToNestingResult(collision);
                }
                if (IsFirstShapePointInside(firstCloseShape, secondCloseShape, fixedCircle) && !checkFixedOuter && !checkMovingOuter)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (checkMovingOuter)
                {
                    bool flag = false;
                    bool hasOutsidePoint = false;
                    foreach (IDrawObject drawingObject in secondCloseShape.CloseShapeParam.DrawingObjects)
                    {
                        if (!IsPointInside(firstCloseShape, drawingObject.ShapeParam.Points[0], fixedCircle))
                        {
                            hasOutsidePoint = true;
                        }
                        else
                        {
                            flag = true;
                        }
                        if (hasOutsidePoint && flag)
                        {
                            break;
                        }
                    }
                    if (hasOutsidePoint && flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                    if (hasOutsidePoint && !flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
                    }
                    if (!hasOutsidePoint && flag)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            if (movingCircle != null)
            {
                IReadOnlyList<IShapeParameter> fixedBoundary = GetBoundaryCandidates(overlap, firstCloseShape, fixedCircle);
                if (FindBoundaryCollision(fixedBoundary, [movingCircle], BoundaryCheck.IntersectionOnly) is { } collision)
                {
                    return ToNestingResult(collision);
                }
                if (IsFirstShapePointInside(firstCloseShape, secondCloseShape, testedCircle: movingCircle) && !checkFixedOuter && !checkMovingOuter)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (checkFixedOuter)
                {
                    bool hasInnerPoint = false;
                    bool hasOuterPoint = false;
                    foreach (IDrawObject otherDrawingObject in firstCloseShape.CloseShapeParam.DrawingObjects)
                    {
                        if (!IsPointInside(secondCloseShape, otherDrawingObject.ShapeParam.Points[0], movingCircle))
                        {
                            hasOuterPoint = true;
                        }
                        else
                        {
                            hasInnerPoint = true;
                        }
                        if (hasOuterPoint && hasInnerPoint)
                        {
                            break;
                        }
                    }
                    if (hasOuterPoint && hasInnerPoint)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                    if (hasOuterPoint && !hasInnerPoint)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
                    }
                    if (!hasOuterPoint && hasInnerPoint)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            IReadOnlyList<IShapeParameter> fixedCandidates = GetBoundaryCandidates(overlap, firstCloseShape, null);
            IReadOnlyList<IShapeParameter> movingCandidates = GetBoundaryCandidates(overlap, secondCloseShape, null);
            if (FindBoundaryCollision(fixedCandidates, movingCandidates, BoundaryCheck.IntersectionOnly) is { } hit)
            {
                return ToNestingResult(hit);
            }
            if (!checkFixedOuter && !checkMovingOuter && (firstCloseShape.IsPointInside(secondCloseShape.FirstShapePoint) || secondCloseShape.IsPointInside(firstCloseShape.FirstShapePoint)))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
            }
            if (checkMovingOuter)
            {
                bool isMovingAllInside = true;
                bool hasMovingInside = false;
                foreach (IDrawObject secondDrawingObject in secondCloseShape.CloseShapeParam.DrawingObjects)
                {
                    if (!firstCloseShape.IsPointInside(secondDrawingObject.ShapeParam.Points[0]))
                    {
                        isMovingAllInside = false;
                    }
                    else
                    {
                        hasMovingInside = true;
                    }
                }
                if (hasMovingInside && !isMovingAllInside)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                if (hasMovingInside && isMovingAllInside)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (checkFixedOuter && checkMovingOuter)
                {
                    CollisionStatus.IntersectionStatus intersectionStatus = CheckMutualContainment(firstCloseShape, secondCloseShape, checkFixedOuter, checkMovingOuter);
                    if (intersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                }
            }
            else if (checkFixedOuter)
            {
                bool isFixedAllInside = true;
                bool hasFixedInside = false;
                foreach (IDrawObject thirdDrawingObject in firstCloseShape.CloseShapeParam.DrawingObjects)
                {
                    if (!secondCloseShape.IsPointInside(thirdDrawingObject.ShapeParam.Points[0]))
                    {
                        isFixedAllInside = false;
                    }
                    else
                    {
                        hasFixedInside = true;
                    }
                }
                if (hasFixedInside && !isFixedAllInside)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                if (hasFixedInside && isFixedAllInside)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                if (checkFixedOuter && checkMovingOuter)
                {
                    CollisionStatus.IntersectionStatus otherIntersectionStatus = CheckMutualContainment(firstCloseShape, secondCloseShape, checkFixedOuter, checkMovingOuter);
                    if (otherIntersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
                    }
                }
            }
            return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

    }
}
