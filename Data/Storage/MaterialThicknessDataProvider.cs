using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Data.Providers;

public class MaterialThicknessDataProvider
{
	[CompilerGenerated]
	private sealed class Class182
	{
		public int int_0;

		public bool method_0(MaterialDataSet.MaterialThicknessRow materialThicknessRow_0)
		{
			return materialThicknessRow_0.MaterialThicknessId == int_0;
		}

		public bool method_1(MaterialDataSet.MaterialThicknessRow materialThicknessRow_0)
		{
			return materialThicknessRow_0.MaterialThicknessId == int_0;
		}
	}

	private int int_0 = -1;

	private int int_1 = -1;

	private static MaterialThicknessDataProvider materialThicknessDataProvider_0;

	public static MaterialThicknessDataProvider GetMaterialThicknessDataProvider()
	{
		if (materialThicknessDataProvider_0 == null)
		{
			materialThicknessDataProvider_0 = new MaterialThicknessDataProvider();
		}
		return materialThicknessDataProvider_0;
	}

	private MaterialThicknessDataProvider()
	{
		MaterialDataProvider.MaterialDataSet.MaterialThickness.TableNewRow += method_0;
	}

	private void method_0(object sender, DataTableNewRowEventArgs e)
	{
		if (e.Row is MaterialDataSet.MaterialThicknessRow materialThicknessRow && materialThicknessRow.IsMaterialIdNull())
		{
			materialThicknessRow.MaterialId = int_0;
			materialThicknessRow.MaterialTypeId = int_1;
			materialThicknessRow.ArcVoltage = 1L;
			materialThicknessRow.CuttingSpeed = 1000L;
			materialThicknessRow.GasFlow = 1.0;
			materialThicknessRow.Offset = 1.0;
			materialThicknessRow.PeircingTime = 10.0;
			materialThicknessRow.Thickness = 1.0;
			materialThicknessRow.TorchPiercingHeight = 0.0;
			materialThicknessRow.TorchCuttingHeight = 0.0;
			materialThicknessRow.MicrojointThickness = 0.0;
		}
	}

