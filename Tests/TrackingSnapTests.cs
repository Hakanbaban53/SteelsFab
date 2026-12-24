using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsCAM.CadCam.Shared.Core;
using Xunit;
using SteelsCAM.CadCam.CAD.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.Tests
{
    /// <summary>Tracking snap tests.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class TrackingSnapTests
    {
        /// <summary>Verifies intersection snaps on stored line variants and skips missing candidates.</summary>
        [Fact]
        public async Task IntersectionSnapSupportsLegacyLines()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                LineTool horizontal = LineTool.GetLine(new LineParameter(new UnitPoint(0, 5), new UnitPoint(20, 5)));
                LineToolExtended vertical = LineToolExtended.GetLine(new LineExtendedParameter(new UnitPoint(10, 0), new UnitPoint(10, 20)));
                UnitPoint crossing = new(10, 5);

                Assert.Equal(crossing, SnapPointHelper.FindIntersectionSnap(canvas, horizontal, [null, vertical], crossing));
                Assert.Equal(crossing, SnapPointHelper.FindIntersectionSnap(canvas, vertical, [horizontal], crossing));
                Assert.Equal(UnitPoint.Empty, SnapPointHelper.FindIntersectionSnap(canvas, horizontal, [null], crossing));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Verifies that temporary tracking cleanup preserves the extension guide and its snap.</summary>
        [Fact]
        public async Task ClearingTemporaryTrackingPreservesExtensionTracking()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                TrackLineTool temporary = TrackLineTool.GetTrackLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(20, 0)));
                TrackLineTool extension = TrackLineTool.GetExtensionTrackLine(new LineParameter(new UnitPoint(0, 10), new UnitPoint(20, 10)));
                TemporaryTrackingSnapPoint extensionSnap = new(null, new UnitPoint(5, 10), CommonEnums.SnapPointType.ExtensionSnapPoint);
                canvas.TemporaryTrackPointData.Add(new TemporaryTrackPointData
                {
                    TrackObject = temporary,
                    TemporaryTrackPoints = { new TemporaryTrackingSnapPoint(null, new UnitPoint(5, 0)) }
                });
                canvas.TemporaryTrackPointData.Add(new TemporaryTrackPointData
                {
                    TrackObject = extension,
                    TemporaryTrackPoints = { extensionSnap }
                });
                canvas.DataModel.AddObject(canvas.DataModel.SnapPointLayer, temporary);
                canvas.DataModel.AddObject(canvas.DataModel.SnapPointLayer, extension);

                TemporaryTrackSnapPointHelper.ClearTemporaryTrackingPointsAndObjects(canvas);

                TemporaryTrackPointData track = Assert.Single(canvas.TemporaryTrackPointData);
                Assert.Same(extension, track.TrackObject);
                Assert.Same(extensionSnap, Assert.Single(track.TemporaryTrackPoints));
                Assert.Same(extension, Assert.Single(canvas.DataModel.SnapPointLayer.Objects));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Temporary tracking projects the current cursor point.</summary>
        [Fact]
        public async Task TemporaryTrackingProjectsTheCurrentCursorPoint()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.CurrentCommand = new DrawCommand { CurrentCanvas = canvas };

                TrackLineTool track = TrackLineTool.GetTrackLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                LineTool source = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
                canvas.TemporaryTrackPointData.Add(new TemporaryTrackPointData
                {
                    TrackObject = track,
                    PointOnTrackObject = new UnitPoint(90, 0),
                    TemporaryTrackPoints =
                    {
                        new TemporaryTrackingSnapPoint(source, new UnitPoint(10, 0))
                    }
                });

                SnapPointSettings settings = new(true) { IntersectSnapPointEnable = true };
                List<ISnapPoint> points = track.GetSnapPoints(CommonEnums.SnapPointMode.Calculative, canvas, settings, new UnitPoint(35, 0.5), null);

                ISnapPoint point = Assert.Single(points);
                Assert.Equal(35, point.SnapPoint.XWhole);
                Assert.Equal(0, point.SnapPoint.YWhole);

                List<ISnapPoint> distantPoints = track.GetSnapPoints(CommonEnums.SnapPointMode.Calculative, canvas, settings, new UnitPoint(35, 20), null);
                Assert.Equal(10, Assert.Single(distantPoints).SnapPoint.XWhole);
                Assert.Equal(0, Assert.Single(distantPoints).SnapPoint.YWhole);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Mouse point uses the current pointer when mouse up skips move.</summary>
        [Fact]
        public async Task MousePointUsesTheCurrentPointerWhenMouseUpSkipsMove()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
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
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Mouse up does not reacquire stale temporary track point.</summary>
        [Fact]
        public async Task MouseUpDoesNotReacquireStaleTemporaryTrackPoint()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.SetDrawingShape(CommonEnums.EShape.Line);
                DrawCommand command = new() { CurrentCanvas = canvas };
                canvas.SetCommand(command);
                command.Execute();

                command.Execute(new UnitPoint(0, 0), CommandEnums.CommandSenderType.MouseDown);
                TrackLineTool track = TrackLineTool.GetTrackLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                track.SetMouseHover(true);
                canvas.TemporaryTrackPointData.Add(new TemporaryTrackPointData
                {
                    TrackObject = track,
                    PointOnTrackObject = new UnitPoint(200, 0)
                });

                UnitPoint pointer = new(60, 10);
                command.Execute(pointer, CommandEnums.CommandSenderType.MouseMove);
                command.Execute(pointer, CommandEnums.CommandSenderType.MouseUp);

                LineTool preview = Assert.IsType<LineTool>(canvas.NewDrawingObject);
                Assert.Equal(pointer.X, preview.LineParam.EndPoint.X, 6);
                Assert.Equal(pointer.Y, preview.LineParam.EndPoint.Y, 6);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Missing suggested snap point does not break mouse point resolution.</summary>
        [Fact]
        public async Task MissingSuggestedSnapPointDoesNotBreakMousePointResolution()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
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
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Canvas keeps an acquired snap nearby and releases it when the pointer leaves.</summary>
        [Fact]
        public async Task CanvasKeepsAnAcquiredSnapNearbyAndReleasesItWhenThePointerLeaves()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                UnitPoint acquiredPoint = new(100, 110);
                VertextSnapPoint acquired = new(null, acquiredPoint) { IsAcquired = true };
                VertextSnapPoint candidate = new(null, new UnitPoint(101, 110));
                CandidateSnapCanvas canvas = new(candidate);
                canvas.Initialize();
                canvas.CurrentCommand = new DrawCommand { CurrentCanvas = canvas };
                canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = true;
                canvas.ConfigurationSettings.SnapPointSettings.VertexSnapPointEnable = true;
                canvas.SetSnapPointStatus();
                canvas.SnapPoint = acquired;

                Assert.Equal(acquiredPoint, canvas.ResolveMousePoint(new PointF(101, -110)));
                Assert.Same(acquired, canvas.SnapPoint);
                Assert.True(acquired.IsAcquired);

                UnitPoint farPoint = new(500, 500);
                Assert.Equal(farPoint, canvas.ResolveMousePoint(new PointF(500, -500)));
                Assert.Equal(farPoint, Assert.IsType<GridSnapPoint>(canvas.SnapPoint).SnapPoint);
                Assert.False(acquired.IsAcquired);
                Assert.Same(candidate, canvas.SuggestedSnapPoint);

                canvas.ClearSuggestedSnapPoint();
                Assert.Null(canvas.SnapPoint);
                Assert.Null(canvas.SuggestedSnapPoint);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private class TestCadCanvas : CadCanvas
        {
            public UnitPoint ResolveMousePoint(PointF point)
            {
                return GetMousePoint(point);
            }
        }

        private sealed class CandidateSnapCanvas(ISnapPoint candidate) : TestCadCanvas
        {
            public override SnapPointData? FindSnapCandidate(UnitPoint mousePoint)
            {
                return new SnapPointData { Mode = CommonEnums.SnapPointMode.Calculative, SnapPoint = candidate };
            }
        }
        private sealed class MissingSuggestedSnapCanvas : TestCadCanvas
        {
            public override SnapPointData? FindSnapCandidate(UnitPoint mousePoint)
            {
                return new();
            }
        }
    }
}
