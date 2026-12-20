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
            return !ReferenceEquals(x, null) && !ReferenceEquals(y, null) && x.Id == y.Id;
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            return !ReferenceEquals(obj, null) ? obj.Id.GetHashCode() : 0;
        }
    }
}
