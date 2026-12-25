using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class HitUtil
    {
        public enum ResolveIntersectionStatus
        {
            NonIntersecting,
            IsIntersecting,
            Parallel,
            Shape1InsideShape2,
            Shape2InsideShape1,
            ShapeClosed,
            Overlaps
        }

        public static UnitPoint LineEndpointFloating(UnitPoint start, double angle, double length, bool roundToWhole)
        {
            return LineEndpointFloating(start.XWhole, start.YWhole, angle, length, roundToWhole);
        }

        public static UnitPoint LineEndpointFloating(double x, double y, double angle, double length, bool roundToWhole)
        {
            if (roundToWhole)
            {
                double wholeDx = Math.Round(Math.Cos(angle) * length);
                double wholeDy = Math.Round(Math.Sin(angle) * length);
                return new UnitPoint(x + wholeDx, y + wholeDy);
            }
            double dx = Math.Round(Math.Cos(angle) * length, 4);
            double dy = Math.Round(Math.Sin(angle) * length, 4);
            return new UnitPoint(x + dx, y + dy);
        }

        public static CommonEnums.ERotationDirection GetDirection(UnitPoint[] polygon)
        {
            double doubledArea = 0.0;
            ArgumentNullException.ThrowIfNull(polygon);
            int count = polygon.Length;
            for (int i = 0; i < count; i++)
            {
                double x = polygon[i].X;
                double y = polygon[i].Y;
                int next = (i + 1) % count;
                double x2 = polygon[next].X;
                double y2 = polygon[next].Y;
                doubledArea += (x * y2) - (y * x2);
            }
            return !(doubledArea < 0.0) ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }
    }
}
