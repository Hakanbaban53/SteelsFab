using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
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

        public static double GetFactorForMeasurementUnitConversion(CommonEnums.EMeasurementUnit eMeasurementUnit0)
        {
            return eMeasurementUnit0 == CommonEnums.EMeasurementUnit.MM ? 0.03937 : 25.4;
        }

        public static double CalculateBulge(bool bool0, double startAngle, double endAngle)
        {
            double double_2 = bool0 ? (startAngle - endAngle) : (endAngle - startAngle);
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
