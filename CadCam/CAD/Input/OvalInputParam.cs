using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class OvalInputParam(OvalParameter ovalParam) : BaseInputParam<OvalParameter>(ovalParam), INotifyPropertyChanged
    {
        [LocalizedDisplayName("StartPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double X
        {
            get => shapeParam.StartPoint.X;
            set
            {
                shapeParam.StartPoint = new UnitPoint(value, shapeParam.StartPoint.Y);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("StartPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Y
        {
            get => shapeParam.StartPoint.Y;
            set
            {
                shapeParam.StartPoint = new UnitPoint(shapeParam.StartPoint.X, value);
                NotifyAll();
            }
        }

        [IsUnsignedDouble(true)]
        [LocCategory("")]
        [LocalizedDisplayName("Length")]
        public double Sides
        {
            get => shapeParam.Width;
            set
            {
                shapeParam.Width = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("Width")]
        public double Radius
        {
            get => shapeParam.Height;
            set
            {
                shapeParam.Height = value;
                NotifyAll();
            }
        }
    }
}
