using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class StartPointEndPointPair
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        public UnitPoint StartPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        public UnitPoint EndPoint
        {
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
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
