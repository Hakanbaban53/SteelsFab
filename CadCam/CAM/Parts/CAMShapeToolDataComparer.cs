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
            return !ReferenceEquals(x, null) && !ReferenceEquals(y, null) && x.Data.ToString() == y.Data.ToString();
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            return !ReferenceEquals(obj, null) ? obj.Data.GetHashCode() : 0;
        }
    }
}