	private void method_1(object object_0, MaterialDataSet.MaterialThicknessRowChangeEvent materialThicknessRowChangeEvent_0)
	{
		MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialThickness);
	}

	public static void Update()
	{
		if (materialThicknessDataProvider_0 != null)
		{
			MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialThickness);
		}
	}

	public static void Flush()
	{
		materialThicknessDataProvider_0 = null;
	}

	public DataView GetMaterialThicknesses(int int_2, int int_3)
	{
		int_0 = int_2;
		int_1 = int_3;
		DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
		defaultView.RowFilter = $"MaterialId={int_2} AND MaterialTypeId={int_3} ";
		return defaultView;
	}

	public static void ResetDataView()
	{
		MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView.RowFilter = string.Empty;
	}

	public DataView GetMaterialThicknesses(int int_2)
	{
		if (int_2 < 0)
		{
			return null;
		}
		int_0 = int_2;
		int_1 = -1;
		DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
		defaultView.RowFilter = $"MaterialId={int_2}";
		defaultView.Sort = "Thickness Asc";
		return defaultView;
	}

	public DataView GetMaterialThickness(int int_2)
	{
		if (int_2 < 0)
		{
			return null;
		}
		int_0 = -1;
		int_1 = -1;
		DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
		defaultView.RowFilter = $"MaterialThicknessId={int_2}";
		return defaultView;
	}

	public MaterialDataSet.MaterialThicknessRow GetMaterialThicknessesRow(int int_2, int int_3)
	{
		if (int_2 >= 0 && int_3 >= 0)
		{
			string filterExpression = $"MaterialId={int_2} AND MaterialTypeId={int_3} ";
			DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialThickness.Select(filterExpression);
			if (array.Length > 0)
			{
				return array[0] as MaterialDataSet.MaterialThicknessRow;
			}
			MaterialDataSet.MaterialThicknessRow materialThicknessRow = MaterialDataProvider.MaterialDataSet.MaterialThickness.NewMaterialThicknessRow();
			materialThicknessRow.Thickness = 0.0;
			materialThicknessRow.MaterialId = -1L;
			materialThicknessRow.MaterialThicknessId = -1L;
			materialThicknessRow.MaterialTypeId = -1L;
			materialThicknessRow.Offset = 0.0;
			materialThicknessRow.TorchCuttingHeight = 0.0;
			materialThicknessRow.TorchPiercingHeight = 0.0;
			materialThicknessRow.MicrojointThickness = 0.0;
			return materialThicknessRow;
		}
		return null;
	}

	public DataView GetMaterialThicknessesAll()
	{
		return MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
	}

	public Dictionary<int, double> GetMaterialThicknessValues(int int_2, int int_3)
	{
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		DataView materialThicknesses = GetMaterialThicknesses(int_2, int_3);
		if (materialThicknesses != null)
		{
			foreach (DataRowView item in materialThicknesses)
			{
				dictionary.Add(int.Parse(item["MaterialThicknessId"].ToString()), double.Parse(item["Thickness"].ToString()));
			}
		}
		return dictionary;
	}

	public Dictionary<int, double> GetMaterialThicknessValues(int int_2)
	{
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		DataView materialThicknesses = GetMaterialThicknesses(int_2);
		if (materialThicknesses != null)
		{
			foreach (DataRowView item in materialThicknesses)
			{
				if (!dictionary.ContainsValue(double.Parse(item["Thickness"].ToString())))
				{
					dictionary.Add(int.Parse(item["MaterialThicknessId"].ToString()), double.Parse(item["Thickness"].ToString()));
				}
			}
		}
		return dictionary;
	}

	public Dictionary<int, double> GetMaterialThicknessValue(int int_2)
	{
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		DataView materialThickness = GetMaterialThickness(int_2);
		if (materialThickness != null)
		{
			foreach (DataRowView item in materialThickness)
			{
				dictionary.Add(int.Parse(item["MaterialThicknessId"].ToString()), double.Parse(item["Thickness"].ToString()));
			}
		}
		return dictionary;
	}

	public int GetMaterialArcVoltage(int int_2)
	{
		MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int_2);
		if (materialThicknessRow != null && !materialThicknessRow.IsArcVoltageNull())
		{
			return (int)materialThicknessRow.ArcVoltage;
		}
		return 0;
	}

	public double GetMaterialGasFlow(int int_2)
	{
		MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int_2);
		if (materialThicknessRow != null && !materialThicknessRow.IsGasFlowNull())
		{
			return materialThicknessRow.GasFlow;
		}
		return 0.0;
	}

	public double GetOxygen(int int_2)
	{
		MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int_2);
		if (materialThicknessRow != null && !materialThicknessRow.IsOxygenNull())
		{
			return materialThicknessRow.Oxygen;
		}
		return 0.0;
	}

	public double GetPropane(int int_2)
	{
		MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int_2);
		if (materialThicknessRow != null && !materialThicknessRow.IsPropaneNull())
		{
			return materialThicknessRow.Propane;
		}
		return 0.0;
	}

	public double GetCuttingSpeed(int int_2)
	{
		MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int_2);
		if (materialThicknessRow != null && !materialThicknessRow.IsCuttingSpeedNull())
		{
			return materialThicknessRow.CuttingSpeed;
		}
		return 0.0;
	}

	private MaterialDataSet.MaterialThicknessRow method_2(int int_2)
	{
		if (Enumerable.Count(MaterialDataProvider.MaterialDataSet.MaterialThickness, (MaterialDataSet.MaterialThicknessRow materialThicknessRow_0) => materialThicknessRow_0.MaterialThicknessId == int_2) == 0)
		{
			return null;
		}
		return MaterialDataProvider.MaterialDataSet.MaterialThickness.Single((MaterialDataSet.MaterialThicknessRow materialThicknessRow_0) => materialThicknessRow_0.MaterialThicknessId == int_2);
	}

	public static int UpdateData()
	{
		if (materialThicknessDataProvider_0 != null)
		{
			return MaterialDataProvider.Save(MaterialDataProvider.MaterialDataSet.MaterialThickness);
		}
		return 0;
	}

	public static DataView GetNewRows()
	{
		if (!smethod_1())
		{
			return null;
		}
		return new DataView(MaterialDataProvider.MaterialDataSet.MaterialThickness, "MaterialThicknessId < 0", null, DataViewRowState.CurrentRows);
	}

	public static int GetLastMaterialThicknessId()
	{
		return new MaterialThickness().GetLastMaterialThicknessId();
	}

	public static void Refersh()
	{
		MaterialDataProvider.ResetDataSet();
		GetMaterialThicknessDataProvider();
	}

	private static DataTable smethod_0()
	{
		return MaterialDataProvider.MaterialDataSet.MaterialThickness.GetChanges();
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
}
