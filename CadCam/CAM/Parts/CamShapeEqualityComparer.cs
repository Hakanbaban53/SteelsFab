using System.Collections.Generic;
using SteelsFab.CadCam.CAM.Reports;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal class CamShapeEqualityComparer : IEqualityComparer<CAMShapeTool>
    {
        public bool Equals(CAMShapeTool? x, CAMShapeTool? y)
        {
            return x is null || y is null ? ReferenceEquals(x, y) : ReportHelper.CompareShapesForBevel(x, y);
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            System.ArgumentNullException.ThrowIfNull(obj);
            return obj.FamilyId.GetHashCode(System.StringComparison.Ordinal);
        }
    }
}
