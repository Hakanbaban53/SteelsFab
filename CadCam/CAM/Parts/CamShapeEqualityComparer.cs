using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class CamShapeEqualityComparer : IEqualityComparer<CAMShapeTool>
    {
        public bool Equals(CAMShapeTool? x, CAMShapeTool? y)
        {
            if (x is null || y is null)
            {
                return ReferenceEquals(x, y);
            }

            return ReportHelper.CompareShapesForBevel(x, y);
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            System.ArgumentNullException.ThrowIfNull(obj);
            return obj.FamilyId.GetHashCode(System.StringComparison.Ordinal);
        }
    }
}
