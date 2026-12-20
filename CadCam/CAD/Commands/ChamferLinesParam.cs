using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class ChamferLinesParam : ICommandParameter
    {
        public string StatusBarMessage { get; set; }

        [field: CompilerGenerated]
        public LineTool FirstLine
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public LineTool SecondLine
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint FirstLinePoint { get; set; }

        public UnitPoint SecondLinePoint { get; set; }

        [field: CompilerGenerated]
        public LineTool NewLine
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
