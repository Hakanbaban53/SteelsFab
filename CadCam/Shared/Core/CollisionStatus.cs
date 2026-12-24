using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class CollisionStatus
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

        public CollisionStatus(IntersectionStatus intersectionStatus1)
        {
            Intersection = intersectionStatus1;
        }

        public CollisionStatus(IntersectionStatus intersectionStatus1, double double2, double double3)
        {
            Intersection = intersectionStatus1;
            CollisionRemovalDistanceX = double2;
            CollisionRemovalDistanceY = double3;
        }

        public CollisionStatus(IntersectionStatus intersectionStatus1, double double2)
        {
            Intersection = intersectionStatus1;
            CollisionRemovalDistanceY = double2;
        }
    }
}
