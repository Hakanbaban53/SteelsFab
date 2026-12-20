using System;

namespace SteelsCAM.CadCam
{
    public partial class HitUtil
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

        public static UnitPoint LineEndpointFloating(UnitPoint unitPoint_0, double double_0, double double_1, bool bool_0)
        {
            return LineEndpointFloating(unitPoint_0.XWhole, unitPoint_0.YWhole, double_0, double_1, bool_0);
        }

        public static UnitPoint LineEndpointFloating(double double_0, double double_1, double double_2, double double_3, bool bool_0)
        {
            if (bool_0)
            {
                double num = Math.Round(Math.Cos(double_2) * double_3);
                double num2 = Math.Round(Math.Sin(double_2) * double_3);
                return new UnitPoint(double_0 + num, double_1 + num2);
            }
            double num3 = Math.Round(Math.Cos(double_2) * double_3, 4);
            double num4 = Math.Round(Math.Sin(double_2) * double_3, 4);
            return new UnitPoint(double_0 + num3, double_1 + num4);
        }

        public static CommonEnums.eRotationDirection GetDirection(UnitPoint[] unitPoint_0)
        {
            double num = 0.0;
            int num2 = unitPoint_0.Length;
            for (int i = 0; i < num2; i++)
            {
                double x = unitPoint_0[i].X;
                double y = unitPoint_0[i].Y;
                int num3 = (i + 1) % num2;
                double x2 = unitPoint_0[num3].X;
                double y2 = unitPoint_0[num3].Y;
                num += x * y2 - y * x2;
            }
            if (!(num < 0.0))
            {
                return CommonEnums.eRotationDirection.CCW;
            }
            return CommonEnums.eRotationDirection.CW;
        }
    }
}
