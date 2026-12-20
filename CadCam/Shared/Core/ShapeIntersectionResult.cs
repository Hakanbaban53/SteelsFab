using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class ShapeIntersectionResult
    {
        [CompilerGenerated]
        private CommonEnums.eIntersectionResult eIntersectionResult_0;

        [CompilerGenerated]
        private double double_0;

        public CommonEnums.eIntersectionResult IntersectionResult
        {
            [CompilerGenerated]
            get
            {
                return eIntersectionResult_0;
            }
            [CompilerGenerated]
            set
            {
                eIntersectionResult_0 = value;
            }
        }

        public double VerticalDistance
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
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
