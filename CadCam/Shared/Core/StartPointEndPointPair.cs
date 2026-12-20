using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class StartPointEndPointPair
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

        public bool IsConnectedAtAnyEnd(StartPointEndPointPair startPointEndPointPair0, double double0)
        {
            return StartPoint.IsConnected(startPointEndPointPair0.StartPoint, double0) || EndPoint.IsConnected(startPointEndPointPair0.StartPoint, double0) || StartPoint.IsConnected(startPointEndPointPair0.EndPoint, double0) || EndPoint.IsConnected(startPointEndPointPair0.EndPoint, double0);
        }
    }
}
