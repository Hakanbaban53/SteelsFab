using System;

namespace SteelsCAM.CadCam
{
    public static class IntersectionDetectionHelper
    {
        public enum IntersectionResult
        {
            NoIntersection,
            Intersection,
            IsInside,
            Parallel
        }

        public static IntersectionResult CheckIntersection(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1, double double1)
        {
            double num = unitPoint1.XWhole - unitPoint0.XWhole;
            double num2 = unitPoint1.YWhole - unitPoint0.YWhole;
            double double_2 = Math.Sqrt(num2 * num2 + num * num);
            if (double_2.GreaterThanInP4(double0 + double1))
            {
                return IntersectionResult.NoIntersection;
            }
            return !double_2.LessThanInP4(Math.Abs(double0 - double1)) ? IntersectionResult.Intersection : IntersectionResult.IsInside;
        }
    }
}
