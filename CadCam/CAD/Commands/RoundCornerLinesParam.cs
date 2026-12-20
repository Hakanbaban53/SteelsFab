using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class RoundCornerLinesParam : ICommandParameter
    {
        [CompilerGenerated]
        private LineTool lineTool_0;

        [CompilerGenerated]
        private LineTool lineTool_1;

        [CompilerGenerated]
        private ArcTool arcTool_0;

        public string StatusBarMessage { get; set; }

        public LineTool FirstLine
        {
            [CompilerGenerated]
            get
            {
                return lineTool_0;
            }
            [CompilerGenerated]
            set
            {
                lineTool_0 = value;
            }
        }

        public LineTool SecondLine
        {
            [CompilerGenerated]
            get
            {
                return lineTool_1;
            }
            [CompilerGenerated]
            set
            {
                lineTool_1 = value;
            }
        }

        public UnitPoint FirstLinePoint { get; set; }

        public UnitPoint SecondLinePoint { get; set; }

        public ArcTool RoundCorner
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
