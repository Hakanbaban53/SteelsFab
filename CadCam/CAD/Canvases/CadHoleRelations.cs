using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite.Geometries;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using Region = NetTopologySuite.Geometries.Geometry;

namespace SteelsFab.CadCam.CAD.Canvases
{
    internal enum CadRelation { Left, Right, Top, Bottom, Across, Down }

    /// <summary>
    /// Resolves holes to their nearest containing plate, and plans edits without changing the drawing.
    /// Edge values run from a hole centre to the boundary in the named direction; a group's
    /// value is its smallest distance. Pitch edits require a complete, equally spaced rectangular
    /// layout and keep its upper-left centre fixed. CAD Y increases upwards.
    /// </summary>
    internal sealed class CadHoleRelations
    {
        private const double Tolerance = 0.0001;
        private sealed record Outline(IDrawObject Shape, Region Region)
        {
            // NTS computes polygon area by visiting every coordinate on each access.
            // Cache it before comparing thousands of candidate parents and selected holes.
            internal double Area { get; } = Region.Area;
            internal RectangleF Bounds { get; } = Shape.GetBoundingRectWOThreshold();
        }
        private readonly IReadOnlyList<IDrawObject> holes;
        private readonly Outline plate;
        private readonly Lazy<List<IDrawObject>> obstacles;
        private readonly double[] columns;
        private readonly double[] rows;
        private readonly Region boundary;

        private CadHoleRelations(IReadOnlyList<IDrawObject> holes, Outline plate, Lazy<List<IDrawObject>> obstacles)
        {
            this.holes = holes;
            this.plate = plate;
            boundary = plate.Region.Boundary;
            this.obstacles = obstacles;
            CircleParameter[] circles = [.. holes.Select(hole => (CircleParameter)hole.ShapeParam)];
            columns = Levels(circles.Select(circle => circle.CenterPoint.X));
            rows = Levels(circles.Select(circle => circle.CenterPoint.Y));
            bool grid = columns.Length * rows.Length == holes.Count &&
                circles.Select(circle => (Index(columns, circle.CenterPoint.X), Index(rows, circle.CenterPoint.Y))).Distinct().Count() == holes.Count &&
                circles.All(circle => Math.Abs(circle.Radius - circles[0].Radius) < Tolerance) &&
                Regular(columns) && Regular(rows);
            List<(CadRelation Relation, double Value)> values = [];
            foreach (CadRelation edge in new[] { CadRelation.Left, CadRelation.Right, CadRelation.Top, CadRelation.Bottom })
            {
                double gap = circles.Min(circle => CentreDistance(circle, edge));
                if (double.IsFinite(gap) && gap >= -Tolerance)
                {
                    values.Add((edge, Math.Max(0, gap)));
                }
            }

            if (grid && columns.Length > 1)
            {
                values.Add((CadRelation.Across, columns[1] - columns[0]));
            }
            if (grid && rows.Length > 1)
            {
                values.Add((CadRelation.Down, rows[1] - rows[0]));
            }
            Values = values;
        }

        internal IReadOnlyList<(CadRelation Relation, double Value)> Values { get; }

