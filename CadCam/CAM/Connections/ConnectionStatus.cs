namespace SteelsFab.CadCam.CAM.Connections
{
    internal class ConnectionStatus
    {
        public bool IsConnected => IsFirstPointConnected && IsLastPointConnected;

        public bool IsFirstPointConnected { get; set; }

        public bool IsLastPointConnected { get; set; }
    }
}
