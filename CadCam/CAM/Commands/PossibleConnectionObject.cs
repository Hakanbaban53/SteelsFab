using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class PossibleConnectionObject(IDrawObject idrawObject0, UnitPoint intersectingPoint)
    {
        public IDrawObject DrawObject { get; set; } = idrawObject0;

        public UnitPoint IntersectingPoint { get; set; } = intersectingPoint;
    }
}
