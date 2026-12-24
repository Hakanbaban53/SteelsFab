using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Close shape nearest point tests.</summary>
    public sealed class CloseShapeNearestPointTests
    {
        /// <summary>Shuffled rectangles are joined into their own closed shapes.</summary>
        [Fact]
        public void ShuffledRectanglesAreJoinedIntoTheirOwnClosedShapes()
        {
            SeededSequence random = new(20260);
            RectangleSpec[] rectangles =
            [
                new(0, 0, 100, 50),
                new(300, 0, 40, 40),
                new(0, 200, 120, 80),
                new(500, 500, 10, 300)
            ];
            List<IDrawObject> lines = CreateShuffledLines(rectangles, random);

            List<CloseShapeTool> closed = CloseShapeTool.GetClosedShape(lines, 0.5, false, false);

            string[] actual = Describe(closed);
            string[] expected = [.. rectangles.Select(DescribeRectangle).OrderBy(text => text, StringComparer.Ordinal)];
            Assert.Equal(expected, actual);
        }

        /// <summary>Corners that meet within the connection tolerance are joined.</summary>
        [Fact]
        public void CornersThatMeetWithinTheConnectionToleranceAreJoined()
        {
            RectangleSpec rectangle = new(10, 10, 80, 60);
            List<IDrawObject> lines =
            [
                Line(10, 10, 90, 10),
                Line(90.0004, 10.0003, 90, 70),
                Line(90, 70, 10, 70),
                Line(10, 70, 10.0002, 10.0001)
            ];

            List<CloseShapeTool> closed = CloseShapeTool.GetClosedShape(lines, 0.5, false, false);

            CloseShapeTool shape = Assert.Single(closed);
            Assert.Equal(4, shape.CloseShapeParam.DrawingObjects.Count);
            Assert.Equal(DescribeRectangle(rectangle), Describe(closed).Single(), ignoreCase: false);
        }

        /// <summary>Many scattered rectangles keep every contour separate.</summary>
        [Fact]
        public void ManyScatteredRectanglesKeepEveryContourSeparate()
        {
            SeededSequence random = new(77);
            List<RectangleSpec> rectangles = [];
            for (int column = 0; column < 12; column++)
            {
                for (int row = 0; row < 12; row++)
                {
                    rectangles.Add(new RectangleSpec(column * 200, row * 200, 20 + random.Next(120), 20 + random.Next(120)));
                }
            }
            List<IDrawObject> lines = CreateShuffledLines([.. rectangles], random);

            List<CloseShapeTool> closed = CloseShapeTool.GetClosedShape(lines, 0.5, false, false);

            string[] expected = [.. rectangles.Select(DescribeRectangle).OrderBy(text => text, StringComparer.Ordinal)];
            Assert.Equal(expected, Describe(closed));
        }

        /// <summary>Nearest points match brute force order including coincident points.</summary>
        [Fact]
        public void NearestPointsMatchBruteForceOrderIncludingCoincidentPoints()
        {
            SeededSequence random = new(5150);
            List<PointOfShape> points = [];
            for (int id = 1; id <= 400; id++)
            {
                double x = random.Next(0, 40) * 2.5;
                double y = random.Next(0, 40) * 2.5;
                points.Add(new PointOfShape { Id = id, PointOfObject = new UnitPoint(x, y) });
            }
            PointOfShapeIndex index = new(points);

            for (int query = 0; query < 200; query++)
            {
                double x = (random.NextDouble() * 110) - 5;
                double y = (random.NextDouble() * 110) - 5;

                int[] expected = [.. points
                    .OrderBy(point => Math.Pow(point.PointOfObject.XWhole - x, 2) + Math.Pow(point.PointOfObject.YWhole - y, 2))
                    .ThenBy(point => point.Id)
                    .Take(10)
                    .Select(point => point.Id)];

                int[] actual = [.. index.Nearest(x, y, 10).Select(point => point.Id)];

                Assert.Equal(expected, actual);
            }
        }

        /// <summary>Nearest points return everything when fewer points than requested.</summary>
        [Fact]
        public void NearestPointsReturnEverythingWhenFewerPointsThanRequested()
        {
            PointOfShape[] points =
            [
                new PointOfShape { Id = 1, PointOfObject = new UnitPoint(10, 0) },
                new PointOfShape { Id = 2, PointOfObject = new UnitPoint(1, 0) },
                new PointOfShape { Id = 3, PointOfObject = new UnitPoint(5, 0) }
            ];

            int[] ids = [.. new PointOfShapeIndex(points).Nearest(0, 0, 10).Select(point => point.Id)];

            Assert.Equal([2, 3, 1], ids);
        }

        private static List<IDrawObject> CreateShuffledLines(RectangleSpec[] rectangles, SeededSequence random)
        {
            List<IDrawObject> lines = [];
            foreach (RectangleSpec r in rectangles)
            {
                (double, double, double, double)[] edges =
                [
                    (r.X, r.Y, r.X + r.Width, r.Y),
                    (r.X + r.Width, r.Y, r.X + r.Width, r.Y + r.Height),
                    (r.X + r.Width, r.Y + r.Height, r.X, r.Y + r.Height),
                    (r.X, r.Y + r.Height, r.X, r.Y)
                ];
                foreach ((double x1, double y1, double x2, double y2) in edges)
                {
                    lines.Add(random.Next(2) == 0 ? Line(x1, y1, x2, y2) : Line(x2, y2, x1, y1));
                }
            }
            return [.. lines.OrderBy(_ => random.Next())];
        }

        private static LineTool Line(double x1, double y1, double x2, double y2)
        {
            return LineTool.GetLine(new LineParameter(new UnitPoint(x1, y1), new UnitPoint(x2, y2)));
        }

        private static string[] Describe(List<CloseShapeTool> shapes)
        {
            return [.. shapes
                .Select(shape => string.Join(
                    ";",
                    shape.CloseShapeParam.DrawingObjects
                        .Cast<LineTool>()
                        .Select(line => DescribeSegment(line.LineParam.StartPoint, line.LineParam.EndPoint))
                        .OrderBy(text => text, StringComparer.Ordinal)))
                .OrderBy(text => text, StringComparer.Ordinal)];
        }

        private static string DescribeRectangle(RectangleSpec r)
        {
            return string.Join(
                ";",
                new[]
                {
                    DescribeSegment(new UnitPoint(r.X, r.Y), new UnitPoint(r.X + r.Width, r.Y)),
                    DescribeSegment(new UnitPoint(r.X + r.Width, r.Y), new UnitPoint(r.X + r.Width, r.Y + r.Height)),
                    DescribeSegment(new UnitPoint(r.X + r.Width, r.Y + r.Height), new UnitPoint(r.X, r.Y + r.Height)),
                    DescribeSegment(new UnitPoint(r.X, r.Y + r.Height), new UnitPoint(r.X, r.Y))
                }.OrderBy(text => text, StringComparer.Ordinal));
        }

        private static string DescribeSegment(UnitPoint a, UnitPoint b)
        {
            string first = Format(a);
            string second = Format(b);
            return string.CompareOrdinal(first, second) <= 0 ? first + ">" + second : second + ">" + first;
        }

        private static string Format(UnitPoint point)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Math.Round(point.XWhole, 2)},{Math.Round(point.YWhole, 2)}");
        }

        private readonly record struct RectangleSpec(double X, double Y, double Width, double Height);

        // Repeatable pseudo-random layout; not used for anything secret.
        private sealed class SeededSequence(uint seed)
        {
            private uint state = seed;

            internal int Next()
            {
                state = unchecked((state * 1664525) + 1013904223);
                return (int)(state >> 1);
            }

            internal int Next(int limit)
            {
                return Next(0, limit);
            }

            internal int Next(int minimum, int limit)
            {
                return minimum + (int)(NextDouble() * (limit - minimum));
            }

            internal double NextDouble()
            {
                return Next() / (int.MaxValue + 1.0);
            }
        }
    }
}
