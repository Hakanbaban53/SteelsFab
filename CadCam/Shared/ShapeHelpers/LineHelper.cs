using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class LineHelper
    {

        public static bool IsPointOutOfBound(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, double pointTolerance)
        {
            return thirdUnitPoint.X < Math.Min(firstUnitPoint.X, secondUnitPoint.X) - pointTolerance || thirdUnitPoint.X > Math.Max(firstUnitPoint.X, secondUnitPoint.X) + pointTolerance || thirdUnitPoint.Y < Math.Min(firstUnitPoint.Y, secondUnitPoint.Y) - pointTolerance || thirdUnitPoint.Y > Math.Max(firstUnitPoint.Y, secondUnitPoint.Y) + pointTolerance;
        }

        public static bool IsPointInLineNew(UnitPoint unitPoint, UnitPoint firstSecondUnitPoint, UnitPoint secondSecondUnitPoint, double pointTolerance)
        {
            if (IsPointOutOfBound(unitPoint, firstSecondUnitPoint, secondSecondUnitPoint, pointTolerance))
            {
                return false;
            }
            if (!secondSecondUnitPoint.EqualsInPrecision4(unitPoint) && !secondSecondUnitPoint.EqualsInPrecision4(firstSecondUnitPoint))
            {
                double d = (firstSecondUnitPoint.Y - unitPoint.Y) / (firstSecondUnitPoint.X - unitPoint.X);
                double num = Math.Abs(Math.Atan(d));
                double d2 = (secondSecondUnitPoint.Y - unitPoint.Y) / (secondSecondUnitPoint.X - unitPoint.X);
                double absoluteAngleRadians = Math.Abs(Math.Atan(d2));
                double a = Math.Abs(absoluteAngleRadians - num);
                double distance = PointHelper.Distance(unitPoint, secondSecondUnitPoint);
                double perpendicularDistance = Math.Abs(distance * Math.Sin(a));
                return perpendicularDistance.LessOrEqualsInPrecision4(pointTolerance);
            }
            return true;
        }

        public static bool IsPointInLine(UnitPoint startPoint, UnitPoint endPoint, UnitPoint unitPoint, double pointTolerance)
        {
            return IsPointInLineNew(startPoint, endPoint, unitPoint, pointTolerance);
        }

        public static bool IsPointInLine(LineParameter line, UnitPoint testPoint, double halfLineWidth)
        {
            ArgumentNullException.ThrowIfNull(line);
            return IsPointInLine(line.StartPoint, line.EndPoint, testPoint, halfLineWidth);
        }

        public static bool IsFloatingPointInLine(LineParameter? line, UnitPoint testPoint, double halfLineWidth)
        {
            ArgumentNullException.ThrowIfNull(line);
            return IsFloatingPointInLine(line.StartPoint, line.EndPoint, testPoint, halfLineWidth);
        }

        public static bool IsFloatingPointInLine(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, double pointTolerance)
        {
            UnitPoint otherFirstUnitPoint = firstUnitPoint;
            UnitPoint thirdFirstUnitPoint = secondUnitPoint;
            UnitPoint unitPoint = thirdUnitPoint;
            if ((thirdUnitPoint.XWhole == otherFirstUnitPoint.XWhole && thirdUnitPoint.YWhole == otherFirstUnitPoint.YWhole) || (thirdUnitPoint.XWhole == thirdFirstUnitPoint.XWhole && thirdUnitPoint.YWhole == thirdFirstUnitPoint.YWhole))
            {
                return true;
            }
            double num = Math.Min(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) - pointTolerance;
            double maximumX = Math.Max(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) + pointTolerance;
            if (!(thirdUnitPoint.XWhole < num) && thirdUnitPoint.XWhole <= maximumX)
            {
                double minimumY = Math.Min(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) - pointTolerance;
                double maximumY = Math.Max(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) + pointTolerance;
                if (!(thirdUnitPoint.YWhole < minimumY) && thirdUnitPoint.YWhole <= maximumY)
                {
                    if (CircleHelper.CircleHitPointFloating(otherFirstUnitPoint, pointTolerance, unitPoint))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(thirdFirstUnitPoint, pointTolerance, unitPoint))
                    {
                        return true;
                    }
                    if (otherFirstUnitPoint.YWhole == thirdFirstUnitPoint.YWhole)
                    {
                        double preciseMinimumX = Math.Min(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) - pointTolerance;
                        double preciseMaximumX = Math.Max(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) + pointTolerance;
                        return unitPoint.XWhole >= preciseMinimumX && unitPoint.XWhole <= preciseMaximumX;
                    }
                    if (otherFirstUnitPoint.XWhole == thirdFirstUnitPoint.XWhole)
                    {
                        double preciseMinimumY = Math.Min(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) - pointTolerance;
                        double preciseMaximumY = Math.Max(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) + pointTolerance;
                        return unitPoint.YWhole >= preciseMinimumY && unitPoint.YWhole <= preciseMaximumY;
                    }
                    double x = Math.Abs(thirdFirstUnitPoint.XWhole - unitPoint.XWhole);
                    double x2 = Math.Abs(thirdFirstUnitPoint.YWhole - unitPoint.YWhole);
                    double firstLegSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(otherFirstUnitPoint.XWhole - thirdFirstUnitPoint.XWhole);
                    x2 = Math.Abs(otherFirstUnitPoint.YWhole - thirdFirstUnitPoint.YWhole);
                    double baseSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double baseLength = Math.Sqrt(baseSquared);
                    x = Math.Abs(otherFirstUnitPoint.XWhole - unitPoint.XWhole);
                    x2 = Math.Abs(otherFirstUnitPoint.YWhole - unitPoint.YWhole);
                    double sideSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double sideLength = Math.Sqrt(sideSquared);
                    double a = Math.Acos((float)((firstLegSquared - baseSquared - sideSquared) / (-2.0 * baseLength * sideLength)));
                    double height = Math.Sin(a) * sideLength;
                    return height <= pointTolerance;
                }
                return false;
            }
            return false;
        }

        public static bool IsFloatingPointInLine(ref double startX, ref double startY, ref double endX, ref double endY, ref UnitPoint unitPoint, ref double tolerance)
        {
            if ((unitPoint.XWhole == startX && unitPoint.YWhole == startY) || (unitPoint.XWhole == endX && unitPoint.YWhole == endY))
            {
                return true;
            }
            double num = Math.Min(startX, endX) - tolerance;
            double maximumX = Math.Max(startX, endX) + tolerance;
            if (!(unitPoint.XWhole < num) && unitPoint.XWhole <= maximumX)
            {
                double minimumY = Math.Min(startY, endY) - tolerance;
                double maximumY = Math.Max(startY, endY) + tolerance;
                if (!(unitPoint.YWhole < minimumY) && unitPoint.YWhole <= maximumY)
                {
                    if (CircleHelper.CircleHitPointFloating(ref startX, ref startY, tolerance, ref unitPoint))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(ref endX, ref endY, tolerance, ref unitPoint))
                    {
                        return true;
                    }
                    if (startY == endY)
                    {
                        double preciseMinimumX = Math.Min(startX, endX) - tolerance;
                        double preciseMaximumX = Math.Max(startX, endX) + tolerance;
                        return unitPoint.XWhole >= preciseMinimumX && unitPoint.XWhole <= preciseMaximumX;
                    }
                    if (startX == endX)
                    {
                        double preciseMinimumY = Math.Min(startY, endY) - tolerance;
                        double preciseMaximumY = Math.Max(startY, endY) + tolerance;
                        return unitPoint.YWhole >= preciseMinimumY && unitPoint.YWhole <= preciseMaximumY;
                    }
                    double x = Math.Abs(endX - unitPoint.XWhole);
                    double x2 = Math.Abs(endY - unitPoint.YWhole);
                    double firstLegSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(startX - endX);
                    x2 = Math.Abs(startY - endY);
                    double baseSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double baseLength = Math.Sqrt(baseSquared);
                    x = Math.Abs(startX - unitPoint.XWhole);
                    x2 = Math.Abs(startY - unitPoint.YWhole);
                    double sideSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double sideLength = Math.Sqrt(sideSquared);
                    double a = Math.Acos((float)((firstLegSquared - baseSquared - sideSquared) / (-2.0 * baseLength * sideLength)));
                    double height = Math.Sin(a) * sideLength;
                    return height <= tolerance;
                }
                return false;
            }
            return false;
        }

        public static bool IsFloatingPointInLine(ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY, ref double secondX, ref double secondY, ref double tolerance)
        {
            if ((secondX == lineUpperX && secondY == lineUpperY) || (secondX == lineLowerX && secondY == lineLowerY))
            {
                return true;
            }
            double num = Math.Min(lineUpperX, lineLowerX) - tolerance;
            double maximumX = Math.Max(lineUpperX, lineLowerX) + tolerance;
            if (!(secondX < num) && secondX <= maximumX)
            {
                double minimumY = Math.Min(lineUpperY, lineLowerY) - tolerance;
                double maximumY = Math.Max(lineUpperY, lineLowerY) + tolerance;
                if (!(secondY < minimumY) && secondY <= maximumY)
                {
                    if (CircleHelper.CircleHitPointFloating(ref lineUpperX, ref lineUpperY, tolerance, ref secondX, ref secondY))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(ref lineLowerX, ref lineLowerY, tolerance, ref secondX, ref secondY))
                    {
                        return true;
                    }
                    if (lineUpperY == lineLowerY)
                    {
                        double preciseMinimumX = Math.Min(lineUpperX, lineLowerX) - tolerance;
                        double preciseMaximumX = Math.Max(lineUpperX, lineLowerX) + tolerance;
                        return secondX >= preciseMinimumX && secondX <= preciseMaximumX;
                    }
                    if (lineUpperX == lineLowerX)
                    {
                        double preciseMinimumY = Math.Min(lineUpperY, lineLowerY) - tolerance;
                        double preciseMaximumY = Math.Max(lineUpperY, lineLowerY) + tolerance;
                        return secondY >= preciseMinimumY && secondY <= preciseMaximumY;
                    }
                    double x = Math.Abs(lineLowerX - secondX);
                    double x2 = Math.Abs(lineLowerY - secondY);
                    double firstLegSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(lineUpperX - lineLowerX);
                    x2 = Math.Abs(lineUpperY - lineLowerY);
                    double baseSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double baseLength = Math.Sqrt(baseSquared);
                    x = Math.Abs(lineUpperX - secondX);
                    x2 = Math.Abs(lineUpperY - secondY);
                    double sideSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double sideLength = Math.Sqrt(sideSquared);
                    double a = Math.Acos((float)((firstLegSquared - baseSquared - sideSquared) / (-2.0 * baseLength * sideLength)));
                    double height = Math.Sin(a) * sideLength;
                    return height <= tolerance;
                }
                return false;
            }
            return false;
        }

        public static HitUtil.ResolveIntersectionStatus GetParallelLinesIntersectionType(LineParameter line, LineParameter otherLine, double tolerance, ref UnitPoint iP1)
        {
            ArgumentNullException.ThrowIfNull(line);
            ArgumentNullException.ThrowIfNull(otherLine);
            if ((!line.StartPoint.IsEqual(otherLine.StartPoint) && !line.StartPoint.IsConnected(otherLine.StartPoint, tolerance)) || (!line.EndPoint.IsEqual(otherLine.EndPoint) && !line.EndPoint.IsConnected(otherLine.EndPoint, tolerance)))
            {
                bool flag = IsPointInLine(otherLine, line.StartPoint, 0.0);
                bool isPointInLine = IsPointInLine(otherLine, line.EndPoint, 0.0);
                bool isStartOnFirst = IsPointInLine(line, otherLine.StartPoint, 0.0);
                bool isEndOnFirst = IsPointInLine(line, otherLine.EndPoint, 0.0);
                if (flag && isPointInLine)
                {
                    return HitUtil.ResolveIntersectionStatus.Shape1InsideShape2;
                }
                if (isStartOnFirst && isEndOnFirst)
                {
                    return HitUtil.ResolveIntersectionStatus.Shape2InsideShape1;
                }
                if (!line.StartPoint.IsEqual(otherLine.EndPoint) && !line.StartPoint.IsConnected(otherLine.EndPoint, tolerance) && !otherLine.StartPoint.IsEqual(line.EndPoint) && !otherLine.StartPoint.IsConnected(line.EndPoint, tolerance))
                {
                    if (!flag && !isPointInLine && !isStartOnFirst && !isEndOnFirst)
                    {
                        return HitUtil.ResolveIntersectionStatus.NonIntersecting;
                    }
                    iP1 = isPointInLine ? line.EndPoint : isStartOnFirst ? otherLine.StartPoint : isEndOnFirst ? otherLine.EndPoint : line.StartPoint;
                    return HitUtil.ResolveIntersectionStatus.Overlaps;
                }
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            return HitUtil.ResolveIntersectionStatus.Parallel;
        }

        public static UnitPoint LinesIntersectPoint(UnitPoint startPoint, UnitPoint endPoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return LinesIntersectPoint(startPoint, endPoint, firstUnitPoint, secondUnitPoint, isFirstSegmentOnly: false, isSecondSegmentOnly: false);
        }

        public static UnitPoint LinesIntersectPoint(UnitPoint startPoint, UnitPoint endPoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool isFirstSegmentOnly, bool isSecondSegmentOnly)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            return !TryIntersect(startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, ref hitX, ref hitY, includeEndpoints: true, isFirstSegmentOnly, isSecondSegmentOnly)
                ? UnitPoint.Empty
                : new UnitPoint(hitX, hitY);
        }

        public static UnitPoint LinesIntersectPoint(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double fourthXWhole, double fourthYWhole)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            return !TryIntersect(firstXWhole, firstYWhole, secondXWhole, secondYWhole, thirdXWhole, thirdYWhole, fourthXWhole, fourthYWhole, ref hitX, ref hitY, includeEndpoints: true, requireOnFirst: false, requireOnSecond: false)
                ? UnitPoint.Empty
                : new UnitPoint(hitX, hitY);
        }

        public static bool LinesIntersectPoint(ref double firstXWhole, ref double firstYWhole, ref double secondXWhole, ref double secondYWhole, ref double thirdXWhole, ref double thirdYWhole, ref double fourthXWhole, ref double fourthYWhole, ref double intersectionX, ref double intersectionY)
        {
            return TryIntersect(firstXWhole, firstYWhole, secondXWhole, secondYWhole, thirdXWhole, thirdYWhole, fourthXWhole, fourthYWhole, ref intersectionX, ref intersectionY, includeEndpoints: true, requireOnFirst: false, requireOnSecond: false);
        }

        public static UnitPoint LineMidpointWhole(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return LineMidpoint(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole);
        }

        public static void LineMidpointWhole(ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, ref double middleX, ref double middleY)
        {
            middleX = (firstUnitPoint.XWhole + secondUnitPoint.XWhole) / 2.0;
            middleY = (firstUnitPoint.YWhole + secondUnitPoint.YWhole) / 2.0;
        }

        public static bool LinesIntersect(UnitPoint firstStartPoint, UnitPoint firstEndPoint, UnitPoint secondStartPoint, UnitPoint secondEndPoint, ref double x, ref double y, bool requireOnFirst, bool requireOnSecond, bool includeEndpoints)
        {
            UnitPoint thirdUnitPoint = default;
            HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = LinesIntersect(firstStartPoint, firstEndPoint, secondStartPoint, secondEndPoint, ref thirdUnitPoint, requireOnFirst, requireOnSecond, includeEndpoints);
            x = thirdUnitPoint.X;
            y = thirdUnitPoint.Y;
            return resolveIntersectionStatus == HitUtil.ResolveIntersectionStatus.IsIntersecting;
        }

        public static bool LinesIntersect(UnitPoint firstStartPoint, UnitPoint firstEndPoint, UnitPoint secondStartPoint, UnitPoint secondEndPoint, ref UnitPoint unitPoint, bool requireOnFirst, bool requireOnSecond)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            bool flag = LinesIntersect(firstStartPoint, firstEndPoint, secondStartPoint, secondEndPoint, ref hitX, ref hitY, requireOnFirst: true, requireOnFirst, requireOnSecond);
            unitPoint = flag ? new UnitPoint(hitX, hitY) : UnitPoint.Empty;
            return flag;
        }

        public static UnitPoint NearestPointOnLine(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, bool isUnbounded)
        {
            return firstXWhole == secondXWhole
                ? !isUnbounded && firstYWhole < thirdYWhole && secondYWhole < thirdYWhole
                    ? new UnitPoint(firstXWhole, Math.Max(firstYWhole, secondYWhole))
                    : !isUnbounded && firstYWhole > thirdYWhole && secondYWhole > thirdYWhole
                    ? new UnitPoint(firstXWhole, Math.Min(firstYWhole, secondYWhole))
                    : new UnitPoint(firstXWhole, thirdYWhole)
                : firstYWhole == secondYWhole
                ? !isUnbounded && firstXWhole < thirdXWhole && secondXWhole < thirdXWhole
                    ? new UnitPoint(Math.Max(firstXWhole, secondXWhole), firstYWhole)
                    : !isUnbounded && firstXWhole > thirdXWhole && secondXWhole > thirdXWhole
                    ? new UnitPoint(Math.Min(firstXWhole, secondXWhole), firstYWhole)
                    : new UnitPoint(thirdXWhole, firstYWhole)
                : ProjectAtAngle(firstXWhole, firstYWhole, secondXWhole, secondYWhole, thirdXWhole, thirdYWhole, 0.0);
        }

        public static UnitPoint NearestPointOnLine(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, bool isUnbounded)
        {
            return NearestPointOnLine(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, thirdUnitPoint.XWhole, thirdUnitPoint.YWhole, isUnbounded);
        }

        private static UnitPoint ProjectAtAngle(double xWhole, double yWhole, double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double projectionAngle)
        {
            if (xWhole == secondXWhole)
            {
                double num = xWhole;
                double originalY = yWhole;
                xWhole = firstXWhole;
                yWhole = firstYWhole;
                firstXWhole = num;
                firstYWhole = originalY;
            }
            double secondAngle = LineAngleR(xWhole, yWhole, secondXWhole, secondYWhole, 0.0);
            double firstAngle = LineAngleR(xWhole, yWhole, firstXWhole, firstYWhole, projectionAngle);
            double d = secondAngle - firstAngle;
            double secondLength = (xWhole - secondXWhole) / Math.Cos(secondAngle);
            double alongLength = Math.Cos(d) * secondLength;
            double offsetX = Math.Cos(firstAngle) * alongLength;
            double offsetY = Math.Sin(firstAngle) * alongLength;
            offsetX = xWhole - offsetX;
            offsetY = yWhole - offsetY;
            return new UnitPoint(offsetX, offsetY);
        }

        private static UnitPoint ProjectAtAngleSingle(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double projectionAngle)
        {
            float num = (float)firstXWhole;
            float startY = (float)firstYWhole;
            float endX = (float)secondXWhole;
            float endY = (float)secondYWhole;
            float otherX = (float)thirdXWhole;
            float otherY = (float)thirdYWhole;
            if (num == otherX)
            {
                float originalX = num;
                float originalY = startY;
                num = endX;
                startY = endY;
                endX = originalX;
                endY = originalY;
            }
            float secondAngle = (float)LineAngleR(num, startY, otherX, otherY, 0.0);
            float firstAngle = (float)LineAngleR(num, startY, endX, endY, projectionAngle);
            float angleDifference = secondAngle - firstAngle;
            float secondLength = (num - otherX) / (float)Math.Cos(secondAngle);
            float alongLength = (float)Math.Cos(angleDifference) * secondLength;
            float offsetX = (float)Math.Cos(firstAngle) * alongLength;
            float offsetY = (float)Math.Sin(firstAngle) * alongLength;
            offsetX = num - offsetX;
            offsetY = startY - offsetY;
            return new UnitPoint(offsetX, offsetY);
        }

        public static UnitPoint NearestPointOnLineShortExtended(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, bool isUnbounded)
        {
            firstXWhole = (float)firstXWhole;
            firstYWhole = (float)firstYWhole;
            secondXWhole = (float)secondXWhole;
            secondYWhole = (float)secondYWhole;
            thirdXWhole = (float)thirdXWhole;
            thirdYWhole = (float)thirdYWhole;
            return firstXWhole == secondXWhole
                ? !isUnbounded && firstYWhole < thirdYWhole && secondYWhole < thirdYWhole
                    ? new UnitPoint(firstXWhole, Math.Max(firstYWhole, secondYWhole))
                    : !isUnbounded && firstYWhole > thirdYWhole && secondYWhole > thirdYWhole
                    ? new UnitPoint(firstXWhole, Math.Min(firstYWhole, secondYWhole))
                    : new UnitPoint(firstXWhole, thirdYWhole)
                : firstYWhole == secondYWhole
                ? !isUnbounded && firstXWhole < thirdXWhole && secondXWhole < thirdXWhole
                    ? new UnitPoint(Math.Max(firstXWhole, secondXWhole), firstYWhole)
                    : !isUnbounded && firstXWhole > thirdXWhole && secondXWhole > thirdXWhole
                    ? new UnitPoint(Math.Min(firstXWhole, secondXWhole), firstYWhole)
                    : new UnitPoint(thirdXWhole, firstYWhole)
                : ProjectAtAngleSingle(firstXWhole, firstYWhole, secondXWhole, secondYWhole, thirdXWhole, thirdYWhole, 0.0);
        }

        public static UnitPoint NearestPointOnLineShortExtended(ref UnitPoint start, ref UnitPoint end, ref UnitPoint point, bool isUnbounded)
        {
            float num = (float)start.XWhole;
            float startY = (float)start.YWhole;
            float endX = (float)end.XWhole;
            float endY = (float)end.YWhole;
            float pointX = (float)point.XWhole;
            float pointY = (float)point.YWhole;
            if (num == endX)
            {
                return !isUnbounded && startY < pointY && endY < pointY
                    ? new UnitPoint(num, Math.Max(startY, endY))
                    : !isUnbounded && startY > pointY && endY > pointY ? new UnitPoint(num, Math.Min(startY, endY)) : new UnitPoint(num, pointY);
            }
            if (startY == endY)
            {
                return !isUnbounded && num < pointX && endX < pointX
                    ? new UnitPoint(Math.Max(num, endX), startY)
                    : !isUnbounded && num > pointX && endX > pointX ? new UnitPoint(Math.Min(num, endX), startY) : new UnitPoint(pointX, startY);
            }
            UnitPoint unitPoint = ProjectAtAngleSingle(num, startY, endX, endY, pointX, pointY, 0.0);
            if (!IsFloatingPointInLine(start, end, unitPoint, CommonConstants.PointTolerance))
            {
                double startDistance = PointHelper.Distance(unitPoint, start);
                double endDistance = PointHelper.Distance(unitPoint, end);
                return !(startDistance < endDistance) ? end : start;
            }
            return unitPoint;
        }

        public static UnitPoint NearestPointOnLineShortExtendedWithoutCastingToFloat(ref UnitPoint firstSecondUnitPoint, ref UnitPoint secondSecondUnitPoint, ref UnitPoint meetPoint, bool isUnbounded)
        {
            double xWhole = firstSecondUnitPoint.XWhole;
            double yWhole = firstSecondUnitPoint.YWhole;
            double otherXWhole = secondSecondUnitPoint.XWhole;
            double otherYWhole = secondSecondUnitPoint.YWhole;
            double secondXWhole = meetPoint.XWhole;
            double secondYWhole = meetPoint.YWhole;
            if (xWhole == otherXWhole)
            {
                return !isUnbounded && yWhole < secondYWhole && otherYWhole < secondYWhole
                    ? new UnitPoint(xWhole, Math.Max(yWhole, otherYWhole))
                    : !isUnbounded && yWhole > secondYWhole && otherYWhole > secondYWhole
                    ? new UnitPoint(xWhole, Math.Min(yWhole, otherYWhole))
                    : new UnitPoint(xWhole, secondYWhole);
            }
            if (yWhole == otherYWhole)
            {
                return !isUnbounded && xWhole < secondXWhole && otherXWhole < secondXWhole
                    ? new UnitPoint(Math.Max(xWhole, otherXWhole), yWhole)
                    : !isUnbounded && xWhole > secondXWhole && otherXWhole > secondXWhole
                    ? new UnitPoint(Math.Min(xWhole, otherXWhole), yWhole)
                    : new UnitPoint(secondXWhole, yWhole);
            }
            UnitPoint unitPoint = ProjectAtAngle(xWhole, yWhole, otherXWhole, otherYWhole, secondXWhole, secondYWhole, 0.0);
            if (!IsFloatingPointInLineWithoutCastingToFloat(firstSecondUnitPoint, secondSecondUnitPoint, unitPoint, CommonConstants.PointTolerance))
            {
                double num = PointHelper.Distance(unitPoint, firstSecondUnitPoint);
                double distance = PointHelper.Distance(unitPoint, secondSecondUnitPoint);
                return !(num < distance) ? secondSecondUnitPoint : firstSecondUnitPoint;
            }
            return unitPoint;
        }

        public static bool IsFloatingPointInLineWithoutCastingToFloat(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, double pointTolerance)
        {
            UnitPoint otherFirstUnitPoint = firstUnitPoint;
            UnitPoint thirdFirstUnitPoint = secondUnitPoint;
            UnitPoint unitPoint = thirdUnitPoint;
            if ((thirdUnitPoint.XWhole == otherFirstUnitPoint.XWhole && thirdUnitPoint.YWhole == otherFirstUnitPoint.YWhole) || (thirdUnitPoint.XWhole == thirdFirstUnitPoint.XWhole && thirdUnitPoint.YWhole == thirdFirstUnitPoint.YWhole))
            {
                return true;
            }
            double num = Math.Min(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) - pointTolerance;
            double maximumX = Math.Max(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) + pointTolerance;
            if (!(thirdUnitPoint.XWhole < num) && thirdUnitPoint.XWhole <= maximumX)
            {
                double minimumY = Math.Min(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) - pointTolerance;
                double maximumY = Math.Max(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) + pointTolerance;
                if (!(thirdUnitPoint.YWhole < minimumY) && thirdUnitPoint.YWhole <= maximumY)
                {
                    if (CircleHelper.CircleHitPointFloating(otherFirstUnitPoint, pointTolerance, unitPoint))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(thirdFirstUnitPoint, pointTolerance, unitPoint))
                    {
                        return true;
                    }
                    if (otherFirstUnitPoint.YWhole == thirdFirstUnitPoint.YWhole)
                    {
                        double preciseMinimumX = Math.Min(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) - pointTolerance;
                        double preciseMaximumX = Math.Max(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) + pointTolerance;
                        return unitPoint.XWhole >= preciseMinimumX && unitPoint.XWhole <= preciseMaximumX;
                    }
                    if (otherFirstUnitPoint.XWhole == thirdFirstUnitPoint.XWhole)
                    {
                        double preciseMinimumY = Math.Min(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) - pointTolerance;
                        double preciseMaximumY = Math.Max(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) + pointTolerance;
                        return unitPoint.YWhole >= preciseMinimumY && unitPoint.YWhole <= preciseMaximumY;
                    }
                    double x = Math.Abs(thirdFirstUnitPoint.XWhole - unitPoint.XWhole);
                    double x2 = Math.Abs(thirdFirstUnitPoint.YWhole - unitPoint.YWhole);
                    double firstLegSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(otherFirstUnitPoint.XWhole - thirdFirstUnitPoint.XWhole);
                    x2 = Math.Abs(otherFirstUnitPoint.YWhole - thirdFirstUnitPoint.YWhole);
                    double baseSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double baseLength = Math.Sqrt(baseSquared);
                    x = Math.Abs(otherFirstUnitPoint.XWhole - unitPoint.XWhole);
                    x2 = Math.Abs(otherFirstUnitPoint.YWhole - unitPoint.YWhole);
                    double sideSquared = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double sideLength = Math.Sqrt(sideSquared);
                    double cosine = (float)((firstLegSquared - baseSquared - sideSquared) / (-2.0 * baseLength * sideLength));
                    if (cosine > 1.0)
                    {
                        cosine = 1.0;
                    }
                    else if (cosine < -1.0)
                    {
                        cosine = -1.0;
                    }
                    double a = Math.Acos(cosine);
                    double height = Math.Sin(a) * sideLength;
                    return height <= pointTolerance;
                }
                return false;
            }
            return false;
        }

        public static UnitPoint NearestPointOnLine(UnitPoint firstUnitPoint, UnitPoint endPoint, UnitPoint secondUnitPoint)
        {
            return NearestPointOnLine(firstUnitPoint, endPoint, secondUnitPoint, isUnbounded: false);
        }

        public static double LineSlope(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return (secondUnitPoint.Y - firstUnitPoint.Y) / (secondUnitPoint.X - firstUnitPoint.X);
        }

        public static double AngleBetweenTwoLines(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint startPoint, UnitPoint endPoint)
        {
            double angleRadians = Math.Atan2(Math.Abs(((secondUnitPoint.X - firstUnitPoint.X) * (endPoint.Y - startPoint.Y)) - ((endPoint.X - startPoint.X) * (secondUnitPoint.Y - firstUnitPoint.Y))), ((secondUnitPoint.X - firstUnitPoint.X) * (endPoint.X - startPoint.X)) + ((secondUnitPoint.Y - firstUnitPoint.Y) * (endPoint.Y - startPoint.Y)));
            return ConversionHelper.RadiansToDegrees(angleRadians);
        }

        public static UnitPoint FindApparentIntersectPoint(LineTool firstLine, LineTool? secondLine, bool requireOnFirst, bool requireOnSecond)
        {
            ArgumentNullException.ThrowIfNull(firstLine);
            ArgumentNullException.ThrowIfNull(secondLine);
            return FindApparentIntersectPoint(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, requireOnFirst, requireOnSecond);
        }

        public static List<LineTool> GetLines(IEnumerable<IDrawObject> items)
        {
            return [.. items.OfType<LineTool>()];
        }

        public static CommonEnums.LineOverLapType IsLinesOverlapping(LineParameter line, LineParameter otherLine)
        {
            if (!CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(LineTool.GetLine(line), LineTool.GetLine(otherLine)))
            {
                return CommonEnums.LineOverLapType.NoOverlap;
            }
            double num = 0.001;
            ArgumentNullException.ThrowIfNull(line);
            UnitPoint startPoint = line.StartPoint;
            UnitPoint endPoint = line.EndPoint;
            ArgumentNullException.ThrowIfNull(otherLine);
            UnitPoint otherStartPoint = otherLine.StartPoint;
            UnitPoint otherEndPoint = otherLine.EndPoint;
            bool flag = IsFloatingPointInLine(line, otherStartPoint, num);
            bool isFloatingPointInLine = IsFloatingPointInLine(line, otherEndPoint, num);
            bool isStartInside = IsFloatingPointInLine(otherLine, startPoint, num);
            bool isEndInside = IsFloatingPointInLine(otherLine, endPoint, num);
            return flag && isFloatingPointInLine && isStartInside && isEndInside
                ? CommonEnums.LineOverLapType.FullOverlap
                : flag && isFloatingPointInLine && (!isStartInside || !isEndInside)
                ? CommonEnums.LineOverLapType.Line2FullyInsideLine1
                : (!flag || !isFloatingPointInLine) && isStartInside && isEndInside
                ? CommonEnums.LineOverLapType.Line1FullyInsideLine2
                : (!flag && !isFloatingPointInLine) || (!isStartInside && !isEndInside)
                ? CommonEnums.LineOverLapType.NoOverlap
                : !line.StartPoint.IsConnected(otherLine.StartPoint, num) && !line.StartPoint.IsConnected(otherLine.EndPoint, num) && !line.EndPoint.IsConnected(otherLine.StartPoint, num) && !line.EndPoint.IsConnected(otherLine.EndPoint, num)
                ? CommonEnums.LineOverLapType.PartialOverlap
                : CommonEnums.LineOverLapType.NoOverlap;
        }

        public static UnitPoint[] GetPolylinePoints(LineTool line, int pointCount)
        {
            List<UnitPoint> list = [];
            ArgumentNullException.ThrowIfNull(line);
            if (line.LineParam.Length == 0.0)
            {
                return
                [
                    line.LineParam.StartPoint,
                    line.LineParam.EndPoint
                ];
            }
            double segmentLength = line.LineParam.Length / pointCount;
            double num = LineAngleR(line.LineParam.StartPoint, line.LineParam.EndPoint, 0.0);
            list.Add(line.LineParam.StartPoint);
            UnitPoint unitPoint = line.LineParam.StartPoint;
            int innerCount = pointCount - 2;
            for (int i = 0; i < innerCount; i++)
            {
                UnitPoint firstUnitPoint = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint.XWhole, unitPoint.YWhole, num, segmentLength);
                if (HasLineAngle(firstUnitPoint, line.LineParam.EndPoint, num))
                {
                    list.Add(firstUnitPoint);
                    unitPoint = firstUnitPoint;
                }
            }
            list.Add(line.LineParam.EndPoint);
            if (pointCount > list.Count)
            {
                int missingCount = pointCount - list.Count;
                for (int j = 0; j < missingCount; j++)
                {
                    list.Add(line.LineParam.EndPoint);
                }
            }
            return [.. list];
        }

        private static bool HasLineAngle(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double num)
        {
            return LineAngleR(firstUnitPoint, secondUnitPoint, 0.0).EqualsInPrecision4(num);
        }

        public static double GetAngleBetweenLines(LineTool? firstLine, LineTool? secondLine)
        {
            return GetAngleBetweenLines(firstLine, secondLine, IntersectionOf(firstLine, secondLine));
        }

        public static double GetAngleBetweenLines(LineTool? firstLine, LineTool? secondLine, UnitPoint unitPoint)
        {
            if (!unitPoint.IsEmpty && firstLine != null && secondLine != null)
            {
                LineTool lineTool = (LineTool)firstLine.Clone();
                LineTool line = (LineTool)secondLine.Clone();
                if (IsNotNearerToFirst(unitPoint, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint))
                {
                    lineTool.RotateShape(180.0, lineTool.GetCenterPoint());
                }
                if (IsNotNearerToFirst(unitPoint, line.LineParam.StartPoint, line.LineParam.EndPoint))
                {
                    line.RotateShape(180.0, line.GetCenterPoint());
                }
                return AngleBetweenTwoLines(lineTool.LineParam.EndPoint, lineTool.LineParam.StartPoint,
                    line.LineParam.EndPoint, line.LineParam.StartPoint);
            }
            return -1.0;
        }

        public static double GetAngleBetweenLines(bool isDirected, bool isSigned, LineTool? firstLine, LineTool? secondLine)
        {
            return GetAngleBetweenLines(isDirected, isSigned, IntersectionOf(firstLine, secondLine), firstLine, secondLine);
        }

        public static double GetAngleBetweenLines(bool isDirected, bool isSigned, UnitPoint unitPoint, LineTool? firstLine, LineTool? secondLine)
        {
            if (!unitPoint.IsEmpty && firstLine != null && secondLine != null)
            {
                LineTool lineTool = (LineTool)firstLine.Clone();
                LineTool line = (LineTool)secondLine.Clone();
                if (IsNotNearerToFirst(unitPoint, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint))
                {
                    lineTool.RotateShape(180.0, lineTool.GetCenterPoint());
                }
                if (IsNotNearerToFirst(unitPoint, line.LineParam.StartPoint, line.LineParam.EndPoint))
                {
                    line.RotateShape(180.0, line.GetCenterPoint());
                }
                double radius = 5.0;
                CommonEnums.EArc3PDirection eArc3PDirection = isDirected ? ((!isSigned) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW) : (isSigned ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                CurveParameter curveParameter = new(unitPoint, radius, lineTool.LineParam.Angle, line.LineParam.Angle)
                {
                    Direction = eArc3PDirection
                };
                CurveParameter otherCurveParameter = curveParameter;
                return Math.Abs(otherCurveParameter.SweepAngle);
            }
            return -1.0;
        }

        public static bool IsAngleInBetween(double direction, double firstAlong, double secondAlong)
        {
            secondAlong = (secondAlong - firstAlong < 0.0) ? (secondAlong - firstAlong + 360.0) : (secondAlong - firstAlong);
            direction = (direction - firstAlong < 0.0) ? (direction - firstAlong + 360.0) : (direction - firstAlong);
            return direction < secondAlong;
        }

        public static bool IsAngleInBetweenBasedOnDistance(double testAngle, double firstAngle, double secondAngle)
        {
            return CounterClockwiseSweep(firstAngle, secondAngle) >= CounterClockwiseSweep(firstAngle, testAngle);
        }

        private static UnitPoint IntersectionOf(LineTool? firstLine, LineTool? secondLine)
        {
            return firstLine != null && secondLine != null
                ? LinesIntersectPoint(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: true)
                : UnitPoint.Empty;
        }

        private static bool IsNotNearerToFirst(UnitPoint unitPoint, UnitPoint startPoint, UnitPoint endPoint)
        {
            double num = PointHelper.Distance(unitPoint, startPoint);
            double distance = PointHelper.Distance(unitPoint, endPoint);
            return !(num < distance);
        }

        private static double CounterClockwiseSweep(double firstAngle, double secondAngle)
        {
            double num = secondAngle - firstAngle;
            if (firstAngle > secondAngle)
            {
                num += Math.PI * 2.0;
            }
            return num;
        }
    }
}
