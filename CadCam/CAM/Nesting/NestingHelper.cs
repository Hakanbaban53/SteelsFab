using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.RotatingCalipers;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Nesting;

public class NestingHelper
{
	[CompilerGenerated]
	private sealed class Class1841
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

	[CompilerGenerated]
	private sealed class Class1842
	{
		public int int_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Rotation == int_0;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return Math.Abs(camshapeTool_1.RotationAngle - camshapeTool_0.RotationAngle).Round() == 180.0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1843
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.FirstOrDefault().Id == camshapeTool_0.Id;
		}

		public bool method_1(List<CAMShapeTool> list_0)
		{
			return list_0.FirstOrDefault().Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1844
	{
		public RectangleF rectangleF_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			if (!(camshapeTool_0.BoundingBox.Width > rectangleF_0.Width))
			{
				return camshapeTool_0.BoundingBox.Height > rectangleF_0.Height;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1845
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return string.Equals(list_0.First().Data.ToString(), camshapeTool_0.Data.ToString(), StringComparison.InvariantCulture);
		}
	}

	private static List<List<CAMShapeTool>> list_0 = new List<List<CAMShapeTool>>();

	[CompilerGenerated]
	private static double double_0;

	[CompilerGenerated]
	private static RectangleF rectangleF_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_2;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_3;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Predicate<List<CAMShapeTool>> predicate_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_5;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_6;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_7;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_8;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_9;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_10;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_11;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_12;

	private static double _verticalScanDistance => 1.0 * CommonConstants.MMScan;

	private static double _horizontalScanDistance => 1.0 * CommonConstants.MMScan;

	private static double DistanceBetweenShapes
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	private static RectangleF SheetRectangle
	{
		[CompilerGenerated]
		get
		{
			return rectangleF_0;
		}
		[CompilerGenerated]
		set
		{
			rectangleF_0 = value;
		}
	}

	public static void MoveAndUpdateShape(ref CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0)
	{
		camshapeTool_0.Move(unitPoint_0);
		camshapeTool_0.DistanceOffset = new UnitPoint(0.0, 0.0);
		camshapeTool_0.UpdateMeasurements();
	}

	public static void MoveAndUpdateShape(ref CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0)
	{
		closeShapeTool_0.Move(unitPoint_0);
		closeShapeTool_0.DistanceOffset = new UnitPoint(0.0, 0.0);
		closeShapeTool_0.UpdateMeasurements();
	}

	public static void MoveShapesToZeroLocation(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(ienumerable_0.ToList());
		UnitPoint offSet = new UnitPoint(0.0 - boundingRectangleLight.Left, 0.0 - boundingRectangleLight.Top);
		foreach (CAMShapeTool item in ienumerable_0)
		{
			item.Move(offSet);
			item.DistanceOffset = new UnitPoint(0.0, 0.0);
			item.UpdateMeasurements();
		}
	}

	public static void MoveShapeTo(ref CAMShapeTool camshapeTool_0, ref CAMShapeTool camshapeTool_1)
	{
		RectangleF currentLocation = camshapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = camshapeTool_1.CurrentLocation;
		camshapeTool_0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
	}

	public static void MoveShapeTo(ref CAMShapeTool camshapeTool_0, ref CloseShapeTool closeShapeTool_0)
	{
		RectangleF currentLocation = camshapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_0.CurrentLocation;
		camshapeTool_0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
	}

	public static void MoveShapesCenterToSpecificLocation(ref List<CAMShapeTool> list_1, UnitPoint unitPoint_0)
	{
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_1);
		UnitPoint unitPoint = new UnitPoint(boundingRectangleLight.Left + boundingRectangleLight.Width / 2.0, boundingRectangleLight.Top + boundingRectangleLight.Height / 2.0);
		UnitPoint offSet = unitPoint_0 - unitPoint;
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		foreach (CAMShapeTool item in list_1)
		{
			item.UpdateMeasurements();
			item.Move(offSet);
			item.DistanceOffset = new UnitPoint(0.0, 0.0);
			item.UpdateMeasurements();
			list.Add(item);
		}
	}

