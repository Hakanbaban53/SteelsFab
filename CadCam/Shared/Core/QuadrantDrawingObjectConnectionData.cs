using SteelsCAM.CadCam.CAM.Connections;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class QuadrantDrawingObjectConnectionData
    {
        [field: CompilerGenerated]
        public ConnectionStatus ConnectionStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsDataCollected
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public QuadrantDrawingObjectConnectionData()
        {
            ConnectionStatus = new ConnectionStatus();
        }
    }
}
