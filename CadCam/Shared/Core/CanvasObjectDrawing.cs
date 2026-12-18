using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using Shape = SteelsCAM.CadCam.CommonEnums.eShape;
using Operation = SteelsCAM.CadCam.CommonEnums.eOperationMode;

namespace SteelsCAM.CadCam;

internal static class CanvasObjectDrawing
{
	internal static DrawingGroup Record(IEnumerable<IDrawObject> objects, IBrush brush, float strokeWidth)
	{
		var drawing = new DrawingGroup();
		using var context = drawing.Open();
		var pen = new Pen(brush, strokeWidth);
		foreach (var item in objects)
			Draw(context, item, pen);
		return drawing;
	}

	internal static (DrawingGroup Drawing, Size Size) RecordPrint(IEnumerable<IDrawObject> objects, ToolPath toolPath,
		RectangleF bounds, Configuration settings)
	{
		double scale = settings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM ? 96.0 / 25.4 : 96.0;
		var size = new Size(Math.Max(1.0, bounds.Width * scale), Math.Max(1.0, bounds.Height * scale));
		var colors = new DisplayColors(settings);
		float strokeWidth = (float)(1.0 / scale);
		var drawing = new DrawingGroup
		{
			Transform = new MatrixTransform(Matrix.CreateScale(scale, scale) *
				Matrix.CreateTranslation(-bounds.Left * scale, bounds.Bottom * scale))
		};
		Action<IBrush, IPen, Geometry> addGeometry = (fill, pen, geometry) =>
			drawing.Children.Add(new GeometryDrawing { Brush = fill, Pen = pen, Geometry = geometry });
		Action<ImageTool> addImage = image =>
		{
			if (image.RecordRaster() is { } raster)
				drawing.Children.Add(raster);
		};
		foreach (var item in objects)
		{
			if (item is not ImageTool && (item.ShapeParam.HasEmptyPoint || item.OperationMode.Mode == Operation.MicroJoint))
				continue;
			bool selected = item.IsSelected;
			item.IsSelected = false;
			try
			{
				if (item is CAMShapeTool part)
				{
					var shape = new CamGeometry(part, retainFigures: true);
					shape.CreateCamGeometry();
					if (part.CAMShapeParam.ClosedShapeOuterLayer != null)
						shape.SetBevelGeometry(toolPath);
					shape.DrawPrint(addGeometry, colors, strokeWidth, settings.IsFillPartsWithColor);
					continue;
				}

				var ink = item switch
				{
					DimensionTool or CompositeDimensionTool => colors.DimensionColor,
					TextMarkTool => colors.MarkingColor,
					_ when item.OperationMode.Mode == Operation.Marking => colors.MarkingColor,
					_ when item.OperationMode.Mode == Operation.OpenShape => colors.OpenShapeColor,
					_ => colors.DrawingColor,
				};
				Draw(item, new Pen(colors.GetBrush(ink), strokeWidth), addGeometry, addImage,
					settings.IsFillPartsWithColor, retainFigures: true);
			}
			finally
			{
				item.IsSelected = selected;
			}
		}
		if (toolPath?.GetToolPathGeometryDrawingObjects() is { } paths)
			drawing.Children.Add(paths.CreateDrawing(colors, strokeWidth, settings.LeadInOutThickness, retainFigures: true));
		return (drawing, size);
	}

	internal static void Draw(DrawingContext context, IDrawObject item, IPen pen, bool fillCamParts = true) =>
		Draw(item, pen, context.DrawGeometry, image => image.DrawRaster(context, rotate: false), fillCamParts, retainFigures: false);

