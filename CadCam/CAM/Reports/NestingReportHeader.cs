using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class NestingReportHeader
    {
        public string LogoPath { get; set; } = string.Empty;

        public string MachineName { get; set; } = string.Empty;

        [field: CompilerGenerated]
        public double SheetHeight
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double SheetWidth
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public string SheetMaterial { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string SheetThickness { get; set; } = string.Empty;

        [field: CompilerGenerated]
        public int Repeats
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public int[] ArrRepeats { get; init; } = [];

        public string SheetAmperage { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;
    }
}
