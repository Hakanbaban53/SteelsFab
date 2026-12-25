using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Connections
{
    internal class ConnectingLineDetails
    {
        private UnitPoint unitPoint_0;

        public required LineTool Line { get; set; }

        public UnitPoint MidPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }
    }
}
