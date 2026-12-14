using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using SteelsCAM.CadCam;

internal class Class1329
{
	[CompilerGenerated]
	private sealed class Class1330
	{
		public CloseShapeTool closeShapeTool_0;

		public bool method_0(Class1335 class1335_0)
		{
			return class1335_0.CloseShapeTool_0 == closeShapeTool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1331
	{
		public Class1335 class1335_0;

		public void method_0(Class1335 class1335_1)
		{
			class1335_0.List_0.Add(class1335_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class1332
	{
		public Class1335 class1335_0;

		public bool method_0(Class1335 class1335_1)
		{
			return class1335_1.CloseShapeTool_0 == class1335_0.CloseShapeTool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1333
	{
		public Class1336 class1336_0;

		public void method_0(Class1336 class1336_1)
		{
			class1336_0.List_0.Add(class1336_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class1334
	{
		public Class1336 class1336_0;

		public bool method_0(Class1336 class1336_1)
		{
			return class1336_1.CAMShapeTool_0 == class1336_0.CAMShapeTool_0;
		}
	}

	[CompilerGenerated]
	private static Func<Class1335, CloseShapeTool> func_0;

	[CompilerGenerated]
	private static Func<Class1335, double> func_1;

	[CompilerGenerated]
	private static Func<Class1335, CloseShapeTool> func_2;

	[CompilerGenerated]
	private static Func<Class1336, double> func_3;

	[CompilerGenerated]
	private static Func<Class1336, CAMShapeTool> func_4;

	internal static List<Class1335> smethod_0(List<CloseShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<Class1335> list = smethod_6(list_0);
			if (list != null && list.Count != 0)
			{
				if (list.Count > 1)
				{
					list = smethod_3(list);
				}
				return list;
			}
			return null;
		}
		return null;
	}

	internal static List<CloseShapeTool> smethod_1(List<Class1335> list_0)
	{
		return list_0?.Select((Class1335 class1335_0) => class1335_0.CloseShapeTool_0).ToList();
	}

	internal static List<Class1335> smethod_2(CloseShapeTool closeShapeTool_0, List<Class1335> list_0)
	{
		return list_0.FirstOrDefault((Class1335 class1335_0) => class1335_0.CloseShapeTool_0 == closeShapeTool_0)?.List_0;
	}

	private static List<Class1335> smethod_3(List<Class1335> list_0)
	{
		list_0 = list_0.OrderByDescending((Class1335 @class) => @class.CloseShapeTool_0.BoundingBox.Area()).ToList();
		foreach (Class1335 class1335_0 in list_0.ToList())
		{
			if (list_0.Count == 1)
			{
				break;
			}
			List<CloseShapeTool> list = smethod_4(class1335_0.CloseShapeTool_0, list_0.Select((Class1335 @class) => @class.CloseShapeTool_0).ToList());
			if (list.Count == 0)
			{
				continue;
			}
			List<Class1335> list2 = smethod_6(list);
			if (list2 != null && list2.Count != 0)
			{
				if (list2.Count > 1)
				{
					list2 = smethod_3(list2);
				}
				smethod_5(list2, list_0);
				list2.ForEach((Class1335 item) =>
				{
					class1335_0.List_0.Add(item);
				});
			}
		}
		return list_0;
	}

	private static List<CloseShapeTool> smethod_4(CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0)
	{
		double tolerance = 0.1;
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		foreach (CloseShapeTool item in list_0)
		{
			if (closeShapeTool_0 != item && closeShapeTool_0.GetBoundingRect().IntersectsWith(item.GetBoundingRect()))
			{
				IntersectionDetail intersectionDetail = closeShapeTool_0.CloseShapeGeometry.FillContainsWithDetail(item.CloseShapeGeometry, tolerance, ToleranceType.Absolute);
				if (intersectionDetail == IntersectionDetail.FullyContains)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static void smethod_5(List<Class1335> list_0, List<Class1335> list_1)
	{
		foreach (Class1335 class1335_0 in list_0)
		{
			if (class1335_0.List_0 != null && class1335_0.List_0.Count > 0)
			{
				smethod_5(class1335_0.List_0, list_1);
			}
			list_1.Remove(list_1.FirstOrDefault((Class1335 @class) => @class.CloseShapeTool_0 == class1335_0.CloseShapeTool_0));
		}
	}

	private static List<Class1335> smethod_6(List<CloseShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<Class1335> list = new List<Class1335>();
			for (int i = 0; i < list_0.Count; i++)
			{
				list.Add(new Class1335(list_0[i]));
			}
			return list;
		}
		return null;
	}

	internal static List<Class1336> smethod_7(List<CAMShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<Class1336> list = smethod_11(list_0);
			if (list != null && list.Count != 0)
			{
				if (list.Count > 1)
				{
					list = smethod_8(list);
				}
				return list;
			}
			return null;
		}
		return null;
	}

	private static List<Class1336> smethod_8(List<Class1336> list_0)
	{
		list_0 = list_0.OrderByDescending((Class1336 @class) => @class.CAMShapeTool_0.BoundingBox.Area()).ToList();
		foreach (Class1336 class1336_0 in list_0.ToList())
		{
			if (list_0.Count == 1)
			{
				break;
			}
			List<CAMShapeTool> list = smethod_9(class1336_0.CAMShapeTool_0, list_0.Select((Class1336 @class) => @class.CAMShapeTool_0).ToList());
			if (list.Count == 0)
			{
				continue;
			}
			List<Class1336> list2 = smethod_11(list);
			if (list2 != null && list2.Count != 0)
			{
				if (list2.Count > 1)
				{
					list2 = smethod_8(list2);
				}
				smethod_10(list2, list_0);
				list2.ForEach((Class1336 item) =>
				{
					class1336_0.List_0.Add(item);
				});
			}
		}
		return list_0;
	}

	private static List<CAMShapeTool> smethod_9(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0)
	{
		double tolerance = 0.1;
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		foreach (CAMShapeTool item in list_0)
		{
			if (camshapeTool_0 != item && camshapeTool_0.GetBoundingRect().IntersectsWith(item.GetBoundingRect()))
			{
				IntersectionDetail intersectionDetail = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.FillContainsWithDetail(item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry, tolerance, ToleranceType.Absolute);
				if (intersectionDetail == IntersectionDetail.FullyContains)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static void smethod_10(List<Class1336> list_0, List<Class1336> list_1)
	{
		foreach (Class1336 class1336_0 in list_0)
		{
			if (class1336_0.List_0 != null && class1336_0.List_0.Count > 0)
			{
				smethod_10(class1336_0.List_0, list_1);
			}
			list_1.Remove(list_1.FirstOrDefault((Class1336 @class) => @class.CAMShapeTool_0 == class1336_0.CAMShapeTool_0));
		}
	}

	private static List<Class1336> smethod_11(List<CAMShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<Class1336> list = new List<Class1336>();
			for (int i = 0; i < list_0.Count; i++)
			{
				list.Add(new Class1336(list_0[i]));
			}
			return list;
		}
		return null;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_12(Class1335 class1335_0)
	{
		return class1335_0.CloseShapeTool_0;
	}

	[CompilerGenerated]
	private static double smethod_13(Class1335 class1335_0)
	{
		return class1335_0.CloseShapeTool_0.BoundingBox.Area();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_14(Class1335 class1335_0)
	{
		return class1335_0.CloseShapeTool_0;
	}

	[CompilerGenerated]
	private static double smethod_15(Class1336 class1336_0)
	{
		return class1336_0.CAMShapeTool_0.BoundingBox.Area();
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_16(Class1336 class1336_0)
	{
		return class1336_0.CAMShapeTool_0;
	}
}
