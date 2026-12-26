using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal sealed class StockManager
    {
        private static StockManager? stockManager2;
        public static bool IsStable { get; internal set; } = true;

        public Collection<StockSheetInfo> StockSheetInfos { get; } = [];

        public static StockManager Current
        {
            get
            {
                stockManager2 ??= LoadOrCreate();
                return stockManager2;
            }
        }

        public static StockSheetInfo? SelectedSheetInfo { get; set; }

        internal StockManager()
        {
        }

        private static StockManager LoadOrCreate()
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

        public StockSheetInfo? FindStockSheetInfo(int stockSheetId)
        {
            return StockSheetInfos.FirstOrDefault(stockSheetInfo => stockSheetInfo.StockSheetInfoId == stockSheetId);
        }

        public void Save()
        {
            Validate();
            foreach (StockSheetInfo sheet in StockSheetInfos)
            {
                _ = sheet.Save();
            }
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
            stockManager2 = null;
        }

        internal void UpdateSheetInfo(List<SheetInfo> sheetInfos)
        {
            System.ArgumentNullException.ThrowIfNull(sheetInfos);
            sheetInfos.ForEach(sheetInfo =>
            {
                StockSheetInfo? stockSheetInfo = StockSheetInfos.FirstOrDefault(stockSheetInfo2 => stockSheetInfo2.StockSheetInfoId == sheetInfo.StockSheetId);
                if (stockSheetInfo != null)
                {
                    stockSheetInfo.Quantity -= sheetInfo.ReplicationCount;
                }
            });
            Save();
        }
    }
}
