using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static partial class CircleHelper
    {
        public static UnitPoint PointOnCircle(UnitPoint unitPoint, double double0, double double1)
        {
            return PointOnCircle(unitPoint.XWhole, unitPoint.YWhole, double0, double1);
        }

        public static UnitPoint PointOnCircle(double xWhole, double yWhole, double double2, double double3)
        {
            double double_4 = yWhole + (Math.Sin(double3) * double2);
            double double_5 = xWhole + (Math.Cos(double3) * double2);
            return new UnitPoint(double_5, double_4);
        }

        public static UnitPoint PointOnCircle(UnitPoint unitPoint, double double0, double double1, bool bool0)
        {
            if (bool0)
            {
                double1 = ConversionHelper.DegressToRadians(double1);
            }
            return PointOnCircle(unitPoint, double0, double1);
        }

        public static int CircleCirlceIntersection(double double0, double double1, double firstRadius, double double3, double double4, double secondRadius, ref double double6, ref double double7, ref double double8, ref double double9)
        {
            double num = double3 - double0;
            double num2 = double4 - double1;
            double num3 = Math.Sqrt(Math.Pow(num2, 2.0) + Math.Pow(num, 2.0));
            if (num3 > firstRadius + secondRadius)
            {
                return 0;
            }
            if (num3 < Math.Abs(firstRadius - secondRadius))
            {
                return 0;
            }
            double num4 = ((firstRadius * firstRadius) - (secondRadius * secondRadius) + (num3 * num3)) / (2.0 * num3);
            double num5 = double0 + (num * num4 / num3);
            double num6 = double1 + (num2 * num4 / num3);
            double num7 = Math.Sqrt(Math.Pow(firstRadius, 2.0) - Math.Pow(num4, 2.0));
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
