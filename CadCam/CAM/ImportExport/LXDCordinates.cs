using System.Runtime.CompilerServices;
using Avalonia;

namespace SteelsCAM.CadCam
{
    public class LXDCordinates
    {
        [field: CompilerGenerated]
        public double X
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Y
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Bulge
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
            return double.IsNaN(Bulge) ? $"<Point X=\"{X}\" Y=\"{Y}\" />" : $"<Point X=\"{X}\" Y=\"{Y}\" Bulge=\"{Bulge}\" />";
        }
    }
}
