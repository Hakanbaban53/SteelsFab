using Avalonia.Headless;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class AxisDimensionTests
    {
        [Fact]
        public async System.Threading.Tasks.Task TheTextLineOfAVerticalDimensionMovesWithIt()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(0, 40)));
                VerticalDimensionParameter dimension = new(new UnitPoint(70, 20), line, null);
                dimension.UpdateDimensionParameter(new UnitPoint(25, 20));

                dimension.MoveDimensionParameter(new UnitPoint(3, 4), [.. dimension.DimensionOwnerDetails!]);

                Assert.Equal(28, dimension.Step3point.XWhole, 3);
                Assert.Equal(24, dimension.Step3point.YWhole, 3);
                return true;
            }, TestContext.Current.CancellationToken);
        }
    }
}
