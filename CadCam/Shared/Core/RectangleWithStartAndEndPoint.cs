using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class RectangleWithStartAndEndPoint
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        public UnitPoint StartPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        public UnitPoint EndPoint
        {
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
            set => unitPoint_1 = value;
        }

        public RectangleWithStartAndEndPoint(UnitPoint unitPoint2, UnitPoint unitPoint3)
        {
            StartPoint = unitPoint2;
            EndPoint = unitPoint3;
        }

        public RectangleWithStartAndEndPoint(UnitPoint unitPoint2)
        {
            StartPoint = unitPoint2;
            EndPoint = new UnitPoint(0.0, 0.0);
        }

        public RectangleWithStartAndEndPoint()
        {
            StartPoint = new UnitPoint(0.0, 0.0);
            EndPoint = new UnitPoint(0.0, 0.0);
        }
    }
}
