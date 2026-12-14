using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Nesting;

public class PreNestingHelper
{
	[CompilerGenerated]
	private sealed class Class750
	{
		public int int_0;

		public double double_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Rotation == int_0;
		}

		public bool method_1(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.RotationAngle == double_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class751
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class752
	{
		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public UnitPoint unitPoint_2;

		public UnitPoint unitPoint_3;

		public UnitPoint unitPoint_4;

		public UnitPoint unitPoint_5;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		}

		public void method_3(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		}

		public void method_4(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_0);
		}

		public void method_5(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_0);
		}

		public void method_6(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_7(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_8(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}

		public void method_9(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}

		public void method_10(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_5);
		}

		public void method_11(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}

		public void method_12(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_5);
		}

		public void method_13(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}
	}

	private Configuration configuration_0;

	private double double_0 = 1.0;

	private double double_1 = 1.0;

	private RectangleF rectangleF_0;

	private double double_2;

	private double double_3;

	private List<List<CAMShapeTool>> list_0 = new List<List<CAMShapeTool>>();

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_0;

	public PreNestingHelper()
	{
		configuration_0 = Configuration.GetConfiguration();
		rectangleF_0 = new RectangleF(0.0, 0.0, configuration_0.SheetWidth, configuration_0.SheetWidth);
		double_2 = configuration_0.DistanceBetweenShapes;
		double_3 = (double_2 - 1.0) / 2.0;
	}

	public NestingShapeGroup CreateNestingShapeGroup(CAMShapeTool camshapeTool_0, int int_0)
	{
		double num = 5.0;
		NestingShapeGroup nestingShapeGroup = null;
		if (int_0 > 1)
		{
			List<CAMShapeTool> list = method_0(camshapeTool_0);
			if (list != null && list.Count > 1)
			{
				List<CAMShapeTool> list2 = method_2(list[0], list[1], double_2);
				if (list2.Count == 2)
				{
					bool flag = true;
					RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
					if (!rectangleF_0.ContainsIn4Precision(boundingRectangle))
					{
						RectangleF rectangleF = new RectangleF(boundingRectangle.Left, boundingRectangle.Top, boundingRectangle.Height, boundingRectangle.Width);
						if (!rectangleF_0.ContainsIn4Precision(rectangleF))
						{
							flag = false;
						}
					}
					if (flag)
					{
						NestingHelper.MoveShapesToZeroLocation(list2);
						nestingShapeGroup = new NestingShapeGroup(list2, num);
					}
				}
			}
		}
		if (nestingShapeGroup == null)
		{
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			list3.Add(camshapeTool_0);
			nestingShapeGroup = new NestingShapeGroup(list3, num);
		}
		nestingShapeGroup.ArrayOffset = method_4(nestingShapeGroup.Shapes);
		return nestingShapeGroup;
	}

	private List<CAMShapeTool> method_0(CAMShapeTool camshapeTool_0)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CAMShapeTool> list_ = method_1(camshapeTool_0);
		NestingHelper.FilterRotations(ref list_, rectangleF_0);
		if (list_.Count == 0)
		{
			return null;
		}
		list_.ForEach((CAMShapeTool camshapeTool_1) =>
		{
			NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, new UnitPoint(0.0 - camshapeTool_1.CurrentLocation.Left, 0.0 - camshapeTool_1.CurrentLocation.Top));
		});
		int int_0 = NestingHelper.FindOptimumRotation(list_);
		CAMShapeTool cAMShapeTool = list_.Find((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Rotation == int_0);
		list.Add(cAMShapeTool);
		double double_0 = cAMShapeTool.RotationAngle + 180.0;
		CAMShapeTool cAMShapeTool2 = list_.FirstOrDefault((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.RotationAngle == double_0);
		if (cAMShapeTool2 == null)
		{
			return list;
		}
		list.Add(cAMShapeTool2);
		return list;
	}

	private List<CAMShapeTool> method_1(CAMShapeTool camshapeTool_0)
	{
		return list_0.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).ToList();
	}

	private List<CAMShapeTool> method_2(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, double double_4)
	{
		UnitPoint distanceOffset = new UnitPoint(0.0, 0.0);
		double num = double_1;
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		CAMShapeTool cAMShapeTool2 = camshapeTool_1.Clone() as CAMShapeTool;
		CAMShapeTool cAMShapeTool3 = ShapeHelperExtended.OffsetCamShape_Test(cAMShapeTool, double_4, out var _);
		CloseShapeTool closedShapeOuterLayer = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
		CloseShapeTool closeShapeTool_ = ShapeHelperExtended.CloseShape_OffsetTestAlgo(double_4, bool_0: false, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool, bool_1: false) as CloseShapeTool;
		UnitPoint unitPoint = new UnitPoint(0.0 - closeShapeTool_.CurrentLocation.Left, 0.0 - closeShapeTool_.CurrentLocation.Height);
		closeShapeTool_.Move(unitPoint);
		closeShapeTool_.DistanceOffset = distanceOffset;
		closeShapeTool_.UpdateMeasurements();
		ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, num));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		}
		closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - num));
		CloseShapeTool closeShapeTool = closeShapeTool_.Clone() as CloseShapeTool;
		closeShapeTool.Move(closeShapeTool_.DistanceOffset);
		closeShapeTool.DistanceOffset = distanceOffset;
		closeShapeTool.UpdateMeasurements();
		RectangleF rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool.CurrentLocation);
		CloseShapeTool closeShapeTool2 = closeShapeTool;
		closeShapeTool_.MoveShape(new UnitPoint(cAMShapeTool3.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Height + (cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top)));
		manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - num));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		}
		closeShapeTool_.MoveShape(new UnitPoint(0.0, num));
		CloseShapeTool closeShapeTool3 = closeShapeTool_.Clone() as CloseShapeTool;
		closeShapeTool3.Move(closeShapeTool_.DistanceOffset);
		closeShapeTool3.DistanceOffset = distanceOffset;
		closeShapeTool3.UpdateMeasurements();
		RectangleF rectangleF2 = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool3.CurrentLocation);
		if (rectangleF2.Area() < rectangleF.Area())
		{
			closeShapeTool2 = closeShapeTool3;
			rectangleF = rectangleF2;
		}
		closeShapeTool_.UpdateMeasurements();
		UnitPoint unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
		NestingHelper.MoveAndUpdateShape(ref closeShapeTool_, unitPoint_);
		while (closeShapeTool_.CurrentLocation.Left < cAMShapeTool.CurrentLocation.Right)
		{
			if (method_3(closedShapeOuterLayer, closeShapeTool_, 0))
			{
				rectangleF2 = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
				if (rectangleF2.Area() < rectangleF.Area())
				{
					NestingHelper.MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
					closeShapeTool2 = closeShapeTool_.Clone() as CloseShapeTool;
					rectangleF = rectangleF2;
				}
			}
			unitPoint = new UnitPoint(1.0, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
			closeShapeTool_.MoveShape(unitPoint);
		}
		RectangleF rectangleF3 = RectangleF.Union(cAMShapeTool3.CurrentLocation, closeShapeTool2.CurrentLocation);
		UnitPoint offSet = new UnitPoint(0.0 - rectangleF3.Left, 0.0 - rectangleF3.Top);
		cAMShapeTool3.Move(offSet);
		cAMShapeTool3.DistanceOffset = distanceOffset;
		cAMShapeTool3.UpdateMeasurements();
		closeShapeTool2.Move(offSet);
		closeShapeTool2.DistanceOffset = distanceOffset;
		closeShapeTool2.UpdateMeasurements();
		UnitPoint offSet2 = cAMShapeTool3.BoundingBoxCenter - cAMShapeTool.BoundingBoxCenter;
		cAMShapeTool.Move(offSet2);
		cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
		cAMShapeTool.UpdateMeasurements();
		cAMShapeTool2.UpdateMeasurements();
		UnitPoint unitPoint2 = new UnitPoint(closeShapeTool2.CurrentLocation.Left + closeShapeTool2.CurrentLocation.Width / 2.0, closeShapeTool2.CurrentLocation.Top + closeShapeTool2.CurrentLocation.Height / 2.0);
		offSet2 = unitPoint2 - cAMShapeTool2.BoundingBoxCenter;
		cAMShapeTool2.Move(offSet2);
		cAMShapeTool2.DistanceOffset = new UnitPoint(0.0, 0.0);
		cAMShapeTool2.UpdateMeasurements();
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list.Add(cAMShapeTool);
		list.Add(cAMShapeTool2);
		List<CAMShapeTool> source = list;
		source = source.OrderBy((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.CurrentLocation.Location.Y).ToList();
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
		RectangleF currentLocation = source[0].CurrentLocation;
		double num2 = boundingRectangleLight.Width * boundingRectangleLight.Height;
		double num3 = currentLocation.Width * 2.0 * currentLocation.Height;
		SizeF sizeF = method_4(new List<CAMShapeTool> { source[0] });
		num3 = ((!(sizeF.Width < sizeF.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeF.Height - double_4 * 2.0))) : ((currentLocation.Width + (sizeF.Width - double_4 * 2.0)) * currentLocation.Height));
		if (!(num3.RoundToSmallPrecision() > num2.RoundToSmallPrecision()))
		{
			List<CAMShapeTool> list2 = new List<CAMShapeTool>();
			list2.Add(source[0]);
			return list2;
		}
		return source;
	}

	private bool method_3(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1, (int)rectangleF_0.Height);
		if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
		{
			while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
			{
				closeShapeTool_1.MoveShape(new UnitPoint(0.0, (shapeIntersectionResult.VerticalDistance < 1.0) ? double_0 : shapeIntersectionResult.VerticalDistance));
				if (!rectangleF_0.ContainsIn4Precision(closeShapeTool_1.CurrentLocation))
				{
					double num = closeShapeTool_1.CurrentLocation.Left + double_1;
					PointF location = closeShapeTool_1.CurrentLocation.Location;
					UnitPoint unitPoint_ = new UnitPoint(0.0 - location.X + num, 0.0 - location.Y + rectangleF_0.Location.Y);
					closeShapeTool_1.MoveShape(unitPoint_);
				}
				if (closeShapeTool_1.CurrentLocation.Right <= rectangleF_0.Right)
				{
					shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1, (int)rectangleF_0.Height);
					continue;
				}
				return false;
			}
		}
		return true;
	}

	private SizeF method_4(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		double num = double_0;
		double num2 = double_1;
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, 0.0 - num);
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(0.0 - num2, 0.0);
		UnitPoint unitPoint_2 = default;
		ref UnitPoint reference3 = ref unitPoint_2;
		reference3 = new UnitPoint(num2, 0.0);
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		double num3 = double_3;
		foreach (CAMShapeTool item3 in ienumerable_0)
		{
			item3.UpdateMeasurementsAndLocation();
			CAMShapeTool cAMShapeTool = (CAMShapeTool)item3.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(num3);
			closeShapeTool.UpdateMeasurementsAndLocation();
			item3.OffsettedPart = closeShapeTool;
			list5.Add(closeShapeTool);
			CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
			CloseShapeTool item2 = (CloseShapeTool)closeShapeTool.Clone();
			list.Add(item2);
			list2.Add(item);
			list3.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
			list4.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
		}
		RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list5);
		UnitPoint unitPoint_3 = default;
		ref UnitPoint reference4 = ref unitPoint_3;
		reference4 = new UnitPoint(0.0, boundingRectangleLightCached.Height);
		UnitPoint unitPoint_4 = default;
		ref UnitPoint reference5 = ref unitPoint_4;
		reference5 = new UnitPoint(boundingRectangleLightCached.Width, 0.0);
		list.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		});
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		});
		list3.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		});
		list4.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		});
		double num4 = boundingRectangleLightCached.Height;
		while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list))
		{
			num4 -= num;
			list.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_0);
			});
			list3.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_0);
			});
		}
		num4 += num;
		double num5 = num4;
		double num6 = num5;
		double num7 = boundingRectangleLightCached.Width;
		while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
		{
			num7 -= num2;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_1);
			});
			list4.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_1);
			});
		}
		num7 += num2;
		double num8 = num7;
		double num9 = num8;
		while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list, list4))
		{
			num7 += num2;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_2);
			});
			list4.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_2);
			});
		}
		UnitPoint unitPoint_5 = default;
		ref UnitPoint reference6 = ref unitPoint_5;
		reference6 = new UnitPoint(0.0, num4);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_5);
		});
		while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
		{
			num7 += num2;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_2);
			});
		}
		ref UnitPoint reference7 = ref unitPoint_5;
		reference7 = new UnitPoint(0.0, num4 * 2.0);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_5);
		});
		list5.AddRange(list);
		while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
		{
			num7 += num2;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_2);
			});
		}
		num9 = num7;
		return new SizeF((float)num9, (float)num6);
	}

	[CompilerGenerated]
	private static void smethod_0(CAMShapeTool camshapeTool_0)
	{
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static double smethod_1(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Location.Y;
	}
}
