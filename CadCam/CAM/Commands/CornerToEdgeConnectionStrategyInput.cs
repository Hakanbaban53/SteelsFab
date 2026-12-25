using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToEdgeConnectionStrategyInput : ConnectionStrategyInput
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_2;

        public UnitPoint CornerConnectingPoint1
        {
            [CompilerGenerated]
            get => unitPoint_2; [CompilerGenerated]
            set => unitPoint_2 = value;
        }

        public CornerToEdgeConnectionStrategyInput()
        {
        }

        public CornerToEdgeConnectionStrategyInput(ConnectionStrategyInput connectionStrategyInput0)
        {
            System.ArgumentNullException.ThrowIfNull(connectionStrategyInput0);
            CamShape1 = connectionStrategyInput0.CamShape1;
            CamShape2 = connectionStrategyInput0.CamShape2;
            Point1 = connectionStrategyInput0.Point1;
            Point2 = connectionStrategyInput0.Point2;
            ConnectingResult1 = connectionStrategyInput0.ConnectingResult1;
            ConnectingResult2 = connectionStrategyInput0.ConnectingResult2;
            LineOffset = connectionStrategyInput0.LineOffset;
            CamCanvas = connectionStrategyInput0.CamCanvas;
        }
    }
}
