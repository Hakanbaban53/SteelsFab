using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class LightCurveParameter : IShapeParameter
    {
        [ProtoMember(1)]
        public double Radius;

        [ProtoMember(2)]
        public double StartAngle;

        [ProtoMember(3)]
        public double EndAngle;

        [ProtoMember(4)]
        public CommonEnums.eArc3PDirection Direction;

        [ProtoMember(5)]
        public double X1;

        [ProtoMember(6)]
        public double Y1;

        [ProtoMember(7)]
        public double X2;

        [ProtoMember(8)]
        public double Y2;

        [ProtoMember(9)]
        public double CX;

        [ProtoMember(10)]
        public double CY;

        public override UnitPoint[] Points
        {
            get
            {
                return new UnitPoint[3]
                {
                    new(X1, Y1),
                    new(CX, CY),
                    new(X2, Y2)
                };
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public bool FitInside => true;

        public LightCurveParameter(double cx, double cy, double radius, double x1, double y1, double x2, double y2, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
        {
            CX = cx;
            CY = cy;
            Radius = radius;
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
            StartAngle = startAngle;
            EndAngle = endAngle;
            Direction = direction;
        }

        private LightCurveParameter(UnitPoint centerPoint, double radius, UnitPoint startPoint, UnitPoint endPoint, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
            : this(centerPoint.XWhole, centerPoint.YWhole, radius, startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, startAngle, endAngle, direction)
        {
        }

        public LightCurveParameter(LightCurveParameter curveParameter)
            : this(curveParameter.CX, curveParameter.CY, curveParameter.Radius, curveParameter.X1, curveParameter.Y1, curveParameter.X2, curveParameter.Y2, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction)
        {
        }

        public override void ChangeParameterOrder()
        {
            throw new NotImplementedException();
        }

        public override void SetPoint(int pointtochange, UnitPoint point)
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
            return new LightCurveParameter(curve.CenterPoint, curve.Radius, curve.StartPoint, curve.EndPoint, curve.StartAngle, curve.EndAngle, curve.Direction);
        }

        public static LightCurveParameter NewCurve(LightCurveParameter curve)
        {
            return new LightCurveParameter(curve);
        }

        public UnitPoint GetLowerPoint()
        {
            if (ShapeIntersectionHelperExtended.IsAngleOnCurve(StartAngle, EndAngle, Direction, 270.0, 0.0))
            {
                return new UnitPoint(CX, CY - Radius);
            }
            if (!(Y1 < Y2))
            {
                return new UnitPoint(X2, Y2);
            }
            return new UnitPoint(X1, Y1);
        }

        public UnitPoint GetUpperPoint()
        {
            if (ShapeIntersectionHelperExtended.IsAngleOnCurve(StartAngle, EndAngle, Direction, 90.0, 0.0))
            {
                return new UnitPoint(CX, CY + Radius);
            }
            if (!(Y1 > Y2))
            {
                return new UnitPoint(X2, Y2);
            }
            return new UnitPoint(X1, Y1);
        }

        public CurveParameter GetCurveParameter()
        {
            return CurveParameter.NewCurve(new UnitPoint(CX, CY), Radius, StartAngle, EndAngle, Direction);
        }
    }
}
