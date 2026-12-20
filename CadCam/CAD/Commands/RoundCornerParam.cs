using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class RoundCornerParam : ICommandParameter
    {
        public string StatusBarMessage { get; set; }

        public IDrawObject FirstObject { get; set; }

        public IDrawObject SecondObject { get; set; }

        public UnitPoint FirstLinePoint { get; set; }

        public UnitPoint SecondLinePoint { get; set; }

        [field: CompilerGenerated]
        public ArcTool RoundCornerArc
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
