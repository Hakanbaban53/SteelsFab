using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToCornerConnectionStrategyInput : CornerToEdgeConnectionStrategyInput
    {
        private UnitPoint unitPoint_3;

        private UnitPoint unitPoint_4;

        public new UnitPoint CornerConnectingPoint1
        {
            get => unitPoint_3;
            set => unitPoint_3 = value;
        }

        public UnitPoint CornerConnectingPoint2
        {
            get => unitPoint_4;
            set => unitPoint_4 = value;
        }

        public CornerToCornerConnectionStrategyInput()
        {
        }

        public CornerToCornerConnectionStrategyInput(ConnectionStrategyInput connectionStrategyInput0)
            : base(connectionStrategyInput0)
        {
        }
    }
}
