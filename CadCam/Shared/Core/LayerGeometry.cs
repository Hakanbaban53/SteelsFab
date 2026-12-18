using System;
using System.Collections.Generic;
using Avalonia.Media;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Rendering;
using OperationMode = SteelsCAM.CadCam.CommonEnums.eOperationMode;

namespace SteelsCAM.CadCam;

public class LayerGeometry : LayerGeometryBase
{
	private readonly Dictionary<IDrawObject, Geometry> geometries = new();
	private readonly CanvasOperationPaths paths = new();
	private readonly Dictionary<(DxfColor Color, bool Filled), GeometryGroup> dxfPaths = new();
	private readonly List<(OperationMode Mode, Geometry Geometry)> filledPoints = new();

	public LayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
		: base(target, canvas, layer)
	{
	}

	public override void Draw()
	{
		var target = renderTarget;
		float strokeWidth = renderTarget.StrokeWidth;
		DrawScreenLayer(target, strokeWidth);
		layerToDraw.IsSelectionDirty = false;
		DrawSelection(target, strokeWidth);
	}

	internal override void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth)
	{
		if (layerToDraw.IsDirty)
			UpdatePaths();
		using var options = context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Antialias });
		paths.Draw(context, strokeWidth, colors.GetBrush(colors.DrawingColor),
			colors.GetBrush(colors.MarkingColor), colors.GetBrush(colors.OpenShapeColor));
		foreach (var (style, geometry) in dxfPaths)
			DrawDxfGeometry(context, colors, strokeWidth, style.Color, style.Filled, geometry);
	}

	public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
	{
		lock (insertRemoveLock)
		{
			geometries.Remove(objectToDelete);
			if (drawingCanvas is CadCanvas && objectToDelete is (InsertTool or JoinTool))
				foreach (var child in objectToDelete.VisibleDxfObjects())
					geometries.Remove(child);
		}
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
		dxfPaths.Clear();
		filledPoints.Clear();
	}

	private void UpdatePaths()
	{
		ClearPaths();
		bool cad = drawingCanvas is CadCanvas;
		foreach (var item in layerToDraw.Objects)
		{
			if (cad && item.IsDxfHidden)
				continue;
			try
			{
				if (cad && item is (InsertTool or JoinTool))
				{
					var groupMode = item is JoinTool ? item.OperationMode.Mode : (OperationMode?)null;
					foreach (var child in item.VisibleDxfObjects())
						AddPath(child, groupMode);
					item.ShapeParam.SetDirty(isDirty: false);
				}
				else
					AddPath(item);
			}
			catch (Exception exception)
			{
				ExceptionHelper.LogError(exception);
			}
		}
		layerToDraw.IsDirty = false;

		void AddPath(IDrawObject item, OperationMode? groupMode = null)
		{
			var mode = groupMode ?? item.OperationMode.Mode;
			var group = paths.GetGroup(mode);
			bool point = item.ObjectType == CommonEnums.eShape.Point;
			if (group == null && !point)
				return;

			if (!geometries.TryGetValue(item, out var geometry) || item.ShapeParam.IsDirty)
			{
				geometry = CanvasContour.CreateGeometry(item);
				lock (insertRemoveLock)
					geometries[item] = geometry;
				item.ShapeParam.SetDirty(isDirty: false);
			}
			if (geometry == null)
				return;

			if (cad && item.DxfDisplayColor is { } imported && imported != new DxfColor(DxfColor.DefaultIndex))
			{
				var key = (imported, point);
				if (!dxfPaths.TryGetValue(key, out var path))
					dxfPaths.Add(key, path = new GeometryGroup());
				path.Children.Add(geometry);
			}
			else
			{
				group?.Children.Add(geometry);
				if (point)
					filledPoints.Add((mode, geometry));
			}
		}
	}

	private void DrawScreenLayer(CanvasRenderTarget target, float strokeWidth)
	{
		if (layerToDraw.IsDirty)
			UpdatePaths();

		var colors = target.DisplayBrush.DisplayColor;
		paths.DrawScreen(target, strokeWidth, colors);
		var view = target.ViewTransform;
		foreach (var (style, geometry) in dxfPaths)
		{
			var bounds = CanvasOperationPaths.IncludeStrokeBounds(null, geometry, strokeWidth);
			if (target.IntersectsViewport(bounds, view))
				target.DrawAvaloniaLayer(bounds,
					context => DrawDxfGeometry(context, colors, strokeWidth, style.Color, style.Filled, geometry), EdgeMode.Antialias);
		}
		foreach (var (mode, point) in filledPoints)
		{
			var bounds = CanvasOperationPaths.IncludeStrokeBounds(null, point, strokeWidth);
			if (!target.IntersectsViewport(bounds, view))
				continue;
			var color = mode switch
			{
				OperationMode.Marking => colors.MarkingColor,
				OperationMode.OpenShape => colors.OpenShapeColor,
				_ => colors.DrawingColor
			};
			target.DrawAvaloniaLayer(bounds, context => context.DrawGeometry(colors.GetBrush(color), null, point),
				EdgeMode.Antialias);
		}
	}

	private static void DrawDxfGeometry(DrawingContext context, DisplayColors colors, float strokeWidth,
		DxfColor imported, bool filled, Geometry geometry)
	{
		var color = imported.Rgb is { } rgb
			? Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb)
			: IndexedColor(imported.Index);
		var brush = colors.GetBrush(color);
		context.DrawGeometry(filled ? brush : null, new Pen(brush, strokeWidth), geometry);

		static Color IndexedColor(short index)
		{
			var aci = netDxf.AciColor.FromCadIndex(index);
			return Color.FromRgb(aci.R, aci.G, aci.B);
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
