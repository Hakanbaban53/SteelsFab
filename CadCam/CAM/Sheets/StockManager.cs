using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using SteelsCAM.CadCam.CAM.Sheets;

namespace SteelsCAM.CadCam
{
    public class StockManager
    {
        [XmlIgnore]
        private static StockManager? stockManager_0;
        [XmlIgnore]
        public static bool IsStable = true;

        [field: CompilerGenerated]
        public List<StockSheetInfo> StockSheetInfos
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static StockManager Current
        {
            get
            {
                stockManager_0 ??= smethod_0();
                return stockManager_0;
            }
        }

        [field: XmlIgnore]
        public static StockSheetInfo SelectedSheetInfo { get; set; }

        private StockManager()
        {
            StockSheetInfos = [];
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

        public void AddStockSheet(StockSheetInfo stockSheetInfo1)
        {
            StockSheetInfos.Add(stockSheetInfo1);
        }

        public StockSheetInfo FindStockSheetInfo(int int0)
        {
            return StockSheetInfos.FirstOrDefault(stockSheetInfo_0 => stockSheetInfo_0.StockSheetInfoId == int0);
        }

        public void Save()
        {
            Validate();
            StockSheetInfos.ForEach(stockSheetInfo_1 =>
            {
                _ = stockSheetInfo_1.Save();
            });
            StockHelper.SaveStockManager(this);
        }

        public static void Validate()
        {
        }

        public static StockSheetInfo GetStockSheetInfo(ref int int0)
        {
            if (SelectedSheetInfo != null)
            {
                StockUsedSheetInfo? stockUsedSheetInfo = SelectedSheetInfo as StockUsedSheetInfo;
                StockSheetInfo? stockSheetInfo = null;
                if (stockUsedSheetInfo == null)
                {
                    stockSheetInfo = SelectedSheetInfo;
                }
                if (stockUsedSheetInfo != null && stockUsedSheetInfo.Quantity > 0)
                {
                    if (SelectedSheetInfo.Quantity >= int0)
                    {
                        SelectedSheetInfo.Quantity -= int0;
                    }
                    else
                    {
                        int0 = SelectedSheetInfo.Quantity;
                        SelectedSheetInfo.Quantity = 0;
                    }
                }
                else if (stockSheetInfo.Quantity == 0)
                {
                    int0 = 1;
                    SelectedSheetInfo = stockSheetInfo;
                }
                else if (stockSheetInfo.Quantity >= int0)
                {
                    stockSheetInfo.Quantity -= int0;
                    SelectedSheetInfo = stockSheetInfo;
                }
                else
                {
                    int0 = stockSheetInfo.Quantity;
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

        public void UpdateSheetInfo(List<SheetInfo> list1)
        {
            System.ArgumentNullException.ThrowIfNull(list1);
            list1.ForEach(sheetInfo_0 =>
            {
                StockSheetInfo? stockSheetInfo = StockSheetInfos.Find(stockSheetInfo_0 => stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId);
                if (stockSheetInfo != null)
                {
                    stockSheetInfo.Quantity -= sheetInfo_0.ReplicationCount;
                }
            });
            Save();
        }
    }
}
