using SteelsFab.CadCam.Shared.Canvases;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class DimensionHelper
    {
        public static List<CompositeDimensionTool> FindAssociatedDimensions(CommonCanvas canvas, IDrawObject drawObject)
        {
            System.ArgumentNullException.ThrowIfNull(canvas);
            List<CompositeDimensionTool>? allDimensionShapes = canvas.GetAllDimensionShapes();
            if (allDimensionShapes.IsNullOrEmpty())
            {
                return [];
            }
            List<CompositeDimensionTool> list = [];
            for (int i = 0; i < allDimensionShapes.Count; i++)
            {
                CompositeDimensionTool dimension = allDimensionShapes[i];
                if (dimension != null && dimension.IsAssociated(drawObject))
                {
                    list.Add(dimension);
                }
            }
            return list;
        }

        public static List<CompositeDimensionTool> FindAssociatedDimensions(IDrawObject drawObject, IReadOnlyList<CompositeDimensionTool>? dimensions)
        {
            if (drawObject != null && !dimensions.IsNullOrEmpty())
            {
                List<CompositeDimensionTool> list = [];
                for (int i = 0; i < dimensions.Count; i++)
                {
                    CompositeDimensionTool dimension = dimensions[i];
                    if (dimension != null && dimension.IsAssociated(drawObject))
                    {
                        list.Add(dimension);
                    }
                }
                return list;
            }
            return [];
        }
    }
}
