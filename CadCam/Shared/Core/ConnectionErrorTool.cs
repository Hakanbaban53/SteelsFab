namespace SteelsFab.CadCam.Shared.Core
{
    internal class ConnectionErrorTool : ContourErrorTool
    {
        public ConnectionErrorParameter ConnectionErrorParameter => (ConnectionErrorParameter)ShapeParam;

        private ConnectionErrorTool(ConnectionErrorParameter connectionErrorParameter)
            : base(ErrorToolType.NotConnectedPoint, connectionErrorParameter)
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
