using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class StepLinesParam : ICommandParameter
    {
        public LineTool? FirstLine { get; set; }

        public List<LineTool>? NewLines { get; set; }
    }
}
