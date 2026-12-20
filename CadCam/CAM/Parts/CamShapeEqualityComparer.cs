using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CamShapeEqualityComparer : IEqualityComparer<CAMShapeTool>
    {
        public bool Equals(CAMShapeTool x, CAMShapeTool y)
        {
            return ReportHelper.CompareShapesForBevel(x, y);
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            return obj.FamilyId.GetHashCode();
        }
    }
}
