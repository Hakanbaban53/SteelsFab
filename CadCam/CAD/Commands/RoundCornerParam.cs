using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class RoundCornerParam : ICommandParameter
    {
        public IDrawObject? FirstObject { get; set; }

        public UnitPoint FirstLinePoint { get; set; }

        public ArcTool? RoundCornerArc { get; set; }
    }
}
