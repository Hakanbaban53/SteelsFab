using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcPreviewImage : UserControl
    {
        private IReadOnlyList<IDrawObject>? drawingShapes;

        public UcPreviewImage()
        {
            InitializeComponent();
            tbNoDataMessage.Text = LocalizedText.Get("Wpf.ucdesktopfolderbrowser.NoDataFound");
            Loaded += (_, _) => UpdatePreview();
            Unloaded += (_, _) => SetBitmap(null);
            SizeChanged += (_, _) => UpdatePreview();
            ActualThemeVariantChanged += (_, _) => UpdatePreview();
        }

        public void SetPreview(string filePath)
        {
            try
            {
                SetPreview(DrawingFileFormats.Smethod_0(filePath).Open(filePath));
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                SetPreview((IReadOnlyList<IDrawObject>?)null);
            }
        }

        public void SetPreview(IReadOnlyList<IDrawObject>? shapes)
        {
            drawingShapes = shapes;
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (!IsLoaded)
            {
                return;
            }

            double scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            SetBitmap(drawingShapes is { Count: > 0 }
                ? CanvasObjectDrawing.RenderPreview(drawingShapes, (int)Math.Ceiling(Bounds.Width * scale),
                    (int)Math.Ceiling(Bounds.Height * scale), screen: true)
                : null);
        }

        private void SetBitmap(Bitmap? bitmap)
        {
            Bitmap? previous = imgPreviewCanvas.Source as Bitmap;
            imgPreviewCanvas.Source = bitmap;
            tbNoDataMessage.IsVisible = bitmap == null;
            previous?.Dispose();
        }
    }
}
