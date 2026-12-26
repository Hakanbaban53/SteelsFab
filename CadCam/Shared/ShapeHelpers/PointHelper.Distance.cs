using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static partial class PointHelper
    {
        public static double Distance(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole)
        {
            return Distance(firstXWhole, firstYWhole, secondXWhole, secondYWhole, isRounded: true);
        }

        public static double Distance(ref double firstXWhole, ref double firstYWhole, ref UnitPoint unitPoint)
        {
            return Distance(firstXWhole, firstYWhole, unitPoint.XWhole, unitPoint.YWhole, isRounded: true);
        }

        public static double Distance(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return Distance(firstUnitPoint, secondUnitPoint, isRounded: true);
        }

        public static double Distance(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, bool isRounded)
        {
            double num = firstXWhole - secondXWhole;
            double deltaY = firstYWhole - secondYWhole;
            if (isRounded)
            {
                num = Math.Abs(num);
                deltaY = Math.Abs(deltaY);
            }
            return num == 0.0 ? deltaY : deltaY == 0.0 ? num : Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(deltaY, 2.0));
        }

        public static double Distance(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool isRounded)
        {
            return Distance(firstUnitPoint.XWhole, firstUnitPoint.YWhole, secondUnitPoint.XWhole, secondUnitPoint.YWhole, isRounded);
        }
    }
}
