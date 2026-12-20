using System;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public partial class LineHelper
    {
        public static double LineAngle(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            if (unitPoint_0.X == unitPoint_1.X)
            {
                if (!(unitPoint_0.Y > unitPoint_1.Y))
                {
                    if (!(unitPoint_0.Y < unitPoint_1.Y))
                    {
                        return 0.0;
                    }
                    return ConversionHelper.RadiansToDegrees(Math.PI / 2.0);
                }
                return ConversionHelper.RadiansToDegrees(4.71238898038469);
            }
            double num = unitPoint_1.X - unitPoint_0.X;
            double num2 = unitPoint_1.Y - unitPoint_0.Y;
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

        public static double FindDistanceToSegment(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            double num = unitPoint_2.X - unitPoint_1.X;
            double num2 = unitPoint_2.Y - unitPoint_1.Y;
            if (num == 0.0 && num2 == 0.0)
            {
                num = unitPoint_0.X - unitPoint_1.X;
                num2 = unitPoint_0.Y - unitPoint_1.Y;
                return Math.Sqrt(num * num + num2 * num2);
            }
            double num3 = ((unitPoint_0.X - unitPoint_1.X) * num + (unitPoint_0.Y - unitPoint_1.Y) * num2) / (num * num + num2 * num2);
            if (num3 < 0.0)
            {
                num = unitPoint_0.X - unitPoint_1.X;
                num2 = unitPoint_0.Y - unitPoint_1.Y;
            }
            else if (num3 > 1.0)
            {
                num = unitPoint_0.X - unitPoint_2.X;
                num2 = unitPoint_0.Y - unitPoint_2.Y;
            }
            else
            {
                num = unitPoint_0.X - (unitPoint_1.X + num3 * num);
                num2 = unitPoint_0.Y - (unitPoint_1.Y + num3 * num2);
            }
            return Math.Sqrt(num * num + num2 * num2);
        }

        public static UnitPoint LineMidpoint(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return LineMidpoint(unitPoint_0.X, unitPoint_0.Y, unitPoint_1.X, unitPoint_1.Y);
        }

        public static UnitPoint LineMidpoint(double double_0, double double_1, double double_2, double double_3)
        {
            return new UnitPoint((double_0 + double_2) / 2.0, (double_1 + double_3) / 2.0);
        }

        public static double LineAngleR(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0)
        {
            return LineAngleR(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, double_0);
        }

        public static double LineAngleR(double double_0, double double_1, double double_2, double double_3, double double_4)
        {
            if (double_0 == double_2)
            {
                if (!(double_1 > double_3))
                {
                    if (!(double_1 < double_3))
                    {
                        return 0.0;
                    }
                    return Math.PI / 2.0;
                }
                return 4.71238898038469;
            }
            double num = double_2 - double_0;
            double num2 = double_3 - double_1;
            double num3 = Math.Atan(num2 / num);
            if (num < 0.0)
            {
                num3 += Math.PI;
            }
            if (num > 0.0 && num2 < 0.0)
            {
                num3 += Math.PI * 2.0;
            }
            if (double_4 != 0.0)
            {
                double num4 = Math.Round(num3 / double_4);
                num3 = double_4 * num4;
            }
            return num3;
        }

        public static HitUtil.ResolveIntersectionStatus LinesIntersect(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, ref UnitPoint unitPoint_4, bool bool_0, bool bool_1, bool bool_2)
        {
            double x = unitPoint_0.X;
            double x2 = unitPoint_1.X;
            double x3 = unitPoint_2.X;
            double x4 = unitPoint_3.X;
            double y = unitPoint_0.Y;
            double y2 = unitPoint_1.Y;
            double y3 = unitPoint_2.Y;
            double y4 = unitPoint_3.Y;
            double num = (y4 - y3) * (x2 - x) - (x4 - x3) * (y2 - y);
            if (num == 0.0)
            {
                return HitUtil.ResolveIntersectionStatus.Parallel;
            }
            double num2 = (x4 - x3) * (y - y3) - (y4 - y3) * (x - x3);
            double num3 = (x2 - x) * (y - y3) - (y2 - y) * (x - x3);
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!bool_1 && (num4 < 0.0 || num4 > 1.0))
            {
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            if (!bool_2 && (num5 < 0.0 || num5 > 1.0))
            {
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            if (!bool_1 && !bool_2)
            {
                if (num4 >= 0.0 && num4 <= 1.0 && num5 >= 0.0 && num5 <= 1.0)
                {
                    if (bool_0)
                    {
                        unitPoint_4.X = x + num4 * (x2 - x);
                        unitPoint_4.Y = y + num4 * (y2 - y);
                    }
                    return HitUtil.ResolveIntersectionStatus.IsIntersecting;
                }
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            unitPoint_4.X = x + num4 * (x2 - x);
            unitPoint_4.Y = y + num4 * (y2 - y);
            return HitUtil.ResolveIntersectionStatus.IsIntersecting;
        }

        public static UnitPoint FindApparentIntersectPoint(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, bool bool_0, bool bool_1)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            if (!smethod_0(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, unitPoint_2.XWhole, unitPoint_2.YWhole, unitPoint_3.XWhole, unitPoint_3.YWhole, ref double_, ref double_2, bool_0: true, bool_0, bool_1))
            {
                return UnitPoint.Empty;
            }
            return new UnitPoint(double_, double_2);
        }

        private static bool smethod_0(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, ref double double_8, ref double double_9, bool bool_0, bool bool_1, bool bool_2)
        {
            double num = (double_7 - double_5) * (double_2 - double_0) - (double_6 - double_4) * (double_3 - double_1);
            if (num == 0.0)
            {
                return false;
            }
            double num2 = (double_6 - double_4) * (double_1 - double_5) - (double_7 - double_5) * (double_0 - double_4);
            double num3 = (double_2 - double_0) * (double_1 - double_5) - (double_3 - double_1) * (double_0 - double_4);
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
                        double_8 = double_0 + num4 * (double_2 - double_0);
                        double_9 = double_1 + num4 * (double_3 - double_1);
                    }
                    return true;
                }
                return false;
            }
            double_8 = double_0 + num4 * (double_2 - double_0);
            double_9 = double_1 + num4 * (double_3 - double_1);
            return true;
        }
    }
}
