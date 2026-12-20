using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class RectangleInputParam : BaseInputParam<RectangleParameter>, INotifyPropertyChanged
    {
        [LocCategory("")]
        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("Length")]
        public double Width
        {
            get
            {
                return shapeParam.BrowsableWidth;
            }
            set
            {
                shapeParam.BrowsableWidth = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Width")]
        [IsUnsignedDouble(true)]
        public double Height
        {
            get
            {
                return shapeParam.BrowsableHeight;
            }
            set
            {
                shapeParam.BrowsableHeight = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("Angle")]
        [LocCategory("")]
        public double Angle
        {
            get
            {
                return shapeParam.Angle;
            }
            set
            {
                shapeParam.Angle = value;
                NotifyAll();
            }
        }

        [LocalizedDisplayName("StartPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xs
        {
            get
            {
                return shapeParam.StartPoint.X;
            }
            set
            {
                shapeParam.StartPoint = new UnitPoint(value, shapeParam.StartPoint.YWhole);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-Y")]
        public double Ys
        {
            get
            {
                return shapeParam.StartPoint.Y;
            }
            set
            {
                shapeParam.StartPoint = new UnitPoint(shapeParam.StartPoint.XWhole, value);
                NotifyAll();
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-X")]
        public double Xe
        {
            get
            {
                return shapeParam.EndPoint.X;
            }
            set
            {
                shapeParam.EndPoint = new UnitPoint(value, shapeParam.EndPoint.YWhole);
                NotifyAll();
            }
        }

        [LocalizedDisplayName("EndPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ye
        {
            get
            {
                return shapeParam.EndPoint.Y;
            }
            set
            {
                shapeParam.EndPoint = new UnitPoint(shapeParam.EndPoint.XWhole, value);
                NotifyAll();
            }
        }

        public RectangleInputParam(RectangleParameter rectParam)
            : base(rectParam)
        {
        }
    }
}
