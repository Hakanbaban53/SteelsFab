using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Model;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadSettings
    {
        public bool IsOuterLeadInAsArcSelected { get; set; }

        public bool IsOuterLeadOutAsArcSelected { get; set; }

        public bool IsInnerLeadInAsArcSelected { get; set; }

        public bool IsInnerLeadOutAsArcSelected { get; set; }

        public double OuterLeadInLength { get; set; } = 3.0;

        public double OuterLeadInAngle { get; set; } = 45.0;

        public double OuterLeadOutLength { get; set; } = 3.0;

        public double OuterLeadOutAngle { get; set; } = 45.0;

        public double InnerLeadInAngle { get; set; } = 45.0;

        public double InnerLeadInLength { get; set; } = 3.0;

        public double InnerLeadOutAngle { get; set; } = 45.0;

        public double InnerLeadOutLength { get; set; } = 3.0;

        public double OuterLeadInArcLength { get; set; } = 3.0;

        public double OuterLeadInArcRadius { get; set; } = 3.0;

        public double OuterLeadOutArcLength { get; set; } = 3.0;

        public double OuterLeadOutArcRadius { get; set; } = 3.0;

        public double InnerLeadInArcRadius { get; set; } = 3.0;

        public double InnerLeadInArcLength { get; set; } = 3.0;

        public double InnerLeadOutArcRadius { get; set; } = 3.0;

        public double InnerLeadOutArcLength { get; set; } = 3.0;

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
