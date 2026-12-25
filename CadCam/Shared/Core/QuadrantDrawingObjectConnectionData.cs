using SteelsFab.CadCam.CAM.Connections;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantDrawingObjectConnectionData
    {
        public ConnectionStatus ConnectionStatus { get; set; }

        public bool IsDataCollected { get; set; }

        public QuadrantDrawingObjectConnectionData()
        {
            ConnectionStatus = new ConnectionStatus();
        }
    }
}
