using SteelsFab.CadCam.CAM.Parts;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal static class NestingShapesOrderManager
    {
        public static List<NestingShapeGroup> GetOrderedShapesGroup(IReadOnlyList<NestingShapeGroup> nestingShapeGroups)
        {
            return [.. from nestingShapeGroup in nestingShapeGroups
                    orderby nestingShapeGroup.Shapes[0].BoundingBox.Width * nestingShapeGroup.Shapes[0].BoundingBox.Height descending, nestingShapeGroup.Shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().Area() descending
                    select nestingShapeGroup];
        }

        public static List<CAMShapeTool> GetUniqueOrderedParts(IEnumerable<CAMShapeTool> ienumerable0)
        {
            return [.. from camShape in ienumerable0.Distinct(new CAMShapeIDComparer())
                    orderby camShape.BoundingBox.Width * camShape.BoundingBox.Height descending, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Area() descending
                    select camShape];
        }

    }
}
