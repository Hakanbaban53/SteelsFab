namespace SteelsCAM.CadCam
{
    public class ManualNestingCollisionResult
    {
        public IntersectionDetectionHelper.IntersectionResult IntersectionResult;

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
