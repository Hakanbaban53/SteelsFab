using System.Collections.Generic;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam;

public class DimensionHelper
{
	public static List<DimensionToolV7> FindAssociatedDimensions(WPFCommonCanvas wpfcommonCanvas_0, IDrawObject idrawObject_0)
	{
		List<DimensionToolV7> allDimensionShapes = wpfcommonCanvas_0.GetAllDimensionShapes();
		if (allDimensionShapes.IsNullOrEmpty())
		{
			return new List<DimensionToolV7>();
		}
		List<DimensionToolV7> list = new List<DimensionToolV7>();
		for (int i = 0; i < allDimensionShapes.Count; i++)
		{
			DimensionToolV7 dimensionToolV = allDimensionShapes[i];
			if (dimensionToolV != null && dimensionToolV.IsAssociated(idrawObject_0))
			{
				list.Add(dimensionToolV);
			}
		}
		return list;
	}

	public static List<DimensionToolV7> FindAssociatedDimensions(IDrawObject idrawObject_0, List<DimensionToolV7> list_0)
	{
		if (idrawObject_0 != null && !list_0.IsNullOrEmpty())
		{
			List<DimensionToolV7> list = new List<DimensionToolV7>();
			for (int i = 0; i < list_0.Count; i++)
			{
				DimensionToolV7 dimensionToolV = list_0[i];
				if (dimensionToolV != null && dimensionToolV.IsAssociated(idrawObject_0))
				{
					list.Add(dimensionToolV);
				}
			}
			return list;
		}
		return new List<DimensionToolV7>();
	}
}
