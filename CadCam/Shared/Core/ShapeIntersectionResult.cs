using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class ShapeIntersectionResult
    {
        [field: CompilerGenerated]
        public CommonEnums.eIntersectionResult IntersectionResult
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
            IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
            VerticalDistance = 0.0;
        }

        public ShapeIntersectionResult(CommonEnums.eIntersectionResult eIntersectionResult_1, double double_1)
        {
            IntersectionResult = eIntersectionResult_1;
            VerticalDistance = double_1;
        }

        public ShapeIntersectionResult(CommonEnums.eIntersectionResult eIntersectionResult_1)
        {
            IntersectionResult = eIntersectionResult_1;
            VerticalDistance = 0.0;
        }
    }
}
