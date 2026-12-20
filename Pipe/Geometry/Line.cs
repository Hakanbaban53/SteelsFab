using System.Drawing;

namespace SteelsCAM.Pipe
{
    public class Line : Shape
    {
        protected double startPointX;

        protected double startPointY;

        protected double endPointX;

        protected double endPointY;

        protected int Renk;

        public override Color AccessContourColor
        {
            get
            {
                return contourColor;
            }
            set
            {
                contourColor = value;
            }
        }

        public override Color AccessFillColor
        {
            get
            {
                return fillColor;
            }
            set
            {
                fillColor = value;
            }
        }

        public override int AccessLineWidth
        {
            get
            {
                return lineWidth;
            }
            set
            {
                lineWidth = value;
            }
        }

        public override int AccessRotation
        {
            get
            {
                return rotation;
            }
            set
            {
                rotation = value;
            }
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
