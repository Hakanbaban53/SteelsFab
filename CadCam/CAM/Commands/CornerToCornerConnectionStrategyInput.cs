using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToCornerConnectionStrategyInput : CornerToEdgeConnectionStrategyInput
    {
        private UnitPoint unitPoint;

        private UnitPoint point;

        public new UnitPoint CornerConnectingPoint1
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public UnitPoint CornerConnectingPoint2
        {
            get => point;
            set => point = value;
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
