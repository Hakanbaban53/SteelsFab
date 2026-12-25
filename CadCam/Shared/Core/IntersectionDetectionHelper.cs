using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class IntersectionDetectionHelper
    {
        public enum IntersectionResult
        {
            NoIntersection,
            Intersection,
            IsInside,
            Parallel
        }

        public static IntersectionResult CheckIntersection(UnitPoint firstCenter, double firstRadius, UnitPoint secondCenter, double secondRadius)
        {
            double dx = secondCenter.XWhole - firstCenter.XWhole;
            double dy = secondCenter.YWhole - firstCenter.YWhole;
            double distance = Math.Sqrt((dy * dy) + (dx * dx));
            return distance.GreaterThanInP4(firstRadius + secondRadius)
                ? IntersectionResult.NoIntersection
                : !distance.LessThanInP4(Math.Abs(firstRadius - secondRadius)) ? IntersectionResult.Intersection : IntersectionResult.IsInside;
        }
    }
}
