using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class LoopDetails
    {
        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_1;

        [CompilerGenerated]
        private IDrawObject idrawObject_2;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public IDrawObject FirstLoopObject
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

        public IDrawObject LastLoopObject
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

        public IDrawObject CuttingObject
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_2;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_2 = value;
            }
        }

        public List<IDrawObject> Loop
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public int Index
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public UnitPoint MeetPoint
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
    }
}
