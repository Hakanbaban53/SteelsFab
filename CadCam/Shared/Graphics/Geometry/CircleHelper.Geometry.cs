using System;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public partial class CircleHelper
    {
        public static UnitPoint PointOnCircle(UnitPoint unitPoint_0, double double_0, double double_1)
        {
            return PointOnCircle(unitPoint_0.XWhole, unitPoint_0.YWhole, double_0, double_1);
        }

        public static UnitPoint PointOnCircle(double double_0, double double_1, double double_2, double double_3)
        {
            double double_4 = double_1 + Math.Sin(double_3) * double_2;
            double double_5 = double_0 + Math.Cos(double_3) * double_2;
            return new UnitPoint(double_5, double_4);
        }

        public static UnitPoint PointOnCircle(UnitPoint unitPoint_0, double double_0, double double_1, bool bool_0)
        {
            if (bool_0)
            {
                double_1 = ConversionHelper.DegressToRadians(double_1);
            }
            return PointOnCircle(unitPoint_0, double_0, double_1);
        }

        public static int CircleCirlceIntersection(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, ref double double_6, ref double double_7, ref double double_8, ref double double_9)
        {
            double num = double_3 - double_0;
            double num2 = double_4 - double_1;
            double num3 = Math.Sqrt(Math.Pow(num2, 2.0) + Math.Pow(num, 2.0));
            if (num3 > double_2 + double_5)
            {
                return 0;
            }
            if (num3 < Math.Abs(double_2 - double_5))
            {
                return 0;
            }
            double num4 = (double_2 * double_2 - double_5 * double_5 + num3 * num3) / (2.0 * num3);
            double num5 = double_0 + num * num4 / num3;
            double num6 = double_1 + num2 * num4 / num3;
            double num7 = Math.Sqrt(Math.Pow(double_2, 2.0) - Math.Pow(num4, 2.0));
            double num8 = (0.0 - num2) * (num7 / num3);
            double num9 = num * (num7 / num3);
            double_6 = num5 + num8;
            double_8 = num5 - num8;
            double_7 = num6 + num9;
            double_9 = num6 - num9;
            return 1;
        }
    }
}
