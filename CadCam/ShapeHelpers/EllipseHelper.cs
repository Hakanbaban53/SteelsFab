using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class EllipseHelper
{
	[CompilerGenerated]
	private sealed class Class2131
	{
		public EllipseTool ellipseTool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.ShapeParam.IsGenerated = ellipseTool_0.ShapeParam.IsGenerated;
			idrawObject_0.OperationMode = ellipseTool_0.OperationMode;
			idrawObject_0.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ellipseTool_0.ShapeParam.Bevel);
			idrawObject_0.ShapeParam.IsLastCut = ellipseTool_0.ShapeParam.IsLastCut;
			idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo = ellipseTool_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
		}
	}

	[CompilerGenerated]
	private sealed class Class2132
	{
		public EllipseTool ellipse;

		public UnitPoint method_0(UnitPoint unitPoint_0)
		{
			return PointHelper.GetRotatedPoint(unitPoint_0, ellipse.EllipseParam.CenterPoint, ellipse.EllipseParam.Angle);
		}
	}

	public static double HalfLineWidth = 0.5;

	[CompilerGenerated]
	private static Predicate<UnitPoint> predicate_0;

	[CompilerGenerated]
	private static Predicate<UnitPoint> predicate_1;

	public static List<LineTool> ConvertEllipseToLines(EllipseTool ellipseTool_0)
	{
		List<UnitPoint> list = ellipseTool_0.GetPolylinePoints(isAllPoints: false).ToList();
		List<LineTool> list2 = new List<LineTool>();
		for (int i = 0; i < list.Count - 1; i++)
		{
			LineParameter shapeParam = new LineParameter(list[i], list[i + 1]);
			LineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam) as LineTool;
			list2.Add(item);
		}
		return list2;
	}

	public static List<IDrawObject> ConvertEllipseToPolyLines(EllipseTool ellipseTool_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		UnitPoint[] polylinePoints = ellipseTool_0.GetPolylinePoints(isAllPoints: true);
		if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
		{
			List<UnitPoint> list2 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
			list2.Add(polylinePoints[0]);
			polylinePoints = list2.ToArray();
		}
		else
		{
			polylinePoints = polylinePoints.Distinct().ToArray();
		}
		List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints);
		lines.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.ShapeParam.IsGenerated = ellipseTool_0.ShapeParam.IsGenerated;
			idrawObject_0.OperationMode = ellipseTool_0.OperationMode;
			idrawObject_0.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ellipseTool_0.ShapeParam.Bevel);
			idrawObject_0.ShapeParam.IsLastCut = ellipseTool_0.ShapeParam.IsLastCut;
			idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo = ellipseTool_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
		});
		list.AddRange(lines);
		return list;
	}

	public static IDrawObject GetEllipsePolyLineAtAngle(List<IDrawObject> list_0, double double_0, UnitPoint unitPoint_0, double double_1)
	{
		UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(double_1), double_0, bool_0: false);
		LineTool line = LineTool.GetLine(new LineParameter(unitPoint_0, p));
		int num = 0;
		while (true)
		{
			if (num < list_0.Count)
			{
				CollisionStatus collisionStatus = IntersectionHelper.LineLineIntersection(line.LineParam, (list_0[num] as LineTool).LineParam, CommonConstants.IntersectionTestTolerance);
				if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return list_0[num];
	}

	public static IDrawObject UpdateEllipseToLines(CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, ICanvas icanvas_0, UnitPoint unitPoint_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Ellipse)
		{
			return null;
		}
		List<IDrawObject> list = ConvertEllipseToLines(idrawObject_0 as EllipseTool).Cast<IDrawObject>().ToList();
		camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects = list;
		foreach (IDrawObject item in list)
		{
			if (item.PointInObject(icanvas_0, unitPoint_0))
			{
				return item;
			}
		}
		return null;
	}

	public static UnitPoint GetPointOnEllipseUsingLinearEqn(EllipseParameter ellipseParam, double angleR)
	{
		double xRadius = ellipseParam.XRadius;
		double yRadius = ellipseParam.YRadius;
		double num = angleR * (180.0 / Math.PI);
		double num2 = num;
		if (num2 < 0.0)
		{
			num2 += 360.0;
		}
		int num3 = ((!(num2 > 90.0) || num2 > 270.0) ? 1 : (-1));
		double num4 = xRadius * xRadius;
		double num5 = yRadius * yRadius;
		double num6 = Math.Tan(angleR);
		double num7 = num6 * num6;
		double num8 = (double)num3 * xRadius * yRadius / Math.Sqrt(num5 + num4 * num7);
		double num9 = num6 * num8;
		double num10 = ConversionHelper.DegressToRadians(ellipseParam.Angle).RoundToThreePrecision();
		double num11 = num8 * Math.Cos(num10) - num9 * Math.Sin(num10);
		double num12 = num9 * Math.Cos(num10) + num8 * Math.Sin(num10);
		double double_ = ellipseParam.CenterPoint.XWhole + num11;
		double double_2 = ellipseParam.CenterPoint.YWhole + num12;
		return new UnitPoint(double_, double_2);
	}

	public static UnitPoint GetPointOnEllipse(EllipseTool ellipseTool_0, double double_0)
	{
		double angleR = ConversionHelper.DegressToRadians(double_0 % 360.0);
		return GetPointOnEllipseUsingLinearEqn(ellipseTool_0.EllipseParam, angleR);
	}

	public static double GetAngleOnEllipse(EllipseParameter ellipseParam, UnitPoint mousePoint)
	{
		double num = LineHelper.LineAngle(ellipseParam.CenterPoint, mousePoint);
		return (360.0 + num - ellipseParam.Angle) % 360.0;
	}

	public static List<UnitPoint> GetIntersectionPoint(EllipseTool ellipseTool_0, IDrawObject idrawObject_0, bool bool_0, bool bool_1)
	{
		IDrawObject drawObject = smethod_1(idrawObject_0);
		List<LineTool> list = PolyLineTool.GetLines(drawObject.GetPolylinePoints(isAllPoints: false)).Cast<LineTool>().ToList();
		List<UnitPoint> list2 = new List<UnitPoint>();
		bool isCloseShape = drawObject.IsCloseShape;
		for (int i = 0; i < list.Count; i++)
		{
			LineTool lineTool = list[i];
			if (list.Count > 1 && i != 0)
			{
				_ = list.Count;
			}
			List<UnitPoint> list3 = smethod_0(ellipseTool_0, lineTool.LineParam, bool_0, isCloseShape);
			if (list3.Count != 0)
			{
				list2.AddRange(list3);
			}
		}
		if (bool_1)
		{
			double intersectionTestTolerance = CommonConstants.IntersectionTestTolerance;
			for (int j = 0; j < list2.Count; j++)
			{
				bool flag = true;
				bool flag2 = false;
				switch (idrawObject_0.ObjectType)
				{
				case CommonEnums.eShape.Curve:
					flag = ArcHelper.IsPointOnCurve(idrawObject_0.ShapeParam as CurveParameter, list2[j]);
					break;
				case CommonEnums.eShape.Arc2:
				case CommonEnums.eShape.Arc3:
				{
					Arc3Tool arc3Tool = idrawObject_0 as Arc3Tool;
					flag = ArcHelper.IsPointOnArc(arc3Tool.Arc3Param.GetArcParameter(), list2[j]);
					break;
				}
				case CommonEnums.eShape.Line:
					flag = LineHelper.IsFloatingPointInLine(idrawObject_0.ShapeParam as LineParameter, list2[j], intersectionTestTolerance);
					break;
				case CommonEnums.eShape.Arc:
					flag = ArcHelper.IsPointOnArc(idrawObject_0.ShapeParam as ArcParameter, list2[j]);
					break;
				default:
					flag2 = true;
					break;
				case CommonEnums.eShape.Ellipse:
					flag = IsPointOnEllipse(idrawObject_0.ShapeParam as EllipseParameter, list2[j]);
					break;
				}
				if (flag2)
				{
					break;
				}
				if (!flag)
				{
					list2.RemoveAt(j);
					j--;
				}
			}
		}
		return list2;
	}

	public static bool IsPointOnEllipse(EllipseParameter ellipseParam, UnitPoint point, double tolerance = 0.5)
	{
		double num = LineHelper.LineAngle(ellipseParam.CenterPoint, point);
		double num2 = num - ellipseParam.Angle;
		double angleR = num2 * (Math.PI / 180.0);
		UnitPoint pointOnEllipse = GetPointOnEllipse(ellipseParam, angleR);
		if (ellipseParam.IsFullEllipse)
		{
			return PointHelper.Distance(pointOnEllipse, point).LessOrEqualsInPrecision4(tolerance);
		}
		if (!IsAngleOnEllipse(ellipseParam, num2))
		{
			return false;
		}
		return PointHelper.Distance(pointOnEllipse, point).LessOrEqualsInPrecision4(tolerance);
	}

	public static bool IsAngleOnEllipse(EllipseParameter ellipseParam, double angleDegree)
	{
		double num = 0.0;
		double num2 = 360.0;
		if (!ellipseParam.IsFullEllipse)
		{
			num = ellipseParam.StartAngleR * (180.0 / Math.PI);
			num2 = ellipseParam.EndAngleR * (180.0 / Math.PI);
		}
		if (num2 < num)
		{
			num2 += 360.0;
			if (angleDegree < num)
			{
				angleDegree += 360.0;
			}
		}
		if (num.LessOrEqualsInPrecision4(angleDegree))
		{
			return angleDegree.LessOrEqualsInPrecision4(num2);
		}
		return false;
	}

	public static bool IsPointInSideEllipse(EllipseParameter ellipseParam, UnitPoint pointToCheck)
	{
		double num = LineHelper.LineAngle(ellipseParam.CenterPoint, pointToCheck);
		num -= ellipseParam.Angle;
		double angleR = num * (Math.PI / 180.0);
		UnitPoint pointOnEllipse = GetPointOnEllipse(ellipseParam, angleR);
		UnitPoint centerPoint = ellipseParam.CenterPoint;
		if (!ellipseParam.IsFullEllipse && !IsAngleOnEllipse(ellipseParam, num))
		{
			return false;
		}
		return PointHelper.Distance(centerPoint, pointToCheck).LessOrEqualsInPrecision4(PointHelper.Distance(centerPoint, pointOnEllipse));
	}

	public static List<UnitPoint> GetTangentPoints(EllipseTool ellipseTool_0, UnitPoint unitPoint_0)
	{
		EllipseParameter ellipseParam = ellipseTool_0.EllipseParam;
		List<UnitPoint> focusPoints = GetFocusPoints(ellipseParam);
		UnitPoint unitPoint_1 = focusPoints.First();
		UnitPoint p = focusPoints.Last();
		double num = (ellipseParam.XRadius.GreaterThanInP4(ellipseParam.YRadius) ? ellipseParam.XRadius : ellipseParam.YRadius);
		double r = 2.0 * num;
		CircleParameter fixedCircle = new CircleParameter(unitPoint_0, PointHelper.Distance(unitPoint_0, unitPoint_1));
		CircleParameter movingCircle = new CircleParameter(p, r);
		UnitPoint p2 = UnitPoint.Empty;
		UnitPoint p3 = UnitPoint.Empty;
		if (IntersectionHelper.CircleCircleIntersection(fixedCircle, movingCircle, ref p2, ref p3) == 0)
		{
			return null;
		}
		LineParameter lineParameter_ = new LineParameter(p, p2);
		LineParameter lineParameter_2 = new LineParameter(p, p3);
		List<UnitPoint> list = smethod_0(ellipseTool_0, lineParameter_, bool_0: true, bool_1: true);
		List<UnitPoint> list2 = smethod_0(ellipseTool_0, lineParameter_2, bool_0: true, bool_1: true);
		List<UnitPoint> list3 = new List<UnitPoint>();
		if (list != null)
		{
			list3.AddRange(list.Distinct().ToList());
		}
		if (list2 != null)
		{
			list3.AddRange(list2.Distinct().ToList());
		}
		list3?.RemoveAll((UnitPoint unitPoint) => unitPoint == UnitPoint.Empty || unitPoint == UnitPoint.Null);
		return list3;
	}

	public static List<UnitPoint> GetPerpendicularPoints(EllipseTool ellipseTool_0, UnitPoint unitPoint_0)
	{
		EllipseParameter ellipseParam = ellipseTool_0.EllipseParam;
		List<UnitPoint> focusPoints = GetFocusPoints(ellipseParam);
		UnitPoint p = focusPoints.First();
		UnitPoint p2 = focusPoints.Last();
		LineTool line = LineTool.GetLine(new LineParameter(unitPoint_0, p));
		LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint_0, p2));
		double angleBetweenLines = LineHelper.GetAngleBetweenLines(line, line2, unitPoint_0);
		double num = angleBetweenLines / 2.0;
		double double_ = line.LineParam.Angle + num;
		if (!LineHelper.IsAngleInBetweenBasedOnDistance(double_, line.LineParam.Angle, line2.LineParam.Angle))
		{
			double_ = line.LineParam.Angle - num;
		}
		UnitPoint p3 = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(double_), 1.0, bool_0: false);
		LineParameter lineParameter_ = new LineParameter(unitPoint_0, p3);
		List<UnitPoint> list = smethod_0(ellipseTool_0, lineParameter_, bool_0: true, bool_1: false);
		list?.RemoveAll((UnitPoint unitPoint) => unitPoint == UnitPoint.Empty || unitPoint == UnitPoint.Null);
		return list;
	}

	private static List<UnitPoint> smethod_0(EllipseTool ellipseTool_0, LineParameter lineParameter_0, bool bool_0, bool bool_1)
	{
		EllipseTool ellipseTool = ellipseTool_0.Clone() as EllipseTool;
		ellipseTool.RotateShape(0.0 - ellipseTool.EllipseParam.Angle, ellipseTool.EllipseParam.CenterPoint);
		LineTool lineTool = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter_0) as LineTool;
		lineTool.RotateShape(0.0 - ellipseTool_0.EllipseParam.Angle, ellipseTool_0.EllipseParam.CenterPoint);
		lineParameter_0 = lineTool.LineParam;
		UnitPoint unitPoint = ellipseTool.EllipseParam.CenterPoint - new UnitPoint(ellipseTool.EllipseParam.XRadius, ellipseTool.EllipseParam.YRadius);
		RectangleF rectangleF_ = new RectangleF(sizeF_0: new SizeF(ellipseTool.EllipseParam.XRadius * 2.0, ellipseTool.EllipseParam.YRadius * 2.0), pointF_0: new PointF(unitPoint.XWhole, unitPoint.YWhole));
		List<UnitPoint> list = smethod_2(rectangleF_, lineParameter_0.StartPoint, lineParameter_0.EndPoint, bool_0: false);
		if (bool_0 || bool_1)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if ((bool_0 && !IsPointOnEllipse(ellipseTool.EllipseParam, list[i])) || (bool_1 && !LineHelper.IsPointInLine(lineParameter_0, list[i], CommonConstants.IntersectionTestTolerance)))
				{
					list.RemoveAt(i);
					i--;
				}
			}
		}
		if (list.Count > 0)
		{
			IEnumerable<UnitPoint> source = list.Select((UnitPoint unitPoint_0) => PointHelper.GetRotatedPoint(unitPoint_0, ellipseTool_0.EllipseParam.CenterPoint, ellipseTool_0.EllipseParam.Angle));
			return source.ToList();
		}
		return new List<UnitPoint>();
	}

	private static IDrawObject smethod_1(IDrawObject idrawObject_0)
	{
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			return CircleTool.GetCircle(new CircleParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius));
		}
		case CommonEnums.eShape.Arc2:
		case CommonEnums.eShape.Arc3:
		{
			Arc3Tool arc3Tool = idrawObject_0 as Arc3Tool;
			return CircleTool.GetCircle(new CircleParameter(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius));
		}
		case CommonEnums.eShape.Arc:
		{
			ArcTool arcTool = idrawObject_0 as ArcTool;
			return CircleTool.GetCircle(new CircleParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius));
		}
		default:
			return idrawObject_0;
		case CommonEnums.eShape.Ellipse:
		{
			EllipseTool ellipseTool = idrawObject_0.Clone() as EllipseTool;
			ellipseTool.EllipseParam.StartAngleR = 0.0;
			ellipseTool.EllipseParam.EndAngleR = Math.PI * 2.0;
			return ellipseTool;
		}
		}
	}

	private static List<UnitPoint> smethod_2(RectangleF rectangleF_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
	{
		if (rectangleF_0.Width != 0.0 && rectangleF_0.Height != 0.0 && (unitPoint_0.X != unitPoint_1.X || unitPoint_0.Y != unitPoint_1.Y))
		{
			if (rectangleF_0.Width < 0.0)
			{
				rectangleF_0.X = rectangleF_0.Right;
				rectangleF_0.Width = 0.0 - rectangleF_0.Width;
			}
			if (rectangleF_0.Height < 0.0)
			{
				rectangleF_0.Y = rectangleF_0.Bottom;
				rectangleF_0.Height = 0.0 - rectangleF_0.Height;
			}
			float num = Convert.ToSingle(rectangleF_0.Left + rectangleF_0.Width / 2.0);
			float num2 = Convert.ToSingle(rectangleF_0.Top + rectangleF_0.Height / 2.0);
			rectangleF_0.X -= num;
			rectangleF_0.Y -= num2;
			unitPoint_0.X -= num;
			unitPoint_0.Y -= num2;
			unitPoint_1.X -= num;
			unitPoint_1.Y -= num2;
			float num3 = Convert.ToSingle(rectangleF_0.Width / 2.0);
			float num4 = Convert.ToSingle(rectangleF_0.Height / 2.0);
			float num5 = Convert.ToSingle((unitPoint_1.X - unitPoint_0.X) * (unitPoint_1.X - unitPoint_0.X) / (double)num3 / (double)num3 + (unitPoint_1.Y - unitPoint_0.Y) * (unitPoint_1.Y - unitPoint_0.Y) / (double)num4 / (double)num4);
			float num6 = Convert.ToSingle(2.0 * unitPoint_0.X * (unitPoint_1.X - unitPoint_0.X) / (double)num3 / (double)num3 + 2.0 * unitPoint_0.Y * (unitPoint_1.Y - unitPoint_0.Y) / (double)num4 / (double)num4);
			float num7 = Convert.ToSingle(unitPoint_0.X * unitPoint_0.X / (double)num3 / (double)num3 + unitPoint_0.Y * unitPoint_0.Y / (double)num4 / (double)num4 - 1.0);
			List<float> list = new List<float>();
			float num8 = num6 * num6 - 4f * num5 * num7;
			if (num8 == 0f)
			{
				list.Add((0f - num6) / 2f / num5);
			}
			else if (num8 > 0f)
			{
				list.Add((float)(((double)(0f - num6) + Math.Sqrt(num8)) / 2.0 / (double)num5));
				list.Add((float)(((double)(0f - num6) - Math.Sqrt(num8)) / 2.0 / (double)num5));
			}
			List<UnitPoint> list2 = new List<UnitPoint>();
			{
				foreach (float item in list)
				{
					float num9 = item;
					if (!bool_0 || (num9 >= 0f && num9 <= 1f))
					{
						float num10 = Convert.ToSingle(unitPoint_0.X + (unitPoint_1.X - unitPoint_0.X) * (double)num9 + (double)num);
						float num11 = Convert.ToSingle(unitPoint_0.Y + (unitPoint_1.Y - unitPoint_0.Y) * (double)num9 + (double)num2);
						list2.Add(new UnitPoint(num10, num11));
					}
				}
				return list2;
			}
		}
		return new List<UnitPoint>();
	}

	private static UnitPoint smethod_3(EllipseTool ellipseTool_0, CircleParameter circleParameter_0, bool bool_0 = true, bool bool_1 = true)
	{
		EllipseTool ellipseTool = ellipseTool_0.Clone() as EllipseTool;
		ellipseTool.RotateShape(0.0 - ellipseTool.EllipseParam.Angle, ellipseTool.EllipseParam.CenterPoint);
		ellipseTool.GetBoundingRect();
		CircleTool circleTool = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, circleParameter_0) as CircleTool;
		circleTool.RotateShape(0.0 - ellipseTool_0.EllipseParam.Angle, ellipseTool_0.EllipseParam.CenterPoint);
		circleParameter_0 = circleTool.CircleParam;
		return UnitPoint.Empty;
	}

	private List<IDrawObject> method_0(EllipseTool ellipseTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, out UnitPoint unitPoint_2, out UnitPoint unitPoint_3)
	{
		UnitPoint[] polylinePoints = ellipseTool_0.GetPolylinePoints(isAllPoints: false);
		double num = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, unitPoint_0);
		double num2 = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, unitPoint_1);
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint[] array = polylinePoints;
		foreach (UnitPoint unitPoint in array)
		{
			double num3 = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, unitPoint);
			if ((!(num < num2) || !(num3 > num) || !(num3 < num2)) && (!(num > num2) || !(num3 < num) || !(num3 > num2)))
			{
				list.Add(unitPoint);
			}
		}
		List<IDrawObject> list2 = new List<IDrawObject>();
		for (int j = 0; j < list.Count - 1; j++)
		{
			list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list[j], list[j + 1])));
		}
		unitPoint_2 = list.First();
		unitPoint_3 = list.Last();
		list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list.First(), list.Last())));
		return list2;
	}

	private static UnitPoint GetPointOnEllipse(EllipseParameter ellipseParam, double angleR)
	{
		return GetPointOnEllipseUsingLinearEqn(ellipseParam, angleR);
	}

	private static List<UnitPoint> GetFocusPoints(EllipseParameter ellipseParameter)
	{
		double num = ellipseParameter.XRadius;
		double num2 = ellipseParameter.YRadius;
		if (num.LessThanInP4(num2))
		{
			num = ellipseParameter.YRadius;
			num2 = ellipseParameter.XRadius;
		}
		double double_ = Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(num2, 2.0));
		UnitPoint item = HitUtil.LineEndpointFloating(ellipseParameter.CenterPoint, ConversionHelper.DegressToRadians(ellipseParameter.Angle), double_, bool_0: false);
		UnitPoint item2 = HitUtil.LineEndpointFloating(ellipseParameter.CenterPoint, ConversionHelper.DegressToRadians(ellipseParameter.Angle + 180.0), double_, bool_0: false);
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(item);
		list.Add(item2);
		return list;
	}

	[CompilerGenerated]
	private static bool smethod_4(UnitPoint unitPoint_0)
	{
		if (!(unitPoint_0 == UnitPoint.Empty))
		{
			return unitPoint_0 == UnitPoint.Null;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_5(UnitPoint unitPoint_0)
	{
		if (!(unitPoint_0 == UnitPoint.Empty))
		{
			return unitPoint_0 == UnitPoint.Null;
		}
		return true;
	}
}
