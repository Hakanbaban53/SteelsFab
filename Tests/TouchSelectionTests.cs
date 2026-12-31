using System;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.Desktop.Windows;
using Xunit;
using Point = Avalonia.Point;
using Pointer = Avalonia.Input.Pointer;

namespace SteelsFab.Tests
{
    /// <summary>Selecting several shapes with a finger, which has no Ctrl key.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class TouchSelectionTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task HoldingAShapeSelectsItAndTapsAddAndTakeOut(bool cam)
        {
            return OnCanvas(cam, (canvas, surface, finger) =>
            {
                Assert.False(canvas.IsMultiSelecting);
                finger.Hold(Edge(0));
                Assert.True(canvas.IsMultiSelecting);
                Assert.Equal(1, canvas.DataModel.SelectedCount);

                finger.Tap(Edge(1));
                finger.Tap(Edge(2));
                Assert.Equal(3, canvas.DataModel.SelectedCount);
                finger.Tap(Edge(1));
                Assert.Equal(2, canvas.DataModel.SelectedCount);
                // A tap beside the shapes keeps what was gathered.
                finger.Tap(new UnitPoint(175, 85));
                Assert.Equal(2, canvas.DataModel.SelectedCount);

                canvas.StopMultiSelect();
                Assert.Equal(2, canvas.DataModel.SelectedCount);
                finger.Tap(Edge(1));
                Assert.Equal(1, canvas.DataModel.SelectedCount);
            });
        }

