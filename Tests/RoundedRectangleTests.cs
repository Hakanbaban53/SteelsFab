using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class RoundedRectangleTests
    {
        private static RectangleTool Plate()
        {
            return RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), 300, 200));
        }

        /// <summary>A radius gives a joined contour of lines and arcs, which reads back as the same rectangle.</summary>
        [Theory]
        [InlineData(20, 8)]
        [InlineData(100, 6)]
        [InlineData(500, 6)]
        public void ARoundedRectangleIsAContourThatReadsBack(double radius, int edges)
        {
            IDrawObject rounded = RoundedRectangle.Create(new RectangleF(10, 20, 300, 200), radius, Plate());

            Assert.Equal(edges, Assert.IsType<JoinTool>(rounded).JointToolParameter.DrawingObjects.Count);
            rounded.Move(new UnitPoint(5, -5));
            Assert.True(RoundedRectangle.TryRead(rounded, out RectangleF bounds, out double read));
            Assert.Equal(15, bounds.X, 3);
            Assert.Equal(15, bounds.Y, 3);
            Assert.Equal(300, bounds.Width, 3);
            Assert.Equal(200, bounds.Height, 3);
            Assert.Equal(System.Math.Min(radius, 100), read, 3);
        }

        [Fact]
        public void WithoutARadiusItStaysAPlainRectangle()
        {
            _ = Assert.IsType<RectangleTool>(RoundedRectangle.Create(new RectangleF(0, 0, 30, 20), 0, Plate()));
        }

        [Fact]
        public void ItReopensFromDxfAsTheSameRoundedRectangle()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-rounded-");
            try
            {
                string path = Path.Combine(directory.FullName, "plate.dxf");
                new DataModel().Save(path, [RoundedRectangle.Create(new RectangleF(0, 0, 300, 200), 40, Plate())]);

                IDrawObject reopened = Assert.Single(new DxfImportExport().Open(path));

                Assert.True(RoundedRectangle.TryRead(reopened, out RectangleF bounds, out double radius));
                Assert.Equal((300, 200, 40), (System.Math.Round(bounds.Width, 3), System.Math.Round(bounds.Height, 3), System.Math.Round(radius, 3)));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public Task PullingACornerHandleRoundsTheRectangleAsOneUndoStep()
        {
            return OnSelectedPlate((canvas, window) =>
            {
                (UnitPoint at, int inwardX, int inwardY) = CornerRadiusDrag.Handles(canvas, out _, out _, out _)[0];
                UnitPoint to = new(at.XWhole + (inwardX * 40), at.YWhole + (inwardY * 40));

                canvas.CurrentCommand.Execute(at, CommandEnums.CommandSenderType.MouseDown);
                canvas.CurrentCommand.Execute(to, CommandEnums.CommandSenderType.MouseMove);
                canvas.CurrentCommand.Execute(to, CommandEnums.CommandSenderType.MouseUp);

                IDrawObject result = Assert.Single(canvas.DataModel.ActiveDrawingObjects);
                Assert.Same(result, Assert.Single(canvas.DataModel.SelectedObjects));
                Assert.True(RoundedRectangle.TryRead(result, out _, out double radius));
                Assert.InRange(radius, 30, 50);

                _ = canvas.DataModel.DoUndo(canvas);
                _ = Assert.IsType<RectangleTool>(Assert.Single(canvas.DataModel.ActiveDrawingObjects));
            });
        }

        [Fact]
        public Task TheSizePanelSetsTheRadiusAndKeepsItWhenTheWidthChanges()
        {
            return OnSelectedPlate((canvas, window) =>
            {
                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorRadius"), "25");
                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorWidth"), "400");

                IDrawObject result = Assert.Single(canvas.DataModel.ActiveDrawingObjects);
                Assert.True(RoundedRectangle.TryRead(result, out RectangleF bounds, out double radius));
                Assert.Equal((400, 200, 25), (System.Math.Round(bounds.Width, 3), System.Math.Round(bounds.Height, 3), System.Math.Round(radius, 3)));

                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorRadius"), "0");
                _ = Assert.IsType<RectangleTool>(Assert.Single(canvas.DataModel.ActiveDrawingObjects));
            });
        }

        /// <summary>A finger drag arrives as a press and a release, with a wider handle than the mouse has.</summary>
        [Fact]
        public Task AFingerCanPullTheHandle()
        {
            return OnSelectedPlate((canvas, window) =>
            {
                DrawingCanvasSurface surface = window.GetVisualDescendants().OfType<DrawingCanvasSurface>().First();
                using Pointer finger = new(Pointer.GetNextFreeId(), PointerType.Touch, true);
                Point Screen(double x, double y)
                {
                    return surface.TranslatePoint(new Point(x, -y).Transform(surface.CanvasRenderTarget.ViewTransform), window)!.Value;
                }

                void Drag(Point from, Point to)
                {
                    surface.RaiseEvent(new PointerPressedEventArgs(surface, finger, window, from, 0,
                        new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None));
                    surface.RaiseEvent(new PointerReleasedEventArgs(surface, finger, window, to, 1,
                        new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left));
                }

                // Selecting with a finger tells the canvas that a finger is in use.
                canvas.DataModel.RemoveSelectedObjects();
                Drag(Screen(80, 0), Screen(80, 0));
                Assert.Equal(1, canvas.DataModel.SelectedCount);
                (UnitPoint at, int inwardX, int inwardY) = CornerRadiusDrag.Handles(canvas, out _, out _, out _)[0];
                Drag(Screen(at.XWhole, at.YWhole) + new Point(8, 0), Screen(at.XWhole + (inwardX * 40), at.YWhole + (inwardY * 40)));

                Assert.True(RoundedRectangle.TryRead(Assert.Single(canvas.DataModel.ActiveDrawingObjects), out _, out double radius));
                Assert.InRange(radius, 20, 60);
            });
        }

        private static async Task OnSelectedPlate(System.Action<CadCanvas, Window> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                Window window = new() { Content = surface, Width = 800, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                IDrawObject shape = Plate();
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, shape);
                canvas.SetCommand(new SelectCommand());
                canvas.DataModel.AddObjectToSelectedList(shape);
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                test(canvas, window);
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
