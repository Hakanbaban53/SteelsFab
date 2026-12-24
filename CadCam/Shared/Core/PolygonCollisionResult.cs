using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal struct PolygonCollisionResult(bool bool0)
    {
        public bool WillIntersect { get; set; } = true;

        public bool Intersect { get; set; } = true;

        public Vector2 MinimumTranslationVector = new(0f, 0f);

        public CommonEnums.eIntersectionResult IntersectionResult { get; set; } = CommonEnums.eIntersectionResult.IsIntersect;
    }
}
