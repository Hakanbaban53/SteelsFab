using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.Data.Providers;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class StockUsedSheetInfo : StockSheetInfo, ICloneable
    {
        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [field: CompilerGenerated]
        public StockUsedPortionInfo? UsedPortionInfo
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double RemainingSheetWidth
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double RemainingSheetHeight
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public RectangleF RemainingSheetBoundingBox
        {
            [CompilerGenerated]
            get => rectangleF_0; [CompilerGenerated]
            set => rectangleF_0 = value;
        }

        [field: CompilerGenerated]
        public List<RemnantTextMarkInfo>? RemnantMarkingTexts
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public StockUsedSheetInfo()
        {
            UsedPortionInfo = null;
        }

        public override object Clone()
        {
            StockUsedSheetInfo stockUsedSheetInfo = new()
            {
                StockSheetInfoId = StockSheetInfoId,
                Code = Code,
                Date = Date,
                Height = Height,
                Width = Width,
                MachineId = MachineId,
                MachineName = MachineName,
                MaterialId = MaterialId,
                MaterialName = MaterialName,
                MaterialThickness = MaterialThickness,
                MaterialThicknessId = MaterialThicknessId,
                Quantity = Quantity,
                UserData = UserData,
                IsBlocked = IsBlocked,
                Cost = Cost
            };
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
                _ = StockUsedPortionInfo.Remove();
            }
            return base.Delete();
        }

        protected override double ComputeWeight()
        {
            double weight = base.ComputeWeight();
            if (UsedPortionInfo == null)
            {
                return weight;
            }
            MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
            double num = (MeasurementUnit != CommonEnums.EMeasurementUnit.INCH) ? MaterialMasterDataProvider.GetMaterialDensityMm(MaterialId) : MaterialMasterDataProvider.GetMaterialDensityInch(MaterialId);
            List<IDrawObject> list = [.. (IEnumerable<IDrawObject>)UsedPortionInfo.UsedSheetPoints.Select(list_1 => PolyLineTool.GetPolyLine(new PolyLineParameter([.. list_1])))];
            List<IDrawObject> list2 = [];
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
            list = [.. list.Except(list2)];
            double num2 = list.Sum(idrawObject_0 => idrawObject_0.Area());
            double num3 = Math.Round(SheetHelper.CalculateWeight(num2, MaterialThickness, num, MeasurementUnit), 2);
            return weight - num3;
        }

    }
}
