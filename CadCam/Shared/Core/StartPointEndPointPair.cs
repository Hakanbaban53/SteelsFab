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
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public UnitPoint EndPoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_1;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_1 = value;
            }
        }

        public void ChangeParameterOrder()
        {
            UnitPoint startPoint = StartPoint;
            StartPoint = EndPoint;
            EndPoint = startPoint;
        }

        public bool IsConnectedAtAnyEnd(StartPointEndPointPair startPointEndPointPair_0, double double_0)
        {
            if (!StartPoint.IsConnected(startPointEndPointPair_0.StartPoint, double_0) && !EndPoint.IsConnected(startPointEndPointPair_0.StartPoint, double_0) && !StartPoint.IsConnected(startPointEndPointPair_0.EndPoint, double_0))
            {
                return EndPoint.IsConnected(startPointEndPointPair_0.EndPoint, double_0);
            }
            return true;
        }
    }
}
