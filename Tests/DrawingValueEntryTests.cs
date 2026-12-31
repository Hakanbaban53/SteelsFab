using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Typing sizes while drawing, and placing and reading shapes afterwards.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class DrawingValueEntryTests
    {
        [Fact]
        public Task TypingASizeResizesThePreviewAtOnce()
        {
            return OnUiThread(() =>
            {
                UcDrawRectangleInputControl input = new();
                using Drawing drawing = new(CommonEnums.EShape.Rectangle, input);
                drawing.Click(0, 0);
                drawing.MoveTo(40, 30);
                Assert.Equal(40, input.RectangleWidth.Value);

                drawing.Type("txtWidth", "300");

                RectangleParameter preview = Assert.IsType<RectangleParameter>(drawing.Canvas.NewDrawingObject?.ShapeParam);
                Assert.Equal(300, input.RectangleWidth.Value);
                Assert.Equal(300, Math.Abs(preview.Width), 6);
                Assert.Equal(30, Math.Abs(preview.Height), 6);
            });
        }

        [Fact]
        public Task EnterWaitsUntilBothSidesHaveASize()
        {
            return OnUiThread(() =>
            {
                UcDrawRectangleInputControl input = new();
                using Drawing drawing = new(CommonEnums.EShape.Rectangle, input);
                drawing.Click(0, 0);
                drawing.Type("txtWidth", "300");

                drawing.PressEnter();

                Assert.NotNull(drawing.Canvas.NewDrawingObject);
                Assert.True(drawing.Field("txtHeight").IsFocused);

                drawing.Type("txtHeight", "200");
                drawing.PressEnter();

                Assert.Null(drawing.Canvas.NewDrawingObject);
                IDrawObject added = Assert.Single(drawing.Canvas.DataModel.ActiveDrawingObjects);
                RectangleParameter rectangle = Assert.IsType<RectangleParameter>(added.ShapeParam);
                Assert.Equal(300, Math.Abs(rectangle.Width), 6);
                Assert.Equal(200, Math.Abs(rectangle.Height), 6);
            });
        }

        [Fact]
        public Task TypingADiameterSetsTheRadius()
        {
            return OnUiThread(() =>
            {
                UcDrawCircleInputControl input = new();
                using Drawing drawing = new(CommonEnums.EShape.Circle, input);
                drawing.Click(0, 0);
                drawing.MoveTo(10, 0);
                Assert.Equal(10, input.Radius.Value);

                drawing.Type("txtDiameter", "50");

                CircleParameter preview = Assert.IsType<CircleParameter>(drawing.Canvas.NewDrawingObject?.ShapeParam);
                Assert.Equal(25, input.Radius.Value);
                Assert.Equal(25, preview.Radius, 6);
            });
        }

        [Fact]
        public Task FocusReturnsToTheFieldChosenForTheStep()
        {
            return OnUiThread(() =>
            {
                UcDrawCircleInputControl input = new();
                using Drawing drawing = new(CommonEnums.EShape.Circle, input);
                drawing.Click(0, 0);
                drawing.MoveTo(10, 0);
                _ = drawing.Surface.CanvasD2D.Focus();
                Assert.False(input.IsKeyboardFocusWithin);

                input.FocusInput();

                Assert.True(drawing.Field("txtDiameter").IsFocused);
            });
        }

        [Theory]
        [InlineData("12,5")]
        [InlineData("12.5")]
        public Task CommaAndDotAreBothTheDecimalSeparator(string typed)
        {
            return OnUiThread(() =>
            {
                DrawingNumericTextBox field = new();
                DoubleProperty property = new(field);
                Window window = new() { Content = field };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                Assert.True(field.Focus());

                foreach (char character in typed)
                {
                    window.KeyTextInput(character.ToString());
                }

                Assert.Equal(12.5, property.Value);
                Assert.Equal(CommandEnums.InputPropertyStatus.Locked, property.Status);
                window.Close();
            });
        }

        [Fact]
        public Task LeavingAnUntouchedFieldDoesNotLockIt()
        {
            return OnUiThread(() =>
            {
                DrawingNumericTextBox field = new() { Text = "441.402" };
                DoubleProperty property = new(field);
                property.SetValue(441.40234);

                property.UpdateValue();

                Assert.Equal(CommandEnums.InputPropertyStatus.Unlocked, property.Status);
                Assert.Equal(441.40234, property.Value);
            });
        }

        [Fact]
        public Task DraggingAShapeMovesItAndKeepsItSelected()
        {
            return OnUiThread(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                Window window = new() { Content = surface, Width = 800, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                // The move preview lives in a layer that the first painted frame creates.
                _ = window.CaptureRenderedFrame();
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                canvas.SetCommand(new SelectCommand());

                // Canvas pointer positions have Y pointing down.
                canvas.OnMouseLeftButtonDown(new PointF(50, 0));
                canvas.OnMouseMove(new PointF(80, -40));
                _ = Assert.IsType<MoveCommand>(canvas.CurrentCommand);
                canvas.OnMouseLeftButtonUp(new PointF(80, -40));

                _ = Assert.IsType<SelectCommand>(canvas.CurrentCommand);
                Assert.Same(line, Assert.Single(canvas.DataModel.SelectedObjects));
                Assert.Equal(30, line.LineParam.StartPoint.X, 6);
                Assert.Equal(40, line.LineParam.StartPoint.Y, 6);

                _ = canvas.DataModel.DoUndo(canvas);
                Assert.Equal(0, line.LineParam.StartPoint.X, 6);
                Assert.Equal(0, line.LineParam.StartPoint.Y, 6);
                window.Close();
            });
        }

        [Fact]
        public Task DraggingACornerPlacesItOnRelease()
        {
            return OnUiThread(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                canvas.SetDrawingInputControl = (_, _, _) => { };
                canvas.GetDrawingInputControl = () => null!;
                Window window = new() { Content = surface, Width = 800, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                canvas.SetCommand(new SelectCommand());
                canvas.DataModel.AddObjectToSelectedList(line);

                canvas.OnMouseLeftButtonDown(new PointF(100, 0));
                canvas.OnMouseMove(new PointF(150, -20));
                canvas.OnMouseLeftButtonUp(new PointF(150, -20));

                _ = Assert.IsType<SelectCommand>(canvas.CurrentCommand);
                Assert.Same(line, Assert.Single(canvas.DataModel.SelectedObjects));
                Assert.Equal(150, line.LineParam.EndPoint.X, 6);
                Assert.Equal(20, line.LineParam.EndPoint.Y, 6);
                window.Close();
            });
        }

        [Theory]
        [InlineData(5, 5)]
        [InlineData(1.6, 2)]
        [InlineData(16, 20)]
        [InlineData(0.3, 0.5)]
        public void GridStepFollowsTheOneTwoFiveSequence(double minimum, double expected)
        {
            Assert.Equal(expected, CoOrdinateHelper.GridInterval(minimum), 9);
        }

        [Fact]
        public Task SelectionReadsAsLengthOrAsWidthByHeight()
        {
            return OnUiThread(() =>
            {
                LineTool bottom = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(300, 0)));
                LineTool side = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(0, 200)));
                CultureInfo culture = CultureInfo.InvariantCulture;

                Assert.Equal("300", CadCanvasControl.SelectionSizeText([bottom], bottom.GetBoundingRectWOThreshold(), SelectionFrame.Of([bottom], _ => null), culture));
                Assert.Equal("300 × 200", CadCanvasControl.SelectionSizeText([bottom, side],
                    RectangleF.Union(bottom.GetBoundingRectWOThreshold(), side.GetBoundingRectWOThreshold()), SelectionFrame.Of([bottom, side], _ => null), culture));
            });
        }

        private static async Task OnUiThread(Action test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                test();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private sealed class Drawing : IDisposable
        {
            private readonly Window window;
            private readonly UcDrawingInputControlBase input;
            private readonly DrawCommand command;

            public Drawing(CommonEnums.EShape shape, UcDrawingInputControlBase input)
            {
                this.input = input;
                Canvas.Initialize();
                Surface = new CadCanvasControl { CurrentCanvas = Canvas };
                Canvas.DirectXCanvas = Surface;
                window = new Window { Content = Surface, Width = 800, Height = 600 };
                window.Show();
                Canvas.SetDrawingShape(shape);
                command = new DrawCommand(input);
                Canvas.SetCommand(command);
                command.Execute();
                Surface.SetDrawingInput(input);
                Dispatcher.UIThread.RunJobs();
            }

            public CadCanvas Canvas { get; } = new();

            public CadCanvasControl Surface { get; }

            public TextBox Field(string name)
            {
                return Assert.IsType<TextBox>(input.FindControl<TextBox>(name), exactMatch: false);
            }

            public void Click(double x, double y)
            {
                Canvas.MousePoint = new UnitPoint(x, y);
                command.Execute(Canvas.MousePoint, CommandEnums.CommandSenderType.MouseDown);
                Dispatcher.UIThread.RunJobs();
            }

            public void MoveTo(double x, double y)
            {
                Canvas.MousePoint = new UnitPoint(x, y);
                command.Execute(Canvas.MousePoint, CommandEnums.CommandSenderType.MouseMove);
                Dispatcher.UIThread.RunJobs();
            }

            public void Type(string fieldName, string text)
            {
                TextBox field = Field(fieldName);
                _ = field.Focus();
                field.SelectAll();
                foreach (char character in text)
                {
                    window.KeyTextInput(character.ToString());
                    Dispatcher.UIThread.RunJobs();
                }
            }

            public void PressEnter()
            {
                command.Execute(Canvas.MousePoint, CommandEnums.KeySenderType.KeyDown, Key.Enter);
                Dispatcher.UIThread.RunJobs();
            }

            public void Dispose()
            {
                window.Close();
            }
        }
    }
}
