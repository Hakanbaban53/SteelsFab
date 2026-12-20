using System.Collections;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class LeftBottomComparer : IComparer
    {
        public int Compare(object x, object y)
        {
            RectangleF rectangleF = (RectangleF)x;
            RectangleF rectangleF2 = (RectangleF)y;
            if (rectangleF.Left < rectangleF2.Left)
            {
                return 1;
            }
            if (rectangleF.Left > rectangleF2.Left)
            {
                return -1;
            }
            if (rectangleF.Bottom < rectangleF2.Bottom)
            {
                return 1;
            }
            if (rectangleF.Bottom > rectangleF2.Bottom)
            {
                return -1;
            }
            return 0;
        }
    }
}
