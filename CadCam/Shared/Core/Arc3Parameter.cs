using ProtoBuf;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    [Description("Expand to see the Arc3 Parameters")]
    [TypeConverter(typeof(PropertyTypeConverter))]
    internal partial class Arc3Parameter : IShapeParameter
    {
        [field: ProtoMember(1)]
        [LegacyName("mType")]
        public CommonEnums.EArc3Type Arc3Type { get; }

        public UnitPoint P1
        {
            get => mP1;
            set
            {
                mP1 = value;
                UpdateArcFrom3Points();
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint P2
        {
            get => mP2;
            set
            {
                mP2 = value;
                UpdateArcFrom3Points();
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint P3
        {
            get => mP3;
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
                double middleAngle = StartAngle + (SweepAngle / 2.0);
                return CircleHelper.PointOnCircle(CenterPoint, Radius, ConversionHelper.DegressToRadians(middleAngle));
            }
        }

        [LocalizedDisplayName("Center")]
        public UnitPoint CenterPoint
        {
            get => mCenterPoint;
            set
            {
                mCenterPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("Radius")]
        public double Radius
        {
            get => mRadius;
            set
            {
                mRadius = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get => mStartAngle;
            set
            {
                mStartAngle = value;
                mP1 = HitUtil.LineEndpointFloating(mCenterPoint, ConversionHelper.DegressToRadians(mStartAngle), Radius, roundToWhole: false);
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("EndAngle")]
        public double EndAngle
        {
            get => mEndAngle;
            set
            {
                mEndAngle = value;
                mP3 = HitUtil.LineEndpointFloating(mCenterPoint, ConversionHelper.DegressToRadians(mEndAngle), Radius, roundToWhole: false);
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("Direction")]
        public CommonEnums.EArc3PDirection Direction
        {
            get => m_direction;
            set
            {
                m_direction = value;
                SetDirty(isDirty: true);
            }
        }

        public static string ObjectType => "arc2p";

        public override UnitPoint[] Points
        {
            get => [mP1, mP2, mP3];
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                mP1 = value[0];
                mP2 = value[1];
                mP3 = value[2];
                UpdateArcFrom3Points();
            }
        }

        [LocalizedDisplayName("SweepAngle")]
        public double SweepAngle => GetSweep(StartAngle, EndAngle, Direction);

        public Arc3Parameter(CommonEnums.EArc3Type type, UnitPoint centerPoint, double radius, double startAngle, double endAngle, CommonEnums.EArc3PDirection direction)
        {
            Arc3Type = type;
            mP1 = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(startAngle), radius, roundToWhole: false);
            mP3 = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(endAngle), radius, roundToWhole: false);
            mP2 = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(startAngle + (GetSweep(startAngle, endAngle, direction) / 2.0)), radius, roundToWhole: false);
            UpdateArcFrom3Points();
        }

        public Arc3Parameter(CommonEnums.EArc3Type type, UnitPoint p1, UnitPoint p2, UnitPoint p3)
        {
            Arc3Type = type;
            mP1 = p1;
            mP2 = p2;
            mP3 = p3;
            UpdateArcFrom3Points();
        }

        public Arc3Parameter(Arc3Parameter parameter)
            : this((parameter ?? throw new ArgumentNullException(nameof(parameter))).Arc3Type, parameter.P1, parameter.P2, parameter.P3)
        {
        }

        public static double GetSweep(double start, double end, CommonEnums.EArc3PDirection direction)
        {
            double result = 360.0;
            if (start == end)
            {
                return result;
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

        public bool IsPointsInLine()
        {
            double num = LineHelper.LineSlope(P1, P2);
            double closingSlope = LineHelper.LineSlope(P1, P3);
            return num == closingSlope;
        }

        public void UpdateCenterNodeFromAngles()
        {
            double middleAngle = StartAngle + (SweepAngle / 2.0);
            mP2 = CircleHelper.PointOnCircle(mCenterPoint, mRadius, ConversionHelper.DegressToRadians(middleAngle));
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
                Direction = ShapeHelper.GetDirection([mP1, mP2, mP3, mP1]);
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
            Direction = (Direction != CommonEnums.EArc3PDirection.kCCW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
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
                    default:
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
                    default:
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
            return Arc3Type == CommonEnums.EArc3Type.kArc3P132;
        }

        public ArcParameter GetArcParameter()
        {
            return Direction == CommonEnums.EArc3PDirection.kCCW
                ? new ArcParameter(CenterPoint, Radius, P1, P3, CommonEnums.EArc3PDirection.kCCW)
                : new ArcParameter(CenterPoint, Radius, P3, P1, CommonEnums.EArc3PDirection.kCCW);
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
            return StartAngle + (SweepAngle / 2.0);
        }
    }
}