	public static void MoveShapesBySheetLeftBottomMargins(ICanvas icanvas_0, UnitPoint unitPoint_0, bool bool_0)
	{
		WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)icanvas_0;
		List<CAMShapeTool> list = wPFCamCanvas.DataModel.ActiveDrawingObjects.ToList().Cast<CAMShapeTool>().ToList();
		UnitPoint offSet = new UnitPoint(0.0, 0.0);
		if (bool_0)
		{
			List<CAMShapeTool> list2 = wPFCamCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>().ToList();
			if (list2.Count > 0)
			{
				double num = list2.Min((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation.Left);
				double num2 = list2.Min((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation.Top);
				if (0.0 - offSet.XWhole > num)
				{
					offSet.XWhole = 0.0 - num;
				}
				if (0.0 - offSet.YWhole > num2)
				{
					offSet.YWhole = 0.0 - num2;
				}
			}
		}
		if (offSet.X.Round() == 0.0)
		{
			offSet.X = unitPoint_0.X;
		}
		if (offSet.Y.Round() == 0.0)
		{
			offSet.Y = unitPoint_0.Y;
		}
		foreach (CAMShapeTool item in list)
		{
			item.Move(offSet);
			item.UpdateMeasurements();
		}
		foreach (CAMShapeTool item2 in list)
		{
			item2.CAMShapeParam.SetDirty(isDirty: true);
		}
		if (!bool_0)
		{
			return;
		}
		List<UsedPortionTool> list3 = wPFCamCanvas.DataModel.InformerDrawingObjects.Cast<UsedPortionTool>().ToList();
		new UnitPoint(wPFCamCanvas.ConfigurationSettings.SheetLeftMargin, wPFCamCanvas.ConfigurationSettings.SheetTopMargin);
		foreach (UsedPortionTool item3 in list3)
		{
			item3.Move(unitPoint_0);
			item3.UpdateMeasurements();
		}
	}

	public static void MoveShapeToAbosoluteLocation(CAMShapeTool camshapeTool_0, double double_1, double double_2)
	{
		PointF location = camshapeTool_0.CurrentLocation.Location;
		UnitPoint unitPoint_ = new UnitPoint(0.0 - location.X + double_1, 0.0 - location.Y + double_2);
		camshapeTool_0.MoveShape(unitPoint_);
	}

	public static void MoveShapeToAbosoluteLocation(CloseShapeTool closeShapeTool_0, double double_1, double double_2)
	{
		PointF location = closeShapeTool_0.CurrentLocation.Location;
		UnitPoint unitPoint_ = new UnitPoint(0.0 - location.X + double_1, 0.0 - location.Y + double_2);
		closeShapeTool_0.MoveShape(unitPoint_);
	}

	public static void MoveShapeToResolveIntersection(CAMShapeTool camshapeTool_0, double double_1, double double_2)
	{
		camshapeTool_0.MoveShape(new UnitPoint(0.0, (double_1 < double_2) ? double_2 : double_1));
	}

	public static void ResetClass()
	{
		list_0.Clear();
	}

	public static bool IsShapeInsideCanvas(ref RectangleF rectangleF_1, CAMShapeTool camshapeTool_0)
	{
		return rectangleF_1.ContainsIn4Precision(camshapeTool_0.BoundingBox);
	}

	public static bool IsShapeInsideSheet(ref RectangleF rectangleF_1, CAMShapeTool camshapeTool_0)
	{
		return rectangleF_1.ContainsIn4Precision(camshapeTool_0.CurrentLocation);
	}

	public static SizeF ProcessCopyAsArray(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		double verticalScanDistance = _verticalScanDistance;
		double horizontalScanDistance = _horizontalScanDistance;
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, 0.0 - verticalScanDistance);
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(0.0 - horizontalScanDistance, 0.0);
		UnitPoint unitPoint_2 = default;
		ref UnitPoint reference3 = ref unitPoint_2;
		reference3 = new UnitPoint(horizontalScanDistance, 0.0);
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		double num = DistanceBetweenShapes / 2.0 + 0.0001;
		foreach (CAMShapeTool item3 in ienumerable_0)
		{
			item3.UpdateMeasurementsAndLocation();
			CAMShapeTool cAMShapeTool = (CAMShapeTool)item3.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(num);
			if (closeShapeTool != null)
			{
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
		}
		if (list.Any() && list2.Any())
		{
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
			double num2 = boundingRectangleLightCached.Height;
			while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list))
			{
				num2 -= verticalScanDistance;
				list.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.MoveShape(unitPoint_0);
				});
				list3.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.MoveShape(unitPoint_0);
				});
			}
			num2 += verticalScanDistance;
			double num3 = num2;
			double num4 = num3;
			double num5 = boundingRectangleLightCached.Width;
			while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
			{
				num5 -= horizontalScanDistance;
				list2.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.MoveShape(unitPoint_1);
				});
				list4.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.MoveShape(unitPoint_1);
				});
			}
			num5 += horizontalScanDistance;
			double num6 = num5;
			double num7 = num6;
			while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list, list4))
			{
				num5 += horizontalScanDistance;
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
			reference6 = new UnitPoint(0.0, num2);
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_5);
			});
			while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
			{
				num5 += horizontalScanDistance;
				list2.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.MoveShape(unitPoint_2);
				});
			}
			ref UnitPoint reference7 = ref unitPoint_5;
			reference7 = new UnitPoint(0.0, num2 * 2.0);
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_5);
			});
			list5.AddRange(list);
			while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
			{
				num5 += horizontalScanDistance;
				list2.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.MoveShape(unitPoint_2);
				});
			}
			num7 = num5;
			return new SizeF((double)(float)num7 + DistanceBetweenShapes, (double)(float)num4 + DistanceBetweenShapes);
		}
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list5.Cast<IDrawObject>().ToList());
		double num8 = DistanceBetweenShapes + 0.0001;
		return new SizeF(boundingRectangle.Width + num8, boundingRectangle.Height + num8);
	}

	public static List<CAMShapeTool> GetCamshapePair(CAMShapeTool camshapeTool_0, double double_1, RectangleF rectangleF_1, int int_0, CancellationToken cancellationToken_0)
	{
		if (int_0 < 2)
		{
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			list.Add(camshapeTool_0.Clone() as CAMShapeTool);
			List<CAMShapeTool> list2 = list;
			MoveShapesToZeroLocation(list2);
			return list2;
		}
		DistanceBetweenShapes = double_1;
		SheetRectangle = rectangleF_1;
		List<CAMShapeTool> list3 = smethod_5(camshapeTool_0);
		if (list3 != null && list3.Count > 1)
		{
			List<CAMShapeTool> list4 = CreatePairWith180Angle(list3[0], list3[1], DistanceBetweenShapes, rectangleF_1, cancellationToken_0);
			MoveShapesToZeroLocation(list4);
			RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
			RectangleF rectangleF = new RectangleF(boundingRectangle.Location, new SizeF(boundingRectangle.Height, boundingRectangle.Width));
			if (!SheetRectangle.Contains(boundingRectangle) && !SheetRectangle.Contains(rectangleF))
			{
				List<CAMShapeTool> list5 = new List<CAMShapeTool>();
				list5.Add(camshapeTool_0.Clone() as CAMShapeTool);
				return list5;
			}
			return list4;
		}
		MoveShapesToZeroLocation(list3);
		return list3;
	}

	public static List<CAMShapeTool> CreatePairWith180Angle(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, double double_1, RectangleF rectangleF_1, CancellationToken cancellationToken_0)
	{
		UnitPoint distanceOffset = new UnitPoint(0.0, 0.0);
		double horizontalScanDistance = _horizontalScanDistance;
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		CAMShapeTool cAMShapeTool2 = camshapeTool_1.Clone() as CAMShapeTool;
		double num = double_1 / 2.0;
		CAMShapeTool cAMShapeTool3 = ShapeHelperExtended.OffsetCamShape_Test(cAMShapeTool, num, out var bool_);
		if (!bool_)
		{
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			list.Add(cAMShapeTool);
			return list;
		}
		CloseShapeTool closedShapeOuterLayer = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
		CloseShapeTool closeShapeTool_ = ShapeHelperExtended.CloseShape_OffsetTestAlgo(num, bool_0: false, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool, bool_1: false) as CloseShapeTool;
		UnitPoint unitPoint = new UnitPoint(0.0 - closeShapeTool_.CurrentLocation.Left, 0.0 - closeShapeTool_.CurrentLocation.Height);
		closeShapeTool_.Move(unitPoint);
		closeShapeTool_.DistanceOffset = distanceOffset;
		closeShapeTool_.UpdateMeasurements();
		double num2 = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		while (true)
		{
			if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				if (cancellationToken_0.IsCancellationRequested)
				{
					break;
				}
				closeShapeTool_.MoveShape(new UnitPoint(0.0, horizontalScanDistance));
				manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
				continue;
			}
			while (true)
			{
				if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					if (cancellationToken_0.IsCancellationRequested)
					{
						break;
					}
					closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - num2));
					manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
					continue;
				}
				CloseShapeTool closeShapeTool = closeShapeTool_.Clone() as CloseShapeTool;
				closeShapeTool.Move(closeShapeTool_.DistanceOffset);
				closeShapeTool.DistanceOffset = distanceOffset;
				closeShapeTool.UpdateMeasurements();
				RectangleF rectangleF_2 = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool.CurrentLocation);
				CloseShapeTool closeShapeTool2 = closeShapeTool;
				closeShapeTool_.MoveShape(new UnitPoint(cAMShapeTool3.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Height + (cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top)));
				manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
				while (true)
				{
					if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						if (cancellationToken_0.IsCancellationRequested)
						{
							break;
						}
						closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - horizontalScanDistance));
						manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
						continue;
					}
					while (true)
					{
						if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
						{
							if (cancellationToken_0.IsCancellationRequested)
							{
								break;
							}
							closeShapeTool_.MoveShape(new UnitPoint(0.0, num2));
							manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
							continue;
						}
						CloseShapeTool closeShapeTool3 = closeShapeTool_.Clone() as CloseShapeTool;
						closeShapeTool3.Move(closeShapeTool_.DistanceOffset);
						closeShapeTool3.DistanceOffset = distanceOffset;
						closeShapeTool3.UpdateMeasurements();
						RectangleF rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool3.CurrentLocation);
						if (rectangleF.Area() < rectangleF_2.Area())
						{
							closeShapeTool2 = closeShapeTool3;
							rectangleF_2 = rectangleF;
						}
						closeShapeTool_.UpdateMeasurements();
						UnitPoint unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
						unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Width, 0.0);
						MoveAndUpdateShape(ref closeShapeTool_, unitPoint_);
						double num3 = smethod_1(rectangleF_2, SheetRectangle);
						double num4 = 0.0;
						RectangleF rectangleF_3 = RectangleF.Null;
						while (closeShapeTool_.CurrentLocation.Left < cAMShapeTool.CurrentLocation.Right)
						{
							if (!cancellationToken_0.IsCancellationRequested)
							{
								double num5 = 0.0;
								if (smethod_3(closedShapeOuterLayer, closeShapeTool_, 0, rectangleF_3, cancellationToken_0))
								{
									num5 = closeShapeTool_.CurrentLocation.Left;
									rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
									num4 = smethod_1(rectangleF, SheetRectangle);
									if (num4 > num3)
									{
										smethod_4(closedShapeOuterLayer, closeShapeTool_, double_1);
										MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
										closeShapeTool2 = closeShapeTool_.Clone() as CloseShapeTool;
										rectangleF_2 = rectangleF;
										num3 = num4;
										rectangleF_3 = closeShapeTool_.CurrentLocation;
									}
									else if (rectangleF.Area() < rectangleF_2.Area())
									{
										smethod_4(closedShapeOuterLayer, closeShapeTool_, double_1);
										MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
										closeShapeTool2 = closeShapeTool_.Clone() as CloseShapeTool;
										rectangleF_2 = rectangleF;
										num3 = num4;
										rectangleF_3 = closeShapeTool_.CurrentLocation;
									}
								}
								double num6 = 0.0;
								if (num5 > closeShapeTool_.CurrentLocation.Left)
								{
									num6 = num5 - closeShapeTool_.CurrentLocation.Left;
								}
								unitPoint = new UnitPoint(_horizontalScanDistance + num6, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
								closeShapeTool_.MoveShape(unitPoint);
								if (closeShapeTool_.CurrentLocation.Left > cAMShapeTool.CurrentLocation.Left)
								{
									rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
									num4 = smethod_1(rectangleF, SheetRectangle);
									if (!(num4 > num3) && rectangleF.Area() < rectangleF_2.Area())
									{
										break;
									}
								}
								continue;
							}
							return new List<CAMShapeTool>();
						}
						RectangleF rectangleF2 = RectangleF.Union(cAMShapeTool3.CurrentLocation, closeShapeTool2.CurrentLocation);
						UnitPoint offSet = new UnitPoint(0.0 - rectangleF2.Left, 0.0 - rectangleF2.Top);
						cAMShapeTool3.Move(offSet);
						cAMShapeTool3.DistanceOffset = distanceOffset;
						cAMShapeTool3.UpdateMeasurements();
						closeShapeTool2.Move(offSet);
						closeShapeTool2.DistanceOffset = distanceOffset;
						closeShapeTool2.UpdateMeasurements();
						UnitPoint offSet2 = cAMShapeTool3.BoundingBoxCenter - cAMShapeTool.BoundingBoxCenter;
						bool flag = false;
						if (cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.IsPointOn(cAMShapeTool3.BoundingBoxCenter, bool_0: false))
						{
							offSet2 = cAMShapeTool3.CenterOfGravityPoint - cAMShapeTool.CenterOfGravityPoint;
							flag = true;
						}
						cAMShapeTool.Move(offSet2);
						cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
						cAMShapeTool.UpdateMeasurements();
						cAMShapeTool2.UpdateMeasurements();
						UnitPoint unitPoint2 = new UnitPoint(closeShapeTool2.CurrentLocation.Left + closeShapeTool2.CurrentLocation.Width / 2.0, closeShapeTool2.CurrentLocation.Top + closeShapeTool2.CurrentLocation.Height / 2.0);
						offSet2 = unitPoint2 - cAMShapeTool2.BoundingBoxCenter;
						if (flag)
						{
							offSet2 = closeShapeTool2.CenterOfGravityPoint - cAMShapeTool2.CenterOfGravityPoint;
						}
						cAMShapeTool2.Move(offSet2);
						cAMShapeTool2.DistanceOffset = new UnitPoint(0.0, 0.0);
						cAMShapeTool2.UpdateMeasurements();
						List<CAMShapeTool> list2 = new List<CAMShapeTool>();
						list2.Add(cAMShapeTool);
						list2.Add(cAMShapeTool2);
						List<CAMShapeTool> source = list2;
						source = source.OrderBy((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.CurrentLocation.Location.Y).ToList();
						RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
						RectangleF currentLocation = source[0].CurrentLocation;
						double double_2 = boundingRectangleLight.Width * boundingRectangleLight.Height;
						double num7 = currentLocation.Width * 2.0 * currentLocation.Height;
						List<CAMShapeTool> list3 = new List<CAMShapeTool>();
						list3.Add(source[0]);
						SizeF sizeForCopyAsArray = CopyAsArrayHelper.GetSizeForCopyAsArray(list3, SheetRectangle);
						RectangleF boundingBox = source[0].BoundingBox;
						if (sizeForCopyAsArray.Width + boundingBox.Width > SheetRectangle.Width)
						{
							sizeForCopyAsArray.Width = boundingBox.Width;
						}
						if (sizeForCopyAsArray.Height + boundingBox.Height > SheetRectangle.Height)
						{
							sizeForCopyAsArray.Height = boundingBox.Height;
						}
						num7 = ((!(sizeForCopyAsArray.Width < sizeForCopyAsArray.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeForCopyAsArray.Height - double_1 * 2.0))) : ((currentLocation.Width + (sizeForCopyAsArray.Width - double_1 * 2.0)) * currentLocation.Height));
						if (!(num7.RoundToSmallPrecision() > double_2.RoundToSmallPrecision()))
						{
							List<CAMShapeTool> list4 = new List<CAMShapeTool>();
							list4.Add(cAMShapeTool);
							return list4;
						}
						return source;
					}
					return new List<CAMShapeTool>();
				}
				return new List<CAMShapeTool>();
			}
			return new List<CAMShapeTool>();
		}
		return new List<CAMShapeTool>();
	}

	private static bool smethod_0(RectangleF rectangleF_1, RectangleF rectangleF_2)
	{
		if ((rectangleF_2.Width > rectangleF_1.Height && rectangleF_2.Height > rectangleF_1.Height) || (rectangleF_2.Width > rectangleF_1.Width && !(rectangleF_2.Height <= rectangleF_1.Width)))
		{
			return false;
		}
		if (rectangleF_2.Width > rectangleF_1.Height && !(rectangleF_2.Width <= rectangleF_1.Width))
		{
			return false;
		}
		if (rectangleF_2.Height > rectangleF_1.Height)
		{
			return !(rectangleF_2.Height > rectangleF_1.Width);
		}
		return true;
	}

	public static List<CAMShapeTool> CreatePairWith180Angle(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, double double_1)
	{
		UnitPoint distanceOffset = new UnitPoint(0.0, 0.0);
		double horizontalScanDistance = _horizontalScanDistance;
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		CAMShapeTool cAMShapeTool2 = camshapeTool_1.Clone() as CAMShapeTool;
		double num = double_1 / 2.0;
		CAMShapeTool cAMShapeTool3 = ShapeHelperExtended.OffsetCamShape_Test(cAMShapeTool, num, out var bool_);
		if (!bool_)
		{
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			list.Add(cAMShapeTool);
			return list;
		}
		CloseShapeTool closedShapeOuterLayer = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
		CloseShapeTool closeShapeTool_ = ShapeHelperExtended.CloseShape_OffsetTestAlgo(num, bool_0: false, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool, bool_1: false) as CloseShapeTool;
		UnitPoint unitPoint = new UnitPoint(0.0 - closeShapeTool_.CurrentLocation.Left, 0.0 - closeShapeTool_.CurrentLocation.Height);
		closeShapeTool_.Move(unitPoint);
		closeShapeTool_.DistanceOffset = distanceOffset;
		closeShapeTool_.UpdateMeasurements();
		double num2 = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, horizontalScanDistance));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		}
		while (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - num2));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		}
		CloseShapeTool closeShapeTool = closeShapeTool_.Clone() as CloseShapeTool;
		closeShapeTool.Move(closeShapeTool_.DistanceOffset);
		closeShapeTool.DistanceOffset = distanceOffset;
		closeShapeTool.UpdateMeasurements();
		RectangleF rectangleF_ = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool.CurrentLocation);
		CloseShapeTool closeShapeTool2 = closeShapeTool;
		closeShapeTool_.MoveShape(new UnitPoint(cAMShapeTool3.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Height + (cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top)));
		manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - horizontalScanDistance));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		}
		while (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, num2));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		}
		CloseShapeTool closeShapeTool3 = closeShapeTool_.Clone() as CloseShapeTool;
		closeShapeTool3.Move(closeShapeTool_.DistanceOffset);
		closeShapeTool3.DistanceOffset = distanceOffset;
		closeShapeTool3.UpdateMeasurements();
		RectangleF rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool3.CurrentLocation);
		if (rectangleF.Area() < rectangleF_.Area())
		{
			closeShapeTool2 = closeShapeTool3;
			rectangleF_ = rectangleF;
		}
		closeShapeTool_.UpdateMeasurements();
		UnitPoint unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
		unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Width, 0.0);
		MoveAndUpdateShape(ref closeShapeTool_, unitPoint_);
		double num3 = smethod_1(rectangleF_, SheetRectangle);
		double num4 = 0.0;
		while (closeShapeTool_.CurrentLocation.Left < cAMShapeTool.CurrentLocation.Right)
		{
			double num5 = 0.0;
			if (smethod_2(closedShapeOuterLayer, closeShapeTool_, 0))
			{
				num5 = closeShapeTool_.CurrentLocation.Left;
				rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
				num4 = smethod_1(rectangleF, SheetRectangle);
				if (num4 > num3)
				{
					smethod_4(closedShapeOuterLayer, closeShapeTool_, double_1);
					MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
					closeShapeTool2 = closeShapeTool_.Clone() as CloseShapeTool;
					rectangleF_ = rectangleF;
					num3 = num4;
				}
				else if (rectangleF.Area() < rectangleF_.Area())
				{
					smethod_4(closedShapeOuterLayer, closeShapeTool_, double_1);
					MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
					closeShapeTool2 = closeShapeTool_.Clone() as CloseShapeTool;
					rectangleF_ = rectangleF;
					num3 = num4;
				}
			}
			double num6 = 0.0;
			if (num5 > closeShapeTool_.CurrentLocation.Left)
			{
				num6 = num5 - closeShapeTool_.CurrentLocation.Left;
			}
			unitPoint = new UnitPoint(_horizontalScanDistance + num6, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
			closeShapeTool_.MoveShape(unitPoint);
			if (closeShapeTool_.CurrentLocation.Left > cAMShapeTool.CurrentLocation.Left)
			{
				rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
				num4 = smethod_1(rectangleF, SheetRectangle);
				if (!(num4 > num3) && !(rectangleF.Area() >= rectangleF_.Area()))
				{
					Console.WriteLine("");
					break;
				}
			}
		}
		RectangleF rectangleF2 = RectangleF.Union(cAMShapeTool3.CurrentLocation, closeShapeTool2.CurrentLocation);
		UnitPoint offSet = new UnitPoint(0.0 - rectangleF2.Left, 0.0 - rectangleF2.Top);
		cAMShapeTool3.Move(offSet);
		cAMShapeTool3.DistanceOffset = distanceOffset;
		cAMShapeTool3.UpdateMeasurements();
		closeShapeTool2.Move(offSet);
		closeShapeTool2.DistanceOffset = distanceOffset;
		closeShapeTool2.UpdateMeasurements();
		UnitPoint offSet2 = cAMShapeTool3.BoundingBoxCenter - cAMShapeTool.BoundingBoxCenter;
		bool flag = false;
		if (cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.IsPointOn(cAMShapeTool3.BoundingBoxCenter, bool_0: false))
		{
			offSet2 = cAMShapeTool3.CenterOfGravityPoint - cAMShapeTool.CenterOfGravityPoint;
			flag = true;
		}
		cAMShapeTool.Move(offSet2);
		cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
		cAMShapeTool.UpdateMeasurements();
		cAMShapeTool2.UpdateMeasurements();
		UnitPoint unitPoint2 = new UnitPoint(closeShapeTool2.CurrentLocation.Left + closeShapeTool2.CurrentLocation.Width / 2.0, closeShapeTool2.CurrentLocation.Top + closeShapeTool2.CurrentLocation.Height / 2.0);
		offSet2 = unitPoint2 - cAMShapeTool2.BoundingBoxCenter;
		if (flag)
		{
			offSet2 = closeShapeTool2.CenterOfGravityPoint - cAMShapeTool2.CenterOfGravityPoint;
		}
		cAMShapeTool2.Move(offSet2);
		cAMShapeTool2.DistanceOffset = new UnitPoint(0.0, 0.0);
		cAMShapeTool2.UpdateMeasurements();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list2.Add(cAMShapeTool);
		list2.Add(cAMShapeTool2);
		List<CAMShapeTool> source = list2;
		source = source.OrderBy((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.CurrentLocation.Location.Y).ToList();
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
		RectangleF currentLocation = source[0].CurrentLocation;
		double double_2 = boundingRectangleLight.Width * boundingRectangleLight.Height;
		double num7 = currentLocation.Width * 2.0 * currentLocation.Height;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		list3.Add(source[0]);
		SizeF sizeForCopyAsArray = CopyAsArrayHelper.GetSizeForCopyAsArray(list3, SheetRectangle);
		RectangleF boundingBox = source[0].BoundingBox;
		if (sizeForCopyAsArray.Width + boundingBox.Width > SheetRectangle.Width)
		{
			sizeForCopyAsArray.Width = boundingBox.Width;
		}
		if (sizeForCopyAsArray.Height + boundingBox.Height > SheetRectangle.Height)
		{
			sizeForCopyAsArray.Height = boundingBox.Height;
		}
		num7 = ((!(sizeForCopyAsArray.Width < sizeForCopyAsArray.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeForCopyAsArray.Height - double_1 * 2.0))) : ((currentLocation.Width + (sizeForCopyAsArray.Width - double_1 * 2.0)) * currentLocation.Height));
		if (!(num7.RoundToSmallPrecision() > double_2.RoundToSmallPrecision()))
		{
			List<CAMShapeTool> list4 = new List<CAMShapeTool>();
			list4.Add(cAMShapeTool);
			return list4;
		}
		return source;
	}

	private static double smethod_1(RectangleF rectangleF_1, RectangleF rectangleF_2)
	{
		double num = Math.Floor(rectangleF_2.Width / rectangleF_1.Width) * Math.Floor(rectangleF_2.Height / rectangleF_1.Height);
		double num2 = Math.Floor(rectangleF_2.Width / rectangleF_1.Height) * Math.Floor(rectangleF_2.Height / rectangleF_1.Width);
		if (!(num > num2))
		{
			return num2;
		}
		return num;
	}

	private static bool smethod_2(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0)
	{
		ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1, (int)SheetRectangle.Height);
		if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
		{
			while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
			{
				closeShapeTool_1.MoveShape(new UnitPoint(0.0, (shapeIntersectionResult.VerticalDistance < _verticalScanDistance) ? _verticalScanDistance : shapeIntersectionResult.VerticalDistance));
				if (!SheetRectangle.ContainsIn4Precision(closeShapeTool_1.CurrentLocation))
				{
					double num = closeShapeTool_1.CurrentLocation.Left + _horizontalScanDistance;
					PointF location = closeShapeTool_1.CurrentLocation.Location;
					UnitPoint unitPoint_ = new UnitPoint(0.0 - location.X + num, 0.0 - location.Y + SheetRectangle.Location.Y);
					closeShapeTool_1.MoveShape(unitPoint_);
				}
				if (closeShapeTool_1.CurrentLocation.Right <= SheetRectangle.Right)
				{
					shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1, (int)SheetRectangle.Height);
					continue;
				}
				return false;
			}
		}
		return true;
	}

	private static bool smethod_3(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, RectangleF rectangleF_1, CancellationToken cancellationToken_0)
	{
		ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1, (int)SheetRectangle.Height);
		if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
		{
			while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
			{
				if (!cancellationToken_0.IsCancellationRequested)
				{
					closeShapeTool_1.MoveShape(new UnitPoint(0.0, (shapeIntersectionResult.VerticalDistance < _verticalScanDistance) ? _verticalScanDistance : shapeIntersectionResult.VerticalDistance));
					if (!SheetRectangle.ContainsIn4Precision(closeShapeTool_1.CurrentLocation))
					{
						double num = closeShapeTool_1.CurrentLocation.Left + _horizontalScanDistance;
						PointF location = closeShapeTool_1.CurrentLocation.Location;
						UnitPoint unitPoint_ = new UnitPoint(0.0 - location.X + num, 0.0 - location.Y + SheetRectangle.Location.Y);
						closeShapeTool_1.MoveShape(unitPoint_);
					}
					if (closeShapeTool_1.CurrentLocation.Right <= SheetRectangle.Right)
					{
						shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1, (int)SheetRectangle.Height);
						continue;
					}
					return false;
				}
				return false;
			}
		}
		return true;
	}

	private static void smethod_4(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, double double_1)
	{
		UnitPoint empty = UnitPoint.Empty;
		double num = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		RectangleF sheetRectangle = SheetRectangle;
		sheetRectangle.Inflate(double_1, double_1);
		bool flag = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, closeShapeTool_1).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
		while (!flag)
		{
			empty = new UnitPoint(0.0 - num, 0.0);
			closeShapeTool_1.MoveShape(empty);
			if (!sheetRectangle.ContainsIn4Precision(closeShapeTool_1.CurrentLocation))
			{
				break;
			}
			flag = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, closeShapeTool_1).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
		}
		empty = new UnitPoint(num, 0.0);
		closeShapeTool_1.MoveShape(empty);
	}

	private static List<CAMShapeTool> smethod_5(CAMShapeTool camshapeTool_0)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CAMShapeTool> list_ = GetRealRotation(camshapeTool_0);
		FilterRotations(ref list_, SheetRectangle);
		if (list_.Count == 0)
		{
			List<CAMShapeTool> list2 = new List<CAMShapeTool>();
			list2.Add(camshapeTool_0);
			return list2;
		}
		list_.ForEach((CAMShapeTool camshapeTool_2) =>
		{
			MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
		});
		if (list_.Count == 1)
		{
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			list3.Add(list_[0]);
			return list3;
		}
		int int_0 = FindOptimumRotation(list_);
		CAMShapeTool camshapeTool_1 = list_.Find((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Rotation == int_0);
		list.Add(camshapeTool_1);
		CAMShapeTool cAMShapeTool = list_.FirstOrDefault((CAMShapeTool cAMShapeTool2) => Math.Abs(cAMShapeTool2.RotationAngle - camshapeTool_1.RotationAngle).Round() == 180.0);
		if (cAMShapeTool != null)
		{
			list.Add(cAMShapeTool);
		}
		return list;
	}

	public static List<CAMShapeTool> GetRealRotation(CAMShapeTool camshapeTool_0)
	{
		list_0.RemoveAll((List<CAMShapeTool> list_1) => list_1.Count == 0);
		List<CAMShapeTool> list = null;
		if (list_0.Any((List<CAMShapeTool> list_0) => list_0.FirstOrDefault().Id == camshapeTool_0.Id))
		{
			list = list_0.FirstOrDefault((List<CAMShapeTool> list_0) => list_0.FirstOrDefault().Id == camshapeTool_0.Id).ToList();
		}
		else
		{
			list = CreateRotations(camshapeTool_0);
			if (list.Count > 0)
			{
				list_0.Add(list);
			}
		}
		return list;
	}

	public static void FilterRotations(ref List<CAMShapeTool> list_1, RectangleF rectangleF_1)
	{
		list_1 = FilterRotations(list_1);
		list_1.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingBox.Width > rectangleF_1.Width || camshapeTool_0.BoundingBox.Height > rectangleF_1.Height);
	}

	public static List<CAMShapeTool> FilterRotations(List<CAMShapeTool> list_1)
	{
		if (list_1[0].CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(list_1[0].CenterOfGravityPoint))
		{
			for (int i = 0; i < list_1.Count; i++)
			{
				CAMShapeTool cAMShapeTool = list_1[i];
				cAMShapeTool.MoveShape(new UnitPoint(0.0 - cAMShapeTool.CurrentLocation.Left, 0.0 - cAMShapeTool.CurrentLocation.Top));
				for (int j = i + 1; j < list_1.Count; j++)
				{
					CAMShapeTool cAMShapeTool2 = list_1[j];
					cAMShapeTool2.MoveShape(new UnitPoint(0.0 - cAMShapeTool2.CurrentLocation.Left, 0.0 - cAMShapeTool2.CurrentLocation.Top));
					if (!(PointHelper.Distance(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint).Round(3) > 0.1))
					{
						list_1.Remove(cAMShapeTool2);
						j = i;
					}
				}
			}
		}
		return list_1;
	}

	public static int FindOptimumRotation(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		IEnumerable<int> enumerable = from camshapeTool_0 in ienumerable_0
			where camshapeTool_0.ShapeIndex != -1
			orderby camshapeTool_0.ShapeIndex, camshapeTool_0.HoleIndex, camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
			select camshapeTool_0.Rotation;
		using (IEnumerator<int> enumerator = enumerable.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		IEnumerable<int> enumerable2 = from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.CenterOfGravityPoint.XWhole.Round(), camshapeTool_0.CenterOfGravityPoint.YWhole.Round()
			select camshapeTool_0.Rotation;
		using (IEnumerator<int> enumerator2 = enumerable2.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				return enumerator2.Current;
			}
		}
		return -1;
	}

	public static List<CAMShapeTool> CreateRotations(CAMShapeTool camshapeTool_0)
	{
		int rotationAngleDiff = GetRotationAngleDiff();
		return CreateRotations(camshapeTool_0, rotationAngleDiff);
	}

	public static List<CAMShapeTool> CreateRotations(CAMShapeTool camshapeTool_0, double double_1)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
		double num = 360.0 / double_1;
		for (int i = 1; (double)i <= num; i++)
		{
			double d = double_1 * (double)(i - 1);
			if (double.IsNaN(d))
			{
				break;
			}
			list.Add(CAMShapeTool.NewRotation(camshapeTool_0, d, boundingBoxCenter, i));
		}
		return list;
	}

	public static void AddRotationsToRealShapes(CAMShapeTool camshapeTool_0)
	{
		List<CAMShapeTool> list = CreateRotations(camshapeTool_0);
		if (list.Count > 0)
		{
			list_0.Add(list);
		}
	}

	public static void RemoveRotationsFromRealShapes(CAMShapeTool camshapeTool_0)
	{
		list_0.RemoveAll((List<CAMShapeTool> list_0) => string.Equals(list_0.First().Data.ToString(), camshapeTool_0.Data.ToString(), StringComparison.InvariantCulture));
	}

	public static CAMShapeTool GetBestRotation(CAMShapeTool camshapeTool_0, double double_1, double double_2)
	{
		return smethod_6(camshapeTool_0, double_1, double_2);
	}

	private static CAMShapeTool smethod_6(CAMShapeTool camshapeTool_0, double double_1, double double_2)
	{
		if (ApplicationInfo.IsPipeCAM())
		{
			return smethod_7(camshapeTool_0, double_1, double_2);
		}
		UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		RectangleF boundingBox = cAMShapeTool.BoundingBox;
		RectangleHelper.GetRectangleTool(boundingBox);
		_ = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint;
		CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
		OBBData oBBData = CCOMBBGenerator.CreateOrientedBoundingBox(closeShapeTool.CloseShapeParam.DrawingObjects);
		double double_3 = PointHelper.Distance(oBBData.OBB[0], oBBData.OBB[1]);
		double double_4 = PointHelper.Distance(oBBData.OBB[0], oBBData.OBB[3]);
		double num = 0.0;
		num = ((!double_3.GreaterThanInP4(double_4)) ? LineHelper.LineAngle(oBBData.OBB[0], oBBData.OBB[3]) : LineHelper.LineAngle(oBBData.OBB[0], oBBData.OBB[1]));
		int num2 = 90;
		if (num != 90.0)
		{
			double num3 = (double)num2 - num;
			closeShapeTool.RotateShape(num3, boundingBoxCenter);
			UnitPoint centerOfGravityPoint = closeShapeTool.CenterOfGravityPoint;
			closeShapeTool.RotateShape(180.0, boundingBoxCenter);
			UnitPoint centerOfGravityPoint2 = closeShapeTool.CenterOfGravityPoint;
			if (centerOfGravityPoint.YWhole.GreaterThanInP4(centerOfGravityPoint2.YWhole))
			{
				num3 += 180.0;
			}
			cAMShapeTool = CAMShapeTool.NewRotation(camshapeTool_0, num3, boundingBoxCenter, (int)num3);
			cAMShapeTool.Rotation = 1;
			cAMShapeTool.RotationAngle = 0.0;
			cAMShapeTool.RotationAngleAdjusted = num3;
			cAMShapeTool.UpdateMeasurements();
		}
		return cAMShapeTool;
	}

	private static CAMShapeTool smethod_7(CAMShapeTool camshapeTool_0, double double_1, double double_2)
	{
		UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
		CloseShapeTool closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
		UnitPoint centerOfGravityPoint = closeShapeTool.CenterOfGravityPoint;
		int num = 0;
		closeShapeTool.RotateShape(180.0, boundingBoxCenter);
		UnitPoint centerOfGravityPoint2 = closeShapeTool.CenterOfGravityPoint;
		if (centerOfGravityPoint.YWhole.GreaterThanInP4(centerOfGravityPoint2.YWhole))
		{
			CAMShapeTool cAMShapeTool = CAMShapeTool.NewRotation(camshapeTool_0, num, boundingBoxCenter, num);
			cAMShapeTool.Rotation = 1;
			cAMShapeTool.RotationAngle = 0.0;
			cAMShapeTool.RotationAngleAdjusted = num;
			cAMShapeTool.UpdateMeasurements();
			return cAMShapeTool;
		}
		camshapeTool_0.Rotation = 1;
		camshapeTool_0.RotationAngle = 0.0;
		camshapeTool_0.RotationAngleAdjusted = 0.0;
		return camshapeTool_0;
	}

	private static CAMShapeTool smethod_8(CAMShapeTool camshapeTool_0, double double_1, double double_2)
	{
		int num = 0;
		int num2 = 2;
		UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		RectangleF boundingBox = cAMShapeTool.BoundingBox;
		RectangleHelper.GetRectangleTool(boundingBox);
		UnitPoint centerOfGravityPoint = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint;
		CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
		double num3 = closeShapeTool.Area();
		double num4 = boundingBox.Area() - closeShapeTool.Area();
		double num5 = 0.0;
		int int_ = 2;
		int num6 = 2;
		while (num6 < 181)
		{
			closeShapeTool.RotateShape(num2, boundingBoxCenter);
			RectangleF currentLocation = closeShapeTool.CurrentLocation;
			double num7 = currentLocation.Area() - num3;
			if (!(currentLocation.Height > double_2) && !(currentLocation.Width > double_1) && !(num7 > num4) && (!num4.EqualsInPrecision4(num7) || boundingBox.Width >= currentLocation.Width))
			{
				if (boundingBox.Width.Round(3) == currentLocation.Width.Round(3))
				{
					UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(centerOfGravityPoint, boundingBoxCenter, num6);
					if (centerOfGravityPoint.X.Round(3) <= rotatedPoint.X.Round(3))
					{
						num6 += num2;
						num++;
						continue;
					}
				}
				boundingBox = closeShapeTool.BoundingBox;
				centerOfGravityPoint = closeShapeTool.CenterOfGravityPoint;
				num5 = num6;
				num4 = boundingBox.Area() - closeShapeTool.Area();
				int_ = num;
				num6 += num2;
				num++;
			}
			else
			{
				num6 += num2;
				num++;
			}
		}
		if (num5 > 0.0)
		{
			cAMShapeTool = CAMShapeTool.NewRotation(camshapeTool_0, num5, boundingBoxCenter, int_);
			cAMShapeTool.Rotation = 1;
			cAMShapeTool.RotationAngle = 0.0;
			cAMShapeTool.RotationAngleAdjusted = num5;
			cAMShapeTool.UpdateMeasurements();
		}
		return cAMShapeTool;
	}

	private static CAMShapeTool smethod_9(CAMShapeTool camshapeTool_0, double double_1, double double_2)
	{
		int num = 0;
		int num2 = 2;
		UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		RectangleF boundingBox = cAMShapeTool.BoundingBox;
		RectangleTool rectangleTool = RectangleHelper.GetRectangleTool(boundingBox);
		UnitPoint centerOfGravityPoint = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint;
		int num3 = 2;
		while (num3 < 181)
		{
			IDrawObject drawObject = rectangleTool.Clone();
			drawObject.RotateShape(num3, boundingBoxCenter);
			RectangleF boundingRect = drawObject.GetBoundingRect();
			if (!(boundingRect.Height > double_2) && !(boundingRect.Width > double_1) && !(boundingBox.Width.Round(3) < boundingRect.Width.Round(3)) && boundingRect.Area() <= boundingBox.Area())
			{
				if (boundingBox.Width.Round(3) == boundingRect.Width.Round(3))
				{
					UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(centerOfGravityPoint, boundingBoxCenter, num3);
					if (centerOfGravityPoint.X.Round(3) <= rotatedPoint.X.Round(3))
					{
						num3 += num2;
						num++;
						continue;
					}
				}
				cAMShapeTool = CAMShapeTool.NewRotation(camshapeTool_0, num3, boundingBoxCenter, num);
				cAMShapeTool.Rotation = 1;
				cAMShapeTool.RotationAngle = 0.0;
				cAMShapeTool.RotationAngleAdjusted = num3;
				cAMShapeTool.UpdateMeasurements();
				boundingBox = cAMShapeTool.BoundingBox;
				centerOfGravityPoint = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint;
				num3 += num2;
				num++;
			}
			else
			{
				num3 += num2;
				num++;
			}
		}
		return cAMShapeTool;
	}

	public static int GetNumberOfRotationsAllowed()
	{
		if (!ApplicationInfo.IsPipeCAM())
		{
			return 4;
		}
		return 2;
	}

	public static int GetRotationAngleDiffInsideBoundingRect()
	{
		if (!ApplicationInfo.IsPipeCAM())
		{
			return 45;
		}
		return 180;
	}

	public static int GetRotationAngleDiff()
	{
		if (!ApplicationInfo.IsPipeCAM())
		{
			return 90;
		}
		return 180;
	}

	[CompilerGenerated]
	private static double smethod_10(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Left;
	}

	[CompilerGenerated]
	private static double smethod_11(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Top;
	}

	[CompilerGenerated]
	private static double smethod_12(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Location.Y;
	}

	[CompilerGenerated]
	private static double smethod_13(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Location.Y;
	}

	[CompilerGenerated]
	private static void smethod_14(CAMShapeTool camshapeTool_0)
	{
		MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static bool smethod_15(List<CAMShapeTool> list_1)
	{
		return list_1.Count == 0;
	}

	[CompilerGenerated]
	private static bool smethod_16(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.ShapeIndex != -1;
	}

	[CompilerGenerated]
	private static int smethod_17(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.ShapeIndex;
	}

	[CompilerGenerated]
	private static int smethod_18(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.HoleIndex;
	}

	[CompilerGenerated]
	private static double smethod_19(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_20(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static int smethod_21(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Rotation;
	}

	[CompilerGenerated]
	private static double smethod_22(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole.Round();
	}

	[CompilerGenerated]
	private static double smethod_23(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole.Round();
	}

	[CompilerGenerated]
	private static int smethod_24(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Rotation;
	}
}
