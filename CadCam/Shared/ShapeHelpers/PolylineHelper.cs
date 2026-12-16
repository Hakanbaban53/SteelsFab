using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class PolylineHelper
{
	[CompilerGenerated]
	private sealed class Class2141
	{
		public double double_0;
	}

	[CompilerGenerated]
	private sealed class Class2142
	{
		public Class2141 class2141_0;

		public UnitPoint unitPoint_0;

		public bool method_0(PointOfShape pointOfShape_0)
		{
			return CircleHelper.PointInPoint(pointOfShape_0.PointOfObject, unitPoint_0, class2141_0.double_0);
		}
	}

	public static bool IsPolyLineSelfIntersect(PolyLineTool polyLineTool_0, List<PointOfShape> list_0)
	{
		return IsPolyLineSelfIntersect(polyLineTool_0, list_0, 0.5);
	}

	public static bool IsPolyLineSelfIntersect(PolyLineTool polyLineTool_0, List<PointOfShape> list_0, double double_0)
	{
		UnitPoint[] points = polyLineTool_0.PolyLineParam.Points;
		UnitPoint unitPoint_0 = default;
		for (int i = 0; i < points.Length - 2; i++)
		{
			int num = 0;
			for (int j = i + 1; j < points.Length - 1; j++)
			{
				double double_1 = 0.0;
				double double_2 = 0.0;
				if (!LineHelper.LinesIntersect(points[i], points[i + 1], points[j], points[j + 1], ref double_1, ref double_2, bool_0: true, bool_1: false, bool_2: false))
				{
					continue;
				}
				ref UnitPoint reference = ref unitPoint_0;
				reference = new UnitPoint(double_1, double_2);
				if (points[i] == unitPoint_0 || points[i + 1] == unitPoint_0 || points[j] == unitPoint_0 || points[j + 1] == unitPoint_0)
				{
					num++;
					if (num > 2)
					{
						return true;
					}
					continue;
				}
				return list_0.FindIndex((PointOfShape pointOfShape_0) => CircleHelper.PointInPoint(pointOfShape_0.PointOfObject, unitPoint_0, double_0)) < 0;
			}
		}
		return false;
	}

	public static List<LineTool> DividePolyLineToLines(PolyLineTool polyLineTool_0)
	{
		List<LineTool> list = new List<LineTool>();
		UnitPoint[] points = polyLineTool_0.PolyLineParam.Points;
		for (int i = 1; i < points.Length; i++)
		{
			UnitPoint p = points[i - 1];
			UnitPoint p2 = points[i];
			LineTool line = LineTool.GetLine(new LineParameter(p, p2));
			line.OperationMode = polyLineTool_0.OperationMode;
			list.Add(line);
		}
		return list;
	}

	public static double GetLength(UnitPoint[] unitPoint_0)
	{
		double num = 0.0;
		for (int i = 0; i < unitPoint_0.Length - 1; i++)
		{
			int num2 = i + 1;
			num += PointHelper.Distance(unitPoint_0[i], unitPoint_0[num2], bool_0: true).RoundToSmallPrecision();
		}
		return num;
	}
}
