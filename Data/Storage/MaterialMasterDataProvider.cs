using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SteelsCAM.Data.Model;
using CommonHelpers;

namespace SteelsCAM.Data.Providers;

public class MaterialMasterDataProvider
{
	private int int_0 = -1;

	private static MaterialMasterDataProvider materialMasterDataProvider_0;

	public static MaterialMasterDataProvider GetMaterialMasterDataProvider()
	{
		if (materialMasterDataProvider_0 == null)
		{
			materialMasterDataProvider_0 = new MaterialMasterDataProvider();
		}
		return materialMasterDataProvider_0;
	}

	private MaterialMasterDataProvider()
	{
		MaterialDataProvider.MaterialDataSet.MaterialMaster.TableNewRow += method_0;
	}

	private void method_0(object sender, DataTableNewRowEventArgs e)
	{
		if (e.Row is MaterialDataSet.MaterialMasterRow materialMasterRow)
		{
			materialMasterRow.MachineId = int_0;
			materialMasterRow.MaterialName = "MaterialName";
			materialMasterRow.MaterialDensity = 1.0;
		}
	}

	private void method_1(object object_0, MaterialDataSet.MaterialMasterRowChangeEvent materialMasterRowChangeEvent_0)
	{
		MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialMaster);
	}

	public static void Update()
	{
		if (materialMasterDataProvider_0 != null)
		{
			MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialMaster);
		}
	}

	public static int UpdateData()
	{
		if (materialMasterDataProvider_0 != null)
		{
			return MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialMaster);
		}
		return 0;
	}

	public static void Flush()
	{
		materialMasterDataProvider_0 = null;
	}

	public DataView GetMaterialMasters(int int_1)
	{
		int_0 = int_1;
		DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialMaster.DefaultView;
		defaultView.RowFilter = $"MachineId={int_1}";
		defaultView.AllowNew = true;
		return defaultView;
	}

	public static void ResetDataView()
	{
		MaterialDataProvider.MaterialDataSet.MaterialMaster.DefaultView.RowFilter = string.Empty;
	}

	public double GetMaterialDensityMm(int int_1)
	{
		return MaterialDataProvider.ReadMaterialDensity(false, int_1);
	}

	public double GetMaterialDensityInch(int int_1)
	{
		return MaterialDataProvider.ReadMaterialDensity(true, int_1);
	}

	public double GetMaterialDensity(int int_1)
	{
		DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialMaster.Select("MaterialId =" + int_1);
		if (array.Count() == 0)
		{
			return 0.0;
		}
		return (array[0] as MaterialDataSet.MaterialMasterRow).MaterialDensity;
	}

	public string GetMaterialName(int int_1)
	{
		DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialMaster.Select("MaterialId =" + int_1);
		if (array.Count() == 0)
		{
			return string.Empty;
		}
		return (array[0] as MaterialDataSet.MaterialMasterRow).MaterialName;
	}

	public string GetMachineId(int int_1)
	{
		string filterExpression = "MaterialId = " + int_1;
		DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialMaster.Select(filterExpression);
		if (array.Count() == 0)
		{
			return string.Empty;
		}
		return (array[0] as MaterialDataSet.MaterialMasterRow).MachineId.ToString();
	}

	public Dictionary<int, string> GetMaterialMastersMaterialNames()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		DataView materialMasters = GetMaterialMasters(-1);
		if (materialMasters != null)
		{
			foreach (DataRowView item in materialMasters)
			{
				dictionary.Add(Convert.ToInt32(item["MaterialId"]), item["MaterialName"] as string);
			}
		}
		return dictionary;
	}

	public Dictionary<int, string> GetMaterialMasterByMachineId(int int_1)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		DataView materialMasters = GetMaterialMasters(int_1);
		if (materialMasters != null)
		{
			foreach (DataRowView item in materialMasters)
			{
				dictionary.Add(Convert.ToInt32(item["MaterialId"]), item["MaterialName"] as string);
			}
		}
		return dictionary;
	}

	public bool IsOxygen(int int_1)
	{
		string materialName = GetMaterialName(int_1);
		return materialName.StartsWith("oxy", StringComparison.InvariantCultureIgnoreCase);
	}

	public bool IsLaser(int int_1)
	{
		string materialName = GetMaterialName(int_1);
		return materialName.StartsWith("laser", StringComparison.InvariantCultureIgnoreCase);
	}

	public static DataView GetNewMaterials(long long_0 = 0L)
	{
		DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialMaster.DefaultView;
		if (long_0 == 0L)
		{
			defaultView.RowFilter = $"MaterialId<={-1}";
			defaultView.AllowNew = true;
			defaultView.AllowEdit = true;
		}
		else
		{
			defaultView.RowFilter = $"MaterialId<={-1} and MachineId = {long_0}";
			defaultView.AllowNew = true;
			defaultView.AllowEdit = true;
		}
		return defaultView;
	}

	private static DataTable smethod_0()
	{
		return MaterialDataProvider.MaterialDataSet.MaterialMaster.GetChanges();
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
		return new DataView(MaterialDataProvider.MaterialDataSet.MaterialMaster, "MaterialId < 0", null, DataViewRowState.CurrentRows);
	}

	public static void Refersh()
	{
		MaterialDataProvider.ResetDataSet();
		GetMaterialMasterDataProvider();
	}

	public static long GetLastMaterialId()
	{
		return new MaterialMaster().GetLastMaterialId();
	}

	[SuppressMessage("Design", "CA1031:Do not catch general exception types",
		Justification = "The legacy update API logs failures and signals them to its caller by returning null.")]
	public static DataRowCollection GetUpdatedMaterials(long long_0, ref List<PairItem> list_0)
	{
		try
		{
			DataTable updateMaterials = new MaterialMaster().GetUpdateMaterials(long_0);
			if (updateMaterials.Rows.Count > 0)
			{
				for (int i = 0; i < updateMaterials.Rows.Count; i++)
				{
					PairItem pairItem = list_0[i];
					DataRow dataRow = updateMaterials.Rows[i];
					long newValue = Convert.ToInt64(dataRow["MaterialId"]);
					pairItem.NewValue = newValue;
				}
			}
			return updateMaterials.Rows;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return null;
	}
}
