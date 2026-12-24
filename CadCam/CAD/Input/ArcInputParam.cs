using SteelsCAM.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsCAM.CadCam.CAD.Input
{
    internal class ArcInputParam(ArcParameter arcParam) : BaseInputParam<ArcParameter>(arcParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("StartAngle")]
        public double StartAngle
        {
            get => ShapeParameter.StartAngle;
            set
            {
                ShapeParameter.StartAngle = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndAngle")]
        [LocCategory("")]
        public double EndAngle
        {
            get => ShapeParameter.EndAngle;
            set
            {
                ShapeParameter.EndAngle = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xc
        {
            get => ShapeParameter.CenterPoint.X;
            set
            {
                UnitPoint centerPoint = ShapeParameter.CenterPoint;
                ShapeParameter.CenterPoint = new UnitPoint(value, ShapeParameter.CenterPoint.YWhole);
                Method0(ShapeParameter.CenterPoint - centerPoint);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("CenterPoint", "-Y")]
        [LocCategory("")]
        public double Yc
        {
            get => ShapeParameter.CenterPoint.Y;
            set
            {
                UnitPoint centerPoint = ShapeParameter.CenterPoint;
                ShapeParameter.CenterPoint = new UnitPoint(ShapeParameter.CenterPoint.XWhole, value);
                Method0(ShapeParameter.CenterPoint - centerPoint);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Radius")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public double Radius
        {
            get => ShapeParameter.Radius;
            set
            {
                ShapeParameter.Radius = value;
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-X")]
        public double Xs
        {
            get => ShapeParameter.StartPoint.X;
            set
            {
                ShapeParameter.StartPoint = new UnitPoint(value, ShapeParameter.StartPoint.YWhole);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("StartPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ys
        {
            get => ShapeParameter.StartPoint.Y;
            set
            {
                ShapeParameter.StartPoint = new UnitPoint(ShapeParameter.StartPoint.XWhole, value);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xe
        {
            get => ShapeParameter.EndPoint.X;
            set
            {
                ShapeParameter.EndPoint = new UnitPoint(value, ShapeParameter.EndPoint.YWhole);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-Y")]
        public double Ye
        {
            get => ShapeParameter.EndPoint.Y;
            set
            {
                ShapeParameter.EndPoint = new UnitPoint(ShapeParameter.EndPoint.XWhole, value);
                NotifyAll();
            }
        }

        private void Method0(UnitPoint unitPoint_0)
        {
            ShapeParameter.StartPoint += unitPoint_0;
            ShapeParameter.EndPoint += unitPoint_0;
        }
    }
}
