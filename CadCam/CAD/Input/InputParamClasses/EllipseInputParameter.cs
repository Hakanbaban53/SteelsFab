using System.Collections.Generic;

namespace SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses
{
    public class EllipseInputParameter : ShapeEditInputParameters
    {
        protected double mXRadius;

        protected double mYRadius;

        protected double mAngle;
        protected UnitPoint mCenterPoint;

        [LocalizedDisplayName("XRadius")]
        [LocalizedDescription("X_Radius_of_Ellipse")]
        [LocCategory("Radius")]
        public double XRadius
        {
            get
            {
                return mXRadius;
            }
            set
            {
                mXRadius = value;
            }
        }

        [LocCategory("Radius")]
        [LocalizedDescription("Y_Radius_of_Ellipse")]
        [LocalizedDisplayName("YRadius")]
        public double YRadius
        {
            get
            {
                return mYRadius;
            }
            set
            {
                mYRadius = value;
            }
        }

        [LocalizedDisplayName("Length")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public double MajorDiameter
        {
            get
            {
                return (mXRadius * 2.0).RoundToSmallPrecision();
            }
            set
            {
                XRadius = (value / 2.0).RoundToSmallPrecision();
            }
        }

        [NonZeroPositiveDoubleIndicator]
        [LocalizedDisplayName("Width")]
        [LocCategory("")]
        public double MinorDiameter
        {
            get
            {
                return (mYRadius * 2.0).RoundToSmallPrecision();
            }
            set
            {
                YRadius = (value / 2.0).RoundToSmallPrecision();
            }
        }

        [LocalizedDescription("Angle_of_Ellipse")]
        [LocalizedDisplayName("Angle")]
        [LocCategory("Angle")]
        public double Angle
        {
            get
            {
                return mAngle;
            }
            set
            {
                mAngle = value;
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xs { get; set; }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-Y")]
        public double Ys { get; set; }

        public EllipseInputParameter(EllipseParameter ellipseParam)
        {
            Xs = ellipseParam.CenterPoint.XWhole;
            Ys = ellipseParam.CenterPoint.YWhole;
            XRadius = ellipseParam.XRadius;
            YRadius = ellipseParam.YRadius;
        }

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate)
        {
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.eShape.Ellipse)
                {
                    EllipseParameter ellipseParameter = (EllipseParameter)item.ShapeParam;
                    double double_ = ParameterHelper.IsValidValue(Xs) ? Xs : ellipseParameter.CenterPoint.XWhole;
                    double double_2 = ParameterHelper.IsValidValue(Ys) ? Ys : ellipseParameter.CenterPoint.YWhole;
                    ellipseParameter.CenterPoint = new UnitPoint(double_, double_2);
                    if (ParameterHelper.IsValidValue(XRadius))
                    {
                        ellipseParameter.XRadius = XRadius;
                    }
                    if (ParameterHelper.IsValidValue(YRadius))
                    {
                        ellipseParameter.YRadius = YRadius;
                    }
                    item.ShapeParam = ellipseParameter;
                    item.UpdateInRTree();
                }
            }
        }
    }
}
