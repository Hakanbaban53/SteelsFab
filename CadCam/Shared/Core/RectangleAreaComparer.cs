using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class RectangleAreaComparer : IComparer<RectangleF>
    {
        public int Compare(RectangleF x, RectangleF y)
        {
            return x.Area().CompareTo(y.Area());
        }
    }
}