	private static void Draw(IDrawObject item, IPen pen, Action<IBrush, IPen, Geometry> drawGeometry,
		Action<ImageTool> drawImage, bool fillCamParts, bool retainFigures)
	{
		switch (item)
		{
			case ImageTool image:
				drawImage(image);
				return;
			case CAMShapeTool cam:
				DrawCamPart(drawGeometry, cam, pen, fillCamParts, null, null, retainFigures);
				return;
			case CompositeDimensionTool dimension:
				foreach (var component in dimension.DimensionParameter.DimensionObjects ?? [])
				{
					if (component is CloseShapeTool)
						DrawGeometry(drawGeometry, component, pen.Brush, null, retainFigures);
					else
						Draw(component, pen, drawGeometry, drawImage, fillCamParts, retainFigures);
				}
				return;
			case DimensionTool dimension:
				DrawChildren(dimension.DimensionParam.DimensionObjects);
				return;
			case RemnantTool remnant:
				Draw(remnant.RemnantParam.Remnant, pen, drawGeometry, drawImage, fillCamParts, retainFigures);
				return;
			case TextMarkTool mark:
				foreach (var outline in mark.TextMarkToolParam.TextMarkCloseShapes)
					DrawChildren(outline.CloseShapeParam.DrawingObjects);
				return;
			case PointTool point when CanvasContour.CreateGeometry(point, retainFigures) is { } marker:
				if (marker is EllipseGeometry)
					drawGeometry(pen.Brush, null, marker);
				else
					drawGeometry(null, pen, marker);
				return;
			case JoinTool { IsDxfHatch: true } hatch:
				DrawGeometry(drawGeometry, hatch, pen.Brush, null, retainFigures);
				return;
			case JoinTool join:
				DrawChildren(join.JointToolParameter.DrawingObjects);
				return;
			case InsertTool insert:
				DrawChildren(((InsertParameter)insert.ShapeParam).InsertObjects);
				return;
			case OvalTool oval:
				DrawChildren(((OvalParameter)oval.ShapeParam).DrawingObjects);
				return;
			case RadiusSlotTool slot:
				DrawChildren(slot.RadiusSlotParameter.DrawingObjects);
				return;
			case MTextTool mtext:
				DrawChildren(mtext.MTextParam?.lstShapePolyLines);
				return;
			case TextTool { TextParam.lstShapePolyLines: { Count: > 0 } } text:
				DrawGeometry(drawGeometry, text, text.TextParam.FillText ? pen.Brush : null,
					text.TextParam.FillText ? null : pen, retainFigures);
				return;
			case TextTool:
			case PointTool:
			case null:
				return;
		}
		if (item.ObjectType == Shape.Dimension)
			return;

		DrawGeometry(drawGeometry, item, null, pen, retainFigures);
		if (item is SplineTool spline && item.IsSelected &&
			CanvasContour.DescribePoints(spline.SplineParam.ControlPoints) is { } controlPolygon)
			drawGeometry(null, new Pen(DisplayColors.ErrorBrush, pen.Thickness, DashStyle.Dash), controlPolygon.CreateGeometry(retainFigures));

		void DrawChildren(IEnumerable<IDrawObject> children)
		{
			if (children == null)
				return;
			foreach (var child in children)
				Draw(child, pen, drawGeometry, drawImage, fillCamParts, retainFigures);
		}
	}

	internal static void DrawCamPart(DrawingContext context, CAMShapeTool part, IPen pen, bool fillCamParts,
		DisplayColors operationColors = null, IBrush fillOverride = null) =>
		DrawCamPart(context.DrawGeometry, part, pen, fillCamParts, operationColors, fillOverride, retainFigures: false);

	private static void DrawCamPart(Action<IBrush, IPen, Geometry> drawGeometry, CAMShapeTool part, IPen pen,
		bool fillCamParts, DisplayColors operationColors, IBrush fillOverride, bool retainFigures)
	{
		if (part.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			if (part.IsShadowShape)
			{
				var color = DisplayColors.DefaultShadowShapeColor;
				var shadow = new Pen(new SolidColorBrush(color), pen.Thickness);
				DrawGeometry(drawGeometry, part, null, shadow, retainFigures);
			}
			else
			{
				var fill = fillCamParts ? fillOverride ?? CamGeometry.PartBrush(new Dictionary<string, IBrush>(), part.DrawingFillColor) : null;
				DrawGeometry(drawGeometry, part, fill, pen, retainFigures);
			}
		}
		var parameter = part.CAMShapeParam;
		DrawContours(parameter.MarkingShapes, operationColors?.MarkingColor);
		DrawContours(parameter.OpenShapes, operationColors?.OpenShapeColor);
		DrawContours(parameter.CommonCutObjects, operationColors?.CommonCutColor);

		void DrawContours(IEnumerable<IDrawObject> objects, Color? color)
		{
			if (objects != null && CanvasContour.CreateGeometry(objects, retainFigures) is { } contours)
				drawGeometry(null, color is { } ink ? new Pen(operationColors.GetBrush(ink), pen.Thickness) : pen, contours);
		}
	}

	private static void DrawGeometry(Action<IBrush, IPen, Geometry> drawGeometry, IDrawObject item,
		IBrush fill, IPen pen, bool retainFigures)
	{
		if (CanvasContour.CreateGeometry(item, retainFigures) is { } geometry)
			drawGeometry(fill, pen, geometry);
	}

