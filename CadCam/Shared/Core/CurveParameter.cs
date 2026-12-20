using System;
using System.ComponentModel;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [Description("Expand to see the Arc Parameters")]
    [ProtoContract(SkipConstructor = true)]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    public class CurveParameter : IShapeParameter
    {
        [ProtoMember(1)]
        protected double mRadius;

        [ProtoMember(2)]
        protected UnitPoint mCenterPoint;

        [ProtoMember(3)]
        protected UnitPoint mStartPoint = new(0.0, 0.0);

        [ProtoMember(4)]
        protected UnitPoint mEndPoint = new(0.0, 0.0);

        [ProtoMember(5)]
        private double mStartAngle;

        [ProtoMember(6)]
        private double mEndAngle;

        [ProtoMember(7)]
        private CommonEnums.eArc3PDirection mDirection;

        [ProtoMember(8)]
        private UnitPoint m_p1 = UnitPoint.Empty;

        [ProtoMember(9)]
        private UnitPoint m_p2 = UnitPoint.Empty;

        [ProtoMember(10)]
        private UnitPoint m_p3 = UnitPoint.Empty;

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
                mStartAngle = PointToAngle(CenterPoint, mStartPoint);
                SetDirty(isDirty: true);
            }
        }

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
                mEndAngle = PointToAngle(CenterPoint, mEndPoint);
                SetDirty(isDirty: true);
            }
        }

        [LocCategory("Radius")]
        [LocalizedDisplayName("Radius")]
        [LocalizedDescription("Radius_of_Arc")]
        public double Radius
        {
            get
            {
                return mRadius;
            }
            set
            {
                mRadius = value;
                UpdatePointFromRAndPoints();
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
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
        public override UnitPoint[] Points
        {
            get
            {
                if (Direction != CommonEnums.eArc3PDirection.kCW)
                {
                    return new UnitPoint[3] { StartPoint, CenterPoint, EndPoint };
                }
                return new UnitPoint[3] { EndPoint, CenterPoint, StartPoint };
            }
            set
            {
                StartPoint = value[0];
                CenterPoint = value[1];
                EndPoint = value[2];
            }
        }

        [LocalizedDisplayName("ArcCenter")]
        [LocCategory("ArcCenter")]
        [LocalizedDescription("Center_Of_Arc")]
        public UnitPoint ArcCenter
        {
            get
            {
                double curveBisectorAngle = GetCurveBisectorAngle();
                return CircleHelper.PointOnCircle(CenterPoint, Radius, ConversionHelper.DegressToRadians(curveBisectorAngle));
            }
        }

        [LocCategory("StartAngle")]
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
                SetDirty(isDirty: true);
            }
        }

        [LocCategory("EndAngle")]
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
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("SweepAngle")]
        public double SweepAngle => GetSweep(StartAngle, EndAngle, Direction);

        public bool FitInside => true;

        public CurveParameter(UnitPoint centerPoint, double radius, double startAngle, double endAngle)
        {
            CenterPoint = centerPoint;
            Radius = radius;
            StartPoint = AnglePoint(startAngle);
            EndPoint = AnglePoint(endAngle);
            StartAngle = startAngle;
            EndAngle = endAngle;
        }

        public CurveParameter(UnitPoint centerPoint, double radius, UnitPoint startPoint, UnitPoint endPoint, CommonEnums.eArc3PDirection dir)
        {
            CenterPoint = centerPoint;
            Radius = radius;
            Direction = dir;
            StartPoint = startPoint;
            EndPoint = endPoint;
        }

        public CurveParameter(UnitPoint centerPoint, double radius)
        {
            CenterPoint = centerPoint;
            Radius = radius;
        }

        public CurveParameter(CurveParameter curveParameter)
            : this(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartPoint, curveParameter.EndPoint, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction, curveParameter.IsGenerated)
        {
        }

        public CurveParameter(UnitPoint p1, UnitPoint p2, UnitPoint p3)
        {
            m_p1 = p1;
            m_p2 = p2;
            m_p3 = p3;
            UpdateArcFrom3Points();
        }

        private CurveParameter(UnitPoint centerPoint, double radius, UnitPoint startPoint, UnitPoint endPoint, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
        {
            mCenterPoint = centerPoint;
            mRadius = radius;
            mStartPoint = startPoint;
            mEndPoint = endPoint;
            mStartAngle = startAngle;
            mEndAngle = endAngle;
            mDirection = direction;
        }

        private CurveParameter(UnitPoint centerPoint, double radius, UnitPoint startPoint, UnitPoint endPoint, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction, bool isGenerated)
        {
            mCenterPoint = centerPoint;
            mRadius = radius;
            mStartPoint = startPoint;
            mEndPoint = endPoint;
            mStartAngle = startAngle;
            mEndAngle = endAngle;
            mDirection = direction;
            IsGenerated = isGenerated;
        }

        private CurveParameter(UnitPoint centerPoint, double radius, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
        {
            mCenterPoint = centerPoint;
            mRadius = radius;
            mStartAngle = startAngle;
            mEndAngle = endAngle;
            mDirection = direction;
            mStartPoint = AnglePoint(startAngle);
            mEndPoint = AnglePoint(endAngle);
        }

        public override void SetPoint(int pointtochange, UnitPoint point)
        {
            double num;
            num = ConversionHelper.DegressToRadians(0.0);
            double startAngle = StartAngle;
            _ = EndAngle;
            if (pointtochange == 1)
            {
                Radius = PointHelper.Distance(CenterPoint, point);
            }
            if (pointtochange == 2)
            {
                startAngle = StartAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, point, num));
                StartPoint = AnglePoint(startAngle);
            }
            if (pointtochange == 3)
            {
                double num3 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, point, num));
                EndPoint = AnglePoint(num3);
                EndAngle = num3;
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

        public double PointToAngle(UnitPoint CenterPoint, UnitPoint Point)
        {
            return ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(CenterPoint, Point, ConversionHelper.DegressToRadians(0.0)));
        }

        public void UpdatePointFromRAndPoints()
        {
            UpdatePointFromRAndPoints(StartAngle, EndAngle);
        }

        public void UpdatePointFromRAndPoints(double startAngle, double endAngle)
        {
            StartPoint = AnglePoint(startAngle);
            EndPoint = AnglePoint(endAngle);
        }

        public void SwapDirection()
        {
            Direction = (Direction != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
        }

        public override void AddOffset(UnitPoint offset)
        {
            mCenterPoint += offset;
            mStartPoint += offset;
            mEndPoint += offset;
        }

        public override IShapeParameter CloneParameter()
        {
            CurveParameter curveParameter = NewCurve(this);
            CloneExtraPropertiesTo(curveParameter);
            return curveParameter;
        }

        public override void ChangeParameterOrder()
        {
            UnitPoint startPoint = StartPoint;
            StartPoint = EndPoint;
            EndPoint = startPoint;
            Direction = (Direction != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            double spExtendedDistance = SpExtendedDistance;
            SpExtendedDistance = EpExtendedDistance;
            EpExtendedDistance = spExtendedDistance;
        }

        public double GetSweep(double start, double end, CommonEnums.eArc3PDirection direction)
        {
            double num = 360.0;
            if (start == end)
            {
                return num % 360.0;
            }
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                num = (!(end >= start)) ? (360.0 - (start - end)) : (end - start);
            }
            if (direction == CommonEnums.eArc3PDirection.kCW)
            {
                num = (!(end >= start)) ? (0.0 - (start - end)) : (0.0 - (360.0 - (end - start)));
            }
            return num % 360.0;
        }

        public void UpdateStartAngle(double startAngle)
        {
            StartPoint = AnglePoint(startAngle);
        }

        public void UpdateEndAngle(double endAngle)
        {
            EndPoint = AnglePoint(endAngle);
        }

        public double GetCurveBisectorAngle()
        {
            return StartAngle + SweepAngle / 2.0;
        }

        public static CurveParameter NewCurve(CurveParameter curve)
        {
            return new CurveParameter(curve);
        }

        public static CurveParameter NewCurve(UnitPoint centerPoint, double radius, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
        {
            return new CurveParameter(centerPoint, radius, startAngle, endAngle, direction);
        }

        public static CurveParameter GetCurveParameter(UnitPoint centerPoint, double radius, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
        {
            return NewCurve(centerPoint, radius, startAngle, endAngle, direction);
        }

        public static ArcParameter GetArcParameter(UnitPoint C1, double R1, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
        {
            if (direction == CommonEnums.eArc3PDirection.kCW)
            {
                CurveParameter curveParameter = new(C1, R1, startAngle, endAngle);
                curveParameter.Direction = CommonEnums.eArc3PDirection.kCW;
                curveParameter.ChangeParameterOrder();
                return new ArcParameter(C1, R1, curveParameter.StartAngle, curveParameter.EndAngle);
            }
            ArcParameter arcParameter = new(C1, R1, startAngle, endAngle);
            arcParameter.Direction = direction;
            return arcParameter;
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
            mStartPoint = m_p1;
            mEndPoint = m_p3;
            double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(m_p1, m_p3, 0.0));
            double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(m_p1, m_p2, 0.0));
            double num3 = num - num2;
            CommonEnums.eArc3PDirection direction = CommonEnums.eArc3PDirection.kCCW;
            if (num3 < 0.0 || num3 > 180.0)
            {
                direction = CommonEnums.eArc3PDirection.kCW;
            }
            if (num == 0.0)
            {
                direction = (num3 < -180.0) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            }
            if (num == 90.0 && num3 < -180.0)
            {
                direction = CommonEnums.eArc3PDirection.kCCW;
            }
            Direction = direction;
        }

        public bool IsAngleOnCurve(double angle, double tolerance)
        {
            return ShapeIntersectionHelperExtended.IsAngleOnCurve(this, angle, tolerance);
        }
    }
}
