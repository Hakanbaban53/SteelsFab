using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class UnitPointComparer : IEqualityComparer<UnitPoint>
    {
        private readonly double double_0 = -1.0;

        public UnitPointComparer()
        {
        }

        public UnitPointComparer(double double1)
        {
            double_0 = double1;
        }

        public bool Equals(UnitPoint x, UnitPoint y)
        {
            if (double_0 > 0.0)
            {
                return x.X.EqualsInPrecision(y.X, double_0) ? x.Y.EqualsInPrecision(y.Y, double_0) : x.IsEmpty && x.IsEmpty;
            }
            return x == y;
        }

        public int GetHashCode(UnitPoint obj)
        {
            return 0;
        }
    }
}
