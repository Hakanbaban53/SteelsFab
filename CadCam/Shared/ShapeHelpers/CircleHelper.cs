using System;
using System.Collections.Generic;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers;

public partial class CircleHelper
{
	public static RectangleF CircleBoundingRect(UnitPoint unitPoint_0, double double_0)
	{
		RectangleF result = new RectangleF(unitPoint_0.Point, new SizeF(0.0, 0.0));
		result.Inflate(double_0, double_0);
		return result;
	}

	public static bool CircleHitPoint(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1)
	{
		double num = unitPoint_0.X - double_0;
		double num2 = unitPoint_0.X + double_0;
		if (!(unitPoint_1.X < num) && unitPoint_1.X <= num2)
		{
			double num3 = unitPoint_0.Y - double_0;
			double num4 = unitPoint_0.Y + double_0;
			if (unitPoint_1.Y >= num3)
			{
				return unitPoint_1.Y <= num4;
			}
			return false;
		}
		return false;
	}

	public static bool CircleHitPointFloating(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1)
	{
		double num = unitPoint_0.XWhole - double_0;
		double num2 = unitPoint_0.XWhole + double_0;
		if (!(unitPoint_1.XWhole < num) && unitPoint_1.XWhole <= num2)
		{
			double num3 = unitPoint_0.YWhole - double_0;
			double num4 = unitPoint_0.YWhole + double_0;
			if (unitPoint_1.YWhole >= num3)
			{
				return unitPoint_1.YWhole <= num4;
			}
			return false;
		}
		return false;
	}

	public static bool CircleHitPointFloating(ref double double_0, ref double double_1, double double_2, ref UnitPoint unitPoint_0)
	{
		double num = double_0 - double_2;
		double num2 = double_0 + double_2;
		if (!(unitPoint_0.XWhole < num) && unitPoint_0.XWhole <= num2)
		{
			double num3 = double_1 - double_2;
			double num4 = double_1 + double_2;
			if (unitPoint_0.YWhole >= num3)
			{
				return unitPoint_0.YWhole <= num4;
			}
			return false;
		}
		return false;
	}

	public static bool CircleHitPointFloating(ref double double_0, ref double double_1, double double_2, ref double double_3, ref double double_4)
	{
		double num = double_0 - double_2;
		double num2 = double_0 + double_2;
		if (!(double_3 < num) && double_3 <= num2)
		{
			double num3 = double_1 - double_2;
			double num4 = double_1 + double_2;
			if (double_4 >= num3)
			{
				return double_4 <= num4;
			}
			return false;
		}
		return false;
	}

	public static bool IsPointInCircle(ref double double_0, ref double double_1, ref double double_2, ref UnitPoint unitPoint_0, double double_3)
	{
		double num = PointHelper.Distance(ref double_0, ref double_1, ref unitPoint_0);
		if (num >= double_2 - double_3)
		{
			return num <= double_2 + double_3;
		}
		return false;
	}

	public static bool IsPointInCircle(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, double double_1)
	{
		double num = PointHelper.Distance(unitPoint_0, unitPoint_1);
		if (num >= double_0 - double_1)
		{
			return num <= double_0 + double_1;
		}
		return false;
	}

	public static bool IsPointInsideCircle(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1)
	{
		double num = PointHelper.Distance(unitPoint_0, unitPoint_1);
		return num < double_0;
	}

	public static bool IsPointInsideCircle(CircleParameter circle, UnitPoint testPoint)
	{
		return IsPointInsideCircle(circle.CenterPoint, circle.Radius, testPoint);
	}

	public static bool IsPointInsideCircle(CircleParameter circle, ref double testPointX, ref double testPointY)
	{
		double num = PointHelper.Distance(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, testPointX, testPointY);
		return num < circle.Radius;
	}

