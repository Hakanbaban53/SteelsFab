using System;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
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

        /// <summary>A hole against the edge lies in its plate wherever that is and however it leans; one over the edge does not.</summary>
        [Theory]
        [InlineData(0, 1)]
        [InlineData(0.5, 0)]
        public void AHoleAgainstTheEdgeLiesInItsPlate(double over, int depth)
        {
            for (int angle = 0; angle < 90; angle += 3)
            {
                (double sin, double cos) = Math.SinCos(angle * Math.PI / 180);
                (double X, double Y) At(double along, double up)
                {
                    return ((angle * 41.37) + (along * cos) - (up * sin), (angle * 17.91) + (along * sin) + (up * cos));
                }

                LineTool Side((double X, double Y) from, (double X, double Y) to)
                {
                    return Line(from.X, from.Y, to.X, to.Y);
                }

                double radius = 3 + (angle / 7.0);
                (double x, double y) = At(50, radius - over);

                DrawingParts parts = DrawingParts.Read([Side(At(0, 0), At(100, 0)), Side(At(100, 0), At(100, 50)), Side(At(100, 50), At(0, 50)),
                    Side(At(0, 50), At(0, 0)), Circle(x, y, 2 * radius)]);

                Assert.Equal(depth, Assert.Single(parts.Groups, group => group.Kind == DrawingPartKind.Hole).Depth);
            }
        }

        [Fact]
        public void ASquareCutOutOfADiscLiesInIt()
        {
            Assert.Equal(["0 1 Plate Ø100", "1 1 Cutout 60 × 40"], Describe(DrawingParts.Read([Circle(0, 0, 100), Rectangle(-30, -20, 60, 40)])));
            // Its corners reach over the edge of the disc, though it is no wider than the disc.
            Assert.DoesNotContain(DrawingParts.Read([Circle(0, 0, 100), Rectangle(-40, -40, 80, 80)]).Groups, group => group.Depth > 0);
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

        /// <summary>However a plate lies on the drawing, it is the same plate to cut.</summary>
        [Theory]
        [InlineData(30)]
        [InlineData(45)]
        [InlineData(-72.5)]
        [InlineData(90)]
        public void ATurnedPlateCountsWithItsEquals(double angle)
        {
            IDrawObject[] turned = [Rectangle(200, 0, 100, 50), Circle(220, 25, 10)];
            IDrawObject[] lines = [Line(400, 0, 500, 0), Line(500, 0, 500, 50), Line(500, 50, 400, 50), Line(400, 50, 400, 0), Circle(420, 25, 10)];
            foreach (IDrawObject shape in turned)
            {
                shape.RotateShape(angle, new UnitPoint(250, 25));
            }
            foreach (IDrawObject shape in lines)
            {
                shape.RotateShape(angle, new UnitPoint(450, 25));
            }

            DrawingParts parts = DrawingParts.Read([Rectangle(0, 0, 100, 50), Circle(20, 25, 10), .. turned, .. lines]);

            Assert.Equal(["0 3 Plate 100 × 50", "1 3 Hole Ø10"], Describe(parts));
        }

        /// <summary>The same plate turned or turned over is one part; a hole at another place, or another outline as large, makes a new one.</summary>
        [Theory]
        [InlineData(20, 15, 20, 15, 0, 1)]
        [InlineData(20, 15, 80, 35, 0, 1)]
        [InlineData(20, 15, 80, 15, 0, 1)]
        [InlineData(20, 15, 20, 15, 33, 1)]
        [InlineData(20, 15, 80, 35, 120, 1)]
        [InlineData(20, 15, 50, 25, 0, 2)]
        [InlineData(20, 15, 50, 25, 33, 2)]
        [InlineData(30, 25, 50, 45, 0, 2)]
        public void PlatesAreEqualOnlyWithTheirHolesAtTheSamePlace(double x, double y, double otherX, double otherY, double angle, int kinds)
        {
            IDrawObject[] other = [Rectangle(200, 0, 100, 50), Circle(200 + otherX, otherY, 8)];
            foreach (IDrawObject shape in other)
            {
                shape.RotateShape(angle, new UnitPoint(250, 25));
            }

            DrawingParts parts = DrawingParts.Read([Rectangle(0, 0, 100, 50), Circle(x, y, 8), .. other]);

            Assert.Equal(kinds, parts.Groups.Count(group => group.Depth == 0));
        }

        [Fact]
        public void HolesThatShareTheirDistancesButNotTheirPlacesMakeAnotherPlate()
        {
            DrawingParts parts = DrawingParts.Read(
            [
                Rectangle(0, 0, 100, 50), Circle(20, 10, 8), Circle(80, 10, 8),
                Rectangle(200, 0, 100, 50), Circle(220, 10, 8), Circle(280, 40, 8),
                Rectangle(400, 0, 100, 50), Circle(420, 40, 8), Circle(480, 40, 8)
            ]);

            Assert.Equal(["0 2 Plate 100 × 50", "1 4 Hole Ø8", "0 1 Plate 100 × 50", "1 2 Hole Ø8"], Describe(parts));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(33)]
        [InlineData(90)]
        [InlineData(141)]
        public void RoundPlatesAndRoundedOnesCountTogetherWhenTurned(double angle)
        {
            IDrawObject[] flange = [Circle(300, 0, 100), Circle(330, 0, 8), Circle(270, 0, 8), Circle(300, 20, 5)];
            IDrawObject[] rounded = [RoundedRectangle.Create(new RectangleF(200, 200, 100, 50), 10, Rectangle(0, 0, 1, 1)), Circle(220, 215, 8)];
            foreach (IDrawObject shape in flange.Concat(rounded))
            {
                shape.RotateShape(angle, new UnitPoint(300, 0));
            }

            DrawingParts parts = DrawingParts.Read(
            [
                Circle(0, 0, 100), Circle(30, 0, 8), Circle(-30, 0, 8), Circle(0, 20, 5), .. flange,
                RoundedRectangle.Create(new RectangleF(0, 200, 100, 50), 10, Rectangle(0, 0, 1, 1)), Circle(20, 215, 8), .. rounded
            ]);

            Assert.Equal([2, 2], parts.Groups.Where(group => group.Depth == 0).Select(group => group.Count));
        }

        [Theory]
        [InlineData(0, false)]
        [InlineData(33, true)]
        [InlineData(90, true)]
        [InlineData(141, false)]
        public void OtherOutlinesAreComparedByDirectionToo(double angle, bool over)
        {
            static LineTool[] Corner(double notchWidth, double notchHeight)
            {
                (double X, double Y)[] corners = [(0, 0), (100, 0), (100, 50 - notchHeight), (100 - notchWidth, 50 - notchHeight), (100 - notchWidth, 50), (0, 50)];
                return [.. corners.Select((corner, i) => Line(corner.X, corner.Y, corners[(i + 1) % 6].X, corners[(i + 1) % 6].Y))];
            }

            UnitPoint middle = new(((50 * 5000) - (85 * 600)) / 4400.0, ((25 * 5000) - (40 * 600)) / 4400.0);
            IDrawObject[] angled = [.. Corner(30, 20), Circle(middle.XWhole + 20, middle.YWhole, 8), Rectangle(5, 5, 10, 4)];
            IDrawObject[] flange = [Circle(0, 0, 100), Circle(40, 0, 8), Circle(0, 40, 8), Circle(0, 0, 20)];
            IDrawObject[][] plates =
            [
                angled, Placed(angled),
                // The hole is as far from the middle, but in another direction.
                [.. Corner(30, 20), Circle(middle.XWhole, middle.YWhole + 20, 8), Rectangle(5, 5, 10, 4)],
                // The same size, area and length of cut.
                Corner(30, 20), Placed(Corner(30, 20)), Corner(20, 30), Corner(30, 20.1),
                [Rectangle(-50, -50, 300, 200), .. Corner(30, 20)], [Rectangle(-50, -50, 300, 200), .. Corner(20, 30)],
                flange, Placed(flange),
                [Circle(0, 0, 100), Circle(40, 0, 8), Circle(-40, 0, 8), Circle(0, 0, 20)]
            ];

            DrawingParts parts = DrawingParts.Read(plates.SelectMany((plate, i) => plate.Select(shape =>
            {
                IDrawObject moved = shape.Clone();
                moved.Move(new UnitPoint(1000 * i, 0));
                return moved;
            })));

            Assert.Equal([1, 1, 1, 1, 1, 1, 2, 2, 2], parts.Groups.Where(group => group.Depth == 0).Select(group => group.Count).Order());

            IDrawObject[] Placed(IDrawObject[] plate)
            {
                IDrawObject[] placed = [.. plate.Select(shape => shape.Clone())];
                if (over)
                {
                    CanvasCommandHelper.HandleFlipForCAD([.. placed], CommonEnums.EFlipType.XFlip);
                }
                foreach (IDrawObject shape in placed)
                {
                    shape.RotateShape(angle, new UnitPoint(50, 25));
                }
                return placed;
            }
        }

        [Fact]
        public void ALyingSlotIsNotAStandingOne()
        {
            DrawingParts parts = DrawingParts.Read(
            [
                Rectangle(0, 0, 100, 50), Rectangle(40, 20, 20, 10),
                Rectangle(200, 0, 100, 50), Rectangle(245, 15, 10, 20)
            ]);

            Assert.Equal(["0 1 Plate 100 × 50", "1 1 Cutout 20 × 10", "0 1 Plate 100 × 50", "1 1 Cutout 20 × 10"], Describe(parts));
        }

        [Fact]
        public void OutlinesOfTheSameSizeButAnotherFormAreDifferentPlates()
        {
            static LineTool[] Outline(double at, params (double X, double Y)[] corners)
            {
                return [.. corners.Select((corner, i) => Line(at + corner.X, corner.Y, at + corners[(i + 1) % corners.Length].X, corners[(i + 1) % corners.Length].Y))];
            }

            DrawingParts parts = DrawingParts.Read(
            [
                .. Outline(0, (0, 0), (100, 0), (100, 20), (20, 20), (20, 50), (0, 50)),
                .. Outline(200, (0, 0), (100, 0), (100, 40), (20, 40), (20, 50), (0, 50)),
                .. Outline(400, (0, 0), (100, 0), (100, 50), (80, 50), (80, 20), (0, 20))
            ]);

            Assert.Equal(["0 1 Plate 100 × 50", "0 2 Plate 100 × 50"], Describe(parts));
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

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void AMirroredRoundedPlateStaysAPlate(bool sideways)
        {
            IDrawObject rounded = RoundedRectangle.Create(new RectangleF(0, 0, 200, 100), 15, Rectangle(0, 0, 200, 100));
            CanvasCommandHelper.HandleFlipForCAD([rounded], sideways ? CommonEnums.EFlipType.XFlip : CommonEnums.EFlipType.YFlip);

            DrawingParts parts = DrawingParts.Read([rounded, Circle(50, 50, 12)]);

            Assert.Equal(["0 1 Plate 200 × 100", "1 1 Hole Ø12"], Describe(parts));
            // Cutting reads outlines this way.
            _ = Assert.Single(CloseShapeTool.GetClosedShape([rounded.Clone()], CommonConstants.MeetTolerance, keepOpenShapes: true, keepOriginals: true));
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
                Press(window, "Hole 4 × Ø20");

                AssertSame(holes, canvas.DataModel.SelectedObjects);
                // The parts stay in sight, with the selected ones marked.
                Assert.Equal(3, Rows(window).Count());
                Assert.Equal("Hole 4 × Ø20", AutomationProperties.GetName(Assert.Single(Rows(window), row => row.Classes.Contains("chosen"))));
                Assert.Equal("20", CadInspectorTests.Box(window, "inspectorDiameter").Text);

                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorDiameter"), "24");
                Assert.All(holes, hole => Assert.Equal(12, ((CircleParameter)hole.ShapeParam).Radius, 6));

                _ = canvas.DataModel.DoUndo(canvas);
                Assert.All(holes, hole => Assert.Equal(10, ((CircleParameter)hole.ShapeParam).Radius, 6));
            });
        }

        /// <summary>The turned line fills the same box as before, but the triangle it belonged to is open now.</summary>
        [Fact]
        public async Task TheListFollowsAnEditThatKeepsEveryBox()
        {
            IDrawObject side = Line(100, 100, 0, 0);
            await OnDrawing([Line(0, 0, 100, 0), Line(100, 0, 100, 100), side], async (canvas, window) =>
            {
                _ = Assert.Single(PlateRows());

                RotateCadCommand.Rotate(canvas, [side], 90, new UnitPoint(50, 50));
                await Reread(canvas, window).ConfigureAwait(true);
                Assert.Empty(PlateRows());

                _ = canvas.DataModel.DoUndo(canvas);
                canvas.DoInvalidate();
                await Reread(canvas, window).ConfigureAwait(true);
                _ = Assert.Single(PlateRows());

                Button[] PlateRows()
                {
                    return [.. Rows(window).Where(row => row.DataContext is DrawingPartGroup { Kind: DrawingPartKind.Plate })];
                }
            }).ConfigureAwait(true);
        }

        /// <summary>The list gets shorter when something is selected, and must still show the row that was selected.</summary>
        [Fact]
        public Task SelectingAShapeBringsItsRowIntoView()
        {
            IDrawObject[] plates = [.. Enumerable.Range(0, 9).Select(index => Rectangle(0, index * 100, 100 - (index * 10), 5))];
            return OnDrawing(plates, (canvas, window) =>
            {
                canvas.DataModel.AddObjectToSelectedList(plates[^1]);
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();

                Button row = Assert.Single(Rows(window), row => row.Classes.Contains("chosen"));
                ScrollViewer view = row.FindAncestorOfType<ScrollViewer>()!;
                double top = row.TranslatePoint(default, view)!.Value.Y;
                Assert.InRange(top, 0, view.Bounds.Height - row.Bounds.Height + 0.5);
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

                Assert.DoesNotContain(window.GetVisualDescendants().OfType<TextBox>(), box => box.IsEffectivelyVisible && box.Name == "inspectorDiameter");
            });
        }

        /// <summary>The plate is the area to line up in, so a hole goes to its middle and the plate stays.</summary>
        [Fact]
        public Task AlignButtonsCenterAHoleInItsPlateAsOneUndoStep()
        {
            return OnDrawing([Line(0, 0, 300, 0), Line(300, 0, 300, 200), Line(300, 200, 0, 200), Line(0, 200, 0, 0), Circle(40, 60, 20)], (canvas, window) =>
            {
                canvas.SelectAll();
                Dispatcher.UIThread.RunJobs();
                Assert.False(Align(CadAlign.SpreadAcross).IsEnabled);
                Align(CadAlign.Center).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Dispatcher.UIThread.RunJobs();

                Assert.Equal((150, 60), Hole());
                Assert.Equal(5, canvas.DataModel.SelectedCount);
                Assert.Equal(300, canvas.DataModel.ActiveDrawingObjects.Max(shape => shape.GetBoundingRectWOThreshold().Right), 4);
                _ = canvas.DataModel.DoUndo(canvas);
                Assert.Equal((40, 60), Hole());

                Button Align(CadAlign how)
                {
                    return window.GetVisualDescendants().OfType<Button>().Single(button => button.Name == $"align{how}");
                }

                (int, int) Hole()
                {
                    UnitPoint center = canvas.DataModel.ActiveDrawingObjects.Select(shape => shape.ShapeParam).OfType<CircleParameter>().Single().CenterPoint;
                    return ((int)Math.Round(center.X), (int)Math.Round(center.Y));
                }
            });
        }

        [Fact]
        public Task SeveralShapesGetTheirSizeAndPlaceTogether()
        {
            return OnDrawing([Rectangle(0, 0, 100, 50), Circle(200, 25, 20), Circle(300, 25, 40)], (canvas, window) =>
            {
                canvas.SelectAll();
                Dispatcher.UIThread.RunJobs();
                Assert.Equal("320", CadInspectorTests.Box(window, "inspectorWidth").Text);
                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorWidth"), "640");
                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorX"), "10");
                RectangleF all = RectangleHelper.GetExactBounds([.. canvas.DataModel.SelectedObjects]);
                Assert.Equal((10, 640, 100), ((int)Math.Round(all.X), (int)Math.Round(all.Width), (int)Math.Round(all.Height)));

                window.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "alignSpreadAcross").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                RectangleF[] row = [.. canvas.DataModel.SelectedObjects.Select(shape => shape.GetBoundingRectWOThreshold()).OrderBy(box => box.X)];
                Assert.Equal(row[1].X - row[0].Right, row[2].X - row[1].Right, 3);
                Assert.Equal(650, row[2].Right, 3);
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
            return window.GetVisualDescendants().OfType<Button>().Where(button => button.Classes.Contains("part-row") && !button.Classes.Contains("align") && button.IsEffectivelyVisible);
        }

        private static void Press(Window window, string name)
        {
            Rows(window).Single(row => AutomationProperties.GetName(row) == name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
        }

        private static async Task Reread(CadCanvas canvas, Window window)
        {
            await Task.Delay(400).ConfigureAwait(true);
            await ((CadCanvasControl)canvas.DirectXCanvas!).SidePanel.Reading.WaitAsync(System.TimeSpan.FromSeconds(30)).ConfigureAwait(true);
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
        }

        private static Task OnDrawing(IEnumerable<IDrawObject> shapes, System.Action<CadCanvas, Window> test)
        {
            return OnDrawing(shapes, (canvas, window) =>
            {
                test(canvas, window);
                return Task.CompletedTask;
            });
        }

        private static async Task OnDrawing(IEnumerable<IDrawObject> shapes, System.Func<CadCanvas, Window, Task> test)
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
                await Reread(canvas, window).ConfigureAwait(true);
                await test(canvas, window).ConfigureAwait(true);
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
