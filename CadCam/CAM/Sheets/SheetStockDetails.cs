using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class SheetStockDetails
    {
        public int StockSheetId { get; set; } = -1;

        public string? Code { get; set; }

        public int MaterialId { get; set; }

        public string? MaterialName { get; set; }

        public int MaterialTypeId { get; set; }

        public string? MaterialTypeName { get; set; }

        public int MaterialThicknessId { get; set; }

        public double MaterialThicknessName { get; set; }

        public double Height { get; set; }

        public double Width { get; set; }

        public int Quantity { get; set; }

        public CommonEnums.EMeasurementUnit MeasurementUnit { get; set; }

        public string? SheetFilePath { get; set; }

        internal string RequireSheetFilePath()
        {
            return SheetFilePath ?? throw new InvalidOperationException("The stored sheet has no file.");
        }

        public bool IsRemnant { get; set; }

        public int MachineId { get; set; }

        public string? MachineName { get; set; }

        public string Dimension => Width + "X" + Height;

        public string Remnant => !IsRemnant ? "" : "X";
    }
}
