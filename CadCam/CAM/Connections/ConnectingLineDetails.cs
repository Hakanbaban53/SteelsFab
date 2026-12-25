using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Connections
{
    internal class ConnectingLineDetails
    {
        private UnitPoint unitPoint;

        public required LineTool Line { get; set; }

        public UnitPoint MidPoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }
    }
}
