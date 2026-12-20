using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class EllipseWithWidthHeight
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [LocalizedDescription("ENTER_THE_SIZE_OF_THE_ELLIPSE")]
        [LocCategory("Size")]
        [LocalizedDisplayName("Height")]
        public double Height
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        [LocalizedDescription("ENTER_THE_SIZE_OF_THE_ELLIPSE")]
        [LocalizedDisplayName("Width")]
        [LocCategory("Size")]
        public double Width
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        [Browsable(false)]
        [LocalizedDisplayName("StartPoint")]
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

        public EllipseWithWidthHeight()
        {
            Height = 50.0;
            Width = 100.0;
            StartPoint = new UnitPoint(0.0, 0.0);
        }

        public EllipseWithWidthHeight(UnitPoint unitPoint_1, double double_2, double double_3)
        {
            Height = double_3;
            Width = double_2;
            StartPoint = unitPoint_1;
        }
    }
}
