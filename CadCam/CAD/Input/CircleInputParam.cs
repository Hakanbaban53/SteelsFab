using SteelsCAM.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsCAM.CadCam.CAD.Input
{
    internal class CircleInputParam(CircleParameter circleParam) : BaseInputParam<CircleParameter>(circleParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xs
        {
            get => ShapeParameter.CenterPoint.X;
            set
            {
                ShapeParameter.CenterPoint = new UnitPoint(value, ShapeParameter.CenterPoint.YWhole);
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-Y")]
        public double Ys
        {
            get => ShapeParameter.CenterPoint.Y;
            set
            {
                ShapeParameter.CenterPoint = new UnitPoint(ShapeParameter.CenterPoint.XWhole, value);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Radius")]
        [IsUnsignedDouble(true)]
        [LocCategory("")]
        public double Radius
        {
            get => ShapeParameter.Radius;
            set
            {
                ShapeParameter.Radius = value;
                NotifyAll();
            }
        }

        [IsUnsignedDouble(true)]
        [LocCategory("")]
        public double Diameter
        {
            get => (ShapeParameter.Radius * 2.0).RoundToThreePrecision();
            set
            {
                ShapeParameter.Radius = (value / 2.0).RoundToThreePrecision();
                NotifyAll();
            }
        }
    }
}
