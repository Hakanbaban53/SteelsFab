using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Parts
{
    internal class CAMShapeComparerAreaWise : IComparer<CAMShapeTool>
    {
        public int Compare(CAMShapeTool? x, CAMShapeTool? y)
        {
            return x is null
                ? y is null ? 0 : -1
                : y is null ? 1 : x.BoundingArea > y.BoundingArea ? -1 : x.BoundingArea < y.BoundingArea ? 1 : 0;
        }
    }
}
