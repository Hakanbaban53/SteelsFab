using System.Collections.Generic;
using SteelsCAM.CadCam.CAM.Reports;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class CloseShapeEqualityComparer : IEqualityComparer<CloseShapeTool>
    {
        public bool Equals(CloseShapeTool? x, CloseShapeTool? y)
        {
            return x is null || y is null ? ReferenceEquals(x, y) : ReportHelper.CompareShapesForBevel(x, y);
        }

        public int GetHashCode(CloseShapeTool obj)
        {
            return 1;
        }
    }
}
