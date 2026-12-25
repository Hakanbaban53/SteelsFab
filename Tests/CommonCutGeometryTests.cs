using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class CommonCutGeometryTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ALongerParallelLineCountsInEitherDirection(bool horizontal)
        {
            UnitPoint Point(double along, double across)
            {
                return horizontal ? new UnitPoint(across, along) : new UnitPoint(along, across);
            }

            LineTool Line(double from, double to, double across)
            {
                return LineTool.GetLine(new LineParameter(Point(from, across), Point(to, across)));
            }

            LineTool line = Line(2, 4, 0);

            Assert.Equal(3, CommonCutGeometry.DistanceAcrossParallelLines([Line(0, 6, 3)], line, horizontal), 3);
            Assert.Equal(3, CommonCutGeometry.DistanceAcrossParallelLines([Line(6, 0, 3)], line, horizontal), 3);
            Assert.Equal(0, CommonCutGeometry.DistanceAcrossParallelLines([Line(6, 5, 3)], line, horizontal), 3);
        }
    }
}
