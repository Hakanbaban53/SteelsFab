using System.Drawing;

namespace SteelsFab.Pipe.Geometry
{
    internal class Line : Shape
    {
        protected double startPointX;

        protected double startPointY;

        protected double endPointX;

        protected double endPointY;

        protected int Renk;

        public override Color AccessContourColor
        {
            get => contourColor; set => contourColor = value;
        }

        public override Color AccessFillColor
        {
            get => fillColor; set => fillColor = value;
        }

        public override int AccessLineWidth
        {
            get => lineWidth; set => lineWidth = value;
        }

        public override int AccessRotation
        {
            get => rotation; set => rotation = value;
        }

        public virtual int GetRenk => Renk;

        public virtual double GetStartPointX => startPointX;

        public virtual double GetStartPointY => startPointY;

        public virtual double GetEndPointX => endPointX;

        public virtual double GetEndPointY => endPointY;

        public Line(double startX, double startY, double endX, double endY)
        {
            startPointX = startX;
            startPointY = startY;
            endPointX = endX;
            endPointY = endY;
            shapeIdentifier = 1;
            rotation = 0;
        }

        public Line(double startX, double startY, double endX, double endY, int color)
        {
            startPointX = startX;
            startPointY = startY;
            endPointX = endX;
            endPointY = endY;
            shapeIdentifier = 1;
            rotation = 0;
            Renk = color;
        }

        public Line()
        {
        }

    }
}
