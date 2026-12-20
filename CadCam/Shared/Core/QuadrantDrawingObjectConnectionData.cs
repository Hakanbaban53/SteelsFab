using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class QuadrantDrawingObjectConnectionData
    {
        [CompilerGenerated]
        private ConnectionStatus connectionStatus_0;

        [CompilerGenerated]
        private bool bool_0;

        public ConnectionStatus ConnectionStatus
        {
            [CompilerGenerated]
            get
            {
                return connectionStatus_0;
            }
            [CompilerGenerated]
            set
            {
                connectionStatus_0 = value;
            }
        }

        public bool IsDataCollected
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public QuadrantDrawingObjectConnectionData()
        {
            ConnectionStatus = new ConnectionStatus();
        }
    }
}
