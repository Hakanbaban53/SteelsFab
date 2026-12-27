using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using SteelsFab.CadCam.Shared.Rendering;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CanvasTouchTests
    {
        /// <summary>A single finger tap reaches the drawing commands as a left click, placed where the finger aimed.</summary>
        [Theory]
        [InlineData(false, 100)]
        [InlineData(true, 160)]
        public async Task SingleTouchTapClicksTheCanvas(bool placesOnRelease, float clickedX)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                DrawingCanvasSurface canvas = new() { IsReadyForRendering = true };
                Window window = new() { Content = canvas, Width = 400, Height = 300 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                int downs = 0;
                int ups = 0;
                canvas.TouchPlacesOnRelease = () => placesOnRelease;
                double pressedX = 0;
                canvas.OnMouseLeftDown += (_, _) =>
                {
                    downs++;
                    pressedX = canvas.MousePoint.X;
                };
                canvas.OnMouseLeftUp += (_, _) => ups++;

                using Pointer finger = new(Pointer.GetNextFreeId(), PointerType.Touch, true);
                Point position = new(100, 100);
                canvas.RaiseEvent(new PointerPressedEventArgs(canvas, finger, window, position, 0,
                    new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None));
                Assert.Equal(placesOnRelease, canvas.IsAimingByTouch);
                canvas.RaiseEvent(new PointerReleasedEventArgs(canvas, finger, window, position.WithX(160), 1,
                    new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left));

                Assert.False(canvas.IsAimingByTouch);
                Assert.Equal((1, 1), (downs, ups));
                Assert.Equal(canvas.GetCanvasPointFromScreenPoint(new System.Numerics.Vector2(clickedX, 100)).X, pressedX, 1);
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
