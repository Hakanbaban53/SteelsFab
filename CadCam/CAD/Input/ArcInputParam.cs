using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class ArcInputParam(ArcParameter arcParam) : BaseInputParam<ArcParameter>(arcParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get => shapeParam.StartAngle;
            set
            {
                shapeParam.StartAngle = value;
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
                method_0(shapeParam.CenterPoint - centerPoint);
                NotifyAll();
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
                method_0(shapeParam.CenterPoint - centerPoint);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Radius")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public double Radius
        {
            get => shapeParam.Radius;
            set
            {
                shapeParam.Radius = value;
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-X")]
        public double Xs
        {
            get => shapeParam.StartPoint.X;
            set
            {
                shapeParam.StartPoint = new UnitPoint(value, shapeParam.StartPoint.YWhole);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("StartPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ys
        {
            get => shapeParam.StartPoint.Y;
            set
            {
                shapeParam.StartPoint = new UnitPoint(shapeParam.StartPoint.XWhole, value);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xe
        {
            get => shapeParam.EndPoint.X;
            set
            {
                shapeParam.EndPoint = new UnitPoint(value, shapeParam.EndPoint.YWhole);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-Y")]
        public double Ye
        {
            get => shapeParam.EndPoint.Y;
            set
            {
                shapeParam.EndPoint = new UnitPoint(shapeParam.EndPoint.XWhole, value);
                NotifyAll();
            }
        }

        private void method_0(UnitPoint unitPoint_0)
        {
            shapeParam.StartPoint += unitPoint_0;
            shapeParam.EndPoint += unitPoint_0;
        }
    }
}
