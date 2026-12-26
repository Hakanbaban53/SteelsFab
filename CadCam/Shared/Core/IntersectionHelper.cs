using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class IntersectionHelper
    {
        public enum IntersectionResult
        {
            Intersection,
            NoIntersection,
            Parallel
        }

        public static CollisionStatus CheckIntersection(IReadOnlyList<IDrawObject> drawObjects, IReadOnlyList<IDrawObject> drawingObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            ArgumentNullException.ThrowIfNull(drawingObjects);
            List<IDrawObject> list = [.. drawObjects];
            List<IDrawObject> otherDrawObjects = [.. drawingObjects];
            List<IDrawObject> thirdDrawObjects = [];
            List<IDrawObject> fourthDrawObjects = [];
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject otherDrawObject = list[i];
                Graphics.Geometry.RectangleF boundingRect = otherDrawObject.GetBoundingRect();
                for (int j = 0; j < otherDrawObjects.Count; j++)
                {
                    IDrawObject thirdDrawObject = otherDrawObjects[j];
                    Graphics.Geometry.RectangleF otherBoundingRect = thirdDrawObject.GetBoundingRect();
                    if (RectangleHelper.IntersectsWithHavingZeroHeightOrWidth(boundingRect, otherBoundingRect) || boundingRect.IntersectsWith(otherBoundingRect) || boundingRect.ContainsIn4Precision(otherBoundingRect))
                    {
                        if (!thirdDrawObjects.Exists(fourthDrawObject => fourthDrawObject == otherDrawObject))
                        {
                            thirdDrawObjects.Add(otherDrawObject);
                            if (list.Count > 0 && i < list.Count)
                            {
                                list.RemoveAt(i);
                                i--;
                            }
                        }
                        if (!fourthDrawObjects.Exists(fourthDrawObject => fourthDrawObject == thirdDrawObject))
                        {
                            fourthDrawObjects.Add(thirdDrawObject);
                            if (otherDrawObjects.Count > 0 && j < otherDrawObjects.Count)
                            {
                                otherDrawObjects.RemoveAt(j);
                                j--;
                            }
                        }
                    }
                    if (list.Count == 0 || otherDrawObjects.Count == 0)
                    {
                        break;
                    }
                }
                if (list.Count == 0 || otherDrawObjects.Count == 0)
                {
                    break;
                }
            }
            for (int num = 0; num < thirdDrawObjects.Count; num++)
            {
                IDrawObject drawObject = thirdDrawObjects[num];
                for (int index = 0; index < fourthDrawObjects.Count; index++)
                {
                    IDrawObject secondDrawObject = fourthDrawObjects[index];
                    CollisionStatus? collisionStatus = CheckIntersection(drawObject, secondDrawObject);
                    if (collisionStatus is null)
                    {
                        continue;
                    }

                    if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        if (CheckObjectsIntersectingOrConnected(drawObject, secondDrawObject))
                        {
                            return collisionStatus;
                        }
                    }
                    else
                    {
                        if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            continue;
                        }
                        if ((drawObject.ObjectType != CommonEnums.EShape.Arc && drawObject.ObjectType != CommonEnums.EShape.Curve) || (secondDrawObject.ObjectType != CommonEnums.EShape.Arc && secondDrawObject.ObjectType != CommonEnums.EShape.Curve))
                        {
                            if (drawObject is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter firstLine }
                                && secondDrawObject is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter secondLine }
                                && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore && secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                            {
                                CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(firstLine, secondLine);
                                if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                                {
                                    return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                                }
                            }
                        }
                        else
                        {
                            CurveParameter? firstCurve = drawObject is ArcTool firstArc
                                ? ArcHelper.ConvertArcToCurve(firstArc).CurveParam : (drawObject.Clone() as CurveTool)?.CurveParam;
                            CurveParameter? secondCurve = secondDrawObject is ArcTool secondArc
                                ? ArcHelper.ConvertArcToCurve(secondArc).CurveParam : (secondDrawObject.Clone() as CurveTool)?.CurveParam;
                            if (firstCurve != null && secondCurve != null
                                && (ArcHelper.IsPointOnCurve(firstCurve, secondCurve.ArcCenter) || ArcHelper.IsPointOnCurve(secondCurve, firstCurve.ArcCenter)))
                            {
                                return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                            }
                        }
                    }
                }
            }
            return new CollisionStatus();
        }

        public static CollisionStatus? CheckIntersection(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject)
        {
            IDrawObject? first = firstDrawObject is ArcTool firstArc ? ArcHelper.ConvertArcToCurve(firstArc) : firstDrawObject;
            IDrawObject? second = secondDrawObject is ArcTool secondArc ? ArcHelper.ConvertArcToCurve(secondArc) : secondDrawObject;
            double tolerance = CommonConstants.IntersectionTestTolerance;
            return (first, second) switch
            {
                (LineTool line, LineTool other) => LineLineIntersection(line.LineParam, other.LineParam, CommonConstants.LineIntersectionTolerance),
                (LineTool line, CurveTool curve) => LineCurveIntersection(line.LineParam, curve.CurveParam, tolerance),
                (LineTool line, CircleTool circle) => LineCircleIntersection(line.LineParam, circle.CircleParam, tolerance),
                (LineTool line, EllipseTool ellipse) => LineEllipseIntersection(line, ellipse, checkForSegmentOnly: true).CollisionStatus,
                (CurveTool curve, LineTool line) => CurveLineIntersection(curve.CurveParam, line.LineParam, tolerance),
                (CurveTool curve, CurveTool other) => CurveCurveIntersection(curve.CurveParam, other.CurveParam, tolerance),
                (CurveTool curve, CircleTool circle) => CurveCircleIntersection(curve.CurveParam, circle.CircleParam, tolerance),
                (CircleTool circle, LineTool line) => CircleLineIntersection(circle.CircleParam, line.LineParam, tolerance),
                (CircleTool circle, CurveTool curve) => CircleCurveIntersection(circle.CircleParam, curve.CurveParam, tolerance),
                (CircleTool circle, CircleTool other) => CircleCircleIntersection(circle.CircleParam, other.CircleParam, tolerance),
                (EllipseTool ellipse, LineTool line) => LineEllipseIntersection(line, ellipse, checkForSegmentOnly: true).CollisionStatus,
                _ => null
            };
        }

        public static CollisionStatus? QuickCheckIntersectionOnly(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, double tolerance)
        {
            return (firstDrawObject, secondDrawObject) switch
            {
                (LineTool line, LineTool other) => QuickLineLineIntersectionOnly(line.LineParam, other.LineParam, tolerance),
                (LineTool line, CurveTool curve) => QuickLineCurveIntersection(line.LineParam, curve.CurveParam, tolerance),
                (LineTool line, CircleTool circle) => QuickLineCircleIntersectionOnly(line.LineParam, circle.CircleParam),
                (LineTool line, EllipseTool ellipse) => QuickLineEllipseIntersectionOnly(line, ellipse, checkForSegmentOnly: true),
                (LineTool line, RectangleTool rectangle) => QuickLineRectangleIntersectionOnly(line.LineParam, rectangle.RectangleParam, tolerance),
                (RectangleTool rectangle, LineTool line) => QuickLineRectangleIntersectionOnly(line.LineParam, rectangle.RectangleParam, tolerance),
                (CurveTool curve, LineTool line) => QuickCurveLineIntersectionOnly(curve.CurveParam, line.LineParam, tolerance),
                (CurveTool curve, CurveTool other) => QuickCurveCurveIntersectionOnly(curve.CurveParam, other.CurveParam, tolerance),
                (CurveTool curve, CircleTool circle) => QuickCurveCircleIntersectionOnly(curve.CurveParam, circle.CircleParam, tolerance),
                (CircleTool circle, LineTool line) => QuickCircleLineIntersectionOnly(circle.CircleParam, line.LineParam),
                (CircleTool circle, CurveTool curve) => QuickCircleCurveIntersectionOnly(circle.CircleParam, curve.CurveParam, tolerance),
                (CircleTool circle, CircleTool other) => QuickCircleCircleIntersectionOnly(circle.CircleParam, other.CircleParam),
                (EllipseTool ellipse, LineTool line) => QuickLineEllipseIntersectionOnly(line, ellipse, checkForSegmentOnly: true),
                _ => null
            };
        }

        public static bool CheckObjectsIntersectingOrConnected(IDrawObject firstDrawObject, IDrawObject secondDrawObject, double connectionTolerance = 0.01)
        {
            return (firstDrawObject, secondDrawObject) switch
            {
                ({ ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve },
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line }) =>
                    LineCurveIntersectionOrConnected(line, curve, connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve },
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }) =>
                    CurveCurveIntersectionOrConnected(curve, arc.GetCurveParameter(), connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line },
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter other }) =>
                    LineLineIntersectionOrConnected(line, other, connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line },
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }) =>
                    LineCurveIntersectionOrConnected(line, arc.GetCurveParameter(), connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc },
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line }) =>
                    LineCurveIntersectionOrConnected(line, arc.GetCurveParameter(), connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc },
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter other }) =>
                    CurveCurveIntersectionOrConnected(arc.GetCurveParameter(), other.GetCurveParameter(), connectionTolerance),
                _ => false
            };
        }

        public static bool LineLineIntersectionOrConnected(LineParameter firstLineParameter, LineParameter secondLineParameter, double connectionTolerance = 0.01)
        {
            UnitPoint iP = UnitPoint.Empty;
            if (LineLineIntersection(firstLineParameter, secondLineParameter, CommonConstants.IntersectionTestTolerance, ref iP) != 0)
            {
                CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(firstLineParameter, secondLineParameter);
                if (lineOverLapType == CommonEnums.LineOverLapType.NoOverlap)
                {
                    LineTool line = LineTool.GetLine(firstLineParameter);
                    LineTool otherLine = LineTool.GetLine(secondLineParameter);
                    if (ShapeHelper.IsObjectsConnected(line, otherLine, connectionTolerance))
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }

        public static bool LineCurveIntersectionOrConnected(LineParameter firstLineParameter, CurveParameter secondCurveParameter, double connectionTolerance = 0.01)
        {
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num = CurveLineIntersection(secondCurveParameter, firstLineParameter, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
            if (num != 0)
            {
                if (num > 1)
                {
                    return true;
                }
                LineTool line = LineTool.GetLine(firstLineParameter);
                CurveTool curve = CurveTool.GetCurve(secondCurveParameter);
                return !ShapeHelper.IsObjectsConnected(line, curve, connectionTolerance);
            }
            return false;
        }

        public static bool CurveCurveIntersectionOrConnected(CurveParameter firstCurveParameter, CurveParameter secondCurveParameter, double connectionTolerance = 0.01)
        {
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num = CurveCurveIntersection(firstCurveParameter, secondCurveParameter, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
            if (num != 0)
            {
                if (num > 1)
                {
                    ArgumentNullException.ThrowIfNull(firstCurveParameter);
                    double firstOnFirst = LineHelper.LineAngle(firstCurveParameter.CenterPoint, iP);
                    double secondOnFirst = LineHelper.LineAngle(firstCurveParameter.CenterPoint, iP2);
                    ArgumentNullException.ThrowIfNull(secondCurveParameter);
                    double firstOnSecond = LineHelper.LineAngle(secondCurveParameter.CenterPoint, iP);
                    double secondOnSecond = LineHelper.LineAngle(secondCurveParameter.CenterPoint, iP2);
                    double angleTolerance = 0.1;
                    if (!IsSharedArcEnd(firstCurveParameter.StartAngle, firstCurveParameter.EndAngle, firstOnFirst, secondOnFirst, angleTolerance) || !IsSharedArcEnd(secondCurveParameter.StartAngle, secondCurveParameter.EndAngle, firstOnSecond, secondOnSecond, angleTolerance))
                    {
                        return true;
                    }
                }
                CurveTool curve = CurveTool.GetCurve(firstCurveParameter);
                CurveTool otherCurve = CurveTool.GetCurve(secondCurveParameter);
                return !ShapeHelper.IsObjectsConnected(curve, otherCurve, connectionTolerance);
            }
            return false;
        }

        private static bool IsSharedArcEnd(double startAngle, double endAngle, double firstAngle, double secondAngle, double tolerance)
        {
            return (startAngle.EqualsInPrecision(firstAngle, tolerance) && startAngle.EqualsInPrecision(secondAngle, tolerance)) || (endAngle.EqualsInPrecision(firstAngle, tolerance) && endAngle.EqualsInPrecision(secondAngle, tolerance));
        }

        public static CollisionStatus CheckIntersection(UnitPoint firstCenter, double firstRadius, UnitPoint secondCenter, double secondRadius, double clearance)
        {
            CollisionStatus collisionStatus = new();
            if (firstCenter.X == secondCenter.X && firstCenter.Y == secondCenter.Y && firstRadius == secondRadius)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                collisionStatus.CollisionRemovalDistanceY = (firstRadius * 2.0) + clearance;
                return collisionStatus;
            }
            double num = secondCenter.Y - firstCenter.Y;
            double deltaX = secondCenter.X - firstCenter.X;
            double radiusSum = firstRadius + secondRadius;
            double deltaXSquared = deltaX * deltaX;
            double deltaYSquared = num * num;
            double distanceSquared = deltaXSquared + deltaYSquared;
            double radiusSumSquared = radiusSum * radiusSum;
            if (distanceSquared <= radiusSumSquared)
            {
                double overlapHeight = Math.Sqrt(radiusSumSquared - deltaXSquared);
                double radiusDifference = Math.Abs(firstRadius - secondRadius);
                double centerDistance = Math.Abs(PointHelper.Distance(firstCenter, secondCenter));
                collisionStatus.Intersection = (!(centerDistance < radiusDifference)) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside;
                collisionStatus.CollisionRemovalDistanceY = overlapHeight + clearance;
            }
            else
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CheckIntersection(UnitPoint center, double radius, UnitPoint segmentStart, UnitPoint segmentEnd, double clearance)
        {
            CollisionStatus? collisionStatus = null;
            double num = 0.0;
            double removalDistance = 0.0;
            while (true)
            {
                UnitPoint otherUnitPoint = default;
                UnitPoint secondUnitPoint = default;
                CollisionStatus otherCollisionStatus = IntersectCircleWithSegment(center, radius, segmentStart, segmentEnd, ref otherUnitPoint, ref secondUnitPoint);
                if (collisionStatus == null)
                {
                    CollisionStatus secondCollisionStatus = new()
                    {
                        Intersection = otherCollisionStatus.Intersection
                    };
                    collisionStatus = secondCollisionStatus;
                }
                if (otherCollisionStatus.Intersection == CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    break;
                }
                UnitPoint thirdUnitPoint = default;
                UnitPoint fourthUnitPoint = default;
                UnitPoint firstHit = default;
                UnitPoint secondHit = default;
                UnitPoint otherFirstHit = default;
                UnitPoint otherSecondHit = default;
                double endDegrees = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(center, otherUnitPoint, 0.0)));
                double startDegrees = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(center, secondUnitPoint, 0.0)));
                if (endDegrees >= 0.0 && endDegrees <= 180.0 && startDegrees >= 0.0 && startDegrees <= 180.0)
                {
                    UnitPoint otherSecondUnitPoint = default;
                    bool flag = false;
                    bool hasHit = false;
                    bool needsCheck = true;
                    if (otherUnitPoint.X == segmentStart.X && otherUnitPoint.Y == segmentStart.Y)
                    {
                        flag = true;
                    }
                    if (secondUnitPoint.X == segmentStart.X && secondUnitPoint.Y == segmentStart.Y)
                    {
                        hasHit = true;
                    }
                    if (otherUnitPoint.X == segmentEnd.X && otherUnitPoint.Y == segmentEnd.Y)
                    {
                        flag = true;
                    }
                    if (secondUnitPoint.X == segmentEnd.X && secondUnitPoint.Y == segmentEnd.Y)
                    {
                        hasHit = true;
                    }
                    if (flag && !hasHit)
                    {
                        double firstDistance = 0.0;
                        double secondDistance = 0.0;
                        UnitPoint otherSegmentStart = otherUnitPoint;
                        otherSecondUnitPoint.X = otherUnitPoint.X;
                        otherSecondUnitPoint.Y = otherUnitPoint.Y + (radius * 2.0);
                        CollisionStatus thirdCollisionStatus = IntersectCircleWithSegment(center, radius, otherSegmentStart, otherSecondUnitPoint, ref thirdUnitPoint, ref fourthUnitPoint);
                        if (thirdCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            firstDistance = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        UnitPoint secondSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        CollisionStatus fourthCollisionStatus = IntersectCircleWithSegment(center, radius, secondSegmentStart, new UnitPoint(secondSegmentStart.X, secondSegmentStart.Y + (radius * 2.0)), ref otherFirstHit, ref otherSecondHit);
                        if (fourthCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            secondDistance = PointHelper.Distance(otherFirstHit, otherSecondHit);
                        }
                        otherCollisionStatus.CollisionRemovalDistanceY = (firstDistance < secondDistance) ? secondDistance : firstDistance;
                    }
                    else if (hasHit && !flag)
                    {
                        double thirdDistance = 0.0;
                        double fourthDistance = 0.0;
                        UnitPoint thirdSegmentStart = secondUnitPoint;
                        otherSecondUnitPoint.X = secondUnitPoint.X;
                        otherSecondUnitPoint.Y = secondUnitPoint.Y + (radius * 2.0);
                        CollisionStatus fifthCollisionStatus = IntersectCircleWithSegment(center, radius, thirdSegmentStart, otherSecondUnitPoint, ref thirdUnitPoint, ref fourthUnitPoint);
                        if (fifthCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            thirdDistance = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        UnitPoint fourthSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        CollisionStatus sixthCollisionStatus = IntersectCircleWithSegment(center, radius, fourthSegmentStart, new UnitPoint(fourthSegmentStart.X, fourthSegmentStart.Y + (radius * 2.0)), ref otherFirstHit, ref otherSecondHit);
                        if (sixthCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            fourthDistance = PointHelper.Distance(otherFirstHit, otherSecondHit);
                        }
                        otherCollisionStatus.CollisionRemovalDistanceY = (thirdDistance < fourthDistance) ? fourthDistance : thirdDistance;
                    }
                    else if (hasHit)
                    {
                        double fifthDistance = 0.0;
                        double sixthDistance = 0.0;
                        UnitPoint fifthSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        if (PointHelper.Distance(center, otherUnitPoint) < radius)
                        {
                            _ = IntersectCircleWithSegment(center, radius, otherUnitPoint, new UnitPoint(otherUnitPoint.X, otherUnitPoint.Y + (radius * 2.0)), ref thirdUnitPoint, ref fourthUnitPoint);
                            fifthDistance = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        if (PointHelper.Distance(center, secondUnitPoint) < radius)
                        {
                            _ = IntersectCircleWithSegment(center, radius, secondUnitPoint, new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y + (radius * 2.0)), ref otherFirstHit, ref otherSecondHit);
                            sixthDistance = PointHelper.Distance(otherFirstHit, otherSecondHit);
                        }
                        _ = IntersectCircleWithSegment(center, radius, fifthSegmentStart, new UnitPoint(fifthSegmentStart.X, fifthSegmentStart.Y + (radius * 2.0)), ref firstHit, ref secondHit);
                        double hitDistance = PointHelper.Distance(firstHit, secondHit);
                        if (removalDistance != 0.0 && hitDistance > removalDistance)
                        {
                            hitDistance = 0.0;
                            needsCheck = false;
                        }
                        double collisionRemovalDistanceY = (fifthDistance >= sixthDistance) ? fifthDistance : sixthDistance;
                        if (collisionRemovalDistanceY < hitDistance)
                        {
                            collisionRemovalDistanceY = hitDistance;
                        }
                        otherCollisionStatus.CollisionRemovalDistanceY = collisionRemovalDistanceY;
                    }
                    else if (otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                    {
                        if (segmentStart.Y != segmentEnd.Y)
                        {
                            otherCollisionStatus.CollisionRemovalDistanceY = (segmentStart.Y > segmentEnd.Y) ? PointHelper.Distance(segmentEnd, otherUnitPoint) : PointHelper.Distance(segmentStart, otherUnitPoint);
                        }
                        needsCheck = false;
                    }
                    else
                    {
                        UnitPoint sixthSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        _ = IntersectCircleWithSegment(center, radius, sixthSegmentStart, new UnitPoint(sixthSegmentStart.X, sixthSegmentStart.Y + (radius * 2.0)), ref firstHit, ref secondHit);
                        otherCollisionStatus.CollisionRemovalDistanceY = PointHelper.Distance(firstHit, secondHit);
                    }
                    if (needsCheck)
                    {
                        segmentStart.X = segmentStart.X;
                        segmentStart.Y = segmentStart.Y + otherCollisionStatus.CollisionRemovalDistanceY + 1.0;
                        segmentEnd.Y = segmentEnd.Y + otherCollisionStatus.CollisionRemovalDistanceY + 1.0;
                        num += otherCollisionStatus.CollisionRemovalDistanceY;
                        removalDistance = otherCollisionStatus.CollisionRemovalDistanceY;
                        continue;
                    }
                    num += otherCollisionStatus.CollisionRemovalDistanceY;
                    break;
                }
                double seventhDistance = 0.0;
                double eighthDistance = 0.0;
                UnitPoint seventhSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                if (endDegrees > 180.0)
                {
                    _ = IntersectCircleWithSegment(center, radius, otherUnitPoint, new UnitPoint(otherUnitPoint.X, otherUnitPoint.Y + (radius * 2.0)), ref thirdUnitPoint, ref fourthUnitPoint);
                    seventhDistance = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                }
                if (startDegrees > 180.0)
                {
                    _ = IntersectCircleWithSegment(center, radius, secondUnitPoint, new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y + (radius * 2.0)), ref otherFirstHit, ref otherSecondHit);
                    eighthDistance = PointHelper.Distance(otherFirstHit, otherSecondHit);
                }
                _ = IntersectCircleWithSegment(center, radius, seventhSegmentStart, new UnitPoint(seventhSegmentStart.X, seventhSegmentStart.Y + (radius * 2.0)), ref firstHit, ref secondHit);
                double secondHitDistance = PointHelper.Distance(firstHit, secondHit);
                double largestDistance = (seventhDistance >= eighthDistance) ? seventhDistance : eighthDistance;
                if (largestDistance < secondHitDistance)
                {
                    largestDistance = secondHitDistance;
                }
                otherCollisionStatus.CollisionRemovalDistanceY = largestDistance;
                bool needsSecondCheck = true;
                if (otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                {
                    if (segmentStart.Y == segmentEnd.Y)
                    {
                        needsSecondCheck = false;
                    }
                    else if (segmentEnd.Y >= otherUnitPoint.Y && segmentStart.Y >= otherUnitPoint.Y)
                    {
                        needsSecondCheck = false;
                    }
                }
                if (needsSecondCheck)
                {
                    segmentStart.X = segmentStart.X;
                    segmentStart.Y = segmentStart.Y + otherCollisionStatus.CollisionRemovalDistanceY + 1.0;
                    segmentEnd.Y = segmentEnd.Y + otherCollisionStatus.CollisionRemovalDistanceY + 1.0;
                    num += otherCollisionStatus.CollisionRemovalDistanceY;
                    removalDistance = otherCollisionStatus.CollisionRemovalDistanceY;
                    continue;
                }
                num += otherCollisionStatus.CollisionRemovalDistanceY;
                break;
            }
            if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
            {
                collisionStatus.CollisionRemovalDistanceY = num + clearance + 2.0;
            }
            return collisionStatus;
        }

        private static CollisionStatus IntersectCircleWithSegment(UnitPoint center, double radius, UnitPoint segmentStart, UnitPoint segmentEnd, ref UnitPoint firstHit, ref UnitPoint secondHit)
        {
            double num = Math.Round(center.X, 3);
            double roundedCenterY = Math.Round(center.Y, 3);
            double roundedSegmentStartX = Math.Round(segmentStart.X, 3);
            double roundedSegmentStartY = Math.Round(segmentStart.Y, 3);
            double roundedSegmentEndX = Math.Round(segmentEnd.X, 3);
            double roundedSegmentEndY = Math.Round(segmentEnd.Y, 3);
            CollisionStatus collisionStatus = new();
            double deltaX = roundedSegmentEndX - roundedSegmentStartX;
            double deltaY = roundedSegmentEndY - roundedSegmentStartY;
            double quadraticA = (deltaX * deltaX) + (deltaY * deltaY);
            double quadraticB = 2.0 * ((deltaX * (roundedSegmentStartX - num)) + (deltaY * (roundedSegmentStartY - roundedCenterY)));
            double quadraticC = ((roundedSegmentStartX - num) * (roundedSegmentStartX - num)) + ((roundedSegmentStartY - roundedCenterY) * (roundedSegmentStartY - roundedCenterY)) - (radius * radius);
            double discriminant = (quadraticB * quadraticB) - (4.0 * quadraticA * quadraticC);
            if ((quadraticA <= 1E-07) | (Math.Round(discriminant, 3) < 0.0))
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
            }
            else if (discriminant == 0.0)
            {
                double root = (0.0 - quadraticB) / (2.0 * quadraticA);
                if (root is >= 0.0 and <= 1.0)
                {
                    firstHit.X = roundedSegmentStartX + (root * deltaX);
                    firstHit.Y = roundedSegmentStartY + (root * deltaY);
                    secondHit = firstHit;
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
                else
                {
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
                }
            }
            else
            {
                bool flag = false;
                bool hasSecondHit = false;
                double secondRoot = (0.0 - quadraticB + Math.Sqrt(Math.Round(discriminant, 3))) / (2.0 * quadraticA);
                if (secondRoot is >= 0.0 and <= 1.0)
                {
                    flag = true;
                    firstHit.X = roundedSegmentStartX + (secondRoot * deltaX);
                    firstHit.Y = roundedSegmentStartY + (secondRoot * deltaY);
                }
                else
                {
                    firstHit.X = segmentEnd.X;
                    firstHit.Y = segmentEnd.Y;
                }
                secondRoot = (0.0 - quadraticB - Math.Sqrt(Math.Round(discriminant, 3))) / (2.0 * quadraticA);
                if (secondRoot is >= 0.0 and <= 1.0)
                {
                    hasSecondHit = true;
                    secondHit.X = roundedSegmentStartX + (secondRoot * deltaX);
                    secondHit.Y = roundedSegmentStartY + (secondRoot * deltaY);
                }
                else
                {
                    secondHit.X = segmentStart.X;
                    secondHit.Y = segmentStart.Y;
                }
                if (!flag && !hasSecondHit)
                {
                    double firstHitDistance = Math.Round(PointHelper.Distance(center, firstHit));
                    double secondHitDistance = Math.Round(PointHelper.Distance(center, secondHit));
                    radius = Math.Round(radius);
                    collisionStatus.Intersection = (firstHitDistance <= radius && !(secondHitDistance > radius)) ? CollisionStatus.IntersectionStatus.IsInside : ((!(firstHitDistance > radius) || secondHitDistance <= radius) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.NoIntersection);
                }
                else
                {
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
            }
            return collisionStatus;
        }

        public static CollisionStatus CheckIntersection(UnitPoint segmentStart, UnitPoint segmentEnd, UnitPoint center, double radius, double clearance)
        {
            CollisionStatus? collisionStatus = null;
            double num = 0.0;
            double removalDistance = 0.0;
            int hitCount = 0;
            UnitPoint movedCenter = center;
            while (true)
            {
                UnitPoint otherUnitPoint = default;
                UnitPoint secondUnitPoint = default;
                hitCount++;
                CollisionStatus otherCollisionStatus = IntersectCircleWithSegment(center, radius, segmentStart, segmentEnd, ref otherUnitPoint, ref secondUnitPoint);
                if (collisionStatus == null)
                {
                    CollisionStatus secondCollisionStatus = new()
                    {
                        Intersection = otherCollisionStatus.Intersection
                    };
                    collisionStatus = secondCollisionStatus;
                    if (otherCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection && segmentStart.X == segmentEnd.X && otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                    {
                        num = PointHelper.Distance(otherUnitPoint, (segmentStart.Y > segmentEnd.Y) ? segmentStart : segmentEnd);
                        break;
                    }
                }
                if (otherCollisionStatus.Intersection == CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    break;
                }
                UnitPoint thirdUnitPoint = default;
                UnitPoint fourthUnitPoint = default;
                UnitPoint firstHit = default;
                UnitPoint secondHit = default;
                UnitPoint otherFirstHit = default;
                UnitPoint otherSecondHit = default;
                double endDegrees = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(center, otherUnitPoint, 0.0)));
                double startDegrees = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(center, secondUnitPoint, 0.0)));
                if ((endDegrees >= 180.0 && endDegrees <= 360.0 && startDegrees >= 180.0 && startDegrees <= 360.0) || (Math.Round(endDegrees) == 0.0 && Math.Round(startDegrees) == 0.0))
                {
                    UnitPoint otherSecondUnitPoint = default;
                    bool flag = false;
                    bool hasHit = false;
                    bool needsCheck = true;
                    if (otherUnitPoint.X == segmentStart.X && otherUnitPoint.Y == segmentStart.Y)
                    {
                        flag = true;
                    }
                    if (secondUnitPoint.X == segmentStart.X && secondUnitPoint.Y == segmentStart.Y)
                    {
                        hasHit = true;
                    }
                    if (otherUnitPoint.X == segmentEnd.X && otherUnitPoint.Y == segmentEnd.Y)
                    {
                        flag = true;
                    }
                    if (secondUnitPoint.X == segmentEnd.X && secondUnitPoint.Y == segmentEnd.Y)
                    {
                        hasHit = true;
                    }
                    if (flag && !hasHit)
                    {
                        double firstDistance = 0.0;
                        double secondDistance = 0.0;
                        UnitPoint otherSegmentStart = otherUnitPoint;
                        otherSecondUnitPoint.X = otherUnitPoint.X;
                        otherSecondUnitPoint.Y = otherUnitPoint.Y - (radius * 2.0);
                        CollisionStatus thirdCollisionStatus = IntersectCircleWithSegment(center, radius, otherSegmentStart, otherSecondUnitPoint, ref thirdUnitPoint, ref fourthUnitPoint);
                        if (thirdCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            firstDistance = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        UnitPoint secondSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        CollisionStatus fourthCollisionStatus = IntersectCircleWithSegment(center, radius, secondSegmentStart, new UnitPoint(secondSegmentStart.X, secondSegmentStart.Y - (radius * 2.0)), ref otherFirstHit, ref otherSecondHit);
                        if (fourthCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            secondDistance = PointHelper.Distance(otherFirstHit, otherSecondHit);
                        }
                        otherCollisionStatus.CollisionRemovalDistanceY = (firstDistance < secondDistance) ? secondDistance : firstDistance;
                    }
                    else if (hasHit && !flag)
                    {
                        double thirdDistance = 0.0;
                        double fourthDistance = 0.0;
                        UnitPoint thirdSegmentStart = secondUnitPoint;
                        otherSecondUnitPoint.X = secondUnitPoint.X;
                        otherSecondUnitPoint.Y = secondUnitPoint.Y - (radius * 2.0);
                        CollisionStatus fifthCollisionStatus = IntersectCircleWithSegment(center, radius, thirdSegmentStart, otherSecondUnitPoint, ref thirdUnitPoint, ref fourthUnitPoint);
                        if (fifthCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            thirdDistance = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        UnitPoint fourthSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        CollisionStatus sixthCollisionStatus = IntersectCircleWithSegment(center, radius, fourthSegmentStart, new UnitPoint(fourthSegmentStart.X, fourthSegmentStart.Y - (radius * 2.0)), ref otherFirstHit, ref otherSecondHit);
                        if (sixthCollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            fourthDistance = PointHelper.Distance(otherFirstHit, otherSecondHit);
                        }
                        otherCollisionStatus.CollisionRemovalDistanceY = (thirdDistance < fourthDistance) ? fourthDistance : thirdDistance;
                    }
                    else if (hasHit)
                    {
                        double fifthDistance = 0.0;
                        double sixthDistance = 0.0;
                        UnitPoint fifthSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        if (PointHelper.Distance(center, otherUnitPoint) < radius)
                        {
                            _ = IntersectCircleWithSegment(center, radius, otherUnitPoint, new UnitPoint(otherUnitPoint.X, otherUnitPoint.Y - (radius * 2.0)), ref thirdUnitPoint, ref fourthUnitPoint);
                            fifthDistance = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        if (PointHelper.Distance(center, secondUnitPoint) < radius)
                        {
                            _ = IntersectCircleWithSegment(center, radius, secondUnitPoint, new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y - (radius * 2.0)), ref otherFirstHit, ref otherSecondHit);
                            sixthDistance = PointHelper.Distance(otherFirstHit, otherSecondHit);
                        }
                        _ = IntersectCircleWithSegment(center, radius, fifthSegmentStart, new UnitPoint(fifthSegmentStart.X, fifthSegmentStart.Y - (radius * 2.0)), ref firstHit, ref secondHit);
                        double hitDistance = PointHelper.Distance(firstHit, secondHit);
                        if (removalDistance != 0.0 && hitDistance > removalDistance)
                        {
                            hitDistance = 0.0;
                            needsCheck = false;
                        }
                        double collisionRemovalDistanceY = (fifthDistance >= sixthDistance) ? fifthDistance : sixthDistance;
                        if (collisionRemovalDistanceY < hitDistance)
                        {
                            collisionRemovalDistanceY = hitDistance;
                        }
                        otherCollisionStatus.CollisionRemovalDistanceY = collisionRemovalDistanceY;
                    }
                    else if (otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                    {
                        if (segmentStart.Y != segmentEnd.Y)
                        {
                            otherCollisionStatus.CollisionRemovalDistanceY = (segmentStart.Y > segmentEnd.Y) ? PointHelper.Distance(segmentEnd, otherUnitPoint) : PointHelper.Distance(segmentStart, otherUnitPoint);
                        }
                        needsCheck = false;
                    }
                    else
                    {
                        UnitPoint sixthSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        _ = IntersectCircleWithSegment(center, radius, sixthSegmentStart, new UnitPoint(sixthSegmentStart.X, sixthSegmentStart.Y - (radius * 2.0)), ref firstHit, ref secondHit);
                        otherCollisionStatus.CollisionRemovalDistanceY = PointHelper.Distance(firstHit, secondHit);
                    }
                    if (needsCheck)
                    {
                        center.X = center.X;
                        center.Y = center.Y + otherCollisionStatus.CollisionRemovalDistanceY + 1.0;
                        num += otherCollisionStatus.CollisionRemovalDistanceY;
                        removalDistance = otherCollisionStatus.CollisionRemovalDistanceY;
                        continue;
                    }
                    num += otherCollisionStatus.CollisionRemovalDistanceY;
                    break;
                }
                double seventhDistance = 0.0;
                double eighthDistance = 0.0;
                UnitPoint seventhSegmentStart = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                if (endDegrees < 180.0)
                {
                    _ = IntersectCircleWithSegment(center, radius, otherUnitPoint, new UnitPoint(otherUnitPoint.X, otherUnitPoint.Y - (radius * 2.0)), ref thirdUnitPoint, ref fourthUnitPoint);
                    seventhDistance = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                }
                if (startDegrees < 180.0)
                {
                    _ = IntersectCircleWithSegment(center, radius, secondUnitPoint, new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y - (radius * 2.0)), ref otherFirstHit, ref otherSecondHit);
                    eighthDistance = PointHelper.Distance(otherFirstHit, otherSecondHit);
                }
                _ = IntersectCircleWithSegment(center, radius, seventhSegmentStart, new UnitPoint(seventhSegmentStart.X, seventhSegmentStart.Y - (radius * 2.0)), ref firstHit, ref secondHit);
                double secondHitDistance = PointHelper.Distance(firstHit, secondHit);
                double largestDistance = (seventhDistance >= eighthDistance) ? seventhDistance : eighthDistance;
                if (largestDistance < secondHitDistance)
                {
                    largestDistance = secondHitDistance;
                }
                otherCollisionStatus.CollisionRemovalDistanceY = largestDistance;
                bool needsSecondCheck = true;
                if (otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                {
                    if (segmentStart.Y == segmentEnd.Y)
                    {
                        needsSecondCheck = false;
                    }
                    else if (segmentEnd.Y >= otherUnitPoint.Y && segmentStart.Y >= otherUnitPoint.Y)
                    {
                        needsSecondCheck = false;
                    }
                }
                if (needsSecondCheck)
                {
                    center.X = center.X;
                    center.Y = center.Y + otherCollisionStatus.CollisionRemovalDistanceY + 1.0;
                    num += otherCollisionStatus.CollisionRemovalDistanceY;
                    removalDistance = otherCollisionStatus.CollisionRemovalDistanceY;
                    continue;
                }
                num += otherCollisionStatus.CollisionRemovalDistanceY;
                break;
            }
            if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
            {
                collisionStatus.CollisionRemovalDistanceY = num + clearance + 2.0;
            }
            if (movedCenter.Y + collisionStatus.CollisionRemovalDistanceY < center.Y)
            {
                double adjustment = center.Y - (movedCenter.Y + collisionStatus.CollisionRemovalDistanceY);
                collisionStatus.CollisionRemovalDistanceY += adjustment;
            }
            return collisionStatus;
        }

        public static bool CheckIntersection(double left, double bottom, double right, double top, double x1, double y1, double x2, double y2)
        {
            double num = x1;
            double clippedX = x2;
            if (x1 > x2)
            {
                num = x2;
                clippedX = x1;
            }
            if (clippedX > right)
            {
                clippedX = right;
            }
            if (num < left)
            {
                num = left;
            }
            if (num > clippedX)
            {
                return false;
            }
            double startY = y1;
            double endY = y2;
            double deltaX = x2 - x1;
            if (Math.Abs(deltaX) > 1E-07)
            {
                double slope = (y2 - y1) / deltaX;
                double intercept = y1 - (slope * x1);
                startY = (slope * num) + intercept;
                endY = (slope * clippedX) + intercept;
            }
            if (startY > endY)
            {
                (startY, endY) = (endY, startY);
            }
            if (endY > top)
            {
                endY = top;
            }
            if (startY < bottom)
            {
                startY = bottom;
            }
            return startY <= endY;
        }

        public static IntersectionResult LineSegmentsIntersect(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double fourthXWhole, double fourthYWhole, ref double ix, ref double iy)
        {
            double num = ((fourthYWhole - thirdYWhole) * (secondXWhole - firstXWhole)) - ((fourthXWhole - thirdXWhole) * (secondYWhole - firstYWhole));
            if ((float)num == 0f)
            {
                return IntersectionResult.Parallel;
            }
            double firstNumerator = ((fourthXWhole - thirdXWhole) * (firstYWhole - thirdYWhole)) - ((fourthYWhole - thirdYWhole) * (firstXWhole - thirdXWhole));
            double secondNumerator = ((secondXWhole - firstXWhole) * (firstYWhole - thirdYWhole)) - ((secondYWhole - firstYWhole) * (firstXWhole - thirdXWhole));
            double firstRatio = firstNumerator / num;
            double secondRatio = secondNumerator / num;
            if (!((double)(float)firstRatio < 0.0) && !((double)(float)firstRatio > 1.0) && !((double)(float)secondRatio < 0.0) && (double)(float)secondRatio <= 1.0)
            {
                ix = firstXWhole + (firstRatio * (secondXWhole - firstXWhole));
                iy = firstYWhole + (firstRatio * (secondYWhole - firstYWhole));
                return IntersectionResult.Intersection;
            }
            return IntersectionResult.NoIntersection;
        }

        public static IntersectionResult LineSegmentsIntersect(LineParameter line, LineParameter otherLine, ref double ix, ref double iy)
        {
            ArgumentNullException.ThrowIfNull(line);
            ArgumentNullException.ThrowIfNull(otherLine);
            return LineSegmentsIntersect(line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, otherLine.StartPoint.XWhole, otherLine.StartPoint.YWhole, otherLine.EndPoint.XWhole, otherLine.EndPoint.YWhole, ref ix, ref iy);
        }

        public static int ArcArcIntersection(ArcParameter first, ArcParameter second, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int num = 0;
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.X, first.CenterPoint.Y, first.Radius, second.CenterPoint.X, second.CenterPoint.Y, second.Radius, ref intersectionX, ref intersectionY, ref secondX, ref secondY) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(intersectionX, intersectionY);
            iP2 = new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointOnArc(first, iP1) && ArcHelper.IsPointOnArc(second, iP1))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnArc(first, iP2) && ArcHelper.IsPointOnArc(second, iP2))
            {
                num++;
            }
            return num;
        }

        public static int ArcLineIntersection(ArcParameter arc, LineParameter line, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.X, arc.CenterPoint.Y, arc.Radius, line.StartPoint.X, line.StartPoint.Y, line.EndPoint.X, line.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(firstX, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            if (iP1.EqualsInPrecision4(iP2))
            {
                num = 1;
            }
            if (num == 1)
            {
                return ArcHelper.IsPointOnArc(arc, iP1) && LineHelper.IsPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0) ? 1 : 0;
            }
            int hitCount = 0;
            if (ArcHelper.IsPointOnArc(arc, iP1) && LineHelper.IsPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + ((ArcHelper.IsPointOnArc(arc, iP2) && LineHelper.IsPointInLine(line.StartPoint, line.EndPoint, iP2, 0.0)) ? 1 : 0);
        }

        public static CollisionStatus QuickCurveCurveIntersectionOnly(CurveParameter fixedCurve, CurveParameter movingCurve, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveCurveIntersection(fixedCurve, movingCurve, tolerance, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CurveCurveIntersection(CurveParameter fixedCurve, CurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveCurveIntersection(fixedCurve, movingCurve, 0.0, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, movingCurve, ciP, ciP2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        public static int CurveCurveIntersection(CurveParameter first, CurveParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int num = 0;
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref intersectionX, ref intersectionY, ref secondX, ref secondY) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(intersectionX, intersectionY);
            iP2 = new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointOnCurve(first, iP1, tolerance) && ArcHelper.IsPointOnCurve(second, iP1, tolerance))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(first, iP2, tolerance) && ArcHelper.IsPointOnCurve(second, iP2, tolerance))
            {
                num++;
            }
            if (num == 0)
            {
                iP1 = UnitPoint.Empty;
                iP2 = UnitPoint.Empty;
            }
            return num;
        }

        public static int CurveCurveIntersection(CurveParameter first, CurveParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            int num = 0;
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref intersectionX, ref intersectionY, ref secondX, ref secondY) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(intersectionX, intersectionY);
            iP2 = new UnitPoint(secondX, secondY);
            ciP1 = new UnitPoint(intersectionX, intersectionY);
            ciP2 = new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointOnCurve(first, iP1, tolerance) && ArcHelper.IsPointOnCurve(second, iP1, tolerance))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(first, iP2, tolerance) && ArcHelper.IsPointOnCurve(second, iP2, tolerance))
            {
                num++;
            }
            return num;
        }

        public static int CurveCurveIntersectionByConsideringCircles(CurveTool? firstCurve, CurveTool secondCurve, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint)
        {
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(firstCurve);
            ArgumentNullException.ThrowIfNull(secondCurve);
            int num = CircleHelper.CircleCirlceIntersection(firstCurve.CurveParam.CenterPoint.XWhole, firstCurve.CurveParam.CenterPoint.YWhole, firstCurve.CurveParam.Radius, secondCurve.CurveParam.CenterPoint.XWhole, secondCurve.CurveParam.CenterPoint.YWhole, secondCurve.CurveParam.Radius, ref intersectionX, ref intersectionY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            firstUnitPoint = new UnitPoint(intersectionX, intersectionY);
            secondUnitPoint = new UnitPoint(secondX, secondY);
            return num;
        }

        public static CollisionStatus QuickCurveLineIntersectionOnly(CurveParameter fixedCurve, LineParameter movingLine, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersection(fixedCurve, movingLine, tolerance, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CurveLineIntersection(CurveParameter fixedCurve, LineParameter movingLine, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersection(fixedCurve, movingLine, 0.0, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, movingLine, ciP, ciP2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        public static int CurveLineIntersection(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(firstX, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            if (iP1.EqualsInPrecision4(iP2))
            {
                num = 1;
            }
            if (num == 1)
            {
                return ArcHelper.IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance)
                    ? 1
                    : 0;
            }
            int hitCount = 0;
            if (ArcHelper.IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(arc, iP2, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance))
            {
                hitCount++;
            }
            else
            {
                iP2 = iP1;
            }
            return hitCount;
        }

        public static int CurveLineIntersection(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(firstX, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            ciP1 = new UnitPoint(firstX, firstY);
            ciP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                return ArcHelper.IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance)
                    ? 1
                    : 0;
            }
            int hitCount = 0;
            if (ArcHelper.IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + ((ArcHelper.IsPointOnCurve(arc, iP2, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance)) ? 1 : 0);
        }

        public static int CurveLineIntersection(CurveTool? curve, LineTool? line, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, bool nearLineEnd)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.XWhole, curve.CurveParam.CenterPoint.YWhole, curve.CurveParam.Radius, line.LineParam.StartPoint.XWhole, line.LineParam.StartPoint.YWhole, line.LineParam.EndPoint.XWhole, line.LineParam.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            firstUnitPoint = new UnitPoint(firstX, firstY);
            secondUnitPoint = new UnitPoint(secondX, secondY);
            if (num == 2)
            {
                firstUnitPoint = ShapeHelper.SelectLineAndArcIntersectionPointExtended(line, curve, firstUnitPoint, secondUnitPoint, nearLineEnd);
            }
            return num;
        }

        public static CollisionStatus QuickCurveCircleIntersectionOnly(CurveParameter fixedCurve, CircleParameter movingCircle, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            if (CurveCircleIntersection(fixedCurve, movingCircle, tolerance, ref iP, ref iP2, ref c, ref c2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CurveCircleIntersection(CurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            if (CurveCircleIntersection(fixedCurve, movingCircle, 0.0, ref iP, ref iP2, ref c, ref c2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, movingCircle, c, c2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        public static int CurveCircleIntersection(CurveParameter first, CircleParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int num = 0;
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.X, first.CenterPoint.Y, first.Radius, second.CenterPoint.X, second.CenterPoint.Y, second.Radius, ref intersectionX, ref intersectionY, ref secondX, ref secondY) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(intersectionX, intersectionY);
            iP2 = new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointOnCurve(first, iP1, tolerance))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(first, iP2, tolerance))
            {
                num++;
            }
            return num;
        }

        public static int CurveCircleIntersection(CurveParameter first, CircleParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint c1, ref UnitPoint c2)
        {
            int num = 0;
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref intersectionX, ref intersectionY, ref secondX, ref secondY) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(intersectionX, intersectionY);
            iP2 = new UnitPoint(secondX, secondY);
            c1 = new UnitPoint(intersectionX, intersectionY);
            c2 = new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointOnCurve(first, iP1, tolerance))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(first, iP2, tolerance))
            {
                num++;
            }
            return num;
        }

        public static CollisionStatus QuickLineCurveIntersection(LineParameter fixedLine, CurveParameter movingCurve, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersection(movingCurve, fixedLine, tolerance, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus LineCurveIntersection(LineParameter fixedLine, CurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersection(movingCurve, fixedLine, 0.0, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, movingCurve, ciP, ciP2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        public static CollisionStatus QuickLineCircleIntersectionOnly(LineParameter fixedLine, CircleParameter movingCircle)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersection(movingCircle, fixedLine, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus LineCircleIntersection(LineParameter fixedLine, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersection(movingCircle, fixedLine, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, movingCircle, ciP, ciP2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        public static int CircleLineIntersection(CircleParameter circle, LineParameter line, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(firstX, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                ciP1 = new UnitPoint(firstX, firstY);
                ciP2 = new UnitPoint(firstX, firstY);
                return !LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0) ? 0 : 1;
            }
            ciP1 = new UnitPoint(firstX, firstY);
            ciP2 = new UnitPoint(secondX, secondY);
            int hitCount = 0;
            if (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, 0.0) ? 1 : 0);
        }

        public static CollisionStatus QuickLineRectangleIntersectionOnly(LineParameter fixedLine, RectangleParameter movingRectangle, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(movingRectangle);
            List<LineParameter> lineParameters = movingRectangle.GetLineParameters();
            foreach (LineParameter item in lineParameters)
            {
                CollisionStatus collisionStatus = QuickLineLineIntersectionOnly(fixedLine, item, tolerance);
                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return collisionStatus;
                }
            }
            return new CollisionStatus();
        }

        public static CollisionStatus QuickLineLineIntersectionOnly(LineParameter fixedLine, LineParameter movingLine, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            if (LineLineIntersection(movingLine, fixedLine, tolerance, ref iP) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus LineLineIntersection(LineParameter fixedLine, LineParameter movingLine, double extraDistance)
        {
            ArgumentNullException.ThrowIfNull(fixedLine);
            ArgumentNullException.ThrowIfNull(movingLine);
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            switch (LineLineIntersection(movingLine, fixedLine, 0.0, ref iP))
            {
                case 0:
                    return otherCollisionStatus;
                case 2:
                    if (fixedLine.StartPoint.XWhole == movingLine.StartPoint.XWhole && fixedLine.EndPoint.XWhole == movingLine.StartPoint.XWhole)
                    {
                        double num = (movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
                        double topY = (fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
                        double collisionRemovalDistanceY = topY - num;
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        otherCollisionStatus.CollisionRemovalDistanceY = collisionRemovalDistanceY;
                        return otherCollisionStatus;
                    }
                    break;
                default:
                    break;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, movingLine, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        public static int LineLineIntersection(LineParameter fixedLine, LineParameter movingLine, double tolerance, ref UnitPoint iP1)
        {
            double ix = 0.0;
            double iy = 0.0;
            switch (LineSegmentsIntersect(fixedLine, movingLine, ref ix, ref iy))
            {
                case IntersectionResult.NoIntersection:
                    return 0;
                case IntersectionResult.Parallel:
                    if (!LineHelper.IsPointInLine(fixedLine, movingLine.StartPoint, tolerance) && !LineHelper.IsPointInLine(fixedLine, movingLine.EndPoint, tolerance))
                    {
                        return !LineHelper.IsPointInLine(movingLine, fixedLine.StartPoint, tolerance) && !LineHelper.IsPointInLine(movingLine, fixedLine.EndPoint, tolerance)
                            ? 0
                            : 2;
                    }
                    return 2;
                case IntersectionResult.Intersection:
                default:
                    iP1 = new UnitPoint(ix, iy);
                    return 1;
            }
        }

        public static CollisionStatus QuickCircleLineIntersectionOnly(CircleParameter fixedCircle, LineParameter movingLine)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersection(fixedCircle, movingLine, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CircleLineIntersection(CircleParameter fixedCircle, LineParameter movingLine, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersection(fixedCircle, movingLine, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, movingLine, ciP, ciP2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        public static CollisionStatus QuickCircleCurveIntersectionOnly(CircleParameter fixedCircle, CurveParameter movingCurve, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            if (CurveCircleIntersection(movingCurve, fixedCircle, tolerance, ref iP, ref iP2, ref c, ref c2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CircleCurveIntersection(CircleParameter fixedCircle, CurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            if (CurveCircleIntersection(movingCurve, fixedCircle, 0.0, ref iP, ref iP2, ref c, ref c2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCurve, c, c2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCurve, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint centerPoint = new(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + shiftDistance);
                    CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint c = UnitPoint.Empty;
                    UnitPoint c2 = UnitPoint.Empty;
                    if (CurveCircleIntersection(curveParameter, fixedCircle, 0.0, ref p1, ref p2, ref c, ref c2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, curveParameter, c, c2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint c1, UnitPoint c2)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius;
            double topY = movingCurve.CenterPoint.YWhole + movingCurve.Radius;
            double upperY = ((num > topY) ? num : topY) + 1.0;
            UnitPoint verticalLineUpperPoint = new(movingCurve.StartPoint.XWhole, upperY);
            double distance = VerticalLineCircleIntersectionVerticalDistanceUpward(movingCurve.StartPoint, verticalLineUpperPoint, fixedCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            verticalLineUpperPoint = new UnitPoint(movingCurve.EndPoint.XWhole, upperY);
            distance = VerticalLineCircleIntersectionVerticalDistanceUpward(movingCurve.EndPoint, verticalLineUpperPoint, fixedCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CircleToCurveVerticalDistanceUpward(fixedCircle, movingCurve, c1, c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        public static CollisionStatus QuickCircleCircleIntersectionOnly(CircleParameter fixedCircle, CircleParameter movingCircle)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            if (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CircleCircleIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            if (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCircle, p, p2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return otherCollisionStatus;
        }

        public static int CircleCircleIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2)
        {
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(fixedCircle);
            ArgumentNullException.ThrowIfNull(movingCircle);
            int result = CircleHelper.CircleCirlceIntersection(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, ref intersectionX, ref intersectionY, ref secondX, ref secondY);
            p1 = new UnitPoint(intersectionX, intersectionY);
            p2 = new UnitPoint(secondX, secondY);
            return result;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCircle);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter otherMovingCircle = new(p3, movingCircle.Radius);
                    if (CircleCircleIntersection(fixedCircle, otherMovingCircle, ref p1, ref p2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, otherMovingCircle);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle)
        {
            if (fixedCircle.FitInside && !(fixedCircle.Radius <= movingCircle.Radius) && movingCircle.CenterPoint.YWhole <= fixedCircle.CenterPoint.YWhole)
            {
                double num = fixedCircle.CenterPoint.XWhole - fixedCircle.Radius;
                double fixedRight = fixedCircle.CenterPoint.XWhole + fixedCircle.Radius;
                double movingLeft = movingCircle.CenterPoint.XWhole - movingCircle.Radius;
                double movingRight = movingCircle.CenterPoint.XWhole + movingCircle.Radius;
                if (!(movingLeft <= num) && movingRight < fixedRight)
                {
                    double radiusDifference = fixedCircle.Radius - movingCircle.Radius;
                    double deltaX = fixedCircle.CenterPoint.XWhole - movingCircle.CenterPoint.XWhole;
                    double chordHeight = Math.Sqrt((radiusDifference * radiusDifference) - (deltaX * deltaX));
                    double absoluteDeltaY = Math.Abs(fixedCircle.CenterPoint.YWhole - movingCircle.CenterPoint.YWhole);
                    return absoluteDeltaY - chordHeight;
                }
                return CircleCircleVerticalDistance(fixedCircle, movingCircle);
            }
            return CircleCircleVerticalDistance(fixedCircle, movingCircle);
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCurve, movingCurve);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint centerPoint = new(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + shiftDistance);
                    CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveCurveIntersection(fixedCurve, curveParameter, 0.0, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, curveParameter);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
            double bottomY = movingCurve.CenterPoint.YWhole - movingCurve.Radius;
            double fixedTop = fixedCurve.CenterPoint.YWhole + fixedCurve.Radius;
            double movingTop = movingCurve.CenterPoint.Y + movingCurve.Radius;
            double upperY = ((fixedTop > movingTop) ? fixedTop : movingTop) + 1.0;
            double lowerY = ((num < bottomY) ? num : bottomY) - 1.0;
            UnitPoint endPoint = new(movingCurve.StartPoint.XWhole, upperY);
            double distance = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingCurve.StartPoint, endPoint, 0.0).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            endPoint = new UnitPoint(movingCurve.EndPoint.XWhole, upperY);
            distance = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingCurve.EndPoint, endPoint, 0.0).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            endPoint = new UnitPoint(fixedCurve.StartPoint.XWhole, lowerY);
            distance = CurveLineIntersectionVerticalDistanceDownwards(movingCurve, fixedCurve.StartPoint, endPoint, 0.0).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            endPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, lowerY);
            distance = CurveLineIntersectionVerticalDistanceDownwards(movingCurve, fixedCurve.EndPoint, endPoint, 0.0).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveCurveVerticalDistance(fixedCurve, movingCurve).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, LineParameter movingLine, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCurve, movingLine, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingLine.StartPoint.XWhole, movingLine.StartPoint.YWhole + shiftDistance);
                    UnitPoint p4 = new(movingLine.EndPoint.XWhole, movingLine.EndPoint.YWhole + shiftDistance);
                    LineParameter lineParameter = new(p3, p4);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveLineIntersection(fixedCurve, lineParameter, 0.0, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, lineParameter, p1, p2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, LineParameter movingLine, UnitPoint p1, UnitPoint p2)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
            double movingTop = (movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double fixedTop = fixedCurve.CenterPoint.YWhole + fixedCurve.Radius;
            double movingBottom = (movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double upperY = ((fixedTop > movingTop) ? fixedTop : movingTop) + 1.0;
            double lowerY = ((num < movingBottom) ? num : movingBottom) - 1.0;
            UnitPoint unitPoint = new(movingLine.StartPoint.XWhole, upperY);
            double distance = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingLine.StartPoint, unitPoint, 0.0).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(movingLine.EndPoint.XWhole, upperY);
            distance = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingLine.EndPoint, unitPoint, 0.0).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(fixedCurve.StartPoint.XWhole, lowerY);
            distance = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedCurve.StartPoint, unitPoint).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, lowerY);
            distance = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedCurve.EndPoint, unitPoint).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineMidPointToCurveVerticalDistance(fixedCurve, movingLine, p1, p2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCurve, movingCircle);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter circleParameter = new(p3, movingCircle.Radius);
                    UnitPoint c = UnitPoint.Empty;
                    UnitPoint c2 = UnitPoint.Empty;
                    if (CurveCircleIntersection(fixedCurve, circleParameter, 0.0, ref p1, ref p2, ref c, ref c2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, circleParameter);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
            double bottomY = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
            double lowerY = ((num < bottomY) ? num : bottomY) - 1.0;
            UnitPoint verticalLineLowerPoint = new(fixedCurve.StartPoint.XWhole, lowerY);
            double distance = VerticalLineCircleIntersectionVerticalDistance(fixedCurve.StartPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            verticalLineLowerPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, lowerY);
            distance = VerticalLineCircleIntersectionVerticalDistance(fixedCurve.EndPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveToCircleVerticalDistance(fixedCurve, movingCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedLine, movingCurve, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint centerPoint = new(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + shiftDistance);
                    CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveLineIntersection(curveParameter, fixedLine, 0.0, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, curveParameter, p1, p2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, CurveParameter movingCurve, UnitPoint c1, UnitPoint c2)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = (fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double bottomY = movingCurve.CenterPoint.YWhole - movingCurve.Radius;
            double fixedTop = (fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double movingTop = movingCurve.CenterPoint.Y + movingCurve.Radius;
            double upperY = ((fixedTop > movingTop) ? fixedTop : movingTop) + 1.0;
            double lowerY = ((num < bottomY) ? num : bottomY) - 1.0;
            UnitPoint unitPoint = new(movingCurve.StartPoint.XWhole, upperY);
            double distance = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingCurve.StartPoint, unitPoint).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(movingCurve.EndPoint.XWhole, upperY);
            distance = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingCurve.EndPoint, unitPoint).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(fixedLine.StartPoint.XWhole, lowerY);
            distance = VerticalLineCurveIntersectionVerticalDistance(fixedLine.StartPoint, unitPoint, movingCurve, 0.0).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(fixedLine.EndPoint.XWhole, lowerY);
            distance = VerticalLineCurveIntersectionVerticalDistance(fixedLine.EndPoint, unitPoint, movingCurve, 0.0).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveMidPointToLineVerticalDistance(movingCurve, fixedLine, c1, c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedLine, movingCircle, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter circleParameter = new(p3, movingCircle.Radius);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CircleLineIntersection(circleParameter, fixedLine, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, circleParameter, ciP, ciP2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, CircleParameter movingCircle, UnitPoint c1, UnitPoint c2)
        {
            List<double> list = [];
            double num = (fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double bottomY = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
            double lowerY = ((num < bottomY) ? num : bottomY) - 1.0;
            UnitPoint verticalLineLowerPoint = new(fixedLine.StartPoint.XWhole, lowerY);
            double distance = LineCircleMaxVerticalDistanceDownward(fixedLine.StartPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            verticalLineLowerPoint = new UnitPoint(fixedLine.EndPoint.XWhole, lowerY);
            distance = LineCircleMaxVerticalDistanceDownward(fixedLine.EndPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CircleMidPointToLineVerticalDistance(movingCircle, fixedLine, c1, c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, LineParameter movingLine, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedLine, movingLine);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    LineParameter lineParameter = new(new UnitPoint(movingLine.StartPoint.XWhole + shiftDistance, movingLine.StartPoint.YWhole + shiftDistance), new UnitPoint(movingLine.EndPoint.XWhole + shiftDistance, movingLine.EndPoint.YWhole + shiftDistance));
                    UnitPoint iP = UnitPoint.Empty;
                    if (LineLineIntersection(lineParameter, fixedLine, 0.0, ref iP) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, lineParameter);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, LineParameter movingLine)
        {
            List<double> list = [];
            double num = (fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double movingBottom = (movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double fixedTop = (fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double movingTop = (movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double upperY = ((fixedTop > movingTop) ? fixedTop : movingTop) + 1.0;
            double lowerY = ((num < movingBottom) ? num : movingBottom) - 1.0;
            UnitPoint unitPoint = new(movingLine.StartPoint.XWhole, upperY);
            double distance = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingLine.StartPoint, unitPoint).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(movingLine.EndPoint.XWhole, upperY);
            distance = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingLine.EndPoint, unitPoint).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(fixedLine.StartPoint.XWhole, lowerY);
            distance = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedLine.StartPoint, unitPoint).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(fixedLine.EndPoint.XWhole, lowerY);
            distance = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedLine.EndPoint, unitPoint).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Min();
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, LineParameter movingLine, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCircle, movingLine, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter circleParameter = new(p3, fixedCircle.Radius);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CircleLineIntersection(circleParameter, movingLine, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(circleParameter, movingLine, p1, p2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, LineParameter movingLine, UnitPoint c1, UnitPoint c2)
        {
            List<double> list = [];
            double num = (movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double topY = fixedCircle.CenterPoint.Y + fixedCircle.Radius;
            double upperY = ((num > topY) ? num : topY) + 1.0;
            UnitPoint verticalLineUpperPoint = new(movingLine.StartPoint.XWhole, upperY);
            double distance = VerticalLineCircleIntersectionVerticalDistanceUpward(movingLine.StartPoint, verticalLineUpperPoint, fixedCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            verticalLineUpperPoint = new UnitPoint(movingLine.EndPoint.XWhole, upperY);
            distance = VerticalLineCircleIntersectionVerticalDistanceUpward(movingLine.EndPoint, verticalLineUpperPoint, fixedCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CircleMidPointToLineVerticalDistanceUpward(fixedCircle, movingLine, c1, c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Min();
        }

        public static double CurveLineIntersectionVerticalDistanceDownwards(CurveParameter arc, UnitPoint startPoint, UnitPoint endPoint, double tolerance)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(firstX, firstY);
            UnitPoint otherUnitPoint = new(secondX, secondY);
            return num == 1
                ? ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                    ? startPoint.YWhole - unitPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(arc, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, otherUnitPoint, 0.0)
                    ? !(unitPoint.YWhole > otherUnitPoint.YWhole) ? startPoint.YWhole - otherUnitPoint.YWhole : startPoint.YWhole - unitPoint.YWhole
                    : startPoint.YWhole - unitPoint.YWhole
                : ArcHelper.IsPointOnCurve(arc, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, otherUnitPoint, 0.0)
                ? startPoint.YWhole - otherUnitPoint.YWhole
                : 0.0;
        }

        public static double CurveLineIntersectionVerticalDistanceUpward(CurveParameter arc, UnitPoint startPoint, UnitPoint endPoint, double tolerance)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(firstX, firstY);
            UnitPoint otherUnitPoint = new(secondX, secondY);
            return num == 1
                ? ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                    ? unitPoint.YWhole - startPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(arc, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, otherUnitPoint, 0.0)
                    ? !(unitPoint.YWhole < otherUnitPoint.YWhole) ? otherUnitPoint.YWhole - startPoint.YWhole : unitPoint.YWhole - startPoint.YWhole
                    : unitPoint.YWhole - startPoint.YWhole
                : ArcHelper.IsPointOnCurve(arc, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, otherUnitPoint, 0.0)
                ? otherUnitPoint.YWhole - startPoint.YWhole
                : 0.0;
        }

        public static double LineLineIntersectionVerticalDistanceDownward(LineParameter line, UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint)
        {
            ArgumentNullException.ThrowIfNull(line);
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, verticalLineUpperPoint, verticalLineLowerPoint);
            return unitPoint.IsEmpty ? 0.0 : verticalLineUpperPoint.YWhole - unitPoint.YWhole;
        }

        public static double LineLineIntersectionVerticalDistanceUpward(LineParameter line, UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint)
        {
            ArgumentNullException.ThrowIfNull(line);
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, verticalLineLowerPoint, verticalLineUpperPoint);
            return unitPoint.IsEmpty ? 0.0 : unitPoint.YWhole - verticalLineLowerPoint.YWhole;
        }

        public static double VerticalLineCurveIntersectionVerticalDistance(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CurveParameter curve, double tolerance)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            int num = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(firstX, firstY);
            UnitPoint otherUnitPoint = new(secondX, secondY);
            return num == 1
                ? ArcHelper.IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(curve, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, otherUnitPoint, 0.0)
                    ? !(unitPoint.YWhole > otherUnitPoint.YWhole)
                        ? verticalLineUpperPoint.YWhole - otherUnitPoint.YWhole
                        : verticalLineUpperPoint.YWhole - unitPoint.YWhole
                    : verticalLineUpperPoint.YWhole - unitPoint.YWhole
                : ArcHelper.IsPointOnCurve(curve, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, otherUnitPoint, 0.0)
                ? verticalLineUpperPoint.YWhole - otherUnitPoint.YWhole
                : 0.0;
        }

        public static double VerticalLineCircleIntersectionVerticalDistance(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CircleParameter circle)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint thirdUnitPoint = new(firstX, firstY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, thirdUnitPoint, 0.0)
                    ? 0.0
                    : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, thirdUnitPoint, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? !(thirdUnitPoint.YWhole > unitPoint.YWhole)
                        ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                        : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                    : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? 0.0
                : verticalLineUpperPoint.YWhole - unitPoint.YWhole;
        }

        public static double VerticalLineCircleIntersectionVerticalDistanceUpward(UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint, CircleParameter circle)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint thirdUnitPoint = new(firstX, firstY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, thirdUnitPoint, 0.0)
                    ? 0.0
                    : thirdUnitPoint.YWhole - verticalLineLowerPoint.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, thirdUnitPoint, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? !(thirdUnitPoint.YWhole < unitPoint.YWhole)
                        ? unitPoint.YWhole - verticalLineLowerPoint.YWhole
                        : thirdUnitPoint.YWhole - verticalLineLowerPoint.YWhole
                    : thirdUnitPoint.YWhole - verticalLineLowerPoint.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? 0.0
                : unitPoint.YWhole - verticalLineLowerPoint.YWhole;
        }

        public static double LineMidPointToCurveVerticalDistance(CurveParameter curve, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            UnitPoint secondUnitPoint = (firstY > secondY) ? new UnitPoint(firstX, firstY) : new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, secondUnitPoint, 1.0, curve.Direction))
            {
                double lowerEndY = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
                UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, secondUnitPoint, new UnitPoint(secondUnitPoint.XWhole, lowerEndY));
                if (!thirdUnitPoint.IsEmpty)
                {
                    return secondUnitPoint.YWhole - thirdUnitPoint.YWhole;
                }
            }
            return 0.0;
        }

        public static double CurveMidPointToLineVerticalDistance(CurveParameter curve, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            UnitPoint secondUnitPoint = (firstY < secondY) ? new UnitPoint(firstX, firstY) : new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, secondUnitPoint, 1.0, curve.Direction))
            {
                double upperEndY = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
                UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, secondUnitPoint, new UnitPoint(secondUnitPoint.XWhole, upperEndY));
                if (!thirdUnitPoint.IsEmpty)
                {
                    return thirdUnitPoint.YWhole - secondUnitPoint.YWhole;
                }
            }
            return 0.0;
        }

        public static double CurveCircleVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCircle);
            return CircleCircleVerticalDistance(fixedCurve.CenterPoint, fixedCurve.Radius, movingCircle.CenterPoint, movingCircle.Radius);
        }

        public static double CurveCircleVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCurve);
            return CircleCircleVerticalDistance(fixedCurve.CenterPoint, fixedCurve.Radius, movingCurve.CenterPoint, movingCurve.Radius);
        }

        public static double CurveCurveVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCurve);
            if (CurveParameter.FitInside && !(fixedCurve.Radius <= movingCurve.Radius) && movingCurve.CenterPoint.YWhole <= fixedCurve.CenterPoint.YWhole)
            {
                double num = fixedCurve.CenterPoint.XWhole - fixedCurve.Radius;
                double fixedRight = fixedCurve.CenterPoint.XWhole + fixedCurve.Radius;
                double movingLeft = movingCurve.CenterPoint.XWhole - movingCurve.Radius;
                double movingRight = movingCurve.CenterPoint.XWhole + movingCurve.Radius;
                if (!(movingLeft <= num) && movingRight < fixedRight)
                {
                    double radiusDifference = fixedCurve.Radius - movingCurve.Radius;
                    double deltaX = fixedCurve.CenterPoint.XWhole - movingCurve.CenterPoint.XWhole;
                    double chordHeight = Math.Sqrt((radiusDifference * radiusDifference) - (deltaX * deltaX));
                    double absoluteDeltaY = Math.Abs(fixedCurve.CenterPoint.YWhole - movingCurve.CenterPoint.YWhole);
                    return absoluteDeltaY - chordHeight;
                }
                return CurveCircleVerticalDistance(fixedCurve, movingCurve);
            }
            return CurveCircleVerticalDistance(fixedCurve, movingCurve);
        }

        public static double CircleCircleVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle)
        {
            ArgumentNullException.ThrowIfNull(fixedCircle);
            ArgumentNullException.ThrowIfNull(movingCircle);
            return CircleCircleVerticalDistance(fixedCircle.CenterPoint, fixedCircle.Radius, movingCircle.CenterPoint, movingCircle.Radius);
        }

        public static double CircleCircleVerticalDistance(UnitPoint firstUnitPoint, double firstRadius, UnitPoint secondUnitPoint, double secondRadius)
        {
            double x = Math.Abs(firstUnitPoint.XWhole - secondUnitPoint.XWhole);
            double num = Math.Sqrt(Math.Pow(firstUnitPoint.XWhole - secondUnitPoint.XWhole, 2.0) + Math.Pow(firstUnitPoint.YWhole - secondUnitPoint.YWhole, 2.0));
            double radiusSum = firstRadius + secondRadius;
            if (num < radiusSum)
            {
                double contactY = firstUnitPoint.YWhole + Math.Abs(Math.Sqrt(Math.Pow(radiusSum, 2.0) - Math.Pow(x, 2.0)));
                return contactY - secondUnitPoint.YWhole;
            }
            return 0.0;
        }

        public static double CircleMidPointToLineVerticalDistance(CircleParameter circle, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            UnitPoint firstUnitPoint = (firstY < secondY) ? new UnitPoint(firstX, firstY) : new UnitPoint(secondX, secondY);
            double upperEndY = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
            UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, firstUnitPoint, new UnitPoint(firstUnitPoint.XWhole, upperEndY));
            return !thirdUnitPoint.IsEmpty ? thirdUnitPoint.YWhole - firstUnitPoint.YWhole : 0.0;
        }

        public static double CircleMidPointToLineVerticalDistanceUpward(CircleParameter circle, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            UnitPoint firstUnitPoint = (firstY > secondY) ? new UnitPoint(firstX, firstY) : new UnitPoint(secondX, secondY);
            double lowerEndY = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
            UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, firstUnitPoint, new UnitPoint(firstUnitPoint.XWhole, lowerEndY));
            return !thirdUnitPoint.IsEmpty ? firstUnitPoint.YWhole - thirdUnitPoint.YWhole : 0.0;
        }

        private static double CurveToCircleVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle)
        {
            if (CurveParameter.FitInside && !(fixedCurve.Radius <= movingCircle.Radius) && movingCircle.CenterPoint.YWhole <= fixedCurve.CenterPoint.YWhole)
            {
                double num = fixedCurve.CenterPoint.XWhole - fixedCurve.Radius;
                double fixedRight = fixedCurve.CenterPoint.XWhole + fixedCurve.Radius;
                double movingLeft = movingCircle.CenterPoint.XWhole - movingCircle.Radius;
                double movingRight = movingCircle.CenterPoint.XWhole + movingCircle.Radius;
                if (!(movingLeft <= num) && movingRight < fixedRight)
                {
                    double radiusDifference = fixedCurve.Radius - movingCircle.Radius;
                    double deltaX = fixedCurve.CenterPoint.XWhole - movingCircle.CenterPoint.XWhole;
                    double chordHeight = Math.Sqrt((radiusDifference * radiusDifference) - (deltaX * deltaX));
                    double absoluteDeltaY = Math.Abs(fixedCurve.CenterPoint.YWhole - movingCircle.CenterPoint.YWhole);
                    return absoluteDeltaY - chordHeight;
                }
                return CurveCircleVerticalDistance(fixedCurve, movingCircle);
            }
            return CurveCircleVerticalDistance(fixedCurve, movingCircle);
        }

        private static double CircleToCurveVerticalDistanceUpward(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(p1, p2);
            double num = LineHelper.LineAngleR(p1, p2, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            if (CircleHelper.FindLineCircleIntersections(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY) == 0)
            {
                return 0.0;
            }
            double bottomY = movingCurve.CenterPoint.YWhole - movingCurve.Radius - 1.0;
            UnitPoint p3 = (firstY > secondY) ? new UnitPoint(secondX, secondY) : new UnitPoint(firstX, firstY);
            UnitPoint p4 = new(p3.XWhole, bottomY);
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int hitCount = CurveLineIntersection(movingCurve, new LineParameter(p3, p4), 0.0, ref iP, ref iP2);
            if (hitCount == 0)
            {
                p3 = (firstY < secondY) ? new UnitPoint(secondX, secondY) : new UnitPoint(firstX, firstY);
                hitCount = CurveLineIntersection(movingCurve, new LineParameter(P2: new UnitPoint(p3.XWhole, bottomY), P1: p3), 0.0, ref iP, ref iP2);
                if (hitCount == 0)
                {
                    return 0.0;
                }
            }
            return hitCount == 1 ? p3.YWhole - iP.YWhole : p3.YWhole - ((iP.YWhole > iP2.YWhole) ? iP.YWhole : iP2.YWhole);
        }

        public static double LineCircleMaxVerticalDistanceDownward(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CircleParameter movingCircle)
        {
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(movingCircle);
            int num = CircleHelper.FindLineCircleIntersections(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint thirdUnitPoint = new(firstX, firstY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, thirdUnitPoint, 0.0)
                    ? 0.0
                    : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, thirdUnitPoint, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? !(thirdUnitPoint.YWhole < unitPoint.YWhole)
                        ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                        : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                    : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? 0.0
                : verticalLineUpperPoint.YWhole - unitPoint.YWhole;
        }

        /// <summary>The crossing nearer to the start, or the end, of the line.</summary>
        internal static UnitPoint ChooseLineCurveIntersection(LineTool line, UnitPoint first, UnitPoint second, bool nearEnd)
        {
            UnitPoint reference = nearEnd ? line.LineParam.EndPoint : line.LineParam.StartPoint;
            return PointHelper.Distance(reference, first) > PointHelper.Distance(reference, second) ? second : first;
        }

        internal static UnitPoint ChooseCurveCurveIntersection(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool isFirstOnBoth = flag && isPointOnCurve;
            bool isSecondOnFirst = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool isSecondOnSecond = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool isSecondOnBoth = isSecondOnFirst && isSecondOnSecond;
            return isFirstOnBoth ? firstUnitPoint : isSecondOnBoth ? secondUnitPoint : SelectPointByEndpointDistance(firstCurve, secondCurve, firstUnitPoint, secondUnitPoint);
        }

        private static UnitPoint SelectPointByEndpointDistance(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double num = PointHelper.Distance(firstCurve.CurveParam.EndPoint, firstUnitPoint);
            double secondEndDistance = PointHelper.Distance(firstCurve.CurveParam.EndPoint, secondUnitPoint);
            double firstStartDistance = PointHelper.Distance(secondCurve.CurveParam.StartPoint, firstUnitPoint);
            double secondStartDistance = PointHelper.Distance(secondCurve.CurveParam.StartPoint, secondUnitPoint);
            return num + firstStartDistance > secondEndDistance + secondStartDistance ? secondUnitPoint : firstUnitPoint;
        }

        internal static bool ContainsPointOnEdge(IDrawObject drawObject, UnitPoint unitPoint, double tolerance = 0.0)
        {
            return drawObject switch
            {
                { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } => LineHelper.IsPointInLine(line, unitPoint, tolerance),
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => ArcHelper.IsPointOnCurve(curve, unitPoint, tolerance),
                { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } => ArcHelper.IsPointOnArc(arc, unitPoint, tolerance),
                _ => false
            };
        }

        internal static List<UnitPoint>? GetLineSplineIntersections(LineParameter line, SplineTool spline)
        {
            List<UnitPoint> intersections = [];
            List<UnitPoint> controlPoints = spline.SplineParam.ControlPoints;
            List<List<UnitPoint>> segments = [];
            List<UnitPoint> segment = [];
            for (int i = 0; i < controlPoints.Count; i++)
            {
                UnitPoint item = controlPoints[i];
                if (segment.Count < 4)
                {
                    segment.Add(item);
                    continue;
                }
                segments.Add([.. segment]);
                segment.Clear();
                if (i != controlPoints.Count - 1)
                {
                    i -= 2;
                }
            }
            if (segment.Count == 4)
            {
                segments.Add([.. segment]);
                segment.Clear();
            }
            else if (segment.Count is > 0 and < 4)
            {
                int num = 4 - segment.Count;
                List<UnitPoint>? previous = segments.LastOrDefault();
                if (previous == null)
                {
                    return null;
                }
                int previousIndex = previous.Count - 2;
                while (previousIndex >= 0 && num != 0)
                {
                    segment.Insert(0, previous[previousIndex]);
                    num--;
                    previousIndex--;
                }
                segments.Add([.. segment]);
                segment.Clear();
            }
            foreach (List<UnitPoint> points in segments)
            {
                List<UnitPoint> hits = CubicSegmentLineIntersections(points, line.StartPoint, line.EndPoint);
                if (hits != null && hits.Count != 0)
                {
                    intersections.AddRange(hits);
                }
            }
            return [.. intersections.Distinct()];
        }

        private static List<UnitPoint> CubicSegmentLineIntersections(List<UnitPoint> controlPoints, UnitPoint lineStart, UnitPoint lineEnd)
        {
            double num = lineEnd.YWhole - lineStart.YWhole;
            double deltaX = lineStart.XWhole - lineEnd.XWhole;
            double constantTerm = (lineStart.XWhole * (lineStart.YWhole - lineEnd.YWhole)) + (lineStart.YWhole * (lineEnd.XWhole - lineStart.XWhole));
            List<double> xCoefficients = CubicCoefficients(controlPoints[0].XWhole, controlPoints[1].XWhole, controlPoints[2].XWhole, controlPoints[3].XWhole);
            List<double> yCoefficients = CubicCoefficients(controlPoints[0].YWhole, controlPoints[1].YWhole, controlPoints[2].YWhole, controlPoints[3].YWhole);
            double item = (num * xCoefficients[0]) + (deltaX * yCoefficients[0]);
            double quadraticTerm = (num * xCoefficients[1]) + (deltaX * yCoefficients[1]);
            double linearTerm = (num * xCoefficients[2]) + (deltaX * yCoefficients[2]);
            double constantCoefficient = (num * xCoefficients[3]) + (deltaX * yCoefficients[3]) + constantTerm;
            List<double> cubic = [item, quadraticTerm, linearTerm, constantCoefficient];
            List<double> equation = cubic;
            List<double> roots = SolveCubicInUnitRange(equation);
            List<UnitPoint> hits = [];
            for (int i = 0; i < 3; i++)
            {
                double rootValue = roots[i];
                double curveX = (xCoefficients[0] * rootValue * rootValue * rootValue) + (xCoefficients[1] * rootValue * rootValue) + (xCoefficients[2] * rootValue) + xCoefficients[3];
                double curveY = (yCoefficients[0] * rootValue * rootValue * rootValue) + (yCoefficients[1] * rootValue * rootValue) + (yCoefficients[2] * rootValue) + yCoefficients[3];
                double lineRatio = (lineEnd.XWhole - lineStart.XWhole == 0.0) ? ((curveY - lineStart.YWhole) / (lineEnd.YWhole - lineStart.YWhole)) : ((curveX - lineStart.XWhole) / (lineEnd.XWhole - lineStart.XWhole));
                if (rootValue < 0.0 || rootValue > 1.0 || lineRatio < 0.0 || lineRatio > 1.0)
                {
                    curveX = -100.0;
                    curveY = -100.0;
                }
                hits.Add(new UnitPoint(curveX, curveY));
            }
            return hits;
        }

        private static List<double> CubicCoefficients(double p0, double p1, double p2, double p3)
        {
            double a = 0.0 - p0 + (3.0 * p1) + (-3.0 * p2) + p3;
            double b = (3.0 * p0) - (6.0 * p1) + (3.0 * p2);
            double c = (-3.0 * p0) + (3.0 * p1);
            List<double> list = [a, b, c, p0];
            return list;
        }

        private static List<double> SolveCubicInUnitRange(List<double> coefficients)
        {
            double num = coefficients[0];
            double bCoefficient = coefficients[1];
            double cCoefficient = coefficients[2];
            double dCoefficient = coefficients[3];
            double normalizedB = bCoefficient / num;
            double normalizedC = cCoefficient / num;
            double normalizedD = dCoefficient / num;
            double qTerm = ((3.0 * normalizedC) - Math.Pow(normalizedB, 2.0)) / 9.0;
            double rTerm = ((9.0 * normalizedB * normalizedC) - (27.0 * normalizedD) - (2.0 * Math.Pow(normalizedB, 3.0))) / 54.0;
            double discriminant = Math.Pow(qTerm, 3.0) + Math.Pow(rTerm, 2.0);
            List<double> roots;
            if (discriminant >= 0.0)
            {
                double sCubeRoot = SignOf(rTerm + Math.Sqrt(discriminant)) * Math.Cbrt(Math.Abs(rTerm + Math.Sqrt(discriminant)));
                double tCubeRoot = SignOf(rTerm - Math.Sqrt(discriminant)) * Math.Cbrt(Math.Abs(rTerm - Math.Sqrt(discriminant)));
                double item = ((0.0 - normalizedB) / 3.0) + (sCubeRoot + tCubeRoot);
                double secondRoot = ((0.0 - normalizedB) / 3.0) - ((sCubeRoot + tCubeRoot) / 2.0);
                double thirdRoot = ((0.0 - normalizedB) / 3.0) - ((sCubeRoot + tCubeRoot) / 2.0);
                double imaginaryPart = Math.Abs(Math.Sqrt(3.0) * (sCubeRoot - tCubeRoot) / 2.0);
                if (imaginaryPart != 0.0)
                {
                    secondRoot = -1.0;
                    thirdRoot = -1.0;
                }
                List<double> candidates = [item, secondRoot, thirdRoot];
                roots = candidates;
            }
            else
            {
                double angleRadians = Math.Acos(rTerm / Math.Sqrt(0.0 - Math.Pow(qTerm, 3.0)));
                double firstTrigRoot = (2.0 * Math.Sqrt(0.0 - qTerm) * Math.Cos(angleRadians / 3.0)) - (normalizedB / 3.0);
                double secondTrigRoot = (2.0 * Math.Sqrt(0.0 - qTerm) * Math.Cos((angleRadians + (Math.PI * 2.0)) / 3.0)) - (normalizedB / 3.0);
                double thirdTrigRoot = (2.0 * Math.Sqrt(0.0 - qTerm) * Math.Cos((angleRadians + (Math.PI * 4.0)) / 3.0)) - (normalizedB / 3.0);
                List<double> trigRoots = [firstTrigRoot, secondTrigRoot, thirdTrigRoot];
                roots = trigRoots;
            }
            for (int i = 0; i < 3; i++)
            {
                if (roots[i] is < 0.0 or > 1.0)
                {
                    roots[i] = -1.0;
                }
            }
            return SortUnitRootsFirst(roots);
        }

        private static int SignOf(double value)
        {
            return value < 0.0 ? -1 : 1;
        }

        private static List<double> SortUnitRootsFirst(List<double> roots)
        {
            bool swapped;
            do
            {
                swapped = false;
                for (int i = 0; i < roots.Count - 1; i++)
                {
                    if ((roots[i + 1] >= 0.0 && roots[i] > roots[i + 1]) || (roots[i] < 0.0 && roots[i + 1] >= 0.0))
                    {
                        swapped = true;
                        (roots[i + 1], roots[i]) = (roots[i], roots[i + 1]);
                    }
                }
            }
            while (swapped);
            return roots;
        }

        public static CollisionStatus QuickLineEllipseIntersectionOnly(LineTool line, EllipseTool ellipse, bool checkForSegmentOnly)
        {
            UnitPoint rotationReferencePoint = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(ellipse);
            double angle = ellipse.EllipseParam.Angle;
            bool applyRotation;
            if (applyRotation = !angle.EqualsInPrecision4(0.0))
            {
                List<IDrawObject> list = [line, ellipse];
                Graphics.Geometry.RectangleF empty = RectangleHelper.GetFullBoundingRectangle(list);
                rotationReferencePoint = RectangleHelper.RectangleCenterPoint(empty);
            }
            ArgumentNullException.ThrowIfNull(line);
            return QuickLineEllipseIntersectionOnly(applyRotation, angle, rotationReferencePoint, line.LineParam, ellipse.EllipseParam, checkForSegmentOnly);
        }

        private static CollisionStatus QuickLineEllipseIntersectionOnly(bool applyRotation, double rotationAngle, UnitPoint rotationReferencePoint, LineParameter lineParameter, EllipseParameter ellipseParameter, bool checkForSegmentOnly)
        {
            CollisionStatus collisionStatus = new();
            _ = lineParameter.CloneParameter();
            _ = ellipseParameter.CloneParameter();
            UnitPoint unitPoint = ellipseParameter.CenterPoint;
            UnitPoint startPoint = lineParameter.StartPoint;
            UnitPoint firstUnitPoint = lineParameter.EndPoint;
            if (applyRotation)
            {
                unitPoint = PointHelper.GetRotatedPoint(unitPoint, rotationReferencePoint, 0.0 - rotationAngle);
                startPoint = PointHelper.GetRotatedPoint(startPoint, rotationReferencePoint, 0.0 - rotationAngle);
                firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, rotationReferencePoint, 0.0 - rotationAngle);
            }
            startPoint -= unitPoint;
            firstUnitPoint -= unitPoint;
            double xRadius = ellipseParameter.XRadius;
            double yRadius = ellipseParameter.YRadius;
            double num = ((firstUnitPoint.X - startPoint.X) * (firstUnitPoint.X - startPoint.X) / xRadius / xRadius) + ((firstUnitPoint.Y - startPoint.Y) * (firstUnitPoint.Y - startPoint.Y) / yRadius / yRadius);
            double linearTerm = (2.0 * startPoint.X * (firstUnitPoint.X - startPoint.X) / xRadius / xRadius) + (2.0 * startPoint.Y * (firstUnitPoint.Y - startPoint.Y) / yRadius / yRadius);
            double constantTerm = (startPoint.X * startPoint.X / xRadius / xRadius) + (startPoint.Y * startPoint.Y / yRadius / yRadius) - 1.0;
            List<double> list = [];
            double discriminant = (linearTerm * linearTerm) - (4.0 * num * constantTerm);
            if (discriminant == 0.0)
            {
                list.Add((0.0 - linearTerm) / 2.0 / num);
            }
            else if (discriminant > 0.0)
            {
                list.Add((0.0 - linearTerm + Math.Sqrt(discriminant)) / 2.0 / num);
                list.Add((0.0 - linearTerm - Math.Sqrt(discriminant)) / 2.0 / num);
            }
            foreach (double item in list)
            {
                double candidate = item;
                if (!checkForSegmentOnly || (candidate >= 0.0 && !(candidate > 1.0)))
                {
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    return collisionStatus;
                }
            }
            return collisionStatus;
        }

        public static IntersectionResultData LineEllipseIntersection(LineTool line, EllipseTool ellipse, bool checkForSegmentOnly)
        {
            UnitPoint rotationReferencePoint = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(ellipse);
            double angle = ellipse.EllipseParam.Angle;
            bool applyRotation;
            if (applyRotation = !angle.EqualsInPrecision4(0.0))
            {
                List<IDrawObject> list = [line, ellipse];
                Graphics.Geometry.RectangleF empty = RectangleHelper.GetFullBoundingRectangle(list);
                rotationReferencePoint = RectangleHelper.RectangleCenterPoint(empty);
            }
            ArgumentNullException.ThrowIfNull(line);
            return LineEllipseIntersection(applyRotation, angle, rotationReferencePoint, line.LineParam, ellipse.EllipseParam, checkForSegmentOnly);
        }

        private static IntersectionResultData LineEllipseIntersection(bool applyRotation, double rotationAngle, UnitPoint rotationReferencePoint, LineParameter lineParameter, EllipseParameter ellipseParameter, bool checkForSegmentOnly)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            _ = lineParameter.CloneParameter();
            _ = ellipseParameter.CloneParameter();
            UnitPoint unitPoint = ellipseParameter.CenterPoint;
            UnitPoint startPoint = lineParameter.StartPoint;
            UnitPoint firstUnitPoint = lineParameter.EndPoint;
            if (applyRotation)
            {
                unitPoint = PointHelper.GetRotatedPoint(unitPoint, rotationReferencePoint, 0.0 - rotationAngle);
                startPoint = PointHelper.GetRotatedPoint(startPoint, rotationReferencePoint, 0.0 - rotationAngle);
                firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, rotationReferencePoint, 0.0 - rotationAngle);
            }
            startPoint -= unitPoint;
            firstUnitPoint -= unitPoint;
            double xRadius = ellipseParameter.XRadius;
            double yRadius = ellipseParameter.YRadius;
            double num = ((firstUnitPoint.X - startPoint.X) * (firstUnitPoint.X - startPoint.X) / xRadius / xRadius) + ((firstUnitPoint.Y - startPoint.Y) * (firstUnitPoint.Y - startPoint.Y) / yRadius / yRadius);
            double linearTerm = (2.0 * startPoint.X * (firstUnitPoint.X - startPoint.X) / xRadius / xRadius) + (2.0 * startPoint.Y * (firstUnitPoint.Y - startPoint.Y) / yRadius / yRadius);
            double constantTerm = (startPoint.X * startPoint.X / xRadius / xRadius) + (startPoint.Y * startPoint.Y / yRadius / yRadius) - 1.0;
            List<double> list = [];
            double discriminant = (linearTerm * linearTerm) - (4.0 * num * constantTerm);
            if (discriminant == 0.0)
            {
                list.Add((0.0 - linearTerm) / 2.0 / num);
            }
            else if (discriminant > 0.0)
            {
                list.Add((0.0 - linearTerm + Math.Sqrt(discriminant)) / 2.0 / num);
                list.Add((0.0 - linearTerm - Math.Sqrt(discriminant)) / 2.0 / num);
            }
            List<UnitPoint> unitPoints = [];
            foreach (double item in list)
            {
                double candidate = item;
                if (!checkForSegmentOnly || (candidate >= 0.0 && candidate <= 1.0))
                {
                    double pointX = startPoint.X + ((firstUnitPoint.X - startPoint.X) * candidate) + unitPoint.X;
                    double pointY = startPoint.Y + ((firstUnitPoint.Y - startPoint.Y) * candidate) + unitPoint.Y;
                    unitPoints.Add(new UnitPoint(pointX, pointY));
                }
            }
            if (!unitPoints.IsNullOrEmpty())
            {
                otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                if (applyRotation)
                {
                    for (int i = 0; i < unitPoints.Count; i++)
                    {
                        unitPoints[i] = PointHelper.GetRotatedPoint(unitPoints[i], rotationReferencePoint, rotationAngle);
                    }
                }
            }
            return new IntersectionResultData(otherCollisionStatus, unitPoints);
        }

    }
}
