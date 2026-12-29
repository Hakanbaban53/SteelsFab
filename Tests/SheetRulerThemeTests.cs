using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Styling;
using SteelsFab.CadCam;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Appearance;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class SheetRulerThemeTests
    {
        private static IEnumerable<GeometryDrawing> Fills(Drawing drawing)
        {
            return drawing switch
            {
                DrawingGroup group => group.Children.SelectMany(Fills),
                GeometryDrawing { Brush: not null } fill => [fill],
                _ => [],
            };
        }

        /// <summary>The panels beside a 3D view have no frame of their own; only the backdrop sets them apart.</summary>
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void PanelsStandOutFromTheEdgeOfA3DView(bool dark)
        {
            ThemeColors colors = new(dark);
            IGradientBrush studio = Assert.IsType<IGradientBrush>(AppTheme.StudioBrush(dark), exactMatch: false);
            Color edge = studio.GradientStops[^1].Color;
            Assert.Equal(Color.FromUInt32(0xFF000000 | colors.StudioEdge), edge);
            double panel = Luminance(Color.FromUInt32(0xFF000000 | colors.Surface));
            Assert.True((panel + 0.05) / (Luminance(edge) + 0.05) >= 1.15);

            static double Luminance(Color color)
            {
                return (0.2126 * Linear(color.R)) + (0.7152 * Linear(color.G)) + (0.0722 * Linear(color.B));
            }

            static double Linear(byte channel)
            {
                double value = channel / 255.0;
                return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
            }
        }

        [Fact]
        public async Task SheetRulersRedrawnOnAThemeChangeUseTheNewTheme()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                Application app = Application.Current!;
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.ConfigurationSettings.IsRulerVisible = true;
                CamCanvasControl control = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = control;
                Window window = new() { Content = control, Width = 800, Height = 600 };
                AppTheme.Initialize(app);
                void Redraw(object? sender, EventArgs args)
                {
                    control.UpdateRuler();
                }
                try
                {
                    app.RequestedThemeVariant = ThemeVariant.Light;
                    control.CanvasD2D.CanvasRenderTarget.Resize(new PixelSize(800, 600));
                    canvas.ViewPort = new RectangleF(-100, -100, 1000, 1000);
                    // The main window redraws the rulers before its own theme variant has been switched.
                    AppTheme.Changed += Redraw;
                    DialogHelper.ApplyDialogResources(window);

                    app.RequestedThemeVariant = ThemeVariant.Dark;

                    DrawingGroup ruler = (DrawingGroup)typeof(CamCanvasControl)
                        .GetField("horizontalRuler", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(control)!;
                    ISolidColorBrush background = (ISolidColorBrush)Fills(ruler).First().Brush!;
                    Assert.Equal(Color.FromUInt32(0xFF000000 | new ThemeColors(dark: true).Surface), background.Color);
                }
                finally
                {
                    AppTheme.Changed -= Redraw;
                    app.RequestedThemeVariant = ThemeVariant.Light;
                    AppTheme.Shutdown();
                }
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
