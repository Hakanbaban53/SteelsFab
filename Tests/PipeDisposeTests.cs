using System.Runtime.CompilerServices;
using Avalonia.Headless;
using SteelsCAM.Pipe.Diagrams;
using SteelsCAM.Pipe.Editors;
using System.Threading.Tasks;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Pipe dispose tests.</summary>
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
    }
}
