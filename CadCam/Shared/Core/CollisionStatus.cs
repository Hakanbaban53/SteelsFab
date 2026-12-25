namespace SteelsFab.CadCam.Shared.Core
{
    internal class CollisionStatus
    {
        public enum IntersectionStatus
        {
            NoIntersection,
            Intersection,
            IsInside
        }

        public IntersectionStatus Intersection { get; set; }

        public double CollisionRemovalDistanceX { get; set; }

        public double CollisionRemovalDistanceY { get; set; }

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
