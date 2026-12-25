using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class EllipseWithWidthHeight
    {
        private UnitPoint startPoint;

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
            get => startPoint;
            set => startPoint = value;
        }

        public EllipseWithWidthHeight()
        {
            Height = 50.0;
            Width = 100.0;
            StartPoint = new UnitPoint(0.0, 0.0);
        }

        public EllipseWithWidthHeight(UnitPoint startPoint, double width, double height)
        {
            Height = height;
            Width = width;
            StartPoint = startPoint;
        }
    }
}
