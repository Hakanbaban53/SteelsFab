using SteelsFab.CadCam.CAM.Parts;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal static class NestingShapesOrderManager
    {
        public static List<NestingShapeGroup> GetOrderedShapesGroup(IReadOnlyList<NestingShapeGroup> nestingShapeGroups)
        {
            return [.. from nestingShapeGroup_0 in nestingShapeGroups
                    orderby nestingShapeGroup_0.Shapes[0].BoundingBox.Width * nestingShapeGroup_0.Shapes[0].BoundingBox.Height descending, nestingShapeGroup_0.Shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().Area() descending
                    select nestingShapeGroup_0];
        }

        public static List<CAMShapeTool> GetUniqueOrderedParts(IEnumerable<CAMShapeTool> ienumerable0)
        {
            return [.. from camshapeTool_0 in ienumerable0.Distinct(new CAMShapeIDComparer())
                    orderby camshapeTool_0.BoundingBox.Width * camshapeTool_0.BoundingBox.Height descending, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Area() descending
                    select camshapeTool_0];
        }

    }
}
