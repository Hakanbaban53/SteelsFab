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

        [Fact]
        public async System.Threading.Tasks.Task AnAlignedDimensionMovesWithItsTwoShapes()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(0, 40)));
                LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(100, 0), new UnitPoint(100, 40)));
                AlignDimensionParameter dimension = new(new UnitPoint(50, 60), new UnitPoint(0, 40), new UnitPoint(100, 40), first, second);

                dimension.MoveDimensionParameter(new UnitPoint(20, 5), [.. dimension.DimensionOwnerDetails!]);

                Assert.Equal("100", dimension.DimensionText);
                Assert.Equal(20, dimension.DimensionOwnerDetails[0].Points[0].XWhole, 3);
                Assert.Equal(45, dimension.DimensionOwnerDetails[1].Points[0].YWhole, 3);
                return true;
            }, TestContext.Current.CancellationToken);
        }
    }
}
