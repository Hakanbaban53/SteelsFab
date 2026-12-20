using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class EllipseInputParam : BaseInputParam<EllipseParameter>, INotifyPropertyChanged
    {
        [LocCategory("")]
        [LocalizedDisplayName("Length")]
        [IsUnsignedDouble(true)]
        public double MajorDiameter
        {
            get
            {
                return shapeParam.Width;
            }
            set
            {
                shapeParam.Width = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Width")]
        [NonZeroPositiveDoubleIndicator]
        public double MinorDiameter
        {
            get
            {
                return shapeParam.Height;
            }
            set
            {
                shapeParam.Height = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("CenterPoint", "-X")]
        [LocCategory("")]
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

        public EllipseInputParam(EllipseParameter ellipseParam)
            : base(ellipseParam)
        {
        }
    }
}
