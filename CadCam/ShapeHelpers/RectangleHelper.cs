using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers;

public partial class RectangleHelper
{
	[CompilerGenerated]
	private static Func<CAMShapeTool, RectangleLight> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, RectangleLight> func_1;

	[CompilerGenerated]
	private static Func<CloseShapeTool, RectangleLight> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_5;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_6;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_7;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_8;

	public static RectangleLight GetBoundingRectangleLight(List<IDrawObject> list_0)
	{
		if (list_0.Count == 0)
		{
			return RectangleLight.Zero;
		}
		IDrawObject drawObject = list_0[0];
		UnitPoint unitPoint = drawObject.Minimum();
		UnitPoint unitPoint2 = drawObject.Maximum();
		double xWhole = unitPoint.XWhole;
		double yWhole = unitPoint.YWhole;
		double xWhole2 = unitPoint2.XWhole;
		double yWhole2 = unitPoint2.YWhole;
		for (int i = 1; i < list_0.Count; i++)
		{
			drawObject = list_0[i];
			UnitPoint unitPoint3 = drawObject.Minimum();
			UnitPoint unitPoint4 = drawObject.Maximum();
			if (unitPoint3.XWhole < xWhole)
			{
				xWhole = unitPoint3.XWhole;
			}
			if (unitPoint3.YWhole < yWhole)
			{
				yWhole = unitPoint3.YWhole;
			}
			if (unitPoint4.XWhole > xWhole2)
			{
				xWhole2 = unitPoint4.XWhole;
			}
			if (unitPoint4.YWhole > yWhole2)
			{
				yWhole2 = unitPoint4.YWhole;
			}
		}
		return RectangleLight.FromLTRB(xWhole, yWhole, xWhole2, yWhole2);
	}

