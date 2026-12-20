using System;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public partial class PointHelper
    {
        public static double Distance(double double_0, double double_1, double double_2, double double_3)
        {
            return Distance(double_0, double_1, double_2, double_3, bool_0: true);
        }

        public static double Distance(ref double double_0, ref double double_1, ref UnitPoint unitPoint_0)
        {
            return Distance(double_0, double_1, unitPoint_0.XWhole, unitPoint_0.YWhole, bool_0: true);
        }

        public static double Distance(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return Distance(unitPoint_0, unitPoint_1, bool_0: true);
        }

        public static double Distance(double double_0, double double_1, double double_2, double double_3, bool bool_0)
        {
            double num = double_0 - double_2;
            double num2 = double_1 - double_3;
            if (bool_0)
            {
                num = Math.Abs(num);
                num2 = Math.Abs(num2);
            }
            if (num == 0.0)
            {
                return num2;
            }
            if (num2 == 0.0)
            {
                return num;
            }
            return Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(num2, 2.0));
        }

        public static double Distance(UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
        {
            return Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, bool_0);
        }
    }
}
