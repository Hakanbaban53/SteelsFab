using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses
{
    public class ArcInputParameter : ShapeEditInputParameters
    {
        protected UnitPoint mCenterPoint;

        protected UnitPoint mStartPoint = new(0.0, 0.0);

        protected UnitPoint mEndPoint = new(0.0, 0.0);

        private CommonEnums.eArc3PDirection mDirection = CommonEnums.eArc3PDirection.kCCW;

        private double mStartAngle;

        private double mEndAngle;

        private double _Xc;

        private double _Yc;

        private double _Radius;

        public UnitPoint CenterPoint
        {
            get
            {
                return mCenterPoint;
            }
            set
            {
                mCenterPoint = value;
            }
        }

        public UnitPoint StartPoint { get; set; }

        public UnitPoint EndPoint { get; set; }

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
            }
        }

        [LocalizedDisplayName("SweepAngle")]
        public double SweepAngle => GetSweep(StartAngle, EndAngle, Direction);

        [LocCategory("")]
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
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndAngle")]
        [LocCategory("")]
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
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xc
        {
            get
            {
                return _Xc;
            }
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
            get
            {
                return _Yc;
            }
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
            get
            {
                return _Radius;
            }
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
            get
            {
                return mStartPoint.X;
            }
            set
            {
                mStartPoint = new UnitPoint(value, mStartPoint.YWhole);
                mStartAngle = GetStartAngle();
            }
        }

        [LocalizedDisplayName("StartPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ys
        {
            get
            {
                return mStartPoint.Y;
            }
            set
            {
                mStartPoint = new UnitPoint(mStartPoint.XWhole, value);
                mStartAngle = GetStartAngle();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-X")]
        public double Xe
        {
            get
            {
                return mEndPoint.X;
            }
            set
            {
                mEndPoint = new UnitPoint(value, mEndPoint.YWhole);
                mEndAngle = GetEndAngle();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-Y")]
        public double Ye
        {
            get
            {
                return mEndPoint.Y;
            }
            set
            {
                mEndPoint = new UnitPoint(mEndPoint.XWhole, value);
                mEndAngle = GetEndAngle();
            }
        }

        public ArcInputParameter()
        {
        }

        public ArcInputParameter(ArcParameter arcParam)
        {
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

        private void UpdateStartAndEndPointsV2(UnitPoint startPoint, UnitPoint endPoint, UnitPoint offset, ref UnitPoint newstartPoint, ref UnitPoint newendPoint)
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

        public double GetStartAngle()
        {
            UnitPoint unitPoint = new(Xc, Yc);
            UnitPoint unitPoint2 = new(Xs, Ys);
            UnitPoint unitPoint3 = new(Xe, Ye);
            if (ParameterHelper.IsValidUnitPoint(unitPoint) && ParameterHelper.IsValidUnitPoint(unitPoint2) && ParameterHelper.IsValidUnitPoint(unitPoint3))
            {
                double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, unitPoint2, ConversionHelper.DegressToRadians(0.0)));
                double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, unitPoint3, ConversionHelper.DegressToRadians(0.0)));
                if (Direction == CommonEnums.eArc3PDirection.kCW && num2 <= num)
                {
                    return num2;
                }
                return num;
            }
            return mStartAngle;
        }

        public double GetEndAngle()
        {
            UnitPoint unitPoint = new(Xc, Yc);
            UnitPoint unitPoint2 = new(Xs, Ys);
            UnitPoint unitPoint3 = new(Xe, Ye);
            if (ParameterHelper.IsValidUnitPoint(unitPoint) && ParameterHelper.IsValidUnitPoint(unitPoint2) && ParameterHelper.IsValidUnitPoint(unitPoint3))
            {
                double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, unitPoint2, ConversionHelper.DegressToRadians(0.0)));
                double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, unitPoint3, ConversionHelper.DegressToRadians(0.0)));
                if (Direction == CommonEnums.eArc3PDirection.kCCW)
                {
                    if (num2 < num)
                    {
                        if (num - num2 > 0.1)
                        {
                            return num2 + 360.0;
                        }
                        return num2;
                    }
                }
                else if (num2 <= num)
                {
                    return num;
                }
                return num2;
            }
            return mEndAngle;
        }

        private void UpdateDirection()
        {
            if (ParameterHelper.IsValidValue(mStartAngle) && ParameterHelper.IsValidValue(mEndAngle))
            {
                Direction = (!(mStartAngle > mEndAngle)) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            }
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

        public void UpdatePointFromRAndPoints()
        {
            UpdatePointFromRAndPoints(StartAngle, EndAngle);
        }

        public void UpdatePointFromRAndPoints(double startAngle, double endAngle)
        {
            mStartPoint = AnglePoint(startAngle);
            mEndPoint = AnglePoint(endAngle);
            UpdateStartEndPointLocal();
            if (mStartAngle > mEndAngle)
            {
                Direction = CommonEnums.eArc3PDirection.kCW;
            }
            else
            {
                Direction = CommonEnums.eArc3PDirection.kCCW;
            }
        }

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate)
        {
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ShapeParam is ArcParameter)
                {
                    ArcParameter arcParameter = (ArcParameter)item.ShapeParam;
                    UnitPoint centerPoint = arcParameter.CenterPoint;
                    double double_ = ParameterHelper.IsValidValue(Xc) ? Xc : arcParameter.CenterPoint.XWhole;
                    double double_2 = ParameterHelper.IsValidValue(Yc) ? Yc : arcParameter.CenterPoint.YWhole;
                    arcParameter.CenterPoint = new UnitPoint(double_, double_2);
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
                else if (item.ShapeParam is Arc3Parameter)
                {
                    Arc3Parameter arc3Parameter = (Arc3Parameter)item.ShapeParam;
                    double double_3 = ParameterHelper.IsValidValue(Xc) ? Xc : arc3Parameter.CenterPoint.XWhole;
                    double double_4 = ParameterHelper.IsValidValue(Yc) ? Yc : arc3Parameter.CenterPoint.YWhole;
                    arc3Parameter.CenterPoint = new UnitPoint(double_3, double_4);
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
