using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class DimensionPointData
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

        public DimensionPointData(CommonEnums.DrawingObjectPointType drawingObjectPointType1, UnitPoint unitPoint1)
        {
            PointType = drawingObjectPointType1;
            Point = unitPoint1;
        }
    }
}
