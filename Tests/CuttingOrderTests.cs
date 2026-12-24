using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Cutting order tests.</summary>
    public class CuttingOrderTests
    {
        /// <summary>Origin ordering starts from the nearest side.</summary>
        [Fact]
        public void OriginOrderingStartsFromTheNearestSide()
        {
            CAMShapeTool[] shapes = [Square(300), Square(0), Square(150)];
            Configuration configuration = Settings(CommonEnums.CuttingStrategy.Strategy1);

            Assert.Equal([shapes[1], shapes[2], shapes[0]], CuttingOrderHelper.SetShapesInOrder(shapes, configuration));
        }

        /// <summary>Strategy that orders nothing keeps the parts as given.</summary>
        [Fact]
        public void StrategyThatOrdersNothingKeepsThePartsAsGiven()
        {
            CAMShapeTool[] shapes = [Square(300), Square(0), Square(150)];
            Configuration configuration = Settings(CommonEnums.CuttingStrategy.Strategy5);

            Assert.Equal(shapes, CuttingOrderHelper.SetShapesInOrder(shapes, configuration));
        }

        private static Configuration Settings(CommonEnums.CuttingStrategy strategy)
        {
            Configuration configuration = Configuration.Clone();
            configuration.CuttingStrategy = strategy;
            configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
            configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
            return configuration;
        }

        private static CAMShapeTool Square(double left)
        {
            UnitPoint[] corners = [new(left, 0), new(left + 100, 0), new(left + 100, 100), new(left, 100)];
            return new CAMShapeTool([.. corners.Select((start, index) =>
                (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length])))]);
        }
    }
}
