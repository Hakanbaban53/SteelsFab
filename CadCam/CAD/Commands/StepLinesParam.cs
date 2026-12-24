using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class StepLinesParam : ICommandParameter
    {
        public LineTool? FirstLine { get; set; }

        public List<LineTool>? NewLines { get; set; }
    }
}
