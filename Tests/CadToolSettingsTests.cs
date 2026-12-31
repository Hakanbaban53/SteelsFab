using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAD.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>The values of a running tool stand beside the drawing, and those of a shape being drawn beside the pointer.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CadToolSettingsTests
    {
        private sealed class Drawing(Window window, CadCanvas canvas, CadCanvasControl surface)
        {
            public CadCanvas Canvas => canvas;

            public CadCanvasControl Surface => surface;

            public Window Window => window;

            public List<IDrawObject> Shapes => canvas.DataModel.ActiveDrawingObjects;

            public T Find<T>(string name) where T : Control
            {
                Dispatcher.UIThread.RunJobs();
                return Assert.Single(window.GetVisualDescendants().OfType<T>(), control => control.Name == name && control.IsEffectivelyVisible);
            }

            public TextBox Focused()
            {
                Dispatcher.UIThread.RunJobs();
                return Assert.IsType<TextBox>(window.FocusManager.GetFocusedElement(), exactMatch: false);
            }

            /// <summary>Types into the box that has the focus, as a person would.</summary>
            public void Type(string text, bool enter = true)
            {
                Dispatcher.UIThread.RunJobs();
                foreach (char letter in text)
                {
                    window.KeyTextInput(letter.ToString());
                    Dispatcher.UIThread.RunJobs();
                }

                if (enter)
                {
                    window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
                    window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
                    Dispatcher.UIThread.RunJobs();
                }
            }

            public void Press(string name)
            {
                Find<Button>(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Dispatcher.UIThread.RunJobs();
            }

            public T Start<T>(params IDrawObject[] selected) where T : ICommand, new()
            {
                foreach (IDrawObject shape in selected)
                {
                    canvas.DataModel.AddObjectToSelectedList(shape);
                }

                T command = new();
                canvas.SetCommand(command);
                command.Execute();
                Dispatcher.UIThread.RunJobs();
                return command;
            }

            public void Click(UnitPoint at, params IDrawObject[] hits)
            {
                ICommand command = canvas.CurrentCommand;
                command.Execute(at, CommandEnums.CommandSenderType.MouseDown);
                command.Execute(at, [.. hits], CommandEnums.CommandSenderType.MouseUp);
                Dispatcher.UIThread.RunJobs();
            }
        }

        private static RectangleTool Plate(double width = 200, double height = 100)
        {
            return RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), width, height));
        }

        private static CircleTool Circle(double x, double y, double radius)
        {
            return CircleTool.GetCircle(new CircleParameter(new UnitPoint(x, y), radius));
        }

        private static RectangleF Bounds(IEnumerable<IDrawObject> shapes)
        {
            return RectangleHelper.GetBoundingRectangle([.. shapes]);
        }

        [Theory]
        [InlineData(true, false, 220, 120)]
        [InlineData(true, true, 180, 80)]
        [InlineData(false, false, 220, 120)]
        public Task ATypedDistanceAndEnterOffsetTheSelectionInOrOut(bool docked, bool inside, double width, double height)
        {
            RectangleTool plate = Plate();
            return OnDrawing([plate], docked, drawing =>
            {
                _ = drawing.Start<OffsetCadCommand>(plate);
                Assert.Equal("toolDistance", drawing.Focused().Name);
                Assert.Equal(!docked, drawing.Surface.IsVisualAncestorOf(drawing.Focused()));
                if (inside)
                {
                    drawing.Find<RadioButton>("toolSideSecond").IsChecked = true;
                }

                drawing.Type("10");

                RectangleF offset = Bounds(drawing.Shapes.Where(shape => shape != plate));
                Assert.Equal(width, Math.Abs(offset.Width), 3);
                Assert.Equal(height, Math.Abs(offset.Height), 3);
                Assert.Contains(plate, drawing.Shapes);
                _ = Assert.IsType<NoneCommand>(drawing.Canvas.CurrentCommand);
                Assert.Empty(drawing.Window.GetVisualDescendants().OfType<CadToolSettings>());
                _ = drawing.Canvas.DataModel.DoUndo(drawing.Canvas);
                Assert.Same(plate, Assert.Single(drawing.Shapes));
            });
        }

        [Fact]
        public Task WithoutKeepOriginalTheOffsetTakesThePlaceOfTheShape()
        {
            RectangleTool plate = Plate();
            return OnDrawing([plate], docked: true, drawing =>
            {
                _ = drawing.Start<OffsetCadCommand>(plate);
                CheckBox keep = drawing.Find<CheckBox>("toolKeepOriginal");
                keep.IsChecked = false;
                drawing.Type("10", enter: false);
                drawing.Press("toolSideSecond");
                drawing.Press("toolSideFirst");
                Assert.Equal("toolDistance", drawing.Focused().Name);
                // Enter applies from anywhere in the panel and never changes the tick.
                _ = keep.Focus();
                drawing.Type(string.Empty);
                Assert.False(keep.IsChecked);

                Assert.DoesNotContain(plate, drawing.Shapes);
                Assert.Equal(220, Math.Abs(Bounds(drawing.Shapes).Width), 3);
            });
        }

        [Fact]
        public Task AShapePickedAfterTheToolStartedIsOffsetToTheClickedSide()
        {
            RectangleTool plate = Plate();
            return OnDrawing([plate], docked: true, drawing =>
            {
                _ = drawing.Start<OffsetCadCommand>();
                Assert.False(drawing.Find<Button>("toolApply").IsEnabled);
                drawing.Type("10", enter: false);
                drawing.Click(new UnitPoint(100, 0), plate);
                Assert.True(drawing.Find<Button>("toolApply").IsEnabled);
                Assert.Same(plate, Assert.Single(drawing.Shapes));
                drawing.Click(new UnitPoint(100, 50));

                Assert.Equal(180, Math.Abs(Bounds(drawing.Shapes.Where(shape => shape != plate)).Width), 3);
            });
        }

        [Fact]
        public Task ALineIsOffsetToTheClickedSideAndKeptWhenThatFails()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(30, 10)));
            return OnDrawing([line], docked: true, drawing =>
            {
                _ = drawing.Start<OffsetCadCommand>(line);
                Assert.DoesNotContain(drawing.Window.GetVisualDescendants().OfType<Button>(), button => button.Name == "toolApply" && button.IsEffectivelyVisible);
                drawing.Find<CheckBox>("toolKeepOriginal").IsChecked = false;
                _ = drawing.Find<TextBox>("toolDistance").Focus();
                drawing.Type("2");
                Assert.Same(line, Assert.Single(drawing.Shapes));

                drawing.Click(UnitPoint.Empty);
                Assert.Same(line, Assert.Single(drawing.Shapes));
                Assert.NotEmpty(drawing.Find<TextBlock>("toolError").Text!);

                drawing.Click(new UnitPoint(20, 15));
                Assert.Equal(12, Assert.IsType<LineTool>(Assert.Single(drawing.Shapes)).LineParam.StartPoint.YWhole, 6);
            });
        }

        [Fact]
        public Task SeparateHolesAreEachOffset()
        {
            CircleTool[] holes = [Circle(0, 0, 10), Circle(100, 0, 10), Circle(0, 100, 10)];
            return OnDrawing(holes, docked: true, drawing =>
            {
                _ = drawing.Start<OffsetCadCommand>(holes);
                drawing.Type("2");

                double[] radii = [.. drawing.Shapes.Except(holes).Select(shape => Assert.IsType<CircleParameter>(shape.ShapeParam).Radius)];
                Assert.Equal([12, 12, 12], radii);
            });
        }

        [Theory]
        [InlineData(typeof(RoundCornerCommand), "toolRadius")]
        [InlineData(typeof(ChamferLinesCommand), "toolFirstDistance")]
        [InlineData(typeof(StepLinesCommand), "toolFirstDistance")]
        public Task ACornerUsesTheTypedValueWithoutAskingAndTheNextCornerCanUseAnother(Type tool, string field)
        {
            LineTool[] edges =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0))),
                LineTool.GetLine(new LineParameter(new UnitPoint(100, 0), new UnitPoint(100, 100))),
                LineTool.GetLine(new LineParameter(new UnitPoint(100, 100), new UnitPoint(0, 100)))
            ];
            return OnDrawing(edges, docked: true, drawing =>
            {
                drawing.Canvas.PresentPropertyGrid = _ => throw new InvalidOperationException("The values stand in the panel.");
                drawing.Canvas.SetCommand(tool == typeof(RoundCornerCommand) ? new RoundCornerCommand()
                    : tool == typeof(ChamferLinesCommand) ? new ChamferLinesCommand() : new StepLinesCommand());
                Assert.Equal(field, drawing.Focused().Name);
                drawing.Type("20");
                drawing.Click(new UnitPoint(50, 0), edges[0]);
                drawing.Click(new UnitPoint(100, 50), edges[1]);
                Assert.Equal(80, edges[0].LineParam.EndPoint.X, 3);

                TextBox value = drawing.Find<TextBox>(field);
                _ = drawing.Surface.CanvasD2D.Focus();
                _ = value.Focus();
                drawing.Type("30", enter: false);
                drawing.Click(new UnitPoint(100, 50), edges[1]);
                drawing.Click(new UnitPoint(50, 100), edges[2]);
                Assert.Equal(70, edges[1].LineParam.EndPoint.Y, 3);

                _ = value.Focus();
                value.SelectAll();
                drawing.Type("500", enter: false);
                drawing.Click(new UnitPoint(50, 0), edges[0]);
                Assert.Equal(CommandEnums.CommandStatusExtended.Step2, drawing.Canvas.CurrentCommand.CurrentCommandStatusExtended);
            });
        }

        [Fact]
        public Task ATooLargeRadiusIsSaidInThePanelAndLeavesTheEdges()
        {
            LineTool[] edges =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0))),
                LineTool.GetLine(new LineParameter(new UnitPoint(100, 0), new UnitPoint(100, 100)))
            ];
            return OnDrawing(edges, docked: true, drawing =>
            {
                drawing.Canvas.SetCommand(new RoundCornerCommand());
                drawing.Type("500");
                drawing.Click(new UnitPoint(50, 0), edges[0]);
                drawing.Click(new UnitPoint(100, 50), edges[1]);

                Assert.NotEmpty(drawing.Find<TextBlock>("toolError").Text!);
                Assert.Equal(2, drawing.Shapes.Count);
                Assert.Equal(100, edges[0].LineParam.EndPoint.X, 6);
            });
        }

        [Fact]
        public Task AGridArrayIsAppliedFromThePanelInOneUndoStep()
        {
            CircleTool hole = Circle(10, 10, 5);
            return OnDrawing([hole], docked: true, drawing =>
            {
                _ = drawing.Start<CopyAsArrayByOptionCadCommand>(hole);
                Assert.Equal("toolColumns", drawing.Focused().Name);
                Assert.Equal("20", drawing.Find<TextBox>("toolStepX").Text);
                drawing.Type("3", enter: false);
                foreach ((string field, string value) in new[] { ("toolStepX", "40"), ("toolRows", "2"), ("toolStepY", "-25") })
                {
                    _ = drawing.Find<TextBox>(field).Focus();
                    drawing.Type(value, enter: false);
                }

                drawing.Press("toolApply");

                Assert.Equal(["10 -15", "10 10", "50 -15", "50 10", "90 -15", "90 10"], Centers(drawing));
                _ = drawing.Canvas.DataModel.DoUndo(drawing.Canvas);
                Assert.Same(hole, Assert.Single(drawing.Shapes));
            });
        }

        [Fact]
        public Task ACircularArrayTurnsAroundTheClickedCenter()
        {
            CircleTool hole = Circle(90, 50, 5);
            return OnDrawing([hole], docked: true, drawing =>
            {
                _ = drawing.Start<CopyAsArrayByOptionCadCommand>(hole);
                drawing.Find<RadioButton>("toolArraySecond").IsChecked = true;
                drawing.Click(new UnitPoint(40, 50));
                Assert.Equal("40", drawing.Find<TextBox>("toolCenterX").Text);
                Assert.Same(hole, Assert.Single(drawing.Shapes));
                _ = drawing.Find<TextBox>("toolCount").Focus();
                drawing.Type("4");

                Assert.Equal(["-10 50", "40 0", "40 100", "90 50"], Centers(drawing));
                _ = Assert.IsType<NoneCommand>(drawing.Canvas.CurrentCommand);
            });
        }

        [Fact]
        public Task ClosingThePanelKeepsTheToolAndWhatWasTyped()
        {
            RectangleTool plate = Plate();
            return OnDrawing([plate], docked: true, drawing =>
            {
                _ = drawing.Start<OffsetCadCommand>(plate);
                drawing.Type("15", enter: false);
                drawing.Surface.DockInspector(false);
                TextBox distance = drawing.Find<TextBox>("toolDistance");

                Assert.True(drawing.Surface.IsVisualAncestorOf(distance));
                Assert.Equal("15", distance.Text);
                drawing.Press("toolApply");
                Assert.Equal(230, Math.Abs(Bounds(drawing.Shapes).Width), 3);
            });
        }

        [Fact]
        public Task ATypedRotationWorksWithoutMovingAwayFromTheClickedPivot()
        {
            RectangleTool plate = Plate();
            return OnDrawing([plate], docked: true, drawing =>
            {
                UcRotateInputControl input = new();
                drawing.Surface.SetDrawingInput(input);
                drawing.Canvas.DataModel.AddObjectToSelectedList(plate);
                RotateCadCommand command = new(input);
                drawing.Canvas.SetCommand(command);
                command.Execute();
                Dispatcher.UIThread.RunJobs();
                Point at = drawing.Surface.TranslatePoint(new Point(200, 250), drawing.Window)!.Value;
                drawing.Window.MouseDown(at, MouseButton.Left);
                drawing.Window.MouseUp(at, MouseButton.Left);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal("txtAngle", drawing.Focused().Name);
                drawing.Type("30", enter: false);
                command.Execute(drawing.Canvas.MousePoint, CommandEnums.KeySenderType.KeyDown, Key.Enter);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal((200 * Math.Cos(Math.PI / 6)) + 50, Math.Abs(Bounds(drawing.Shapes).Width), 3);
                Assert.Equal(100 + (100 * Math.Cos(Math.PI / 6)), Math.Abs(Bounds(drawing.Shapes).Height), 3);
            });
        }

        [Fact]
        public Task ARealCanvasClickReturnsToTheLastArrayField()
        {
            CircleTool hole = Circle(20, 20, 5);
            return OnDrawing([hole], docked: true, drawing =>
            {
                _ = drawing.Start<CopyAsArrayByOptionCadCommand>(hole);
                TextBox step = drawing.Find<TextBox>("toolStepY");
                _ = step.Focus();
                step.SelectAll();
                Point at = drawing.Surface.TranslatePoint(new Point(200, 250), drawing.Window)!.Value;
                drawing.Window.MouseDown(at, MouseButton.Left);
                drawing.Window.MouseUp(at, MouseButton.Left);
                Dispatcher.UIThread.RunJobs();
                Assert.Same(step, drawing.Focused());
                drawing.Type("42", enter: false);
                Assert.Equal("42", step.Text);
            });
        }

        [Fact]
        public Task OffsetPreviewFollowsTypingAndSideWithoutChangingTheDrawing()
        {
            RectangleTool plate = Plate();
            return OnDrawing([plate], docked: true, drawing =>
            {
                OffsetCadCommand command = drawing.Start<OffsetCadCommand>(plate);
                drawing.Type("10", enter: false);
                Assert.Equal(220, Math.Abs(Bounds(command.Preview).Width), 3);
                Assert.Same(plate, Assert.Single(drawing.Shapes));
                drawing.Find<RadioButton>("toolSideSecond").IsChecked = true;
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(180, Math.Abs(Bounds(command.Preview).Width), 3);
                TextBox distance = drawing.Find<TextBox>("toolDistance");
                distance.Text = "-";
                Dispatcher.UIThread.RunJobs();
                Assert.Empty(command.Preview);
                Assert.True(distance.IsFocused);
                command.Cancel();
                Assert.Empty(command.Preview);
                Assert.Same(plate, Assert.Single(drawing.Shapes));
            });
        }

        [Fact]
        public Task ArrayPreviewIsTransientAndMatchesApply()
        {
            CircleTool hole = Circle(20, 20, 5);
            return OnDrawing([hole], docked: true, drawing =>
            {
                CopyAsArrayByOptionCadCommand command = drawing.Start<CopyAsArrayByOptionCadCommand>(hole);
                drawing.Find<TextBox>("toolColumns").Text = "3";
                drawing.Find<TextBox>("toolRows").Text = "2";
                drawing.Find<TextBox>("toolStepX").Text = "30";
                drawing.Find<TextBox>("toolStepY").Text = "40";
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(5, command.Preview.Count);
                RectangleF beforeApply = Bounds([hole, .. command.Preview]);
                Assert.Same(hole, Assert.Single(drawing.Shapes));
                drawing.Press("toolApply");
                Assert.Equal(beforeApply, Bounds(drawing.Shapes));
                Assert.Empty(command.Preview);
                _ = drawing.Canvas.DataModel.DoUndo(drawing.Canvas);
                Assert.Same(hole, Assert.Single(drawing.Shapes));
            });
        }

        [Fact]
        public Task ArrayRejectsHugeAndFractionalCountsWithoutAllocatingCopies()
        {
            CircleTool hole = Circle(20, 20, 5);
            return OnDrawing([hole], docked: true, drawing =>
            {
                CopyAsArrayByOptionCadCommand command = drawing.Start<CopyAsArrayByOptionCadCommand>(hole);
                drawing.Find<TextBox>("toolColumns").Text = "1000000000";
                Dispatcher.UIThread.RunJobs();
                Assert.Empty(command.Preview);
                drawing.Press("toolApply");
                Assert.Same(hole, Assert.Single(drawing.Shapes));
                Assert.Same(command, drawing.Canvas.CurrentCommand);
                drawing.Find<TextBox>("toolColumns").Text = "1.5";
                Dispatcher.UIThread.RunJobs();
                Assert.Empty(command.Preview);
                command.Cancel();
                Assert.Empty(command.Preview);
            });
        }

        [Fact]
        public Task TheValuesOfADrawnShapeFollowThePointerAndStayInside()
        {
            return OnDrawing([], docked: true, drawing =>
            {
                UcDrawLineInputControl input = new();
                drawing.Surface.SetDrawingInput(input);
                drawing.Canvas.SetDrawingShape(CommonEnums.EShape.Line);
                drawing.Canvas.SetCommand(new DrawCommand(input));

                Rect At(double x, double y)
                {
                    Point pointer = drawing.Surface.TranslatePoint(new Point(x, y), drawing.Window)!.Value;
                    drawing.Window.MouseMove(pointer);
                    Dispatcher.UIThread.RunJobs();
                    drawing.Window.MouseMove(pointer + new Point(1, 0));
                    Dispatcher.UIThread.RunJobs();
                    return new Rect(input.TranslatePoint(default, drawing.Surface)!.Value, input.Bounds.Size);
                }

                Rect middle = At(200, 200);
                Assert.InRange(middle.X, 210, 240);
                Assert.InRange(middle.Y, 210, 270);
                Size room = drawing.Surface.Bounds.Size;
                Rect corner = At(room.Width - 5, room.Height - 5);
                Assert.True(corner.Right < room.Width - 5);
                Assert.True(new Rect(room).Contains(corner));
            });
        }

        private static string[] Centers(Drawing drawing)
        {
            return [.. drawing.Shapes.Select(shape => ((CircleParameter)shape.ShapeParam).CenterPoint)
                .Select(center => $"{Math.Round(center.X) + 0.0} {Math.Round(center.Y) + 0.0}").Order(StringComparer.Ordinal)];
        }

        private static async Task OnDrawing(IEnumerable<IDrawObject> shapes, bool docked, Action<Drawing> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                // The tool saves its last choices, so an earlier test's choices must not become this test's defaults.
                canvas.ConfigurationSettings.OffsetInputCadParam = new();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                DockPanel.SetDock(surface.SidePanel, Dock.Right);
                surface.SidePanel.Width = 260;
                surface.DockInspector(docked);
                Window window = new() { Content = new DockPanel { Children = { surface.SidePanel, surface } }, Width = 1000, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                foreach (IDrawObject shape in shapes)
                {
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, shape);
                }

                canvas.SetCommand(new SelectCommand());
                Dispatcher.UIThread.RunJobs();
                test(new Drawing(window, canvas, surface));
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
