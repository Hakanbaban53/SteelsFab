using SteelsCAM.CadCam.Shared.Canvases;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class DimensionHelper
    {
        public static List<CompositeDimensionTool> FindAssociatedDimensions(CommonCanvas wpfcommonCanvas0, IDrawObject idrawObject0)
        {
            System.ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            List<CompositeDimensionTool>? allDimensionShapes = wpfcommonCanvas0.GetAllDimensionShapes();
            if (allDimensionShapes.IsNullOrEmpty())
            {
                return [];
            }
            List<CompositeDimensionTool> list = [];
            for (int i = 0; i < allDimensionShapes.Count; i++)
            {
                CompositeDimensionTool dimensionToolV = allDimensionShapes[i];
                if (dimensionToolV != null && dimensionToolV.IsAssociated(idrawObject0))
                {
                    list.Add(dimensionToolV);
                }
            }
            return list;
        }

        public static List<CompositeDimensionTool> FindAssociatedDimensions(IDrawObject idrawObject0, IReadOnlyList<CompositeDimensionTool>? list0)
        {
            if (idrawObject0 != null && !list0.IsNullOrEmpty())
            {
                List<CompositeDimensionTool> list = [];
                for (int i = 0; i < list0.Count; i++)
                {
                    CompositeDimensionTool dimensionToolV = list0[i];
                    if (dimensionToolV != null && dimensionToolV.IsAssociated(idrawObject0))
                    {
                        list.Add(dimensionToolV);
                    }
                }
                return list;
            }
            return [];
        }
    }
}
