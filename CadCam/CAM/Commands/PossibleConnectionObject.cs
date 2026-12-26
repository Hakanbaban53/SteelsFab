using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class PossibleConnectionObject(IDrawObject drawObject, UnitPoint intersectingPoint)
    {
        public IDrawObject DrawObject { get; set; } = drawObject;

        public UnitPoint IntersectingPoint { get; set; } = intersectingPoint;
    }
}
