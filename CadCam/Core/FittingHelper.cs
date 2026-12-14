using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class FittingHelper
{
	[CompilerGenerated]
	private sealed class Class2536
	{
		public double double_0;

		public double double_1;

		public int int_0;

		public bool method_0(SheetShapes sheetShapes_0)
		{
			return sheetShapes_0.SheetID == int_0;
		}

		public bool method_1(RectangleF rectangleF_0)
		{
			if (rectangleF_0.Right > double_0)
			{
				return rectangleF_0.Bottom > double_1;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private static Func<RectangleF, double> func_0;

	[CompilerGenerated]
	private static Func<RectangleF, double> func_1;

	public Location FindFittingLocation(List<SheetShapes> list_0, int int_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		Location empty = Location.Empty;
		SheetShapes sheetShapes = list_0.FirstOrDefault((SheetShapes sheetShapes_0) => sheetShapes_0.SheetID == int_0);
		if (sheetShapes == null)
		{
			return empty;
		}
		double double_5 = 0.0;
		double double_6 = 0.0;
		double num = 0.0;
		while (true)
		{
			RectangleF rectangleF = (from rectangleF_0 in sheetShapes.Shapes
				where rectangleF_0.Right > double_5 && rectangleF_0.Bottom > double_6
				orderby rectangleF_0.Left, rectangleF_0.Bottom descending
				select rectangleF_0).FirstOrDefault();
			if (rectangleF.IsZero)
			{
				break;
			}
			double_5 = rectangleF.Left;
			double_6 = rectangleF.Bottom + double_4;
			num = double_6 + double_1;
			if (!(num > double_3))
			{
			}
		}
		return new Location(double_5, double_6);
	}

	[CompilerGenerated]
	private static double smethod_0(RectangleF rectangleF_0)
	{
		return rectangleF_0.Left;
	}

	[CompilerGenerated]
	private static double smethod_1(RectangleF rectangleF_0)
	{
		return rectangleF_0.Bottom;
	}
}
