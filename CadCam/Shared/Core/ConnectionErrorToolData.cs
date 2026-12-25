using SteelsFab.CadCam.CAM.Connections;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class ConnectionErrorToolData : ErrorToolData
    {
        private UnitPoint targetPoint;

        public ConnectionStatus ConnectionStatus { get; private set; }

        public CommonEnums.DisConnectedPoint DisConnectedPointType { get; set; }

        public UnitPoint TargetPoint
        {
            get => targetPoint;
            private set => targetPoint = value;
        }

        public ConnectionErrorToolData(CommonEnums.DisConnectedPoint pointType, UnitPoint targetPoint, IDrawObject drawObject, ConnectionStatus connectionStatus)
            : base(ErrorToolType.NotConnectedPoint)
        {
            ConnectionStatus = connectionStatus;
            DisConnectedPointType = pointType;
            TargetPoint = targetPoint;
            ShapesToCheck.Add(drawObject);
        }
    }
}
