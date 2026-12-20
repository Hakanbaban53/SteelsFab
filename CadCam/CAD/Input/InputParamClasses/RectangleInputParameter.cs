using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses
{
    public class RectangleInputParameter : ShapeEditInputParameters
    {
        private double _browsableWidth;

        private double mWidth;

        private double mHeight;

        protected UnitPoint mStartPoint;

        protected UnitPoint mEndPoint;

        protected UnitPoint mFirstPoint;

        protected UnitPoint mSecondPoint;

        private UnitPoint PreviousPF = UnitPoint.Empty;

        private UnitPoint PreviousPC = UnitPoint.Empty;

        private double _browsableHeight;

        private double _angle;

        private double _Xs;

        private double _Ys;

        private double _Xe;

        private double _Ye;

        [LocCategory("Points")]
        [LocalizedDisplayName("StartPoint")]
        [LocalizedDescription("Start_Point_of_Rectangle")]
        public UnitPoint StartPoint
        {
            get
            {
                return mStartPoint;
            }
            set
            {
                mStartPoint = value;
                SetPointInternal(ref mStartPoint, ref mEndPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, mStartPoint);
                SetHeightWidth();
            }
        }

        [LocalizedDescription("End_Point_of_Rectangle")]
        [LocCategory("Points")]
        [LocalizedDisplayName("EndPoint")]
        public UnitPoint EndPoint
        {
            get
            {
                return mEndPoint;
            }
            set
            {
                mEndPoint = value;
                SetPointInternal(ref mEndPoint, ref mStartPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, mEndPoint);
                SetHeightWidth();
            }
        }

        public UnitPoint FirstPoint
        {
            get
            {
                return mFirstPoint;
            }
            set
            {
                mFirstPoint = value;
            }
        }

        public UnitPoint SecondPoint
        {
            get
            {
                return mSecondPoint;
            }
            set
            {
                mSecondPoint = value;
            }
        }

        [LocalizedDisplayName("Length")]
        [IsUnsignedDouble(true)]
        public double Width
        {
            get
            {
                SetHeightWidth();
                return mWidth.RoundToSystemPrecision();
            }
            set
            {
                mWidth = value;
                if (ParameterHelper.IsValidValue(value))
                {
                    BrowsableWidth = value;
                }
                NotifyAll();
            }
        }

        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("Width")]
        public double Height
        {
            get
            {
                SetHeightWidth();
                return mHeight.RoundToSystemPrecision();
            }
            set
            {
                mHeight = value;
                if (ParameterHelper.IsValidValue(value))
                {
                    BrowsableHeight = value;
                }
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Length")]
        [IsUnsignedDouble(true)]
        [LocCategory("")]
        public double BrowsableWidth
        {
            get
            {
                if (ParameterHelper.IsValidUnitPoint(mFirstPoint) && ParameterHelper.IsValidUnitPoint(mStartPoint))
                {
                    return PointHelper.Distance(mFirstPoint.XWhole, mFirstPoint.YWhole, mStartPoint.XWhole, mStartPoint.YWhole, bool_0: true).RoundToThreePrecision();
                }
                return _browsableWidth;
            }
            set
            {
                _browsableWidth = Math.Abs(value);
                if (ParameterHelper.IsValidUnitPoint(mFirstPoint) && ParameterHelper.IsValidUnitPoint(mStartPoint) && ParameterHelper.IsValidUnitPoint(mSecondPoint) && ParameterHelper.IsValidUnitPoint(mEndPoint) && ParameterHelper.IsValidValue(_angle))
                {
                    mFirstPoint = PointHelper.GetRotatedPoint(mFirstPoint, mStartPoint, 0.0 - _angle);
                    mSecondPoint = PointHelper.GetRotatedPoint(mSecondPoint, mStartPoint, 0.0 - _angle);
                    mEndPoint = PointHelper.GetRotatedPoint(mEndPoint, mStartPoint, 0.0 - _angle);
                    mStartPoint = PointHelper.GetRotatedPoint(mStartPoint, mStartPoint, 0.0 - _angle);
                    if (mEndPoint.YWhole < mStartPoint.YWhole)
                    {
                        UnitPoint unitPoint = mEndPoint;
                        mEndPoint = mStartPoint;
                        mStartPoint = unitPoint;
                        unitPoint = mSecondPoint;
                        mSecondPoint = mFirstPoint;
                        mFirstPoint = unitPoint;
                    }
                    if (mStartPoint.XWhole > mFirstPoint.XWhole)
                    {
                        UnitPoint unitPoint2 = mFirstPoint;
                        mFirstPoint = mStartPoint;
                        mStartPoint = unitPoint2;
                        unitPoint2 = mSecondPoint;
                        mSecondPoint = mEndPoint;
                        mEndPoint = unitPoint2;
                    }
                    mEndPoint = new UnitPoint(mStartPoint.XWhole + _browsableWidth, mEndPoint.YWhole);
                    mFirstPoint = new UnitPoint(mEndPoint.XWhole, mStartPoint.YWhole);
                    mSecondPoint = new UnitPoint(mStartPoint.XWhole, mEndPoint.YWhole);
                    mFirstPoint = PointHelper.GetRotatedPoint(mFirstPoint, mStartPoint, _angle);
                    mSecondPoint = PointHelper.GetRotatedPoint(mSecondPoint, mStartPoint, _angle);
                    mEndPoint = PointHelper.GetRotatedPoint(mEndPoint, mStartPoint, _angle);
                    mStartPoint = PointHelper.GetRotatedPoint(mStartPoint, mStartPoint, _angle);
                    UpdateStartEndPointLocal();
                }
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Width")]
        [IsUnsignedDouble(true)]
        public double BrowsableHeight
        {
            get
            {
                if (ParameterHelper.IsValidUnitPoint(mSecondPoint) && ParameterHelper.IsValidUnitPoint(mStartPoint))
                {
                    return PointHelper.Distance(mSecondPoint.XWhole, mSecondPoint.YWhole, mStartPoint.XWhole, mStartPoint.YWhole, bool_0: true).RoundToThreePrecision();
                }
                return _browsableHeight;
            }
            set
            {
                _browsableHeight = Math.Abs(value);
                if (ParameterHelper.IsValidUnitPoint(mFirstPoint) && ParameterHelper.IsValidUnitPoint(mStartPoint) && ParameterHelper.IsValidUnitPoint(mSecondPoint) && ParameterHelper.IsValidUnitPoint(mEndPoint) && ParameterHelper.IsValidValue(_angle))
                {
                    mFirstPoint = PointHelper.GetRotatedPoint(mFirstPoint, mStartPoint, 0.0 - _angle);
                    mSecondPoint = PointHelper.GetRotatedPoint(mSecondPoint, mStartPoint, 0.0 - _angle);
                    mEndPoint = PointHelper.GetRotatedPoint(mEndPoint, mStartPoint, 0.0 - _angle);
                    mStartPoint = PointHelper.GetRotatedPoint(mStartPoint, mStartPoint, 0.0 - _angle);
                    if (mEndPoint.YWhole < mStartPoint.YWhole)
                    {
                        UnitPoint unitPoint = mEndPoint;
                        mEndPoint = mStartPoint;
                        mStartPoint = unitPoint;
                        unitPoint = mSecondPoint;
                        mSecondPoint = mFirstPoint;
                        mFirstPoint = unitPoint;
                    }
                    if (mStartPoint.XWhole > mFirstPoint.XWhole)
                    {
                        UnitPoint unitPoint2 = mFirstPoint;
                        mFirstPoint = mStartPoint;
                        mStartPoint = unitPoint2;
                        unitPoint2 = mSecondPoint;
                        mSecondPoint = mEndPoint;
                        mEndPoint = unitPoint2;
                    }
                    mEndPoint = new UnitPoint(mEndPoint.XWhole, mStartPoint.YWhole + _browsableHeight);
                    mFirstPoint = new UnitPoint(mEndPoint.XWhole, mStartPoint.YWhole);
                    mSecondPoint = new UnitPoint(mStartPoint.XWhole, mEndPoint.YWhole);
                    mFirstPoint = PointHelper.GetRotatedPoint(mFirstPoint, mStartPoint, _angle);
                    mSecondPoint = PointHelper.GetRotatedPoint(mSecondPoint, mStartPoint, _angle);
                    mEndPoint = PointHelper.GetRotatedPoint(mEndPoint, mStartPoint, _angle);
                    mStartPoint = PointHelper.GetRotatedPoint(mStartPoint, mStartPoint, _angle);
                    UpdateStartEndPointLocal();
                }
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Angle")]
        public double Angle
        {
            get
            {
                return _angle;
            }
            set
            {
                double angle = _angle;
                _angle = value;
                mFirstPoint = PointHelper.GetRotatedPoint(mFirstPoint, mStartPoint, _angle - angle);
                mSecondPoint = PointHelper.GetRotatedPoint(mSecondPoint, mStartPoint, _angle - angle);
                mEndPoint = PointHelper.GetRotatedPoint(mEndPoint, mStartPoint, _angle - angle);
                mStartPoint = PointHelper.GetRotatedPoint(mStartPoint, mStartPoint, _angle - angle);
                UpdateStartEndPointLocal();
            }
        }

        [LocalizedDisplayName("StartPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xs
        {
            get
            {
                return _Xs;
            }
            set
            {
                _Xs = value;
                StartPoint = new UnitPoint(value, mStartPoint.YWhole);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-Y")]
        public double Ys
        {
            get
            {
                return _Ys;
            }
            set
            {
                _Ys = value;
                StartPoint = new UnitPoint(mStartPoint.XWhole, value);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-X")]
        public double Xe
        {
            get
            {
                return _Xe;
            }
            set
            {
                _Xe = value;
                EndPoint = new UnitPoint(value, mEndPoint.YWhole);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-Y")]
        public double Ye
        {
            get
            {
                return _Ye;
            }
            set
            {
                _Ye = value;
                EndPoint = new UnitPoint(mEndPoint.XWhole, value);
                NotifyAll();
            }
        }

        public RectangleInputParameter()
        {
        }

        public RectangleInputParameter(RectangleParameter rectParam)
        {
            mStartPoint = rectParam.StartPoint;
            mEndPoint = rectParam.EndPoint;
            mFirstPoint = rectParam.FirstPoint;
            mSecondPoint = rectParam.SecondPoint;
            _angle = rectParam.Angle;
            _Xs = rectParam.StartPoint.XWhole;
            _Ys = rectParam.StartPoint.YWhole;
            _Xe = rectParam.EndPoint.XWhole;
            _Ye = rectParam.EndPoint.YWhole;
            mWidth = rectParam.Width;
            mHeight = rectParam.Height;
            _browsableHeight = rectParam.Height;
            _browsableWidth = rectParam.Width;
        }

        public RectangleInputParameter(RectangleInputParameter rectParam)
        {
            mStartPoint = rectParam.StartPoint;
            mEndPoint = rectParam.EndPoint;
            mFirstPoint = rectParam.FirstPoint;
            mSecondPoint = rectParam.SecondPoint;
            _angle = rectParam.Angle;
            _Xs = rectParam.StartPoint.XWhole;
            _Ys = rectParam.StartPoint.YWhole;
            _Xe = rectParam.EndPoint.XWhole;
            _Ye = rectParam.EndPoint.YWhole;
            mWidth = rectParam.Width;
            mHeight = rectParam.Height;
            _browsableHeight = rectParam.Height;
            _browsableWidth = rectParam.Width;
        }

        private void UpdateStartEndPointLocal()
        {
            _Xs = mStartPoint.XWhole;
            _Ys = mStartPoint.YWhole;
            _Xe = mEndPoint.XWhole;
            _Ye = mEndPoint.YWhole;
        }

        private void SetHeightWidth()
        {
            if (ParameterHelper.IsValidUnitPoint(mFirstPoint) && ParameterHelper.IsValidUnitPoint(mStartPoint) && ParameterHelper.IsValidUnitPoint(mEndPoint))
            {
                mHeight = PointHelper.Distance(mFirstPoint, mEndPoint, bool_0: true);
                mWidth = PointHelper.Distance(mStartPoint, mFirstPoint, bool_0: true);
            }
        }

        private void SetPointInternal(ref UnitPoint PointToChange, ref UnitPoint LineReferencePoint, ref UnitPoint Point1, ref UnitPoint Point2, ref UnitPoint PreviousP1, ref UnitPoint PreviousP2, UnitPoint NewPointToAssign)
        {
            if (LineReferencePoint == Point2 && PreviousP2 != UnitPoint.Empty)
            {
                Point2 = new UnitPoint(PreviousP2.Point);
            }
            if (LineReferencePoint == Point1 && PreviousP1 != UnitPoint.Empty)
            {
                Point1 = new UnitPoint(PreviousP1.Point);
            }
            Point1 = LineHelper.NearestPointOnLine(LineReferencePoint, Point1, NewPointToAssign, bool_0: true);
            Point2 = LineHelper.NearestPointOnLine(LineReferencePoint, Point2, NewPointToAssign, bool_0: true);
            PointToChange = NewPointToAssign;
            if (LineReferencePoint != Point2)
            {
                PreviousP2 = new UnitPoint(Point2.Point);
            }
            if (LineReferencePoint != Point1)
            {
                PreviousP1 = new UnitPoint(Point1.Point);
            }
        }

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate)
        {
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.eShape.Rectangle)
                {
                    RectangleParameter rectangleParameter = (RectangleParameter)item.ShapeParam;
                    double double_ = ParameterHelper.IsValidValue(Xs) ? Xs : rectangleParameter.StartPoint.XWhole;
                    double double_2 = ParameterHelper.IsValidValue(Ys) ? Ys : rectangleParameter.StartPoint.YWhole;
                    rectangleParameter.StartPoint = new UnitPoint(double_, double_2);
                    double double_3 = ParameterHelper.IsValidValue(Xe) ? Xe : rectangleParameter.EndPoint.XWhole;
                    double double_4 = ParameterHelper.IsValidValue(Ye) ? Ye : rectangleParameter.EndPoint.YWhole;
                    rectangleParameter.EndPoint = new UnitPoint(double_3, double_4);
                    if (ParameterHelper.IsValidValue(BrowsableHeight))
                    {
                        rectangleParameter.BrowsableHeight = BrowsableHeight;
                    }
                    if (ParameterHelper.IsValidValue(BrowsableWidth))
                    {
                        rectangleParameter.BrowsableWidth = BrowsableWidth;
                    }
                    if (ParameterHelper.IsValidValue(Angle))
                    {
                        rectangleParameter.Angle = Angle;
                    }
                    item.ShapeParam = rectangleParameter;
                    item.UpdateInRTree();
                }
            }
        }
    }
}
