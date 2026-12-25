using SteelsFab.CadCam.CAM.Connections;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class ConnectionErrorToolData : ErrorToolData
    {
        private UnitPoint unitPoint_0;

        public ConnectionStatus ConnectionStatus { get; private set; }

        public CommonEnums.DisConnectedPoint DisConnectedPointType { get; set; }

        public UnitPoint TargetPoint
        {
            get => unitPoint_0;
            private set => unitPoint_0 = value;
        }

        public ConnectionErrorToolData(CommonEnums.DisConnectedPoint disConnectedPoint1, UnitPoint unitPoint1, IDrawObject idrawObject0, ConnectionStatus connectionStatus1)
            : base(ErrorToolType.NotConnectedPoint)
        {
            ConnectionStatus = connectionStatus1;
            DisConnectedPointType = disConnectedPoint1;
            TargetPoint = unitPoint1;
            ShapesToCheck.Add(idrawObject0);
        }
    }
}
