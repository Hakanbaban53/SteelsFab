using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class LineInputDialog
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [Browsable(false)]
        [LocalizedDescription("Start_Point_of_Line")]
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

        [LocalizedDisplayName("Angle")]
        public double Angle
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

        [LocalizedDisplayName("Length")]
        public double Length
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

        public LineInputDialog(UnitPoint unitPoint_1)
        {
            StartPoint = unitPoint_1;
            Angle = 0.0;
            Length = 100.0;
        }
    }
}
