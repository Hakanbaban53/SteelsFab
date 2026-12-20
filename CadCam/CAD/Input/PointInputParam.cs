using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class PointInputParam(PointParameter pointParam) : BaseInputParam<PointParameter>(pointParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        public double X
        {
            get => shapeParam.X;
            set
            {
                shapeParam.X = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        public double Y
        {
            get => shapeParam.Y;
            set
            {
                shapeParam.Y = value;
                NotifyAll();
            }
        }
    }
}
