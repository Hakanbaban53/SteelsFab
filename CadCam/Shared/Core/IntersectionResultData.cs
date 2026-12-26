using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectionResultData(CollisionStatus collisionStatus, List<UnitPoint> unitPoints)
    {
        public CollisionStatus CollisionStatus { get; private set; } = collisionStatus;

        public List<UnitPoint> IntersectionPoints { get; private set; } = unitPoints;
    }
}
