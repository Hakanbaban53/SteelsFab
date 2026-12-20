using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class CornerToEdgeConnectionStrategyInput : ConnectionStrategyInput
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_2;

        public UnitPoint CornerConnectingPoint1
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_2;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_2 = value;
            }
        }

        public CornerToEdgeConnectionStrategyInput()
        {
        }

        public CornerToEdgeConnectionStrategyInput(ConnectionStrategyInput connectionStrategyInput_0)
        {
            CamShape1 = connectionStrategyInput_0.CamShape1;
            CamShape2 = connectionStrategyInput_0.CamShape2;
            Point1 = connectionStrategyInput_0.Point1;
            Point2 = connectionStrategyInput_0.Point2;
            ConnectingResult1 = connectionStrategyInput_0.ConnectingResult1;
            ConnectingResult2 = connectionStrategyInput_0.ConnectingResult2;
            LineOffset = connectionStrategyInput_0.LineOffset;
            CamCanvas = connectionStrategyInput_0.CamCanvas;
        }
    }
}