	internal static RenderTargetBitmap RenderSheetPreview(SheetInfo sheet, Size viewport, Vector dpi,
		Configuration settings, bool rotated = false)
	{
		if (sheet == null || viewport.Width <= 0 || viewport.Height <= 0)
			return null;

		var size = sheet.SheetSize;
		var bounds = new Rect(0, -size.Height, size.Width, size.Height);
		double width = rotated ? size.Height : size.Width;
		double height = rotated ? size.Width : size.Height;
		const double drawingMargin = 50;
		float scale = (float)Math.Min(viewport.Width / (width + drawingMargin), viewport.Height / (height + drawingMargin));
		if (size.Width <= 0 || size.Height <= 0 || !CanvasViewport.IsValidScale(scale))
			return null;

		var pixels = PixelSize.FromSizeWithDpi(viewport, dpi);
		if (pixels.Width <= 0 || pixels.Height <= 0)
			return null;

		var colors = new DisplayColors(settings, screen: true);
		float strokeWidth = 1f / scale;
		var objects = sheet.ActiveLayer?.Objects;
		var usedPortions = (sheet.InformerLayer?.Objects ?? []).OfType<UsedPortionTool>()
			.Concat((objects ?? []).OfType<UsedPortionTool>()).Distinct().ToList();
		var transform = Matrix.CreateTranslation(-bounds.Center.X, -bounds.Center.Y) * Matrix.CreateScale(scale, scale);
		if (rotated)
			transform *= Matrix.CreateRotation(-Math.PI / 2);
		transform *= Matrix.CreateTranslation(viewport.Width / 2, viewport.Height / 2);

		var bitmap = new RenderTargetBitmap(pixels, dpi);
		try
		{
			using var context = bitmap.CreateDrawingContext();
			using (context.PushTransform(transform))
			{
				Display.DrawCamSheet(context, Display.CreateCamSheetGeometry(bounds, usedPortions), colors, strokeWidth);
				var dimensions = new Pen(colors.GetBrush(colors.DimensionColor), strokeWidth);
				foreach (var dimension in sheet.GetAllDimensionShapes() ?? [])
					Draw(context, dimension, dimensions);

				var shapes = new List<CamGeometry>();
				foreach (var item in objects ?? [])
				{
					if (item is UsedPortionTool)
						continue;
					if (item is CAMShapeTool part)
					{
						var shape = new CamGeometry(part);
						shape.CreateCamGeometry();
						if (sheet.ToolPath != null)
							shape.SetBevelGeometry(sheet.ToolPath);
						shapes.Add(shape);
						continue;
					}

					var ink = item.OperationMode.Mode switch
					{
						Operation.Marking => colors.MarkingColor,
						Operation.OpenShape => colors.OpenShapeColor,
						_ => colors.DrawingColor,
					};
					Draw(context, item, new Pen(colors.GetBrush(ink), strokeWidth));
				}
				CamLayerGeometry.DrawParts(context, shapes, settings, colors, strokeWidth);
				sheet.ToolPath?.GetToolPathGeometryDrawingObjects()?.CreateDrawing(colors, strokeWidth,
					Configuration.GetConfiguration().LeadInOutThickness).Draw(context);
				sheet.RemnantTool?.DrawOverview(context, colors, strokeWidth, scale);
				CamLayerGeometry.DrawAnnotations(context, sheet.RemnantTools, sheet.RemnantTextMarkTools,
					colors, strokeWidth, scale);
			}

			if (sheet.ToolPath?.ParentCamCanvas != null)
			{
				var position = CanvasContour.ToContourPoint(sheet.OriginPoint).Transform(transform);
				using var offset = context.PushTransform(Matrix.CreateTranslation(position.X, position.Y));
				var brush = colors.GetBrush(colors.OriginPointColor);
				context.DrawGeometry(brush, new Pen(brush), CanvasMarkerGeometry.GetSnapPoint(CommonEnums.SnapPointType.OriginSnapPoint));
			}
			return bitmap;
		}
		catch
		{
			bitmap.Dispose();
			throw;
		}
	}

	internal static RenderTargetBitmap RenderPreview(List<IDrawObject> objects, int width, int height,
		CancellationToken cancellationToken = default, bool screen = false, bool operationColors = false,
		bool fillCamParts = true, int padding = 0)
	{
		if (width <= 2 * padding || height <= 2 * padding || cancellationToken.IsCancellationRequested)
			return null;

		RenderTargetBitmap bitmap = null;
		try
		{
			var bounds = RectangleHelper.GetFullBoundingRectangle(objects);
			double scale = Math.Min((width - 2 * padding) / bounds.Width, (height - 2 * padding) / bounds.Height);
			if (double.IsPositiveInfinity(scale))
				scale = 1;
			if (!double.IsFinite(scale) || scale <= 0)
				return null;
			var center = RectangleHelper.RectangleCenterPoint(bounds);
			var transform = Matrix.CreateScale(scale, scale)
				* Matrix.CreateTranslation(width / 2 - center.X * scale, height / 2 + center.Y * scale);
			var colors = new DisplayColors(Configuration.GetConfiguration(), screen);
			bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
			using (var context = bitmap.CreateDrawingContext())
			{
				context.FillRectangle(colors.GetBrush(colors.BackgroundColor), new Rect(0, 0, width, height));
				using var view = context.PushTransform(transform);
				foreach (var item in objects)
				{
					if (cancellationToken.IsCancellationRequested)
						break;
					var ink = item.OperationMode.Mode switch
					{
						Operation.Marking => operationColors ? Colors.Green : colors.MarkingColor,
						Operation.OpenShape => operationColors ? Colors.Red : colors.OpenShapeColor,
						_ when operationColors => Colors.Blue,
						_ when item is CompositeDimensionTool => colors.DimensionColor,
						_ => colors.DrawingColor,
					};
					Draw(context, item, new Pen(colors.GetBrush(ink), 1 / scale), fillCamParts);
				}
			}
			if (!cancellationToken.IsCancellationRequested)
				return bitmap;
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
		}
		bitmap?.Dispose();
		return null;
	}
}
