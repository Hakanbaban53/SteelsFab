using Avalonia;
using Avalonia.Media;
using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam;

public class BackgroundLayerGeometry : LayerGeometryBase
{
	private readonly GeometryGroup markers = new() { FillRule = FillRule.EvenOdd };
	private readonly GeometryGroup outlines = new();

	public BackgroundLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer) : base(target, canvas, layer)
	{
	}

	public override void Draw()
	{
		if (layerToDraw.IsDirty)
		{
			CreateOrUpdateGeometry();
			layerToDraw.IsDirty = false;
			layerToDraw.IsSelectionDirty = false;
		}
		DrawOnCanvas(renderTarget, renderTarget.StrokeWidth);
	}

	internal override void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth)
	{
		using var options = context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Antialias });
		Draw(context, new Pen(DisplayColors.ErrorBrush, strokeWidth));
	}

	private void DrawOnCanvas(CanvasRenderTarget target, float strokeWidth)
	{
		Rect? bounds = null;
		if (outlines.Children.Count != 0)
			bounds = CanvasOperationPaths.IncludeStrokeBounds(null, outlines, strokeWidth);
		if (markers.Children.Count != 0)
			bounds = CanvasOperationPaths.IncludeStrokeBounds(bounds, markers, strokeWidth);
		if (bounds is not Rect area)
			return;

		var pen = new Pen(DisplayColors.ErrorBrush, strokeWidth);
		target.DrawAvaloniaLayer(area, context => Draw(context, pen), EdgeMode.Antialias);
	}

	internal void Draw(DrawingContext context, IPen pen)
	{
		context.DrawGeometry(null, pen, outlines);
		context.DrawGeometry(pen.Brush, null, markers);
	}

	public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
	{
		if (objectToDelete is ContourErrorTool error && createOrUpdateGeometry && LayerGeometryUpdateRequired)
			Rebuild(error);
	}

	public override void CreateOrUpdateGeometry() => Rebuild(null);

	private void Rebuild(ContourErrorTool removed)
	{
		Clear();
		foreach (var item in layerToDraw.Objects)
		{
			if (item is not ContourErrorTool error || ReferenceEquals(error, removed) || error.ErrorParameter is not { } parameter)
				continue;

			if (parameter.OverlayGeometry is { } marker)
				markers.Children.Add(marker);

			var objects = parameter.InnerDrawingObjects;
			if ((objects == null || objects.Count == 0) && error is MultipleParentErrorTool)
				objects = parameter.ErrorDrawingObjects;
			if (objects != null)
			{
				foreach (var outline in objects)
				{
					if (CanvasContour.CreateGeometry(outline) is { } geometry)
						outlines.Children.Add(geometry);
				}
			}
			error.ShapeParam.SetDirty(isDirty: false);
		}
	}

	public override void Clear()
	{
		markers.Children.Clear();
		outlines.Children.Clear();
	}
}
