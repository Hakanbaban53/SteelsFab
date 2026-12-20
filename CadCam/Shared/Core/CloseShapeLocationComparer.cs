using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CloseShapeLocationComparer : IComparer<CloseShapeTool>
    {
        public int Compare(CloseShapeTool x, CloseShapeTool y)
        {
            if (x.BoundingBox.Left < y.BoundingBox.Left)
            {
                return -1;
            }
            return x.BoundingBox.Left > y.BoundingBox.Left
                ? 1
                : x.BoundingBox.Top < y.BoundingBox.Top ? -1 : x.BoundingBox.Top > y.BoundingBox.Top ? 1 : 0;
        }
    }
}
