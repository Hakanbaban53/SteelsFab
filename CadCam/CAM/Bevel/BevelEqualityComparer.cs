using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class BevelEqualityComparer : IEqualityComparer<IBevel>
    {
        public bool Equals(IBevel x, IBevel y)
        {
            return BevelShapeHelper.IsSameBevelData(x, y);
        }

        public int GetHashCode(IBevel obj)
        {
            return ((int)obj.TopAngle ^ (int)obj.BottomAngle ^ (int)obj.TopHeight ^ (int)obj.BottomHeight).GetHashCode();
        }
    }
}
