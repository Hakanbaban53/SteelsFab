using System.Collections;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class HeightComparer : IComparer
    {
        public int Compare(object x, object y)
        {
            RectangleF rectangleF = (RectangleF)x;
            RectangleF rectangleF2 = (RectangleF)y;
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
