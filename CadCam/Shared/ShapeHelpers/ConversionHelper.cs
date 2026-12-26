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
            double value6 = bool0 ? (startAngle - endAngle) : (endAngle - startAngle);
            value6 = DegressToRadians(value6);
            if (value6 < 0.0)
            {
                value6 += Math.PI * 2.0;
            }
            double num = Math.Tan(value6 / 4.0);
            if (bool0)
            {
                num = 0.0 - num;
            }
            return num;
        }
    }
}
