using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class IntersectionResultData
    {
        [field: CompilerGenerated]
        public CollisionStatus CollisionStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public List<UnitPoint> IntersectionPoints
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        public IntersectionResultData(CollisionStatus collisionStatus1, List<UnitPoint> list1)
        {
            CollisionStatus = collisionStatus1;
            IntersectionPoints = list1;
        }
    }
}
