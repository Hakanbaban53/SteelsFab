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
            if (x.BoundingBox.Left > y.BoundingBox.Left)
            {
                return 1;
            }
            if (x.BoundingBox.Top < y.BoundingBox.Top)
            {
                return -1;
            }
            if (x.BoundingBox.Top > y.BoundingBox.Top)
            {
                return 1;
            }
            return 0;
        }
    }
}
