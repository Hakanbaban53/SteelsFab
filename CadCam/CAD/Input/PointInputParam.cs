using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsFab.CadCam.CAD.Input
{
    internal class PointInputParam(PointParameter pointParam) : BaseInputParam<PointParameter>(pointParam), INotifyPropertyChanged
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
