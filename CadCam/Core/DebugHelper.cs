using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
#if WINDOWS
using System.Windows.Media;
#else
using Avalonia.Media;
#endif

namespace SteelsCAM.CadCam;

public class DebugHelper
{
	[CompilerGenerated]
	private sealed class Class2532
	{
		public List<IDrawObject> list_0;

		public void method_0(List<IDrawObject> list_1)
		{
			list_0.AddRange(list_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class2533
	{
		public List<IDrawObject> list_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
		}
	}

	[CompilerGenerated]
	private sealed class Class2534
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == string_0;
		}
	}

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	public static void WriteToFile(List<IShapeParameter> list_0, string string_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IShapeParameter item12 in list_0)
		{
			if (item12 is LightLineParameter)
			{
				LightLineParameter lightLineParameter = item12 as LightLineParameter;
				IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1), new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2)));
				list.Add(item);
			}
			else if (item12 is LightCurveParameter)
			{
				LightCurveParameter lightCurveParameter = item12 as LightCurveParameter;
				IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, lightCurveParameter.GetCurveParameter());
				list.Add(item2);
			}
			else if (item12 is LineParameter)
			{
				LineParameter shapeParam = item12 as LineParameter;
				IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
				list.Add(item3);
			}
			else if (item12 is CurveParameter)
			{
				CurveParameter shapeParam2 = item12 as CurveParameter;
				IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2);
				list.Add(item4);
			}
			else if (item12 is ArcParameter)
			{
				ArcParameter shapeParam3 = item12 as ArcParameter;
				IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam3);
				list.Add(item5);
			}
			else if (item12 is CircleParameter)
			{
				CircleParameter shapeParam4 = item12 as CircleParameter;
				IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam4);
				list.Add(item6);
			}
			else if (item12 is RectangleParameter)
			{
				RectangleParameter shapeParam5 = item12 as RectangleParameter;
				IDrawObject item7 = ShapeFactory.CreateShape(CommonEnums.eShape.Rectangle, shapeParam5);
				list.Add(item7);
			}
			else if (item12 is PolyLineParameter)
			{
				PolyLineParameter shapeParam6 = item12 as PolyLineParameter;
				IDrawObject item8 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam6);
				list.Add(item8);
			}
			else if (item12 is PolygonParameter)
			{
				PolygonParameter shapeParam7 = item12 as PolygonParameter;
				IDrawObject item9 = ShapeFactory.CreateShape(CommonEnums.eShape.Polygon, shapeParam7);
				list.Add(item9);
			}
			else if (item12 is EllipseParameter)
			{
				EllipseParameter shapeParam8 = item12 as EllipseParameter;
				IDrawObject item10 = ShapeFactory.CreateShape(CommonEnums.eShape.Ellipse, shapeParam8);
				list.Add(item10);
			}
			else if (item12 is TextParameter)
			{
				TextParameter shapeParam9 = item12 as TextParameter;
				IDrawObject item11 = ShapeFactory.CreateShape(CommonEnums.eShape.Text, shapeParam9);
				list.Add(item11);
			}
		}
		CCAImportExport cCAImportExport = new CCAImportExport();
		string fileName = Path.Combine(Directory.CreateDirectory(ApplicationExtensions.MyGalleryDirectory()).FullName, string_0);
		cCAImportExport.Save(list, fileName);
	}

	public static void WriteToFile(string string_0, string string_1, bool bool_0)
	{
		using StreamWriter streamWriter = new StreamWriter(string_1, !bool_0);
		streamWriter.WriteLine(string_0);
		streamWriter.WriteLine(Environment.NewLine);
	}

	public static void ShowObjects(params IDrawObject[] idrawObject_0)
	{
		idrawObject_0.ToListExtended();
	}

	public static void ShowObjects(List<List<IDrawObject>> list_0)
	{
		List<IDrawObject> list_1 = new List<IDrawObject>();
		list_0.ForEach((List<IDrawObject> collection) =>
		{
			list_1.AddRange(collection);
		});
	}

	public static void ShowObjects(List<IDrawObject> list_0, bool bool_0 = true)
	{
		list_0.Where((IDrawObject idrawObject_0) => idrawObject_0 != null).ToList();
	}

	public static void SaveDxf(params IDrawObject[] idrawObject_0)
	{
		List<IDrawObject> list_ = idrawObject_0.ToListExtended();
		SaveDxf(list_);
	}

	public static void SaveDxf(List<IDrawObject> list_0)
	{
		Random random = new Random();
		string text = "C:Users\\adbaxi\\Desktop\\T\\" + random.Next() + ".dxf";
		Class2453.smethod_0(text).Save(list_0, text);
	}

	public static void SaveDxf(params CloseShapeTool[] closeShapeTool_0)
	{
		List<CloseShapeTool> list = closeShapeTool_0.ToListExtended();
		List<IDrawObject> list_0 = new List<IDrawObject>();
		list.ForEach((CloseShapeTool closeShapeTool) =>
		{
			list_0.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
		});
		SaveDxf(list_0);
	}

	public static void SaveDxf(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0, string string_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
		if (list_0 != null)
		{
			list.AddRange(list_0);
		}
		SaveDxf(list);
	}

	public static void CheckObjectExist(List<IDrawObject> list_0, string string_0)
	{
		list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.FamilyId == string_0);
	}

	public static void WriteGeometryAndPoint(Geometry geometry_0, Point point_0)
	{
		Random random = new Random();
		int num = random.Next();
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "GeometryData");
		if (!string.IsNullOrEmpty(text))
		{
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string string_ = Path.Combine(text, num + ".txt");
			string value = $"Geometry: {geometry_0.ToString()}";
			string value2 = $"Point: {point_0.ToString()}";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append(value2);
			WriteToFile(stringBuilder.ToString(), string_, bool_0: true);
		}
	}

	public static TimeSpan UsingStopWatch(Action action_0)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		action_0();
		stopwatch.Stop();
		return stopwatch.Elapsed;
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0 != null;
	}
}
