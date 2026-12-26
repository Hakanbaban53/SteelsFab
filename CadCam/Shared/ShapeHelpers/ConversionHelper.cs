using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class ConversionHelper
    {
        public static double RadiansToDegrees(double radians)
        {
            return radians * (180.0 / Math.PI);
        }

        public static double DegressToRadians(double degrees)
        {
            return degrees * (Math.PI / 180.0);
        }

        public static double GetFactorForMeasurementUnitConversion(CommonEnums.EMeasurementUnit eMeasurementUnit0)
        {
            return eMeasurementUnit0 == CommonEnums.EMeasurementUnit.MM ? 0.03937 : 25.4;
        }

        public static double CalculateBulge(bool isClockwise, double startAngle, double endAngle)
        {
            double includedAngle = isClockwise ? (startAngle - endAngle) : (endAngle - startAngle);
            includedAngle = DegressToRadians(includedAngle);
            if (includedAngle < 0.0)
            {
                includedAngle += Math.PI * 2.0;
            }
            double num = Math.Tan(includedAngle / 4.0);
            if (isClockwise)
            {
                num = 0.0 - num;
            }
            return num;
        }
    }
}
