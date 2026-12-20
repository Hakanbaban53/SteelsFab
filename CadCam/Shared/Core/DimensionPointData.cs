using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class DimensionPointData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public CommonEnums.DrawingObjectPointType PointType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint Point
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        public DimensionPointData(CommonEnums.DrawingObjectPointType drawingObjectPointType_1, UnitPoint unitPoint_1)
        {
            PointType = drawingObjectPointType_1;
            Point = unitPoint_1;
        }
    }
}
