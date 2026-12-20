using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam
{
    public struct PolygonCollisionResult(bool bool0) : System.IEquatable<PolygonCollisionResult>
    {
        public bool WillIntersect = true;

        public bool Intersect = true;

        public Vector2 MinimumTranslationVector = new(0f, 0f);

        public CommonEnums.eIntersectionResult IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;

        public override bool Equals(object obj)
        {
            throw new System.NotImplementedException();
        }

        public override int GetHashCode()
        {
            throw new System.NotImplementedException();
        }

        public static bool operator ==(PolygonCollisionResult left, PolygonCollisionResult right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(PolygonCollisionResult left, PolygonCollisionResult right)
        {
            return !(left == right);
        }

        public bool Equals(PolygonCollisionResult other)
        {
            throw new System.NotImplementedException();
        }
    }
}
