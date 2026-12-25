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

        public static UnitPoint LineEndpointFloating(UnitPoint unitPoint0, double double0, double double1, bool bool0)
        {
            return LineEndpointFloating(unitPoint0.XWhole, unitPoint0.YWhole, double0, double1, bool0);
        }

        public static UnitPoint LineEndpointFloating(double double0, double double1, double double2, double double3, bool bool0)
        {
            if (bool0)
            {
                double num = Math.Round(Math.Cos(double2) * double3);
                double num2 = Math.Round(Math.Sin(double2) * double3);
                return new UnitPoint(double0 + num, double1 + num2);
            }
            double num3 = Math.Round(Math.Cos(double2) * double3, 4);
            double num4 = Math.Round(Math.Sin(double2) * double3, 4);
            return new UnitPoint(double0 + num3, double1 + num4);
        }

        public static CommonEnums.ERotationDirection GetDirection(UnitPoint[] unitPoint0)
        {
            double num = 0.0;
            ArgumentNullException.ThrowIfNull(unitPoint0);
            int num2 = unitPoint0.Length;
            for (int i = 0; i < num2; i++)
            {
                double x = unitPoint0[i].X;
                double y = unitPoint0[i].Y;
                int num3 = (i + 1) % num2;
                double x2 = unitPoint0[num3].X;
                double y2 = unitPoint0[num3].Y;
                num += (x * y2) - (y * x2);
            }
            return !(num < 0.0) ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }
    }
}
