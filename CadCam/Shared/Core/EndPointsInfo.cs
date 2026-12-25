namespace SteelsFab.CadCam.Shared.Core
{
    internal class EndPointsInfo(UnitPoint start, UnitPoint end)
    {
        private UnitPoint startPoint = start;

        private UnitPoint endPoint = end;

        public UnitPoint StartPoint
        {
            get => startPoint; set => startPoint = value;
        }

        public UnitPoint EndPoint
        {
            get => endPoint; set => endPoint = value;
        }
    }
}
