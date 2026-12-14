using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmInvalidCAxisMessageBox : Window
{
	private readonly bool fillShape;
	private readonly CAMShapeTool original;
	private readonly CAMShapeTool rotated;

	public FrmInvalidCAxisMessageBox()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frminvalidcaxismessagebox");
	}

	public FrmInvalidCAxisMessageBox(bool fillShape, CAMShapeTool shape) : this()
	{
		this.fillShape = fillShape;
		if (shape != null)
		{
			original = ShapeHelper.CloneCamShapeWithSameId(shape);
			rotated = ShapeHelper.CloneCamShapeWithSameId(shape);
			rotated.RotateShape(180, rotated.BoundingBoxCenter);
		}
	}

	private void WindowBase_Loaded(object sender, RoutedEventArgs e)
	{
		var colors = new DisplayColors(Configuration.GetConfiguration(), screen: true);
		previewCamCanvasOriginal.Source = RenderPreview(previewCamCanvasOriginal, original, colors);
		previewCamCanvasRotated.Source = RenderPreview(previewCamCanvasRotated, rotated, colors);
		btnYes.Focus();
	}

	private void btnYes_Click(object sender, RoutedEventArgs e) => Close();

	protected override void OnClosed(EventArgs e)
	{
		ReleasePreview(previewCamCanvasOriginal);
		ReleasePreview(previewCamCanvasRotated);
		base.OnClosed(e);
	}

	private static void ReleasePreview(Image preview)
	{
		var bitmap = preview.Source as RenderTargetBitmap;
		preview.Source = null;
		bitmap?.Dispose();
	}

	private RenderTargetBitmap RenderPreview(Image preview, CAMShapeTool shape, DisplayColors colors)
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
		var pixels = PixelSize.FromSize(new Size(preview.Width, preview.Height), RenderScaling);
		var dpi = 96 * RenderScaling;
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
