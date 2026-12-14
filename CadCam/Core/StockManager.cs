using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using SteelsCAM.CadCam.CAM.Sheets;

namespace SteelsCAM.CadCam;

public class StockManager
{
	[CompilerGenerated]
	private sealed class Class753
	{
		public int int_0;

		public bool method_0(StockSheetInfo stockSheetInfo_0)
		{
			return stockSheetInfo_0.StockSheetInfoId == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class754
	{
		public SheetInfo sheetInfo_0;

		public bool method_0(StockSheetInfo stockSheetInfo_0)
		{
			return stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId;
		}
	}

	[CompilerGenerated]
	private sealed class Class755
	{
		public SheetInfo sheetInfo_0;

		public bool method_0(StockSheetInfo stockSheetInfo_0)
		{
			return stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId;
		}
	}

	[XmlIgnore]
	private static StockManager stockManager_0;

	[XmlIgnore]
	private static StockSheetInfo stockSheetInfo_0;

	[XmlIgnore]
	public static bool IsStable = true;

	[CompilerGenerated]
	private List<StockSheetInfo> list_0;

	[CompilerGenerated]
	private static Action<StockSheetInfo> action_0;

	public List<StockSheetInfo> StockSheetInfos
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public static StockManager Current
	{
		get
		{
			if (stockManager_0 == null)
			{
				stockManager_0 = smethod_0();
			}
			return stockManager_0;
		}
	}

	public static StockSheetInfo SelectedSheetInfo
	{
		get
		{
			return stockSheetInfo_0;
		}
		set
		{
			stockSheetInfo_0 = value;
		}
	}

	private StockManager()
	{
		StockSheetInfos = new List<StockSheetInfo>();
	}

	private static StockManager smethod_0()
	{
		IsStable = false;
		StockManager stockManager = StockHelper.GetStockManager();
		if (stockManager == null)
		{
			return new StockManager();
		}
		IsStable = true;
		return stockManager;
	}

	private void method_0()
	{
		for (int i = 0; i < StockSheetInfos.Count; i++)
		{
			StockSheetInfo stockSheetInfo = StockSheetInfos[i];
			if (stockSheetInfo.Quantity == 0)
			{
				StockSheetInfos.RemoveAt(i);
				i--;
			}
		}
	}

	public void AddStockSheet(StockSheetInfo stockSheetInfo_1)
	{
		StockSheetInfos.Add(stockSheetInfo_1);
	}

	public StockSheetInfo FindStockSheetInfo(int int_0)
	{
		return StockSheetInfos.FirstOrDefault((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId == int_0);
	}

	public void Save()
	{
		Validate();
		StockSheetInfos.ForEach((StockSheetInfo stockSheetInfo_1) =>
		{
			stockSheetInfo_1.Save();
		});
		StockHelper.SaveStockManager(this);
	}

	public void Validate()
	{
	}

	public static StockSheetInfo GetStockSheetInfo(ref int int_0)
	{
		if (SelectedSheetInfo != null)
		{
			StockUsedSheetInfo stockUsedSheetInfo = SelectedSheetInfo as StockUsedSheetInfo;
			StockSheetInfo stockSheetInfo = null;
			if (stockUsedSheetInfo == null)
			{
				stockSheetInfo = SelectedSheetInfo;
			}
			if (stockUsedSheetInfo != null && stockUsedSheetInfo.Quantity > 0)
			{
				if (SelectedSheetInfo.Quantity >= int_0)
				{
					SelectedSheetInfo.Quantity -= int_0;
				}
				else
				{
					int_0 = SelectedSheetInfo.Quantity;
					SelectedSheetInfo.Quantity = 0;
				}
			}
			else if (stockSheetInfo.Quantity == 0)
			{
				int_0 = 1;
				SelectedSheetInfo = stockSheetInfo;
			}
			else if (stockSheetInfo.Quantity >= int_0)
			{
				stockSheetInfo.Quantity -= int_0;
				SelectedSheetInfo = stockSheetInfo;
			}
			else
			{
				int_0 = stockSheetInfo.Quantity;
				stockSheetInfo.Quantity = 0;
				SelectedSheetInfo = stockSheetInfo;
			}
			Current.Save();
		}
		return SelectedSheetInfo;
	}

	public static StockSheetInfo GetStockSheetInfo()
	{
		if (SelectedSheetInfo != null)
		{
			Current.Save();
		}
		else
		{
			SelectedSheetInfo = null;
		}
		return SelectedSheetInfo;
	}

	public static void RemoveSelection()
	{
		SelectedSheetInfo = null;
	}

	public static void ReInit()
	{
		stockManager_0 = null;
	}

	public void UpdateSheetInfo(List<SheetInfo> list_1)
	{
		list_1.ForEach((SheetInfo sheetInfo_0) =>
		{
			StockSheetInfo stockSheetInfo = StockSheetInfos.Find((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId);
			if (stockSheetInfo != null)
			{
				stockSheetInfo.Quantity -= sheetInfo_0.ReplicationCount;
			}
		});
		Save();
	}

	public void UpdateSheetInfo(SheetInfo sheetInfo_0)
	{
		StockSheetInfo stockSheetInfo = StockSheetInfos.Find((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId);
		if (stockSheetInfo != null)
		{
			stockSheetInfo.Quantity -= sheetInfo_0.ReplicationCount;
			Save();
		}
	}

	[CompilerGenerated]
	private static void smethod_1(StockSheetInfo stockSheetInfo_1)
	{
		stockSheetInfo_1.Save();
	}

	[CompilerGenerated]
	private void method_1(SheetInfo sheetInfo_0)
	{
		StockSheetInfo stockSheetInfo = StockSheetInfos.Find((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId);
		if (stockSheetInfo != null)
		{
			stockSheetInfo.Quantity -= sheetInfo_0.ReplicationCount;
		}
	}
}
