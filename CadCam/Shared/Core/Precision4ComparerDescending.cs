using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class Precision4ComparerDescending : IComparer<double>
    {
        public int Compare(double x, double y)
        {
            return x.EqualsInPrecision4(y) ? 0 : x > y ? 1 : -1;
        }
    }
}
