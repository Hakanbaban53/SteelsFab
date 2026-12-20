using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class MarkigOptionSettingValue
    {
        [ProtoMember(1)]
        public double MarkDrillingPoint { get; set; }

        [ProtoMember(2)]
        public double PierceDrillingPoint { get; set; }

        [ProtoMember(3)]
        public double MarkCirclePoint { get; set; }

        [ProtoMember(4)]
        public double MarkCenterCross { get; set; }

        internal void method_0(ConfigMeasurementUnitConverter configMeasurementUnitConverter_0)
        {
            MarkDrillingPoint = configMeasurementUnitConverter_0.GetConvertedValue(MarkDrillingPoint);
            PierceDrillingPoint = configMeasurementUnitConverter_0.GetConvertedValue(PierceDrillingPoint);
            MarkCirclePoint = configMeasurementUnitConverter_0.GetConvertedValue(MarkCirclePoint);
            MarkCenterCross = configMeasurementUnitConverter_0.GetConvertedValue(MarkCenterCross);
        }

        public MarkigOptionSettingValue GetDefaultSettingValue(ConfigMeasurementUnitConverter configMeasurementUnitConverter_0)
        {
            MarkigOptionSettingValue markigOptionSettingValue = new();
            markigOptionSettingValue.MarkDrillingPoint = (configMeasurementUnitConverter_0.CurrentMeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 30.0 : configMeasurementUnitConverter_0.GetConvertedValue(30.0);
            markigOptionSettingValue.PierceDrillingPoint = (configMeasurementUnitConverter_0.CurrentMeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter_0.GetConvertedValue(20.0);
            markigOptionSettingValue.MarkCirclePoint = (configMeasurementUnitConverter_0.CurrentMeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter_0.GetConvertedValue(20.0);
            markigOptionSettingValue.MarkCenterCross = (configMeasurementUnitConverter_0.CurrentMeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 20.0 : configMeasurementUnitConverter_0.GetConvertedValue(20.0);
            return markigOptionSettingValue;
        }
    }
}