        internal static CadHoleRelations? Read(IEnumerable<IDrawObject> drawing, IReadOnlyList<IDrawObject> selected)
        {
            if (selected.Count == 0 || selected.Any(shape => !shape.CanEditInCad || shape.ShapeParam is not CircleParameter))
            {
                return null;
            }

            // Use the same contour containment geometry as ContourHierarchy. Copies avoid populating
            // or invalidating caches on the live drawing. Smallest enclosing contour wins, not proximity.
            List<IDrawObject> contours = [.. drawing.Where(shape => shape is not (GuideTool or DimensionTool or CompositeDimensionTool or ContourErrorTool))];
            RectangleF[] selectedBounds = [.. selected.Select(hole => hole.GetBoundingRectWOThreshold())];
            // Most drawings contain thousands of small holes. Only contours whose envelope can
            // contain a selected hole can possibly be an ancestor.
            List<Outline> outlines = [.. contours.Where(shape => shape.IsCloseShape &&
                    selectedBounds.Any(bounds => ContainsBounds(shape.GetBoundingRectWOThreshold(), bounds)))
                .Select(shape => new Outline(shape, CloseShapeTool.CreateCloseShapeFromDrawObject(shape.Clone()).GetContourRegion(Tolerance)))
                .Where(outline => !outline.Region.IsEmpty && outline.Region.IsValid).OrderBy(outline => outline.Area)];
            // The same goes for outlines of loose or joined edges, which take much longer to close.
            List<(IReadOnlyList<IDrawObject> Shapes, RectangleF Bounds)> runs = [.. DrawingParts.Pieces(contours.Where(shape => !shape.IsCloseShape))
                .Select(run => (run, run.Select(shape => shape.GetBoundingRectWOThreshold()).Aggregate(RectangleF.Union)))];
            outlines = [.. outlines.Concat(Close(runs.Where(run => selectedBounds.Any(bounds => ContainsBounds(run.Bounds, bounds))))
                    .Select(shape => new Outline(shape, shape.GetContourRegion(Tolerance)))
                    .Where(outline => !outline.Region.IsEmpty && outline.Region.IsValid))
                .OrderBy(outline => outline.Area)];
            Dictionary<IDrawObject, Outline> byShape = outlines.ToDictionary(outline => outline.Shape);
            Outline? common = null;
            foreach (IDrawObject hole in selected)
            {
                if (!byShape.TryGetValue(hole, out Outline? own))
                {
                    return null;
                }
                List<Outline> parents = [.. outlines.Where(outline => outline.Shape != hole && outline.Area > own.Area &&
                    ContainsBounds(outline.Bounds, own.Bounds) &&
                    outline.Region.Covers(own.Region))];
                // Alternating outline/cutout/island semantics. Crossing or coincident enclosing
                // outlines are ambiguous; do not silently pick one based on enumeration order.
                if (parents.Count == 0 || parents.Count % 2 == 0 ||
                    parents.Skip(1).Any(parent => !parent.Region.Covers(parents[0].Region)) ||
                    (common != null && common != parents[0]))
                {
                    return null;
                }
                common = parents[0];
            }

            if (common == null)
            {
                return null;
            }
            RectangleF plateBounds = common.Shape.GetBoundingRectWOThreshold();
            // Only an edit needs to know what else is in the plate.
            return new CadHoleRelations(selected, common, new Lazy<List<IDrawObject>>(() => [.. contours.Where(shape => shape.IsCloseShape)
                .Concat<IDrawObject>(Close(runs.Where(run => ContainsBounds(plateBounds, run.Bounds) && !ContainsBounds(run.Bounds, plateBounds))))
                .Where(shape => shape != common.Shape &&
                !selected.Contains(shape) && ContainsBounds(plateBounds, shape.GetBoundingRectWOThreshold()))]));

            static IEnumerable<CloseShapeTool> Close(IEnumerable<(IReadOnlyList<IDrawObject> Shapes, RectangleF Bounds)> runs)
            {
                return runs.SelectMany(run => DrawingParts.Outlines(run.Shapes, keepOpenShapes: false)).Where(shape => shape.IsCloseShape);
            }
        }

        /// <summary>Returns detached parameters, or no change for invalid, unsafe or inapplicable input.</summary>
        internal bool TryEdit(CadRelation relation, double value, out List<IShapeParameter> after)
        {
            after = [];
            if (!double.IsFinite(value) || value < 0 ||
                !Values.Any(entry => entry.Relation == relation) ||
                (relation is CadRelation.Across or CadRelation.Down && value <= 0))
            {
                return false;
            }
            double current = Values.First(entry => entry.Relation == relation).Value;
            if (Math.Abs(value - current) < Tolerance)
            {
                return false;
            }

            foreach (IDrawObject hole in holes)
            {
                CircleParameter next = (CircleParameter)hole.ShapeParam.CloneParameter();
                UnitPoint center = next.CenterPoint;
                double delta = value - current;
                next.CenterPoint = relation switch
                {
                    CadRelation.Left => new UnitPoint(center.X + delta, center.Y),
                    CadRelation.Right => new UnitPoint(center.X - delta, center.Y),
                    CadRelation.Top => new UnitPoint(center.X, center.Y - delta),
                    CadRelation.Bottom => new UnitPoint(center.X, center.Y + delta),
                    CadRelation.Across => new UnitPoint(columns[0] + (Index(columns, center.X) * value), center.Y),
                    CadRelation.Down => new UnitPoint(center.X, rows[^1] - ((rows.Length - 1 - Index(rows, center.Y)) * value)),
                    _ => center
                };
                if (!double.IsFinite(next.CenterPoint.X) || !double.IsFinite(next.CenterPoint.Y) || !Fits(next))
                {
                    after = [];
                    return false;
                }
                after.Add(next);
            }

            for (int i = 0; i < after.Count; i++)
            {
                CircleParameter a = (CircleParameter)after[i];
                for (int j = 0; j < i; j++)
                {
                    CircleParameter b = (CircleParameter)after[j];
                    double dx = a.CenterPoint.X - b.CenterPoint.X;
                    double dy = a.CenterPoint.Y - b.CenterPoint.Y;
                    if (Math.Sqrt((dx * dx) + (dy * dy)) < a.Radius + b.Radius - Tolerance)
                    {
                        after = [];
                        return false;
                    }
                }
            }
            return true;
        }

