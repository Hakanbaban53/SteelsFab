using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class RoundCornerParam : ICommandParameter
    {
        [CompilerGenerated]
        private ArcTool arcTool_0;

        public string StatusBarMessage { get; set; }

        public IDrawObject FirstObject { get; set; }

        public IDrawObject SecondObject { get; set; }

        public UnitPoint FirstLinePoint { get; set; }

        public UnitPoint SecondLinePoint { get; set; }

        public ArcTool RoundCornerArc
        {
            [CompilerGenerated]
            get
            {
                return arcTool_0;
            }
            [CompilerGenerated]
            set
            {
                arcTool_0 = value;
            }
        }
    }
}
