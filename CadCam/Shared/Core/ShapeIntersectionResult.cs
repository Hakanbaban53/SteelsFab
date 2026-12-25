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

        public ShapeIntersectionResult(CommonEnums.EIntersectionResult eIntersectionResult1, double double1)
        {
            IntersectionResult = eIntersectionResult1;
            VerticalDistance = double1;
        }

        public ShapeIntersectionResult(CommonEnums.EIntersectionResult eIntersectionResult1)
        {
            IntersectionResult = eIntersectionResult1;
            VerticalDistance = 0.0;
        }
    }
}
