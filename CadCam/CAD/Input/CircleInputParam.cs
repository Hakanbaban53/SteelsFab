using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class CircleInputParam : BaseInputParam<CircleParameter>, INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("CenterPoint", "-X")]
        public double Xs
        {
            get
            {
                return shapeParam.CenterPoint.X;
            }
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
            get
            {
                return shapeParam.CenterPoint.Y;
            }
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
            get
            {
                return shapeParam.Radius;
            }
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
            get
            {
                return (shapeParam.Radius * 2.0).RoundToThreePrecision();
            }
            set
            {
                shapeParam.Radius = (value / 2.0).RoundToThreePrecision();
                NotifyAll();
            }
        }

        public CircleInputParam(CircleParameter circleParam)
            : base(circleParam)
        {
        }
    }
}
