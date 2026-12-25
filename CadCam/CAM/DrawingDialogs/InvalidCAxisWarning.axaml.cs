using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsFab.CadCam.CAM.Rendering;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class InvalidCAxisWarning : UserControl
    {
        private readonly bool fillShape;
        private readonly CAMShapeTool? original;
        private readonly CAMShapeTool? rotated;

        internal string? Title => (string?)Resources["Warning"];
        internal event Action? Finished;

        internal InvalidCAxisWarning(bool fillShape, CAMShapeTool? shape)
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

        internal void FocusAction()
        {
            _ = btnOk.Focus();
        }

        private void RenderPreviews(object sender, RoutedEventArgs e)
        {
            DisplayColors colors = new(Configuration.GetConfiguration(), screen: true);
            double renderScaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            previewOriginal.Source = RenderPreview(previewOriginal, original, colors, renderScaling);
            previewRotated.Source = RenderPreview(previewRotated, rotated, colors, renderScaling);
        }

        private void Accept(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void ReleasePreviews(object sender, RoutedEventArgs e)
        {
            ReleasePreview(previewOriginal);
            ReleasePreview(previewRotated);
        }

        private static void ReleasePreview(Image preview)
        {
            RenderTargetBitmap? bitmap = preview.Source as RenderTargetBitmap;
            preview.Source = null;
            bitmap?.Dispose();
        }

        private RenderTargetBitmap? RenderPreview(Image preview, CAMShapeTool? shape, DisplayColors colors, double renderScaling)
        {
            if (shape?.CAMShapeParam.ClosedShapeOuterLayer is not { } outer)
            {
                return null;
            }

            RectangleF bounds = shape.BoundingBox;
            if (outer.BottomBevelCloseShape is { } bottom)
            {
                bounds = RectangleF.Union(bounds, bottom.BoundingBox);
            }

            double scale = Math.Min(preview.Width / bounds.Width, preview.Height / bounds.Height);
            if (!double.IsFinite(scale) || scale <= 0)
            {
                return null;
            }

            shape.IsSelected = false;
            CamGeometry geometry = new(shape);
            geometry.CreateCamGeometry();
            geometry.SetBevelGeometry([]);
            UnitPoint center = RectangleHelper.RectangleCenterPoint(bounds);
            Matrix view = Matrix.CreateScale(scale, scale)
                * Matrix.CreateTranslation((preview.Width / 2) - (center.X * scale), (preview.Height / 2) + (center.Y * scale));
            PixelSize pixels = PixelSize.FromSize(new Size(preview.Width, preview.Height), renderScaling);
            double dpi = 96 * renderScaling;
            RenderTargetBitmap? bitmap = new(pixels, new Vector(dpi, dpi));
            try
            {
                using DrawingContext context = bitmap.CreateDrawingContext();
                using DrawingContext.PushedState transform = context.PushTransform(view);
                geometry.DrawPreview(context, colors, (float)(1 / scale), fillShape);
                RenderTargetBitmap completed = bitmap;
                bitmap = null;
                return completed;
            }
            finally
            {
                bitmap?.Dispose();
            }
        }
    }
}
