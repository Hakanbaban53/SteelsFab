using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.Data.Providers;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class StockUsedSheetInfo : StockSheetInfo, ICloneable
    {
        private RectangleF rectangleF;

        public StockUsedPortionInfo? UsedPortionInfo { get; set; }

        public double RemainingSheetWidth { get; set; }

        public double RemainingSheetHeight { get; set; }

        public RectangleF RemainingSheetBoundingBox
        {
            get => rectangleF;
            set => rectangleF = value;
        }

        public List<RemnantTextMarkInfo>? RemnantMarkingTexts { get; set; }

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
            List<IDrawObject> list = [.. (IEnumerable<IDrawObject>)UsedPortionInfo.UsedSheetPoints.Select(unitPoints => PolyLineTool.GetPolyLine(new PolyLineParameter([.. unitPoints])))];
            List<IDrawObject> drawObjects = [];
            foreach (IDrawObject item in list)
            {
                RectangleF boundingRect = item.GetBoundingRect();
                boundingRect.Inflate(0.5, 0.5);
                foreach (IDrawObject drawObject in list)
                {
                    if (item != drawObject)
                    {
                        RectangleF otherBoundingRect = drawObject.GetBoundingRect();
                        if (boundingRect.ContainsIn4Precision(otherBoundingRect))
                        {
                            drawObjects.Add(drawObject);
                        }
                    }
                }
            }
            list = [.. list.Except(drawObjects)];
            double area = list.Sum(otherDrawObject => otherDrawObject.Area());
            double roundedWeight = Math.Round(SheetHelper.CalculateWeight(area, MaterialThickness, num, MeasurementUnit), 2);
            return weight - roundedWeight;
        }

    }
}
