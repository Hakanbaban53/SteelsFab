using System.Collections.Generic;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class RectangleAreaComparer : IComparer<RectangleF>
    {
        public int Compare(RectangleF x, RectangleF y)
        {
            return x.Area().CompareTo(y.Area());
        }
    }
}
