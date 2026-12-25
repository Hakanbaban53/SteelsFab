using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class LineMirrorTests
    {
        [Theory]
        [InlineData(5, 0, 5, 10, 8, 2, 2, 2)]
        [InlineData(0, 5, 10, 5, 2, 8, 2, 2)]
        [InlineData(0, 0, 10, 10, 8, 2, 2, 8)]
        public void MirroringFlipsAcrossTheLineAndLeavesItUnchanged(
            double startX, double startY, double endX, double endY, double x, double y, double mirroredX, double mirroredY)
        {
            UnitPoint start = new(startX, startY);
            UnitPoint end = new(endX, endY);
            LineTool line = LineTool.GetLine(new LineParameter(start, end));
            LineTool edge = LineTool.GetLine(new LineParameter(new UnitPoint(x, y), new UnitPoint(x, y)));

            UnitPoint point = LineMirror.Mirror(new UnitPoint(x, y), line);
            LineMirror.Mirror([edge], line);

            Assert.True(point.EqualsInPrecision4(new UnitPoint(mirroredX, mirroredY)));
            Assert.True(edge.LineParam.StartPoint.EqualsInPrecision4(point));
            Assert.True(line.LineParam.StartPoint.EqualsInPrecision4(start));
            Assert.True(line.LineParam.EndPoint.EqualsInPrecision4(end));
        }
    }
}
