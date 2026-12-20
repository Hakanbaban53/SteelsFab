using System;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static partial class PointHelper
    {
        public static double Distance(double double0, double double1, double double2, double double3)
        {
            return Distance(double0, double1, double2, double3, bool0: true);
        }

        public static double Distance(ref double double0, ref double double1, ref UnitPoint unitPoint0)
        {
            return Distance(double0, double1, unitPoint0.XWhole, unitPoint0.YWhole, bool0: true);
        }

        public static double Distance(UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            return Distance(unitPoint0, unitPoint1, bool0: true);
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
            if (num == 0.0)
            {
                return num2;
            }
            return num2 == 0.0 ? num : Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(num2, 2.0));
        }

        public static double Distance(UnitPoint unitPoint0, UnitPoint unitPoint1, bool bool0)
        {
            return Distance(unitPoint0.XWhole, unitPoint0.YWhole, unitPoint1.XWhole, unitPoint1.YWhole, bool0);
        }
    }
}
