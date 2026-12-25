namespace SteelsFab.CadCam.Shared.Core
{
    internal class StartPointEndPointPair
    {
        private UnitPoint unitPoint_0;

        private UnitPoint unitPoint_1;

        public UnitPoint StartPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public UnitPoint EndPoint
        {
            get => unitPoint_1;
            set => unitPoint_1 = value;
        }

        public void ChangeParameterOrder()
        {
            (EndPoint, StartPoint) = (StartPoint, EndPoint);
        }

        public bool IsConnectedAtAnyEnd(StartPointEndPointPair? other, double tolerance)
        {
            return other != null &&
                (StartPoint.IsConnected(other.StartPoint, tolerance) ||
                EndPoint.IsConnected(other.StartPoint, tolerance) ||
                StartPoint.IsConnected(other.EndPoint, tolerance) ||
                EndPoint.IsConnected(other.EndPoint, tolerance));
        }
    }
}
