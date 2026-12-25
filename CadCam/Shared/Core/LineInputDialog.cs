using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class LineInputDialog
    {
        private UnitPoint unitPoint_0;

        [Browsable(false)]
        [LocalizedDescription("Start_Point_of_Line")]
        [LocalizedDisplayName("StartPoint")]
        public UnitPoint StartPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        [LocalizedDisplayName("Angle")]
        public double Angle { get; set; }

        [LocalizedDisplayName("Length")]
        public double Length { get; set; }

        public LineInputDialog(UnitPoint unitPoint1)
        {
            StartPoint = unitPoint1;
            Angle = 0.0;
            Length = 100.0;
        }
    }
}
