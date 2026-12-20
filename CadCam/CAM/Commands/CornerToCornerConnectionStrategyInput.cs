using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class CornerToCornerConnectionStrategyInput : CornerToEdgeConnectionStrategyInput
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_3;

        [CompilerGenerated]
        private UnitPoint unitPoint_4;

        public new UnitPoint CornerConnectingPoint1
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_3;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_3 = value;
            }
        }

        public UnitPoint CornerConnectingPoint2
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_4;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_4 = value;
            }
        }

        public CornerToCornerConnectionStrategyInput()
        {
        }

        public CornerToCornerConnectionStrategyInput(ConnectionStrategyInput connectionStrategyInput_0)
            : base(connectionStrategyInput_0)
        {
        }
    }
}
