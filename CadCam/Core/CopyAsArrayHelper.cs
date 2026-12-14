using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class CopyAsArrayHelper
{
	[CompilerGenerated]
	private sealed class Class1497
	{
		private sealed class Class1498
		{
			public Class1497 class1497_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return smethod_2(closeShapeTool_0.CloseShapeGeometry, closeShapeTool_1.CloseShapeGeometry);
			}
		}

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return list_0.All((CloseShapeTool closeShapeTool) => smethod_2(closeShapeTool_0.CloseShapeGeometry, closeShapeTool.CloseShapeGeometry));
		}
	}

	[CompilerGenerated]
	private sealed class Class1499
	{
		public double double_0;

		public bool bool_0;

		public UnitPoint unitPoint_0;

		public RectangleF rectangleF_0;

		public UnitPoint unitPoint_1;

		public Action action_0;

		public CloseShapeTool method_0(CAMShapeTool camshapeTool_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
			if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			return closeShapeTool;
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			closeShapeTool_0.RotateShape(90.0, unitPoint_1);
			if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
			{
				closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_1);
			}
		}

		public CloseShapeTool method_3(CAMShapeTool camshapeTool_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
			if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			return closeShapeTool;
		}

		public void method_4(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_0.Height));
		}
	}

	[CompilerGenerated]
	private sealed class Class1500
	{
		public Class1499 class1499_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1501
	{
		public Class1499 class1499_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1502
	{
		public Class1499 class1499_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1503
	{
		public bool bool_0;

		public UnitPoint unitPoint_0;

		public RectangleF rectangleF_0;

		public UnitPoint unitPoint_1;

		public Action action_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			closeShapeTool_0.RotateShape(90.0, unitPoint_1);
			closeShapeTool_0.ForceUpdate();
			if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
			{
				closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_1);
				closeShapeTool_0.BottomBevelCloseShape.ForceUpdate();
			}
		}

		public CloseShapeTool method_2(CloseShapeTool closeShapeTool_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			return (CloseShapeTool)closeShapeTool_0.Clone();
		}

		public void method_3(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_0.Height));
		}
	}

	[CompilerGenerated]
	private sealed class Class1504
	{
		public Class1503 class1503_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1505
	{
		public Class1503 class1503_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1506
	{
		public Class1503 class1503_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1507
	{
		public double double_0;

		public bool bool_0;

		public UnitPoint unitPoint_0;

		public RectangleF rectangleF_0;

		public UnitPoint unitPoint_1;

		public Action action_0;

		public CloseShapeTool method_0(CAMShapeTool camshapeTool_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
			if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			return closeShapeTool;
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			closeShapeTool_0.RotateShape(90.0, unitPoint_1);
			closeShapeTool_0.ForceUpdate();
			if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
			{
				closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_1);
				closeShapeTool_0.BottomBevelCloseShape.ForceUpdate();
			}
		}

		public CloseShapeTool method_3(CAMShapeTool camshapeTool_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
			if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			return closeShapeTool;
		}

		public void method_4(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_0.Height));
		}
	}

	[CompilerGenerated]
	private sealed class Class1508
	{
		public Class1507 class1507_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1509
	{
		public Class1507 class1507_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1510
	{
		public Class1507 class1507_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1511
	{
		public double double_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(new UnitPoint(0.0, double_0));
			closeShapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class1512
	{
		public double double_0;

		public double double_1;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public UnitPoint unitPoint_2;

		public UnitPoint unitPoint_3;

		public UnitPoint unitPoint_4;

		public double double_2;

		public double double_3;

		public double double_4;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_3);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_4);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_3);
		}

		public void method_3(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_4);
		}

		public void method_4(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}

		public void method_5(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}

		public void method_6(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, new UnitPoint(0.0, double_0));
		}

		public void method_7(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_1);
		}

		public void method_8(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_1);
		}

		public void method_9(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, new UnitPoint(double_1, 0.0));
		}

		public void method_10(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class1513
	{
		public Class1512 class1512_0;

		public int int_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			double double_ = ((int_0 > 1) ? (class1512_0.double_3 - class1512_0.double_4) : 0.0);
			smethod_0(closeShapeTool_0, new UnitPoint(double_, class1512_0.double_2 * (double)(int_0 - 1)));
		}
	}

	[CompilerGenerated]
	private sealed class Class1514
	{
		public Class1513 class1513_0;

		public Class1512 class1512_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1515
	{
		public Class1513 class1513_0;

		public Class1512 class1512_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1516
	{
		public double double_0;

		public double double_1;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public UnitPoint unitPoint_2;

		public UnitPoint unitPoint_3;

		public UnitPoint unitPoint_4;

		public double double_2;

		public double double_3;

		public double double_4;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_3);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_4);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_3);
		}

		public void method_3(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_4);
		}

		public void method_4(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}

		public void method_5(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}

		public void method_6(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, new UnitPoint(0.0, double_0));
		}

		public void method_7(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_1);
		}

		public void method_8(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_1);
		}

		public void method_9(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, new UnitPoint(double_1, 0.0));
		}

		public void method_10(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class1517
	{
		public Class1516 class1516_0;

		public int int_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			double double_ = ((int_0 > 1) ? (class1516_0.double_3 - class1516_0.double_4) : 0.0);
			smethod_0(closeShapeTool_0, new UnitPoint(double_, class1516_0.double_2 * (double)int_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class1518
	{
		public Class1517 class1517_0;

		public Class1516 class1516_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1519
	{
		public Class1517 class1517_0;

		public Class1516 class1516_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private static Func<CAMShapeTool, CloseShapeTool> func_0;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_1;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<UnitPoint>> func_2;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_3;

	[CompilerGenerated]
	private static Func<double, double> func_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_5;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CloseShapeTool> func_6;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<UnitPoint>> func_7;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_8;

	[CompilerGenerated]
	private static Func<double, double> func_9;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CloseShapeTool> func_10;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_11;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<UnitPoint>> func_12;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_13;

	[CompilerGenerated]
	private static Func<double, double> func_14;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_15;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<UnitPoint>> func_16;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_17;

	[CompilerGenerated]
	private static Func<double, double> func_18;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CloseShapeTool> func_19;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_20;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<UnitPoint>> func_21;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_22;

	[CompilerGenerated]
	private static Func<double, double> func_23;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_24;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CloseShapeTool> func_25;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<UnitPoint>> func_26;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_27;

	[CompilerGenerated]
	private static Func<double, double> func_28;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_29;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_30;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_31;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_32;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_33;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_34;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_35;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_36;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_37;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_38;

	private static void smethod_0(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0)
	{
		closeShapeTool_0.MoveShape(unitPoint_0, bool_0: true);
		closeShapeTool_0.UpdateMeasurementsAndLocation();
		if (closeShapeTool_0.BottomBevelCloseShape != null)
		{
			closeShapeTool_0.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
		}
	}

	private static bool smethod_1(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, bool bool_0)
	{
		return ShapeIntersectionRemovalHelper.IsShapeIntersectionForCopyAsArray(list_0, list_1);
	}

	private static bool smethod_2(Geometry geometry_0, Geometry geometry_1)
	{
		IntersectionDetail intersectionDetail = geometry_0.FillContainsWithDetail(geometry_1);
		if (intersectionDetail != IntersectionDetail.Empty)
		{
			return intersectionDetail == IntersectionDetail.NotCalculated;
		}
		return true;
	}

	private static bool smethod_3(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, bool bool_0)
	{
		if (bool_0)
		{
			return false;
		}
		return list_0.All((CloseShapeTool closeShapeTool_0) => list_1.All((CloseShapeTool closeShapeTool) => smethod_2(closeShapeTool_0.CloseShapeGeometry, closeShapeTool.CloseShapeGeometry)));
	}

	public static SizeF GetSizeForCopyAsArray(IEnumerable<CAMShapeTool> ienumerable_0, RectangleF rectangleF_0, Action action_0 = null)
	{
		Configuration configuration = Configuration.GetConfiguration();
		int int_ = int.MaxValue;
		double verticalScanDistance = configuration.VerticalScanDistance;
		double double_0 = configuration.DistanceBetweenShapes;
		List<CloseShapeTool> list = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
		bool bool_0 = list.Any((CloseShapeTool closeShapeTool_0) => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
		List<CloseShapeTool> list2 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) =>
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
			if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			return closeShapeTool;
		}).ToList();
		RectangleF rectangleF = smethod_7(list2, bool_0);
		RectangleF rectangleF_1 = smethod_7(list, bool_0);
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		});
		rectangleF.Y = rectangleF_1.Bottom;
		List<UnitPoint> list3 = list.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
		if (bool_0)
		{
			foreach (CloseShapeTool item in list)
			{
				if (item.BottomBevelCloseShape != null)
				{
					list3.AddRange(item.BottomBevelCloseShape.PolylinePoints);
				}
			}
		}
		List<double> list4 = (from result in list3.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
			orderby result descending
			select result).ToList();
		bool flag = false;
		UnitPoint unitPoint_1 = default;
		for (int num = 0; num < list4.Count; num++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			double num2 = rectangleF.Top - list4[num];
			if (!(num2 < 1.0))
			{
				ref UnitPoint reference2 = ref unitPoint_1;
				reference2 = new UnitPoint(0.0, 0.0 - num2);
				list2.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_1);
				});
				rectangleF.Y -= num2;
				if (smethod_1(list, list2, bool_0))
				{
					smethod_4(list, list2, verticalScanDistance, int_, bool_0);
					flag = true;
					break;
				}
				list4.RemoveRange(0, num + 1);
				num = -1;
			}
		}
		rectangleF = smethod_7(list2, bool_0);
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
		double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
		if (flag)
		{
			num3 -= verticalScanDistance;
		}
		int num4 = Convert.ToInt32(Math.Ceiling(rectangleF_1.Height / num3));
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		UnitPoint unitPoint_2 = default;
		for (int num5 = 0; num5 < num4; num5++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			ref UnitPoint reference3 = ref unitPoint_2;
			reference3 = new UnitPoint(0.0, num3 * (double)num5);
			List<CAMShapeTool> list7 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.Clone() as CAMShapeTool).ToList();
			list7.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_2);
			});
			list6.AddRange(list7);
		}
		list5 = list6.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
		RectangleF rectangleF_2 = smethod_7(list5, bool_0);
		UnitPoint unitPoint_3 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
		list5.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			if (action_0 != null)
			{
				action_0();
			}
			closeShapeTool_0.RotateShape(90.0, unitPoint_3);
			if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
			{
				closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_3);
			}
		});
		rectangleF_2 = smethod_7(list5, bool_0);
		List<CloseShapeTool> list8 = list6.Select((CAMShapeTool camshapeTool_0) =>
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
			if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			return closeShapeTool;
		}).ToList();
		RectangleF rectangleF2 = smethod_7(list8, bool_0);
		ref UnitPoint reference4 = ref unitPoint_0;
		reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
		list8.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
		});
		rectangleF2.Y = rectangleF_2.Bottom;
		list3 = list5.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
		if (bool_0)
		{
			foreach (CloseShapeTool item2 in list5)
			{
				if (item2.BottomBevelCloseShape != null)
				{
					list3.AddRange(item2.BottomBevelCloseShape.PolylinePoints);
				}
			}
		}
		list4 = (from result in list3.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
			orderby result descending
			select result).ToList();
		flag = false;
		UnitPoint unitPoint_4 = default;
		for (int num6 = 0; num6 < list4.Count; num6++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			double num7 = rectangleF2.Top - list4[num6];
			if (!(num7 < 1.0))
			{
				ref UnitPoint reference5 = ref unitPoint_4;
				reference5 = new UnitPoint(0.0, 0.0 - num7);
				list8.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_4);
				});
				rectangleF2.Y -= num7;
				if (smethod_1(list5, list8, bool_0))
				{
					smethod_4(list5, list8, verticalScanDistance, int_, bool_0);
					flag = true;
					break;
				}
				list4.RemoveRange(0, num6 + 1);
				num6 = -1;
			}
		}
		rectangleF2 = smethod_7(list8, bool_0);
		UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
		double num8 = RectangleHelper.RectangleCenterPoint(rectangleF2).YWhole - unitPoint2.YWhole;
		if (flag)
		{
			num8 -= verticalScanDistance;
		}
		return new SizeF(num8, num3);
	}

	public static SizeF GetSizeForCopyAsArrayCommand(IEnumerable<CAMShapeTool> ienumerable_0, RectangleF rectangleF_0, Action action_0 = null)
	{
		Configuration configuration = Configuration.GetConfiguration();
		int int_ = int.MaxValue;
		double verticalScanDistance = configuration.VerticalScanDistance;
		double double_ = configuration.DistanceBetweenShapes / 2.0 - 0.1 * CommonConstants.MMScan;
		List<CloseShapeTool> source = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
		bool bool_0 = source.Any((CloseShapeTool closeShapeTool_0) => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		foreach (CAMShapeTool item2 in ienumerable_0)
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)item2.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_, bool_0: true);
			if (bool_0 && item2.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_, bool_3: false);
			}
			list.Add(closeShapeTool);
			CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
			list2.Add(item);
		}
		RectangleF rectangleF = smethod_7(list2, bool_0);
		RectangleF rectangleF_1 = smethod_7(list, bool_0);
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		});
		rectangleF.Y = rectangleF_1.Bottom;
		List<UnitPoint> list4 = list.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
		if (bool_0)
		{
			foreach (CloseShapeTool item3 in list)
			{
				if (item3.BottomBevelCloseShape != null)
				{
					list4.AddRange(item3.BottomBevelCloseShape.PolylinePoints);
				}
			}
		}
		List<double> list5 = (from result in list4.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
			orderby result descending
			select result).ToList();
		bool flag = false;
		UnitPoint unitPoint_1 = default;
		for (int num = 0; num < list5.Count; num++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			double num2 = rectangleF.Top - list5[num];
			if (!(num2 < 1.0))
			{
				ref UnitPoint reference2 = ref unitPoint_1;
				reference2 = new UnitPoint(0.0, 0.0 - num2);
				list2.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_1);
				});
				rectangleF.Y -= num2;
				if (smethod_1(list, list2, bool_0))
				{
					smethod_4(list, list2, verticalScanDistance, int_, bool_0);
					flag = true;
					break;
				}
				list5.RemoveRange(0, num + 1);
				num = -1;
			}
		}
		rectangleF = smethod_7(list2, bool_0);
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
		double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
		if (flag)
		{
			num3 -= verticalScanDistance;
		}
		int num4 = Convert.ToInt32(Math.Ceiling(rectangleF_1.Height / num3));
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		new List<CAMShapeTool>();
		UnitPoint unitPoint_2 = default;
		for (int num5 = 0; num5 < num4; num5++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			ref UnitPoint reference3 = ref unitPoint_2;
			reference3 = new UnitPoint(0.0, num3 * (double)num5);
			list6 = list.Select((CloseShapeTool closeShapeTool_0) => (CloseShapeTool)closeShapeTool_0.Clone()).ToList();
			list6.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_2);
			});
		}
		RectangleF rectangleF_2 = smethod_7(list6, bool_0);
		UnitPoint unitPoint_3 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
		list6.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			if (action_0 != null)
			{
				action_0();
			}
			closeShapeTool_0.RotateShape(90.0, unitPoint_3);
			closeShapeTool_0.ForceUpdate();
			if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
			{
				closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_3);
				closeShapeTool_0.BottomBevelCloseShape.ForceUpdate();
			}
		});
		rectangleF_2 = smethod_7(list6, bool_0);
		list3 = list6.Select((CloseShapeTool closeShapeTool_0) =>
		{
			if (action_0 != null)
			{
				action_0();
			}
			return (CloseShapeTool)closeShapeTool_0.Clone();
		}).ToList();
		RectangleF rectangleF2 = smethod_7(list3, bool_0);
		ref UnitPoint reference4 = ref unitPoint_0;
		reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
		list3.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
		});
		rectangleF2.Y = rectangleF_2.Bottom;
		list4 = list6.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
		if (bool_0)
		{
			foreach (CloseShapeTool item4 in list6)
			{
				if (item4.BottomBevelCloseShape != null)
				{
					list4.AddRange(item4.BottomBevelCloseShape.PolylinePoints);
				}
			}
		}
		list5 = (from result in list4.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
			orderby result descending
			select result).ToList();
		flag = false;
		UnitPoint unitPoint_4 = default;
		for (int num6 = 0; num6 < list5.Count; num6++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			double num7 = rectangleF2.Top - list5[num6];
			if (!(num7 < 1.0))
			{
				ref UnitPoint reference5 = ref unitPoint_4;
				reference5 = new UnitPoint(0.0, 0.0 - num7);
				list3.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_4);
				});
				rectangleF2.Y -= num7;
				if (smethod_1(list6, list3, bool_0))
				{
					smethod_4(list6, list3, verticalScanDistance, int_, bool_0);
					flag = true;
					break;
				}
				list5.RemoveRange(0, num6 + 1);
				num6 = -1;
			}
		}
		rectangleF2 = smethod_7(list3, bool_0);
		UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
		double num8 = RectangleHelper.RectangleCenterPoint(rectangleF2).YWhole - unitPoint2.YWhole;
		if (flag)
		{
			num8 -= verticalScanDistance;
		}
		num8 += 0.2;
		num3 += 0.2;
		return new SizeF(num8, num3);
	}

	public static SizeF GetSizeForCopyAsArraySingleRow(IEnumerable<CAMShapeTool> ienumerable_0, RectangleF rectangleF_0, Action action_0 = null)
	{
		Configuration configuration = Configuration.GetConfiguration();
		int int_ = int.MaxValue;
		double verticalScanDistance = configuration.VerticalScanDistance;
		double double_0 = configuration.DistanceBetweenShapes - 0.1 * CommonConstants.MMScan;
		List<CloseShapeTool> list = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
		bool bool_0 = list.Any((CloseShapeTool closeShapeTool_0) => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
		List<CloseShapeTool> list2 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) =>
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
			if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			return closeShapeTool;
		}).ToList();
		RectangleF rectangleF = smethod_7(list2, bool_0);
		RectangleF rectangleF_1 = smethod_7(list, bool_0);
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_0);
		});
		rectangleF.Y = rectangleF_1.Bottom;
		List<UnitPoint> list3 = list.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
		if (bool_0)
		{
			foreach (CloseShapeTool item in list)
			{
				if (item.BottomBevelCloseShape != null)
				{
					list3.AddRange(item.BottomBevelCloseShape.PolylinePoints);
				}
			}
		}
		List<double> list4 = (from result in list3.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
			orderby result descending
			select result).ToList();
		bool flag = false;
		UnitPoint unitPoint_1 = default;
		for (int num = 0; num < list4.Count; num++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			double num2 = rectangleF.Top - list4[num];
			if (!(num2 < 1.0))
			{
				ref UnitPoint reference2 = ref unitPoint_1;
				reference2 = new UnitPoint(0.0, 0.0 - num2);
				list2.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_1);
				});
				rectangleF.Y -= num2;
				if (smethod_1(list, list2, bool_0))
				{
					smethod_4(list, list2, verticalScanDistance, int_, bool_0);
					flag = true;
					break;
				}
				list4.RemoveRange(0, num + 1);
				num = -1;
			}
		}
		rectangleF = smethod_7(list2, bool_0);
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
		double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
		if (flag)
		{
			num3 -= verticalScanDistance;
		}
		int num4 = 1;
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		UnitPoint unitPoint_2 = default;
		for (int num5 = 0; num5 < num4; num5++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			ref UnitPoint reference3 = ref unitPoint_2;
			reference3 = new UnitPoint(0.0, num3 * (double)num5);
			List<CAMShapeTool> list7 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.Clone() as CAMShapeTool).ToList();
			list7.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_2);
			});
			list6.AddRange(list7);
		}
		list5 = list6.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
		RectangleF rectangleF_2 = smethod_7(list5, bool_0);
		UnitPoint unitPoint_3 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
		list5.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			if (action_0 != null)
			{
				action_0();
			}
			closeShapeTool_0.RotateShape(90.0, unitPoint_3);
			closeShapeTool_0.ForceUpdate();
			if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
			{
				closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_3);
				closeShapeTool_0.BottomBevelCloseShape.ForceUpdate();
			}
		});
		rectangleF_2 = smethod_7(list5, bool_0);
		List<CloseShapeTool> list8 = list6.Select((CAMShapeTool camshapeTool_0) =>
		{
			if (action_0 != null)
			{
				action_0();
			}
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
			if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			return closeShapeTool;
		}).ToList();
		RectangleF rectangleF2 = smethod_7(list8, bool_0);
		ref UnitPoint reference4 = ref unitPoint_0;
		reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
		list8.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
		});
		rectangleF2.Y = rectangleF_2.Bottom;
		list3 = list5.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
		if (bool_0)
		{
			foreach (CloseShapeTool item2 in list5)
			{
				if (item2.BottomBevelCloseShape != null)
				{
					list3.AddRange(item2.BottomBevelCloseShape.PolylinePoints);
				}
			}
		}
		list4 = (from result in list3.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
			orderby result descending
			select result).ToList();
		flag = false;
		UnitPoint unitPoint_4 = default;
		for (int num6 = 0; num6 < list4.Count; num6++)
		{
			if (action_0 != null)
			{
				action_0();
			}
			double num7 = rectangleF2.Top - list4[num6];
			if (!(num7 < 1.0))
			{
				ref UnitPoint reference5 = ref unitPoint_4;
				reference5 = new UnitPoint(0.0, 0.0 - num7);
				list8.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_4);
				});
				rectangleF2.Y -= num7;
				if (smethod_1(list5, list8, bool_0))
				{
					smethod_4(list5, list8, verticalScanDistance, int_, bool_0);
					flag = true;
					break;
				}
				list4.RemoveRange(0, num6 + 1);
				num6 = -1;
			}
		}
		rectangleF2 = smethod_7(list8, bool_0);
		UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
		double num8 = RectangleHelper.RectangleCenterPoint(rectangleF2).YWhole - unitPoint2.YWhole;
		if (flag)
		{
			num8 -= verticalScanDistance;
		}
		num8 += 0.2;
		num3 += 0.2;
		return new SizeF(num8, num3);
	}

	private static void smethod_4(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, double double_0, int int_0, bool bool_0)
	{
		double num = smethod_5(list_0, list_1, double_0, int_0);
		if (bool_0)
		{
			List<CloseShapeTool> list_2 = (from closeShapeTool_0 in list_0
				where closeShapeTool_0.BottomBevelCloseShape != null
				select closeShapeTool_0.BottomBevelCloseShape).ToList();
			List<CloseShapeTool> list = (from closeShapeTool_0 in list_1
				where closeShapeTool_0.BottomBevelCloseShape != null
				select closeShapeTool_0.BottomBevelCloseShape).ToList();
			if (num > 0.0)
			{
				smethod_6(list, num, double_0);
			}
			num = smethod_5(list_0, list, double_0, int_0);
			if (num > 0.0)
			{
				smethod_6(list_1, num, double_0);
			}
			num = smethod_5(list_2, list_1, double_0, int_0);
			if (num > 0.0)
			{
				smethod_6(list, num, double_0);
			}
			num = smethod_5(list_2, list, double_0, int_0);
			if (num > 0.0)
			{
				smethod_6(list_1, num, double_0);
			}
		}
	}

	private static double smethod_5(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, double double_0, int int_0)
	{
		double num = 0.0;
		for (int i = 0; i < list_1.Count; i++)
		{
			CloseShapeTool closeShapeTool_ = list_1[i];
			for (int j = 0; j < list_0.Count; j++)
			{
				CloseShapeTool closeShapeTool_2 = list_0[j];
				ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_2, closeShapeTool_, int_0);
				if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
				{
					while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
					{
						smethod_6(list_1, shapeIntersectionResult.VerticalDistance, double_0);
						num += ((shapeIntersectionResult.VerticalDistance < double_0) ? double_0 : shapeIntersectionResult.VerticalDistance);
						shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_2, closeShapeTool_, int_0);
					}
					i = -1;
				}
			}
		}
		return num;
	}

	private static void smethod_6(List<CloseShapeTool> list_0, double double_0, double double_1)
	{
		double double_2 = ((double_0 < double_1) ? double_1 : double_0);
		list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(new UnitPoint(0.0, double_2));
			closeShapeTool_0.UpdateMeasurementsAndLocation();
		});
	}

	private static RectangleF smethod_7(List<CloseShapeTool> list_0, bool bool_0)
	{
		RectangleF rectangleF = list_0[0].CurrentLocation;
		for (int i = 1; i < list_0.Count; i++)
		{
			rectangleF = RectangleF.Union(rectangleF, list_0[i].CurrentLocation);
		}
		if (bool_0)
		{
			for (int j = 0; j < list_0.Count; j++)
			{
				if (list_0[j].BottomBevelCloseShape != null)
				{
					rectangleF = RectangleF.Union(rectangleF, list_0[j].BottomBevelCloseShape.CurrentLocation);
				}
			}
		}
		return rectangleF;
	}

	private static RectangleF smethod_8(List<CloseShapeTool> list_0)
	{
		RectangleF rectangleF = list_0[0].CurrentLocation;
		for (int i = 1; i < list_0.Count; i++)
		{
			rectangleF = RectangleF.Union(rectangleF, list_0[i].CurrentLocation);
		}
		return rectangleF;
	}

	public static SizeF GetSizeForCopyAsArray_1__Back28March2018(IEnumerable<CAMShapeTool> ienumerable_0, RectangleF rectangleF_0, Action action_0 = null)
	{
		bool bool_;
		double num = ((bool_ = ienumerable_0.Any((CAMShapeTool camshapeTool_0) => BevelShapeHelper.HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))) ? 0.0 : 0.002);
		Configuration configuration = Configuration.GetConfiguration();
		double double_0 = configuration.VerticalScanDistance;
		double double_1 = configuration.HorizontalScanDistance;
		double num2 = ((configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		List<double> list = new List<double>();
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, 0.0 - double_0);
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(0.0 - double_1, 0.0);
		UnitPoint unitPoint_2 = default;
		ref UnitPoint reference3 = ref unitPoint_2;
		reference3 = new UnitPoint(double_1, 0.0);
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		double double_2 = configuration.DistanceBetweenShapes / 2.0;
		foreach (CAMShapeTool item3 in ienumerable_0)
		{
			item3.UpdateMeasurementsAndLocation();
			CAMShapeTool cAMShapeTool = (CAMShapeTool)item3.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_2, bool_0: true);
			BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_2, bool_3: false);
			closeShapeTool.UpdateMeasurementsAndLocation();
			item3.OffsettedPart = closeShapeTool;
			list6.Add(closeShapeTool);
			CloseShapeTool item = closeShapeTool.CloneWithSameId(bool_0: true);
			CloseShapeTool item2 = closeShapeTool.CloneWithSameId(bool_0: true);
			list2.Add(item2);
			list3.Add(item);
			list4.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
			list5.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
		}
		RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list6);
		UnitPoint unitPoint_3 = default;
		ref UnitPoint reference4 = ref unitPoint_3;
		reference4 = new UnitPoint(0.0, boundingRectangleLightCachedIncludingBevel.Height + num);
		UnitPoint unitPoint_4 = default;
		ref UnitPoint reference5 = ref unitPoint_4;
		reference5 = new UnitPoint(boundingRectangleLightCachedIncludingBevel.Width + num, 0.0);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_3);
		});
		list3.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_4);
		});
		list4.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_3);
		});
		list5.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_4);
		});
		double double_3 = unitPoint_3.Y;
		bool flag = false;
		while (!smethod_1(list6, list2, bool_))
		{
			action_0?.Invoke();
			flag = true;
			double_3 -= double_0;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_0);
			});
			list4.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_0);
			});
		}
		if (flag)
		{
			double_3 += double_0;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, new UnitPoint(0.0, double_0));
			});
		}
		double num3 = double_3;
		int num4 = (int)(rectangleF_0.Height / num3);
		double double_4 = boundingRectangleLightCachedIncludingBevel.Width + 0.001;
		bool flag2 = false;
		while (!smethod_1(list6, list3, bool_))
		{
			action_0?.Invoke();
			flag2 = true;
			double_4 -= double_1;
			list3.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_1);
			});
			list5.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_1);
			});
		}
		if (flag2)
		{
			double_4 += double_1;
			list3.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, new UnitPoint(double_1, 0.0));
			});
		}
		double num5 = double_4;
		double num6 = num5;
		list.Add(double_4);
		double double_5 = double_4;
		List<CloseShapeTool> source = list3.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloneWithSameId(bool_0: true)).ToList();
		int int_0;
		UnitPoint unitPoint_5 = default;
		UnitPoint unitPoint_6 = default;
		for (int_0 = 1; int_0 <= num4; int_0++)
		{
			if (int_0 > 1)
			{
				ref UnitPoint reference6 = ref unitPoint_5;
				reference6 = new UnitPoint(0.0, double_3);
				List<CloseShapeTool> list7 = source.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloneWithSameId(bool_0: true)).ToList();
				list7.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					double double_6 = ((int_0 > 1) ? (double_4 - double_5) : 0.0);
					smethod_0(closeShapeTool_0, new UnitPoint(double_6, double_3 * (double)(int_0 - 1)));
				});
				list3.AddRange(list7);
				int count = list2.Count - list6.Count;
				List<CloseShapeTool> list8 = (from closeShapeTool_0 in list2.Skip(count)
					select closeShapeTool_0.Clone() as CloseShapeTool).ToList();
				list8.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_5);
				});
				list2.AddRange(list8);
			}
			bool flag3 = false;
			while (double_1 > num2)
			{
				List<CloseShapeTool> list_ = list6;
				if (num4 > 1)
				{
					list_ = list6.Union(list2).ToList();
				}
				while (smethod_1(list_, list3, bool_))
				{
					action_0?.Invoke();
					double_4 += double_1;
					list3.ForEach((CloseShapeTool closeShapeTool_0) =>
					{
						smethod_0(closeShapeTool_0, unitPoint_2);
					});
					flag3 = true;
				}
				if (double_1 / 2.0 <= num2)
				{
					break;
				}
				double_4 -= double_1;
				ref UnitPoint reference7 = ref unitPoint_6;
				reference7 = new UnitPoint(0.0 - unitPoint_2.XWhole, unitPoint_2.YWhole);
				list3.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_6);
				});
				double_1 /= 2.0;
				unitPoint_2.XWhole = double_1;
			}
			if (!flag3)
			{
				break;
			}
			list.Add(double_4);
		}
		num6 = double_4;
		return new SizeF((float)num6, (float)num3);
	}

	private static SizeF smethod_9(IEnumerable<CAMShapeTool> ienumerable_0, RectangleF rectangleF_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double double_0 = configuration.VerticalScanDistance;
		double double_1 = configuration.HorizontalScanDistance;
		double num = ((configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		List<double> list = new List<double>();
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, 0.0 - double_0);
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(0.0 - double_1, 0.0);
		UnitPoint unitPoint_2 = default;
		ref UnitPoint reference3 = ref unitPoint_2;
		reference3 = new UnitPoint(double_1, 0.0);
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		double double_2 = configuration.DistanceBetweenShapes / 2.0;
		foreach (CAMShapeTool item3 in ienumerable_0)
		{
			item3.UpdateMeasurementsAndLocation();
			CAMShapeTool cAMShapeTool = (CAMShapeTool)item3.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_2);
			closeShapeTool.UpdateMeasurementsAndLocation();
			item3.OffsettedPart = closeShapeTool;
			list6.Add(closeShapeTool);
			CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
			CloseShapeTool item2 = (CloseShapeTool)closeShapeTool.Clone();
			list2.Add(item2);
			list3.Add(item);
			list4.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
			list5.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
		}
		RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list6);
		UnitPoint unitPoint_3 = default;
		ref UnitPoint reference4 = ref unitPoint_3;
		reference4 = new UnitPoint(0.0, boundingRectangleLightCached.Height + 0.0002);
		UnitPoint unitPoint_4 = default;
		ref UnitPoint reference5 = ref unitPoint_4;
		reference5 = new UnitPoint(boundingRectangleLightCached.Width + 0.0002, 0.0);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_3);
		});
		list3.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_4);
		});
		list4.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_3);
		});
		list5.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_0(closeShapeTool_0, unitPoint_4);
		});
		double double_3 = unitPoint_3.Y;
		bool flag = false;
		while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, list2))
		{
			flag = true;
			double_3 -= double_0;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_0);
			});
			list4.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_0);
			});
		}
		if (flag)
		{
			double_3 += double_0;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, new UnitPoint(0.0, double_0));
			});
		}
		double num2 = double_3;
		int num3 = (int)(rectangleF_0.Height / num2);
		double double_4 = boundingRectangleLightCached.Width + 0.001;
		bool flag2 = false;
		while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, list3))
		{
			flag2 = true;
			double_4 -= double_1;
			list3.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_1);
			});
			list5.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, unitPoint_1);
			});
		}
		if (flag2)
		{
			double_4 += double_1;
			list3.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				smethod_0(closeShapeTool_0, new UnitPoint(double_1, 0.0));
			});
		}
		double num4 = double_4;
		double num5 = num4;
		list.Add(double_4);
		double double_5 = double_4;
		List<CloseShapeTool> source = list3.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList();
		int int_0;
		UnitPoint unitPoint_5 = default;
		UnitPoint unitPoint_6 = default;
		for (int_0 = 1; int_0 <= num3; int_0++)
		{
			if (int_0 > 1)
			{
				ref UnitPoint reference6 = ref unitPoint_5;
				reference6 = new UnitPoint(0.0, double_3);
				List<CloseShapeTool> list7 = source.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList();
				list7.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					double double_6 = ((int_0 > 1) ? (double_4 - double_5) : 0.0);
					smethod_0(closeShapeTool_0, new UnitPoint(double_6, double_3 * (double)int_0));
				});
				list3.AddRange(list7);
				list2.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_5);
				});
			}
			bool flag3 = false;
			while (double_1 > num)
			{
				List<CloseShapeTool> list_ = list6;
				if (num3 > 1)
				{
					list_ = list6.Union(list2).ToList();
				}
				while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list_, list3))
				{
					double_4 += double_1;
					list3.ForEach((CloseShapeTool closeShapeTool_0) =>
					{
						smethod_0(closeShapeTool_0, unitPoint_2);
					});
					flag3 = true;
				}
				if (double_1 / 2.0 <= num)
				{
					break;
				}
				double_4 -= double_1;
				ref UnitPoint reference7 = ref unitPoint_6;
				reference7 = new UnitPoint(0.0 - unitPoint_2.XWhole, unitPoint_2.YWhole);
				list3.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					smethod_0(closeShapeTool_0, unitPoint_6);
				});
				double_1 /= 2.0;
				unitPoint_2.XWhole = double_1;
			}
			if (!flag3)
			{
				break;
			}
			list.Add(double_4);
		}
		num5 = double_4;
		return new SizeF((float)num5, (float)num2);
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_10(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
	}

	[CompilerGenerated]
	private static bool smethod_11(CloseShapeTool closeShapeTool_0)
	{
		return BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom);
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_12(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.PolylinePoints;
	}

	[CompilerGenerated]
	private static double smethod_13(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_14(double double_0)
	{
		return double_0;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_15(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_16(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_17(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.PolylinePoints;
	}

	[CompilerGenerated]
	private static double smethod_18(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_19(double double_0)
	{
		return double_0;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_20(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
	}

	[CompilerGenerated]
	private static bool smethod_21(CloseShapeTool closeShapeTool_0)
	{
		return BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom);
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_22(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.PolylinePoints;
	}

	[CompilerGenerated]
	private static double smethod_23(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_24(double double_0)
	{
		return double_0;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_25(CloseShapeTool closeShapeTool_0)
	{
		return (CloseShapeTool)closeShapeTool_0.Clone();
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_26(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.PolylinePoints;
	}

	[CompilerGenerated]
	private static double smethod_27(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_28(double double_0)
	{
		return double_0;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_29(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
	}

	[CompilerGenerated]
	private static bool smethod_30(CloseShapeTool closeShapeTool_0)
	{
		return BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom);
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_31(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.PolylinePoints;
	}

	[CompilerGenerated]
	private static double smethod_32(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_33(double double_0)
	{
		return double_0;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_34(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_35(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_36(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.PolylinePoints;
	}

	[CompilerGenerated]
	private static double smethod_37(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_38(double double_0)
	{
		return double_0;
	}

	[CompilerGenerated]
	private static bool smethod_39(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BottomBevelCloseShape != null;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_40(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BottomBevelCloseShape;
	}

	[CompilerGenerated]
	private static bool smethod_41(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BottomBevelCloseShape != null;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_42(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BottomBevelCloseShape;
	}

	[CompilerGenerated]
	private static bool smethod_43(CAMShapeTool camshapeTool_0)
	{
		return BevelShapeHelper.HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom);
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_44(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloneWithSameId(bool_0: true);
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_45(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloneWithSameId(bool_0: true);
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_46(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_47(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_48(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}
}
