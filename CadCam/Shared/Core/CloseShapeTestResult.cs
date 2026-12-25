using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CloseShapeTestResult
    {
        public bool IsPassed { get; set; }

        public List<CloseShapeTool>? CloseShapes { get; set; }

        public List<List<IShapeParameter>>? SelftIntersectingObjects { get; set; }
    }
}
