using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class ArcInputParam : BaseInputParam<ArcParameter>, INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get
            {
                return shapeParam.StartAngle;
            }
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
            get
            {
                return shapeParam.EndAngle;
            }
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
            get
            {
                return shapeParam.CenterPoint.X;
            }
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
            get
            {
                return shapeParam.CenterPoint.Y;
            }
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
            get
            {
                return shapeParam.Radius;
            }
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
            get
            {
                return shapeParam.StartPoint.X;
            }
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
            get
            {
                return shapeParam.StartPoint.Y;
            }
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
            get
            {
                return shapeParam.EndPoint.X;
            }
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
            get
            {
                return shapeParam.EndPoint.Y;
            }
            set
            {
                shapeParam.EndPoint = new UnitPoint(shapeParam.EndPoint.XWhole, value);
                NotifyAll();
            }
        }

        public ArcInputParam(ArcParameter arcParam)
            : base(arcParam)
        {
        }

        private void method_0(UnitPoint unitPoint_0)
        {
            shapeParam.StartPoint += unitPoint_0;
            shapeParam.EndPoint += unitPoint_0;
        }
    }
}
