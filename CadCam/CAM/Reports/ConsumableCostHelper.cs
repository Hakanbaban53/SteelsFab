using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Storage;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Model;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal static class ConsumableCostHelper
    {
        public static ConsumableCostInfo GetConsumableCostInfo()
        {
            return LoadPrices(UserSettingsPaths.LegacyConsumableCosts);
        }

        internal static ConsumableCostInfo LoadPrices(string path)
        {
            return ConfigurationOverrides.Load(path, () => new ConsumableCostInfo(),
                SerializationHelper.XmlDeserialize<ConsumableCostInfo>);
        }

        public static bool SaveConsumableCostInfo(ConsumableCostInfo prices)
        {
            try
            {
                SavePrices(UserSettingsPaths.LegacyConsumableCosts, prices);
                return true;
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                return false;
            }
        }

        internal static void SavePrices(string path, ConsumableCostInfo prices)
        {
            ConfigurationOverrides.Save(path, prices, new ConsumableCostInfo());
        }

        public static double GetCuttingCost(NestingReportSheet nestingReportSheet, CamCanvas camCanvas)
        {
            Configuration configuration = Configuration.GetConfiguration();
            _ = MaterialMasterDataProvider.Instance;
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
            MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.Instance;
            MaterialDataSet.MaterialTypeRow? materialTypeRow = MaterialTypeDataProvider.GetMaterialTypeRow(configuration.MaterialTypeId);
            if (materialTypeRow == null)
            {
                return -1.0;
            }
            ArgumentNullException.ThrowIfNull(camCanvas);
            int num = camCanvas.ToolPath.Count - 1 - Enumerable.Count(camCanvas.ToolPath, leadPoint => leadPoint.OperationMode == CommonEnums.EOperationMode.Marking);
            ArgumentNullException.ThrowIfNull(nestingReportSheet);
            TimeSpan timeSpan = TimeSpan.FromMinutes(nestingReportSheet.CuttingLength / nestingReportSheet.CuttingSpeed);
            TimeSpan otherTimeSpan = timeSpan.Add(nestingReportSheet.RapidTraversingTime);
            double totalHours = timeSpan.TotalHours;
            double otherTotalHours = otherTimeSpan.TotalHours;
            if (string.Equals(materialTypeRow.CuttingType, nameof(MaterialTypeDataProvider.MaterialTypeCuttingType.Oxy), StringComparison.OrdinalIgnoreCase))
            {
                double oxygen = MaterialThicknessDataProvider.GetOxygen(configuration.MaterialThicknessId);
                double propane = MaterialThicknessDataProvider.GetPropane(configuration.MaterialThicknessId);
                _ = MaterialThicknessDataProvider.GetCuttingSpeed(configuration.MaterialThicknessId);
                double oxygenVolume = oxygen * otherTotalHours;
                double propaneVolume = propane * otherTotalHours;
                return (oxygenVolume + propaneVolume) / 2000.0;
            }
            int current = ExtractNumber(MaterialTypeDataProvider.GetMaterialTypeName(configuration.MaterialTypeId));
            int materialArcVoltage = MaterialThicknessDataProvider.GetMaterialArcVoltage(configuration.MaterialThicknessId);
            double materialGasFlow = MaterialThicknessDataProvider.GetMaterialGasFlow(configuration.MaterialThicknessId);
            double energy = totalHours * (current * materialArcVoltage) / 1000.0;
            double nozzleUsage = (num / 1000.0) + (totalHours / 5.0);
            double electrodeUsage = (num / 1000.0) + (totalHours / 5.0);
            double shieldUsage = num / 4000.0;
            double shieldCapUsage = num / 50000.0;
            double swirlRingUsage = num / 25000.0;
            double torchUsage = ((num / 900.0) + totalHours) / 1500.0;
            double gasRingUsage = num / 25000.0;
            double gasVolume = materialGasFlow * (nestingReportSheet.CuttingLength / nestingReportSheet.CuttingSpeed);
            double operatorHours = (num * 4.0 / 3600.0) + totalHours;
            ConsumableCostInfo consumableCostInfo = GetConsumableCostInfo();
            double nozzleCost = nozzleUsage * consumableCostInfo.NozzlePrice;
            double electricCost = energy * consumableCostInfo.Electric;
            double electrodeCost = electrodeUsage * consumableCostInfo.ElectrodePrice;
            double shieldCost = shieldUsage * consumableCostInfo.ShieldPrice;
            double shieldCapCost = shieldCapUsage * consumableCostInfo.ShieldCapPrice;
            double swirlRingCost = swirlRingUsage * consumableCostInfo.SwirlRingPrice;
            double torchCost = torchUsage * consumableCostInfo.TorchPrice;
            double gasRingCost = gasRingUsage * consumableCostInfo.GasRingPrice;
            double gasCost = gasVolume * consumableCostInfo.GasLiterPrice;
            double operatorCost = operatorHours * consumableCostInfo.OperatorPrice;
            return electricCost + nozzleCost + electrodeCost + shieldCost + shieldCapCost + swirlRingCost + torchCost + gasRingCost + gasCost + operatorCost;
        }

        public static double GetMetalCost(NestingReportSheet? nestingReportSheet)
        {
            if (nestingReportSheet == null)
            {
                return 0.0;
            }
            IReadOnlyList<PartInfo> parts = nestingReportSheet.Parts;
            if (parts == null)
            {
                return 0.0;
            }
            ConsumableCostInfo consumableCostInfo = GetConsumableCostInfo();
            double num = 0.0;
            double metalPerKGPrice = consumableCostInfo.MetalPerKGPrice;
            foreach (PartInfo item in parts)
            {
                num += item.NetWeight * item.Quantity * metalPerKGPrice;
            }
            return num;
        }

        public static double GetScrapMetalCost(double totalWasteWeight)
        {
            return totalWasteWeight.Round(2) * GetConsumableCostInfo().MetalPerKGPrice;
        }

        public static string GetCurrencyCulture()
        {
            return ResolveCurrencyCulture(GetConsumableCostInfo().Currency);
        }

        internal static string ResolveCurrencyCulture(string? currency)
        {
            const string DefaultCulture = "en-US";
            if (string.IsNullOrEmpty(currency))
            {
                return DefaultCulture;
            }
            try
            {
                _ = new RegionInfo(currency);
                return currency;
            }
            catch (ArgumentException)
            {
                return DefaultCulture;
            }
        }

        private static int ExtractNumber(string materialTypeName)
        {
            string text = string.Empty;
            bool flag = false;
            char[] array = materialTypeName.ToCharArray();
            foreach (char c in array)
            {
                if (char.IsDigit(c))
                {
                    flag = true;
                    text += c;
                }
                else if (flag)
                {
                    break;
                }
            }
            return string.IsNullOrEmpty(text.Trim()) ? 0 : int.Parse(text, CultureInfo.CurrentCulture);
        }

    }
}
