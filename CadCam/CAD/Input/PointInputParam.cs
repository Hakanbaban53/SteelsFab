using System.ComponentModel;

namespace SteelsCAM.CadCam.CAD.Input
{
    public class PointInputParam(PointParameter pointParam) : BaseInputParam<PointParameter>(pointParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        public double X
        {
            get => ShapeParameter.X;
            set
            {
                ShapeParameter.X = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        public double Y
        {
            get => ShapeParameter.Y;
            set
            {
                ShapeParameter.Y = value;
                NotifyAll();
            }
        }
    }
}
