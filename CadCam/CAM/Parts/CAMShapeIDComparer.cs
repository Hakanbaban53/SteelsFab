using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Parts
{
    internal class CAMShapeIDComparer : IEqualityComparer<CAMShapeTool>
    {
        public bool Equals(CAMShapeTool? x, CAMShapeTool? y)
        {
            return ReferenceEquals(x, y) || (x is not null && y is not null && x.Id == y.Id);
        }

        public int GetHashCode(CAMShapeTool obj)
        {
            return obj is not null ? obj.Id.GetHashCode(System.StringComparison.Ordinal) : 0;
        }
    }
}
