using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class BevelEqualityComparer : IEqualityComparer<IBevel>
    {
        public bool Equals(IBevel? x, IBevel? y)
        {
            if (x is null || y is null)
            {
                return ReferenceEquals(x, y);
            }

            return BevelShapeHelper.IsSameBevelData(x, y);
        }

        public int GetHashCode(IBevel obj)
        {
            System.ArgumentNullException.ThrowIfNull(obj);
            return ((int)obj.TopAngle ^ (int)obj.BottomAngle ^ (int)obj.TopHeight ^ (int)obj.BottomHeight).GetHashCode();
        }
    }
}
