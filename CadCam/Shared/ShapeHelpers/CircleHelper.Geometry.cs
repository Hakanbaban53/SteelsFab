using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static partial class CircleHelper
    {
        public static UnitPoint PointOnCircle(UnitPoint unitPoint0, double double0, double double1)
        {
            return PointOnCircle(unitPoint0.XWhole, unitPoint0.YWhole, double0, double1);
        }

        public static UnitPoint PointOnCircle(double double0, double double1, double double2, double double3)
        {
            double double_4 = double1 + (Math.Sin(double3) * double2);
            double double_5 = double0 + (Math.Cos(double3) * double2);
            return new UnitPoint(double_5, double_4);
        }

        public static UnitPoint PointOnCircle(UnitPoint unitPoint0, double double0, double double1, bool bool0)
        {
            if (bool0)
            {
                double1 = ConversionHelper.DegressToRadians(double1);
            }
            return PointOnCircle(unitPoint0, double0, double1);
        }

        public static int CircleCirlceIntersection(double double0, double double1, double double2, double double3, double double4, double double5, ref double double6, ref double double7, ref double double8, ref double double9)
        {
            double num = double3 - double0;
            double num2 = double4 - double1;
            double num3 = Math.Sqrt(Math.Pow(num2, 2.0) + Math.Pow(num, 2.0));
            if (num3 > double2 + double5)
            {
                return 0;
            }
            if (num3 < Math.Abs(double2 - double5))
            {
                return 0;
            }
            double num4 = ((double2 * double2) - (double5 * double5) + (num3 * num3)) / (2.0 * num3);
            double num5 = double0 + (num * num4 / num3);
            double num6 = double1 + (num2 * num4 / num3);
            double num7 = Math.Sqrt(Math.Pow(double2, 2.0) - Math.Pow(num4, 2.0));
            double num8 = (0.0 - num2) * (num7 / num3);
            double num9 = num * (num7 / num3);
            double6 = num5 + num8;
            double8 = num5 - num8;
            double7 = num6 + num9;
            double9 = num6 - num9;
            return 1;
        }
    }
}
