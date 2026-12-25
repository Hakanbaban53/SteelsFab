using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class RectangleAreaComparer : IComparer<RectangleF>
    {
        public int Compare(RectangleF x, RectangleF y)
        {
            return x.Area().CompareTo(y.Area());
        }
    }
}
