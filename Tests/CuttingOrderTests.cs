using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using Xunit;

namespace SteelsFab.Tests
{
    public class CuttingOrderTests
    {
        [Fact]
        public void OriginOrderingStartsFromTheNearestSide()
        {
            CAMShapeTool[] shapes = [Square(300), Square(0), Square(150)];
            Configuration configuration = Settings(CommonEnums.CuttingStrategy.Strategy1);

            Assert.Equal([shapes[1], shapes[2], shapes[0]], CuttingOrderHelper.SetShapesInOrder(shapes, configuration));
        }

        [Fact]
        public void StrategyThatOrdersNothingKeepsThePartsAsGiven()
        {
            CAMShapeTool[] shapes = [Square(300), Square(0), Square(150)];
            Configuration configuration = Settings(CommonEnums.CuttingStrategy.Strategy5);

            Assert.Equal(shapes, CuttingOrderHelper.SetShapesInOrder(shapes, configuration));
        }

        [Theory]
        [InlineData(50, new[] { 0, 2, 1 })]
        [InlineData(300, new[] { 0, 1, 2 })]
        public void ZigZagTakesANearerPartFirstUnlessItLiesWhollyAheadInTheSweep(double middleLeft, int[] expected)
        {
            // Two parts in one column and one between their heights, which the zigzag cuts last as its own column.
            CAMShapeTool[] shapes = [Square(0), Square(0, 600), Square(middleLeft, 300)];
            Configuration configuration = Settings(CommonEnums.CuttingStrategy.Strategy2);

            List<CAMShapeTool> ordered = CuttingOrderHelper.ShortenZigZagRapids([.. shapes], configuration);

            Assert.Equal(expected.Select(index => shapes[index]), ordered);
        }

        [Fact]
        public void APlainStrategyKeepsItsOrderAndSoDoesARegularZigZag()
        {
            CAMShapeTool[] shapes = [Square(0), Square(0, 600), Square(50, 300)];
            Assert.Equal(shapes, CuttingOrderHelper.ShortenZigZagRapids([.. shapes], Settings(CommonEnums.CuttingStrategy.Strategy1)));

            CAMShapeTool[] grid = [Square(0), Square(0, 150), Square(0, 300), Square(150, 300), Square(150, 150), Square(150)];
            Assert.Equal(grid, CuttingOrderHelper.ShortenZigZagRapids([.. grid], Settings(CommonEnums.CuttingStrategy.Strategy2)));
        }

        private static Configuration Settings(CommonEnums.CuttingStrategy strategy)
        {
            Configuration configuration = Configuration.Clone();
            configuration.CuttingStrategy = strategy;
            configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
            configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
            return configuration;
        }

        private static CAMShapeTool Square(double left, double bottom = 0)
        {
            UnitPoint[] corners = [new(left, bottom), new(left + 100, bottom), new(left + 100, bottom + 100), new(left, bottom + 100)];
            CAMShapeTool square = new([.. corners.Select((start, index) =>
                (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length])))]);
            square.UpdateMeasurements();
            return square;
        }
    }
}
