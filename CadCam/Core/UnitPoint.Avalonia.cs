using System.Collections.Generic;
using Avalonia;

namespace SteelsCAM.CadCam;

public partial struct UnitPoint
{
	public Point DrawingPoint => new(Math.Round(XWhole, 6), Math.Round(-YWhole, 6));

	public static List<Point> ToPoints(List<UnitPoint> points)
	{
		var result = new List<Point>(points.Count);
		foreach (var point in points)
			result.Add(new Point(point.XWhole, point.YWhole));
		return result;
	}

	public static List<UnitPoint> ToUnitPoints(List<Point> points)
	{
		var result = new List<UnitPoint>(points.Count);
		foreach (var point in points)
			result.Add(new UnitPoint(point.X, point.Y));
		return result;
	}
}
