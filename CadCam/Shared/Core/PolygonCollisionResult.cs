using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal struct PolygonCollisionResult
    {
        public PolygonCollisionResult()
        {
        }

        public bool WillIntersect { get; set; } = true;

        public bool Intersect { get; set; } = true;

        public Vector2 MinimumTranslationVector = new(0f, 0f);

        public CommonEnums.EIntersectionResult IntersectionResult { get; set; } = CommonEnums.EIntersectionResult.IsIntersect;
    }
}
