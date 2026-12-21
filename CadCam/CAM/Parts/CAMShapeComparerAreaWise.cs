using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CAMShapeComparerAreaWise : IComparer<CAMShapeTool>
    {
        public int Compare(CAMShapeTool? x, CAMShapeTool? y)
        {
            if (x is null)
            {
                return y is null ? 0 : -1;
            }

            return y is null ? 1 : x.BoundingArea > y.BoundingArea ? -1 : x.BoundingArea < y.BoundingArea ? 1 : 0;
        }
    }
}
