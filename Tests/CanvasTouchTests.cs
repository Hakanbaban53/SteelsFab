using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.Pipe.Editors;
using SteelsFab.Pipe.Geometry;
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

        /// <summary>Fingers move the camera of a 3D scene: one orbits, or pans a view that does not rotate, and two pan and zoom.</summary>
        [Fact]
        public async Task FingersMoveTheSceneCamera()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                using SceneSurface scene = new() { ShowViewCube = false };
                Window window = new() { Content = scene, Width = 400, Height = 300 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                ViewportCamera start = new(new(0, -50, 50), new(0, 50, -50), new(0, .7f, .7f));
                scene.Pose = start;
                scene.RememberInitialPose();
                using Pointer first = new(Pointer.GetNextFreeId(), PointerType.Touch, true);
                using Pointer second = new(Pointer.GetNextFreeId(), PointerType.Touch, false);

                Press(first, new Point(200, 150));
                Move(first, new Point(260, 150));
                Assert.NotEqual(start.Look, scene.Pose.Look);
                Assert.Equal(start.Look.Length(), scene.Pose.Look.Length(), 0.01f);

                // The second finger ends the orbit, and starts from where the first one is now.
                ViewportCamera orbited = scene.Pose;
                Press(second, new Point(140, 150));
                Move(second, new Point(80, 150));
                Assert.Equal(orbited.Look.Length() * 120 / 180, scene.Pose.Look.Length(), 0.01f);
                Assert.Equal(System.Numerics.Vector3.Normalize(orbited.Look).X, System.Numerics.Vector3.Normalize(scene.Pose.Look).X, 0.001f);

                // The finger that stays down does not start to orbit.
                Release(second);
                ViewportCamera pinched = scene.Pose;
                Move(first, new Point(300, 200));
                Assert.Equal(pinched, scene.Pose);
                Release(first);

                Press(first, new Point(200, 150), clicks: 2);
                Release(first);
                Assert.Equal(start, scene.Pose);

                scene.IsRotationEnabled = false;
                Press(first, new Point(200, 150));
                Move(first, new Point(240, 150));
                Release(first);
                Assert.Equal(start.Look, scene.Pose.Look);
                Assert.True(scene.Pose.Position.X < start.Position.X);
                window.Close();
                return true;

                void Press(Pointer finger, Point position, int clicks = 1)
                {
                    scene.RaiseEvent(new PointerPressedEventArgs(scene, finger, window, position, 0,
                        new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None, clicks));
                }

                void Move(Pointer finger, Point position)
                {
                    scene.RaiseEvent(new PointerEventArgs(InputElement.PointerMovedEvent, scene, finger, window, position, 1,
                        new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.Other), KeyModifiers.None));
                }

                void Release(Pointer finger)
                {
                    scene.RaiseEvent(new PointerReleasedEventArgs(scene, finger, window, new Point(0, 0), 2,
                        new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left));
                }
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Two fingers move and zoom the pipe views, and the second one to land does not make the view jump.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task TwoFingersZoomThePipeViewsWithoutAJump(bool flat)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                PipeDrawingResult pipe = PipeDrawing.Calculate(2, PipeDrawingDefaults.Dimensions(2), [], []);
                using PipePreviewControl model = new();
                model.SetModel(pipe.Model!);
                Control view = flat ? new PipeDevelopmentView { Drawing = pipe.Drawings![0] } : model;
                Window window = new() { Content = view, Width = 400, Height = 300 };
                window.Show();
                using Pointer first = new(Pointer.GetNextFreeId(), PointerType.Touch, true);
                using Pointer second = new(Pointer.GetNextFreeId(), PointerType.Touch, false);

                byte[] start = await Pixels().ConfigureAwait(true);
                Press(first, new Point(200, 150));
                Move(first, new Point(260, 150));
                byte[] dragged = await Pixels().ConfigureAwait(true);
                Assert.NotEqual(start, dragged);

                Press(second, new Point(140, 150));
                Move(second, new Point(140, 150));
                Assert.Equal(dragged, await Pixels().ConfigureAwait(true));
                Move(second, new Point(80, 150));
                Assert.NotEqual(dragged, await Pixels().ConfigureAwait(true));
                window.Close();
                return true;

                async Task<byte[]> Pixels()
                {
                    // The drawn frame arrives after the render loop has run for the change.
                    for (int i = 0; i < 3; i++)
                    {
                        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                    }

                    using MemoryStream image = new();
                    window.CaptureRenderedFrame()!.Save(image, new PngBitmapEncoderOptions());
                    return image.ToArray();
                }

                void Press(Pointer finger, Point position)
                {
                    view.RaiseEvent(new PointerPressedEventArgs(view, finger, window, position, 0,
                        new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None));
                }

                void Move(Pointer finger, Point position)
                {
                    view.RaiseEvent(new PointerEventArgs(InputElement.PointerMovedEvent, view, finger, window, position, 1,
                        new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.Other), KeyModifiers.None));
                }
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
