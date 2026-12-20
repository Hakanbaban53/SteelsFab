using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CAMShapeComparerAreaWise : IComparer<CAMShapeTool>
    {
        public int Compare(CAMShapeTool x, CAMShapeTool y)
        {
            return x.BoundingArea > y.BoundingArea ? -1 : x.BoundingArea < y.BoundingArea ? 1 : 0;
        }
    }
}
