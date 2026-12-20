using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class CollisionStatus
    {
        public enum IntersectionStatus
        {
            NoIntersection,
            Intersection,
            IsInside
        }

        [field: CompilerGenerated]
        public IntersectionStatus Intersection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double CollisionRemovalDistanceX
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double CollisionRemovalDistanceY
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CollisionStatus()
        {
            Intersection = IntersectionStatus.NoIntersection;
        }

        public CollisionStatus(IntersectionStatus intersectionStatus_1)
        {
            Intersection = intersectionStatus_1;
        }

        public CollisionStatus(IntersectionStatus intersectionStatus_1, double double_2, double double_3)
        {
            Intersection = intersectionStatus_1;
            CollisionRemovalDistanceX = double_2;
            CollisionRemovalDistanceY = double_3;
        }

        public CollisionStatus(IntersectionStatus intersectionStatus_1, double double_2)
        {
            Intersection = intersectionStatus_1;
            CollisionRemovalDistanceY = double_2;
        }
    }
}
