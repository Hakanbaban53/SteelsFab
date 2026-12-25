using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectionResultData(CollisionStatus collisionStatus1, List<UnitPoint> list1)
    {
        public CollisionStatus CollisionStatus { get; private set; } = collisionStatus1;

        public List<UnitPoint> IntersectionPoints { get; private set; } = list1;
    }
}
