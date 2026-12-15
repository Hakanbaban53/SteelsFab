using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using Av = Avalonia;
using AvImaging = Avalonia.Media.Imaging;
using AvMedia = Avalonia.Media;

namespace SteelsCAM.CadCam.WPFCanvas;

public class WPFStaticCanvas : ICanvas
{
	internal static AvMedia.StreamGeometry ToAvaloniaPath(Geometry geometry)
	{
		var path = geometry.GetFlattenedPathGeometry();
		var result = new AvMedia.StreamGeometry();
		using var context = result.Open();
		context.SetFillRule(path.FillRule == FillRule.Nonzero
			? AvMedia.FillRule.NonZero : AvMedia.FillRule.EvenOdd);

		Av.Point ConvertPoint(Point point)
		{
			point = path.Transform?.Transform(point) ?? point;
			return new Av.Point(point.X, point.Y);
		}

		foreach (var figure in path.Figures)
		{
			context.BeginFigure(ConvertPoint(figure.StartPoint), figure.IsFilled);
			foreach (var segment in figure.Segments)
			{
				if (segment is PolyLineSegment polyline)
				{
					foreach (var point in polyline.Points)
						context.LineTo(ConvertPoint(point));
				}
				else if (segment is LineSegment line)
				{
					context.LineTo(ConvertPoint(line.Point));
				}
			}
			context.EndFigure(figure.IsClosed);
		}
		return result;
	}

	[CompilerGenerated]
	private CoOrdinateHelper coOrdinateHelper_0;

	[CompilerGenerated]
	private RectangleF rectangleF_0;

	[CompilerGenerated]
	private CancellationToken cancellationToken_0;

	public CommonEnums.CanvasType Type => CommonEnums.CanvasType.Static;

	public CommonEnums.eCommandType CommandType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public CoOrdinateHelper CoOrdinateSys
	{
		[CompilerGenerated]
		get
		{
			return coOrdinateHelper_0;
		}
		[CompilerGenerated]
		set
		{
			coOrdinateHelper_0 = value;
		}
	}

	public IModel DataModel
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public RectangleF CanvasRect
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public Configuration ConfigurationSettings
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public RectangleF ViewPort
	{
		[CompilerGenerated]
		get
		{
			return rectangleF_0;
		}
		[CompilerGenerated]
		set
		{
			rectangleF_0 = value;
		}
	}

	public CancellationToken CancellationToken
	{
		[CompilerGenerated]
		get
		{
			return cancellationToken_0;
		}
		[CompilerGenerated]
		set
		{
			cancellationToken_0 = value;
		}
	}

	public int CommandTypeToIgnore()
	{
		throw new NotImplementedException();
	}

	public void UpdateConfiguration()
	{
		throw new NotImplementedException();
	}

	public static List<IDrawObject> OpenFile(string string_0)
	{
		return Class2453.smethod_0(string_0).Open(string_0);
	}

	public static List<IDrawObject> OpenFile(string string_0, CancellationToken cancellationToken_1)
	{
		return Class2453.smethod_1(string_0, cancellationToken_1).Open(string_0);
	}

