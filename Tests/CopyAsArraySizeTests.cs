using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Globalization;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Records the array spacing of a few outlines, so the three measuring variants cannot drift.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public class CopyAsArraySizeTests
    {
        private static readonly string[] Recorded =
        [
            "41.03 x 26.03 | 44.964101000000014 x 29.96410100371119 | 41.13 x 26.13 | 41",
            "81.03001131339856 x 51.02982563828529 | 84.9641489342728 x 54.63696961171506 | 81.12998737574381 x 51.129928466091414 | 41",
            "61.03 x 71.03 | 64.96410100000001 x 74.9641010037112 | 61.13000000000001 x 71.13000000000001 | 41",
            "91.02986711757534 x 31.03 | 94.96397435919049 x 34.964036667460014 | 91.1298455633086 x 31.13 | 41",
            "111.03 x 121.03 | 114.96410099999996 x 124.9641010037112 | 111.13000000000001 x 121.13000000000001 | 50",
            "401.03 x 131.02999999999997 | 404.96410099999986 x 134.9641010037112 | 401.12999999999994 x 131.13 | 50",
            "81.03001382255655 x 26.000118337759545 | 84.9635624462414 x 25.41999781811469 | 81.13000000275511 x 26.100096781483952 | 48",
            "26.03011881996902 x 81.0299858367434 | 25.419997818114677 x 84.96403256645426 | 26.1300972736158 x 81.13000000275511 | 44",
            "61.03 x 61.03 | 64.96410100000001 x 64.9641010037112 | 61.13000000000001 x 61.13000000000001 | 41",
            "171.02999999999997 x 71.03 | 174.964101 x 74.9641010037112 | 171.13 x 71.13000000000001 | 50",
        ];

        [Fact]
        public void SpacingStaysAsRecorded()
        {
            Configuration configuration = Configuration.GetConfiguration();
            double distance = configuration.DistanceBetweenShapes;
            double scan = configuration.VerticalScanDistance;
            configuration.DistanceBetweenShapes = 6;
            configuration.VerticalScanDistance = 5;
            try
            {
                List<string> lines = [];
                foreach (CAMShapeTool[] parts in Cases())
                {
                    int calls = 0;
                    lines.Add(string.Join(" | ",
                        Format(CopyAsArrayHelper.GetSizeForCopyAsArray(parts, () => calls++)),
                        Format(CopyAsArrayHelper.GetSizeForCopyAsArrayCommand(parts, () => calls++)),
                        Format(CopyAsArrayHelper.GetSizeForCopyAsArraySingleRow(parts, () => calls++)), calls.ToString(CultureInfo.InvariantCulture)));
                }
                Assert.Equal(Recorded, lines);
            }
            finally
            {
                configuration.DistanceBetweenShapes = distance;
                configuration.VerticalScanDistance = scan;
            }
        }

        private static string Format(SizeF size)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{size.Width:R} x {size.Height:R}");
        }

        private static IEnumerable<CAMShapeTool[]> Cases()
        {
            yield return [Polygon((0, 0), (40, 0), (40, 25), (0, 25))];
            yield return [Polygon((0, 0), (80, 0), (0, 50))];
            yield return [Polygon((0, 0), (60, 0), (60, 20), (20, 20), (20, 70), (0, 70))];
            yield return [Polygon((0, 0), (90, 0), (75, 30), (15, 30))];
            yield return [Polygon((0, 0), (80, 0), (0, 50)), Polygon((90, 0), (110, 0), (110, 120), (90, 120))];
            yield return [Polygon((0, 0), (400, 0), (400, 60), (0, 60)), Polygon((0, 100), (30, 100), (30, 130), (0, 130))];
            yield return [Polygon((0, 0), (40, 30), (80, 0), (80, 20), (40, 50), (0, 20))];
            yield return [Polygon((0, 0), (30, 40), (0, 80), (20, 80), (50, 40), (20, 0))];
            yield return [Polygon((0, 0), (60, 0), (60, 60), (45, 60), (45, 15), (15, 15), (15, 60), (0, 60))];
            yield return [Polygon((0, 0), (20, 0), (20, 50), (70, 50), (70, 70), (0, 70)), Polygon((100, 0), (170, 0), (170, 20), (100, 20))];
        }

        private static CAMShapeTool Polygon(params (double X, double Y)[] corners)
        {
            CAMShapeTool? shape = CAMShapeTool.CreateCAMShape([.. corners.Select((corner, index) =>
            {
                (double x, double y) = corners[(index + 1) % corners.Length];
                return LineTool.GetLine(new LineParameter(new UnitPoint(corner.X, corner.Y), new UnitPoint(x, y)));
            })]);
            Assert.NotNull(shape);
            return shape;
        }
    }
}
