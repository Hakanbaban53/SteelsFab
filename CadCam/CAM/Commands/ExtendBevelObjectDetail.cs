using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class ExtendBevelObjectDetail
    {
        [CompilerGenerated]
        private BevelCuttingType bevelCuttingType_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        [CompilerGenerated]
        private bool bool_0;

        public BevelCuttingType BevelCuttingType
        {
            [CompilerGenerated]
            get
            {
                return bevelCuttingType_0;
            }
            [CompilerGenerated]
            set
            {
                bevelCuttingType_0 = value;
            }
        }

        public IDrawObject Object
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

        public UnitPoint FixedPoint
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

        public UnitPoint MovingPoint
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

        public bool IsMovingPointStartPoint
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }
    }
}
