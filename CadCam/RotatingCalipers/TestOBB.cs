using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Media.Imaging;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.RotatingCalipers;

public class TestOBB
{
	private WPFCadCanvasDirect2D wpfcadCanvasDirect2D_0;

	private string string_0;

	public TestOBB(WPFCadCanvasDirect2D wpfcadCanvasDirect2D_1, string string_1)
	{
		wpfcadCanvasDirect2D_0 = wpfcadCanvasDirect2D_1;
		string_0 = string_1;
	}

	public void Rotate()
	{
		List<IDrawObject> list_ = wpfcadCanvasDirect2D_0.CurrentCanvas.DataModel.DrawingObjects.ToList();
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_);
		UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(boundingRectangle);
		double double_ = 0.0;
		method_0(list_, double_, unitPoint_);
	}

	private void method_0(List<IDrawObject> list_0, double double_0, UnitPoint unitPoint_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			drawObject.RotateShape(double_0, unitPoint_0);
			drawObject.IsRotateObject = true;
		}
	}

	public void SaveImage()
	{
		List<IDrawObject> list_ = wpfcadCanvasDirect2D_0.CurrentCanvas.DataModel.DrawingObjects.ToList();
		wpfcadCanvasDirect2D_0.FitToWindow(list_);
		int width = wpfcadCanvasDirect2D_0.CanvasD2D.ClientSize.Width;
		int height = wpfcadCanvasDirect2D_0.CanvasD2D.ClientSize.Height;
		using var bitmap = CanvasObjectDrawing.RenderPreview(list_, width, height);
		string path = string.Concat(default(Guid), ".png");
		string string_ = Path.Combine(string_0, path);
		method_1(bitmap, string_);
	}

	public void SaveImage(WPFCadCanvasDirect2D wpfcadCanvasDirect2D_1, List<IDrawObject> list_0, string string_1)
	{
		wpfcadCanvasDirect2D_1.FitToWindow(list_0);
		int int_ = wpfcadCanvasDirect2D_0.CanvasD2D.ClientSize.Width + 200;
		int int_2 = wpfcadCanvasDirect2D_0.CanvasD2D.ClientSize.Height + 200;
		using var bitmap = CanvasObjectDrawing.RenderPreview(list_0, int_, int_2, operationColors: true);
		string_1 += ".png";
		string string_2 = Path.Combine(string_0, string_1);
		method_1(bitmap, string_2);
	}

	private void method_1(Bitmap bitmap, string string_1)
	{
		if (bitmap == null)
			return;
		using FileStream stream = new FileStream(string_1, FileMode.Create);
		bitmap.Save(stream, PngBitmapEncoderOptions.Default);
	}
}