	public static bool IsPointInEllipse(UnitPoint unitPoint_0, double double_0, double double_1, double double_2, UnitPoint unitPoint_1, double double_3)
	{
		int num = 0;
		while (true)
		{
			if (num <= 360)
			{
				double num2 = (double)num * (Math.PI / 180.0);
				double num3 = Math.Cos(num2) * double_0 + unitPoint_0.X;
				double num4 = Math.Sin(num2) * double_1 + unitPoint_0.Y;
				num3 -= unitPoint_0.X;
				num4 -= unitPoint_0.Y;
				double num5 = Math.PI / 180.0 * double_2;
				double num6 = num3 * Math.Cos(num5) - num4 * Math.Sin(num5);
				double num7 = num3 * Math.Sin(num5) + num4 * Math.Cos(num5);
				num6 += unitPoint_0.X;
				num7 += unitPoint_0.Y;
				UnitPoint unitPoint_2 = new UnitPoint(num6, num7);
				if (PointInPoint(unitPoint_2, unitPoint_1, double_3))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public static bool PointInPoint(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0)
	{
		if (!unitPoint_0.IsEmpty && !unitPoint_1.IsEmpty)
		{
			if (unitPoint_0.X >= unitPoint_1.X - double_0 && unitPoint_0.X <= unitPoint_1.X + double_0)
			{
				if (unitPoint_0.Y >= unitPoint_1.Y - double_0)
				{
					return unitPoint_0.Y <= unitPoint_1.Y + double_0;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public static UnitPoint NearestPointOnCircle(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, double double_1)
	{
		double num = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, ConversionHelper.DegressToRadians(double_1));
		double num2 = Math.Cos(num) * double_0;
		double num3 = Math.Sin(num) * double_0;
		return new UnitPoint(unitPoint_0.XWhole + num2, unitPoint_0.YWhole + num3);
	}

	public static bool HasCircleCirlceIntersection(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double x = double_3 - double_0;
		double x2 = double_4 - double_1;
		double num = Math.Sqrt(Math.Pow(x2, 2.0) + Math.Pow(x, 2.0));
		if (num > double_2 + double_5)
		{
			return false;
		}
		return true;
	}

	public static int CircleCirlceIntersects(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, ref double double_6, ref double double_7, ref double double_8, ref double double_9)
	{
		double_0 = double_0.RoundToSmallPrecision();
		double_1 = double_1.RoundToSmallPrecision();
		double_2 = double_2.RoundToSmallPrecision();
		double_3 = double_3.RoundToSmallPrecision();
		double_4 = double_4.RoundToSmallPrecision();
		double_5 = double_5.RoundToSmallPrecision();
		double num = double_3 - double_0;
		double num2 = double_4 - double_1;
		double num3 = Math.Sqrt(Math.Pow(num2, 2.0) + Math.Pow(num, 2.0));
		if (num3 == 0.0)
		{
			if (double_2 == double_5)
			{
				return 2;
			}
			if (num3.RoundToThreePrecision() < Math.Abs(double_2 - double_5).RoundToThreePrecision())
			{
				return -1;
			}
			return 0;
		}
		if (num3 > double_2 + double_5)
		{
			return 0;
		}
		if (num3 < Math.Abs(double_2 - double_5))
		{
			return -1;
		}
		double num4 = (double_2 * double_2 - double_5 * double_5 + num3 * num3) / (2.0 * num3);
		double num5 = double_0 + num * num4 / num3;
		double num6 = double_1 + num2 * num4 / num3;
		double num7 = Math.Sqrt(Math.Pow(double_2, 2.0) - Math.Pow(num4, 2.0));
		double num8 = (0.0 - num2) * (num7 / num3);
		double num9 = num * (num7 / num3);
		double_6 = num5 + num8;
		double_8 = num5 - num8;
		double_7 = num6 + num9;
		double_9 = num6 - num9;
		return 1;
	}

	public static int CircleLineIntersectsBackup(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, ref double double_7, ref double double_8, ref double double_9, ref double double_10)
	{
		double_0 = double_0.RoundToSmallPrecision();
		double_1 = double_1.RoundToSmallPrecision();
		double_2 = double_2.RoundToSmallPrecision();
		double_3 = double_3.RoundToSmallPrecision();
		double_4 = double_4.RoundToSmallPrecision();
		double_5 = double_5.RoundToSmallPrecision();
		double_6 = double_6.RoundToSmallPrecision();
		double num = double_5 - double_3;
		double num2 = double_6 - double_4;
		double num3 = double_3 - double_0;
		double num4 = double_4 - double_1;
		double num5 = num * num + num2 * num2;
		double num6 = 2.0 * (num * num3 + num2 * num4);
		double num7 = num3 * num3 + num4 * num4 - double_2 * double_2;
		double num8 = (num6 * num6 - 4.0 * num5 * num7).RoundToSmallPrecision();
		if ((num5 <= 0.0001) | (num8 < 0.0))
		{
			return 0;
		}
		if (num8 == 0.0)
		{
			double num9 = ((0.0 - num6) / (2.0 * num5)).RoundToSmallPrecision();
			double_7 = double_3 + num9 * num;
			double_8 = double_4 + num9 * num2;
			return 1;
		}
		double num10 = ((0.0 - num6 + Math.Sqrt(num8)) / (2.0 * num5)).RoundToSmallPrecision();
		double_7 = double_3 + num10 * num;
		double_8 = double_4 + num10 * num2;
		num10 = ((0.0 - num6 - Math.Sqrt(num8)) / (2.0 * num5)).RoundToSmallPrecision();
		double_9 = double_3 + num10 * num;
		double_10 = double_4 + num10 * num2;
		return 2;
	}

	public static int CircleLineIntersects(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, ref double double_7, ref double double_8, ref double double_9, ref double double_10)
	{
		double num = double_5 - double_3;
		double num2 = double_6 - double_4;
		double num3 = double_3 - double_0;
		double num4 = double_4 - double_1;
		double num5 = num * num + num2 * num2;
		double num6 = 2.0 * (num * num3 + num2 * num4);
		double num7 = num3 * num3 + num4 * num4 - double_2 * double_2;
		double num8 = num6 * num6 - 4.0 * num5 * num7;
		if ((num5 <= 0.0001) | (num8 < 0.0))
		{
			return 0;
		}
		if (num8 == 0.0)
		{
			double num9 = (0.0 - num6) / (2.0 * num5);
			double_7 = double_3 + num9 * num;
			double_8 = double_4 + num9 * num2;
			return 1;
		}
		double num10 = Math.Sqrt(num8);
		double num11 = 2.0 * num5;
		double num12 = (0.0 - num6 + num10) / num11;
		double_7 = double_3 + num12 * num;
		double_8 = double_4 + num12 * num2;
		double num13 = (0.0 - num6 - num10) / num11;
		if (num12 == num13)
		{
			return 1;
		}
		double_9 = double_3 + num13 * num;
		double_10 = double_4 + num13 * num2;
		return 2;
	}

	public static int FindLineCircleIntersections(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, ref double double_7, ref double double_8, ref double double_9, ref double double_10)
	{
		double num = double_5 - double_3;
		double num2 = double_6 - double_4;
		double num3 = num * num + num2 * num2;
		double num4 = 2.0 * (num * (double_3 - double_0) + num2 * (double_4 - double_1));
		double num5 = (double_3 - double_0) * (double_3 - double_0) + (double_4 - double_1) * (double_4 - double_1) - double_2 * double_2;
		double value = num4 * num4 - 4.0 * num3 * num5;
		value = Math.Round(value, 6);
		if ((num3 <= 1E-07) | (value < 0.0))
		{
			return 0;
		}
		double num6;
		if (value == 0.0)
		{
			num6 = (0.0 - num4) / (2.0 * num3);
			double_7 = double_3 + num6 * num;
			double_8 = double_4 + num6 * num2;
			return 1;
		}
		num6 = (0.0 - num4 + Math.Sqrt(value)) / (2.0 * num3);
		double_7 = double_3 + num6 * num;
		double_8 = double_4 + num6 * num2;
		num6 = (0.0 - num4 - Math.Sqrt(value)) / (2.0 * num3);
		double_9 = double_3 + num6 * num;
		double_10 = double_4 + num6 * num2;
		return 2;
	}

	public static UnitPoint PointOnCircleAtAngle(UnitPoint unitPoint_0, double double_0, double double_1)
	{
		double num = ConversionHelper.DegressToRadians(double_1);
		return new UnitPoint
		{
			X = Math.Cos(num) * double_0 + unitPoint_0.X,
			Y = Math.Sin(num) * double_0 + unitPoint_0.Y
		};
	}

	public static List<IDrawObject> ConvertCircleToArcs(CircleTool circleTool_0, bool bool_0, int int_0)
	{
		if (circleTool_0 != null && !(circleTool_0.CircleParam.Radius <= 0.0) && int_0 != 0)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			CommonEnums.eArc3PDirection eArc3PDirection_ = ((!bool_0) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
			int num = 360 / int_0;
			if (num <= 0)
			{
				return null;
			}
			double num2 = 0.0;
			double double_ = num2 + (double)num;
			UnitPoint a = PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
			for (int i = 0; i < int_0; i++)
			{
				UnitPoint unitPoint = PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, ConversionHelper.DegressToRadians(double_));
				ArcParameter arcParameter = new ArcParameter(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, a, unitPoint, CommonEnums.eArc3PDirection.kCCW);
				arcParameter.Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.CircleParam.Bevel);
				arcParameter.IsLastCut = circleTool_0.CircleParam.IsLastCut;
				arcParameter.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
				ArcTool arc = ArcTool.GetArc(arcParameter);
				arc.BevelOperationMode = circleTool_0.BevelOperationMode;
				ShapeHelper.smethod_83(circleTool_0, arc);
				list.Add(arc);
				num2 += (double)num;
				double_ = num2 + (double)num;
				a = unitPoint;
			}
			return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_);
		}
		return null;
	}

	public static List<IDrawObject> ConvertCircleToArcs(CircleTool circleTool_0, bool bool_0, int int_0, double double_0)
	{
		if (circleTool_0 != null && !(circleTool_0.CircleParam.Radius <= 0.0) && int_0 != 0)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			CommonEnums.eArc3PDirection eArc3PDirection_ = ((!bool_0) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
			int num = 360 / int_0;
			if (num <= 0)
			{
				return null;
			}
			double num2 = double_0;
			double double_1 = num2 + (double)num;
			UnitPoint a = PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
			for (int i = 0; i < int_0; i++)
			{
				UnitPoint unitPoint = PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, ConversionHelper.DegressToRadians(double_1));
				ArcParameter arcParameter = new ArcParameter(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, a, unitPoint, CommonEnums.eArc3PDirection.kCCW);
				arcParameter.IsGenerated = circleTool_0.CircleParam.IsGenerated;
				arcParameter.Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.CircleParam.Bevel);
				arcParameter.IsLastCut = circleTool_0.CircleParam.IsLastCut;
				arcParameter.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
				ArcTool arc = ArcTool.GetArc(arcParameter);
				arc.BevelOperationMode = circleTool_0.BevelOperationMode;
				ShapeHelper.smethod_83(circleTool_0, arc);
				list.Add(arc);
				num2 += (double)num;
				double_1 = num2 + (double)num;
				a = unitPoint;
			}
			return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_);
		}
		return null;
	}

