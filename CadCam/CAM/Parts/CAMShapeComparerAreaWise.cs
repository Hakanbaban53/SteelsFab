using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CAMShapeComparerAreaWise : IComparer<CAMShapeTool>
    {
        public int Compare(CAMShapeTool x, CAMShapeTool y)
        {
            if (x.BoundingArea > y.BoundingArea)
            {
                return -1;
            }
            return x.BoundingArea < y.BoundingArea ? 1 : 0;
        }
    }
}
