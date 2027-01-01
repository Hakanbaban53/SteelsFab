using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ShapeIntersectionHelper
    {
        public enum IntersectionResult
        {
            Intersection,
            NoIntersection,
            Parallel
        }

        /// <summary>The shapes that reach into the rectangle once moved by the offset. Shapes outside it are not copied.</summary>
        public static IReadOnlyList<IShapeParameter> RectangleLineCurveIntersectionExtended(ref RectangleF rectangle, IReadOnlyList<IShapeParameter> shapeParameters, UnitPoint offset = default)
        {
            ArgumentNullException.ThrowIfNull(shapeParameters);
            List<IShapeParameter> list = [];
            bool isMoved = !offset.IsZero;
            foreach (IShapeParameter item in shapeParameters)
            {
                if (item is LightLineParameter line)
                {
                    if (RectangleLineIntersectionExtended(ref rectangle, line.X1 + offset.XWhole, line.Y1 + offset.YWhole, line.X2 + offset.XWhole, line.Y2 + offset.YWhole))
                    {
                        list.Add(isMoved ? line.MovedCopy(offset) : line);
                    }
                }
                else if (item is LightCurveParameter)
                {
                    LightCurveParameter curve = (LightCurveParameter)(isMoved ? item.MovedCopy(offset) : item);
                    if (RectangleCurveIntersectionExtended(ref rectangle, curve))
                    {
                        list.Add(curve);
                    }
                }
            }
            return list;
        }

        public static bool RectangleCurveIntersectionExtended(ref RectangleF rectanglePara, LightCurveParameter curve)
        {
            ArgumentNullException.ThrowIfNull(curve);
            if (rectanglePara.ContainsIn4Precision(curve.X1, curve.Y1))
            {
                return true;
            }
            if (rectanglePara.ContainsIn4Precision(curve.X2, curve.Y2))
            {
                return true;
            }
            LightLineParameter line = new(rectanglePara.Left, rectanglePara.Top, rectanglePara.Left, rectanglePara.Bottom);
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
            {
                return true;
            }
            line = new LightLineParameter(rectanglePara.Right, rectanglePara.Top, rectanglePara.Right, rectanglePara.Bottom);
            if (CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
            {
                return true;
            }
            line = new LightLineParameter(rectanglePara.Left, rectanglePara.Top, rectanglePara.Right, rectanglePara.Top);
            if (CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
            {
                return true;
            }
            line = new LightLineParameter(rectanglePara.Left, rectanglePara.Bottom, rectanglePara.Right, rectanglePara.Bottom);
            return CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0;
        }

        public static bool RectangleLineIntersectionExtended(ref RectangleF rectangle, LightLineParameter line)
        {
            ArgumentNullException.ThrowIfNull(line);
            return RectangleLineIntersectionExtended(ref rectangle, line.X1, line.Y1, line.X2, line.Y2);
        }

        public static bool RectangleLineIntersectionExtended(ref RectangleF rectangle, double lineStartX, double lineStartY, double lineEndX, double lineEndY)
        {
            double num = lineStartX;
            double clippedX = lineEndX;
            if (lineStartX > lineEndX)
            {
                num = lineEndX;
                clippedX = lineStartX;
            }
            if (clippedX > rectangle.Right)
            {
                clippedX = rectangle.Right;
            }
            if (num < rectangle.Left)
            {
                num = rectangle.Left;
            }
            if (num > clippedX)
            {
                return false;
            }
            double startY = lineStartY;
            double endY = lineEndY;
            double deltaX = lineEndX - lineStartX;
            if (Math.Abs(deltaX) > 1E-07)
            {
                double slope = (lineEndY - lineStartY) / deltaX;
                double intercept = lineStartY - (slope * lineStartX);
                startY = (slope * num) + intercept;
                endY = (slope * clippedX) + intercept;
            }
            if (startY > endY)
            {
                (startY, endY) = (endY, startY);
            }
            if (endY > rectangle.Bottom)
            {
                endY = rectangle.Bottom;
            }
            if (startY < rectangle.Top)
            {
                startY = rectangle.Top;
            }
            return startY <= endY;
        }

        public static CollisionStatus LineCurveIntersectionExtended(LightLineParameter fixedLine, LightCurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersectionExtended(movingCurve, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus;
            }
            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double num = LineCurveIntersectionRemovalVerticalDistanceExtended(fixedLine, movingCurve, ref ciP, ref ciP2, extraDistance);
            collisionStatus.CollisionRemovalDistanceY = num + extraDistance;
            return collisionStatus;
        }

        private static double LineCurveIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = LineCurveIntersectionRemovalVerticalDistanceExtended(fixedLine, movingCurve, ref p1, ref p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    LightCurveParameter lightCurveParameter = new(movingCurve.CX, movingCurve.CY + shiftDistance, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + shiftDistance, movingCurve.X2, movingCurve.Y2 + shiftDistance, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveLineIntersectionExtended(lightCurveParameter, fixedLine, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double distance = LineCurveIntersectionRemovalVerticalDistanceExtended(fixedLine, lightCurveParameter, ref ciP, ref ciP2);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double LineCurveIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, LightCurveParameter movingCurve, ref UnitPoint c1, ref UnitPoint c2)
        {
            List<double> list = [];
            double num = (fixedLine.Y1 < fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2;
            double bottomY = movingCurve.CY - movingCurve.Radius;
            double fixedTop = (fixedLine.Y1 > fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2;
            double movingTop = movingCurve.CY + movingCurve.Radius;
            double lineUpperY = ((fixedTop > movingTop) ? fixedTop : movingTop) + 1.0;
            double lowerPointY = ((num < bottomY) ? num : bottomY) - 1.0;
            double distance = LineLineIntersectionVerticalDistanceUpwardExtended(fixedLine, ref movingCurve.X1, ref movingCurve.Y1, ref movingCurve.X1, ref lineUpperY).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineLineIntersectionVerticalDistanceUpwardExtended(fixedLine, ref movingCurve.X2, ref movingCurve.Y2, ref movingCurve.X2, ref lineUpperY).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineCurveIntersectionVerticalDistanceDownwardExtended(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X1, ref lowerPointY, movingCurve, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineCurveIntersectionVerticalDistanceDownwardExtended(ref fixedLine.X2, ref fixedLine.Y2, ref fixedLine.X2, ref lowerPointY, movingCurve, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineCurvePerpendicularVerticalDistanceUpwardExtended(fixedLine, movingCurve, ref c1, ref c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Max();
        }

        public static double LineCurveIntersectionVerticalDistanceDownwardExtended(ref double upperPointX, ref double upperPointY, ref double lowerPointX, ref double lowerPointY, LightCurveParameter curve, double tolerance)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            int num = CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, upperPointX, upperPointY, lowerPointX, lowerPointY, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint point = new(hitX, hitY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? IsPointOnCurveExtended(curve, ref point, tolerance) && LineHelper.IsFloatingPointInLine(ref upperPointX, ref upperPointY, ref lowerPointX, ref lowerPointY, ref point, ref tolerance)
                    ? upperPointY - point.YWhole
                    : 0.0
                : IsPointOnCurveExtended(curve, ref point, tolerance) && LineHelper.IsFloatingPointInLine(ref upperPointX, ref upperPointY, ref lowerPointX, ref lowerPointY, ref point, ref tolerance)
                ? IsPointOnCurveExtended(curve, ref unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(ref upperPointX, ref upperPointY, ref lowerPointX, ref lowerPointY, ref unitPoint, ref tolerance)
                    ? !(point.YWhole < unitPoint.YWhole) ? upperPointY - unitPoint.YWhole : upperPointY - point.YWhole
                    : upperPointY - point.YWhole
                : IsPointOnCurveExtended(curve, ref unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(ref upperPointX, ref upperPointY, ref lowerPointX, ref lowerPointY, ref unitPoint, ref tolerance)
                ? upperPointY - unitPoint.YWhole
                : 0.0;
        }

        public static double LineCurvePerpendicularVerticalDistanceUpwardExtended(LightLineParameter line, LightCurveParameter curve, ref UnitPoint ip1, ref UnitPoint ip2)
        {
            double midX = 0.0;
            double midY = 0.0;
            LineHelper.LineMidpointWhole(ref ip1, ref ip2, ref midX, ref midY);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.X1, line.Y1, line.X2, line.Y2, 0.0);
            double perpendicularX = 0.0;
            double perpendicularY = 0.0;
            HitUtil.LineEndpoint(ref midX, ref midY, num + (Math.PI / 2.0), 1.0, isRounded: false, ref perpendicularX, ref perpendicularY);
            double farX = 0.0;
            double farY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, midX, midY, perpendicularX, perpendicularY, ref farX, ref farY, ref secondX, ref secondY);
            UnitPoint unitPoint = (farY < secondY) ? new UnitPoint(farX, farY) : new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointInCurve(ref curve.CX, ref curve.CY, ref curve.Radius, ref curve.StartAngle, ref curve.EndAngle, ref unitPoint, 1.0, curve.Direction))
            {
                double fourthYWhole = ((line.Y1 > line.Y2) ? line.Y1 : line.Y2) + 1.0;
                double xWhole = unitPoint.XWhole;
                double yWhole = unitPoint.YWhole;
                if (LineHelper.LinesIntersectPoint(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref xWhole, ref yWhole, ref xWhole, ref fourthYWhole, ref farX, ref farY))
                {
                    return farY - yWhole;
                }
            }
            return 0.0;
        }

        public static CollisionStatus LineCurveIntersectionOnly(LightLineParameter fixedLine, LightCurveParameter movingCurve)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersectionExtended(movingCurve, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus;
            }
            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            return collisionStatus;
        }

        public static CollisionStatus LineCircleIntersectionExtended(LightLineParameter fixedLine, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersectionExtended(movingCircle, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                ArgumentNullException.ThrowIfNull(fixedLine);
                if (CircleHelper.IsPointInsideCircle(movingCircle, new UnitPoint(fixedLine.X1, fixedLine.Y1)))
                {
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
                }
                return collisionStatus;
            }
            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double num = LineCircleIntersectionRemovalVerticalDistanceExtended(fixedLine, movingCircle, ref ciP, ref ciP2, extraDistance);
            collisionStatus.CollisionRemovalDistanceY = num + extraDistance;
            return collisionStatus;
        }

        private static double LineCircleIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = LineCircleIntersectionRemovalVerticalDistanceExtended(fixedLine, movingCircle, ref p1, ref p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter circleParameter = new(p3, movingCircle.Radius);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CircleLineIntersectionExtended(circleParameter, fixedLine, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double distance = LineCircleIntersectionRemovalVerticalDistanceExtended(fixedLine, circleParameter, ref ciP, ref ciP2);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double LineCircleIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2)
        {
            List<double> list = [];
            double num = (fixedLine.Y1 < fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2;
            double bottomY = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
            double lineLowerY = ((num < bottomY) ? num : bottomY) - 1.0;
            double distance = LineCircleMaxVerticalDistanceDownwardExtended(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X1, ref lineLowerY, movingCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineCircleMaxVerticalDistanceDownwardExtended(ref fixedLine.X2, ref fixedLine.Y2, ref fixedLine.X2, ref lineLowerY, movingCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineCirclePerpendicularVerticalDistanceUpwardExtended(fixedLine, movingCircle, ref p1, ref p2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Max();
        }

        public static double LineCircleMaxVerticalDistanceDownwardExtended(ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY, CircleParameter movingCircle)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(movingCircle);
            int num = CircleHelper.CircleLineIntersects(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, lineUpperX, lineUpperY, lineLowerX, lineLowerY, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint hitPoint = new(hitX, hitY);
            UnitPoint unitPoint = new(secondX, secondY);
            double intersectionTestTolerance = CommonConstants.IntersectionTestTolerance;
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref hitPoint, ref intersectionTestTolerance)
                    ? 0.0
                    : lineUpperY - hitPoint.YWhole
                : LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref hitPoint, ref intersectionTestTolerance)
                ? LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref unitPoint, ref intersectionTestTolerance)
                    ? !(hitPoint.YWhole < unitPoint.YWhole) ? lineUpperY - unitPoint.YWhole : lineUpperY - hitPoint.YWhole
                    : lineUpperY - hitPoint.YWhole
                : !LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref unitPoint, ref intersectionTestTolerance)
                ? 0.0
                : lineUpperY - unitPoint.YWhole;
        }

        public static double LineCirclePerpendicularVerticalDistanceUpwardExtended(LightLineParameter line, CircleParameter circle, ref UnitPoint p1, ref UnitPoint p2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpoint(p1, p2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.X1, line.Y1, line.X2, line.Y2, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            double thirdYWhole = (hitY < secondY) ? hitY : secondY;
            double thirdXWhole = (hitY < secondY) ? hitX : secondX;
            double fourthYWhole = ((line.Y1 > line.Y2) ? line.Y1 : line.Y2) + 1.0;
            UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.X1, line.Y1, line.X2, line.Y2, thirdXWhole, thirdYWhole, thirdXWhole, fourthYWhole);
            return !thirdUnitPoint.IsEmpty ? thirdUnitPoint.YWhole - thirdYWhole : 0.0;
        }

        public static CollisionStatus LineCircleIntersectionOnly(LightLineParameter fixedLine, CircleParameter movingCircle)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersectionExtended(movingCircle, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                ArgumentNullException.ThrowIfNull(fixedLine);
                if (CircleHelper.IsPointInsideCircle(movingCircle, new UnitPoint(fixedLine.X1, fixedLine.Y1)))
                {
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
                }
                return collisionStatus;
            }
            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            return collisionStatus;
        }

        public static CollisionStatus LineLineIntersectionExtended(LightLineParameter fixedLine, LightLineParameter movingLine, double extraDistance)
        {
            ArgumentNullException.ThrowIfNull(fixedLine);
            ArgumentNullException.ThrowIfNull(movingLine);
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            switch (LineLineIntersectionExtended(movingLine, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP))
            {
                case 0:
                    return otherCollisionStatus;
                case 2:
                    if (fixedLine.X1.AbsoluteEqualsInPrecision(fixedLine.X2, CommonConstants.IntersectionTestTolerance))
                    {
                        double movingBottom = (movingLine.Y1 < movingLine.Y2) ? movingLine.Y1 : movingLine.Y2;
                        double fixedTop = (fixedLine.Y1 > fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2;
                        double gap = fixedTop - movingBottom;
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        otherCollisionStatus.CollisionRemovalDistanceY = gap + extraDistance;
                        return otherCollisionStatus;
                    }
                    otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    otherCollisionStatus.CollisionRemovalDistanceY = extraDistance;
                    return otherCollisionStatus;
                default:
                    {
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        double num = LineLineIntersectionRemovalVerticalDistanceExtended(fixedLine, movingLine);
                        otherCollisionStatus.CollisionRemovalDistanceY = num + extraDistance;
                        return otherCollisionStatus;
                    }
            }
        }

        private static double LineLineIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, LightLineParameter movingLine)
        {
            List<double> list = [];
            double num = (fixedLine.Y1 < fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2;
            double movingBottom = (movingLine.Y1 < movingLine.Y2) ? movingLine.Y1 : movingLine.Y2;
            double fixedTop = (fixedLine.Y1 > fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2;
            double movingTop = (movingLine.Y1 > movingLine.Y2) ? movingLine.Y1 : movingLine.Y2;
            double lineUpperY = ((fixedTop > movingTop) ? fixedTop : movingTop) + 1.0;
            double lineLowerY = ((num < movingBottom) ? num : movingBottom) - 1.0;
            double distance = LineLineIntersectionVerticalDistanceUpwardExtended(fixedLine, ref movingLine.X1, ref movingLine.Y1, ref movingLine.X1, ref lineUpperY).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineLineIntersectionVerticalDistanceUpwardExtended(fixedLine, ref movingLine.X2, ref movingLine.Y2, ref movingLine.X2, ref lineUpperY).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineLineIntersectionVerticalDistanceDownwardExtended(movingLine, ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X1, ref lineLowerY).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineLineIntersectionVerticalDistanceDownwardExtended(movingLine, ref fixedLine.X2, ref fixedLine.Y2, ref fixedLine.X2, ref lineLowerY).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Max();
        }

        private static double LineLineIntersectionVerticalDistanceUpwardExtended(LightLineParameter fixedLine, ref double lineLowerX, ref double lineLowerY, ref double lineUpperX, ref double lineUpperY)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            return LineHelper.LinesIntersectPoint(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref hitX, ref hitY)
                ? hitY - lineLowerY
                : 0.0;
        }

        private static double LineLineIntersectionVerticalDistanceDownwardExtended(LightLineParameter movingLine, ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            return LineHelper.LinesIntersectPoint(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref hitX, ref hitY)
                ? lineUpperY - hitY
                : 0.0;
        }

        public static CollisionStatus LineLineIntersectionOnly(LightLineParameter fixedLine, LightLineParameter movingLine)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            if (LineLineIntersectionExtended(movingLine, fixedLine, CommonConstants.LineIntersectionTestTolerance, ref iP) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            return otherCollisionStatus;
        }

        public static CollisionStatus CurveCurveIntersectionExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, double extraDistance)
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
            int num = CurveCurveIntersectionExtended(fixedCurve, movingCurve, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
            switch (num)
            {
                case 0:
                    return otherCollisionStatus;
                case -1:
                    {
                        CollisionStatus secondCollisionStatus = new()
                        {
                            Intersection = CollisionStatus.IntersectionStatus.IsInside
                        };
                        return secondCollisionStatus;
                    }
                default:
                    {
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        if (num == 3)
                        {
                            otherCollisionStatus.CollisionRemovalDistanceY = extraDistance;
                            return otherCollisionStatus;
                        }
                        double removalDistance = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCurve, ref ciP, ref ciP2, extraDistance);
                        otherCollisionStatus.CollisionRemovalDistanceY = removalDistance + extraDistance;
                        return otherCollisionStatus;
                    }
            }
        }

        private static double CurveCurveIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCurve);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    LightCurveParameter lightCurveParameter = new(movingCurve.CX, movingCurve.CY + shiftDistance, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + shiftDistance, movingCurve.X2, movingCurve.Y2 + shiftDistance, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveCurveIntersectionExtended(fixedCurve, lightCurveParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double distance = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, lightCurveParameter);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double CurveCurveIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve)
        {
            bool fitInside = LightCurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CY - fixedCurve.Radius;
            double bottomY = movingCurve.CY - movingCurve.Radius;
            double fixedTop = fixedCurve.CY + fixedCurve.Radius;
            double movingTop = movingCurve.CY + movingCurve.Radius;
            double lineUpperY = ((fixedTop > movingTop) ? fixedTop : movingTop) + 1.0;
            double lineLowerY = ((num < bottomY) ? num : bottomY) - 1.0;
            double distance = CurveLineIntersectionVerticalDistanceUpwardExtended(fixedCurve, ref movingCurve.X1, ref movingCurve.Y1, ref movingCurve.X1, ref lineUpperY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveLineIntersectionVerticalDistanceUpwardExtended(fixedCurve, ref movingCurve.X2, ref movingCurve.Y2, ref movingCurve.X2, ref lineUpperY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveLineIntersectionVerticalDistanceDownwardsExtended(movingCurve, ref fixedCurve.X1, ref fixedCurve.Y1, ref fixedCurve.X1, ref lineLowerY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveLineIntersectionVerticalDistanceDownwardsExtended(movingCurve, ref fixedCurve.X2, ref fixedCurve.Y2, ref fixedCurve.X2, ref lineLowerY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveCurveVerticalDistanceExtended(fixedCurve, movingCurve).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        public static double CurveLineIntersectionVerticalDistanceUpwardExtended(LightCurveParameter arc, ref double lineLowerX, ref double lineLowerY, ref double lineUpperX, ref double lineUpperY, double tolerance)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            switch (CircleHelper.CircleLineIntersects(arc.CX, arc.CY, arc.Radius, lineLowerX, lineLowerY, lineUpperX, lineUpperY, ref hitX, ref hitY, ref secondX, ref secondY))
            {
                case 0:
                    return 0.0;
                case 1:
                    if (IsPointOnCurveExtended(arc, ref hitX, ref hitY, tolerance) && LineHelper.IsFloatingPointInLine(ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref hitX, ref hitY, ref tolerance))
                    {
                        return hitY - lineLowerY;
                    }
                    return 0.0;
                default:
                    if (IsPointOnCurveExtended(arc, ref hitX, ref hitY, tolerance) && LineHelper.IsFloatingPointInLine(ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref hitX, ref hitY, ref tolerance))
                    {
                        return IsPointOnCurveExtended(arc, ref secondX, ref secondY, tolerance) && LineHelper.IsFloatingPointInLine(ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref secondX, ref secondY, ref tolerance)
                            ? !(hitY < secondY) ? secondY - lineLowerY : hitY - lineLowerY
                            : hitY - lineLowerY;
                    }
                    if (IsPointOnCurveExtended(arc, ref secondX, ref secondY, tolerance) && LineHelper.IsFloatingPointInLine(ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref secondX, ref secondY, ref tolerance))
                    {
                        return secondY - lineLowerY;
                    }
                    return 0.0;
            }
        }

        public static double CurveLineIntersectionVerticalDistanceDownwardsExtended(LightCurveParameter arc, ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY, double tolerance)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            switch (CircleHelper.CircleLineIntersects(arc.CX, arc.CY, arc.Radius, lineUpperX, lineUpperY, lineLowerX, lineLowerY, ref hitX, ref hitY, ref secondX, ref secondY))
            {
                case 0:
                    return 0.0;
                case 1:
                    if (IsPointOnCurveExtended(arc, ref hitX, ref hitY, tolerance) && LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref hitX, ref hitY, ref tolerance))
                    {
                        return lineUpperY - hitY;
                    }
                    return 0.0;
                default:
                    if (IsPointOnCurveExtended(arc, ref hitX, ref hitY, tolerance) && LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref hitX, ref hitY, ref tolerance))
                    {
                        return IsPointOnCurveExtended(arc, ref secondX, ref secondY, tolerance) && LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref secondX, ref secondY, ref tolerance)
                            ? !(hitY > secondY) ? lineUpperY - secondY : lineUpperY - hitY
                            : lineUpperY - hitY;
                    }
                    if (IsPointOnCurveExtended(arc, ref secondX, ref secondY, tolerance) && LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref secondX, ref secondY, ref tolerance))
                    {
                        return lineUpperY - secondY;
                    }
                    return 0.0;
            }
        }

        public static double CurveCurveVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCurve);
            if (LightCurveParameter.FitInside && !(fixedCurve.Radius <= movingCurve.Radius) && movingCurve.CY <= fixedCurve.CY)
            {
                double num = fixedCurve.CX - fixedCurve.Radius;
                double fixedRight = fixedCurve.CX + fixedCurve.Radius;
                double movingLeft = movingCurve.CX - movingCurve.Radius;
                double movingRight = movingCurve.CX + movingCurve.Radius;
                if (!(movingLeft <= num) && movingRight < fixedRight)
                {
                    double radiusDifference = fixedCurve.Radius - movingCurve.Radius;
                    double deltaX = fixedCurve.CX - movingCurve.CX;
                    double chordHeight = Math.Sqrt((radiusDifference * radiusDifference) - (deltaX * deltaX));
                    double absoluteDeltaY = Math.Abs(fixedCurve.CY - movingCurve.CY);
                    return absoluteDeltaY - chordHeight;
                }
                return CurveCircleVerticalDistanceExtended(fixedCurve, movingCurve);
            }
            return CurveCircleVerticalDistanceExtended(fixedCurve, movingCurve);
        }

        public static double CurveCircleVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCurve);
            return CircleCircleVerticalDistanceExtended(ref fixedCurve.CX, ref fixedCurve.CY, ref fixedCurve.Radius, ref movingCurve.CX, ref movingCurve.CY, ref movingCurve.Radius);
        }

        public static CollisionStatus CurveCurveIntersectionOnly(LightCurveParameter fixedCurve, LightCurveParameter movingCurve)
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
            switch (CurveCurveIntersectionExtended(fixedCurve, movingCurve, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2))
            {
                case 0:
                    return otherCollisionStatus;
                case -1:
                    {
                        CollisionStatus secondCollisionStatus = new()
                        {
                            Intersection = CollisionStatus.IntersectionStatus.IsInside
                        };
                        return secondCollisionStatus;
                    }
                default:
                    otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    return otherCollisionStatus;
            }
        }

        public static CollisionStatus CurveCurveInsideIntersectionExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, double extraDistance)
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
            int num = CurveCurveIntersectionExtended(fixedCurve, movingCurve, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
            switch (num)
            {
                case 0:
                    return otherCollisionStatus;
                case -1:
                    {
                        CollisionStatus secondCollisionStatus = new()
                        {
                            Intersection = CollisionStatus.IntersectionStatus.IsInside
                        };
                        return secondCollisionStatus;
                    }
                default:
                    {
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        if (num == 3)
                        {
                            otherCollisionStatus.CollisionRemovalDistanceY = extraDistance;
                            return otherCollisionStatus;
                        }
                        double removalDistance = CurveCurveInsideIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCurve, ref ciP, ref ciP2, extraDistance);
                        otherCollisionStatus.CollisionRemovalDistanceY = removalDistance + extraDistance;
                        return otherCollisionStatus;
                    }
            }
        }

        private static double CurveCurveInsideIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCurve);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    LightCurveParameter lightCurveParameter = new(movingCurve.CX, movingCurve.CY + shiftDistance, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + shiftDistance, movingCurve.X2, movingCurve.Y2 + shiftDistance, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    int hitCount = CurveCurveIntersectionExtended(fixedCurve, lightCurveParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2);
                    if (hitCount < 1)
                    {
                        break;
                    }
                    double distance = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, lightCurveParameter);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        public static CollisionStatus CurveLineIntersectionExtended(LightCurveParameter fixedCurve, LightLineParameter movingLine, double extraDistance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersectionExtended(fixedCurve, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus;
            }
            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double num = CurveLineIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingLine, ref ciP, ref ciP2, extraDistance);
            collisionStatus.CollisionRemovalDistanceY = num + extraDistance;
            return collisionStatus;
        }

        private static double CurveLineIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightLineParameter movingLine, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = CurveLineIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingLine, ref p1, ref p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    LightLineParameter lightLineParameter = new(movingLine.X1, movingLine.Y1 + shiftDistance, movingLine.X2, movingLine.Y2 + shiftDistance);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveLineIntersectionExtended(fixedCurve, lightLineParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double distance = CurveLineIntersectionRemovalVerticalDistanceExtended(fixedCurve, lightLineParameter, ref ciP, ref ciP2);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double CurveLineIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightLineParameter movingLine, ref UnitPoint p1, ref UnitPoint p2)
        {
            bool fitInside = LightCurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CY - fixedCurve.Radius;
            double movingTop = (movingLine.Y1 > movingLine.Y2) ? movingLine.Y1 : movingLine.Y2;
            double fixedTop = fixedCurve.CY + fixedCurve.Radius;
            double movingBottom = (movingLine.Y1 < movingLine.Y2) ? movingLine.Y1 : movingLine.Y2;
            double lineUpperY = ((fixedTop > movingTop) ? fixedTop : movingTop) + 1.0;
            double lineLowerY = ((num < movingBottom) ? num : movingBottom) - 1.0;
            double distance = CurveLineIntersectionVerticalDistanceUpwardExtended(fixedCurve, ref movingLine.X1, ref movingLine.Y1, ref movingLine.X1, ref lineUpperY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveLineIntersectionVerticalDistanceUpwardExtended(fixedCurve, ref movingLine.X2, ref movingLine.Y2, ref movingLine.X2, ref lineUpperY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineLineIntersectionVerticalDistanceDownwardExtended(movingLine, ref fixedCurve.X1, ref fixedCurve.Y1, ref fixedCurve.X1, ref lineLowerY).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineLineIntersectionVerticalDistanceDownwardExtended(movingLine, ref fixedCurve.X2, ref fixedCurve.Y2, ref fixedCurve.X2, ref lineLowerY).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineMidPointToCurveVerticalDistanceExtended(fixedCurve, movingLine, ref p1, ref p2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        public static double LineMidPointToCurveVerticalDistanceExtended(LightCurveParameter curve, LightLineParameter line, ref UnitPoint ip1, ref UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpoint(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.X1, line.Y1, line.X2, line.Y2, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            double ty = (hitY > secondY) ? hitY : secondY;
            double tx = (hitY > secondY) ? hitX : secondX;
            if (IsPointOnCurveExtended(curve, ref tx, ref ty, CommonConstants.IntersectionTestTolerance))
            {
                double fourthYWhole = ((line.Y1 < line.Y2) ? line.Y1 : line.Y2) - 1.0;
                UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.X1, line.Y1, line.X2, line.Y2, tx, ty, tx, fourthYWhole);
                if (!thirdUnitPoint.IsEmpty)
                {
                    return ty - thirdUnitPoint.YWhole;
                }
            }
            return 0.0;
        }

        public static CollisionStatus CurveLineIntersectionOnly(LightCurveParameter fixedCurve, LightLineParameter movingLine)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersectionExtended(fixedCurve, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus;
            }
            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            return collisionStatus;
        }

        public static CollisionStatus CurveCircleIntersectionExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            int num = CurveCircleIntersectionExtended(fixedCurve, movingCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
            switch (num)
            {
                case 0:
                    return collisionStatus;
                case -1:
                    return new CollisionStatus(CollisionStatus.IntersectionStatus.IsInside);
                default:
                    {
                        collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        if (num == 3)
                        {
                            collisionStatus.CollisionRemovalDistanceY = extraDistance;
                            return collisionStatus;
                        }
                        double removalDistance = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCircle, ref c, ref c2, extraDistance);
                        collisionStatus.CollisionRemovalDistanceY = removalDistance + extraDistance;
                        return collisionStatus;
                    }
            }
        }

        private static double CurveCircleIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCircle);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter circleParameter = new(p3, movingCircle.Radius);
                    UnitPoint c = UnitPoint.Empty;
                    UnitPoint c2 = UnitPoint.Empty;
                    if (CurveCircleIntersectionExtended(fixedCurve, circleParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2) == 0)
                    {
                        break;
                    }
                    double distance = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, circleParameter);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double CurveCircleIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle)
        {
            bool fitInside = LightCurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CY - fixedCurve.Radius;
            double bottomY = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
            double lineLowerY = ((num < bottomY) ? num : bottomY) - 1.0;
            double distance = CircleLineIntersectionVerticalDistanceDownwardExtended(ref fixedCurve.X1, ref fixedCurve.Y1, ref fixedCurve.X1, ref lineLowerY, ref movingCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CircleLineIntersectionVerticalDistanceDownwardExtended(ref fixedCurve.X2, ref fixedCurve.Y2, ref fixedCurve.X2, ref lineLowerY, ref movingCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CurveToCircleVerticalDistanceExtended(fixedCurve, movingCircle).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        public static double CircleLineIntersectionVerticalDistanceDownwardExtended(ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY, ref CircleParameter circle, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(circle);
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            switch (CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, lineUpperX, lineUpperY, lineLowerX, lineLowerY, ref hitX, ref hitY, ref secondX, ref secondY))
            {
                case 0:
                    return 0.0;
                case 1:
                    if (!LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref hitX, ref hitY, ref tolerance))
                    {
                        return 0.0;
                    }
                    return lineUpperY - hitY;
                default:
                    if (LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref hitX, ref hitY, ref tolerance))
                    {
                        return LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref secondX, ref secondY, ref tolerance)
                            ? !(hitY > secondY) ? lineUpperY - secondY : lineUpperY - hitY
                            : lineUpperY - hitY;
                    }
                    if (!LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref secondX, ref secondY, ref tolerance))
                    {
                        return 0.0;
                    }
                    return lineUpperY - secondY;
            }
        }

        private static double CurveToCircleVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle)
        {
            if (LightCurveParameter.FitInside && !(fixedCurve.Radius <= movingCircle.Radius) && movingCircle.CenterPoint.YWhole <= fixedCurve.CY)
            {
                double num = fixedCurve.CX - fixedCurve.Radius;
                double fixedRight = fixedCurve.CX + fixedCurve.Radius;
                double movingLeft = movingCircle.CenterPoint.XWhole - movingCircle.Radius;
                double movingRight = movingCircle.CenterPoint.XWhole + movingCircle.Radius;
                if (!(movingLeft <= num) && movingRight < fixedRight)
                {
                    double radiusDifference = fixedCurve.Radius - movingCircle.Radius;
                    double deltaX = fixedCurve.CX - movingCircle.CenterPoint.XWhole;
                    double chordHeight = Math.Sqrt((radiusDifference * radiusDifference) - (deltaX * deltaX));
                    double absoluteDeltaY = Math.Abs(fixedCurve.CY - movingCircle.CenterPoint.YWhole);
                    return absoluteDeltaY - chordHeight;
                }
                return CurveCircleVerticalDistanceExtended(fixedCurve, movingCircle);
            }
            return CurveCircleVerticalDistanceExtended(fixedCurve, movingCircle);
        }

        public static double CurveCircleVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCircle);
            return CircleCircleVerticalDistanceExtended(ref fixedCurve.CX, ref fixedCurve.CY, ref fixedCurve.Radius, movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius);
        }

        public static CollisionStatus CurveCircleIntersectionOnly(LightCurveParameter fixedCurve, CircleParameter movingCircle)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            switch (CurveCircleIntersectionExtended(fixedCurve, movingCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2))
            {
                case 0:
                    return collisionStatus;
                case -1:
                    return new CollisionStatus(CollisionStatus.IntersectionStatus.IsInside);
                default:
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    return collisionStatus;
            }
        }

        public static CollisionStatus CurveCircleInsideIntersectionExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            int num = CurveCircleIntersectionExtended(fixedCurve, movingCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
            switch (num)
            {
                case 0:
                    return collisionStatus;
                case -1:
                    return new CollisionStatus(CollisionStatus.IntersectionStatus.IsInside);
                default:
                    {
                        collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        if (num == 3)
                        {
                            collisionStatus.CollisionRemovalDistanceY = extraDistance;
                            return collisionStatus;
                        }
                        double removalDistance = CurveCircleInsideIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCircle, ref c, ref c2, extraDistance);
                        collisionStatus.CollisionRemovalDistanceY = removalDistance + extraDistance;
                        return collisionStatus;
                    }
            }
        }

        private static double CurveCircleInsideIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCircle);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter circleParameter = new(p3, movingCircle.Radius);
                    UnitPoint c = UnitPoint.Empty;
                    UnitPoint c2 = UnitPoint.Empty;
                    int hitCount = CurveCircleIntersectionExtended(fixedCurve, circleParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2);
                    if (hitCount < 1)
                    {
                        break;
                    }
                    double distance = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, circleParameter);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        public static CollisionStatus CircleLineIntersectionExtended(CircleParameter fixedCircle, LightLineParameter movingLine, double extraDistance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersectionExtended(fixedCircle, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                ArgumentNullException.ThrowIfNull(movingLine);
                if (!CircleHelper.IsPointInsideCircle(fixedCircle, ref movingLine.X1, ref movingLine.Y1))
                {
                    return collisionStatus;
                }
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
            }
            else
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            double num = CircleLineIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingLine, ref ciP, ref ciP2, extraDistance);
            collisionStatus.CollisionRemovalDistanceY = num + extraDistance;
            return collisionStatus;
        }

        private static double CircleLineIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightLineParameter movingLine, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = CircleLineIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingLine, ref p1, ref p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    LightLineParameter lightLineParameter = new(movingLine.X1, movingLine.Y1 + shiftDistance, movingLine.X2, movingLine.Y2 + shiftDistance);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CircleLineIntersectionExtended(fixedCircle, lightLineParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double distance = CircleLineIntersectionRemovalVerticalDistanceExtended(fixedCircle, lightLineParameter, ref p1, ref p2);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double CircleLineIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightLineParameter movingLine, ref UnitPoint c1, ref UnitPoint c2)
        {
            List<double> list = [];
            double num = (movingLine.Y1 > movingLine.Y2) ? movingLine.Y1 : movingLine.Y2;
            double topY = fixedCircle.CenterPoint.Y + fixedCircle.Radius;
            double uy = ((num > topY) ? num : topY) + 1.0;
            double distance = CircleLineIntersectionVerticalDistanceUpwardExtended(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X1, ref uy, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CircleLineIntersectionVerticalDistanceUpwardExtended(ref movingLine.X2, ref movingLine.Y2, ref movingLine.X2, ref uy, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CircleLinePerpendicularVerticalDistanceDownwardExtended(fixedCircle, movingLine, ref c1, ref c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Min();
        }

        public static double CircleLineIntersectionVerticalDistanceUpwardExtended(ref double lx1, ref double ly1, ref double ux2, ref double uy2, CircleParameter circle, double tolerance)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            int num = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, ux2, uy2, lx1, ly1, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint hitPoint = new(hitX, hitY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(ref ux2, ref uy2, ref lx1, ref ly1, ref hitPoint, ref tolerance)
                    ? 0.0
                    : hitPoint.YWhole - ly1
                : LineHelper.IsFloatingPointInLine(ref ux2, ref uy2, ref lx1, ref ly1, ref hitPoint, ref tolerance)
                ? LineHelper.IsFloatingPointInLine(ref ux2, ref uy2, ref lx1, ref ly1, ref unitPoint, ref tolerance)
                    ? !(hitPoint.YWhole < unitPoint.YWhole) ? unitPoint.YWhole - ly1 : hitPoint.YWhole - ly1
                    : hitPoint.YWhole - ly1
                : !LineHelper.IsFloatingPointInLine(ref ux2, ref uy2, ref lx1, ref ly1, ref unitPoint, ref tolerance)
                ? 0.0
                : unitPoint.YWhole - ly1;
        }

        public static double CircleLinePerpendicularVerticalDistanceDownwardExtended(CircleParameter circle, LightLineParameter line, ref UnitPoint ip1, ref UnitPoint ip2)
        {
            double midX = 0.0;
            double midY = 0.0;
            LineHelper.LineMidpointWhole(ref ip1, ref ip2, ref midX, ref midY);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.X1, line.Y1, line.X2, line.Y2, 0.0);
            double perpendicularX = 0.0;
            double perpendicularY = 0.0;
            HitUtil.LineEndpoint(ref midX, ref midY, num + (Math.PI / 2.0), 1.0, isRounded: false, ref perpendicularX, ref perpendicularY);
            double thirdXWhole = 0.0;
            double thirdYWhole = 0.0;
            double otherThirdXWhole = 0.0;
            double otherThirdYWhole = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, midX, midY, perpendicularX, perpendicularY, ref thirdXWhole, ref thirdYWhole, ref otherThirdXWhole, ref otherThirdYWhole);
            if (thirdYWhole > otherThirdYWhole)
            {
                double fourthYWhole = ((line.Y1 < line.Y2) ? line.Y1 : line.Y2) - 1.0;
                UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.X1, line.Y1, line.X2, line.Y2, thirdXWhole, thirdYWhole, thirdXWhole, fourthYWhole);
                return !unitPoint.IsEmpty ? thirdYWhole - unitPoint.YWhole : 0.0;
            }
            double otherFourthYWhole = ((line.Y1 < line.Y2) ? line.Y1 : line.Y2) - 1.0;
            UnitPoint otherUnitPoint = LineHelper.LinesIntersectPoint(line.X1, line.Y1, line.X2, line.Y2, otherThirdXWhole, otherThirdYWhole, otherThirdXWhole, otherFourthYWhole);
            return !otherUnitPoint.IsEmpty ? otherThirdYWhole - otherUnitPoint.YWhole : 0.0;
        }

        public static CollisionStatus CircleLineIntersectionOnly(CircleParameter fixedCircle, LightLineParameter movingLine)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersectionExtended(fixedCircle, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                ArgumentNullException.ThrowIfNull(movingLine);
                if (!CircleHelper.IsPointInsideCircle(fixedCircle, ref movingLine.X1, ref movingLine.Y1))
                {
                    return collisionStatus;
                }
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
                return collisionStatus;
            }
            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            return collisionStatus;
        }

        public static CollisionStatus CircleCurveIntersectionExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            int num = CurveCircleIntersectionExtended(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
            switch (num)
            {
                case 0:
                    return collisionStatus;
                case 3:
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    collisionStatus.CollisionRemovalDistanceY = extraDistance;
                    return collisionStatus;
                default:
                    {
                        collisionStatus.Intersection = (num != -1) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside;
                        double removalDistance = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingCurve, ref c, ref c2, extraDistance);
                        collisionStatus.CollisionRemovalDistanceY = removalDistance + extraDistance;
                        return collisionStatus;
                    }
            }
        }

        private static double CircleCurveIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingCurve, ref p1, ref p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    LightCurveParameter lightCurveParameter = new(movingCurve.CX, movingCurve.CY + shiftDistance, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + shiftDistance, movingCurve.X2, movingCurve.Y2 + shiftDistance, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint c = UnitPoint.Empty;
                    UnitPoint c2 = UnitPoint.Empty;
                    if (CurveCircleIntersectionExtended(lightCurveParameter, fixedCircle, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2) == 0)
                    {
                        break;
                    }
                    double distance = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, lightCurveParameter, ref c, ref c2);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double CircleCurveIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, ref UnitPoint c1, ref UnitPoint c2)
        {
            bool fitInside = LightCurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius;
            double topY = movingCurve.CY + movingCurve.Radius;
            double uy = ((num > topY) ? num : topY) + 1.0;
            double distance = CircleLineIntersectionVerticalDistanceUpwardExtended(ref movingCurve.X1, ref movingCurve.Y1, ref movingCurve.X1, ref uy, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CircleLineIntersectionVerticalDistanceUpwardExtended(ref movingCurve.X2, ref movingCurve.Y2, ref movingCurve.X2, ref uy, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = CircleToCurveVerticalDistanceUpwardExtended(fixedCircle, movingCurve, ref c1, ref c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double CircleToCurveVerticalDistanceUpwardExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(p1, p2);
            double num = LineHelper.LineAngleR(p1, p2, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            if (CircleHelper.CircleLineIntersects(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY) == 0)
            {
                return 0.0;
            }
            double y = movingCurve.CY - movingCurve.Radius - 1.0;
            double contactX = (hitY > secondY) ? secondX : hitX;
            double contactY = (hitY > secondY) ? secondY : hitY;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int hitCount = CurveLineIntersectionExtended(movingCurve, new LightLineParameter(contactX, contactY, contactX, y), CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
            if (hitCount == 0)
            {
                contactX = (hitY < secondY) ? secondX : hitX;
                contactY = (hitY < secondY) ? secondY : hitY;
                hitCount = CurveLineIntersectionExtended(movingCurve, new LightLineParameter(contactX, contactY, contactX, y), CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (hitCount == 0)
                {
                    return 0.0;
                }
            }
            return hitCount == 1 ? contactY - iP.YWhole : contactY - ((iP.YWhole > iP2.YWhole) ? iP.YWhole : iP2.YWhole);
        }

        public static CollisionStatus CircleCurveIntersectionOnly(CircleParameter fixedCircle, LightCurveParameter movingCurve)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            int num = CurveCircleIntersectionExtended(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
            switch (num)
            {
                case 0:
                    return collisionStatus;
                case 3:
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    return collisionStatus;
                default:
                    collisionStatus.Intersection = (num != -1) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside;
                    return collisionStatus;
            }
        }

        public static CollisionStatus CircleCurveInsideIntersectionExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            int num = CurveCircleIntersectionExtended(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
            switch (num)
            {
                case 0:
                    return collisionStatus;
                case 3:
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    collisionStatus.CollisionRemovalDistanceY = extraDistance;
                    return collisionStatus;
                default:
                    {
                        collisionStatus.Intersection = (num != -1) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside;
                        double removalDistance = CircleCurveInsideIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingCurve, ref c, ref c2, extraDistance);
                        collisionStatus.CollisionRemovalDistanceY = removalDistance + extraDistance;
                        return collisionStatus;
                    }
            }
        }

        private static double CircleCurveInsideIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
        {
            double num = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingCurve, ref p1, ref p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    LightCurveParameter lightCurveParameter = new(movingCurve.CX, movingCurve.CY + shiftDistance, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + shiftDistance, movingCurve.X2, movingCurve.Y2 + shiftDistance, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint c = UnitPoint.Empty;
                    UnitPoint c2 = UnitPoint.Empty;
                    int hitCount = CurveCircleIntersectionExtended(lightCurveParameter, fixedCircle, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2);
                    if (hitCount < 1)
                    {
                        break;
                    }
                    double distance = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, lightCurveParameter, ref c, ref c2);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        public static int CircleLineIntersectionExtended(CircleParameter? circle, LightLineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.X1, line.Y1, line.X2, line.Y2, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(hitX, hitY);
            iP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                ciP1 = new UnitPoint(hitX, hitY);
                ciP2 = new UnitPoint(hitX, hitY);
                return !LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance) ? 0 : 1;
            }
            ciP1 = new UnitPoint(hitX, hitY);
            ciP2 = new UnitPoint(secondX, secondY);
            int hitCount = 0;
            if (LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + (LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP2, ref tolerance) ? 1 : 0);
        }

        public static int CurveLineIntersectionExtended(LightCurveParameter curve, LightLineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, line.X1, line.Y1, line.X2, line.Y2, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(hitX, hitY);
            iP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                ciP1 = new UnitPoint(hitX, hitY);
                ciP2 = new UnitPoint(hitX, hitY);
                return IsPointOnCurveExtended(curve, ref iP1, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance)
                    ? 1
                    : 0;
            }
            ciP1 = new UnitPoint(hitX, hitY);
            ciP2 = new UnitPoint(secondX, secondY);
            int hitCount = 0;
            if (IsPointOnCurveExtended(curve, ref iP1, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + ((IsPointOnCurveExtended(curve, ref iP2, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP2, ref tolerance)) ? 1 : 0);
        }

        public static int CurveLineIntersectionExtended(LightCurveParameter curve, LightLineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, line.X1, line.Y1, line.X2, line.Y2, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(hitX, hitY);
            iP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                return IsPointOnCurveExtended(curve, ref iP1, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance)
                    ? 1
                    : 0;
            }
            int hitCount = 0;
            if (IsPointOnCurveExtended(curve, ref iP1, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + ((IsPointOnCurveExtended(curve, ref iP2, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP2, ref tolerance)) ? 1 : 0);
        }

        public static bool IsPointOnCurveExtended(LightCurveParameter curve, ref UnitPoint point, double tolerance)
        {
            double tx = point.XWhole;
            double ty = point.YWhole;
            bool result = IsPointOnCurveExtended(curve, ref tx, ref ty, tolerance);
            point.XWhole = tx;
            point.YWhole = ty;
            return result;
        }

        public static bool IsPointOnCurveExtended(LightCurveParameter curve, ref double tx, ref double ty, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(curve);
            double pointAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(curve.CX, curve.CY, tx, ty, 0.0)).RoundToSmallPrecision();
            tolerance = ArcHelper.GetArcSweepAngle(curve.Radius, tolerance);
            return IsAngleOnCurve(curve.StartAngle, curve.EndAngle, curve.Direction, pointAngle, tolerance);
        }

        public static IntersectionResult LineSegmentsIntersectExtended(ref double firstStartX, ref double firstStartY, ref double firstEndX, ref double firstEndY, ref double secondStartX, ref double secondStartY, ref double secondEndX, ref double secondEndY, ref double intersectionX, ref double intersectionY)
        {
            float num = (float)firstStartX;
            float startY = (float)firstStartY;
            float endX = (float)firstEndX;
            float endY = (float)firstEndY;
            float otherStartX = (float)secondStartX;
            float otherStartY = (float)secondStartY;
            float otherEndX = (float)secondEndX;
            float otherEndY = (float)secondEndY;
            float deltaY = endY - startY;
            float otherDeltaX = otherEndX - otherStartX;
            float deltaX = endX - num;
            float otherDeltaY = otherEndY - otherStartY;
            float denominator = (otherDeltaY * deltaX) - (otherDeltaX * deltaY);
            if (Math.Abs(denominator) <= CommonConstants.LineIntersectionTestTolerance)
            {
                return IntersectionResult.Parallel;
            }
            float offsetY = startY - otherStartY;
            float offsetX = num - otherStartX;
            float firstNumerator = (otherDeltaX * offsetY) - (otherDeltaY * offsetX);
            float secondNumerator = (deltaX * offsetY) - (deltaY * offsetX);
            float firstRatio = firstNumerator / denominator;
            float secondRatio = secondNumerator / denominator;
            if (!firstRatio.LessThanInPrecision(0f, CommonConstants.LineIntersectionTolerance) && !firstRatio.GreaterThanInPrecision(1f, CommonConstants.LineIntersectionTolerance) && !secondRatio.LessThanInPrecision(0f, CommonConstants.LineIntersectionTolerance) && !secondRatio.GreaterThanInPrecision(1f, CommonConstants.LineIntersectionTolerance))
            {
                intersectionX = num + (firstRatio * deltaX);
                intersectionY = startY + (firstRatio * deltaY);
                return IntersectionResult.Intersection;
            }
            return IntersectionResult.NoIntersection;
        }

        public static IntersectionResult LineSegmentsIntersectExtended(LightLineParameter line, LightLineParameter otherLine, ref double ix, ref double iy)
        {
            ArgumentNullException.ThrowIfNull(line);
            ArgumentNullException.ThrowIfNull(otherLine);
            return LineSegmentsIntersectExtended(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref otherLine.X1, ref otherLine.Y1, ref otherLine.X2, ref otherLine.Y2, ref ix, ref iy);
        }

        public static int LineLineIntersectionExtended(LightLineParameter fixedLine, LightLineParameter movingLine, double tolerance, ref UnitPoint iP1)
        {
            double ix = 0.0;
            double iy = 0.0;
            switch (LineSegmentsIntersectExtended(fixedLine, movingLine, ref ix, ref iy))
            {
                case IntersectionResult.NoIntersection:
                    return 0;
                case IntersectionResult.Parallel:
                    if (!LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref movingLine.X1, ref movingLine.Y1, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref movingLine.X2, ref movingLine.Y2, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref fixedLine.X1, ref fixedLine.Y1, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref fixedLine.X2, ref fixedLine.Y2, ref tolerance))
                    {
                        return 0;
                    }
                    return 2;
                default:
                    iP1 = new UnitPoint(ix, iy);
                    if (LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref ix, ref iy, ref tolerance) && LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref ix, ref iy, ref tolerance))
                    {
                        return 1;
                    }
                    return 0;
            }
        }

        public static int CurveCurveIntersectionExtended(LightCurveParameter first, LightCurveParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            int num = 0;
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondIntersectionX = 0.0;
            double secondIntersectionY = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            int hitCount = CircleHelper.CircleCirlceIntersects(first.CX, first.CY, first.Radius, second.CX, second.CY, second.Radius, ref intersectionX, ref intersectionY, ref secondIntersectionX, ref secondIntersectionY);
            if (hitCount < 1)
            {
                return num;
            }
            if (hitCount == 2)
            {
                return IsPointOnCurveExtended(first, ref second.X1, ref second.Y1, tolerance)
                    ? 3
                    : IsPointOnCurveExtended(first, ref second.X2, ref second.Y2, tolerance)
                    ? 3
                    : IsPointOnCurveExtended(second, ref first.X1, ref first.Y1, tolerance) ? 3 : 0;
            }
            iP1 = new UnitPoint(intersectionX, intersectionY);
            iP2 = new UnitPoint(secondIntersectionX, secondIntersectionY);
            ciP1 = new UnitPoint(intersectionX, intersectionY);
            ciP2 = new UnitPoint(secondIntersectionX, secondIntersectionY);
            if (IsPointOnCurveExtended(first, ref iP1, tolerance) && IsPointOnCurveExtended(second, ref iP1, tolerance))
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
            if (IsPointOnCurveExtended(first, ref iP2, tolerance) && IsPointOnCurveExtended(second, ref iP2, tolerance))
            {
                num++;
            }
            return num;
        }

        public static int CurveCircleIntersectionExtended(LightCurveParameter first, CircleParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint c1, ref UnitPoint c2)
        {
            int num = 0;
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondIntersectionX = 0.0;
            double secondIntersectionY = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            int hitCount = CircleHelper.CircleCirlceIntersects(first.CX, first.CY, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref intersectionX, ref intersectionY, ref secondIntersectionX, ref secondIntersectionY);
            if (hitCount < 1)
            {
                return hitCount;
            }
            if (hitCount == 2)
            {
                return 3;
            }
            iP1 = new UnitPoint(intersectionX, intersectionY);
            iP2 = new UnitPoint(secondIntersectionX, secondIntersectionY);
            c1 = new UnitPoint(intersectionX, intersectionY);
            c2 = new UnitPoint(secondIntersectionX, secondIntersectionY);
            if (IsPointOnCurveExtended(first, ref intersectionX, ref intersectionY, tolerance))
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
            if (IsPointOnCurveExtended(first, ref secondIntersectionX, ref secondIntersectionY, tolerance))
            {
                num++;
            }
            return num == 0 && PointHelper.Distance(first.X1, first.Y1, second.CenterPoint.XWhole, second.CenterPoint.YWhole) < second.Radius
                ? -1
                : num;
        }

        public static double CircleCircleVerticalDistanceExtended(ref double firstX, ref double firstY, ref double firstRadius, ref double secondX, ref double secondY, ref double secondRadius)
        {
            double x = Math.Abs(firstX - secondX);
            double num = Math.Sqrt(Math.Pow(firstX - secondX, 2.0) + Math.Pow(firstY - secondY, 2.0));
            double radiusSum = firstRadius + secondRadius;
            if (num < radiusSum)
            {
                double contactY = firstY + Math.Abs(Math.Sqrt(Math.Pow(radiusSum, 2.0) - Math.Pow(x, 2.0)));
                return contactY - secondY;
            }
            return 0.0;
        }

        public static double CircleCircleVerticalDistanceExtended(ref double firstX, ref double firstY, ref double firstRadius, double xWhole, double yWhole, double secondRadius)
        {
            double x = Math.Abs(firstX - xWhole);
            double num = Math.Sqrt(Math.Pow(firstX - xWhole, 2.0) + Math.Pow(firstY - yWhole, 2.0));
            double radiusSum = firstRadius + secondRadius;
            if (num < radiusSum)
            {
                double contactY = firstY + Math.Abs(Math.Sqrt(Math.Pow(radiusSum, 2.0) - Math.Pow(x, 2.0)));
                return contactY - yWhole;
            }
            return 0.0;
        }

        public static double CircleInsideRemovalVerticalDistanceExtended(CircleParameter fixedShape, IReadOnlyList<IShapeParameter> lineCurveList)
        {
            ArgumentNullException.ThrowIfNull(fixedShape);
            ArgumentNullException.ThrowIfNull(lineCurveList);
            UnitPoint lowest = FindBoundaryExtreme(lineCurveList, lowest: true);
            if (lowest.IsEmpty)
            {
                return 0.0;
            }
            double y = fixedShape.CenterPoint.YWhole + fixedShape.Radius + 1.0;
            LightLineParameter separator = new(lowest.XWhole, lowest.YWhole, lowest.XWhole, y);
            return CircleLineIntersectionExtended(fixedShape, separator, 1.0).CollisionRemovalDistanceY;
        }

        public static double LineCurveInsideRemovalVerticalDistanceExtended(IReadOnlyList<IShapeParameter> lineCurveList, CircleParameter movingShape)
        {
            ArgumentNullException.ThrowIfNull(lineCurveList);
            ArgumentNullException.ThrowIfNull(movingShape);
            UnitPoint highest = FindBoundaryExtreme(lineCurveList, lowest: false);
            if (highest.IsEmpty)
            {
                return 0.0;
            }
            double y = movingShape.CenterPoint.YWhole - movingShape.Radius - 1.0;
            LightLineParameter separator = new(highest.XWhole, highest.YWhole, highest.XWhole, y);
            return LineCircleIntersectionExtended(separator, movingShape, 1.0).CollisionRemovalDistanceY;
        }

        private static UnitPoint FindBoundaryExtreme(IReadOnlyList<IShapeParameter> boundary, bool lowest)
        {
            UnitPoint extreme = UnitPoint.Empty;
            foreach (IShapeParameter shape in boundary)
            {
                UnitPoint point = shape switch
                {
                    LightLineParameter line => lowest ? line.GetLowerPoint() : line.GetUpperPoint(),
                    LightCurveParameter curve => lowest ? curve.GetLowerPoint() : curve.GetUpperPoint(),
                    _ => UnitPoint.Empty
                };
                if (!point.IsEmpty && (extreme.IsEmpty || (lowest ? point.YWhole < extreme.YWhole : point.YWhole > extreme.YWhole)))
                {
                    extreme = point;
                }
            }
            return extreme;
        }

        public static UnitPoint CalculateLowestPointOfObjectExtended(IShapeParameter shape)
        {
            ArgumentNullException.ThrowIfNull(shape);
            return shape switch
            {
                LightLineParameter line => line.GetLowerPoint(),
                LightCurveParameter curve => curve.GetLowerPoint(),
                CircleParameter circle => new UnitPoint(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole - circle.Radius),
                _ => CalculateLowestEndpoint(shape.Points)
            };
        }

        private static UnitPoint CalculateLowestEndpoint(UnitPoint[] points)
        {
            if (points.Length == 0)
            {
                return UnitPoint.Empty;
            }
            UnitPoint first = points[0];
            UnitPoint last = points[^1];
            return first.YWhole > last.YWhole ? last : first;
        }

        public static double LineCurveLineCurveInsideRemovalVerticalDistanceExtended(IEnumerable<IShapeParameter> items, IEnumerable<IShapeParameter> otherItems, double bottom, double clearance)
        {
            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(otherItems);
            UnitPoint lowest = UnitPoint.Empty;
            foreach (IShapeParameter shape in otherItems)
            {
                UnitPoint point = CalculateLowestPointOfObjectExtended(shape);
                if (!point.IsEmpty && (lowest.IsEmpty || point.YWhole < lowest.YWhole))
                {
                    lowest = point;
                }
            }
            if (lowest.IsEmpty)
            {
                return 0.0;
            }

            List<double> distances = [];
            LightLineParameter movingLine = new(lowest.XWhole, lowest.YWhole, lowest.XWhole, bottom + 1.0);
            foreach (IShapeParameter shape in items)
            {
                CollisionStatus? collision = shape switch
                {
                    LightLineParameter line => LineLineIntersectionExtended(line, movingLine, clearance),
                    LightCurveParameter curve => CurveLineIntersectionExtended(curve, movingLine, clearance),
                    _ => null
                };
                if (collision is { Intersection: CollisionStatus.IntersectionStatus.Intersection, CollisionRemovalDistanceY: > 0.0 })
                {
                    distances.Add(collision.CollisionRemovalDistanceY);
                }
            }
            return distances.Count == 0 ? 0.0 : distances.Min();
        }

        public static bool IsValidLineCurveIntersetionExtended(LightLineParameter line, LightCurveParameter curve, double tolerance)
        {
            double num = CommonConstants.IntersectionTestTolerance;
            if (num > tolerance)
            {
                num = tolerance;
            }
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int hitCount = CurveLineIntersectionExtended(curve, line, num, ref iP, ref iP2);
            if (hitCount == 0)
            {
                return true;
            }
            if (PointHelper.Distance(iP, iP2) <= tolerance)
            {
                hitCount = 1;
            }
            if (IsObjectsAreConnectedAtIntersectingPoint(curve, line, iP, tolerance))
            {
                iP = iP2;
                hitCount--;
            }
            if (hitCount == 1 && IsObjectsAreConnectedAtIntersectingPoint(curve, line, iP, tolerance))
            {
                iP = iP2;
                hitCount--;
            }
            switch (hitCount)
            {
                case 0:
                    return true;
                case 1:
                    if (PointHelper.Distance(curve.X1, curve.Y1, iP.XWhole, iP.YWhole) <= tolerance || PointHelper.Distance(curve.X2, curve.Y2, iP.XWhole, iP.YWhole) <= tolerance || PointHelper.Distance(line.X1, line.Y1, iP.XWhole, iP.YWhole) <= tolerance || PointHelper.Distance(line.X2, line.Y2, iP.XWhole, iP.YWhole) <= tolerance)
                    {
                        return true;
                    }
                    break;
                default:
                    break;
            }
            return (PointHelper.Distance(curve.X1, curve.Y1, line.X1, line.Y1) <= tolerance || PointHelper.Distance(curve.X1, curve.Y1, line.X2, line.Y2) <= tolerance) && (PointHelper.Distance(curve.X2, curve.Y2, line.X1, line.Y1) <= tolerance || PointHelper.Distance(curve.X2, curve.Y2, line.X2, line.Y2) <= tolerance);
        }

        public static bool IsValidCurveCurveIntersectionExtended(LightCurveParameter first, LightCurveParameter second, double tolerance)
        {
            double num = CommonConstants.IntersectionTestTolerance;
            if (num > tolerance)
            {
                num = tolerance;
            }
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            int hitCount = CurveCurveIntersectionExtended(first, second, num, ref iP, ref iP2, ref ciP, ref ciP2);
            switch (hitCount)
            {
                case 0:
                    return true;
                case 3:
                    return true;
                default:
                    {
                        if (IsObjectsAreConnectedAtIntersectingPoint(first, second, iP, tolerance))
                        {
                            iP = iP2;
                            hitCount--;
                        }
                        if (hitCount == 1 && IsObjectsAreConnectedAtIntersectingPoint(first, second, iP2, tolerance))
                        {
                            iP = iP2;
                            hitCount--;
                        }
                        if (hitCount == 0)
                        {
                            return true;
                        }
                        UnitPoint unitPoint = LineHelper.LineMidpointWhole(ciP, ciP2);
                        double lineAngle = LineHelper.LineAngleR(ciP, ciP2, 0.0);
                        UnitPoint p = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, lineAngle + (Math.PI / 2.0), 1.0, isRounded: false);
                        LightLineParameter line = new(unitPoint, p);
                        UnitPoint iP3 = UnitPoint.Empty;
                        UnitPoint iP4 = UnitPoint.Empty;
                        UnitPoint ciP3 = UnitPoint.Empty;
                        UnitPoint ciP4 = UnitPoint.Empty;
                        CircleParameter circle = new(new UnitPoint(first.CX, first.CY), first.Radius);
                        _ = CircleLineIntersectionExtended(circle, line, tolerance, ref iP3, ref iP4, ref ciP3, ref ciP4);
                        UnitPoint secondFirstUnitPoint = (PointHelper.Distance(unitPoint, iP3) < PointHelper.Distance(unitPoint, iP4)) ? iP3 : iP4;
                        ArgumentNullException.ThrowIfNull(second);
                        CircleParameter otherCircle = new(new UnitPoint(second.CX, second.CY), second.Radius);
                        _ = CircleLineIntersectionExtended(otherCircle, line, tolerance, ref iP3, ref iP4, ref ciP3, ref ciP4);
                        UnitPoint firstUnitPoint = (PointHelper.Distance(unitPoint, iP3) < PointHelper.Distance(unitPoint, iP4)) ? iP3 : iP4;
                        UnitPoint otherFirstUnitPoint = (PointHelper.Distance(first.X1, first.Y1, iP.XWhole, iP.YWhole) < PointHelper.Distance(first.X2, first.Y2, iP.XWhole, iP.YWhole)) ? new UnitPoint(first.X1, first.Y1) : new UnitPoint(first.X2, first.Y2);
                        UnitPoint otherUnitPoint = (PointHelper.Distance(second.X1, second.Y1, iP.XWhole, iP.YWhole) < PointHelper.Distance(second.X2, second.Y2, iP.XWhole, iP.YWhole)) ? new UnitPoint(second.X1, second.Y1) : new UnitPoint(second.X2, second.Y2);
                        double chordLength = PointHelper.Distance(otherFirstUnitPoint, otherUnitPoint);
                        double firstStartDistance = PointHelper.Distance(otherFirstUnitPoint, iP);
                        double secondStartDistance = PointHelper.Distance(otherUnitPoint, iP);
                        double firstEndDistance = PointHelper.Distance(secondFirstUnitPoint, iP);
                        double secondEndDistance = PointHelper.Distance(firstUnitPoint, iP);
                        if (firstEndDistance < firstStartDistance && secondEndDistance < secondStartDistance)
                        {
                            return firstEndDistance < tolerance && secondEndDistance < tolerance;
                        }
                        double nearerStartDistance = (firstStartDistance > secondStartDistance) ? secondStartDistance : firstStartDistance;
                        double startSpread = (chordLength > nearerStartDistance) ? chordLength : nearerStartDistance;
                        if (hitCount == 1)
                        {
                            double smallestSpread = (startSpread < nearerStartDistance) ? startSpread : nearerStartDistance;
                            return smallestSpread - tolerance <= tolerance;
                        }
                        UnitPoint thirdFirstUnitPoint = (PointHelper.Distance(first.X1, first.Y1, iP2.XWhole, iP2.YWhole) < PointHelper.Distance(first.X2, first.Y2, iP2.XWhole, iP2.YWhole)) ? new UnitPoint(first.X1, first.Y1) : new UnitPoint(first.X2, first.Y2);
                        UnitPoint thirdUnitPoint = (PointHelper.Distance(second.X1, second.Y1, iP2.XWhole, iP2.YWhole) < PointHelper.Distance(second.X2, second.Y2, iP2.XWhole, iP2.YWhole)) ? new UnitPoint(second.X1, second.Y1) : new UnitPoint(second.X2, second.Y2);
                        double secondChordLength = PointHelper.Distance(thirdFirstUnitPoint, thirdUnitPoint);
                        double thirdStartDistance = PointHelper.Distance(thirdFirstUnitPoint, iP2);
                        double fourthStartDistance = PointHelper.Distance(thirdUnitPoint, iP2);
                        if (firstEndDistance < thirdStartDistance && secondEndDistance < fourthStartDistance)
                        {
                            return firstEndDistance < tolerance && secondEndDistance < tolerance;
                        }
                        nearerStartDistance = (thirdStartDistance > fourthStartDistance) ? fourthStartDistance : thirdStartDistance;
                        double secondStartSpread = (secondChordLength > nearerStartDistance) ? secondChordLength : nearerStartDistance;
                        return startSpread <= tolerance && secondStartSpread <= tolerance;
                    }
            }
        }

        public static bool IsValidLineLineIntersectionExtended(LightLineParameter first, LightLineParameter second, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            double num = CommonConstants.IntersectionTestTolerance;
            if (num > tolerance)
            {
                num = tolerance;
            }
            UnitPoint iP = UnitPoint.Empty;
            switch (CloseShapeLineLineIntersectionExtended(first, second, num, ref iP))
            {
                case 0:
                    return true;
                case 2:
                    {
                        ArgumentNullException.ThrowIfNull(first);
                        LineParameter line = new(new UnitPoint(first.X1, first.Y1), new UnitPoint(first.X2, first.Y2));
                        ArgumentNullException.ThrowIfNull(second);
                        LineParameter otherLine = new(new UnitPoint(second.X1, second.Y1), new UnitPoint(second.X2, second.Y2));
                        return LineHelper.IsLinesOverlapping(line, otherLine) == CommonEnums.LineOverLapType.NoOverlap;
                    }
                default:
                    if (!(PointHelper.Distance(first.X1, first.Y1, second.X1, second.Y1) <= tolerance) && !(PointHelper.Distance(first.X1, first.Y1, second.X2, second.Y2) <= tolerance) && !(PointHelper.Distance(first.X2, first.Y2, second.X1, second.Y1) <= tolerance))
                    {
                        return PointHelper.Distance(first.X2, first.Y2, second.X2, second.Y2) <= tolerance;
                    }
                    return true;
            }
        }

        public static bool IsObjectsAreConnectedAtIntersectingPoint(IShapeParameter first, IShapeParameter second, UnitPoint pointToCheck, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(first);
            UnitPoint unitPoint = first.Points.First();
            UnitPoint otherUnitPoint = first.Points.Last();
            ArgumentNullException.ThrowIfNull(second);
            UnitPoint thirdUnitPoint = second.Points.First();
            UnitPoint fourthUnitPoint = second.Points.Last();
            return (unitPoint.IsConnected(pointToCheck, tolerance) || otherUnitPoint.IsConnected(pointToCheck, tolerance)) && (thirdUnitPoint.IsConnected(pointToCheck, tolerance) || fourthUnitPoint.IsConnected(pointToCheck, tolerance));
        }

        public static IntersectionResult CloseShapeLineSegmentsIntersectExtended(ref double firstStartX, ref double firstStartY, ref double firstEndX, ref double firstEndY, ref double secondStartX, ref double secondStartY, ref double secondEndX, ref double secondEndY, ref double intersectionX, ref double intersectionY)
        {
            float num = (float)firstStartX;
            float startY = (float)firstStartY;
            float endX = (float)firstEndX;
            float endY = (float)firstEndY;
            float otherStartX = (float)secondStartX;
            float otherStartY = (float)secondStartY;
            float otherEndX = (float)secondEndX;
            float otherEndY = (float)secondEndY;
            float deltaY = endY - startY;
            float otherDeltaX = otherEndX - otherStartX;
            float deltaX = endX - num;
            float otherDeltaY = otherEndY - otherStartY;
            float denominator = (otherDeltaY * deltaX) - (otherDeltaX * deltaY);
            if (Math.Abs(denominator) <= CommonConstants.CloseShapeLineIntersectionTestTolerance)
            {
                return IntersectionResult.Parallel;
            }
            float offsetY = startY - otherStartY;
            float offsetX = num - otherStartX;
            float firstNumerator = (otherDeltaX * offsetY) - (otherDeltaY * offsetX);
            float secondNumerator = (deltaX * offsetY) - (deltaY * offsetX);
            float firstRatio = firstNumerator / denominator;
            float secondRatio = secondNumerator / denominator;
            if (!firstRatio.LessThanInPrecision(0f, CommonConstants.CloseShapeLineIntersectionTestTolerance) && !firstRatio.GreaterThanInPrecision(0.99f, CommonConstants.CloseShapeLineIntersectionTestTolerance) && !secondRatio.LessThanInPrecision(0f, CommonConstants.CloseShapeLineIntersectionTestTolerance) && !secondRatio.GreaterThanInPrecision(0.99f, CommonConstants.CloseShapeLineIntersectionTestTolerance))
            {
                intersectionX = num + (firstRatio * deltaX);
                intersectionY = startY + (firstRatio * deltaY);
                return IntersectionResult.Intersection;
            }
            return IntersectionResult.NoIntersection;
        }

        public static IntersectionResult CloseShapeLineSegmentsIntersectExtended(LightLineParameter line, LightLineParameter otherLine, ref double ix, ref double iy)
        {
            ArgumentNullException.ThrowIfNull(line);
            ArgumentNullException.ThrowIfNull(otherLine);
            return CloseShapeLineSegmentsIntersectExtended(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref otherLine.X1, ref otherLine.Y1, ref otherLine.X2, ref otherLine.Y2, ref ix, ref iy);
        }

        public static int CloseShapeLineLineIntersectionExtended(LightLineParameter fixedLine, LightLineParameter movingLine, double tolerance, ref UnitPoint iP1)
        {
            double ix = 0.0;
            double iy = 0.0;
            switch (CloseShapeLineSegmentsIntersectExtended(fixedLine, movingLine, ref ix, ref iy))
            {
                case IntersectionResult.NoIntersection:
                    return 0;
                case IntersectionResult.Parallel:
                    if (!LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref movingLine.X1, ref movingLine.Y1, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref movingLine.X2, ref movingLine.Y2, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref fixedLine.X1, ref fixedLine.Y1, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref fixedLine.X2, ref fixedLine.Y2, ref tolerance))
                    {
                        return 0;
                    }
                    return 2;
                default:
                    iP1 = new UnitPoint(ix, iy);
                    return 1;
            }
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
            if (CurveLineIntersection(movingCurve, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double num = LineCurveIntersectionRemovalVerticalDistance(fixedLine, movingCurve, ciP, ciP2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = num + extraDistance;
            return otherCollisionStatus;
        }

        private static double LineCurveIntersectionRemovalVerticalDistance(LineParameter fixedLine, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = LineCurveIntersectionRemovalVerticalDistance(fixedLine, movingCurve, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint centerPoint = new(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + shiftDistance);
                    CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveLineIntersection(curveParameter, fixedLine, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double distance = LineCurveIntersectionRemovalVerticalDistance(fixedLine, curveParameter, ciP, ciP2);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double LineCurveIntersectionRemovalVerticalDistance(LineParameter fixedLine, CurveParameter movingCurve, UnitPoint c1, UnitPoint c2)
        {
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
            distance = LineCurveIntersectionVerticalDistanceDownward(fixedLine.StartPoint, unitPoint, movingCurve, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            unitPoint = new UnitPoint(fixedLine.EndPoint.XWhole, lowerY);
            distance = LineCurveIntersectionVerticalDistanceDownward(fixedLine.EndPoint, unitPoint, movingCurve, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            distance = LineCurvePerpendicularVerticalDistanceUpward(fixedLine, movingCurve, c1, c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Max();
        }

        public static double LineCurveIntersectionVerticalDistanceDownward(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CurveParameter curve, double tolerance)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            int num = CircleHelper.CircleLineIntersects(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(hitX, hitY);
            UnitPoint point = new(secondX, secondY);
            return num == 1
                ? IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, tolerance)
                    ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                    : 0.0
                : IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, tolerance)
                ? IsPointOnCurve(curve, point, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, point, tolerance)
                    ? !(unitPoint.YWhole < point.YWhole)
                        ? verticalLineUpperPoint.YWhole - point.YWhole
                        : verticalLineUpperPoint.YWhole - unitPoint.YWhole
                    : verticalLineUpperPoint.YWhole - unitPoint.YWhole
                : IsPointOnCurve(curve, point, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, point, tolerance)
                ? verticalLineUpperPoint.YWhole - point.YWhole
                : 0.0;
        }

        public static double LineCurvePerpendicularVerticalDistanceUpward(LineParameter line, CurveParameter curve, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.CircleLineIntersects(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            UnitPoint secondUnitPoint = (hitY < secondY) ? new UnitPoint(hitX, hitY) : new UnitPoint(secondX, secondY);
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
            if (CircleLineIntersection(movingCircle, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                ArgumentNullException.ThrowIfNull(fixedLine);
                if (CircleHelper.IsPointInsideCircle(movingCircle, fixedLine.StartPoint))
                {
                    otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
                }
                return otherCollisionStatus;
            }
            otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double num = LineCircleIntersectionRemovalVerticalDistance(fixedLine, movingCircle, ciP, ciP2, extraDistance);
            otherCollisionStatus.CollisionRemovalDistanceY = num + extraDistance;
            return otherCollisionStatus;
        }

        private static double LineCircleIntersectionRemovalVerticalDistance(LineParameter fixedLine, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = LineCircleIntersectionRemovalVerticalDistance(fixedLine, movingCircle, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter circleParameter = new(p3, movingCircle.Radius);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CircleLineIntersection(circleParameter, fixedLine, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double distance = LineCircleIntersectionRemovalVerticalDistance(fixedLine, circleParameter, ciP, ciP2);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double LineCircleIntersectionRemovalVerticalDistance(LineParameter fixedLine, CircleParameter movingCircle, UnitPoint c1, UnitPoint c2)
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
            distance = LineCirclePerpendicularVerticalDistanceUpward(fixedLine, movingCircle, c1, c2).RoundToSystemPrecision();
            if (distance > 0.0)
            {
                list.Add(distance);
            }
            return list.Count == 0 ? 0.0 : list.Max();
        }

        public static double LineCircleMaxVerticalDistanceDownward(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CircleParameter movingCircle)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(movingCircle);
            int num = CircleHelper.CircleLineIntersects(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint thirdUnitPoint = new(hitX, hitY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, thirdUnitPoint, CommonConstants.IntersectionTestTolerance)
                    ? 0.0
                    : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, thirdUnitPoint, CommonConstants.IntersectionTestTolerance)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, CommonConstants.IntersectionTestTolerance)
                    ? !(thirdUnitPoint.YWhole < unitPoint.YWhole)
                        ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                        : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                    : verticalLineUpperPoint.YWhole - thirdUnitPoint.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, CommonConstants.IntersectionTestTolerance)
                ? 0.0
                : verticalLineUpperPoint.YWhole - unitPoint.YWhole;
        }

        public static double LineCirclePerpendicularVerticalDistanceUpward(LineParameter line, CircleParameter circle, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, isRounded: false);
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            UnitPoint firstUnitPoint = (hitY < secondY) ? new UnitPoint(hitX, hitY) : new UnitPoint(secondX, secondY);
            double upperEndY = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
            UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, firstUnitPoint, new UnitPoint(firstUnitPoint.XWhole, upperEndY));
            return !thirdUnitPoint.IsEmpty ? thirdUnitPoint.YWhole - firstUnitPoint.YWhole : 0.0;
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
            switch (LineLineIntersection(movingLine, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP))
            {
                case 0:
                    return otherCollisionStatus;
                case 2:
                    if (fixedLine.StartPoint.XWhole.AbsoluteEqualsInPrecision(fixedLine.EndPoint.XWhole, CommonConstants.IntersectionTestTolerance))
                    {
                        double movingBottom = (movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
                        double fixedTop = (fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
                        double gap = fixedTop - movingBottom;
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        otherCollisionStatus.CollisionRemovalDistanceY = gap + extraDistance;
                        return otherCollisionStatus;
                    }
                    otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    otherCollisionStatus.CollisionRemovalDistanceY = extraDistance;
                    return otherCollisionStatus;
                default:
                    {
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        double num = LineLineIntersectionRemovalVerticalDistance(fixedLine, movingLine);
                        otherCollisionStatus.CollisionRemovalDistanceY = num + extraDistance;
                        return otherCollisionStatus;
                    }
            }
        }

        private static double LineLineIntersectionRemovalVerticalDistance(LineParameter fixedLine, LineParameter movingLine)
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
            return list.Count == 0 ? 0.0 : list.Max();
        }

        private static double LineLineIntersectionVerticalDistanceUpward(LineParameter fixedLine, UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint)
        {
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(fixedLine.StartPoint, fixedLine.EndPoint, verticalLineLowerPoint, verticalLineUpperPoint);
            return unitPoint.IsEmpty ? 0.0 : unitPoint.YWhole - verticalLineLowerPoint.YWhole;
        }

        private static double LineLineIntersectionVerticalDistanceDownward(LineParameter movingLine, UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint)
        {
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(movingLine.StartPoint, movingLine.EndPoint, verticalLineUpperPoint, verticalLineLowerPoint);
            return unitPoint.IsEmpty ? 0.0 : verticalLineUpperPoint.YWhole - unitPoint.YWhole;
        }

        public static CollisionStatus CircleCircleIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
        {
            ArgumentNullException.ThrowIfNull(fixedCircle);
            ArgumentNullException.ThrowIfNull(movingCircle);
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            switch (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2))
            {
                case 0:
                    return otherCollisionStatus;
                case -1:
                    {
                        CollisionStatus secondCollisionStatus = new()
                        {
                            Intersection = CollisionStatus.IntersectionStatus.IsInside
                        };
                        return secondCollisionStatus;
                    }
                default:
                    {
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle, p, p2, extraDistance);
                        otherCollisionStatus.CollisionRemovalDistanceY = num + extraDistance;
                        return otherCollisionStatus;
                    }
            }
        }

        private static double CircleCircleIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle);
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
                    double distance = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, otherMovingCircle);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double CircleCircleIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle)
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
                    return Math.Abs(absoluteDeltaY - chordHeight);
                }
                return CircleCircleVerticalDistance(fixedCircle, movingCircle);
            }
            return CircleCircleVerticalDistance(fixedCircle, movingCircle);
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

        public static CollisionStatus CircleCircleInsideIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
        {
            ArgumentNullException.ThrowIfNull(fixedCircle);
            ArgumentNullException.ThrowIfNull(movingCircle);
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus otherCollisionStatus = collisionStatus;
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            switch (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2))
            {
                case 0:
                    return otherCollisionStatus;
                case -1:
                    {
                        CollisionStatus secondCollisionStatus = new()
                        {
                            Intersection = CollisionStatus.IntersectionStatus.IsInside
                        };
                        return secondCollisionStatus;
                    }
                default:
                    {
                        otherCollisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        double num = CircleCircleInsideIntersectionRemovalVerticalDistance(fixedCircle, movingCircle, p, p2, extraDistance);
                        otherCollisionStatus.CollisionRemovalDistanceY = num + extraDistance;
                        return otherCollisionStatus;
                    }
            }
        }

        private static double CircleCircleInsideIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter otherMovingCircle = new(p3, movingCircle.Radius);
                    int hitCount = CircleCircleIntersection(fixedCircle, otherMovingCircle, ref p1, ref p2);
                    if (hitCount < 1)
                    {
                        break;
                    }
                    double distance = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, otherMovingCircle);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        public static IntersectionResult LineSegmentsIntersect(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double fourthXWhole, double fourthYWhole, ref double intersectionX, ref double intersectionY)
        {
            float num = (float)firstXWhole;
            float startY = (float)firstYWhole;
            float endX = (float)secondXWhole;
            float endY = (float)secondYWhole;
            float otherStartX = (float)thirdXWhole;
            float otherStartY = (float)thirdYWhole;
            float otherEndX = (float)fourthXWhole;
            float otherEndY = (float)fourthYWhole;
            float deltaY = endY - startY;
            float otherDeltaX = otherEndX - otherStartX;
            float deltaX = endX - num;
            float otherDeltaY = otherEndY - otherStartY;
            float denominator = (otherDeltaY * deltaX) - (otherDeltaX * deltaY);
            if ((double)Math.Abs(denominator) <= 1E-07)
            {
                return IntersectionResult.Parallel;
            }
            float offsetY = startY - otherStartY;
            float offsetX = num - otherStartX;
            float firstNumerator = (otherDeltaX * offsetY) - (otherDeltaY * offsetX);
            float secondNumerator = (deltaX * offsetY) - (deltaY * offsetX);
            float firstRatio = firstNumerator / denominator;
            float secondRatio = secondNumerator / denominator;
            if (!((double)firstRatio < 0.0) && !(firstRatio > 1f) && !((double)secondRatio < 0.0) && secondRatio <= 1f)
            {
                intersectionX = num + (firstRatio * deltaX);
                intersectionY = startY + (firstRatio * deltaY);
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

        public static int LineLineIntersection(LineParameter fixedLine, LineParameter movingLine, double tolerance, ref UnitPoint iP1)
        {
            double ix = 0.0;
            double iy = 0.0;
            switch (LineSegmentsIntersect(fixedLine, movingLine, ref ix, ref iy))
            {
                case IntersectionResult.NoIntersection:
                    return 0;
                case IntersectionResult.Parallel:
                    if (!LineHelper.IsFloatingPointInLine(fixedLine, movingLine.StartPoint, tolerance) && !LineHelper.IsFloatingPointInLine(fixedLine, movingLine.EndPoint, tolerance) && !LineHelper.IsFloatingPointInLine(movingLine, fixedLine.StartPoint, tolerance) && !LineHelper.IsFloatingPointInLine(movingLine, fixedLine.EndPoint, tolerance))
                    {
                        return 0;
                    }
                    return 2;
                default:
                    iP1 = new UnitPoint(ix, iy);
                    return 1;
            }
        }

        public static int CurveLineIntersection(CurveParameter curve, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.CircleLineIntersects(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(hitX, hitY);
            iP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                ciP1 = new UnitPoint(hitX, hitY);
                ciP2 = new UnitPoint(hitX, hitY);
                return IsPointOnCurve(curve, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance)
                    ? 1
                    : 0;
            }
            ciP1 = new UnitPoint(hitX, hitY);
            ciP2 = new UnitPoint(secondX, secondY);
            int hitCount = 0;
            if (IsPointOnCurve(curve, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + ((IsPointOnCurve(curve, iP2, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance)) ? 1 : 0);
        }

        public static int CurveLineIntersection(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.CircleLineIntersects(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(hitX, hitY);
            iP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                return IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance)
                    ? 1
                    : 0;
            }
            int hitCount = 0;
            if (IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + ((IsPointOnCurve(arc, iP2, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance)) ? 1 : 0);
        }

        public static bool IsPointOnCurve(CurveParameter curve, UnitPoint point, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(curve);
            double angleToTest = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(curve.CenterPoint, point, 0.0)).RoundToSmallPrecision();
            return IsAngleOnCurve(curve, angleToTest, tolerance);
        }

        public static bool IsAngleOnCurve(CurveParameter curve, double angleToTest, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(curve);
            double num = curve.StartAngle % 360.0;
            double normalizedEndAngle = curve.EndAngle % 360.0;
            angleToTest %= 360.0;
            return curve.Direction == CommonEnums.EArc3PDirection.kCCW
                ? num > normalizedEndAngle
                    ? (angleToTest.GreaterOrEqualsInPrecision(num, tolerance) && angleToTest.LessOrEqualsInPrecision(360.0, tolerance)) || (angleToTest.GreaterOrEqualsInPrecision(0.0, tolerance) && angleToTest.LessOrEqualsInPrecision(normalizedEndAngle, tolerance))
                    : angleToTest.GreaterOrEqualsInPrecision(num, tolerance) && angleToTest.LessOrEqualsInPrecision(normalizedEndAngle, tolerance)
                : curve.Direction == CommonEnums.EArc3PDirection.kCW && (num > normalizedEndAngle
                    ? angleToTest.LessOrEqualsInPrecision(num, tolerance) && angleToTest.GreaterOrEqualsInPrecision(normalizedEndAngle, tolerance)
                    : (angleToTest.GreaterOrEqualsInPrecision(normalizedEndAngle, tolerance) && angleToTest.LessOrEqualsInPrecision(360.0, tolerance)) || (angleToTest.GreaterOrEqualsInPrecision(0.0, tolerance) && angleToTest.LessOrEqualsInPrecision(num, tolerance)));
        }

        public static bool IsAngleOnCurve(double startAngle, double endAngle, CommonEnums.EArc3PDirection eArc3PDirection0, double angle, double tolerance)
        {
            double num = startAngle % 360.0;
            double normalizedEndAngle = endAngle % 360.0;
            angle %= 360.0;
            switch (eArc3PDirection0)
            {
                case CommonEnums.EArc3PDirection.kCCW:
                    if (num > normalizedEndAngle)
                    {
                        return (angle.GreaterOrEqualsInPrecision(num, tolerance) && angle.LessOrEqualsInPrecision(360.0, tolerance)) || (angle.GreaterOrEqualsInPrecision(0.0, tolerance) && angle.LessOrEqualsInPrecision(normalizedEndAngle, tolerance));
                    }
                    if (angle.GreaterOrEqualsInPrecision(num, tolerance))
                    {
                        return angle.LessOrEqualsInPrecision(normalizedEndAngle, tolerance);
                    }
                    return false;
                case CommonEnums.EArc3PDirection.kCW:
                    if (num > normalizedEndAngle)
                    {
                        return angle.LessOrEqualsInPrecision(num, tolerance) && angle.GreaterOrEqualsInPrecision(normalizedEndAngle, tolerance);
                    }
                    if (angle.GreaterOrEqualsInPrecision(normalizedEndAngle, tolerance) && angle.LessOrEqualsInPrecision(360.0, tolerance))
                    {
                        return true;
                    }
                    if (angle.GreaterOrEqualsInPrecision(0.0, tolerance))
                    {
                        return angle.LessOrEqualsInPrecision(num, tolerance);
                    }
                    return false;
                default:
                    return false;
            }
        }

        public static int CircleLineIntersection(CircleParameter circle, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref hitX, ref hitY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(hitX, hitY);
            iP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                ciP1 = new UnitPoint(hitX, hitY);
                ciP2 = new UnitPoint(hitX, hitY);
                return !LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance) ? 0 : 1;
            }
            ciP1 = new UnitPoint(hitX, hitY);
            ciP2 = new UnitPoint(secondX, secondY);
            int hitCount = 0;
            if (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
            {
                hitCount++;
            }
            else
            {
                iP1 = iP2;
            }
            return hitCount + (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance) ? 1 : 0);
        }

        public static int CurveCurveIntersection(CurveParameter first, CurveParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            int num = 0;
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondIntersectionX = 0.0;
            double secondIntersectionY = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            int hitCount = CircleHelper.CircleCirlceIntersects(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref intersectionX, ref intersectionY, ref secondIntersectionX, ref secondIntersectionY);
            if (hitCount < 1)
            {
                return num;
            }
            if (hitCount == 2)
            {
                return IsPointOnCurve(first, second.StartPoint, tolerance)
                    ? 3
                    : IsPointOnCurve(first, second.EndPoint, tolerance) ? 3 : IsPointOnCurve(second, first.StartPoint, tolerance) ? 3 : 0;
            }
            iP1 = new UnitPoint(intersectionX, intersectionY);
            iP2 = new UnitPoint(secondIntersectionX, secondIntersectionY);
            ciP1 = new UnitPoint(intersectionX, intersectionY);
            ciP2 = new UnitPoint(secondIntersectionX, secondIntersectionY);
            if (IsPointOnCurve(first, iP1, tolerance) && IsPointOnCurve(second, iP1, tolerance))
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
            if (IsPointOnCurve(first, iP2, tolerance) && IsPointOnCurve(second, iP2, tolerance))
            {
                num++;
            }
            return num;
        }

        private static int CircleCircleIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2)
        {
            double intersectionX = 0.0;
            double intersectionY = 0.0;
            double secondIntersectionX = 0.0;
            double secondIntersectionY = 0.0;
            int result = CircleHelper.CircleCirlceIntersects(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, ref intersectionX, ref intersectionY, ref secondIntersectionX, ref secondIntersectionY);
            p1 = new UnitPoint(intersectionX, intersectionY);
            p2 = new UnitPoint(secondIntersectionX, secondIntersectionY);
            return result;
        }

        public static double CircleCircleInsideRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
        {
            ArgumentNullException.ThrowIfNull(fixedCircle);
            ArgumentNullException.ThrowIfNull(movingCircle);
            double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle);
            while (true)
            {
                if (num > 0.0)
                {
                    double shiftDistance = num + extraDistance;
                    UnitPoint p = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + shiftDistance);
                    CircleParameter otherMovingCircle = new(p, movingCircle.Radius);
                    UnitPoint p2 = UnitPoint.Empty;
                    UnitPoint p3 = UnitPoint.Empty;
                    if (CircleCircleIntersection(fixedCircle, otherMovingCircle, ref p2, ref p3) == 0)
                    {
                        break;
                    }
                    double distance = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, otherMovingCircle);
                    if (distance > 0.0)
                    {
                        num += distance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        public static bool IsValidLineCurveIntersetion(LineParameter line, CurveParameter curve, double tolerance)
        {
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            switch (CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2))
            {
                case 0:
                    return true;
                case 1:
                    if (PointHelper.Distance(curve.StartPoint, line.StartPoint) <= tolerance || PointHelper.Distance(curve.StartPoint, line.EndPoint) <= tolerance || PointHelper.Distance(curve.EndPoint, line.StartPoint) <= tolerance || PointHelper.Distance(curve.EndPoint, line.EndPoint) <= tolerance)
                    {
                        return true;
                    }
                    break;
                default:
                    break;
            }
            return (PointHelper.Distance(curve.StartPoint, line.StartPoint) <= tolerance || PointHelper.Distance(curve.StartPoint, line.EndPoint) <= tolerance) && (PointHelper.Distance(curve.EndPoint, line.StartPoint) <= tolerance || PointHelper.Distance(curve.EndPoint, line.EndPoint) <= tolerance);
        }

        public static bool IsValidCurveCurveIntersection(CurveParameter first, CurveParameter second, double tolerance)
        {
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            int num = CurveCurveIntersection(first, second, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
            if (num == 0)
            {
                return true;
            }
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ciP, ciP2);
            double lineAngle = LineHelper.LineAngleR(ciP, ciP2, 0.0);
            UnitPoint p = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, lineAngle + (Math.PI / 2.0), 1.0, isRounded: false);
            LineParameter line = new(unitPoint, p);
            UnitPoint iP3 = UnitPoint.Empty;
            UnitPoint iP4 = UnitPoint.Empty;
            UnitPoint ciP3 = UnitPoint.Empty;
            UnitPoint ciP4 = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(first);
            CircleParameter circle = new(first.CenterPoint, first.Radius);
            _ = CircleLineIntersection(circle, line, tolerance, ref iP3, ref iP4, ref ciP3, ref ciP4);
            UnitPoint secondFirstUnitPoint = (PointHelper.Distance(unitPoint, iP3) < PointHelper.Distance(unitPoint, iP4)) ? iP3 : iP4;
            ArgumentNullException.ThrowIfNull(second);
            CircleParameter otherCircle = new(second.CenterPoint, second.Radius);
            _ = CircleLineIntersection(otherCircle, line, tolerance, ref iP3, ref iP4, ref ciP3, ref ciP4);
            UnitPoint firstUnitPoint = (PointHelper.Distance(unitPoint, iP3) < PointHelper.Distance(unitPoint, iP4)) ? iP3 : iP4;
            UnitPoint otherFirstUnitPoint = (PointHelper.Distance(first.StartPoint, iP) < PointHelper.Distance(first.EndPoint, iP)) ? first.StartPoint : first.EndPoint;
            UnitPoint otherUnitPoint = (PointHelper.Distance(second.StartPoint, iP) < PointHelper.Distance(second.EndPoint, iP)) ? second.StartPoint : second.EndPoint;
            double chordLength = PointHelper.Distance(otherFirstUnitPoint, otherUnitPoint);
            double firstStartDistance = PointHelper.Distance(otherFirstUnitPoint, iP);
            double secondStartDistance = PointHelper.Distance(otherUnitPoint, iP);
            double firstEndDistance = PointHelper.Distance(secondFirstUnitPoint, iP);
            double secondEndDistance = PointHelper.Distance(firstUnitPoint, iP);
            if (firstEndDistance < firstStartDistance && secondEndDistance < secondStartDistance)
            {
                return firstEndDistance < tolerance && secondEndDistance < tolerance;
            }
            double nearerStartDistance = (firstStartDistance > secondStartDistance) ? secondStartDistance : firstStartDistance;
            double startSpread = (chordLength > nearerStartDistance) ? chordLength : nearerStartDistance;
            if (num == 1)
            {
                return startSpread <= tolerance;
            }
            UnitPoint thirdFirstUnitPoint = (PointHelper.Distance(first.StartPoint, iP2) < PointHelper.Distance(first.EndPoint, iP2)) ? first.StartPoint : first.EndPoint;
            UnitPoint thirdUnitPoint = (PointHelper.Distance(second.StartPoint, iP2) < PointHelper.Distance(second.EndPoint, iP2)) ? second.StartPoint : second.EndPoint;
            double secondChordLength = PointHelper.Distance(thirdFirstUnitPoint, thirdUnitPoint);
            double thirdStartDistance = PointHelper.Distance(thirdFirstUnitPoint, iP2);
            double fourthStartDistance = PointHelper.Distance(thirdUnitPoint, iP2);
            if (firstEndDistance < thirdStartDistance && secondEndDistance < fourthStartDistance)
            {
                return firstEndDistance < tolerance && secondEndDistance < tolerance;
            }
            nearerStartDistance = (thirdStartDistance > fourthStartDistance) ? fourthStartDistance : thirdStartDistance;
            double secondStartSpread = (secondChordLength > nearerStartDistance) ? secondChordLength : nearerStartDistance;
            return startSpread <= tolerance && secondStartSpread <= tolerance;
        }

        public static bool IsValidLineLineIntersection(LineParameter first, LineParameter second, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            UnitPoint iP = UnitPoint.Empty;
            switch (LineLineIntersection(first, second, tolerance, ref iP))
            {
                case 0:
                    return true;
                case 2:
                    return false;
                default:
                    if (!(PointHelper.Distance(first.StartPoint, second.StartPoint) <= tolerance) && !(PointHelper.Distance(first.StartPoint, second.EndPoint) <= tolerance) && !(PointHelper.Distance(first.EndPoint, second.StartPoint) <= tolerance))
                    {
                        return PointHelper.Distance(first.EndPoint, second.EndPoint) <= tolerance;
                    }
                    return true;
            }
        }

    }
}
