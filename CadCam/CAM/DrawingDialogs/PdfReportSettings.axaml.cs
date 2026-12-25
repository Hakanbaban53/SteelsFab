using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class PdfReportSettings : UserControl
    {
        public PdfReportSettings()
        {
            InitializeComponent();
        }

        private void ReportSettingsSizeChanged(object sender, SizeChangedEventArgs e)
        {
            Classes.Set("narrow", e.NewSize.Width < 600);
        }
    }

    internal sealed class ReportPartPreview : Image
    {
        public static readonly StyledProperty<IDrawObject> DrawingShapeProperty =
            AvaloniaProperty.Register<ReportPartPreview, IDrawObject>(nameof(DrawingShape));

        public static readonly StyledProperty<List<IDrawObject>> DrawingShapesProperty =
            AvaloniaProperty.Register<ReportPartPreview, List<IDrawObject>>(nameof(DrawingShapes));

        public List<IDrawObject> DrawingShapes
        {
            get => GetValue(DrawingShapesProperty);
            set => SetValue(DrawingShapesProperty, value);
        }

        public IDrawObject DrawingShape
        {
            get => GetValue(DrawingShapeProperty);
            set => SetValue(DrawingShapeProperty, value);
        }

        public ReportPartPreview()
        {
            Loaded += (_, _) => RefreshPreview();
            Unloaded += (_, _) => ReplacePreview(null);
            ActualThemeVariantChanged += (_, _) => RefreshPreview();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            ArgumentNullException.ThrowIfNull(change);
            if (change.Property == DrawingShapeProperty || change.Property == DrawingShapesProperty)
            {
                RefreshPreview();
            }
        }

        private void RefreshPreview()
        {
            if (!IsLoaded)
            {
                return;
            }

            try
            {
                List<IDrawObject>? shapes = DrawingShapes ?? (DrawingShape is { } shape ? [shape] : null);
                RenderTargetBitmap? bitmap = shapes?.Count > 0
                    ? CanvasObjectDrawing.RenderPreview(shapes, (int)Width, (int)Height, screen: true)
                    : null;
                ReplacePreview(bitmap);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ReplacePreview(null);
                ExceptionHelper.LogError(error);
            }
        }

        private void ReplacePreview(Bitmap? bitmap)
        {
            Bitmap? previous = Source as Bitmap;
            Source = bitmap;
            previous?.Dispose();
        }
    }
}
