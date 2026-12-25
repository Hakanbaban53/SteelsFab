using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsFab.CadCam.CAD.Input
{
    internal class SplineInputParam(SplineParameter splineParam) : BaseInputParam<SplineParameter>(splineParam), INotifyPropertyChanged
    {
        private int int_0 = -1;

        private double double_0;

        private double double_1;

        [LocalizedDisplayName("Points")]
        [LocCategory("")]
        public int Select
        {
            get => int_0;
            set
            {
                int_0 = value;
                NotifyAll();
                double x = ShapeParameter.ControlPoints[int_0].X;
                double y = ShapeParameter.ControlPoints[int_0].Y;
                X = x;
                Y = y;
            }
        }

        [LocCategory("")]
        public double X
        {
            get => double_0;
            set
            {
                double_0 = value;
                ShapeParameter.ControlPoints[int_0] = new UnitPoint(double_0, double_1);
                NotifyAll();
            }
        }

        [LocCategory("")]
        public double Y
        {
            get => double_1;
            set
            {
                double_1 = value;
                ShapeParameter.ControlPoints[int_0] = new UnitPoint(double_0, double_1);
                NotifyAll();
            }
        }
    }
}
