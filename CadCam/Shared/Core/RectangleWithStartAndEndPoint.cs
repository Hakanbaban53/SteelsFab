using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class RectangleWithStartAndEndPoint
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        public UnitPoint StartPoint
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

        public UnitPoint EndPoint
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

        public RectangleWithStartAndEndPoint(UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            StartPoint = unitPoint_2;
            EndPoint = unitPoint_3;
        }

        public RectangleWithStartAndEndPoint(UnitPoint unitPoint_2)
        {
            StartPoint = unitPoint_2;
            EndPoint = new UnitPoint(0.0, 0.0);
        }

        public RectangleWithStartAndEndPoint()
        {
            StartPoint = new UnitPoint(0.0, 0.0);
            EndPoint = new UnitPoint(0.0, 0.0);
        }
    }
}
