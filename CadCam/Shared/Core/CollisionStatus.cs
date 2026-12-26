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

        public CollisionStatus(IntersectionStatus intersectionStatus1, double collisionRemovalDistanceX, double collisionRemovalDistanceY)
        {
            Intersection = intersectionStatus1;
            CollisionRemovalDistanceX = collisionRemovalDistanceX;
            CollisionRemovalDistanceY = collisionRemovalDistanceY;
        }

        public CollisionStatus(IntersectionStatus intersectionStatus1, double collisionRemovalDistanceY)
        {
            Intersection = intersectionStatus1;
            CollisionRemovalDistanceY = collisionRemovalDistanceY;
        }
    }
}
