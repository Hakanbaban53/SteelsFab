using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;
using Avalonia;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal class LXDCoordinates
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