        private bool Fits(CircleParameter circle)
        {
            Point center = plate.Region.Factory.CreatePoint(new Coordinate(circle.CenterPoint.X, -circle.CenterPoint.Y));
            return plate.Region.Covers(center) && boundary.Distance(center) + Tolerance >= circle.Radius &&
                obstacles.Value.TrueForAll(obstacle => Clears(obstacle, circle, center));
        }

        private bool Clears(IDrawObject obstacle, CircleParameter circle, Point center)
        {
            RectangleF bounds = obstacle.GetBoundingRectWOThreshold();
            UnitPoint point = circle.CenterPoint;
            if (point.X + circle.Radius < bounds.Left || point.X - circle.Radius > bounds.Right ||
                point.Y + circle.Radius < bounds.Top || point.Y - circle.Radius > bounds.Bottom)
            {
                return true;
            }
            // Build an obstacle region only when the proposed circle actually reaches its envelope.
            Region region = CloseShapeTool.CreateCloseShapeFromDrawObject(obstacle.Clone()).GetContourRegion(Tolerance);
            return !plate.Region.Contains(region) || (!region.Covers(center) && region.Distance(center) + Tolerance >= circle.Radius);
        }

        private static bool ContainsBounds(RectangleF outer, RectangleF inner)
        {
            return outer.Left <= inner.Left + Tolerance && outer.Right + Tolerance >= inner.Right &&
                outer.Top <= inner.Top + Tolerance && outer.Bottom + Tolerance >= inner.Bottom;
        }

        private double CentreDistance(CircleParameter circle, CadRelation edge)
        {
            // Drawings dimension a hole from its centre. The ray meets the real outline, so
            // sloping and curved plates are measured too (not the plate's bounding box).
            double x = circle.CenterPoint.X;
            double y = -circle.CenterPoint.Y;
            double reach = plate.Region.EnvelopeInternal.Diameter + 1;
            (double dx, double dy) = edge switch
            {
                CadRelation.Left => (-1, 0),
                CadRelation.Right => (1, 0),
                CadRelation.Top => (0, -1),
                CadRelation.Bottom => (0, 1),
                CadRelation.Across or CadRelation.Down => throw new ArgumentOutOfRangeException(nameof(edge)),
                _ => throw new ArgumentOutOfRangeException(nameof(edge))
            };
            LineString ray = boundary.Factory.CreateLineString([new Coordinate(x, y), new Coordinate(x + (dx * reach), y + (dy * reach))]);
            double[] distances = [.. boundary.Intersection(ray).Coordinates
                .Select(point => ((point.X - x) * dx) + ((point.Y - y) * dy)).Where(distance => distance >= -Tolerance)];
            return distances.Length == 0 ? double.NaN : distances.Min();
        }

        private static double[] Levels(IEnumerable<double> coordinates)
        {
            List<double> levels = [];
            foreach (double value in coordinates.Order())
            {
                if (levels.Count == 0 || Math.Abs(value - levels[^1]) > Tolerance)
                {
                    levels.Add(value);
                }
            }
            return [.. levels];
        }

        private static int Index(double[] levels, double value)
        {
            return Array.FindIndex(levels, level => Math.Abs(level - value) <= Tolerance);
        }

        private static bool Regular(double[] levels)
        {
            return levels.Length < 3 ||
                Enumerable.Range(2, levels.Length - 2).All(index => Math.Abs(levels[index] - levels[index - 1] - (levels[1] - levels[0])) <= Tolerance);
        }
    }
}
