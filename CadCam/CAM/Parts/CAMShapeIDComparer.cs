using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CAMShapeIDComparer : IEqualityComparer<CAMShapeTool>
    {
        public bool Equals(CAMShapeTool x, CAMShapeTool y)
        {
            if (ReferenceEquals(x, y))
            {
                return true;
            }
            if (!ReferenceEquals(x, null) && !ReferenceEquals(y, null))
            {
                return x.Id == y.Id;
            }
            return false;
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            if (!ReferenceEquals(obj, null))
            {
                return obj.Id.GetHashCode();
            }
            return 0;
        }
    }
}
