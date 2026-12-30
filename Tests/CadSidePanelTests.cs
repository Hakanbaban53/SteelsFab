using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>The panel beside the drawing: values of the selection, or the plates and holes when nothing is selected.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CadSidePanelTests
    {
        private static CircleTool Circle(double x, double y, double diameter)
        {
            return CircleTool.GetCircle(new CircleParameter(new UnitPoint(x, y), diameter / 2));
        }

        private static RectangleTool Rectangle(double x, double y, double width, double height)
        {
            return RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(x, y), width, height));
        }

        private static LineTool Line(double fromX, double fromY, double toX, double toY)
        {
            return LineTool.GetLine(new LineParameter(new UnitPoint(fromX, fromY), new UnitPoint(toX, toY)));
        }

        private static string[] Describe(DrawingParts parts)
        {
            return [.. parts.Groups.Select(group => $"{group.Depth} {group.Count} {group.Kind} {group.SizeText(System.Globalization.CultureInfo.InvariantCulture)}")];
        }

        [Fact]
        public void EqualHolesOfAPlateAreOneGroup()
        {
            IDrawObject plate = Rectangle(0, 0, 300, 200);
            IDrawObject[] holes = [Circle(30, 30, 20), Circle(270, 30, 20), Circle(30, 170, 20), Circle(270, 170, 20)];

            DrawingParts parts = DrawingParts.Read([holes[0], plate, .. holes.Skip(1), Circle(150, 100, 80)]);

            Assert.Equal(["0 1 Plate 300 × 200", "1 4 Hole Ø20", "1 1 Hole Ø80"], Describe(parts));
            AssertSame(holes, parts.Groups[1].Shapes);
            Assert.Same(plate, Assert.Single(parts.Groups[0].Shapes));
            Assert.Empty(parts.OpenContours);
        }

        [Fact]
        public void EqualPlatesCountTogetherOnlyWithEqualHoles()
        {
            DrawingParts parts = DrawingParts.Read(
            [
                Rectangle(0, 0, 100, 50), Circle(20, 25, 10),
                Rectangle(200, 0, 100, 50), Circle(220, 25, 10),
                Rectangle(400, 0, 100, 50), Circle(420, 25, 12)
            ]);

            Assert.Equal(["0 2 Plate 100 × 50", "1 2 Hole Ø10", "0 1 Plate 100 × 50", "1 1 Hole Ø12"], Describe(parts));
        }

        [Fact]
        public void LinesThatMeetAreAContourAndLooseOnesAreOpen()
        {
            IDrawObject[] outline = [Line(0, 0, 100, 0), Line(100, 60, 100, 0), Line(100, 60, 0, 60), Line(0, 60, 0, 0.05)];
            IDrawObject[] loose = [Line(200, 0, 300, 0), Line(300, 0, 300, 50)];
            IDrawObject mark = Line(10, 10, 40, 10);
            mark.SetOperationMode(CommonEnums.EOperationMode.Marking);

            DrawingParts parts = DrawingParts.Read([.. outline, .. loose, mark, Circle(50, 30, 10)]);

            Assert.Equal("1 1 Hole Ø10", Describe(parts)[1]);
            Assert.Equal(DrawingPartKind.Plate, parts.Groups[0].Kind);
            AssertSame(outline, parts.Groups[0].Shapes);
            AssertSame(loose, Assert.Single(parts.OpenContours));
        }

        [Fact]
        public void ARoundedRectangleIsAPlate()
        {
            IDrawObject rounded = RoundedRectangle.Create(new RectangleF(0, 0, 200, 100), 15, Rectangle(0, 0, 200, 100));

            DrawingParts parts = DrawingParts.Read([rounded, Circle(50, 50, 12)]);

            Assert.Equal(["0 1 Plate 200 × 100", "1 1 Hole Ø12"], Describe(parts));
        }

        [Fact]
        public async Task ReadingBesideTheDrawingGivesTheShapesOfTheDrawingItself()
        {
            IDrawObject[] shapes =
            [
                Rectangle(0, 0, 400, 200), Circle(30, 30, 20), Circle(370, 30, 20),
                EllipseTool.GetEllipse(new EllipseParameter(new UnitPoint(200, 100), 40, 20, 0)),
                Line(500, 0, 600, 0), Line(600, 0, 600, 80), Line(600, 80, 500, 0), Line(700, 0, 800, 0)
            ];

            DrawingParts parts = await DrawingParts.ReadAsync(shapes).ConfigureAwait(true);

            Assert.Equal(Describe(DrawingParts.Read(shapes)), Describe(parts));
            Assert.All(parts.Groups.SelectMany(group => group.Shapes), shape => Assert.Contains(shapes, own => ReferenceEquals(own, shape)));
            Assert.Same(shapes[^1], Assert.Single(Assert.Single(parts.OpenContours)));
        }

        [Fact]
        public Task ARowSelectsItsHolesAndOneDiameterChangesThemInOneUndoStep()
        {
            IDrawObject[] holes = [Circle(30, 30, 20), Circle(270, 30, 20), Circle(30, 170, 20), Circle(270, 170, 20)];
            return OnDrawing([Rectangle(0, 0, 300, 200), .. holes, Circle(150, 100, 80)], (canvas, window) =>
            {
                Press(window, "4 × Ø20");

                AssertSame(holes, canvas.DataModel.SelectedObjects);
                Assert.Empty(Rows(window));
                Assert.Equal("20", CadInspectorTests.Box(window, "inspectorDiameter").Text);

                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorDiameter"), "24");
                Assert.All(holes, hole => Assert.Equal(12, ((CircleParameter)hole.ShapeParam).Radius, 6));

                _ = canvas.DataModel.DoUndo(canvas);
                Assert.All(holes, hole => Assert.Equal(10, ((CircleParameter)hole.ShapeParam).Radius, 6));
            });
        }

        [Fact]
        public Task CirclesOfDifferentSizeOfferNoDiameter()
        {
            IDrawObject[] circles = [Circle(0, 0, 20), Circle(50, 0, 21)];
            return OnDrawing(circles, (canvas, window) =>
            {
                foreach (IDrawObject circle in circles)
                {
                    canvas.DataModel.AddObjectToSelectedList(circle);
                }
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();

                Assert.DoesNotContain(window.GetVisualDescendants().OfType<TextBox>(), box => box.IsEffectivelyVisible);
            });
        }

        [Fact]
        public Task ClosingThePanelPutsTheValuesBackOverTheDrawing()
        {
            IDrawObject circle = Circle(0, 0, 20);
            return OnDrawing([circle], (canvas, window) =>
            {
                CadCanvasControl surface = window.GetVisualDescendants().OfType<CadCanvasControl>().Single();
                canvas.DataModel.AddObjectToSelectedList(circle);
                canvas.DoInvalidate();
                TextBox docked = CadInspectorTests.Box(window, "inspectorDiameter");
                Assert.False(surface.IsVisualAncestorOf(docked));

                surface.DockInspector(false);
                Dispatcher.UIThread.RunJobs();

                TextBox floating = CadInspectorTests.Box(window, "inspectorDiameter");
                Assert.True(surface.IsVisualAncestorOf(floating));
                CadInspectorTests.Enter(window, floating, "30");
                Assert.Equal(15, ((CircleParameter)circle.ShapeParam).Radius, 6);
            });
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, false)]
        [InlineData(false, true)]
        public Task OnlyAPhoneKeepsTheCadToolsInAPopup(bool desktop, bool phone)
        {
            return CadToolTests.Run(() =>
            {
                MainWindowTopTools tools = new();
                tools.ApplyLayout(desktop, phone, phone ? 412 : 1100, 850);
                tools.SetMode(cam: false);

                Assert.Equal(phone, tools.FindControl<Decorator>("CadRowHost")!.Child == null);
                Assert.Equal(phone, tools.FindControl<Panel>("TopTouchStrip")!.IsVisible);
                tools.SetMode(cam: true);
                Assert.Equal(!desktop, tools.FindControl<Panel>("TopTouchStrip")!.IsVisible);
            });
        }

        private static void AssertSame(IEnumerable<IDrawObject> expected, IEnumerable<IDrawObject> actual)
        {
            Assert.Equal(expected.Select(shape => shape.Id).Order(), actual.Select(shape => shape.Id).Order());
        }

        private static IEnumerable<Button> Rows(Window window)
        {
            return window.GetVisualDescendants().OfType<Button>().Where(button => button.Classes.Contains("part-row") && button.IsEffectivelyVisible);
        }

        private static void Press(Window window, string name)
        {
            Rows(window).Single(row => AutomationProperties.GetName(row) == name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
        }

        private static async Task OnDrawing(IEnumerable<IDrawObject> shapes, System.Action<CadCanvas, Window> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                DockPanel.SetDock(surface.SidePanel, Dock.Right);
                surface.SidePanel.Width = 260;
                surface.DockInspector(true);
                Window window = new() { Content = new DockPanel { Children = { surface.SidePanel, surface } }, Width = 900, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                foreach (IDrawObject shape in shapes)
                {
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, shape);
                }
                canvas.SetCommand(new SelectCommand());
                canvas.DoInvalidate();
                await Task.Delay(400).ConfigureAwait(true);
                await surface.SidePanel.Reading.WaitAsync(System.TimeSpan.FromSeconds(30)).ConfigureAwait(true);
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                test(canvas, window);
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
