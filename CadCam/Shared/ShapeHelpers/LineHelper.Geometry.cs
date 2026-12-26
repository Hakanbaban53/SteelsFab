using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static partial class LineHelper
    {
        public static double LineAngle(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (firstUnitPoint.X == secondUnitPoint.X)
            {
                return !(firstUnitPoint.Y > secondUnitPoint.Y)
                    ? !(firstUnitPoint.Y < secondUnitPoint.Y) ? 0.0 : ConversionHelper.RadiansToDegrees(Math.PI / 2.0)
                    : ConversionHelper.RadiansToDegrees(4.71238898038469);
            }
            double num = secondUnitPoint.X - firstUnitPoint.X;
            double deltaY = secondUnitPoint.Y - firstUnitPoint.Y;
            double baseAngle = Math.Atan(deltaY / num);
            if (num < 0.0)
            {
                baseAngle += Math.PI;
            }
            if (num > 0.0 && deltaY < 0.0)
            {
                baseAngle += Math.PI * 2.0;
            }
            return ConversionHelper.RadiansToDegrees(baseAngle);
        }

        public static double FindDistanceToSegment(UnitPoint point, UnitPoint startPoint, UnitPoint endPoint)
        {
            double num = endPoint.X - startPoint.X;
            double deltaY = endPoint.Y - startPoint.Y;
            if (num == 0.0 && deltaY == 0.0)
            {
                num = point.X - startPoint.X;
                deltaY = point.Y - startPoint.Y;
                return Math.Sqrt((num * num) + (deltaY * deltaY));
            }
            double projection = (((point.X - startPoint.X) * num) + ((point.Y - startPoint.Y) * deltaY)) / ((num * num) + (deltaY * deltaY));
            if (projection < 0.0)
            {
                num = point.X - startPoint.X;
                deltaY = point.Y - startPoint.Y;
            }
            else if (projection > 1.0)
            {
                num = point.X - endPoint.X;
                deltaY = point.Y - endPoint.Y;
            }
            else
            {
                num = point.X - (startPoint.X + (projection * num));
                deltaY = point.Y - (startPoint.Y + (projection * deltaY));
            }
            return Math.Sqrt((num * num) + (deltaY * deltaY));
        }

        public static UnitPoint LineMidpoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return LineMidpoint(firstUnitPoint.X, firstUnitPoint.Y, secondUnitPoint.X, secondUnitPoint.Y);
        }

        public static UnitPoint LineMidpoint(double firstUnitPointX, double firstUnitPointY, double secondUnitPointX, double secondUnitPointY)
        {
            return new UnitPoint((firstUnitPointX + secondUnitPointX) / 2.0, (firstUnitPointY + secondUnitPointY) / 2.0);
        }

        public static double LineAngleR(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double num)
        {
            return LineAngleR(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, num);
        }

        public static double LineAngleR(double startX, double startY, double xWhole, double yWhole, double angleStep)
        {
            if (startX == xWhole)
            {
                return !(startY > yWhole) ? !(startY < yWhole) ? 0.0 : Math.PI / 2.0 : 4.71238898038469;
            }
            double num = xWhole - startX;
            double deltaY = yWhole - startY;
            double angle = Math.Atan(deltaY / num);
            if (num < 0.0)
            {
                angle += Math.PI;
            }
            if (num > 0.0 && deltaY < 0.0)
            {
                angle += Math.PI * 2.0;
            }
            if (angleStep != 0.0)
            {
                double stepCount = Math.Round(angle / angleStep);
                angle = angleStep * stepCount;
            }
            return angle;
        }

        public static HitUtil.ResolveIntersectionStatus LinesIntersect(UnitPoint firstUnitPoint, UnitPoint firstEndPoint, UnitPoint secondUnitPoint, UnitPoint secondEndPoint, ref UnitPoint thirdUnitPoint, bool includeEndpoints, bool requireOnFirst, bool requireOnSecond)
        {
            double x = firstUnitPoint.X;
            double x2 = firstEndPoint.X;
            double x3 = secondUnitPoint.X;
            double x4 = secondEndPoint.X;
            double y = firstUnitPoint.Y;
            double y2 = firstEndPoint.Y;
            double y3 = secondUnitPoint.Y;
            double y4 = secondEndPoint.Y;
            double num = ((y4 - y3) * (x2 - x)) - ((x4 - x3) * (y2 - y));
            if (num == 0.0)
            {
                return HitUtil.ResolveIntersectionStatus.Parallel;
            }
            double firstNumerator = ((x4 - x3) * (y - y3)) - ((y4 - y3) * (x - x3));
            double secondNumerator = ((x2 - x) * (y - y3)) - ((y2 - y) * (x - x3));
            double firstRatio = firstNumerator / num;
            double secondRatio = secondNumerator / num;
            if (!requireOnFirst && (firstRatio < 0.0 || firstRatio > 1.0))
            {
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            if (!requireOnSecond && (secondRatio < 0.0 || secondRatio > 1.0))
            {
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            if (!requireOnFirst && !requireOnSecond)
            {
                if (firstRatio >= 0.0 && firstRatio <= 1.0 && secondRatio >= 0.0 && secondRatio <= 1.0)
                {
                    if (includeEndpoints)
                    {
                        thirdUnitPoint.X = x + (firstRatio * (x2 - x));
                        thirdUnitPoint.Y = y + (firstRatio * (y2 - y));
                    }
                    return HitUtil.ResolveIntersectionStatus.IsIntersecting;
                }
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            thirdUnitPoint.X = x + (firstRatio * (x2 - x));
            thirdUnitPoint.Y = y + (firstRatio * (y2 - y));
            return HitUtil.ResolveIntersectionStatus.IsIntersecting;
        }

        public static UnitPoint FindApparentIntersectPoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint endPoint, bool requireOnFirst, bool requireOnSecond)
        {
            double hitX = 0.0;
            double hitY = 0.0;
            return !TryIntersect(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, thirdUnitPoint.XWhole, thirdUnitPoint.YWhole, endPoint.XWhole, endPoint.YWhole, ref hitX, ref hitY, includeEndpoints: true, requireOnFirst, requireOnSecond)
                ? UnitPoint.Empty
                : new UnitPoint(hitX, hitY);
        }

        private static bool TryIntersect(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double fourthXWhole, double fourthYWhole, ref double intersectionX, ref double intersectionY, bool includeEndpoints, bool requireOnFirst, bool requireOnSecond)
        {
            double num = ((fourthYWhole - thirdYWhole) * (secondXWhole - firstXWhole)) - ((fourthXWhole - thirdXWhole) * (secondYWhole - firstYWhole));
            if (num == 0.0)
            {
                return false;
            }
            double firstNumerator = ((fourthXWhole - thirdXWhole) * (firstYWhole - thirdYWhole)) - ((fourthYWhole - thirdYWhole) * (firstXWhole - thirdXWhole));
            double secondNumerator = ((secondXWhole - firstXWhole) * (firstYWhole - thirdYWhole)) - ((secondYWhole - firstYWhole) * (firstXWhole - thirdXWhole));
            double firstRatio = firstNumerator / num;
            double secondRatio = secondNumerator / num;
            if (!requireOnFirst && (firstRatio < 0.0 || firstRatio > 1.0))
            {
                return false;
            }
            if (!requireOnSecond && (secondRatio < 0.0 || secondRatio > 1.0))
            {
                return false;
            }
            if (!requireOnFirst && !requireOnSecond)
            {
                if (firstRatio >= 0.0 && firstRatio <= 1.0 && secondRatio >= 0.0 && secondRatio <= 1.0)
                {
                    if (includeEndpoints)
                    {
                        intersectionX = firstXWhole + (firstRatio * (secondXWhole - firstXWhole));
                        intersectionY = firstYWhole + (firstRatio * (secondYWhole - firstYWhole));
                    }
                    return true;
                }
                return false;
            }
            intersectionX = firstXWhole + (firstRatio * (secondXWhole - firstXWhole));
            intersectionY = firstYWhole + (firstRatio * (secondYWhole - firstYWhole));
            return true;
        }
    }
}
