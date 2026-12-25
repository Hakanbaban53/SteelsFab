using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class ChamferLinesParam : ICommandParameter
    {
        public LineTool? FirstLine { get; set; }

        public LineTool? NewLine { get; set; }
    }
}
