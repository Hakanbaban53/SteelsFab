using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite.Index.Strtree;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using NtsEnvelope = NetTopologySuite.Geometries.Envelope;

namespace SteelsFab.CadCam.Shared.Core
{
    /// <summary>Finds the items near an area without visiting every item. The items must not move while the index is in use.</summary>
    internal sealed class BoundsIndex<T>
    {
        // Wider than every tolerance the exact checks use, so the index never hides an item from them.
        private const double Margin = 1.0;
        private readonly IReadOnlyList<T> items;
        private readonly STRtree<int> tree = new();

        internal BoundsIndex(IReadOnlyList<T> items, Func<T, IEnumerable<RectangleF>> bounds)
        {
            this.items = items;
            for (int i = 0; i < items.Count; i++)
            {
                NtsEnvelope envelope = new();
                foreach (RectangleF area in bounds(items[i]))
                {
                    envelope.ExpandToInclude(ToEnvelope(area));
                }
                tree.Insert(envelope, i);
            }
            tree.Build();
        }

        /// <summary>The items whose bounds may touch the area, in their original order.</summary>
        internal IEnumerable<T> Near(RectangleF area)
        {
            NtsEnvelope envelope = ToEnvelope(area);
            envelope.ExpandBy(Margin);
            return tree.Query(envelope).Order().Select(i => items[i]);
        }

        private static NtsEnvelope ToEnvelope(RectangleF area)
        {
            return new NtsEnvelope(area.Left, area.Right, area.Top, area.Bottom);
        }
    }
}
