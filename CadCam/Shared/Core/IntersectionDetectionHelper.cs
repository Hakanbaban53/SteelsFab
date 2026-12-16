using System;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam;

public class IntersectionDetectionHelper
{
	public enum IntersectionResult
	{
		NoIntersection,
		Intersection,
		IsInside,
		Parallel
	}

	public static IntersectionResult CheckIntersection(CircleParameter circle1, CircleParameter circle2)
	{
		return CheckIntersection(circle1.CenterPoint, circle1.Radius, circle2.CenterPoint, circle2.Radius);
	}

	public static IntersectionResult CheckIntersection(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, double double_1)
	{
		double num = unitPoint_1.XWhole - unitPoint_0.XWhole;
		double num2 = unitPoint_1.YWhole - unitPoint_0.YWhole;
		double double_2 = Math.Sqrt(num2 * num2 + num * num);
		if (double_2.GreaterThanInP4(double_0 + double_1))
		{
			return IntersectionResult.NoIntersection;
		}
		if (!double_2.LessThanInP4(Math.Abs(double_0 - double_1)))
		{
			return IntersectionResult.Intersection;
		}
		return IntersectionResult.IsInside;
	}

	public static IntersectionResult CheckIntersection(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		UnitPoint unitPoint_3 = default;
		UnitPoint unitPoint_4 = default;
		double num = Math.Round(unitPoint_0.X, 3);
		double num2 = Math.Round(unitPoint_0.Y, 3);
		double num3 = Math.Round(unitPoint_1.X, 3);
		double num4 = Math.Round(unitPoint_1.Y, 3);
		double num5 = Math.Round(unitPoint_2.X, 3);
		double num6 = Math.Round(unitPoint_2.Y, 3);
		double num7 = num5 - num3;
		double num8 = num6 - num4;
		double num9 = num7 * num7 + num8 * num8;
		double num10 = 2.0 * (num7 * (num3 - num) + num8 * (num4 - num2));
		double num11 = (num3 - num) * (num3 - num) + (num4 - num2) * (num4 - num2) - double_0 * double_0;
		double num12 = num10 * num10 - 4.0 * num9 * num11;
		if ((num9 <= 1E-07) | (Math.Round(num12, 3) < 0.0))
		{
			return IntersectionResult.NoIntersection;
		}
		double num13;
		if (num12 == 0.0)
		{
			num13 = (0.0 - num10) / (2.0 * num9);
			if (num13 >= 0.0 && num13 <= 1.0)
			{
				unitPoint_3.X = num3 + num13 * num7;
				unitPoint_3.Y = num4 + num13 * num8;
				return IntersectionResult.Intersection;
			}
			return IntersectionResult.NoIntersection;
		}
		bool flag = false;
		bool flag2 = false;
		num13 = (0.0 - num10 + Math.Sqrt(Math.Round(num12, 3))) / (2.0 * num9);
		if (num13 >= 0.0 && num13 <= 1.0)
		{
			flag = true;
			unitPoint_3.X = num3 + num13 * num7;
			unitPoint_3.Y = num4 + num13 * num8;
		}
		else
		{
			unitPoint_3.X = unitPoint_2.X;
			unitPoint_3.Y = unitPoint_2.Y;
		}
		num13 = (0.0 - num10 - Math.Sqrt(Math.Round(num12, 3))) / (2.0 * num9);
		if (num13 >= 0.0 && num13 <= 1.0)
		{
			flag2 = true;
			unitPoint_4.X = num3 + num13 * num7;
			unitPoint_4.Y = num4 + num13 * num8;
		}
		else
		{
			unitPoint_4.X = unitPoint_1.X;
			unitPoint_4.Y = unitPoint_1.Y;
		}
		if (!flag && !flag2)
		{
			double num14 = Math.Round(PointHelper.Distance(unitPoint_0, unitPoint_3));
			double num15 = Math.Round(PointHelper.Distance(unitPoint_0, unitPoint_4));
			double_0 = Math.Round(double_0);
			return (num14 <= double_0 && !(num15 > double_0)) ? IntersectionResult.IsInside : ((!(num14 > double_0) || num15 <= double_0) ? IntersectionResult.Intersection : IntersectionResult.NoIntersection);
		}
		return IntersectionResult.Intersection;
	}

