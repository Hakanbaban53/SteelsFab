using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToCornerConnectionStrategyInput : CornerToEdgeConnectionStrategyInput
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_3;

        [CompilerGenerated]
        private UnitPoint unitPoint_4;

        public new UnitPoint CornerConnectingPoint1
        {
            [CompilerGenerated]
            get => unitPoint_3; [CompilerGenerated]
            set => unitPoint_3 = value;
        }

        public UnitPoint CornerConnectingPoint2
        {
            [CompilerGenerated]
            get => unitPoint_4; [CompilerGenerated]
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
