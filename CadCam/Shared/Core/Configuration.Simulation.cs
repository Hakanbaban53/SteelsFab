using System;
using System.Data;
using System.IO;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Storage;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public sealed partial class Configuration
    {
        internal CommonEnums.eMeasurementUnit SimulationMeasurementUnit => mMeasurementUnit;
        internal double SimulationCuttingOffset => mCuttingOffset;
        internal double SimulationUnitScale => mMeasurementUnit == CommonEnums.eMeasurementUnit.MM
            ? 1 : ConfigMeasurementUnitConverter.InchesPerMillimeter;
        internal RectangleF SimulationSheet => new(0, 0,
            SimulationSheetDimension(mSheetWidth, CAM.Sheets.SheetInfo.DefaultWidth),
            SimulationSheetDimension(mSheetHeight, CAM.Sheets.SheetInfo.DefaultHeight));

        private double SimulationSheetDimension(double value, double fallbackMillimeters) =>
            double.IsInfinity(value) ? fallbackMillimeters * SimulationUnitScale : Math.Round(value, 2);

        internal static Configuration LoadSimulationProfile()
        {
            Configuration configuration;
            try
            {
                configuration = ConfigurationOverrides.Load(UserSettingsPaths.LegacyConfiguration(SettingsProfile.Application),
                    CreateSimulationDefaults);
            }
            catch (Exception error) when (IsSettingsStorageException(error))
            {
                CommonHelpers.ExceptionHelper.LogError(error);
                configuration = CreateSimulationDefaults();
            }
            configuration.ActivateMaterialCatalog();
            if (configuration.UseOffsetFromDatabase)
            {
                configuration.mCuttingOffset = configuration.ReadCatalogCuttingOffset();
            }

            return configuration;
        }

        private void ActivateMaterialCatalog()
        {
            if (mMeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
            {
                MaterialDataProvider.SetDbForInch();
            }
            else
            {
                MaterialDataProvider.SetDbForMm();
            }
        }

        internal static bool IsSettingsStorageException(Exception error) =>
            error is IOException or UnauthorizedAccessException or InvalidDataException or FormatException or
            OverflowException or System.Security.SecurityException or DBConcurrencyException or
            System.Text.Json.JsonException or ProtoException;

        [ProtoMember(28)]
        private double mSheetWidth = CAM.Sheets.SheetInfo.DefaultWidth;

        [ProtoMember(29)]
        private double mSheetHeight = CAM.Sheets.SheetInfo.DefaultHeight;

        [ProtoMember(31, IsRequired = true)]
        private double mCuttingOffset = 2.0;

        [ProtoMember(35)]
        private bool mUseOffsetFromDatabase;

        [ProtoMember(42)]
        private int mMachineId = 1;

        [ProtoMember(43)]
        private int mMaterialId = 17;

        [ProtoMember(44)]
        private int mMaterialTypeId = 41;

        [ProtoMember(45)]
        private int mMaterialThicknessId = 51;

        [ProtoMember(58)]
        private CommonEnums.eMeasurementUnit mMeasurementUnit;

        [ProtoMember(74, AsReference = true)]
        private BevelSetting mBevelSetting = BevelSetting.DefaultSetting();

        [ProtoMember(96)]
        public bool IsLaserMachine { get; set; }

        [ProtoMember(97)]
        public CommonEnums.SheetPosition SheetPosition
        {
            get
            {
                return CommonEnums.SheetPosition.Type1;
            }
            set
            {
            }
        }

        [ProtoMember(98)]
        public double SimulationKerf { get; set; }

        [ProtoMember(99)]
        public bool SimulationKerfIsReal { get; set; }

        [ProtoMember(104)]
        public bool IsMute { get; set; }

        public int MachineId
        {
            get
            {
                return mMachineId;
            }
            set
            {
                mMachineId = value;
            }
        }

        public int MaterialId
        {
            get
            {
                return mMaterialId;
            }
            set
            {
                mMaterialId = value;
            }
        }

        public int MaterialTypeId
        {
            get
            {
                return mMaterialTypeId;
            }
            set
            {
                mMaterialTypeId = value;
            }
        }

        public int MaterialThicknessId
        {
            get
            {
                return mMaterialThicknessId;
            }
            set
            {
                mMaterialThicknessId = value;
            }
        }

        public bool UseOffsetFromDatabase
        {
            get
            {
                return mUseOffsetFromDatabase;
            }
            set
            {
                mUseOffsetFromDatabase = value;
            }
        }

        public BevelSetting BevelSetting
        {
            get
            {
                if (mBevelSetting == null)
                {
                    mBevelSetting = BevelSetting.DefaultSetting();
                }
                return mBevelSetting;
            }
            set
            {
                mBevelSetting = value;
            }
        }

        [ProtoMember(40)]
        private bool mUseLeadSettingsFromDatabase = true;

        public bool UseLeadSettingsFromDatabase
        {
            get
            {
                return mUseLeadSettingsFromDatabase;
            }
            set
            {
                mUseLeadSettingsFromDatabase = value;
            }
        }

        private double ReadCatalogCuttingOffset()
        {
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
            if (MaterialId < 1)
            {
                MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
                DataView materialMasters = materialMasterDataProvider.GetMaterialMasters(-1);
                if (materialMasters != null && materialMasters.Count > 0)
                {
                    MaterialId = materialMasters[0]["MaterialId"].ConvertToInt32Safe();
                    MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.GetMaterialTypeDataProvider();
                    materialMasters = materialTypeDataProvider.GetMaterialTypes(MaterialId);
                    if (materialMasters != null && materialMasters.Count > 0)
                    {
                        MaterialTypeId = materialMasters[0]["MaterialTypeId"].ConvertToInt32Safe();
                    }
                }
            }
            if (MaterialTypeId < 1)
            {
                MaterialTypeDataProvider materialTypeDataProvider2 = MaterialTypeDataProvider.GetMaterialTypeDataProvider();
                DataView materialTypes = materialTypeDataProvider2.GetMaterialTypes(MaterialId);
                if (materialTypes != null && materialTypes.Count > 0)
                {
                    MaterialTypeId = materialTypes[0]["MaterialTypeId"].ConvertToInt32Safe();
                }
            }
            if (MaterialThicknessId < 1)
            {
                DataView materialThicknesses = materialThicknessDataProvider.GetMaterialThicknesses(MaterialId, MaterialTypeId);
                if (materialThicknesses != null && materialThicknesses.Count > 0)
                {
                    MaterialThicknessId = materialThicknesses[0]["MaterialThicknessId"].ConvertToInt32Safe();
                }
            }
            MaterialThickness materialThickness = new();
            return materialThickness.GetOffSetValueforSelectedThicknessId(MaterialThicknessId).ConvertToDouble();
        }

        private static Configuration CreateSimulationDefaults() => new()
        {
            UseOffsetFromDatabase = true,
            SimulationKerf = -1,
            SimulationKerfIsReal = true
        };
    }
}
