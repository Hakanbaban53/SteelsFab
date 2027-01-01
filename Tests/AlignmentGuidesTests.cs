using System;
using System.Linq;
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
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Lining shapes up with each other while drawing and dragging.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class AlignmentGuidesTests
    {
        [Fact]
        public void ANearEdgeIsMatchedAndShownAsOneLine()
        {
            GuideResult result = AlignmentGuides.Align(new RectangleF(102, 50, 20, 20), [new RectangleF(100, 0, 50, 30)], 5);

            Assert.Equal(-2, result.OffsetX!.Value, 6);
            Assert.Null(result.OffsetY);
            GuideLineSegment line = Assert.Single(result.Lines);
            Assert.Equal(100, line.From.X, 6);
            Assert.Equal(0, line.From.Y, 6);
            Assert.Equal(70, line.To.Y, 6);
        }

        [Theory]
        [InlineData(61, 60, 20)]
        [InlineData(-31, -30, 20)]
        public void TheGapBetweenTwoNeighboursIsRepeated(double x, double expected, double gap)
        {
            GuideResult result = AlignmentGuides.Align(new RectangleF(x, 2, 10, 8),
                [new RectangleF(0, 0, 10, 10), new RectangleF(30, 0, 10, 10)], 1.5);

            Assert.Equal(expected - x, result.OffsetX!.Value, 6);
            Assert.Equal([gap, gap], result.Lines.Where(line => line.Distance.HasValue).Select(line => line.Distance!.Value));
        }

        [Fact]
        public void ABoxIsCentredBetweenItsNeighbours()
        {
            GuideResult result = AlignmentGuides.Align(new RectangleF(46, 2, 10, 4),
                [new RectangleF(0, 0, 10, 10), new RectangleF(92, 0, 10, 10)], 1.5);

            Assert.Equal(-0, result.OffsetX ?? 0, 6);
            Assert.Equal([36.0, 36.0], result.Lines.Where(line => line.Distance.HasValue).Select(line => line.Distance!.Value));
        }

        [Theory]
        [InlineData(62.5, -2.5, 20)]
        [InlineData(64, 1, 25)]
        public void SpacingKeepsTheFirstTieButUsesACloserLaterPair(double x, double offset, double gap)
        {
            GuideResult result = AlignmentGuides.Align(new RectangleF(x, 22.5, 10, 44),
                [new RectangleF(0, 0, 10, 100), new RectangleF(30, 0, 10, 100),
                    new RectangleF(100, 0, 10, 100), new RectangleF(140, 0, 10, 100)], 5);

            Assert.Equal(offset, result.OffsetX!.Value, 6);
            Assert.Null(result.OffsetY);
            Assert.Equal([gap, gap], result.Lines.Select(line => line.Distance!.Value));
        }

        [Fact]
        public void UnmatchedSpacingDoesNotAllocateNeighboursForEveryCandidate()
        {
            RectangleF[] others = [.. Enumerable.Range(0, 1_000).Select(i => new RectangleF(i * 30, 0, 10, 10))];
            RectangleF moving = new(1_000_003, 2.25, 4, 4.4);
            // Warm up the same path before measuring managed allocations, not wall-clock time.
            for (int i = 0; i < 5; i++)
            {
                _ = AlignmentGuides.Align(moving, others, .1);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            GuideResult result = AlignmentGuides.Align(moving, others, .1);
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.Null(result.OffsetX);
            Assert.Null(result.OffsetY);
            Assert.Empty(result.Lines);
            Assert.True(allocated < 450_000, $"Alignment allocated {allocated:N0} bytes for 1,000 boxes.");
        }

        [Fact]
        public void DistancesAreMeasuredOnTheAxisThatSeparatesTheBoxes()
        {
            GuideLineSegment line = Assert.Single(AlignmentGuides.Distances(new RectangleF(30, 5, 10, 10), new RectangleF(0, 0, 10, 10)));

            Assert.Equal(20, line.Distance!.Value, 6);
            Assert.Equal(7.5, line.From.Y, 6);
        }

        [Fact]
        public Task ADrawnPointIsLevelledWithAnotherShape()
        {
            return OnCanvas(canvas =>
            {
                canvas.SetDrawingInputControl = (_, _, _) => { };
                canvas.GetDrawingInputControl = () => null!;
                canvas.SetDrawingShape(CommonEnums.EShape.Line);
                DrawCommand command = new(null);
                canvas.SetCommand(command);
                command.Execute();

                // 3 units beside the other line's X, far from it in Y.
                canvas.OnMouseMove(new PointF(197, -203));

                Assert.Equal(200, canvas.MousePoint.X, 6);
                Assert.Equal(205, canvas.MousePoint.Y, 6);
                _ = Assert.Single(canvas.Guides);
            });
        }

        [Fact]
        public Task ADraggedShapeStopsLevelWithAnotherShape()
        {
            return OnCanvas(canvas =>
            {
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                canvas.SetCommand(new SelectCommand());

                canvas.OnMouseLeftButtonDown(new PointF(50, 0));
                canvas.OnMouseMove(new PointF(147, -20));
                canvas.OnMouseMove(new PointF(147, -20));
                Assert.NotEmpty(canvas.Guides);
                canvas.OnMouseLeftButtonUp(new PointF(147, -20));

                // The grid alone would leave the end at 195.
                Assert.Equal(200, line.LineParam.EndPoint.X, 6);
                Assert.Equal(20, line.LineParam.EndPoint.Y, 6);
                Assert.Empty(canvas.Guides);
            });
        }

        [Fact]
        public Task ADraggedShapeIsNotCaughtByItsOwnPoints()
        {
            return OnCanvas(canvas =>
            {
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(3, 0), new UnitPoint(103, 0)));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                canvas.SetCommand(new SelectCommand());

                canvas.OnMouseLeftButtonDown(new PointF(30, 0));
                canvas.OnMouseMove(new PointF(150, -40));
                // Back over the line itself, two units from where its end still is at 103.
                canvas.OnMouseMove(new PointF(101, 0));
                canvas.OnMouseLeftButtonUp(new PointF(101, 0));

                Assert.Equal(73, line.LineParam.StartPoint.X, 6);
            });
        }

        [Fact]
        public Task AnEndThatIsOnlyCloseByIsCaught()
        {
            return OnCanvas(canvas =>
            {
                canvas.SetDrawingInputControl = (_, _, _) => { };
                canvas.GetDrawingInputControl = () => null!;
                canvas.SetDrawingShape(CommonEnums.EShape.Line);
                DrawCommand command = new(null);
                canvas.SetCommand(command);
                command.Execute();

                // Past the end of the line: not on it, but within reach of its end.
                canvas.OnMouseMove(new PointF(200, -106));

                Assert.Equal(200, canvas.MousePoint.X, 6);
                Assert.Equal(100, canvas.MousePoint.Y, 6);
            });
        }

        [Theory]
        [InlineData(300, 50, 300, 0)]
        [InlineData(-300, -50, -300, 0)]
        [InlineData(50, 300, 0, 300)]
        public void AStraightLineKeepsTheDistanceAlongItsAxis(double x, double y, double straightX, double straightY)
        {
            UnitPoint point = CanvasCommandHelper.GetAngleSnapPoints(new UnitPoint(0, 0), new UnitPoint(x, y));

            Assert.Equal(straightX, point.X, 6);
            Assert.Equal(straightY, point.Y, 6);
        }

        [Fact]
        public Task ShiftDrawsStraightOnlyWhileItIsHeld()
        {
            return OnCanvas(canvas =>
            {
                _ = canvas.HandleDrawingKeyDown(Key.LeftShift, KeyModifiers.None);
                _ = canvas.HandleDrawingKeyDown(Key.LeftShift, KeyModifiers.None);
                Assert.True(canvas.CanDrawStraight);

                canvas.HandleDrawingKeyUp(Key.LeftShift);

                Assert.False(canvas.CanDrawStraight);
                Assert.False(canvas.CanRotateWithInterval);
            });
        }

        /// <summary>A shown CAD canvas holding one upright line at X 200.</summary>
        private static async Task OnCanvas(System.Action<CadCanvas> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = true;
                canvas.ConfigurationSettings.SnapPointSettings.VertexSnapPointEnable = true;
                canvas.SetSnapPointStatus();
                Window window = new() { Content = surface, Width = 800, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer,
                    LineTool.GetLine(new LineParameter(new UnitPoint(200, 50), new UnitPoint(200, 100))));
                test(canvas);
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
