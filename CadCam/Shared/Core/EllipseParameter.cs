using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    [TypeConverter(typeof(PropertyTypeConverter))]
    [Description("Expand to see the Ellipse Parameters")]
    internal partial class EllipseParameter : IShapeParameter
    {
        protected UnitPoint mPoint0;

        protected UnitPoint mPoint90;

        protected UnitPoint mPoint180;

        protected UnitPoint mPoint270;

        [LocalizedDisplayName("CenterPoint")]
        [Browsable(false)]
        [LocalizedDescription("Center_Point_of_Ellipse")]
        [LocCategory("CenterPoint")]
        public UnitPoint CenterPoint
        {
            get => mCenterPoint;
            set
            {
                mCenterPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("XRadius")]
        [LocCategory("Radius")]
        [Browsable(false)]
        [LocalizedDescription("X_Radius_of_Ellipse")]
        public double XRadius
        {
            get => mXRadius;
            set
            {
                mXRadius = value;
                SetDirty(isDirty: true);
            }
        }

        [LocCategory("Radius")]
        [LocalizedDisplayName("YRadius")]
        [Browsable(false)]
        [LocalizedDescription("Y_Radius_of_Ellipse")]
        public double YRadius
        {
            get => mYRadius;
            set
            {
                mYRadius = value;
                SetDirty(isDirty: true);
            }
        }

        [LocCategory("Angle")]
        [Browsable(false)]
        [LocalizedDisplayName("Angle")]
        [LocalizedDescription("Angle_of_Ellipse")]
        public double Angle
        {
            get => mAngle;
            set
            {
                mAngle = value;
                SetDirty(isDirty: true);
            }
        }

        public double StartAngleR
        {
            get => mStartAngleR;
            set
            {
                mStartAngleR = value;
                SetDirty(isDirty: true);
            }
        }

        public double EndAngleR
        {
            get => mEndAngleR;
            set
            {
                mEndAngleR = value;
                SetDirty(isDirty: true);
            }
        }

        public double SweepAngleR
        {
            get
            {
                double num = mStartAngleR * (180.0 / Math.PI);
                double endDegrees = mEndAngleR * (180.0 / Math.PI);
                if (endDegrees < num)
                {
                    endDegrees += 360.0;
                }
                return (endDegrees - num) * (Math.PI / 180.0);
            }
        }

        public UnitPoint StartPoint
        {
            get
            {
                EllipseParameter ellipseParam = new(CenterPoint, XRadius, YRadius, 0.0);
                double num = mStartAngleR * (180.0 / Math.PI);
                return EllipseHelper.GetPointOnEllipseUsingLinearEqn(ellipseParam, num * (Math.PI / 180.0));
            }
        }

        public UnitPoint EndPoint
        {
            get
            {
                EllipseParameter ellipseParam = new(CenterPoint, XRadius, YRadius, 0.0);
                double num = mEndAngleR * (180.0 / Math.PI);
                return EllipseHelper.GetPointOnEllipseUsingLinearEqn(ellipseParam, num * (Math.PI / 180.0));
            }
        }

        public bool IsFullEllipse => Math.Abs(Math.IEEERemainder(mEndAngleR - mStartAngleR, Math.Tau)) <= 1e-12;

        [Browsable(false)]
        public override UnitPoint[] Points
        {
            get
            {
                UnitPoint unitPoint = AnglePoint(0.0 + Angle, XRadius);
                UnitPoint otherUnitPoint = AnglePoint(90.0 + Angle, YRadius);
                UnitPoint thirdUnitPoint = AnglePoint(180.0 + Angle, XRadius);
                UnitPoint fourthUnitPoint = AnglePoint(270.0 + Angle, YRadius);
                return [CenterPoint, unitPoint, otherUnitPoint, thirdUnitPoint, fourthUnitPoint];
            }
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                CenterPoint = value[0];
                Angle = LineHelper.LineAngle(CenterPoint, value[1]);
            }
        }

        [LocalizedDisplayName("Width")]
        [LocalizedDescription("Width")]
        [LocCategory("Ellipse")]
        public double Width
        {
            get => (mXRadius * 2.0).RoundToSmallPrecision(); set => XRadius = (value / 2.0).RoundToSmallPrecision();
        }

        [LocalizedDescription("Height")]
        [LocCategory("Ellipse")]
        [LocalizedDisplayName("Height")]
        public double Height
        {
            get => (mYRadius * 2.0).RoundToSmallPrecision(); set => YRadius = (value / 2.0).RoundToSmallPrecision();
        }

        public UnitPoint GetRotatedStartPoint()
        {
            return EllipseHelper.GetPointOnEllipseUsingLinearEqn(this, StartAngleR);
        }

        public UnitPoint GetRotatedEndPoint()
        {
            return EllipseHelper.GetPointOnEllipseUsingLinearEqn(this, EndAngleR);
        }

        public EllipseParameter(UnitPoint P1, double X1, double Y1, double A1)
        {
            CenterPoint = P1;
            XRadius = X1;
            YRadius = Y1;
            Angle = A1;
        }

        public EllipseParameter(UnitPoint centerPoint, double X1, double Y1, double A1, double startAngleR, double endangleR)
        {
            CenterPoint = centerPoint;
            XRadius = X1;
            YRadius = Y1;
            Angle = A1;
            StartAngleR = startAngleR;
            EndAngleR = endangleR;
        }

        public EllipseParameter(UnitPoint P1)
        {
            CenterPoint = P1;
        }

        public EllipseParameter(EllipseParameter P)
            : this((P ?? throw new ArgumentNullException(nameof(P))).CenterPoint, P.XRadius, P.YRadius, P.Angle, P.StartAngleR, P.EndAngleR)
        {
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            switch (pointToChange)
            {
                case 1:
                    XRadius = PointHelper.Distance(CenterPoint, point);
                    YRadius = PointHelper.Distance(CenterPoint, point);
                    break;
                case 4:
                    YRadius = PointHelper.Distance(CenterPoint, point);
                    break;
                case 2:
                case 3:
                    XRadius = PointHelper.Distance(CenterPoint, point);
                    break;
                default:
                    break;
            }
        }

        public UnitPoint AnglePoint(double angle, double rad)
        {
            return CircleHelper.PointOnCircle(CenterPoint, rad, ConversionHelper.DegressToRadians(angle));
        }

        public override void AddOffset(UnitPoint offset)
        {
            CenterPoint += offset;
        }

        public override IShapeParameter CloneParameter()
        {
            EllipseParameter ellipseParameter = new(this);
            CloneExtraPropertiesTo(ellipseParameter);
            return ellipseParameter;
        }

        public override void ChangeParameterOrder()
        {
        }
    }
}
