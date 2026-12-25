using System.Drawing;

namespace SteelsFab.Pipe.Geometry
{
    internal abstract class Shape
    {
        protected Color contourColor;

        protected Color fillColor;

        protected int lineWidth;

        public int shapeIdentifier;

        public int rotation;

        public bool highlighted;

        public abstract Color AccessContourColor { get; set; }

        public abstract Color AccessFillColor { get; set; }

        public abstract int AccessLineWidth { get; set; }

        public abstract int AccessRotation { get; set; }

    }
}
