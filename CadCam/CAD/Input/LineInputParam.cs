using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsFab.CadCam.CAD.Input
{
    internal class LineInputParam(LineParameter lineParam) : BaseInputParam<LineParameter>(lineParam), INotifyPropertyChanged
    {
        [LocalizedDisplayName("Length")]
        [LocCategory("")]
        public double Length
        {
            get => ShapeParameter.Length;
            set
            {
                ShapeParameter.Length = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Angle")]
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
