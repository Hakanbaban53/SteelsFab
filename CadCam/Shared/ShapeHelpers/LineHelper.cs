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
                double value6 = Math.Abs(distance * Math.Sin(a));
                return value6.LessOrEqualsInPrecision4(pointTolerance);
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
            double num2 = Math.Max(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) + pointTolerance;
            if (!(thirdUnitPoint.XWhole < num) && thirdUnitPoint.XWhole <= num2)
            {
                double num3 = Math.Min(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) - pointTolerance;
                double num4 = Math.Max(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) + pointTolerance;
                if (!(thirdUnitPoint.YWhole < num3) && thirdUnitPoint.YWhole <= num4)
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
                        double num5 = Math.Min(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) - pointTolerance;
                        double num6 = Math.Max(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) + pointTolerance;
                        return unitPoint.XWhole >= num5 && unitPoint.XWhole <= num6;
                    }
                    if (otherFirstUnitPoint.XWhole == thirdFirstUnitPoint.XWhole)
                    {
                        double num7 = Math.Min(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) - pointTolerance;
                        double num8 = Math.Max(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) + pointTolerance;
                        return unitPoint.YWhole >= num7 && unitPoint.YWhole <= num8;
                    }
                    double x = Math.Abs(thirdFirstUnitPoint.XWhole - unitPoint.XWhole);
                    double x2 = Math.Abs(thirdFirstUnitPoint.YWhole - unitPoint.YWhole);
                    double num9 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(otherFirstUnitPoint.XWhole - thirdFirstUnitPoint.XWhole);
                    x2 = Math.Abs(otherFirstUnitPoint.YWhole - thirdFirstUnitPoint.YWhole);
                    double num10 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num11 = Math.Sqrt(num10);
                    x = Math.Abs(otherFirstUnitPoint.XWhole - unitPoint.XWhole);
                    x2 = Math.Abs(otherFirstUnitPoint.YWhole - unitPoint.YWhole);
                    double num12 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num13 = Math.Sqrt(num12);
                    double a = Math.Acos((float)((num9 - num10 - num12) / (-2.0 * num11 * num13)));
                    double num14 = Math.Sin(a) * num13;
                    return num14 <= pointTolerance;
                }
                return false;
            }
            return false;
        }

        public static bool IsFloatingPointInLine(ref double double0, ref double double1, ref double double2, ref double double3, ref UnitPoint unitPoint, ref double tolerance)
        {
            if ((unitPoint.XWhole == double0 && unitPoint.YWhole == double1) || (unitPoint.XWhole == double2 && unitPoint.YWhole == double3))
            {
                return true;
            }
            double num = Math.Min(double0, double2) - tolerance;
            double num2 = Math.Max(double0, double2) + tolerance;
            if (!(unitPoint.XWhole < num) && unitPoint.XWhole <= num2)
            {
                double num3 = Math.Min(double1, double3) - tolerance;
                double num4 = Math.Max(double1, double3) + tolerance;
                if (!(unitPoint.YWhole < num3) && unitPoint.YWhole <= num4)
                {
                    if (CircleHelper.CircleHitPointFloating(ref double0, ref double1, tolerance, ref unitPoint))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(ref double2, ref double3, tolerance, ref unitPoint))
                    {
                        return true;
                    }
                    if (double1 == double3)
                    {
                        double num5 = Math.Min(double0, double2) - tolerance;
                        double num6 = Math.Max(double0, double2) + tolerance;
                        return unitPoint.XWhole >= num5 && unitPoint.XWhole <= num6;
                    }
                    if (double0 == double2)
                    {
                        double num7 = Math.Min(double1, double3) - tolerance;
                        double num8 = Math.Max(double1, double3) + tolerance;
                        return unitPoint.YWhole >= num7 && unitPoint.YWhole <= num8;
                    }
                    double x = Math.Abs(double2 - unitPoint.XWhole);
                    double x2 = Math.Abs(double3 - unitPoint.YWhole);
                    double num9 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(double0 - double2);
                    x2 = Math.Abs(double1 - double3);
                    double num10 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num11 = Math.Sqrt(num10);
                    x = Math.Abs(double0 - unitPoint.XWhole);
                    x2 = Math.Abs(double1 - unitPoint.YWhole);
                    double num12 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num13 = Math.Sqrt(num12);
                    double a = Math.Acos((float)((num9 - num10 - num12) / (-2.0 * num11 * num13)));
                    double num14 = Math.Sin(a) * num13;
                    return num14 <= tolerance;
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
            double num2 = Math.Max(lineUpperX, lineLowerX) + tolerance;
            if (!(secondX < num) && secondX <= num2)
            {
                double num3 = Math.Min(lineUpperY, lineLowerY) - tolerance;
                double num4 = Math.Max(lineUpperY, lineLowerY) + tolerance;
                if (!(secondY < num3) && secondY <= num4)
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
                        double num5 = Math.Min(lineUpperX, lineLowerX) - tolerance;
                        double num6 = Math.Max(lineUpperX, lineLowerX) + tolerance;
                        return secondX >= num5 && secondX <= num6;
                    }
                    if (lineUpperX == lineLowerX)
                    {
                        double num7 = Math.Min(lineUpperY, lineLowerY) - tolerance;
                        double num8 = Math.Max(lineUpperY, lineLowerY) + tolerance;
                        return secondY >= num7 && secondY <= num8;
                    }
                    double x = Math.Abs(lineLowerX - secondX);
                    double x2 = Math.Abs(lineLowerY - secondY);
                    double num9 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(lineUpperX - lineLowerX);
                    x2 = Math.Abs(lineUpperY - lineLowerY);
                    double num10 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num11 = Math.Sqrt(num10);
                    x = Math.Abs(lineUpperX - secondX);
                    x2 = Math.Abs(lineUpperY - secondY);
                    double num12 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num13 = Math.Sqrt(num12);
                    double a = Math.Acos((float)((num9 - num10 - num12) / (-2.0 * num11 * num13)));
                    double num14 = Math.Sin(a) * num13;
                    return num14 <= tolerance;
                }
                return false;
            }
            return false;
        }

        public static HitUtil.ResolveIntersectionStatus GetParallelLinesIntersectionType(LineParameter line1, LineParameter line2, double tolerance, ref UnitPoint iP1)
        {
            ArgumentNullException.ThrowIfNull(line1);
            ArgumentNullException.ThrowIfNull(line2);
            if ((!line1.StartPoint.IsEqual(line2.StartPoint) && !line1.StartPoint.IsConnected(line2.StartPoint, tolerance)) || (!line1.EndPoint.IsEqual(line2.EndPoint) && !line1.EndPoint.IsConnected(line2.EndPoint, tolerance)))
            {
                bool flag = IsPointInLine(line2, line1.StartPoint, 0.0);
                bool isPointInLine = IsPointInLine(line2, line1.EndPoint, 0.0);
                bool flag3 = IsPointInLine(line1, line2.StartPoint, 0.0);
                bool flag4 = IsPointInLine(line1, line2.EndPoint, 0.0);
                if (flag && isPointInLine)
                {
                    return HitUtil.ResolveIntersectionStatus.Shape1InsideShape2;
                }
                if (flag3 && flag4)
                {
                    return HitUtil.ResolveIntersectionStatus.Shape2InsideShape1;
                }
                if (!line1.StartPoint.IsEqual(line2.EndPoint) && !line1.StartPoint.IsConnected(line2.EndPoint, tolerance) && !line2.StartPoint.IsEqual(line1.EndPoint) && !line2.StartPoint.IsConnected(line1.EndPoint, tolerance))
                {
                    if (!flag && !isPointInLine && !flag3 && !flag4)
                    {
                        return HitUtil.ResolveIntersectionStatus.NonIntersecting;
                    }
                    iP1 = isPointInLine ? line1.EndPoint : flag3 ? line2.StartPoint : flag4 ? line2.EndPoint : line1.StartPoint;
                    return HitUtil.ResolveIntersectionStatus.Overlaps;
                }
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            return HitUtil.ResolveIntersectionStatus.Parallel;
        }

        public static UnitPoint LinesIntersectPoint(UnitPoint startPoint, UnitPoint endPoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return LinesIntersectPoint(startPoint, endPoint, firstUnitPoint, secondUnitPoint, bool0: false, bool1: false);
        }

        public static UnitPoint LinesIntersectPoint(UnitPoint startPoint, UnitPoint endPoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool bool0, bool bool1)
        {
            double value6 = 0.0;
            double value7 = 0.0;
            return !TryIntersect(startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, ref value6, ref value7, flag9: true, bool0, bool1)
                ? UnitPoint.Empty
                : new UnitPoint(value6, value7);
        }

        public static UnitPoint LinesIntersectPoint(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double fourthXWhole, double fourthYWhole)
        {
            double value6 = 0.0;
            double value7 = 0.0;
            return !TryIntersect(firstXWhole, firstYWhole, secondXWhole, secondYWhole, thirdXWhole, thirdYWhole, fourthXWhole, fourthYWhole, ref value6, ref value7, flag9: true, flag10: false, flag11: false)
                ? UnitPoint.Empty
                : new UnitPoint(value6, value7);
        }

        public static bool LinesIntersectPoint(ref double firstXWhole, ref double firstYWhole, ref double secondXWhole, ref double secondYWhole, ref double thirdXWhole, ref double thirdYWhole, ref double fourthXWhole, ref double fourthYWhole, ref double double8, ref double double9)
        {
            return TryIntersect(firstXWhole, firstYWhole, secondXWhole, secondYWhole, thirdXWhole, thirdYWhole, fourthXWhole, fourthYWhole, ref double8, ref double9, flag9: true, flag10: false, flag11: false);
        }

        public static UnitPoint LineMidpointWhole(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return LineMidpoint(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole);
        }

        public static void LineMidpointWhole(ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, ref double double0, ref double double1)
        {
            double0 = (firstUnitPoint.XWhole + secondUnitPoint.XWhole) / 2.0;
            double1 = (firstUnitPoint.YWhole + secondUnitPoint.YWhole) / 2.0;
        }

        public static bool LinesIntersect(UnitPoint firstStartPoint, UnitPoint firstEndPoint, UnitPoint secondStartPoint, UnitPoint secondEndPoint, ref double x, ref double y, bool bool0, bool bool1, bool bool2)
        {
            UnitPoint thirdUnitPoint = default;
            HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = LinesIntersect(firstStartPoint, firstEndPoint, secondStartPoint, secondEndPoint, ref thirdUnitPoint, bool0, bool1, bool2);
            x = thirdUnitPoint.X;
            y = thirdUnitPoint.Y;
            return resolveIntersectionStatus == HitUtil.ResolveIntersectionStatus.IsIntersecting;
        }

        public static bool LinesIntersect(UnitPoint firstStartPoint, UnitPoint firstEndPoint, UnitPoint secondStartPoint, UnitPoint secondEndPoint, ref UnitPoint unitPoint, bool bool0, bool bool1)
        {
            double value6 = 0.0;
            double value7 = 0.0;
            bool flag = LinesIntersect(firstStartPoint, firstEndPoint, secondStartPoint, secondEndPoint, ref value6, ref value7, bool0: true, bool0, bool1);
            unitPoint = flag ? new UnitPoint(value6, value7) : UnitPoint.Empty;
            return flag;
        }

        public static UnitPoint NearestPointOnLine(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, bool bool0)
        {
            return firstXWhole == secondXWhole
                ? !bool0 && firstYWhole < thirdYWhole && secondYWhole < thirdYWhole
                    ? new UnitPoint(firstXWhole, Math.Max(firstYWhole, secondYWhole))
                    : !bool0 && firstYWhole > thirdYWhole && secondYWhole > thirdYWhole
                    ? new UnitPoint(firstXWhole, Math.Min(firstYWhole, secondYWhole))
                    : new UnitPoint(firstXWhole, thirdYWhole)
                : firstYWhole == secondYWhole
                ? !bool0 && firstXWhole < thirdXWhole && secondXWhole < thirdXWhole
                    ? new UnitPoint(Math.Max(firstXWhole, secondXWhole), firstYWhole)
                    : !bool0 && firstXWhole > thirdXWhole && secondXWhole > thirdXWhole
                    ? new UnitPoint(Math.Min(firstXWhole, secondXWhole), firstYWhole)
                    : new UnitPoint(thirdXWhole, firstYWhole)
                : ProjectAtAngle(firstXWhole, firstYWhole, secondXWhole, secondYWhole, thirdXWhole, thirdYWhole, 0.0);
        }

        public static UnitPoint NearestPointOnLine(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, bool bool0)
        {
            return NearestPointOnLine(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, thirdUnitPoint.XWhole, thirdUnitPoint.YWhole, bool0);
        }

        private static UnitPoint ProjectAtAngle(double xWhole, double yWhole, double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double value6)
        {
            if (xWhole == secondXWhole)
            {
                double num = xWhole;
                double num2 = yWhole;
                xWhole = firstXWhole;
                yWhole = firstYWhole;
                firstXWhole = num;
                firstYWhole = num2;
            }
            double num3 = LineAngleR(xWhole, yWhole, secondXWhole, secondYWhole, 0.0);
            double num4 = LineAngleR(xWhole, yWhole, firstXWhole, firstYWhole, value6);
            double d = num3 - num4;
            double num5 = (xWhole - secondXWhole) / Math.Cos(num3);
            double num6 = Math.Cos(d) * num5;
            double num7 = Math.Cos(num4) * num6;
            double num8 = Math.Sin(num4) * num6;
            num7 = xWhole - num7;
            num8 = yWhole - num8;
            return new UnitPoint(num7, num8);
        }

        private static UnitPoint ProjectAtAngleSingle(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double value7)
        {
            float num = (float)firstXWhole;
            float num2 = (float)firstYWhole;
            float num3 = (float)secondXWhole;
            float num4 = (float)secondYWhole;
            float num5 = (float)thirdXWhole;
            float num6 = (float)thirdYWhole;
            if (num == num5)
            {
                float num7 = num;
                float num8 = num2;
                num = num3;
                num2 = num4;
                num3 = num7;
                num4 = num8;
            }
            float num9 = (float)LineAngleR(num, num2, num5, num6, 0.0);
            float num10 = (float)LineAngleR(num, num2, num3, num4, value7);
            float num11 = num9 - num10;
            float num12 = (num - num5) / (float)Math.Cos(num9);
            float num13 = (float)Math.Cos(num11) * num12;
            float num14 = (float)Math.Cos(num10) * num13;
            float num15 = (float)Math.Sin(num10) * num13;
            num14 = num - num14;
            num15 = num2 - num15;
            return new UnitPoint(num14, num15);
        }

        public static UnitPoint NearestPointOnLineShortExtended(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, bool bool0)
        {
            firstXWhole = (float)firstXWhole;
            firstYWhole = (float)firstYWhole;
            secondXWhole = (float)secondXWhole;
            secondYWhole = (float)secondYWhole;
            thirdXWhole = (float)thirdXWhole;
            thirdYWhole = (float)thirdYWhole;
            return firstXWhole == secondXWhole
                ? !bool0 && firstYWhole < thirdYWhole && secondYWhole < thirdYWhole
                    ? new UnitPoint(firstXWhole, Math.Max(firstYWhole, secondYWhole))
                    : !bool0 && firstYWhole > thirdYWhole && secondYWhole > thirdYWhole
                    ? new UnitPoint(firstXWhole, Math.Min(firstYWhole, secondYWhole))
                    : new UnitPoint(firstXWhole, thirdYWhole)
                : firstYWhole == secondYWhole
                ? !bool0 && firstXWhole < thirdXWhole && secondXWhole < thirdXWhole
                    ? new UnitPoint(Math.Max(firstXWhole, secondXWhole), firstYWhole)
                    : !bool0 && firstXWhole > thirdXWhole && secondXWhole > thirdXWhole
                    ? new UnitPoint(Math.Min(firstXWhole, secondXWhole), firstYWhole)
                    : new UnitPoint(thirdXWhole, firstYWhole)
                : ProjectAtAngleSingle(firstXWhole, firstYWhole, secondXWhole, secondYWhole, thirdXWhole, thirdYWhole, 0.0);
        }

        public static UnitPoint NearestPointOnLineShortExtended(ref UnitPoint start, ref UnitPoint end, ref UnitPoint point, bool bool0)
        {
            float num = (float)start.XWhole;
            float startY = (float)start.YWhole;
            float endX = (float)end.XWhole;
            float endY = (float)end.YWhole;
            float pointX = (float)point.XWhole;
            float pointY = (float)point.YWhole;
            if (num == endX)
            {
                return !bool0 && startY < pointY && endY < pointY
                    ? new UnitPoint(num, Math.Max(startY, endY))
                    : !bool0 && startY > pointY && endY > pointY ? new UnitPoint(num, Math.Min(startY, endY)) : new UnitPoint(num, pointY);
            }
            if (startY == endY)
            {
                return !bool0 && num < pointX && endX < pointX
                    ? new UnitPoint(Math.Max(num, endX), startY)
                    : !bool0 && num > pointX && endX > pointX ? new UnitPoint(Math.Min(num, endX), startY) : new UnitPoint(pointX, startY);
            }
            UnitPoint unitPoint = ProjectAtAngleSingle(num, startY, endX, endY, pointX, pointY, 0.0);
            if (!IsFloatingPointInLine(start, end, unitPoint, CommonConstants.PointTolerance))
            {
                double num7 = PointHelper.Distance(unitPoint, start);
                double num8 = PointHelper.Distance(unitPoint, end);
                return !(num7 < num8) ? end : start;
            }
            return unitPoint;
        }

        public static UnitPoint NearestPointOnLineShortExtendedWithoutCastingToFloat(ref UnitPoint firstSecondUnitPoint, ref UnitPoint secondSecondUnitPoint, ref UnitPoint meetPoint, bool bool0)
        {
            double xWhole = firstSecondUnitPoint.XWhole;
            double yWhole = firstSecondUnitPoint.YWhole;
            double xWhole2 = secondSecondUnitPoint.XWhole;
            double yWhole2 = secondSecondUnitPoint.YWhole;
            double xWhole3 = meetPoint.XWhole;
            double yWhole3 = meetPoint.YWhole;
            if (xWhole == xWhole2)
            {
                return !bool0 && yWhole < yWhole3 && yWhole2 < yWhole3
                    ? new UnitPoint(xWhole, Math.Max(yWhole, yWhole2))
                    : !bool0 && yWhole > yWhole3 && yWhole2 > yWhole3
                    ? new UnitPoint(xWhole, Math.Min(yWhole, yWhole2))
                    : new UnitPoint(xWhole, yWhole3);
            }
            if (yWhole == yWhole2)
            {
                return !bool0 && xWhole < xWhole3 && xWhole2 < xWhole3
                    ? new UnitPoint(Math.Max(xWhole, xWhole2), yWhole)
                    : !bool0 && xWhole > xWhole3 && xWhole2 > xWhole3
                    ? new UnitPoint(Math.Min(xWhole, xWhole2), yWhole)
                    : new UnitPoint(xWhole3, yWhole);
            }
            UnitPoint unitPoint = ProjectAtAngle(xWhole, yWhole, xWhole2, yWhole2, xWhole3, yWhole3, 0.0);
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
            double num2 = Math.Max(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) + pointTolerance;
            if (!(thirdUnitPoint.XWhole < num) && thirdUnitPoint.XWhole <= num2)
            {
                double num3 = Math.Min(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) - pointTolerance;
                double num4 = Math.Max(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) + pointTolerance;
                if (!(thirdUnitPoint.YWhole < num3) && thirdUnitPoint.YWhole <= num4)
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
                        double num5 = Math.Min(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) - pointTolerance;
                        double num6 = Math.Max(otherFirstUnitPoint.XWhole, thirdFirstUnitPoint.XWhole) + pointTolerance;
                        return unitPoint.XWhole >= num5 && unitPoint.XWhole <= num6;
                    }
                    if (otherFirstUnitPoint.XWhole == thirdFirstUnitPoint.XWhole)
                    {
                        double num7 = Math.Min(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) - pointTolerance;
                        double num8 = Math.Max(otherFirstUnitPoint.YWhole, thirdFirstUnitPoint.YWhole) + pointTolerance;
                        return unitPoint.YWhole >= num7 && unitPoint.YWhole <= num8;
                    }
                    double x = Math.Abs(thirdFirstUnitPoint.XWhole - unitPoint.XWhole);
                    double x2 = Math.Abs(thirdFirstUnitPoint.YWhole - unitPoint.YWhole);
                    double num9 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(otherFirstUnitPoint.XWhole - thirdFirstUnitPoint.XWhole);
                    x2 = Math.Abs(otherFirstUnitPoint.YWhole - thirdFirstUnitPoint.YWhole);
                    double num10 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num11 = Math.Sqrt(num10);
                    x = Math.Abs(otherFirstUnitPoint.XWhole - unitPoint.XWhole);
                    x2 = Math.Abs(otherFirstUnitPoint.YWhole - unitPoint.YWhole);
                    double num12 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num13 = Math.Sqrt(num12);
                    double num14 = (float)((num9 - num10 - num12) / (-2.0 * num11 * num13));
                    if (num14 > 1.0)
                    {
                        num14 = 1.0;
                    }
                    else if (num14 < -1.0)
                    {
                        num14 = -1.0;
                    }
                    double a = Math.Acos(num14);
                    double num15 = Math.Sin(a) * num13;
                    return num15 <= pointTolerance;
                }
                return false;
            }
            return false;
        }

        public static UnitPoint NearestPointOnLine(UnitPoint firstUnitPoint, UnitPoint endPoint, UnitPoint secondUnitPoint)
        {
            return NearestPointOnLine(firstUnitPoint, endPoint, secondUnitPoint, bool0: false);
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

        public static UnitPoint FindApparentIntersectPoint(LineTool firstLine, LineTool? secondLine, bool bool0, bool bool1)
        {
            ArgumentNullException.ThrowIfNull(firstLine);
            ArgumentNullException.ThrowIfNull(secondLine);
            return FindApparentIntersectPoint(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, bool0, bool1);
        }

        public static List<LineTool> GetLines(IEnumerable<IDrawObject> ienumerable0)
        {
            return [.. ienumerable0.OfType<LineTool>()];
        }

        public static CommonEnums.LineOverLapType IsLinesOverlapping(LineParameter line1, LineParameter line2)
        {
            if (!CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(LineTool.GetLine(line1), LineTool.GetLine(line2)))
            {
                return CommonEnums.LineOverLapType.NoOverlap;
            }
            double num = 0.001;
            ArgumentNullException.ThrowIfNull(line1);
            UnitPoint startPoint = line1.StartPoint;
            UnitPoint endPoint = line1.EndPoint;
            ArgumentNullException.ThrowIfNull(line2);
            UnitPoint startPoint2 = line2.StartPoint;
            UnitPoint endPoint2 = line2.EndPoint;
            bool flag = IsFloatingPointInLine(line1, startPoint2, num);
            bool isFloatingPointInLine = IsFloatingPointInLine(line1, endPoint2, num);
            bool flag3 = IsFloatingPointInLine(line2, startPoint, num);
            bool flag4 = IsFloatingPointInLine(line2, endPoint, num);
            return flag && isFloatingPointInLine && flag3 && flag4
                ? CommonEnums.LineOverLapType.FullOverlap
                : flag && isFloatingPointInLine && (!flag3 || !flag4)
                ? CommonEnums.LineOverLapType.Line2FullyInsideLine1
                : (!flag || !isFloatingPointInLine) && flag3 && flag4
                ? CommonEnums.LineOverLapType.Line1FullyInsideLine2
                : (!flag && !isFloatingPointInLine) || (!flag3 && !flag4)
                ? CommonEnums.LineOverLapType.NoOverlap
                : !line1.StartPoint.IsConnected(line2.StartPoint, num) && !line1.StartPoint.IsConnected(line2.EndPoint, num) && !line1.EndPoint.IsConnected(line2.StartPoint, num) && !line1.EndPoint.IsConnected(line2.EndPoint, num)
                ? CommonEnums.LineOverLapType.PartialOverlap
                : CommonEnums.LineOverLapType.NoOverlap;
        }

        public static UnitPoint[] GetPolylinePoints(LineTool line, int int0)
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
            double segmentLength = line.LineParam.Length / int0;
            double num = LineAngleR(line.LineParam.StartPoint, line.LineParam.EndPoint, 0.0);
            list.Add(line.LineParam.StartPoint);
            UnitPoint unitPoint = line.LineParam.StartPoint;
            int num2 = int0 - 2;
            for (int i = 0; i < num2; i++)
            {
                UnitPoint firstUnitPoint = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint.XWhole, unitPoint.YWhole, num, segmentLength);
                if (HasLineAngle(firstUnitPoint, line.LineParam.EndPoint, num))
                {
                    list.Add(firstUnitPoint);
                    unitPoint = firstUnitPoint;
                }
            }
            list.Add(line.LineParam.EndPoint);
            if (int0 > list.Count)
            {
                int num3 = int0 - list.Count;
                for (int j = 0; j < num3; j++)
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

        public static double GetAngleBetweenLines(bool bool0, bool bool1, LineTool? firstLine, LineTool? secondLine)
        {
            return GetAngleBetweenLines(bool0, bool1, IntersectionOf(firstLine, secondLine), firstLine, secondLine);
        }

        public static double GetAngleBetweenLines(bool bool0, bool bool1, UnitPoint unitPoint, LineTool? firstLine, LineTool? secondLine)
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
                CommonEnums.EArc3PDirection eArc3PDirection = bool0 ? ((!bool1) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW) : (bool1 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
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

        public static bool IsAngleInBetweenBasedOnDistance(double double0, double firstAngle, double secondAngle)
        {
            return CounterClockwiseSweep(firstAngle, secondAngle) >= CounterClockwiseSweep(firstAngle, double0);
        }

        private static UnitPoint IntersectionOf(LineTool? firstLine, LineTool? secondLine)
        {
            return firstLine != null && secondLine != null
                ? LinesIntersectPoint(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, bool0: true, bool1: true)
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
