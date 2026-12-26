using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAD.Input.InputParamClasses
{
    internal class ArcInputParameter : ShapeEditInputParameters
    {
        private UnitPoint mCenterPoint;

        private UnitPoint mStartPoint = new(0.0, 0.0);

        private UnitPoint mEndPoint = new(0.0, 0.0);
        private double mStartAngle;

        private double mEndAngle;

        private double _Xc;

        private double _Yc;

        private double _Radius;

        public UnitPoint CenterPoint
        {
            get => mCenterPoint; set => mCenterPoint = value;
        }

        public UnitPoint StartPoint { get; set; }

        public UnitPoint EndPoint { get; set; }

        [LocalizedDisplayName("Direction")]
        public CommonEnums.EArc3PDirection Direction { get; set; } = CommonEnums.EArc3PDirection.kCCW;

        [LocalizedDisplayName("SweepAngle")]
        public double SweepAngle => ArcParameter.GetSweep(StartAngle, EndAngle, Direction);

        [LocCategory("")]
        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get => mStartAngle;
            set
            {
                mStartAngle = value;
                UpdateStartPoint(value);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndAngle")]
        [LocCategory("")]
        public double EndAngle
        {
            get => mEndAngle;
            set
            {
                mEndAngle = value;
                UpdateEndPoint(value);
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xc
        {
            get => _Xc;
            set
            {
                _Xc = value;
                if (ParameterHelper.IsValidValue(value) && ParameterHelper.IsValidValue(_Yc))
                {
                    UnitPoint unitPoint = mCenterPoint;
                    mCenterPoint = new UnitPoint(value, _Yc);
                    UpdateStartAndEndPoints(mCenterPoint - unitPoint);
                }
                NotifyAll();
            }
        }

        [LocalizedDisplayName("CenterPoint", "-Y")]
        [LocCategory("")]
        public double Yc
        {
            get => _Yc;
            set
            {
                _Yc = value;
                if (ParameterHelper.IsValidValue(value) && ParameterHelper.IsValidValue(_Xc))
                {
                    UnitPoint unitPoint = mCenterPoint;
                    mCenterPoint = new UnitPoint(_Xc, value);
                    UpdateStartAndEndPoints(mCenterPoint - unitPoint);
                }
                NotifyAll();
            }
        }

        [LocCategory("")]
        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("Radius")]
        public double Radius
        {
            get => _Radius;
            set
            {
                if (!ParameterHelper.IsNegative(value))
                {
                    _Radius = value;
                    UpdatePointFromRAndPoints();
                    NotifyAll();
                }
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-X")]
        public double Xs
        {
            get => mStartPoint.X;
            set
            {
                mStartPoint = new UnitPoint(value, mStartPoint.YWhole);
                mStartAngle = CalculateStartAngle();
            }
        }

        [LocalizedDisplayName("StartPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ys
        {
            get => mStartPoint.Y;
            set
            {
                mStartPoint = new UnitPoint(mStartPoint.XWhole, value);
                mStartAngle = CalculateStartAngle();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-X")]
        public double Xe
        {
            get => mEndPoint.X;
            set
            {
                mEndPoint = new UnitPoint(value, mEndPoint.YWhole);
                mEndAngle = CalculateEndAngle();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-Y")]
        public double Ye
        {
            get => mEndPoint.Y;
            set
            {
                mEndPoint = new UnitPoint(mEndPoint.XWhole, value);
                mEndAngle = CalculateEndAngle();
            }
        }

        public ArcInputParameter()
        {
        }

        public ArcInputParameter(ArcParameter? arcParam)
        {
            System.ArgumentNullException.ThrowIfNull(arcParam);
            Direction = arcParam.Direction;
            _Radius = arcParam.Radius;
            mStartAngle = arcParam.StartAngle;
            mEndAngle = arcParam.EndAngle;
            mCenterPoint = arcParam.CenterPoint;
            _Xc = arcParam.CenterPoint.XWhole;
            _Yc = arcParam.CenterPoint.YWhole;
            Xs = arcParam.StartPoint.XWhole;
            Ys = arcParam.StartPoint.YWhole;
            Xe = arcParam.EndPoint.XWhole;
            Ye = arcParam.EndPoint.YWhole;
            mStartPoint = AnglePoint(arcParam.StartAngle);
            mEndPoint = AnglePoint(arcParam.EndAngle);
        }

        public ArcInputParameter(ArcInputParameter arcParam)
        {
            System.ArgumentNullException.ThrowIfNull(arcParam);
            Direction = arcParam.Direction;
            _Radius = arcParam.Radius;
            mStartAngle = arcParam.StartAngle;
            mEndAngle = arcParam.EndAngle;
            _Xc = mCenterPoint.XWhole = arcParam.CenterPoint.XWhole;
            _Yc = mCenterPoint.YWhole = arcParam.CenterPoint.YWhole;
            Xs = arcParam.StartPoint.XWhole;
            Ys = arcParam.StartPoint.YWhole;
            Xe = arcParam.EndPoint.XWhole;
            Ye = arcParam.EndPoint.YWhole;
            mStartPoint = AnglePoint(arcParam.StartAngle);
            mEndPoint = AnglePoint(arcParam.EndAngle);
        }

        private void UpdateStartAndEndPoints(UnitPoint offset)
        {
            mStartPoint += offset;
            mEndPoint += offset;
            UpdateStartEndPointLocal();
        }

        private static void UpdateStartAndEndPointsV2(UnitPoint startPoint, UnitPoint endPoint, UnitPoint offset, ref UnitPoint newstartPoint, ref UnitPoint newendPoint)
        {
            startPoint += offset;
            endPoint += offset;
            newstartPoint = startPoint;
            newendPoint = endPoint;
        }

        public UnitPoint AnglePoint(double angle)
        {
            return CircleHelper.PointOnCircle(new UnitPoint(Xc, Yc), Radius, ConversionHelper.DegressToRadians(angle));
        }

        public void UpdateStartPoint(double startAngle)
        {
            if (ParameterHelper.IsValidUnitPoint(CenterPoint))
            {
                mStartPoint = AnglePoint(startAngle);
                UpdateDirection();
            }
        }

        public void UpdateEndPoint(double endAngle)
        {
            if (ParameterHelper.IsValidUnitPoint(CenterPoint))
            {
                mEndPoint = AnglePoint(endAngle);
                UpdateDirection();
            }
        }

        private double CalculateStartAngle()
        {
            UnitPoint unitPoint = new(Xc, Yc);
            UnitPoint otherUnitPoint = new(Xs, Ys);
            UnitPoint thirdUnitPoint = new(Xe, Ye);
            if (ParameterHelper.IsValidUnitPoint(unitPoint) && ParameterHelper.IsValidUnitPoint(otherUnitPoint) && ParameterHelper.IsValidUnitPoint(thirdUnitPoint))
            {
                double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, otherUnitPoint, ConversionHelper.DegressToRadians(0.0)));
                double midAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, thirdUnitPoint, ConversionHelper.DegressToRadians(0.0)));
                return Direction == CommonEnums.EArc3PDirection.kCW && midAngle <= num ? midAngle : num;
            }
            return mStartAngle;
        }

        private double CalculateEndAngle()
        {
            UnitPoint unitPoint = new(Xc, Yc);
            UnitPoint otherUnitPoint = new(Xs, Ys);
            UnitPoint thirdUnitPoint = new(Xe, Ye);
            if (ParameterHelper.IsValidUnitPoint(unitPoint) && ParameterHelper.IsValidUnitPoint(otherUnitPoint) && ParameterHelper.IsValidUnitPoint(thirdUnitPoint))
            {
                double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, otherUnitPoint, ConversionHelper.DegressToRadians(0.0)));
                double midAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, thirdUnitPoint, ConversionHelper.DegressToRadians(0.0)));
                if (Direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    if (midAngle < num)
                    {
                        return num - midAngle > 0.1 ? midAngle + 360.0 : midAngle;
                    }
                }
                else if (midAngle <= num)
                {
                    return num;
                }
                return midAngle;
            }
            return mEndAngle;
        }

        private void UpdateDirection()
        {
            if (ParameterHelper.IsValidValue(mStartAngle) && ParameterHelper.IsValidValue(mEndAngle))
            {
                Direction = (!(mStartAngle > mEndAngle)) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            }
        }

        public void UpdatePointFromRAndPoints()
        {
            UpdatePointFromRAndPoints(StartAngle, EndAngle);
        }

        public void UpdatePointFromRAndPoints(double startAngle, double endAngle)
        {
            mStartPoint = AnglePoint(startAngle);
            mEndPoint = AnglePoint(endAngle);
            UpdateStartEndPointLocal();
            Direction = mStartAngle > mEndAngle ? CommonEnums.EArc3PDirection.kCW : CommonEnums.EArc3PDirection.kCCW;
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
            System.ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ShapeParam is ArcParameter arcParameter)
                {
                    UnitPoint centerPoint = arcParameter.CenterPoint;
                    double centerX = ParameterHelper.IsValidValue(Xc) ? Xc : arcParameter.CenterPoint.XWhole;
                    double centerY = ParameterHelper.IsValidValue(Yc) ? Yc : arcParameter.CenterPoint.YWhole;
                    arcParameter.CenterPoint = new UnitPoint(centerX, centerY);
                    UnitPoint newstartPoint = arcParameter.StartPoint;
                    UnitPoint newendPoint = arcParameter.EndPoint;
                    UpdateStartAndEndPointsV2(arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.CenterPoint - centerPoint, ref newstartPoint, ref newendPoint);
                    arcParameter.StartPoint = newstartPoint;
                    arcParameter.EndPoint = newendPoint;
                    if (ParameterHelper.IsValidValue(StartAngle))
                    {
                        arcParameter.StartAngle = StartAngle;
                    }
                    if (ParameterHelper.IsValidValue(EndAngle))
                    {
                        arcParameter.EndAngle = EndAngle;
                    }
                    if (ParameterHelper.IsValidValue(Radius))
                    {
                        arcParameter.Radius = Radius;
                    }
                    item.ShapeParam = arcParameter;
                }
                else if (item.ShapeParam is Arc3Parameter arc3Parameter)
                {
                    double arc3CenterX = ParameterHelper.IsValidValue(Xc) ? Xc : arc3Parameter.CenterPoint.XWhole;
                    double arc3CenterY = ParameterHelper.IsValidValue(Yc) ? Yc : arc3Parameter.CenterPoint.YWhole;
                    arc3Parameter.CenterPoint = new UnitPoint(arc3CenterX, arc3CenterY);
                    if (ParameterHelper.IsValidValue(StartAngle))
                    {
                        arc3Parameter.StartAngle = StartAngle;
                    }
                    if (ParameterHelper.IsValidValue(EndAngle))
                    {
                        arc3Parameter.EndAngle = EndAngle;
                    }
                    if (ParameterHelper.IsValidValue(Radius))
                    {
                        arc3Parameter.Radius = Radius;
                    }
                    Arc3Parameter shapeParam = new(arc3Parameter.Arc3Type, arc3Parameter.CenterPoint, arc3Parameter.Radius, arc3Parameter.StartAngle, arc3Parameter.EndAngle, arc3Parameter.Direction);
                    item.ShapeParam = shapeParam;
                    item.ShapeParam.Layer = arc3Parameter.Layer;
                }
                item.UpdateInRTree();
            }
        }

        private void UpdateStartEndPointLocal()
        {
            Xs = mStartPoint.XWhole;
            Ys = mStartPoint.YWhole;
            Xe = mEndPoint.XWhole;
            Ye = mEndPoint.YWhole;
            StartPoint = new UnitPoint(Xs, Ys);
            EndPoint = new UnitPoint(Xe, Ye);
        }
    }
}
