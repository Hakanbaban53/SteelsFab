using System;
using System.ComponentModel;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    [Description("Expand to see the Arc Parameters")]
    public partial class ArcParameter : IShapeParameter
    {
        [LocalizedDisplayName("SweepAngle")]
        public double SweepAngle => GetSweep(StartAngle, EndAngle, Direction);

        [LocalizedDisplayName("CenterPoint")]
        [Browsable(false)]
        public UnitPoint CenterPoint
        {
            get
            {
                return mCenterPoint;
            }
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
            get
            {
                return mStartPoint;
            }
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
            get
            {
                return mEndPoint;
            }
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
            get
            {
                return mRadius;
            }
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
        public CommonEnums.eArc3PDirection Direction
        {
            get
            {
                return mDirection;
            }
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
            get
            {
                if (!ClockWise)
                {
                    return new UnitPoint[3] { StartPoint, CenterPoint, EndPoint };
                }
                return new UnitPoint[3] { EndPoint, CenterPoint, StartPoint };
            }
            set
            {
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
                double double_ = StartAngle + SweepAngle / 2.0;
                return CircleHelper.PointOnCircle(CenterPoint, Radius, ConversionHelper.DegressToRadians(double_));
            }
        }

        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get
            {
                return mStartAngle;
            }
            set
            {
                mStartAngle = value;
                UpdateStartPoint(value);
            }
        }

        [LocalizedDisplayName("EndAngle")]
        public double EndAngle
        {
            get
            {
                return mEndAngle;
            }
            set
            {
                mEndAngle = value;
                UpdateEndPoint(value);
            }
        }

        public ArcParameter(UnitPoint C1, double R1, UnitPoint A1, UnitPoint A2, CommonEnums.eArc3PDirection dir)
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

        public ArcParameter(UnitPoint C1, double R1, UnitPoint A1, UnitPoint A2, CommonEnums.eArc3PDirection dir, bool isGenerated)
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
            return StartAngle + SweepAngle / 2.0;
        }

        public override void SetPoint(int pointtochange, UnitPoint point)
        {
            double num = ConversionHelper.DegressToRadians(0.0);
            double angle = StartAngle;
            double num2 = EndAngle;
            switch (pointtochange)
            {
                case 1:
                    if ((int)StartAngle == 0)
                    {
                        angle = 360.0;
                    }
                    if ((int)num2 == 0)
                    {
                        num2 = 360.0;
                    }
                    mRadius = PointHelper.Distance(CenterPoint, point);
                    mStartPoint = AnglePoint(angle);
                    mEndPoint = AnglePoint(num2);
                    SetDirty(isDirty: true);
                    break;
                case 2:
                    angle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, point, num));
                    if (num2 == 0.0)
                    {
                        num2 = 360.0;
                    }
                    mStartPoint = AnglePoint(angle);
                    mEndPoint = AnglePoint(num2);
                    mStartAngle = angle;
                    mEndAngle = num2;
                    SetDirty(isDirty: true);
                    break;
                case 3:
                case 4:
                    {
                        double angle2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, point, num));
                        mEndPoint = AnglePoint(angle2);
                        mEndAngle = GetEndAngle();
                        SetDirty(isDirty: true);
                        break;
                    }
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
            if (mStartAngle > mEndAngle)
            {
                Direction = CommonEnums.eArc3PDirection.kCW;
            }
            else
            {
                Direction = CommonEnums.eArc3PDirection.kCCW;
            }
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
            Direction = (Direction != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
        }

        private void UpdateDirection()
        {
            Direction = (!(StartAngle > EndAngle)) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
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

        public double GetSweep(double start, double end, CommonEnums.eArc3PDirection direction)
        {
            double result = 360.0;
            if (start == end)
            {
                return 0.0;
            }
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                result = (!(end >= start)) ? (360.0 - (start - end)) : (end - start);
            }
            if (direction == CommonEnums.eArc3PDirection.kCW)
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
            double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(m_p1, m_p2, 0.0));
            double num3 = num - num2;
            CommonEnums.eArc3PDirection eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
            if (num3 < 0.0 || num3 > 180.0)
            {
                eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
            }
            if (num == 0.0)
            {
                eArc3PDirection = (num3 < -180.0) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            }
            if (num == 90.0 && num3 < -180.0)
            {
                eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
            }
            if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
            {
                double endAngle = EndAngle;
                EndAngle = StartAngle;
                StartAngle = endAngle;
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
