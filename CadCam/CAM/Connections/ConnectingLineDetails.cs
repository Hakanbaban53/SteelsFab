using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Connections
{
    internal class ConnectingLineDetails
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public required LineTool Line
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint MidPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }
    }
}
