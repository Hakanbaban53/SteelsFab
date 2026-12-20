using System;
using System.Collections.Generic;
using System.ComponentModel;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [Description("Expand to see the Arc3 Parameters")]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    public partial class Arc3Parameter : IShapeParameter
    {
        public CommonEnums.eArc3Type Arc3Type => mType;

        public UnitPoint P1
        {
            get
            {
                return mP1;
            }
            set
            {
                mP1 = value;
                UpdateArcFrom3Points();
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint P2
        {
            get
            {
                return mP2;
            }
            set
            {
                mP2 = value;
                UpdateArcFrom3Points();
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint P3
        {
            get
            {
                return mP3;
            }
            set
            {
                mP3 = value;
                UpdateArcFrom3Points();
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

        [LocalizedDisplayName("Center")]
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

        [LocalizedDisplayName("Radius")]
        public double Radius
        {
            get
            {
                return mRadius;
            }
            set
            {
                mRadius = value;
                SetDirty(isDirty: true);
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
                mP1 = HitUtil.LineEndpointFloating(mCenterPoint, ConversionHelper.DegressToRadians(mStartAngle), Radius, bool_0: false);
                SetDirty(isDirty: true);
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
                mP3 = HitUtil.LineEndpointFloating(mCenterPoint, ConversionHelper.DegressToRadians(mEndAngle), Radius, bool_0: false);
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("Direction")]
        public CommonEnums.eArc3PDirection Direction
        {
            get
            {
                return m_direction;
            }
            set
            {
                m_direction = value;
                SetDirty(isDirty: true);
            }
        }

        public static string ObjectType => "arc2p";

        public override UnitPoint[] Points
        {
            get
            {
                return new UnitPoint[3] { mP1, mP2, mP3 };
            }
            set
            {
                mP1 = value[0];
                mP2 = value[1];
                mP3 = value[2];
                UpdateArcFrom3Points();
            }
        }

        [LocalizedDisplayName("SweepAngle")]
        public double SweepAngle => GetSweep(StartAngle, EndAngle, Direction);

        public Arc3Parameter(CommonEnums.eArc3Type type, UnitPoint centerPoint, double radius, double startAngle, double endAngle, CommonEnums.eArc3PDirection direction)
        {
            mType = type;
            mP1 = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(startAngle), radius, bool_0: false);
            mP3 = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(endAngle), radius, bool_0: false);
            mP2 = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(startAngle + GetSweep(startAngle, endAngle, direction) / 2.0), radius, bool_0: false);
            UpdateArcFrom3Points();
        }

        public Arc3Parameter(CommonEnums.eArc3Type type, UnitPoint p1, UnitPoint p2, UnitPoint p3)
        {
            mType = type;
            mP1 = p1;
            mP2 = p2;
            mP3 = p3;
            UpdateArcFrom3Points();
        }

        public Arc3Parameter(Arc3Parameter parameter)
            : this(parameter.mType, parameter.P1, parameter.P2, parameter.P3)
        {
        }

        public double GetSweep(double start, double end, CommonEnums.eArc3PDirection direction)
        {
            double result = 360.0;
            if (start == end)
            {
                return result;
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

        public bool IsPointsInLine()
        {
            double num = LineHelper.LineSlope(P1, P2);
            double num2 = LineHelper.LineSlope(P1, P3);
            return num == num2;
        }

        public void UpdateCenterNodeFromAngles()
        {
            double double_ = StartAngle + SweepAngle / 2.0;
            mP2 = CircleHelper.PointOnCircle(mCenterPoint, mRadius, ConversionHelper.DegressToRadians(double_));
        }

        private void UpdateArcFrom3Points()
        {
            if (mP1.IsEmpty || mP2.IsEmpty || mP3.IsEmpty)
            {
                return;
            }
            mCenterPoint = ArcHelper.GetCenterPointFrom3Points(mP1, mP2, mP3);
            if (!mCenterPoint.IsEmpty)
            {
                Direction = ShapeHelper.GetDirection(new List<UnitPoint> { mP1, mP2, mP3, mP1 });
                mRadius = PointHelper.Distance(mCenterPoint, mP1);
                mStartAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(mCenterPoint, mP1, 0.0));
                mEndAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(mCenterPoint, mP3, 0.0));
                if (IsArc2())
                {
                    UpdateCenterNodeFromAngles();
                }
            }
        }

        public override string ToString()
        {
            return GetInfoAsString();
        }

        public string GetInfoAsString()
        {
            return $"Arc@{CenterPoint.PosAsString()}, r={Radius:f4}, A1={StartAngle:f4}, A2={EndAngle:f4}";
        }

        public override void ChangeParameterOrder()
        {
            Direction = (Direction != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            if (pointToChange > 3)
            {
                return;
            }
            if (IsArc2())
            {
                switch (pointToChange)
                {
                    case 0:
                        mP1 = point;
                        break;
                    case 1:
                        mP3 = point;
                        break;
                    case 2:
                    case 3:
                        mP2 = point;
                        break;
                }
            }
            else
            {
                switch (pointToChange)
                {
                    case 0:
                        mP1 = point;
                        break;
                    case 1:
                        mP2 = point;
                        break;
                    case 2:
                    case 3:
                        mP3 = point;
                        break;
                }
            }
            UpdateArcFrom3Points();
            SetDirty(isDirty: true);
        }

        public override void AddOffset(UnitPoint offset)
        {
            mP2 += offset;
            mP1 += offset;
            mP3 += offset;
            UpdateArcFrom3Points();
        }

        public override IShapeParameter CloneParameter()
        {
            Arc3Parameter arc3Parameter = new(this);
            CloneExtraPropertiesTo(arc3Parameter);
            return arc3Parameter;
        }

        public UnitPoint AnglePoint(double angle)
        {
            return CircleHelper.PointOnCircle(CenterPoint, Radius, ConversionHelper.DegressToRadians(angle));
        }

        public bool IsArc2()
        {
            return mType == CommonEnums.eArc3Type.kArc3P132;
        }

        public ArcParameter GetArcParameter()
        {
            if (Direction == CommonEnums.eArc3PDirection.kCCW)
            {
                return new ArcParameter(CenterPoint, Radius, P1, P3, CommonEnums.eArc3PDirection.kCCW);
            }
            return new ArcParameter(CenterPoint, Radius, P3, P1, CommonEnums.eArc3PDirection.kCCW);
        }

        public CurveParameter GetCurveParameter()
        {
            return new CurveParameter(CenterPoint, Radius, P1, P3, Direction);
        }

        public LightCurveParameter GetLightCurveParameter()
        {
            return new LightCurveParameter(CenterPoint.XWhole, CenterPoint.YWhole, Radius, P1.XWhole, P1.YWhole, P3.XWhole, P3.YWhole, StartAngle, EndAngle, Direction);
        }

        public double GetArcBisectorAngle()
        {
            return StartAngle + SweepAngle / 2.0;
        }
    }
}
