namespace SteelsCAM.CadCam.Shared.Core
{
    internal class ConnectionErrorTool : ContourErrorTool
    {
        public ConnectionErrorParameter ConnectionErrorParameter => (ConnectionErrorParameter)ShapeParam;

        private ConnectionErrorTool(ConnectionErrorParameter connectionErrorParameter_0)
            : base(ErrorToolType.NotConnectedPoint, connectionErrorParameter_0)
        {
        }

        public static ConnectionErrorTool GetErrorTool(ConnectionErrorParameter connectionErrorParameter0)
        {
            return new ConnectionErrorTool(connectionErrorParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new ConnectionErrorTool((ConnectionErrorParameter)ConnectionErrorParameter.CloneParameter());
        }
    }
}
