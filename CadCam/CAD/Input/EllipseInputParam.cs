using SteelsCAM.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsCAM.CadCam.CAD.Input
{
    internal class EllipseInputParam(EllipseParameter ellipseParam) : BaseInputParam<EllipseParameter>(ellipseParam), INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("Length")]
        [IsUnsignedDouble(true)]
        public double MajorDiameter
        {
            get => ShapeParameter.Width;
            set
            {
                ShapeParameter.Width = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Width")]
        [NonZeroPositiveDoubleIndicator]
        public double MinorDiameter
        {
            get => ShapeParameter.Height;
            set
            {
                ShapeParameter.Height = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("CenterPoint", "-X")]
        [LocCategory("")]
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
