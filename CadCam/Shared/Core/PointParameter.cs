using System;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class PointParameter : IShapeParameter
    {
        private double mX;

        private double mY;

        private double mThickness;

        public double X
        {
            get
            {
                return mX;
            }
            set
            {
                mX = value.RoundToThreePrecision();
                SetDirty(isDirty: true);
            }
        }

        public double Y
        {
            get
            {
                return mY;
            }
            set
            {
                mY = value.RoundToThreePrecision();
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public double Thickness
        {
            get
            {
                return mThickness;
            }
            set
            {
                mThickness = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public UnitPoint Point
        {
            get
            {
                return new UnitPoint(mX, mY);
            }
            set
            {
                mX = value.XWhole;
                mY = value.YWhole;
                SetDirty(isDirty: true);
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                return new UnitPoint[1] { Point };
            }
            set
            {
                Point = value[0];
            }
        }

        public PointParameter()
        {
        }

        public PointParameter(PointParameter pointParameter)
            : this(pointParameter.Point, pointParameter.Thickness)
        {
        }

        public PointParameter(UnitPoint point, double thickness = 0.0)
            : this(point.XWhole, point.YWhole, thickness)
        {
        }

        public PointParameter(double x, double y, double thickness = 0.0)
        {
            mX = x;
            mY = y;
            mThickness = thickness;
        }

        public override void ChangeParameterOrder()
        {
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            Point = point;
        }

        public override void AddOffset(UnitPoint offset)
        {
            mX += offset.XWhole;
            mY += offset.YWhole;
            SetDirty(isDirty: true);
        }

        public override IShapeParameter CloneParameter()
        {
            PointParameter pointParameter = new(this);
            CloneExtraPropertiesTo(pointParameter);
            return pointParameter;
        }
    }
}
