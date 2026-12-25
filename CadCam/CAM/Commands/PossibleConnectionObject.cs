using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class PossibleConnectionObject(IDrawObject idrawObject0, UnitPoint unitPoint0)
    {
        public IDrawObject DrawObject { get; set; } = idrawObject0;

        public UnitPoint IntersectingPoint { get; set; } = unitPoint0;
    }
}
