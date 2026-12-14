using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.RotatingCalipers;

public class CCOMBBManager
{
	private static string string_0;

	private static string string_1;

	public static int FileNameCounter;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_1;

	static CCOMBBManager()
	{
		string_0 = "C:\\CADDATA";
		string_1 = "C:\\CADDATA\\LOGS";
		FileNameCounter = 0;
		if (!Directory.Exists(string_0))
		{
			Directory.CreateDirectory(string_0);
		}
		if (!Directory.Exists(string_1))
		{
			Directory.CreateDirectory(string_1);
		}
	}

	private static void smethod_0(string string_2)
	{
		smethod_1(string_2, FileNameCounter);
	}

	private static void smethod_1(string string_2, int int_0)
	{
		string path = Path.Combine(string_1, int_0.ToString());
		try
		{
			using StreamWriter streamWriter = new StreamWriter(path, append: false);
			streamWriter.Write(string.Format(string_2, int_0));
			streamWriter.Flush();
		}
		catch
		{
		}
	}

	internal static void smethod_2(WPFCadCanvasDirect2D wpfcadCanvasDirect2D_0)
	{
		List<IDrawObject> source = wpfcadCanvasDirect2D_0.CurrentCanvas.DataModel.SelectedObjects.ToList();
		List<IDrawObject> list_ = source.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
		OBBData oBBData = CCOMBBGenerator.CreateOrientedBoundingBox(list_);
		smethod_3(oBBData, list_, wpfcadCanvasDirect2D_0, 0);
		for (int num = 1; num < 360; num++)
		{
			List<IDrawObject> list = source.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
			RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
			foreach (IDrawObject item in list)
			{
				item.RotateShape(num, RectangleHelper.RectangleCenterPoint(boundingRectangle));
			}
			OBBData obbdata_ = CCOMBBGenerator.CreateOrientedBoundingBox(list);
			smethod_3(obbdata_, list, wpfcadCanvasDirect2D_0, num);
		}
		List<IDrawObject> list2 = smethod_4(0, oBBData.OBB);
		if (list2.Count > 0)
		{
			wpfcadCanvasDirect2D_0.CurrentCanvas.DataModel.AddObjects(list2);
			wpfcadCanvasDirect2D_0.CurrentCanvas.DoInvalidate();
		}
	}

	private static void smethod_3(OBBData obbdata_0, List<IDrawObject> list_0, WPFCadCanvasDirect2D wpfcadCanvasDirect2D_0, int int_0)
	{
		List<UnitPoint> oBB = obbdata_0.OBB;
		List<IDrawObject> collection = smethod_4(int_0, oBB);
		list_0.AddRange(collection);
		new TestOBB(wpfcadCanvasDirect2D_0, string_0).SaveImage(wpfcadCanvasDirect2D_0, list_0, int_0.ToString());
	}

	private static List<IDrawObject> smethod_4(int int_0, List<UnitPoint> list_0)
	{
		if (list_0 == null || list_0.Count != 4)
		{
			smethod_1("Failed to get OBB: {0}", int_0);
			if (list_0 == null)
			{
				return new List<IDrawObject>();
			}
		}
		List<IDrawObject> list = new List<IDrawObject>();
		LineTool line = LineTool.GetLine(new LineParameter(list_0[0], list_0[1]));
		line.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
		LineTool line2 = LineTool.GetLine(new LineParameter(list_0[1], list_0[2]));
		line2.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
		LineTool line3 = LineTool.GetLine(new LineParameter(list_0[2], list_0[3]));
		line3.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
		LineTool line4 = LineTool.GetLine(new LineParameter(list_0[3], list_0[0]));
		line4.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
		list.Add(line);
		list.Add(line2);
		list.Add(line3);
		list.Add(line4);
		return list;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_5(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}

	[CompilerGenerated]
	private static IDrawObject smethod_6(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}
}
