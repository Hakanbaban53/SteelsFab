using System;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class ConversionHelper
    {
        public static double RadiansToDegrees(double double_0)
        {
            return double_0 * (180.0 / Math.PI);
        }

        public static double DegressToRadians(double double_0)
        {
            return double_0 * (Math.PI / 180.0);
        }

        public static double GetFactorForMeasurementUnitConversion(CommonEnums.eMeasurementUnit eMeasurementUnit_0)
        {
            if (eMeasurementUnit_0 == CommonEnums.eMeasurementUnit.MM)
            {
                return 0.03937;
            }
            return 25.4;
        }

        public static double CalculateBulge(bool bool_0, double double_0, double double_1)
        {
            double double_2 = bool_0 ? (double_0 - double_1) : (double_1 - double_0);
            double_2 = DegressToRadians(double_2);
            if (double_2 < 0.0)
            {
                double_2 += Math.PI * 2.0;
            }
            double num = Math.Tan(double_2 / 4.0);
            if (bool_0)
            {
                num = 0.0 - num;
            }
            return num;
        }
    }
}
