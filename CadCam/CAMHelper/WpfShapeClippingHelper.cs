using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SteelsCAM.CadCam.CAMHelper;

public class WpfShapeClippingHelper
{
	[CompilerGenerated]
	private sealed class Class203
	{
		public List<CloseShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		}
	}

	[CompilerGenerated]
	private sealed class Class204
	{
		public List<PathGeometry> list_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.Add(smethod_3(closeShapeTool_0));
		}
	}

	public const float SimplifyTolerance = 1f;

	[CompilerGenerated]
	private static Func<UnitPoint, Point> func_0;

	[Obsolete("Not used anymore")]
	public static void SaveClipboardImageToFile(string string_0, BitmapSource bitmapSource_0)
	{
		using FileStream stream = new FileStream(string_0, FileMode.Create);
		BitmapEncoder bitmapEncoder = new PngBitmapEncoder();
		bitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapSource_0));
		bitmapEncoder.Save(stream);
	}

	public static List<CloseShapeTool> GetExcludedCloseShapes(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
	{
		PathGeometry geometry = smethod_3(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		PathGeometry geometry2 = smethod_3(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer);
		PathGeometry pathGeometry_ = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, null);
		return CloseShapeTool.CreateCloseShapeFromGeometry(pathGeometry_);
	}

	public static List<CloseShapeTool> GetIntersectingCloseShapes(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		PathGeometry geometry = smethod_3(closeShapeTool_0);
		PathGeometry geometry2 = smethod_3(closeShapeTool_1);
		PathGeometry pathGeometry_ = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Intersect, null);
		return CloseShapeTool.CreateCloseShapeFromGeometry(pathGeometry_);
	}

	private static List<CloseShapeTool> smethod_0(List<CAMShapeTool> list_0)
	{
		List<PathGeometry> list = smethod_1(list_0);
		PathGeometry pathGeometry = list.First();
		for (int i = 1; i < list.Count; i++)
		{
			pathGeometry = Geometry.Combine(pathGeometry, list[i], GeometryCombineMode.Union, null);
		}
		return CloseShapeTool.CreateCloseShapeFromGeometry(pathGeometry);
	}

	public static List<CloseShapeTool> GetBoundingCloseShapes(List<CloseShapeTool> list_0)
	{
		List<PathGeometry> list = smethod_2(list_0);
		PathGeometry pathGeometry = list.First();
		for (int i = 1; i < list.Count; i++)
		{
			pathGeometry = Geometry.Combine(pathGeometry, list[i], GeometryCombineMode.Union, null);
		}
		return CloseShapeTool.CreateCloseShapeFromGeometry(pathGeometry);
	}

	public static List<CloseShapeTool> GetBoundingCloseShapes(List<CloseShapeTool> list_0, GeometryCombineMode geometryCombineMode_0)
	{
		List<PathGeometry> list = smethod_2(list_0);
		PathGeometry pathGeometry = list.First();
		for (int i = 1; i < list.Count; i++)
		{
			pathGeometry = Geometry.Combine(pathGeometry, list[i], geometryCombineMode_0, null);
		}
		return CloseShapeTool.CreateCloseShapeFromGeometry(pathGeometry);
	}

	private static List<PathGeometry> smethod_1(List<CAMShapeTool> list_0)
	{
		List<CloseShapeTool> list_1 = new List<CloseShapeTool>();
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_1.Add(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		});
		return smethod_2(list_1);
	}

	private static List<PathGeometry> smethod_2(List<CloseShapeTool> list_0)
	{
		List<PathGeometry> list_1 = new List<PathGeometry>();
		list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			list_1.Add(smethod_3(closeShapeTool_0));
		});
		return list_1;
	}

	private static PathGeometry smethod_3(CloseShapeTool closeShapeTool_0)
	{
		PathGeometry pathGeometry = new PathGeometry();
		UnitPoint[] polylinePoints = closeShapeTool_0.GetPolylinePoints(isAllPoints: true);
		List<Point> list = polylinePoints.Select((UnitPoint unitPoint_0) => new Point(unitPoint_0.Point.X, unitPoint_0.Point.Y)).ToList();
		PathFigure pathFigure = new PathFigure();
		pathFigure.StartPoint = list[0];
		PathFigure pathFigure2 = pathFigure;
		list.RemoveAt(0);
		PolyLineSegment value = new PolyLineSegment(list, isStroked: true);
		pathFigure2.Segments.Add(value);
		pathGeometry.Figures.Add(pathFigure2);
		return pathGeometry;
	}

	[CompilerGenerated]
	private static Point smethod_4(UnitPoint unitPoint_0)
	{
		return new Point(unitPoint_0.Point.X, unitPoint_0.Point.Y);
	}
}
