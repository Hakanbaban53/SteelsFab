namespace SteelsFab.CadCam.CAM.Reports
{
    internal class NestingReportHeader
    {
        public string LogoPath { get; set; } = string.Empty;

        public string MachineName { get; set; } = string.Empty;

        public double SheetHeight { get; set; }

        public double SheetWidth { get; set; }

        public string SheetMaterial { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string SheetThickness { get; set; } = string.Empty;

        public int Repeats { get; set; }

        public string SheetAmperage { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;
    }
}
