using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam;

public class CollisionDetection
{
	[CompilerGenerated]
	private sealed class Class2465
	{
		public RectangleF rectangleF_0;

		public RectangleF rectangleF_1;

		public bool method_0(Edge edge_0)
		{
			return smethod_1(rectangleF_1, edge_0);
		}

		public bool method_1(Edge edge_0)
		{
			return smethod_1(rectangleF_0, edge_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2466
	{
		public Class2465 class2465_0;

		public RectangleF rectangleF_0;

		public bool method_0(Edge edge_0)
		{
			return smethod_1(rectangleF_0, edge_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2467
	{
		public RectangleF rectangleF_0;

		public bool method_0(Edge edge_0)
		{
			return smethod_1(rectangleF_0, edge_0);
		}
	}

	public const int MaxLines = 20;

	[CompilerGenerated]
	private static Func<Edge, double> func_0;

	[CompilerGenerated]
	private static Func<Edge, double> func_1;

	public static PolygonCollisionResult PolygonCollisionAndReturnForXAxis1(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, ICanvas icanvas_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		int num = closeShapeTool_0.PolylinePoints.Count - 1;
		int num2 = closeShapeTool_1.PolylinePoints.Count - 1;
		double num3 = double.PositiveInfinity;
		for (int i = 1; i <= num; i++)
		{
			for (int j = 1; j <= num2; j++)
			{
				UnitPoint unitPoint = closeShapeTool_0.PolylinePoints[i - 1];
				UnitPoint unitPoint2 = closeShapeTool_0.PolylinePoints[i % num];
				UnitPoint unitPoint_ = closeShapeTool_1.PolylinePoints[j - 1];
				UnitPoint unitPoint_2 = closeShapeTool_1.PolylinePoints[j % num2];
				if (LineHelper.LinesIntersect(unitPoint, unitPoint2, unitPoint_, unitPoint_2))
				{
					double num4 = unitPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint.X, 0.0), new UnitPoint(unitPoint.X, int_0), unitPoint_, unitPoint_2).Y;
					double num5 = unitPoint2.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint2.X, 0.0), new UnitPoint(unitPoint2.X, int_0), unitPoint_, unitPoint_2).Y;
					double num6 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_.X, 0.0), new UnitPoint(unitPoint_.X, int_0), unitPoint, unitPoint2).Y - unitPoint_.Y;
					double num7 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_2.X, 0.0), new UnitPoint(unitPoint_2.X, int_0), unitPoint, unitPoint2).Y - unitPoint_2.Y;
					double num8 = Math.Max(double.IsNaN(num4) ? double.NegativeInfinity : num4, double.IsNaN(num5) ? double.NegativeInfinity : num5);
					double num9 = Math.Max(double.IsNaN(num6) ? double.NegativeInfinity : num6, double.IsNaN(num7) ? double.NegativeInfinity : num7);
					double num10 = ((num8 > num9) ? num8 : num9);
					if (double.IsNegativeInfinity(num10))
					{
						num10 = Math.Abs(unitPoint_.Y - unitPoint_2.Y);
					}
					if (num3 == double.PositiveInfinity)
					{
						num3 = num10;
					}
					else if (num10 > num3)
					{
						num3 = num10;
					}
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num3);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
			}
		}
		if (num3 != double.PositiveInfinity)
		{
			result.WillIntersect = true;
			result.Intersect = true;
			result.MinimumTranslationVector = new Vector2(0f, (float)num3);
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
		}
		else
		{
			foreach (UnitPoint polylinePoint in closeShapeTool_1.PolylinePoints)
			{
				if (IsPointInShape(icanvas_0, closeShapeTool_0.PolylinePoints, polylinePoint))
				{
					result.WillIntersect = true;
					result.Intersect = true;
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					result.MinimumTranslationVector = new Vector2(0f, 1f);
					return result;
				}
			}
			result.WillIntersect = false;
			result.Intersect = false;
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			}
			else
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			}
		}
		return result;
	}

	public static PolygonCollisionResult PolygonCollisionAndReturnForXAxis(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, int int_1)
	{
		RectangleF boundingRect = closeShapeTool_0.GetBoundingRect();
		RectangleF boundingRect2 = closeShapeTool_1.GetBoundingRect();
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!boundingRect.IntersectsWith(boundingRect2))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		PolyLineTool polyLine = closeShapeTool_0.GetPolyLine();
		PolyLineTool polyLine2 = closeShapeTool_1.GetPolyLine();
		int num = polyLine.PolyLineParam.PolylinePoints.Count - 1;
		int num2 = polyLine2.PolyLineParam.PolylinePoints.Count - 1;
		double num3 = double.PositiveInfinity;
		for (int i = 1; i <= num; i++)
		{
			for (int j = 1; j <= num2; j++)
			{
				UnitPoint unitPoint = polyLine.PolyLineParam.PolylinePoints[i - 1];
				UnitPoint unitPoint2 = polyLine.PolyLineParam.PolylinePoints[i % num];
				UnitPoint unitPoint_ = polyLine2.PolyLineParam.PolylinePoints[j - 1];
				UnitPoint unitPoint_2 = polyLine2.PolyLineParam.PolylinePoints[j % num2];
				if (LineHelper.LinesIntersect(unitPoint, unitPoint2, unitPoint_, unitPoint_2))
				{
					double num4 = unitPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint.X, 0.0), new UnitPoint(unitPoint.X, int_0), unitPoint_, unitPoint_2).Y;
					double num5 = unitPoint2.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint2.X, 0.0), new UnitPoint(unitPoint2.X, int_0), unitPoint_, unitPoint_2).Y;
					double num6 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_.X, 0.0), new UnitPoint(unitPoint_.X, int_0), unitPoint, unitPoint2).Y - unitPoint_.Y;
					double num7 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_2.X, 0.0), new UnitPoint(unitPoint_2.X, int_0), unitPoint, unitPoint2).Y - unitPoint_2.Y;
					double num8 = Math.Max(double.IsNaN(num4) ? double.NegativeInfinity : num4, double.IsNaN(num5) ? double.NegativeInfinity : num5);
					double num9 = Math.Max(double.IsNaN(num6) ? double.NegativeInfinity : num6, double.IsNaN(num7) ? double.NegativeInfinity : num7);
					double num10 = ((num8 > num9) ? num8 : num9);
					if (double.IsNegativeInfinity(num10))
					{
						num10 = Math.Abs(unitPoint_.Y - unitPoint_2.Y);
					}
					if (num3 == double.PositiveInfinity)
					{
						num3 = num10;
					}
					else if (num10 > num3)
					{
						num3 = num10;
					}
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num3);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
			}
		}
		if (num3 != double.PositiveInfinity)
		{
			result.WillIntersect = true;
			result.Intersect = true;
			result.MinimumTranslationVector = new Vector2(0f, 0f);
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
		}
		else
		{
			result.WillIntersect = false;
			result.Intersect = false;
			if (closeShapeTool_0.IsPointInside(polyLine2.ShapeParam.Points[0]))
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			}
			else
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			}
		}
		return result;
	}

	public static bool IsPointInShape(List<UnitPoint> list_0, UnitPoint unitPoint_0, double double_0)
	{
		bool result = false;
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			if (LineHelper.IsPointInLine(list_0[i], list_0[i + 1], unitPoint_0, double_0))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool IsPointInShape(ICanvas icanvas_0, List<UnitPoint> list_0, UnitPoint unitPoint_0)
	{
		return IsPointInShape(list_0, unitPoint_0, icanvas_0.CoOrdinateSys.GetHitWidth());
	}

	public static PolygonCollisionResult PolygonCollisionAndReturnForXAxisTest(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, ICanvas icanvas_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		bool flag = smethod_9(closeShapeTool_0);
		bool flag2 = smethod_9(closeShapeTool_1);
		if (flag && flag2)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (flag)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
					{
						break;
					}
					num2++;
					continue;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (flag2)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 0.0);
					if (collisionStatus2.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
					{
						break;
					}
					num4++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		int num5 = closeShapeTool_0.PolylinePoints.Count - 1;
		int num6 = closeShapeTool_1.PolylinePoints.Count - 1;
		double num7 = double.PositiveInfinity;
		for (int i = 1; i <= num5; i++)
		{
			for (int j = 1; j <= num6; j++)
			{
				UnitPoint unitPoint = closeShapeTool_0.PolylinePoints[i - 1];
				UnitPoint unitPoint2 = closeShapeTool_0.PolylinePoints[i % num5];
				UnitPoint unitPoint_ = closeShapeTool_1.PolylinePoints[j - 1];
				UnitPoint unitPoint_2 = closeShapeTool_1.PolylinePoints[j % num6];
				if (LineHelper.LinesIntersect(unitPoint, unitPoint2, unitPoint_, unitPoint_2))
				{
					double num8 = unitPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint.X, 0.0), new UnitPoint(unitPoint.X, int_0), unitPoint_, unitPoint_2).Y;
					double num9 = unitPoint2.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint2.X, 0.0), new UnitPoint(unitPoint2.X, int_0), unitPoint_, unitPoint_2).Y;
					double num10 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_.X, 0.0), new UnitPoint(unitPoint_.X, int_0), unitPoint, unitPoint2).Y - unitPoint_.Y;
					double num11 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_2.X, 0.0), new UnitPoint(unitPoint_2.X, int_0), unitPoint, unitPoint2).Y - unitPoint_2.Y;
					double num12 = Math.Max(double.IsNaN(num8) ? double.NegativeInfinity : num8, double.IsNaN(num9) ? double.NegativeInfinity : num9);
					double num13 = Math.Max(double.IsNaN(num10) ? double.NegativeInfinity : num10, double.IsNaN(num11) ? double.NegativeInfinity : num11);
					double num14 = ((num12 > num13) ? num12 : num13);
					if (double.IsNegativeInfinity(num14))
					{
						num14 = Math.Abs(unitPoint_.Y - unitPoint_2.Y);
					}
					if (num7 == double.PositiveInfinity)
					{
						num7 = num14;
					}
					else if (num14 > num7)
					{
						num7 = num14;
					}
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num7);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
			}
		}
		if (num7 != double.PositiveInfinity)
		{
			result.WillIntersect = true;
			result.Intersect = true;
			result.MinimumTranslationVector = new Vector2(0f, (float)num7);
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
		}
		else
		{
			foreach (UnitPoint polylinePoint in closeShapeTool_1.PolylinePoints)
			{
				if (IsPointInShape(icanvas_0, closeShapeTool_0.PolylinePoints, polylinePoint))
				{
					result.WillIntersect = true;
					result.Intersect = true;
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					result.MinimumTranslationVector = new Vector2(0f, 1f);
					return result;
				}
			}
			result.WillIntersect = false;
			result.Intersect = false;
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			}
			else
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			}
		}
		return result;
	}

	public static PolygonCollisionResult PolygonCollisionAndReturnForXAxis(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, ICanvas icanvas_0)
	{
		return InternalPolygonCollisionAndReturnForXAxis(closeShapeTool_0, closeShapeTool_1, int_0, icanvas_0.CoOrdinateSys.GetHitWidth());
	}

	public static PolygonCollisionResult InternalPolygonCollisionAndReturnForXAxisBackup(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 0.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		int num5 = closeShapeTool_0.PolylinePoints.Count - 1;
		int num6 = closeShapeTool_1.PolylinePoints.Count - 1;
		double num7 = double.PositiveInfinity;
		for (int i = 1; i <= num5; i++)
		{
			for (int j = 1; j <= num6; j++)
			{
				UnitPoint unitPoint = closeShapeTool_0.PolylinePoints[i - 1];
				UnitPoint unitPoint2 = closeShapeTool_0.PolylinePoints[i % num5];
				UnitPoint unitPoint_ = closeShapeTool_1.PolylinePoints[j - 1];
				UnitPoint unitPoint_2 = closeShapeTool_1.PolylinePoints[j % num6];
				if (LineHelper.LinesIntersect(unitPoint, unitPoint2, unitPoint_, unitPoint_2))
				{
					double num8 = unitPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint.X, 0.0), new UnitPoint(unitPoint.X, int_0), unitPoint_, unitPoint_2).Y;
					double num9 = unitPoint2.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint2.X, 0.0), new UnitPoint(unitPoint2.X, int_0), unitPoint_, unitPoint_2).Y;
					double num10 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_.X, 0.0), new UnitPoint(unitPoint_.X, int_0), unitPoint, unitPoint2).Y - unitPoint_.Y;
					double num11 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_2.X, 0.0), new UnitPoint(unitPoint_2.X, int_0), unitPoint, unitPoint2).Y - unitPoint_2.Y;
					double num12 = Math.Max(double.IsNaN(num8) ? double.NegativeInfinity : num8, double.IsNaN(num9) ? double.NegativeInfinity : num9);
					double num13 = Math.Max(double.IsNaN(num10) ? double.NegativeInfinity : num10, double.IsNaN(num11) ? double.NegativeInfinity : num11);
					double num14 = ((num12 > num13) ? num12 : num13);
					if (double.IsNegativeInfinity(num14))
					{
						num14 = Math.Abs(unitPoint_.Y - unitPoint_2.Y);
					}
					if (num7 == double.PositiveInfinity)
					{
						num7 = num14;
					}
					else if (num14 > num7)
					{
						num7 = num14;
					}
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num7);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
			}
		}
		if (num7 != double.PositiveInfinity)
		{
			result.WillIntersect = true;
			result.Intersect = true;
			result.MinimumTranslationVector = new Vector2(0f, (float)num7);
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
		}
		else if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
		}
		else
		{
			if (double_0 > 0.0)
			{
				foreach (UnitPoint polylinePoint in closeShapeTool_1.PolylinePoints)
				{
					if (IsPointInShape(closeShapeTool_0.PolylinePoints, polylinePoint, double_0))
					{
						result.WillIntersect = true;
						result.Intersect = true;
						result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
						result.MinimumTranslationVector = new Vector2(0f, 1f);
						return result;
					}
				}
			}
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
		}
		return result;
	}

	public static PolygonCollisionResult InternalPolygonCollisionAndReturnForXAxisOptimized(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 0.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		int num5 = closeShapeTool_0.PolylinePoints.Count - 1;
		int num6 = closeShapeTool_1.PolylinePoints.Count - 1;
		double num7 = double.PositiveInfinity;
		for (int i = 1; i <= num5; i++)
		{
			for (int j = 1; j <= num6; j++)
			{
				UnitPoint unitPoint = closeShapeTool_0.PolylinePoints[i - 1];
				UnitPoint unitPoint2 = closeShapeTool_0.PolylinePoints[i % num5];
				UnitPoint unitPoint_ = closeShapeTool_1.PolylinePoints[j - 1];
				UnitPoint unitPoint_2 = closeShapeTool_1.PolylinePoints[j % num6];
				if (LineHelper.LinesIntersect(unitPoint, unitPoint2, unitPoint_, unitPoint_2))
				{
					double num8 = unitPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint.X, 0.0), new UnitPoint(unitPoint.X, int_0), unitPoint_, unitPoint_2).Y;
					double num9 = unitPoint2.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint2.X, 0.0), new UnitPoint(unitPoint2.X, int_0), unitPoint_, unitPoint_2).Y;
					double num10 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_.X, 0.0), new UnitPoint(unitPoint_.X, int_0), unitPoint, unitPoint2).Y - unitPoint_.Y;
					double num11 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_2.X, 0.0), new UnitPoint(unitPoint_2.X, int_0), unitPoint, unitPoint2).Y - unitPoint_2.Y;
					double num12 = Math.Max(double.IsNaN(num8) ? double.NegativeInfinity : num8, double.IsNaN(num9) ? double.NegativeInfinity : num9);
					double num13 = Math.Max(double.IsNaN(num10) ? double.NegativeInfinity : num10, double.IsNaN(num11) ? double.NegativeInfinity : num11);
					double num14 = ((num12 > num13) ? num12 : num13);
					if (double.IsNegativeInfinity(num14))
					{
						num14 = Math.Abs(unitPoint_.Y - unitPoint_2.Y);
					}
					if (num7 == double.PositiveInfinity)
					{
						num7 = num14;
					}
					else if (num14 > num7)
					{
						num7 = num14;
					}
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num7);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
			}
		}
		if (num7 != double.PositiveInfinity)
		{
			result.WillIntersect = true;
			result.Intersect = true;
			result.MinimumTranslationVector = new Vector2(0f, (float)num7);
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
		}
		else if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
		}
		else
		{
			if (double_0 > 0.0)
			{
				foreach (UnitPoint polylinePoint in closeShapeTool_1.PolylinePoints)
				{
					if (IsPointInShape(closeShapeTool_0.PolylinePoints, polylinePoint, double_0))
					{
						result.WillIntersect = true;
						result.Intersect = true;
						result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
						result.MinimumTranslationVector = new Vector2(0f, 1f);
						return result;
					}
				}
			}
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
		}
		return result;
	}

	private static bool smethod_0(RectangleF rectangleF_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		return IntersectionHelper.CheckIntersection(rectangleF_0.Left, rectangleF_0.Top, rectangleF_0.Right, rectangleF_0.Bottom, unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole);
	}

	private static bool smethod_1(RectangleF rectangleF_0, Edge edge_0)
	{
		return IntersectionHelper.CheckIntersection(rectangleF_0.Left, rectangleF_0.Top, rectangleF_0.Right, rectangleF_0.Bottom, edge_0.StartPoint.XWhole, edge_0.StartPoint.YWhole, edge_0.EndPoint.XWhole, edge_0.EndPoint.YWhole);
	}

	private static bool smethod_2(LWBoundingBox lwboundingBox_0, Edge edge_0)
	{
		return IntersectionHelper.CheckIntersection(lwboundingBox_0.Left, lwboundingBox_0.Top, lwboundingBox_0.Right, lwboundingBox_0.Bottom, edge_0.StartPoint.XWhole, edge_0.StartPoint.YWhole, edge_0.EndPoint.XWhole, edge_0.EndPoint.YWhole);
	}

	private static bool smethod_3(LWBoundingBox lwboundingBox_0, Edge edge_0)
	{
		return IntersectionHelper.CheckIntersection(lwboundingBox_0.Left, lwboundingBox_0.Top, lwboundingBox_0.Right, lwboundingBox_0.Bottom, edge_0.StartPoint.XWhole, edge_0.StartPoint.YWhole, edge_0.EndPoint.XWhole, edge_0.EndPoint.YWhole);
	}

	private static bool smethod_4(RectangleF rectangleF_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		return IntersectionHelper.CheckIntersection(rectangleF_0.Left, rectangleF_0.Top, rectangleF_0.Right, rectangleF_0.Bottom, unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole);
	}

	public static PolygonCollisionResult InternalPolygonCollisionAndReturnForXAxisB(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 0.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		int num5 = closeShapeTool_0.PolylinePoints.Count - 1;
		int num6 = closeShapeTool_1.PolylinePoints.Count - 1;
		for (int i = 1; i <= num5; i++)
		{
			for (int j = 1; j <= num6; j++)
			{
				UnitPoint unitPoint_ = closeShapeTool_0.PolylinePoints[i - 1];
				UnitPoint unitPoint_2 = closeShapeTool_0.PolylinePoints[i % num5];
				UnitPoint unitPoint_3 = closeShapeTool_1.PolylinePoints[j - 1];
				UnitPoint unitPoint_4 = closeShapeTool_1.PolylinePoints[j % num6];
				PolygonCollisionResult result2 = LineLineIntersection(unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4, 10000.0);
				if (result2.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect)
				{
					result2.WillIntersect = true;
					result2.Intersect = true;
					result2.MinimumTranslationVector = new Vector2(0f, result2.MinimumTranslationVector.Y + 1f);
					result2.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result2;
				}
			}
		}
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
		}
		else
		{
			if (double_0 > 0.0)
			{
				foreach (UnitPoint polylinePoint in closeShapeTool_1.PolylinePoints)
				{
					if (IsPointInShape(closeShapeTool_0.PolylinePoints, polylinePoint, double_0))
					{
						result.WillIntersect = true;
						result.Intersect = true;
						result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
						result.MinimumTranslationVector = new Vector2(0f, 1f);
						return result;
					}
				}
			}
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
		}
		return result;
	}

	public static PolygonCollisionResult InternalPolygonCollisionAndReturnForXAxisV1(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 0.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		List<Edge> list = new List<Edge>();
		List<Edge> list2 = new List<Edge>();
		int count = closeShapeTool_0.Edges.Count;
		int count2 = closeShapeTool_1.Edges.Count;
		if (count > 20)
		{
			for (int i = 0; i < count; i++)
			{
				if (smethod_0(closeShapeTool_1.BoundingBox, closeShapeTool_0.Edges[i].StartPoint, closeShapeTool_0.Edges[i].EndPoint))
				{
					list.Add(closeShapeTool_0.Edges[i]);
				}
			}
		}
		else
		{
			list = closeShapeTool_0.Edges;
		}
		if (count2 > 20)
		{
			for (int j = 0; j < count2; j++)
			{
				if (smethod_0(closeShapeTool_0.BoundingBox, closeShapeTool_1.Edges[j].StartPoint, closeShapeTool_1.Edges[j].EndPoint))
				{
					list2.Add(closeShapeTool_1.Edges[j]);
				}
			}
		}
		else
		{
			list2 = closeShapeTool_1.Edges;
		}
		double num5 = double.PositiveInfinity;
		for (int k = 0; k < list.Count; k++)
		{
			for (int l = 0; l < list2.Count; l++)
			{
				double double_1 = 0.0;
				double double_2 = 0.0;
				switch (IntersectionHelper.LineSegmentsIntersect(list[k].StartPoint.X, list[k].StartPoint.Y, list[k].EndPoint.X, list[k].EndPoint.Y, list2[l].StartPoint.X, list2[l].StartPoint.Y, list2[l].EndPoint.X, list2[l].EndPoint.Y, ref double_1, ref double_2))
				{
				case IntersectionHelper.IntersectionResult.Parallel:
					if (list[k].StartPoint.X != list[k].EndPoint.X || list2[l].StartPoint.X != list2[l].EndPoint.X || list[k].StartPoint.X != list2[l].EndPoint.X)
					{
						if (list[k].StartPoint.Y == list[k].EndPoint.Y && list2[l].StartPoint.Y == list2[l].EndPoint.Y && list[k].StartPoint.Y == list2[l].EndPoint.Y)
						{
							result.WillIntersect = true;
							result.Intersect = true;
							result.MinimumTranslationVector = new Vector2(0f, 1f);
							result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
							return result;
						}
						break;
					}
					num5 = Math.Max(list[k].StartPoint.Y, list[k].EndPoint.Y) - Math.Min(list2[l].StartPoint.Y, list2[l].EndPoint.Y);
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num5);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				case IntersectionHelper.IntersectionResult.Intersection:
				{
					double num6 = list[k].StartPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(list[k].StartPoint.X, 0.0), new UnitPoint(list[k].StartPoint.X, int_0), list2[l].StartPoint, list2[l].EndPoint).Y;
					double num7 = list[k].EndPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(list[k].EndPoint.X, 0.0), new UnitPoint(list[k].EndPoint.X, int_0), list2[l].StartPoint, list2[l].EndPoint).Y;
					double num8 = LineHelper.LinesIntersectPoint(new UnitPoint(list2[l].StartPoint.X, 0.0), new UnitPoint(list2[l].StartPoint.X, int_0), list[k].StartPoint, list[k].EndPoint).Y - list2[l].StartPoint.Y;
					double num9 = LineHelper.LinesIntersectPoint(new UnitPoint(list2[l].EndPoint.X, 0.0), new UnitPoint(list2[l].EndPoint.X, int_0), list[k].StartPoint, list[k].EndPoint).Y - list2[l].EndPoint.Y;
					double num10 = Math.Max(double.IsNaN(num6) ? double.NegativeInfinity : num6, double.IsNaN(num7) ? double.NegativeInfinity : num7);
					double num11 = Math.Max(double.IsNaN(num8) ? double.NegativeInfinity : num8, double.IsNaN(num9) ? double.NegativeInfinity : num9);
					double num12 = ((num10 > num11) ? num10 : num11);
					if (double.IsNegativeInfinity(num12))
					{
						num12 = Math.Abs(list2[l].StartPoint.Y - list2[l].EndPoint.Y);
					}
					if (num5 == double.PositiveInfinity)
					{
						num5 = num12;
					}
					else if (num12 > num5)
					{
						num5 = num12;
					}
					result.MinimumTranslationVector = new Vector2(0f, (float)num5);
					result.WillIntersect = true;
					result.Intersect = true;
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
				}
			}
		}
		if (num5 != double.PositiveInfinity)
		{
			result.WillIntersect = true;
			result.Intersect = true;
			result.MinimumTranslationVector = new Vector2(0f, (float)num5);
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
		}
		else
		{
			result.WillIntersect = false;
			result.Intersect = false;
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			}
			else
			{
				if (double_0 > 0.0 && IsShapeWithinHitWidth(closeShapeTool_0, closeShapeTool_1, double_0))
				{
					result.WillIntersect = true;
					result.Intersect = true;
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					result.MinimumTranslationVector = new Vector2(0f, 1f);
					return result;
				}
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			}
		}
		return result;
	}

	public static PolygonCollisionResult InternalPolygonCollisionAndReturnForXAxisFinal(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 0.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		List<Edge> list = new List<Edge>();
		List<Edge> list2 = new List<Edge>();
		int count = closeShapeTool_0.Edges.Count;
		int count2 = closeShapeTool_1.Edges.Count;
		if (count > 20)
		{
			for (int i = 0; i < count; i++)
			{
				if (smethod_0(closeShapeTool_1.BoundingBox, closeShapeTool_0.Edges[i].StartPoint, closeShapeTool_0.Edges[i].EndPoint))
				{
					list.Add(closeShapeTool_0.Edges[i]);
				}
			}
		}
		else
		{
			list = closeShapeTool_0.Edges;
		}
		if (count2 > 20)
		{
			for (int j = 0; j < count2; j++)
			{
				if (smethod_0(closeShapeTool_0.BoundingBox, closeShapeTool_1.Edges[j].StartPoint, closeShapeTool_1.Edges[j].EndPoint))
				{
					list2.Add(closeShapeTool_1.Edges[j]);
				}
			}
		}
		else
		{
			list2 = closeShapeTool_1.Edges;
		}
		List<Edge> list3 = list.OrderByDescending((Edge edge_0) => Math.Abs(edge_0.StartPoint.Y - edge_0.EndPoint.Y)).ToList();
		List<Edge> list4 = list2.OrderBy((Edge edge_0) => Math.Min(edge_0.StartPoint.Y, edge_0.EndPoint.Y)).ToList();
		if (list3.Count != 0 && list4.Count != 0)
		{
			for (int num5 = 0; num5 < list3.Count; num5++)
			{
				for (int num6 = 0; num6 < list4.Count; num6++)
				{
					PolygonCollisionResult result2 = LineLineIntersection(list3[num5].StartPoint, list3[num5].EndPoint, list4[num6].StartPoint, list4[num6].EndPoint, int_0);
					if (result2.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect)
					{
						result2.MinimumTranslationVector = new Vector2(0f, result2.MinimumTranslationVector.Y);
						result2.WillIntersect = true;
						result2.Intersect = true;
						result2.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
						return result2;
					}
				}
			}
		}
		result.WillIntersect = false;
		result.Intersect = false;
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			if (list2.Count > 0)
			{
				double num7 = Math.Abs(list2[0].StartPoint.Y - list2[0].EndPoint.Y) + 1.0;
				result.MinimumTranslationVector = new Vector2(0f, (float)num7);
			}
			else
			{
				result.MinimumTranslationVector = new Vector2(0f, 1f);
			}
		}
		else
		{
			if (double_0 > 0.0 && IsShapeWithinHitWidth(closeShapeTool_0, closeShapeTool_1, double_0))
			{
				result.WillIntersect = true;
				result.Intersect = true;
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
				result.MinimumTranslationVector = new Vector2(0f, 1f);
				return result;
			}
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
		}
		return result;
	}

	public static PolygonCollisionResult InternalPolygonCollisionAndReturnForXAxis(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (0.0 < double_0)
		{
			RectangleF boundingBox = closeShapeTool_0.BoundingBox;
			RectangleF boundingBox2 = closeShapeTool_1.BoundingBox;
			boundingBox.Inflate(double_0, double_0);
			boundingBox2.Inflate(double_0, double_0);
			if (!boundingBox.IntersectsWith(boundingBox2))
			{
				result.WillIntersect = false;
				result.Intersect = false;
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				return result;
			}
		}
		else if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius + double_0, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius + double_0, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				result.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect);
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius + double_0, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				result.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect);
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		List<Edge> list = new List<Edge>();
		List<Edge> list2 = new List<Edge>();
		List<Edge> edges = closeShapeTool_0.Edges;
		List<Edge> edges2 = closeShapeTool_1.Edges;
		int count = edges.Count;
		int count2 = edges2.Count;
		if (count > 20)
		{
			for (int i = 0; i < count; i++)
			{
				if (smethod_0(closeShapeTool_1.BoundingBox, edges[i].StartPoint, edges[i].EndPoint))
				{
					list.Add(edges[i]);
				}
			}
		}
		else
		{
			list = edges;
		}
		if (count2 > 20)
		{
			for (int j = 0; j < count2; j++)
			{
				if (smethod_0(closeShapeTool_0.BoundingBox, edges2[j].StartPoint, edges2[j].EndPoint))
				{
					list2.Add(edges2[j]);
				}
			}
		}
		else
		{
			list2 = edges2;
		}
		List<Edge> list3 = list;
		List<Edge> list4 = list2;
		if (list3.Count != 0 && list4.Count != 0)
		{
			for (int k = 0; k < list3.Count; k++)
			{
				for (int l = 0; l < list4.Count; l++)
				{
					if (smethod_2(list3[k].LWBoundingBox, list4[l]))
					{
						PolygonCollisionResult result2 = LineLineIntersection(list3[k].StartPoint, list3[k].EndPoint, list4[l].StartPoint, list4[l].EndPoint, int_0);
						if (result2.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect)
						{
							result2.MinimumTranslationVector = new Vector2(0f, result2.MinimumTranslationVector.Y);
							result2.WillIntersect = true;
							result2.Intersect = true;
							result2.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
							return result2;
						}
					}
				}
			}
		}
		result.WillIntersect = false;
		result.Intersect = false;
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			if (list2.Count > 0)
			{
				double num5 = Math.Abs(list2[0].StartPoint.Y - list2[0].EndPoint.Y) + 1.0;
				result.MinimumTranslationVector = new Vector2(0f, (float)num5);
			}
			else
			{
				result.MinimumTranslationVector = new Vector2(0f, 1f);
			}
		}
		else
		{
			if (double_0 > 0.0 && IsShapeWithinHitWidth(closeShapeTool_0, closeShapeTool_1, double_0))
			{
				result.WillIntersect = true;
				result.Intersect = true;
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
				result.MinimumTranslationVector = new Vector2(0f, 1f);
				return result;
			}
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
		}
		return result;
	}

	public static PolygonCollisionResult CheckCollision(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		RectangleF boundingBox = closeShapeTool_0.BoundingBox;
		RectangleF boundingBox2 = closeShapeTool_1.BoundingBox;
		boundingBox.Inflate(double_0, double_0);
		boundingBox2.Inflate(double_0, double_0);
		if (!boundingBox.IntersectsWith(boundingBox2))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius + double_0, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius + double_0, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				result.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect);
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius + double_0, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				result.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect);
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		List<Edge> list = new List<Edge>();
		List<Edge> list2 = new List<Edge>();
		List<Edge> edges = closeShapeTool_0.Edges;
		List<Edge> edges2 = closeShapeTool_1.Edges;
		int count = edges.Count;
		int count2 = edges2.Count;
		if (count > 20)
		{
			for (int i = 0; i < count; i++)
			{
				if (smethod_0(closeShapeTool_1.BoundingBox, edges[i].StartPoint, edges[i].EndPoint))
				{
					list.Add(edges[i]);
				}
			}
		}
		else
		{
			list = edges;
		}
		if (count2 > 20)
		{
			for (int j = 0; j < count2; j++)
			{
				if (smethod_0(closeShapeTool_0.BoundingBox, edges2[j].StartPoint, edges2[j].EndPoint))
				{
					list2.Add(edges2[j]);
				}
			}
		}
		else
		{
			list2 = edges2;
		}
		List<Edge> list3 = list;
		List<Edge> list4 = list2;
		if (list3.Count != 0 && list4.Count != 0)
		{
			for (int k = 0; k < list3.Count; k++)
			{
				for (int l = 0; l < list4.Count; l++)
				{
					if (smethod_2(list3[k].LWBoundingBox, list4[l]))
					{
						PolygonCollisionResult result2 = LineLineIntersection(list3[k].StartPoint, list3[k].EndPoint, list4[l].StartPoint, list4[l].EndPoint, int_0);
						if (result2.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect)
						{
							result2.MinimumTranslationVector = new Vector2(0f, result2.MinimumTranslationVector.Y);
							result2.WillIntersect = true;
							result2.Intersect = true;
							result2.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
							return result2;
						}
					}
				}
			}
		}
		result.WillIntersect = false;
		result.Intersect = false;
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			if (list2.Count > 0)
			{
				double num5 = Math.Abs(list2[0].StartPoint.Y - list2[0].EndPoint.Y) + 1.0;
				result.MinimumTranslationVector = new Vector2(0f, (float)num5);
			}
			else
			{
				result.MinimumTranslationVector = new Vector2(0f, 1f);
			}
		}
		else
		{
			if (IsShapeWithinHitWidth(closeShapeTool_0, closeShapeTool_1, double_0))
			{
				result.WillIntersect = true;
				result.Intersect = true;
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
				result.MinimumTranslationVector = new Vector2(0f, 1f);
				return result;
			}
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
		}
		return result;
	}

	public static PolygonCollisionResult CheckCollision(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				result.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect);
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				result.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect);
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		List<Edge> list = new List<Edge>();
		List<Edge> list2 = new List<Edge>();
		List<Edge> edges = closeShapeTool_0.Edges;
		List<Edge> edges2 = closeShapeTool_1.Edges;
		int count = edges.Count;
		int count2 = edges2.Count;
		if (count > 20)
		{
			RectangleF boundingBox = closeShapeTool_1.BoundingBox;
			boundingBox.Inflate(1.0, 1.0);
			for (int i = 0; i < count; i++)
			{
				if (smethod_4(boundingBox, edges[i].StartPoint, edges[i].EndPoint))
				{
					list.Add(edges[i]);
				}
			}
		}
		else
		{
			list = edges;
		}
		if (count2 > 20)
		{
			RectangleF boundingBox2 = closeShapeTool_0.BoundingBox;
			boundingBox2.Inflate(1.0, 1.0);
			for (int j = 0; j < count2; j++)
			{
				if (smethod_4(boundingBox2, edges2[j].StartPoint, edges2[j].EndPoint))
				{
					list2.Add(edges2[j]);
				}
			}
		}
		else
		{
			list2 = edges2;
		}
		List<Edge> list3 = list;
		List<Edge> list4 = list2;
		if (list3.Count != 0 && list4.Count != 0)
		{
			for (int k = 0; k < list3.Count; k++)
			{
				for (int l = 0; l < list4.Count; l++)
				{
					if (smethod_3(list3[k].LWBoundingBox, list4[l]))
					{
						PolygonCollisionResult result2 = LineLineIntersection(list3[k].StartPoint, list3[k].EndPoint, list4[l].StartPoint, list4[l].EndPoint, int_0);
						if (result2.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect)
						{
							result2.MinimumTranslationVector = new Vector2(0f, result2.MinimumTranslationVector.Y);
							result2.WillIntersect = true;
							result2.Intersect = true;
							result2.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
							return result2;
						}
					}
				}
			}
		}
		result.WillIntersect = false;
		result.Intersect = false;
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			if (list2.Count > 0)
			{
				double num5 = Math.Abs(list2[0].StartPoint.Y - list2[0].EndPoint.Y) + 1.0;
				result.MinimumTranslationVector = new Vector2(0f, (float)num5);
			}
			else
			{
				result.MinimumTranslationVector = new Vector2(0f, 1f);
			}
		}
		else
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
		}
		return result;
	}

	public static PolygonCollisionResult CheckAndRemoveCollision(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				result.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect);
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				result.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect);
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		List<Edge> list = new List<Edge>();
		List<Edge> list2 = new List<Edge>();
		List<Edge> edges = closeShapeTool_0.Edges;
		List<Edge> edges2 = closeShapeTool_1.Edges;
		int count = edges.Count;
		int count2 = edges2.Count;
		if (count > 20)
		{
			RectangleF boundingBox = closeShapeTool_1.BoundingBox;
			boundingBox.Inflate(1.0, 1.0);
			for (int i = 0; i < count; i++)
			{
				if (smethod_4(boundingBox, edges[i].StartPoint, edges[i].EndPoint))
				{
					list.Add(edges[i]);
				}
			}
		}
		else
		{
			list = edges;
		}
		if (count2 > 20)
		{
			RectangleF boundingBox2 = closeShapeTool_0.BoundingBox;
			boundingBox2.Inflate(1.0, 1.0);
			for (int j = 0; j < count2; j++)
			{
				if (smethod_4(boundingBox2, edges2[j].StartPoint, edges2[j].EndPoint))
				{
					list2.Add(edges2[j]);
				}
			}
		}
		else
		{
			list2 = edges2;
		}
		List<Edge> list3 = list;
		List<Edge> list4 = list2;
		if (list3.Count != 0 && list4.Count != 0)
		{
			for (int k = 0; k < list3.Count; k++)
			{
				for (int l = 0; l < list4.Count; l++)
				{
					if (smethod_3(list3[k].LWBoundingBox, list4[l]))
					{
						PolygonCollisionResult result2 = LineLineIntersection(list3[k].StartPoint, list3[k].EndPoint, list4[l].StartPoint, list4[l].EndPoint, int_0);
						if (result2.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect)
						{
							result2.MinimumTranslationVector = new Vector2(0f, result2.MinimumTranslationVector.Y);
							result2.WillIntersect = true;
							result2.Intersect = true;
							result2.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
							return result2;
						}
					}
				}
			}
		}
		result.WillIntersect = false;
		result.Intersect = false;
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			double num5 = smethod_5(closeShapeTool_0, closeShapeTool_1, int_0);
			result.MinimumTranslationVector = new Vector2(0f, (float)num5);
		}
		else
		{
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
		}
		return result;
	}

	private static double smethod_5(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		RectangleF rectangleF = new RectangleF(closeShapeTool_1.BoundingBox.X, closeShapeTool_1.BoundingBox.Y, closeShapeTool_1.BoundingBox.Width, int_0);
		double num = 0.0;
		List<Edge> edges = closeShapeTool_0.Edges;
		UnitPoint unitPoint_ = new UnitPoint(rectangleF.X, rectangleF.Y);
		UnitPoint unitPoint_2 = new UnitPoint(rectangleF.X, int_0);
		UnitPoint unitPoint_3 = new UnitPoint(rectangleF.Right, rectangleF.Y);
		UnitPoint unitPoint_4 = new UnitPoint(rectangleF.Right, int_0);
		foreach (Edge item in edges)
		{
			if (item.StartPoint.Y > rectangleF.Y && item.StartPoint.XWhole >= rectangleF.X && item.StartPoint.XWhole <= rectangleF.Right)
			{
				double num2 = item.StartPoint.Y - closeShapeTool_1.BoundingBox.Y;
				if (num2 > num)
				{
					num = num2;
				}
			}
			if (item.EndPoint.Y > rectangleF.Y && item.EndPoint.XWhole <= rectangleF.X && item.EndPoint.XWhole <= rectangleF.Right)
			{
				double num3 = item.EndPoint.Y - closeShapeTool_1.BoundingBox.Y;
				if (num3 > num)
				{
					num = num3;
				}
				continue;
			}
			PolygonCollisionResult polygonCollisionResult = LineLineIntersection(item.StartPoint, item.EndPoint, unitPoint_, unitPoint_2, int_0);
			if (polygonCollisionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect && (double)polygonCollisionResult.MinimumTranslationVector.Y > num)
			{
				num = polygonCollisionResult.MinimumTranslationVector.Y;
			}
			polygonCollisionResult = LineLineIntersection(item.StartPoint, item.EndPoint, unitPoint_3, unitPoint_4, int_0);
			if (polygonCollisionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect && (double)polygonCollisionResult.MinimumTranslationVector.Y > num)
			{
				num = polygonCollisionResult.MinimumTranslationVector.Y;
			}
		}
		return num + 1.0;
	}

	public static PolygonCollisionResult LineLineIntersection(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, double double_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		double double_1 = 0.0;
		double double_2 = 0.0;
		switch (IntersectionHelper.LineSegmentsIntersect(unitPoint_0.X, unitPoint_0.Y, unitPoint_1.X, unitPoint_1.Y, unitPoint_2.X, unitPoint_2.Y, unitPoint_3.X, unitPoint_3.Y, ref double_1, ref double_2))
		{
		case IntersectionHelper.IntersectionResult.Intersection:
		{
			double num = IntersectionHelper.FindTranslationDistance(unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3, new UnitPoint(double_1, double_2), double_0);
			result.MinimumTranslationVector = new Vector2(0f, (float)num + 1f);
			result.WillIntersect = true;
			result.Intersect = true;
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
			return result;
		}
		default:
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		case IntersectionHelper.IntersectionResult.Parallel:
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
					double num = Math.Abs(Math.Max(unitPoint_0.Y, unitPoint_1.Y) - Math.Min(unitPoint_2.Y, unitPoint_3.Y));
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num + 1f);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
				result.WillIntersect = false;
				result.Intersect = false;
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				return result;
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
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, 1f);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
				result.WillIntersect = false;
				result.Intersect = false;
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				return result;
			}
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
	}

	public static bool IsShapeWithinHitWidth(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, double double_0)
	{
		RectangleF rectangleF_0 = closeShapeTool_1.BoundingBox;
		rectangleF_0.Inflate(double_0, double_0);
		RectangleF rectangleF_1 = closeShapeTool_0.BoundingBox;
		rectangleF_1.Inflate(double_0, double_0);
		IEnumerable<Edge> enumerable = closeShapeTool_1.Edges.Where((Edge edge_0) => smethod_1(rectangleF_1, edge_0));
		IEnumerable<Edge> source = closeShapeTool_0.Edges.Where((Edge edge_0) => smethod_1(rectangleF_0, edge_0));
		foreach (Edge item in enumerable)
		{
			RectangleF rectangleF_2 = ScreenUtils.GetRectInflated(item.StartPoint, item.EndPoint, double_0);
			IEnumerable<Edge> enumerable2 = source.Where((Edge edge_0) => smethod_1(rectangleF_2, edge_0));
			foreach (Edge item2 in enumerable2)
			{
				if (!(LineHelper.FindDistanceBetweenSegments(item.StartPoint, item.EndPoint, item2.StartPoint, item2.EndPoint) >= double_0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool smethod_6(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, double double_0)
	{
		RectangleF rectangleF_0 = closeShapeTool_1.BoundingBox;
		rectangleF_0.Inflate(double_0, double_0);
		List<Edge> list = closeShapeTool_0.Edges.Where((Edge edge_0) => smethod_1(rectangleF_0, edge_0)).ToList();
		foreach (Edge item in list)
		{
			if (!IsPointInShape(closeShapeTool_1.PolylinePoints, item.StartPoint, double_0))
			{
				if (IsPointInShape(closeShapeTool_1.PolylinePoints, item.EndPoint, double_0))
				{
					return true;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	public static PolygonCollisionResult ShapeCollision(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0, ref int int_1, ref int int_2)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			int_1 = 0;
			int_2 = 1;
			return result;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			int_1 = 0;
			int_2 = 1;
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (closeShapeTool_0.IsCircle)
		{
			int_1 = 0;
			int_2 = 1;
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (closeShapeTool_1.IsCircle)
		{
			int_1 = 0;
			int_2 = 1;
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 0.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		int num5 = closeShapeTool_0.PolylinePoints.Count - 1;
		int num6 = closeShapeTool_1.PolylinePoints.Count - 1;
		double num7 = double.PositiveInfinity;
		for (int i = int_1 + 1; i <= num5; i++)
		{
			for (int j = int_2 + 1; j <= num6; j++)
			{
				UnitPoint unitPoint = closeShapeTool_0.PolylinePoints[i - 1];
				UnitPoint unitPoint2 = closeShapeTool_0.PolylinePoints[i % num5];
				UnitPoint unitPoint_ = closeShapeTool_1.PolylinePoints[j - 1];
				UnitPoint unitPoint_2 = closeShapeTool_1.PolylinePoints[j % num6];
				if (LineHelper.LinesIntersect(unitPoint, unitPoint2, unitPoint_, unitPoint_2))
				{
					double num8 = unitPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint.X, 0.0), new UnitPoint(unitPoint.X, int_0), unitPoint_, unitPoint_2).Y;
					double num9 = unitPoint2.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint2.X, 0.0), new UnitPoint(unitPoint2.X, int_0), unitPoint_, unitPoint_2).Y;
					double num10 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_.X, 0.0), new UnitPoint(unitPoint_.X, int_0), unitPoint, unitPoint2).Y - unitPoint_.Y;
					double num11 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_2.X, 0.0), new UnitPoint(unitPoint_2.X, int_0), unitPoint, unitPoint2).Y - unitPoint_2.Y;
					double num12 = Math.Max(double.IsNaN(num8) ? double.NegativeInfinity : num8, double.IsNaN(num9) ? double.NegativeInfinity : num9);
					double num13 = Math.Max(double.IsNaN(num10) ? double.NegativeInfinity : num10, double.IsNaN(num11) ? double.NegativeInfinity : num11);
					double num14 = ((num12 > num13) ? num12 : num13);
					if (double.IsNegativeInfinity(num14))
					{
						num14 = Math.Abs(unitPoint_.Y - unitPoint_2.Y);
					}
					if (num7 == double.PositiveInfinity)
					{
						num7 = num14;
					}
					else if (num14 > num7)
					{
						num7 = num14;
					}
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num7);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					int_1 = i - 1;
					int_2 = j - 1;
					return result;
				}
			}
		}
		if (num7 != double.PositiveInfinity)
		{
			result.WillIntersect = true;
			result.Intersect = true;
			result.MinimumTranslationVector = new Vector2(0f, (float)num7);
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
		}
		else
		{
			result.WillIntersect = false;
			result.Intersect = false;
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			}
			else
			{
				if (double_0 > 0.0)
				{
					foreach (UnitPoint polylinePoint in closeShapeTool_1.PolylinePoints)
					{
						if (IsPointInShape(closeShapeTool_0.PolylinePoints, polylinePoint, double_0))
						{
							result.WillIntersect = true;
							result.Intersect = true;
							result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
							result.MinimumTranslationVector = new Vector2(0f, 1f);
							return result;
						}
					}
				}
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			}
		}
		return result;
	}

	public static PolygonCollisionResult PolygonCollisionDetection(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, ICanvas icanvas_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			result.WillIntersect = false;
			result.Intersect = false;
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		}
		bool flag = smethod_9(closeShapeTool_0);
		bool flag2 = smethod_9(closeShapeTool_1);
		if (flag && flag2)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
			return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		if (flag)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			CollisionStatus collisionStatus;
			while (true)
			{
				if (num2 <= num)
				{
					collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_7(collisionStatus);
		}
		if (flag2)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			CollisionStatus collisionStatus2;
			while (true)
			{
				if (num4 <= num3)
				{
					collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius, 0.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
				}
				else
				{
					result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
				}
				result.Intersect = false;
				result.WillIntersect = false;
				return result;
			}
			return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
		}
		int num5 = closeShapeTool_0.PolylinePoints.Count - 1;
		int num6 = closeShapeTool_1.PolylinePoints.Count - 1;
		double num7 = double.PositiveInfinity;
		for (int i = 1; i <= num5; i++)
		{
			for (int j = 1; j <= num6; j++)
			{
				UnitPoint unitPoint = closeShapeTool_0.PolylinePoints[i - 1];
				UnitPoint unitPoint2 = closeShapeTool_0.PolylinePoints[i % num5];
				UnitPoint unitPoint_ = closeShapeTool_1.PolylinePoints[j - 1];
				UnitPoint unitPoint_2 = closeShapeTool_1.PolylinePoints[j % num6];
				if (LineHelper.LinesIntersect(unitPoint, unitPoint2, unitPoint_, unitPoint_2))
				{
					double num8 = unitPoint.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint.X, 0.0), new UnitPoint(unitPoint.X, int_0), unitPoint_, unitPoint_2).Y;
					double num9 = unitPoint2.Y - LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint2.X, 0.0), new UnitPoint(unitPoint2.X, int_0), unitPoint_, unitPoint_2).Y;
					double num10 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_.X, 0.0), new UnitPoint(unitPoint_.X, int_0), unitPoint, unitPoint2).Y - unitPoint_.Y;
					double num11 = LineHelper.LinesIntersectPoint(new UnitPoint(unitPoint_2.X, 0.0), new UnitPoint(unitPoint_2.X, int_0), unitPoint, unitPoint2).Y - unitPoint_2.Y;
					double num12 = Math.Max(double.IsNaN(num8) ? double.NegativeInfinity : num8, double.IsNaN(num9) ? double.NegativeInfinity : num9);
					double num13 = Math.Max(double.IsNaN(num10) ? double.NegativeInfinity : num10, double.IsNaN(num11) ? double.NegativeInfinity : num11);
					double num14 = ((num12 > num13) ? num12 : num13);
					if (double.IsNegativeInfinity(num14))
					{
						num14 = Math.Abs(unitPoint_.Y - unitPoint_2.Y);
					}
					if (num7 == double.PositiveInfinity)
					{
						num7 = num14;
					}
					else if (num14 > num7)
					{
						num7 = num14;
					}
					result.WillIntersect = true;
					result.Intersect = true;
					result.MinimumTranslationVector = new Vector2(0f, (float)num7);
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					return result;
				}
			}
		}
		if (num7 != double.PositiveInfinity)
		{
			result.WillIntersect = true;
			result.Intersect = true;
			result.MinimumTranslationVector = new Vector2(0f, (float)num7);
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
		}
		else
		{
			foreach (UnitPoint polylinePoint in closeShapeTool_1.PolylinePoints)
			{
				if (IsPointInShape(icanvas_0, closeShapeTool_0.PolylinePoints, polylinePoint))
				{
					result.WillIntersect = true;
					result.Intersect = true;
					result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
					result.MinimumTranslationVector = new Vector2(0f, 1f);
					return result;
				}
			}
			result.WillIntersect = false;
			result.Intersect = false;
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			}
			else
			{
				result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			}
		}
		return result;
	}

	private static PolygonCollisionResult smethod_7(CollisionStatus collisionStatus_0)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		result.WillIntersect = false;
		result.Intersect = false;
		switch (collisionStatus_0.Intersection)
		{
		case CollisionStatus.IntersectionStatus.NoIntersection:
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		case CollisionStatus.IntersectionStatus.Intersection:
			result.Intersect = true;
			result.WillIntersect = true;
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
			break;
		case CollisionStatus.IntersectionStatus.IsInside:
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			break;
		}
		result.MinimumTranslationVector = new Vector2(0f, (float)collisionStatus_0.CollisionRemovalDistanceY);
		return result;
	}

	private static PolygonCollisionResult smethod_8(CollisionStatus collisionStatus_0, double double_0, double double_1, double double_2)
	{
		PolygonCollisionResult result = new PolygonCollisionResult(bool_0: true);
		result.WillIntersect = false;
		result.Intersect = false;
		switch (collisionStatus_0.Intersection)
		{
		case CollisionStatus.IntersectionStatus.NoIntersection:
			result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
			return result;
		case CollisionStatus.IntersectionStatus.Intersection:
			result.Intersect = true;
			result.WillIntersect = true;
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
			break;
		case CollisionStatus.IntersectionStatus.IsInside:
			result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
			break;
		}
		result.MinimumTranslationVector = new Vector2(0f, (float)(double_0 + collisionStatus_0.CollisionRemovalDistanceY - double_1 - double_2));
		return result;
	}

	private static bool smethod_9(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1)
		{
			return closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle;
		}
		return false;
	}

	public static ManualNestingCollisionResult ManualNestingCollisionTest(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		ManualNestingCollisionResult manualNestingCollisionResult = new ManualNestingCollisionResult();
		if (!closeShapeTool_0.BoundingBox.IntersectsWith(closeShapeTool_1.BoundingBox))
		{
			manualNestingCollisionResult.IntersectionResult = IntersectionDetectionHelper.IntersectionResult.NoIntersection;
			return manualNestingCollisionResult;
		}
		if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			manualNestingCollisionResult.IntersectionResult = IntersectionDetectionHelper.CheckIntersection(circleParameter.CenterPoint, circleParameter.Radius, circleParameter2.CenterPoint, circleParameter2.Radius);
			return manualNestingCollisionResult;
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num = closeShapeTool_1.PolylinePoints.Count - 1;
			int num2 = 1;
			IntersectionDetectionHelper.IntersectionResult intersectionResult;
			while (true)
			{
				if (num2 <= num)
				{
					intersectionResult = IntersectionDetectionHelper.CheckIntersection(circleParameter3.CenterPoint, circleParameter3.Radius, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2]);
					if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
					{
						break;
					}
					num2++;
					continue;
				}
				manualNestingCollisionResult.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) ? IntersectionDetectionHelper.IntersectionResult.IsInside : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				return manualNestingCollisionResult;
			}
			manualNestingCollisionResult.IntersectionResult = intersectionResult;
			return manualNestingCollisionResult;
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
			int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
			int num4 = 1;
			IntersectionDetectionHelper.IntersectionResult intersectionResult2;
			while (true)
			{
				if (num4 <= num3)
				{
					intersectionResult2 = IntersectionDetectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius);
					if (intersectionResult2 == IntersectionDetectionHelper.IntersectionResult.Intersection)
					{
						break;
					}
					num4++;
					continue;
				}
				manualNestingCollisionResult.IntersectionResult = (closeShapeTool_0.IsPointInside(circleParameter4.CenterPoint) ? IntersectionDetectionHelper.IntersectionResult.IsInside : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				return manualNestingCollisionResult;
			}
			manualNestingCollisionResult.IntersectionResult = intersectionResult2;
			return manualNestingCollisionResult;
		}
		List<Edge> list = new List<Edge>();
		List<Edge> list2 = new List<Edge>();
		List<Edge> edges = closeShapeTool_0.Edges;
		List<Edge> edges2 = closeShapeTool_1.Edges;
		int count = edges.Count;
		int count2 = edges2.Count;
		if (count > 20)
		{
			for (int i = 0; i < count; i++)
			{
				if (smethod_0(closeShapeTool_1.BoundingBox, edges[i].StartPoint, edges[i].EndPoint))
				{
					list.Add(edges[i]);
				}
			}
		}
		else
		{
			list = edges;
		}
		if (count2 > 20)
		{
			for (int j = 0; j < count2; j++)
			{
				if (smethod_0(closeShapeTool_0.BoundingBox, edges2[j].StartPoint, edges2[j].EndPoint))
				{
					list2.Add(edges2[j]);
				}
			}
		}
		else
		{
			list2 = edges2;
		}
		List<Edge> list3 = list;
		List<Edge> list4 = list2;
		if (list3.Count != 0 && list4.Count != 0)
		{
			for (int k = 0; k < list3.Count; k++)
			{
				for (int l = 0; l < list4.Count; l++)
				{
					if (smethod_2(list3[k].LWBoundingBox, list4[l]))
					{
						IntersectionDetectionHelper.IntersectionResult intersectionResult3 = IntersectionDetectionHelper.LineLineIntersection(list3[k].StartPoint, list3[k].EndPoint, list4[l].StartPoint, list4[l].EndPoint);
						if (intersectionResult3 == IntersectionDetectionHelper.IntersectionResult.Intersection)
						{
							manualNestingCollisionResult.IntersectionResult = intersectionResult3;
							return manualNestingCollisionResult;
						}
					}
				}
			}
		}
		manualNestingCollisionResult.IntersectionResult = (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]) ? IntersectionDetectionHelper.IntersectionResult.IsInside : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		return manualNestingCollisionResult;
	}

	[CompilerGenerated]
	private static double smethod_10(Edge edge_0)
	{
		return Math.Abs(edge_0.StartPoint.Y - edge_0.EndPoint.Y);
	}

	[CompilerGenerated]
	private static double smethod_11(Edge edge_0)
	{
		return Math.Min(edge_0.StartPoint.Y, edge_0.EndPoint.Y);
	}
}
