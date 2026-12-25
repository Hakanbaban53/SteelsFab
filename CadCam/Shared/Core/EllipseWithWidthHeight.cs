using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class EllipseWithWidthHeight
    {
        private UnitPoint unitPoint_0;

        [LocalizedDescription("ENTER_THE_SIZE_OF_THE_ELLIPSE")]
        [LocCategory("Size")]
        [LocalizedDisplayName("Height")]
        public double Height { get; set; }

        [LocalizedDescription("ENTER_THE_SIZE_OF_THE_ELLIPSE")]
        [LocalizedDisplayName("Width")]
        [LocCategory("Size")]
        public double Width { get; set; }

        [Browsable(false)]
        [LocalizedDisplayName("StartPoint")]
        public UnitPoint StartPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public EllipseWithWidthHeight()
        {
            Height = 50.0;
            Width = 100.0;
            StartPoint = new UnitPoint(0.0, 0.0);
        }

        public EllipseWithWidthHeight(UnitPoint unitPoint1, double double2, double double3)
        {
            Height = double3;
            Width = double2;
            StartPoint = unitPoint1;
        }
    }
}
