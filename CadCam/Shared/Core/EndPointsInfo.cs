namespace SteelsFab.CadCam.Shared.Core
{
    internal class EndPointsInfo(UnitPoint unitPoint2, UnitPoint unitPoint3)
    {
        private UnitPoint unitPoint_0 = unitPoint2;

        private UnitPoint unitPoint_1 = unitPoint3;

        public UnitPoint StartPoint
        {
            get => unitPoint_0; set => unitPoint_0 = value;
        }

        public UnitPoint EndPoint
        {
            get => unitPoint_1; set => unitPoint_1 = value;
        }
    }
}
