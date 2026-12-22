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
        public static bool IsStable { get; internal set; } = true;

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
                stockManager_0 ??= Smethod0();
                return stockManager_0;
            }
        }

        [field: XmlIgnore]
        public static StockSheetInfo? SelectedSheetInfo { get; set; }

        private StockManager()
        {
            StockSheetInfos = [];
        }

        private static StockManager Smethod0()
        {
            IsStable = false;
            StockManager? stockManager = StockHelper.GetStockManager();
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

        public StockSheetInfo? FindStockSheetInfo(int int0)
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

        public static StockSheetInfo? GetStockSheetInfo()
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
