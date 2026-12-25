using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsFab.CadCam.CAD.Input
{
    internal class PolygonInputParam(PolygonParameter polyParam) : BaseInputParam<PolygonParameter>(polyParam), INotifyPropertyChanged
    {
        [LocalizedDisplayName("Sides")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public int Sides
        {
            get => ShapeParameter.Sides;
            set
            {
                ShapeParameter.Sides = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Radius")]
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public double Radius
        {
            get => ShapeParameter.Radius;
            set
            {
                ShapeParameter.Radius = value;
                NotifyAll();
            }
        }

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
    }
}
