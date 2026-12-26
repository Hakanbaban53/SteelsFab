using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Storage;
using System;
using System.Data;
using System.IO;
using SteelsFab.Data;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Storage;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal sealed partial class Configuration
    {
        [field: ProtoMember(58)]
        [LegacyName("mMeasurementUnit")]
        internal CommonEnums.EMeasurementUnit SimulationMeasurementUnit { get; private set; }
        [field: ProtoMember(31, IsRequired = true)]
        [LegacyName("mCuttingOffset")]
        internal double SimulationCuttingOffset { get; private set; } = 2.0;
        internal double SimulationUnitScale => SimulationMeasurementUnit == CommonEnums.EMeasurementUnit.MM
            ? 1 : ConfigMeasurementUnitConverter.InchesPerMillimeter;
        internal RectangleF SimulationSheet => new(0, 0,
            SimulationSheetDimension(mSheetWidth, CAM.Sheets.SheetInfo.DefaultWidth),
            SimulationSheetDimension(mSheetHeight, CAM.Sheets.SheetInfo.DefaultHeight));

        private double SimulationSheetDimension(double value, double fallbackMillimeters)
        {
            return double.IsInfinity(value) ? fallbackMillimeters * SimulationUnitScale : Math.Round(value, 2);
        }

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
                Data.CommonHelpers.ExceptionHelper.LogError(error);
                configuration = CreateSimulationDefaults();
            }
            configuration.ActivateMaterialCatalog();
            if (configuration.UseOffsetFromDatabase)
            {
                configuration.SimulationCuttingOffset = configuration.ReadCatalogCuttingOffset();
            }

            return configuration;
        }

        private void ActivateMaterialCatalog()
        {
            if (SimulationMeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
            {
                MaterialDataProvider.SetDbForInch();
            }
            else
            {
                MaterialDataProvider.SetDbForMm();
            }
        }

        internal static bool IsSettingsStorageException(Exception error)
        {
            return error is IOException or UnauthorizedAccessException or InvalidDataException or FormatException or
            OverflowException or System.Security.SecurityException or DBConcurrencyException or
            System.Text.Json.JsonException or ProtoException;
        }

        [ProtoMember(28)]
        private double mSheetWidth = CAM.Sheets.SheetInfo.DefaultWidth;

        [ProtoMember(29)]
        private double mSheetHeight = CAM.Sheets.SheetInfo.DefaultHeight;
        [ProtoMember(74, AsReference = true)]
        private BevelSetting mBevelSetting = BevelSetting.DefaultSetting();

        [ProtoMember(96)]
        public bool IsLaserMachine { get; set; }

        private CommonEnums.SheetPosition sheetPosition;

        [ProtoMember(97)]
        public CommonEnums.SheetPosition SheetPosition
        {
            // Only the first position is supported, whatever a file asks for.
            get => sheetPosition == default ? CommonEnums.SheetPosition.Type1 : sheetPosition;
            set => sheetPosition = CommonEnums.SheetPosition.Type1;
        }

        [ProtoMember(98)]
        public double SimulationKerf { get; set; }

        [ProtoMember(99)]
        public bool SimulationKerfIsReal { get; set; }

        [ProtoMember(104)]
        public bool IsMute { get; set; }

        [field: ProtoMember(42)]
        [LegacyName("mMachineId")]
        public int MachineId { get; set; } = 1;

        [field: ProtoMember(43)]
        [LegacyName("mMaterialId")]
        public int MaterialId { get; set; } = 17;

        [field: ProtoMember(44)]
        [LegacyName("mMaterialTypeId")]
        public int MaterialTypeId { get; set; } = 41;

        [field: ProtoMember(45)]
        [LegacyName("mMaterialThicknessId")]
        public int MaterialThicknessId { get; set; } = 51;

        [field: ProtoMember(35)]
        [LegacyName("mUseOffsetFromDatabase")]
        public bool UseOffsetFromDatabase { get; set; }

        public BevelSetting BevelSetting
        {
            get
            {
                mBevelSetting ??= BevelSetting.DefaultSetting();
                return mBevelSetting;
            }

            set => mBevelSetting = value;
        }

        [field: ProtoMember(40)]
        [LegacyName("mUseLeadSettingsFromDatabase")]
        public bool UseLeadSettingsFromDatabase { get; set; } = true;

        private double ReadCatalogCuttingOffset()
        {
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
            if (MaterialId < 1)
            {
                MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
                DataView materialMasters = materialMasterDataProvider.GetMaterialMasters(-1);
                if (materialMasters != null && materialMasters.Count > 0)
                {
                    MaterialId = materialMasters[0]["MaterialId"].ConvertToInt32Safe();
                    MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.Instance;
                    materialMasters = materialTypeDataProvider.GetMaterialTypes(MaterialId);
                    if (materialMasters != null && materialMasters.Count > 0)
                    {
                        MaterialTypeId = materialMasters[0]["MaterialTypeId"].ConvertToInt32Safe();
                    }
                }
            }
            if (MaterialTypeId < 1)
            {
                MaterialTypeDataProvider otherMaterialTypeDataProvider = MaterialTypeDataProvider.Instance;
                DataView materialTypes = otherMaterialTypeDataProvider.GetMaterialTypes(MaterialId);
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
            return MaterialThickness.GetOffSetValueforSelectedThicknessId(MaterialThicknessId).ConvertToDouble();
        }

        private static Configuration CreateSimulationDefaults()
        {
            return new()
            {
                UseOffsetFromDatabase = true,
                SimulationKerf = -1,
                SimulationKerfIsReal = true
            };
        }
    }
}
