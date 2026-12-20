using System.ComponentModel;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public class LineInputParam : BaseInputParam<LineParameter>, INotifyPropertyChanged
    {
        [LocalizedDisplayName("Length")]
        [LocCategory("")]
        public double Length
        {
            get
            {
                return shapeParam.Length;
            }
            set
            {
                shapeParam.Length = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Angle")]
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

        public LineInputParam(LineParameter lineParam)
            : base(lineParam)
        {
        }
    }
}
