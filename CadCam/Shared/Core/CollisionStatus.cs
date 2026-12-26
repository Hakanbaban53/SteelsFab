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

        public CollisionStatus(IntersectionStatus intersectionStatus)
        {
            Intersection = intersectionStatus;
        }

        public CollisionStatus(IntersectionStatus intersectionStatus, double collisionRemovalDistanceX, double collisionRemovalDistanceY)
        {
            Intersection = intersectionStatus;
            CollisionRemovalDistanceX = collisionRemovalDistanceX;
            CollisionRemovalDistanceY = collisionRemovalDistanceY;
        }

        public CollisionStatus(IntersectionStatus intersectionStatus, double collisionRemovalDistanceY)
        {
            Intersection = intersectionStatus;
            CollisionRemovalDistanceY = collisionRemovalDistanceY;
        }
    }
}
