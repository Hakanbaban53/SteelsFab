using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class PointInputParam : BaseInputParam<PointParameter>, INotifyPropertyChanged
    {
        [LocCategory("")]
        public double X
        {
            get
            {
                return shapeParam.X;
            }
            set
            {
                shapeParam.X = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        public double Y
        {
            get
            {
                return shapeParam.Y;
            }
            set
            {
                shapeParam.Y = value;
                NotifyAll();
            }
        }

        public PointInputParam(PointParameter pointParam)
            : base(pointParam)
        {
        }
    }
}
