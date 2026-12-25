using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsFab.CadCam.CAD.Input
{
    internal class RectangleInputParam(RectangleParameter rectParam) : BaseInputParam<RectangleParameter>(rectParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("Length")]
        public double Width
        {
            get => ShapeParameter.BrowsableWidth;
            set
            {
                ShapeParameter.BrowsableWidth = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Width")]
        [IsUnsignedDouble(true)]
        public double Height
        {
            get => ShapeParameter.BrowsableHeight;
            set
            {
                ShapeParameter.BrowsableHeight = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Angle")]
        [LocCategory("")]
        public double Angle
        {
            get => ShapeParameter.Angle;
            set
            {
                ShapeParameter.Angle = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("StartPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xs
        {
            get => ShapeParameter.StartPoint.X;
            set
            {
                ShapeParameter.StartPoint = new UnitPoint(value, ShapeParameter.StartPoint.YWhole);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-Y")]
        public double Ys
        {
            get => ShapeParameter.StartPoint.Y;
            set
            {
                ShapeParameter.StartPoint = new UnitPoint(ShapeParameter.StartPoint.XWhole, value);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-X")]
        public double Xe
        {
            get => ShapeParameter.EndPoint.X;
            set
            {
                ShapeParameter.EndPoint = new UnitPoint(value, ShapeParameter.EndPoint.YWhole);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ye
        {
            get => ShapeParameter.EndPoint.Y;
            set
            {
                ShapeParameter.EndPoint = new UnitPoint(ShapeParameter.EndPoint.XWhole, value);
                NotifyAll();
            }
        }
    }
}
