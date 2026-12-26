namespace SteelsFab.CadCam.Shared.Core
{
    internal class BezierCurveParameter(UnitPoint startPoint, UnitPoint controlPoint, UnitPoint otherControlPoint, UnitPoint endPoint) : IShapeParameter
    {
        private UnitPoint mStartPoint = startPoint;

        private UnitPoint mEndPoint = endPoint;

        private UnitPoint mCtrlPoint = controlPoint;

        private UnitPoint otherMCtrlPoint = otherControlPoint;

        public UnitPoint StartPoint
        {
            get => mStartPoint;
            set
            {
                mStartPoint = value;
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint EndPoint
        {
            get => mEndPoint;
            set
            {
                mEndPoint = value;
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint ControlPoint1
        {
            get => mCtrlPoint;
            set
            {
                mCtrlPoint = value;
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint ControlPoint2
        {
            get => otherMCtrlPoint;
            set
            {
                otherMCtrlPoint = value;
                SetDirty(isDirty: true);
            }
        }

        public override UnitPoint[] Points
        {
            get => [mStartPoint, mCtrlPoint, otherMCtrlPoint, mEndPoint];
            set
            {
                System.ArgumentNullException.ThrowIfNull(value);
                mStartPoint = value[0];
                mCtrlPoint = value[1];
                otherMCtrlPoint = value[2];
                mEndPoint = value[3];
                SetDirty(isDirty: true);
            }
        }

        public BezierCurveParameter(BezierCurveParameter bezierCurveParam)
            : this((bezierCurveParam ?? throw new System.ArgumentNullException(nameof(bezierCurveParam))).StartPoint, bezierCurveParam.mCtrlPoint, bezierCurveParam.otherMCtrlPoint, bezierCurveParam.mEndPoint)
        {
        }

        public override void ChangeParameterOrder()
        {
            (EndPoint, StartPoint) = (StartPoint, EndPoint);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            switch (pointToChange)
            {
                case 0:
                    StartPoint = point;
                    break;
                case 1:
                    mCtrlPoint = point;
                    SetDirty(isDirty: true);
                    break;
                case 2:
                    otherMCtrlPoint = point;
                    SetDirty(isDirty: true);
                    break;
                case 3:
                    EndPoint = point;
                    break;
                default:
                    EndPoint = point;
                    break;
            }
        }

        public override void AddOffset(UnitPoint offset)
        {
            StartPoint += offset;
            EndPoint += offset;
            ControlPoint1 += offset;
            ControlPoint2 += offset;
        }

        public override IShapeParameter CloneParameter()
        {
            return new BezierCurveParameter(this);
        }
    }
}