	public static List<IDrawObject> ConvertCircleToCurves(CircleTool circleTool_0, bool bool_0, int int_0)
	{
		if (circleTool_0 != null && !(circleTool_0.CircleParam.Radius <= 0.0) && int_0 != 0)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			CommonEnums.eArc3PDirection eArc3PDirection_ = ((!bool_0) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
			int num = 360 / int_0;
			if (num <= 0)
			{
				return null;
			}
			double num2 = 0.0;
			double num3 = num2 + (double)num;
			UnitPoint startPoint = PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
			for (int i = 0; i < int_0; i++)
			{
				UnitPoint unitPoint = PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, ConversionHelper.DegressToRadians(num3));
				CurveParameter curveParameter = new CurveParameter(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, startPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
				curveParameter.IsGenerated = circleTool_0.CircleParam.IsGenerated;
				curveParameter.Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.CircleParam.Bevel);
				curveParameter.IsLastCut = circleTool_0.CircleParam.IsLastCut;
				curveParameter.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
				CurveTool curve = CurveTool.GetCurve(curveParameter);
				curve.BevelOperationMode = circleTool_0.BevelOperationMode;
				ShapeHelper.smethod_83(circleTool_0, curve);
				list.Add(curve);
				num2 = (num2 + (double)num) % 360.0;
				num3 = (num3 + (double)num) % 360.0;
				startPoint = unitPoint;
			}
			return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_);
		}
		return null;
	}

	public static List<IDrawObject> ConvertCircleToCurves(CircleTool circleTool_0, bool bool_0, int int_0, double double_0)
	{
		if (circleTool_0 != null && !(circleTool_0.CircleParam.Radius <= 0.0) && int_0 != 0)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			CommonEnums.eArc3PDirection eArc3PDirection_ = ((!bool_0) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
			int num = 360 / int_0;
			if (num <= 0)
			{
				return null;
			}
			double num2 = double_0;
			double num3 = num2 + (double)num;
			UnitPoint startPoint = PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
			for (int i = 0; i < int_0; i++)
			{
				UnitPoint unitPoint = PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, ConversionHelper.DegressToRadians(num3));
				CurveParameter curveParameter = new CurveParameter(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, startPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
				curveParameter.IsGenerated = circleTool_0.CircleParam.IsGenerated;
				curveParameter.Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.CircleParam.Bevel);
				curveParameter.IsLastCut = circleTool_0.CircleParam.IsLastCut;
				curveParameter.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
				CurveTool curve = CurveTool.GetCurve(curveParameter);
				curve.BevelOperationMode = circleTool_0.BevelOperationMode;
				ShapeHelper.smethod_83(circleTool_0, curve);
				list.Add(curve);
				num2 = (num2 + (double)num) % 360.0;
				num3 = (num3 + (double)num) % 360.0;
				startPoint = unitPoint;
			}
			return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_);
		}
		return null;
	}

	public static UnitPoint[] GetPolylinePoints(CircleTool circleTool_0, int int_0) =>
		SampleCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, int_0);

	internal static bool smethod_0(List<CircleTool> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return false;
		}
		for (int i = 1; i < list_0.Count; i++)
		{
			CircleTool circleTool = list_0[i - 1];
			for (int j = i; j < list_0.Count; j++)
			{
				CircleTool circleTool2 = list_0[j];
				if (HasCircleCirlceIntersection(circleTool.CircleParam.CenterPoint.X, circleTool.CircleParam.CenterPoint.Y, circleTool2.CircleParam.CenterPoint.X, circleTool2.CircleParam.CenterPoint.Y, circleTool.CircleParam.Radius, circleTool2.CircleParam.Radius))
				{
					return true;
				}
			}
		}
		return false;
	}
}
