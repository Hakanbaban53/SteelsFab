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
            double num3 = Math.Atan(deltaY / num);
            if (num < 0.0)
            {
                num3 += Math.PI;
            }
            if (num > 0.0 && deltaY < 0.0)
            {
                num3 += Math.PI * 2.0;
            }
            return ConversionHelper.RadiansToDegrees(num3);
        }

        public static double FindDistanceToSegment(UnitPoint point, UnitPoint startPoint, UnitPoint endPoint)
        {
            double num = endPoint.X - startPoint.X;
            double num2 = endPoint.Y - startPoint.Y;
            if (num == 0.0 && num2 == 0.0)
            {
                num = point.X - startPoint.X;
                num2 = point.Y - startPoint.Y;
                return Math.Sqrt((num * num) + (num2 * num2));
            }
            double num3 = (((point.X - startPoint.X) * num) + ((point.Y - startPoint.Y) * num2)) / ((num * num) + (num2 * num2));
            if (num3 < 0.0)
            {
                num = point.X - startPoint.X;
                num2 = point.Y - startPoint.Y;
            }
            else if (num3 > 1.0)
            {
                num = point.X - endPoint.X;
                num2 = point.Y - endPoint.Y;
            }
            else
            {
                num = point.X - (startPoint.X + (num3 * num));
                num2 = point.Y - (startPoint.Y + (num3 * num2));
            }
            return Math.Sqrt((num * num) + (num2 * num2));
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

        public static double LineAngleR(double double0, double double1, double xWhole, double yWhole, double double4)
        {
            if (double0 == xWhole)
            {
                return !(double1 > yWhole) ? !(double1 < yWhole) ? 0.0 : Math.PI / 2.0 : 4.71238898038469;
            }
            double num = xWhole - double0;
            double num2 = yWhole - double1;
            double num3 = Math.Atan(num2 / num);
            if (num < 0.0)
            {
                num3 += Math.PI;
            }
            if (num > 0.0 && num2 < 0.0)
            {
                num3 += Math.PI * 2.0;
            }
            if (double4 != 0.0)
            {
                double num4 = Math.Round(num3 / double4);
                num3 = double4 * num4;
            }
            return num3;
        }

        public static HitUtil.ResolveIntersectionStatus LinesIntersect(UnitPoint firstUnitPoint, UnitPoint firstEndPoint, UnitPoint secondUnitPoint, UnitPoint secondEndPoint, ref UnitPoint thirdUnitPoint, bool bool0, bool bool1, bool bool2)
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
            double num2 = ((x4 - x3) * (y - y3)) - ((y4 - y3) * (x - x3));
            double num3 = ((x2 - x) * (y - y3)) - ((y2 - y) * (x - x3));
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!bool1 && (num4 < 0.0 || num4 > 1.0))
            {
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            if (!bool2 && (num5 < 0.0 || num5 > 1.0))
            {
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            if (!bool1 && !bool2)
            {
                if (num4 >= 0.0 && num4 <= 1.0 && num5 >= 0.0 && num5 <= 1.0)
                {
                    if (bool0)
                    {
                        thirdUnitPoint.X = x + (num4 * (x2 - x));
                        thirdUnitPoint.Y = y + (num4 * (y2 - y));
                    }
                    return HitUtil.ResolveIntersectionStatus.IsIntersecting;
                }
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            thirdUnitPoint.X = x + (num4 * (x2 - x));
            thirdUnitPoint.Y = y + (num4 * (y2 - y));
            return HitUtil.ResolveIntersectionStatus.IsIntersecting;
        }

        public static UnitPoint FindApparentIntersectPoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint endPoint, bool bool0, bool bool1)
        {
            double value6 = 0.0;
            double value7 = 0.0;
            return !TryIntersect(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, thirdUnitPoint.XWhole, thirdUnitPoint.YWhole, endPoint.XWhole, endPoint.YWhole, ref value6, ref value7, flag9: true, bool0, bool1)
                ? UnitPoint.Empty
                : new UnitPoint(value6, value7);
        }

        private static bool TryIntersect(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double fourthXWhole, double fourthYWhole, ref double value6, ref double value7, bool flag9, bool flag10, bool flag11)
        {
            double num = ((fourthYWhole - thirdYWhole) * (secondXWhole - firstXWhole)) - ((fourthXWhole - thirdXWhole) * (secondYWhole - firstYWhole));
            if (num == 0.0)
            {
                return false;
            }
            double num2 = ((fourthXWhole - thirdXWhole) * (firstYWhole - thirdYWhole)) - ((fourthYWhole - thirdYWhole) * (firstXWhole - thirdXWhole));
            double num3 = ((secondXWhole - firstXWhole) * (firstYWhole - thirdYWhole)) - ((secondYWhole - firstYWhole) * (firstXWhole - thirdXWhole));
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!flag10 && (num4 < 0.0 || num4 > 1.0))
            {
                return false;
            }
            if (!flag11 && (num5 < 0.0 || num5 > 1.0))
            {
                return false;
            }
            if (!flag10 && !flag11)
            {
                if (num4 >= 0.0 && num4 <= 1.0 && num5 >= 0.0 && num5 <= 1.0)
                {
                    if (flag9)
                    {
                        value6 = firstXWhole + (num4 * (secondXWhole - firstXWhole));
                        value7 = firstYWhole + (num4 * (secondYWhole - firstYWhole));
                    }
                    return true;
                }
                return false;
            }
            value6 = firstXWhole + (num4 * (secondXWhole - firstXWhole));
            value7 = firstYWhole + (num4 * (secondYWhole - firstYWhole));
            return true;
        }
    }
}
