using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class RemnantHelper
{
	internal class Class2260
	{
		[CompilerGenerated]
		private CloseShapeTool closeShapeTool_0;

		[CompilerGenerated]
		private CloseShapeTool closeShapeTool_1;

		[CompilerGenerated]
		private List<CloseShapeTool> list_0;

		public CloseShapeTool CloseShapeTool_0
		{
			[CompilerGenerated]
			get
			{
				return closeShapeTool_0;
			}
			[CompilerGenerated]
			set
			{
				closeShapeTool_0 = value;
			}
		}

		public CloseShapeTool CloseShapeTool_1
		{
			[CompilerGenerated]
			get
			{
				return closeShapeTool_1;
			}
			[CompilerGenerated]
			set
			{
				closeShapeTool_1 = value;
			}
		}

		public List<CloseShapeTool> List_0
		{
			[CompilerGenerated]
			get
			{
				return list_0;
			}
			[CompilerGenerated]
			set
			{
				list_0 = value;
			}
		}
	}

	private enum Enum19
	{

	}

	private enum Enum20
	{

	}

	[CompilerGenerated]
	private sealed class Class2261
	{
		public double double_0;

		public Configuration configuration_0;

		public SteelsCAM.DrawingGeometry.RectangleF method_0(CAMShapeTool camshapeTool_0)
		{
			SteelsCAM.DrawingGeometry.RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camshapeTool_0);
			boundingRectangleIncludingBevel.Inflate(double_0, double_0);
			boundingRectangleIncludingBevel.method_0();
			if (configuration_0.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
			{
				boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camshapeTool_0);
				boundingRectangleIncludingBevel.Inflate(double_0, double_0);
				boundingRectangleIncludingBevel.method_1(4);
			}
			return boundingRectangleIncludingBevel;
		}
	}

	[CompilerGenerated]
	private sealed class Class2262
	{
		public Class2261 class2261_0;

		public SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

		public bool method_0(SteelsCAM.DrawingGeometry.RectangleF rectangleF_1)
		{
			if (rectangleF_1.Top < rectangleF_0.Bottom)
			{
				return rectangleF_1.Right > rectangleF_0.Right;
			}
			return false;
		}

		public bool method_1(SteelsCAM.DrawingGeometry.RectangleF rectangleF_1)
		{
			return rectangleF_1 != rectangleF_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2263
	{
		public SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

		public bool method_0(SteelsCAM.DrawingGeometry.RectangleF rectangleF_1)
		{
			if (rectangleF_1.Left < rectangleF_0.Right)
			{
				return rectangleF_1.Bottom < rectangleF_0.Bottom;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2264
	{
		public double double_0;

		public bool method_0(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
		{
			return rectangleF_0.Bottom.LessOrEqualsInPrecision4(double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2265
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision4(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2266
	{
		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public bool method_0(LineTool lineTool_0)
		{
			return LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_1, CommonConstants.IntersectionTestTolerance);
		}

		public bool method_1(LineTool lineTool_0)
		{
			return LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0, CommonConstants.IntersectionTestTolerance);
		}
	}

	[CompilerGenerated]
	private sealed class Class2267
	{
		public RemnantTool remnantTool_0;

		public bool method_0(RemnantTool remnantTool_1)
		{
			return remnantTool_1 != remnantTool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2268
	{
		public LineTool lineTool_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.EqualsInPrecision4(lineTool_0.LineParam.StartPoint);
		}

		public bool method_1(UnitPoint unitPoint_0)
		{
			return unitPoint_0.EqualsInPrecision4(lineTool_0.LineParam.EndPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class2269
	{
		public List<UnitPoint> list_0;

		public void method_0(LineTool lineTool_0)
		{
			list_0.AddRange(lineTool_0.GetPolylinePoints(isAllPoints: true));
		}
	}

	[CompilerGenerated]
	private sealed class Class2270
	{
		public LineTool lineTool_0;

		public Dictionary<UnitPoint, double> dictionary_0;

		public void method_0(UnitPoint unitPoint_0)
		{
			dictionary_0.Add(unitPoint_0, PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class2271
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision(unitPoint_0, CommonConstants.MeetTolerance);
		}
	}

	private static double double_0 = 10.0 * CommonConstants.MMScan;

	[CompilerGenerated]
	private static Func<IDrawObject, LightLineParameter> func_0;

	[CompilerGenerated]
	private static Func<SteelsCAM.DrawingGeometry.RectangleF, bool> func_1;

	[CompilerGenerated]
	private static Func<SteelsCAM.DrawingGeometry.RectangleF, double> func_2;

	[CompilerGenerated]
	private static Func<SteelsCAM.DrawingGeometry.RectangleF, double> func_3;

	[CompilerGenerated]
	private static Func<SteelsCAM.DrawingGeometry.RectangleF, double> func_4;

	[CompilerGenerated]
	private static Func<SteelsCAM.DrawingGeometry.RectangleF, double> func_5;

	[CompilerGenerated]
	private static Func<SteelsCAM.DrawingGeometry.RectangleF, double> func_6;

	[CompilerGenerated]
	private static Func<UnitPoint, System.Windows.Point> func_7;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_8;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_9;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_10;

	[CompilerGenerated]
	private static Func<RemnantTool, RemnantTool> func_11;

	[CompilerGenerated]
	private static Action<RemnantTool> action_0;

	[CompilerGenerated]
	private static Action<RemnantTool> action_1;

	[CompilerGenerated]
	private static Predicate<LineTool> predicate_0;

	[CompilerGenerated]
	private static Predicate<List<LineTool>> predicate_1;

	[CompilerGenerated]
	private static Predicate<List<LineTool>> predicate_2;

	[CompilerGenerated]
	private static Predicate<List<LineTool>> predicate_3;

	[CompilerGenerated]
	private static Func<KeyValuePair<UnitPoint, double>, double> func_12;

	[CompilerGenerated]
	private static Func<KeyValuePair<UnitPoint, double>, UnitPoint> func_13;

	[CompilerGenerated]
	private static Func<KeyValuePair<UnitPoint, double>, double> func_14;

	[CompilerGenerated]
	private static Func<KeyValuePair<UnitPoint, double>, UnitPoint> func_15;

	[CompilerGenerated]
	private static Func<KeyValuePair<UnitPoint, double>, double> func_16;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_17;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_18;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_19;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_20;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_21;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_22;

	public static List<UnitPoint> MegerPolyLineWithCloseShape(List<UnitPoint> list_0, CloseShapeTool closeShapeTool_0, Configuration configuration_0)
	{
		if (!(closeShapeTool_0.CloseShapeParam.DrawingObjects.First() is PolyLineTool polyLineTool))
		{
			return null;
		}
		List<IDrawObject> lines = PolyLineTool.GetLines(polyLineTool.PolyLineParam.PolylinePoints);
		lines = ShapeHelper.ArrangeShapesInContinuousOrder(lines, CommonEnums.eArc3PDirection.kCCW);
		List<LightLineParameter> list = lines.Select((IDrawObject _) => new LightLineParameter(_.ShapeParam as LineParameter)).ToList();
		UnitPoint item = UnitPoint.Empty;
		foreach (UnitPoint item2 in list_0)
		{
			if (!closeShapeTool_0.IsPointInside(item2))
			{
				item = list_0.First();
				break;
			}
		}
		if (item.IsZero)
		{
			return null;
		}
		int count = list_0.IndexOf(item);
		List<UnitPoint> collection = list_0.Take(count).ToList();
		list_0.RemoveRange(0, count);
		list_0.AddRange(collection);
		List<UnitPoint> list2 = new List<UnitPoint>();
		list2.Add(item);
		bool flag = false;
		int num = -1;
		int num2 = -1;
		for (int num3 = 0; num3 < list_0.Count - 1; num3++)
		{
			int index = (num3 + 1) % list_0.Count;
			UnitPoint p = list_0[num3];
			UnitPoint unitPoint = list_0[index];
			LightLineParameter fixLine = new LightLineParameter(p, unitPoint);
			List<KeyValuePair<int, UnitPoint>> intersectionPoints = GetIntersectionPoints(list, fixLine);
			if (intersectionPoints.Count > 0)
			{
				foreach (KeyValuePair<int, UnitPoint> item3 in intersectionPoints)
				{
					if (flag = !flag)
					{
						num = item3.Key;
						list2.Add(item3.Value);
						continue;
					}
					num2 = item3.Key;
					if (num2 == num)
					{
						list2.Add(item3.Value);
						continue;
					}
					List<UnitPoint> list3 = new List<UnitPoint>();
					list3.Add(item3.Value);
					while (num2 != num)
					{
						num2--;
						if (num2 < 0)
						{
							num2 += list.Count;
						}
						num2 %= list.Count;
						list3.Add(list[num2].Points.Last());
					}
					list3.Reverse();
					list2.AddRange(list3);
					list2.Add(unitPoint);
				}
			}
			else if (!flag)
			{
				list2.Add(unitPoint);
			}
		}
		return list2;
	}

	private static List<KeyValuePair<int, UnitPoint>> GetIntersectionPoints(List<LightLineParameter> movingLines, LightLineParameter fixLine)
	{
		List<KeyValuePair<int, UnitPoint>> list = new List<KeyValuePair<int, UnitPoint>>();
		for (int i = 0; i < movingLines.Count; i++)
		{
			LightLineParameter lightLineParameter = movingLines[i];
			double ix = 0.0;
			double iy = 0.0;
			if (ShapeIntersectionHelperExtended.LineSegmentsIntersectExtended(fixLine, lightLineParameter, ref ix, ref iy) == ShapeIntersectionHelperExtended.IntersectionResult.Intersection)
			{
				list.Add(new KeyValuePair<int, UnitPoint>(movingLines.IndexOf(lightLineParameter), new UnitPoint(ix, iy)));
			}
		}
		return list;
	}

	public static RemnantTool CreateAutoRemnantOptimizedOld(List<CAMShapeTool> list_0, List<IDrawObject> list_1, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		double_0 = 10.0 * CommonConstants.MMScan;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_1 = rectangleF_0;
		System.Windows.Size size_ = new System.Windows.Size(rectangleF_1.Width, rectangleF_1.Height);
		Configuration configuration = Configuration.GetConfiguration();
		List<UnitPoint> list = smethod_0(list_0, configuration, rectangleF_1);
		if (list == null)
		{
			return null;
		}
		if (list.Last().Y != 0.0)
		{
			list.Reverse();
		}
		CAMShapeTool cAMShapeTool = list_0.FirstOrDefault();
		UnitPoint unitPoint_ = UnitPoint.Empty;
		if (cAMShapeTool != null)
		{
			unitPoint_ = cAMShapeTool.CenterOfGravityPoint;
		}
		PolyLineTool polyLineTool = smethod_14(list.ToList(), size_, unitPoint_);
		UnitPoint unitPoint = polyLineTool.PolyLineParam.PolylinePoints.First();
		UnitPoint unitPoint_2 = polyLineTool.PolyLineParam.PolylinePoints.Last();
		if (!unitPoint.EqualsInPrecision4(unitPoint_2))
		{
			polyLineTool.PolyLineParam.PolylinePoints.Add(unitPoint);
		}
		List<IDrawObject> list2 = new List<IDrawObject>();
		list2.Add(polyLineTool);
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list2);
		if (closedShapes.Count != 0 && closedShapes.Count <= 1)
		{
			CloseShapeTool closeShapeTool_ = closedShapes.First();
			List<UsedPortionTool> list3 = list_1.OfType<UsedPortionTool>().ToList();
			List<CAMShapeTool> list4 = new List<CAMShapeTool>();
			List<CAMShapeTool> list5 = new List<CAMShapeTool>();
			foreach (UsedPortionTool item in list3)
			{
				item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<PolyLineTool>().ToList();
				if (ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(item.CAMShapeParam.ClosedShapeOuterLayer, closeShapeTool_).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
				{
					if (item.BoundingBox.Right == rectangleF_1.Right)
					{
						list5.Add(item);
					}
					else
					{
						list4.Add(item);
					}
				}
			}
			if (list5.Count > 0)
			{
				foreach (CAMShapeTool item2 in list5)
				{
					list = MegerPolyLineWithCloseShape(list, item2.CAMShapeParam.ClosedShapeOuterLayer, configuration);
					if (list == null)
					{
						return null;
					}
				}
			}
			if (list4.Count > 0)
			{
				List<CAMShapeTool> list_2 = list_0.Union(list4).ToList();
				list = smethod_0(list_2, configuration, rectangleF_1);
			}
			if (list == null)
			{
				return null;
			}
			RemnantTool remnantTool = (RemnantTool)ShapeFactory.CreateShape(CommonEnums.eShape.Remnant, new RemnantParameter(list.ToArray()));
			ResolveRemnants(remnantTool, null, list3, rectangleF_1, configuration.CuttingOffset);
			return remnantTool;
		}
		return null;
	}

	public static List<RemnantTool> CreateAutoRemnantOptimized(List<CAMShapeTool> list_0, List<IDrawObject> list_1, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		double_0 = 10.0 * CommonConstants.MMScan;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_1 = rectangleF_0;
		System.Windows.Size size_ = new System.Windows.Size(rectangleF_1.Width, rectangleF_1.Height);
		Configuration configuration = Configuration.GetConfiguration();
		List<UnitPoint> list = smethod_0(list_0, configuration, rectangleF_1);
		if (list == null)
		{
			return null;
		}
		if (list.Last().Y != 0.0)
		{
			list.Reverse();
		}
		CAMShapeTool cAMShapeTool = list_0.FirstOrDefault();
		UnitPoint unitPoint_ = UnitPoint.Empty;
		if (cAMShapeTool != null)
		{
			unitPoint_ = cAMShapeTool.CenterOfGravityPoint;
		}
		PolyLineTool polyLineTool = smethod_14(list.ToList(), size_, unitPoint_);
		UnitPoint unitPoint = polyLineTool.PolyLineParam.PolylinePoints.First();
		UnitPoint unitPoint_2 = polyLineTool.PolyLineParam.PolylinePoints.Last();
		if (!unitPoint.EqualsInPrecision4(unitPoint_2))
		{
			polyLineTool.PolyLineParam.PolylinePoints.Add(unitPoint);
		}
		List<IDrawObject> list2 = new List<IDrawObject>();
		list2.Add(polyLineTool);
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list2);
		if (closedShapes.Count != 0 && closedShapes.Count <= 1)
		{
			CloseShapeTool closeShapeTool_ = closedShapes.First();
			List<UsedPortionTool> list3 = list_1.OfType<UsedPortionTool>().ToList();
			List<CAMShapeTool> list4 = new List<CAMShapeTool>();
			List<CAMShapeTool> list5 = new List<CAMShapeTool>();
			foreach (UsedPortionTool item in list3)
			{
				if (ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(item.CAMShapeParam.ClosedShapeOuterLayer, closeShapeTool_).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
				{
					if (item.BoundingBox.Right == rectangleF_1.Right)
					{
						list5.Add(item);
					}
					else
					{
						list4.Add(item);
					}
				}
			}
			if (list5.Count > 0)
			{
				foreach (CAMShapeTool item2 in list5)
				{
					list = MegerPolyLineWithCloseShape(list, item2.CAMShapeParam.ClosedShapeOuterLayer, configuration);
					if (list == null)
					{
						return null;
					}
				}
			}
			if (list == null)
			{
				return null;
			}
			RemnantTool remnantTool_ = (RemnantTool)ShapeFactory.CreateShape(CommonEnums.eShape.Remnant, new RemnantParameter(list.ToArray()));
			return ResolveRemnants(remnantTool_, null, list3, rectangleF_1, configuration.CuttingOffset);
		}
		return null;
	}

	private static List<UnitPoint> smethod_0(List<CAMShapeTool> list_0, Configuration configuration_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		if (list_0.Count == 0)
		{
			return null;
		}
		double mMScan = CommonConstants.MMScan;
		double double_0 = configuration_0.DistanceBetweenShapes * 2.0;
		IEnumerable<SteelsCAM.DrawingGeometry.RectangleF> source = list_0.Select((CAMShapeTool camshapeTool_0) =>
		{
			SteelsCAM.DrawingGeometry.RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camshapeTool_0);
			boundingRectangleIncludingBevel.Inflate(double_0, double_0);
			boundingRectangleIncludingBevel.method_0();
			if (configuration_0.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
			{
				boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camshapeTool_0);
				boundingRectangleIncludingBevel.Inflate(double_0, double_0);
				boundingRectangleIncludingBevel.method_1(4);
			}
			return boundingRectangleIncludingBevel;
		});
		source = source.Where((SteelsCAM.DrawingGeometry.RectangleF rectangleF3) => !rectangleF3.IsZero);
		List<SteelsCAM.DrawingGeometry.RectangleF> list_1 = source.ToList();
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint item = smethod_1(ref list_1, rectangleF_0);
		if (!item.IsEmpty)
		{
			list.Add(item);
			smethod_6(item.YWhole, ref list_1);
		}
		while (list_1.Count > 0)
		{
			SteelsCAM.DrawingGeometry.RectangleF rectangleF_1 = (from rectangleF3 in list_1
				orderby rectangleF3.Top, rectangleF3.Right descending
				select rectangleF3).FirstOrDefault();
			SteelsCAM.DrawingGeometry.RectangleF rectangleF = (from rectangleF3 in list_1
				where rectangleF3.Top < rectangleF_1.Bottom && rectangleF3.Right > rectangleF_1.Right
				orderby rectangleF3.Top, rectangleF3.Right descending
				where rectangleF3 != rectangleF_1
				select rectangleF3).FirstOrDefault();
			UnitPoint item2 = new UnitPoint(rectangleF_1.Right, rectangleF_1.Top);
			UnitPoint item3 = new UnitPoint(rectangleF_1.Right, rectangleF.Top);
			if (rectangleF.IsZero)
			{
				item3 = new UnitPoint(rectangleF_1.Right, rectangleF_1.Bottom);
			}
			if (rectangleF.IsZero || rectangleF_1.Bottom.LessOrEqualsInPrecision4(rectangleF.Bottom))
			{
				list_1.Remove(rectangleF_1);
			}
			smethod_6(item3.YWhole, ref list_1);
			if (item2.X > RemnantHelper.double_0 && item2.Y > RemnantHelper.double_0)
			{
				list.Add(item2);
			}
			if (item3.X > RemnantHelper.double_0 && item3.Y > RemnantHelper.double_0)
			{
				list.Add(item3);
			}
			if (list_1.Count == 0 && !rectangleF_1.IsZero)
			{
				SteelsCAM.DrawingGeometry.RectangleF rectangleF2 = rectangleF_1;
				_ = rectangleF2.Left;
				double num = rectangleF_0.Height - rectangleF2.Bottom;
				double num2 = rectangleF_0.Width - rectangleF2.Right;
				UnitPoint item4 = new UnitPoint(rectangleF_0.X, rectangleF2.Bottom);
				if (num < RemnantHelper.double_0)
				{
					item4 = new UnitPoint(rectangleF2.Right, rectangleF_0.Height);
				}
				else if (num2 < RemnantHelper.double_0)
				{
					item4 = new UnitPoint(rectangleF_0.Width, rectangleF2.Bottom);
				}
				list.Add(item4);
			}
		}
		List<UnitPoint> list_2 = list.Distinct().ToList();
		double double_1 = (double_0 - mMScan) / 2.0;
		smethod_8(ref list_2, double_1);
		smethod_10(ref list_2, rectangleF_0);
		if (list_2.Count < 2)
		{
			return null;
		}
		CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_2);
		if (direction == CommonEnums.eArc3PDirection.kCCW)
		{
			list_2.Reverse();
		}
		return list_2;
	}

	private static UnitPoint smethod_1(ref List<SteelsCAM.DrawingGeometry.RectangleF> list_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		bool flag = false;
		double double_ = 0.0;
		List<LineParameter> list = new List<LineParameter>();
		while (list_0.Count > 0)
		{
			SteelsCAM.DrawingGeometry.RectangleF rectangleF_1 = list_0.OrderByDescending((SteelsCAM.DrawingGeometry.RectangleF rectangleF) => rectangleF.Right).FirstOrDefault();
			double right = rectangleF_1.Right;
			if (right >= rectangleF_0.Right)
			{
				flag = true;
				list_0.Remove(rectangleF_1);
				list_0.RemoveAll((SteelsCAM.DrawingGeometry.RectangleF rectangleF) => rectangleF.Left < rectangleF_1.Right && rectangleF.Bottom < rectangleF_1.Bottom);
				double_ = rectangleF_1.Bottom;
				continue;
			}
			if (flag)
			{
				list.Add(new LineParameter(new UnitPoint(rectangleF_0.Right, double_), new UnitPoint(rectangleF_1.Right, double_)));
			}
			break;
		}
		if (flag && list.Count == 0)
		{
			list.Add(new LineParameter(new UnitPoint(rectangleF_0.Right, double_), new UnitPoint(rectangleF_0.Left, double_)));
		}
		UnitPoint result = UnitPoint.Empty;
		if (list.Count > 0)
		{
			result = list.Last().StartPoint;
		}
		return result;
	}

	private static List<SteelsCAM.DrawingGeometry.RectangleF> smethod_2()
	{
		List<SteelsCAM.DrawingGeometry.RectangleF> list = new List<SteelsCAM.DrawingGeometry.RectangleF>();
		string[] array = File.ReadAllLines("C:\\Documents and Settings\\gtkshatriya\\Desktop\\BoundingBox.txt");
		string[] array2 = array;
		foreach (string string_ in array2)
		{
			list.Add(smethod_3(string_));
		}
		return list;
	}

	private static SteelsCAM.DrawingGeometry.RectangleF smethod_3(string string_0)
	{
		string[] array = string_0.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 4)
		{
			throw new ArgumentException("Invalid rectangle");
		}
		return new SteelsCAM.DrawingGeometry.RectangleF(double.Parse(array[0]), double.Parse(array[1]), double.Parse(array[2]), double.Parse(array[3]));
	}

	private static void smethod_4<T>(List<T> list_0, string string_0)
	{
		ExceptionHelper.LogError(smethod_5(list_0), string_0);
	}

	private static string smethod_5<T>(List<T> list_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Total Items: ");
		stringBuilder.AppendLine(list_0.Count.ToString());
		stringBuilder.AppendLine("---------------------------------");
		foreach (T item in list_0)
		{
			stringBuilder.AppendLine(item.ToString());
		}
		return stringBuilder.ToString();
	}

	private static void smethod_6(double double_1, ref List<SteelsCAM.DrawingGeometry.RectangleF> list_0)
	{
		list_0.RemoveAll((SteelsCAM.DrawingGeometry.RectangleF rectangleF) => rectangleF.Bottom.LessOrEqualsInPrecision4(double_1));
		for (int num = 0; num < list_0.Count; num++)
		{
			SteelsCAM.DrawingGeometry.RectangleF rectangleF_ = list_0[num];
			if (rectangleF_.Top.LessThanInP4(double_1))
			{
				smethod_7(ref rectangleF_, double_1);
				list_0[num] = rectangleF_;
			}
		}
	}

	private static void smethod_7(ref SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, double double_1)
	{
		double height = rectangleF_0.Bottom - double_1;
		rectangleF_0.Y = double_1;
		rectangleF_0.Height = height;
	}

	private static void smethod_8(ref List<UnitPoint> list_0, double double_1)
	{
		if (list_0.Count < 4)
		{
			return;
		}
		bool flag;
		do
		{
			flag = false;
			int num = list_0.Count - 2;
			int num2 = num;
			while (num2 > 1)
			{
				UnitPoint unitPoint = list_0[num2];
				UnitPoint unitPoint_ = list_0[num2 - 1];
				if (!unitPoint.IsConnected(unitPoint_, double_1))
				{
					num2--;
					continue;
				}
				UnitPoint unitPoint_2 = list_0[num2 + 1];
				UnitPoint unitPoint_3 = list_0[num2 - 2];
				UnitPoint item = smethod_9(unitPoint_2, unitPoint_3);
				list_0.Insert(num2 + 1, item);
				list_0.RemoveAt(num2);
				list_0.RemoveAt(num2 - 1);
				flag = true;
				break;
			}
		}
		while (flag);
	}

	private static UnitPoint smethod_9(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		return new UnitPoint(unitPoint_0.X, unitPoint_1.Y);
	}

	private static void smethod_10(ref List<UnitPoint> list_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		list_0 = smethod_11(rectangleF_0, list_0);
		if (list_0.Count != 0)
		{
			UnitPoint unitPoint_ = list_0.First();
			UnitPoint unitPoint_2 = list_0.Last();
			smethod_12(rectangleF_0, unitPoint_, bool_0: true, ref list_0);
			smethod_12(rectangleF_0, unitPoint_2, bool_0: false, ref list_0);
		}
	}

	private static List<UnitPoint> smethod_11(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, List<UnitPoint> list_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		List<UnitPoint> list2 = new List<UnitPoint>();
		bool flag = false;
		double num = double_0 - Configuration.GetConfiguration().DistanceBetweenShapes;
		rectangleF_0 = new SteelsCAM.DrawingGeometry.RectangleF(rectangleF_0.Left + num, rectangleF_0.Top + num, rectangleF_0.Width - num * 2.0, rectangleF_0.Height - num * 2.0);
		for (int i = 0; i < list_0.Count; i++)
		{
			UnitPoint unitPoint = list_0[i];
			UnitPoint unitPoint_0 = StickPointInsideRectBorder(rectangleF_0, unitPoint);
			if (!unitPoint_0.IsEqual(unitPoint))
			{
				if (unitPoint_0.X.EqualsInPrecision4(rectangleF_0.Right))
				{
					list.Clear();
				}
				if (unitPoint_0.Y.EqualsInPrecision4(rectangleF_0.Bottom))
				{
					list.Add(unitPoint_0);
					break;
				}
				if ((unitPoint.Y - unitPoint_0.Y).GreaterThanInP4(double_0))
				{
					list.Add(unitPoint_0);
					break;
				}
				list.Add(unitPoint_0);
				flag = true;
				list2.Add(unitPoint);
			}
			else
			{
				if (flag)
				{
					flag = false;
					UnitPoint unitPoint_1 = list2.Last();
					list.Add(StickPointInsideRectBorder(rectangleF_0, unitPoint_1));
					list2.Clear();
				}
				if (!list.Any((UnitPoint unitPoint_2) => unitPoint_2.EqualsInPrecision4(unitPoint_0)))
				{
					list.Add(unitPoint_0);
				}
			}
		}
		if (list.Count == 1 && (rectangleF_0.Right.EqualsInPrecision4(list[0].X) || rectangleF_0.Left.EqualsInPrecision4(list[0].X)) && (rectangleF_0.Top.EqualsInPrecision4(list[0].Y) || rectangleF_0.Bottom.EqualsInPrecision4(list[0].Y)))
		{
			list.Clear();
		}
		return list;
	}

	private static void smethod_12(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, UnitPoint unitPoint_0, bool bool_0, ref List<UnitPoint> list_0)
	{
		double num = unitPoint_0.XWhole - rectangleF_0.Left;
		double num2 = rectangleF_0.Right - unitPoint_0.XWhole;
		double num3 = unitPoint_0.YWhole - rectangleF_0.Top;
		double num4 = rectangleF_0.Bottom - unitPoint_0.YWhole;
		if (bool_0)
		{
			if (!(num3 < 0.0) && num2 >= 0.0)
			{
				if (num2 <= double_0)
				{
					UnitPoint item = unitPoint_0;
					item.XWhole += num2;
					list_0.Insert(0, item);
				}
				else
				{
					UnitPoint item2 = unitPoint_0;
					item2.YWhole -= num3;
					list_0.Insert(0, item2);
				}
			}
			else if (num3 <= 0.0)
			{
				UnitPoint value = unitPoint_0;
				value.YWhole -= num3;
				list_0[0] = value;
			}
			else
			{
				UnitPoint value2 = unitPoint_0;
				value2.XWhole += num2;
				list_0[0] = value2;
			}
		}
		else if (!(num4 < 0.0) && num >= 0.0)
		{
			if (num4 <= double_0)
			{
				UnitPoint item3 = unitPoint_0;
				item3.YWhole += num4;
				list_0.Add(item3);
			}
			else
			{
				UnitPoint item4 = unitPoint_0;
				item4.XWhole -= num;
				list_0.Add(item4);
			}
		}
		else if (num4 <= 0.0)
		{
			UnitPoint value3 = unitPoint_0;
			value3.YWhole += num4;
			list_0[list_0.Count - 1] = value3;
		}
		else
		{
			UnitPoint value4 = unitPoint_0;
			value4.XWhole -= num;
			list_0[list_0.Count - 1] = value4;
		}
	}

	public static UnitPoint StickPointInsideRectBorder(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, UnitPoint unitPoint_0)
	{
		double num = unitPoint_0.XWhole - rectangleF_0.Left;
		double num2 = rectangleF_0.Right - unitPoint_0.XWhole;
		double num3 = unitPoint_0.YWhole - rectangleF_0.Top;
		double num4 = rectangleF_0.Bottom - unitPoint_0.YWhole;
		UnitPoint result = unitPoint_0;
		if (num3 < 0.0)
		{
			result.YWhole -= num3;
		}
		if (num2 < 0.0)
		{
			result.XWhole += num2;
		}
		if (num4 < 0.0)
		{
			result.YWhole += num4;
		}
		if (num < 0.0)
		{
			result.XWhole -= num;
		}
		return result;
	}

	private static List<UnitPoint> smethod_13(List<UnitPoint> list_0)
	{
		double double_ = 0.001;
		for (int i = 0; i < list_0.ToList().Count; i++)
		{
			UnitPoint item = list_0[i];
			if (item.X.EqualsInPrecision(0.0, double_))
			{
				int index = (i + 1) % list_0.Count;
				UnitPoint unitPoint = list_0[index];
				if (unitPoint.X.EqualsInPrecision(0.0, double_) && unitPoint.Y.LessOrEqualsInPrecision(item.Y, double_))
				{
					list_0.Remove(item);
					smethod_13(list_0);
				}
			}
		}
		return list_0;
	}

	private static PolyLineTool smethod_14(List<UnitPoint> list_0, System.Windows.Size size_0, UnitPoint unitPoint_0)
	{
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			if (list_0[i].EqualsInPrecision4(list_0[i + 1]))
			{
				list_0.RemoveAt(i);
				i--;
			}
		}
		list_0 = smethod_13(list_0);
		UnitPoint unitPoint_1 = list_0.First();
		UnitPoint unitPoint_2 = list_0.Last();
		List<LineTool> list = new List<LineTool>();
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.0, size_0.Height))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(0.0, size_0.Height), new UnitPoint(size_0.Width, size_0.Height))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(size_0.Width, size_0.Height), new UnitPoint(size_0.Width, 0.0))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(size_0.Width, 0.0), new UnitPoint(0.0, 0.0))));
		List<LineTool> list2 = list;
		List<UnitPoint> list3 = new List<UnitPoint>();
		LineTool lineTool = list2.FirstOrDefault((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_2, CommonConstants.IntersectionTestTolerance));
		LineTool lineTool2 = list2.FirstOrDefault((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_1, CommonConstants.IntersectionTestTolerance));
		if (lineTool == lineTool2)
		{
			return PolyLineTool.GetPolyLine(new PolyLineParameter(list_0.ToArray()));
		}
		List<UnitPoint> list4 = new List<UnitPoint>();
		list4.AddRange(list_0);
		list4.Add(unitPoint_0);
		int num = list2.IndexOf(lineTool);
		int num2 = list2.IndexOf(lineTool2);
		list3.Add(lineTool.LineParam.EndPoint);
		int num3 = (num + 1) % list2.Count;
		while (num3 != num && num3 != num2)
		{
			list3.Add(list2[num3].LineParam.EndPoint);
			num3++;
			num3 %= list2.Count;
		}
		list_0.AddRange(list3);
		return PolyLineTool.GetPolyLine(new PolyLineParameter(list_0.ToArray()));
	}

	public static CloseShapeTool CreateCloseShapeFromRemnant_Back28Apr14(RemnantTool remnantTool_0)
	{
		List<UnitPoint> points = smethod_15(remnantTool_0);
		IDrawObject idrawObject_ = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(points));
		return CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_);
	}

	private static List<UnitPoint> smethod_15(RemnantTool remnantTool_0)
	{
		List<UnitPoint> list = remnantTool_0.GetPolylinePoints(isAllPoints: true).ToList();
		UnitPoint unitPoint = list.First();
		UnitPoint unitPoint2 = list.Last();
		if (unitPoint.X > unitPoint2.X)
		{
			list.Reverse();
			unitPoint = list.First();
			unitPoint2 = list.Last();
		}
		double num = 3000.0;
		if (!unitPoint.YWhole.EqualsInPrecision4(0.0))
		{
			list.Insert(0, new UnitPoint(0.0, unitPoint.YWhole));
			list.Insert(0, new UnitPoint(0.0, 0.0));
		}
		if (!unitPoint2.YWhole.EqualsInPrecision4(0.0))
		{
			list.Add(new UnitPoint(num, unitPoint2.YWhole));
			list.Add(new UnitPoint(num, 0.0));
		}
		list.Add(list.First());
		return list;
	}

	private static List<UnitPoint> smethod_16(RemnantTool remnantTool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		List<UnitPoint> list = remnantTool_0.GetPolylinePoints(isAllPoints: true).ToList();
		UnitPoint unitPoint = list.First();
		UnitPoint unitPoint2 = list.Last();
		if (unitPoint.X > unitPoint2.X)
		{
			list.Reverse();
			unitPoint = list.First();
			unitPoint2 = list.Last();
		}
		double left = rectangleF_0.Left;
		double right = rectangleF_0.Right;
		_ = rectangleF_0.Top;
		double bottom = rectangleF_0.Bottom;
		double double_ = 0.001;
		bool flag = unitPoint.XWhole.EqualsInPrecision(left, double_);
		bool flag2;
		if (!(flag2 = unitPoint.YWhole.EqualsInPrecision(bottom, double_)))
		{
			if (!flag && !flag2)
			{
				list.Insert(0, new UnitPoint(left, unitPoint.YWhole));
				list.Insert(0, new UnitPoint(left, bottom));
			}
			else if (flag && !flag2)
			{
				list.Insert(0, new UnitPoint(left, bottom));
			}
		}
		bool flag3 = unitPoint2.XWhole.EqualsInPrecision(right, double_);
		bool flag4;
		if (!(flag4 = unitPoint2.YWhole.EqualsInPrecision(bottom, double_)))
		{
			if (!flag3 && !flag4)
			{
				list.Add(new UnitPoint(right, unitPoint2.YWhole));
				list.Add(new UnitPoint(right, bottom));
			}
			else if (flag3 && !flag4)
			{
				list.Add(new UnitPoint(right, bottom));
			}
		}
		list.Add(list.First());
		return list;
	}

	private static List<UnitPoint> smethod_17(RemnantTool remnantTool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		List<UnitPoint> list = remnantTool_0.GetPolylinePoints(isAllPoints: true).ToList();
		UnitPoint unitPoint = list.First();
		UnitPoint unitPoint2 = list.Last();
		if (unitPoint.X > unitPoint2.X)
		{
			list.Reverse();
			unitPoint = list.First();
			unitPoint2 = list.Last();
		}
		double left = rectangleF_0.Left;
		double right = rectangleF_0.Right;
		double top = rectangleF_0.Top;
		_ = rectangleF_0.Bottom;
		double double_ = 0.001;
		bool flag = unitPoint.XWhole.EqualsInPrecision(left, double_);
		bool flag2;
		if (!(flag2 = unitPoint.YWhole.EqualsInPrecision(top, double_)))
		{
			if (!flag && !flag2)
			{
				list.Insert(0, new UnitPoint(left, unitPoint.YWhole));
				list.Insert(0, new UnitPoint(left, top));
			}
			else if (flag && !flag2)
			{
				list.Insert(0, new UnitPoint(left, top));
			}
		}
		bool flag3 = unitPoint2.XWhole.EqualsInPrecision(right, double_);
		bool flag4;
		if (!(flag4 = unitPoint2.YWhole.EqualsInPrecision(top, double_)))
		{
			if (!flag3 && !flag4)
			{
				list.Add(new UnitPoint(right, unitPoint2.YWhole));
				list.Add(new UnitPoint(right, top));
			}
			else if (flag3 && !flag4)
			{
				list.Add(new UnitPoint(right, top));
			}
		}
		list.Add(list.First());
		return list;
	}

	internal static CloseShapeTool smethod_18(WPFCamCanvas wpfcamCanvas_0)
	{
		CloseShapeTool closeShapeTool = null;
		Class2260 @class = smethod_26(wpfcamCanvas_0.RemnantShape, wpfcamCanvas_0.CanvasRect);
		if (@class == null)
		{
			return null;
		}
		if (wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count > 0 && @class.CloseShapeTool_1.IsPointInside(wpfcamCanvas_0.DataModel.ActiveDrawingObjects[0].ShapeParam.Points[0]))
		{
			return @class.CloseShapeTool_1;
		}
		return @class.CloseShapeTool_0;
	}

	internal static List<Class2260> smethod_19(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, List<CAMShapeTool> list_0, List<RemnantTool> list_1, List<UsedPortionTool> list_2)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			Configuration configuration = Configuration.GetConfiguration();
			bool flag = configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH;
			flag = false;
			double num = 25.4;
			double num2 = 0.0393;
			ScaleTransform scaleTransform = new ScaleTransform(num, num);
			ScaleTransform transform = new ScaleTransform(num2, num2);
			double num3 = configuration.CuttingOffset;
			if (num3 < 0.1)
			{
				num3 = 0.1;
			}
			CAMShapeTool cAMShapeTool = smethod_36(rectangleF_0, System.Windows.Media.Brushes.White);
			if (!list_2.IsNullOrEmpty())
			{
				Geometry geometry = cAMShapeTool.CloseShapesGeometry.Clone();
				for (int i = 0; i < list_2.Count; i++)
				{
					UsedPortionTool usedPortionTool = list_2[i];
					if (usedPortionTool != null)
					{
						Geometry geometry2 = usedPortionTool.CloseShapesGeometry.Clone();
						if (!geometry2.IsEmpty())
						{
							geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
						}
					}
				}
				if (!geometry.IsEmpty())
				{
					cAMShapeTool.CloseShapesGeometry = geometry;
				}
			}
			Geometry geometry3 = cAMShapeTool.CloseShapesGeometry.Clone();
			_ = geometry3.Bounds.Size;
			if (flag)
			{
				geometry3.Transform = scaleTransform;
			}
			foreach (RemnantTool item2 in list_1)
			{
				if (item2 != null && item2.IsValidRemnant)
				{
					PathGeometry pathGeometry = smethod_21(item2.RemnantParam.Points.ToList(), num3, flag ? scaleTransform : null, CommonConstants.MMScan);
					if (!pathGeometry.IsEmpty())
					{
						geometry3 = Geometry.Combine(geometry3.Clone(), pathGeometry, GeometryCombineMode.Exclude, Transform.Identity);
					}
				}
			}
			if (geometry3.IsEmpty())
			{
				return null;
			}
			if (flag)
			{
				geometry3.Transform = transform;
				num3 = configuration.CuttingOffset;
			}
			List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapeUsingGeometry(geometry3);
			if (list.IsNullOrEmpty())
			{
				return null;
			}
			list = smethod_62(list);
			if (list.IsNullOrEmpty())
			{
				return null;
			}
			List<UnitPoint> list_3 = smethod_24(list_0);
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			foreach (CloseShapeTool item3 in list)
			{
				if (smethod_23(item3, list_3))
				{
					list3.Add(item3);
				}
				else
				{
					list2.Add(item3);
				}
			}
			smethod_20(list3, list2);
			List<Class2260> list4 = new List<Class2260>();
			{
				foreach (CloseShapeTool item4 in list3)
				{
					List<CloseShapeTool> list5 = new List<CloseShapeTool>();
					foreach (CloseShapeTool item5 in list2)
					{
						if (item4.BoundingBox.IntersectsWith(item5.BoundingBox))
						{
							list5.Add(item5);
						}
					}
					if (!list5.IsNullOrEmpty())
					{
						for (int j = 0; j < list5.Count; j++)
						{
							CloseShapeTool closeShapeTool = list5[j];
							if (closeShapeTool != null)
							{
								CloseShapeTool closeShapeTool2 = smethod_22(list5[j], num3);
								if (closeShapeTool2 != null)
								{
									closeShapeTool2.FamilyId = list5[j].FamilyId;
									list5[j] = closeShapeTool2;
								}
							}
						}
					}
					Class2260 @class = new Class2260();
					@class.CloseShapeTool_0 = item4;
					@class.List_0 = list5;
					Class2260 item = @class;
					list4.Add(item);
				}
				return list4;
			}
		}
		return null;
	}

	private static void smethod_20(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			CloseShapeTool closeShapeTool = list_0[i];
			if (closeShapeTool == null)
			{
				continue;
			}
			List<CloseShapeTool> list = list_0.Take(i).ToList();
			list.AddRange(list_0.Skip(i + 1).ToList());
			for (int j = 0; j < list.Count; j++)
			{
				CloseShapeTool closeShapeTool2 = list[j];
				if (closeShapeTool2 != null)
				{
					CloseShapeTool closeShapeTool3 = closeShapeTool;
					closeShapeTool3 = closeShapeTool.CloseShapeGeometry.FillContainsWithDetail(closeShapeTool2.CloseShapeGeometry) switch
					{
						IntersectionDetail.FullyInside => closeShapeTool, 
						IntersectionDetail.FullyContains => closeShapeTool2, 
						_ => null, 
					};
					if (closeShapeTool3 != null)
					{
						list_0.Remove(closeShapeTool3);
						i--;
						break;
					}
				}
			}
		}
		if (list_0.IsNullOrEmpty() || list_1.IsNullOrEmpty())
		{
			return;
		}
		for (int k = 0; k < list_0.Count; k++)
		{
			CloseShapeTool closeShapeTool4 = list_0[k];
			if (closeShapeTool4 == null)
			{
				continue;
			}
			for (int l = 0; l < list_1.Count; l++)
			{
				CloseShapeTool closeShapeTool5 = list_1[l];
				if (closeShapeTool5 != null)
				{
					IntersectionDetail intersectionDetail = closeShapeTool4.CloseShapeGeometry.FillContainsWithDetail(closeShapeTool5.CloseShapeGeometry);
					if (intersectionDetail == IntersectionDetail.FullyInside)
					{
						k--;
						list_0.Remove(closeShapeTool4);
						break;
					}
				}
			}
		}
	}

	private static PathGeometry smethod_21(List<UnitPoint> list_0, double double_1, ScaleTransform scaleTransform_0, double double_2)
	{
		list_0 = list_0.Distinct().ToList();
		UnitPoint unitPoint = list_0[0];
		UnitPoint unitPoint_ = list_0[1];
		UnitPoint unitPoint2 = list_0[list_0.Count - 1];
		UnitPoint unitPoint_2 = list_0[list_0.Count - 2];
		list_0[0] = HitUtil.LineEndpointFloating(unitPoint, LineHelper.LineAngleR(unitPoint_, unitPoint, 0.0), double_2, bool_0: false);
		list_0[list_0.Count - 1] = HitUtil.LineEndpointFloating(unitPoint2, LineHelper.LineAngleR(unitPoint_2, unitPoint2, 0.0), double_2, bool_0: false);
		list_0.Reverse();
		List<System.Windows.Point> list = list_0.Select((UnitPoint unitPoint3) => unitPoint3.DrawingPoint).ToList();
		PathFigure pathFigure = new PathFigure();
		pathFigure.IsClosed = false;
		pathFigure.IsFilled = true;
		pathFigure.StartPoint = list.First();
		PathFigure pathFigure2 = pathFigure;
		for (int num = 1; num < list.Count; num++)
		{
			LineSegment lineSegment = new LineSegment();
			lineSegment.Point = list[num];
			pathFigure2.Segments.Add(lineSegment);
		}
		PathGeometry pathGeometry = new PathGeometry();
		pathGeometry.Figures = new PathFigureCollection();
		pathGeometry.Figures.Add(pathFigure2);
		if (scaleTransform_0 != null)
		{
			pathGeometry.Transform = scaleTransform_0;
		}
		return pathGeometry.GetWidenedPathGeometry(new System.Windows.Media.Pen(System.Windows.Media.Brushes.Black, double_1 / 2.0));
	}

	private static CloseShapeTool smethod_22(CloseShapeTool closeShapeTool_0, double double_1)
	{
		if (closeShapeTool_0 == null)
		{
			return null;
		}
		Geometry geometry = closeShapeTool_0.CloseShapeGeometry.Clone();
		PathGeometry outlinedPathGeometry = geometry.GetWidenedPathGeometry(new System.Windows.Media.Pen(System.Windows.Media.Brushes.Black, double_1 / 2.0)).GetOutlinedPathGeometry();
		if (outlinedPathGeometry.IsEmpty())
		{
			return null;
		}
		List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapeUsingGeometry(outlinedPathGeometry);
		if (list != null && list.Count != 0)
		{
			return (from closeShapeTool in list
				where closeShapeTool != null
				orderby closeShapeTool.BoundingBox.Height descending
				select closeShapeTool).FirstOrDefault();
		}
		return null;
	}

	private static bool smethod_23(CloseShapeTool closeShapeTool_0, List<UnitPoint> list_0)
	{
		double tolerance = 0.01;
		foreach (UnitPoint item in list_0)
		{
			if (closeShapeTool_0.CloseShapeGeometry.FillContains(item.DrawingPoint, tolerance, ToleranceType.Absolute))
			{
				return false;
			}
		}
		return true;
	}

	private static List<UnitPoint> smethod_24(List<CAMShapeTool> list_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		foreach (CAMShapeTool item in list_0)
		{
			UnitPoint firstShapePoint = item.CAMShapeParam.ClosedShapeOuterLayer.FirstShapePoint;
			if (!(firstShapePoint == UnitPoint.Empty))
			{
				list.Add(firstShapePoint);
			}
		}
		return list;
	}

	internal static CloseShapeTool smethod_25(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, List<IDrawObject> list_0, RemnantTool remnantTool_0)
	{
		CloseShapeTool closeShapeTool = null;
		Class2260 @class = smethod_26(remnantTool_0, rectangleF_0);
		if (@class == null)
		{
			return null;
		}
		if (list_0.Count > 0 && @class.CloseShapeTool_1.IsPointInside(list_0[0].ShapeParam.Points[0]))
		{
			return @class.CloseShapeTool_1;
		}
		return @class.CloseShapeTool_0;
	}

	internal static Class2260 smethod_26(RemnantTool remnantTool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		if (remnantTool_0 == null)
		{
			return null;
		}
		int num = 0;
		Enum20 enum20_ = (Enum20)2;
		smethod_28(remnantTool_0, rectangleF_0, ref enum20_);
		Class2260 @class = new Class2260();
		List<UnitPoint> list;
		List<UnitPoint> list2;
		do
		{
			num++;
			list = null;
			list2 = null;
			switch (enum20_)
			{
			case (Enum20)0:
			case (Enum20)2:
				list = smethod_16(remnantTool_0, rectangleF_0);
				list2 = smethod_17(remnantTool_0, rectangleF_0);
				break;
			case (Enum20)1:
				list = smethod_32(remnantTool_0, rectangleF_0);
				list2 = smethod_33(remnantTool_0, rectangleF_0);
				break;
			}
			if (smethod_27(list, list2))
			{
				break;
			}
			switch (enum20_)
			{
			case (Enum20)0:
				enum20_ = (Enum20)1;
				break;
			case (Enum20)1:
				enum20_ = (Enum20)0;
				break;
			}
		}
		while (num < 2);
		if (list != null && list.Count > 0 && list2 != null && list2.Count > 0)
		{
			@class.CloseShapeTool_1 = smethod_31(list);
			@class.CloseShapeTool_0 = smethod_31(list2);
		}
		return @class;
	}

	private static bool smethod_27(List<UnitPoint> list_0, List<UnitPoint> list_1)
	{
		bool flag = true;
		IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list_0));
		List<IDrawObject> list_2 = ((IEnumerable<IDrawObject>)PolylineHelper.DividePolyLineToLines(drawObject as PolyLineTool)).ToList();
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list_2);
		if (closedShapes.Count != 1)
		{
			flag = false;
		}
		if (flag)
		{
			drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list_1));
			list_2 = ((IEnumerable<IDrawObject>)PolylineHelper.DividePolyLineToLines(drawObject as PolyLineTool)).ToList();
			closedShapes = CloseShapeTool.GetClosedShapes(list_2);
			if (closedShapes.Count != 1)
			{
				flag = false;
			}
		}
		return flag;
	}

	private static void smethod_28(RemnantTool remnantTool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, ref Enum20 enum20_0)
	{
		List<UnitPoint> source = remnantTool_0.GetPolylinePoints(isAllPoints: true).ToList();
		UnitPoint unitPoint_ = source.First();
		UnitPoint unitPoint_2 = source.Last();
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_0);
		double num = (rectangleF_0.Right - rectangleF_0.Left) / 2.0;
		double double_ = (rectangleF_0.Bottom - rectangleF_0.Top) / 2.0;
		UnitPoint unitPoint2 = new UnitPoint(rectangleF_0.Left, rectangleF_0.Top);
		UnitPoint unitPoint3 = new UnitPoint(rectangleF_0.Left + num, rectangleF_0.Top);
		UnitPoint unitPoint4 = unitPoint;
		UnitPoint unitPoint5 = new UnitPoint(rectangleF_0.Left, unitPoint.YWhole);
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = new SteelsCAM.DrawingGeometry.RectangleF(unitPoint2.XWhole, unitPoint2.YWhole, num, double_);
		SteelsCAM.DrawingGeometry.RectangleF rectangleF2 = new SteelsCAM.DrawingGeometry.RectangleF(unitPoint3.XWhole, unitPoint3.YWhole, num, double_);
		SteelsCAM.DrawingGeometry.RectangleF rectangleF3 = new SteelsCAM.DrawingGeometry.RectangleF(unitPoint4.XWhole, unitPoint4.YWhole, num, double_);
		SteelsCAM.DrawingGeometry.RectangleF rectangleF4 = new SteelsCAM.DrawingGeometry.RectangleF(unitPoint5.XWhole, unitPoint5.YWhole, num, double_);
		Enum19 @enum = smethod_29(unitPoint_, rectangleF, rectangleF2, rectangleF3, rectangleF4);
		Enum19 enum2 = smethod_29(unitPoint_2, rectangleF, rectangleF2, rectangleF3, rectangleF4);
		if (@enum == enum2)
		{
			SteelsCAM.DrawingGeometry.RectangleF rectangleF5 = rectangleF_0;
			smethod_28(remnantTool_0, @enum switch
			{
				(Enum19)0 => rectangleF, 
				(Enum19)1 => rectangleF2, 
				(Enum19)2 => rectangleF3, 
				(Enum19)3 => rectangleF4, 
				_ => rectangleF_0, 
			}, ref enum20_0);
		}
		else
		{
			enum20_0 = smethod_30(@enum, enum2);
		}
	}

	private static Enum19 smethod_29(UnitPoint unitPoint_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_1, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, SteelsCAM.DrawingGeometry.RectangleF rectangleF_3)
	{
		Enum19 result = (Enum19)4;
		if (unitPoint_0.XWhole >= rectangleF_0.Left && unitPoint_0.XWhole <= rectangleF_0.Right && unitPoint_0.YWhole >= rectangleF_0.Top && unitPoint_0.YWhole <= rectangleF_0.Bottom)
		{
			result = (Enum19)0;
		}
		else if (unitPoint_0.XWhole >= rectangleF_1.Left && unitPoint_0.XWhole <= rectangleF_1.Right && unitPoint_0.YWhole >= rectangleF_1.Top && unitPoint_0.YWhole <= rectangleF_1.Bottom)
		{
			result = (Enum19)1;
		}
		else if (unitPoint_0.XWhole >= rectangleF_2.Left && unitPoint_0.XWhole <= rectangleF_2.Right && unitPoint_0.YWhole >= rectangleF_2.Top && unitPoint_0.YWhole <= rectangleF_2.Bottom)
		{
			result = (Enum19)2;
		}
		else if (unitPoint_0.XWhole >= rectangleF_3.Left && unitPoint_0.XWhole <= rectangleF_3.Right && unitPoint_0.YWhole >= rectangleF_3.Top && unitPoint_0.YWhole <= rectangleF_3.Bottom)
		{
			result = (Enum19)3;
		}
		return result;
	}

	private static Enum20 smethod_30(Enum19 enum19_0, Enum19 enum19_1)
	{
		Enum20 result = (Enum20)2;
		if ((enum19_0 == 0 && enum19_1 == (Enum19)1) || (enum19_1 == 0 && enum19_0 == (Enum19)1))
		{
			result = (Enum20)0;
		}
		else if ((enum19_0 == 0 && enum19_1 == (Enum19)2) || (enum19_1 == 0 && enum19_0 == (Enum19)2))
		{
			result = (Enum20)0;
		}
		else if ((enum19_0 == 0 && enum19_1 == (Enum19)3) || (enum19_1 == 0 && enum19_0 == (Enum19)3))
		{
			result = (Enum20)1;
		}
		else if ((enum19_0 == (Enum19)1 && enum19_1 == (Enum19)2) || (enum19_1 == (Enum19)1 && enum19_0 == (Enum19)2))
		{
			result = (Enum20)1;
		}
		else if ((enum19_0 == (Enum19)1 && enum19_1 == (Enum19)3) || (enum19_1 == (Enum19)1 && enum19_0 == (Enum19)3))
		{
			result = (Enum20)0;
		}
		else if ((enum19_0 == (Enum19)2 && enum19_1 == (Enum19)3) || (enum19_1 == (Enum19)2 && enum19_0 == (Enum19)3))
		{
			result = (Enum20)0;
		}
		return result;
	}

	private static CloseShapeTool smethod_31(List<UnitPoint> list_0)
	{
		IDrawObject idrawObject_ = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list_0));
		return CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_);
	}

	private static List<UnitPoint> smethod_32(RemnantTool remnantTool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		List<UnitPoint> list = remnantTool_0.GetPolylinePoints(isAllPoints: true).ToList();
		UnitPoint unitPoint = list.First();
		UnitPoint unitPoint2 = list.Last();
		if (unitPoint.Y > unitPoint2.Y)
		{
			list.Reverse();
			unitPoint = list.First();
			unitPoint2 = list.Last();
		}
		double left = rectangleF_0.Left;
		_ = rectangleF_0.Right;
		double top = rectangleF_0.Top;
		double bottom = rectangleF_0.Bottom;
		double double_ = 0.001;
		bool flag = unitPoint.YWhole.EqualsInPrecision(top, double_);
		bool flag2;
		if (!(flag2 = unitPoint.XWhole.EqualsInPrecision(left, double_)))
		{
			if (!flag && !flag2)
			{
				list.Insert(0, new UnitPoint(unitPoint.XWhole, top));
				list.Insert(0, new UnitPoint(left, top));
			}
			else if (flag && !flag2)
			{
				list.Insert(0, new UnitPoint(left, top));
			}
		}
		bool flag3 = unitPoint2.YWhole.EqualsInPrecision(bottom, double_);
		bool flag4;
		if (!(flag4 = unitPoint2.XWhole.EqualsInPrecision(left, double_)))
		{
			if (!flag3 && !flag4)
			{
				list.Add(new UnitPoint(unitPoint2.XWhole, bottom));
				list.Add(new UnitPoint(left, bottom));
			}
			else if (flag3 && !flag4)
			{
				list.Add(new UnitPoint(left, bottom));
			}
		}
		list.Add(list.First());
		return list;
	}

	private static List<UnitPoint> smethod_33(RemnantTool remnantTool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		List<UnitPoint> list = remnantTool_0.GetPolylinePoints(isAllPoints: true).ToList();
		UnitPoint unitPoint = list.First();
		UnitPoint unitPoint2 = list.Last();
		if (unitPoint.Y > unitPoint2.Y)
		{
			list.Reverse();
			unitPoint = list.First();
			unitPoint2 = list.Last();
		}
		_ = rectangleF_0.Left;
		double right = rectangleF_0.Right;
		double top = rectangleF_0.Top;
		double bottom = rectangleF_0.Bottom;
		double double_ = 0.001;
		bool flag = unitPoint.YWhole.EqualsInPrecision(top, double_);
		bool flag2;
		if (!(flag2 = unitPoint.XWhole.EqualsInPrecision(right, double_)))
		{
			if (!flag && !flag2)
			{
				list.Insert(0, new UnitPoint(unitPoint.XWhole, top));
				list.Insert(0, new UnitPoint(right, top));
			}
			else if (flag && !flag2)
			{
				list.Insert(0, new UnitPoint(right, top));
			}
		}
		bool flag3 = unitPoint2.YWhole.EqualsInPrecision(bottom, double_);
		bool flag4 = unitPoint2.XWhole.EqualsInPrecision(right, double_);
		if (!flag3 && !flag4)
		{
			list.Add(new UnitPoint(unitPoint2.XWhole, bottom));
			list.Add(new UnitPoint(right, bottom));
		}
		else if (flag3 && !flag4)
		{
			list.Add(new UnitPoint(right, bottom));
		}
		list.Add(list.First());
		return list;
	}

	internal static RemnantTool smethod_34(WPFCamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0)
	{
		if (wpfcamCanvas_0 != null && wpfcamCanvas_0.RemnantShapes != null && !(unitPoint_0 == UnitPoint.Empty))
		{
			foreach (RemnantTool remnantShape in wpfcamCanvas_0.RemnantShapes)
			{
				if (smethod_35(remnantShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, wpfcamCanvas_0))
				{
					return remnantShape;
				}
			}
			return null;
		}
		return null;
	}

	private static bool smethod_35(IList<UnitPoint> ilist_0, UnitPoint unitPoint_0, ICanvas icanvas_0)
	{
		if (ilist_0 == null)
		{
			return false;
		}
		int num = ilist_0.Count - 1;
		double num2 = icanvas_0.CoOrdinateSys.GetHitWidth();
		if (num2 > 3.0)
		{
			num2 = 3.0;
		}
		int num3 = 0;
		while (true)
		{
			if (num3 < num)
			{
				if (LineHelper.IsFloatingPointInLine(ilist_0[num3], ilist_0[num3 + 1], unitPoint_0, num2))
				{
					break;
				}
				num3++;
				continue;
			}
			return false;
		}
		return true;
	}

	internal static CAMShapeTool smethod_36(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, System.Windows.Media.Brush brush_0)
	{
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF_0.Left, rectangleF_0.Top), rectangleF_0.Width, rectangleF_0.Height));
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
		if (closeShapeTool == null)
		{
			return null;
		}
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool);
		if (cAMShapeTool == null)
		{
			return null;
		}
		cAMShapeTool.DrawingFillColor = brush_0.ToString();
		return cAMShapeTool;
	}

	internal static List<CloseShapeTool> smethod_37(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, List<UsedPortionTool> list_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		bool flag = configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH;
		flag = false;
		double num = 25.4;
		double num2 = 0.0393;
		ScaleTransform transform = new ScaleTransform(num, num);
		new ScaleTransform(num2, num2);
		CAMShapeTool cAMShapeTool = smethod_36(rectangleF_0, System.Windows.Media.Brushes.White);
		if (!list_0.IsNullOrEmpty())
		{
			Geometry geometry = cAMShapeTool.CloseShapesGeometry.Clone();
			for (int i = 0; i < list_0.Count; i++)
			{
				UsedPortionTool usedPortionTool = list_0[i];
				if (usedPortionTool != null)
				{
					Geometry geometry2 = usedPortionTool.CloseShapesGeometry.Clone();
					if (!geometry2.IsEmpty())
					{
						geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
					}
				}
			}
			if (!geometry.IsEmpty())
			{
				cAMShapeTool.CloseShapesGeometry = geometry;
			}
		}
		Geometry geometry3 = cAMShapeTool.CloseShapesGeometry.Clone();
		_ = geometry3.Bounds.Size;
		if (flag)
		{
			geometry3.Transform = transform;
		}
		List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapeUsingGeometry(geometry3);
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		return list.ToList();
	}

	internal static bool smethod_38(RemnantTool remnantTool_0)
	{
		List<UnitPoint> polylinePoints = remnantTool_0.RemnantParam.Remnant.PolyLineParam.PolylinePoints;
		if (!polylinePoints.IsNullOrEmpty() && polylinePoints.Count != 1)
		{
			return true;
		}
		return false;
	}

	internal static TextTool smethod_39(Geometry geometry_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, bool bool_0, double double_1 = 1.0)
	{
		if (geometry_0.IsEmpty())
		{
			return null;
		}
		List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapeUsingGeometry(geometry_0);
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = RectangleHelper.GetRectangleF(geometry_0.Bounds);
		CloseShapeTool closeShapeTool = list.First();
		if (list.Count > 1)
		{
			closeShapeTool = smethod_61(rectangleF, list);
			if (closeShapeTool == null)
			{
				return null;
			}
		}
		double mMScan = CommonConstants.MMScan;
		UnitPoint unitPoint_ = closeShapeTool.CenterOfGravity();
		double mMScan2 = CommonConstants.MMScan;
		UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(0.0), mMScan2, bool_0: false);
		UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(180.0), mMScan2, bool_0: false);
		LineTool line = LineTool.GetLine(new LineParameter(p, p2));
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
		List<UnitPoint> list2 = smethod_44(line, drawingObjects, bool_0: true);
		if (list2.IsNullOrEmpty())
		{
			return null;
		}
		list2 = list2.OrderBy((UnitPoint unitPoint2) => unitPoint2.X).ToList();
		line.LineParam.StartPoint = list2.First();
		line.LineParam.EndPoint = list2.Last();
		unitPoint_ = LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint);
		double num = Math.Min(rectangleF.Width, rectangleF.Height) / (12.0 * mMScan);
		string t = $"{rectangleF_0.Width.Round()} X {rectangleF_0.Height.Round()} {Configuration.GetConfiguration().MeasurementUnit}";
		TextParameter textParameter_ = new TextParameter(new UnitPoint(0.0, num), t, 0.0, 0.0, new Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular), System.Drawing.FontStyle.Regular, num, 0.0, 1.0);
		TextTool text = TextTool.GetText(textParameter_);
		SteelsCAM.DrawingGeometry.RectangleF rectangle = text.GetRectangle();
		double num2 = line.LineParam.Length - 10.0 * mMScan;
		if (num2 >= closeShapeTool.BoundingBox.Width)
		{
			num2 = closeShapeTool.BoundingBox.Width / 2.0;
		}
		double num3 = unitPoint_.X - num2 / 2.0;
		double num4 = num3 - closeShapeTool.BoundingBox.Left;
		if (num4 < 0.0)
		{
			num3 = closeShapeTool.BoundingBox.Left;
			num2 -= Math.Abs(num4);
		}
		double num5 = num3 + num2;
		double num6 = closeShapeTool.BoundingBox.Right - num5;
		if (num6 < 0.0)
		{
			num2 -= Math.Abs(num6);
		}
		double width = rectangle.Width;
		double height = rectangle.Height;
		double num7 = height / width;
		double num8 = num2 * num7;
		if (num8 >= closeShapeTool.BoundingBox.Height)
		{
			num8 = closeShapeTool.BoundingBox.Height / 2.0;
		}
		double num9 = unitPoint_.Y - num8 / 2.0;
		double num10 = num9 - closeShapeTool.BoundingBox.Top;
		if (num10 < 0.0)
		{
			num9 = closeShapeTool.BoundingBox.Top;
			num8 -= Math.Abs(num10);
		}
		double num11 = num9 + num8;
		double num12 = closeShapeTool.BoundingBox.Bottom - num11;
		if (num12 < 0.0)
		{
			num8 -= Math.Abs(num12);
		}
		double num13 = 80.0 * mMScan * double_1;
		double num14 = 35.0 * mMScan * double_1;
		if (num8 < num14)
		{
			num8 = num14;
		}
		if (num8 > num13)
		{
			num8 = num13;
		}
		text.TextParam.TextWidth = 0.0;
		text.TextParam.FontSize = num8;
		rectangle = text.GetRectangle();
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangle);
		UnitPoint offSet = new UnitPoint(unitPoint_.X - unitPoint.X, unitPoint_.Y - unitPoint.Y);
		text.Move(offSet);
		text.TextParam.FillText = bool_0;
		return text;
	}

	public static List<UsedPortionTool> GetExistingUsedPortionTools(WPFCamCanvas wpfcamCanvas_0)
	{
		if (wpfcamCanvas_0 == null)
		{
			return null;
		}
		if (wpfcamCanvas_0.StockSheetId < 0)
		{
			return wpfcamCanvas_0.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
		}
		StockSheetInfo stockSheetInfo = StockHelper.FindStockSheetInfo(wpfcamCanvas_0.StockSheetId);
		if (stockSheetInfo == null && !(stockSheetInfo is StockUsedSheetInfo))
		{
			return null;
		}
		if (!(stockSheetInfo is StockUsedSheetInfo stockUsedSheetInfo_))
		{
			return null;
		}
		return StockHelper.CreateUsedPortionTools(stockUsedSheetInfo_);
	}

	public static List<RemnantTool> ResolveRemnants(RemnantTool remnantTool_0, List<RemnantTool> list_0, List<UsedPortionTool> list_1, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, double double_1)
	{
		List<RemnantTool> list = new List<RemnantTool>();
		if (remnantTool_0 != null)
		{
			list.Add(remnantTool_0.Clone() as RemnantTool);
		}
		if (list_0 != null)
		{
			list.AddRange(list_0.Select((RemnantTool remnantTool2) => remnantTool2.Clone() as RemnantTool).ToList());
		}
		if (list.IsNullOrEmpty())
		{
			return list;
		}
		list.ForEach((RemnantTool remnantTool2) =>
		{
			remnantTool2.IsValidRemnant = false;
		});
		if (list_1 != null && list_1.Count > 0)
		{
			foreach (RemnantTool item in list.ToList())
			{
				List<RemnantTool> list2 = smethod_40(item, list_1);
				if (list2 != null && list2.Count != 0)
				{
					int num = list.IndexOf(item);
					if (num != -1)
					{
						list2.ForEach((RemnantTool remnantTool2) =>
						{
							remnantTool2.IsValidRemnant = false;
						});
						list.Remove(item);
						list.InsertRange(num, list2);
					}
				}
				else
				{
					list.Remove(item);
				}
			}
			if (list == null || list.Count == 0)
			{
				return list;
			}
		}
		double piercingHoleRadius = LeadHelper.GetPiercingHoleRadius(double_1);
		CAMShapeTool cAMShapeTool = smethod_36(rectangleF_0, System.Windows.Media.Brushes.White);
		List<List<IDrawObject>> list3 = new List<List<IDrawObject>>();
		if (list_1 != null && list_1.Count > 0)
		{
			Geometry geometry = cAMShapeTool.CloseShapesGeometry.Clone();
			for (int num2 = 0; num2 < list_1.Count; num2++)
			{
				UsedPortionTool usedPortionTool = list_1[num2];
				if (usedPortionTool != null)
				{
					Geometry geometry2 = usedPortionTool.CloseShapesGeometry.Clone();
					if (!geometry2.IsEmpty())
					{
						geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
						list3.Add(ShapeHelper.ConvertShapesToLinesAndCurves(usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList()));
					}
				}
			}
			if (!geometry.IsEmpty())
			{
				cAMShapeTool.CloseShapesGeometry = geometry;
			}
		}
		Geometry geometry_ = cAMShapeTool.CloseShapesGeometry.Clone();
		CAMShapeTool cAMShapeTool2 = smethod_60(geometry_);
		if (cAMShapeTool2 == null)
		{
			return list;
		}
		CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
		List<IDrawObject> drawingObjects = closedShapeOuterLayer.CloseShapeParam.DrawingObjects;
		drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			RemnantTool remnantTool_1 = list[num3];
			if (remnantTool_1 != null)
			{
				List<RemnantTool> list_2 = list.Where((RemnantTool remnantTool2) => remnantTool2 != remnantTool_1).ToList();
				RemnantTool remnantTool = smethod_50(remnantTool_1, drawingObjects, list_2, list3, piercingHoleRadius);
				if (remnantTool != null)
				{
					remnantTool.IsValidRemnant = true;
					list[num3] = remnantTool;
				}
			}
		}
		if (!list.IsNullOrEmpty())
		{
			smethod_56(list, drawingObjects);
		}
		return list;
	}

	private static List<RemnantTool> smethod_40(RemnantTool remnantTool_0, List<UsedPortionTool> list_0)
	{
		if (remnantTool_0 == null)
		{
			return null;
		}
		if (list_0.IsNullOrEmpty())
		{
			List<RemnantTool> list = new List<RemnantTool>();
			list.Add(remnantTool_0);
			return list;
		}
		PolyLineTool polyLine = remnantTool_0.GetPolyLine();
		if (polyLine == null)
		{
			List<RemnantTool> list2 = new List<RemnantTool>();
			list2.Add(remnantTool_0);
			return list2;
		}
		List<LineTool> list3 = PolylineHelper.DividePolyLineToLines(polyLine);
		if (list3.IsNullOrEmpty())
		{
			List<RemnantTool> list4 = new List<RemnantTool>();
			list4.Add(remnantTool_0);
			return list4;
		}
		List<RemnantTool> list5 = new List<RemnantTool>();
		List<List<LineTool>> list6 = new List<List<LineTool>>();
		list6.Add(list3);
		List<List<LineTool>> list_1 = list6;
		list_1 = smethod_41(list_1, list_0);
		if (list_1.IsNullOrEmpty())
		{
			return list5;
		}
		foreach (List<LineTool> item in list_1)
		{
			item.RemoveAll((LineTool lineTool_0) => lineTool_0.LineParam.Length.EqualsInPrecision4(0.0));
			RemnantTool remnantTool = smethod_49(item);
			if (remnantTool != null)
			{
				list5.Add(remnantTool);
			}
		}
		return list5;
	}

	private static List<List<LineTool>> smethod_41(List<List<LineTool>> list_0, List<UsedPortionTool> list_1)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = new Dictionary<CloseShapeTool, List<IDrawObject>>();
		for (int i = 0; i < list_1.Count; i++)
		{
			UsedPortionTool usedPortionTool = list_1[i];
			if (usedPortionTool != null && usedPortionTool.CAMShapeParam != null && usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer != null && usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects != null)
			{
				List<IDrawObject> list = ShapeHelper.ConvertShapesToLinesAndCurves(usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId());
				if (list != null && list.Any())
				{
					dictionary.Add(usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer, list);
				}
			}
		}
		for (int j = 0; j < list_0.Count; j++)
		{
			List<LineTool> list2 = list_0[j];
			foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item2 in dictionary)
			{
				Tuple<bool, List<List<LineTool>>> tuple = smethod_42(item2.Key, item2.Value, list2.ToList());
				if (tuple == null)
				{
					continue;
				}
				List<List<LineTool>> item = tuple.Item2;
				if (!item.IsNullOrEmpty())
				{
					item.RemoveAll((List<LineTool> list3) => list3.Count == 0);
				}
				if (!item.IsNullOrEmpty())
				{
					if (!tuple.Item1)
					{
						list2.Clear();
						list2.AddRange(item.First());
						continue;
					}
					list_0.InsertRange(j, item);
					list_0.Remove(list2);
					j--;
					break;
				}
				list_0.RemoveAt(j);
				j--;
				break;
			}
		}
		return list_0;
	}

	private static Tuple<bool, List<List<LineTool>>> smethod_42(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, List<LineTool> list_1)
	{
		if (list_1.IsNullOrEmpty())
		{
			return null;
		}
		bool item = false;
		List<List<LineTool>> list = new List<List<LineTool>>();
		foreach (LineTool lineTool_0 in list_1.ToList())
		{
			bool flag = closeShapeTool_0.IsPointInside(lineTool_0.LineParam.StartPoint);
			bool flag2 = closeShapeTool_0.IsPointInside(lineTool_0.LineParam.EndPoint);
			bool flag3 = closeShapeTool_0.IsPointInside(LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint));
			List<UnitPoint> list2 = smethod_44(lineTool_0, list_0);
			if (list2 == null)
			{
				continue;
			}
			if (list2.Count == 0)
			{
				if ((flag || flag2) && flag && flag2 && smethod_43(lineTool_0, list_1, list))
				{
					item = true;
					break;
				}
				continue;
			}
			list2 = list2.Distinct().ToList();
			if (list2.Count == 1)
			{
				UnitPoint unitPoint_ = list2.First();
				if (unitPoint_.EqualsInPrecision4(lineTool_0.LineParam.StartPoint))
				{
					if (!flag2 && !flag3)
					{
						continue;
					}
					if (flag2 && flag3 && smethod_43(lineTool_0, list_1, list))
					{
						item = true;
						break;
					}
				}
				else if (unitPoint_.EqualsInPrecision4(lineTool_0.LineParam.EndPoint))
				{
					if (!flag && !flag3)
					{
						continue;
					}
					if (flag && flag3 && smethod_43(lineTool_0, list_1, list))
					{
						item = true;
						break;
					}
				}
			}
			else if (list2.Count == 2)
			{
				bool flag4 = list2.Any((UnitPoint unitPoint_2) => unitPoint_2.EqualsInPrecision4(lineTool_0.LineParam.StartPoint));
				bool flag5 = list2.Any((UnitPoint unitPoint_2) => unitPoint_2.EqualsInPrecision4(lineTool_0.LineParam.EndPoint));
				if (flag4 && flag5)
				{
					if (!flag3)
					{
						continue;
					}
					if (smethod_43(lineTool_0, list_1, list))
					{
						item = true;
						break;
					}
				}
			}
			List<List<LineTool>> list3 = smethod_47(lineTool_0, list_1, list2, !flag, !flag2);
			if (!list3.IsNullOrEmpty())
			{
				item = true;
				list3.RemoveAll((List<LineTool> list4) => list4.Count == 0);
				list.AddRange(list3);
				list_1.Clear();
				break;
			}
		}
		if (!list.Any())
		{
			list.Add(list_1);
		}
		return Tuple.Create(item, list);
	}

	private static bool smethod_43(LineTool lineTool_0, List<LineTool> list_0, List<List<LineTool>> list_1)
	{
		List<List<LineTool>> list = smethod_46(lineTool_0, list_0);
		if (list.IsNullOrEmpty())
		{
			return false;
		}
		list.RemoveAll((List<LineTool> list2) => list2.Count == 0);
		list_1.AddRange(list);
		list_0.Clear();
		return true;
	}

	internal static List<UnitPoint> smethod_44(LineTool lineTool_0, List<IDrawObject> list_0, bool bool_0 = false)
	{
		if (lineTool_0 != null && list_0 != null)
		{
			List<UnitPoint> list = new List<UnitPoint>();
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject drawObject = list_0[i];
				if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line)
				{
					UnitPoint item = LineHelper.FindApparentIntersectPoint(lineTool_0, drawObject as LineTool, bool_0, bool_1: false);
					if (!item.IsEmpty && !item.IsNaN && !item.IsNull)
					{
						list.Add(item);
					}
				}
			}
			return list;
		}
		return null;
	}

	private static List<UnitPoint> smethod_45(UnitPoint unitPoint_0, List<UnitPoint> list_0)
	{
		Dictionary<UnitPoint, double> dictionary = new Dictionary<UnitPoint, double>();
		for (int i = 0; i < list_0.Count; i++)
		{
			UnitPoint unitPoint = list_0[i];
			if (!dictionary.ContainsKey(unitPoint))
			{
				dictionary.Add(unitPoint, PointHelper.Distance(unitPoint_0, unitPoint));
			}
		}
		dictionary = dictionary.OrderBy((KeyValuePair<UnitPoint, double> keyValuePair_0) => keyValuePair_0.Value).ToDictionary((KeyValuePair<UnitPoint, double> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<UnitPoint, double> keyValuePair_0) => keyValuePair_0.Value);
		list_0 = dictionary.Select((KeyValuePair<UnitPoint, double> keyValuePair_0) => keyValuePair_0.Key).ToList();
		return list_0;
	}

	private static List<List<LineTool>> smethod_46(LineTool lineTool_0, List<LineTool> list_0)
	{
		if (lineTool_0 != null && list_0 != null)
		{
			List<List<LineTool>> list = new List<List<LineTool>>();
			int num = list_0.IndexOf(lineTool_0);
			List<LineTool> list2 = new List<LineTool>();
			list2.AddRange(list_0.Take(num).ToList());
			list.Add(list2);
			list2 = new List<LineTool>();
			list2.AddRange(list_0.Skip(num + 1).ToList());
			list.Add(list2);
			return list;
		}
		return null;
	}

	private static List<List<LineTool>> smethod_47(LineTool lineTool_0, List<LineTool> list_0, List<UnitPoint> list_1, bool bool_0, bool bool_1)
	{
		List<List<LineTool>> list = new List<List<LineTool>>();
		list_1 = smethod_45(lineTool_0.LineParam.StartPoint, list_1);
		if (list_1.IsNullOrEmpty())
		{
			return list;
		}
		list_1.Insert(0, lineTool_0.LineParam.StartPoint);
		list_1.Add(lineTool_0.LineParam.EndPoint);
		list_1 = list_1.Distinct().ToList();
		List<LineTool> list2 = smethod_48(list_1);
		if (!list2.IsNullOrEmpty())
		{
			int num = list_0.IndexOf(lineTool_0);
			List<LineTool> list3 = new List<LineTool>();
			list3.AddRange(list_0.Take(num).ToList());
			list3.Add(list2.First());
			list.Add(list3);
			List<LineTool> list4 = new List<LineTool>();
			list4.AddRange(list2.Skip(1).ToList());
			list4.AddRange(list_0.Skip(num + 1).ToList());
			list.Add(list4);
		}
		return list;
	}

	private static List<LineTool> smethod_48(List<UnitPoint> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		List<LineTool> list = new List<LineTool>();
		for (int i = 0; i < list_0.Count; i++)
		{
			int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
			if (nextIndex != 0)
			{
				UnitPoint p = list_0[i];
				UnitPoint p2 = list_0[nextIndex];
				LineTool line = LineTool.GetLine(new LineParameter(p, p2));
				if (line != null)
				{
					list.Add(line);
				}
			}
		}
		return list;
	}

	private static RemnantTool smethod_49(List<LineTool> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		List<UnitPoint> list_1 = new List<UnitPoint>();
		list_0.ForEach((LineTool lineTool_0) =>
		{
			list_1.AddRange(lineTool_0.GetPolylinePoints(isAllPoints: true));
		});
		RemnantTool remnantShape = RemnantTool.GetRemnantShape(new RemnantParameter(list_1.ToArray()));
		if (!smethod_38(remnantShape))
		{
			return null;
		}
		return remnantShape;
	}

	private static RemnantTool smethod_50(RemnantTool remnantTool_0, List<IDrawObject> list_0, List<RemnantTool> list_1, List<List<IDrawObject>> list_2, double double_1)
	{
		if (remnantTool_0 == null)
		{
			return null;
		}
		List<LineTool> list = smethod_59(remnantTool_0);
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		LineTool lineTool = list.First();
		LineTool lineTool2 = list.Last();
		while (lineTool != null && lineTool.LineParam.Length.EqualsInPrecision4(0.0))
		{
			list.Remove(lineTool);
			lineTool = list.FirstOrDefault();
		}
		if (lineTool != null && !list.IsNullOrEmpty())
		{
			while (lineTool2 != null && lineTool2.LineParam.Length.EqualsInPrecision4(0.0))
			{
				list.Remove(lineTool2);
				lineTool2 = list.LastOrDefault();
			}
			if (lineTool2 != null && !list.IsNullOrEmpty())
			{
				bool flag = smethod_52(lineTool, list_0, list_2, bool_0: true);
				bool flag2 = smethod_52(lineTool2, list_0, list_2, bool_0: false);
				if (flag && flag2)
				{
					return remnantTool_0;
				}
				if (flag && !flag2)
				{
					if (smethod_51(lineTool2, list_1, bool_0: false))
					{
						return remnantTool_0;
					}
					LineTool lineTool3 = smethod_55(lineTool2, list_0, double_1, bool_0: false);
					if (lineTool3 == null)
					{
						lineTool3 = smethod_54(lineTool2, list_1, double_1, bool_0: false);
						if (lineTool3 == null)
						{
							return null;
						}
					}
					list.Remove(lineTool2);
					list.Add(lineTool3);
				}
				else if (!flag && flag2)
				{
					if (smethod_51(lineTool, list_1, bool_0: true))
					{
						return remnantTool_0;
					}
					LineTool lineTool4 = smethod_55(lineTool, list_0, double_1, bool_0: true);
					if (lineTool4 == null)
					{
						lineTool4 = smethod_54(lineTool, list_1, double_1, bool_0: true);
						if (lineTool4 == null)
						{
							return null;
						}
					}
					list.Remove(lineTool);
					list.Insert(0, lineTool4);
				}
				else
				{
					bool flag3 = smethod_51(lineTool, list_1, bool_0: true);
					bool flag4 = smethod_51(lineTool2, list_1, bool_0: false);
					if (flag3 && flag4)
					{
						return remnantTool_0;
					}
					if (flag3 && !flag4)
					{
						LineTool lineTool5 = smethod_55(lineTool2, list_0, double_1, bool_0: false);
						if (lineTool5 == null)
						{
							lineTool5 = smethod_54(lineTool2, list_1, double_1, bool_0: false);
							if (lineTool5 == null)
							{
								return null;
							}
						}
						list.Remove(lineTool2);
						list.Add(lineTool5);
					}
					else if (!flag3 && flag4)
					{
						LineTool lineTool6 = smethod_55(lineTool, list_0, double_1, bool_0: true);
						if (lineTool6 == null)
						{
							lineTool6 = smethod_54(lineTool, list_1, double_1, bool_0: true);
							if (lineTool6 == null)
							{
								return null;
							}
						}
						list.Remove(lineTool);
						list.Insert(0, lineTool6);
					}
					else
					{
						LineTool lineTool7 = smethod_55(lineTool, list_0, double_1, bool_0: true);
						if (lineTool7 == null)
						{
							lineTool7 = smethod_54(lineTool, list_1, double_1, bool_0: true);
							if (lineTool7 == null)
							{
								return null;
							}
						}
						LineTool lineTool8 = smethod_55(lineTool2, list_0, double_1, bool_0: false);
						if (lineTool8 == null)
						{
							lineTool8 = smethod_54(lineTool2, list_1, double_1, bool_0: false);
							if (lineTool8 == null)
							{
								return null;
							}
						}
						list.Remove(lineTool);
						list.Insert(0, lineTool7);
						list.Remove(lineTool2);
						list.Add(lineTool8);
					}
				}
				return smethod_49(list);
			}
			return null;
		}
		return null;
	}

	private static bool smethod_51(LineTool lineTool_0, List<RemnantTool> list_0, bool bool_0)
	{
		if (list_0 == null)
		{
			return false;
		}
		foreach (RemnantTool item in list_0)
		{
			if (item != null)
			{
				List<LineTool> list = smethod_59(item);
				if (!list.IsNullOrEmpty() && smethod_53(lineTool_0, list.Cast<IDrawObject>().ToList(), bool_0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool smethod_52(LineTool lineTool_0, List<IDrawObject> list_0, List<List<IDrawObject>> list_1, bool bool_0)
	{
		bool result;
		if (result = smethod_53(lineTool_0, list_0, bool_0))
		{
			return result;
		}
		if (list_1.IsNullOrEmpty())
		{
			return result;
		}
		int num = 0;
		while (true)
		{
			if (num < list_1.Count)
			{
				List<IDrawObject> list = list_1[num];
				if (!list.IsNullOrEmpty() && (result = smethod_53(lineTool_0, list, bool_0)))
				{
					break;
				}
				num++;
				continue;
			}
			return result;
		}
		return result;
	}

	private static bool smethod_53(LineTool lineTool_0, List<IDrawObject> list_0, bool bool_0)
	{
		if (lineTool_0 != null && list_0 != null)
		{
			UnitPoint empty = UnitPoint.Empty;
			empty = ((!bool_0) ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint);
			foreach (IDrawObject item in list_0)
			{
				if (item != null && item.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool = item as LineTool;
					if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, empty, 0.0))
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private static LineTool smethod_54(LineTool lineTool_0, List<RemnantTool> list_0, double double_1, bool bool_0)
	{
		if (list_0 == null)
		{
			return null;
		}
		foreach (RemnantTool item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			List<LineTool> list = smethod_59(item);
			if (!list.IsNullOrEmpty())
			{
				LineTool lineTool = smethod_55(lineTool_0, list.Cast<IDrawObject>().ToList(), double_1, bool_0);
				if (lineTool != null)
				{
					return lineTool;
				}
			}
		}
		return null;
	}

	private static LineTool smethod_55(LineTool lineTool_0, List<IDrawObject> list_0, double double_1, bool bool_0)
	{
		LineTool lineTool_1 = lineTool_0.Clone() as LineTool;
		if (bool_0)
		{
			lineTool_1.ShapeParam.ChangeParameterOrder();
		}
		List<UnitPoint> list = new List<UnitPoint>();
		foreach (IDrawObject item2 in list_0)
		{
			if (item2 == null || item2.ObjectType != CommonEnums.eShape.Line)
			{
				continue;
			}
			LineTool lineTool_2 = item2 as LineTool;
			UnitPoint item = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_2, bool_0: false, bool_1: false);
			if (item.IsEmpty)
			{
				item = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_2, bool_0: true, bool_1: false);
				if (item.IsEmpty)
				{
					continue;
				}
			}
			list.Add(item);
		}
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		Dictionary<UnitPoint, double> dictionary_0 = new Dictionary<UnitPoint, double>();
		list = list.Distinct().ToList();
		list.ForEach((UnitPoint unitPoint_0) =>
		{
			dictionary_0.Add(unitPoint_0, PointHelper.Distance(lineTool_1.LineParam.EndPoint, unitPoint_0));
		});
		UnitPoint key = dictionary_0.OrderBy((KeyValuePair<UnitPoint, double> keyValuePair_0) => keyValuePair_0.Value).FirstOrDefault().Key;
		if (key == UnitPoint.Empty)
		{
			return null;
		}
		if (!PointHelper.Distance(lineTool_1.LineParam.EndPoint, key, bool_0: true).LessOrEqualsInPrecision4(double_1))
		{
			return null;
		}
		lineTool_1.LineParam.EndPoint = key;
		if (bool_0)
		{
			lineTool_1.ShapeParam.ChangeParameterOrder();
		}
		return lineTool_1;
	}

	private static void smethod_56(List<RemnantTool> list_0, List<IDrawObject> list_1)
	{
		List<RemnantTool> list = list_0.Where((RemnantTool remnantTool_0) => remnantTool_0.IsValidRemnant).ToList();
		List<RemnantTool> list2 = list_0.Where((RemnantTool remnantTool_0) => !remnantTool_0.IsValidRemnant).ToList();
		bool flag = false;
		if (list.IsNullOrEmpty() || list2.IsNullOrEmpty())
		{
			return;
		}
		foreach (RemnantTool item in list)
		{
			bool isValidRemnant = item.IsValidRemnant;
			bool flag2 = smethod_57(item, list2, list_1);
			if (isValidRemnant && !flag2)
			{
				flag = true;
				item.IsValidRemnant = false;
				break;
			}
		}
		if (flag)
		{
			flag = false;
			smethod_56(list_0, list_1);
		}
	}

	private static bool smethod_57(RemnantTool remnantTool_0, List<RemnantTool> list_0, List<IDrawObject> list_1)
	{
		if (remnantTool_0 == null)
		{
			return false;
		}
		List<LineTool> list = smethod_59(remnantTool_0);
		if (list.IsNullOrEmpty())
		{
			return false;
		}
		LineTool lineTool = list.First();
		LineTool lineTool2 = list.Last();
		bool flag = smethod_53(lineTool, list_1, bool_0: true);
		bool flag2 = smethod_53(lineTool2, list_1, bool_0: false);
		if (flag && flag2)
		{
			return true;
		}
		if (flag && !flag2)
		{
			List<RemnantTool> list2 = smethod_58(lineTool2.LineParam.EndPoint, list_0);
			if (list2.IsNullOrEmpty())
			{
				return false;
			}
			if (list2.Any((RemnantTool remnantTool) => remnantTool.IsValidRemnant))
			{
				return true;
			}
			return false;
		}
		if (!flag && flag2)
		{
			List<RemnantTool> list3 = smethod_58(lineTool.LineParam.StartPoint, list_0);
			if (list3.IsNullOrEmpty())
			{
				return false;
			}
			if (list3.Any((RemnantTool remnantTool) => remnantTool.IsValidRemnant))
			{
				return true;
			}
			return false;
		}
		List<RemnantTool> list4 = smethod_58(lineTool.LineParam.StartPoint, list_0);
		if (list4.IsNullOrEmpty())
		{
			return false;
		}
		if (!list4.Any((RemnantTool remnantTool) => remnantTool.IsValidRemnant))
		{
			return false;
		}
		list4 = smethod_58(lineTool2.LineParam.EndPoint, list_0);
		if (list4.IsNullOrEmpty())
		{
			return false;
		}
		if (!list4.Any((RemnantTool remnantTool) => remnantTool.IsValidRemnant))
		{
			return false;
		}
		return true;
	}

	private static List<RemnantTool> smethod_58(UnitPoint unitPoint_0, List<RemnantTool> list_0)
	{
		if (list_0 == null)
		{
			return null;
		}
		List<RemnantTool> list = new List<RemnantTool>();
		foreach (RemnantTool item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			List<LineTool> list2 = smethod_59(item);
			if (list2.IsNullOrEmpty())
			{
				continue;
			}
			foreach (LineTool item2 in list2)
			{
				if (LineHelper.IsFloatingPointInLine(item2.LineParam, unitPoint_0, 0.0))
				{
					list.Add(item);
					break;
				}
			}
		}
		return list;
	}

	private static List<LineTool> smethod_59(RemnantTool remnantTool_0)
	{
		if (remnantTool_0 == null)
		{
			return null;
		}
		if (!(remnantTool_0.RemnantParam.Remnant.Clone() is PolyLineTool polyLineTool_))
		{
			return null;
		}
		return PolylineHelper.DividePolyLineToLines(polyLineTool_);
	}

	internal static CAMShapeTool smethod_60(Geometry geometry_0)
	{
		List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapeUsingGeometry(geometry_0);
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		list = smethod_62(list);
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list, null, null);
		if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			return cAMShapeTool;
		}
		return null;
	}

	internal static CloseShapeTool smethod_61(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, List<CloseShapeTool> list_0)
	{
		List<UnitPoint> boundingBoxPoints = RectangleHelper.GetBoundingBoxPoints(rectangleF_0);
		int num = 0;
		CloseShapeTool closeShapeTool;
		while (true)
		{
			if (num < list_0.Count)
			{
				closeShapeTool = list_0[num];
				List<UnitPoint> boundingBoxPoints2 = RectangleHelper.GetBoundingBoxPoints(closeShapeTool.BoundingBox);
				int num2 = 0;
				for (int i = 0; i < boundingBoxPoints2.Count; i++)
				{
					UnitPoint unitPoint_0 = boundingBoxPoints2[i];
					if (boundingBoxPoints.Any((UnitPoint unitPoint_1) => unitPoint_1.EqualsInPrecision(unitPoint_0, CommonConstants.MeetTolerance)))
					{
						num2++;
					}
				}
				if (num2 >= 2)
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return closeShapeTool;
	}

	private static List<CloseShapeTool> smethod_62(List<CloseShapeTool> list_0)
	{
		double double_ = 0.1;
		for (int i = 0; i < list_0.Count; i++)
		{
			CloseShapeTool closeShapeTool = list_0[i];
			if (closeShapeTool == null || closeShapeTool.BoundingBox.Height.LessOrEqualsInPrecision(double_, 1.0) || closeShapeTool.BoundingBox.Width.LessOrEqualsInPrecision(double_, 1.0))
			{
				list_0.RemoveAt(i);
				i--;
			}
		}
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		return list_0;
	}

	[CompilerGenerated]
	private static bool smethod_63(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		return !rectangleF_0.IsZero;
	}

	[CompilerGenerated]
	private static double smethod_64(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		return rectangleF_0.Top;
	}

	[CompilerGenerated]
	private static double smethod_65(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		return rectangleF_0.Right;
	}

	[CompilerGenerated]
	private static double smethod_66(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		return rectangleF_0.Top;
	}

	[CompilerGenerated]
	private static double smethod_67(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		return rectangleF_0.Right;
	}

	[CompilerGenerated]
	private static double smethod_68(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		return rectangleF_0.Right;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_69(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static bool smethod_70(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0 != null;
	}

	[CompilerGenerated]
	private static double smethod_71(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Height;
	}

	[CompilerGenerated]
	private static double smethod_72(UnitPoint unitPoint_0)
	{
		return unitPoint_0.X;
	}

	[CompilerGenerated]
	private static RemnantTool smethod_73(RemnantTool remnantTool_0)
	{
		return remnantTool_0.Clone() as RemnantTool;
	}

	[CompilerGenerated]
	private static void smethod_74(RemnantTool remnantTool_0)
	{
		remnantTool_0.IsValidRemnant = false;
	}

	[CompilerGenerated]
	private static void smethod_75(RemnantTool remnantTool_0)
	{
		remnantTool_0.IsValidRemnant = false;
	}

	[CompilerGenerated]
	private static bool smethod_76(LineTool lineTool_0)
	{
		return lineTool_0.LineParam.Length.EqualsInPrecision4(0.0);
	}

	[CompilerGenerated]
	private static bool smethod_77(List<LineTool> list_0)
	{
		return list_0.Count == 0;
	}

	[CompilerGenerated]
	private static bool smethod_78(List<LineTool> list_0)
	{
		return list_0.Count == 0;
	}

	[CompilerGenerated]
	private static bool smethod_79(List<LineTool> list_0)
	{
		return list_0.Count == 0;
	}

	[CompilerGenerated]
	private static double smethod_80(KeyValuePair<UnitPoint, double> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static UnitPoint smethod_81(KeyValuePair<UnitPoint, double> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static double smethod_82(KeyValuePair<UnitPoint, double> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static UnitPoint smethod_83(KeyValuePair<UnitPoint, double> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static double smethod_84(KeyValuePair<UnitPoint, double> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static bool smethod_85(RemnantTool remnantTool_0)
	{
		return remnantTool_0.IsValidRemnant;
	}

	[CompilerGenerated]
	private static bool smethod_86(RemnantTool remnantTool_0)
	{
		return !remnantTool_0.IsValidRemnant;
	}

	[CompilerGenerated]
	private static bool smethod_87(RemnantTool remnantTool_0)
	{
		return remnantTool_0.IsValidRemnant;
	}

	[CompilerGenerated]
	private static bool smethod_88(RemnantTool remnantTool_0)
	{
		return remnantTool_0.IsValidRemnant;
	}

	[CompilerGenerated]
	private static bool smethod_89(RemnantTool remnantTool_0)
	{
		return remnantTool_0.IsValidRemnant;
	}

	[CompilerGenerated]
	private static bool smethod_90(RemnantTool remnantTool_0)
	{
		return remnantTool_0.IsValidRemnant;
	}
}
