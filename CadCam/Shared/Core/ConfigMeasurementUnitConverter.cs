using System;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal class ConfigMeasurementUnitConverter
    {
        internal const double InchesPerMillimeter = 0.03937;

        [ProtoMember(1)]
        public CommonEnums.EMeasurementUnit CurrentMeasurementUnit;

        public static double InchToMm(double value)
        {
            return Math.Round(value / InchesPerMillimeter, 0);
        }

        public static double InchToMm(double value, int decimals)
        {
            return Math.Round(value / InchesPerMillimeter, decimals);
        }

        public static double MmToInch(double value)
        {
            return Math.Round(value * InchesPerMillimeter, 2);
        }

        public static double MmToInch(double value, int decimals)
        {
            return Math.Round(value * InchesPerMillimeter, decimals);
        }

        public double GetConvertedValue(double value)
        {
            return CurrentMeasurementUnit switch
            {
                CommonEnums.EMeasurementUnit.MM => InchToMm(value),
                CommonEnums.EMeasurementUnit.INCH => MmToInch(value),
                _ => value,
            };
        }

        public double GetConvertedValue(double value, int mmDecimals, int inchDecimals)
        {
            return CurrentMeasurementUnit switch
            {
                CommonEnums.EMeasurementUnit.MM => InchToMm(value, mmDecimals),
                CommonEnums.EMeasurementUnit.INCH => MmToInch(value, inchDecimals),
                _ => value,
            };
        }
    }
}
