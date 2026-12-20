using System.Runtime.CompilerServices;
using Avalonia;

namespace SteelsCAM.CadCam
{
    public class LXDCordinates
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        public double X
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public double Y
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public double Bulge
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        public LXDCordinates(UnitPoint unitPoint_0)
        {
            X = unitPoint_0.X;
            Y = unitPoint_0.Y;
            Bulge = double.NaN;
        }

        public LXDCordinates(UnitPoint unitPoint_0, double double_3)
        {
            X = unitPoint_0.X;
            Y = unitPoint_0.Y;
            Bulge = double_3;
        }

        public void Rotate(Matrix rotation)
        {
            Point point = new Point(X, Y).Transform(rotation);
            X = point.X;
            Y = point.Y;
        }

        public override string ToString()
        {
            if (double.IsNaN(Bulge))
            {
                return $"<Point X=\"{X}\" Y=\"{Y}\" />";
            }
            return $"<Point X=\"{X}\" Y=\"{Y}\" Bulge=\"{Bulge}\" />";
        }
    }
}
