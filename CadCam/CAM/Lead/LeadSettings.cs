using System;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Model;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class LeadSettings
    {
        [ProtoMember(1)]
        private double mOuterLeadInLength = 3.0;

        [ProtoMember(2)]
        private double mOuterLeadInAngle = 45.0;

        [ProtoMember(3)]
        private double mOuterLeadOutLength = 3.0;

        [ProtoMember(4)]
        private double mOuterLeadOutAngle = 45.0;

        [ProtoMember(5)]
        private double mInnerLeadInAngle = 45.0;

        [ProtoMember(6)]
        private double mInnerLeadInLength = 3.0;

        [ProtoMember(7)]
        private double mInnerLeadOutAngle = 45.0;

        [ProtoMember(8)]
        private double mInnerLeadOutLength = 3.0;

        [ProtoMember(9)]
        private double mOuterLeadInArcLength = 3.0;

        [ProtoMember(10)]
        private double mOuterLeadInArcRadius = 3.0;

        [ProtoMember(11)]
        private double mOuterLeadOutArcLength = 3.0;

        [ProtoMember(12)]
        private double mOuterLeadOutArcRadius = 3.0;

        [ProtoMember(13)]
        private double mInnerLeadInArcRadius = 3.0;

        [ProtoMember(14)]
        private double mInnerLeadInArcLength = 3.0;

        [ProtoMember(15)]
        private double mInnerLeadOutArcRadius = 3.0;

        [ProtoMember(16)]
        private double mInnerLeadOutArcLength = 3.0;

        [ProtoMember(17)]
        private CommonEnums.eRotationDirection menmDefaultDirection = CommonEnums.eRotationDirection.CW;

        [ProtoMember(18)]
        public bool IsOuterLeadInAsArcSelected { get; set; }

        [ProtoMember(19)]
        public bool IsOuterLeadOutAsArcSelected { get; set; }

        [ProtoMember(20)]
        public bool IsInnerLeadInAsArcSelected { get; set; }

        [ProtoMember(21)]
        public bool IsInnerLeadOutAsArcSelected { get; set; }

        public double OuterLeadInLength
        {
            get
            {
                return mOuterLeadInLength;
            }
            set
            {
                mOuterLeadInLength = value;
            }
        }

        public double OuterLeadInAngle
        {
            get
            {
                return mOuterLeadInAngle;
            }
            set
            {
                mOuterLeadInAngle = value;
            }
        }

        public double OuterLeadOutLength
        {
            get
            {
                return mOuterLeadOutLength;
            }
            set
            {
                mOuterLeadOutLength = value;
            }
        }

        public double OuterLeadOutAngle
        {
            get
            {
                return mOuterLeadOutAngle;
            }
            set
            {
                mOuterLeadOutAngle = value;
            }
        }

        public double InnerLeadInAngle
        {
            get
            {
                return mInnerLeadInAngle;
            }
            set
            {
                mInnerLeadInAngle = value;
            }
        }

        public double InnerLeadInLength
        {
            get
            {
                return mInnerLeadInLength;
            }
            set
            {
                mInnerLeadInLength = value;
            }
        }

        public double InnerLeadOutAngle
        {
            get
            {
                return mInnerLeadOutAngle;
            }
            set
            {
                mInnerLeadOutAngle = value;
            }
        }

        public double InnerLeadOutLength
        {
            get
            {
                return mInnerLeadOutLength;
            }
            set
            {
                mInnerLeadOutLength = value;
            }
        }

        public double OuterLeadInArcLength
        {
            get
            {
                return mOuterLeadInArcLength;
            }
            set
            {
                mOuterLeadInArcLength = value;
            }
        }

        public double OuterLeadInArcRadius
        {
            get
            {
                return mOuterLeadInArcRadius;
            }
            set
            {
                mOuterLeadInArcRadius = value;
            }
        }

        public double OuterLeadOutArcLength
        {
            get
            {
                return mOuterLeadOutArcLength;
            }
            set
            {
                mOuterLeadOutArcLength = value;
            }
        }

        public double OuterLeadOutArcRadius
        {
            get
            {
                return mOuterLeadOutArcRadius;
            }
            set
            {
                mOuterLeadOutArcRadius = value;
            }
        }

        public double InnerLeadInArcRadius
        {
            get
            {
                return mInnerLeadInArcRadius;
            }
            set
            {
                mInnerLeadInArcRadius = value;
            }
        }

        public double InnerLeadInArcLength
        {
            get
            {
                return mInnerLeadInArcLength;
            }
            set
            {
                mInnerLeadInArcLength = value;
            }
        }

        public double InnerLeadOutArcRadius
        {
            get
            {
                return mInnerLeadOutArcRadius;
            }
            set
            {
                mInnerLeadOutArcRadius = value;
            }
        }

        public double InnerLeadOutArcLength
        {
            get
            {
                return mInnerLeadOutArcLength;
            }
            set
            {
                mInnerLeadOutArcLength = value;
            }
        }

        public CommonEnums.eRotationDirection DefaultDirectionEnum
        {
            get
            {
                return menmDefaultDirection;
            }
            set
            {
                menmDefaultDirection = value;
            }
        }

        public void InitializeSettingsFromDB(int int_0, bool bool_0, bool bool_1)
        {
            if (!bool_0)
            {
                MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
                MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingRow = materialLeadSettingsDataProvider.GetMaterialLeadSettingRow(int_0);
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
                        method_2(int_0, bool_1);
                    }
                }
                return;
            }
            MaterialAlternativeLeadSettingsDataProvider materialAlternativeLeadSettingsDataProvider = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
            MaterialDataSet.MaterialAlternativeLeadSettingsRow materialLeadSettingRow2 = materialAlternativeLeadSettingsDataProvider.GetMaterialLeadSettingRow(int_0);
            if (materialLeadSettingRow2 != null)
            {
                if (materialLeadSettingRow2.IsCalculatedUsingFormulas)
                {
                    OuterLeadInAngle = materialLeadSettingRow2.OuterLeadInLineAngle;
                    OuterLeadInLength = materialLeadSettingRow2.OuterLeadInLineLength;
                    OuterLeadInArcRadius = materialLeadSettingRow2.OuterLeadInArcRadius;
                    OuterLeadInArcLength = materialLeadSettingRow2.OuterLeadInArcLength;
                    OuterLeadOutAngle = materialLeadSettingRow2.OuterLeadOutLineAngle;
                    OuterLeadOutLength = materialLeadSettingRow2.OuterLeadOutLineLength;
                    OuterLeadOutArcRadius = materialLeadSettingRow2.OuterLeadOutArcRadius;
                    OuterLeadOutArcLength = materialLeadSettingRow2.OuterLeadOutArcLength;
                    InnerLeadInAngle = materialLeadSettingRow2.InnerLeadInLineAngle;
                    InnerLeadInLength = materialLeadSettingRow2.InnerLeadInLineLength;
                    InnerLeadInArcRadius = materialLeadSettingRow2.InnerLeadInArcRadius;
                    InnerLeadInArcLength = materialLeadSettingRow2.InnerLeadInArcLength;
                    InnerLeadOutAngle = materialLeadSettingRow2.InnerLeadOutLineAngle;
                    InnerLeadOutLength = materialLeadSettingRow2.InnerLeadOutLineLength;
                    InnerLeadOutArcRadius = materialLeadSettingRow2.InnerLeadOutArcRadius;
                    InnerLeadOutArcLength = materialLeadSettingRow2.InnerLeadOutArcLength;
                }
                else
                {
                    method_2(int_0, bool_1);
                }
            }
        }

        internal void method_0(ConfigMeasurementUnitConverter configMeasurementUnitConverter_0)
        {
            mOuterLeadInArcLength = configMeasurementUnitConverter_0.GetConvertedValue(mOuterLeadInArcLength);
            mOuterLeadInArcRadius = configMeasurementUnitConverter_0.GetConvertedValue(mOuterLeadInArcRadius);
            mOuterLeadInLength = configMeasurementUnitConverter_0.GetConvertedValue(mOuterLeadInLength);
            mOuterLeadOutArcLength = configMeasurementUnitConverter_0.GetConvertedValue(mOuterLeadOutArcLength);
            mOuterLeadOutArcRadius = configMeasurementUnitConverter_0.GetConvertedValue(mOuterLeadOutArcRadius);
            mOuterLeadOutLength = configMeasurementUnitConverter_0.GetConvertedValue(mOuterLeadOutLength);
            mInnerLeadInArcLength = configMeasurementUnitConverter_0.GetConvertedValue(mInnerLeadInArcLength);
            mInnerLeadInArcRadius = configMeasurementUnitConverter_0.GetConvertedValue(mInnerLeadInArcRadius);
            mInnerLeadInLength = configMeasurementUnitConverter_0.GetConvertedValue(mInnerLeadInLength);
            mInnerLeadOutArcLength = configMeasurementUnitConverter_0.GetConvertedValue(mInnerLeadOutArcLength);
            mInnerLeadOutArcRadius = configMeasurementUnitConverter_0.GetConvertedValue(mInnerLeadOutArcRadius);
            mInnerLeadOutLength = configMeasurementUnitConverter_0.GetConvertedValue(mInnerLeadOutLength);
        }

        private void method_2(int int_0, bool bool_0)
        {
            LeadValues leadSettingsFromFormulas = LeadSettingsHelper.GetLeadSettingsFromFormulas(int_0, bool_0);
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
            LeadSettings leadSettings = new();
            leadSettings.InnerLeadInAngle = InnerLeadInAngle;
            leadSettings.InnerLeadInLength = InnerLeadInLength;
            leadSettings.InnerLeadInArcLength = InnerLeadInArcLength;
            leadSettings.InnerLeadInArcRadius = InnerLeadInArcRadius;
            leadSettings.InnerLeadOutAngle = InnerLeadOutAngle;
            leadSettings.InnerLeadOutLength = InnerLeadOutLength;
            leadSettings.InnerLeadOutArcLength = InnerLeadOutArcLength;
            leadSettings.InnerLeadOutArcRadius = InnerLeadOutArcRadius;
            leadSettings.OuterLeadInAngle = OuterLeadInAngle;
            leadSettings.OuterLeadInLength = OuterLeadInLength;
            leadSettings.OuterLeadInArcLength = OuterLeadInArcLength;
            leadSettings.OuterLeadInArcRadius = OuterLeadInArcRadius;
            leadSettings.OuterLeadOutAngle = OuterLeadOutAngle;
            leadSettings.OuterLeadOutLength = OuterLeadOutLength;
            leadSettings.OuterLeadOutArcLength = OuterLeadOutArcLength;
            leadSettings.OuterLeadOutArcRadius = OuterLeadOutArcRadius;
            leadSettings.IsOuterLeadInAsArcSelected = IsOuterLeadInAsArcSelected;
            leadSettings.IsOuterLeadOutAsArcSelected = IsOuterLeadOutAsArcSelected;
            leadSettings.IsInnerLeadInAsArcSelected = IsInnerLeadInAsArcSelected;
            leadSettings.IsInnerLeadOutAsArcSelected = IsInnerLeadOutAsArcSelected;
            return leadSettings;
        }
    }
}
