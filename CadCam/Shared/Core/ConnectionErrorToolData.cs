using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class ConnectionErrorToolData : ErrorToolData
    {
        [CompilerGenerated]
        private ConnectionStatus connectionStatus_0;

        [CompilerGenerated]
        private CommonEnums.DisConnectedPoint disConnectedPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public ConnectionStatus ConnectionStatus
        {
            [CompilerGenerated]
            get
            {
                return connectionStatus_0;
            }
            [CompilerGenerated]
            private set
            {
                connectionStatus_0 = value;
            }
        }

        public CommonEnums.DisConnectedPoint DisConnectedPointType
        {
            [CompilerGenerated]
            get
            {
                return disConnectedPoint_0;
            }
            [CompilerGenerated]
            set
            {
                disConnectedPoint_0 = value;
            }
        }

        public UnitPoint TargetPoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            private set
            {
                unitPoint_0 = value;
            }
        }

        public ConnectionErrorToolData(CommonEnums.DisConnectedPoint disConnectedPoint_1, UnitPoint unitPoint_1, IDrawObject idrawObject_0, ConnectionStatus connectionStatus_1)
            : base(ErrorToolType.NotConnectedPoint)
        {
            ConnectionStatus = connectionStatus_1;
            DisConnectedPointType = disConnectedPoint_1;
            TargetPoint = unitPoint_1;
            ShapesToCheck.Add(idrawObject_0);
        }
    }
}
