using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class DimensionPointData
    {
        [CompilerGenerated]
        private CommonEnums.DrawingObjectPointType drawingObjectPointType_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public CommonEnums.DrawingObjectPointType PointType
        {
            [CompilerGenerated]
            get
            {
                return drawingObjectPointType_0;
            }
            [CompilerGenerated]
            set
            {
                drawingObjectPointType_0 = value;
            }
        }

        public UnitPoint Point
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public DimensionPointData(CommonEnums.DrawingObjectPointType drawingObjectPointType_1, UnitPoint unitPoint_1)
        {
            PointType = drawingObjectPointType_1;
            Point = unitPoint_1;
        }
    }
}
