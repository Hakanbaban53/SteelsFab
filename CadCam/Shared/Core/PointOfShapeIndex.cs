using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite.Geometries;
using NetTopologySuite.Index.Strtree;
using NtsEnvelope = NetTopologySuite.Geometries.Envelope;

namespace SteelsFab.CadCam.Shared.Core
{
    /// <summary>
    /// Static nearest-neighbour index over the end points of open shapes.
    /// </summary>
    internal sealed class PointOfShapeIndex
    {
        private readonly STRtree<PointOfShape> tree;

        public PointOfShapeIndex(IEnumerable<PointOfShape> points)
        {
            ArgumentNullException.ThrowIfNull(points);
            tree = new STRtree<PointOfShape>();
            foreach (PointOfShape point in points)
            {
                tree.Insert(ToEnvelope(point.PointOfObject.XWhole, point.PointOfObject.YWhole), point);
            }
            tree.Build();
        }

        /// <summary>
        /// Returns up to <paramref name="count"/> points nearest to the location, closest first.
        /// Points at the same distance are ordered by ascending <see cref="PointOfShape.Id"/>, so the
        /// result does not depend on how the tree happens to be laid out.
        /// </summary>
        public PointOfShape[] Nearest(double x, double y, int count)
        {
            PointOfShape query = new() { PointOfObject = new UnitPoint(x, y) };
            PointOfShape[] found = tree.NearestNeighbour(ToEnvelope(x, y), query, PointDistance.Instance, count);
            IEnumerable<PointOfShape> candidates = found;
            if (found.Length >= count)
            {
                // The tree picks arbitrarily between points tied at the cut-off distance, so collect
                // everything inside that distance and choose among the ties by Id.
                double reach = Math.Sqrt(found.Max(point => SquaredDistance(point, x, y)));
                double margin = (reach * 1e-9) + double.Epsilon;
                candidates = tree.Query(new NtsEnvelope(x - reach - margin, x + reach + margin, y - reach - margin, y + reach + margin));
            }
            return [.. candidates
                .OrderBy(point => SquaredDistance(point, x, y))
                .ThenBy(point => point.Id)
                .Take(count)];
        }

        private static NtsEnvelope ToEnvelope(double x, double y)
        {
            return new NtsEnvelope(x, x, y, y);
        }

        private static double SquaredDistance(PointOfShape point, double x, double y)
        {
            double dx = point.PointOfObject.XWhole - x;
            double dy = point.PointOfObject.YWhole - y;
            return (dx * dx) + (dy * dy);
        }

        private sealed class PointDistance : IItemDistance<NtsEnvelope, PointOfShape>
        {
            public static readonly PointDistance Instance = new();

            public double Distance(IBoundable<NtsEnvelope, PointOfShape> first, IBoundable<NtsEnvelope, PointOfShape> second)
            {
                return first.Bounds.Distance(second.Bounds);
            }
        }
    }
}
