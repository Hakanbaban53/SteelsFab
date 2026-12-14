using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.RotatingCalipers;

public partial class CCOMBBGenerator
{
	[CompilerGenerated]
	private static Func<IDrawObject, UnitPoint[]> func_0;

	public static OBBData CreateOrientedBoundingBox(List<IDrawObject> list_0)
	{
		List<UnitPoint> list_1 = smethod_1(list_0);
		return CreateOrientedBoundingBox(list_1);
	}

	private static List<UnitPoint> smethod_1(List<IDrawObject> list_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		foreach (UnitPoint[] item in list_0.Select((IDrawObject idrawObject_0) => idrawObject_0.GetPolylinePoints(isAllPoints: false)))
		{
			if (list.Count > 0)
			{
				list.AddRange(list.Last().IsEqual(item.First()) ? item.Skip(1) : item);
			}
			else
			{
				list.AddRange(item);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private static UnitPoint[] smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.GetPolylinePoints(isAllPoints: false);
	}
}
