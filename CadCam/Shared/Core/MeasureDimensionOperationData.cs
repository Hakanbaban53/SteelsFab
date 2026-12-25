using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class MeasureDimensionOperationData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        [LocalizedDisplayName("Point1")]
        public UnitPoint Point1
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [LocalizedDisplayName("Point2")]
        public UnitPoint Point2
        {
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
            set => unitPoint_1 = value;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("Object1")]
        public IDrawObject? Object1
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("Object2")]
        public IDrawObject? Object2
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.DimensionType DimensionType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
