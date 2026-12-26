using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToEdgeConnectionStrategyInput : ConnectionStrategyInput
    {
        private UnitPoint unitPoint;

        public UnitPoint CornerConnectingPoint1
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public CornerToEdgeConnectionStrategyInput()
        {
        }

        public CornerToEdgeConnectionStrategyInput(ConnectionStrategyInput connectionStrategyInput)
        {
            System.ArgumentNullException.ThrowIfNull(connectionStrategyInput);
            CamShape1 = connectionStrategyInput.CamShape1;
            CamShape2 = connectionStrategyInput.CamShape2;
            Point1 = connectionStrategyInput.Point1;
            Point2 = connectionStrategyInput.Point2;
            ConnectingResult1 = connectionStrategyInput.ConnectingResult1;
            ConnectingResult2 = connectionStrategyInput.ConnectingResult2;
            LineOffset = connectionStrategyInput.LineOffset;
            CamCanvas = connectionStrategyInput.CamCanvas;
        }
    }
}
