using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class PolygonInputParam(PolygonParameter polyParam) : BaseInputParam<PolygonParameter>(polyParam), INotifyPropertyChanged
    {
        [LocalizedDisplayName("Sides")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public int Sides
        {
            get => shapeParam.Sides;
            set
            {
                shapeParam.Sides = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Radius")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public double Radius
        {
            get => shapeParam.Radius;
            set
            {
                shapeParam.Radius = value;
                NotifyAll();
            }
        }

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
    }
}
