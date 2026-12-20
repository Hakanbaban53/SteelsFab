using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class MeasureDimensionOperationData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_1;

        [CompilerGenerated]
        private CommonEnums.DimensionType dimensionType_0;

        [LocalizedDisplayName("Point1")]
        public UnitPoint Point1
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

        [LocalizedDisplayName("Point2")]
        public UnitPoint Point2
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_1;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_1 = value;
            }
        }

        [LocalizedDisplayName("Object1")]
        public IDrawObject Object1
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_0 = value;
            }
        }

        [LocalizedDisplayName("Object2")]
        public IDrawObject Object2
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_1;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_1 = value;
            }
        }

        public CommonEnums.DimensionType DimensionType
        {
            [CompilerGenerated]
            get
            {
                return dimensionType_0;
            }
            [CompilerGenerated]
            set
            {
                dimensionType_0 = value;
            }
        }
    }
}
