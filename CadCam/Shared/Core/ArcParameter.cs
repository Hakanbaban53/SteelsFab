using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    [TypeConverter(typeof(PropertyTypeConverter))]
    [Description("Expand to see the Arc Parameters")]
    internal partial class ArcParameter : IShapeParameter
    {
        [LocalizedDisplayName("SweepAngle")]
        public double SweepAngle => GetSweep(StartAngle, EndAngle, Direction);

        [LocalizedDisplayName("CenterPoint")]
        [Browsable(false)]
        public UnitPoint CenterPoint
        {
            get => mCenterPoint;
            set
            {
                mCenterPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("StartPoint")]
        [Browsable(false)]
        public UnitPoint StartPoint
        {
            get => mStartPoint;
            set
            {
                mStartPoint = value;
                mStartAngle = GetStartAngle();
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("EndPoint")]
        [Browsable(false)]
        public UnitPoint EndPoint
        {
            get => mEndPoint;
            set
            {
                mEndPoint = value;
                mEndAngle = GetEndAngle();
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDescription("Radius_of_Arc")]
        [LocalizedDisplayName("Radius")]
        [LocCategory("Radius")]
        public double Radius
        {
            get => mRadius;
            set
            {
                mRadius = value;
                StartPoint = AnglePoint(mStartAngle);
                EndPoint = AnglePoint(mEndAngle);
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        [LocalizedDisplayName("Direction")]
        public CommonEnums.EArc3PDirection Direction
        {
            get => mDirection;
            set
            {
                mDirection = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        [LocalizedDisplayName("Points")]
        public override UnitPoint[] Points
        {
            get => !ClockWise ? [StartPoint, CenterPoint, EndPoint] : [EndPoint, CenterPoint, StartPoint];
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                mStartPoint = value[0];
                mCenterPoint = value[1];
                mEndPoint = value[2];
                mStartAngle = GetStartAngle();
                mEndAngle = GetEndAngle();
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        [LocalizedDisplayName("ArcCenter")]
        [Description("Center Of Arc")]
        public UnitPoint ArcCenter
        {
            get
            {
                double middleAngle = StartAngle + (SweepAngle / 2.0);
                return CircleHelper.PointOnCircle(CenterPoint, Radius, ConversionHelper.DegressToRadians(middleAngle));
            }
        }

        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get => mStartAngle;
            set
            {
                mStartAngle = value;
                UpdateStartPoint(value);
            }
        }

        [LocalizedDisplayName("EndAngle")]
        public double EndAngle
        {
            get => mEndAngle;
            set
            {
                mEndAngle = value;
                UpdateEndPoint(value);
            }
        }

        public ArcParameter(UnitPoint C1, double R1, UnitPoint A1, UnitPoint A2, CommonEnums.EArc3PDirection dir)
        {
            mCenterPoint = C1;
            mRadius = R1;
            mStartPoint = A1;
            mEndPoint = A2;
            mStartAngle = GetStartAngle();
            mEndAngle = GetEndAngle();
            Direction = dir;
            SetDirty(isDirty: true);
        }

        public ArcParameter(UnitPoint C1, double R1, UnitPoint A1, UnitPoint A2, CommonEnums.EArc3PDirection dir, bool isGenerated)
            : this(C1, R1, A1, A2, dir)
        {
            IsGenerated = isGenerated;
        }

        public ArcParameter(UnitPoint C1, double R1)
        {
            mCenterPoint = C1;
            mRadius = R1;
            mStartPoint = AnglePoint(mStartAngle);
            mEndPoint = AnglePoint(mEndAngle);
            SetDirty(isDirty: true);
        }

        public ArcParameter(UnitPoint C1, double R1, double SAngle, double EAngle)
        {
            mCenterPoint = C1;
            mRadius = R1;
            mStartAngle = SAngle;
            mEndAngle = EAngle;
            mStartPoint = AnglePoint(mStartAngle);
            mEndPoint = AnglePoint(mEndAngle);
            SetDirty(isDirty: true);
        }

        public ArcParameter(ArcParameter ACP)
        {
            ArgumentNullException.ThrowIfNull(ACP);
            mCenterPoint = ACP.CenterPoint;
            mRadius = ACP.Radius;
            mStartPoint = ACP.StartPoint;
            mEndPoint = ACP.EndPoint;
            mStartAngle = ACP.mStartAngle;
            mEndAngle = ACP.mEndAngle;
            mDirection = ACP.Direction;
            IsGenerated = ACP.IsGenerated;
            ClockWise = ACP.ClockWise;
            SetDirty(isDirty: true);
        }

        public ArcParameter(UnitPoint p1, UnitPoint p2, UnitPoint p3)
        {
            m_p1 = p1;
            m_p2 = p2;
            m_p3 = p3;
            UpdateArcFrom3Points();
        }

        public double GetArcBisectorAngle()
        {
            return StartAngle + (SweepAngle / 2.0);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            double num = ConversionHelper.DegressToRadians(0.0);
            double angle = StartAngle;
            double endAngle = EndAngle;
            switch (pointToChange)
            {
                case 1:
                    if ((int)StartAngle == 0)
                    {
                        angle = 360.0;
                    }
                    if ((int)endAngle == 0)
                    {
                        endAngle = 360.0;
                    }
                    mRadius = PointHelper.Distance(CenterPoint, point);
                    mStartPoint = AnglePoint(angle);
                    mEndPoint = AnglePoint(endAngle);
                    SetDirty(isDirty: true);
                    break;
                case 2:
                    angle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, point, num));
                    if (endAngle == 0.0)
                    {
                        endAngle = 360.0;
                    }
                    mStartPoint = AnglePoint(angle);
                    mEndPoint = AnglePoint(endAngle);
                    mStartAngle = angle;
                    mEndAngle = endAngle;
                    SetDirty(isDirty: true);
                    break;
                case 3:
                case 4:
                    {
                        double otherAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, point, num));
                        mEndPoint = AnglePoint(otherAngle);
                        mEndAngle = GetEndAngle();
                        SetDirty(isDirty: true);
                        break;
                    }
                default:
                    break;
            }
        }

        public void ChangeRadius(double newRadius)
        {
            Radius = newRadius;
            double angle = StartAngle;
            double num = EndAngle;
            if ((int)StartAngle == 0)
            {
                angle = 360.0;
            }
            if ((int)num == 0)
            {
                num = 360.0;
            }
            StartPoint = AnglePoint(angle);
            EndPoint = AnglePoint(num);
        }

        public UnitPoint AnglePoint(double angle)
        {
            return CircleHelper.PointOnCircle(CenterPoint, Radius, ConversionHelper.DegressToRadians(angle));
        }

        public void UpdatePointFromRAndPoints()
        {
            UpdatePointFromRAndPoints(StartAngle, EndAngle);
        }

        public void UpdatePointFromRAndPoints(double startAngle, double endAngle)
        {
            StartPoint = AnglePoint(startAngle);
            EndPoint = AnglePoint(endAngle);
            Direction = mStartAngle > mEndAngle ? CommonEnums.EArc3PDirection.kCW : CommonEnums.EArc3PDirection.kCCW;
        }

        public void UpdateStartPoint(double startAngle)
        {
            StartPoint = AnglePoint(startAngle);
            UpdateDirection();
        }

        public void UpdateEndPoint(double endAngle)
        {
            EndPoint = AnglePoint(endAngle);
            UpdateDirection();
        }

        public double GetStartAngle()
        {
            return ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, StartPoint, ConversionHelper.DegressToRadians(0.0)));
        }

        public double GetEndAngle()
        {
            return ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, EndPoint, ConversionHelper.DegressToRadians(0.0)));
        }

        public void SwapDirection()
        {
            Direction = (Direction != CommonEnums.EArc3PDirection.kCCW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        private void UpdateDirection()
        {
            Direction = (!(StartAngle > EndAngle)) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        public override void AddOffset(UnitPoint offset)
        {
            mCenterPoint = CenterPoint + offset;
            mStartPoint = StartPoint + offset;
            mEndPoint = EndPoint + offset;
            SetDirty(isDirty: true);
        }

        public override IShapeParameter CloneParameter()
        {
            ArcParameter arcParameter = new(this);
            CloneExtraPropertiesTo(arcParameter);
            return arcParameter;
        }

        public override void ChangeParameterOrder()
        {
            ClockWise = !ClockWise;
            SetDirty(isDirty: true);
        }

        public static double GetSweep(double start, double end, CommonEnums.EArc3PDirection direction)
        {
            double result = 360.0;
            if (start == end)
            {
                return 0.0;
            }
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                result = (!(end >= start)) ? (360.0 - (start - end)) : (end - start);
            }
            if (direction == CommonEnums.EArc3PDirection.kCW)
            {
                result = (!(end >= start)) ? (0.0 - (start - end)) : (0.0 - (360.0 - (end - start)));
            }
            return result;
        }

        public void UpdateArcFrom3Points()
        {
            mCenterPoint = ArcHelper.GetCenterPointFrom3Points(m_p1, m_p2, m_p3);
            StartAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(mCenterPoint, m_p1, 0.0));
            EndAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(mCenterPoint, m_p3, 0.0));
            SetPoint(1, m_p1);
            SetPoint(2, m_p2);
            SetPoint(3, m_p3);
            StartAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(mCenterPoint, m_p1, 0.0));
            EndAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(mCenterPoint, m_p3, 0.0));
            double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(m_p1, m_p3, 0.0));
            double secondAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(m_p1, m_p2, 0.0));
            double angleDifference = num - secondAngle;
            CommonEnums.EArc3PDirection eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
            if (angleDifference is < 0.0 or > 180.0)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
            }
            if (num == 0.0)
            {
                eArc3PDirection = (angleDifference < -180.0) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            }
            if (num == 90.0 && angleDifference < -180.0)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
            }
            if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
            {
                (StartAngle, EndAngle) = (EndAngle, StartAngle);
            }
        }

        public CurveParameter GetCurveParameter()
        {
            return new CurveParameter(CenterPoint, Radius, StartPoint, EndPoint, Direction);
        }

        public LightCurveParameter GetLightCurveParameter()
        {
            return new LightCurveParameter(CenterPoint.XWhole, CenterPoint.YWhole, Radius, StartPoint.XWhole, StartPoint.YWhole, EndPoint.XWhole, EndPoint.YWhole, StartAngle, EndAngle, Direction);
        }

        public bool IsAngleOnArc(double angle, double tolerance)
        {
            return ArcHelper.IsAngleOnArc(this, angle, tolerance);
        }
    }
}
