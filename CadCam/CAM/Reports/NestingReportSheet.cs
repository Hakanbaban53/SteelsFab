using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal class NestingReportSheet
    {
        public required string Nesting { get; init; }

        public double LeftMargin { get; set; }

        public double BottomMargin { get; set; }

        public double RightMargin { get; set; }

        public double TopMargin { get; set; }

        public double DistanceBetweenShapes { get; set; }

        public double SheetWeight { get; set; }

        public double TotalPartsWeight { get; set; }

        public double TotalWasteWeight { get; set; }

        public double CuttingLength { get; set; }

        public TimeSpan TotalCuttingTime { get; set; }

        public int PiercingNo { get; set; }

        public TimeSpan RapidTraversingTime { get; set; }

        public TimeSpan CycleTime { get; set; }

        public TimeSpan PiercingTime { get; set; }

        public TimeSpan LeadInLeadOutTime { get; set; }

        public TimeSpan MarkingTime { get; set; }

        public IReadOnlyList<PartInfo> Parts { get; init; } = [];

        public IReadOnlyList<PartInfo> BevelSummary { get; internal set; } = [];

        public string EssiFileName { get; set; } = string.Empty;

        public double SheetHeight { get; set; }

        public double SheetWidth { get; set; }

        public double UsedLength { get; set; }

        public double UsedWidth { get; set; }

        public IReadOnlyList<string> ShapesImgFilePaths { get; init; } = [];

        public int SheetRepeatCount { get; set; }

        public string CurrencyCulture { get; set; } = "en-US";

        public double CuttingCost { get; set; }

        public double MetalCost { get; set; }

        public double ScrapMetalCost { get; set; }

        public double TotalCuttingCost { get; set; }

        public double CuttingSpeed { get; set; }

        public CommonEnums.EMeasurementUnit MeasurementUnit { get; set; }

        public TimeSpan TotalPartCuttingTime { get; set; }

        public ExtraTime ExtraTime { get; init; } = new();

        internal List<string> BarcodeImgFilePaths { get; } = [];

        public double MarkingCuttingLength { get; set; }
    }
}
