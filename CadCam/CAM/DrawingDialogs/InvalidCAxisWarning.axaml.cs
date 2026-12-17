using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.DrawingDialogs;

internal partial class InvalidCAxisWarning : UserControl
{
	private readonly bool fillShape;
	private readonly CAMShapeTool original;
	private readonly CAMShapeTool rotated;

	internal string Title => (string)Resources["Warning"];
	internal event Action Finished;

	internal InvalidCAxisWarning(bool fillShape, CAMShapeTool shape)
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "frminvalidcaxismessagebox");
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		this.fillShape = fillShape;
		if (shape != null)
		{
			original = ShapeHelper.CloneCamShapeWithSameId(shape);
			rotated = ShapeHelper.CloneCamShapeWithSameId(shape);
			rotated.RotateShape(180, rotated.BoundingBoxCenter);
		}
	}

	internal void FocusAction() => btnOk.Focus();

	private void RenderPreviews(object sender, RoutedEventArgs e)
	{
		var colors = new DisplayColors(Configuration.GetConfiguration(), screen: true);
		var renderScaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
		previewOriginal.Source = RenderPreview(previewOriginal, original, colors, renderScaling);
		previewRotated.Source = RenderPreview(previewRotated, rotated, colors, renderScaling);
	}

	private void Accept(object sender, RoutedEventArgs e) => Finished?.Invoke();

	private void ReleasePreviews(object sender, RoutedEventArgs e)
	{
		ReleasePreview(previewOriginal);
		ReleasePreview(previewRotated);
	}

	private static void ReleasePreview(Image preview)
	{
		var bitmap = preview.Source as RenderTargetBitmap;
		preview.Source = null;
		bitmap?.Dispose();
	}

	private RenderTargetBitmap RenderPreview(Image preview, CAMShapeTool shape, DisplayColors colors, double renderScaling)
	{
		if (shape?.CAMShapeParam.ClosedShapeOuterLayer is not { } outer)
			return null;

		var bounds = shape.BoundingBox;
		if (outer.BottomBevelCloseShape is { } bottom)
			bounds = RectangleF.Union(bounds, bottom.BoundingBox);
		double scale = Math.Min(preview.Width / bounds.Width, preview.Height / bounds.Height);
		if (!double.IsFinite(scale) || scale <= 0)
			return null;

		shape.IsSelected = false;
		var geometry = new CamGeometry(shape);
		geometry.CreateCamGeometry();
		geometry.SetBevelGeometry(new ToolPath());
		var center = RectangleHelper.RectangleCenterPoint(bounds);
		var view = Matrix.CreateScale(scale, scale)
			* Matrix.CreateTranslation(preview.Width / 2 - center.X * scale, preview.Height / 2 + center.Y * scale);
		var pixels = PixelSize.FromSize(new Size(preview.Width, preview.Height), renderScaling);
		var dpi = 96 * renderScaling;
		var bitmap = new RenderTargetBitmap(pixels, new Vector(dpi, dpi));
		try
		{
			using var context = bitmap.CreateDrawingContext();
			using var transform = context.PushTransform(view);
			geometry.DrawPreview(context, colors, (float)(1 / scale), fillShape);
			return bitmap;
		}
		catch
		{
			bitmap.Dispose();
			throw;
		}
	}
}
