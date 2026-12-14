using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam;

public partial class HitUtil
{
	public enum IntersectionStatus
	{
		NonIntersecting,
		IsIntersecting,
		ShapeClosed
	}

	public static double Angle2D(double double_0, double double_1, double double_2, double double_3)
	{
		double num = Math.Atan2(double_1, double_0);
		double num2 = Math.Atan2(double_3, double_2);
		double num3;
		for (num3 = num2 - num; num3 > Math.PI; num3 -= Common.TWOPI)
		{
		}
		for (; num3 < -Math.PI; num3 += Common.TWOPI)
		{
		}
		return num3;
	}

	public static UnitPoint TangentPointOnCircle(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, bool bool_0)
	{
		double num = Math.Sqrt(Math.Pow(unitPoint_0.X - unitPoint_1.X, 2.0) + Math.Pow(unitPoint_0.Y - unitPoint_1.Y, 2.0));
		if (Math.Abs(num) < double_0)
		{
			return UnitPoint.Empty;
		}
		double num2 = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0);
		double num3 = Math.Asin(double_0 / num);
		double num4 = Math.Acos(double_0 / num);
		double double_1 = Math.PI / 2.0 + (num2 - num3);
		if (bool_0)
		{
			double_1 = num2 - num4;
		}
		return LineEndpointFloating(unitPoint_0, double_1, double_0, bool_0: false);
	}

	public static UnitPoint LineEndpointFloatingNoRoundOff(double double_0, double double_1, double double_2, double double_3)
	{
		double num = Math.Cos(double_2) * double_3;
		double num2 = Math.Sin(double_2) * double_3;
		return new UnitPoint(double_0 + num, double_1 + num2);
	}

	public static UnitPoint LineEndpoint(UnitPoint unitPoint_0, double double_0, double double_1)
	{
		return LineEndpoint(unitPoint_0.XWhole, unitPoint_0.YWhole, double_0, double_1);
	}

	public static UnitPoint LineEndpoint(UnitPoint unitPoint_0, double double_0, double double_1, bool bool_0)
	{
		return LineEndpoint(unitPoint_0.XWhole, unitPoint_0.YWhole, double_0, double_1, bool_0);
	}

	public static UnitPoint LineEndpoint(double double_0, double double_1, double double_2, double double_3)
	{
		return LineEndpoint(double_0, double_1, double_2, double_3, bool_0: true);
	}

	public static void LineEndpoint(ref double double_0, ref double double_1, double double_2, double double_3, bool bool_0, ref double double_4, ref double double_5)
	{
		if (bool_0)
		{
			double num = Math.Round(Math.Cos(double_2) * double_3);
			double num2 = Math.Round(Math.Sin(double_2) * double_3);
			double_4 = double_0 + num;
			double_5 = double_1 + num2;
		}
		else
		{
			double num3 = Math.Round(Math.Cos(double_2) * double_3, 6);
			double num4 = Math.Round(Math.Sin(double_2) * double_3, 6);
			double_4 = double_0 + num3;
			double_5 = double_1 + num4;
		}
	}

	public static UnitPoint LineEndpoint(double double_0, double double_1, double double_2, double double_3, bool bool_0)
	{
		double_2 %= Math.PI * 2.0;
		if (bool_0)
		{
			double num = Math.Round(Math.Cos(double_2) * double_3);
			double num2 = Math.Round(Math.Sin(double_2) * double_3);
			return new UnitPoint(double_0 + num, double_1 + num2);
		}
		double num3 = Math.Round(Math.Cos(double_2) * double_3, 6);
		double num4 = Math.Round(Math.Sin(double_2) * double_3, 6);
		return new UnitPoint(double_0 + num3, double_1 + num4);
	}

	public static bool IsPointOnBezierCurve(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, double double_0)
	{
		double x = unitPoint_0.X;
		double y = unitPoint_0.Y;
		double x2 = unitPoint_1.X;
		double y2 = unitPoint_1.Y;
		double x3 = unitPoint_2.X;
		double num = 0.0 - unitPoint_2.Y;
		double x4 = unitPoint_3.X;
		double y3 = unitPoint_3.Y;
		double num2 = 1.0;
		double num3 = 0.0;
		double num4 = 0.0;
		while (true)
		{
			if (num4 <= 30.0)
			{
				double double_1 = x * num2 * num2 * num2 + x2 * 3.0 * num2 * num2 * num3 + x3 * 3.0 * num2 * num3 * num3 + x4 * num3 * num3 * num3;
				double double_2 = y * num2 * num2 * num2 + y2 * 3.0 * num2 * num2 * num3 + num * 3.0 * num2 * num3 * num3 + y3 * num3 * num3 * num3;
				if (CircleHelper.PointInPoint(new UnitPoint(double_1, double_2), unitPoint_4, double_0))
				{
					break;
				}
				num2 -= 0.0333;
				num3 = 1.0 - num2;
				num4++;
				continue;
			}
			return false;
		}
		return true;
	}

	public static CommonEnums.eRotationDirection GetDirection(List<UnitPoint> list_0)
	{
		double num = 0.0;
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			double x = list_0[i].X;
			double y = list_0[i].Y;
			int index = (i + 1) % count;
			double x2 = list_0[index].X;
			double y2 = list_0[index].Y;
			num += x * y2 - y * x2;
		}
		if (!(num < 0.0))
		{
			return CommonEnums.eRotationDirection.CCW;
		}
		return CommonEnums.eRotationDirection.CW;
	}

	public static bool IsSelfIntersect(List<IDrawObject> list_0, List<PointOfShape> list_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in list_0)
		{
			if (item.ObjectType == CommonEnums.eShape.Arc)
			{
				list.Add(item);
				continue;
			}
			UnitPoint[] polylinePoints = item.GetPolylinePoints(isAllPoints: false);
			for (int i = 1; i < polylinePoints.Length; i++)
			{
				list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(polylinePoints[i - 1], polylinePoints[i])));
			}
		}
		int num = list.Count - 1;
		for (int j = 0; j < num; j++)
		{
			switch (list[j].ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				for (int l = j + 1; l < list.Count; l++)
				{
					switch (IsIntersectsWithLine((LineTool)list[j], list[l]))
					{
					case IntersectionStatus.ShapeClosed:
						if (list_0.Count > 2)
						{
							return true;
						}
						break;
					case IntersectionStatus.IsIntersecting:
						return true;
					}
				}
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				for (int k = j + 1; k < list.Count; k++)
				{
					switch (IsIntersectsWithArc((ArcTool)list[j], list[k]))
					{
					case IntersectionStatus.ShapeClosed:
						if (list_0.Count > 2)
						{
							return true;
						}
						break;
					case IntersectionStatus.IsIntersecting:
						return true;
					}
				}
				break;
			}
			}
		}
		return false;
	}

	public static bool IsShapeSelfIntersects(List<IDrawObject> list_0, double double_0, ref List<IDrawObject> list_1)
	{
		list_1 = new List<IDrawObject>();
		for (int i = 1; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i - 1];
			for (int j = i; j < list_0.Count; j++)
			{
				IDrawObject drawObject2 = list_0[j];
				if (drawObject.ObjectType == CommonEnums.eShape.Line)
				{
					if (drawObject2.ObjectType == CommonEnums.eShape.Arc && !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetion((LineParameter)drawObject.ShapeParam, ((ArcParameter)drawObject2.ShapeParam).GetCurveParameter(), double_0))
					{
						list_1.Add(drawObject);
						list_1.Add(drawObject2);
						return true;
					}
					if (drawObject2.ObjectType == CommonEnums.eShape.Line && !ShapeIntersectionHelperExtended.IsValidLineLineIntersection((LineParameter)drawObject.ShapeParam, (LineParameter)drawObject2.ShapeParam, double_0))
					{
						list_1.Add(drawObject);
						list_1.Add(drawObject2);
						return true;
					}
				}
				if (drawObject.ObjectType == CommonEnums.eShape.Arc)
				{
					if (drawObject2.ObjectType == CommonEnums.eShape.Arc && !ShapeIntersectionHelperExtended.IsValidCurveCurveIntersection(((ArcParameter)drawObject.ShapeParam).GetCurveParameter(), ((ArcParameter)drawObject2.ShapeParam).GetCurveParameter(), double_0))
					{
						list_1.Add(drawObject);
						list_1.Add(drawObject2);
						return true;
					}
					if (drawObject2.ObjectType == CommonEnums.eShape.Line && !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetion((LineParameter)drawObject2.ShapeParam, ((ArcParameter)drawObject.ShapeParam).GetCurveParameter(), double_0))
					{
						list_1.Add(drawObject);
						list_1.Add(drawObject2);
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool IsShapeSelfIntersectsForAll(List<IDrawObject> list_0, double double_0, ref List<IDrawObject> list_1)
	{
		for (int i = 1; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i - 1];
			for (int j = i; j < list_0.Count; j++)
			{
				IDrawObject drawObject2 = list_0[j];
				if (drawObject.ObjectType == CommonEnums.eShape.Line)
				{
					if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
					{
						if (!ShapeIntersectionHelperExtended.IsValidLineCurveIntersetion((LineParameter)drawObject.ShapeParam, ((ArcParameter)drawObject2.ShapeParam).GetCurveParameter(), double_0))
						{
							if (!list_1.Contains(drawObject2))
							{
								list_1.Add(drawObject2);
							}
							if (!list_1.Contains(drawObject))
							{
								list_1.Add(drawObject);
							}
						}
					}
					else if (drawObject2.ObjectType == CommonEnums.eShape.Line && !ShapeIntersectionHelperExtended.IsValidLineLineIntersection((LineParameter)drawObject.ShapeParam, (LineParameter)drawObject2.ShapeParam, double_0))
					{
						if (!list_1.Contains(drawObject2))
						{
							list_1.Add(drawObject2);
						}
						if (!list_1.Contains(drawObject))
						{
							list_1.Add(drawObject);
						}
					}
				}
				else
				{
					if (drawObject.ObjectType != CommonEnums.eShape.Arc)
					{
						continue;
					}
					if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
					{
						if (!ShapeIntersectionHelperExtended.IsValidCurveCurveIntersection(((ArcParameter)drawObject.ShapeParam).GetCurveParameter(), ((ArcParameter)drawObject2.ShapeParam).GetCurveParameter(), double_0))
						{
							if (!list_1.Contains(drawObject2))
							{
								list_1.Add(drawObject2);
							}
							if (!list_1.Contains(drawObject))
							{
								list_1.Add(drawObject);
							}
						}
					}
					else if (drawObject2.ObjectType == CommonEnums.eShape.Line && !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetion((LineParameter)drawObject2.ShapeParam, ((ArcParameter)drawObject.ShapeParam).GetCurveParameter(), double_0))
					{
						if (!list_1.Contains(drawObject2))
						{
							list_1.Add(drawObject2);
						}
						if (!list_1.Contains(drawObject))
						{
							list_1.Add(drawObject);
						}
					}
				}
			}
		}
		return list_1.Count > 0;
	}

	public static bool IsShapeSelfIntersectsExtended(List<IShapeParameter> list_0, ref List<IShapeParameter> list_1, double double_0)
	{
		for (int i = 1; i < list_0.Count; i++)
		{
			IShapeParameter shapeParameter = list_0[i - 1];
			for (int j = i; j < list_0.Count; j++)
			{
				IShapeParameter shapeParameter2 = list_0[j];
				if (shapeParameter is LightLineParameter)
				{
					if (shapeParameter2 is LightCurveParameter && !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetionExtended((LightLineParameter)shapeParameter, (LightCurveParameter)shapeParameter2, double_0))
					{
						list_1.Add(shapeParameter);
						list_1.Add(shapeParameter2);
						return true;
					}
					if (shapeParameter2 is LightLineParameter && !ShapeIntersectionHelperExtended.IsValidLineLineIntersectionExtended((LightLineParameter)shapeParameter, (LightLineParameter)shapeParameter2, double_0))
					{
						list_1.Add(shapeParameter);
						list_1.Add(shapeParameter2);
						return true;
					}
				}
				if (shapeParameter is LightCurveParameter)
				{
					if (shapeParameter2 is LightCurveParameter && !ShapeIntersectionHelperExtended.IsValidCurveCurveIntersectionExtended((LightCurveParameter)shapeParameter, (LightCurveParameter)shapeParameter2, double_0))
					{
						list_1.Add(shapeParameter);
						list_1.Add(shapeParameter2);
						return true;
					}
					if (shapeParameter2 is LightLineParameter && !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetionExtended((LightLineParameter)shapeParameter2, (LightCurveParameter)shapeParameter, double_0))
					{
						list_1.Add(shapeParameter);
						list_1.Add(shapeParameter2);
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool IsShapeSelfIntersectsForAllExtended(List<IShapeParameter> list_0, ref List<IShapeParameter> list_1, double double_0)
	{
		for (int i = 1; i < list_0.Count; i++)
		{
			IShapeParameter shapeParameter = list_0[i - 1];
			for (int j = i; j < list_0.Count; j++)
			{
				IShapeParameter shapeParameter2 = list_0[j];
				if (shapeParameter is LightLineParameter)
				{
					if (shapeParameter2 is LightCurveParameter)
					{
						if (!ShapeIntersectionHelperExtended.IsValidLineCurveIntersetionExtended((LightLineParameter)shapeParameter, (LightCurveParameter)shapeParameter2, double_0))
						{
							if (!list_1.Contains(shapeParameter2))
							{
								list_1.Add(shapeParameter2);
							}
							if (!list_1.Contains(shapeParameter))
							{
								list_1.Add(shapeParameter);
							}
						}
					}
					else if (shapeParameter2 is LightLineParameter && !ShapeIntersectionHelperExtended.IsValidLineLineIntersectionExtended((LightLineParameter)shapeParameter, (LightLineParameter)shapeParameter2, double_0))
					{
						if (!list_1.Contains(shapeParameter2))
						{
							list_1.Add(shapeParameter2);
						}
						if (!list_1.Contains(shapeParameter))
						{
							list_1.Add(shapeParameter);
						}
					}
				}
				else
				{
					if (!(shapeParameter is LightCurveParameter))
					{
						continue;
					}
					if (shapeParameter2 is LightCurveParameter)
					{
						if (!ShapeIntersectionHelperExtended.IsValidCurveCurveIntersectionExtended((LightCurveParameter)shapeParameter, (LightCurveParameter)shapeParameter2, double_0))
						{
							if (!list_1.Contains(shapeParameter2))
							{
								list_1.Add(shapeParameter2);
							}
							if (!list_1.Contains(shapeParameter))
							{
								list_1.Add(shapeParameter);
							}
						}
					}
					else if (shapeParameter2 is LightLineParameter && !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetionExtended((LightLineParameter)shapeParameter2, (LightCurveParameter)shapeParameter, double_0))
					{
						if (!list_1.Contains(shapeParameter2))
						{
							list_1.Add(shapeParameter2);
						}
						if (!list_1.Contains(shapeParameter))
						{
							list_1.Add(shapeParameter);
						}
					}
				}
			}
		}
		return list_1.Count > 0;
	}

	public static IntersectionStatus IsIntersectsWithArc(ArcTool arcTool_0, IDrawObject idrawObject_0)
	{
		UnitPoint iP = UnitPoint.Null;
		UnitPoint iP2 = UnitPoint.Null;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
		{
			ArcParameter arcParameter = (ArcParameter)idrawObject_0.ShapeParam;
			switch (IntersectionHelper.ArcArcIntersection(arcTool_0.ArcParam, arcParameter, ref iP, ref iP2))
			{
			case 0:
				return IntersectionStatus.NonIntersecting;
			case 1:
				if ((!arcTool_0.ArcParam.StartPoint.IsEqual(iP) && !arcTool_0.ArcParam.StartPoint.IsConnected(iP, 0.5) && !arcTool_0.ArcParam.EndPoint.IsEqual(iP) && !arcTool_0.ArcParam.EndPoint.IsConnected(iP, 0.5)) || (!arcParameter.StartPoint.IsEqual(iP) && !arcParameter.StartPoint.IsConnected(iP, 0.5) && !arcParameter.EndPoint.IsEqual(iP) && !arcParameter.EndPoint.IsConnected(iP, 0.5)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.NonIntersecting;
			default:
				if ((!arcTool_0.ArcParam.StartPoint.IsEqual(iP) && !arcTool_0.ArcParam.StartPoint.IsConnected(iP, 0.5) && !arcTool_0.ArcParam.EndPoint.IsEqual(iP) && !arcTool_0.ArcParam.EndPoint.IsConnected(iP, 0.5)) || (!arcParameter.StartPoint.IsEqual(iP) && !arcParameter.StartPoint.IsConnected(iP, 0.5) && !arcParameter.EndPoint.IsEqual(iP) && !arcParameter.EndPoint.IsConnected(iP, 0.5)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				if ((!arcTool_0.ArcParam.StartPoint.IsEqual(iP2) && !arcTool_0.ArcParam.StartPoint.IsConnected(iP2, 0.5) && !arcTool_0.ArcParam.EndPoint.IsEqual(iP2) && !arcTool_0.ArcParam.EndPoint.IsConnected(iP2, 0.5)) || (!arcParameter.StartPoint.IsEqual(iP2) && !arcParameter.StartPoint.IsConnected(iP2, 0.5) && !arcParameter.EndPoint.IsEqual(iP2) && !arcParameter.EndPoint.IsConnected(iP2, 0.5)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.ShapeClosed;
			}
		}
		LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
		switch (IntersectionHelper.ArcLineIntersection(arcTool_0.ArcParam, lineParameter, ref iP, ref iP2))
		{
		case 0:
			return IntersectionStatus.NonIntersecting;
		case 1:
			if ((!arcTool_0.ArcParam.StartPoint.IsEqual(iP) && !arcTool_0.ArcParam.StartPoint.IsConnected(iP, 0.5) && !arcTool_0.ArcParam.EndPoint.IsEqual(iP) && !arcTool_0.ArcParam.EndPoint.IsConnected(iP, 0.5)) || (!lineParameter.StartPoint.IsEqual(iP) && !lineParameter.StartPoint.IsConnected(iP, 0.5) && !lineParameter.EndPoint.IsEqual(iP) && !lineParameter.EndPoint.IsConnected(iP, 0.5)))
			{
				return IntersectionStatus.IsIntersecting;
			}
			return IntersectionStatus.NonIntersecting;
		default:
			if ((!arcTool_0.ArcParam.StartPoint.IsEqual(iP) && !arcTool_0.ArcParam.StartPoint.IsConnected(iP, 0.5) && !arcTool_0.ArcParam.EndPoint.IsEqual(iP) && !arcTool_0.ArcParam.EndPoint.IsConnected(iP, 0.5)) || (!lineParameter.StartPoint.IsEqual(iP) && !lineParameter.StartPoint.IsConnected(iP, 0.5) && !lineParameter.EndPoint.IsEqual(iP) && !lineParameter.EndPoint.IsConnected(iP, 0.5)))
			{
				return IntersectionStatus.IsIntersecting;
			}
			if ((!arcTool_0.ArcParam.StartPoint.IsEqual(iP2) && !arcTool_0.ArcParam.StartPoint.IsConnected(iP2, 0.5) && !arcTool_0.ArcParam.EndPoint.IsEqual(iP2) && !arcTool_0.ArcParam.EndPoint.IsConnected(iP2, 0.5)) || (!lineParameter.StartPoint.IsEqual(iP2) && !lineParameter.StartPoint.IsConnected(iP2, 0.5) && !lineParameter.EndPoint.IsEqual(iP2) && !lineParameter.EndPoint.IsConnected(iP2, 0.5)))
			{
				return IntersectionStatus.IsIntersecting;
			}
			return IntersectionStatus.ShapeClosed;
		}
	}

	public static IntersectionStatus IsIntersectsWithLine(LineTool lineTool_0, IDrawObject idrawObject_0)
	{
		UnitPoint unitPoint_ = UnitPoint.Null;
		UnitPoint unitPoint_2 = UnitPoint.Null;
		return smethod_0(IsIntersectsWithLine(lineTool_0, idrawObject_0, ref unitPoint_, ref unitPoint_2, 0.0001));
	}

	public static ResolveIntersectionStatus IsIntersectsWithLine(LineTool lineTool_0, IDrawObject idrawObject_0, ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1)
	{
		return IsIntersectsWithLine(lineTool_0, idrawObject_0, ref unitPoint_0, ref unitPoint_1, 0.5);
	}

	public static ResolveIntersectionStatus IsIntersectsWithLine(LineTool lineTool_0, IDrawObject idrawObject_0, ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1, double double_0)
	{
		int num = 0;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
		{
			ArcParameter arcParameter = (ArcParameter)idrawObject_0.ShapeParam;
			switch (IntersectionHelper.ArcLineIntersection(arcParameter, lineTool_0.LineParam, ref unitPoint_0, ref unitPoint_1))
			{
			case 0:
				return ResolveIntersectionStatus.NonIntersecting;
			case 1:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.StartPoint.IsConnected(unitPoint_0, double_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!arcParameter.StartPoint.IsEqual(unitPoint_0) && !arcParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !arcParameter.EndPoint.IsEqual(unitPoint_0) && !arcParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
				{
					return ResolveIntersectionStatus.IsIntersecting;
				}
				return ResolveIntersectionStatus.NonIntersecting;
			default:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.StartPoint.IsConnected(unitPoint_0, double_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!arcParameter.StartPoint.IsEqual(unitPoint_0) && !arcParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !arcParameter.EndPoint.IsEqual(unitPoint_0) && !arcParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
				{
					return ResolveIntersectionStatus.IsIntersecting;
				}
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_1) && !lineTool_0.LineParam.StartPoint.IsConnected(unitPoint_1, double_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_1) && !lineTool_0.LineParam.EndPoint.IsConnected(unitPoint_1, double_0)) || (!arcParameter.StartPoint.IsEqual(unitPoint_1) && !arcParameter.StartPoint.IsConnected(unitPoint_1, double_0) && !arcParameter.EndPoint.IsEqual(unitPoint_1) && !arcParameter.EndPoint.IsConnected(unitPoint_1, double_0)))
				{
					return ResolveIntersectionStatus.IsIntersecting;
				}
				return ResolveIntersectionStatus.ShapeClosed;
			}
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
			ResolveIntersectionStatus resolveIntersectionStatus = LineHelper.LinesIntersect(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineParameter.StartPoint, lineParameter.EndPoint, ref unitPoint_0, bool_0: true, bool_1: false, bool_2: false);
			switch (resolveIntersectionStatus)
			{
			case ResolveIntersectionStatus.IsIntersecting:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.StartPoint.IsConnected(unitPoint_0, double_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!lineParameter.StartPoint.IsEqual(unitPoint_0) && !lineParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !lineParameter.EndPoint.IsEqual(unitPoint_0) && !lineParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
				{
					return ResolveIntersectionStatus.IsIntersecting;
				}
				return ResolveIntersectionStatus.NonIntersecting;
			case ResolveIntersectionStatus.Parallel:
				resolveIntersectionStatus = LineHelper.GetParallelLinesIntersectionType(lineTool_0.LineParam, lineParameter, 0.0, double_0, ref unitPoint_0);
				break;
			}
			return resolveIntersectionStatus;
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
			switch (IntersectionHelper.CurveLineIntersection(curveParameter, lineTool_0.LineParam, double_0, ref unitPoint_0, ref unitPoint_1))
			{
			case 0:
				return ResolveIntersectionStatus.NonIntersecting;
			case 1:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.StartPoint.IsConnected(unitPoint_0, double_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_0) && !curveParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !curveParameter.EndPoint.IsEqual(unitPoint_0) && !curveParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
				{
					return ResolveIntersectionStatus.IsIntersecting;
				}
				return ResolveIntersectionStatus.NonIntersecting;
			default:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.StartPoint.IsConnected(unitPoint_0, double_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_0) && !curveParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !curveParameter.EndPoint.IsEqual(unitPoint_0) && !curveParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
				{
					return ResolveIntersectionStatus.IsIntersecting;
				}
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_1) && !lineTool_0.LineParam.StartPoint.IsConnected(unitPoint_1, double_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_1) && !lineTool_0.LineParam.EndPoint.IsConnected(unitPoint_1, double_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_1) && !curveParameter.StartPoint.IsConnected(unitPoint_1, double_0) && !curveParameter.EndPoint.IsEqual(unitPoint_1) && !curveParameter.EndPoint.IsConnected(unitPoint_1, double_0)))
				{
					unitPoint_0 = unitPoint_1;
					return ResolveIntersectionStatus.IsIntersecting;
				}
				return ResolveIntersectionStatus.ShapeClosed;
			}
		}
		return ResolveIntersectionStatus.NonIntersecting;
	}

	public static ResolveIntersectionStatus IsIntersectsWithCurve(CurveTool curveTool_0, IDrawObject idrawObject_0, ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1)
	{
		return IsIntersectsWithCurve(curveTool_0, idrawObject_0, ref unitPoint_0, ref unitPoint_1, 0.5);
	}

	public static ResolveIntersectionStatus IsIntersectsWithCurve(CurveTool curveTool_0, IDrawObject idrawObject_0, ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1, double double_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
			switch (IntersectionHelper.CurveCurveIntersection(curveTool_0.CurveParam, curveParameter, double_0, ref unitPoint_0, ref unitPoint_1))
			{
			case 0:
				return ResolveIntersectionStatus.NonIntersecting;
			case 1:
				if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.StartPoint.IsConnected(unitPoint_0, double_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_0) && !curveParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !curveParameter.EndPoint.IsEqual(unitPoint_0) && !curveParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
				{
					return ResolveIntersectionStatus.IsIntersecting;
				}
				return ResolveIntersectionStatus.NonIntersecting;
			default:
				if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.StartPoint.IsConnected(unitPoint_0, double_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_0) && !curveParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !curveParameter.EndPoint.IsEqual(unitPoint_0) && !curveParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
				{
					return ResolveIntersectionStatus.IsIntersecting;
				}
				if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_1) && !curveTool_0.CurveParam.StartPoint.IsConnected(unitPoint_1, double_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_1) && !curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_1, double_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_1) && !curveParameter.StartPoint.IsConnected(unitPoint_1, double_0) && !curveParameter.EndPoint.IsEqual(unitPoint_1) && !curveParameter.EndPoint.IsConnected(unitPoint_1, double_0)))
				{
					unitPoint_0 = unitPoint_1;
					return ResolveIntersectionStatus.IsIntersecting;
				}
				return ResolveIntersectionStatus.ShapeClosed;
			}
		}
		LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
		switch (IntersectionHelper.CurveLineIntersection(curveTool_0.CurveParam, lineParameter, double_0, ref unitPoint_0, ref unitPoint_1))
		{
		case 0:
			return ResolveIntersectionStatus.NonIntersecting;
		case 1:
			if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.StartPoint.IsConnected(unitPoint_0, double_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!lineParameter.StartPoint.IsEqual(unitPoint_0) && !lineParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !lineParameter.EndPoint.IsEqual(unitPoint_0) && !lineParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
			{
				return ResolveIntersectionStatus.IsIntersecting;
			}
			return ResolveIntersectionStatus.NonIntersecting;
		default:
			if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.StartPoint.IsConnected(unitPoint_0, double_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_0, double_0)) || (!lineParameter.StartPoint.IsEqual(unitPoint_0) && !lineParameter.StartPoint.IsConnected(unitPoint_0, double_0) && !lineParameter.EndPoint.IsEqual(unitPoint_0) && !lineParameter.EndPoint.IsConnected(unitPoint_0, double_0)))
			{
				return ResolveIntersectionStatus.IsIntersecting;
			}
			if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_1) && !curveTool_0.CurveParam.StartPoint.IsConnected(unitPoint_1, double_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_1) && !curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_1, double_0)) || (!lineParameter.StartPoint.IsEqual(unitPoint_1) && !lineParameter.StartPoint.IsConnected(unitPoint_1, double_0) && !lineParameter.EndPoint.IsEqual(unitPoint_1) && !lineParameter.EndPoint.IsConnected(unitPoint_1, double_0)))
			{
				return ResolveIntersectionStatus.IsIntersecting;
			}
			return ResolveIntersectionStatus.ShapeClosed;
		}
	}

	public static IntersectionStatus CheckLineIntersection(LineTool lineTool_0, IDrawObject idrawObject_0, double double_0, ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
		{
			ArcParameter arcParameter = (ArcParameter)idrawObject_0.ShapeParam;
			switch (IntersectionHelper.ArcLineIntersection(arcParameter, lineTool_0.LineParam, ref unitPoint_0, ref unitPoint_1))
			{
			case 0:
				return IntersectionStatus.NonIntersecting;
			case 1:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0)) || (!arcParameter.StartPoint.IsEqual(unitPoint_0) && !arcParameter.EndPoint.IsEqual(unitPoint_0)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.NonIntersecting;
			default:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0)) || (!arcParameter.StartPoint.IsEqual(unitPoint_0) && !arcParameter.EndPoint.IsEqual(unitPoint_0)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_1) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_1)) || (!arcParameter.StartPoint.IsEqual(unitPoint_1) && !arcParameter.EndPoint.IsEqual(unitPoint_1)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.ShapeClosed;
			}
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
			double double_1 = 0.0;
			double double_2 = 0.0;
			if (LineHelper.LinesIntersect(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineParameter.StartPoint, lineParameter.EndPoint, ref double_1, ref double_2, bool_0: true, bool_1: false, bool_2: false))
			{
				unitPoint_0.X = double_1;
				unitPoint_0.Y = double_2;
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0)) || (!lineParameter.StartPoint.IsEqual(unitPoint_0) && !lineParameter.EndPoint.IsEqual(unitPoint_0)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.NonIntersecting;
			}
			return IntersectionStatus.NonIntersecting;
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
			switch (IntersectionHelper.CurveLineIntersection(curveParameter, lineTool_0.LineParam, double_0, ref unitPoint_0, ref unitPoint_1))
			{
			case 0:
				return IntersectionStatus.NonIntersecting;
			case 1:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_0) && !curveParameter.EndPoint.IsEqual(unitPoint_0)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.NonIntersecting;
			default:
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_0) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_0) && !curveParameter.EndPoint.IsEqual(unitPoint_0)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				if ((!lineTool_0.LineParam.StartPoint.IsEqual(unitPoint_1) && !lineTool_0.LineParam.EndPoint.IsEqual(unitPoint_1)) || (!curveParameter.StartPoint.IsEqual(unitPoint_1) && !curveParameter.EndPoint.IsEqual(unitPoint_1)))
				{
					unitPoint_0 = unitPoint_1;
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.ShapeClosed;
			}
		}
		return IntersectionStatus.NonIntersecting;
	}

	public static IntersectionStatus CheckCurveIntersection(CurveTool curveTool_0, IDrawObject idrawObject_0, double double_0, ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
			switch (IntersectionHelper.CurveCurveIntersection(curveTool_0.CurveParam, curveParameter, double_0, ref unitPoint_0, ref unitPoint_1))
			{
			case 0:
				return IntersectionStatus.NonIntersecting;
			case 1:
				if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_0) && !curveParameter.EndPoint.IsEqual(unitPoint_0)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.NonIntersecting;
			default:
				if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_0)) || (!curveParameter.StartPoint.IsEqual(unitPoint_0) && !curveParameter.EndPoint.IsEqual(unitPoint_0)))
				{
					return IntersectionStatus.IsIntersecting;
				}
				if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_1) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_1)) || (!curveParameter.StartPoint.IsEqual(unitPoint_1) && !curveParameter.EndPoint.IsEqual(unitPoint_1)))
				{
					unitPoint_0 = unitPoint_1;
					return IntersectionStatus.IsIntersecting;
				}
				return IntersectionStatus.ShapeClosed;
			}
		}
		LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
		switch (IntersectionHelper.CurveLineIntersection(curveTool_0.CurveParam, lineParameter, double_0, ref unitPoint_0, ref unitPoint_1))
		{
		case 0:
			return IntersectionStatus.NonIntersecting;
		case 1:
			if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_0)) || (!lineParameter.StartPoint.IsEqual(unitPoint_0) && !lineParameter.EndPoint.IsEqual(unitPoint_0)))
			{
				return IntersectionStatus.IsIntersecting;
			}
			return IntersectionStatus.NonIntersecting;
		default:
			if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_0) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_0)) || (!lineParameter.StartPoint.IsEqual(unitPoint_0) && !lineParameter.EndPoint.IsEqual(unitPoint_0)))
			{
				return IntersectionStatus.IsIntersecting;
			}
			if ((!curveTool_0.CurveParam.StartPoint.IsEqual(unitPoint_1) && !curveTool_0.CurveParam.EndPoint.IsEqual(unitPoint_1)) || (!lineParameter.StartPoint.IsEqual(unitPoint_1) && !lineParameter.EndPoint.IsEqual(unitPoint_1)))
			{
				return IntersectionStatus.IsIntersecting;
			}
			return IntersectionStatus.ShapeClosed;
		}
	}

	private static IntersectionStatus smethod_0(ResolveIntersectionStatus resolveIntersectionStatus_0)
	{
		IntersectionStatus result = IntersectionStatus.NonIntersecting;
		switch (resolveIntersectionStatus_0)
		{
		case ResolveIntersectionStatus.IsIntersecting:
			result = IntersectionStatus.IsIntersecting;
			break;
		case ResolveIntersectionStatus.Parallel:
			result = IntersectionStatus.NonIntersecting;
			break;
		case ResolveIntersectionStatus.Shape1InsideShape2:
		case ResolveIntersectionStatus.Shape2InsideShape1:
			result = IntersectionStatus.NonIntersecting;
			break;
		case ResolveIntersectionStatus.ShapeClosed:
			result = IntersectionStatus.ShapeClosed;
			break;
		}
		return result;
	}
}
