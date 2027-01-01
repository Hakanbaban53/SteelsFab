using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CanvasMarkerGeometryTests
    {
        /// <summary>Each session draws on a thread of its own, and a geometry can be read only on the thread that made it.</summary>
        [Fact]
        public async Task MarkersCanBeDrawnOnEveryThread()
        {
            for (int thread = 0; thread < 2; thread++)
            {
                HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
                await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
                _ = await session.Dispatch(() =>
                {
                    Assert.Equal(new Rect(-4, -4, 8, 8), ((RectangleGeometry)CanvasMarkerGeometry.OriginSnapPoint).Rect);
                    Assert.Equal(new Rect(-4, -4, 8, 8), CanvasMarkerGeometry.OriginSnapPoint.Bounds);
                    Assert.True(CanvasMarkerGeometry.OrientationIndicator.Bounds.Width > 0);
                    return Task.FromResult(true);
                }, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
        }
    }
}
