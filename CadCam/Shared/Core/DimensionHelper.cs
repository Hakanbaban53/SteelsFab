using System.Collections.Generic;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam
{
    public class DimensionHelper
    {
        public static List<CompositeDimensionTool> FindAssociatedDimensions(CommonCanvas wpfcommonCanvas_0, IDrawObject idrawObject_0)
        {
            List<CompositeDimensionTool> allDimensionShapes = wpfcommonCanvas_0.GetAllDimensionShapes();
            if (allDimensionShapes.IsNullOrEmpty())
            {
                return new List<CompositeDimensionTool>();
            }
            List<CompositeDimensionTool> list = new();
            for (int i = 0; i < allDimensionShapes.Count; i++)
            {
                CompositeDimensionTool dimensionToolV = allDimensionShapes[i];
                if (dimensionToolV != null && dimensionToolV.IsAssociated(idrawObject_0))
                {
                    list.Add(dimensionToolV);
                }
            }
            return list;
        }

        public static List<CompositeDimensionTool> FindAssociatedDimensions(IDrawObject idrawObject_0, List<CompositeDimensionTool> list_0)
        {
            if (idrawObject_0 != null && !list_0.IsNullOrEmpty())
            {
                List<CompositeDimensionTool> list = new();
                for (int i = 0; i < list_0.Count; i++)
                {
                    CompositeDimensionTool dimensionToolV = list_0[i];
                    if (dimensionToolV != null && dimensionToolV.IsAssociated(idrawObject_0))
                    {
                        list.Add(dimensionToolV);
                    }
                }
                return list;
            }
            return new List<CompositeDimensionTool>();
        }
    }
}
