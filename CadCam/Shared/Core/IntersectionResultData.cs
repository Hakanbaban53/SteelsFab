using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class IntersectionResultData
    {
        [CompilerGenerated]
        private CollisionStatus collisionStatus_0;

        [CompilerGenerated]
        private List<UnitPoint> list_0;

        public CollisionStatus CollisionStatus
        {
            [CompilerGenerated]
            get
            {
                return collisionStatus_0;
            }
            [CompilerGenerated]
            private set
            {
                collisionStatus_0 = value;
            }
        }

        public List<UnitPoint> IntersectionPoints
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            private set
            {
                list_0 = value;
            }
        }

        public IntersectionResultData(CollisionStatus collisionStatus_1, List<UnitPoint> list_1)
        {
            CollisionStatus = collisionStatus_1;
            IntersectionPoints = list_1;
        }
    }
}
