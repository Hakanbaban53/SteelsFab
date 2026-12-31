using System;
using System.Collections.Generic;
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
using SteelsFab.CadCam.Shared.ShapeHelpers;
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

        /// <summary>A finger rolls while it taps, further in pixels on a dense phone screen; that must not move the shape.</summary>
        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        public Task ATapThatRollsALittleSelectsWithoutMoving(double density)
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                double unit = density / surface.CanvasD2D.ViewScale;
                finger.Press(Edge(0));
                finger.Move(new UnitPoint(0, 25 + (8 * unit)));
                finger.Release(new UnitPoint(0, 25 + (8 * unit)));
                AssertBounds(Assert.Single(canvas.DataModel.SelectedObjects), 0, 0, 50, 50);
            }, density);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        public Task WhatAFingerTakesHoldOfFromBesideDoesNotJumpToIt(double density)
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = false;
                canvas.SetSnapPointStatus();
                canvas.SetDrawingInputControl = (_, _, _) => { };
                canvas.GetDrawingInputControl = () => null!;
                double beside = 12 * density / surface.CanvasD2D.ViewScale;
                Drag(new UnitPoint(100 - beside, 25), 0, -30);
                AssertBounds(Assert.Single(canvas.DataModel.SelectedObjects), 100, -30, 50, 50);

                Drag(new UnitPoint(150 + beside, 20), 30, 10);
                AssertBounds(Assert.Single(canvas.DataModel.SelectedObjects), 100, -30, 80, 60);

                void Drag(UnitPoint from, double x, double y)
                {
                    finger.Press(from);
                    finger.Move(new UnitPoint(from.X + (x / 2), from.Y + (y / 2)));
                    finger.Move(new UnitPoint(from.X + x, from.Y + y));
                    finger.Release(new UnitPoint(from.X + x, from.Y + y));
                }
            }, density);
        }

        /// <summary>One finger of a zoom is often lifted and put back; the shapes under them are not to be dragged then.</summary>
        [Fact]
        public Task AFingerPutBackDuringAZoomKeepsZooming()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                using Finger second = new(surface, finger.Window);
                finger.Press(Edge(1));
                second.Press(Edge(2));
                second.Release(Edge(2));
                finger.Move(new UnitPoint(100, 60));
                Assert.Empty(canvas.DataModel.MouseHoverObjects);
                second.Press(Edge(2));
                float scale = surface.CanvasD2D.ViewScale;
                second.Move(new UnitPoint(240, 40));
                Assert.NotEqual(scale, surface.CanvasD2D.ViewScale);
                second.Release(new UnitPoint(240, 40));
                finger.Release(new UnitPoint(100, 60));
                AssertBounds(canvas.DataModel.ActiveDrawingObjects[1], 100, 0, 50, 50);
                AssertBounds(canvas.DataModel.ActiveDrawingObjects[2], 200, 0, 50, 50);
                Assert.Equal(0, canvas.DataModel.SelectedCount);

                finger.Tap(Edge(1));
                Assert.Equal(1, canvas.DataModel.SelectedCount);
            });
        }

        [Theory]
        [InlineData(1, false)]
        [InlineData(3, false)]
        [InlineData(3, true)]
        public Task PullingTheHandleAboveTheSelectionTurnsItAsOneUndoStep(double density, bool secondFinger)
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                CadCanvas cad = (CadCanvas)canvas;
                canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = true;
                canvas.SetSnapPointStatus();
                canvas.DataModel.DeleteObjects(canvas.DataModel.ActiveLayer, [.. canvas.DataModel.ActiveDrawingObjects]);
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(100, 0), 60, 20)));
                finger.Tap(new UnitPoint(100, 10));
                (UnitPoint at, _, UnitPoint pivot) = SelectionRotate.Handle(cad)!.Value;
                Assert.Equal((130, 10), (pivot.X, pivot.Y));
                double arm = at.Y - pivot.Y;

                finger.Press(at);
                finger.Move(new UnitPoint(130 - (arm * 0.7), 10 + (arm * 0.7)));
                Assert.Equal(45, Assert.IsType<SelectCommand>(canvas.CurrentCommand).TurnedBy);
                // A little off, so that it is held at the right angle.
                UnitPoint end = new(130 - arm, 10 + (arm * 0.02));
                finger.Move(end);
                if (secondFinger)
                {
                    using Finger second = new(surface, finger.Window);
                    second.Press(new UnitPoint(150, 80));
                    second.Release(new UnitPoint(150, 80));
                    finger.Release(end);
                    AssertBounds(Assert.Single(canvas.DataModel.SelectedObjects), 100, 0, 60, 20);
                    return;
                }

                finger.Release(end);
                AssertBounds(Assert.Single(canvas.DataModel.SelectedObjects), 120, -20, 20, 60);
                _ = Assert.Single(canvas.DataModel.ActiveDrawingObjects);
                _ = canvas.DataModel.DoUndo(canvas);
                AssertBounds(Assert.Single(canvas.DataModel.ActiveDrawingObjects), 100, 0, 60, 20);
                _ = canvas.DataModel.DoRedo(canvas);
                AssertBounds(Assert.Single(canvas.DataModel.ActiveDrawingObjects), 120, -20, 20, 60);
            }, density);
        }

        /// <summary>The frame and its handle belong to the shape: they lean with it and stay on the side they were on.</summary>
        [Theory]
        [InlineData(20, 1)]
        [InlineData(20, 3)]
        [InlineData(60, 3)]
        [InlineData(-135, 3)]
        public Task TheHandleStaysOnTheShapeAfterATurn(double angle, double density)
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                CadCanvas cad = (CadCanvas)canvas;
                canvas.DataModel.DeleteObjects(canvas.DataModel.ActiveLayer, [.. canvas.DataModel.ActiveDrawingObjects]);
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(100, 20), 60, 20)));
                finger.Tap(new UnitPoint(100, 30));
                (UnitPoint at, _, UnitPoint pivot) = SelectionRotate.Handle(cad)!.Value;
                UnitPoint end = PointHelper.GetRotatedPoint(at, pivot, angle);
                finger.Press(at);
                finger.Move(PointHelper.GetRotatedPoint(at, pivot, angle / 2));
                finger.Move(end);
                SelectionRotate turning = Assert.IsType<SelectCommand>(canvas.CurrentCommand).Turning!;
                Assert.Equal(angle, turning.Angle, 6);
                AssertOnTop(turning.Current);
                finger.Release(end);
                AssertOnTop(SelectionRotate.Handle(cad)!.Value);
                IDrawObject shape = Assert.Single(canvas.DataModel.SelectedObjects);
                Assert.Equal("60 × 20", CadCanvasControl.SelectionSizeText([shape], shape.GetBoundingRectWOThreshold(), cad.FrameOf([shape]), System.Globalization.CultureInfo.InvariantCulture));

                _ = canvas.DataModel.DoUndo(canvas);
                (UnitPoint back, _, _) = SelectionRotate.Handle(cad)!.Value;
                Assert.Equal((at.X, at.Y), (back.X, back.Y));

                void AssertOnTop((UnitPoint At, UnitPoint Edge, UnitPoint Pivot) handle)
                {
                    UnitPoint edge = PointHelper.GetRotatedPoint(new UnitPoint(130, 40), pivot, angle);
                    Assert.Equal(edge.X, handle.Edge.X, 0.01);
                    Assert.Equal(edge.Y, handle.Edge.Y, 0.01);
                    double way = Math.Atan2(handle.At.Y - edge.Y, handle.At.X - edge.X) * 180 / Math.PI;
                    Assert.Equal(0, Math.IEEERemainder(way - 90 - angle, 360), 0.01);
                }
            }, density);
        }

        /// <summary>Whatever is turned, and whatever happens to it next, the handle must not jump to another side.</summary>
        [Theory]
        [InlineData("square", 45)]
        [InlineData("square", 60)]
        [InlineData("hexagon", 20)]
        [InlineData("beside", 30)]
        [InlineData("beside", 60)]
        [InlineData("plate", 60)]
        public Task TheHandleKeepsItsSideWhateverFollowsATurn(string kind, double angle)
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                CadCanvas cad = (CadCanvas)canvas;
                canvas.DataModel.DeleteObjects(canvas.DataModel.ActiveLayer, [.. canvas.DataModel.ActiveDrawingObjects]);
                IDrawObject[] shapes = kind switch
                {
                    "square" => [RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(100, 10), 30, 30))],
                    "hexagon" => [Hexagon(new UnitPoint(120, 25), 20)],
                    "beside" => [RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(90, 15), 20, 20)),
                        RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(130, 15), 20, 20))],
                    _ => [RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(100, 10), 50, 30)),
                        CircleTool.GetCircle(new CircleParameter(new UnitPoint(125, 25), 5))]
                };
                foreach (IDrawObject shape in shapes)
                {
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, shape);
                }

                finger.Tap(new UnitPoint(20, 80));
                canvas.SelectAll();
                AssertStands(0);
                (UnitPoint at, _, UnitPoint pivot) = SelectionRotate.Handle(cad)!.Value;
                UnitPoint end = PointHelper.GetRotatedPoint(at, pivot, angle);
                finger.Press(at);
                finger.Move(PointHelper.GetRotatedPoint(at, pivot, angle / 2));
                finger.Move(end);
                finger.Release(end);
                AssertStands(angle);

                List<IDrawObject> turned = [.. canvas.DataModel.SelectedObjects];
                canvas.DataModel.RemoveSelectedObjects();
                turned.ForEach(canvas.DataModel.AddObjectToSelectedList);
                AssertStands(angle);

                cad.ReplaceShapes(turned, ScaleCommand.ScaleShapes(turned, pivot, 0.9, 0.9));
                AssertStands(angle);
                _ = canvas.DataModel.DoUndo(canvas);
                Reselect();
                AssertStands(angle);

                _ = canvas.DataModel.DoUndo(canvas);
                Reselect();
                AssertStands(0);
                _ = canvas.DataModel.DoRedo(canvas);
                Reselect();
                AssertStands(angle);

                cad.DuplicateSelection();
                Assert.Equal(2 * shapes.Length, canvas.DataModel.ActiveDrawingObjects.Count);
                AssertStands(angle);

                RotateCadCommand.Rotate(canvas, [.. canvas.DataModel.SelectedObjects], 15, pivot);
                AssertStands(angle + 15);

                void Reselect()
                {
                    canvas.SelectAll();
                }

                void AssertStands(double expected)
                {
                    (UnitPoint handle, UnitPoint edge, UnitPoint middle) = SelectionRotate.Handle(cad)!.Value;
                    double way = Math.Atan2(edge.Y - middle.Y, edge.X - middle.X) * 180 / Math.PI;
                    Assert.Equal(0, Math.IEEERemainder(way - 90 - expected, 360), 0.01);
                    Assert.Equal(0, Math.IEEERemainder((Math.Atan2(handle.Y - edge.Y, handle.X - edge.X) * 180 / Math.PI) - 90 - expected, 360), 0.01);
                }
            });

            static IDrawObject Hexagon(UnitPoint center, double radius)
            {
                UnitPoint[] corners = [.. Enumerable.Range(0, 7).Select(i => PointHelper.GetRotatedPoint(new UnitPoint(center.X + radius, center.Y), center, 60 * i))];
                return ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter([.. corners]));
            }
        }

        [Fact]
        public Task ALeaningPlateWithAHoleIsResizedAlongItsOwnEdges()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                CadCanvas cad = (CadCanvas)canvas;
                canvas.DataModel.DeleteObjects(canvas.DataModel.ActiveLayer, [.. canvas.DataModel.ActiveDrawingObjects]);
                IDrawObject plate = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(100, 0), 80, 40));
                plate.RotateShape(30, new UnitPoint(140, 20));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, plate);
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, CircleTool.GetCircle(new CircleParameter(new UnitPoint(140, 20), 10)));
                canvas.SelectAll();
                UnitPoint[] corners = SelectionResize.Handles(cad, out SelectionFrame frame);
                Assert.Equal((30, 80, 40), (Math.Round(frame.Angle, 3), Math.Round(frame.Width, 3), Math.Round(frame.Height, 3)));

                Assert.Equal("80 × 40", CadCanvasControl.SelectionSizeText([.. canvas.DataModel.SelectedObjects],
                    RectangleHelper.GetExactBounds([.. canvas.DataModel.SelectedObjects]), frame, System.Globalization.CultureInfo.InvariantCulture));

                UnitPoint to = new(corners[2].X + (corners[2].X - corners[0].X), corners[2].Y + (corners[2].Y - corners[0].Y));
                finger.Press(corners[2]);
                finger.Move(new UnitPoint((corners[2].X + to.X) / 2, (corners[2].Y + to.Y) / 2));
                finger.Move(to);
                finger.Release(to);
                UnitPoint[] after = SelectionResize.Handles(cad, out frame);
                Assert.Equal(30, frame.Angle, 0.01);
                Assert.Equal(2, frame.Width / frame.Height, 0.01);
                Assert.Equal(160, frame.Width, 2.0);
                Assert.Equal(corners[0].X, after[0].X, 0.01);
                Assert.Equal(corners[0].Y, after[0].Y, 0.01);
                Assert.Equal(frame.Width / 8, Assert.Single(canvas.DataModel.ActiveDrawingObjects.OfType<CircleTool>()).CircleParam.Radius, 0.05);
            });
        }

        [Fact]
        public void ShapesBesideEachOtherAndCurvesKeepAnUprightFrame()
        {
            IDrawObject leaning = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), 80, 40));
            leaning.RotateShape(30, new UnitPoint(40, 20));
            IDrawObject beside = CircleTool.GetCircle(new CircleParameter(new UnitPoint(200, 20), 10));
            Assert.Equal(30, SelectionFrame.Of([leaning], _ => null).Angle, 0.001);
            Assert.Equal(0, SelectionFrame.Of([leaning, beside], _ => null).Angle);
            Assert.Equal(0, SelectionFrame.Of([beside], _ => null).Angle);
        }

        [Fact]
        public Task ASingleHoleHasNoHandleToTurnItButAPlateWithHolesDoes()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, CircleTool.GetCircle(new CircleParameter(new UnitPoint(25, 25), 10)));
                finger.Tap(new UnitPoint(25, 35));
                Assert.Null(SelectionRotate.Handle((CadCanvas)canvas));
                canvas.SelectAll();
                Assert.True(SelectionRotate.Handle((CadCanvas)canvas).HasValue);
            });
        }

        /// <summary>What undo takes away must also leave the screen, also when it was selected or under the finger.</summary>
        [Theory]
        [InlineData("line")]
        [InlineData("rectangle")]
        [InlineData("circle")]
        [InlineData("duplicate")]
        [InlineData("move")]
        [InlineData("turn")]
        [InlineData("delete")]
        public Task UndoLeavesNoTraceOnTheScreen(string action)
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                CadCanvas cad = (CadCanvas)canvas;
                foreach (IDrawObject shape in canvas.DataModel.ActiveDrawingObjects)
                {
                    shape.IsSelected = false;
                    shape.OnDeSelect();
                }

                bool draws = action is "line" or "rectangle" or "circle";
                if (draws)
                {
                    canvas.CurrentShape = action == "line" ? CommonEnums.EShape.Line : action == "circle" ? CommonEnums.EShape.Circle : CommonEnums.EShape.Rectangle;
                    canvas.SetCommand(new DrawCommand());
                }

                byte[] before = Screen();
                if (draws)
                {
                    Drag(new UnitPoint(0, 60), new UnitPoint(40, 80));
                }
                else
                {
                    finger.Tap(Edge(1));
                    switch (action)
                    {
                        case "duplicate":
                            cad.DuplicateSelection();
                            break;
                        case "move":
                            Drag(Edge(1), new UnitPoint(100, 55));
                            break;
                        case "turn":
                            UnitPoint at = SelectionRotate.Handle(cad)!.Value.At;
                            Drag(at, new UnitPoint(at.X + 40, at.Y));
                            break;
                        default:
                            canvas.DataModel.DeleteSelectedObject(canvas.DataModel.ActiveLayer);
                            break;
                    }
                }

                Assert.NotEqual(before, Screen());
                if (canvas.CurrentCommand is DrawCommand draw)
                {
                    draw.Undo();
                }
                else
                {
                    _ = canvas.DataModel.DoUndo(canvas);
                }

                Assert.All(canvas.DataModel.SelectedObjects, shape => Assert.Contains(shape, canvas.DataModel.ActiveDrawingObjects));
                Assert.Empty(canvas.DataModel.MouseHoverObjects);
                canvas.DataModel.RemoveSelectedObjects();
                Assert.Equal(before, Screen());

                void Drag(UnitPoint from, UnitPoint to)
                {
                    finger.Press(from);
                    finger.Move(new UnitPoint((from.X + to.X) / 2, (from.Y + to.Y) / 2));
                    finger.Move(to);
                    finger.Release(to);
                }

                byte[] Screen()
                {
                    canvas.DoInvalidate();
                    surface.CanvasD2D.InvalidateVisual();
                    for (int i = 0; i < 3; i++)
                    {
                        Dispatcher.UIThread.RunJobs();
                        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                    }

                    using Avalonia.Media.Imaging.WriteableBitmap frame = finger.Window.CaptureRenderedFrame()!;
                    using Avalonia.Platform.ILockedFramebuffer pixels = frame.Lock();
                    byte[] bytes = new byte[pixels.RowBytes * pixels.Size.Height];
                    System.Runtime.InteropServices.Marshal.Copy(pixels.Address, bytes, 0, bytes.Length);
                    return bytes;
                }
            });
        }

        [Fact]
        public Task LinesDraggedApartStayApartAndTappedOnesGoOnFromEachOther()
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                canvas.CurrentShape = CommonEnums.EShape.Line;
                canvas.SetCommand(new DrawCommand());
                for (int i = 0; i < 2; i++)
                {
                    finger.Press(new UnitPoint(100 * i, 60));
                    finger.Move(new UnitPoint((100 * i) + 20, 70));
                    finger.Move(new UnitPoint((100 * i) + 40, 80));
                    finger.Release(new UnitPoint((100 * i) + 40, 80));
                    Assert.Null(canvas.NewDrawingObject);
                }

                Assert.Equal(5, canvas.DataModel.ActiveDrawingObjects.Count);
                AssertBounds(canvas.DataModel.ActiveDrawingObjects[4], 100, 60, 40, 20);

                finger.Tap(new UnitPoint(0, 60));
                finger.Tap(new UnitPoint(60, 60));
                finger.Tap(new UnitPoint(60, 80));
                Assert.Equal(7, canvas.DataModel.ActiveDrawingObjects.Count);
                Assert.IsType<DrawCommand>(canvas.CurrentCommand).Undo();
                Assert.Equal(6, canvas.DataModel.ActiveDrawingObjects.Count);
                // The next line starts where the removed one did, and until then nothing of it shows.
                LineParameter next = Assert.IsType<LineParameter>(canvas.NewDrawingObject!.ShapeParam);
                Assert.Equal(0, next.Length, 6);
                Assert.Equal((60, 60), (Math.Round(next.StartPoint.X), Math.Round(next.StartPoint.Y)));
            });
        }

        [Theory]
        [InlineData("Line")]
        [InlineData("Rectangle")]
        [InlineData("Circle")]
        public Task UndoWhileAShapeIsHalfDrawnDropsOnlyThatShape(string shape)
        {
            return OnCanvas(cam: false, (canvas, surface, finger) =>
            {
                canvas.CurrentShape = Enum.Parse<CommonEnums.EShape>(shape);
                canvas.SetCommand(new DrawCommand());
                finger.Press(new UnitPoint(0, 60));
                finger.Move(new UnitPoint(20, 70));
                finger.Move(new UnitPoint(40, 80));
                finger.Release(new UnitPoint(40, 80));
                int finished = canvas.DataModel.ActiveDrawingObjects.Count;

                finger.Tap(new UnitPoint(100, 60));
                Assert.NotNull(canvas.NewDrawingObject);
                Assert.IsType<DrawCommand>(canvas.CurrentCommand).Undo();
                Assert.Null(canvas.NewDrawingObject);
                Assert.Equal(finished, canvas.DataModel.ActiveDrawingObjects.Count);

                finger.Tap(new UnitPoint(100, 60));
                finger.Tap(new UnitPoint(120, 80));
                Assert.Equal(finished + 1, canvas.DataModel.ActiveDrawingObjects.Count);
                Assert.IsType<DrawCommand>(canvas.CurrentCommand).Undo();
                Assert.Equal(finished, canvas.DataModel.ActiveDrawingObjects.Count);
            });
        }

        private static void AssertBounds(IDrawObject shape, double x, double y, double width, double height)
        {
            RectangleF bounds = shape.GetBoundingRectWOThreshold();
            Assert.Equal(x, bounds.X, 0.1);
            Assert.Equal(y, bounds.Y, 0.1);
            Assert.Equal(width, bounds.Width, 0.1);
            Assert.Equal(height, bounds.Height, 0.1);
        }

        private static UnitPoint Edge(int shape)
        {
            return new UnitPoint(shape * 100, 25);
        }

        private static async Task OnCanvas(bool cam, Action<CommonCanvas, DrawingCanvasControl, Finger> test, double density = 1)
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
                window.SetRenderScaling(density);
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
                return surface.TranslatePoint(new Point(screen.X, screen.Y) / window.RenderScaling, window)!.Value;
            }
        }
    }
}
