namespace SteelsFab.CadCam.Shared.Core
{
    internal class ShapeIntersectionResult
    {
        public CommonEnums.EIntersectionResult IntersectionResult { get; set; }

        public double VerticalDistance { get; set; }

        public ShapeIntersectionResult()
        {
            IntersectionResult = CommonEnums.EIntersectionResult.NotIntersect;
            VerticalDistance = 0.0;
        }

        public ShapeIntersectionResult(CommonEnums.EIntersectionResult intersectionResult, double verticalDistance)
        {
            IntersectionResult = intersectionResult;
            VerticalDistance = verticalDistance;
        }

        public ShapeIntersectionResult(CommonEnums.EIntersectionResult intersectionResult)
        {
            IntersectionResult = intersectionResult;
            VerticalDistance = 0.0;
        }
    }
}
