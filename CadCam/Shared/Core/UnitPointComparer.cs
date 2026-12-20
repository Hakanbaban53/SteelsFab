using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class UnitPointComparer : IEqualityComparer<UnitPoint>
    {
        private double double_0 = -1.0;

        public UnitPointComparer()
        {
        }

        public UnitPointComparer(double double_1)
        {
            double_0 = double_1;
        }

        public bool Equals(UnitPoint x, UnitPoint y)
        {
            if (double_0 > 0.0)
            {
                if (x.X.EqualsInPrecision(y.X, double_0))
                {
                    return x.Y.EqualsInPrecision(y.Y, double_0);
                }
                if (x.IsEmpty && x.IsEmpty)
                {
                    return true;
                }
                return false;
            }
            return x == y;
        }

        public int GetHashCode(UnitPoint obj)
        {
            return 0;
        }
    }
}
