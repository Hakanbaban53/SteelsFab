using SteelsFab.CadCam.Shared.Controls.RulerControl;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using System.Numerics;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class CanvasViewportTests
    {
        /// <summary>Checks that an invalid viewport does not allocate a preview bitmap.</summary>
        [Theory]
        [InlineData(0f, 20f)]
        [InlineData(20f, -1f)]
        [InlineData(float.NaN, 20f)]
        public void InvalidPanningViewportReturnsNoBitmap(float width, float height)
        {
            CanvasRenderTarget target = new(screen: true);
            System.Drawing.RectangleF viewport = new(0, 0, width, height);

            using Avalonia.Media.Imaging.Bitmap? bitmap = CanvasImageEncoder.CreatePanBitmap(target, [], null, null, viewport);
            Assert.Null(bitmap);
        }

        [Theory]
        [InlineData(0xFF000000u, 0xFF3F3F3Fu, 0xFFADADADu)]
        [InlineData(0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu)]
        [InlineData(0xFFFFC0CBu, 0xFFFFCED7u, 0xFFFFEAEFu)]
        [InlineData(0xFF2A61A1u, 0xFF4986CFu, 0xFFB1CBEBu)]
        [InlineData(0x80010102u, 0xFF2C2C56u, 0xFF9595C8u)]
        public void PartFillKeepsTheLegacyHighlightPalette(uint baseArgb, uint firstHighlight, uint fourthHighlight)
        {
            System.Drawing.Color color = System.Drawing.Color.FromArgb(unchecked((int)baseArgb));
            System.Drawing.Color light = DisplayColors.LightenPartFill(color);
            Assert.Equal(unchecked((int)firstHighlight), light.ToArgb());

            for (int step = 0; step < 3; step++)
            {
                light = DisplayColors.LightenPartFill(light);
            }

            Assert.Equal(unchecked((int)fourthHighlight), light.ToArgb());
        }

        /// <summary>A 12 m profile fits the window at about 0.075, where the ruler had two or three numbers; a hall ran them together.</summary>
        [Theory]
        [InlineData(0.001, 100000)]
        [InlineData(0.075, 1000)]
        [InlineData(0.3, 200)]
        [InlineData(1, 100)]
        [InlineData(2, 50)]
        [InlineData(100, 1)]
        public void RulerNumbersKeepTheirDistanceAtEveryZoom(double scale, int interval)
        {
            Assert.Equal(interval, RulerControl.LabelInterval(scale));
        }

        [Fact]
        public void SheetRulerKeepsItsExistingZoomThresholds()
        {
            Assert.Equal(5000, SheetRulerDrawing.MajorIntervalAtZoom(0.09));
            Assert.Equal(500, SheetRulerDrawing.MajorIntervalAtZoom(0.1));
            Assert.Equal(100, SheetRulerDrawing.MajorIntervalAtZoom(0.4));
            Assert.Equal(100, SheetRulerDrawing.MajorIntervalAtZoom(1));
            Assert.Equal(50, SheetRulerDrawing.MajorIntervalAtZoom(3));
            Assert.Equal(10, SheetRulerDrawing.MajorIntervalAtZoom(40));
            Assert.Equal(1, SheetRulerDrawing.MajorIntervalAtZoom(40.01));
        }

        [Fact]
        public void ZoomPreservesTheDrawingPointUnderThePointer()
        {
            Matrix3x2 view = new(2, 0, 0, 2, 50, 250);
            Vector2 pointer = new(150, 100);
            Vector2 drawingPoint = CanvasViewport.ToDrawingPoint(view, pointer);
            Assert.Equal(new Vector2(50, 75), drawingPoint);

            Matrix3x2 zoomed = CanvasViewport.Zoom(view, pointer, 40);
            Assert.Equal(2.8f, zoomed.M11);
            Vector2 position = CanvasViewport.ToScreenPoint(zoomed, drawingPoint);
            Assert.Equal(pointer.X, position.X, 4);
            Assert.Equal(pointer.Y, position.Y, 4);
            Assert.Equal(0.001f, CanvasViewport.Zoom(new Matrix3x2(0.001f, 0, 0, 0.001f, 0, 0), pointer, -40).M11);
            Assert.Equal(25000f, CanvasViewport.Zoom(new Matrix3x2(25000f, 0, 0, 25000f, 0, 0), pointer, 40).M11);
        }

        [Fact]
        public void PinchScaleKeepsTheGestureAnchorAndAppliesTranslation()
        {
            Matrix3x2 view = new(2, 0, 0, 2, 50, 250);
            Vector2 from = new(150, 100);
            Vector2 to = new(170, 120);
            Vector2 drawingPoint = CanvasViewport.ToDrawingPoint(view, from);

            Matrix3x2 pinched = CanvasViewport.ScaleAt(view, from, to, 1.5f);

            Assert.Equal(3f, pinched.M11);
            Assert.Equal(to.X, CanvasViewport.ToScreenPoint(pinched, drawingPoint).X, 4);
            Assert.Equal(to.Y, CanvasViewport.ToScreenPoint(pinched, drawingPoint).Y, 4);
        }

        [Fact]
        public void FitCentersTheDrawingAndPreservesTheFitMargin()
        {
            RectangleF bounds = new(-10, 20, 100, 50);
            Matrix3x2? fitted = CanvasViewport.Fit(bounds, 600, 400);
            Assert.True(fitted.HasValue);
            Assert.Equal(5f, fitted.Value.M11);
            Assert.Equal(new Vector2(300, 200), CanvasViewport.ToScreenPoint(fitted.Value, new Vector2(40, 45)));
            RectangleF visible = CanvasViewport.VisibleBounds(fitted.Value, 600, 400);
            Assert.Equal(-20, visible.X, 4);
            Assert.Equal(5, visible.Y, 4);
            Assert.Equal(120, visible.Width, 4);
            Assert.Equal(80, visible.Height, 4);
            Assert.Null(CanvasViewport.Fit(new RectangleF(0, 0, 0, 50), 600, 400));
        }

        [Fact]
        public void FitUsesAvailableHeightWhenTheCanvasIsShort()
        {
            RectangleF bounds = new(0, 0, 3000, 1500);
            Matrix3x2? fitted = CanvasViewport.Fit(bounds, 580, 88);

            _ = Assert.NotNull(fitted);
            Vector2 first = CanvasViewport.ToScreenPoint(fitted.Value, Vector2.Zero);
            Vector2 last = CanvasViewport.ToScreenPoint(fitted.Value, new Vector2(3000, 1500));
            Assert.Equal(11f, last.Y, 3);
            Assert.Equal(77f, first.Y, 3);
            Assert.InRange(first.X, 0, 290);
            Assert.InRange(last.X, 290, 580);
        }

        [Theory]
        [InlineData(10.0, 2.0, 5.0)]
        [InlineData(10.0, 0.0, 1.0)]
        [InlineData(double.PositiveInfinity, 2.0, 1.0)]
        public void SafeRatioNeverProducesAnInvalidScale(double numerator, double denominator, double expected)
        {
            Assert.Equal(expected, GeometryMath.SafeRatio(numerator, denominator));
        }

        [Fact]
        public void CoordinateViewportKeepsFiniteScaleForDegenerateInputs()
        {
            CoOrdinateHelper coordinate = new();
            coordinate.SetInitialRectangle(new RectangleF(0, 0, 0, 100));
            coordinate.SetUnitRectangle(new RectangleF(-10, -10, 20, 20));
            Assert.True(double.IsFinite(coordinate.UnitPerPixel));

            coordinate.SetUnitRectangle(new RectangleF(-10, -10, 20, 20), 0, 0);
            Assert.True(double.IsFinite(coordinate.UnitPerPixel));
        }

        [Fact]
        public void FitRejectsNonFiniteOrUnavailableCanvasDimensions()
        {
            Assert.Null(CanvasViewport.Fit(new RectangleF(0, 0, double.PositiveInfinity, 10), 600, 400));
            Assert.Null(CanvasViewport.Fit(new RectangleF(0, 0, 10, 10), 0, 400));
        }
    }
}
