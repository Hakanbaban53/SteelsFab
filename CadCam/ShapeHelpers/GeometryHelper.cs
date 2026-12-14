using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class GeometryHelper
{
	private static Geometry smethod_0(List<Point> list_0)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		try
		{
			using StreamGeometryContext streamGeometryContext_ = streamGeometry.Open();
			smethod_1(streamGeometryContext_, list_0, bool_0: true, bool_1: true);
		}
		catch (Exception)
		{
		}
		return streamGeometry;
	}

	private static void smethod_1(StreamGeometryContext streamGeometryContext_0, List<Point> list_0, bool bool_0, bool bool_1)
	{
		streamGeometryContext_0.BeginFigure(list_0[0], bool_0, bool_1);
		for (int i = 1; i < list_0.Count; i++)
		{
			streamGeometryContext_0.LineTo(list_0[i], isStroked: true, isSmoothJoin: true);
		}
	}

	public static Point GetAnyPointInsideUsingWPFGeometry(List<Point> list_0)
	{
		Geometry geometry = smethod_0(list_0);
		if (geometry == null)
		{
			return GetAnyPointInside(list_0);
		}
		Point result = list_0[0];
		int num = 1;
		Point point4;
		while (true)
		{
			if (num <= list_0.Count)
			{
				Point point = list_0[num % list_0.Count];
				Point point2 = smethod_3(result.X, result.Y, point.X, point.Y);
				double num2 = smethod_4(result.X, result.Y, point.X, point.Y, 0.0);
				Point point3 = smethod_2(point2.X, point2.Y, num2 + Math.PI / 2.0, 1.0, bool_0: false);
				if (!geometry.FillContains(point3, 0.0, ToleranceType.Absolute))
				{
					point4 = smethod_2(point2.X, point2.Y, num2 - Math.PI / 2.0, 1.0, bool_0: false);
					if (geometry.FillContains(point4, 0.0, ToleranceType.Absolute))
					{
						break;
					}
					result = point;
					num++;
					continue;
				}
				return point3;
			}
			return result;
		}
		return point4;
	}

	public static Point GetAnyPointInside(List<Point> list_0)
	{
		Point result = list_0[0];
		double double_ = 0.004;
		int num = 1;
		Point point4;
		while (true)
		{
			if (num <= list_0.Count)
			{
				Point point = list_0[num % list_0.Count];
				Point point2 = smethod_3(result.X, result.Y, point.X, point.Y);
				double num2 = smethod_4(result.X, result.Y, point.X, point.Y, 0.0);
				Point point3 = smethod_2(point2.X, point2.Y, num2 + Math.PI / 2.0, double_, bool_0: false);
				if (!smethod_5(list_0, point3))
				{
					point4 = smethod_2(point2.X, point2.Y, num2 - Math.PI / 2.0, double_, bool_0: false);
					if (smethod_5(list_0, point4))
					{
						break;
					}
					result = point;
					num++;
					continue;
				}
				return point3;
			}
			return result;
		}
		return point4;
	}

	private static Point smethod_2(double double_0, double double_1, double double_2, double double_3, bool bool_0)
	{
		if (bool_0)
		{
			double num = Math.Round(Math.Cos(double_2) * double_3);
			double num2 = Math.Round(Math.Sin(double_2) * double_3);
			return new Point(double_0 + num, double_1 + num2);
		}
		double num3 = Math.Round(Math.Cos(double_2) * double_3, 3);
		double num4 = Math.Round(Math.Sin(double_2) * double_3, 3);
		return new Point(double_0 + num3, double_1 + num4);
	}

	private static Point smethod_3(double double_0, double double_1, double double_2, double double_3)
	{
		return new Point((double_0 + double_2) / 2.0, (double_1 + double_3) / 2.0);
	}

	private static double smethod_4(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		if (double_0 == double_2)
		{
			if (!(double_1 > double_3))
			{
				if (!(double_1 < double_3))
				{
					return 0.0;
				}
				return Math.PI / 2.0;
			}
			return 4.71238898038469;
		}
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = Math.Atan(num2 / num);
		if (num < 0.0)
		{
			num3 += Math.PI;
		}
		if (num > 0.0 && num2 < 0.0)
		{
			num3 += Math.PI * 2.0;
		}
		if (double_4 != 0.0)
		{
			double num4 = Math.Round(num3 / double_4);
			num3 = double_4 * num4;
		}
		return num3;
	}

	private static bool smethod_5(List<Point> list_0, Point point_0)
	{
		int num = 0;
		Point point = list_0[0];
		for (int i = 1; i <= list_0.Count; i++)
		{
			Point point2 = list_0[i % list_0.Count];
			if (point_0.Y > smethod_6(point.Y, point2.Y) && point_0.Y <= smethod_7(point.Y, point2.Y) && point_0.X <= smethod_7(point.X, point2.X) && point.Y != point2.Y)
			{
				double num2 = (point_0.Y - point.Y) * (point2.X - point.X) / (point2.Y - point.Y) + point.X;
				if (point.X == point2.X || point_0.X <= num2)
				{
					num++;
				}
			}
			point = point2;
		}
		return num % 2 != 0;
	}

	private static double smethod_6(double double_0, double double_1)
	{
		if (!(double_0 < double_1))
		{
			return double_1;
		}
		return double_0;
	}

	private static double smethod_7(double double_0, double double_1)
	{
		if (!(double_0 > double_1))
		{
			return double_1;
		}
		return double_0;
	}
}
