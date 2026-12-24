using SteelsCAM.CadCam.Shared.Core;
using System;

namespace SteelsCAM.CadCam.Shared.ShapeHelpers
{
    internal static class ConversionHelper
    {
        public static double RadiansToDegrees(double double0)
        {
            return double0 * (180.0 / Math.PI);
        }

        public static double DegressToRadians(double double0)
        {
            return double0 * (Math.PI / 180.0);
        }

        public static double GetFactorForMeasurementUnitConversion(CommonEnums.eMeasurementUnit eMeasurementUnit0)
        {
            return eMeasurementUnit0 == CommonEnums.eMeasurementUnit.MM ? 0.03937 : 25.4;
        }

        public static double CalculateBulge(bool bool0, double double0, double double1)
        {
            double double_2 = bool0 ? (double0 - double1) : (double1 - double0);
            double_2 = DegressToRadians(double_2);
            if (double_2 < 0.0)
            {
                double_2 += Math.PI * 2.0;
            }
            double num = Math.Tan(double_2 / 4.0);
            if (bool0)
            {
                num = 0.0 - num;
            }
            return num;
        }
    }
}
