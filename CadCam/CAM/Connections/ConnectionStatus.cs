using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Connections
{
    internal class ConnectionStatus
    {
        public bool IsConnected => IsFirstPointConnected && IsLastPointConnected;

        [field: CompilerGenerated]
        public bool IsFirstPointConnected
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsLastPointConnected
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
