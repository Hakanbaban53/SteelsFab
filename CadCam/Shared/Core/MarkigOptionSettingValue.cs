using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class MarkigOptionSettingValue
    {
        [ProtoMember(1)]
        public double MarkDrillingPoint { get; set; }

        [ProtoMember(2)]
        public double PierceDrillingPoint { get; set; }

        [ProtoMember(3)]
        public double MarkCirclePoint { get; set; }

        [ProtoMember(4)]
        public double MarkCenterCross { get; set; }

        internal void Method_0(ConfigMeasurementUnitConverter configMeasurementUnitConverter_0)
        {
            MarkDrillingPoint = configMeasurementUnitConverter_0.GetConvertedValue(MarkDrillingPoint);
            PierceDrillingPoint = configMeasurementUnitConverter_0.GetConvertedValue(PierceDrillingPoint);
            MarkCirclePoint = configMeasurementUnitConverter_0.GetConvertedValue(MarkCirclePoint);
            MarkCenterCross = configMeasurementUnitConverter_0.GetConvertedValue(MarkCenterCross);
        }

        public static MarkigOptionSettingValue GetDefaultSettingValue(ConfigMeasurementUnitConverter configMeasurementUnitConverter0)
        {
            ArgumentNullException.ThrowIfNull(configMeasurementUnitConverter0);
            MarkigOptionSettingValue markigOptionSettingValue = new()
            {
                MarkDrillingPoint = (configMeasurementUnitConverter0.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 30.0 : configMeasurementUnitConverter0.GetConvertedValue(30.0),
                PierceDrillingPoint = (configMeasurementUnitConverter0.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter0.GetConvertedValue(20.0),
                MarkCirclePoint = (configMeasurementUnitConverter0.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter0.GetConvertedValue(20.0),
                MarkCenterCross = (configMeasurementUnitConverter0.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter0.GetConvertedValue(20.0)
            };
            return markigOptionSettingValue;
        }
    }
}
