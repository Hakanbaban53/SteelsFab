using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class IntersectionResultData(CollisionStatus collisionStatus1, List<UnitPoint> list1)
    {
        [field: CompilerGenerated]
        public CollisionStatus CollisionStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = collisionStatus1;

        [field: CompilerGenerated]
        public List<UnitPoint> IntersectionPoints
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = list1;
    }
}
