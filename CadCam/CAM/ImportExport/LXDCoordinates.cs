using SteelsFab.CadCam.Shared.Core;
using Avalonia;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal class LXDCoordinates
    {
        public double X { get; set; }

        public double Y { get; set; }

        public double Bulge { get; set; }

        public LXDCoordinates(UnitPoint unitPoint0)
        {
            X = unitPoint0.X;
            Y = unitPoint0.Y;
            Bulge = double.NaN;
        }

        public LXDCoordinates(UnitPoint unitPoint0, double double3)
        {
            X = unitPoint0.X;
            Y = unitPoint0.Y;
            Bulge = double3;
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
