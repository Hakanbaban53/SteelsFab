using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Command;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class TrackingSnapTests
    {
        [Fact]
        public async Task TemporaryTrackingProjectsTheCurrentCursorPoint()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.CurrentCommand = new DrawCommand { CurrentCanvas = canvas };

                TrackLineTool track = TrackLineTool.GetTrackLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                LineTool source = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
                canvas.TemporaryTrackPointData =
                [
                    new TemporaryTrackPointData
                    {
                        TrackObject = track,
                        PointOnTrackObject = new UnitPoint(90, 0),
                        TemporaryTrackPoints =
                        [
                            new TemporaryTrackingSnapPoint(source, new UnitPoint(10, 0))
                        ]
                    }
                ];

                SnapPointSettings settings = new(true) { IntersectSnapPointEnable = true };
                List<ISnapPoint> points = track.GetSnapPoints(CommonEnums.SnapPointMode.Calculative, canvas, settings, new UnitPoint(35, 0.5), null);

                ISnapPoint point = Assert.Single(points);
                Assert.Equal(35, point.SnapPoint.XWhole);
                Assert.Equal(0, point.SnapPoint.YWhole);

                List<ISnapPoint> distantPoints = track.GetSnapPoints(CommonEnums.SnapPointMode.Calculative, canvas, settings, new UnitPoint(35, 20), null);
                Assert.Equal(10, Assert.Single(distantPoints).SnapPoint.XWhole);
                Assert.Equal(0, Assert.Single(distantPoints).SnapPoint.YWhole);
                return true;
            }, CancellationToken.None);
        }

        [Fact]
        public async Task MousePointUsesTheCurrentPointerWhenMouseUpSkipsMove()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                TestCadCanvas canvas = new();
                canvas.Initialize();
                canvas.CurrentCommand = new DrawCommand { CurrentCanvas = canvas };
                canvas.SnapPoint = new GridSnapPoint(new UnitPoint(900, 900));

                UnitPoint point = canvas.ResolveMousePoint(new PointF(30, -40));

                Assert.Equal(30, point.XWhole);
                Assert.Equal(40, point.YWhole);
                return true;
            }, CancellationToken.None);
        }

        [Fact]
        public async Task MouseUpDoesNotReacquireStaleTemporaryTrackPoint()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.SetDrawingShape(CommonEnums.eShape.Line);
                DrawCommand command = new() { CurrentCanvas = canvas };
                canvas.SetCommand(command);
                command.Execute();

                command.Execute(new UnitPoint(0, 0), CommandEnums.CommandSenderType.MouseDown);
                TrackLineTool track = TrackLineTool.GetTrackLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                track.SetMouseHover(true);
                canvas.TemporaryTrackPointData =
                [
                    new TemporaryTrackPointData
                    {
                        TrackObject = track,
                        PointOnTrackObject = new UnitPoint(200, 0),
                        TemporaryTrackPoints = []
                    }
                ];

                UnitPoint pointer = new(60, 10);
                command.Execute(pointer, CommandEnums.CommandSenderType.MouseMove);
                command.Execute(pointer, CommandEnums.CommandSenderType.MouseUp);

                LineTool preview = Assert.IsType<LineTool>(canvas.NewDrawingObject);
                Assert.Equal(pointer.X, preview.LineParam.EndPoint.X, 6);
                Assert.Equal(pointer.Y, preview.LineParam.EndPoint.Y, 6);
                return true;
            }, CancellationToken.None);
        }

        [Fact]
        public async Task MissingSuggestedSnapPointDoesNotBreakMousePointResolution()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                MissingSuggestedSnapCanvas canvas = new();
                canvas.Initialize();
                canvas.CurrentCommand = new DrawCommand { CurrentCanvas = canvas };
                canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = true;
                canvas.ConfigurationSettings.SnapPointSettings.VertexSnapPointEnable = true;
                canvas.SetSnapPointStatus();

                UnitPoint point = canvas.ResolveMousePoint(new PointF(12, -8));

                Assert.Equal(12, point.XWhole);
                Assert.Equal(8, point.YWhole);
                return true;
            }, CancellationToken.None);
        }

        private class TestCadCanvas : CadCanvas
        {
            public UnitPoint ResolveMousePoint(PointF point)
            {
                return GetMousePoint(point);
            }
        }
        private sealed class MissingSuggestedSnapCanvas : TestCadCanvas
        {
            public override SnapPointData GetSnapPoint(UnitPoint mousePoint)
            {
                return new();
            }
        }
    }
}
