using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class PolygonInputParam : BaseInputParam<PolygonParameter>, INotifyPropertyChanged
    {
        [LocalizedDisplayName("Sides")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public int Sides
        {
            get
            {
                return shapeParam.Sides;
            }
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

        public PolygonInputParam(PolygonParameter polyParam)
            : base(polyParam)
        {
        }
    }
}