        /// <summary>A line is thinner than a finger, so a tap beside it still selects it, and one far away does not.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task ATapBesideAnEdgeSelectsItsShape(bool cam)
        {
            return OnCanvas(cam, (canvas, surface, finger) =>
            {
                double pixel = 1 / surface.CanvasD2D.ViewScale;
                finger.Tap(new UnitPoint(-14 * pixel, 25));
                Assert.Equal(1, canvas.DataModel.SelectedCount);
                canvas.DeselectShapes();
                canvas.SetCommand(new SelectCommand());
                finger.Tap(new UnitPoint(-34 * pixel, 25));
                Assert.Equal(0, canvas.DataModel.SelectedCount);
            });
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task ADraggedBoxShowsWhileItGrowsAndOnlyAdds(bool cam)
        {
            return OnCanvas(cam, (canvas, surface, finger) =>
            {
                canvas.StartMultiSelect();
                finger.Tap(Edge(0));
                finger.Press(new UnitPoint(-20, -20));
                finger.Move(new UnitPoint(60, 40));
                finger.Move(new UnitPoint(170, 75));
                Assert.NotNull(canvas.SelectionRectangle);
                finger.Release(new UnitPoint(170, 75));
                Assert.Null(canvas.SelectionRectangle);
                Assert.Equal(2, canvas.DataModel.SelectedCount);
                Assert.True(canvas.IsMultiSelecting);
            });
        }

        [Fact]
        public Task ASecondFingerGivesUpTheBoxAndZooms()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                canvas.StartMultiSelect();
                finger.Press(new UnitPoint(-20, -20));
                finger.Move(new UnitPoint(60, 40));
                Assert.NotNull(canvas.SelectionRectangle);
                using Finger second = new(surface, finger.Window);
                second.Press(new UnitPoint(150, 80));
                Assert.Null(canvas.SelectionRectangle);
                second.Release(new UnitPoint(150, 80));
                finger.Release(new UnitPoint(60, 40));
                Assert.Equal(0, canvas.DataModel.SelectedCount);
            });
        }

        /// <summary>The handles of a small hole would cover it, so a drag moves it; its diameter is not to change by accident.</summary>
        [Fact]
        public Task ASmallSelectedHoleMovesWithTheFingerAndKeepsItsDiameter()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                CircleTool hole = CircleTool.GetCircle(new CircleParameter(new UnitPoint(75, 25), 4));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, hole);
                finger.Tap(new UnitPoint(75, 29));
                Assert.Same(hole, Assert.Single(canvas.DataModel.SelectedObjects));

                finger.Press(new UnitPoint(75, 29));
                finger.Move(new UnitPoint(75, 49));
                _ = Assert.IsType<MoveCommand>(canvas.CurrentCommand);
                finger.Move(new UnitPoint(75, 79));
                finger.Release(new UnitPoint(75, 79));

                CircleParameter moved = Assert.IsType<CircleParameter>(Assert.Single(canvas.DataModel.SelectedObjects).ShapeParam);
                Assert.Equal(4, moved.Radius, 6);
                Assert.InRange(moved.CenterPoint.Y, 65, 85);
                _ = Assert.IsType<SelectCommand>(canvas.CurrentCommand);
            });
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task ACornerOfASelectedRectangleFollowsTheFingerAndASecondFingerPutsItBack(bool secondFinger)
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                canvas.SetDrawingInputControl = (_, _, _) => { };
                canvas.GetDrawingInputControl = () => null!;
                finger.Tap(Edge(1));
                finger.Press(new UnitPoint(150, 50));
                finger.Move(new UnitPoint(170, 60));
                finger.Move(new UnitPoint(180, 70));
                _ = Assert.IsType<EditDrawingNodesCommand>(canvas.CurrentCommand);
                IDrawObject pulled = canvas.NewDrawingObject!;
                Assert.True(pulled.GetBoundingRectWOThreshold().Width > 60);
                if (secondFinger)
                {
                    using Finger second = new(surface, finger.Window);
                    second.Press(new UnitPoint(150, 80));
                    second.Release(new UnitPoint(150, 80));
                }

                finger.Release(new UnitPoint(180, 70));
                _ = Assert.IsType<SelectCommand>(canvas.CurrentCommand);
                RectangleF bounds = Assert.Single(canvas.DataModel.SelectedObjects).GetBoundingRectWOThreshold();
                Assert.Equal((secondFinger ? 50 : 80, secondFinger ? 50 : 70), ((int)Math.Round(bounds.Width), (int)Math.Round(bounds.Height)));
                Assert.Equal(3, canvas.DataModel.ActiveDrawingObjects.Count);
            });
        }

        [Fact]
        public Task PullingACornerOfSeveralShapesScalesThemTogetherAsOneUndoStep()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                canvas.SelectAll();
                Assert.Equal(4, SelectionResize.Handles((CadCanvas)canvas, out _).Length);
                finger.Press(new UnitPoint(250, 50));
                finger.Move(new UnitPoint(200, 40));
                finger.Move(new UnitPoint(125, 25));
                finger.Release(new UnitPoint(125, 25));
                Assert.Equal((125, 25), Size());
                Assert.Equal(3, canvas.DataModel.SelectedCount);

                _ = canvas.DataModel.DoUndo(canvas);
                Assert.Equal((250, 50), Size());
                Assert.Equal(3, canvas.DataModel.ActiveDrawingObjects.Count);

                (int, int) Size()
                {
                    RectangleF all = canvas.DataModel.ActiveDrawingObjects.Select(shape => shape.GetBoundingRectWOThreshold())
                        .Aggregate(RectangleF.Union);
                    return ((int)Math.Round(all.Width), (int)Math.Round(all.Height));
                }
            });
        }

        [Fact]
        public Task PressingAndDraggingDrawsTheShapeInOneGo()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = true;
                canvas.SetSnapPointStatus();
                Draw(CommonEnums.EShape.Rectangle, new UnitPoint(0, 60), new UnitPoint(40, 80));
                Assert.Equal(4, canvas.DataModel.ActiveDrawingObjects.Count);
                RectangleF drawn = canvas.DataModel.ActiveDrawingObjects[^1].GetBoundingRectWOThreshold();
                Assert.Equal((40, 20), ((int)Math.Round(drawn.Width), (int)Math.Round(drawn.Height)));

                // The radius is whole even though the finger went off at an angle.
                Draw(CommonEnums.EShape.Circle, new UnitPoint(150, 75), new UnitPoint(163, 88));
                double radius = Assert.IsType<CircleParameter>(canvas.DataModel.ActiveDrawingObjects[^1].ShapeParam).Radius;
                Assert.Equal(Math.Round(radius), radius, 6);

                canvas.CurrentShape = CommonEnums.EShape.Rectangle;
                canvas.SetCommand(new DrawCommand());
                finger.Press(new UnitPoint(0, 60));
                finger.Move(new UnitPoint(40, 80));
                Assert.NotNull(canvas.NewDrawingObject);
                using Finger second = new(surface, finger.Window);
                second.Press(new UnitPoint(150, 80));
                Assert.Null(canvas.NewDrawingObject);
                Assert.Equal(5, canvas.DataModel.ActiveDrawingObjects.Count);

                void Draw(CommonEnums.EShape shape, UnitPoint from, UnitPoint to)
                {
                    canvas.CurrentShape = shape;
                    canvas.SetCommand(new DrawCommand());
                    finger.Press(from);
                    finger.Move(new UnitPoint((from.X + to.X) / 2, to.Y));
                    finger.Move(to);
                    finger.Release(to);
                    Assert.Null(canvas.NewDrawingObject);
                }
            });
        }

        [Fact]
        public Task AnotherCommandEndsItAndActsOnEverythingSelected()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                finger.Hold(Edge(0));
                finger.Tap(Edge(1));
                canvas.SetCommand(new MoveCommand(CommonEnums.ECommandType.Move));
                Assert.False(canvas.IsMultiSelecting);
                Assert.Equal(2, canvas.DataModel.SelectedCount);
                canvas.SetCommand(new SelectCommand());
                Assert.False(canvas.IsMultiSelecting);
            });
        }

        [Fact]
        public Task AShapeTakenOutNoLongerLooksSelected()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                finger.Hold(Edge(0));
                finger.Tap(Edge(1));
                finger.Press(Edge(1));
                finger.Move(Edge(1));
                finger.Release(Edge(1));
                Assert.Equal(1, canvas.DataModel.SelectedCount);
                Assert.Empty(canvas.DataModel.MouseHoverObjects);
            });
        }

        [Fact]
        public Task HoldingAnEmptyPlaceStillOpensTheMenu()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                int opened = 0;
                surface.OpenContextMenu += () => opened++;
                finger.Hold(new UnitPoint(175, 85));
                Assert.Equal(1, opened);
                Assert.False(canvas.IsMultiSelecting);
            });
        }

        [Fact]
        public Task CardOffersSelectAllAndTheWayOut()
        {
            return CadToolTests.Run(() =>
            {
                CanvasTouchTools tools = new();
                Window window = new() { Content = tools, Width = 340, Height = 300 };
                window.Show();
                tools.ShowMultiSelect(selecting: true, available: true, unselected: 3);
                window.UpdateLayout();
                Assert.True(tools.TaskCard.IsVisible);
                Assert.False(string.IsNullOrEmpty(tools.TaskText.Text));
                Assert.True(tools.SelectAllButton.IsVisible);
                Assert.False(tools.SelectionBar.IsVisible);

                tools.ShowSelection(new TouchSelection("3", null, CanCopy: true));
                window.UpdateLayout();
                Assert.True(tools.SelectionBar.IsVisible);
                Assert.True(tools.CancelButton.TranslatePoint(new Point(tools.CancelButton.Bounds.Width, 0), window)!.Value.X <= 340);
                Assert.True(tools.TaskText.Bounds.Width > 0);

                tools.ShowMultiSelect(selecting: false, available: false, unselected: 3);
                Assert.False(tools.MultiButton.IsVisible);
                window.Close();
            });
        }

        private static UnitPoint Edge(int shape)
        {
            return new UnitPoint(shape * 100, 25);
        }

        private static async Task OnCanvas(bool cam, Action<CommonCanvas, DrawingCanvasControl, Finger> test)
        {
            await CadToolTests.Run(() =>
            {
                // CAM keeps its drawing resources between windows, and each test window has a thread of its own, so CAM is not drawn here.
                FieldInfo drawsCam = typeof(DrawingCanvasSurface).GetField("isCamInitialized", BindingFlags.Static | BindingFlags.NonPublic)!;
                object? before = drawsCam.GetValue(null);
                drawsCam.SetValue(null, false);
                CommonCanvas canvas = cam ? new CamCanvas() : new CadCanvas();
                if (canvas is CamCanvas sheet)
                {
                    sheet.Initialize();
                    sheet.Width = 400;
                    sheet.Height = 300;
                }
                else
                {
                    ((CadCanvas)canvas).Initialize();
                }

                for (int i = 0; i < 3; i++)
                {
                    IDrawObject shape = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(i * 100, 0), 50, 50));
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, cam ? new CAMShapeTool([.. Sides(i * 100)]) : shape);
                }

                DrawingCanvasControl surface = cam ? new CamCanvasControl { CurrentCanvas = canvas } : new CadCanvasControl { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                Window window = new() { Content = surface, Width = 412, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                if (cam)
                {
                    surface.CanvasD2D.CanvasRenderTarget.Resize(new PixelSize(412, 600));
                }
                else
                {
                    _ = window.CaptureRenderedFrame();
                }

                surface.FitToWindow(new RectangleF(-30, -30, 310, 110));
                canvas.SetCommand(new SelectCommand());
                Dispatcher.UIThread.RunJobs();
                using Finger finger = new(surface, window);
                test(canvas, surface, finger);
                window.Close();
                drawsCam.SetValue(null, before);
            }).ConfigureAwait(true);
        }

        private static LineTool[] Sides(double x)
        {
            UnitPoint[] corners = [new(x, 0), new(x + 50, 0), new(x + 50, 50), new(x, 50)];
            return [.. corners.Select((start, index) => LineTool.GetLine(new LineParameter(start, corners[(index + 1) % 4])))];
        }

        internal sealed class Finger(DrawingCanvasControl control, Window window) : IDisposable
        {
            private readonly Pointer pointer = new(Pointer.GetNextFreeId(), PointerType.Touch, true);
            private readonly DrawingCanvasSurface surface = control.CanvasD2D;

            internal Window Window => window;

            public void Dispose()
            {
                pointer.Dispose();
            }

            internal void Tap(UnitPoint at)
            {
                Press(at);
                Release(at);
            }

            internal void Hold(UnitPoint at)
            {
                Press(at);
                _ = typeof(DrawingCanvasSurface).GetMethod("TouchLongPressTimer_Tick", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .Invoke(surface, [null, EventArgs.Empty]);
                Release(at);
            }

            internal void Press(UnitPoint at)
            {
                surface.RaiseEvent(new PointerPressedEventArgs(surface, pointer, window, Place(at), 0,
                    new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None));
            }

            internal void Move(UnitPoint at)
            {
                surface.RaiseEvent(new PointerEventArgs(InputElement.PointerMovedEvent, surface, pointer, window, Place(at), 0,
                    new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.Other), KeyModifiers.None));
            }

            internal void Release(UnitPoint at)
            {
                surface.RaiseEvent(new PointerReleasedEventArgs(surface, pointer, window, Place(at), 0,
                    new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left));
                Dispatcher.UIThread.RunJobs();
            }

            private Point Place(UnitPoint at)
            {
                Vector2 screen = surface.GetScreenPointFromCanvasPoint(new Vector2((float)at.XWhole, (float)at.YWhole));
                return surface.TranslatePoint(new Point(screen.X, screen.Y), window)!.Value;
            }
        }
    }
}
