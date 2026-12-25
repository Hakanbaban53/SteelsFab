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
            double num2 = secondUnitPoint.Y - firstUnitPoint.Y;
            double num3 = Math.Atan(num2 / num);
            if (num < 0.0)
            {
                num3 += Math.PI;
            }
            if (num > 0.0 && num2 < 0.0)
            {
                num3 += Math.PI * 2.0;
            }
            return ConversionHelper.RadiansToDegrees(num3);
        }

        public static double FindDistanceToSegment(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2)
        {
            double num = unitPoint2.X - unitPoint1.X;
            double num2 = unitPoint2.Y - unitPoint1.Y;
            if (num == 0.0 && num2 == 0.0)
            {
                num = unitPoint0.X - unitPoint1.X;
                num2 = unitPoint0.Y - unitPoint1.Y;
                return Math.Sqrt((num * num) + (num2 * num2));
            }
            double num3 = (((unitPoint0.X - unitPoint1.X) * num) + ((unitPoint0.Y - unitPoint1.Y) * num2)) / ((num * num) + (num2 * num2));
            if (num3 < 0.0)
            {
                num = unitPoint0.X - unitPoint1.X;
                num2 = unitPoint0.Y - unitPoint1.Y;
            }
            else if (num3 > 1.0)
            {
                num = unitPoint0.X - unitPoint2.X;
                num2 = unitPoint0.Y - unitPoint2.Y;
            }
            else
            {
                num = unitPoint0.X - (unitPoint1.X + (num3 * num));
                num2 = unitPoint0.Y - (unitPoint1.Y + (num3 * num2));
            }
            return Math.Sqrt((num * num) + (num2 * num2));
        }

        public static UnitPoint LineMidpoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return LineMidpoint(firstUnitPoint.X, firstUnitPoint.Y, secondUnitPoint.X, secondUnitPoint.Y);
        }

        public static UnitPoint LineMidpoint(double double0, double double1, double double2, double double3)
        {
            return new UnitPoint((double0 + double2) / 2.0, (double1 + double3) / 2.0);
        }

        public static double LineAngleR(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double double0)
        {
            return LineAngleR(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, double0);
        }

        public static double LineAngleR(double double0, double double1, double double2, double double3, double double4)
        {
            if (double0 == double2)
            {
                return !(double1 > double3) ? !(double1 < double3) ? 0.0 : Math.PI / 2.0 : 4.71238898038469;
            }
            double num = double2 - double0;
            double num2 = double3 - double1;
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

        public static HitUtil.ResolveIntersectionStatus LinesIntersect(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2, UnitPoint unitPoint3, ref UnitPoint unitPoint4, bool bool0, bool bool1, bool bool2)
        {
            double x = unitPoint0.X;
            double x2 = unitPoint1.X;
            double x3 = unitPoint2.X;
            double x4 = unitPoint3.X;
            double y = unitPoint0.Y;
            double y2 = unitPoint1.Y;
            double y3 = unitPoint2.Y;
            double y4 = unitPoint3.Y;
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
                        unitPoint4.X = x + (num4 * (x2 - x));
                        unitPoint4.Y = y + (num4 * (y2 - y));
                    }
                    return HitUtil.ResolveIntersectionStatus.IsIntersecting;
                }
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            unitPoint4.X = x + (num4 * (x2 - x));
            unitPoint4.Y = y + (num4 * (y2 - y));
            return HitUtil.ResolveIntersectionStatus.IsIntersecting;
        }

        public static UnitPoint FindApparentIntersectPoint(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2, UnitPoint unitPoint3, bool bool0, bool bool1)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            return !TryIntersect(unitPoint0.XWhole, unitPoint0.YWhole, unitPoint1.XWhole, unitPoint1.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, unitPoint3.XWhole, unitPoint3.YWhole, ref double_, ref double_2, bool_0: true, bool0, bool1)
                ? UnitPoint.Empty
                : new UnitPoint(double_, double_2);
        }

        private static bool TryIntersect(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, ref double double_8, ref double double_9, bool bool_0, bool bool_1, bool bool_2)
        {
            double num = ((double_7 - double_5) * (double_2 - double_0)) - ((double_6 - double_4) * (double_3 - double_1));
            if (num == 0.0)
            {
                return false;
            }
            double num2 = ((double_6 - double_4) * (double_1 - double_5)) - ((double_7 - double_5) * (double_0 - double_4));
            double num3 = ((double_2 - double_0) * (double_1 - double_5)) - ((double_3 - double_1) * (double_0 - double_4));
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!bool_1 && (num4 < 0.0 || num4 > 1.0))
            {
                return false;
            }
            if (!bool_2 && (num5 < 0.0 || num5 > 1.0))
            {
                return false;
            }
            if (!bool_1 && !bool_2)
            {
                if (num4 >= 0.0 && num4 <= 1.0 && num5 >= 0.0 && num5 <= 1.0)
                {
                    if (bool_0)
                    {
                        double_8 = double_0 + (num4 * (double_2 - double_0));
                        double_9 = double_1 + (num4 * (double_3 - double_1));
                    }
                    return true;
                }
                return false;
            }
            double_8 = double_0 + (num4 * (double_2 - double_0));
            double_9 = double_1 + (num4 * (double_3 - double_1));
            return true;
        }
    }
}
