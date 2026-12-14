using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Nesting;

public class NestingShapesOrderManager
{
	[CompilerGenerated]
	private static Func<NestingShapeGroup, double> func_0;

	[CompilerGenerated]
	private static Func<NestingShapeGroup, double> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_2;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_3;

	public static List<NestingShapeGroup> GetOrderedShapesGroup(List<NestingShapeGroup> list_0)
	{
		return (from nestingShapeGroup_0 in list_0
			orderby nestingShapeGroup_0.Shapes[0].BoundingBox.Width * nestingShapeGroup_0.Shapes[0].BoundingBox.Height descending, nestingShapeGroup_0.Shapes[0].CAMShapeParam.ClosedShapeOuterLayer.Area() descending
			select nestingShapeGroup_0).ToList();
	}

	public static List<CAMShapeTool> GetUniqueOrderedParts(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		return (from camshapeTool_0 in ienumerable_0.Distinct(new CAMShapeIDComparer())
			orderby camshapeTool_0.BoundingBox.Width * camshapeTool_0.BoundingBox.Height descending, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area() descending
			select camshapeTool_0).ToList();
	}

	[CompilerGenerated]
	private static double smethod_0(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.Shapes[0].BoundingBox.Width * nestingShapeGroup_0.Shapes[0].BoundingBox.Height;
	}

	[CompilerGenerated]
	private static double smethod_1(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.Shapes[0].CAMShapeParam.ClosedShapeOuterLayer.Area();
	}

	[CompilerGenerated]
	private static double smethod_2(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Width * camshapeTool_0.BoundingBox.Height;
	}

	[CompilerGenerated]
	private static double smethod_3(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
	}
}
