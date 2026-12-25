using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static partial class PointHelper
    {
        public static double Distance(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole)
        {
            return Distance(firstXWhole, firstYWhole, secondXWhole, secondYWhole, bool0: true);
        }

        public static double Distance(ref double firstXWhole, ref double firstYWhole, ref UnitPoint unitPoint)
        {
            return Distance(firstXWhole, firstYWhole, unitPoint.XWhole, unitPoint.YWhole, bool0: true);
        }

        public static double Distance(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return Distance(firstUnitPoint, secondUnitPoint, bool0: true);
        }

        public static double Distance(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, bool bool0)
        {
            double num = firstXWhole - secondXWhole;
            double num2 = firstYWhole - secondYWhole;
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
