using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.Data.Model;
using CommonHelpers;

namespace SteelsCAM.Data.Providers;

public class MaterialTypeDataProvider
{
	public enum MaterialType_CuttingType
	{
		Steel,
		Oxy
	}

	[CompilerGenerated]
	private sealed class Class183
	{
		public int int_0;

		public bool method_0(MaterialDataSet.MaterialTypeRow materialTypeRow_0)
		{
			return materialTypeRow_0.MaterialTypeId == int_0;
		}

		public bool method_1(MaterialDataSet.MaterialTypeRow materialTypeRow_0)
		{
			return materialTypeRow_0.MaterialTypeId == int_0;
		}
	}

	private int int_0 = -1;

	private static MaterialTypeDataProvider materialTypeDataProvider_0;

	[CompilerGenerated]
	private static Func<MaterialDataSet.MaterialThicknessRow, long> func_0;

	[CompilerGenerated]
	private static Func<long, string> func_1;

	[CompilerGenerated]
	private static Func<string, string, string> func_2;

	public static MaterialTypeDataProvider GetMaterialTypeDataProvider()
	{
		if (materialTypeDataProvider_0 == null)
		{
			materialTypeDataProvider_0 = new MaterialTypeDataProvider();
		}
		return materialTypeDataProvider_0;
	}

	private MaterialTypeDataProvider()
	{
		MaterialDataProvider.MaterialDataSet.MaterialType.TableNewRow += method_0;
	}

	private void method_0(object sender, DataTableNewRowEventArgs e)
	{
		if (e.Row is MaterialDataSet.MaterialTypeRow materialTypeRow && materialTypeRow.IsMaterialIdNull())
		{
			materialTypeRow.MaterialId = int_0;
			materialTypeRow.MaterialTypeName = "MaterialTypeName";
			materialTypeRow.CuttingType = MaterialType_CuttingType.Steel.ToString();
		}
	}

