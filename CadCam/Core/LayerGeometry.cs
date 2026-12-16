using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using SteelsCAM.CadCam.Rendering;
using OperationMode = SteelsCAM.CadCam.CommonEnums.eOperationMode;

namespace SteelsCAM.CadCam;

public class LayerGeometry : LayerGeometryBase
{
	private readonly Dictionary<IDrawObject, Geometry> geometries = new();
	private readonly CanvasOperationPaths paths = new();
	private readonly List<(OperationMode Mode, Geometry Geometry)> filledPoints = new();

	public LayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
		: base(target, canvas, layer)
	{
	}

	public override void Draw()
	{
		var target = renderTarget;
		float strokeWidth = renderTarget.StrokeWidth;
		DrawLayer(target, strokeWidth, includePointFills: true);
		layerToDraw.IsSelectionDirty = false;
		DrawSelection(target, strokeWidth);
	}

	internal override void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth)
	{
		if (layerToDraw.IsDirty)
			UpdatePaths();
		using var options = context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Antialias });
		DrawPaths(context, colors, strokeWidth, includePointFills: false);
	}

	public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
	{
		lock (insertRemoveLock)
			geometries.Remove(objectToDelete);
	}

	public override void Clear()
	{
		lock (insertRemoveLock)
			geometries.Clear();
		ClearPaths();
		layerToDraw.ClearSelectedObjects();
	}

	private void ClearPaths()
	{
		paths.Clear();
		filledPoints.Clear();
	}

	private void UpdatePaths()
	{
		ClearPaths();
		foreach (var item in layerToDraw.Objects)
		{
			var mode = item.OperationMode.Mode;
			var group = paths.GetGroup(mode);
			bool isPoint = item.ObjectType == CommonEnums.eShape.Point;
			if (group == null && !isPoint)
				continue;

			try
			{
				if (!geometries.TryGetValue(item, out var geometry) || item.ShapeParam.IsDirty)
				{
					geometry = CanvasContour.CreateGeometry(item);
					lock (insertRemoveLock)
						geometries[item] = geometry;
					item.ShapeParam.SetDirty(isDirty: false);
				}
				if (geometry == null)
					continue;
				group?.Children.Add(geometry);
				if (isPoint)
					filledPoints.Add((mode, geometry));
			}
			catch (Exception exception)
			{
				ExceptionHelper.LogError(exception);
			}
		}
		layerToDraw.IsDirty = false;
	}

	private void DrawLayer(CanvasRenderTarget target, float strokeWidth, bool includePointFills)
	{
		if (layerToDraw.IsDirty)
			UpdatePaths();

		Rect? bounds = paths.GetBounds(strokeWidth);
		if (includePointFills)
		{
			foreach (var (_, point) in filledPoints)
				bounds = CanvasOperationPaths.IncludeStrokeBounds(bounds, point, strokeWidth);
		}
		if (bounds is not Rect layerBounds)
			return;

		var colors = target.DisplayBrush.DisplayColor;
		target.DrawAvaloniaLayer(layerBounds, context => DrawPaths(context, colors, strokeWidth, includePointFills), EdgeMode.Antialias);
	}

	private void DrawPaths(DrawingContext context, DisplayColors colors, float strokeWidth, bool includePointFills)
	{
		paths.Draw(context, strokeWidth,
			colors.GetBrush(colors.DrawingColor),
			colors.GetBrush(colors.MarkingColor),
			colors.GetBrush(colors.OpenShapeColor));
		if (!includePointFills)
			return;
		foreach (var (mode, point) in filledPoints)
		{
			var color = mode switch
			{
				OperationMode.Marking => colors.MarkingColor,
				OperationMode.OpenShape => colors.OpenShapeColor,
				_ => colors.DrawingColor
			};
			context.DrawGeometry(colors.GetBrush(color), null, point);
		}
	}

	private void DrawSelection(CanvasRenderTarget target, float strokeWidth)
	{
		bool simplifySplines = layerToDraw.SelectedObjects.Count >= 100;
		GeometryGroup splines = null;
		foreach (var item in layerToDraw.SelectedObjects)
		{
			if (simplifySplines && item.ObjectType == CommonEnums.eShape.Spline
				&& geometries.TryGetValue(item, out var geometry) && geometry != null)
			{
				splines ??= new GeometryGroup();
				splines.Children.Add(geometry);
				continue;
			}
			DrawSplines();
			item.DrawDx(renderTarget, drawingCanvas);
		}
		DrawSplines();

		void DrawSplines()
		{
			if (splines == null || splines.Children.Count == 0)
				return;
			var colors = target.DisplayBrush.DisplayColor;
			var pen = new Pen(colors.GetBrush(colors.SelectedObjectColor), strokeWidth);
			var bounds = CanvasOperationPaths.IncludeStrokeBounds(null, splines, strokeWidth);
			target.DrawAvaloniaLayer(bounds, context => context.DrawGeometry(null, pen, splines), EdgeMode.Antialias);
			splines = null;
		}
	}
}
