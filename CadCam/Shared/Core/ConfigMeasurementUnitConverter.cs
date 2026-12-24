using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class ConfigMeasurementUnitConverter
    {
        internal const double InchesPerMillimeter = 0.03937;

        [ProtoMember(1)]
        public CommonEnums.EMeasurementUnit CurrentMeasurementUnit;

        public static double InchToMm(double double0)
        {
            return Math.Round(double0 / InchesPerMillimeter, 0);
        }

        public static double InchToMm(double double0, int int0)
        {
            return Math.Round(double0 / InchesPerMillimeter, int0);
        }

        public static double MmToInch(double double0)
        {
            return Math.Round(double0 * InchesPerMillimeter, 2);
        }

        public static double MmToInch(double double0, int int0)
        {
            return Math.Round(double0 * InchesPerMillimeter, int0);
        }

        public double GetConvertedValue(double double0)
        {
            return CurrentMeasurementUnit switch
            {
                CommonEnums.EMeasurementUnit.MM => InchToMm(double0),
                CommonEnums.EMeasurementUnit.INCH => MmToInch(double0),
                _ => double0,
            };
        }

        public double GetConvertedValue(double double0, int int0, int int1)
        {
            return CurrentMeasurementUnit switch
            {
                CommonEnums.EMeasurementUnit.MM => InchToMm(double0, int0),
                CommonEnums.EMeasurementUnit.INCH => MmToInch(double0, int1),
                _ => double0,
            };
        }
    }
}
