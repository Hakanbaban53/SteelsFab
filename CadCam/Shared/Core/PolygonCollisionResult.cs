using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam
{
    public struct PolygonCollisionResult(bool bool_0)
    {
        public bool WillIntersect = true;

        public bool Intersect = true;

        public Vector2 MinimumTranslationVector = new(0f, 0f);

        public CommonEnums.eIntersectionResult IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
    }
}
