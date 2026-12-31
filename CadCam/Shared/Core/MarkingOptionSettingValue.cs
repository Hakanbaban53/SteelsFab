using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class MarkingOptionSettingValue
    {
        public double MarkDrillingPoint { get; set; }

        public double PierceDrillingPoint { get; set; }

        public double MarkCirclePoint { get; set; }

        public double MarkCenterCross { get; set; }

        internal void ConvertUnits(ConfigMeasurementUnitConverter configMeasurementUnitConverter)
        {
            MarkDrillingPoint = configMeasurementUnitConverter.GetConvertedValue(MarkDrillingPoint);
            PierceDrillingPoint = configMeasurementUnitConverter.GetConvertedValue(PierceDrillingPoint);
            MarkCirclePoint = configMeasurementUnitConverter.GetConvertedValue(MarkCirclePoint);
            MarkCenterCross = configMeasurementUnitConverter.GetConvertedValue(MarkCenterCross);
        }

        public static MarkingOptionSettingValue GetDefaultSettingValue(ConfigMeasurementUnitConverter configMeasurementUnitConverter)
        {
            ArgumentNullException.ThrowIfNull(configMeasurementUnitConverter);
            MarkingOptionSettingValue markingOptionSettingValue = new()
            {
                MarkDrillingPoint = (configMeasurementUnitConverter.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 30.0 : configMeasurementUnitConverter.GetConvertedValue(30.0),
                PierceDrillingPoint = (configMeasurementUnitConverter.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter.GetConvertedValue(20.0),
                MarkCirclePoint = (configMeasurementUnitConverter.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter.GetConvertedValue(20.0),
                MarkCenterCross = (configMeasurementUnitConverter.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter.GetConvertedValue(20.0)
            };
            return markingOptionSettingValue;
        }
    }
}