	private void method_1(object object_0, MaterialDataSet.MaterialTypeRowChangeEvent materialTypeRowChangeEvent_0)
	{
		MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialType);
	}

	public static void Update()
	{
		if (materialTypeDataProvider_0 != null)
		{
			MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialType);
		}
	}

	public static void Flush()
	{
		materialTypeDataProvider_0 = null;
	}

	public DataView GetMaterialTypes(int int_1)
	{
		int_0 = int_1;
		DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView;
		defaultView.RowFilter = $"MaterialId={int_1}";
		defaultView.AllowNew = true;
		return defaultView;
	}

	public static void ResetDataView()
	{
		MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView.RowFilter = string.Empty;
	}

	public DataView GetMaterialTypes(int int_1, int int_2)
	{
		if (int_1 >= 0 && int_2 >= 0)
		{
			int_0 = int_1;
			Dictionary<int, double>.ValueCollection values = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider().GetMaterialThicknessValue(int_2).Values;
			if (values.Count == 0)
			{
				return null;
			}
			double num = values.First();
			List<long> list = (from MaterialDataSet.MaterialThicknessRow materialThicknessRow_0 in MaterialDataProvider.MaterialDataSet.MaterialThickness.Select($"Thickness={num} AND MaterialId={int_1}")
				select materialThicknessRow_0.MaterialTypeId).ToList();
			DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView;
			if (list != null && list.Count != 0)
			{
				defaultView.RowFilter = string.Format("MaterialTypeId in ({1}) ", int_1, list.Select((long long_0) => long_0.ToString()).Aggregate((string string_0, string string_1) => string_0 + "," + string_1));
				defaultView.AllowNew = true;
				return defaultView;
			}
			return null;
		}
		return null;
	}

	public DataView GetMaterialTypesAll()
	{
		return MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView;
	}

	public MaterialDataSet.MaterialTypeRow GetMaterialTypeRow(int int_1)
	{
		if (Enumerable.Count(MaterialDataProvider.MaterialDataSet.MaterialType, (MaterialDataSet.MaterialTypeRow materialTypeRow_0) => materialTypeRow_0.MaterialTypeId == int_1) == 0)
		{
			return null;
		}
		return MaterialDataProvider.MaterialDataSet.MaterialType.Single((MaterialDataSet.MaterialTypeRow materialTypeRow_0) => materialTypeRow_0.MaterialTypeId == int_1);
	}

	public Dictionary<int, string> GetMaterialTypeNames(int int_1)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		DataView materialTypes = GetMaterialTypes(int_1);
		if (materialTypes != null)
		{
			foreach (DataRowView item in materialTypes)
			{
				dictionary.Add(Convert.ToInt32(item["MaterialTypeId"]), item["MaterialTypeName"] as string);
			}
		}
		return dictionary;
	}

	public Dictionary<int, string> GetMaterialTypeNames(int int_1, int int_2)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		DataView materialTypes = GetMaterialTypes(int_1, int_2);
		if (materialTypes != null)
		{
			foreach (DataRowView item in materialTypes)
			{
				dictionary.Add(Convert.ToInt32(item["MaterialTypeId"]), item["MaterialTypeName"] as string);
			}
		}
		return dictionary;
	}

	public string GetMaterialTypeName(int int_1)
	{
		MaterialDataSet.MaterialTypeRow materialTypeRow = GetMaterialTypeRow(int_1);
		if (materialTypeRow == null)
		{
			return string.Empty;
		}
		return materialTypeRow.MaterialTypeName;
	}

	public List<string> GetCuttingTypes()
	{
		return Enum.GetNames(typeof(MaterialType_CuttingType)).ToList();
	}

	public static int UpdateData()
	{
		if (materialTypeDataProvider_0 != null)
		{
			return MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialType);
		}
		return 0;
	}

	private static DataTable smethod_0()
	{
		return MaterialDataProvider.MaterialDataSet.MaterialType.GetChanges();
	}

	private static bool smethod_1()
	{
		DataTable dataTable = smethod_0();
		if (dataTable != null && dataTable.Rows.Count > 0)
		{
			return true;
		}
		return false;
	}

	public static DataView GetNewRows()
	{
		if (!smethod_1())
		{
			return null;
		}
		return new DataView(MaterialDataProvider.MaterialDataSet.MaterialType, "MaterialTypeId < 0", null, DataViewRowState.CurrentRows);
	}

	public static long GetLastMaterialTypeId()
	{
		return new MaterialType().GetLastMaterialTypeId();
	}

	[SuppressMessage("Design", "CA1031:Do not catch general exception types",
		Justification = "The legacy update API logs failures and signals them to its caller by returning null.")]
	public static DataRowCollection GetUpdatedMaterialTypes(long long_0, ref List<PairItem> list_0)
	{
		try
		{
			DataTable updateMaterialTypes = new MaterialType().GetUpdateMaterialTypes(long_0);
			if (updateMaterialTypes.Rows.Count > 0)
			{
				for (int i = 0; i < updateMaterialTypes.Rows.Count; i++)
				{
					PairItem pairItem = list_0[i];
					DataRow dataRow = updateMaterialTypes.Rows[i];
					long newValue = Convert.ToInt64(dataRow["MaterialTypeId"]);
					pairItem.NewValue = newValue;
				}
			}
			return updateMaterialTypes.Rows;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return null;
	}

	public static void Refersh()
	{
		MaterialDataProvider.ResetDataSet();
		GetMaterialTypeDataProvider();
	}

	[CompilerGenerated]
	private static long smethod_2(MaterialDataSet.MaterialThicknessRow materialThicknessRow_0)
	{
		return materialThicknessRow_0.MaterialTypeId;
	}

	[CompilerGenerated]
	private static string smethod_3(long long_0)
	{
		return long_0.ToString();
	}

	[CompilerGenerated]
	private static string smethod_4(string string_0, string string_1)
	{
		return string_0 + "," + string_1;
	}
}
