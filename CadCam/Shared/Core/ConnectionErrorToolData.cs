using SteelsCAM.CadCam.CAM.Connections;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class ConnectionErrorToolData : ErrorToolData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public ConnectionStatus ConnectionStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public CommonEnums.DisConnectedPoint DisConnectedPointType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint TargetPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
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
