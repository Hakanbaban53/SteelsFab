using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class ConfigMeasurementUnitConverter
    {
        internal const double InchesPerMillimeter = 0.03937;

        [ProtoMember(1)]
        public CommonEnums.eMeasurementUnit CurrentMeasurementUnit;

        public static double InchToMm(double double_0)
        {
            return Math.Round(double_0 / InchesPerMillimeter, 0);
        }

        public static double InchToMm(double double_0, int int_0)
        {
            return Math.Round(double_0 / InchesPerMillimeter, int_0);
        }

        public static double MmToInch(double double_0)
        {
            return Math.Round(double_0 * InchesPerMillimeter, 2);
        }

        public static double MmToInch(double double_0, int int_0)
        {
            return Math.Round(double_0 * InchesPerMillimeter, int_0);
        }

        public double GetConvertedValue(double double_0)
        {
            return CurrentMeasurementUnit switch
            {
                CommonEnums.eMeasurementUnit.MM => InchToMm(double_0),
                CommonEnums.eMeasurementUnit.INCH => MmToInch(double_0),
                _ => double_0,
            };
        }

        public double GetConvertedValue(double double_0, int int_0, int int_1)
        {
            return CurrentMeasurementUnit switch
            {
                CommonEnums.eMeasurementUnit.MM => InchToMm(double_0, int_0),
                CommonEnums.eMeasurementUnit.INCH => MmToInch(double_0, int_1),
                _ => double_0,
            };
        }
    }
}
