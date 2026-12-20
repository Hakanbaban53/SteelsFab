using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class CircleInputParam(CircleParameter circleParam) : BaseInputParam<CircleParameter>(circleParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xs
        {
            get => shapeParam.CenterPoint.X;
            set
            {
                shapeParam.CenterPoint = new UnitPoint(value, shapeParam.CenterPoint.YWhole);
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-Y")]
        public double Ys
        {
            get => shapeParam.CenterPoint.Y;
            set
            {
                shapeParam.CenterPoint = new UnitPoint(shapeParam.CenterPoint.XWhole, value);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Radius")]
        [IsUnsignedDouble(true)]
        [LocCategory("")]
        public double Radius
        {
            get => shapeParam.Radius;
            set
            {
                shapeParam.Radius = value;
                NotifyAll();
            }
        }

        [IsUnsignedDouble(true)]
        [LocCategory("")]
        public double Diameter
        {
            get => (shapeParam.Radius * 2.0).RoundToThreePrecision();
            set
            {
                shapeParam.Radius = (value / 2.0).RoundToThreePrecision();
                NotifyAll();
            }
        }
    }
}
