using System;

namespace SteelsCAM.CadCam
{
    public class IntersectionDetectionHelper
    {
        public enum IntersectionResult
        {
            NoIntersection,
            Intersection,
            IsInside,
            Parallel
        }

        public static IntersectionResult CheckIntersection(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, double double_1)
        {
            double num = unitPoint_1.XWhole - unitPoint_0.XWhole;
            double num2 = unitPoint_1.YWhole - unitPoint_0.YWhole;
            double double_2 = Math.Sqrt(num2 * num2 + num * num);
            if (double_2.GreaterThanInP4(double_0 + double_1))
            {
                return IntersectionResult.NoIntersection;
            }
            if (!double_2.LessThanInP4(Math.Abs(double_0 - double_1)))
            {
                return IntersectionResult.Intersection;
            }
            return IntersectionResult.IsInside;
        }
    }
}