	public static CAMShapeTool GetCamShapeFromFile(string string_0)
	{
		List<IDrawObject> list_ = OpenFile(string_0);
		list_ = list_.FilterIdrawObjectsForInsertTool();
		list_.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
		if (Path.GetExtension(string_0).ToLowerInvariant() == ".dxf".ToLowerInvariant())
		{
			list_ = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_);
		}
		if (list_.Count == 1 && list_[0] is CAMShapeTool)
		{
			return list_[0] as CAMShapeTool;
		}
		list_ = CorrectContourCommand.CorrectShapesForCam(list_);
		return new CAMShapeTool(list_);
	}

	// WPF uses 96 device-independent pixels per inch. The print source stays vector
	// throughout layout, preview zoom and submission to the printer.
	internal static DrawingVisual GetPrintDrawing(List<IDrawObject> shapes, ToolPath toolPath, RectangleF bounds,
		CommonEnums.eMeasurementUnit unit)
	{
		double scale = unit == CommonEnums.eMeasurementUnit.MM ? 96.0 / 25.4 : 96.0;
		var size = new Size(Math.Max(1.0, bounds.Width * scale), Math.Max(1.0, bounds.Height * scale));
		return DrawShapeVisual(shapes, toolPath, new ScaleTransform(scale, scale),
			new TranslateTransform(-bounds.X * scale, (bounds.Height + bounds.Y) * scale), size);
	}

	private static DrawingVisual DrawShapeVisual(List<IDrawObject> shapes, ToolPath toolPath,
		ScaleTransform scale, TranslateTransform translation, Size? printSize = null)
	{
		var visual = new DrawingVisual();
		GeneralTransform previousTransform = Display.CurrentTransform;
		using DrawingContext context = visual.RenderOpen();
		if (printSize.HasValue)
		{
			context.DrawRectangle(Brushes.Transparent, null, new Rect(printSize.Value));
		}
		context.PushTransform(translation);
		var previous = Display.SwapDrawingContext(context, false);
		Display.CurrentTransform = scale;
		try
		{
			var canvas = new WPFStaticCanvas();
			foreach (IDrawObject shape in shapes)
			{
				bool selected = shape.IsSelected;
				shape.IsSelected = false;
				try
				{
					shape.Draw(canvas);
				}
				finally
				{
					shape.IsSelected = selected;
				}
			}
			toolPath?.DrawLeadPoints(canvas);
		}
		finally
		{
			context.Pop();
			Display.SetDrawingContext(previous.Context, previous.FreezeGeometry);
			Display.CurrentTransform = previousTransform;
		}
		return visual;
	}

	internal static AvImaging.Bitmap GetBitmapImageFromCamShapesForPdf(WPFCamCanvas canvas,
		Av.Size imageSize, SizeF sheetSize, PdfExportSettings settings, bool showDimensions)
	{
		AvImaging.RenderTargetBitmap bitmap = null;
		try
		{
			double margin = showDimensions ? 100 * CommonConstants.MMScan : 0;
			double width = sheetSize.Width + margin;
			double height = sheetSize.Height + margin;
			double scale = Math.Min(imageSize.Width / width, imageSize.Height / height);
			double bottom = height * scale;
			var pixels = new Av.PixelSize((int)imageSize.Width,
				(int)(bottom > 0 && bottom < imageSize.Height ? bottom + 1 : imageSize.Height));
			bitmap = new AvImaging.RenderTargetBitmap(pixels, new Av.Vector(96, 96));
			var transform = Av.Matrix.CreateScale(scale, scale) *
				Av.Matrix.CreateTranslation(margin * scale, bottom - margin * scale);
			float strokeWidth = (float)(1 / scale);
			var colors = new DisplayColors(canvas.ConfigurationSettings);
			var partPen = new AvMedia.Pen(colors.GetBrush(colors.DrawingColor), strokeWidth);
			var sheetPen = new AvMedia.Pen(AvMedia.Brushes.Black, strokeWidth);
			var toolPath = canvas.ToolPath;
			var parts = canvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList();
			var partIndices = PartPanelHelper.GetSinglePartInfosFromCamShapes(
				parts.Distinct(new CAMShapeToolDataComparer()).ToList(), toolPath?.ParentCamCanvas ?? canvas).Keys.ToList();
			var usedPortions = (canvas.DataModel.InformerDrawingObjects ?? []).OfType<UsedPortionTool>().ToList();
			var sheet = new Av.Rect(0, -sheetSize.Height, sheetSize.Width, sheetSize.Height);

			using var context = bitmap.CreateDrawingContext();
			context.FillRectangle(AvMedia.Brushes.White, new Av.Rect(pixels.ToSizeWithDpi(bitmap.Dpi)));
			using (context.PushTransform(transform))
			{
				context.DrawGeometry(AvMedia.Brushes.White, sheetPen,
					Directx2D.Display.CreateCamSheetGeometry(sheet, usedPortions));
				context.DrawRectangle(sheetPen, sheet);

				foreach (var remnant in canvas.RemnantShapes ?? [])
				{
					if (remnant is { IsValidRemnant: true })
						remnant.DrawOverview(context, colors, strokeWidth, (float)scale);
				}
			}

			if (canvas.RemnantShapes != null)
			{
				var regions = RemnantHelper.smethod_19(new RectangleF(0, 0, sheetSize.Width, sheetSize.Height),
					parts, canvas.RemnantShapes, usedPortions);
				var hatch = CreateReportHatch();
				var hatchOutline = new AvMedia.Pen(AvMedia.Brushes.Black, 1);
				foreach (var region in regions ?? [])
				{
					Geometry outline = region.CloseShapeTool_0.CloseShapeGeometry;
					foreach (var used in usedPortions)
					{
						var usedGeometry = used.CloseShapesGeometry;
						if (usedGeometry.FillContainsWithDetail(outline) == IntersectionDetail.FullyInside)
							outline = Geometry.Combine(outline, usedGeometry, GeometryCombineMode.Exclude, Transform.Identity);
					}

					var regionPath = ToAvaloniaPath(outline);
					regionPath.Transform = new AvMedia.MatrixTransform(transform);
					context.DrawGeometry(hatch, hatchOutline, regionPath);
				}
			}

			var drawnSliceParts = new HashSet<string>();
			foreach (var part in parts)
			{
				if (drawnSliceParts.Contains(part.UniqueID))
					continue;

				var lead = toolPath?.FirstOrDefault(point => point.CamShape?.UniqueID == part.UniqueID);
				lead ??= toolPath?.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>().FirstOrDefault(point =>
					point.IsSliceCut && point.ParticipatedCamShapesUniqueIds?.Contains(part.UniqueID) == true);
				if (settings.ShowOnlyLeadGeneratedParts.Value && lead == null)
					continue;

				if (lead is AutoOrderedCommonCutCloseShapeLeadPoint { IsSliceCut: true, CamShape: { } slice })
				{
					foreach (var slicePart in parts.Where(item => item.CommoncutGroupId == slice.CommoncutGroupId))
					{
						drawnSliceParts.Add(slicePart.UniqueID);
						DrawPart(slicePart, hasLead: true);
					}
				}
				else
				{
					DrawPart(part, lead != null);
				}
			}

			if (settings.IsDrawToolPathAllowed)
			{
				using var view = context.PushTransform(transform);
				toolPath?.GetToolPathGeometryDrawingObjects()?.CreateDrawing(colors, strokeWidth,
					canvas.ConfigurationSettings.LeadInOutThickness).Draw(context);
			}

			var origin = CanvasContour.ToContourPoint(canvas.OriginPoint).Transform(transform);
			using (context.PushTransform(Av.Matrix.CreateTranslation(origin.X, origin.Y)))
			{
				var ink = colors.GetBrush(colors.OriginPointColor);
				context.DrawGeometry(ink, new AvMedia.Pen(ink),
					CanvasMarkerGeometry.GetSnapPoint(CommonEnums.SnapPointType.OriginSnapPoint));
			}
			if (showDimensions)
				DrawReportDimensions(context, canvas, width, height, margin, scale, bottom);
			return bitmap;

			void DrawPart(CAMShapeTool part, bool hasLead)
			{
				using (context.PushTransform(transform))
				{
					var uncutFill = hasLead ? null : new AvMedia.SolidColorBrush(CanvasTheme.ToDrawingColor(SystemColors.InactiveBorderColor));
					CanvasObjectDrawing.DrawCamPart(context, part, partPen, settings.IsFillColorAllowed, colors, uncutFill);
				}
				if (!settings.IsAddNumbersAllowed)
					return;

				var parent = toolPath?.ParentCamCanvas ?? canvas;
				var partInfo = PartPanelHelper.GetPartInfoFromData(part.Data as string, parent);
				if (partInfo is CommonCutPartInfo and not ConnectedPartInfo)
					partInfo = PartPanelHelper.GetSingleParts(partInfo, 1).First().Key;
				int index = partIndices.FindIndex(candidate => candidate == partInfo);
				if (index < 0)
					return;

				var center = part.CenterOfGravityPoint;
				var bounds = part.BoundingBox;
				bool centerFits = part.PointInObject(new WPFStaticCanvas(), center);
				if (!centerFits)
				{
					center = PdfImageHelper.GetInnerPointToDrawText(part, out double labelWidth, out double labelHeight);
					bounds.Width = labelWidth;
					bounds.Height = labelHeight;
				}
				if (!center.IsEmpty)
					DrawReportPartNumber(context, bounds, center, index + 1, settings, scale, transform, centerFits);

				var dimensions = DimensionHelper.FindAssociatedDimensions(canvas, part);
				if (!dimensions.IsNullOrEmpty())
				{
					using var view = context.PushTransform(transform);
					var pen = new AvMedia.Pen(colors.GetBrush(colors.DimensionColor), strokeWidth);
					foreach (var dimension in dimensions)
						CanvasObjectDrawing.Draw(context, dimension, pen);
				}
			}
		}
		catch (Exception error)
		{
			bitmap?.Dispose();
			ExceptionHelper.LogError(error);
			return new AvImaging.Bitmap(ApplicationExtensions.GetPartPreviewNotAvailableFileName());
		}
	}

	private static AvMedia.DrawingBrush CreateReportHatch()
	{
		const int tileSize = 8;
		var drawing = new AvMedia.DrawingGroup();
		using (var context = drawing.Open())
		{
			context.FillRectangle(AvMedia.Brushes.White, new Av.Rect(0, 0, tileSize, tileSize));
			for (int y = 0; y < tileSize; y++)
				context.FillRectangle(AvMedia.Brushes.Lime, new Av.Rect((tileSize - y) % tileSize, y, 1, 1));
		}
		return new AvMedia.DrawingBrush
		{
			Drawing = drawing,
			TileMode = AvMedia.TileMode.Tile,
			DestinationRect = new Av.RelativeRect(new Av.Rect(0, 0, tileSize, tileSize), Av.RelativeUnit.Absolute)
		};
	}

	private static void DrawReportPartNumber(AvMedia.DrawingContext context, RectangleF bounds, UnitPoint point,
		int partNumber, PdfExportSettings settings, double scale, Av.Matrix transform, bool centerFits)
	{
		double width = bounds.Width * scale;
		double height = bounds.Height * scale;
		var ink = new AvMedia.SolidColorBrush(CanvasTheme.ToDrawingColor(settings.NumbersFillColor));
		var label = FormatReportText(partNumber.ToString(), 22, ink);
		bool tooLarge = centerFits ? width * height < label.Width * label.Height
			: height < width ? height < label.Height : width < label.Width;
		if (tooLarge)
			label = FormatReportText(partNumber.ToString(), Math.Min(width, height) * 0.8, ink);

		var anchor = CanvasContour.ToContourPoint(point).Transform(transform);
		context.DrawText(label, new Av.Point(anchor.X - label.Width / 2, anchor.Y - label.Height / 2));
	}

	private static void DrawReportDimensions(AvMedia.DrawingContext context, WPFCamCanvas canvas,
		double width, double height, double margin, double scale, double bottom)
	{
		// The report measures from the boundary of the first remnant.
		var remnant = canvas.RemnantShapes?.FirstOrDefault();
		var extent = remnant?.GetBoundingRect() ?? RectangleF.Empty;
		double right = remnant == null ? 0 : extent.Right + margin;
		double top = remnant == null ? 0 : extent.Bottom + margin;
		double arrowOrigin = margin * scale / 2;
		double arrowTip = arrowOrigin / 2;
		var pen = new AvMedia.Pen(AvMedia.Brushes.Black, 2);
		using var offset = context.PushTransform(Av.Matrix.CreateTranslation(0, bottom));
		var lengthLabel = FormatReportDimension(right, margin, width, height, scale, vertical: false, out var lengthPoint);
		if (lengthPoint.X > arrowOrigin)
		{
			context.DrawLine(pen, new Av.Point(arrowOrigin, -arrowOrigin), new Av.Point(lengthPoint.X, -arrowOrigin));
			context.DrawLine(pen, new Av.Point(lengthPoint.X - arrowTip, -arrowOrigin + arrowTip), new Av.Point(lengthPoint.X, -arrowOrigin));
			context.DrawLine(pen, new Av.Point(lengthPoint.X - arrowTip, -arrowOrigin - arrowTip), new Av.Point(lengthPoint.X, -arrowOrigin));
		}
		context.DrawText(lengthLabel, lengthPoint);

		var widthLabel = FormatReportDimension(top, margin, width, height, scale, vertical: true, out var widthPoint);
		if (widthPoint.Y < -arrowOrigin)
		{
			context.DrawLine(pen, new Av.Point(arrowOrigin, -arrowOrigin), new Av.Point(arrowOrigin, widthPoint.Y));
			context.DrawLine(pen, new Av.Point(arrowOrigin - arrowTip, widthPoint.Y + arrowTip), new Av.Point(arrowOrigin, widthPoint.Y));
			context.DrawLine(pen, new Av.Point(arrowOrigin + arrowTip, widthPoint.Y + arrowTip), new Av.Point(arrowOrigin, widthPoint.Y));
		}
		using var rotation = context.PushTransform(Av.Matrix.CreateRotation(-Math.PI / 2, widthPoint));
		context.DrawText(widthLabel, widthPoint);
	}

	private static AvMedia.FormattedText FormatReportDimension(double extent, double margin, double width,
		double height, double scale, bool vertical, out Av.Point origin)
	{
		int digits = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM ? 1 : 2;
		string measurement = ReportHelper.AppendUnit(Math.Round(extent - margin, digits).ToString());
		string text = $" {CommonFunction.GetUIMessage(vertical ? "WIDTH" : "LENGTH")} : {measurement}";
		double fontSize = margin / 2 * scale;
		var label = FormatReportText(text, fontSize, AvMedia.Brushes.Black);
		double availableWidth = width - 1.2 * margin;
		if (availableWidth < 0)
			availableWidth = width - margin;
		double availableHeight = height - 1.2 * margin;
		if (availableHeight < 0)
			availableHeight = height - margin;
		double fit = vertical && availableHeight * scale < label.Width ? availableHeight : availableWidth;
		if (fit * scale < label.Width)
			label = FormatReportText(text, fontSize * fit * scale / label.Width, AvMedia.Brushes.Black);

		double midMargin = margin * scale / 2;
		double x = vertical ? midMargin - label.Height / 2 : Math.Min(extent * scale, width * scale - label.Width);
		double y = vertical ? Math.Min(extent * scale, height * scale - label.Width) : midMargin + label.Height / 2;
		if (!vertical && x < margin)
			x = midMargin * 3;
		if (vertical && y < margin)
			y = midMargin * 3;
		origin = new Av.Point(x, -y);
		return label;
	}

	private static AvMedia.FormattedText FormatReportText(string text, double size, AvMedia.IBrush ink) =>
		new(text, Thread.CurrentThread.CurrentUICulture, AvMedia.FlowDirection.LeftToRight,
			new AvMedia.Typeface("Verdana"), Math.Max(0.01, size), ink);

	internal static AvImaging.Bitmap GetBitmapImageFromCamShapeForPdf(CAMShapeTool part, Av.PixelSize pixels, bool fill)
	{
		AvImaging.RenderTargetBitmap bitmap = null;
		try
		{
			var bounds = RectangleHelper.GetBoundingRectangle(part);
			double scale = Math.Min(pixels.Width / (bounds.Width + 10), pixels.Height / (bounds.Height + 10));
			var center = RectangleHelper.RectangleCenterPoint(bounds);
			var transform = Av.Matrix.CreateScale(scale, scale) * Av.Matrix.CreateTranslation(
				pixels.Width / 2.0 - center.X * scale, pixels.Height / 2.0 + center.Y * scale);
			var colors = new DisplayColors(Configuration.GetConfiguration());
			bitmap = new AvImaging.RenderTargetBitmap(pixels, new Av.Vector(96, 96));
			using var context = bitmap.CreateDrawingContext();
			context.FillRectangle(AvMedia.Brushes.White, new Av.Rect(pixels.ToSizeWithDpi(bitmap.Dpi)));
			using var view = context.PushTransform(transform);
			CanvasObjectDrawing.DrawCamPart(context, part,
				new AvMedia.Pen(colors.GetBrush(colors.DrawingColor), 1 / scale), fill, colors);
			return bitmap;
		}
		catch (Exception error)
		{
			bitmap?.Dispose();
			ExceptionHelper.LogError(error);
			return new AvImaging.Bitmap(ApplicationExtensions.GetPartPreviewNotAvailableFileName());
		}
	}
}
