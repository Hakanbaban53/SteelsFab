namespace SteelsCAM.CadCam
{
    public class BezierCurveParameter : IShapeParameter
    {
        private UnitPoint mStartPoint;

        private UnitPoint mEndPoint;

        private UnitPoint mCtrlPoint1;

        private UnitPoint mCtrlPoint2;

        public UnitPoint StartPoint
        {
            get
            {
                return mStartPoint;
            }
            set
            {
                mStartPoint = value;
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint EndPoint
        {
            get
            {
                return mEndPoint;
            }
            set
            {
                mEndPoint = value;
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint ControlPoint1
        {
            get
            {
                return mCtrlPoint1;
            }
            set
            {
                mCtrlPoint1 = value;
                SetDirty(isDirty: true);
            }
        }

        public UnitPoint ControlPoint2
        {
            get
            {
                return mCtrlPoint2;
            }
            set
            {
                mCtrlPoint2 = value;
                SetDirty(isDirty: true);
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                return new UnitPoint[4] { mStartPoint, mCtrlPoint1, mCtrlPoint2, mEndPoint };
            }
            set
            {
                mStartPoint = value[0];
                mCtrlPoint1 = value[1];
                mCtrlPoint2 = value[2];
                mEndPoint = value[3];
                SetDirty(isDirty: true);
            }
        }

        public BezierCurveParameter(UnitPoint startPoint, UnitPoint controlPoint1, UnitPoint controlPoint2, UnitPoint endPoint)
        {
            mStartPoint = startPoint;
            mEndPoint = endPoint;
            mCtrlPoint1 = controlPoint1;
            mCtrlPoint2 = controlPoint2;
        }

        public BezierCurveParameter(BezierCurveParameter bezierCurveParam)
            : this(bezierCurveParam.StartPoint, bezierCurveParam.mCtrlPoint1, bezierCurveParam.mCtrlPoint2, bezierCurveParam.mEndPoint)
        {
        }

        public override void ChangeParameterOrder()
        {
            UnitPoint startPoint = StartPoint;
            StartPoint = EndPoint;
            EndPoint = startPoint;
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
