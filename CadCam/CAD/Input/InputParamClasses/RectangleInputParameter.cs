using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAD.Input.InputParamClasses
{
    internal class RectangleInputParameter : ShapeEditInputParameters
    {
        private double _browsableWidth;

        private double mWidth;

        private double mHeight;

        private UnitPoint mStartPoint;

        private UnitPoint mEndPoint;

        private UnitPoint mFirstPoint;

        private UnitPoint mSecondPoint;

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
            get => mStartPoint;
            set
            {
                mStartPoint = value;
                RectangleParameter.DragCorner(ref mStartPoint, ref mEndPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, mStartPoint);
                SetHeightWidth();
            }
        }

        [LocalizedDescription("End_Point_of_Rectangle")]
        [LocCategory("Points")]
        [LocalizedDisplayName("EndPoint")]
        public UnitPoint EndPoint
        {
            get => mEndPoint;
            set
            {
                mEndPoint = value;
                RectangleParameter.DragCorner(ref mEndPoint, ref mStartPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, mEndPoint);
                SetHeightWidth();
            }
        }

        public UnitPoint FirstPoint
        {
            get => mFirstPoint; set => mFirstPoint = value;
        }

        public UnitPoint SecondPoint
        {
            get => mSecondPoint; set => mSecondPoint = value;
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
            get => ParameterHelper.IsValidUnitPoint(mFirstPoint) && ParameterHelper.IsValidUnitPoint(mStartPoint)
                    ? PointHelper.Distance(mFirstPoint.XWhole, mFirstPoint.YWhole, mStartPoint.XWhole, mStartPoint.YWhole, isRounded: true).RoundToThreePrecision()
                    : _browsableWidth;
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
                        (mStartPoint, mEndPoint) = (mEndPoint, mStartPoint);
                        (mFirstPoint, mSecondPoint) = (mSecondPoint, mFirstPoint);
                    }
                    if (mStartPoint.XWhole > mFirstPoint.XWhole)
                    {
                        (mStartPoint, mFirstPoint) = (mFirstPoint, mStartPoint);
                        (mEndPoint, mSecondPoint) = (mSecondPoint, mEndPoint);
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
            get => ParameterHelper.IsValidUnitPoint(mSecondPoint) && ParameterHelper.IsValidUnitPoint(mStartPoint)
                    ? PointHelper.Distance(mSecondPoint.XWhole, mSecondPoint.YWhole, mStartPoint.XWhole, mStartPoint.YWhole, isRounded: true).RoundToThreePrecision()
                    : _browsableHeight;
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
                        (mStartPoint, mEndPoint) = (mEndPoint, mStartPoint);
                        (mFirstPoint, mSecondPoint) = (mSecondPoint, mFirstPoint);
                    }
                    if (mStartPoint.XWhole > mFirstPoint.XWhole)
                    {
                        (mStartPoint, mFirstPoint) = (mFirstPoint, mStartPoint);
                        (mEndPoint, mSecondPoint) = (mSecondPoint, mEndPoint);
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
            get => _angle;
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
            get => _Xs;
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
            get => _Ys;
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
            get => _Xe;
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
            get => _Ye;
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
            ArgumentNullException.ThrowIfNull(rectParam);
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
            ArgumentNullException.ThrowIfNull(rectParam);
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
                mHeight = PointHelper.Distance(mFirstPoint, mEndPoint, isRounded: true);
                mWidth = PointHelper.Distance(mStartPoint, mFirstPoint, isRounded: true);
            }
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
            ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.EShape.Rectangle)
                {
                    RectangleParameter rectangleParameter = (RectangleParameter)item.ShapeParam;
                    double startX = ParameterHelper.IsValidValue(Xs) ? Xs : rectangleParameter.StartPoint.XWhole;
                    double startY = ParameterHelper.IsValidValue(Ys) ? Ys : rectangleParameter.StartPoint.YWhole;
                    rectangleParameter.StartPoint = new UnitPoint(startX, startY);
                    double endX = ParameterHelper.IsValidValue(Xe) ? Xe : rectangleParameter.EndPoint.XWhole;
                    double endY = ParameterHelper.IsValidValue(Ye) ? Ye : rectangleParameter.EndPoint.YWhole;
                    rectangleParameter.EndPoint = new UnitPoint(endX, endY);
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
