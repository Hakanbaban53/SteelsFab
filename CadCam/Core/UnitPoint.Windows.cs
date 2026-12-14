using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace SteelsCAM.CadCam;

public partial struct UnitPoint
{
	[Browsable(false)]
	public Point DrawingPoint => new Point(Math.Round(mdblX, 6), Math.Round(0.0 - mdblY, 6));

	public static List<Point> ToPoints(List<UnitPoint> list_0)
	{
		List<Point> list = new List<Point>();
		foreach (UnitPoint item in list_0)
		{
			list.Add(new Point(item.XWhole, item.YWhole));
		}
		return list;
	}

	public static List<UnitPoint> ToUnitPoints(List<Point> list_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		foreach (Point item in list_0)
		{
			list.Add(new UnitPoint(item.X, item.Y));
		}
		return list;
	}
}
