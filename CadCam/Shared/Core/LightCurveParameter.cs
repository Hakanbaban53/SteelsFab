using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class LightCurveParameter(double cx, double cy, double radius, double x1, double y1, double x2, double y2, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction) : IShapeParameter
    {
        [ProtoMember(1)]
        public double Radius = radius;

        [ProtoMember(2)]
        public double StartAngle = startAngle;

        [ProtoMember(3)]
        public double EndAngle = endAngle;

        [ProtoMember(4)]
        public CommonEnums.eArc3PDirection Direction = direction;

        [ProtoMember(5)]
        public double X1 = x1;

        [ProtoMember(6)]
        public double Y1 = y1;

        [ProtoMember(7)]
        public double X2 = x2;

        [ProtoMember(8)]
        public double Y2 = y2;

        [ProtoMember(9)]
        public double CX = cx;

        [ProtoMember(10)]
        public double CY = cy;

        public override UnitPoint[] Points
        {
            get => [
                  new(X1, Y1),
                    new(CX, CY),
                    new(X2, Y2)
              ]; set => throw new NotImplementedException();
        }

        public static bool FitInside => true;

        private LightCurveParameter(UnitPoint centerPoint, double radius, UnitPoint startPoint, UnitPoint endPoint, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
            : this(centerPoint.XWhole, centerPoint.YWhole, radius, startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, startAngle, endAngle, direction)
        {
        }

        public LightCurveParameter(LightCurveParameter curveParameter)
            : this((curveParameter ?? throw new ArgumentNullException(nameof(curveParameter))).CX, curveParameter.CY, curveParameter.Radius, curveParameter.X1, curveParameter.Y1, curveParameter.X2, curveParameter.Y2, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction)
        {
        }

        public override void ChangeParameterOrder()
        {
            throw new NotImplementedException();
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            throw new NotImplementedException();
        }

        public override void AddOffset(UnitPoint offset)
        {
            CX += offset.XWhole;
            CY += offset.YWhole;
            X1 += offset.XWhole;
            Y1 += offset.YWhole;
            X2 += offset.XWhole;
            Y2 += offset.YWhole;
        }

        public override IShapeParameter CloneParameter()
        {
            return NewCurve(this);
        }

        public static LightCurveParameter NewCurve(CurveParameter curve)
        {
            ArgumentNullException.ThrowIfNull(curve);
            return new LightCurveParameter(curve.CenterPoint, curve.Radius, curve.StartPoint, curve.EndPoint, curve.StartAngle, curve.EndAngle, curve.Direction);
        }

        public static LightCurveParameter NewCurve(LightCurveParameter curve)
        {
            return new LightCurveParameter(curve);
        }

        public UnitPoint GetLowerPoint()
        {
            return ShapeIntersectionHelperExtended.IsAngleOnCurve(StartAngle, EndAngle, Direction, 270.0, 0.0)
                ? new UnitPoint(CX, CY - Radius)
                : !(Y1 < Y2) ? new UnitPoint(X2, Y2) : new UnitPoint(X1, Y1);
        }

        public UnitPoint GetUpperPoint()
        {
            return ShapeIntersectionHelperExtended.IsAngleOnCurve(StartAngle, EndAngle, Direction, 90.0, 0.0)
                ? new UnitPoint(CX, CY + Radius)
                : !(Y1 > Y2) ? new UnitPoint(X2, Y2) : new UnitPoint(X1, Y1);
        }

        public CurveParameter GetCurveParameter()
        {
            return CurveParameter.NewCurve(new UnitPoint(CX, CY), Radius, StartAngle, EndAngle, Direction);
        }
    }
}
