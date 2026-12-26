using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectionResultData(CollisionStatus collisionStatus1, List<UnitPoint> unitPoints)
    {
        public CollisionStatus CollisionStatus { get; private set; } = collisionStatus1;

        public List<UnitPoint> IntersectionPoints { get; private set; } = unitPoints;
    }
}
