using System.Runtime.CompilerServices;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Headless;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Compares dimension geometry with output recorded before the nullable cleanup.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class DimensionBehaviourTests
    {
        [Fact]
        public async Task DimensionGeometryMatchesTheRecordedOutput()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                UnitPoint mouse = new(60, 80);
                UnitPoint start = new(0, 0);
                UnitPoint end = new(100, 40);
                LineTool first = LineTool.GetLine(new LineParameter(start, end));
                LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(0, 10), new UnitPoint(20, 90)));
                LineTool parallel = LineTool.GetLine(new LineParameter(new UnitPoint(0, 10), new UnitPoint(100, 50)));
                CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(30, 30), 20));
                (string Name, CompositeDimensionParameter Dimension)[] cases =
                [
                    ("horizontal points", new HorizontalDimensionParameter(mouse, start, end, null, null)),
                    ("horizontal line", new HorizontalDimensionParameter(mouse, first, null)),
                    ("horizontal two owners", new HorizontalDimensionParameter(mouse, start, end, first, second)),
                    ("horizontal empty", new HorizontalDimensionParameter(mouse, UnitPoint.Empty, end, null, null)),
                    ("vertical points", new VerticalDimensionParameter(mouse, start, end, null, null)),
                    ("vertical line", new VerticalDimensionParameter(mouse, first, null)),
                    ("vertical empty", new VerticalDimensionParameter(mouse, start, UnitPoint.Empty, null, null)),
                    ("align points", new AlignDimensionParameter(mouse, start, end, null, null)),
                    ("align line", new AlignDimensionParameter(mouse, first, null)),
                    ("align empty", new AlignDimensionParameter(mouse, UnitPoint.Empty, UnitPoint.Empty, null, null)),
                    ("angular lines", new AngularDimensionParameter(mouse, first, null, second, null)),
                    ("angular parallel", new AngularDimensionParameter(mouse, first, null, parallel, null)),
                    ("radius circle", new RadiusDimensionParameter(mouse, circle)),
                    ("diameter circle", new DiameterDimensionParameter(mouse, circle)),
                ];
                List<string> lines = [];
                foreach ((string name, CompositeDimensionParameter dimension) in cases)
                {
                    lines.Add(Describe(name, dimension));
                    lines.Add(Describe(name + " clone", (CompositeDimensionParameter)dimension.CloneParameter()));
                    dimension.UpdateDimensionParameter(new UnitPoint(10, 120));
                    lines.Add(Describe(name + " updated", dimension));
                    dimension.MoveDimensionParameter(new UnitPoint(5, 7), moveForcefully: true);
                    lines.Add(Describe(name + " moved", dimension));
                }
                Check(string.Join('\n', lines));
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        // Sizes depend on the fonts of the system, so only the kinds of shapes and line ends are recorded. The last
        // point of a polyline is where it stops short of the text, so it follows the width of the text: not recorded.
        private static string Describe(string name, CompositeDimensionParameter dimension)
        {
            IEnumerable<IDrawObject> objects = dimension.DimensionObjects ?? Enumerable.Empty<IDrawObject>();
            return name + ": " + dimension.DimensionText + " | " + string.Join("; ", objects.Select(shape =>
                shape is LineTool line
                    ? FormattableString.Invariant($"Line {Point(line.LineParam.StartPoint)} {Point(line.LineParam.EndPoint)}")
                    : shape is PolyLineTool polyLine
                        ? "PolyLine " + string.Join(' ', polyLine.PolyLineParam.Points.SkipLast(1).Select(Point))
                        : shape.GetType().Name));
        }

        private static string Point(UnitPoint point)
        {
            return point.XWhole.ToString("F3", CultureInfo.InvariantCulture) + "," + point.YWhole.ToString("F3", CultureInfo.InvariantCulture);
        }

        private static void Check(string actual)
        {
            if (Environment.GetEnvironmentVariable("STEELSFAB_RECORD_EXPORTS") is { Length: > 0 } target)
            {
                File.WriteAllText(Path.Combine(target, "dimensions.txt"), actual);
                return;
            }
            string expected = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Export", "dimensions.txt"));
            Assert.Equal(expected.ReplaceLineEndings("\n"), actual);
        }
    }
}
