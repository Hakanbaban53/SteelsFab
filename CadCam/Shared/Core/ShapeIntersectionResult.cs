using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class ShapeIntersectionResult
    {
        [field: CompilerGenerated]
        public CommonEnums.EIntersectionResult IntersectionResult
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double VerticalDistance
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
