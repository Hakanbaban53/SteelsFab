using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class ChamferLinesParam : ICommandParameter
    {
        public LineTool? FirstLine { get; set; }

        public LineTool? NewLine { get; set; }
    }
}
