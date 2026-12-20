using System.Collections;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class WidthComparer : IComparer
    {
        public int Compare(object x, object y)
        {
            RectangleF rectangleF = (RectangleF)x;
            RectangleF rectangleF2 = (RectangleF)y;
            return rectangleF.Width < rectangleF2.Width
                ? 1
                : rectangleF.Width > rectangleF2.Width
                ? -1
                : rectangleF.Height < rectangleF2.Height ? 1 : rectangleF.Height > rectangleF2.Height ? -1 : 0;
        }
    }
}
