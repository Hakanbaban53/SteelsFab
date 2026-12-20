using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class QuadrantDrawingObjectConnectionData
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
