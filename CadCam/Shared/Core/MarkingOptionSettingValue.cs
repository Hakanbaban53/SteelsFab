using System;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal class MarkingOptionSettingValue
    {
        [ProtoMember(1)]
        public double MarkDrillingPoint { get; set; }

        [ProtoMember(2)]
        public double PierceDrillingPoint { get; set; }

        [ProtoMember(3)]
        public double MarkCirclePoint { get; set; }

        [ProtoMember(4)]
        public double MarkCenterCross { get; set; }

        internal void ConvertUnits(ConfigMeasurementUnitConverter configMeasurementUnitConverter)
        {
            MarkDrillingPoint = configMeasurementUnitConverter.GetConvertedValue(MarkDrillingPoint);
            PierceDrillingPoint = configMeasurementUnitConverter.GetConvertedValue(PierceDrillingPoint);
            MarkCirclePoint = configMeasurementUnitConverter.GetConvertedValue(MarkCirclePoint);
            MarkCenterCross = configMeasurementUnitConverter.GetConvertedValue(MarkCenterCross);
        }

        public static MarkingOptionSettingValue GetDefaultSettingValue(ConfigMeasurementUnitConverter configMeasurementUnitConverter0)
        {
            ArgumentNullException.ThrowIfNull(configMeasurementUnitConverter0);
            MarkingOptionSettingValue markingOptionSettingValue = new()
            {
                MarkDrillingPoint = (configMeasurementUnitConverter0.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 30.0 : configMeasurementUnitConverter0.GetConvertedValue(30.0),
                PierceDrillingPoint = (configMeasurementUnitConverter0.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter0.GetConvertedValue(20.0),
                MarkCirclePoint = (configMeasurementUnitConverter0.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter0.GetConvertedValue(20.0),
                MarkCenterCross = (configMeasurementUnitConverter0.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter0.GetConvertedValue(20.0)
            };
            return markingOptionSettingValue;
        }
    }
}
