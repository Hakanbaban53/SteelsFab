using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class RoundCornerParam : ICommandParameter
    {
        public IDrawObject? FirstObject { get; set; }

        public UnitPoint FirstLinePoint { get; set; }

        public ArcTool? RoundCornerArc { get; set; }
    }
}
