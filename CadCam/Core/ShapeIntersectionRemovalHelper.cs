using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class ShapeIntersectionRemovalHelper
{
	[CompilerGenerated]
	private sealed class Class2568
	{
		private sealed class Class2569
		{
			public Class2568 class2568_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return ManualNestingCloseShapeIntersectsForCopyAsArray(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection;
			}
		}

		public List<CAMShapeTool> list_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return list_0.Any((CAMShapeTool cAMShapeTool) => ManualNestingCloseShapeIntersectsForCopyAsArray(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
	}

	[CompilerGenerated]
	private sealed class Class2570
	{
		private sealed class Class2571
		{
			public Class2570 class2570_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return ManualNestingCloseShapeIntersectsForCopyAsArray(closeShapeTool_1, closeShapeTool_0).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection;
			}
		}

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return list_0.Any((CloseShapeTool closeShapeTool_1) => ManualNestingCloseShapeIntersectsForCopyAsArray(closeShapeTool_1, closeShapeTool_0).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
	}

	[CompilerGenerated]
	private sealed class Class2572
	{
		private sealed class Class2573
		{
			public Class2572 class2572_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return ManualNestingCloseShapeIntersectsForCopyAsArray(closeShapeTool_1, closeShapeTool_0).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection;
			}
		}

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return list_0.Any((CloseShapeTool closeShapeTool_1) => ManualNestingCloseShapeIntersectsForCopyAsArray(closeShapeTool_1, closeShapeTool_0).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
	}

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_1;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_2;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_3;

	public static ShapeIntersectionResult CheckAndRemoveCollisionQuickly(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			if (!closeShapeTool_0.DistanceOffset.IsZero)
			{
				circleParameter = circleParameter.CloneParameter() as CircleParameter;
				circleParameter.AddOffset(closeShapeTool_0.DistanceOffset);
			}
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
				if (!closeShapeTool_1.DistanceOffset.IsZero)
				{
					circleParameter2 = circleParameter2.CloneParameter() as CircleParameter;
					circleParameter2.AddOffset(closeShapeTool_1.DistanceOffset);
				}
				CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleCircleIntersection(circleParameter, circleParameter2, 1.0);
				if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.IsInside)
				{
					collisionStatus.CollisionRemovalDistanceY = ShapeIntersectionHelperExtended.CircleCircleInsideRemovalVerticalDistance(circleParameter, circleParameter2, 1.0);
				}
				return smethod_0(collisionStatus);
			}
			List<IShapeParameter> lineCurves = closeShapeTool_1.LineCurves;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersection(rectangleF_, lineCurves);
			foreach (IShapeParameter item in list)
			{
				if (item is LineParameter)
				{
					LineParameter movingLine = item as LineParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleLineIntersection(circleParameter, movingLine, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus2);
					}
				}
				else if (item is CurveParameter)
				{
					CurveParameter movingCurve = item as CurveParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.CircleCurveIntersection(circleParameter, movingCurve, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus3);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
			{
				double double_ = ShapeIntersectionHelperExtended.CircleInsideRemovalVerticalDistance(circleParameter, lineCurves);
				return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_);
			}
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter3 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			if (!closeShapeTool_1.DistanceOffset.IsZero)
			{
				circleParameter3 = circleParameter3.CloneParameter() as CircleParameter;
				circleParameter3.AddOffset(closeShapeTool_1.DistanceOffset);
			}
			List<IShapeParameter> lineCurves2 = closeShapeTool_0.LineCurves;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersection(rectangleF_2, lineCurves2);
			foreach (IShapeParameter item2 in list2)
			{
				if (item2 is LineParameter)
				{
					LineParameter fixedLine = item2 as LineParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.LineCircleIntersection(fixedLine, circleParameter3, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus4);
					}
				}
				else if (item2 is CurveParameter)
				{
					CurveParameter fixedCurve = item2 as CurveParameter;
					CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.CurveCircleIntersection(fixedCurve, circleParameter3, 1.0);
					if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus5);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
			{
				double double_2 = ShapeIntersectionHelperExtended.LineCurveInsideRemovalVerticalDistance(lineCurves2, circleParameter3);
				return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_2);
			}
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		List<IShapeParameter> lineCurves3 = closeShapeTool_0.LineCurves;
		List<IShapeParameter> lineCurves4 = closeShapeTool_1.LineCurves;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersection(rectangleF_3, lineCurves3);
		List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersection(rectangleF_3, lineCurves4);
		foreach (IShapeParameter item3 in list3)
		{
			if (item3 is LineParameter)
			{
				LineParameter fixedLine2 = item3 as LineParameter;
				foreach (IShapeParameter item4 in list4)
				{
					if (item4 is LineParameter)
					{
						LineParameter movingLine2 = item4 as LineParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineLineIntersection(fixedLine2, movingLine2, 1.0);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_0(collisionStatus6);
						}
					}
					else
					{
						CurveParameter movingCurve2 = item4 as CurveParameter;
						CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.LineCurveIntersection(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_0(collisionStatus7);
						}
					}
				}
				continue;
			}
			CurveParameter fixedCurve2 = item3 as CurveParameter;
			foreach (IShapeParameter item5 in list4)
			{
				if (item5 is LineParameter)
				{
					LineParameter movingLine3 = item5 as LineParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveLineIntersection(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus8);
					}
				}
				else
				{
					CurveParameter movingCurve3 = item5 as CurveParameter;
					CollisionStatus collisionStatus9 = ShapeIntersectionHelperExtended.CurveCurveIntersection(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus9.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus9);
					}
				}
			}
		}
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
		{
			double double_3 = ShapeIntersectionHelperExtended.LineCurveLineCurveInsideRemovalVerticalDistance(lineCurves3, lineCurves4, currentLocation.Bottom, 1.0);
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_3);
		}
		return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect);
	}

	public static ShapeIntersectionResult CheckAndRemoveCollisionQuicklyExtended(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		double num = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.LineCurvesLight[0] as CircleParameter;
			if (!closeShapeTool_0.DistanceOffset.IsZero)
			{
				circleParameter = circleParameter.CloneParameter() as CircleParameter;
				circleParameter.AddOffset(closeShapeTool_0.DistanceOffset);
			}
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.LineCurvesLight[0] as CircleParameter;
				if (!closeShapeTool_1.DistanceOffset.IsZero)
				{
					circleParameter2 = circleParameter2.CloneParameter() as CircleParameter;
					circleParameter2.AddOffset(closeShapeTool_1.DistanceOffset);
				}
				CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleCircleIntersection(circleParameter, circleParameter2, num);
				if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.IsInside)
				{
					collisionStatus.CollisionRemovalDistanceY = ShapeIntersectionHelperExtended.CircleCircleInsideRemovalVerticalDistance(circleParameter, circleParameter2, num);
				}
				return smethod_0(collisionStatus);
			}
			List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
			List<CollisionStatus> list2 = new List<CollisionStatus>();
			foreach (IShapeParameter item in list)
			{
				if (item is LightLineParameter)
				{
					LightLineParameter movingLine = item as LightLineParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circleParameter, movingLine, num);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection || collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.IsInside)
					{
						return smethod_0(collisionStatus2);
					}
					list2.Add(collisionStatus2);
				}
				else if (item is LightCurveParameter)
				{
					LightCurveParameter movingCurve = item as LightCurveParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.CircleCurveIntersectionExtended(circleParameter, movingCurve, num);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection || collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.IsInside)
					{
						return smethod_0(collisionStatus3);
					}
					list2.Add(collisionStatus3);
				}
			}
			if (!closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]) && !closeShapeTool_1.IsPointInside(closeShapeTool_0.PolylinePoints[0]))
			{
				return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
			}
			double double_ = ShapeIntersectionHelperExtended.CircleInsideRemovalVerticalDistanceExtended(circleParameter, lineCurvesLight);
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter3 = closeShapeTool_1.LineCurvesLight[0] as CircleParameter;
			List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
			foreach (IShapeParameter item2 in list3)
			{
				if (item2 is LightLineParameter)
				{
					LightLineParameter fixedLine = item2 as LightLineParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.LineCircleIntersectionExtended(fixedLine, circleParameter3, num);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection || collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.IsInside)
					{
						return smethod_0(collisionStatus4);
					}
				}
				else if (item2 is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = item2 as LightCurveParameter;
					CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.CurveCircleIntersectionExtended(fixedCurve, circleParameter3, num);
					if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection || collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.IsInside)
					{
						return smethod_0(collisionStatus5);
					}
				}
			}
			if (!closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]) && !closeShapeTool_1.IsPointInside(closeShapeTool_0.PolylinePoints[0]))
			{
				return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
			}
			double double_2 = ShapeIntersectionHelperExtended.LineCurveInsideRemovalVerticalDistanceExtended(lineCurvesLight2, circleParameter3);
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_2);
		}
		List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
		List<IShapeParameter> list5 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
		foreach (IShapeParameter item3 in list4)
		{
			if (item3 is LightLineParameter)
			{
				LightLineParameter fixedLine2 = item3 as LightLineParameter;
				foreach (IShapeParameter item4 in list5)
				{
					if (item4 is LightLineParameter)
					{
						LightLineParameter movingLine2 = item4 as LightLineParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineLineIntersectionExtended(fixedLine2, movingLine2, num);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_0(collisionStatus6);
						}
					}
					else
					{
						LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
						CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.LineCurveIntersectionExtended(fixedLine2, movingCurve2, num);
						if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_0(collisionStatus7);
						}
					}
				}
				continue;
			}
			LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
			foreach (IShapeParameter item5 in list5)
			{
				if (item5 is LightLineParameter)
				{
					LightLineParameter movingLine3 = item5 as LightLineParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(fixedCurve2, movingLine3, num);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus8);
					}
				}
				else
				{
					LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
					CollisionStatus collisionStatus9 = ShapeIntersectionHelperExtended.CurveCurveIntersectionExtended(fixedCurve2, movingCurve3, num);
					if (collisionStatus9.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus9);
					}
				}
			}
		}
		if (list5.Count > 0)
		{
			for (int i = 0; i < list5.Count; i++)
			{
				IShapeParameter shapeParameter = list5[i];
				UnitPoint firstPoint = GetFirstPoint(shapeParameter);
				if (closeShapeTool_0.IsPointInside(firstPoint))
				{
					double double_3 = ShapeIntersectionHelperExtended.LineCurveLineCurveInsideRemovalVerticalDistanceExtended(lineCurvesLight3, lineCurvesLight4, currentLocation.Bottom, num);
					return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_3);
				}
			}
		}
		if (list4.Count > 0)
		{
			for (int j = 0; j < list4.Count; j++)
			{
				IShapeParameter shapeParameter2 = list4[j];
				UnitPoint firstPoint2 = GetFirstPoint(shapeParameter2);
				if (closeShapeTool_1.IsPointInside(firstPoint2))
				{
					double double_4 = ShapeIntersectionHelperExtended.LineCurveLineCurveInsideRemovalVerticalDistanceExtended(lineCurvesLight3, lineCurvesLight4, currentLocation.Bottom, num);
					return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_4);
				}
			}
		}
		return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect);
	}

	private static UnitPoint GetFirstPoint(IShapeParameter shapeParameter)
	{
		return shapeParameter.Points[0];
	}

	public static ShapeIntersectionResult CheckAndRemoveCollisionQuicklyExtended_back(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			if (!closeShapeTool_0.DistanceOffset.IsZero)
			{
				circleParameter = circleParameter.CloneParameter() as CircleParameter;
				circleParameter.AddOffset(closeShapeTool_0.DistanceOffset);
			}
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
				if (!closeShapeTool_1.DistanceOffset.IsZero)
				{
					circleParameter2 = circleParameter2.CloneParameter() as CircleParameter;
					circleParameter2.AddOffset(closeShapeTool_1.DistanceOffset);
				}
				CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleCircleIntersection(circleParameter, circleParameter2, 1.0);
				if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.IsInside)
				{
					collisionStatus.CollisionRemovalDistanceY = ShapeIntersectionHelperExtended.CircleCircleInsideRemovalVerticalDistance(circleParameter, circleParameter2, 1.0);
				}
				return smethod_0(collisionStatus);
			}
			List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
			List<CollisionStatus> list2 = new List<CollisionStatus>();
			foreach (IShapeParameter item in list)
			{
				if (item is LightLineParameter)
				{
					LightLineParameter movingLine = item as LightLineParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circleParameter, movingLine, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus2);
					}
					list2.Add(collisionStatus2);
				}
				else if (item is LightCurveParameter)
				{
					LightCurveParameter movingCurve = item as LightCurveParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.CircleCurveIntersectionExtended(circleParameter, movingCurve, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus3);
					}
					list2.Add(collisionStatus3);
				}
			}
			if (!closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) && !closeShapeTool_1.IsPointInside(closeShapeTool_0.CenterOfGravityPoint))
			{
				return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
			}
			double double_ = ShapeIntersectionHelperExtended.CircleInsideRemovalVerticalDistanceExtended(circleParameter, lineCurvesLight);
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter3 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			if (!closeShapeTool_1.DistanceOffset.IsZero)
			{
				circleParameter3 = circleParameter3.CloneParameter() as CircleParameter;
				circleParameter3.AddOffset(closeShapeTool_1.DistanceOffset);
			}
			List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
			foreach (IShapeParameter item2 in list3)
			{
				if (item2 is LightLineParameter)
				{
					LightLineParameter fixedLine = item2 as LightLineParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.LineCircleIntersectionExtended(fixedLine, circleParameter3, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus4);
					}
				}
				else if (item2 is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = item2 as LightCurveParameter;
					CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.CurveCircleIntersectionExtended(fixedCurve, circleParameter3, 1.0);
					if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus5);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
			{
				double double_2 = ShapeIntersectionHelperExtended.LineCurveInsideRemovalVerticalDistanceExtended(lineCurvesLight2, circleParameter3);
				return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_2);
			}
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
		List<IShapeParameter> list5 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
		foreach (IShapeParameter item3 in list4)
		{
			if (item3 is LightLineParameter)
			{
				LightLineParameter fixedLine2 = item3 as LightLineParameter;
				foreach (IShapeParameter item4 in list5)
				{
					if (item4 is LightLineParameter)
					{
						LightLineParameter movingLine2 = item4 as LightLineParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineLineIntersectionExtended(fixedLine2, movingLine2, 1.0);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_0(collisionStatus6);
						}
					}
					else
					{
						LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
						CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.LineCurveIntersectionExtended(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_0(collisionStatus7);
						}
					}
				}
				continue;
			}
			LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
			foreach (IShapeParameter item5 in list5)
			{
				if (item5 is LightLineParameter)
				{
					LightLineParameter movingLine3 = item5 as LightLineParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus8);
					}
				}
				else
				{
					LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
					CollisionStatus collisionStatus9 = ShapeIntersectionHelperExtended.CurveCurveIntersectionExtended(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus9.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus9);
					}
				}
			}
		}
		if (!closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) && !closeShapeTool_1.IsPointInside(closeShapeTool_0.CenterOfGravityPoint))
		{
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect);
		}
		double double_3 = ShapeIntersectionHelperExtended.LineCurveLineCurveInsideRemovalVerticalDistanceExtended(lineCurvesLight3, lineCurvesLight4, currentLocation.Bottom, 1.0);
		return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, double_3);
	}

	public static ShapeIntersectionResult CheckAndRemoveCollisionInHolesQuicklyExtended(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			if (!closeShapeTool_0.GeometryOffset.IsZero)
			{
				circleParameter = circleParameter.CloneParameter() as CircleParameter;
				circleParameter.AddOffset(closeShapeTool_0.GeometryOffset);
			}
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
				if (!closeShapeTool_1.GeometryOffset.IsZero)
				{
					circleParameter2 = circleParameter2.CloneParameter() as CircleParameter;
					circleParameter2.AddOffset(closeShapeTool_1.GeometryOffset);
				}
				CollisionStatus collisionStatus_ = ShapeIntersectionHelperExtended.CircleCircleInsideIntersection(circleParameter, circleParameter2, 1.0);
				return smethod_0(collisionStatus_);
			}
			List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
			foreach (IShapeParameter item in list)
			{
				if (item is LightLineParameter)
				{
					LightLineParameter movingLine = item as LightLineParameter;
					CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circleParameter, movingLine, 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus);
					}
				}
				else if (item is LightCurveParameter)
				{
					LightCurveParameter movingCurve = item as LightCurveParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleCurveInsideIntersectionExtended(circleParameter, movingCurve, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus2);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
			{
				return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, 0.0);
			}
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter3 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			if (!closeShapeTool_1.GeometryOffset.IsZero)
			{
				circleParameter3 = circleParameter3.CloneParameter() as CircleParameter;
				circleParameter3.AddOffset(closeShapeTool_1.GeometryOffset);
			}
			List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
			foreach (IShapeParameter item2 in list2)
			{
				if (item2 is LightLineParameter)
				{
					LightLineParameter fixedLine = item2 as LightLineParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.LineCircleIntersectionExtended(fixedLine, circleParameter3, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus3);
					}
				}
				else if (item2 is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = item2 as LightCurveParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.CurveCircleInsideIntersectionExtended(fixedCurve, circleParameter3, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus4);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
			{
				return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, 0.0);
			}
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0);
		}
		List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
		List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
		foreach (IShapeParameter item3 in list3)
		{
			if (item3 is LightLineParameter)
			{
				LightLineParameter fixedLine2 = item3 as LightLineParameter;
				foreach (IShapeParameter item4 in list4)
				{
					if (item4 is LightLineParameter)
					{
						LightLineParameter movingLine2 = item4 as LightLineParameter;
						CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.LineLineIntersectionExtended(fixedLine2, movingLine2, 1.0);
						if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_0(collisionStatus5);
						}
					}
					else
					{
						LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineCurveIntersectionExtended(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_0(collisionStatus6);
						}
					}
				}
				continue;
			}
			LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
			foreach (IShapeParameter item5 in list4)
			{
				if (item5 is LightLineParameter)
				{
					LightLineParameter movingLine3 = item5 as LightLineParameter;
					CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus7);
					}
				}
				else
				{
					LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveCurveInsideIntersectionExtended(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_0(collisionStatus8);
					}
				}
			}
		}
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint) && closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint))
		{
			return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, 0.0);
		}
		return new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect);
	}

	private static ShapeIntersectionResult smethod_0(CollisionStatus collisionStatus_0)
	{
		return collisionStatus_0.Intersection switch
		{
			CollisionStatus.IntersectionStatus.NoIntersection => new ShapeIntersectionResult(CommonEnums.eIntersectionResult.NotIntersect, 0.0), 
			CollisionStatus.IntersectionStatus.Intersection => new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsIntersect, collisionStatus_0.CollisionRemovalDistanceY), 
			CollisionStatus.IntersectionStatus.IsInside => new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, collisionStatus_0.CollisionRemovalDistanceY), 
			_ => new ShapeIntersectionResult(CommonEnums.eIntersectionResult.IsInSide, collisionStatus_0.CollisionRemovalDistanceY), 
		};
	}

	public static ManualNestingCollisionResult ManualNestingCloseShapeIntersectsForCopyAsArray(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			circleParameter.CenterPoint = closeShapeTool_0.CenterOfGravityPoint;
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
				IntersectionDetectionHelper.IntersectionResult intersectionResult_ = IntersectionDetectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius);
				return new ManualNestingCollisionResult(intersectionResult_);
			}
			List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
			foreach (IShapeParameter item in list)
			{
				if (item is LightLineParameter)
				{
					LightLineParameter movingLine = item as LightLineParameter;
					CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circleParameter, movingLine, 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus);
					}
				}
				else if (item is LightCurveParameter)
				{
					LightCurveParameter movingCurve = item as LightCurveParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(circleParameter, movingCurve, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus2);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter3 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			circleParameter3.CenterPoint = closeShapeTool_1.CenterOfGravityPoint;
			List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
			foreach (IShapeParameter item2 in list2)
			{
				if (item2 is LightLineParameter)
				{
					LightLineParameter fixedLine = item2 as LightLineParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.LineCircleIntersectionOnly(fixedLine, circleParameter3, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus3);
					}
				}
				else if (item2 is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = item2 as LightCurveParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.CurveCircleIntersectionOnly(fixedCurve, circleParameter3, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus4);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
		List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
		foreach (IShapeParameter item3 in list3)
		{
			if (item3 is LightLineParameter)
			{
				LightLineParameter fixedLine2 = item3 as LightLineParameter;
				foreach (IShapeParameter item4 in list4)
				{
					if (item4 is LightLineParameter)
					{
						LightLineParameter movingLine2 = item4 as LightLineParameter;
						CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine2, movingLine2, 1.0);
						if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus5);
						}
					}
					else
					{
						LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus6);
						}
					}
				}
				continue;
			}
			LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
			foreach (IShapeParameter item5 in list4)
			{
				if (item5 is LightLineParameter)
				{
					LightLineParameter movingLine3 = item5 as LightLineParameter;
					CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus7);
					}
				}
				else
				{
					LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus8);
					}
				}
			}
		}
		if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
		}
		return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
	}

	public static ManualNestingCollisionResult ManualNestingCloseShapeIntersects(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.LineCurvesLight.FirstOrDefault() as CircleParameter;
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.LineCurvesLight.FirstOrDefault() as CircleParameter;
				IntersectionDetectionHelper.IntersectionResult intersectionResult_ = IntersectionDetectionHelper.CheckIntersection(circleParameter.CenterPoint, circleParameter.Radius, circleParameter2.CenterPoint, circleParameter2.Radius);
				return new ManualNestingCollisionResult(intersectionResult_);
			}
			List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
			foreach (IShapeParameter item in list)
			{
				if (item is LightLineParameter)
				{
					LightLineParameter movingLine = item as LightLineParameter;
					CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circleParameter, movingLine, 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus);
					}
				}
				else if (item is LightCurveParameter)
				{
					LightCurveParameter movingCurve = item as LightCurveParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(circleParameter, movingCurve, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus2);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter movingCircle = closeShapeTool_1.LineCurvesLight.FirstOrDefault() as CircleParameter;
			List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
			foreach (IShapeParameter item2 in list2)
			{
				if (item2 is LightLineParameter)
				{
					LightLineParameter fixedLine = item2 as LightLineParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.LineCircleIntersectionOnly(fixedLine, movingCircle, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus3);
					}
				}
				else if (item2 is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = item2 as LightCurveParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.CurveCircleIntersectionOnly(fixedCurve, movingCircle, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus4);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
		List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
		foreach (IShapeParameter item3 in list3)
		{
			if (item3 is LightLineParameter)
			{
				LightLineParameter fixedLine2 = item3 as LightLineParameter;
				foreach (IShapeParameter item4 in list4)
				{
					if (item4 is LightLineParameter)
					{
						LightLineParameter movingLine2 = item4 as LightLineParameter;
						CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine2, movingLine2, 1.0);
						if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus5);
						}
					}
					else
					{
						LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus6);
						}
					}
				}
				continue;
			}
			LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
			foreach (IShapeParameter item5 in list4)
			{
				if (item5 is LightLineParameter)
				{
					LightLineParameter movingLine3 = item5 as LightLineParameter;
					CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus7);
					}
				}
				else
				{
					LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus8);
					}
				}
			}
		}
		if (!closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint) && !closeShapeTool_1.IsPointInside(closeShapeTool_0.FirstShapePoint))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
	}

	private static CollisionStatus.IntersectionStatus smethod_1(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(closeShapeTool_0.BoundingBox);
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			LineTool line = LineTool.GetLine(new LineParameter(unitPoint, ShapeHelper.GetStartPoint(drawingObject)));
			LineTool line2 = LineTool.GetLine(new LineParameter(ShapeHelper.GetEndPoint(drawingObject), unitPoint));
			list.Add(line);
			list.Add(drawingObject);
			list.Add(line2);
			CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(list, closeShapeTool_1.CloseShapeParam.DrawingObjects);
			if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
			{
				return collisionStatus.Intersection;
			}
		}
		return CollisionStatus.IntersectionStatus.NoIntersection;
	}

	public static ManualNestingCollisionResult ManualNestingInsideCloseShapeIntersects(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.LineCurvesLight.FirstOrDefault() as CircleParameter;
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.LineCurvesLight.FirstOrDefault() as CircleParameter;
				IntersectionDetectionHelper.IntersectionResult intersectionResult_ = IntersectionDetectionHelper.CheckIntersection(circleParameter.CenterPoint, circleParameter.Radius, circleParameter2.CenterPoint, circleParameter2.Radius);
				return new ManualNestingCollisionResult(intersectionResult_);
			}
			List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
			foreach (IShapeParameter item in list)
			{
				if (item is LightLineParameter)
				{
					LightLineParameter movingLine = item as LightLineParameter;
					CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circleParameter, movingLine, 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus);
					}
				}
				else if (item is LightCurveParameter)
				{
					LightCurveParameter movingCurve = item as LightCurveParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(circleParameter, movingCurve, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus2);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter movingCircle = closeShapeTool_1.LineCurvesLight.FirstOrDefault() as CircleParameter;
			List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
			foreach (IShapeParameter item2 in list2)
			{
				if (item2 is LightLineParameter)
				{
					LightLineParameter fixedLine = item2 as LightLineParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.LineCircleIntersectionOnly(fixedLine, movingCircle, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus3);
					}
				}
				else if (item2 is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = item2 as LightCurveParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.CurveCircleIntersectionOnly(fixedCurve, movingCircle, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus4);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
		List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
		foreach (IShapeParameter item3 in list3)
		{
			if (item3 is LightLineParameter)
			{
				LightLineParameter fixedLine2 = item3 as LightLineParameter;
				foreach (IShapeParameter item4 in list4)
				{
					if (item4 is LightLineParameter)
					{
						LightLineParameter movingLine2 = item4 as LightLineParameter;
						CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine2, movingLine2, 1.0);
						if (collisionStatus5.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
						{
							return smethod_2(collisionStatus5);
						}
					}
					else
					{
						LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus6.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
						{
							return smethod_2(collisionStatus6);
						}
					}
				}
				continue;
			}
			LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
			foreach (IShapeParameter item5 in list4)
			{
				if (item5 is LightLineParameter)
				{
					LightLineParameter movingLine3 = item5 as LightLineParameter;
					CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus7.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
					{
						return smethod_2(collisionStatus7);
					}
				}
				else
				{
					LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus8.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
					{
						return smethod_2(collisionStatus8);
					}
				}
			}
		}
		if (list4.Count > 0)
		{
			for (int i = 0; i < list4.Count; i++)
			{
				IShapeParameter shapeParameter = list4[i];
				UnitPoint firstPoint = GetFirstPoint(shapeParameter);
				if (closeShapeTool_0.IsPointInside(firstPoint))
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
				}
			}
		}
		if (list3.Count > 0)
		{
			for (int j = 0; j < list3.Count; j++)
			{
				IShapeParameter shapeParameter2 = list3[j];
				UnitPoint firstPoint2 = GetFirstPoint(shapeParameter2);
				if (closeShapeTool_1.IsPointInside(firstPoint2))
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
				}
			}
		}
		return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
	}

	public static bool IsShapeIntersection(List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
	{
		return list_1.Any((CAMShapeTool camshapeTool_0) => list_0.Any((CAMShapeTool cAMShapeTool) => ManualNestingCloseShapeIntersectsForCopyAsArray(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection));
	}

	public static bool IsShapeIntersection(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
	{
		return list_1.Any((CloseShapeTool closeShapeTool_0) => list_0.Any((CloseShapeTool closeShapeTool_1) => ManualNestingCloseShapeIntersectsForCopyAsArray(closeShapeTool_1, closeShapeTool_0).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection));
	}

	public static bool IsShapeInside(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
	{
		return list_1.Any((CloseShapeTool closeShapeTool_0) => list_0.Any((CloseShapeTool closeShapeTool_1) => ManualNestingCloseShapeIntersectsForCopyAsArray(closeShapeTool_1, closeShapeTool_0).IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection));
	}

	private static ManualNestingCollisionResult smethod_2(CollisionStatus collisionStatus_0)
	{
		return collisionStatus_0.Intersection switch
		{
			CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection), 
			CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection), 
			CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static bool smethod_3(CloseShapeTool closeShapeTool_0, IShapeParameter ishapeParameter_0)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		if (ishapeParameter_0 is LineParameter)
		{
			LightLineParameter movingLine = new LightLineParameter(ishapeParameter_0 as LineParameter);
			foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
			{
				switch (drawingObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					CurveParameter curveParameter = drawingObject.ShapeParam as CurveParameter;
					LightCurveParameter fixedCurve = new LightCurveParameter(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, CommonEnums.eArc3PDirection.kCCW);
					collisionStatus = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve, movingLine, 0.1);
					break;
				}
				case CommonEnums.eShape.Line:
					collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(new LightLineParameter(drawingObject.ShapeParam as LineParameter), movingLine, 0.1);
					break;
				case CommonEnums.eShape.Circle:
					collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(drawingObject.ShapeParam as CircleParameter, movingLine, 0.1);
					break;
				case CommonEnums.eShape.Arc:
				{
					ArcParameter arcParameter = drawingObject.ShapeParam as ArcParameter;
					LightCurveParameter lightCurveParameter = arcParameter.GetLightCurveParameter();
					collisionStatus = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(lightCurveParameter, movingLine, 0.1);
					break;
				}
				}
				if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
				{
					return true;
				}
			}
			return false;
		}
		CurveParameter curveParameter2 = ishapeParameter_0 as CurveParameter;
		LightCurveParameter movingCurve = new LightCurveParameter(curveParameter2.CenterPoint.XWhole, curveParameter2.CenterPoint.YWhole, curveParameter2.Radius, curveParameter2.StartPoint.XWhole, curveParameter2.StartPoint.YWhole, curveParameter2.EndPoint.XWhole, curveParameter2.EndPoint.YWhole, curveParameter2.StartAngle, curveParameter2.EndAngle, CommonEnums.eArc3PDirection.kCCW);
		foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			switch (drawingObject2.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter3 = drawingObject2.ShapeParam as CurveParameter;
				LightCurveParameter fixedCurve2 = new LightCurveParameter(curveParameter3.CenterPoint.XWhole, curveParameter3.CenterPoint.YWhole, curveParameter3.Radius, curveParameter3.StartPoint.XWhole, curveParameter3.StartPoint.YWhole, curveParameter3.EndPoint.XWhole, curveParameter3.EndPoint.YWhole, curveParameter3.StartAngle, curveParameter3.EndAngle, CommonEnums.eArc3PDirection.kCCW);
				collisionStatus = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve, 0.1);
				break;
			}
			case CommonEnums.eShape.Line:
				collisionStatus = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(new LightLineParameter(drawingObject2.ShapeParam as LineParameter), movingCurve, 0.1);
				break;
			case CommonEnums.eShape.Circle:
				collisionStatus = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(drawingObject2.ShapeParam as CircleParameter, movingCurve, 0.1);
				break;
			}
			if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
			{
				return true;
			}
		}
		return false;
	}

	public static bool LeadPointCloseShapeIntersectsOnly(CloseShapeTool closeShapeTool_0, IShapeParameter ishapeParameter_0, IShapeParameter ishapeParameter_1)
	{
		IDrawObject item;
		if (ishapeParameter_0 is LineParameter)
		{
			item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, ishapeParameter_0);
		}
		else
		{
			item = ((!(ishapeParameter_0 is ArcParameter)) ? ShapeFactory.CreateShape(CommonEnums.eShape.Curve, ishapeParameter_0) : ShapeFactory.CreateShape(CommonEnums.eShape.Arc, ishapeParameter_0));
		}
		IDrawObject item2;
		if (ishapeParameter_1 is LineParameter)
		{
			item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, ishapeParameter_1);
		}
		else
		{
			item2 = ((!(ishapeParameter_1 is ArcParameter)) ? ShapeFactory.CreateShape(CommonEnums.eShape.Curve, ishapeParameter_1) : ShapeFactory.CreateShape(CommonEnums.eShape.Arc, ishapeParameter_1));
		}
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(item);
		list.Add(item2);
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
		return LeadPointCloseShapeIntersectsOnly(closeShapeTool_0, ishapeParameter_0, ishapeParameter_1, boundingRectangle);
	}

	public static bool LeadPointCloseShapeIntersectsOnly(CloseShapeTool closeShapeTool_0, IShapeParameter ishapeParameter_0, IShapeParameter ishapeParameter_1, RectangleF rectangleF_0)
	{
		List<IShapeParameter> list = new List<IShapeParameter>();
		if (closeShapeTool_0.IsCircle)
		{
			list.Add(closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam);
		}
		else
		{
			list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_0, closeShapeTool_0.LineCurvesLight);
		}
		if (!LeadPointCloseShapeIntersectsOnly(list, ishapeParameter_0))
		{
			return LeadPointCloseShapeIntersectsOnly(list, ishapeParameter_1);
		}
		return true;
	}

	private static bool LeadPointCloseShapeIntersectsOnly(List<IShapeParameter> shapeParameters, IShapeParameter leadObject)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		if (leadObject is LineParameter)
		{
			LightLineParameter movingLine = new LightLineParameter(leadObject as LineParameter);
			foreach (IShapeParameter shapeParameter in shapeParameters)
			{
				if (shapeParameter is CircleParameter)
				{
					collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(shapeParameter as CircleParameter, movingLine, 0.1);
				}
				else if (shapeParameter is LightLineParameter)
				{
					collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(shapeParameter as LightLineParameter, movingLine, 0.1);
				}
				else if (shapeParameter is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = shapeParameter as LightCurveParameter;
					collisionStatus = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve, movingLine, 0.1);
				}
				if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
				{
					return true;
				}
			}
			return false;
		}
		CurveParameter curveParameter = leadObject as CurveParameter;
		LightCurveParameter movingCurve = new LightCurveParameter(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, CommonEnums.eArc3PDirection.kCCW);
		foreach (IShapeParameter shapeParameter2 in shapeParameters)
		{
			if (shapeParameter2 is CircleParameter)
			{
				collisionStatus = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(shapeParameter2 as CircleParameter, movingCurve, 0.1);
			}
			else if (shapeParameter2 is LightLineParameter)
			{
				collisionStatus = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(shapeParameter2 as LightLineParameter, movingCurve, 0.1);
			}
			else if (shapeParameter2 is LightCurveParameter)
			{
				LightCurveParameter fixedCurve2 = shapeParameter2 as LightCurveParameter;
				collisionStatus = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve, 0.1);
			}
			if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
			{
				return true;
			}
		}
		return false;
	}

	public static ManualNestingCollisionResult ManualNestingCloseShapeIntersectsIncludingBevel(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, bool bool_0, bool bool_1)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		closeShapeTool_0.UpdateLightLineCurveObjects();
		closeShapeTool_1.UpdateLightLineCurveObjects();
		CloseShapeTool closeShapeTool = closeShapeTool_0;
		CloseShapeTool closeShapeTool2 = closeShapeTool_1;
		if (LoopHelper.HasLoops(closeShapeTool_0))
		{
			List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
			list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
			if (list != null && list.Count > 0)
			{
				CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(list);
				closeShapeTool3.IsOuterShape = closeShapeTool_0.IsOuterShape;
				closeShapeTool = closeShapeTool3;
				closeShapeTool.CloseShapeGeometry = null;
			}
		}
		if (LoopHelper.HasLoops(closeShapeTool_1))
		{
			List<IDrawObject> list2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.ToList();
			list2.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
			if (list2 != null && list2.Count > 0)
			{
				CloseShapeTool closeShapeTool4 = CloseShapeTool.CreateCloseShapeFromShapes(list2);
				closeShapeTool4.IsOuterShape = closeShapeTool_0.IsOuterShape;
				closeShapeTool2 = closeShapeTool4;
				closeShapeTool2.CloseShapeGeometry = null;
			}
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.LineCurvesLight.FirstOrDefault() as CircleParameter;
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.LineCurvesLight.FirstOrDefault() as CircleParameter;
				IntersectionDetectionHelper.IntersectionResult intersectionResult_ = IntersectionDetectionHelper.CheckIntersection(circleParameter.CenterPoint, circleParameter.Radius, circleParameter2.CenterPoint, circleParameter2.Radius);
				return new ManualNestingCollisionResult(intersectionResult_);
			}
			List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
			foreach (IShapeParameter item in list3)
			{
				if (item is LightLineParameter)
				{
					LightLineParameter movingLine = item as LightLineParameter;
					CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circleParameter, movingLine, 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus);
					}
				}
				else if (item is LightCurveParameter)
				{
					LightCurveParameter movingCurve = item as LightCurveParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(circleParameter, movingCurve, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus2);
					}
				}
			}
			if (closeShapeTool.IsPointInside(closeShapeTool_1.FirstShapePoint) && !bool_0 && !bool_1)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_1)
			{
				bool flag = false;
				bool flag2 = false;
				foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
				{
					if (!closeShapeTool.IsPointInside(drawingObject.ShapeParam.Points[0]))
					{
						flag2 = true;
					}
					else
					{
						flag = true;
					}
					if (flag2 && flag)
					{
						break;
					}
				}
				if (flag2 && flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
				if (flag2 && !flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				}
				if (!flag2 && flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
				}
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter movingCircle = closeShapeTool_1.LineCurvesLight.FirstOrDefault() as CircleParameter;
			List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
			foreach (IShapeParameter item2 in list4)
			{
				if (item2 is LightLineParameter)
				{
					LightLineParameter fixedLine = item2 as LightLineParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.LineCircleIntersectionOnly(fixedLine, movingCircle, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus3);
					}
				}
				else if (item2 is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = item2 as LightCurveParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.CurveCircleIntersectionOnly(fixedCurve, movingCircle, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus4);
					}
				}
			}
			if (!bool_0 && !bool_1 && (closeShapeTool.IsPointInside(closeShapeTool_1.FirstShapePoint) || closeShapeTool2.IsPointInside(closeShapeTool_0.FirstShapePoint)))
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0)
			{
				bool flag3 = false;
				bool flag4 = false;
				foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
				{
					if (!closeShapeTool2.IsPointInside(drawingObject2.ShapeParam.Points[0]))
					{
						flag4 = true;
					}
					else
					{
						flag3 = true;
					}
					if (flag4 && flag3)
					{
						break;
					}
				}
				if (flag4 && flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
				if (flag4 && !flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				}
				if (!flag4 && flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
				}
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list5 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
		List<IShapeParameter> list6 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
		foreach (IShapeParameter item3 in list5)
		{
			if (item3 is LightLineParameter)
			{
				LightLineParameter fixedLine2 = item3 as LightLineParameter;
				foreach (IShapeParameter item4 in list6)
				{
					if (item4 is LightLineParameter)
					{
						LightLineParameter movingLine2 = item4 as LightLineParameter;
						CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine2, movingLine2, 1.0);
						if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus5);
						}
					}
					else
					{
						LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus6);
						}
					}
				}
				continue;
			}
			LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
			foreach (IShapeParameter item5 in list6)
			{
				if (item5 is LightLineParameter)
				{
					LightLineParameter movingLine3 = item5 as LightLineParameter;
					CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus7);
					}
				}
				else
				{
					LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus8);
					}
				}
			}
		}
		if (!bool_0 && !bool_1 && (closeShapeTool.IsPointInside(closeShapeTool_1.FirstShapePoint) || closeShapeTool2.IsPointInside(closeShapeTool_0.FirstShapePoint)))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
		}
		if (bool_1)
		{
			bool flag5 = true;
			bool flag6 = false;
			foreach (IDrawObject drawingObject3 in closeShapeTool_1.CloseShapeParam.DrawingObjects)
			{
				if (!closeShapeTool.IsPointInside(drawingObject3.ShapeParam.Points[0]))
				{
					flag5 = false;
				}
				else
				{
					flag6 = true;
				}
			}
			if (flag6 && !flag5)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
			}
			if (flag6 && flag5)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0 && bool_1)
			{
				CollisionStatus.IntersectionStatus intersectionStatus = smethod_4(closeShapeTool_0, closeShapeTool_1, bool_0, bool_1);
				if (intersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
			}
		}
		else if (bool_0)
		{
			bool flag7 = true;
			bool flag8 = false;
			foreach (IDrawObject drawingObject4 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
			{
				if (!closeShapeTool2.IsPointInside(drawingObject4.ShapeParam.Points[0]))
				{
					flag7 = false;
				}
				else
				{
					flag8 = true;
				}
			}
			if (flag8 && !flag7)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
			}
			if (flag8 && flag7)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0 && bool_1)
			{
				CollisionStatus.IntersectionStatus intersectionStatus2 = smethod_4(closeShapeTool_0, closeShapeTool_1, bool_0, bool_1);
				if (intersectionStatus2 == CollisionStatus.IntersectionStatus.Intersection)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
			}
		}
		return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
	}

	private static CollisionStatus.IntersectionStatus smethod_4(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, bool bool_0, bool bool_1)
	{
		if (bool_0 && bool_1)
		{
			CollisionStatus.IntersectionStatus intersectionStatus = smethod_1(closeShapeTool_0, closeShapeTool_1);
			CollisionStatus.IntersectionStatus intersectionStatus2 = smethod_1(closeShapeTool_1, closeShapeTool_0);
			if (intersectionStatus != CollisionStatus.IntersectionStatus.Intersection && intersectionStatus2 != CollisionStatus.IntersectionStatus.Intersection)
			{
				return CollisionStatus.IntersectionStatus.NoIntersection;
			}
			return CollisionStatus.IntersectionStatus.Intersection;
		}
		return CollisionStatus.IntersectionStatus.NoIntersection;
	}

	public static bool IsShapeIntersectionForCopyAsArray(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
	{
		foreach (CloseShapeTool item in list_1)
		{
			CloseShapeTool closeShapeTool_ = null;
			bool bool_ = false;
			bool bool_2;
			if (bool_2 = BevelShapeHelper.HasBevelCloseShape(item, BevelCuttingType.Bottom))
			{
				closeShapeTool_ = item.BottomBevelCloseShape;
				bool_ = CheckIntersectionForBothCloseShapes(item);
			}
			foreach (CloseShapeTool item2 in list_0)
			{
				CloseShapeTool closeShapeTool_2 = null;
				bool bool_3 = false;
				bool bool_4;
				if (bool_4 = BevelShapeHelper.HasBevelCloseShape(item2, BevelCuttingType.Bottom))
				{
					closeShapeTool_2 = item2.BottomBevelCloseShape;
					bool_3 = CheckIntersectionForBothCloseShapes(item2);
				}
				if (smethod_5(item, closeShapeTool_, item2, closeShapeTool_2, bool_, bool_2, bool_3, bool_4) != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckIntersectionForBothCloseShapes(CloseShapeTool closeShapeTool_0)
	{
		return BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0);
	}

	private static IntersectionDetectionHelper.IntersectionResult smethod_5(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, CloseShapeTool closeShapeTool_2, CloseShapeTool closeShapeTool_3, bool bool_0, bool bool_1, bool bool_2, bool bool_3)
	{
		IntersectionDetectionHelper.IntersectionResult intersectionResult = IntersectionDetectionHelper.IntersectionResult.NoIntersection;
		bool flag = false;
		bool flag2 = false;
		if (bool_0)
		{
			if (bool_2)
			{
				flag = true;
				flag2 = true;
				intersectionResult = smethod_6(closeShapeTool_1, closeShapeTool_3, bool_0: true, bool_1: true).IntersectionResult;
				if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag2 = false;
					intersectionResult = smethod_6(closeShapeTool_1, closeShapeTool_2, flag, bool_1: false).IntersectionResult;
				}
				if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag = false;
					flag2 = true;
					intersectionResult = smethod_6(closeShapeTool_0, closeShapeTool_3, bool_0: false, bool_1: true).IntersectionResult;
					if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag = false;
						flag2 = false;
						intersectionResult = smethod_6(closeShapeTool_0, closeShapeTool_2, bool_0: false, bool_1: false).IntersectionResult;
					}
				}
			}
			else
			{
				flag2 = false;
				if (bool_3)
				{
					flag = true;
					intersectionResult = smethod_6(closeShapeTool_1, closeShapeTool_3, bool_0: true, flag2).IntersectionResult;
					if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag = false;
						intersectionResult = smethod_6(closeShapeTool_0, closeShapeTool_3, bool_0: false, flag2).IntersectionResult;
					}
				}
				else
				{
					flag = true;
					IntersectionDetectionHelper.IntersectionResult intersectionResult2 = smethod_6(closeShapeTool_1, closeShapeTool_2, bool_0: true, flag2).IntersectionResult;
					flag = false;
					IntersectionDetectionHelper.IntersectionResult intersectionResult3 = smethod_6(closeShapeTool_0, closeShapeTool_2, bool_0: false, flag2).IntersectionResult;
					intersectionResult = ((intersectionResult2 != IntersectionDetectionHelper.IntersectionResult.NoIntersection || intersectionResult3 != IntersectionDetectionHelper.IntersectionResult.NoIntersection) ? ((intersectionResult2 != IntersectionDetectionHelper.IntersectionResult.IsInside || intersectionResult3 != IntersectionDetectionHelper.IntersectionResult.IsInside) ? IntersectionDetectionHelper.IntersectionResult.Intersection : IntersectionDetectionHelper.IntersectionResult.IsInside) : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				}
			}
		}
		else
		{
			flag = false;
			if (bool_1)
			{
				if (bool_2)
				{
					flag2 = true;
					intersectionResult = smethod_6(closeShapeTool_1, closeShapeTool_3, flag, bool_1: true).IntersectionResult;
					if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag2 = false;
						intersectionResult = smethod_6(closeShapeTool_1, closeShapeTool_2, flag, bool_1: false).IntersectionResult;
					}
				}
				else
				{
					flag2 = false;
					intersectionResult = ((!bool_3) ? smethod_6(closeShapeTool_1, closeShapeTool_2, flag, flag2).IntersectionResult : smethod_6(closeShapeTool_1, closeShapeTool_3, flag, flag2).IntersectionResult);
				}
			}
			else if (bool_2)
			{
				flag2 = true;
				intersectionResult = smethod_6(closeShapeTool_0, closeShapeTool_3, flag, bool_1: true).IntersectionResult;
				if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag2 = false;
					intersectionResult = smethod_6(closeShapeTool_0, closeShapeTool_2, flag, bool_1: false).IntersectionResult;
				}
			}
			else
			{
				flag2 = false;
				intersectionResult = ((!bool_3) ? smethod_6(closeShapeTool_0, closeShapeTool_2, flag, flag2).IntersectionResult : smethod_6(closeShapeTool_0, closeShapeTool_3, flag, flag2).IntersectionResult);
			}
		}
		return intersectionResult;
	}

	private static ManualNestingCollisionResult smethod_6(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, bool bool_0, bool bool_1)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			circleParameter.CenterPoint = closeShapeTool_0.CenterOfGravityPoint;
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
				IntersectionDetectionHelper.IntersectionResult intersectionResult_ = IntersectionDetectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius);
				return new ManualNestingCollisionResult(intersectionResult_);
			}
			List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
			foreach (IShapeParameter item in list)
			{
				if (item is LightLineParameter)
				{
					LightLineParameter movingLine = item as LightLineParameter;
					CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circleParameter, movingLine, 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus);
					}
				}
				else if (item is LightCurveParameter)
				{
					LightCurveParameter movingCurve = item as LightCurveParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(circleParameter, movingCurve, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus2);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint) && !bool_0 && !bool_1)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_1)
			{
				bool flag = false;
				bool flag2 = false;
				foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
				{
					if (!closeShapeTool_0.IsPointInside(drawingObject.ShapeParam.Points[0]))
					{
						flag2 = true;
					}
					else
					{
						flag = true;
					}
					if (flag2 && flag)
					{
						break;
					}
				}
				if (flag2 && flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
				if (flag2 && !flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				}
				if (!flag2 && flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
				}
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter circleParameter3 = closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
			circleParameter3.CenterPoint = closeShapeTool_1.CenterOfGravityPoint;
			List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
			foreach (IShapeParameter item2 in list2)
			{
				if (item2 is LightLineParameter)
				{
					LightLineParameter fixedLine = item2 as LightLineParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.LineCircleIntersectionOnly(fixedLine, circleParameter3, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus3);
					}
				}
				else if (item2 is LightCurveParameter)
				{
					LightCurveParameter fixedCurve = item2 as LightCurveParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.CurveCircleIntersectionOnly(fixedCurve, circleParameter3, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus4);
					}
				}
			}
			if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint) && !bool_0 && !bool_1)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0)
			{
				bool flag3 = false;
				bool flag4 = false;
				foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
				{
					if (!closeShapeTool_1.IsPointInside(drawingObject2.ShapeParam.Points[0]))
					{
						flag4 = true;
					}
					else
					{
						flag3 = true;
					}
					if (flag4 && flag3)
					{
						break;
					}
				}
				if (flag4 && flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
				if (flag4 && !flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				}
				if (!flag4 && flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
				}
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
		List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
		foreach (IShapeParameter item3 in list3)
		{
			if (item3 is LightLineParameter)
			{
				LightLineParameter fixedLine2 = item3 as LightLineParameter;
				foreach (IShapeParameter item4 in list4)
				{
					if (item4 is LightLineParameter)
					{
						LightLineParameter movingLine2 = item4 as LightLineParameter;
						CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine2, movingLine2, 1.0);
						if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus5);
						}
					}
					else
					{
						LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus6);
						}
					}
				}
				continue;
			}
			LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
			foreach (IShapeParameter item5 in list4)
			{
				if (item5 is LightLineParameter)
				{
					LightLineParameter movingLine3 = item5 as LightLineParameter;
					CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus7);
					}
				}
				else
				{
					LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus8);
					}
				}
			}
		}
		if (!bool_0 && !bool_1 && (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint) || closeShapeTool_1.IsPointInside(closeShapeTool_0.FirstShapePoint)))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
		}
		if (bool_1)
		{
			bool flag5 = true;
			bool flag6 = false;
			foreach (IDrawObject drawingObject3 in closeShapeTool_1.CloseShapeParam.DrawingObjects)
			{
				if (!closeShapeTool_0.IsPointInside(drawingObject3.ShapeParam.Points[0]))
				{
					flag5 = false;
				}
				else
				{
					flag6 = true;
				}
			}
			if (flag6 && !flag5)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
			}
			if (flag6 && flag5)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0 && bool_1)
			{
				CollisionStatus.IntersectionStatus intersectionStatus = smethod_4(closeShapeTool_0, closeShapeTool_1, bool_0, bool_1);
				if (intersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
			}
		}
		else if (bool_0)
		{
			bool flag7 = true;
			bool flag8 = false;
			foreach (IDrawObject drawingObject4 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
			{
				if (!closeShapeTool_1.IsPointInside(drawingObject4.ShapeParam.Points[0]))
				{
					flag7 = false;
				}
				else
				{
					flag8 = true;
				}
			}
			if (flag8 && !flag7)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
			}
			if (flag8 && flag7)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0 && bool_1)
			{
				CollisionStatus.IntersectionStatus intersectionStatus2 = smethod_4(closeShapeTool_0, closeShapeTool_1, bool_0, bool_1);
				if (intersectionStatus2 == CollisionStatus.IntersectionStatus.Intersection)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
			}
		}
		return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
	}

	public static ManualNestingCollisionResult ManualNestingCloseShapeIntersectsWithBevel(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, bool bool_0, bool bool_1)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		if (!currentLocation.IntersectsWith(currentLocation2))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		CloseShapeTool closeShapeTool = closeShapeTool_0;
		CloseShapeTool closeShapeTool2 = closeShapeTool_1;
		if (LoopHelper.HasLoops(closeShapeTool_0))
		{
			List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
			list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
			if (list != null && list.Count > 0)
			{
				CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(list);
				closeShapeTool3.IsOuterShape = closeShapeTool_0.IsOuterShape;
				closeShapeTool = closeShapeTool3;
				closeShapeTool.CloseShapeGeometry = null;
			}
		}
		if (LoopHelper.HasLoops(closeShapeTool_1))
		{
			List<IDrawObject> list2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.ToList();
			list2.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
			if (list2 != null && list2.Count > 0)
			{
				CloseShapeTool closeShapeTool4 = CloseShapeTool.CreateCloseShapeFromShapes(list2);
				closeShapeTool4.IsOuterShape = closeShapeTool_0.IsOuterShape;
				closeShapeTool2 = closeShapeTool4;
				closeShapeTool2.CloseShapeGeometry = null;
			}
		}
		if (closeShapeTool_0.IsCircle)
		{
			CircleParameter circleParameter = closeShapeTool_0.LineCurvesParameters.FirstOrDefault() as CircleParameter;
			if (closeShapeTool_1.IsCircle)
			{
				CircleParameter circleParameter2 = closeShapeTool_1.LineCurvesParameters.FirstOrDefault() as CircleParameter;
				IntersectionDetectionHelper.IntersectionResult intersectionResult_ = IntersectionDetectionHelper.CheckIntersection(circleParameter.CenterPoint, circleParameter.Radius, circleParameter2.CenterPoint, circleParameter2.Radius);
				return new ManualNestingCollisionResult(intersectionResult_);
			}
			List<IShapeParameter> lineCurvesParameters = closeShapeTool_1.LineCurvesParameters;
			RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_.Inflate(1.0, 1.0);
			List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersection(rectangleF_, lineCurvesParameters);
			foreach (IShapeParameter item in list3)
			{
				if (item is LineParameter)
				{
					LineParameter movingLine = item as LineParameter;
					CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circleParameter, movingLine, 1.0);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus);
					}
				}
				else if (item is CurveParameter)
				{
					CurveParameter movingCurve = item as CurveParameter;
					CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(circleParameter, movingCurve, 1.0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus2);
					}
				}
			}
			if (closeShapeTool.IsPointInside(closeShapeTool_1.FirstShapePoint) && !bool_0 && !bool_1)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_1)
			{
				bool flag = false;
				bool flag2 = false;
				foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
				{
					if (!closeShapeTool.IsPointInside(drawingObject.ShapeParam.Points[0]))
					{
						flag2 = true;
					}
					else
					{
						flag = true;
					}
					if (flag2 && flag)
					{
						break;
					}
				}
				if (flag2 && flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
				if (flag2 && !flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				}
				if (!flag2 && flag)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
				}
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		if (closeShapeTool_1.IsCircle)
		{
			CircleParameter movingCircle = closeShapeTool_1.LineCurvesParameters.FirstOrDefault() as CircleParameter;
			List<IShapeParameter> lineCurvesParameters2 = closeShapeTool_0.LineCurvesParameters;
			RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
			rectangleF_2.Inflate(1.0, 1.0);
			List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersection(rectangleF_2, lineCurvesParameters2);
			foreach (IShapeParameter item2 in list4)
			{
				if (item2 is LineParameter)
				{
					LineParameter fixedLine = item2 as LineParameter;
					CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.LineCircleIntersectionOnly(fixedLine, movingCircle, 1.0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus3);
					}
				}
				else if (item2 is CurveParameter)
				{
					CurveParameter fixedCurve = item2 as CurveParameter;
					CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.CurveCircleIntersectionOnly(fixedCurve, movingCircle, 1.0);
					if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus4);
					}
				}
			}
			if (!bool_0 && !bool_1 && (closeShapeTool.IsPointInside(closeShapeTool_1.FirstShapePoint) || closeShapeTool2.IsPointInside(closeShapeTool_0.FirstShapePoint)))
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0)
			{
				bool flag3 = false;
				bool flag4 = false;
				foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
				{
					if (!closeShapeTool2.IsPointInside(drawingObject2.ShapeParam.Points[0]))
					{
						flag4 = true;
					}
					else
					{
						flag3 = true;
					}
					if (flag4 && flag3)
					{
						break;
					}
				}
				if (flag4 && flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
				if (flag4 && !flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				}
				if (!flag4 && flag3)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
				}
			}
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		List<IShapeParameter> lineCurvesParameters3 = closeShapeTool_0.LineCurvesParameters;
		List<IShapeParameter> lineCurvesParameters4 = closeShapeTool_1.LineCurvesParameters;
		RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
		rectangleF_3.Inflate(1.0, 1.0);
		List<IShapeParameter> list5 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersection(rectangleF_3, lineCurvesParameters3);
		List<IShapeParameter> list6 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersection(rectangleF_3, lineCurvesParameters4);
		foreach (IShapeParameter item3 in list5)
		{
			if (item3 is LineParameter)
			{
				LineParameter fixedLine2 = item3 as LineParameter;
				foreach (IShapeParameter item4 in list6)
				{
					if (item4 is LineParameter)
					{
						LineParameter movingLine2 = item4 as LineParameter;
						CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine2, movingLine2, 1.0);
						if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus5);
						}
					}
					else
					{
						CurveParameter movingCurve2 = item4 as CurveParameter;
						CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(fixedLine2, movingCurve2, 1.0);
						if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_2(collisionStatus6);
						}
					}
				}
				continue;
			}
			CurveParameter fixedCurve2 = item3 as CurveParameter;
			foreach (IShapeParameter item5 in list6)
			{
				if (item5 is LineParameter)
				{
					LineParameter movingLine3 = item5 as LineParameter;
					CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve2, movingLine3, 1.0);
					if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus7);
					}
				}
				else
				{
					CurveParameter movingCurve3 = item5 as CurveParameter;
					CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve3, 1.0);
					if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_2(collisionStatus8);
					}
				}
			}
		}
		if (!bool_0 && !bool_1 && (closeShapeTool.IsPointInside(closeShapeTool_1.FirstShapePoint) || closeShapeTool2.IsPointInside(closeShapeTool_0.FirstShapePoint)))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
		}
		if (bool_1)
		{
			bool flag5 = true;
			bool flag6 = false;
			foreach (IDrawObject drawingObject3 in closeShapeTool_1.CloseShapeParam.DrawingObjects)
			{
				if (!closeShapeTool.IsPointInside(drawingObject3.ShapeParam.Points[0]))
				{
					flag5 = false;
				}
				else
				{
					flag6 = true;
				}
			}
			if (flag6 && !flag5)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
			}
			if (flag6 && flag5)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0 && bool_1)
			{
				CollisionStatus.IntersectionStatus intersectionStatus = smethod_4(closeShapeTool_0, closeShapeTool_1, bool_0, bool_1);
				if (intersectionStatus == CollisionStatus.IntersectionStatus.Intersection)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
			}
		}
		else if (bool_0)
		{
			bool flag7 = true;
			bool flag8 = false;
			foreach (IDrawObject drawingObject4 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
			{
				if (!closeShapeTool2.IsPointInside(drawingObject4.ShapeParam.Points[0]))
				{
					flag7 = false;
				}
				else
				{
					flag8 = true;
				}
			}
			if (flag8 && !flag7)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
			}
			if (flag8 && flag7)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
			if (bool_0 && bool_1)
			{
				CollisionStatus.IntersectionStatus intersectionStatus2 = smethod_4(closeShapeTool_0, closeShapeTool_1, bool_0, bool_1);
				if (intersectionStatus2 == CollisionStatus.IntersectionStatus.Intersection)
				{
					return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection);
				}
			}
		}
		return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
	}

	[CompilerGenerated]
	private static bool smethod_7(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_8(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_9(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_10(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}
}
