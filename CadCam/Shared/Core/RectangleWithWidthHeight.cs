using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class RectangleWithWidthHeight
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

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

        [LocalizedDisplayName("Angle")]
        public double Angle
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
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

        public RectangleWithWidthHeight()
        {
            Height = 100.0;
            Width = 100.0;
            Angle = 0.0;
            StartPoint = new UnitPoint(0.0, 0.0);
        }

        public RectangleWithWidthHeight(UnitPoint unitPoint_1)
        {
            Height = 100.0;
            Width = 100.0;
            Angle = 0.0;
            StartPoint = unitPoint_1;
        }
    }
}
