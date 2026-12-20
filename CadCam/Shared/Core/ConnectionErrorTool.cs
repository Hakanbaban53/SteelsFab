namespace SteelsCAM.CadCam
{
    public class ConnectionErrorTool : ContourErrorTool
    {
        public ConnectionErrorParameter ConnectionErrorParameter => (ConnectionErrorParameter)ShapeParam;

        private ConnectionErrorTool(ConnectionErrorParameter connectionErrorParameter_0)
            : base(ErrorToolType.NotConnectedPoint, connectionErrorParameter_0)
        {
        }

        public static ConnectionErrorTool GetErrorTool(ConnectionErrorParameter connectionErrorParameter_0)
        {
            return new ConnectionErrorTool(connectionErrorParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new ConnectionErrorTool(ConnectionErrorParameter.CloneParameter() as ConnectionErrorParameter);
        }
    }
}
