using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal class ManualNestingCollisionResult
    {
        public IntersectionDetectionHelper.IntersectionResult IntersectionResult { get; set; }

        public ManualNestingCollisionResult()
        {
            IntersectionResult = IntersectionDetectionHelper.IntersectionResult.Intersection;
        }

        public ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult intersectionResult0)
        {
            IntersectionResult = intersectionResult0;
        }
    }
}
