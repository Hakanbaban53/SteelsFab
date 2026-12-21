using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CloseShapeEqualityComparer : IEqualityComparer<CloseShapeTool>
    {
        public bool Equals(CloseShapeTool? x, CloseShapeTool? y)
        {
            if (x is null || y is null)
            {
                return ReferenceEquals(x, y);
            }

            return ReportHelper.CompareShapesForBevel(x, y);
        }

        public int GetHashCode(CloseShapeTool obj)
        {
            return 1;
        }
    }
}
