using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class StockUsedSheetInfo : StockSheetInfo, ICloneable
    {
        [CompilerGenerated]
        private StockUsedPortionInfo stockUsedPortionInfo_0;

        [CompilerGenerated]
        private double double_4;

        [CompilerGenerated]
        private double double_5;

        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [CompilerGenerated]
        private List<RemnantTextMarkInfo> list_0;

        public StockUsedPortionInfo UsedPortionInfo
        {
            [CompilerGenerated]
            get
            {
                return stockUsedPortionInfo_0;
            }
            [CompilerGenerated]
            set
            {
                stockUsedPortionInfo_0 = value;
            }
        }

        public double RemainingSheetWidth
        {
            [CompilerGenerated]
            get
            {
                return double_4;
            }
            [CompilerGenerated]
            set
            {
                double_4 = value;
            }
        }

        public double RemainingSheetHeight
        {
            [CompilerGenerated]
            get
            {
                return double_5;
            }
            [CompilerGenerated]
            set
            {
                double_5 = value;
            }
        }

        public RectangleF RemainingSheetBoundingBox
        {
            [CompilerGenerated]
            get
            {
                return rectangleF_0;
            }
            [CompilerGenerated]
            set
            {
                rectangleF_0 = value;
            }
        }

        public List<RemnantTextMarkInfo> RemnantMarkingTexts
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

        public StockUsedSheetInfo()
        {
            UsedPortionInfo = null;
        }

        public override object Clone()
        {
            StockUsedSheetInfo stockUsedSheetInfo = new();
            stockUsedSheetInfo.StockSheetInfoId = StockSheetInfoId;
            stockUsedSheetInfo.Code = Code;
            stockUsedSheetInfo.Date = Date;
            stockUsedSheetInfo.Height = Height;
            stockUsedSheetInfo.Width = Width;
            stockUsedSheetInfo.MachineId = MachineId;
            stockUsedSheetInfo.MachineName = MachineName;
            stockUsedSheetInfo.MaterialId = MaterialId;
            stockUsedSheetInfo.MaterialName = MaterialName;
            stockUsedSheetInfo.MaterialThickness = MaterialThickness;
            stockUsedSheetInfo.MaterialThicknessId = MaterialThicknessId;
            stockUsedSheetInfo.Quantity = Quantity;
            stockUsedSheetInfo.UserData = UserData;
            stockUsedSheetInfo.IsBlocked = IsBlocked;
            stockUsedSheetInfo.Cost = Cost;
            stockUsedSheetInfo.Date = Date;
            stockUsedSheetInfo.MeasurementUnit = MeasurementUnit;
            if (UsedPortionInfo != null)
            {
                stockUsedSheetInfo.UsedPortionInfo = UsedPortionInfo.Clone() as StockUsedPortionInfo;
            }
            stockUsedSheetInfo.RemainingSheetHeight = RemainingSheetHeight;
            stockUsedSheetInfo.RemainingSheetWidth = RemainingSheetWidth;
            stockUsedSheetInfo.RemainingSheetBoundingBox = new RectangleF(RemainingSheetBoundingBox.Left, RemainingSheetBoundingBox.Top, RemainingSheetBoundingBox.Width, RemainingSheetBoundingBox.Height);
            stockUsedSheetInfo.RemnantMarkingTexts = RemnantMarkingTexts;
            return stockUsedSheetInfo;
        }

        public override bool Save()
        {
            return base.Save();
        }

        public override bool Delete()
        {
            if (UsedPortionInfo != null)
            {
                UsedPortionInfo.Remove();
            }
            return base.Delete();
        }

        protected override double GetWeight()
        {
            double weight = base.GetWeight();
            if (UsedPortionInfo == null)
            {
                return weight;
            }
            MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
            double num = (MeasurementUnit != CommonEnums.eMeasurementUnit.INCH) ? materialMasterDataProvider.GetMaterialDensityMm(MaterialId) : materialMasterDataProvider.GetMaterialDensityInch(MaterialId);
            List<IDrawObject> list = ((IEnumerable<IDrawObject>)UsedPortionInfo.UsedSheetPoints.Select((List<UnitPoint> list_1) => PolyLineTool.GetPolyLine(new PolyLineParameter(list_1.ToArray())))).ToList();
            List<IDrawObject> list2 = new();
            foreach (IDrawObject item in list)
            {
                RectangleF boundingRect = item.GetBoundingRect();
                boundingRect.Inflate(0.5, 0.5);
                foreach (IDrawObject item2 in list)
                {
                    if (item != item2)
                    {
                        RectangleF boundingRect2 = item2.GetBoundingRect();
                        if (boundingRect.ContainsIn4Precision(boundingRect2))
                        {
                            list2.Add(item2);
                        }
                    }
                }
            }
            list = list.Except(list2).ToList();
            double num2 = list.Sum((IDrawObject idrawObject_0) => idrawObject_0.Area());
            double num3 = Math.Round(SheetHelper.CalculateWeight(num2, MaterialThickness, num, MeasurementUnit), 2);
            return weight - num3;
        }

    }
}
