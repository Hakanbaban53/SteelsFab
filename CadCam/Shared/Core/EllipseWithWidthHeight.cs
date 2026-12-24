using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class EllipseWithWidthHeight
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        [LocalizedDescription("ENTER_THE_SIZE_OF_THE_ELLIPSE")]
        [LocCategory("Size")]
        [LocalizedDisplayName("Height")]
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDescription("ENTER_THE_SIZE_OF_THE_ELLIPSE")]
        [LocalizedDisplayName("Width")]
        [LocCategory("Size")]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [Browsable(false)]
        [LocalizedDisplayName("StartPoint")]
        public UnitPoint StartPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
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
