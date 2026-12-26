using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    public class ShapeJoinerTests
    {
        private static readonly string[] Recorded = ["0,10>0,0 0,0>10,0 10,0>10,10", "100,0>100,10 100,10>110,10", "30,0>40,0 40,0>30.0001,8", "10,10>0,10", "50,0>60,0 60,0>60,5"];

        [Fact]
        public void LinesAreJoinedIntoOneChainPerContour()
        {
            // Open chains, a square and a gap slightly over the tolerance, given out of order; the result is as recorded.
            List<IDrawObject> lines =
            [
                Line(0, 0, 10, 0), Line(100, 0, 100, 10), Line(30, 0, 40, 0), Line(10, 10, 0, 10), Line(100, 10, 110, 10),
                Line(10, 0, 10, 10), Line(50, 0, 60, 0), Line(0, 10, 0, 0), Line(60, 0, 60, 5), Line(40, 0, 30.0001, 8),
            ];

            List<JoinTool>? joins = ShapeJoiner.Join(lines);

            Assert.NotNull(joins);
            Assert.Equal(Recorded, joins.Select(join => string.Join(" ", join.JointToolParameter.DrawingObjects.Cast<LineTool>()
                .Select(line => string.Create(CultureInfo.InvariantCulture, $"{line.LineParam.StartPoint.X},{line.LineParam.StartPoint.Y}>{line.LineParam.EndPoint.X},{line.LineParam.EndPoint.Y}")))));
        }

        private static LineTool Line(double x1, double y1, double x2, double y2)
        {
            return LineTool.GetLine(new LineParameter(new UnitPoint(x1, y1), new UnitPoint(x2, y2)));
        }
    }
}
