using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class ShapeIntersectionHelperExtended
{
	public enum IntersectionResult
	{
		Intersection,
		NoIntersection,
		Parallel
	}

	[CompilerGenerated]
	private sealed class Class2566
	{
		public double double_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.YWhole == double_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2567
	{
		public double double_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.YWhole == double_0;
		}
	}

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_0;

	[CompilerGenerated]
	private static Func<IShapeParameter, UnitPoint> func_1;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_2;

	public static List<IShapeParameter> RectangleLineCurveIntersectionExtended(ref RectangleF rectangleF_0, List<IShapeParameter> list_0)
	{
		List<IShapeParameter> list = new List<IShapeParameter>();
		foreach (IShapeParameter item in list_0)
		{
			if (item is LightLineParameter)
			{
				if (RectangleLineIntersectionExtended(ref rectangleF_0, item as LightLineParameter))
				{
					list.Add(item);
				}
			}
			else if (RectangleCurveIntersectionExtended(ref rectangleF_0, item as LightCurveParameter))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool RectangleCurveIntersectionExtended(ref RectangleF rectanglePara, LightCurveParameter curve)
	{
		if (rectanglePara.ContainsIn4Precision(curve.X1, curve.Y1))
		{
			return true;
		}
		if (rectanglePara.ContainsIn4Precision(curve.X2, curve.Y2))
		{
			return true;
		}
		LightLineParameter line = new LightLineParameter(rectanglePara.Left, rectanglePara.Top, rectanglePara.Left, rectanglePara.Bottom);
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LightLineParameter(rectanglePara.Right, rectanglePara.Top, rectanglePara.Right, rectanglePara.Bottom);
		if (CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LightLineParameter(rectanglePara.Left, rectanglePara.Top, rectanglePara.Right, rectanglePara.Top);
		if (CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LightLineParameter(rectanglePara.Left, rectanglePara.Bottom, rectanglePara.Right, rectanglePara.Bottom);
		if (CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool RectangleLineIntersectionExtended(ref RectangleF rectangle, LightLineParameter line)
	{
		return RectangleLineIntersectionExtended(ref rectangle, line.X1, line.Y1, line.X2, line.Y2);
	}

	public static bool RectangleLineIntersectionExtended(ref RectangleF rectangleF_0, double double_0, double double_1, double double_2, double double_3)
	{
		double num = double_0;
		double num2 = double_2;
		if (double_0 > double_2)
		{
			num = double_2;
			num2 = double_0;
		}
		if (num2 > rectangleF_0.Right)
		{
			num2 = rectangleF_0.Right;
		}
		if (num < rectangleF_0.Left)
		{
			num = rectangleF_0.Left;
		}
		if (num > num2)
		{
			return false;
		}
		double num3 = double_1;
		double num4 = double_3;
		double num5 = double_2 - double_0;
		if (Math.Abs(num5) > 1E-07)
		{
			double num6 = (double_3 - double_1) / num5;
			double num7 = double_1 - num6 * double_0;
			num3 = num6 * num + num7;
			num4 = num6 * num2 + num7;
		}
		if (num3 > num4)
		{
			double num8 = num4;
			num4 = num3;
			num3 = num8;
		}
		if (num4 > rectangleF_0.Bottom)
		{
			num4 = rectangleF_0.Bottom;
		}
		if (num3 < rectangleF_0.Top)
		{
			num3 = rectangleF_0.Top;
		}
		return num3 <= num4;
	}

	public static CollisionStatus LineCurveIntersectionExtended(LightLineParameter fixedLine, LightCurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersectionExtended(movingCurve, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		double num = LineCurveIntersectionRemovalVerticalDistanceExtended(fixedLine, movingCurve, ref ciP, ref ciP2, extraDistance);
		collisionStatus.CollisionRemovalDistanceY = num + extraDistance;
		return collisionStatus;
	}

	private static double LineCurveIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = LineCurveIntersectionRemovalVerticalDistanceExtended(fixedLine, movingCurve, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				LightCurveParameter lightCurveParameter = new LightCurveParameter(movingCurve.CX, movingCurve.CY + num2, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + num2, movingCurve.X2, movingCurve.Y2 + num2, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CurveLineIntersectionExtended(lightCurveParameter, fixedLine, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = LineCurveIntersectionRemovalVerticalDistanceExtended(fixedLine, lightCurveParameter, ref ciP, ref ciP2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double LineCurveIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, LightCurveParameter movingCurve, ref UnitPoint c1, ref UnitPoint c2)
	{
		List<double> list = new List<double>();
		double num = ((fixedLine.Y1 < fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2);
		double num2 = movingCurve.CY - movingCurve.Radius;
		double num3 = ((fixedLine.Y1 > fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2);
		double num4 = movingCurve.CY + movingCurve.Radius;
		double lineUpperY = ((num3 > num4) ? num3 : num4) + 1.0;
		double lowerPointY = ((num < num2) ? num : num2) - 1.0;
		double num5 = LineLineIntersectionVerticalDistanceUpwardExtended(fixedLine, ref movingCurve.X1, ref movingCurve.Y1, ref movingCurve.X1, ref lineUpperY).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineLineIntersectionVerticalDistanceUpwardExtended(fixedLine, ref movingCurve.X2, ref movingCurve.Y2, ref movingCurve.X2, ref lineUpperY).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineCurveIntersectionVerticalDistanceDownwardExtended(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X1, ref lowerPointY, movingCurve, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineCurveIntersectionVerticalDistanceDownwardExtended(ref fixedLine.X2, ref fixedLine.Y2, ref fixedLine.X2, ref lowerPointY, movingCurve, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineCurvePerpendicularVerticalDistanceUpwardExtended(fixedLine, movingCurve, ref c1, ref c2).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.Max();
	}

	public static double LineCurveIntersectionVerticalDistanceDownwardExtended(ref double upperPointX, ref double upperPointY, ref double lowerPointX, ref double lowerPointY, LightCurveParameter curve, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, upperPointX, upperPointY, lowerPointX, lowerPointY, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint point = new UnitPoint(double_, double_2);
		UnitPoint point2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (IsPointOnCurveExtended(curve, ref point, tolerance) && LineHelper.IsFloatingPointInLine(ref upperPointX, ref upperPointY, ref lowerPointX, ref lowerPointY, ref point, ref tolerance))
			{
				return upperPointY - point.YWhole;
			}
			return 0.0;
		}
		if (IsPointOnCurveExtended(curve, ref point, tolerance) && LineHelper.IsFloatingPointInLine(ref upperPointX, ref upperPointY, ref lowerPointX, ref lowerPointY, ref point, ref tolerance))
		{
			if (IsPointOnCurveExtended(curve, ref point2, tolerance) && LineHelper.IsFloatingPointInLine(ref upperPointX, ref upperPointY, ref lowerPointX, ref lowerPointY, ref point2, ref tolerance))
			{
				if (!(point.YWhole < point2.YWhole))
				{
					return upperPointY - point2.YWhole;
				}
				return upperPointY - point.YWhole;
			}
			return upperPointY - point.YWhole;
		}
		if (IsPointOnCurveExtended(curve, ref point2, tolerance) && LineHelper.IsFloatingPointInLine(ref upperPointX, ref upperPointY, ref lowerPointX, ref lowerPointY, ref point2, ref tolerance))
		{
			return upperPointY - point2.YWhole;
		}
		return 0.0;
	}

	public static double LineCurvePerpendicularVerticalDistanceUpwardExtended(LightLineParameter line, LightCurveParameter curve, ref UnitPoint ip1, ref UnitPoint ip2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		LineHelper.LineMidpointWhole(ref ip1, ref ip2, ref double_, ref double_2);
		double num = LineHelper.LineAngleR(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, 0.0);
		double double_3 = 0.0;
		double double_4 = 0.0;
		HitUtil.LineEndpoint(ref double_, ref double_2, num + Math.PI / 2.0, 1.0, bool_0: false, ref double_3, ref double_4);
		double double_5 = 0.0;
		double double_6 = 0.0;
		double double_7 = 0.0;
		double double_8 = 0.0;
		CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, double_, double_2, double_3, double_4, ref double_5, ref double_6, ref double_7, ref double_8);
		UnitPoint unitPoint_ = ((double_6 < double_8) ? new UnitPoint(double_5, double_6) : new UnitPoint(double_7, double_8));
		if (ArcHelper.IsPointInCurve(ref curve.CX, ref curve.CY, ref curve.Radius, ref curve.StartAngle, ref curve.EndAngle, ref unitPoint_, 1.0, curve.Direction))
		{
			double double_9 = ((line.Y1 > line.Y2) ? line.Y1 : line.Y2) + 1.0;
			double double_10 = unitPoint_.XWhole;
			double double_11 = unitPoint_.YWhole;
			if (LineHelper.LinesIntersectPoint(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref double_10, ref double_11, ref double_10, ref double_9, ref double_5, ref double_6))
			{
				return double_6 - double_11;
			}
		}
		return 0.0;
	}

	public static CollisionStatus LineCurveIntersectionOnly(LightLineParameter fixedLine, LightCurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersectionExtended(movingCurve, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus;
	}

	public static CollisionStatus LineCircleIntersectionExtended(LightLineParameter fixedLine, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CircleLineIntersectionExtended(movingCircle, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (CircleHelper.IsPointInsideCircle(movingCircle, new UnitPoint(fixedLine.X1, fixedLine.Y1)))
			{
				collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			}
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		double num = LineCircleIntersectionRemovalVerticalDistanceExtended(fixedLine, movingCircle, ref ciP, ref ciP2, extraDistance);
		collisionStatus.CollisionRemovalDistanceY = num + extraDistance;
		return collisionStatus;
	}

	private static double LineCircleIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = LineCircleIntersectionRemovalVerticalDistanceExtended(fixedLine, movingCircle, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p3 = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
				CircleParameter circleParameter = new CircleParameter(p3, movingCircle.Radius);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CircleLineIntersectionExtended(circleParameter, fixedLine, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = LineCircleIntersectionRemovalVerticalDistanceExtended(fixedLine, circleParameter, ref ciP, ref ciP2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double LineCircleIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2)
	{
		List<double> list = new List<double>();
		double num = ((fixedLine.Y1 < fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2);
		double num2 = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
		double lineLowerY = ((num < num2) ? num : num2) - 1.0;
		double num3 = LineCircleMaxVerticalDistanceDownwardExtended(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X1, ref lineLowerY, movingCircle).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = LineCircleMaxVerticalDistanceDownwardExtended(ref fixedLine.X2, ref fixedLine.Y2, ref fixedLine.X2, ref lineLowerY, movingCircle).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = LineCirclePerpendicularVerticalDistanceUpwardExtended(fixedLine, movingCircle, ref p1, ref p2).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.Max();
	}

	public static double LineCircleMaxVerticalDistanceDownwardExtended(ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY, CircleParameter movingCircle)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, lineUpperX, lineUpperY, lineLowerX, lineLowerY, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint unitPoint_ = new UnitPoint(double_, double_2);
		UnitPoint unitPoint_2 = new UnitPoint(double_3, double_4);
		double double_5 = CommonConstants.IntersectionTestTolerance;
		if (num == 1)
		{
			if (!LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref unitPoint_, ref double_5))
			{
				return 0.0;
			}
			return lineUpperY - unitPoint_.YWhole;
		}
		if (LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref unitPoint_, ref double_5))
		{
			if (LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref unitPoint_2, ref double_5))
			{
				if (!(unitPoint_.YWhole < unitPoint_2.YWhole))
				{
					return lineUpperY - unitPoint_2.YWhole;
				}
				return lineUpperY - unitPoint_.YWhole;
			}
			return lineUpperY - unitPoint_.YWhole;
		}
		if (!LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref unitPoint_2, ref double_5))
		{
			return 0.0;
		}
		return lineUpperY - unitPoint_2.YWhole;
	}

	public static double LineCirclePerpendicularVerticalDistanceUpwardExtended(LightLineParameter line, CircleParameter circle, ref UnitPoint p1, ref UnitPoint p2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpoint(p1, p2);
		double num = LineHelper.LineAngleR(line.X1, line.Y1, line.X2, line.Y2, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		double num2 = ((double_2 < double_4) ? double_2 : double_4);
		double num3 = ((double_2 < double_4) ? double_ : double_3);
		double double_5 = ((line.Y1 > line.Y2) ? line.Y1 : line.Y2) + 1.0;
		UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(line.X1, line.Y1, line.X2, line.Y2, num3, num2, num3, double_5);
		if (!unitPoint3.IsEmpty)
		{
			return unitPoint3.YWhole - num2;
		}
		return 0.0;
	}

	public static CollisionStatus LineCircleIntersectionOnly(LightLineParameter fixedLine, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CircleLineIntersectionExtended(movingCircle, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (CircleHelper.IsPointInsideCircle(movingCircle, new UnitPoint(fixedLine.X1, fixedLine.Y1)))
			{
				collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			}
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus;
	}

	public static CollisionStatus LineLineIntersectionExtended(LightLineParameter fixedLine, LightLineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		switch (LineLineIntersectionExtended(movingLine, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP))
		{
		case 0:
			return collisionStatus2;
		case 2:
			if (fixedLine.X1.AbsoluteEqualsInPrecision(fixedLine.X2, CommonConstants.IntersectionTestTolerance))
			{
				double num2 = ((movingLine.Y1 < movingLine.Y2) ? movingLine.Y1 : movingLine.Y2);
				double num3 = ((fixedLine.Y1 > fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2);
				double num4 = num3 - num2;
				collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
				collisionStatus2.CollisionRemovalDistanceY = num4 + extraDistance;
				return collisionStatus2;
			}
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			collisionStatus2.CollisionRemovalDistanceY = extraDistance;
			return collisionStatus2;
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			double num = LineLineIntersectionRemovalVerticalDistanceExtended(fixedLine, movingLine);
			collisionStatus2.CollisionRemovalDistanceY = num + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double LineLineIntersectionRemovalVerticalDistanceExtended(LightLineParameter fixedLine, LightLineParameter movingLine)
	{
		List<double> list = new List<double>();
		double num = ((fixedLine.Y1 < fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2);
		double num2 = ((movingLine.Y1 < movingLine.Y2) ? movingLine.Y1 : movingLine.Y2);
		double num3 = ((fixedLine.Y1 > fixedLine.Y2) ? fixedLine.Y1 : fixedLine.Y2);
		double num4 = ((movingLine.Y1 > movingLine.Y2) ? movingLine.Y1 : movingLine.Y2);
		double lineUpperY = ((num3 > num4) ? num3 : num4) + 1.0;
		double lineLowerY = ((num < num2) ? num : num2) - 1.0;
		double num5 = LineLineIntersectionVerticalDistanceUpwardExtended(fixedLine, ref movingLine.X1, ref movingLine.Y1, ref movingLine.X1, ref lineUpperY).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineLineIntersectionVerticalDistanceUpwardExtended(fixedLine, ref movingLine.X2, ref movingLine.Y2, ref movingLine.X2, ref lineUpperY).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineLineIntersectionVerticalDistanceDownwardExtended(movingLine, ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X1, ref lineLowerY).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineLineIntersectionVerticalDistanceDownwardExtended(movingLine, ref fixedLine.X2, ref fixedLine.Y2, ref fixedLine.X2, ref lineLowerY).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.Max();
	}

	private static double LineLineIntersectionVerticalDistanceUpwardExtended(LightLineParameter fixedLine, ref double lineLowerX, ref double lineLowerY, ref double lineUpperX, ref double lineUpperY)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		if (LineHelper.LinesIntersectPoint(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref double_, ref double_2))
		{
			return double_2 - lineLowerY;
		}
		return 0.0;
	}

	private static double LineLineIntersectionVerticalDistanceDownwardExtended(LightLineParameter movingLine, ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		if (LineHelper.LinesIntersectPoint(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_, ref double_2))
		{
			return lineUpperY - double_2;
		}
		return 0.0;
	}

	public static CollisionStatus LineLineIntersectionOnly(LightLineParameter fixedLine, LightLineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		if (LineLineIntersectionExtended(movingLine, fixedLine, CommonConstants.LineIntersectionTestTolerance, ref iP) == 0)
		{
			return collisionStatus2;
		}
		collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus2;
	}

	public static CollisionStatus CurveCurveIntersectionExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		int num = CurveCurveIntersectionExtended(fixedCurve, movingCurve, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
		switch (num)
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			if (num == 3)
			{
				collisionStatus2.CollisionRemovalDistanceY = extraDistance;
				return collisionStatus2;
			}
			double num2 = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCurve, ref ciP, ref ciP2, extraDistance);
			collisionStatus2.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double CurveCurveIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCurve, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				LightCurveParameter lightCurveParameter = new LightCurveParameter(movingCurve.CX, movingCurve.CY + num2, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + num2, movingCurve.X2, movingCurve.Y2 + num2, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CurveCurveIntersectionExtended(fixedCurve, lightCurveParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, lightCurveParameter, ref ciP, ref ciP2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CurveCurveIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, ref UnitPoint c1, ref UnitPoint c2)
	{
		bool fitInside = fixedCurve.FitInside;
		List<double> list = new List<double>();
		double num = fixedCurve.CY - fixedCurve.Radius;
		double num2 = movingCurve.CY - movingCurve.Radius;
		double num3 = fixedCurve.CY + fixedCurve.Radius;
		double num4 = movingCurve.CY + movingCurve.Radius;
		double lineUpperY = ((num3 > num4) ? num3 : num4) + 1.0;
		double lineLowerY = ((num < num2) ? num : num2) - 1.0;
		double num5 = CurveLineIntersectionVerticalDistanceUpwardExtended(fixedCurve, ref movingCurve.X1, ref movingCurve.Y1, ref movingCurve.X1, ref lineUpperY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = CurveLineIntersectionVerticalDistanceUpwardExtended(fixedCurve, ref movingCurve.X2, ref movingCurve.Y2, ref movingCurve.X2, ref lineUpperY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = CurveLineIntersectionVerticalDistanceDownwardsExtended(movingCurve, ref fixedCurve.X1, ref fixedCurve.Y1, ref fixedCurve.X1, ref lineLowerY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = CurveLineIntersectionVerticalDistanceDownwardsExtended(movingCurve, ref fixedCurve.X2, ref fixedCurve.Y2, ref fixedCurve.X2, ref lineLowerY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = CurveCurveVerticalDistanceExtended(fixedCurve, movingCurve).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return fitInside ? list.Min() : list.Max();
	}

	public static double CurveLineIntersectionVerticalDistanceUpwardExtended(LightCurveParameter arc, ref double lineLowerX, ref double lineLowerY, ref double lineUpperX, ref double lineUpperY, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.CircleLineIntersects(arc.CX, arc.CY, arc.Radius, lineLowerX, lineLowerY, lineUpperX, lineUpperY, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return 0.0;
		case 1:
			if (IsPointOnCurveExtended(arc, ref double_, ref double_2, tolerance) && LineHelper.IsFloatingPointInLine(ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref double_, ref double_2, ref tolerance))
			{
				return double_2 - lineLowerY;
			}
			return 0.0;
		default:
			if (IsPointOnCurveExtended(arc, ref double_, ref double_2, tolerance) && LineHelper.IsFloatingPointInLine(ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref double_, ref double_2, ref tolerance))
			{
				if (IsPointOnCurveExtended(arc, ref double_3, ref double_4, tolerance) && LineHelper.IsFloatingPointInLine(ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref double_3, ref double_4, ref tolerance))
				{
					if (!(double_2 < double_4))
					{
						return double_4 - lineLowerY;
					}
					return double_2 - lineLowerY;
				}
				return double_2 - lineLowerY;
			}
			if (IsPointOnCurveExtended(arc, ref double_3, ref double_4, tolerance) && LineHelper.IsFloatingPointInLine(ref lineLowerX, ref lineLowerY, ref lineUpperX, ref lineUpperY, ref double_3, ref double_4, ref tolerance))
			{
				return double_4 - lineLowerY;
			}
			return 0.0;
		}
	}

	public static double CurveLineIntersectionVerticalDistanceDownwardsExtended(LightCurveParameter arc, ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.CircleLineIntersects(arc.CX, arc.CY, arc.Radius, lineUpperX, lineUpperY, lineLowerX, lineLowerY, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return 0.0;
		case 1:
			if (IsPointOnCurveExtended(arc, ref double_, ref double_2, tolerance) && LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_, ref double_2, ref tolerance))
			{
				return lineUpperY - double_2;
			}
			return 0.0;
		default:
			if (IsPointOnCurveExtended(arc, ref double_, ref double_2, tolerance) && LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_, ref double_2, ref tolerance))
			{
				if (IsPointOnCurveExtended(arc, ref double_3, ref double_4, tolerance) && LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_3, ref double_4, ref tolerance))
				{
					if (!(double_2 > double_4))
					{
						return lineUpperY - double_4;
					}
					return lineUpperY - double_2;
				}
				return lineUpperY - double_2;
			}
			if (IsPointOnCurveExtended(arc, ref double_3, ref double_4, tolerance) && LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_3, ref double_4, ref tolerance))
			{
				return lineUpperY - double_4;
			}
			return 0.0;
		}
	}

	public static double CurveCurveVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve)
	{
		if (fixedCurve.FitInside && !(fixedCurve.Radius <= movingCurve.Radius) && movingCurve.CY <= fixedCurve.CY)
		{
			double num = fixedCurve.CX - fixedCurve.Radius;
			double num2 = fixedCurve.CX + fixedCurve.Radius;
			double num3 = movingCurve.CX - movingCurve.Radius;
			double num4 = movingCurve.CX + movingCurve.Radius;
			if (!(num3 <= num) && num4 < num2)
			{
				double num5 = fixedCurve.Radius - movingCurve.Radius;
				double num6 = fixedCurve.CX - movingCurve.CX;
				double num7 = Math.Sqrt(num5 * num5 - num6 * num6);
				double num8 = Math.Abs(fixedCurve.CY - movingCurve.CY);
				return num8 - num7;
			}
			return CurveCircleVerticalDistanceExtended(fixedCurve, movingCurve);
		}
		return CurveCircleVerticalDistanceExtended(fixedCurve, movingCurve);
	}

	public static double CurveCircleVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve)
	{
		return CircleCircleVerticalDistanceExtended(ref fixedCurve.CX, ref fixedCurve.CY, ref fixedCurve.Radius, ref movingCurve.CX, ref movingCurve.CY, ref movingCurve.Radius);
	}

	public static CollisionStatus CurveCurveIntersectionOnly(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		switch (CurveCurveIntersectionExtended(fixedCurve, movingCurve, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2))
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			return collisionStatus2;
		}
	}

	public static CollisionStatus CurveCurveInsideIntersectionExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		int num = CurveCurveIntersectionExtended(fixedCurve, movingCurve, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
		switch (num)
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			if (num == 3)
			{
				collisionStatus2.CollisionRemovalDistanceY = extraDistance;
				return collisionStatus2;
			}
			double num2 = CurveCurveInsideIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCurve, ref ciP, ref ciP2, extraDistance);
			collisionStatus2.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double CurveCurveInsideIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCurve, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				LightCurveParameter lightCurveParameter = new LightCurveParameter(movingCurve.CX, movingCurve.CY + num2, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + num2, movingCurve.X2, movingCurve.Y2 + num2, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				int num3 = CurveCurveIntersectionExtended(fixedCurve, lightCurveParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2);
				if (num3 < 1)
				{
					break;
				}
				double num4 = CurveCurveIntersectionRemovalVerticalDistanceExtended(fixedCurve, lightCurveParameter, ref ciP, ref ciP2);
				if (num4 > 0.0)
				{
					num += num4;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	public static CollisionStatus CurveLineIntersectionExtended(LightCurveParameter fixedCurve, LightLineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersectionExtended(fixedCurve, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		double num = CurveLineIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingLine, ref ciP, ref ciP2, extraDistance);
		collisionStatus.CollisionRemovalDistanceY = num + extraDistance;
		return collisionStatus;
	}

	private static double CurveLineIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightLineParameter movingLine, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = CurveLineIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingLine, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				LightLineParameter lightLineParameter = new LightLineParameter(movingLine.X1, movingLine.Y1 + num2, movingLine.X2, movingLine.Y2 + num2);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CurveLineIntersectionExtended(fixedCurve, lightLineParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = CurveLineIntersectionRemovalVerticalDistanceExtended(fixedCurve, lightLineParameter, ref ciP, ref ciP2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CurveLineIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, LightLineParameter movingLine, ref UnitPoint p1, ref UnitPoint p2)
	{
		bool fitInside = fixedCurve.FitInside;
		List<double> list = new List<double>();
		double num = fixedCurve.CY - fixedCurve.Radius;
		double num2 = ((movingLine.Y1 > movingLine.Y2) ? movingLine.Y1 : movingLine.Y2);
		double num3 = fixedCurve.CY + fixedCurve.Radius;
		double num4 = ((movingLine.Y1 < movingLine.Y2) ? movingLine.Y1 : movingLine.Y2);
		double lineUpperY = ((num3 > num2) ? num3 : num2) + 1.0;
		double lineLowerY = ((num < num4) ? num : num4) - 1.0;
		double num5 = CurveLineIntersectionVerticalDistanceUpwardExtended(fixedCurve, ref movingLine.X1, ref movingLine.Y1, ref movingLine.X1, ref lineUpperY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = CurveLineIntersectionVerticalDistanceUpwardExtended(fixedCurve, ref movingLine.X2, ref movingLine.Y2, ref movingLine.X2, ref lineUpperY, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineLineIntersectionVerticalDistanceDownwardExtended(movingLine, ref fixedCurve.X1, ref fixedCurve.Y1, ref fixedCurve.X1, ref lineLowerY).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineLineIntersectionVerticalDistanceDownwardExtended(movingLine, ref fixedCurve.X2, ref fixedCurve.Y2, ref fixedCurve.X2, ref lineLowerY).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineMidPointToCurveVerticalDistanceExtended(fixedCurve, movingLine, ref p1, ref p2).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return fitInside ? list.Min() : list.Max();
	}

	public static double LineMidPointToCurveVerticalDistanceExtended(LightCurveParameter curve, LightLineParameter line, ref UnitPoint ip1, ref UnitPoint ip2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpoint(ip1, ip2);
		double num = LineHelper.LineAngleR(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		double ty = ((double_2 > double_4) ? double_2 : double_4);
		double tx = ((double_2 > double_4) ? double_ : double_3);
		if (IsPointOnCurveExtended(curve, ref tx, ref ty, CommonConstants.IntersectionTestTolerance))
		{
			double double_5 = ((line.Y1 < line.Y2) ? line.Y1 : line.Y2) - 1.0;
			UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(line.X1, line.Y1, line.X2, line.Y2, tx, ty, tx, double_5);
			if (!unitPoint3.IsEmpty)
			{
				return ty - unitPoint3.YWhole;
			}
		}
		return 0.0;
	}

	public static CollisionStatus CurveLineIntersectionOnly(LightCurveParameter fixedCurve, LightLineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersectionExtended(fixedCurve, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus;
	}

	public static CollisionStatus CurveCircleIntersectionExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		int num = CurveCircleIntersectionExtended(fixedCurve, movingCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		switch (num)
		{
		case 0:
			return collisionStatus;
		case -1:
			return new CollisionStatus(CollisionStatus.IntersectionStatus.IsInside);
		default:
		{
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			if (num == 3)
			{
				collisionStatus.CollisionRemovalDistanceY = extraDistance;
				return collisionStatus;
			}
			double num2 = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCircle, ref c, ref c2, extraDistance);
			collisionStatus.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus;
		}
		}
	}

	private static double CurveCircleIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCircle, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p3 = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
				CircleParameter circleParameter = new CircleParameter(p3, movingCircle.Radius);
				UnitPoint c = UnitPoint.Empty;
				UnitPoint c2 = UnitPoint.Empty;
				if (CurveCircleIntersectionExtended(fixedCurve, circleParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2) == 0)
				{
					break;
				}
				double num3 = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, circleParameter, ref c, ref c2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CurveCircleIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2)
	{
		bool fitInside = fixedCurve.FitInside;
		List<double> list = new List<double>();
		double num = fixedCurve.CY - fixedCurve.Radius;
		double num2 = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
		double lineLowerY = ((num < num2) ? num : num2) - 1.0;
		double num3 = CircleLineIntersectionVerticalDistanceDownwardExtended(ref fixedCurve.X1, ref fixedCurve.Y1, ref fixedCurve.X1, ref lineLowerY, ref movingCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CircleLineIntersectionVerticalDistanceDownwardExtended(ref fixedCurve.X2, ref fixedCurve.Y2, ref fixedCurve.X2, ref lineLowerY, ref movingCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CurveToCircleVerticalDistanceExtended(fixedCurve, movingCircle).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return fitInside ? list.Min() : list.Max();
	}

	public static double CircleLineIntersectionVerticalDistanceDownwardExtended(ref double lineUpperX, ref double lineUpperY, ref double lineLowerX, ref double lineLowerY, ref CircleParameter circle, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, lineUpperX, lineUpperY, lineLowerX, lineLowerY, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return 0.0;
		case 1:
			if (!LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_, ref double_2, ref tolerance))
			{
				return 0.0;
			}
			return lineUpperY - double_2;
		default:
			if (LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_, ref double_2, ref tolerance))
			{
				if (LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_3, ref double_4, ref tolerance))
				{
					if (!(double_2 > double_4))
					{
						return lineUpperY - double_4;
					}
					return lineUpperY - double_2;
				}
				return lineUpperY - double_2;
			}
			if (!LineHelper.IsFloatingPointInLine(ref lineUpperX, ref lineUpperY, ref lineLowerX, ref lineLowerY, ref double_3, ref double_4, ref tolerance))
			{
				return 0.0;
			}
			return lineUpperY - double_4;
		}
	}

	private static double CurveToCircleVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle)
	{
		if (fixedCurve.FitInside && !(fixedCurve.Radius <= movingCircle.Radius) && movingCircle.CenterPoint.YWhole <= fixedCurve.CY)
		{
			double num = fixedCurve.CX - fixedCurve.Radius;
			double num2 = fixedCurve.CX + fixedCurve.Radius;
			double num3 = movingCircle.CenterPoint.XWhole - movingCircle.Radius;
			double num4 = movingCircle.CenterPoint.XWhole + movingCircle.Radius;
			if (!(num3 <= num) && num4 < num2)
			{
				double num5 = fixedCurve.Radius - movingCircle.Radius;
				double num6 = fixedCurve.CX - movingCircle.CenterPoint.XWhole;
				double num7 = Math.Sqrt(num5 * num5 - num6 * num6);
				double num8 = Math.Abs(fixedCurve.CY - movingCircle.CenterPoint.YWhole);
				return num8 - num7;
			}
			return CurveCircleVerticalDistanceExtended(fixedCurve, movingCircle);
		}
		return CurveCircleVerticalDistanceExtended(fixedCurve, movingCircle);
	}

	public static double CurveCircleVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle)
	{
		return CircleCircleVerticalDistanceExtended(ref fixedCurve.CX, ref fixedCurve.CY, ref fixedCurve.Radius, movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius);
	}

	public static CollisionStatus CurveCircleIntersectionOnly(LightCurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		switch (CurveCircleIntersectionExtended(fixedCurve, movingCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2))
		{
		case 0:
			return collisionStatus;
		case -1:
			return new CollisionStatus(CollisionStatus.IntersectionStatus.IsInside);
		default:
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			return collisionStatus;
		}
	}

	public static CollisionStatus CurveCircleInsideIntersectionExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		int num = CurveCircleIntersectionExtended(fixedCurve, movingCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		switch (num)
		{
		case 0:
			return collisionStatus;
		case -1:
			return new CollisionStatus(CollisionStatus.IntersectionStatus.IsInside);
		default:
		{
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			if (num == 3)
			{
				collisionStatus.CollisionRemovalDistanceY = extraDistance;
				return collisionStatus;
			}
			double num2 = CurveCircleInsideIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCircle, ref c, ref c2, extraDistance);
			collisionStatus.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus;
		}
		}
	}

	private static double CurveCircleInsideIntersectionRemovalVerticalDistanceExtended(LightCurveParameter fixedCurve, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, movingCircle, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p3 = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
				CircleParameter circleParameter = new CircleParameter(p3, movingCircle.Radius);
				UnitPoint c = UnitPoint.Empty;
				UnitPoint c2 = UnitPoint.Empty;
				int num3 = CurveCircleIntersectionExtended(fixedCurve, circleParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2);
				if (num3 < 1)
				{
					break;
				}
				double num4 = CurveCircleIntersectionRemovalVerticalDistanceExtended(fixedCurve, circleParameter, ref c, ref c2);
				if (num4 > 0.0)
				{
					num += num4;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	public static CollisionStatus CircleLineIntersectionExtended(CircleParameter fixedCircle, LightLineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CircleLineIntersectionExtended(fixedCircle, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (!CircleHelper.IsPointInsideCircle(fixedCircle, ref movingLine.X1, ref movingLine.Y1))
			{
				return collisionStatus;
			}
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
		}
		else
		{
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		}
		double num = CircleLineIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingLine, ref ciP, ref ciP2, extraDistance);
		collisionStatus.CollisionRemovalDistanceY = num + extraDistance;
		return collisionStatus;
	}

	private static double CircleLineIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightLineParameter movingLine, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = CircleLineIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingLine, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				LightLineParameter lightLineParameter = new LightLineParameter(movingLine.X1, movingLine.Y1 + num2, movingLine.X2, movingLine.Y2 + num2);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CircleLineIntersectionExtended(fixedCircle, lightLineParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = CircleLineIntersectionRemovalVerticalDistanceExtended(fixedCircle, lightLineParameter, ref p1, ref p2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CircleLineIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightLineParameter movingLine, ref UnitPoint c1, ref UnitPoint c2)
	{
		List<double> list = new List<double>();
		double num = ((movingLine.Y1 > movingLine.Y2) ? movingLine.Y1 : movingLine.Y2);
		double num2 = fixedCircle.CenterPoint.Y + fixedCircle.Radius;
		double uy = ((num > num2) ? num : num2) + 1.0;
		double num3 = CircleLineIntersectionVerticalDistanceUpwardExtended(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X1, ref uy, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CircleLineIntersectionVerticalDistanceUpwardExtended(ref movingLine.X2, ref movingLine.Y2, ref movingLine.X2, ref uy, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CircleLinePerpendicularVerticalDistanceDownwardExtended(fixedCircle, movingLine, ref c1, ref c2).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.Min();
	}

	public static double CircleLineIntersectionVerticalDistanceUpwardExtended(ref double lx1, ref double ly1, ref double ux2, ref double uy2, CircleParameter circle, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, ux2, uy2, lx1, ly1, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint unitPoint_ = new UnitPoint(double_, double_2);
		UnitPoint unitPoint_2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (!LineHelper.IsFloatingPointInLine(ref ux2, ref uy2, ref lx1, ref ly1, ref unitPoint_, ref tolerance))
			{
				return 0.0;
			}
			return unitPoint_.YWhole - ly1;
		}
		if (LineHelper.IsFloatingPointInLine(ref ux2, ref uy2, ref lx1, ref ly1, ref unitPoint_, ref tolerance))
		{
			if (LineHelper.IsFloatingPointInLine(ref ux2, ref uy2, ref lx1, ref ly1, ref unitPoint_2, ref tolerance))
			{
				if (!(unitPoint_.YWhole < unitPoint_2.YWhole))
				{
					return unitPoint_2.YWhole - ly1;
				}
				return unitPoint_.YWhole - ly1;
			}
			return unitPoint_.YWhole - ly1;
		}
		if (!LineHelper.IsFloatingPointInLine(ref ux2, ref uy2, ref lx1, ref ly1, ref unitPoint_2, ref tolerance))
		{
			return 0.0;
		}
		return unitPoint_2.YWhole - ly1;
	}

	public static double CircleLinePerpendicularVerticalDistanceDownwardExtended(CircleParameter circle, LightLineParameter line, ref UnitPoint ip1, ref UnitPoint ip2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		LineHelper.LineMidpointWhole(ref ip1, ref ip2, ref double_, ref double_2);
		double num = LineHelper.LineAngleR(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, 0.0);
		double double_3 = 0.0;
		double double_4 = 0.0;
		HitUtil.LineEndpoint(ref double_, ref double_2, num + Math.PI / 2.0, 1.0, bool_0: false, ref double_3, ref double_4);
		double double_5 = 0.0;
		double double_6 = 0.0;
		double double_7 = 0.0;
		double double_8 = 0.0;
		CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, double_, double_2, double_3, double_4, ref double_5, ref double_6, ref double_7, ref double_8);
		if (double_6 > double_8)
		{
			double double_9 = ((line.Y1 < line.Y2) ? line.Y1 : line.Y2) - 1.0;
			UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.X1, line.Y1, line.X2, line.Y2, double_5, double_6, double_5, double_9);
			if (!unitPoint.IsEmpty)
			{
				return double_6 - unitPoint.YWhole;
			}
			return 0.0;
		}
		double double_10 = ((line.Y1 < line.Y2) ? line.Y1 : line.Y2) - 1.0;
		UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(line.X1, line.Y1, line.X2, line.Y2, double_7, double_8, double_7, double_10);
		if (!unitPoint2.IsEmpty)
		{
			return double_8 - unitPoint2.YWhole;
		}
		return 0.0;
	}

	public static CollisionStatus CircleLineIntersectionOnly(CircleParameter fixedCircle, LightLineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CircleLineIntersectionExtended(fixedCircle, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (!CircleHelper.IsPointInsideCircle(fixedCircle, ref movingLine.X1, ref movingLine.Y1))
			{
				return collisionStatus;
			}
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus;
	}

	public static CollisionStatus CircleCurveIntersectionExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		int num = CurveCircleIntersectionExtended(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		switch (num)
		{
		case 0:
			return collisionStatus;
		case 3:
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			collisionStatus.CollisionRemovalDistanceY = extraDistance;
			return collisionStatus;
		default:
		{
			collisionStatus.Intersection = ((num != -1) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside);
			double num2 = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingCurve, ref c, ref c2, extraDistance);
			collisionStatus.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus;
		}
		}
	}

	private static double CircleCurveIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingCurve, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				LightCurveParameter lightCurveParameter = new LightCurveParameter(movingCurve.CX, movingCurve.CY + num2, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + num2, movingCurve.X2, movingCurve.Y2 + num2, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
				UnitPoint c = UnitPoint.Empty;
				UnitPoint c2 = UnitPoint.Empty;
				if (CurveCircleIntersectionExtended(lightCurveParameter, fixedCircle, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2) == 0)
				{
					break;
				}
				double num3 = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, lightCurveParameter, ref c, ref c2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CircleCurveIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, ref UnitPoint c1, ref UnitPoint c2)
	{
		bool fitInside = movingCurve.FitInside;
		List<double> list = new List<double>();
		double num = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius;
		double num2 = movingCurve.CY + movingCurve.Radius;
		double uy = ((num > num2) ? num : num2) + 1.0;
		double num3 = CircleLineIntersectionVerticalDistanceUpwardExtended(ref movingCurve.X1, ref movingCurve.Y1, ref movingCurve.X1, ref uy, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CircleLineIntersectionVerticalDistanceUpwardExtended(ref movingCurve.X2, ref movingCurve.Y2, ref movingCurve.X2, ref uy, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CircleToCurveVerticalDistanceUpwardExtended(fixedCircle, movingCurve, ref c1, ref c2).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return fitInside ? list.Min() : list.Max();
	}

	private static double CircleToCurveVerticalDistanceUpwardExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(p1, p2);
		double num = LineHelper.LineAngleR(p1, p2, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		if (CircleHelper.CircleLineIntersects(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
		{
			return 0.0;
		}
		double y = movingCurve.CY - movingCurve.Radius - 1.0;
		double num2 = ((double_2 > double_4) ? double_3 : double_);
		double num3 = ((double_2 > double_4) ? double_4 : double_2);
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		int num4 = CurveLineIntersectionExtended(movingCurve, new LightLineParameter(num2, num3, num2, y), CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
		if (num4 == 0)
		{
			num2 = ((double_2 < double_4) ? double_3 : double_);
			num3 = ((double_2 < double_4) ? double_4 : double_2);
			num4 = CurveLineIntersectionExtended(movingCurve, new LightLineParameter(num2, num3, num2, y), CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
			if (num4 == 0)
			{
				return 0.0;
			}
		}
		if (num4 == 1)
		{
			return num3 - iP.YWhole;
		}
		return num3 - ((iP.YWhole > iP2.YWhole) ? iP.YWhole : iP2.YWhole);
	}

	public static CollisionStatus CircleCurveIntersectionOnly(CircleParameter fixedCircle, LightCurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		int num = CurveCircleIntersectionExtended(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		switch (num)
		{
		case 0:
			return collisionStatus;
		case 3:
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			return collisionStatus;
		default:
			collisionStatus.Intersection = ((num != -1) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside);
			return collisionStatus;
		}
	}

	public static CollisionStatus CircleCurveInsideIntersectionExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		int num = CurveCircleIntersectionExtended(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		switch (num)
		{
		case 0:
			return collisionStatus;
		case 3:
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			collisionStatus.CollisionRemovalDistanceY = extraDistance;
			return collisionStatus;
		default:
		{
			collisionStatus.Intersection = ((num != -1) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside);
			double num2 = CircleCurveInsideIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingCurve, ref c, ref c2, extraDistance);
			collisionStatus.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus;
		}
		}
	}

	private static double CircleCurveInsideIntersectionRemovalVerticalDistanceExtended(CircleParameter fixedCircle, LightCurveParameter movingCurve, ref UnitPoint p1, ref UnitPoint p2, double extraDistance)
	{
		double num = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, movingCurve, ref p1, ref p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				LightCurveParameter lightCurveParameter = new LightCurveParameter(movingCurve.CX, movingCurve.CY + num2, movingCurve.Radius, movingCurve.X1, movingCurve.Y1 + num2, movingCurve.X2, movingCurve.Y2 + num2, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
				UnitPoint c = UnitPoint.Empty;
				UnitPoint c2 = UnitPoint.Empty;
				int num3 = CurveCircleIntersectionExtended(lightCurveParameter, fixedCircle, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2);
				if (num3 < 1)
				{
					break;
				}
				double num4 = CircleCurveIntersectionRemovalVerticalDistanceExtended(fixedCircle, lightCurveParameter, ref c, ref c2);
				if (num4 > 0.0)
				{
					num += num4;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	public static int CircleLineIntersectionExtended(CircleParameter circle, LightLineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.X1, line.Y1, line.X2, line.Y2, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			ciP1 = new UnitPoint(double_, double_2);
			ciP2 = new UnitPoint(double_, double_2);
			if (!LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
			{
				return 0;
			}
			return 1;
		}
		ciP1 = new UnitPoint(double_, double_2);
		ciP2 = new UnitPoint(double_3, double_4);
		int num2 = 0;
		if (LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
		{
			num2++;
		}
		else
		{
			iP1 = iP2;
		}
		return num2 + (LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP2, ref tolerance) ? 1 : 0);
	}

	public static int CurveLineIntersectionExtended(LightCurveParameter curve, LightLineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, line.X1, line.Y1, line.X2, line.Y2, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			ciP1 = new UnitPoint(double_, double_2);
			ciP2 = new UnitPoint(double_, double_2);
			if (IsPointOnCurveExtended(curve, ref iP1, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
			{
				return 1;
			}
			return 0;
		}
		ciP1 = new UnitPoint(double_, double_2);
		ciP2 = new UnitPoint(double_3, double_4);
		int num2 = 0;
		if (IsPointOnCurveExtended(curve, ref iP1, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
		{
			num2++;
		}
		else
		{
			iP1 = iP2;
		}
		return num2 + ((IsPointOnCurveExtended(curve, ref iP2, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP2, ref tolerance)) ? 1 : 0);
	}

	public static int CurveLineIntersectionExtended(LightCurveParameter curve, LightLineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(curve.CX, curve.CY, curve.Radius, line.X1, line.Y1, line.X2, line.Y2, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (IsPointOnCurveExtended(curve, ref iP1, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
			{
				return 1;
			}
			return 0;
		}
		int num2 = 0;
		if (IsPointOnCurveExtended(curve, ref iP1, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP1, ref tolerance))
		{
			num2++;
		}
		else
		{
			iP1 = iP2;
		}
		return num2 + ((IsPointOnCurveExtended(curve, ref iP2, tolerance) && LineHelper.IsFloatingPointInLine(ref line.X1, ref line.Y1, ref line.X2, ref line.Y2, ref iP2, ref tolerance)) ? 1 : 0);
	}

	public static bool IsPointOnCurveExtended(LightCurveParameter curve, ref UnitPoint point, double tolerance)
	{
		double tx = point.XWhole;
		double ty = point.YWhole;
		bool result = IsPointOnCurveExtended(curve, ref tx, ref ty, tolerance);
		point.XWhole = tx;
		point.YWhole = ty;
		return result;
	}

	public static bool IsPointOnCurveExtended(LightCurveParameter curve, ref double tx, ref double ty, double tolerance)
	{
		double double_ = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(ref curve.CX, ref curve.CY, ref tx, ref ty, 0.0)).RoundToSmallPrecision();
		tolerance = ArcHelper.GetArcSweepAngle(curve.Radius, tolerance);
		return IsAngleOnCurve(curve.StartAngle, curve.EndAngle, curve.Direction, double_, tolerance);
	}

	public static IntersectionResult LineSegmentsIntersectExtended(ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref double double_6, ref double double_7, ref double double_8, ref double double_9)
	{
		float num = (float)double_0;
		float num2 = (float)double_1;
		float num3 = (float)double_2;
		float num4 = (float)double_3;
		float num5 = (float)double_4;
		float num6 = (float)double_5;
		float num7 = (float)double_6;
		float num8 = (float)double_7;
		float num9 = num4 - num2;
		float num10 = num7 - num5;
		float num11 = num3 - num;
		float num12 = num8 - num6;
		float num13 = num12 * num11 - num10 * num9;
		if (Math.Abs(num13) <= CommonConstants.LineIntersectionTestTolerance)
		{
			return IntersectionResult.Parallel;
		}
		float num14 = num2 - num6;
		float num15 = num - num5;
		float num16 = num10 * num14 - num12 * num15;
		float num17 = num11 * num14 - num9 * num15;
		float num18 = num16 / num13;
		float float_ = num17 / num13;
		if (!num18.LessThanInPrecision(0f, CommonConstants.LineIntersectionTolerance) && !num18.GreaterThanInPrecision(1f, CommonConstants.LineIntersectionTolerance) && !float_.LessThanInPrecision(0f, CommonConstants.LineIntersectionTolerance) && !float_.GreaterThanInPrecision(1f, CommonConstants.LineIntersectionTolerance))
		{
			double_8 = num + num18 * num11;
			double_9 = num2 + num18 * num9;
			return IntersectionResult.Intersection;
		}
		return IntersectionResult.NoIntersection;
	}

	public static IntersectionResult LineSegmentsIntersectExtended(LightLineParameter line1, LightLineParameter line2, ref double ix, ref double iy)
	{
		return LineSegmentsIntersectExtended(ref line1.X1, ref line1.Y1, ref line1.X2, ref line1.Y2, ref line2.X1, ref line2.Y1, ref line2.X2, ref line2.Y2, ref ix, ref iy);
	}

	public static int LineLineIntersectionExtended(LightLineParameter fixedLine, LightLineParameter movingLine, double tolerance, ref UnitPoint iP1)
	{
		double ix = 0.0;
		double iy = 0.0;
		switch (LineSegmentsIntersectExtended(fixedLine, movingLine, ref ix, ref iy))
		{
		case IntersectionResult.NoIntersection:
			return 0;
		case IntersectionResult.Parallel:
			if (!LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref movingLine.X1, ref movingLine.Y1, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref movingLine.X2, ref movingLine.Y2, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref fixedLine.X1, ref fixedLine.Y1, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref fixedLine.X2, ref fixedLine.Y2, ref tolerance))
			{
				return 0;
			}
			return 2;
		default:
			iP1 = new UnitPoint(ix, iy);
			if (LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref ix, ref iy, ref tolerance) && LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref ix, ref iy, ref tolerance))
			{
				return 1;
			}
			return 0;
		}
	}

	public static int CurveCurveIntersectionExtended(LightCurveParameter first, LightCurveParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
	{
		int num = 0;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num2 = CircleHelper.CircleCirlceIntersects(first.CX, first.CY, first.Radius, second.CX, second.CY, second.Radius, ref double_, ref double_2, ref double_3, ref double_4);
		if (num2 < 1)
		{
			return num;
		}
		if (num2 == 2)
		{
			if (IsPointOnCurveExtended(first, ref second.X1, ref second.Y1, tolerance))
			{
				return 3;
			}
			if (IsPointOnCurveExtended(first, ref second.X2, ref second.Y2, tolerance))
			{
				return 3;
			}
			if (IsPointOnCurveExtended(second, ref first.X1, ref first.Y1, tolerance))
			{
				return 3;
			}
			return 0;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		ciP1 = new UnitPoint(double_, double_2);
		ciP2 = new UnitPoint(double_3, double_4);
		if (IsPointOnCurveExtended(first, ref iP1, tolerance) && IsPointOnCurveExtended(second, ref iP1, tolerance))
		{
			num++;
		}
		if (iP1.IsEqual(iP2))
		{
			return num;
		}
		if (num == 0)
		{
			iP1 = iP2;
		}
		if (IsPointOnCurveExtended(first, ref iP2, tolerance) && IsPointOnCurveExtended(second, ref iP2, tolerance))
		{
			num++;
		}
		return num;
	}

	public static int CurveCircleIntersectionExtended(LightCurveParameter first, CircleParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint c1, ref UnitPoint c2)
	{
		int num = 0;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num2 = CircleHelper.CircleCirlceIntersects(first.CX, first.CY, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref double_, ref double_2, ref double_3, ref double_4);
		if (num2 < 1)
		{
			return num2;
		}
		if (num2 == 2)
		{
			return 3;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		c1 = new UnitPoint(double_, double_2);
		c2 = new UnitPoint(double_3, double_4);
		if (IsPointOnCurveExtended(first, ref double_, ref double_2, tolerance))
		{
			num++;
		}
		if (iP1.IsEqual(iP2))
		{
			return num;
		}
		if (num == 0)
		{
			iP1 = iP2;
		}
		if (IsPointOnCurveExtended(first, ref double_3, ref double_4, tolerance))
		{
			num++;
		}
		if (num == 0 && PointHelper.Distance(first.X1, first.Y1, second.CenterPoint.XWhole, second.CenterPoint.YWhole) < second.Radius)
		{
			return -1;
		}
		return num;
	}

	public static int CurveCircleIntersectionExtended_Backup_31Aug2011(LightCurveParameter first, CircleParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint c1, ref UnitPoint c2)
	{
		int num = 0;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num2 = CircleHelper.CircleCirlceIntersects(first.CX, first.CY, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref double_, ref double_2, ref double_3, ref double_4);
		if (num2 < 1)
		{
			return num2;
		}
		if (num2 == 2)
		{
			return 3;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		c1 = new UnitPoint(double_, double_2);
		c2 = new UnitPoint(double_3, double_4);
		if (IsPointOnCurveExtended(first, ref double_, ref double_2, tolerance))
		{
			num++;
		}
		if (iP1.IsEqual(iP2))
		{
			return num;
		}
		if (num == 0)
		{
			iP1 = iP2;
		}
		if (IsPointOnCurveExtended(first, ref double_3, ref double_4, tolerance))
		{
			num++;
		}
		return num;
	}

	public static double CircleCircleVerticalDistanceExtended(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, double double_1)
	{
		double x = Math.Abs(unitPoint_0.XWhole - unitPoint_1.XWhole);
		double num = Math.Sqrt(Math.Pow(unitPoint_0.XWhole - unitPoint_1.XWhole, 2.0) + Math.Pow(unitPoint_0.YWhole - unitPoint_1.YWhole, 2.0));
		double num2 = double_0 + double_1;
		if (num < num2)
		{
			double num3 = unitPoint_0.YWhole + Math.Abs(Math.Sqrt(Math.Pow(num2, 2.0) - Math.Pow(x, 2.0)));
			return num3 - unitPoint_1.YWhole;
		}
		return 0.0;
	}

	public static double CircleCircleVerticalDistanceExtended(ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5)
	{
		double x = Math.Abs(double_0 - double_3);
		double num = Math.Sqrt(Math.Pow(double_0 - double_3, 2.0) + Math.Pow(double_1 - double_4, 2.0));
		double num2 = double_2 + double_5;
		if (num < num2)
		{
			double num3 = double_1 + Math.Abs(Math.Sqrt(Math.Pow(num2, 2.0) - Math.Pow(x, 2.0)));
			return num3 - double_4;
		}
		return 0.0;
	}

	public static double CircleCircleVerticalDistanceExtended(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double x = Math.Abs(double_0 - double_3);
		double num = Math.Sqrt(Math.Pow(double_0 - double_3, 2.0) + Math.Pow(double_1 - double_4, 2.0));
		double num2 = double_2 + double_5;
		if (num < num2)
		{
			double num3 = double_1 + Math.Abs(Math.Sqrt(Math.Pow(num2, 2.0) - Math.Pow(x, 2.0)));
			return num3 - double_4;
		}
		return 0.0;
	}

	public static double CircleCircleVerticalDistanceExtended(ref double double_0, ref double double_1, ref double double_2, double double_3, double double_4, double double_5)
	{
		double x = Math.Abs(double_0 - double_3);
		double num = Math.Sqrt(Math.Pow(double_0 - double_3, 2.0) + Math.Pow(double_1 - double_4, 2.0));
		double num2 = double_2 + double_5;
		if (num < num2)
		{
			double num3 = double_1 + Math.Abs(Math.Sqrt(Math.Pow(num2, 2.0) - Math.Pow(x, 2.0)));
			return num3 - double_4;
		}
		return 0.0;
	}

	public static double CircleCircleVerticalDistanceExtended(double double_0, double double_1, double double_2, ref double double_3, ref double double_4, ref double double_5)
	{
		double x = Math.Abs(double_0 - double_3);
		double num = Math.Sqrt(Math.Pow(double_0 - double_3, 2.0) + Math.Pow(double_1 - double_4, 2.0));
		double num2 = double_2 + double_5;
		if (num < num2)
		{
			double num3 = double_1 + Math.Abs(Math.Sqrt(Math.Pow(num2, 2.0) - Math.Pow(x, 2.0)));
			return num3 - double_4;
		}
		return 0.0;
	}

	public static double CircleInsideRemovalVerticalDistanceExtended(CircleParameter fixedShape, List<IShapeParameter> lineCurveList)
	{
		double y = fixedShape.CenterPoint.YWhole + fixedShape.Radius + 1.0;
		IShapeParameter shapeParameter = lineCurveList[0];
		UnitPoint unitPoint;
		if (shapeParameter is LightLineParameter)
		{
			LightLineParameter lightLineParameter = shapeParameter as LightLineParameter;
			unitPoint = lightLineParameter.GetLowerPoint();
		}
		else
		{
			LightCurveParameter lightCurveParameter = shapeParameter as LightCurveParameter;
			unitPoint = lightCurveParameter.GetLowerPoint();
		}
		for (int i = 1; i < lineCurveList.Count; i++)
		{
			shapeParameter = lineCurveList[i];
			if (shapeParameter is LightLineParameter)
			{
				LightLineParameter lightLineParameter2 = shapeParameter as LightLineParameter;
				UnitPoint lowerPoint = lightLineParameter2.GetLowerPoint();
				if (unitPoint.YWhole > lowerPoint.YWhole)
				{
					unitPoint = lowerPoint;
				}
			}
			else
			{
				LightCurveParameter lightCurveParameter2 = shapeParameter as LightCurveParameter;
				UnitPoint lowerPoint2 = lightCurveParameter2.GetLowerPoint();
				if (unitPoint.YWhole > lowerPoint2.YWhole)
				{
					unitPoint = lowerPoint2;
				}
			}
		}
		CollisionStatus collisionStatus = CircleLineIntersectionExtended(fixedShape, new LightLineParameter(unitPoint.XWhole, unitPoint.YWhole, unitPoint.XWhole, y), 1.0);
		return collisionStatus.CollisionRemovalDistanceY;
	}

	public static double LineCurveInsideRemovalVerticalDistanceExtended(List<IShapeParameter> lineCurveList, CircleParameter movingShape)
	{
		double y = movingShape.CenterPoint.YWhole - movingShape.Radius - 1.0;
		IShapeParameter shapeParameter = lineCurveList[0];
		UnitPoint unitPoint;
		if (shapeParameter is LightLineParameter)
		{
			LightLineParameter lightLineParameter = shapeParameter as LightLineParameter;
			unitPoint = lightLineParameter.GetUpperPoint();
		}
		else
		{
			LightCurveParameter lightCurveParameter = shapeParameter as LightCurveParameter;
			unitPoint = lightCurveParameter.GetUpperPoint();
		}
		for (int i = 1; i < lineCurveList.Count; i++)
		{
			shapeParameter = lineCurveList[i];
			if (shapeParameter is LightLineParameter)
			{
				LightLineParameter lightLineParameter2 = shapeParameter as LightLineParameter;
				UnitPoint upperPoint = lightLineParameter2.GetUpperPoint();
				if (unitPoint.YWhole < upperPoint.YWhole)
				{
					unitPoint = upperPoint;
				}
			}
			else
			{
				LightCurveParameter lightCurveParameter2 = shapeParameter as LightCurveParameter;
				UnitPoint upperPoint2 = lightCurveParameter2.GetUpperPoint();
				if (unitPoint.YWhole < upperPoint2.YWhole)
				{
					unitPoint = upperPoint2;
				}
			}
		}
		CollisionStatus collisionStatus = LineCircleIntersectionExtended(new LightLineParameter(unitPoint.XWhole, unitPoint.YWhole, unitPoint.XWhole, y), movingShape, 1.0);
		return collisionStatus.CollisionRemovalDistanceY;
	}

	private static UnitPoint smethod_0(IEnumerable<IShapeParameter> ienumerable_0)
	{
		IEnumerable<UnitPoint> source = ienumerable_0.Select(CalculateLowestPointOfObjectExtended);
		double double_0 = source.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole);
		return source.First((UnitPoint unitPoint_0) => unitPoint_0.YWhole == double_0);
	}

	public static UnitPoint CalculateLowestPointOfObjectExtended(IShapeParameter shape)
	{
		if (shape is LightLineParameter)
		{
			return (shape as LightLineParameter).GetLowerPoint();
		}
		if (shape is LightCurveParameter)
		{
			return (shape as LightCurveParameter).GetLowerPoint();
		}
		if (shape is CircleParameter)
		{
			CircleParameter circleParameter = shape as CircleParameter;
			return new UnitPoint(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole - circleParameter.Radius);
		}
		UnitPoint result = shape.Points[0];
		UnitPoint result2 = shape.Points[shape.Points.Length - 1];
		if (!(result.YWhole > result2.YWhole))
		{
			return result;
		}
		return result2;
	}

	public static double LineCurveLineCurveInsideRemovalVerticalDistanceExtended(IEnumerable<IShapeParameter> ienumerable_0, IEnumerable<IShapeParameter> ienumerable_1, double double_0, double double_1)
	{
		List<double> list = new List<double>();
		UnitPoint unitPoint = smethod_0(ienumerable_1);
		LightLineParameter movingLine = new LightLineParameter(unitPoint.XWhole, unitPoint.YWhole, unitPoint.XWhole, double_0 + 1.0);
		foreach (IShapeParameter item in ienumerable_0)
		{
			if (item is LightLineParameter)
			{
				CollisionStatus collisionStatus = LineLineIntersectionExtended(item as LightLineParameter, movingLine, double_1);
				if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection && collisionStatus.CollisionRemovalDistanceY > 0.0)
				{
					list.Add(collisionStatus.CollisionRemovalDistanceY);
				}
			}
			else if (item is LightCurveParameter)
			{
				CollisionStatus collisionStatus2 = CurveLineIntersectionExtended(item as LightCurveParameter, movingLine, double_1);
				if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection && collisionStatus2.CollisionRemovalDistanceY > 0.0)
				{
					list.Add(collisionStatus2.CollisionRemovalDistanceY);
				}
			}
		}
		if (list.Count <= 0)
		{
			return 0.0;
		}
		return list.Min();
	}

	public static bool IsValidLineCurveIntersetionExtended(LightLineParameter line, LightCurveParameter curve, double tolerance)
	{
		double num = CommonConstants.IntersectionTestTolerance;
		if (num > tolerance)
		{
			num = tolerance;
		}
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		int num2 = CurveLineIntersectionExtended(curve, line, num, ref iP, ref iP2);
		if (num2 == 0)
		{
			return true;
		}
		if (PointHelper.Distance(iP, iP2) <= tolerance)
		{
			num2 = 1;
		}
		if (IsObjectsAreConnectedAtIntersectingPoint(curve, line, iP, tolerance))
		{
			iP = iP2;
			num2--;
		}
		if (num2 == 1 && IsObjectsAreConnectedAtIntersectingPoint(curve, line, iP, tolerance))
		{
			iP = iP2;
			num2--;
		}
		switch (num2)
		{
		case 0:
			return true;
		case 1:
			if (PointHelper.Distance(curve.X1, curve.Y1, iP.XWhole, iP.YWhole) <= tolerance || PointHelper.Distance(curve.X2, curve.Y2, iP.XWhole, iP.YWhole) <= tolerance || PointHelper.Distance(line.X1, line.Y1, iP.XWhole, iP.YWhole) <= tolerance || PointHelper.Distance(line.X2, line.Y2, iP.XWhole, iP.YWhole) <= tolerance)
			{
				return true;
			}
			break;
		}
		if (!(PointHelper.Distance(curve.X1, curve.Y1, line.X1, line.Y1) <= tolerance) && PointHelper.Distance(curve.X1, curve.Y1, line.X2, line.Y2) > tolerance)
		{
			return false;
		}
		if (!(PointHelper.Distance(curve.X2, curve.Y2, line.X1, line.Y1) <= tolerance))
		{
			return PointHelper.Distance(curve.X2, curve.Y2, line.X2, line.Y2) <= tolerance;
		}
		return true;
	}

	public static bool IsValidCurveCurveIntersectionExtended(LightCurveParameter first, LightCurveParameter second, double tolerance)
	{
		double num = CommonConstants.IntersectionTestTolerance;
		if (num > tolerance)
		{
			num = tolerance;
		}
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		int num2 = CurveCurveIntersectionExtended(first, second, num, ref iP, ref iP2, ref ciP, ref ciP2);
		switch (num2)
		{
		case 0:
			return true;
		case 3:
			return true;
		default:
		{
			if (IsObjectsAreConnectedAtIntersectingPoint(first, second, iP, tolerance))
			{
				iP = iP2;
				num2--;
			}
			if (num2 == 1 && IsObjectsAreConnectedAtIntersectingPoint(first, second, iP2, tolerance))
			{
				iP = iP2;
				num2--;
			}
			if (num2 == 0)
			{
				return true;
			}
			UnitPoint unitPoint = LineHelper.LineMidpointWhole(ciP, ciP2);
			double num3 = LineHelper.LineAngleR(ciP, ciP2, 0.0);
			UnitPoint p = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num3 + Math.PI / 2.0, 1.0, bool_0: false);
			LightLineParameter line = new LightLineParameter(unitPoint, p);
			UnitPoint iP3 = UnitPoint.Empty;
			UnitPoint iP4 = UnitPoint.Empty;
			UnitPoint ciP3 = UnitPoint.Empty;
			UnitPoint ciP4 = UnitPoint.Empty;
			CircleParameter circle = new CircleParameter(new UnitPoint(first.CX, first.CY), first.Radius);
			CircleLineIntersectionExtended(circle, line, tolerance, ref iP3, ref iP4, ref ciP3, ref ciP4);
			UnitPoint unitPoint_ = ((PointHelper.Distance(unitPoint, iP3) < PointHelper.Distance(unitPoint, iP4)) ? iP3 : iP4);
			CircleParameter circle2 = new CircleParameter(new UnitPoint(second.CX, second.CY), second.Radius);
			CircleLineIntersectionExtended(circle2, line, tolerance, ref iP3, ref iP4, ref ciP3, ref ciP4);
			UnitPoint unitPoint_2 = ((PointHelper.Distance(unitPoint, iP3) < PointHelper.Distance(unitPoint, iP4)) ? iP3 : iP4);
			UnitPoint unitPoint_3 = ((PointHelper.Distance(first.X1, first.Y1, iP.XWhole, iP.YWhole) < PointHelper.Distance(first.X2, first.Y2, iP.XWhole, iP.YWhole)) ? new UnitPoint(first.X1, first.Y1) : new UnitPoint(first.X2, first.Y2));
			UnitPoint unitPoint2 = ((PointHelper.Distance(second.X1, second.Y1, iP.XWhole, iP.YWhole) < PointHelper.Distance(second.X2, second.Y2, iP.XWhole, iP.YWhole)) ? new UnitPoint(second.X1, second.Y1) : new UnitPoint(second.X2, second.Y2));
			double num4 = PointHelper.Distance(unitPoint_3, unitPoint2);
			double num5 = PointHelper.Distance(unitPoint_3, iP);
			double num6 = PointHelper.Distance(unitPoint2, iP);
			double num7 = PointHelper.Distance(unitPoint_, iP);
			double num8 = PointHelper.Distance(unitPoint_2, iP);
			if (num7 < num5 && num8 < num6)
			{
				if (num7 < tolerance && num8 < tolerance)
				{
					return true;
				}
				return false;
			}
			double num9 = ((num5 > num6) ? num6 : num5);
			double num10 = ((num4 > num9) ? num4 : num9);
			if (num2 == 1)
			{
				double num11 = ((num10 < num9) ? num10 : num9);
				return num11 - tolerance <= tolerance;
			}
			UnitPoint unitPoint_4 = ((PointHelper.Distance(first.X1, first.Y1, iP2.XWhole, iP2.YWhole) < PointHelper.Distance(first.X2, first.Y2, iP2.XWhole, iP2.YWhole)) ? new UnitPoint(first.X1, first.Y1) : new UnitPoint(first.X2, first.Y2));
			UnitPoint unitPoint3 = ((PointHelper.Distance(second.X1, second.Y1, iP2.XWhole, iP2.YWhole) < PointHelper.Distance(second.X2, second.Y2, iP2.XWhole, iP2.YWhole)) ? new UnitPoint(second.X1, second.Y1) : new UnitPoint(second.X2, second.Y2));
			double num12 = PointHelper.Distance(unitPoint_4, unitPoint3);
			double num13 = PointHelper.Distance(unitPoint_4, iP2);
			double num14 = PointHelper.Distance(unitPoint3, iP2);
			if (num7 < num13 && num8 < num14)
			{
				if (num7 < tolerance)
				{
					return num8 < tolerance;
				}
				return false;
			}
			num9 = ((num13 > num14) ? num14 : num13);
			double num15 = ((num12 > num9) ? num12 : num9);
			if (num10 <= tolerance)
			{
				return num15 <= tolerance;
			}
			return false;
		}
		}
	}

	public static bool IsValidLineLineIntersectionExtended(LightLineParameter first, LightLineParameter second, double tolerance)
	{
		double num = CommonConstants.IntersectionTestTolerance;
		if (num > tolerance)
		{
			num = tolerance;
		}
		UnitPoint iP = UnitPoint.Empty;
		switch (CloseShapeLineLineIntersectionExtended(first, second, num, ref iP))
		{
		case 0:
			return true;
		case 2:
		{
			LineParameter line = new LineParameter(new UnitPoint(first.X1, first.Y1), new UnitPoint(first.X2, first.Y2));
			LineParameter line2 = new LineParameter(new UnitPoint(second.X1, second.Y1), new UnitPoint(second.X2, second.Y2));
			if (LineHelper.IsLinesOverlapping(line, line2) != CommonEnums.LineOverLapType.NoOverlap)
			{
				return false;
			}
			return true;
		}
		default:
			if (!(PointHelper.Distance(first.X1, first.Y1, second.X1, second.Y1) <= tolerance) && !(PointHelper.Distance(first.X1, first.Y1, second.X2, second.Y2) <= tolerance) && !(PointHelper.Distance(first.X2, first.Y2, second.X1, second.Y1) <= tolerance))
			{
				return PointHelper.Distance(first.X2, first.Y2, second.X2, second.Y2) <= tolerance;
			}
			return true;
		}
	}

	public static bool IsObjectsAreConnectedAtIntersectingPoint(IShapeParameter first, IShapeParameter second, UnitPoint pointToCheck, double tolerance)
	{
		UnitPoint unitPoint = first.Points.First();
		UnitPoint unitPoint2 = first.Points.Last();
		UnitPoint unitPoint3 = second.Points.First();
		UnitPoint unitPoint4 = second.Points.Last();
		if ((!unitPoint.IsConnected(pointToCheck, tolerance) && !unitPoint2.IsConnected(pointToCheck, tolerance)) || (!unitPoint3.IsConnected(pointToCheck, tolerance) && !unitPoint4.IsConnected(pointToCheck, tolerance)))
		{
			return false;
		}
		return true;
	}

	public static IntersectionResult CloseShapeLineSegmentsIntersectExtended(ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref double double_6, ref double double_7, ref double double_8, ref double double_9)
	{
		float num = (float)double_0;
		float num2 = (float)double_1;
		float num3 = (float)double_2;
		float num4 = (float)double_3;
		float num5 = (float)double_4;
		float num6 = (float)double_5;
		float num7 = (float)double_6;
		float num8 = (float)double_7;
		float num9 = num4 - num2;
		float num10 = num7 - num5;
		float num11 = num3 - num;
		float num12 = num8 - num6;
		float num13 = num12 * num11 - num10 * num9;
		if (Math.Abs(num13) <= CommonConstants.CloseShapeLineIntersectionTestTolerance)
		{
			return IntersectionResult.Parallel;
		}
		float num14 = num2 - num6;
		float num15 = num - num5;
		float num16 = num10 * num14 - num12 * num15;
		float num17 = num11 * num14 - num9 * num15;
		float num18 = num16 / num13;
		float float_ = num17 / num13;
		if (!num18.LessThanInPrecision(0f, CommonConstants.CloseShapeLineIntersectionTestTolerance) && !num18.GreaterThanInPrecision(0.99f, CommonConstants.CloseShapeLineIntersectionTestTolerance) && !float_.LessThanInPrecision(0f, CommonConstants.CloseShapeLineIntersectionTestTolerance) && !float_.GreaterThanInPrecision(0.99f, CommonConstants.CloseShapeLineIntersectionTestTolerance))
		{
			double_8 = num + num18 * num11;
			double_9 = num2 + num18 * num9;
			return IntersectionResult.Intersection;
		}
		return IntersectionResult.NoIntersection;
	}

	public static IntersectionResult CloseShapeLineSegmentsIntersectExtended(LightLineParameter line1, LightLineParameter line2, ref double ix, ref double iy)
	{
		return CloseShapeLineSegmentsIntersectExtended(ref line1.X1, ref line1.Y1, ref line1.X2, ref line1.Y2, ref line2.X1, ref line2.Y1, ref line2.X2, ref line2.Y2, ref ix, ref iy);
	}

	public static int CloseShapeLineLineIntersectionExtended(LightLineParameter fixedLine, LightLineParameter movingLine, double tolerance, ref UnitPoint iP1)
	{
		double ix = 0.0;
		double iy = 0.0;
		switch (CloseShapeLineSegmentsIntersectExtended(fixedLine, movingLine, ref ix, ref iy))
		{
		case IntersectionResult.NoIntersection:
			return 0;
		case IntersectionResult.Parallel:
			if (!LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref movingLine.X1, ref movingLine.Y1, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref fixedLine.X1, ref fixedLine.Y1, ref fixedLine.X2, ref fixedLine.Y2, ref movingLine.X2, ref movingLine.Y2, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref fixedLine.X1, ref fixedLine.Y1, ref tolerance) && !LineHelper.IsFloatingPointInLine(ref movingLine.X1, ref movingLine.Y1, ref movingLine.X2, ref movingLine.Y2, ref fixedLine.X2, ref fixedLine.Y2, ref tolerance))
			{
				return 0;
			}
			return 2;
		default:
			iP1 = new UnitPoint(ix, iy);
			return 1;
		}
	}

	public static CollisionStatus LineCurveIntersection(LineParameter fixedLine, CurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersection(movingCurve, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return collisionStatus2;
		}
		collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		double num = LineCurveIntersectionRemovalVerticalDistance(fixedLine, movingCurve, ciP, ciP2, extraDistance);
		collisionStatus2.CollisionRemovalDistanceY = num + extraDistance;
		return collisionStatus2;
	}

	private static double LineCurveIntersectionRemovalVerticalDistance(LineParameter fixedLine, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = LineCurveIntersectionRemovalVerticalDistance(fixedLine, movingCurve, p1, p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint centerPoint = new UnitPoint(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + num2);
				CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CurveLineIntersection(curveParameter, fixedLine, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = LineCurveIntersectionRemovalVerticalDistance(fixedLine, curveParameter, ciP, ciP2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double LineCurveIntersectionRemovalVerticalDistance(LineParameter fixedLine, CurveParameter movingCurve, UnitPoint c1, UnitPoint c2)
	{
		List<double> list = new List<double>();
		double num = ((fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole);
		double num2 = movingCurve.CenterPoint.YWhole - movingCurve.Radius;
		double num3 = ((fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole);
		double num4 = movingCurve.CenterPoint.Y + movingCurve.Radius;
		double double_ = ((num3 > num4) ? num3 : num4) + 1.0;
		double double_2 = ((num < num2) ? num : num2) - 1.0;
		UnitPoint unitPoint = new UnitPoint(movingCurve.StartPoint.XWhole, double_);
		double num5 = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingCurve.StartPoint, unitPoint).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(movingCurve.EndPoint.XWhole, double_);
		num5 = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingCurve.EndPoint, unitPoint).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(fixedLine.StartPoint.XWhole, double_2);
		num5 = LineCurveIntersectionVerticalDistanceDownward(fixedLine.StartPoint, unitPoint, movingCurve, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(fixedLine.EndPoint.XWhole, double_2);
		num5 = LineCurveIntersectionVerticalDistanceDownward(fixedLine.EndPoint, unitPoint, movingCurve, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineCurvePerpendicularVerticalDistanceUpward(fixedLine, movingCurve, c1, c2).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.Max();
	}

	public static double LineCurveIntersectionVerticalDistanceDownward(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CurveParameter curve, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint unitPoint = new UnitPoint(double_, double_2);
		UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, tolerance))
			{
				return verticalLineUpperPoint.YWhole - unitPoint.YWhole;
			}
			return 0.0;
		}
		if (IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, tolerance))
		{
			if (IsPointOnCurve(curve, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint2, tolerance))
			{
				if (!(unitPoint.YWhole < unitPoint2.YWhole))
				{
					return verticalLineUpperPoint.YWhole - unitPoint2.YWhole;
				}
				return verticalLineUpperPoint.YWhole - unitPoint.YWhole;
			}
			return verticalLineUpperPoint.YWhole - unitPoint.YWhole;
		}
		if (IsPointOnCurve(curve, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint2, tolerance))
		{
			return verticalLineUpperPoint.YWhole - unitPoint2.YWhole;
		}
		return 0.0;
	}

	public static double LineCurvePerpendicularVerticalDistanceUpward(LineParameter line, CurveParameter curve, UnitPoint ip1, UnitPoint ip2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
		double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		CircleHelper.CircleLineIntersects(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		UnitPoint unitPoint3 = ((double_2 < double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4));
		if (ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, unitPoint3, 1.0, curve.Direction))
		{
			double double_5 = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
			UnitPoint unitPoint4 = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint3, new UnitPoint(unitPoint3.XWhole, double_5));
			if (!unitPoint4.IsEmpty)
			{
				return unitPoint4.YWhole - unitPoint3.YWhole;
			}
		}
		return 0.0;
	}

	public static CollisionStatus LineCircleIntersection(LineParameter fixedLine, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CircleLineIntersection(movingCircle, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (CircleHelper.IsPointInsideCircle(movingCircle, fixedLine.StartPoint))
			{
				collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			}
			return collisionStatus2;
		}
		collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		double num = LineCircleIntersectionRemovalVerticalDistance(fixedLine, movingCircle, ciP, ciP2, extraDistance);
		collisionStatus2.CollisionRemovalDistanceY = num + extraDistance;
		return collisionStatus2;
	}

	private static double LineCircleIntersectionRemovalVerticalDistance(LineParameter fixedLine, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = LineCircleIntersectionRemovalVerticalDistance(fixedLine, movingCircle, p1, p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p3 = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
				CircleParameter circleParameter = new CircleParameter(p3, movingCircle.Radius);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CircleLineIntersection(circleParameter, fixedLine, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = LineCircleIntersectionRemovalVerticalDistance(fixedLine, circleParameter, ciP, ciP2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double LineCircleIntersectionRemovalVerticalDistance(LineParameter fixedLine, CircleParameter movingCircle, UnitPoint c1, UnitPoint c2)
	{
		List<double> list = new List<double>();
		double num = ((fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole);
		double num2 = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
		double double_ = ((num < num2) ? num : num2) - 1.0;
		UnitPoint verticalLineLowerPoint = new UnitPoint(fixedLine.StartPoint.XWhole, double_);
		double num3 = LineCircleMaxVerticalDistanceDownward(fixedLine.StartPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		verticalLineLowerPoint = new UnitPoint(fixedLine.EndPoint.XWhole, double_);
		num3 = LineCircleMaxVerticalDistanceDownward(fixedLine.EndPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = LineCirclePerpendicularVerticalDistanceUpward(fixedLine, movingCircle, c1, c2).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.Max();
	}

	public static double LineCircleMaxVerticalDistanceDownward(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CircleParameter movingCircle)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint unitPoint_ = new UnitPoint(double_, double_2);
		UnitPoint unitPoint_2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (!LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, CommonConstants.IntersectionTestTolerance))
			{
				return 0.0;
			}
			return verticalLineUpperPoint.YWhole - unitPoint_.YWhole;
		}
		if (LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, CommonConstants.IntersectionTestTolerance))
		{
			if (LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, CommonConstants.IntersectionTestTolerance))
			{
				if (!(unitPoint_.YWhole < unitPoint_2.YWhole))
				{
					return verticalLineUpperPoint.YWhole - unitPoint_2.YWhole;
				}
				return verticalLineUpperPoint.YWhole - unitPoint_.YWhole;
			}
			return verticalLineUpperPoint.YWhole - unitPoint_.YWhole;
		}
		if (!LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, CommonConstants.IntersectionTestTolerance))
		{
			return 0.0;
		}
		return verticalLineUpperPoint.YWhole - unitPoint_2.YWhole;
	}

	public static double LineCirclePerpendicularVerticalDistanceUpward(LineParameter line, CircleParameter circle, UnitPoint ip1, UnitPoint ip2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
		double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		UnitPoint unitPoint_ = ((double_2 < double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4));
		double double_5 = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
		UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint_, new UnitPoint(unitPoint_.XWhole, double_5));
		if (!unitPoint3.IsEmpty)
		{
			return unitPoint3.YWhole - unitPoint_.YWhole;
		}
		return 0.0;
	}

	public static CollisionStatus LineLineIntersection(LineParameter fixedLine, LineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		switch (LineLineIntersection(movingLine, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP))
		{
		case 0:
			return collisionStatus2;
		case 2:
			if (fixedLine.StartPoint.XWhole.AbsoluteEqualsInPrecision(fixedLine.EndPoint.XWhole, CommonConstants.IntersectionTestTolerance))
			{
				double num2 = ((movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole);
				double num3 = ((fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole);
				double num4 = num3 - num2;
				collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
				collisionStatus2.CollisionRemovalDistanceY = num4 + extraDistance;
				return collisionStatus2;
			}
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			collisionStatus2.CollisionRemovalDistanceY = extraDistance;
			return collisionStatus2;
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			double num = LineLineIntersectionRemovalVerticalDistance(fixedLine, movingLine);
			collisionStatus2.CollisionRemovalDistanceY = num + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double LineLineIntersectionRemovalVerticalDistance(LineParameter fixedLine, LineParameter movingLine)
	{
		List<double> list = new List<double>();
		double num = ((fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole);
		double num2 = ((movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole);
		double num3 = ((fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole);
		double num4 = ((movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole);
		double double_ = ((num3 > num4) ? num3 : num4) + 1.0;
		double double_2 = ((num < num2) ? num : num2) - 1.0;
		UnitPoint unitPoint = new UnitPoint(movingLine.StartPoint.XWhole, double_);
		double num5 = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingLine.StartPoint, unitPoint).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(movingLine.EndPoint.XWhole, double_);
		num5 = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingLine.EndPoint, unitPoint).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(fixedLine.StartPoint.XWhole, double_2);
		num5 = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedLine.StartPoint, unitPoint).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(fixedLine.EndPoint.XWhole, double_2);
		num5 = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedLine.EndPoint, unitPoint).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.Max();
	}

	private static double LineLineIntersectionVerticalDistanceUpward(LineParameter fixedLine, UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint)
	{
		UnitPoint unitPoint = LineHelper.LinesIntersectPoint(fixedLine.StartPoint, fixedLine.EndPoint, verticalLineLowerPoint, verticalLineUpperPoint);
		if (unitPoint.IsEmpty)
		{
			return 0.0;
		}
		return unitPoint.YWhole - verticalLineLowerPoint.YWhole;
	}

	private static double LineLineIntersectionVerticalDistanceDownward(LineParameter movingLine, UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint)
	{
		UnitPoint unitPoint = LineHelper.LinesIntersectPoint(movingLine.StartPoint, movingLine.EndPoint, verticalLineUpperPoint, verticalLineLowerPoint);
		if (unitPoint.IsEmpty)
		{
			return 0.0;
		}
		return verticalLineUpperPoint.YWhole - unitPoint.YWhole;
	}

	public static CollisionStatus CircleLineIntersection(CircleParameter fixedCircle, LineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CircleLineIntersection(fixedCircle, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (CircleHelper.IsPointInsideCircle(fixedCircle, movingLine.StartPoint))
			{
				collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			}
			return collisionStatus2;
		}
		collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		double num = CircleLineIntersectionRemovalVerticalDistance(fixedCircle, movingLine, ciP, ciP2, extraDistance);
		collisionStatus2.CollisionRemovalDistanceY = num + extraDistance;
		return collisionStatus2;
	}

	private static double CircleLineIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, LineParameter movingLine, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = CircleLineIntersectionRemovalVerticalDistance(fixedCircle, movingLine, p1, p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				LineParameter lineParameter = new LineParameter(new UnitPoint(movingLine.StartPoint.XWhole, movingLine.StartPoint.YWhole + num2), new UnitPoint(movingLine.EndPoint.XWhole, movingLine.EndPoint.YWhole + num2));
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CircleLineIntersection(fixedCircle, lineParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = CircleLineIntersectionRemovalVerticalDistance(fixedCircle, lineParameter, p1, p2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CircleLineIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, LineParameter movingLine, UnitPoint c1, UnitPoint c2)
	{
		List<double> list = new List<double>();
		double num = ((movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole);
		double num2 = fixedCircle.CenterPoint.Y + fixedCircle.Radius;
		double double_ = ((num > num2) ? num : num2) + 1.0;
		UnitPoint verticalLineUpperPoint = new UnitPoint(movingLine.StartPoint.XWhole, double_);
		double num3 = CircleLineIntersectionVerticalDistanceUpward(movingLine.StartPoint, verticalLineUpperPoint, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		verticalLineUpperPoint = new UnitPoint(movingLine.EndPoint.XWhole, double_);
		num3 = CircleLineIntersectionVerticalDistanceUpward(movingLine.EndPoint, verticalLineUpperPoint, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CircleLinePerpendicularVerticalDistanceDownward(fixedCircle, movingLine, c1, c2).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.Min();
	}

	public static double CircleLineIntersectionVerticalDistanceUpward(UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint, CircleParameter circle, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint unitPoint_ = new UnitPoint(double_, double_2);
		UnitPoint unitPoint_2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (!LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, tolerance))
			{
				return 0.0;
			}
			return unitPoint_.YWhole - verticalLineLowerPoint.YWhole;
		}
		if (LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, tolerance))
		{
			if (LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, tolerance))
			{
				if (!(unitPoint_.YWhole < unitPoint_2.YWhole))
				{
					return unitPoint_2.YWhole - verticalLineLowerPoint.YWhole;
				}
				return unitPoint_.YWhole - verticalLineLowerPoint.YWhole;
			}
			return unitPoint_.YWhole - verticalLineLowerPoint.YWhole;
		}
		if (!LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, tolerance))
		{
			return 0.0;
		}
		return unitPoint_2.YWhole - verticalLineLowerPoint.YWhole;
	}

	public static double CircleLinePerpendicularVerticalDistanceDownward(CircleParameter circle, LineParameter line, UnitPoint ip1, UnitPoint ip2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
		double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		UnitPoint unitPoint_ = ((double_2 > double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4));
		double double_5 = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
		UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint_, new UnitPoint(unitPoint_.XWhole, double_5));
		if (!unitPoint3.IsEmpty)
		{
			return unitPoint_.YWhole - unitPoint3.YWhole;
		}
		return 0.0;
	}

	public static CollisionStatus CircleCurveIntersection(CircleParameter fixedCircle, CurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		int num = CurveCircleIntersection(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		switch (num)
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			if (num == 3)
			{
				collisionStatus2.CollisionRemovalDistanceY = extraDistance;
				return collisionStatus2;
			}
			double num2 = CircleCurveIntersectionRemovalVerticalDistance(fixedCircle, movingCurve, c, c2, extraDistance);
			collisionStatus2.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double CircleCurveIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = CircleCurveIntersectionRemovalVerticalDistance(fixedCircle, movingCurve, p1, p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint centerPoint = new UnitPoint(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + num2);
				CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
				UnitPoint c = UnitPoint.Empty;
				UnitPoint c2 = UnitPoint.Empty;
				if (CurveCircleIntersection(curveParameter, fixedCircle, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2) == 0)
				{
					break;
				}
				double num3 = CircleCurveIntersectionRemovalVerticalDistance(fixedCircle, curveParameter, c, c2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CircleCurveIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint c1, UnitPoint c2)
	{
		bool fitInside = movingCurve.FitInside;
		List<double> list = new List<double>();
		double num = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius;
		double num2 = movingCurve.CenterPoint.YWhole + movingCurve.Radius;
		double double_ = ((num > num2) ? num : num2) + 1.0;
		UnitPoint verticalLineUpperPoint = new UnitPoint(movingCurve.StartPoint.XWhole, double_);
		double num3 = CircleLineIntersectionVerticalDistanceUpward(movingCurve.StartPoint, verticalLineUpperPoint, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		verticalLineUpperPoint = new UnitPoint(movingCurve.EndPoint.XWhole, double_);
		num3 = CircleLineIntersectionVerticalDistanceUpward(movingCurve.EndPoint, verticalLineUpperPoint, fixedCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CircleToCurveVerticalDistanceUpward(fixedCircle, movingCurve, c1, c2).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return fitInside ? list.Min() : list.Max();
	}

	private static double CircleToCurveVerticalDistanceUpward(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(p1, p2);
		double num = LineHelper.LineAngleR(p1, p2, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		if (CircleHelper.CircleLineIntersects(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
		{
			return 0.0;
		}
		double double_5 = movingCurve.CenterPoint.YWhole - movingCurve.Radius - 1.0;
		UnitPoint p3 = ((double_2 > double_4) ? new UnitPoint(double_3, double_4) : new UnitPoint(double_, double_2));
		UnitPoint p4 = new UnitPoint(p3.XWhole, double_5);
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		int num2 = CurveLineIntersection(movingCurve, new LineParameter(p3, p4), CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
		if (num2 == 0)
		{
			p3 = ((double_2 < double_4) ? new UnitPoint(double_3, double_4) : new UnitPoint(double_, double_2));
			num2 = CurveLineIntersection(movingCurve, new LineParameter(P2: new UnitPoint(p3.XWhole, double_5), P1: p3), CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
			if (num2 == 0)
			{
				return 0.0;
			}
		}
		if (num2 == 1)
		{
			return p3.YWhole - iP.YWhole;
		}
		return p3.YWhole - ((iP.YWhole > iP2.YWhole) ? iP.YWhole : iP2.YWhole);
	}

	public static CollisionStatus CircleCircleIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint p = UnitPoint.Empty;
		UnitPoint p2 = UnitPoint.Empty;
		switch (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2))
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle, p, p2, extraDistance);
			collisionStatus2.CollisionRemovalDistanceY = num + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double CircleCircleIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p3 = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
				CircleParameter movingCircle2 = new CircleParameter(p3, movingCircle.Radius);
				if (CircleCircleIntersection(fixedCircle, movingCircle2, ref p1, ref p2) == 0)
				{
					break;
				}
				double num3 = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CircleCircleIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle)
	{
		if (fixedCircle.FitInside && !(fixedCircle.Radius <= movingCircle.Radius) && movingCircle.CenterPoint.YWhole <= fixedCircle.CenterPoint.YWhole)
		{
			double num = fixedCircle.CenterPoint.XWhole - fixedCircle.Radius;
			double num2 = fixedCircle.CenterPoint.XWhole + fixedCircle.Radius;
			double num3 = movingCircle.CenterPoint.XWhole - movingCircle.Radius;
			double num4 = movingCircle.CenterPoint.XWhole + movingCircle.Radius;
			if (!(num3 <= num) && num4 < num2)
			{
				double num5 = fixedCircle.Radius - movingCircle.Radius;
				double num6 = fixedCircle.CenterPoint.XWhole - movingCircle.CenterPoint.XWhole;
				double num7 = Math.Sqrt(num5 * num5 - num6 * num6);
				double num8 = Math.Abs(fixedCircle.CenterPoint.YWhole - movingCircle.CenterPoint.YWhole);
				return Math.Abs(num8 - num7);
			}
			return CircleCircleVerticalDistance(fixedCircle, movingCircle);
		}
		return CircleCircleVerticalDistance(fixedCircle, movingCircle);
	}

	public static double CircleCircleVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle)
	{
		return CircleCircleVerticalDistance(fixedCircle.CenterPoint, fixedCircle.Radius, movingCircle.CenterPoint, movingCircle.Radius);
	}

	public static double CircleCircleVerticalDistance(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, double double_1)
	{
		double x = Math.Abs(unitPoint_0.XWhole - unitPoint_1.XWhole);
		double num = Math.Sqrt(Math.Pow(unitPoint_0.XWhole - unitPoint_1.XWhole, 2.0) + Math.Pow(unitPoint_0.YWhole - unitPoint_1.YWhole, 2.0));
		double num2 = double_0 + double_1;
		if (num < num2)
		{
			double num3 = unitPoint_0.YWhole + Math.Abs(Math.Sqrt(Math.Pow(num2, 2.0) - Math.Pow(x, 2.0)));
			return num3 - unitPoint_1.YWhole;
		}
		return 0.0;
	}

	public static CollisionStatus CircleCircleIntersectionOnly(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint p = UnitPoint.Empty;
		UnitPoint p2 = UnitPoint.Empty;
		switch (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2))
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			return collisionStatus2;
		}
	}

	public static CollisionStatus CircleCircleInsideIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint p = UnitPoint.Empty;
		UnitPoint p2 = UnitPoint.Empty;
		switch (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2))
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			double num = CircleCircleInsideIntersectionRemovalVerticalDistance(fixedCircle, movingCircle, p, p2, extraDistance);
			collisionStatus2.CollisionRemovalDistanceY = num + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double CircleCircleInsideIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p3 = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
				CircleParameter movingCircle2 = new CircleParameter(p3, movingCircle.Radius);
				int num3 = CircleCircleIntersection(fixedCircle, movingCircle2, ref p1, ref p2);
				if (num3 < 1)
				{
					break;
				}
				double num4 = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle2);
				if (num4 > 0.0)
				{
					num += num4;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	public static CollisionStatus CurveCurveIntersection(CurveParameter fixedCurve, CurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		int num = CurveCurveIntersection(fixedCurve, movingCurve, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
		switch (num)
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			if (num == 3)
			{
				collisionStatus2.CollisionRemovalDistanceY = extraDistance;
				return collisionStatus2;
			}
			double num2 = CurveCurveIntersectionRemovalVerticalDistance(fixedCurve, movingCurve, ciP, ciP2, extraDistance);
			collisionStatus2.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double CurveCurveIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = CurveCurveIntersectionRemovalVerticalDistance(fixedCurve, movingCurve, p1, p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint centerPoint = new UnitPoint(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + num2);
				CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CurveCurveIntersection(fixedCurve, curveParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = CurveCurveIntersectionRemovalVerticalDistance(fixedCurve, curveParameter, ciP, ciP2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CurveCurveIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2)
	{
		bool fitInside = fixedCurve.FitInside;
		List<double> list = new List<double>();
		double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
		double num2 = movingCurve.CenterPoint.YWhole - movingCurve.Radius;
		double num3 = fixedCurve.CenterPoint.YWhole + fixedCurve.Radius;
		double num4 = movingCurve.CenterPoint.Y + movingCurve.Radius;
		double double_ = ((num3 > num4) ? num3 : num4) + 1.0;
		double double_2 = ((num < num2) ? num : num2) - 1.0;
		UnitPoint unitPoint = new UnitPoint(movingCurve.StartPoint.XWhole, double_);
		double num5 = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingCurve.StartPoint, unitPoint, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(movingCurve.EndPoint.XWhole, double_);
		num5 = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingCurve.EndPoint, unitPoint, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(fixedCurve.StartPoint.XWhole, double_2);
		num5 = CurveLineIntersectionVerticalDistanceDownwards(movingCurve, fixedCurve.StartPoint, unitPoint, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, double_2);
		num5 = CurveLineIntersectionVerticalDistanceDownwards(movingCurve, fixedCurve.EndPoint, unitPoint, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = CurveCurveVerticalDistance(fixedCurve, movingCurve).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return fitInside ? list.Min() : list.Max();
	}

	public static double CurveLineIntersectionVerticalDistanceUpward(CurveParameter arc, UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint unitPoint = new UnitPoint(double_, double_2);
		UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineLowerPoint, verticalLineUpperPoint, unitPoint, tolerance))
			{
				return unitPoint.YWhole - verticalLineLowerPoint.YWhole;
			}
			return 0.0;
		}
		if (IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineLowerPoint, verticalLineUpperPoint, unitPoint, tolerance))
		{
			if (IsPointOnCurve(arc, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineLowerPoint, verticalLineUpperPoint, unitPoint2, tolerance))
			{
				if (!(unitPoint.YWhole < unitPoint2.YWhole))
				{
					return unitPoint2.YWhole - verticalLineLowerPoint.YWhole;
				}
				return unitPoint.YWhole - verticalLineLowerPoint.YWhole;
			}
			return unitPoint.YWhole - verticalLineLowerPoint.YWhole;
		}
		if (IsPointOnCurve(arc, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineLowerPoint, verticalLineUpperPoint, unitPoint2, tolerance))
		{
			return unitPoint2.YWhole - verticalLineLowerPoint.YWhole;
		}
		return 0.0;
	}

	public static double CurveLineIntersectionVerticalDistanceDownwards(CurveParameter arc, UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint unitPoint = new UnitPoint(double_, double_2);
		UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, tolerance))
			{
				return verticalLineUpperPoint.YWhole - unitPoint.YWhole;
			}
			return 0.0;
		}
		if (IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, tolerance))
		{
			if (IsPointOnCurve(arc, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint2, tolerance))
			{
				if (!(unitPoint.YWhole > unitPoint2.YWhole))
				{
					return verticalLineUpperPoint.YWhole - unitPoint2.YWhole;
				}
				return verticalLineUpperPoint.YWhole - unitPoint.YWhole;
			}
			return verticalLineUpperPoint.YWhole - unitPoint.YWhole;
		}
		if (IsPointOnCurve(arc, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint2, tolerance))
		{
			return verticalLineUpperPoint.YWhole - unitPoint2.YWhole;
		}
		return 0.0;
	}

	public static double CurveCurveVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve)
	{
		if (fixedCurve.FitInside && !(fixedCurve.Radius <= movingCurve.Radius) && movingCurve.CenterPoint.YWhole <= fixedCurve.CenterPoint.YWhole)
		{
			double num = fixedCurve.CenterPoint.XWhole - fixedCurve.Radius;
			double num2 = fixedCurve.CenterPoint.XWhole + fixedCurve.Radius;
			double num3 = movingCurve.CenterPoint.XWhole - movingCurve.Radius;
			double num4 = movingCurve.CenterPoint.XWhole + movingCurve.Radius;
			if (!(num3 <= num) && num4 < num2)
			{
				double num5 = fixedCurve.Radius - movingCurve.Radius;
				double num6 = fixedCurve.CenterPoint.XWhole - movingCurve.CenterPoint.XWhole;
				double num7 = Math.Sqrt(num5 * num5 - num6 * num6);
				double num8 = Math.Abs(fixedCurve.CenterPoint.YWhole - movingCurve.CenterPoint.YWhole);
				return num8 - num7;
			}
			return CurveCircleVerticalDistance(fixedCurve, movingCurve);
		}
		return CurveCircleVerticalDistance(fixedCurve, movingCurve);
	}

	public static double CurveCircleVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve)
	{
		return CircleCircleVerticalDistance(fixedCurve.CenterPoint, fixedCurve.Radius, movingCurve.CenterPoint, movingCurve.Radius);
	}

	public static CollisionStatus CurveLineIntersection(CurveParameter fixedCurve, LineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersection(fixedCurve, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return collisionStatus2;
		}
		collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		double num = CurveLineIntersectionRemovalVerticalDistance(fixedCurve, movingLine, ciP, ciP2, extraDistance);
		collisionStatus2.CollisionRemovalDistanceY = num + extraDistance;
		return collisionStatus2;
	}

	private static double CurveLineIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, LineParameter movingLine, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = CurveLineIntersectionRemovalVerticalDistance(fixedCurve, movingLine, p1, p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p3 = new UnitPoint(movingLine.StartPoint.XWhole, movingLine.StartPoint.YWhole + num2);
				UnitPoint p4 = new UnitPoint(movingLine.EndPoint.XWhole, movingLine.EndPoint.YWhole + num2);
				LineParameter lineParameter = new LineParameter(p3, p4);
				UnitPoint ciP = UnitPoint.Empty;
				UnitPoint ciP2 = UnitPoint.Empty;
				if (CurveLineIntersection(fixedCurve, lineParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref ciP, ref ciP2) == 0)
				{
					break;
				}
				double num3 = CurveLineIntersectionRemovalVerticalDistance(fixedCurve, lineParameter, p1, p2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CurveLineIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, LineParameter movingLine, UnitPoint p1, UnitPoint p2)
	{
		bool fitInside = fixedCurve.FitInside;
		List<double> list = new List<double>();
		double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
		double num2 = ((movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole);
		double num3 = fixedCurve.CenterPoint.YWhole + fixedCurve.Radius;
		double num4 = ((movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole);
		double double_ = ((num3 > num2) ? num3 : num2) + 1.0;
		double double_2 = ((num < num4) ? num : num4) - 1.0;
		UnitPoint unitPoint = new UnitPoint(movingLine.StartPoint.XWhole, double_);
		double num5 = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingLine.StartPoint, unitPoint, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(movingLine.EndPoint.XWhole, double_);
		num5 = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingLine.EndPoint, unitPoint, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(fixedCurve.StartPoint.XWhole, double_2);
		num5 = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedCurve.StartPoint, unitPoint).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		unitPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, double_2);
		num5 = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedCurve.EndPoint, unitPoint).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		num5 = LineMidPointToCurveVerticalDistance(fixedCurve, movingLine, p1, p2).RoundToSystemPrecision();
		if (num5 > 0.0)
		{
			list.Add(num5);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return fitInside ? list.Min() : list.Max();
	}

	public static double LineMidPointToCurveVerticalDistance(CurveParameter curve, LineParameter line, UnitPoint ip1, UnitPoint ip2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
		double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		CircleHelper.CircleLineIntersects(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		UnitPoint unitPoint3 = ((double_2 > double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4));
		if (IsPointOnCurve(curve, unitPoint3, CommonConstants.IntersectionTestTolerance))
		{
			double double_5 = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
			UnitPoint unitPoint4 = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint3, new UnitPoint(unitPoint3.XWhole, double_5));
			if (!unitPoint4.IsEmpty)
			{
				return unitPoint3.YWhole - unitPoint4.YWhole;
			}
		}
		return 0.0;
	}

	public static CollisionStatus CurveCircleIntersection(CurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		int num = CurveCircleIntersection(fixedCurve, movingCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		switch (num)
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
		{
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			if (num == 3)
			{
				collisionStatus2.CollisionRemovalDistanceY = extraDistance;
				return collisionStatus2;
			}
			double num2 = CurveCircleIntersectionRemovalVerticalDistance(fixedCurve, movingCircle, c, c2, extraDistance);
			collisionStatus2.CollisionRemovalDistanceY = num2 + extraDistance;
			return collisionStatus2;
		}
		}
	}

	private static double CurveCircleIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
	{
		double num = CurveCircleIntersectionRemovalVerticalDistance(fixedCurve, movingCircle, p1, p2);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p3 = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
				CircleParameter circleParameter = new CircleParameter(p3, movingCircle.Radius);
				UnitPoint c = UnitPoint.Empty;
				UnitPoint c2 = UnitPoint.Empty;
				if (CurveCircleIntersection(fixedCurve, circleParameter, CommonConstants.IntersectionTestTolerance, ref p1, ref p2, ref c, ref c2) == 0)
				{
					break;
				}
				double num3 = CurveCircleIntersectionRemovalVerticalDistance(fixedCurve, circleParameter, c, c2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	private static double CurveCircleIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2)
	{
		bool fitInside = fixedCurve.FitInside;
		List<double> list = new List<double>();
		double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
		double num2 = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
		double double_ = ((num < num2) ? num : num2) - 1.0;
		UnitPoint verticalLineLowerPoint = new UnitPoint(fixedCurve.StartPoint.XWhole, double_);
		double num3 = CircleLineIntersectionVerticalDistanceDownward(fixedCurve.StartPoint, verticalLineLowerPoint, movingCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		verticalLineLowerPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, double_);
		num3 = CircleLineIntersectionVerticalDistanceDownward(fixedCurve.EndPoint, verticalLineLowerPoint, movingCircle, CommonConstants.IntersectionTestTolerance).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		num3 = CurveToCircleVerticalDistance(fixedCurve, movingCircle).RoundToSystemPrecision();
		if (num3 > 0.0)
		{
			list.Add(num3);
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return fitInside ? list.Min() : list.Max();
	}

	public static double CircleLineIntersectionVerticalDistanceDownward(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CircleParameter circle, double tolerance)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0.0;
		}
		UnitPoint unitPoint_ = new UnitPoint(double_, double_2);
		UnitPoint unitPoint_2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (!LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, tolerance))
			{
				return 0.0;
			}
			return verticalLineUpperPoint.YWhole - unitPoint_.YWhole;
		}
		if (LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, tolerance))
		{
			if (LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, tolerance))
			{
				if (!(unitPoint_.YWhole > unitPoint_2.YWhole))
				{
					return verticalLineUpperPoint.YWhole - unitPoint_2.YWhole;
				}
				return verticalLineUpperPoint.YWhole - unitPoint_.YWhole;
			}
			return verticalLineUpperPoint.YWhole - unitPoint_.YWhole;
		}
		if (!LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, tolerance))
		{
			return 0.0;
		}
		return verticalLineUpperPoint.YWhole - unitPoint_2.YWhole;
	}

	private static double CurveToCircleVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle)
	{
		if (fixedCurve.FitInside && !(fixedCurve.Radius <= movingCircle.Radius) && movingCircle.CenterPoint.YWhole <= fixedCurve.CenterPoint.YWhole)
		{
			double num = fixedCurve.CenterPoint.XWhole - fixedCurve.Radius;
			double num2 = fixedCurve.CenterPoint.XWhole + fixedCurve.Radius;
			double num3 = movingCircle.CenterPoint.XWhole - movingCircle.Radius;
			double num4 = movingCircle.CenterPoint.XWhole + movingCircle.Radius;
			if (!(num3 <= num) && num4 < num2)
			{
				double num5 = fixedCurve.Radius - movingCircle.Radius;
				double num6 = fixedCurve.CenterPoint.XWhole - movingCircle.CenterPoint.XWhole;
				double num7 = Math.Sqrt(num5 * num5 - num6 * num6);
				double num8 = Math.Abs(fixedCurve.CenterPoint.YWhole - movingCircle.CenterPoint.YWhole);
				return num8 - num7;
			}
			return CurveCircleVerticalDistance(fixedCurve, movingCircle);
		}
		return CurveCircleVerticalDistance(fixedCurve, movingCircle);
	}

	public static double CurveCircleVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle)
	{
		return CircleCircleVerticalDistance(fixedCurve.CenterPoint, fixedCurve.Radius, movingCircle.CenterPoint, movingCircle.Radius);
	}

	public static IntersectionResult LineSegmentsIntersectBackup(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, ref double double_8, ref double double_9)
	{
		double_0 = double_0.RoundToSmallPrecision();
		double_1 = double_1.RoundToSmallPrecision();
		double_2 = double_2.RoundToSmallPrecision();
		double_3 = double_3.RoundToSmallPrecision();
		double_4 = double_4.RoundToSmallPrecision();
		double_5 = double_5.RoundToSmallPrecision();
		double_6 = double_6.RoundToSmallPrecision();
		double_7 = double_7.RoundToSmallPrecision();
		double num = (double_7 - double_5) * (double_2 - double_0) - (double_6 - double_4) * (double_3 - double_1);
		if (num.RoundToSmallPrecision() == 0.0)
		{
			return IntersectionResult.Parallel;
		}
		double num2 = (double_6 - double_4) * (double_1 - double_5) - (double_7 - double_5) * (double_0 - double_4);
		double num3 = (double_2 - double_0) * (double_1 - double_5) - (double_3 - double_1) * (double_0 - double_4);
		double num4 = (num2 / num).RoundToSmallPrecision();
		double num5 = (num3 / num).RoundToSmallPrecision();
		if (num4 >= 0.0 && num4 <= 1.0 && num5 >= 0.0 && num5 <= 1.0)
		{
			double_8 = double_0 + num4 * (double_2 - double_0);
			double_9 = double_1 + num4 * (double_3 - double_1);
			return IntersectionResult.Intersection;
		}
		return IntersectionResult.NoIntersection;
	}

	public static IntersectionResult LineSegmentsIntersectDoublePrecision(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, ref double double_8, ref double double_9)
	{
		double num = double_3 - double_1;
		double num2 = double_6 - double_4;
		double num3 = double_2 - double_0;
		double num4 = double_7 - double_5;
		double num5 = num4 * num3 - num2 * num;
		if (num5.EqualsInPrecision(0.0, 0.01))
		{
			return IntersectionResult.Parallel;
		}
		double num6 = double_1 - double_5;
		double num7 = double_0 - double_4;
		double num8 = num2 * num6 - num4 * num7;
		double num9 = num3 * num6 - num * num7;
		double num10 = num8 / num5;
		double double_10 = num9 / num5;
		if (num10.GreaterOrEqualsInPrecision(0.0, 0.01) && num10.LessOrEqualsInPrecision(1.0, 0.01) && double_10.GreaterOrEqualsInPrecision(0.0, 0.01) && double_10.LessOrEqualsInPrecision(1.0, 0.01))
		{
			double_8 = double_0 + num10 * num3;
			double_9 = double_1 + num10 * num;
			return IntersectionResult.Intersection;
		}
		return IntersectionResult.NoIntersection;
	}

	public static IntersectionResult LineSegmentsIntersect(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, ref double double_8, ref double double_9)
	{
		float num = (float)double_0;
		float num2 = (float)double_1;
		float num3 = (float)double_2;
		float num4 = (float)double_3;
		float num5 = (float)double_4;
		float num6 = (float)double_5;
		float num7 = (float)double_6;
		float num8 = (float)double_7;
		float num9 = num4 - num2;
		float num10 = num7 - num5;
		float num11 = num3 - num;
		float num12 = num8 - num6;
		float num13 = num12 * num11 - num10 * num9;
		if ((double)Math.Abs(num13) <= 1E-07)
		{
			return IntersectionResult.Parallel;
		}
		float num14 = num2 - num6;
		float num15 = num - num5;
		float num16 = num10 * num14 - num12 * num15;
		float num17 = num11 * num14 - num9 * num15;
		float num18 = num16 / num13;
		float num19 = num17 / num13;
		if (!((double)num18 < 0.0) && !(num18 > 1f) && !((double)num19 < 0.0) && num19 <= 1f)
		{
			double_8 = num + num18 * num11;
			double_9 = num2 + num18 * num9;
			return IntersectionResult.Intersection;
		}
		return IntersectionResult.NoIntersection;
	}

	public static IntersectionResult LineSegmentsIntersect(LineParameter line1, LineParameter line2, ref double ix, ref double iy)
	{
		return LineSegmentsIntersect(line1.StartPoint.XWhole, line1.StartPoint.YWhole, line1.EndPoint.XWhole, line1.EndPoint.YWhole, line2.StartPoint.XWhole, line2.StartPoint.YWhole, line2.EndPoint.XWhole, line2.EndPoint.YWhole, ref ix, ref iy);
	}

	public static IntersectionResult LineSegmentsIntersect(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, ref double double_0, ref double double_1)
	{
		return LineSegmentsIntersect(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, unitPoint_2.XWhole, unitPoint_2.YWhole, unitPoint_3.XWhole, unitPoint_3.YWhole, ref double_0, ref double_1);
	}

	public static int LineLineIntersection(LineParameter fixedLine, LineParameter movingLine, double tolerance, ref UnitPoint iP1)
	{
		double ix = 0.0;
		double iy = 0.0;
		switch (LineSegmentsIntersect(fixedLine, movingLine, ref ix, ref iy))
		{
		case IntersectionResult.NoIntersection:
			return 0;
		case IntersectionResult.Parallel:
			if (!LineHelper.IsFloatingPointInLine(fixedLine, movingLine.StartPoint, tolerance) && !LineHelper.IsFloatingPointInLine(fixedLine, movingLine.EndPoint, tolerance) && !LineHelper.IsFloatingPointInLine(movingLine, fixedLine.StartPoint, tolerance) && !LineHelper.IsFloatingPointInLine(movingLine, fixedLine.EndPoint, tolerance))
			{
				return 0;
			}
			return 2;
		default:
			iP1 = new UnitPoint(ix, iy);
			return 1;
		}
	}

	public static int CurveLineIntersection(CurveParameter curve, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			ciP1 = new UnitPoint(double_, double_2);
			ciP2 = new UnitPoint(double_, double_2);
			if (IsPointOnCurve(curve, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
			{
				return 1;
			}
			return 0;
		}
		ciP1 = new UnitPoint(double_, double_2);
		ciP2 = new UnitPoint(double_3, double_4);
		int num2 = 0;
		if (IsPointOnCurve(curve, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
		{
			num2++;
		}
		else
		{
			iP1 = iP2;
		}
		return num2 + ((IsPointOnCurve(curve, iP2, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance)) ? 1 : 0);
	}

	public static int CurveLineIntersection(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			if (IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
			{
				return 1;
			}
			return 0;
		}
		int num2 = 0;
		if (IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
		{
			num2++;
		}
		else
		{
			iP1 = iP2;
		}
		return num2 + ((IsPointOnCurve(arc, iP2, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance)) ? 1 : 0);
	}

	public static bool IsPointOnCurve(CurveParameter curve, UnitPoint point, double tolerance)
	{
		double angleToTest = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(curve.CenterPoint, point, 0.0)).RoundToSmallPrecision();
		return IsAngleOnCurve(curve, angleToTest, tolerance);
	}

	public static bool IsAngleOnCurve(CurveParameter curve, double angleToTest, double tolerance)
	{
		double num = curve.StartAngle % 360.0;
		double num2 = curve.EndAngle % 360.0;
		angleToTest %= 360.0;
		if (curve.Direction == CommonEnums.eArc3PDirection.kCCW)
		{
			if (num > num2)
			{
				if (angleToTest.GreaterOrEqualsInPrecision(num, tolerance) && angleToTest.LessOrEqualsInPrecision(360.0, tolerance))
				{
					return true;
				}
				if (angleToTest.GreaterOrEqualsInPrecision(0.0, tolerance))
				{
					return angleToTest.LessOrEqualsInPrecision(num2, tolerance);
				}
				return false;
			}
			if (angleToTest.GreaterOrEqualsInPrecision(num, tolerance))
			{
				return angleToTest.LessOrEqualsInPrecision(num2, tolerance);
			}
			return false;
		}
		if (curve.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			if (num > num2)
			{
				if (angleToTest.LessOrEqualsInPrecision(num, tolerance))
				{
					return angleToTest.GreaterOrEqualsInPrecision(num2, tolerance);
				}
				return false;
			}
			if (angleToTest.GreaterOrEqualsInPrecision(num2, tolerance) && angleToTest.LessOrEqualsInPrecision(360.0, tolerance))
			{
				return true;
			}
			if (angleToTest.GreaterOrEqualsInPrecision(0.0, tolerance))
			{
				return angleToTest.LessOrEqualsInPrecision(num, tolerance);
			}
			return false;
		}
		return false;
	}

	public static bool IsAngleOnCurve(double double_0, double double_1, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_2, double double_3)
	{
		double num = double_0 % 360.0;
		double num2 = double_1 % 360.0;
		double_2 %= 360.0;
		switch (eArc3PDirection_0)
		{
		case CommonEnums.eArc3PDirection.kCCW:
			if (num > num2)
			{
				if (double_2.GreaterOrEqualsInPrecision(num, double_3) && double_2.LessOrEqualsInPrecision(360.0, double_3))
				{
					return true;
				}
				if (double_2.GreaterOrEqualsInPrecision(0.0, double_3))
				{
					return double_2.LessOrEqualsInPrecision(num2, double_3);
				}
				return false;
			}
			if (double_2.GreaterOrEqualsInPrecision(num, double_3))
			{
				return double_2.LessOrEqualsInPrecision(num2, double_3);
			}
			return false;
		case CommonEnums.eArc3PDirection.kCW:
			if (num > num2)
			{
				if (double_2.LessOrEqualsInPrecision(num, double_3))
				{
					return double_2.GreaterOrEqualsInPrecision(num2, double_3);
				}
				return false;
			}
			if (double_2.GreaterOrEqualsInPrecision(num2, double_3) && double_2.LessOrEqualsInPrecision(360.0, double_3))
			{
				return true;
			}
			if (double_2.GreaterOrEqualsInPrecision(0.0, double_3))
			{
				return double_2.LessOrEqualsInPrecision(num, double_3);
			}
			return false;
		default:
			return false;
		}
	}

	public static int CircleLineIntersection(CircleParameter circle, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 0)
		{
			return 0;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		if (num == 1)
		{
			ciP1 = new UnitPoint(double_, double_2);
			ciP2 = new UnitPoint(double_, double_2);
			if (!LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
			{
				return 0;
			}
			return 1;
		}
		ciP1 = new UnitPoint(double_, double_2);
		ciP2 = new UnitPoint(double_3, double_4);
		int num2 = 0;
		if (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
		{
			num2++;
		}
		else
		{
			iP1 = iP2;
		}
		return num2 + (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance) ? 1 : 0);
	}

	public static int CurveCircleIntersection(CurveParameter first, CircleParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint c1, ref UnitPoint c2)
	{
		int num = 0;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num2 = CircleHelper.CircleCirlceIntersects(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref double_, ref double_2, ref double_3, ref double_4);
		if (num2 < 1)
		{
			return num;
		}
		if (num2 == 2)
		{
			return 3;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		c1 = new UnitPoint(double_, double_2);
		c2 = new UnitPoint(double_3, double_4);
		if (IsPointOnCurve(first, iP1, tolerance))
		{
			num++;
		}
		if (iP1.IsEqual(iP2))
		{
			return num;
		}
		if (num == 0)
		{
			iP1 = iP2;
		}
		if (IsPointOnCurve(first, iP2, tolerance))
		{
			num++;
		}
		return num;
	}

	public static int CurveCurveIntersection(CurveParameter first, CurveParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
	{
		int num = 0;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num2 = CircleHelper.CircleCirlceIntersects(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref double_, ref double_2, ref double_3, ref double_4);
		if (num2 < 1)
		{
			return num;
		}
		if (num2 == 2)
		{
			if (IsPointOnCurve(first, second.StartPoint, tolerance))
			{
				return 3;
			}
			if (IsPointOnCurve(first, second.EndPoint, tolerance))
			{
				return 3;
			}
			if (IsPointOnCurve(second, first.StartPoint, tolerance))
			{
				return 3;
			}
			return 0;
		}
		iP1 = new UnitPoint(double_, double_2);
		iP2 = new UnitPoint(double_3, double_4);
		ciP1 = new UnitPoint(double_, double_2);
		ciP2 = new UnitPoint(double_3, double_4);
		if (IsPointOnCurve(first, iP1, tolerance) && IsPointOnCurve(second, iP1, tolerance))
		{
			num++;
		}
		if (iP1.IsEqual(iP2))
		{
			return num;
		}
		if (num == 0)
		{
			iP1 = iP2;
		}
		if (IsPointOnCurve(first, iP2, tolerance) && IsPointOnCurve(second, iP2, tolerance))
		{
			num++;
		}
		return num;
	}

	private static int CircleCircleIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int result = CircleHelper.CircleCirlceIntersects(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, ref double_, ref double_2, ref double_3, ref double_4);
		p1 = new UnitPoint(double_, double_2);
		p2 = new UnitPoint(double_3, double_4);
		return result;
	}

	public static double CircleCircleInsideRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
	{
		double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle);
		while (true)
		{
			if (num > 0.0)
			{
				double num2 = num + extraDistance;
				UnitPoint p = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
				CircleParameter movingCircle2 = new CircleParameter(p, movingCircle.Radius);
				UnitPoint p2 = UnitPoint.Empty;
				UnitPoint p3 = UnitPoint.Empty;
				if (CircleCircleIntersection(fixedCircle, movingCircle2, ref p2, ref p3) == 0)
				{
					break;
				}
				double num3 = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle2);
				if (num3 > 0.0)
				{
					num += num3;
				}
				num += extraDistance;
				continue;
			}
			return num;
		}
		return num;
	}

	public static double CircleCurveInsideRemovalVerticalDistance(CircleParameter fixedCircle, CurveParameter movingCurve, double extraDistance)
	{
		double xWhole = movingCurve.CenterPoint.XWhole;
		double double_ = movingCurve.CenterPoint.YWhole - movingCurve.Radius;
		if (IsPointOnCurve(movingCurve, new UnitPoint(xWhole, double_), 1E-06))
		{
			fixedCircle.FitInside = false;
			UnitPoint empty = UnitPoint.Empty;
			UnitPoint empty2 = UnitPoint.Empty;
			CircleParameter movingCircle = new CircleParameter(movingCurve.CenterPoint, movingCurve.Radius);
			double num = CircleCircleIntersectionRemovalVerticalDistance(fixedCircle, movingCircle, empty, empty2, extraDistance);
			return num + extraDistance;
		}
		double a = Math.Acos((movingCurve.StartPoint.XWhole - fixedCircle.CenterPoint.XWhole) / fixedCircle.Radius);
		double num2 = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius * Math.Sin(a);
		a = Math.Acos((movingCurve.EndPoint.XWhole - fixedCircle.CenterPoint.XWhole) / fixedCircle.Radius);
		double num3 = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius * Math.Sin(a);
		double num4 = num2 - movingCurve.StartPoint.YWhole;
		double num5 = num3 - movingCurve.EndPoint.YWhole;
		return ((num4 > num5) ? num4 : num5) + extraDistance;
	}

	public static double CircleLineInsideRemovalVerticalDistance(CircleParameter fixedCircle, LineParameter movingLine, double extraDistance)
	{
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		CircleLineIntersection(fixedCircle, movingLine, 0.0, ref iP, ref iP2, ref ciP, ref ciP2);
		double num = LineInsideCirclePerpendicularVerticalDistanceDownward(fixedCircle, movingLine, ciP, ciP2).RoundToSystemPrecision();
		if (num > 0.0)
		{
			return num + extraDistance;
		}
		double a = Math.Acos((movingLine.StartPoint.XWhole - fixedCircle.CenterPoint.XWhole) / fixedCircle.Radius);
		double num2 = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius * Math.Sin(a);
		a = Math.Acos((movingLine.EndPoint.XWhole - fixedCircle.CenterPoint.XWhole) / fixedCircle.Radius);
		double num3 = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius * Math.Sin(a);
		double num4 = num2 - movingLine.StartPoint.YWhole;
		double num5 = num3 - movingLine.EndPoint.YWhole;
		return ((num4 > num5) ? num4 : num5) + extraDistance;
	}

	public static double LineInsideCirclePerpendicularVerticalDistanceDownward(CircleParameter circle, LineParameter line, UnitPoint ip1, UnitPoint ip2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
		double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + Math.PI / 2.0, 1.0, bool_0: false);
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		CircleHelper.CircleLineIntersects(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
		UnitPoint unitPoint_ = ((double_2 > double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4));
		double double_5 = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
		UnitPoint testPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint_, new UnitPoint(unitPoint_.XWhole, double_5));
		if (!testPoint.IsEmpty && LineHelper.IsPointInLine(line, testPoint, 0.0))
		{
			return unitPoint_.YWhole - testPoint.YWhole;
		}
		return 0.0;
	}

	public static double CircleInsideRemovalVerticalDistance(CircleParameter fixedShape, List<IShapeParameter> lineCurveList)
	{
		double double_ = fixedShape.CenterPoint.YWhole + fixedShape.Radius + 1.0;
		IShapeParameter shapeParameter = lineCurveList[0];
		UnitPoint p;
		if (shapeParameter is LineParameter)
		{
			LineParameter lineParameter = shapeParameter as LineParameter;
			p = lineParameter.GetLowerPoint();
		}
		else
		{
			CurveParameter curveParameter = shapeParameter as CurveParameter;
			p = curveParameter.GetLowerPoint();
		}
		for (int i = 1; i < lineCurveList.Count; i++)
		{
			shapeParameter = lineCurveList[i];
			if (shapeParameter is LineParameter)
			{
				LineParameter lineParameter2 = shapeParameter as LineParameter;
				UnitPoint lowerPoint = lineParameter2.GetLowerPoint();
				if (p.YWhole > lowerPoint.YWhole)
				{
					p = lowerPoint;
				}
			}
			else
			{
				CurveParameter curveParameter2 = shapeParameter as CurveParameter;
				UnitPoint lowerPoint2 = curveParameter2.GetLowerPoint();
				if (p.YWhole > lowerPoint2.YWhole)
				{
					p = lowerPoint2;
				}
			}
		}
		CollisionStatus collisionStatus = CircleLineIntersection(fixedShape, new LineParameter(P2: new UnitPoint(p.XWhole, double_), P1: p), 1.0);
		return collisionStatus.CollisionRemovalDistanceY;
	}

	public static double LineCurveInsideRemovalVerticalDistance(List<IShapeParameter> lineCurveList, CircleParameter movingShape)
	{
		double double_ = movingShape.CenterPoint.YWhole - movingShape.Radius - 1.0;
		IShapeParameter shapeParameter = lineCurveList[0];
		UnitPoint p;
		if (shapeParameter is LineParameter)
		{
			LineParameter lineParameter = shapeParameter as LineParameter;
			p = lineParameter.GetUpperPoint();
		}
		else
		{
			CurveParameter curveParameter = shapeParameter as CurveParameter;
			p = curveParameter.GetUpperPoint();
		}
		for (int i = 1; i < lineCurveList.Count; i++)
		{
			shapeParameter = lineCurveList[i];
			if (shapeParameter is LineParameter)
			{
				LineParameter lineParameter2 = shapeParameter as LineParameter;
				UnitPoint upperPoint = lineParameter2.GetUpperPoint();
				if (p.YWhole < upperPoint.YWhole)
				{
					p = upperPoint;
				}
			}
			else
			{
				CurveParameter curveParameter2 = shapeParameter as CurveParameter;
				UnitPoint upperPoint2 = curveParameter2.GetUpperPoint();
				if (p.YWhole < upperPoint2.YWhole)
				{
					p = upperPoint2;
				}
			}
		}
		CollisionStatus collisionStatus = LineCircleIntersection(new LineParameter(P2: new UnitPoint(p.XWhole, double_), P1: p), movingShape, 1.0);
		return collisionStatus.CollisionRemovalDistanceY;
	}

	private static UnitPoint smethod_1(IEnumerable<IShapeParameter> ienumerable_0)
	{
		IEnumerable<UnitPoint> source = ienumerable_0.Select((IShapeParameter s) => CalculateLowestPointOfObject(s));
		double double_0 = source.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole);
		return source.First((UnitPoint unitPoint_0) => unitPoint_0.YWhole == double_0);
	}

	public static UnitPoint CalculateLowestPointOfObject(IShapeParameter shape)
	{
		if (shape is CurveParameter)
		{
			CurveParameter curveParameter = shape as CurveParameter;
			double xWhole = curveParameter.CenterPoint.XWhole;
			double double_ = curveParameter.CenterPoint.YWhole - curveParameter.Radius;
			if (IsPointOnCurve(curveParameter, new UnitPoint(xWhole, double_), 1E-06))
			{
				return new UnitPoint(xWhole, double_);
			}
		}
		else if (shape is CircleParameter)
		{
			CircleParameter circleParameter = shape as CircleParameter;
			return new UnitPoint(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole - circleParameter.Radius);
		}
		UnitPoint result = shape.Points[0];
		UnitPoint result2 = shape.Points[shape.Points.Length - 1];
		if (!(result.YWhole > result2.YWhole))
		{
			return result;
		}
		return result2;
	}

	public static double LineCurveLineCurveInsideRemovalVerticalDistance(IEnumerable<IShapeParameter> ienumerable_0, IEnumerable<IShapeParameter> ienumerable_1, double double_0, double double_1)
	{
		List<double> list = new List<double>();
		UnitPoint p = smethod_1(ienumerable_1);
		LineParameter movingLine = new LineParameter(p, new UnitPoint(p.XWhole, double_0 + 1.0));
		foreach (IShapeParameter item in ienumerable_0)
		{
			if (item is LineParameter)
			{
				CollisionStatus collisionStatus = LineLineIntersection(item as LineParameter, movingLine, double_1);
				if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection && collisionStatus.CollisionRemovalDistanceY > 0.0)
				{
					list.Add(collisionStatus.CollisionRemovalDistanceY);
				}
			}
			else if (item is CurveParameter)
			{
				CollisionStatus collisionStatus2 = CurveLineIntersection(item as CurveParameter, movingLine, double_1);
				if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection && collisionStatus2.CollisionRemovalDistanceY > 0.0)
				{
					list.Add(collisionStatus2.CollisionRemovalDistanceY);
				}
			}
		}
		if (list.Count <= 0)
		{
			return 0.0;
		}
		return list.Min();
	}

	public static List<IShapeParameter> RectangleLineCurveIntersection(RectangleF rectangleF_0, List<IShapeParameter> list_0)
	{
		List<IShapeParameter> list = new List<IShapeParameter>();
		foreach (IShapeParameter item in list_0)
		{
			if (item is LineParameter)
			{
				if (RectangleLineIntersection(rectangleF_0, item as LineParameter))
				{
					list.Add(item);
				}
			}
			else if (RectangleCurveIntersection(rectangleF_0, item as CurveParameter))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool RectangleCurveIntersection(RectangleF rectanglePara, CurveParameter curve)
	{
		if (rectanglePara.ContainsIn4Precision(curve.StartPoint.XWhole, curve.StartPoint.YWhole))
		{
			return true;
		}
		if (rectanglePara.ContainsIn4Precision(curve.EndPoint.XWhole, curve.EndPoint.YWhole))
		{
			return true;
		}
		LineParameter line = new LineParameter(new UnitPoint(rectanglePara.Left, rectanglePara.Top), new UnitPoint(rectanglePara.Left, rectanglePara.Bottom));
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LineParameter(new UnitPoint(rectanglePara.Right, rectanglePara.Top), new UnitPoint(rectanglePara.Right, rectanglePara.Bottom));
		if (CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LineParameter(new UnitPoint(rectanglePara.Left, rectanglePara.Top), new UnitPoint(rectanglePara.Right, rectanglePara.Top));
		if (CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LineParameter(new UnitPoint(rectanglePara.Left, rectanglePara.Bottom), new UnitPoint(rectanglePara.Right, rectanglePara.Bottom));
		if (CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool RectangleLineIntersection(RectangleF rectangle, LineParameter line)
	{
		return RectangleLineIntersection(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole);
	}

	public static bool RectangleLineIntersection(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		double num = double_4;
		double num2 = double_6;
		if (double_4 > double_6)
		{
			num = double_6;
			num2 = double_4;
		}
		if (num2 > double_2)
		{
			num2 = double_2;
		}
		if (num < double_0)
		{
			num = double_0;
		}
		if (num > num2)
		{
			return false;
		}
		double num3 = double_5;
		double num4 = double_7;
		double num5 = double_6 - double_4;
		if (Math.Abs(num5) > 1E-07)
		{
			double num6 = (double_7 - double_5) / num5;
			double num7 = double_5 - num6 * double_4;
			num3 = num6 * num + num7;
			num4 = num6 * num2 + num7;
		}
		if (num3 > num4)
		{
			double num8 = num4;
			num4 = num3;
			num3 = num8;
		}
		if (num4 > double_3)
		{
			num4 = double_3;
		}
		if (num3 < double_1)
		{
			num3 = double_1;
		}
		return num3 <= num4;
	}

	public static bool IsValidLineCurveIntersetion(LineParameter line, CurveParameter curve, double tolerance)
	{
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		switch (CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2))
		{
		case 0:
			return true;
		case 1:
			if (PointHelper.Distance(curve.StartPoint, line.StartPoint) <= tolerance || PointHelper.Distance(curve.StartPoint, line.EndPoint) <= tolerance || PointHelper.Distance(curve.EndPoint, line.StartPoint) <= tolerance || PointHelper.Distance(curve.EndPoint, line.EndPoint) <= tolerance)
			{
				return true;
			}
			break;
		}
		if (!(PointHelper.Distance(curve.StartPoint, line.StartPoint) <= tolerance) && PointHelper.Distance(curve.StartPoint, line.EndPoint) > tolerance)
		{
			return false;
		}
		if (!(PointHelper.Distance(curve.EndPoint, line.StartPoint) <= tolerance))
		{
			return PointHelper.Distance(curve.EndPoint, line.EndPoint) <= tolerance;
		}
		return true;
	}

	public static bool IsValidCurveCurveIntersection(CurveParameter first, CurveParameter second, double tolerance)
	{
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		int num = CurveCurveIntersection(first, second, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
		if (num == 0)
		{
			return true;
		}
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(ciP, ciP2);
		double num2 = LineHelper.LineAngleR(ciP, ciP2, 0.0);
		UnitPoint p = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num2 + Math.PI / 2.0, 1.0, bool_0: false);
		LineParameter line = new LineParameter(unitPoint, p);
		UnitPoint iP3 = UnitPoint.Empty;
		UnitPoint iP4 = UnitPoint.Empty;
		UnitPoint ciP3 = UnitPoint.Empty;
		UnitPoint ciP4 = UnitPoint.Empty;
		CircleParameter circle = new CircleParameter(first.CenterPoint, first.Radius);
		CircleLineIntersection(circle, line, tolerance, ref iP3, ref iP4, ref ciP3, ref ciP4);
		UnitPoint unitPoint_ = ((PointHelper.Distance(unitPoint, iP3) < PointHelper.Distance(unitPoint, iP4)) ? iP3 : iP4);
		CircleParameter circle2 = new CircleParameter(second.CenterPoint, second.Radius);
		CircleLineIntersection(circle2, line, tolerance, ref iP3, ref iP4, ref ciP3, ref ciP4);
		UnitPoint unitPoint_2 = ((PointHelper.Distance(unitPoint, iP3) < PointHelper.Distance(unitPoint, iP4)) ? iP3 : iP4);
		UnitPoint unitPoint_3 = ((PointHelper.Distance(first.StartPoint, iP) < PointHelper.Distance(first.EndPoint, iP)) ? first.StartPoint : first.EndPoint);
		UnitPoint unitPoint2 = ((PointHelper.Distance(second.StartPoint, iP) < PointHelper.Distance(second.EndPoint, iP)) ? second.StartPoint : second.EndPoint);
		double num3 = PointHelper.Distance(unitPoint_3, unitPoint2);
		double num4 = PointHelper.Distance(unitPoint_3, iP);
		double num5 = PointHelper.Distance(unitPoint2, iP);
		double num6 = PointHelper.Distance(unitPoint_, iP);
		double num7 = PointHelper.Distance(unitPoint_2, iP);
		if (num6 < num4 && num7 < num5)
		{
			if (num6 < tolerance && num7 < tolerance)
			{
				return true;
			}
			return false;
		}
		double num8 = ((num4 > num5) ? num5 : num4);
		double num9 = ((num3 > num8) ? num3 : num8);
		if (num == 1)
		{
			return num9 <= tolerance;
		}
		UnitPoint unitPoint_4 = ((PointHelper.Distance(first.StartPoint, iP2) < PointHelper.Distance(first.EndPoint, iP2)) ? first.StartPoint : first.EndPoint);
		UnitPoint unitPoint3 = ((PointHelper.Distance(second.StartPoint, iP2) < PointHelper.Distance(second.EndPoint, iP2)) ? second.StartPoint : second.EndPoint);
		double num10 = PointHelper.Distance(unitPoint_4, unitPoint3);
		double num11 = PointHelper.Distance(unitPoint_4, iP2);
		double num12 = PointHelper.Distance(unitPoint3, iP2);
		if (num6 < num11 && num7 < num12)
		{
			if (num6 < tolerance)
			{
				return num7 < tolerance;
			}
			return false;
		}
		num8 = ((num11 > num12) ? num12 : num11);
		double num13 = ((num10 > num8) ? num10 : num8);
		if (num9 <= tolerance)
		{
			return num13 <= tolerance;
		}
		return false;
	}

	public static bool IsValidLineLineIntersection(LineParameter first, LineParameter second, double tolerance)
	{
		UnitPoint iP = UnitPoint.Empty;
		switch (LineLineIntersection(first, second, tolerance, ref iP))
		{
		case 0:
			return true;
		case 2:
			return false;
		default:
			if (!(PointHelper.Distance(first.StartPoint, second.StartPoint) <= tolerance) && !(PointHelper.Distance(first.StartPoint, second.EndPoint) <= tolerance) && !(PointHelper.Distance(first.EndPoint, second.StartPoint) <= tolerance))
			{
				return PointHelper.Distance(first.EndPoint, second.EndPoint) <= tolerance;
			}
			return true;
		}
	}

	public static CollisionStatus LineCurveIntersectionOnly(LineParameter fixedLine, CurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersection(movingCurve, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus;
	}

	public static CollisionStatus LineCircleIntersectionOnly(LineParameter fixedLine, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CircleLineIntersection(movingCircle, fixedLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (CircleHelper.IsPointInsideCircle(movingCircle, fixedLine.StartPoint))
			{
				collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			}
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus;
	}

	public static CollisionStatus LineLineIntersectionOnly(LineParameter fixedLine, LineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		if (LineLineIntersection(movingLine, fixedLine, CommonConstants.LineIntersectionTestTolerance, ref iP) == 0)
		{
			return collisionStatus2;
		}
		collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus2;
	}

	public static CollisionStatus CurveCurveIntersectionOnly(CurveParameter fixedCurve, CurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		switch (CurveCurveIntersection(fixedCurve, movingCurve, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2))
		{
		case 0:
			return collisionStatus2;
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
			collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			return collisionStatus2;
		}
	}

	public static CollisionStatus CurveLineIntersectionOnly(CurveParameter fixedCurve, LineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CurveLineIntersection(fixedCurve, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus;
	}

	public static CollisionStatus CurveCircleIntersectionOnly(CurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		switch (CurveCircleIntersection(fixedCurve, movingCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2))
		{
		case 0:
			return collisionStatus;
		case -1:
			return new CollisionStatus(CollisionStatus.IntersectionStatus.IsInside);
		default:
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			return collisionStatus;
		}
	}

	public static CollisionStatus CircleLineIntersectionOnly(CircleParameter fixedCircle, LineParameter movingLine, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (CircleLineIntersection(fixedCircle, movingLine, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (!CircleHelper.IsPointInsideCircle(fixedCircle, movingLine.StartPoint))
			{
				return collisionStatus;
			}
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus;
		}
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
		return collisionStatus;
	}

	public static CollisionStatus CircleCurveIntersectionOnly(CircleParameter fixedCircle, CurveParameter movingCurve, double extraDistance)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		int num = CurveCircleIntersection(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		switch (num)
		{
		case 0:
			return collisionStatus;
		case 3:
			collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
			return collisionStatus;
		default:
			collisionStatus.Intersection = ((num != -1) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside);
			return collisionStatus;
		}
	}

	[CompilerGenerated]
	private static double smethod_2(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_3(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}
}
