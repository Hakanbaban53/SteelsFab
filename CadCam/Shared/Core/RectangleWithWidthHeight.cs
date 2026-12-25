using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class RectangleWithWidthHeight
    {
        private UnitPoint unitPoint_0;

        [LocCategory("Size")]
        [LocalizedDisplayName("Height")]
        public double Height { get; set; }

        [LocalizedDisplayName("Width")]
        [LocCategory("Size")]
        public double Width { get; set; }

        [LocalizedDisplayName("Angle")]
        public double Angle { get; set; }

        [Browsable(false)]
        [LocalizedDisplayName("StartPoint")]
        public UnitPoint StartPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public RectangleWithWidthHeight()
        {
            Height = 100.0;
            Width = 100.0;
            Angle = 0.0;
            StartPoint = new UnitPoint(0.0, 0.0);
        }

        public RectangleWithWidthHeight(UnitPoint unitPoint1)
        {
            Height = 100.0;
            Width = 100.0;
            Angle = 0.0;
            StartPoint = unitPoint1;
        }
    }
}
