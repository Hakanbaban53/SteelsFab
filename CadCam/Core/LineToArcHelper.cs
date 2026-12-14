using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class LineToArcHelper
{
	public static Arc3Tool LineToArc(LineParameter lineParameter_0, LineParameter lineParameter_1)
	{
		Arc3Tool result = null;
		UnitPoint unitPoint_;
		UnitPoint unitPoint_2;
		UnitPoint unitPoint_3;
		if (lineParameter_0.StartPoint == lineParameter_1.StartPoint)
		{
			unitPoint_ = lineParameter_0.EndPoint;
			unitPoint_2 = lineParameter_0.StartPoint;
			unitPoint_3 = lineParameter_1.EndPoint;
		}
		else if (lineParameter_0.StartPoint == lineParameter_1.EndPoint)
		{
			unitPoint_ = lineParameter_0.EndPoint;
			unitPoint_2 = lineParameter_0.StartPoint;
			unitPoint_3 = lineParameter_1.StartPoint;
		}
		else if (lineParameter_0.EndPoint == lineParameter_1.StartPoint)
		{
			unitPoint_ = lineParameter_0.StartPoint;
			unitPoint_2 = lineParameter_0.EndPoint;
			unitPoint_3 = lineParameter_1.EndPoint;
		}
		else
		{
			if (!(lineParameter_0.EndPoint == lineParameter_1.EndPoint))
			{
				MessageBox.Show(lineParameter_0.ToString() + "\n" + lineParameter_1.ToString() + "\nLine 1 and Line 2 above are not connected lines");
				return result;
			}
			unitPoint_ = lineParameter_0.StartPoint;
			unitPoint_2 = lineParameter_0.EndPoint;
			unitPoint_3 = lineParameter_1.StartPoint;
		}
		return smethod_0(unitPoint_, unitPoint_2, unitPoint_3);
	}

	private static Arc3Tool smethod_0(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		return (Arc3Tool)ShapeFactory.CreateShape(CommonEnums.eShape.Arc3, new Arc3Parameter(CommonEnums.eArc3Type.kArc3P123, unitPoint_0, unitPoint_1, unitPoint_2));
	}

	public static bool IsConnected(LineParameter line1, LineParameter line2, double tolerance)
	{
		return line1.IsConnected(line2, tolerance);
	}

	public static List<PointF> DouglasPeuckerReduction(List<PointF> list_0, double double_0)
	{
		if (list_0 != null && list_0.Count >= 3)
		{
			int num = 0;
			int num2 = list_0.Count - 1;
			List<int> list_1 = new List<int>();
			list_1.Add(0);
			list_1.Add(num2);
			while (list_0[num].Equals(list_0[num2]))
			{
				num2--;
			}
			smethod_1(list_0, num, num2, double_0, ref list_1);
			List<PointF> list = new List<PointF>();
			list_1.Sort();
			{
				foreach (int item in list_1)
				{
					list.Add(list_0[item]);
				}
				return list;
			}
		}
		return list_0;
	}

	public static List<UnitPoint> DouglasPeuckerReduction(List<UnitPoint> list_0, double double_0)
	{
		if (list_0 != null && list_0.Count >= 3)
		{
			int num = 0;
			int num2 = list_0.Count - 1;
			List<int> list_1 = new List<int>();
			list_1.Add(0);
			list_1.Add(num2);
			while (list_0[num].Equals(list_0[num2]))
			{
				num2--;
			}
			smethod_2(list_0, num, num2, double_0, ref list_1);
			List<UnitPoint> list = new List<UnitPoint>();
			list_1.Sort();
			{
				foreach (int item in list_1)
				{
					list.Add(list_0[item]);
				}
				return list;
			}
		}
		return list_0;
	}

	private static void smethod_1(List<PointF> list_0, int int_0, int int_1, double double_0, ref List<int> list_1)
	{
		double num = 0.0;
		int num2 = 0;
		for (int i = int_0; i < int_1; i++)
		{
			double num3 = PerpendicularDistance(list_0[int_0], list_0[int_1], list_0[i]);
			if (num3 > num)
			{
				num = num3;
				num2 = i;
			}
		}
		if (num > double_0 && num2 != 0)
		{
			list_1.Add(num2);
			smethod_1(list_0, int_0, num2, double_0, ref list_1);
			smethod_1(list_0, num2, int_1, double_0, ref list_1);
		}
	}

	private static void smethod_2(List<UnitPoint> list_0, int int_0, int int_1, double double_0, ref List<int> list_1)
	{
		double num = 0.0;
		int num2 = 0;
		for (int i = int_0; i < int_1; i++)
		{
			double num3 = PerpendicularDistance(list_0[int_0], list_0[int_1], list_0[i]);
			if (num3 > num)
			{
				num = num3;
				num2 = i;
			}
		}
		if (num > double_0 && num2 != 0)
		{
			list_1.Add(num2);
			smethod_2(list_0, int_0, num2, double_0, ref list_1);
			smethod_2(list_0, num2, int_1, double_0, ref list_1);
		}
	}

	public static double PerpendicularDistance(PointF pointF_0, PointF pointF_1, PointF pointF_2)
	{
		double num = Math.Abs(0.5 * (pointF_0.X * pointF_1.Y + pointF_1.X * pointF_2.Y + pointF_2.X * pointF_0.Y - pointF_1.X * pointF_0.Y - pointF_2.X * pointF_1.Y - pointF_0.X * pointF_2.Y));
		double num2 = Math.Sqrt(Math.Pow(pointF_0.X - pointF_1.X, 2.0) + Math.Pow(pointF_0.Y - pointF_1.Y, 2.0));
		return num / num2 * 2.0;
	}

	public static double PerpendicularDistance(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		double num = Math.Abs(0.5 * (unitPoint_0.X * unitPoint_1.Y + unitPoint_1.X * unitPoint_2.Y + unitPoint_2.X * unitPoint_0.Y - unitPoint_1.X * unitPoint_0.Y - unitPoint_2.X * unitPoint_1.Y - unitPoint_0.X * unitPoint_2.Y));
		double num2 = Math.Sqrt(Math.Pow(unitPoint_0.X - unitPoint_1.X, 2.0) + Math.Pow(unitPoint_0.Y - unitPoint_1.Y, 2.0));
		return num / num2 * 2.0;
	}
}
