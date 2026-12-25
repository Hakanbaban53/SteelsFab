using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static partial class PointHelper
    {
        public static double Distance(double double0, double double1, double double2, double double3)
        {
            return Distance(double0, double1, double2, double3, bool0: true);
        }

        public static double Distance(ref double double0, ref double double1, ref UnitPoint unitPoint)
        {
            return Distance(double0, double1, unitPoint.XWhole, unitPoint.YWhole, bool0: true);
        }

        public static double Distance(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return Distance(firstUnitPoint, secondUnitPoint, bool0: true);
        }

        public static double Distance(double double0, double double1, double double2, double double3, bool bool0)
        {
            double num = double0 - double2;
            double num2 = double1 - double3;
            if (bool0)
            {
                num = Math.Abs(num);
                num2 = Math.Abs(num2);
            }
            return num == 0.0 ? num2 : num2 == 0.0 ? num : Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(num2, 2.0));
        }

        public static double Distance(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool bool0)
        {
            return Distance(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, bool0);
        }
    }
}
