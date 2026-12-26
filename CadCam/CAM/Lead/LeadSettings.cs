using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Model;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class LeadSettings
    {
        [ProtoMember(18)]
        public bool IsOuterLeadInAsArcSelected { get; set; }

        [ProtoMember(19)]
        public bool IsOuterLeadOutAsArcSelected { get; set; }

        [ProtoMember(20)]
        public bool IsInnerLeadInAsArcSelected { get; set; }

        [ProtoMember(21)]
        public bool IsInnerLeadOutAsArcSelected { get; set; }

        [field: ProtoMember(1)]
        [LegacyName("mOuterLeadInLength")]
        public double OuterLeadInLength { get; set; } = 3.0;

        [field: ProtoMember(2)]
        [LegacyName("mOuterLeadInAngle")]
        public double OuterLeadInAngle { get; set; } = 45.0;

        [field: ProtoMember(3)]
        [LegacyName("mOuterLeadOutLength")]
        public double OuterLeadOutLength { get; set; } = 3.0;

        [field: ProtoMember(4)]
        [LegacyName("mOuterLeadOutAngle")]
        public double OuterLeadOutAngle { get; set; } = 45.0;

        [field: ProtoMember(5)]
        [LegacyName("mInnerLeadInAngle")]
        public double InnerLeadInAngle { get; set; } = 45.0;

        [field: ProtoMember(6)]
        [LegacyName("mInnerLeadInLength")]
        public double InnerLeadInLength { get; set; } = 3.0;

        [field: ProtoMember(7)]
        [LegacyName("mInnerLeadOutAngle")]
        public double InnerLeadOutAngle { get; set; } = 45.0;

        [field: ProtoMember(8)]
        [LegacyName("mInnerLeadOutLength")]
        public double InnerLeadOutLength { get; set; } = 3.0;

        [field: ProtoMember(9)]
        [LegacyName("mOuterLeadInArcLength")]
        public double OuterLeadInArcLength { get; set; } = 3.0;

        [field: ProtoMember(10)]
        [LegacyName("mOuterLeadInArcRadius")]
        public double OuterLeadInArcRadius { get; set; } = 3.0;

        [field: ProtoMember(11)]
        [LegacyName("mOuterLeadOutArcLength")]
        public double OuterLeadOutArcLength { get; set; } = 3.0;

        [field: ProtoMember(12)]
        [LegacyName("mOuterLeadOutArcRadius")]
        public double OuterLeadOutArcRadius { get; set; } = 3.0;

        [field: ProtoMember(13)]
        [LegacyName("mInnerLeadInArcRadius")]
        public double InnerLeadInArcRadius { get; set; } = 3.0;

        [field: ProtoMember(14)]
        [LegacyName("mInnerLeadInArcLength")]
        public double InnerLeadInArcLength { get; set; } = 3.0;

        [field: ProtoMember(15)]
        [LegacyName("mInnerLeadOutArcRadius")]
        public double InnerLeadOutArcRadius { get; set; } = 3.0;

        [field: ProtoMember(16)]
        [LegacyName("mInnerLeadOutArcLength")]
        public double InnerLeadOutArcLength { get; set; } = 3.0;

        [field: ProtoMember(17)]
        [LegacyName("menmDefaultDirection")]
        public CommonEnums.ERotationDirection DefaultDirectionEnum { get; set; } = CommonEnums.ERotationDirection.CW;

        public void InitializeSettingsFromDB(int materialThicknessId, bool useFormulas, bool isLaser)
        {
            if (!useFormulas)
            {
                MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider = MaterialLeadSettingsDataProvider.Instance;
                MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingRow = materialLeadSettingsDataProvider.GetMaterialLeadSettingRow(materialThicknessId);
                if (materialLeadSettingRow != null)
                {
                    if (materialLeadSettingRow.IsCalculatedUsingFormulas)
                    {
                        OuterLeadInAngle = materialLeadSettingRow.OuterLeadInLineAngle;
                        OuterLeadInLength = materialLeadSettingRow.OuterLeadInLineLength;
                        OuterLeadInArcRadius = materialLeadSettingRow.OuterLeadInArcRadius;
                        OuterLeadInArcLength = materialLeadSettingRow.OuterLeadInArcLength;
                        OuterLeadOutAngle = materialLeadSettingRow.OuterLeadOutLineAngle;
                        OuterLeadOutLength = materialLeadSettingRow.OuterLeadOutLineLength;
                        OuterLeadOutArcRadius = materialLeadSettingRow.OuterLeadOutArcRadius;
                        OuterLeadOutArcLength = materialLeadSettingRow.OuterLeadOutArcLength;
                        InnerLeadInAngle = materialLeadSettingRow.InnerLeadInLineAngle;
                        InnerLeadInLength = materialLeadSettingRow.InnerLeadInLineLength;
                        InnerLeadInArcRadius = materialLeadSettingRow.InnerLeadInArcRadius;
                        InnerLeadInArcLength = materialLeadSettingRow.InnerLeadInArcLength;
                        InnerLeadOutAngle = materialLeadSettingRow.InnerLeadOutLineAngle;
                        InnerLeadOutLength = materialLeadSettingRow.InnerLeadOutLineLength;
                        InnerLeadOutArcRadius = materialLeadSettingRow.InnerLeadOutArcRadius;
                        InnerLeadOutArcLength = materialLeadSettingRow.InnerLeadOutArcLength;
                    }
                    else
                    {
                        ApplyFormulaValues(materialThicknessId, isLaser);
                    }
                }
                return;
            }
            MaterialAlternativeLeadSettingsDataProvider materialAlternativeLeadSettingsDataProvider = MaterialAlternativeLeadSettingsDataProvider.Instance;
            MaterialDataSet.MaterialAlternativeLeadSettingsRow otherMaterialLeadSettingRow = materialAlternativeLeadSettingsDataProvider.GetMaterialLeadSettingRow(materialThicknessId);
            if (otherMaterialLeadSettingRow != null)
            {
                if (otherMaterialLeadSettingRow.IsCalculatedUsingFormulas)
                {
                    OuterLeadInAngle = otherMaterialLeadSettingRow.OuterLeadInLineAngle;
                    OuterLeadInLength = otherMaterialLeadSettingRow.OuterLeadInLineLength;
                    OuterLeadInArcRadius = otherMaterialLeadSettingRow.OuterLeadInArcRadius;
                    OuterLeadInArcLength = otherMaterialLeadSettingRow.OuterLeadInArcLength;
                    OuterLeadOutAngle = otherMaterialLeadSettingRow.OuterLeadOutLineAngle;
                    OuterLeadOutLength = otherMaterialLeadSettingRow.OuterLeadOutLineLength;
                    OuterLeadOutArcRadius = otherMaterialLeadSettingRow.OuterLeadOutArcRadius;
                    OuterLeadOutArcLength = otherMaterialLeadSettingRow.OuterLeadOutArcLength;
                    InnerLeadInAngle = otherMaterialLeadSettingRow.InnerLeadInLineAngle;
                    InnerLeadInLength = otherMaterialLeadSettingRow.InnerLeadInLineLength;
                    InnerLeadInArcRadius = otherMaterialLeadSettingRow.InnerLeadInArcRadius;
                    InnerLeadInArcLength = otherMaterialLeadSettingRow.InnerLeadInArcLength;
                    InnerLeadOutAngle = otherMaterialLeadSettingRow.InnerLeadOutLineAngle;
                    InnerLeadOutLength = otherMaterialLeadSettingRow.InnerLeadOutLineLength;
                    InnerLeadOutArcRadius = otherMaterialLeadSettingRow.InnerLeadOutArcRadius;
                    InnerLeadOutArcLength = otherMaterialLeadSettingRow.InnerLeadOutArcLength;
                }
                else
                {
                    ApplyFormulaValues(materialThicknessId, isLaser);
                }
            }
        }

        internal void ConvertUnits(ConfigMeasurementUnitConverter configMeasurementUnitConverter)
        {
            OuterLeadInArcLength = configMeasurementUnitConverter.GetConvertedValue(OuterLeadInArcLength);
            OuterLeadInArcRadius = configMeasurementUnitConverter.GetConvertedValue(OuterLeadInArcRadius);
            OuterLeadInLength = configMeasurementUnitConverter.GetConvertedValue(OuterLeadInLength);
            OuterLeadOutArcLength = configMeasurementUnitConverter.GetConvertedValue(OuterLeadOutArcLength);
            OuterLeadOutArcRadius = configMeasurementUnitConverter.GetConvertedValue(OuterLeadOutArcRadius);
            OuterLeadOutLength = configMeasurementUnitConverter.GetConvertedValue(OuterLeadOutLength);
            InnerLeadInArcLength = configMeasurementUnitConverter.GetConvertedValue(InnerLeadInArcLength);
            InnerLeadInArcRadius = configMeasurementUnitConverter.GetConvertedValue(InnerLeadInArcRadius);
            InnerLeadInLength = configMeasurementUnitConverter.GetConvertedValue(InnerLeadInLength);
            InnerLeadOutArcLength = configMeasurementUnitConverter.GetConvertedValue(InnerLeadOutArcLength);
            InnerLeadOutArcRadius = configMeasurementUnitConverter.GetConvertedValue(InnerLeadOutArcRadius);
            InnerLeadOutLength = configMeasurementUnitConverter.GetConvertedValue(InnerLeadOutLength);
        }

        private void ApplyFormulaValues(int materialThicknessId, bool isLaser)
        {
            LeadValues? leadSettingsFromFormulas = LeadSettingsHelper.GetLeadSettingsFromFormulas(materialThicknessId, isLaser);
            if (leadSettingsFromFormulas != null)
            {
                OuterLeadInAngle = leadSettingsFromFormulas.OuterLeadInAngle;
                OuterLeadInLength = leadSettingsFromFormulas.OuterLeadInLength;
                OuterLeadInArcRadius = leadSettingsFromFormulas.OuterLeadInArcRadius;
                OuterLeadInArcLength = leadSettingsFromFormulas.OuterLeadInArcLength;
                OuterLeadOutAngle = leadSettingsFromFormulas.OuterLeadOutAngle;
                OuterLeadOutLength = leadSettingsFromFormulas.OuterLeadOutLength;
                OuterLeadOutArcRadius = leadSettingsFromFormulas.OuterLeadOutArcRadius;
                OuterLeadOutArcLength = leadSettingsFromFormulas.OuterLeadOutArcLength;
                InnerLeadInAngle = leadSettingsFromFormulas.InnerLeadInAngle;
                InnerLeadInLength = leadSettingsFromFormulas.InnerLeadInLength;
                InnerLeadInArcRadius = leadSettingsFromFormulas.InnerLeadInArcRadius;
                InnerLeadInArcLength = leadSettingsFromFormulas.InnerLeadInArcLength;
                InnerLeadOutAngle = leadSettingsFromFormulas.InnerLeadOutAngle;
                InnerLeadOutLength = leadSettingsFromFormulas.InnerLeadOutLength;
                InnerLeadOutArcRadius = leadSettingsFromFormulas.InnerLeadOutArcRadius;
                InnerLeadOutArcLength = leadSettingsFromFormulas.InnerLeadOutArcLength;
            }
        }

        public LeadSettings Clone()
        {
            LeadSettings leadSettings = new()
            {
                InnerLeadInAngle = InnerLeadInAngle,
                InnerLeadInLength = InnerLeadInLength,
                InnerLeadInArcLength = InnerLeadInArcLength,
                InnerLeadInArcRadius = InnerLeadInArcRadius,
                InnerLeadOutAngle = InnerLeadOutAngle,
                InnerLeadOutLength = InnerLeadOutLength,
                InnerLeadOutArcLength = InnerLeadOutArcLength,
                InnerLeadOutArcRadius = InnerLeadOutArcRadius,
                OuterLeadInAngle = OuterLeadInAngle,
                OuterLeadInLength = OuterLeadInLength,
                OuterLeadInArcLength = OuterLeadInArcLength,
                OuterLeadInArcRadius = OuterLeadInArcRadius,
                OuterLeadOutAngle = OuterLeadOutAngle,
                OuterLeadOutLength = OuterLeadOutLength,
                OuterLeadOutArcLength = OuterLeadOutArcLength,
                OuterLeadOutArcRadius = OuterLeadOutArcRadius,
                IsOuterLeadInAsArcSelected = IsOuterLeadInAsArcSelected,
                IsOuterLeadOutAsArcSelected = IsOuterLeadOutAsArcSelected,
                IsInnerLeadInAsArcSelected = IsInnerLeadInAsArcSelected,
                IsInnerLeadOutAsArcSelected = IsInnerLeadOutAsArcSelected
            };
            return leadSettings;
        }
    }
}
