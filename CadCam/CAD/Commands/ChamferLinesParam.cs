using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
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
        public LineTool? NewLine
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
