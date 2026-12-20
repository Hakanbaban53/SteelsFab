using System;
using System.Collections;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class SquarenessComparer : IComparer
    {
        public int Compare(object x, object y)
        {
            RectangleF rectangleF = (RectangleF)x;
            RectangleF rectangleF2 = (RectangleF)y;
            double num = Math.Abs(rectangleF.Width - rectangleF.Height);
            double num2 = Math.Abs(rectangleF2.Width - rectangleF2.Height);
            if (num < num2)
            {
                return -1;
            }
            if (num > num2)
            {
                return 1;
            }
            double num3 = rectangleF.Width * rectangleF.Height;
            double num4 = rectangleF2.Width * rectangleF2.Height;
            if (num3 < num4)
            {
                return 1;
            }
            if (num3 > num4)
            {
                return -1;
            }
            if (rectangleF.Height < rectangleF2.Height)
            {
                return 1;
            }
            if (rectangleF.Height > rectangleF2.Height)
            {
                return -1;
            }
            if (rectangleF.Width < rectangleF2.Width)
            {
                return 1;
            }
            if (rectangleF.Width > rectangleF2.Width)
            {
                return -1;
            }
            return 0;
        }
    }
}
