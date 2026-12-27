using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>The panel that shows and changes the size of the selected shape.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CadInspectorTests
    {
        [Fact]
        public Task TypingAWidthResizesTheSelectedRectangleAndUndoRestoresIt()
        {
            return OnSelected(RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(10, 20), 120, 80)), (canvas, window, shape) =>
            {
                TextBox width = Box(window, "inspectorWidth");
                Assert.Equal("120", width.Text);

                Enter(window, width, "200,5");

                RectangleParameter rectangle = Assert.IsType<RectangleParameter>(shape.ShapeParam);
                Assert.Equal(200.5, rectangle.BrowsableWidth, 6);
                Assert.Equal(80, rectangle.BrowsableHeight, 6);
                Assert.Equal(10, shape.GetBoundingRectWOThreshold().X, 6);

                _ = canvas.DataModel.DoUndo(canvas);
                Assert.Equal(120, Assert.IsType<RectangleParameter>(shape.ShapeParam).BrowsableWidth, 6);
            });
        }

        [Fact]
        public Task TypingADiameterAndAPositionChangesTheCircle()
        {
            return OnSelected(CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 10)), (canvas, window, shape) =>
            {
                Enter(window, Box(window, "inspectorDiameter"), "24");
                Enter(window, Box(window, "inspectorX"), "38");

                CircleParameter circle = Assert.IsType<CircleParameter>(shape.ShapeParam);
                Assert.Equal(12, circle.Radius, 6);
                Assert.Equal(38, circle.CenterPoint.X, 6);
                Assert.Equal("24", Box(window, "inspectorDiameter").Text);
            });
        }

        [Fact]
        public Task AValueThatIsNotASizeIsPutBack()
        {
            return OnSelected(LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0))), (canvas, window, shape) =>
            {
                TextBox length = Box(window, "inspectorLength");

                Enter(window, length, "-5");

                Assert.Equal("100", length.Text);
                Assert.Equal(100, Assert.IsType<LineParameter>(shape.ShapeParam).Length, 6);
            });
        }

        [Fact]
        public Task PastingAddsASelectedCopyBesideTheOriginalThatUndoRemoves()
        {
            return OnSelected(CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 10)), (canvas, window, shape) =>
            {
                _ = canvas.HandleDrawingKeyDown(Key.C, KeyModifiers.Control);
                _ = canvas.HandleDrawingKeyDown(Key.V, KeyModifiers.Control);
                _ = canvas.HandleDrawingKeyDown(Key.V, KeyModifiers.Control);

                double[] centers = [.. canvas.DataModel.ActiveDrawingObjects
                    .Select(drawObject => Assert.IsType<CircleParameter>(drawObject.ShapeParam).CenterPoint.X)];
                Assert.Equal(3, centers.Length);
                Assert.True(centers[0] < centers[1] && centers[1] < centers[2]);
                Assert.NotSame(shape, Assert.Single(canvas.DataModel.SelectedObjects));

                _ = canvas.DataModel.DoUndo(canvas);
                Assert.Equal(2, canvas.DataModel.ActiveDrawingObjects.Count);
            });
        }

        internal static TextBox Box(Window window, string name)
        {
            return window.GetVisualDescendants().OfType<TextBox>().Single(box => box.Name == name);
        }

        internal static void Enter(Window window, TextBox box, string text)
        {
            _ = box.Focus();
            box.SelectAll();
            foreach (char character in text)
            {
                window.KeyTextInput(character.ToString());
            }
            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            Dispatcher.UIThread.RunJobs();
        }

        private static async Task OnSelected(IDrawObject shape, System.Action<CadCanvas, Window, IDrawObject> test)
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
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, shape);
                canvas.SetCommand(new SelectCommand());
                canvas.DataModel.AddObjectToSelectedList(shape);
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();
                test(canvas, window, shape);
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
