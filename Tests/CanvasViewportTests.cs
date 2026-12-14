using System.Numerics;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class CanvasViewportTests
{
	[Fact]
	public void SheetRulerKeepsItsExistingZoomThresholds()
	{
		Assert.Equal(5000, SheetRulerDrawing.MajorIntervalAtZoom(0.09));
		Assert.Equal(500, SheetRulerDrawing.MajorIntervalAtZoom(0.1));
		Assert.Equal(100, SheetRulerDrawing.MajorIntervalAtZoom(0.4));
		Assert.Equal(100, SheetRulerDrawing.MajorIntervalAtZoom(1));
		Assert.Equal(50, SheetRulerDrawing.MajorIntervalAtZoom(3));
		Assert.Equal(10, SheetRulerDrawing.MajorIntervalAtZoom(40));
		Assert.Equal(1, SheetRulerDrawing.MajorIntervalAtZoom(40.01));
	}

	[Fact]
	public void ZoomPreservesTheDrawingPointUnderThePointer()
	{
		var view = new Matrix3x2(2, 0, 0, 2, 50, 250);
		var pointer = new Vector2(150, 100);
		var drawingPoint = CanvasViewport.ToDrawingPoint(view, pointer);
		Assert.Equal(new Vector2(50, 75), drawingPoint);

		var zoomed = CanvasViewport.Zoom(view, pointer, 40);
		Assert.Equal(2.8f, zoomed.M11);
		var position = CanvasViewport.ToScreenPoint(zoomed, drawingPoint);
		Assert.Equal(pointer.X, position.X, 4);
		Assert.Equal(pointer.Y, position.Y, 4);
		Assert.Equal(0.001f, CanvasViewport.Zoom(new Matrix3x2(0.001f, 0, 0, 0.001f, 0, 0), pointer, -40).M11);
		Assert.Equal(25000f, CanvasViewport.Zoom(new Matrix3x2(25000f, 0, 0, 25000f, 0, 0), pointer, 40).M11);
	}

	[Fact]
	public void FitCentersTheDrawingAndPreservesTheFitMargin()
	{
		var bounds = new RectangleF(-10, 20, 100, 50);
		var fitted = CanvasViewport.Fit(bounds, 600, 400);
		Assert.True(fitted.HasValue);
		Assert.Equal(5f, fitted.Value.M11);
		Assert.Equal(new Vector2(300, 200), CanvasViewport.ToScreenPoint(fitted.Value, new Vector2(40, 45)));
		var visible = CanvasViewport.VisibleBounds(fitted.Value, 600, 400);
		Assert.Equal(-20, visible.X, 4);
		Assert.Equal(5, visible.Y, 4);
		Assert.Equal(120, visible.Width, 4);
		Assert.Equal(80, visible.Height, 4);
		Assert.Null(CanvasViewport.Fit(new RectangleF(0, 0, 0, 50), 600, 400));
	}
}
