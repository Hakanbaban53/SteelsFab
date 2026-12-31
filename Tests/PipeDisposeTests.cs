using System.Runtime.CompilerServices;
using Avalonia.Headless;
using SteelsFab.Pipe.Diagrams;
using SteelsFab.Pipe.Editors;
using System.Threading.Tasks;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class PipeDisposeTests
    {
        /// <summary>The workspace disposes an editor when its drawing cannot be opened or closes.</summary>
        [Fact]
        public async Task PipeEditorsAndDiagramsCanBeDisposed()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                using DrawingEditor drawing = new(1, _ => Task.CompletedTask);
                using PipeConnectionDiagram diagram = new();

                Assert.Null(Record.Exception(drawing.Dispose));
                Assert.Null(Record.Exception(diagram.Dispose));
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        /// <summary>Every dimension diagram a pipe template names is part of the application.</summary>
        [Fact]
        public async Task DimensionDiagramsOpenByName()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                string[] names =
                [
                    "AngledOffsetConnection",
                    "AngledOffsetConnectionEndView",
                    "AxialConnection",
                    "Cone",
                    "Cylinder",
                    "ExpertConnection",
                    "MultiPieceElbow",
                    "PipeOnFlatSurface",
                    "PlaneConnection",
                    "RadialConnection",
                    "RightAngleConnection",
                    "TwoPieceElbow",
                    "VesselFrontView",
                    "VesselRadialBranchAngles",
                    "VesselSideView",
                    "YConnection",
                ];
                foreach (string name in names)
                {
                    Assert.NotNull(PipeDiagrams.Create(name).Child);
                }

                _ = Assert.Throws<System.ArgumentOutOfRangeException>(() => PipeDiagrams.Create("Missing"));
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