	public static RectangleLight GetBoundingRectangleLight(CAMShapeTool camshapeTool_0)
	{
		return GetBoundingRectangleLight(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
	}

	public static RectangleLight GetBoundingRectangleLight(CloseShapeTool closeShapeTool_0)
	{
		return GetBoundingRectangleLight(closeShapeTool_0.CloseShapeParam.DrawingObjects);
	}

	public static RectangleLight GetBoundingRectangleLight(List<CAMShapeTool> list_0)
	{
		List<RectangleLight> list_1 = list_0.Select((CAMShapeTool camshapeTool_0) => GetBoundingRectangleLight(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)).ToList();
		return RectangleLight.UnionAll(list_1);
	}

	public static RectangleLight GetBoundingRectangleLightCached(List<CAMShapeTool> list_0)
	{
		List<RectangleLight> list_1 = list_0.Select((CAMShapeTool camshapeTool_0) => RectangleLight.New(camshapeTool_0.CurrentLocation)).ToList();
		return RectangleLight.UnionAll(list_1);
	}

	public static RectangleLight GetBoundingRectangleLightCached(List<CloseShapeTool> list_0)
	{
		List<RectangleLight> list_1 = list_0.Select((CloseShapeTool closeShapeTool_0) => RectangleLight.New(closeShapeTool_0.CurrentLocation)).ToList();
		return RectangleLight.UnionAll(list_1);
	}

	public static RectangleF GetBoundingRectangle(List<IDrawObject> list_0)
	{
		RectangleF rectangleF;
		if (list_0.Count > 0)
		{
			List<IDrawObject> list = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
			if (list.Count == 0)
			{
				list = list_0;
			}
			rectangleF = list[0].GetBoundingRect();
			for (int num = 1; num < list.Count; num++)
			{
				rectangleF = RectangleF.Union(rectangleF, list[num].GetBoundingRect());
			}
		}
		else
		{
			rectangleF = default;
		}
		return rectangleF;
	}

	public static RectangleF GetFullBoundingRectangle(List<IDrawObject> list_0)
	{
		RectangleF rectangleF;
		if (list_0.Count > 0)
		{
			List<IDrawObject> list = list_0.ToList();
			rectangleF = list[0].GetBoundingRect();
			for (int i = 1; i < list.Count; i++)
			{
				rectangleF = RectangleF.Union(rectangleF, list[i].GetBoundingRect());
			}
		}
		else
		{
			rectangleF = default;
		}
		return rectangleF;
	}

	public static RectangleF GetBoundingRectangle(CAMShapeTool camshapeTool_0)
	{
		return GetBoundingRectangle(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
	}

	public static RectangleF GetBoundingRectangle(CloseShapeTool closeShapeTool_0)
	{
		return GetBoundingRectangle(closeShapeTool_0.CloseShapeParam.DrawingObjects);
	}

	public static RectangleF GetBoundingRectangle(List<CAMShapeTool> list_0)
	{
		RectangleF rectangleF;
		if (list_0.Count > 0)
		{
			rectangleF = list_0[0].BoundingBox;
			for (int i = 1; i < list_0.Count; i++)
			{
				rectangleF = RectangleF.Union(rectangleF, list_0[i].BoundingBox);
			}
		}
		else
		{
			rectangleF = default;
		}
		return rectangleF;
	}

	public static RectangleF GetBoundingRectangleCached(List<CAMShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			RectangleF rectangleF = list_0[0].BoundingBox;
			for (int i = 1; i < list_0.Count; i++)
			{
				rectangleF = RectangleF.Union(rectangleF, list_0[i].BoundingBox);
			}
			return rectangleF;
		}
		return default;
	}

	public static UnitPoint RectangleCenterPoint(RectangleLight rectangleLight_0)
	{
		return new UnitPoint(rectangleLight_0.Left + rectangleLight_0.Width / 2.0, rectangleLight_0.Top + rectangleLight_0.Height / 2.0);
	}

	public static RectangleF GetBoundingRectangleCached(List<IDrawObject> list_0)
	{
		RectangleF rectangleF;
		if (list_0.Count > 0)
		{
			List<IDrawObject> list = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
			if (list.Count == 0)
			{
				list = list_0;
			}
			if (list[0] is CAMShapeTool)
			{
				rectangleF = (list[0] as CAMShapeTool).BoundingBox;
			}
			else
			{
				rectangleF = ((!(list[0] is CloseShapeTool)) ? list[0].GetBoundingRect() : (list[0] as CloseShapeTool).BoundingBox);
			}
			for (int num = 1; num < list.Count; num++)
			{
				if (!(list[num] is CloseShapeTool))
				{
					rectangleF = ((!(list[num] is CAMShapeTool)) ? RectangleF.Union(rectangleF, list[num].GetBoundingRect()) : RectangleF.Union(rectangleF, (list[num] as CAMShapeTool).BoundingBox));
				}
				else
				{
					rectangleF = RectangleF.Union(rectangleF, (list[num] as CloseShapeTool).BoundingBox);
				}
			}
		}
		else
		{
			rectangleF = default;
		}
		return rectangleF;
	}

	public static RectangleLight GetBoundingRectangleLight(List<UnitPoint> list_0)
	{
		if (list_0.Count == 0)
		{
			return RectangleLight.Zero;
		}
		UnitPoint unitPoint = new UnitPoint(list_0.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), list_0.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
		UnitPoint unitPoint2 = new UnitPoint(list_0.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), list_0.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
		double xWhole = unitPoint.XWhole;
		double yWhole = unitPoint.YWhole;
		double xWhole2 = unitPoint2.XWhole;
		double yWhole2 = unitPoint2.YWhole;
		return RectangleLight.FromLTRB(xWhole, yWhole, xWhole2, yWhole2);
	}

	public static bool IntersectsWithHavingZeroHeightOrWidth(RectangleF rectangleF_0, RectangleF rectangleF_1)
	{
		bool flag = ((!(rectangleF_0.Width > 0.0)) ? (rectangleF_1.X.EqualsInPrecision4(rectangleF_0.X) || rectangleF_1.Right.EqualsInPrecision4(rectangleF_0.X)) : (smethod_0(rectangleF_1.X, rectangleF_0.X + rectangleF_0.Width) && rectangleF_1.Right.GreaterThanInP4(rectangleF_0.X)));
		bool flag2 = ((!(rectangleF_1.Width > 0.0)) ? (rectangleF_0.X.EqualsInPrecision4(rectangleF_1.X) || rectangleF_0.Right.EqualsInPrecision4(rectangleF_1.X)) : (smethod_0(rectangleF_0.X, rectangleF_1.X + rectangleF_1.Width) && rectangleF_0.Right.GreaterThanInP4(rectangleF_1.X)));
		bool flag3 = ((!(rectangleF_0.Height > 0.0)) ? (rectangleF_1.Y.EqualsInPrecision4(rectangleF_0.Y) || rectangleF_1.Bottom.EqualsInPrecision4(rectangleF_0.Y)) : (smethod_0(rectangleF_1.Y, rectangleF_0.Y + rectangleF_0.Height) && rectangleF_1.Bottom.GreaterThanInP4(rectangleF_0.Y)));
		bool result = ((rectangleF_1.Height > 0.0) ? smethod_0(rectangleF_0.Y, rectangleF_1.Y + rectangleF_1.Height) : (rectangleF_0.Y.EqualsInPrecision4(rectangleF_1.Y) || rectangleF_0.Bottom.EqualsInPrecision4(rectangleF_1.Y)));
		if (flag && flag2 && flag3)
		{
			return result;
		}
		return false;
	}

	public static bool IsIntersects(RectangleF rectangleF_0, RectangleF rectangleF_1)
	{
		bool result = false;
		bool flag = false;
		bool flag2 = false;
		if (!(flag = rectangleF_0.Left.LessOrEqualsInPrecision4(rectangleF_1.Left) && rectangleF_0.Right.GreaterOrEqualsInPrecision4(rectangleF_1.Left)))
		{
			flag = rectangleF_0.Left.LessOrEqualsInPrecision4(rectangleF_1.Right) && rectangleF_0.Right.GreaterOrEqualsInPrecision4(rectangleF_1.Right);
		}
		if (!(flag2 = rectangleF_0.Top.LessOrEqualsInPrecision4(rectangleF_1.Top) && rectangleF_0.Bottom.GreaterOrEqualsInPrecision4(rectangleF_1.Top)))
		{
			flag2 = rectangleF_0.Top.LessOrEqualsInPrecision4(rectangleF_1.Bottom) && rectangleF_0.Bottom.GreaterOrEqualsInPrecision4(rectangleF_1.Bottom);
		}
		if (flag && flag2)
		{
			result = true;
		}
		return result;
	}

	private static bool smethod_0(double double_0, double double_1)
	{
		double num = 0.0001;
		double num2 = Math.Floor(double_0 / num);
		double num3 = Math.Floor(double_1 / num);
		return num2 - num3 < -1.0;
	}

	public static bool IsPointInsideRectangle(RectangleTool rectangleTool_0, UnitPoint unitPoint_0)
	{
		return IsPointInsideRectangle(rectangleTool_0.GetBoundingRect(), unitPoint_0);
	}

	public static bool IsPointInsideRectangleQuick(RectangleTool rectangleTool_0, UnitPoint unitPoint_0)
	{
		RectangleParameter rectangleParam = rectangleTool_0.RectangleParam;
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(rectangleParam.StartPoint);
		list.Add(rectangleParam.SecondPoint);
		list.Add(rectangleParam.EndPoint);
		list.Add(rectangleParam.FirstPoint);
		List<UnitPoint> list_ = list;
		return ShapeHelper.IsPointInsidePolygon(unitPoint_0, list_);
	}

	public static bool IsPointInsideRectangle(RectangleF rectangleF_0, UnitPoint unitPoint_0)
	{
		if (unitPoint_0.X >= rectangleF_0.Left && unitPoint_0.X <= rectangleF_0.Right && unitPoint_0.Y >= rectangleF_0.Top && unitPoint_0.Y <= rectangleF_0.Bottom)
		{
			return true;
		}
		return false;
	}

	public static bool IsPointInsideRectangle(RectangleF rectangleF_0, UnitPoint unitPoint_0, double double_0)
	{
		if (unitPoint_0.X.GreaterOrEqualsInPrecision(rectangleF_0.Left, double_0) && unitPoint_0.X.LessOrEqualsInPrecision(rectangleF_0.Right, double_0) && unitPoint_0.Y.GreaterOrEqualsInPrecision(rectangleF_0.Top, double_0) && unitPoint_0.Y.LessOrEqualsInPrecision(rectangleF_0.Bottom, double_0))
		{
			return true;
		}
		return false;
	}

	public static bool IsPointOnOrInsideRectangle(RectangleF rectangleF_0, UnitPoint unitPoint_0, double double_0)
	{
		if (IsPointInsideRectangle(rectangleF_0, unitPoint_0, double_0))
		{
			return true;
		}
		return false;
	}

	public static List<UnitPoint> GetBoundingBoxPoints(RectangleF rectangleF_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(new UnitPoint(rectangleF_0.Left, rectangleF_0.Top));
		list.Add(new UnitPoint(rectangleF_0.Left, rectangleF_0.Bottom));
		list.Add(new UnitPoint(rectangleF_0.Right, rectangleF_0.Top));
		list.Add(new UnitPoint(rectangleF_0.Right, rectangleF_0.Bottom));
		return list;
	}

	public static RectangleF GetRectangleF(Rect rect_0)
	{
		return new RectangleF(rect_0.X, Math.Abs(rect_0.Y), rect_0.Width, rect_0.Height);
	}

	public static RectangleF Rotate(double double_0, UnitPoint unitPoint_0, RectangleF rectangleF_0)
	{
		List<UnitPoint> rectanglePoints = GetRectanglePoints(rectangleF_0);
		UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(rectanglePoints[0], unitPoint_0, double_0);
		UnitPoint rotatedPoint2 = PointHelper.GetRotatedPoint(rectanglePoints[1], unitPoint_0, double_0);
		PointHelper.GetRotatedPoint(rectanglePoints[2], unitPoint_0, double_0);
		UnitPoint rotatedPoint3 = PointHelper.GetRotatedPoint(rectanglePoints[3], unitPoint_0, double_0);
		return new RectangleF(rotatedPoint.X, rotatedPoint.Y, rotatedPoint2.X - rotatedPoint.X, rotatedPoint3.Y - rotatedPoint.Y);
	}

	public static List<UnitPoint> GetRectanglePoints(RectangleF rectangleF_0)
	{
		UnitPoint item = new UnitPoint(rectangleF_0.X, rectangleF_0.Y);
		UnitPoint item2 = new UnitPoint(rectangleF_0.X, rectangleF_0.Y + rectangleF_0.Height);
		UnitPoint item3 = new UnitPoint(rectangleF_0.X + rectangleF_0.Width, rectangleF_0.Y + rectangleF_0.Height);
		UnitPoint item4 = new UnitPoint(rectangleF_0.X + rectangleF_0.Width, rectangleF_0.Y);
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(item);
		list.Add(item2);
		list.Add(item3);
		list.Add(item4);
		return list;
	}

	public static RectangleTool GetRectangleTool(RectangleF rectangleF_0)
	{
		return RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF_0.Location), rectangleF_0.Width, rectangleF_0.Height));
	}

	public static RectangleF GetBoundingRectangleIncludingBevel(List<CAMShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			RectangleF rectangleF = RectangleF.Empty;
			{
				foreach (CAMShapeTool item in list_0)
				{
					RectangleF boundingRectangleIncludingBevel = GetBoundingRectangleIncludingBevel(item);
					rectangleF = ((!(rectangleF == RectangleF.Empty)) ? RectangleF.Union(rectangleF, boundingRectangleIncludingBevel) : boundingRectangleIncludingBevel);
				}
				return rectangleF;
			}
		}
		return default;
	}

	public static RectangleF GetBoundingRectangleIncludingBevel(CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0 == null)
		{
			return default;
		}
		RectangleF rectangleF = camshapeTool_0.BoundingBox;
		if (BevelShapeHelper.HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
		{
			rectangleF = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.BoundingBox;
			if (BevelShapeHelper.IsBevelAppliedOnEdges(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
			{
				rectangleF = RectangleF.Union(rectangleF, camshapeTool_0.BoundingBox);
			}
		}
		return rectangleF;
	}

	public static RectangleLight GetBoundingRectangleLightIncludingBevel(CAMShapeTool camshapeTool_0)
	{
		if (BevelShapeHelper.HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
		{
			RectangleLight rectangleLight = GetBoundingRectangleLight(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.CloseShapeParam.DrawingObjects);
			if (BevelShapeHelper.IsBevelAppliedOnEdges(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
			{
				RectangleLight boundingRectangleLight = GetBoundingRectangleLight(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
				rectangleLight = RectangleLight.Union(rectangleLight, boundingRectangleLight);
			}
			return rectangleLight;
		}
		return GetBoundingRectangleLight(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
	}

	public static RectangleLight GetBoundingRectangleLightCachedIncludingBevel(List<CAMShapeTool> list_0)
	{
		List<RectangleLight> list = new List<RectangleLight>();
		foreach (CAMShapeTool item in list_0)
		{
			RectangleLight rectangleLight = RectangleLight.New(item.CurrentLocation);
			if (BevelShapeHelper.HasBevelCloseShape(item.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
			{
				rectangleLight = RectangleLight.New(item.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.CurrentLocation);
				if (BevelShapeHelper.IsBevelAppliedOnEdges(item.CAMShapeParam.ClosedShapeOuterLayer))
				{
					rectangleLight = RectangleLight.Union(rectangleLight, RectangleLight.New(item.CurrentLocation));
				}
			}
			list.Add(rectangleLight);
		}
		return RectangleLight.UnionAll(list);
	}

	public static RectangleLight GetBoundingRectangleLightCachedIncludingBevel(List<CloseShapeTool> list_0)
	{
		List<RectangleLight> list = new List<RectangleLight>();
		foreach (CloseShapeTool item in list_0)
		{
			RectangleLight rectangleLight = RectangleLight.New(item.CurrentLocation);
			if (BevelShapeHelper.HasBevelCloseShape(item, BevelCuttingType.Bottom))
			{
				rectangleLight = RectangleLight.New(item.BottomBevelCloseShape.CurrentLocation);
				if (BevelShapeHelper.IsBevelAppliedOnEdges(item))
				{
					rectangleLight = RectangleLight.Union(rectangleLight, RectangleLight.New(item.CurrentLocation));
				}
			}
			list.Add(rectangleLight);
		}
		return RectangleLight.UnionAll(list);
	}

	public static RectangleLight GetBoundingRectangleLightIncludingBevel(List<CAMShapeTool> list_0)
	{
		List<RectangleLight> list = new List<RectangleLight>();
		foreach (CAMShapeTool item in list_0)
		{
			RectangleLight rectangleLight = GetBoundingRectangleLight(item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
			if (BevelShapeHelper.HasBevelCloseShape(item.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
			{
				rectangleLight = GetBoundingRectangleLight(item.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.CloseShapeParam.DrawingObjects);
				if (BevelShapeHelper.IsBevelAppliedOnEdges(item.CAMShapeParam.ClosedShapeOuterLayer))
				{
					rectangleLight = RectangleLight.Union(rectangleLight, GetBoundingRectangleLight(item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects));
				}
			}
			list.Add(rectangleLight);
		}
		return RectangleLight.UnionAll(list);
	}

	[CompilerGenerated]
	private static RectangleLight smethod_2(CAMShapeTool camshapeTool_0)
	{
		return GetBoundingRectangleLight(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
	}

	[CompilerGenerated]
	private static RectangleLight smethod_3(CAMShapeTool camshapeTool_0)
	{
		return RectangleLight.New(camshapeTool_0.CurrentLocation);
	}

	[CompilerGenerated]
	private static RectangleLight smethod_4(CloseShapeTool closeShapeTool_0)
	{
		return RectangleLight.New(closeShapeTool_0.CurrentLocation);
	}

	[CompilerGenerated]
	private static bool smethod_5(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Text)
		{
			return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_6(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Text)
		{
			return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
		}
		return false;
	}

	[CompilerGenerated]
	private static double smethod_7(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_8(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_9(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_10(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}
}
