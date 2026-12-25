namespace SteelsFab.CadCam.Shared.Core
{
    internal class BezierCurveParameter(UnitPoint startPoint, UnitPoint controlPoint1, UnitPoint controlPoint2, UnitPoint endPoint) : IShapeParameter
    {
        private UnitPoint mStartPoint = startPoint;

        private UnitPoint mEndPoint = endPoint;

        private UnitPoint mCtrlPoint1 = controlPoint1;

        private UnitPoint mCtrlPoint2 = controlPoint2;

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
            get => mCtrlPoint1;
            set
            {
                mCtrlPoint1 = value;
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint ControlPoint2
        {
            get => mCtrlPoint2;
            set
            {
                mCtrlPoint2 = value;
                SetDirty(isDirty: true);
            }
        }

        public override UnitPoint[] Points
        {
            get => [mStartPoint, mCtrlPoint1, mCtrlPoint2, mEndPoint];
            set
            {
                System.ArgumentNullException.ThrowIfNull(value);
                mStartPoint = value[0];
                mCtrlPoint1 = value[1];
                mCtrlPoint2 = value[2];
                mEndPoint = value[3];
                SetDirty(isDirty: true);
            }
        }

        public BezierCurveParameter(BezierCurveParameter bezierCurveParam)
            : this((bezierCurveParam ?? throw new System.ArgumentNullException(nameof(bezierCurveParam))).StartPoint, bezierCurveParam.mCtrlPoint1, bezierCurveParam.mCtrlPoint2, bezierCurveParam.mEndPoint)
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
                    mCtrlPoint1 = point;
                    SetDirty(isDirty: true);
                    break;
                case 2:
                    mCtrlPoint2 = point;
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
