using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SteelsCAM.Data.Model;
using CommonHelpers;

namespace SteelsCAM.Data.Providers;

public class MachineMasterDataProvider
{
	private const string MachineId = "MachineId";

	private const string MachineType = "MachineType";

	private const string IsEnable = "IsEnable";

	private static MachineMasterDataProvider machineMasterDataProvider_0;

	public static MachineMasterDataProvider GetMachineMasterDataProvider()
	{
		if (machineMasterDataProvider_0 == null)
		{
			machineMasterDataProvider_0 = new MachineMasterDataProvider();
		}
		return machineMasterDataProvider_0;
	}

	private MachineMasterDataProvider()
	{
		MaterialDataProvider.MaterialDataSet.MachineMaster.TableNewRow += method_0;
	}

	private void method_0(object sender, DataTableNewRowEventArgs e)
	{
		if (e.Row is MaterialDataSet.MachineMasterRow machineMasterRow)
		{
			machineMasterRow.MachineType = "MachineType";
			machineMasterRow.IsEnable = true;
		}
	}

	private void method_1(object object_0, MaterialDataSet.MachineMasterRowChangeEvent machineMasterRowChangeEvent_0)
	{
		MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MachineMaster);
	}

	public static void Update()
	{
		if (machineMasterDataProvider_0 != null)
		{
			MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MachineMaster);
		}
	}

	public static int UpdateData()
	{
		if (machineMasterDataProvider_0 != null)
		{
			return MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MachineMaster);
		}
		return 0;
	}

	public static void Flush()
	{
		machineMasterDataProvider_0 = null;
	}

	public DataView GetMachineMasters()
	{
		if (MaterialDataProvider.MaterialDataSet.MachineMaster.DefaultView.Count == 0)
		{
		}
		return MaterialDataProvider.MaterialDataSet.MachineMaster.DefaultView;
	}

	public string GetMachineType(int int_0)
	{
		DataRow[] array = MaterialDataProvider.MaterialDataSet.MachineMaster.Select("MachineId =" + int_0);
		if (array.Count() == 0)
		{
			return string.Empty;
		}
		return (array[0] as MaterialDataSet.MachineMasterRow).MachineType;
	}

	public Dictionary<int, string> GetMachineMastersMachineNames()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		DataView machineMasters = GetMachineMasters();
		foreach (DataRowView item in machineMasters)
		{
			if ((bool)item["IsEnable"])
			{
				dictionary.Add(Convert.ToInt32(item["MachineId"]), item["MachineType"] as string);
			}
		}
		return dictionary;
	}

	public static long GetlastInsertedRow()
	{
		return GetLastMachineId();
	}

	public static DataTable GetNewRows()
	{
		return MaterialDataProvider.MaterialDataSet.MachineMaster.GetChanges();
	}

	public static DataView GetNewMachines1()
	{
		DataView defaultView = MaterialDataProvider.MaterialDataSet.MachineMaster.DefaultView;
		defaultView.RowFilter = $"MachineId <= {-1}";
		defaultView.AllowNew = true;
		return defaultView;
	}

	public static DataRow[] GetNewMachinesAfterUpdate(long long_0, ref List<PairItem> list_0)
	{
		Refersh();
		DataRow[] array = MaterialDataProvider.MaterialDataSet.MachineMaster.Select("MachineId >" + long_0);
		if (array.Count() > 0)
		{
			for (int i = 0; i < array.Count(); i++)
			{
				PairItem pairItem = list_0[i];
				DataRow dataRow = array[i];
				long newValue = Convert.ToInt64(dataRow["MachineId"]);
				pairItem.NewValue = newValue;
			}
		}
		return array;
	}

	[SuppressMessage("Design", "CA1031:Do not catch general exception types",
		Justification = "The legacy update API logs failures and signals them to its caller by returning null.")]
	public static DataRowCollection GetUpdateMachines(long long_0, ref List<PairItem> list_0)
	{
		try
		{
			DataTable updateMachines = new MachineMaster().GetUpdateMachines(long_0);
			if (updateMachines.Rows.Count > 0)
			{
				for (int i = 0; i < updateMachines.Rows.Count; i++)
				{
					PairItem pairItem = list_0[i];
					DataRow dataRow = updateMachines.Rows[i];
					long newValue = Convert.ToInt64(dataRow["MachineId"]);
					pairItem.NewValue = newValue;
				}
			}
			return updateMachines.Rows;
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
		GetMachineMasterDataProvider();
	}

	public static void ResetDataView()
	{
		MaterialDataProvider.MaterialDataSet.MachineMaster.DefaultView.RowFilter = string.Empty;
	}

	public static long GetLastMachineId()
	{
		return new MachineMaster().GetLastMachineId();
	}

	public static long GetLastMachineId1()
	{
		return GetLastMachineId();
	}
}
