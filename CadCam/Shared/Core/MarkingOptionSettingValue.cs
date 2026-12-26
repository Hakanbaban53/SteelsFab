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
