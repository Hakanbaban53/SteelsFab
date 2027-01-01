using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>A helper line on the drawing, with the distance it measures when it measures one.</summary>
    internal readonly record struct GuideLineSegment(UnitPoint From, UnitPoint To, double? Distance = null);

    /// <summary>The shifts that line a moving box or point up with other shapes; null where an axis found nothing.</summary>
    internal sealed record GuideResult(double? OffsetX, double? OffsetY, IReadOnlyList<GuideLineSegment> Lines);

    /// <summary>
    /// Alignment and equal spacing against the bounding boxes of other shapes. A point is a box of no size.
    /// Only the X axis is written; Y is the same work on boxes with their axes swapped.
    /// </summary>
    internal static class AlignmentGuides
    {
        private const double Exact = 1e-6;

        public static GuideResult Align(RectangleF moving, IReadOnlyList<RectangleF> others, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(others);
            (double? x, List<GuideLineSegment> columns) = AlignX(moving, others, tolerance);
            (double? y, List<GuideLineSegment> rows) = AlignX(Swap(moving), [.. others.Select(Swap)], tolerance);
            return new GuideResult(x, y, [.. columns, .. rows.Select(line => line with { From = Swap(line.From), To = Swap(line.To) })]);
        }

        /// <summary>The clear distances between two boxes, one line for each axis on which they are apart.</summary>
        public static IReadOnlyList<GuideLineSegment> Distances(RectangleF first, RectangleF second)
        {
            return [.. DistanceX(first, second),
                .. DistanceX(Swap(first), Swap(second)).Select(line => line with { From = Swap(line.From), To = Swap(line.To) })];
        }

        private static IEnumerable<GuideLineSegment> DistanceX(RectangleF first, RectangleF second)
        {
            (RectangleF left, RectangleF right) = first.X <= second.X ? (first, second) : (second, first);
            double gap = right.X - left.Right;
            if (gap > Exact)
            {
                // Measure through the middle of the shared height, or between the two middles.
                double low = Math.Max(left.Y, right.Y);
                double high = Math.Min(left.Bottom, right.Bottom);
                double y = low <= high ? (low + high) / 2 : (left.Y + (left.Height / 2) + right.Y + (right.Height / 2)) / 2;
                yield return new GuideLineSegment(new UnitPoint(left.Right, y), new UnitPoint(right.X, y), gap);
            }
        }

        private static (double? Offset, List<GuideLineSegment> Lines) AlignX(RectangleF moving, IReadOnlyList<RectangleF> others, double tolerance)
        {
            double? offset = null;
            double line = 0;
            foreach (RectangleF other in others)
            {
                for (int side = 0; side < 3; side++)
                {
                    double target = Edge(other, side);
                    for (int movingSide = 0; movingSide < 3; movingSide++)
                    {
                        double key = Edge(moving, movingSide);
                        if (Math.Abs(target - key) <= tolerance && (offset == null || Math.Abs(target - key) < Math.Abs(offset.Value)))
                        {
                            offset = target - key;
                            line = target;
                        }
                    }
                }
            }

            if (offset == null)
            {
                return EqualSpacingX(moving, others, tolerance);
            }

            RectangleF[] matched = [.. others.Where(other => Math.Abs(Edge(other, 0) - line) <= Exact || Math.Abs(Edge(other, 1) - line) <= Exact || Math.Abs(Edge(other, 2) - line) <= Exact)];
            double bottom = Math.Min(moving.Y, matched.Min(other => other.Y));
            double top = Math.Max(moving.Bottom, matched.Max(other => other.Bottom));
            return (offset, [new GuideLineSegment(new UnitPoint(line, bottom), new UnitPoint(line, top))]);
        }

        /// <summary>Repeats the gap between two neighbours in the same row, or centres the box between them.</summary>
        private static (double? Offset, List<GuideLineSegment> Lines) EqualSpacingX(RectangleF moving, IReadOnlyList<RectangleF> others, double tolerance)
        {
            if (moving.Width <= 0)
            {
                return (null, []);
            }

            RectangleF[] row = [.. others.Where(other => other.Y <= moving.Bottom && other.Bottom >= moving.Y).OrderBy(other => other.X)];
            double? best = null;
            RectangleF[] boxes = [];
            for (int i = 0; i + 1 < row.Length; i++)
            {
                RectangleF first = row[i];
                RectangleF second = row[i + 1];
                double gap = second.X - first.Right;
                if (gap <= Exact)
                {
                    continue;
                }
                Consider(second.Right + gap, first, second);
                Consider(first.X - gap - moving.Width, first, second);
                if (gap > moving.Width)
                {
                    Consider(first.Right + ((gap - moving.Width) / 2), first, second);
                }
            }

            if (best is not { } left)
            {
                return (null, []);
            }

            RectangleF placed = new(left, moving.Y, moving.Width, moving.Height);
            RectangleF[] ordered = [.. boxes.Append(placed).OrderBy(box => box.X)];
            return (left - moving.X, [.. DistanceX(ordered[0], ordered[1]), .. DistanceX(ordered[1], ordered[2])]);

            void Consider(double x, RectangleF first, RectangleF second)
            {
                if (Math.Abs(x - moving.X) <= tolerance && (best == null || Math.Abs(x - moving.X) < Math.Abs(best.Value - moving.X)))
                {
                    best = x;
                    boxes = [first, second];
                }
            }
        }

        /// <summary>The left side, the middle or the right side of a box, for 0, 1 and 2.</summary>
        private static double Edge(RectangleF box, int side)
        {
            return box.X + (box.Width * side / 2);
        }

        private static RectangleF Swap(RectangleF box)
        {
            return new RectangleF(box.Y, box.X, box.Height, box.Width);
        }

        private static UnitPoint Swap(UnitPoint point)
        {
            return new UnitPoint(point.YWhole, point.XWhole);
        }
    }
}
