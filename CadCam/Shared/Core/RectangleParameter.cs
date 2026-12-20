using System;
using System.Collections.Generic;
using System.ComponentModel;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [Description("Expand to see the Rectangle Parameters")]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    public partial class RectangleParameter : IShapeParameter
    {
        [LocalizedDisplayName("Height")]
        [LocalizedDescription("Height")]
        [LocCategory("Rectangle")]
        public double BrowsableHeight
        {
            get
            {
                return PointHelper.Distance(mSecondPoint.XWhole, mSecondPoint.YWhole, mStartPoint.XWhole, mStartPoint.YWhole, bool_0: true).RoundToThreePrecision();
            }
            set
            {
                _browsableHeight = Math.Abs(value);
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
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("Width")]
        [LocCategory("Rectangle")]
        [LocalizedDescription("Width")]
        public double BrowsableWidth
        {
            get
            {
                return PointHelper.Distance(mFirstPoint.XWhole, mFirstPoint.YWhole, mStartPoint.XWhole, mStartPoint.YWhole, bool_0: true).RoundToThreePrecision();
            }
            set
            {
                _browsableWidth = Math.Abs(value);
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
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public int Status
        {
            get
            {
                return mStatus;
            }
            set
            {
                mStatus = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDescription("Angle")]
        [LocalizedDisplayName("Angle")]
        [LocCategory("Rectangle")]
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
                SetDirty(isDirty: true);
            }
        }

        [ReadOnly(true)]
        [Browsable(false)]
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
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        [ReadOnly(true)]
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
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDescription("Start_Point_of_Rectangle")]
        [Browsable(false)]
        [LocalizedDisplayName("StartPoint")]
        [LocCategory("Points")]
        public UnitPoint StartPoint
        {
            get
            {
                return mStartPoint;
            }
            set
            {
                mStartPoint = value;
                if (Status == 0)
                {
                    SetPointInternal(ref mStartPoint, ref mEndPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, mStartPoint);
                }
                SetHeightWidth();
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDescription("End_Point_of_Rectangle")]
        [Browsable(false)]
        [LocalizedDisplayName("EndPoint")]
        [LocCategory("Points")]
        public UnitPoint EndPoint
        {
            get
            {
                return mEndPoint;
            }
            set
            {
                mEndPoint = value;
                if (Status == 0)
                {
                    SetPointInternal(ref mEndPoint, ref mStartPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, mEndPoint);
                }
                SetHeightWidth();
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public UnitPoint FirstPoint
        {
            get
            {
                return mFirstPoint;
            }
            set
            {
                mFirstPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public UnitPoint SecondPoint
        {
            get
            {
                return mSecondPoint;
            }
            set
            {
                mSecondPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public override UnitPoint[] Points
        {
            get
            {
                return new UnitPoint[4] { StartPoint, FirstPoint, EndPoint, SecondPoint };
            }
            set
            {
                StartPoint = value[0];
                EndPoint = value[2];
                FirstPoint = value[1];
                SecondPoint = value[3];
            }
        }

        public RectangleParameter(UnitPoint _BrowsableStartPoint, double _Width, double _Height)
        {
            mHeight = _Height;
            mWidth = _Width;
            mStartPoint = _BrowsableStartPoint;
            mEndPoint = new UnitPoint(StartPoint.XWhole + _Width, StartPoint.YWhole + _Height);
            FirstPoint = new UnitPoint(EndPoint.X, StartPoint.Y);
            SecondPoint = new UnitPoint(StartPoint.X, EndPoint.Y);
        }

        public RectangleParameter(UnitPoint P1, UnitPoint P2)
        {
            StartPoint = P1;
            EndPoint = P2;
            FirstPoint = new UnitPoint(EndPoint.X, StartPoint.Y);
            SecondPoint = new UnitPoint(StartPoint.X, EndPoint.Y);
            SetHeightWidth();
        }

        public RectangleParameter(UnitPoint P1, UnitPoint P2, UnitPoint P3, UnitPoint P4)
        {
            StartPoint = P1;
            EndPoint = P2;
            FirstPoint = P3;
            SecondPoint = P4;
            SetHeightWidth();
        }

        public RectangleParameter(UnitPoint P1, UnitPoint P2, UnitPoint P3, UnitPoint P4, int S1)
        {
            StartPoint = P1;
            EndPoint = P2;
            FirstPoint = P3;
            SecondPoint = P4;
            Status = S1;
            SetHeightWidth();
        }

        public RectangleParameter(RectangleParameter P)
            : this(P.StartPoint, P.EndPoint, P.FirstPoint, P.SecondPoint, P.Status)
        {
            _angle = P.Angle;
        }

        private void SetHeightWidth()
        {
            mHeight = PointHelper.Distance(FirstPoint, EndPoint, bool_0: true);
            mWidth = PointHelper.Distance(StartPoint, FirstPoint, bool_0: true);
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

        public override void SetPoint(int pointtochange, UnitPoint point)
        {
            switch (pointtochange)
            {
                case 0:
                    SetPointInternal(ref mStartPoint, ref mEndPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, point);
                    break;
                case 1:
                    EndPoint = new UnitPoint(point.X, point.Y);
                    FirstPoint = new UnitPoint(EndPoint.X, StartPoint.Y);
                    SecondPoint = new UnitPoint(StartPoint.X, EndPoint.Y);
                    PreviousPS = StartPoint;
                    PreviousPE = EndPoint;
                    PreviousPF = FirstPoint;
                    PreviousPC = SecondPoint;
                    break;
                case 2:
                    SetPointInternal(ref mEndPoint, ref mStartPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, point);
                    break;
                case 3:
                    SetPointInternal(ref mSecondPoint, ref mFirstPoint, ref mEndPoint, ref mStartPoint, ref PreviousPE, ref PreviousPS, point);
                    break;
                case 4:
                    SetPointInternal(ref mFirstPoint, ref mSecondPoint, ref mEndPoint, ref mStartPoint, ref PreviousPE, ref PreviousPS, point);
                    break;
            }
            SetDirty(isDirty: true);
        }

        public override void AddOffset(UnitPoint offset)
        {
            StartPoint += offset;
            EndPoint += offset;
            if (Status != 0)
            {
                FirstPoint += offset;
                SecondPoint += offset;
            }
        }

        public override IShapeParameter CloneParameter()
        {
            RectangleParameter rectangleParameter = new(this);
            CloneExtraPropertiesTo(rectangleParameter);
            return rectangleParameter;
        }

        public override void ChangeParameterOrder()
        {
            UnitPoint endPoint = EndPoint;
            EndPoint = StartPoint;
            StartPoint = endPoint;
        }

        public List<LineParameter> GetLineParameters()
        {
            if (_LineParameters.IsNullOrEmpty())
            {
                _LineParameters = new List<LineParameter>();
            }
            _LineParameters.Add(new LineParameter(StartPoint, FirstPoint));
            _LineParameters.Add(new LineParameter(FirstPoint, EndPoint));
            _LineParameters.Add(new LineParameter(EndPoint, SecondPoint));
            _LineParameters.Add(new LineParameter(SecondPoint, StartPoint));
            return _LineParameters;
        }
    }
}
