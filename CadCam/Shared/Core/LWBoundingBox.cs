using SteelsFab.CadCam.Shared.Graphics.Geometry;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class LWBoundingBox
    {
        public double Left { get; set; }

        public double Top { get; set; }

        public double Right { get; set; }

        public double Bottom { get; set; }

        public static LWBoundingBox GetLWBoundingBox(RectangleF boundingBox)
        {
            boundingBox.Inflate(2.0, 2.0);
            LWBoundingBox lWBoundingBox = new()
            {
                Left = boundingBox.Left,
                Top = boundingBox.Top,
                Right = boundingBox.Right,
                Bottom = boundingBox.Bottom
            };
            return lWBoundingBox;
        }
    }
}
