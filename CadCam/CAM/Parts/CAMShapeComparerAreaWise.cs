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
            if (x.BoundingArea < y.BoundingArea)
            {
                return 1;
            }
            return 0;
        }
    }
}
