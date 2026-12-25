namespace SteelsFab.CadCam.Shared.Core
{
    internal class OffsetLineData
    {
        private UnitPoint unitPoint_0;

        public LineTool? Line { get; set; }

        public double OffsetBy { get; set; }

        public UnitPoint OffsetSide
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }
    }
}
