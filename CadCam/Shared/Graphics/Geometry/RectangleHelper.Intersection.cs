using System;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public partial class RectangleHelper
    {
        public static UnitPoint RectangleCenterPoint(RectangleF rectangle)
        {
            return new UnitPoint(rectangle.Left + rectangle.Width / 2.0, rectangle.Top + rectangle.Height / 2.0);
        }

        public static bool IntersectsWith(RectangleF rectangleF_0, RectangleF rectangleF_1)
        {
            if (smethod_1(rectangleF_1.X, rectangleF_0.X + rectangleF_0.Width) && smethod_1(rectangleF_0.X, rectangleF_1.X + rectangleF_1.Width) && smethod_1(rectangleF_1.Y, rectangleF_0.Y + rectangleF_0.Height))
            {
                return smethod_1(rectangleF_0.Y, rectangleF_1.Y + rectangleF_1.Height);
            }
            return false;
        }

        private static bool smethod_1(double double_0, double double_1)
        {
            double num = 0.0001;
            double num2 = Math.Floor(double_0 / num);
            double num3 = Math.Floor(double_1 / num);
            return !(num2 - num3 > 1.0);
        }
    }
}
