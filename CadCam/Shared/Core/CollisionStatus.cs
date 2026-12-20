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

        [CompilerGenerated]
        private IntersectionStatus intersectionStatus_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        public IntersectionStatus Intersection
        {
            [CompilerGenerated]
            get
            {
                return intersectionStatus_0;
            }
            [CompilerGenerated]
            set
            {
                intersectionStatus_0 = value;
            }
        }

        public double CollisionRemovalDistanceX
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public double CollisionRemovalDistanceY
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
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
