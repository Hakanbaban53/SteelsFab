using System.Collections.Generic;
using System.Drawing;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.UndoRedo;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Sheets
{
    [ProtoContract]
    public partial class SheetInfo
    {
        internal const double DefaultWidth = 3000;
        internal const double DefaultHeight = 1500;
        internal const double DefaultMargin = 5;
        internal const double DefaultPartSpacing = 5;

        [ProtoMember(1)]
        private int mStockSheetId = -1;

        [ProtoMember(2)]
        public double mDistanceBetweenShapes = -1.0;

        [ProtoMember(3)]
        public int ReplicationCount { get; set; }

        [ProtoMember(4)]
        public bool IsStockSheetQtyUpdated { get; set; }

        [ProtoMember(5)]
        public string NestingGroupId { get; set; }

        [ProtoMember(6)]
        public string FileName { get; set; }

        [ProtoMember(7, AsReference = true)]
        public ICanvasLayer ActiveLayer { get; set; }

        [ProtoMember(8, AsReference = true)]
        public ICanvasLayer InformerLayer { get; set; }

        [ProtoMember(9, AsReference = true)]
        public ICanvasLayer InactiveLayer { get; set; }

        [ProtoMember(10, AsReference = true)]
        public ICanvasLayer DimensionLayer { get; set; }

        [ProtoMember(11, AsReference = true)]
        public SheetMargins SheetMargins { get; set; }

        [ProtoMember(14)]
        public SizeF SheetSize { get; set; }

        [ProtoMember(15, AsReference = true)]
        public List<IPartInfo> PartsColletion { get; set; }

        [ProtoMember(16, AsReference = true)]
        public UndoRedoBuffer UndoRedoBuffer { get; set; }

        [ProtoMember(17)]
        public UnitPoint OriginPoint { get; set; }

        public int StockSheetId
        {
            get
            {
                return mStockSheetId;
            }
            set
            {
                mStockSheetId = value;
            }
        }

        public double DistanceBetweenShapes
        {
            get
            {
                return mDistanceBetweenShapes;
            }
            set
            {
                mDistanceBetweenShapes = value;
            }
        }
    }
}
