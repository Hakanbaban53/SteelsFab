using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class UnitPointComparer : IEqualityComparer<UnitPoint>
    {
        private readonly double maxDifference = -1.0;

        public UnitPointComparer()
        {
        }

        public UnitPointComparer(double tolerance)
        {
            maxDifference = tolerance;
        }

        public bool Equals(UnitPoint x, UnitPoint y)
        {
            return maxDifference > 0.0 ? x.X.EqualsInPrecision(y.X, maxDifference) ? x.Y.EqualsInPrecision(y.Y, maxDifference) : x.IsEmpty && x.IsEmpty : x == y;
        }

        public int GetHashCode(UnitPoint obj)
        {
            return 0;
        }
    }
}
