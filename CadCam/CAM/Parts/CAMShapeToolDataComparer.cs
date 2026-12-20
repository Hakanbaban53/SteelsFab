using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CAMShapeToolDataComparer : IEqualityComparer<CAMShapeTool>
    {
        public bool Equals(CAMShapeTool x, CAMShapeTool y)
        {
            if (ReferenceEquals(x, y))
            {
                return true;
            }
            if (!ReferenceEquals(x, null) && !ReferenceEquals(y, null))
            {
                return x.Data.ToString() == y.Data.ToString();
            }
            return false;
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            if (!ReferenceEquals(obj, null))
            {
                return obj.Data.GetHashCode();
            }
            return 0;
        }
    }
}
