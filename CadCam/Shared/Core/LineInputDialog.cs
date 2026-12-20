using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class LineInputDialog
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [Browsable(false)]
        [LocalizedDescription("Start_Point_of_Line")]
        [LocalizedDisplayName("StartPoint")]
        public UnitPoint StartPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("Angle")]
        public double Angle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("Length")]
        public double Length
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public LineInputDialog(UnitPoint unitPoint_1)
        {
            StartPoint = unitPoint_1;
            Angle = 0.0;
            Length = 100.0;
        }
    }
}
