using System;
using System.ComponentModel;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    [Description("Expand to see the Circle Parameters")]
    public partial class CircleParameter : IShapeParameter
    {
        protected UnitPoint mPoint0;

        protected UnitPoint mPoint90;

        protected UnitPoint mPoint180;

        protected UnitPoint mPoint270;

        [LocalizedDescription("Center_Point_of_Circle")]
        [Browsable(false)]
        [LocCategory("CenterPoint")]
        [LocalizedDisplayName("CenterPoint")]
        public UnitPoint CenterPoint
        {
            get
            {
                return mCenterPoint;
            }
            set
            {
                mCenterPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [LocCategory("Radius")]
        [LocalizedDescription("Radius_of_Circle")]
        [LocalizedDisplayName("Radius")]
        public double Radius
        {
            get
            {
                return mRadius;
            }
            set
            {
                mRadius = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public override UnitPoint[] Points
        {
            get
            {
                return new UnitPoint[1] { CenterPoint };
            }
            set
            {
                CenterPoint = value[0];
            }
        }

        [LocalizedDisplayName("FitInside")]
        [Browsable(false)]
        [LocCategory("FitInside")]
        public bool FitInside
        {
            get
            {
                return mFitInside;
            }
            set
            {
                mFitInside = value;
                SetDirty(isDirty: true);
            }
        }

        public CircleParameter(UnitPoint P1, double R1)
        {
            CenterPoint = P1;
            Radius = R1;
        }

        public CircleParameter(CircleParameter P)
            : this(P.CenterPoint, P.Radius)
        {
        }

        public override void SetPoint(int pointtochange, UnitPoint point)
        {
            Radius = PointHelper.Distance(CenterPoint, point);
        }

        public UnitPoint AnglePoint(double angle)
        {
            return CircleHelper.PointOnCircle(CenterPoint, Radius, ConversionHelper.DegressToRadians(angle));
        }

        public override void AddOffset(UnitPoint offset)
        {
            CenterPoint += offset;
        }

        public override IShapeParameter CloneParameter()
        {
            return NewCircle(this);
        }

        public override void ChangeParameterOrder()
        {
        }

        public static CircleParameter NewCircle(CircleParameter circleParameter)
        {
            CircleParameter circleParameter2 = new(new UnitPoint(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole), circleParameter.Radius);
            circleParameter.CloneExtraPropertiesTo(circleParameter2);
            return circleParameter2;
        }
    }
}
