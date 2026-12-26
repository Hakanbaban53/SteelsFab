using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    [TypeConverter(typeof(PropertyTypeConverter))]
    [Description("Expand to see the Line Parameters")]
    internal partial class LineParameter : IShapeParameter
    {
        [LocalizedDisplayName("Length")]
        [LocalizedDescription("Length")]
        [LocCategory("Line")]
        public double Length
        {
            get => PointHelper.Distance(StartPoint, EndPoint, isRounded: true).RoundToSmallPrecision(); set => EndPoint = HitUtil.LineEndpointFloating(StartPoint, ConversionHelper.DegressToRadians(Angle), value, roundToWhole: false);
        }

        [LocalizedDisplayName("Angle")]
        [LocCategory("Line")]
        [LocalizedDescription("Angle")]
        public double Angle
        {
            get => LineHelper.LineAngle(StartPoint, EndPoint).RoundToSmallPrecision(); set => EndPoint = HitUtil.LineEndpointFloating(StartPoint, ConversionHelper.DegressToRadians(value), Length, roundToWhole: false);
        }

        [LocCategory("Points")]
        [Browsable(false)]
        [LocalizedDescription("Start_Point_of_Line")]
        [LocalizedDisplayName("StartPoint")]
        public UnitPoint StartPoint
        {
            get => mStartPoint;
            set
            {
                mStartPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("EndPoint")]
        [Browsable(false)]
        [LocCategory("Points")]
        [LocalizedDescription("End_Point_of_Line")]
        public UnitPoint EndPoint
        {
            get => mEndPoint;
            set
            {
                mEndPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public override UnitPoint[] Points
        {
            get => [StartPoint, EndPoint];
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                StartPoint = value[0];
                EndPoint = value[1];
            }
        }

        public LineParameter(UnitPoint P1, UnitPoint P2)
        {
            mStartPoint = P1;
            mEndPoint = P2;
            SetDirty(isDirty: true);
        }

        public LineParameter(UnitPoint P1, UnitPoint P2, bool isGenerated)
        {
            mStartPoint = P1;
            mEndPoint = P2;
            IsGenerated = isGenerated;
            SetDirty(isDirty: true);
        }

        public LineParameter(LineParameter P1)
        {
            ArgumentNullException.ThrowIfNull(P1);
            mStartPoint = P1.StartPoint;
            mEndPoint = P1.EndPoint;
            IsGenerated = P1.IsGenerated;
            SetDirty(isDirty: true);
        }

        public override void AddOffset(UnitPoint offset)
        {
            mStartPoint = StartPoint + offset;
            mEndPoint = EndPoint + offset;
            SetDirty(isDirty: true);
        }

        public override IShapeParameter CloneParameter()
        {
            LineParameter lineParameter = NewLine(this);
            CloneExtraPropertiesTo(lineParameter);
            return lineParameter;
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            if (pointToChange == 0)
            {
                StartPoint = new UnitPoint(point.X, point.Y);
            }
            else
            {
                EndPoint = new UnitPoint(point.X, point.Y);
            }
        }

        public override void ChangeParameterOrder()
        {
            UnitPoint startPoint = StartPoint;
            mStartPoint = EndPoint;
            mEndPoint = startPoint;
            (EpExtendedDistance, SpExtendedDistance) = (SpExtendedDistance, EpExtendedDistance);
            SetDirty(isDirty: true);
        }

        public void ExtendLineToPoint(UnitPoint newpoint)
        {
            UnitPoint unitPoint = LineHelper.NearestPointOnLine(StartPoint, EndPoint, newpoint, isUnbounded: true);
            if (PointHelper.Distance(unitPoint, StartPoint) < PointHelper.Distance(unitPoint, EndPoint))
            {
                StartPoint = unitPoint;
            }
            else
            {
                EndPoint = unitPoint;
            }
        }

        public void ExtendLineToPoint(UnitPoint newpoint, bool extendToStartPoint)
        {
            UnitPoint unitPoint = LineHelper.NearestPointOnLine(StartPoint, EndPoint, newpoint, isUnbounded: true);
            if (extendToStartPoint)
            {
                StartPoint = unitPoint;
            }
            else
            {
                EndPoint = unitPoint;
            }
        }

        public void AdjustEndPointsToInsterSection(UnitPoint lineHitPoint, UnitPoint intersectionPoint)
        {
            double num = PointHelper.Distance(lineHitPoint, StartPoint);
            double distance = PointHelper.Distance(intersectionPoint, StartPoint);
            if (num <= distance)
            {
                EndPoint = intersectionPoint;
            }
            else
            {
                StartPoint = intersectionPoint;
            }
        }

        public void AdjustEndPointsToInsterSection(UnitPoint intersectionPoint, bool extendToStartPoint)
        {
            if (extendToStartPoint)
            {
                StartPoint = intersectionPoint;
            }
            else
            {
                EndPoint = intersectionPoint;
            }
        }

        public bool IsConnected(LineParameter parameter, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(parameter);
            return StartPoint.IsConnected(parameter.StartPoint, tolerance) || StartPoint.IsConnected(parameter.EndPoint, tolerance) || EndPoint.IsConnected(parameter.StartPoint, tolerance) || EndPoint.IsConnected(parameter.EndPoint, tolerance);
        }

        public static IEnumerable<LineParameter> GetLines(IList<UnitPoint> unitPoints)
        {
            List<LineParameter> list = [];
            ArgumentNullException.ThrowIfNull(unitPoints);
            if (unitPoints.Count < 2)
            {
                return list;
            }
            for (int i = 1; i < unitPoints.Count; i++)
            {
                list.Add(new LineParameter(unitPoints[i - 1], unitPoints[i]));
            }
            return list;
        }

        public static LineParameter NewLine(LineParameter line)
        {
            ArgumentNullException.ThrowIfNull(line);
            return new LineParameter(new UnitPoint(line.StartPoint.XWhole, line.StartPoint.YWhole), new UnitPoint(line.EndPoint.XWhole, line.EndPoint.YWhole));
        }
    }
}
