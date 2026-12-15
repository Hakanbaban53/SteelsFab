using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFCanvas;

public class WPFStaticCanvas : ICanvas
{
	internal static Avalonia.Media.StreamGeometry ToAvaloniaPath(Geometry geometry)
	{
		var path = geometry.GetFlattenedPathGeometry();
		var result = new Avalonia.Media.StreamGeometry();
		using var context = result.Open();
		context.SetFillRule(path.FillRule == FillRule.Nonzero
			? Avalonia.Media.FillRule.NonZero : Avalonia.Media.FillRule.EvenOdd);

		Avalonia.Point ConvertPoint(Point point)
		{
			point = path.Transform?.Transform(point) ?? point;
			return new Avalonia.Point(point.X, point.Y);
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

	internal static BitmapSource ToWpfBitmap(Avalonia.Media.Imaging.Bitmap bitmap)
	{
		if (bitmap == null)
			return null;
		using var pixels = new Avalonia.Media.Imaging.WriteableBitmap(bitmap.PixelSize, bitmap.Dpi,
			Avalonia.Platform.PixelFormat.Bgra8888, Avalonia.Platform.AlphaFormat.Premul);
		using var buffer = pixels.Lock();
		bitmap.CopyPixels(buffer);
		var result = BitmapSource.Create(buffer.Size.Width, buffer.Size.Height, buffer.Dpi.X, buffer.Dpi.Y,
			PixelFormats.Pbgra32, null, buffer.Address, checked(buffer.RowBytes * buffer.Size.Height), buffer.RowBytes);
		result.Freeze();
		return result;
	}

	[CompilerGenerated]
	private sealed class Class2312
	{
		public WPFStaticCanvas wpfstaticCanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.IsSelected = false;
			idrawObject_0.Draw(wpfstaticCanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2313
	{
		public WPFStaticCanvas wpfstaticCanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.IsSelected = false;
			idrawObject_0.Draw(wpfstaticCanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2314
	{
		public WPFStaticCanvas wpfstaticCanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Draw(wpfstaticCanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2315
	{
		public WPFStaticCanvas wpfstaticCanvas_0;

		public void method_0(DimensionToolV7 dimensionToolV7_0)
		{
			dimensionToolV7_0.Draw(wpfstaticCanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2316
	{
		public List<CAMShapeTool> list_0;
	}

	[CompilerGenerated]
	private sealed class Class2317
	{
		public Class2316 class2316_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class2318
	{
		public Class2317 class2317_0;

		public Class2316 class2316_0;

		public int int_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == class2316_0.list_0[int_0].UniqueID;
			}
			return false;
		}

		public bool method_1(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
		{
			if (autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds != null)
			{
				return autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(class2316_0.list_0[int_0].UniqueID);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2319
	{
		public Class2318 class2318_0;

		public Class2317 class2317_0;

		public Class2316 class2316_0;

		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2320
	{
		public Class2319 class2319_0;

		public Class2318 class2318_0;

		public Class2317 class2317_0;

		public Class2316 class2316_0;

		public IPartInfo ipartInfo_0;

		public bool method_0(SinglePartInfo singlePartInfo_0)
		{
			return singlePartInfo_0 == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2321
	{
		public Class2318 class2318_0;

		public Class2317 class2317_0;

		public Class2316 class2316_0;

		public IPartInfo ipartInfo_0;

		public bool method_0(SinglePartInfo singlePartInfo_0)
		{
			return singlePartInfo_0 == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2322
	{
		public List<CAMShapeTool> list_0;
	}

	[CompilerGenerated]
	private sealed class Class2323
	{
		public Class2322 class2322_0;

		public int int_0;

		public bool method_0(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
		{
			if (autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds != null)
			{
				return autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(class2322_0.list_0[int_0].UniqueID);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2324
	{
		public Class2323 class2323_0;

		public Class2322 class2322_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2325
	{
		public Class2324 class2324_0;

		public Class2323 class2323_0;

		public Class2322 class2322_0;

		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2326
	{
		public Class2325 class2325_0;

		public Class2324 class2324_0;

		public Class2323 class2323_0;

		public Class2322 class2322_0;

		public IPartInfo ipartInfo_0;

		public bool method_0(SinglePartInfo singlePartInfo_0)
		{
			return singlePartInfo_0 == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2327
	{
		public Class2324 class2324_0;

		public Class2323 class2323_0;

		public Class2322 class2322_0;

		public IPartInfo ipartInfo_0;

		public bool method_0(SinglePartInfo singlePartInfo_0)
		{
			return singlePartInfo_0 == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2328
	{
		public UnitPoint unitPoint_0;

		public void method_0(DimensionToolV7 dimensionToolV7_0)
		{
			dimensionToolV7_0.MoveDimension(unitPoint_0, moveForcefully: true);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}

		public void method_2(RemnantTool remnantTool_0)
		{
			remnantTool_0.Move(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2329
	{
		public CAMShapeTool camshapeTool_0;

		public IPartInfo ipartInfo_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}

		public bool method_1(SinglePartInfo singlePartInfo_0)
		{
			return singlePartInfo_0 == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2330
	{
		public WPFCamCanvas camCanvas;

		public void method_0(DimensionToolV7 dimensionToolV7_0)
		{
			dimensionToolV7_0.Draw(camCanvas);
		}
	}

	[CompilerGenerated]
	private CoOrdinateHelper coOrdinateHelper_0;

	[CompilerGenerated]
	private RectangleF rectangleF_0;

	[CompilerGenerated]
	private CancellationToken cancellationToken_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, IDrawObject> func_2;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_3;

	[CompilerGenerated]
	private static Func<CAMShapeTool, IDrawObject> func_4;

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

	public static BitmapSource GetBitmapImageOfSheet(List<UsedPortionTool> list_0, bool bool_0, Size size_0, Size size_1)
	{
		Configuration configuration = Configuration.GetConfiguration();
		try
		{
			double num = Math.Min(size_0.Width / size_1.Width, size_0.Height / size_1.Height);
			ScaleTransform scaleTransform = new ScaleTransform();
			scaleTransform.ScaleX = num;
			scaleTransform.ScaleY = num;
			ScaleTransform currentTransform = scaleTransform;
			TranslateTransform translateTransform = new TranslateTransform();
			double num2 = 0.0;
			double num3 = size_1.Height * num;
			num2 += (size_0.Width - size_1.Width * num) / 2.0;
			num3 += (size_0.Height - size_1.Height * num) / 2.0;
			translateTransform.X = num2;
			translateTransform.Y = num3;
			DrawingVisual drawingVisual = new DrawingVisual();
			DrawingContext drawingContext_ = drawingVisual.RenderOpen();
			Display.SetDrawingContext(ref drawingContext_);
			Display.CurrentTransform = currentTransform;
			drawingContext_.PushTransform(translateTransform);
			new WPFStaticCanvas();
			Rect transformedRectangle = Display.GetTransformedRectangle(new Rect(0.0, 0.0 - size_1.Height, size_1.Width, size_1.Height), bool_2: false);
			transformedRectangle.Inflate(-0.5, -0.5);
			drawingContext_.DrawRectangle(Brushes.Transparent, new Pen(Brushes.Black, 0.5), transformedRectangle);
			Geometry geometry = new RectangleGeometry(transformedRectangle);
			if (list_0 != null)
			{
				foreach (UsedPortionTool item in list_0)
				{
					Geometry geometry2 = item.CloseShapesGeometry.Clone();
					geometry2.Transform = Display.CurrentTransform as Transform;
					geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
				}
			}
			drawingContext_.DrawGeometry(Display.SheetBackground(configuration), new Pen(Brushes.Black, 0.5), geometry);
			drawingContext_.Pop();
			Display.CurrentTransform = null;
			drawingContext_.Close();
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)Math.Round(size_0.Width), (int)Math.Round(size_0.Height), 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new BitmapImage();
		}
	}

	public static BitmapSource GetBitmapImageFromShapes(List<IDrawObject> list_0, ToolPath toolPath_0, Size size_0, RectangleF rectangleF_1)
	{
		try
		{
			Configuration configuration = Configuration.GetConfiguration();
			double num = ((configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? size_0.Width : (size_0.Width * 25.4));
			double num2 = ((configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? size_0.Height : (size_0.Height * 25.4));
			RectangleF rectangleF = new RectangleF(0.0, 0.0, rectangleF_1.Width + 6.0 * CommonConstants.MMScan, rectangleF_1.Height + 6.0 * CommonConstants.MMScan);
			double num3 = Math.Min(size_0.Width / rectangleF.Width, size_0.Height / rectangleF.Height);
			num3 = ((configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? num3 : (num3 * 25.4));
			ScaleTransform scaleTransform = new ScaleTransform();
			scaleTransform.ScaleX = num3;
			scaleTransform.ScaleY = num3;
			TranslateTransform translateTransform = new TranslateTransform();
			double num4 = (0.0 - rectangleF_1.X) * num3;
			double num5 = (rectangleF_1.Height + rectangleF_1.Y) * num3;
			num4 += (num - rectangleF_1.Width * num3) / 2.0;
			num5 += (num2 - rectangleF_1.Height * num3) / 2.0;
			translateTransform.X = num4;
			translateTransform.Y = num5;
			DrawingVisual drawingVisual = DrawShapeVisual(list_0, toolPath_0, scaleTransform, translateTransform);
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)num, (int)num2, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
		}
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

	public static BitmapSource GetBitmapImageFromShapesFor30_12(List<IDrawObject> list_0, ToolPath toolPath_0, Size size_0, RectangleF rectangleF_1)
	{
		try
		{
			RectangleF rectangleF = new RectangleF(0.0, 0.0, rectangleF_1.Width + 6.0, rectangleF_1.Height + 6.0);
			double num = Math.Min(size_0.Width / rectangleF.Width, size_0.Height / rectangleF.Height);
			ScaleTransform scaleTransform = new ScaleTransform();
			scaleTransform.ScaleX = num;
			scaleTransform.ScaleY = num;
			TranslateTransform translateTransform = new TranslateTransform();
			double num2 = (0.0 - rectangleF_1.X) * num;
			double num3 = (rectangleF_1.Height + rectangleF_1.Y) * num;
			num2 += (size_0.Width - rectangleF_1.Width * num) / 2.0;
			num3 += (size_0.Height - rectangleF_1.Height * num) / 2.0;
			translateTransform.X = num2;
			translateTransform.Y = num3;
			DrawingVisual drawingVisual = new DrawingVisual();
			DrawingContext drawingContext_ = drawingVisual.RenderOpen();
			Display.SetDrawingContext(ref drawingContext_);
			Display.CurrentTransform = scaleTransform;
			drawingContext_.PushTransform(translateTransform);
			WPFStaticCanvas wpfstaticCanvas_0 = new WPFStaticCanvas();
			list_0.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
				idrawObject_0.Draw(wpfstaticCanvas_0);
			});
			toolPath_0?.DrawLeadPoints(wpfstaticCanvas_0);
			drawingContext_.Pop();
			Display.CurrentTransform = null;
			drawingContext_.Close();
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
		}
	}

	public static BitmapSource GetBitmapImageFromShapes_OLD(IEnumerable<CAMShapeTool> ienumerable_0, ToolPath toolPath_0, Size size_0, SizeF sizeF_0, double double_0)
	{
		object obj = new object();
		lock (obj)
		{
			try
			{
				RectangleF rectangleF = new RectangleF(0.0, 0.0, sizeF_0.Width, sizeF_0.Height);
				RectangleF rectangleF2 = new RectangleF(0.0, 0.0, rectangleF.Width, rectangleF.Height);
				rectangleF2.Width /= double_0;
				rectangleF2.Height /= double_0;
				double num = Math.Min(size_0.Width / rectangleF2.Width, size_0.Height / rectangleF2.Height);
				ScaleTransform scaleTransform = new ScaleTransform();
				scaleTransform.ScaleX = num;
				scaleTransform.ScaleY = num;
				TranslateTransform translateTransform = new TranslateTransform();
				double num2 = (0.0 - rectangleF.X) * num;
				double num3 = (rectangleF.Height + rectangleF.Y) * num;
				num2 += (size_0.Width - rectangleF.Width * num) / 2.0;
				num3 += (size_0.Height - rectangleF.Height * num) / 2.0;
				translateTransform.X = num2;
				translateTransform.Y = num3;
				DrawingVisual drawingVisual = new DrawingVisual();
				using (DrawingContext drawingContext = drawingVisual.RenderOpen())
				{
					ScaleTransform scaleTransform2 = scaleTransform;
					drawingContext.PushTransform(translateTransform);
					drawingContext.DrawRectangle(Brushes.White, new Pen(Brushes.Black, 2.0), new Rect(rectangleF.X, rectangleF.Y - rectangleF.Height, rectangleF.Width, rectangleF.Height));
					foreach (CAMShapeTool item in ienumerable_0)
					{
						Brush brush = new BrushConverter().ConvertFrom(item.DrawingFillColor) as Brush;
						Geometry closeShapesGeometry = item.CloseShapesGeometry;
						if (closeShapesGeometry.Transform is TransformGroup)
						{
							(closeShapesGeometry.Transform as TransformGroup).Children[1] = scaleTransform2;
						}
						else
						{
							closeShapesGeometry.Transform = scaleTransform2;
						}
						drawingContext.DrawGeometry(brush, new Pen(Brushes.Black, 1.0), closeShapesGeometry);
						if (!item.MarkingShapesGeometry.IsEmpty())
						{
							drawingContext.DrawGeometry(null, new Pen(Brushes.Green, 1.0), item.MarkingShapesGeometry);
						}
						if (!item.OpenShapesGeometry.IsEmpty())
						{
							drawingContext.DrawGeometry(null, new Pen(Brushes.Orange, 1.0), item.OpenShapesGeometry);
						}
					}
					drawingContext.Pop();
					drawingContext.Close();
				}
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(drawingVisual);
				return renderTargetBitmap;
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
				return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
			}
		}
	}

	public static BitmapSource GetBitmapImageFromShapes(IEnumerable<CAMShapeTool> ienumerable_0, ToolPath toolPath_0, Size size_0, SizeF sizeF_0, double double_0, Dictionary<string, string> dictionary_0, double double_1)
	{
		object obj = new object();
		lock (obj)
		{
			try
			{
				RectangleF rectangleF = new RectangleF(0.0, 0.0, sizeF_0.Width, sizeF_0.Height);
				Dictionary<string, UnitPoint> dictionary = new Dictionary<string, UnitPoint>();
				RectangleF rectangleF2 = new RectangleF(0.0, 0.0, rectangleF.Width, rectangleF.Height);
				rectangleF2.Width /= double_0;
				rectangleF2.Height /= double_0;
				double num = Math.Min(size_0.Width / rectangleF2.Width, size_0.Height / rectangleF2.Height);
				ScaleTransform scaleTransform = new ScaleTransform();
				scaleTransform.ScaleX = num;
				scaleTransform.ScaleY = num;
				ScaleTransform currentTransform = scaleTransform;
				TranslateTransform translateTransform = new TranslateTransform();
				double num2 = (0.0 - rectangleF.X) * num;
				double num3 = (rectangleF.Height + rectangleF.Y) * num;
				num2 += (size_0.Width - rectangleF.Width * num) / 2.0;
				num3 += (size_0.Height - rectangleF.Height * num) / 2.0;
				translateTransform.X = num2;
				translateTransform.Y = num3;
				DrawingVisual drawingVisual = new DrawingVisual();
				DrawingContext drawingContext_ = drawingVisual.RenderOpen();
				Display.SetDrawingContext(ref drawingContext_);
				Display.CurrentTransform = currentTransform;
				drawingContext_.PushTransform(translateTransform);
				WPFStaticCanvas wPFStaticCanvas = new WPFStaticCanvas();
				Display.FillRectangle(rectangleF.X, rectangleF.Y - rectangleF.Height, rectangleF.Width, rectangleF.Height, Colors.White);
				Display.DrawRectangle(rectangleF.X, rectangleF.Y - rectangleF.Height, rectangleF.Width, rectangleF.Height, Colors.Black);
				foreach (CAMShapeTool item in ienumerable_0)
				{
					item.Draw(wPFStaticCanvas);
					dictionary.Add(item.UniqueID, item.CenterOfGravityPoint);
				}
				foreach (KeyValuePair<string, string> item2 in dictionary_0)
				{
					string[] array = item2.Key.Split(new char[1] { '~' }, StringSplitOptions.RemoveEmptyEntries);
					UnitPoint unitPoint = dictionary[array[0]];
					UnitPoint unitPoint2 = dictionary[array[1]];
					double num4 = Convert.ToDouble(item2.Value.Substring(1));
					num4 -= double_1;
					Color color_ = Color.FromRgb(0, 0, 0);
					if (item2.Value.StartsWith("M"))
					{
						if (num4 > 1.0)
						{
							color_ = Colors.OrangeRed;
						}
						else if (num4 > 0.6)
						{
							color_ = Colors.Blue;
						}
						else
						{
							color_ = ((!(num4 > 0.2)) ? Colors.Yellow : Colors.Green);
						}
					}
					else if (item2.Value.StartsWith("L"))
					{
						color_ = Colors.Red;
					}
					Display.DrawLine(unitPoint.DrawingPoint, unitPoint2.DrawingPoint, color_);
				}
				toolPath_0?.DrawLeadPoints(wPFStaticCanvas);
				drawingContext_.Pop();
				Display.CurrentTransform = null;
				drawingContext_.Close();
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(drawingVisual);
				return renderTargetBitmap;
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
				return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
			}
		}
	}

	public static BitmapSource GetBitmapImageFromShapes(IEnumerable<CAMShapeTool> ienumerable_0, ToolPath toolPath_0, Size size_0, SizeF sizeF_0, double double_0)
	{
		object obj = new object();
		lock (obj)
		{
			try
			{
				RectangleF rectangleF = new RectangleF(0.0, 0.0, sizeF_0.Width, sizeF_0.Height);
				RectangleF rectangleF2 = new RectangleF(0.0, 0.0, rectangleF.Width, rectangleF.Height);
				rectangleF2.Width /= double_0;
				rectangleF2.Height /= double_0;
				double num = Math.Min(size_0.Width / rectangleF2.Width, size_0.Height / rectangleF2.Height);
				ScaleTransform scaleTransform = new ScaleTransform();
				scaleTransform.ScaleX = num;
				scaleTransform.ScaleY = num;
				ScaleTransform currentTransform = scaleTransform;
				TranslateTransform translateTransform = new TranslateTransform();
				double num2 = (0.0 - rectangleF.X) * num;
				double num3 = (rectangleF.Height + rectangleF.Y) * num;
				num2 += (size_0.Width - rectangleF.Width * num) / 2.0;
				num3 += (size_0.Height - rectangleF.Height * num) / 2.0;
				translateTransform.X = num2;
				translateTransform.Y = num3;
				DrawingVisual drawingVisual = new DrawingVisual();
				DrawingContext drawingContext = drawingVisual.RenderOpen();
				Display.SetDrawingContext(drawingContext, bool_2: true);
				Display.CurrentTransform = currentTransform;
				drawingContext.PushTransform(translateTransform);
				WPFStaticCanvas wPFStaticCanvas = new WPFStaticCanvas();
				Display.FillRectangle(rectangleF.X, rectangleF.Y - rectangleF.Height, rectangleF.Width, rectangleF.Height, Colors.White);
				Display.DrawRectangle(rectangleF.X, rectangleF.Y - rectangleF.Height, rectangleF.Width, rectangleF.Height, Colors.Black);
				foreach (CAMShapeTool item in ienumerable_0)
				{
					item.Draw(wPFStaticCanvas);
				}
				toolPath_0?.DrawLeadPoints(wPFStaticCanvas);
				drawingContext.Pop();
				Display.CurrentTransform = null;
				Display.ReleaseDrawingContext();
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(drawingVisual);
				return renderTargetBitmap;
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
				return new BitmapImage();
			}
		}
	}

	public static BitmapSource GetBitmapImageFromShapes(IEnumerable<IDrawObject> ienumerable_0, ToolPath toolPath_0, Size size_0, SizeF sizeF_0)
	{
		try
		{
			RectangleF rectangleF = new RectangleF(0.0, 0.0, sizeF_0.Width, sizeF_0.Height);
			RectangleF rectangleF2 = new RectangleF(0.0, 0.0, rectangleF.Width + 50.0, rectangleF.Height + 50.0);
			double num = Math.Min(size_0.Width / rectangleF2.Width, size_0.Height / rectangleF2.Height);
			ScaleTransform scaleTransform = new ScaleTransform();
			scaleTransform.ScaleX = num;
			scaleTransform.ScaleY = num;
			TranslateTransform translateTransform = new TranslateTransform();
			double num2 = (0.0 - rectangleF.X) * num;
			double num3 = (rectangleF.Height + rectangleF.Y) * num;
			num2 += (size_0.Width - rectangleF.Width * num) / 2.0;
			num3 += (size_0.Height - rectangleF.Height * num) / 2.0;
			translateTransform.X = num2;
			translateTransform.Y = num3;
			DrawingVisual drawingVisual = new DrawingVisual();
			DrawingContext drawingContext_ = drawingVisual.RenderOpen();
			Display.SetDrawingContext(ref drawingContext_);
			Display.CurrentTransform = scaleTransform;
			drawingContext_.PushTransform(translateTransform);
			WPFStaticCanvas wPFStaticCanvas = new WPFStaticCanvas();
			Display.FillRectangle(rectangleF.X, rectangleF.Y - rectangleF.Height, rectangleF.Width, rectangleF.Height, Colors.White);
			Display.DrawRectangle(rectangleF.X, rectangleF.Y - rectangleF.Height, rectangleF.Width, rectangleF.Height, Colors.Black);
			if (!ienumerable_0.IsNullOrEmpty())
			{
				foreach (IDrawObject item in ienumerable_0)
				{
					item.Draw(wPFStaticCanvas);
				}
			}
			toolPath_0?.DrawLeadPoints(wPFStaticCanvas);
			drawingContext_.Pop();
			Display.CurrentTransform = null;
			drawingContext_.Close();
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
		}
	}

	public static BitmapSource GetBitmapImageFromCamShapesForPdf(List<CAMShapeTool> list_0, List<IDrawObject> list_1, ToolPath toolPath_0, RemnantTool remnantTool_0, Size size_0, SizeF sizeF_0, PdfExportSettings pdfExportSettings_0, bool bool_0)
	{
		try
		{
			double num = (bool_0 ? (100.0 * CommonConstants.MMScan) : 0.0);
			UnitPoint unitPoint_0 = Display.GetTransformedPoint(new UnitPoint(num, num));
			RectangleF rectangleF = new RectangleF(0.0, 0.0, sizeF_0.Width + num, sizeF_0.Height + num);
			list_0.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.MoveShape(unitPoint_0);
				camshapeTool_0.UpdateMeasurementsAndLocation();
			});
			if (list_1 != null && list_1.OfType<UsedPortionTool>().Count() > 0)
			{
				foreach (UsedPortionTool item in list_1.OfType<UsedPortionTool>())
				{
					item.MoveShape(unitPoint_0);
					item.UpdateMeasurementsAndLocation();
				}
			}
			remnantTool_0?.Move(unitPoint_0);
			smethod_4(unitPoint_0, toolPath_0);
			RectangleF rectangleF2 = rectangleF;
			double num2 = Math.Min(size_0.Width / rectangleF2.Width, size_0.Height / rectangleF2.Height);
			ScaleTransform scaleTransform = new ScaleTransform();
			scaleTransform.ScaleX = num2;
			scaleTransform.ScaleY = num2;
			ScaleTransform currentTransform = scaleTransform;
			TranslateTransform translateTransform = new TranslateTransform();
			double num3 = (0.0 - rectangleF.X) * num2;
			double num4 = (rectangleF.Height + rectangleF.Y) * num2;
			translateTransform.X = num3;
			translateTransform.Y = num4;
			if (num4 != 0.0 && num4 < size_0.Height)
			{
				size_0.Height = num4 + 1.0;
			}
			if (num3 != 0.0 && num3 < size_0.Width)
			{
				size_0.Width = num3 + 1.0;
			}
			DrawingVisual drawingVisual = new DrawingVisual();
			DrawingContext drawingContext_ = drawingVisual.RenderOpen();
			Display.SetDrawingContext(ref drawingContext_);
			Display.CurrentTransform = currentTransform;
			drawingContext_.DrawRectangle(Brushes.White, null, new Rect(new Point(0.0, 0.0), size_0));
			drawingContext_.PushTransform(translateTransform);
			WPFStaticCanvas wPFStaticCanvas = new WPFStaticCanvas();
			Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list_0.Distinct(new CAMShapeToolDataComparer()).ToList(), toolPath_0.ParentCamCanvas);
			RectangleF rectangleF3 = new RectangleF(num, rectangleF.Y - rectangleF.Height, sizeF_0.Width, sizeF_0.Height);
			RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(new Point(rectangleF3.X, rectangleF3.Y), new Size(rectangleF3.Width, rectangleF3.Height)));
			rectangleGeometry.Transform = Display.CurrentTransform as Transform;
			Geometry geometry = rectangleGeometry;
			if (list_1 != null && list_1.OfType<UsedPortionTool>().Count() > 0)
			{
				foreach (UsedPortionTool item2 in list_1.OfType<UsedPortionTool>())
				{
					Geometry geometry2 = item2.CloseShapesGeometry.Clone();
					geometry2.Transform = Display.CurrentTransform as Transform;
					geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
				}
			}
			drawingContext_.DrawGeometry(Brushes.White, new Pen(Brushes.Black, 1.0), geometry);
			Display.DrawRectangle(rectangleF3.X, rectangleF3.Y, rectangleF3.Width, rectangleF3.Height, Colors.Black, 1.0);
			string transparentColor = ShapeHelper.TransparentColor;
			List<string> list = new List<string>();
			int int_0;
			for (int_0 = 0; int_0 < list_0.Count; int_0++)
			{
				LeadPoint leadPoint = toolPath_0.FirstOrDefault((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == list_0[int_0].UniqueID);
				if (leadPoint == null)
				{
					List<AutoOrderedCommonCutCloseShapeLeadPoint> source = toolPath_0.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>().ToList();
					leadPoint = source.FirstOrDefault((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds != null && autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(list_0[int_0].UniqueID));
				}
				bool flag = leadPoint != null;
				if (pdfExportSettings_0.ShowOnlyLeadGeneratedParts.Value && !flag)
				{
					continue;
				}
				bool flag2 = false;
				if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
				{
					flag2 = (leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
				}
				if (flag2)
				{
					int int_1 = leadPoint.CamShape.CommoncutGroupId;
					List<CAMShapeTool> list2 = list_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CommoncutGroupId == int_1).ToList();
					for (int num5 = 0; num5 < list2.Count; num5++)
					{
						CAMShapeTool cAMShapeTool = list_0[num5];
						list.Add(cAMShapeTool.UniqueID);
						cAMShapeTool.IsSelected = false;
						if (!pdfExportSettings_0.IsFillColorAllowed)
						{
							cAMShapeTool = list_0[num5].Clone() as CAMShapeTool;
							cAMShapeTool.DrawingFillColor = transparentColor;
						}
						if (pdfExportSettings_0.IsFillColorAllowed && !flag)
						{
							Display.DrawCamShapeExtendedWithOpacity(cAMShapeTool);
						}
						else
						{
							Display.DrawCamShapeExtended(cAMShapeTool, pdfExportSettings_0.IsFillColorAllowed);
						}
						if (!pdfExportSettings_0.IsAddNumbersAllowed)
						{
							continue;
						}
						UnitPoint unitPoint_1 = cAMShapeTool.CenterOfGravityPoint;
						int num6 = -1;
						IPartInfo ipartInfo_0 = PartPanelHelper.GetPartInfoFromData(cAMShapeTool.Data as string, toolPath_0.ParentCamCanvas);
						if (!(ipartInfo_0 is SinglePartInfo) && ipartInfo_0 is CommonCutPartInfo && !(ipartInfo_0 is ConnectedPartInfo))
						{
							ipartInfo_0 = PartPanelHelper.GetSingleParts(ipartInfo_0, 1).First().Key;
						}
						if (ipartInfo_0 != null)
						{
							num6 = singlePartInfosFromCamShapes.Keys.ToList().FindIndex((SinglePartInfo singlePartInfo_0) => singlePartInfo_0 == ipartInfo_0);
						}
						if (num6 == -1)
						{
							continue;
						}
						if (cAMShapeTool.PointInObject(wPFStaticCanvas, unitPoint_1))
						{
							FormattedText formattedText = smethod_1(cAMShapeTool.BoundingBox, ref unitPoint_1, num6, pdfExportSettings_0);
							drawingContext_.DrawText(formattedText, new Point(unitPoint_1.XWhole, 0.0 - unitPoint_1.YWhole));
							continue;
						}
						RectangleF boundingBox = cAMShapeTool.BoundingBox;
						unitPoint_1 = PdfImageHelper.GetInnerPointToDrawText(cAMShapeTool, out var double_, out var double_2);
						boundingBox.Width = double_;
						boundingBox.Height = double_2;
						if (!unitPoint_1.IsEmpty)
						{
							FormattedText formattedText2 = smethod_2(boundingBox, ref unitPoint_1, num6, pdfExportSettings_0);
							drawingContext_.DrawText(formattedText2, new Point(unitPoint_1.XWhole, 0.0 - unitPoint_1.YWhole));
						}
					}
					continue;
				}
				CAMShapeTool cAMShapeTool2 = list_0[int_0];
				if (list.Contains(cAMShapeTool2.UniqueID))
				{
					continue;
				}
				cAMShapeTool2.IsSelected = false;
				if (!pdfExportSettings_0.IsFillColorAllowed)
				{
					cAMShapeTool2 = list_0[int_0].Clone() as CAMShapeTool;
					cAMShapeTool2.DrawingFillColor = transparentColor;
				}
				if (pdfExportSettings_0.IsFillColorAllowed && !flag)
				{
					Display.DrawCamShapeExtendedWithOpacity(cAMShapeTool2);
				}
				else
				{
					Display.DrawCamShapeExtended(cAMShapeTool2, pdfExportSettings_0.IsFillColorAllowed);
				}
				if (!pdfExportSettings_0.IsAddNumbersAllowed)
				{
					continue;
				}
				UnitPoint unitPoint_2 = cAMShapeTool2.CenterOfGravityPoint;
				int num7 = -1;
				IPartInfo ipartInfo_1 = PartPanelHelper.GetPartInfoFromData(cAMShapeTool2.Data as string, toolPath_0.ParentCamCanvas);
				if (!(ipartInfo_1 is SinglePartInfo) && ipartInfo_1 is CommonCutPartInfo && !(ipartInfo_1 is ConnectedPartInfo))
				{
					ipartInfo_1 = PartPanelHelper.GetSingleParts(ipartInfo_1, 1).First().Key;
				}
				if (ipartInfo_1 != null)
				{
					num7 = singlePartInfosFromCamShapes.Keys.ToList().FindIndex((SinglePartInfo singlePartInfo_0) => singlePartInfo_0 == ipartInfo_1);
				}
				if (num7 == -1)
				{
					continue;
				}
				if (cAMShapeTool2.PointInObject(wPFStaticCanvas, unitPoint_2))
				{
					FormattedText formattedText3 = smethod_1(cAMShapeTool2.BoundingBox, ref unitPoint_2, num7, pdfExportSettings_0);
					drawingContext_.DrawText(formattedText3, new Point(unitPoint_2.XWhole, 0.0 - unitPoint_2.YWhole));
					continue;
				}
				RectangleF boundingBox2 = cAMShapeTool2.BoundingBox;
				unitPoint_2 = PdfImageHelper.GetInnerPointToDrawText(cAMShapeTool2, out var double_3, out var double_4);
				boundingBox2.Width = double_3;
				boundingBox2.Height = double_4;
				if (!unitPoint_2.IsEmpty)
				{
					FormattedText formattedText4 = smethod_2(boundingBox2, ref unitPoint_2, num7, pdfExportSettings_0);
					drawingContext_.DrawText(formattedText4, new Point(unitPoint_2.XWhole, 0.0 - unitPoint_2.YWhole));
				}
			}
			if (toolPath_0 != null && pdfExportSettings_0.IsDrawToolPathAllowed)
			{
				toolPath_0.DrawLeadPoints(wPFStaticCanvas);
			}
			remnantTool_0?.Draw(wPFStaticCanvas);
			if (remnantTool_0 != null)
			{
				CloseShapeTool closeShapeTool = RemnantHelper.smethod_25(rectangleF2, ((IEnumerable<CAMShapeTool>)list_0).Select((Func<CAMShapeTool, IDrawObject>)((CAMShapeTool camshapeTool_0) => camshapeTool_0)).ToList(), remnantTool_0);
				if (closeShapeTool != null)
				{
					Geometry geometry3 = closeShapeTool.CloseShapeGeometry.Clone();
					geometry3.Transform = Display.CurrentTransform as Transform;
					geometry = Geometry.Combine(geometry, geometry3, GeometryCombineMode.Exclude, Transform.Identity);
					drawingContext_.DrawGeometry(Display.GetHatchedBrush(), new Pen(Brushes.Black, 1.0), geometry);
				}
			}
			if (bool_0)
			{
				double num8 = num / 2.0;
				UnitPoint transformedPoint = Display.GetTransformedPoint(new UnitPoint(num8, num8));
				double xWhole = transformedPoint.XWhole;
				double num9 = 0.0 - transformedPoint.YWhole;
				SolidColorBrush orange = Brushes.Orange;
				SolidColorBrush orange2 = Brushes.Orange;
				RectangleF rectangleF4 = remnantTool_0?.GetBoundingRect() ?? RectangleHelper.GetBoundingRectangle(list_0);
				double right = rectangleF4.Right;
				double bottom = rectangleF4.Bottom;
				UnitPoint unitPoint_3 = UnitPoint.Empty;
				FormattedText formattedText5 = smethod_3(rectangleF, ref unitPoint_3, right, num, pdfExportSettings_0, orange, bool_0: false);
				drawingContext_.DrawText(formattedText5, new Point(unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole));
				double num10 = num8 / 2.0;
				UnitPoint transformedPoint2 = Display.GetTransformedPoint(new UnitPoint(num10, num10));
				double xWhole2 = transformedPoint2.XWhole;
				double num11 = 0.0 - transformedPoint2.YWhole;
				if (unitPoint_3.XWhole > xWhole)
				{
					drawingContext_.DrawLine(new Pen(orange, 2.0), new Point(xWhole, num9), new Point(unitPoint_3.XWhole, num9));
					drawingContext_.DrawLine(new Pen(orange, 2.0), new Point(unitPoint_3.XWhole - xWhole2, num9 - num11), new Point(unitPoint_3.XWhole, num9));
					drawingContext_.DrawLine(new Pen(orange, 2.0), new Point(unitPoint_3.XWhole - xWhole2, num9 + num11), new Point(unitPoint_3.XWhole, num9));
				}
				FormattedText formattedText6 = smethod_3(rectangleF, ref unitPoint_3, bottom, num, pdfExportSettings_0, orange2, bool_0: true);
				if (0.0 - unitPoint_3.YWhole < num9)
				{
					drawingContext_.DrawLine(new Pen(orange2, 2.0), new Point(xWhole, num9), new Point(xWhole, 0.0 - unitPoint_3.YWhole));
					drawingContext_.DrawLine(new Pen(orange2, 2.0), new Point(xWhole - xWhole2, 0.0 - unitPoint_3.YWhole - num11), new Point(xWhole, 0.0 - unitPoint_3.YWhole));
					drawingContext_.DrawLine(new Pen(orange2, 2.0), new Point(xWhole + xWhole2, 0.0 - unitPoint_3.YWhole - num11), new Point(xWhole, 0.0 - unitPoint_3.YWhole));
				}
				double angle = -90.0;
				drawingContext_.PushTransform(new RotateTransform(angle, unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole));
				drawingContext_.DrawText(formattedText6, new Point(unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole));
			}
			ref UnitPoint reference = ref unitPoint_0;
			reference = new UnitPoint(0.0 - unitPoint_0.XWhole, 0.0 - unitPoint_0.YWhole);
			list_0.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.MoveShape(unitPoint_0);
				camshapeTool_0.UpdateMeasurementsAndLocation();
			});
			if (list_1 != null && list_1.OfType<UsedPortionTool>().Count() > 0)
			{
				foreach (UsedPortionTool item3 in list_1.OfType<UsedPortionTool>())
				{
					item3.MoveShape(unitPoint_0);
					item3.UpdateMeasurementsAndLocation();
				}
			}
			remnantTool_0?.Move(unitPoint_0);
			smethod_4(unitPoint_0, toolPath_0);
			drawingContext_.Pop();
			Display.CurrentTransform = null;
			drawingContext_.Close();
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
		}
	}

	public static BitmapSource GetBitmapImageFromCamShapesForPdf(WPFCamCanvas wpfcamCanvas_0, Size size_0, SizeF sizeF_0, PdfExportSettings pdfExportSettings_0, bool bool_0)
	{
		bool flag = false;
		UnitPoint unitPoint = UnitPoint.Empty;
		try
		{
			UnitPoint originPoint = wpfcamCanvas_0.OriginPoint;
			List<CAMShapeTool> list_0 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList();
			List<IDrawObject> informerDrawingObjects = wpfcamCanvas_0.DataModel.InformerDrawingObjects;
			ToolPath toolPath = wpfcamCanvas_0.ToolPath;
			List<RemnantTool> remnantShapes = wpfcamCanvas_0.RemnantShapes;
			_ = wpfcamCanvas_0.StockSheetId;
			double num = (bool_0 ? (100.0 * CommonConstants.MMScan) : 0.0);
			unitPoint = Display.GetTransformedPoint(new UnitPoint(num, num));
			RectangleF rectangleF = new RectangleF(0.0, 0.0, sizeF_0.Width + num, sizeF_0.Height + num);
			smethod_0(wpfcamCanvas_0, unitPoint);
			originPoint += unitPoint;
			flag = true;
			RectangleF rectangleF2 = rectangleF;
			double num2 = Math.Min(size_0.Width / rectangleF2.Width, size_0.Height / rectangleF2.Height);
			ScaleTransform scaleTransform = new ScaleTransform();
			scaleTransform.ScaleX = num2;
			scaleTransform.ScaleY = num2;
			ScaleTransform currentTransform = scaleTransform;
			TranslateTransform translateTransform = new TranslateTransform();
			double num3 = (0.0 - rectangleF.X) * num2;
			double num4 = (rectangleF.Height + rectangleF.Y) * num2;
			translateTransform.X = num3;
			translateTransform.Y = num4;
			if (num4 != 0.0 && num4 < size_0.Height)
			{
				size_0.Height = num4 + 1.0;
			}
			if (num3 != 0.0 && num3 < size_0.Width)
			{
				size_0.Width = num3 + 1.0;
			}
			DrawingVisual drawingVisual = new DrawingVisual();
			DrawingContext drawingContext_ = drawingVisual.RenderOpen();
			Display.SetDrawingContext(ref drawingContext_);
			Display.CurrentTransform = currentTransform;
			drawingContext_.DrawRectangle(Brushes.White, null, new Rect(new Point(0.0, 0.0), size_0));
			drawingContext_.PushTransform(translateTransform);
			WPFStaticCanvas wPFStaticCanvas = new WPFStaticCanvas();
			Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list_0.Distinct(new CAMShapeToolDataComparer()).ToList(), toolPath.ParentCamCanvas);
			RectangleF rectangleF3 = new RectangleF(num, rectangleF.Y - rectangleF.Height, sizeF_0.Width, sizeF_0.Height);
			RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(new Point(rectangleF3.X, rectangleF3.Y), new Size(rectangleF3.Width, rectangleF3.Height)));
			rectangleGeometry.Transform = Display.CurrentTransform as Transform;
			Geometry geometry = rectangleGeometry;
			List<UsedPortionTool> list = null;
			if (informerDrawingObjects != null && informerDrawingObjects.OfType<UsedPortionTool>().Count() > 0)
			{
				list = informerDrawingObjects.Cast<UsedPortionTool>().ToList();
				foreach (UsedPortionTool item in list)
				{
					Geometry geometry2 = item.CloseShapesGeometry.Clone();
					geometry2.Transform = Display.CurrentTransform as Transform;
					geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
				}
			}
			drawingContext_.DrawGeometry(Brushes.White, new Pen(Brushes.Black, 1.0), geometry);
			Display.DrawRectangle(rectangleF3.X, rectangleF3.Y, rectangleF3.Width, rectangleF3.Height, Colors.Black, 1.0);
			if (remnantShapes != null)
			{
				foreach (RemnantTool item2 in remnantShapes)
				{
					if (item2 != null && item2.IsValidRemnant)
					{
						item2.Draw(wPFStaticCanvas);
					}
				}
				RectangleF rectangleF4 = new RectangleF(num, num, sizeF_0.Width, sizeF_0.Height);
				List<RemnantHelper.Class2260> list2 = RemnantHelper.smethod_19(rectangleF4, list_0.Cast<CAMShapeTool>().ToList(), remnantShapes, list);
				if (list2 != null)
				{
					foreach (RemnantHelper.Class2260 item3 in list2)
					{
						Geometry geometry3 = item3.CloseShapeTool_0.CloseShapeGeometry.Clone();
						geometry3.Transform = Display.CurrentTransform as Transform;
						if (!list.IsNullOrEmpty())
						{
							foreach (UsedPortionTool item4 in list)
							{
								Geometry geometry4 = item4.CloseShapesGeometry.Clone();
								geometry4.Transform = Display.CurrentTransform as Transform;
								IntersectionDetail intersectionDetail = geometry4.FillContainsWithDetail(geometry3);
								if (intersectionDetail == IntersectionDetail.FullyInside)
								{
									geometry3 = Geometry.Combine(geometry3, geometry4, GeometryCombineMode.Exclude, Transform.Identity);
								}
							}
						}
						drawingContext_.DrawGeometry(Display.GetHatchedBrush(), new Pen(Brushes.Black, 1.0), geometry3);
					}
				}
			}
			string transparentColor = ShapeHelper.TransparentColor;
			List<string> list3 = new List<string>();
			int int_0;
			for (int_0 = 0; int_0 < list_0.Count; int_0++)
			{
				CAMShapeTool camshapeTool_0 = list_0[int_0];
				if (list3.Contains(camshapeTool_0.UniqueID))
				{
					continue;
				}
				LeadPoint leadPoint = toolPath.FirstOrDefault((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID);
				if (leadPoint == null)
				{
					List<AutoOrderedCommonCutCloseShapeLeadPoint> source = toolPath.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>().ToList();
					leadPoint = source.FirstOrDefault((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds != null && autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(list_0[int_0].UniqueID));
				}
				bool flag2 = leadPoint != null;
				if (pdfExportSettings_0.ShowOnlyLeadGeneratedParts.Value && !flag2)
				{
					continue;
				}
				bool flag3 = false;
				if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
				{
					flag3 = (leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
				}
				if (flag3)
				{
					int int_1 = leadPoint.CamShape.CommoncutGroupId;
					List<CAMShapeTool> list4 = list_0.Where((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.CommoncutGroupId == int_1).ToList();
					for (int num5 = 0; num5 < list4.Count; num5++)
					{
						CAMShapeTool cAMShapeTool = list4[num5];
						cAMShapeTool.IsSelected = false;
						list3.Add(cAMShapeTool.UniqueID);
						if (!pdfExportSettings_0.IsFillColorAllowed)
						{
							cAMShapeTool = cAMShapeTool.Clone() as CAMShapeTool;
							cAMShapeTool.DrawingFillColor = transparentColor;
						}
						if (pdfExportSettings_0.IsFillColorAllowed && !flag2)
						{
							Display.DrawCamShapeExtendedWithOpacity(cAMShapeTool);
						}
						else
						{
							Display.DrawCamShapeExtended(cAMShapeTool, pdfExportSettings_0.IsFillColorAllowed);
						}
						if (!pdfExportSettings_0.IsAddNumbersAllowed)
						{
							continue;
						}
						UnitPoint unitPoint_ = cAMShapeTool.CenterOfGravityPoint;
						int num6 = -1;
						IPartInfo ipartInfo_0 = PartPanelHelper.GetPartInfoFromData(cAMShapeTool.Data as string, toolPath.ParentCamCanvas);
						if (!(ipartInfo_0 is SinglePartInfo) && ipartInfo_0 is CommonCutPartInfo && !(ipartInfo_0 is ConnectedPartInfo))
						{
							ipartInfo_0 = PartPanelHelper.GetSingleParts(ipartInfo_0, 1).First().Key;
						}
						if (ipartInfo_0 != null)
						{
							num6 = singlePartInfosFromCamShapes.Keys.ToList().FindIndex((SinglePartInfo singlePartInfo_0) => singlePartInfo_0 == ipartInfo_0);
						}
						if (num6 == -1)
						{
							continue;
						}
						if (cAMShapeTool.PointInObject(wPFStaticCanvas, unitPoint_))
						{
							FormattedText formattedText = smethod_1(cAMShapeTool.BoundingBox, ref unitPoint_, num6, pdfExportSettings_0);
							drawingContext_.DrawText(formattedText, new Point(unitPoint_.XWhole, 0.0 - unitPoint_.YWhole));
						}
						else
						{
							RectangleF boundingBox = cAMShapeTool.BoundingBox;
							unitPoint_ = PdfImageHelper.GetInnerPointToDrawText(cAMShapeTool, out var double_, out var double_2);
							boundingBox.Width = double_;
							boundingBox.Height = double_2;
							if (!unitPoint_.IsEmpty)
							{
								FormattedText formattedText2 = smethod_2(boundingBox, ref unitPoint_, num6, pdfExportSettings_0);
								drawingContext_.DrawText(formattedText2, new Point(unitPoint_.XWhole, 0.0 - unitPoint_.YWhole));
							}
						}
						smethod_5(wpfcamCanvas_0, cAMShapeTool);
					}
					continue;
				}
				CAMShapeTool cAMShapeTool2 = list_0[int_0];
				if (list3.Contains(cAMShapeTool2.UniqueID))
				{
					continue;
				}
				cAMShapeTool2.IsSelected = false;
				if (!pdfExportSettings_0.IsFillColorAllowed)
				{
					cAMShapeTool2 = list_0[int_0].Clone() as CAMShapeTool;
					cAMShapeTool2.DrawingFillColor = transparentColor;
				}
				if (pdfExportSettings_0.IsFillColorAllowed && !flag2)
				{
					Display.DrawCamShapeExtendedWithOpacity(cAMShapeTool2);
				}
				else
				{
					Display.DrawCamShapeExtended(cAMShapeTool2, pdfExportSettings_0.IsFillColorAllowed);
				}
				if (!pdfExportSettings_0.IsAddNumbersAllowed)
				{
					continue;
				}
				UnitPoint unitPoint_2 = cAMShapeTool2.CenterOfGravityPoint;
				int num7 = -1;
				IPartInfo ipartInfo_1 = PartPanelHelper.GetPartInfoFromData(cAMShapeTool2.Data as string, toolPath.ParentCamCanvas);
				if (!(ipartInfo_1 is SinglePartInfo) && ipartInfo_1 is CommonCutPartInfo && !(ipartInfo_1 is ConnectedPartInfo))
				{
					ipartInfo_1 = PartPanelHelper.GetSingleParts(ipartInfo_1, 1).First().Key;
				}
				if (ipartInfo_1 != null)
				{
					num7 = singlePartInfosFromCamShapes.Keys.ToList().FindIndex((SinglePartInfo singlePartInfo_0) => singlePartInfo_0 == ipartInfo_1);
				}
				if (num7 == -1)
				{
					continue;
				}
				if (cAMShapeTool2.PointInObject(wPFStaticCanvas, unitPoint_2))
				{
					FormattedText formattedText3 = smethod_1(cAMShapeTool2.BoundingBox, ref unitPoint_2, num7, pdfExportSettings_0);
					drawingContext_.DrawText(formattedText3, new Point(unitPoint_2.XWhole, 0.0 - unitPoint_2.YWhole));
				}
				else
				{
					RectangleF boundingBox2 = cAMShapeTool2.BoundingBox;
					unitPoint_2 = PdfImageHelper.GetInnerPointToDrawText(cAMShapeTool2, out var double_3, out var double_4);
					boundingBox2.Width = double_3;
					boundingBox2.Height = double_4;
					if (!unitPoint_2.IsEmpty)
					{
						FormattedText formattedText4 = smethod_2(boundingBox2, ref unitPoint_2, num7, pdfExportSettings_0);
						drawingContext_.DrawText(formattedText4, new Point(unitPoint_2.XWhole, 0.0 - unitPoint_2.YWhole));
					}
				}
				smethod_5(wpfcamCanvas_0, cAMShapeTool2);
			}
			if (toolPath != null && pdfExportSettings_0.IsDrawToolPathAllowed)
			{
				toolPath.DrawLeadPoints(wPFStaticCanvas);
			}
			new OriginSnapPoint(wpfcamCanvas_0, originPoint).DrawGeometry(CommonEnums.eDrawingColorType.OriginPointColor, wpfcamCanvas_0, bool_1: false);
			if (bool_0)
			{
				double num8 = num / 2.0;
				UnitPoint transformedPoint = Display.GetTransformedPoint(new UnitPoint(num8, num8));
				double xWhole = transformedPoint.XWhole;
				double num9 = 0.0 - transformedPoint.YWhole;
				SolidColorBrush black = Brushes.Black;
				SolidColorBrush black2 = Brushes.Black;
				RectangleF rectangleF5 = RectangleF.Empty;
				if (remnantShapes == null)
				{
					RectangleHelper.GetBoundingRectangle(list_0);
				}
				else
				{
					foreach (RemnantTool item5 in remnantShapes)
					{
						if (rectangleF5 == RectangleF.Empty)
						{
							rectangleF5 = item5.GetBoundingRect();
						}
						else
						{
							RectangleF.Union(rectangleF5, item5.GetBoundingRect());
						}
					}
				}
				double right = rectangleF5.Right;
				double bottom = rectangleF5.Bottom;
				UnitPoint unitPoint_3 = UnitPoint.Empty;
				FormattedText formattedText5 = smethod_3(rectangleF, ref unitPoint_3, right, num, pdfExportSettings_0, black, bool_0: false);
				drawingContext_.DrawText(formattedText5, new Point(unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole));
				double num10 = num8 / 2.0;
				UnitPoint transformedPoint2 = Display.GetTransformedPoint(new UnitPoint(num10, num10));
				double xWhole2 = transformedPoint2.XWhole;
				double num11 = 0.0 - transformedPoint2.YWhole;
				if (unitPoint_3.XWhole > xWhole)
				{
					drawingContext_.DrawLine(new Pen(black, 2.0), new Point(xWhole, num9), new Point(unitPoint_3.XWhole, num9));
					drawingContext_.DrawLine(new Pen(black, 2.0), new Point(unitPoint_3.XWhole - xWhole2, num9 - num11), new Point(unitPoint_3.XWhole, num9));
					drawingContext_.DrawLine(new Pen(black, 2.0), new Point(unitPoint_3.XWhole - xWhole2, num9 + num11), new Point(unitPoint_3.XWhole, num9));
				}
				FormattedText formattedText6 = smethod_3(rectangleF, ref unitPoint_3, bottom, num, pdfExportSettings_0, black2, bool_0: true);
				if (0.0 - unitPoint_3.YWhole < num9)
				{
					drawingContext_.DrawLine(new Pen(black2, 2.0), new Point(xWhole, num9), new Point(xWhole, 0.0 - unitPoint_3.YWhole));
					drawingContext_.DrawLine(new Pen(black2, 2.0), new Point(xWhole - xWhole2, 0.0 - unitPoint_3.YWhole - num11), new Point(xWhole, 0.0 - unitPoint_3.YWhole));
					drawingContext_.DrawLine(new Pen(black2, 2.0), new Point(xWhole + xWhole2, 0.0 - unitPoint_3.YWhole - num11), new Point(xWhole, 0.0 - unitPoint_3.YWhole));
				}
				double angle = -90.0;
				drawingContext_.PushTransform(new RotateTransform(angle, unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole));
				drawingContext_.DrawText(formattedText6, new Point(unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole));
			}
			UnitPoint unitPoint_4 = new UnitPoint(0.0 - unitPoint.XWhole, 0.0 - unitPoint.YWhole);
			smethod_0(wpfcamCanvas_0, unitPoint_4);
			flag = false;
			drawingContext_.Pop();
			Display.CurrentTransform = null;
			drawingContext_.Close();
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			if (flag && !unitPoint.IsEmpty)
			{
				smethod_0(wpfcamCanvas_0, new UnitPoint(0.0 - unitPoint.XWhole, 0.0 - unitPoint.YWhole));
				flag = false;
			}
			ExceptionHelper.LogError(exception_);
			return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
		}
	}

	private static void smethod_0(WPFCamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0)
	{
		List<CAMShapeTool> list = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList();
		List<IDrawObject> informerDrawingObjects = wpfcamCanvas_0.DataModel.InformerDrawingObjects;
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		List<RemnantTool> remnantShapes = wpfcamCanvas_0.RemnantShapes;
		wpfcamCanvas_0.DataModel.DimensionLayer.Objects.Cast<DimensionToolV7>().ToList().ForEach((DimensionToolV7 dimensionToolV7_0) =>
		{
			dimensionToolV7_0.MoveDimension(unitPoint_0, moveForcefully: true);
		});
		list.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.MoveShape(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		if (informerDrawingObjects != null && informerDrawingObjects.OfType<UsedPortionTool>().Count() > 0)
		{
			foreach (UsedPortionTool item in informerDrawingObjects.OfType<UsedPortionTool>())
			{
				item.MoveShape(unitPoint_0);
				item.UpdateMeasurementsAndLocation();
			}
		}
		remnantShapes?.ForEach((RemnantTool remnantTool_0) =>
		{
			remnantTool_0.Move(unitPoint_0);
		});
		smethod_4(unitPoint_0, toolPath);
	}

	public static BitmapSource GetBitmapImageFromCamShapesForPdf_Back13Nov2014(List<CAMShapeTool> list_0, List<IDrawObject> list_1, ToolPath toolPath_0, RemnantTool remnantTool_0, Size size_0, SizeF sizeF_0, PdfExportSettings pdfExportSettings_0)
	{
		try
		{
			RectangleF rectangleF = new RectangleF(0.0, 0.0, sizeF_0.Width, sizeF_0.Height);
			RectangleF rectangleF2 = rectangleF;
			double num = Math.Min(size_0.Width / rectangleF2.Width, size_0.Height / rectangleF2.Height);
			ScaleTransform scaleTransform = new ScaleTransform();
			scaleTransform.ScaleX = num;
			scaleTransform.ScaleY = num;
			ScaleTransform currentTransform = scaleTransform;
			TranslateTransform translateTransform = new TranslateTransform();
			double num2 = (0.0 - rectangleF.X) * num;
			double num3 = (rectangleF.Height + rectangleF.Y) * num;
			translateTransform.X = num2;
			translateTransform.Y = num3;
			if (num3 != 0.0 && num3 < size_0.Height)
			{
				size_0.Height = num3 + 1.0;
			}
			if (num2 != 0.0 && num2 < size_0.Width)
			{
				size_0.Width = num2 + 1.0;
			}
			DrawingVisual drawingVisual = new DrawingVisual();
			DrawingContext drawingContext_ = drawingVisual.RenderOpen();
			Display.SetDrawingContext(ref drawingContext_);
			Display.CurrentTransform = currentTransform;
			drawingContext_.DrawRectangle(Brushes.White, null, new Rect(new Point(0.0, 0.0), size_0));
			drawingContext_.PushTransform(translateTransform);
			WPFStaticCanvas wPFStaticCanvas = new WPFStaticCanvas();
			Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list_0.Distinct(new CAMShapeToolDataComparer()).ToList(), toolPath_0.ParentCamCanvas);
			RectangleF rectangleF3 = new RectangleF(rectangleF.X, rectangleF.Y - rectangleF.Height, rectangleF.Width, rectangleF.Height);
			RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(new Point(rectangleF3.X, rectangleF3.Y), new Size(rectangleF3.Width, rectangleF3.Height)));
			rectangleGeometry.Transform = Display.CurrentTransform as Transform;
			Geometry geometry = rectangleGeometry;
			if (list_1 != null && list_1.OfType<UsedPortionTool>().Count() > 0)
			{
				foreach (UsedPortionTool item in list_1.OfType<UsedPortionTool>())
				{
					Geometry geometry2 = item.CloseShapesGeometry.Clone();
					geometry2.Transform = Display.CurrentTransform as Transform;
					geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
				}
			}
			drawingContext_.DrawGeometry(Brushes.White, new Pen(Brushes.Black, 1.0), geometry);
			Display.DrawRectangle(rectangleF3.X, rectangleF3.Y, rectangleF3.Width, rectangleF3.Height, Colors.Black, 1.0);
			string transparentColor = ShapeHelper.TransparentColor;
			for (int i = 0; i < list_0.Count; i++)
			{
				CAMShapeTool camshapeTool_0 = list_0[i];
				bool flag = true;
				LeadPoint leadPoint = toolPath_0.FirstOrDefault((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID);
				flag = leadPoint != null;
				if (pdfExportSettings_0.ShowOnlyLeadGeneratedParts.Value && !flag)
				{
					continue;
				}
				camshapeTool_0.IsSelected = false;
				if (!pdfExportSettings_0.IsFillColorAllowed)
				{
					camshapeTool_0 = list_0[i].Clone() as CAMShapeTool;
					camshapeTool_0.DrawingFillColor = transparentColor;
				}
				if (pdfExportSettings_0.IsFillColorAllowed && !flag)
				{
					Display.DrawCamShapeExtendedWithOpacity(camshapeTool_0);
				}
				else
				{
					Display.DrawCamShapeExtended(camshapeTool_0, pdfExportSettings_0.IsFillColorAllowed);
				}
				if (!pdfExportSettings_0.IsAddNumbersAllowed)
				{
					continue;
				}
				UnitPoint unitPoint_ = camshapeTool_0.CenterOfGravityPoint;
				int num4 = -1;
				IPartInfo ipartInfo_0 = PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data as string, toolPath_0.ParentCamCanvas);
				if (!(ipartInfo_0 is SinglePartInfo) && ipartInfo_0 is CommonCutPartInfo && !(ipartInfo_0 is ConnectedPartInfo))
				{
					ipartInfo_0 = PartPanelHelper.GetSingleParts(ipartInfo_0, 1).First().Key;
				}
				if (ipartInfo_0 != null)
				{
					num4 = singlePartInfosFromCamShapes.Keys.ToList().FindIndex((SinglePartInfo singlePartInfo_0) => singlePartInfo_0 == ipartInfo_0);
				}
				if (num4 == -1)
				{
					continue;
				}
				if (camshapeTool_0.PointInObject(wPFStaticCanvas, unitPoint_))
				{
					FormattedText formattedText = smethod_1(camshapeTool_0.BoundingBox, ref unitPoint_, num4, pdfExportSettings_0);
					drawingContext_.DrawText(formattedText, new Point(unitPoint_.XWhole, 0.0 - unitPoint_.YWhole));
					continue;
				}
				RectangleF boundingBox = camshapeTool_0.BoundingBox;
				unitPoint_ = PdfImageHelper.GetInnerPointToDrawText(camshapeTool_0, out var double_, out var double_2);
				boundingBox.Width = double_;
				boundingBox.Height = double_2;
				if (!unitPoint_.IsEmpty)
				{
					FormattedText formattedText2 = smethod_2(boundingBox, ref unitPoint_, num4, pdfExportSettings_0);
					drawingContext_.DrawText(formattedText2, new Point(unitPoint_.XWhole, 0.0 - unitPoint_.YWhole));
				}
			}
			if (toolPath_0 != null && pdfExportSettings_0.IsDrawToolPathAllowed)
			{
				toolPath_0.DrawLeadPoints(wPFStaticCanvas);
			}
			remnantTool_0?.Draw(wPFStaticCanvas);
			if (remnantTool_0 != null)
			{
				CloseShapeTool closeShapeTool = RemnantHelper.smethod_25(rectangleF2, ((IEnumerable<CAMShapeTool>)list_0).Select((Func<CAMShapeTool, IDrawObject>)((CAMShapeTool result) => result)).ToList(), remnantTool_0);
				if (closeShapeTool != null)
				{
					Geometry geometry3 = closeShapeTool.CloseShapeGeometry.Clone();
					geometry3.Transform = Display.CurrentTransform as Transform;
					geometry = Geometry.Combine(geometry, geometry3, GeometryCombineMode.Exclude, Transform.Identity);
					drawingContext_.DrawGeometry(Display.GetHatchedBrush(), new Pen(Brushes.Black, 1.0), geometry);
				}
			}
			drawingContext_.Pop();
			Display.CurrentTransform = null;
			drawingContext_.Close();
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
		}
	}

	private static FormattedText smethod_1(RectangleF rectangleF_1, ref UnitPoint unitPoint_0, int int_0, PdfExportSettings pdfExportSettings_0)
	{
		FormattedText formattedText = new FormattedText((int_0 + 1).ToString(), Thread.CurrentThread.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Verdana"), 22.0, new SolidColorBrush(pdfExportSettings_0.NumbersFillColor), 1.0);
		if (Display.GetTransformedRectangle(rectangleF_1, bool_2: false).Area() < new RectangleF(0.0, 0.0, formattedText.Width, formattedText.Height).Area())
		{
			RectangleF transformedRectangle = Display.GetTransformedRectangle(rectangleF_1, bool_2: false);
			double emSize = Math.Min(transformedRectangle.Height, transformedRectangle.Width) * 0.8;
			formattedText = new FormattedText((int_0 + 1).ToString(), Thread.CurrentThread.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Verdana"), emSize, new SolidColorBrush(pdfExportSettings_0.NumbersFillColor), 1.0);
		}
		UnitPoint transformedPoint = Display.GetTransformedPoint(unitPoint_0);
		transformedPoint.XWhole -= formattedText.Width / 2.0;
		transformedPoint.YWhole += formattedText.Height / 2.0;
		unitPoint_0 = transformedPoint;
		return formattedText;
	}

	private static FormattedText smethod_2(RectangleF rectangleF_1, ref UnitPoint unitPoint_0, int int_0, PdfExportSettings pdfExportSettings_0)
	{
		FormattedText formattedText = new FormattedText((int_0 + 1).ToString(), Thread.CurrentThread.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Verdana"), 22.0, new SolidColorBrush(pdfExportSettings_0.NumbersFillColor), 1.0);
		bool flag = false;
		RectangleF transformedRectangle = Display.GetTransformedRectangle(rectangleF_1, bool_2: false);
		if (transformedRectangle.Height < transformedRectangle.Width)
		{
			if (transformedRectangle.Height < formattedText.Height)
			{
				flag = true;
			}
		}
		else if (transformedRectangle.Width < formattedText.Width)
		{
			flag = true;
		}
		if (flag)
		{
			RectangleF transformedRectangle2 = Display.GetTransformedRectangle(rectangleF_1, bool_2: false);
			double emSize = Math.Min(transformedRectangle2.Height, transformedRectangle2.Width) * 0.8;
			formattedText = new FormattedText((int_0 + 1).ToString(), Thread.CurrentThread.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Verdana"), emSize, new SolidColorBrush(pdfExportSettings_0.NumbersFillColor), 1.0);
		}
		UnitPoint transformedPoint = Display.GetTransformedPoint(unitPoint_0);
		transformedPoint.XWhole -= formattedText.Width / 2.0;
		transformedPoint.YWhole += formattedText.Height / 2.0;
		unitPoint_0 = transformedPoint;
		return formattedText;
	}

	private static FormattedText smethod_3(RectangleF rectangleF_1, ref UnitPoint unitPoint_0, double double_0, double double_1, PdfExportSettings pdfExportSettings_0, Brush brush_0, bool bool_0)
	{
		double value = double_0 - double_1;
		string arg = ReportHelper.AppendUnit(Math.Round(value, 2).ToString());
		if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
		{
			arg = ReportHelper.AppendUnit(Math.Round(value, 1).ToString());
		}
		string textToFormat = string.Format(" {0} : {1}", CommonFunction.GetUIMessage("LENGTH"), arg);
		if (bool_0)
		{
			textToFormat = string.Format(" {0} : {1}", CommonFunction.GetUIMessage("WIDTH"), arg);
		}
		double num = 5.0 * CommonConstants.MMScan;
		UnitPoint transformedPoint = Display.GetTransformedPoint(new UnitPoint(double_1, double_1));
		double num2 = double_1 / 2.0;
		UnitPoint transformedPoint2 = Display.GetTransformedPoint(new UnitPoint(num2, num2));
		FormattedText formattedText = new FormattedText(textToFormat, Thread.CurrentThread.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Verdana"), transformedPoint2.X, brush_0, 1.0);
		double num3 = rectangleF_1.Width - double_1 * 1.2;
		if (num3 < 0.0)
		{
			num3 = rectangleF_1.Width - double_1;
		}
		double num4 = rectangleF_1.Height - double_1 * 1.2;
		if (num4 < 0.0)
		{
			num4 = rectangleF_1.Height - double_1;
		}
		RectangleF gparam_ = new RectangleF(rectangleF_1.Location, new SizeF(num3, num4));
		RectangleF transformedRectangle = Display.GetTransformedRectangle(gparam_, bool_2: false);
		if (bool_0 && transformedRectangle.Height < formattedText.Width)
		{
			num2 *= transformedRectangle.Height / formattedText.Width;
			transformedPoint2 = Display.GetTransformedPoint(new UnitPoint(num2, num2));
			formattedText = new FormattedText(textToFormat, Thread.CurrentThread.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Verdana"), transformedPoint2.X, brush_0, 1.0);
		}
		else if (transformedRectangle.Width < formattedText.Width)
		{
			num2 *= transformedRectangle.Width / formattedText.Width;
			transformedPoint2 = Display.GetTransformedPoint(new UnitPoint(num2, num2));
			formattedText = new FormattedText(textToFormat, Thread.CurrentThread.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Verdana"), transformedPoint2.X, brush_0, 1.0);
		}
		unitPoint_0 = new UnitPoint(double_0, num);
		if (bool_0)
		{
			unitPoint_0 = (unitPoint_0 = new UnitPoint(rectangleF_1.Left - num, double_0));
		}
		UnitPoint transformedPoint3 = Display.GetTransformedPoint(unitPoint_0);
		RectangleF transformedRectangle2 = Display.GetTransformedRectangle(rectangleF_1, bool_2: false);
		if (bool_0)
		{
			transformedPoint3.XWhole = transformedPoint.X / 2.0 - formattedText.Height / 2.0;
			if (transformedPoint3.Y + formattedText.Width > transformedRectangle2.Bottom)
			{
				transformedPoint3.Y = transformedRectangle2.Bottom - formattedText.Width;
			}
		}
		else
		{
			transformedPoint3.YWhole = transformedPoint.Y / 2.0 + formattedText.Height / 2.0;
		}
		if (!bool_0 && transformedPoint3.X + formattedText.Width > transformedRectangle2.Right)
		{
			transformedPoint3.X = transformedRectangle2.Right - formattedText.Width;
		}
		if (!bool_0 && transformedPoint3.X < double_1)
		{
			transformedPoint3.X = transformedPoint.X + transformedPoint.X / 2.0;
		}
		if (bool_0 && transformedPoint3.Y < double_1)
		{
			transformedPoint3.Y = transformedPoint.Y + transformedPoint.Y / 2.0;
		}
		unitPoint_0 = transformedPoint3;
		return formattedText;
	}

	public static BitmapSource GetBitmapImageFromCamShapeForPdf(CAMShapeTool camshapeTool_0, Size size_0, bool bool_0)
	{
		try
		{
			RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(camshapeTool_0);
			RectangleF rectangleF = new RectangleF(0.0, 0.0, boundingRectangle.Width + 10.0, boundingRectangle.Height + 10.0);
			double num = Math.Min(size_0.Width / rectangleF.Width, size_0.Height / rectangleF.Height);
			ScaleTransform scaleTransform = new ScaleTransform();
			scaleTransform.ScaleX = num;
			scaleTransform.ScaleY = num;
			ScaleTransform currentTransform = scaleTransform;
			TranslateTransform translateTransform = new TranslateTransform();
			double num2 = (0.0 - boundingRectangle.X) * num;
			double num3 = (boundingRectangle.Height + boundingRectangle.Y) * num;
			num2 += (size_0.Width - boundingRectangle.Width * num) / 2.0;
			num3 += (size_0.Height - boundingRectangle.Height * num) / 2.0;
			translateTransform.X = num2;
			translateTransform.Y = num3;
			DrawingVisual drawingVisual = new DrawingVisual();
			DrawingContext drawingContext_ = drawingVisual.RenderOpen();
			Display.SetDrawingContext(ref drawingContext_);
			drawingContext_.DrawRectangle(Brushes.White, null, new Rect(new Point(0.0, 0.0), size_0));
			Display.CurrentTransform = currentTransform;
			drawingContext_.PushTransform(translateTransform);
			camshapeTool_0.IsSelected = false;
			Display.DrawCamShapeExtended(camshapeTool_0, bool_0);
			drawingContext_.Pop();
			Display.CurrentTransform = null;
			drawingContext_.Close();
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size_0.Width, (int)size_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new BitmapImage(ApplicationExtensions.GetPartPreviewNotAvailableURI());
		}
	}

	private static void smethod_4(UnitPoint unitPoint_0, ToolPath toolPath_0)
	{
		for (int i = 0; i < toolPath_0.Count; i++)
		{
			toolPath_0[i].Move(unitPoint_0);
		}
		toolPath_0.UpdateToolPathDrawing();
	}

	private static void smethod_5(WPFCamCanvas wpfcamCanvas_0, IDrawObject idrawObject_0)
	{
		List<DimensionToolV7> list = DimensionHelper.FindAssociatedDimensions(wpfcamCanvas_0, idrawObject_0);
		if (!list.IsNullOrEmpty())
		{
			list.ForEach((DimensionToolV7 dimensionToolV7_0) =>
			{
				dimensionToolV7_0.Draw(wpfcamCanvas_0);
			});
		}
	}

	[CompilerGenerated]
	private static bool smethod_6(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_7(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is UsedPortionTool;
	}

	[CompilerGenerated]
	private static bool smethod_8(LeadPoint leadPoint_0)
	{
		if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			return (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_9(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0;
	}

	[CompilerGenerated]
	private static bool smethod_10(LeadPoint leadPoint_0)
	{
		if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			return (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_11(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0;
	}
}
