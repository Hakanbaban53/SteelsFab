using SteelsCAM.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsCAM.CadCam.CAD.Input
{
    internal class OvalInputParam(OvalParameter ovalParam) : BaseInputParam<OvalParameter>(ovalParam), INotifyPropertyChanged
    {
        [LocalizedDisplayName("StartPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double X
        {
            get => ShapeParameter.StartPoint.X;
            set
            {
                ShapeParameter.StartPoint = new UnitPoint(value, ShapeParameter.StartPoint.Y);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("StartPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Y
        {
            get => ShapeParameter.StartPoint.Y;
            set
            {
                ShapeParameter.StartPoint = new UnitPoint(ShapeParameter.StartPoint.X, value);
                NotifyAll();
            }
        }

        [IsUnsignedDouble(true)]
        [LocCategory("")]
        [LocalizedDisplayName("Length")]
        public double Sides
        {
            get => ShapeParameter.Width;
            set
            {
                ShapeParameter.Width = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("Width")]
        public double Radius
        {
            get => ShapeParameter.Height;
            set
            {
                ShapeParameter.Height = value;
                NotifyAll();
            }
        }
    }
}
