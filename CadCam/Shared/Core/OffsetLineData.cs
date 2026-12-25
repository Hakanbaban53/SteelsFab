namespace SteelsFab.CadCam.Shared.Core
{
    internal class OffsetLineData
    {
        private UnitPoint unitPoint;

        public LineTool? Line { get; set; }

        public double OffsetBy { get; set; }

        public UnitPoint OffsetSide
        {
            get => unitPoint;
            set => unitPoint = value;
        }
    }
}
