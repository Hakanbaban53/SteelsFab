using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    [Description("Expand to see the Rectangle Parameters")]
    [TypeConverter(typeof(PropertyTypeConverter))]
    internal partial class RectangleParameter : IShapeParameter
    {
        [LocalizedDisplayName("Height")]
        [LocalizedDescription("Height")]
        [LocCategory("Rectangle")]
        public double BrowsableHeight
        {
            get => PointHelper.Distance(mSecondPoint.XWhole, mSecondPoint.YWhole, mStartPoint.XWhole, mStartPoint.YWhole, isRounded: true).RoundToThreePrecision();
            set
            {
                _browsableHeight = Math.Abs(value);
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
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("Width")]
        [LocCategory("Rectangle")]
        [LocalizedDescription("Width")]
        public double BrowsableWidth
        {
            get => PointHelper.Distance(mFirstPoint.XWhole, mFirstPoint.YWhole, mStartPoint.XWhole, mStartPoint.YWhole, isRounded: true).RoundToThreePrecision();
            set
            {
                _browsableWidth = Math.Abs(value);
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
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public int Status
        {
            get => mStatus;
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
            get => _angle;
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
            get => mStartPoint;
            set
            {
                mStartPoint = value;
                if (Status == 0)
                {
                    DragCorner(ref mStartPoint, ref mEndPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, mStartPoint);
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
            get => mEndPoint;
            set
            {
                mEndPoint = value;
                if (Status == 0)
                {
                    DragCorner(ref mEndPoint, ref mStartPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, mEndPoint);
                }
                SetHeightWidth();
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public UnitPoint FirstPoint
        {
            get => mFirstPoint;
            set
            {
                mFirstPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public UnitPoint SecondPoint
        {
            get => mSecondPoint;
            set
            {
                mSecondPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public override UnitPoint[] Points
        {
            get => [StartPoint, FirstPoint, EndPoint, SecondPoint];
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                StartPoint = value[0];
                EndPoint = value[2];
                FirstPoint = value[1];
                SecondPoint = value[3];
            }
        }

        public RectangleParameter(UnitPoint BrowsableStartPoint, double width, double height)
        {
            mHeight = height;
            mWidth = width;
            mStartPoint = BrowsableStartPoint;
            mEndPoint = new UnitPoint(StartPoint.XWhole + width, StartPoint.YWhole + height);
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
            : this((P ?? throw new ArgumentNullException(nameof(P))).StartPoint, P.EndPoint, P.FirstPoint, P.SecondPoint, P.Status)
        {
            _angle = P.Angle;
        }

        private void SetHeightWidth()
        {
            mHeight = PointHelper.Distance(FirstPoint, EndPoint, isRounded: true);
            mWidth = PointHelper.Distance(StartPoint, FirstPoint, isRounded: true);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            switch (pointToChange)
            {
                case 0:
                    DragCorner(ref mStartPoint, ref mEndPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, point);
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
                    DragCorner(ref mEndPoint, ref mStartPoint, ref mFirstPoint, ref mSecondPoint, ref PreviousPF, ref PreviousPC, point);
                    break;
                case 3:
                    DragCorner(ref mSecondPoint, ref mFirstPoint, ref mEndPoint, ref mStartPoint, ref PreviousPE, ref PreviousPS, point);
                    break;
                case 4:
                    DragCorner(ref mFirstPoint, ref mSecondPoint, ref mEndPoint, ref mStartPoint, ref PreviousPE, ref PreviousPS, point);
                    break;
                default:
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
            (StartPoint, EndPoint) = (EndPoint, StartPoint);
        }

        public List<LineParameter> GetLineParameters()
        {
            if (LineParameters.IsNullOrEmpty())
            {
                LineParameters = [];
            }
            LineParameters.Add(new LineParameter(StartPoint, FirstPoint));
            LineParameters.Add(new LineParameter(FirstPoint, EndPoint));
            LineParameters.Add(new LineParameter(EndPoint, SecondPoint));
            LineParameters.Add(new LineParameter(SecondPoint, StartPoint));
            return LineParameters;
        }

        /// <summary>Moves one corner, keeping the two beside it on their lines through the fixed one.</summary>
        internal static void DragCorner(ref UnitPoint dragged, ref UnitPoint fixedCorner, ref UnitPoint side, ref UnitPoint otherSide, ref UnitPoint previous, ref UnitPoint otherPrevious, UnitPoint target)
        {
            if (fixedCorner == otherSide && otherPrevious != UnitPoint.Empty)
            {
                otherSide = new UnitPoint(otherPrevious.Point);
            }
            if (fixedCorner == side && previous != UnitPoint.Empty)
            {
                side = new UnitPoint(previous.Point);
            }
            side = LineHelper.NearestPointOnLine(fixedCorner, side, target, isUnbounded: true);
            otherSide = LineHelper.NearestPointOnLine(fixedCorner, otherSide, target, isUnbounded: true);
            dragged = target;
            if (fixedCorner != otherSide)
            {
                otherPrevious = new UnitPoint(otherSide.Point);
            }
            if (fixedCorner != side)
            {
                previous = new UnitPoint(side.Point);
            }
        }
    }
}
