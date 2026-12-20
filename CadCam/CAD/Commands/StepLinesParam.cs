using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class StepLinesParam : ICommandParameter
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

        public List<LineTool> NewLines { get; set; }
    }
}
