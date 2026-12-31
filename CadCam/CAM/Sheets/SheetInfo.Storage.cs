using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Drawing;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal partial class SheetInfo
    {
        internal const double DefaultWidth = 3000;
        internal const double DefaultHeight = 1500;
        internal const double DefaultMargin = 5;
        internal const double DefaultPartSpacing = 5;
        public double mDistanceBetweenShapes = -1.0;

        public int ReplicationCount { get; set; }

        public bool IsStockSheetQtyUpdated { get; set; }

        public string? NestingGroupId { get; set; }

        public string? FileName { get; set; }

        public ICanvasLayer? ActiveLayer { get; set; }

        public ICanvasLayer? InformerLayer { get; set; }

        public ICanvasLayer? InactiveLayer { get; set; }

        public ICanvasLayer? DimensionLayer { get; set; }

        public SheetMargins? SheetMargins { get; set; }

        public SizeF SheetSize { get; set; }

        public List<IPartInfo>? PartsColletion { get; set; }

        public UndoRedoBuffer? UndoRedoBuffer { get; set; }

        public UnitPoint OriginPoint { get; set; }

        public int StockSheetId { get; set; } = -1;

        public double DistanceBetweenShapes
        {
            get => mDistanceBetweenShapes; set => mDistanceBetweenShapes = value;
        }
    }
}
