using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Parts
{
    internal class CAMShapeToolDataComparer : IEqualityComparer<CAMShapeTool>
    {
        public bool Equals(CAMShapeTool? x, CAMShapeTool? y)
        {
            return ReferenceEquals(x, y) ||
                   (x is not null && y is not null && string.Equals(x.Data?.ToString(), y.Data?.ToString(), StringComparison.Ordinal));
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            return obj?.Data?.GetHashCode() ?? 0;
        }
    }
}
