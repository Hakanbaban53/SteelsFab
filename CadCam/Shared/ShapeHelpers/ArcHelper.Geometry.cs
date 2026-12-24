using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.ShapeHelpers
{
    internal static partial class ArcHelper
    {
        internal static UnitPoint GetCenterPointFrom3Points(UnitPoint first, UnitPoint second, UnitPoint third, double measurementScale)
        {
            double firstAngle = LineHelper.LineAngle(first, second);
            double secondAngle = LineHelper.LineAngle(second, third);
            UnitPoint firstMidpoint = LineHelper.LineMidpoint(first, second);
            UnitPoint secondMidpoint = LineHelper.LineMidpoint(second, third);
            UnitPoint center = IntersectBisectors(-90);
            return center.IsEmpty || center.IsNaN || center.IsNull ? IntersectBisectors(90) : center;

            UnitPoint IntersectBisectors(double turn)
            {
                UnitPoint firstEnd = HitUtil.LineEndpointFloating(firstMidpoint,
                    ConversionHelper.DegressToRadians(firstAngle + turn), measurementScale, false);
                UnitPoint secondEnd = HitUtil.LineEndpointFloating(secondMidpoint,
                    ConversionHelper.DegressToRadians(secondAngle + turn), measurementScale, false);
                return LineHelper.FindApparentIntersectPoint(firstMidpoint, firstEnd, secondMidpoint, secondEnd, true, true);
            }
        }
    }
}
