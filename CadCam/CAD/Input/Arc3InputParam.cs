using System.ComponentModel;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class Arc3InputParam(Arc3Parameter arcParam) : BaseInputParam<Arc3Parameter>(arcParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get => shapeParam.StartAngle;
            set
            {
                shapeParam.StartAngle = value;
                shapeParam.P2 = shapeParam.ArcCenter;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndAngle")]
        [LocCategory("")]
        public double EndAngle
        {
            get => shapeParam.EndAngle;
            set
            {
                shapeParam.EndAngle = value;
                shapeParam.P2 = shapeParam.ArcCenter;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xc
        {
            get => shapeParam.CenterPoint.X;
            set
            {
                UnitPoint centerPoint = shapeParam.CenterPoint;
                shapeParam.CenterPoint = new UnitPoint(value, shapeParam.CenterPoint.YWhole);
                NotifyAll();
                UnitPoint offset = shapeParam.CenterPoint - centerPoint;
                shapeParam.AddOffset(offset);
            }
        }

        [LocalizedDisplayName("CenterPoint", "-Y")]
        [LocCategory("")]
        public double Yc
        {
            get => shapeParam.CenterPoint.Y;
            set
            {
                UnitPoint centerPoint = shapeParam.CenterPoint;
                shapeParam.CenterPoint = new UnitPoint(shapeParam.CenterPoint.XWhole, value);
                NotifyAll();
                UnitPoint offset = shapeParam.CenterPoint - centerPoint;
                shapeParam.AddOffset(offset);
            }
        }

        [IsUnsignedDouble(true)]
        [LocCategory("")]
        [LocalizedDisplayName("Radius")]
        public double Radius
        {
            get => shapeParam.Radius;
            set
            {
                shapeParam.Radius = value;
                double double_ = LineHelper.LineAngleR(shapeParam.CenterPoint, shapeParam.P1, 0.0);
                UnitPoint unitPoint = HitUtil.LineEndpointFloating(shapeParam.CenterPoint, double_, value, bool_0: false);
                double double_2 = LineHelper.LineAngleR(shapeParam.CenterPoint, shapeParam.P2, 0.0);
                UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(shapeParam.CenterPoint, double_2, value, bool_0: false);
                double double_3 = LineHelper.LineAngleR(shapeParam.CenterPoint, shapeParam.P3, 0.0);
                UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(shapeParam.CenterPoint, double_3, value, bool_0: false);
                shapeParam.Points = [unitPoint, unitPoint2, unitPoint3];
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-X")]
        public double Xs => shapeParam.P1.X;

        [LocalizedDisplayName("StartPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ys => shapeParam.P1.Y;

        [LocalizedDisplayName("EndPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xe => shapeParam.P3.X;

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-Y")]
        public double Ye => shapeParam.P3.Y;
    }
}
