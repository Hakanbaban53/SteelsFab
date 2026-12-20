using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class Precision4ComparerDescending : IComparer<double>
    {
        public int Compare(double x, double y)
        {
            if (x.EqualsInPrecision4(y))
            {
                return 0;
            }
            if (x > y)
            {
                return 1;
            }
            return -1;
        }
    }
}