	public static IntersectionResult CheckIntersection(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_0)
	{
		return CheckIntersection(unitPoint_2, double_0, unitPoint_0, unitPoint_1);
	}

	private static IntersectionResult smethod_0(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		double num = (double_7 - double_5) * (double_2 - double_0) - (double_6 - double_4) * (double_3 - double_1);
		if ((float)num == 0f)
		{
			return IntersectionResult.Parallel;
		}
		double num2 = (double_6 - double_4) * (double_1 - double_5) - (double_7 - double_5) * (double_0 - double_4);
		double num3 = (double_2 - double_0) * (double_1 - double_5) - (double_3 - double_1) * (double_0 - double_4);
		double num4 = num2 / num;
		double num5 = num3 / num;
		if (!((double)(float)num4 < 0.0) && !((double)(float)num4 > 1.0) && !((double)(float)num5 < 0.0) && (double)(float)num5 <= 1.0)
		{
			return IntersectionResult.Intersection;
		}
		return IntersectionResult.NoIntersection;
	}

	public static IntersectionResult LineLineIntersection(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
	{
		switch (smethod_0(unitPoint_0.X, unitPoint_0.Y, unitPoint_1.X, unitPoint_1.Y, unitPoint_2.X, unitPoint_2.Y, unitPoint_3.X, unitPoint_3.Y))
		{
		case IntersectionResult.Intersection:
			return IntersectionResult.Intersection;
		default:
			return IntersectionResult.NoIntersection;
		case IntersectionResult.Parallel:
			if (unitPoint_0.X == unitPoint_1.X && unitPoint_2.X == unitPoint_3.X && unitPoint_0.X == unitPoint_3.X)
			{
				double y;
				double y2;
				if (unitPoint_0.Y > unitPoint_1.Y)
				{
					y = unitPoint_0.Y;
					y2 = unitPoint_1.Y;
				}
				else
				{
					y = unitPoint_1.Y;
					y2 = unitPoint_0.Y;
				}
				double y3;
				double y4;
				if (unitPoint_2.Y > unitPoint_3.Y)
				{
					y3 = unitPoint_2.Y;
					y4 = unitPoint_3.Y;
				}
				else
				{
					y3 = unitPoint_3.Y;
					y4 = unitPoint_2.Y;
				}
				if ((y >= y4 && y <= y3) || (y2 >= y4 && y2 <= y3) || (y4 >= y2 && y4 <= y))
				{
					return IntersectionResult.Intersection;
				}
				return IntersectionResult.NoIntersection;
			}
			if (unitPoint_0.Y == unitPoint_1.Y && unitPoint_2.Y == unitPoint_3.Y && unitPoint_0.Y == unitPoint_3.Y)
			{
				double x;
				double x2;
				if (unitPoint_0.X > unitPoint_1.X)
				{
					x = unitPoint_0.X;
					x2 = unitPoint_1.X;
				}
				else
				{
					x = unitPoint_1.X;
					x2 = unitPoint_0.X;
				}
				double x3;
				double x4;
				if (unitPoint_2.X > unitPoint_3.X)
				{
					x3 = unitPoint_2.X;
					x4 = unitPoint_3.X;
				}
				else
				{
					x3 = unitPoint_3.X;
					x4 = unitPoint_2.X;
				}
				if ((x >= x4 && x <= x3) || (x2 >= x4 && x2 <= x3) || (x4 >= x2 && x4 <= x))
				{
					return IntersectionResult.Intersection;
				}
				return IntersectionResult.NoIntersection;
			}
			return IntersectionResult.NoIntersection;
		}
	}
}
