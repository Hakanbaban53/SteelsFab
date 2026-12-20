using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class ConnectionErrorToolData : ErrorToolData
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
