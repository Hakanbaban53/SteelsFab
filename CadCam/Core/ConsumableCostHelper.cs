using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Model;

namespace SteelsCAM.CadCam;

public class ConsumableCostHelper
{
	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_0;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_1;

	public static ConsumableCostInfo GetConsumableCostInfo() =>
		LoadPrices(ApplicationExtensions.ConsumableCostFilePath());

	internal static ConsumableCostInfo LoadPrices(string path) =>
		ConfigurationOverrides.Load(path, () => new ConsumableCostInfo(),
			legacyPath => SerializationHelper.XmlDeserialize<ConsumableCostInfo>(legacyPath));

	public static bool SaveConsumableCostInfo(ConsumableCostInfo prices)
	{
		try
		{
			SavePrices(ApplicationExtensions.ConsumableCostFilePath(), prices);
			return true;
		}
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
			return false;
		}
	}

	internal static void SavePrices(string path, ConsumableCostInfo prices) =>
		ConfigurationOverrides.Save(path, prices, new ConsumableCostInfo());

	public static double GetCuttingCost(NestingReportSheet nestingReportSheet_0, WPFCamCanvas wpfcamCanvas_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		MaterialMasterDataProvider.GetMaterialMasterDataProvider();
		MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
		MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.GetMaterialTypeDataProvider();
		MaterialDataSet.MaterialTypeRow materialTypeRow = materialTypeDataProvider.GetMaterialTypeRow(configuration.MaterialTypeId);
		if (materialTypeRow == null)
		{
			return -1.0;
		}
		int num = wpfcamCanvas_0.ToolPath.Count - 1 - Enumerable.Count(wpfcamCanvas_0.ToolPath, (LeadPoint leadPoint_0) => leadPoint_0.OperationMode == CommonEnums.eOperationMode.Marking);
		TimeSpan timeSpan = TimeSpan.FromMinutes(nestingReportSheet_0.CuttingLength / nestingReportSheet_0.CuttingSpeed);
		TimeSpan timeSpan2 = timeSpan.Add(nestingReportSheet_0.RapidTraversingTime);
		double totalHours = timeSpan.TotalHours;
		double totalHours2 = timeSpan2.TotalHours;
		if (materialTypeRow.CuttingType.ToLowerInvariant().Equals(MaterialTypeDataProvider.MaterialType_CuttingType.Oxy.ToString().ToLowerInvariant()))
		{
			double oxygen = materialThicknessDataProvider.GetOxygen(configuration.MaterialThicknessId);
			double propane = materialThicknessDataProvider.GetPropane(configuration.MaterialThicknessId);
			materialThicknessDataProvider.GetCuttingSpeed(configuration.MaterialThicknessId);
			double num2 = oxygen * totalHours2;
			double num3 = propane * totalHours2;
			return (num2 + num3) / 2000.0;
		}
		int num4 = smethod_0(MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetMaterialTypeName(configuration.MaterialTypeId));
		int materialArcVoltage = materialThicknessDataProvider.GetMaterialArcVoltage(configuration.MaterialThicknessId);
		double materialGasFlow = materialThicknessDataProvider.GetMaterialGasFlow(configuration.MaterialThicknessId);
		double num5 = totalHours * (double)(num4 * materialArcVoltage) / 1000.0;
		double num6 = (double)num / 1000.0 + totalHours / 5.0;
		double num7 = (double)num / 1000.0 + totalHours / 5.0;
		double num8 = (double)num / 4000.0;
		double num9 = (double)num / 50000.0;
		double num10 = (double)num / 25000.0;
		double num11 = ((double)num / 900.0 + totalHours) / 1500.0;
		double num12 = (double)num / 25000.0;
		double num13 = materialGasFlow * (nestingReportSheet_0.CuttingLength / nestingReportSheet_0.CuttingSpeed);
		double num14 = (double)num * 4.0 / 3600.0 + totalHours;
		ConsumableCostInfo consumableCostInfo = GetConsumableCostInfo();
		double num15 = num6 * consumableCostInfo.NozzlePrice;
		double num16 = num5 * consumableCostInfo.Electric;
		double num17 = num7 * consumableCostInfo.ElectrodePrice;
		double num18 = num8 * consumableCostInfo.ShieldPrice;
		double num19 = num9 * consumableCostInfo.ShieldCapPrice;
		double num20 = num10 * consumableCostInfo.SwirlRingPrice;
		double num21 = num11 * consumableCostInfo.TorchPrice;
		double num22 = num12 * consumableCostInfo.GasRingPrice;
		double num23 = num13 * consumableCostInfo.GasLiterPrice;
		double num24 = num14 * consumableCostInfo.OperatorPrice;
		return num16 + num15 + num17 + num18 + num19 + num20 + num21 + num22 + num23 + num24;
	}

	public static double GetMetalCost(NestingReportSheet nestingReportSheet_0)
	{
		if (nestingReportSheet_0 == null)
		{
			return 0.0;
		}
		List<PartInfo> parts = nestingReportSheet_0.Parts;
		if (parts == null)
		{
			return 0.0;
		}
		ConsumableCostInfo consumableCostInfo = GetConsumableCostInfo();
		double num = 0.0;
		double metalPerKGPrice = consumableCostInfo.MetalPerKGPrice;
		foreach (PartInfo item in parts)
		{
			num += item.NetWeight * (double)item.Quantity * metalPerKGPrice;
		}
		return num;
	}

	public static double GetScrapMetalCost(double double_0)
	{
		return double_0.Round(2) * GetConsumableCostInfo().MetalPerKGPrice;
	}

	public static string GetCurrencyCulture()
	{
		string result = "en-US";
		ConsumableCostInfo consumableCostInfo = GetConsumableCostInfo();
		if (consumableCostInfo == null)
		{
			return result;
		}
		if (string.IsNullOrEmpty(consumableCostInfo.Currency))
		{
			return result;
		}
		try
		{
			RegionInfo regionInfo = new RegionInfo(consumableCostInfo.Currency);
			if (regionInfo == null)
			{
				return result;
			}
			return consumableCostInfo.Currency;
		}
		catch (Exception)
		{
			return result;
		}
	}

	public static double GetTotalCuttingCost_Back06Mar2014(NestingReportSheet nestingReportSheet_0, WPFCamCanvas wpfcamCanvas_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
		MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
		if (materialMasterDataProvider.IsLaser(configuration.MaterialId))
		{
			return -1.0;
		}
		int num = wpfcamCanvas_0.ToolPath.Count - 1 - Enumerable.Count(wpfcamCanvas_0.ToolPath, (LeadPoint leadPoint_0) => leadPoint_0.OperationMode == CommonEnums.eOperationMode.Marking);
		TimeSpan timeSpan = TimeSpan.FromMinutes(nestingReportSheet_0.CuttingLength / nestingReportSheet_0.CuttingSpeed);
		TimeSpan timeSpan2 = timeSpan.Add(nestingReportSheet_0.RapidTraversingTime);
		double totalHours = timeSpan.TotalHours;
		double totalHours2 = timeSpan2.TotalHours;
		if (materialMasterDataProvider.IsOxygen(configuration.MaterialId))
		{
			double oxygen = materialThicknessDataProvider.GetOxygen(configuration.MaterialThicknessId);
			double propane = materialThicknessDataProvider.GetPropane(configuration.MaterialThicknessId);
			materialThicknessDataProvider.GetCuttingSpeed(configuration.MaterialThicknessId);
			double num2 = oxygen * totalHours2;
			double num3 = propane * totalHours2;
			return (num2 + num3) / 2000.0;
		}
		int num4 = smethod_0(MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetMaterialTypeName(configuration.MaterialTypeId));
		int materialArcVoltage = materialThicknessDataProvider.GetMaterialArcVoltage(configuration.MaterialThicknessId);
		double materialGasFlow = materialThicknessDataProvider.GetMaterialGasFlow(configuration.MaterialThicknessId);
		double num5 = totalHours * (double)(num4 * materialArcVoltage) / 1000.0;
		double num6 = (double)num / 1000.0 + totalHours / 5.0;
		double num7 = (double)num / 1000.0 + totalHours / 5.0;
		double num8 = (double)num / 4000.0;
		double num9 = (double)num / 50000.0;
		double num10 = (double)num / 25000.0;
		double num11 = ((double)num / 900.0 + totalHours) / 1500.0;
		double num12 = (double)num / 25000.0;
		double num13 = materialGasFlow * (nestingReportSheet_0.CuttingLength / nestingReportSheet_0.CuttingSpeed);
		double num14 = (double)num * 4.0 / 3600.0 + totalHours;
		ConsumableCostInfo consumableCostInfo = GetConsumableCostInfo();
		double num15 = num6 * consumableCostInfo.NozzlePrice;
		double num16 = num5 * consumableCostInfo.Electric;
		double num17 = num7 * consumableCostInfo.ElectrodePrice;
		double num18 = num8 * consumableCostInfo.ShieldPrice;
		double num19 = num9 * consumableCostInfo.ShieldCapPrice;
		double num20 = num10 * consumableCostInfo.SwirlRingPrice;
		double num21 = num11 * consumableCostInfo.TorchPrice;
		double num22 = num12 * consumableCostInfo.GasRingPrice;
		double num23 = num13 * consumableCostInfo.GasLiterPrice;
		double num24 = num14 * consumableCostInfo.OperatorPrice;
		return num16 + num15 + num17 + num18 + num19 + num20 + num21 + num22 + num23 + num24;
	}

	private static int smethod_0(string string_0)
	{
		string text = string.Empty;
		bool flag = false;
		char[] array = string_0.ToCharArray();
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
		if (string.IsNullOrEmpty(text.Trim()))
		{
			return 0;
		}
		return int.Parse(text);
	}

	[CompilerGenerated]
	private static bool smethod_1(LeadPoint leadPoint_0)
	{
		return leadPoint_0.OperationMode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_2(LeadPoint leadPoint_0)
	{
		return leadPoint_0.OperationMode == CommonEnums.eOperationMode.Marking;
	}
}
