using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;

namespace SteelsFab.CadCam.CAM.Lead
{
    /// <summary>Every part on the sheet except the one being cut. The index is shared by all parts of one toolpath.</summary>
    internal sealed class OtherParts(List<CAMShapeTool> parts, BoundsIndex<CAMShapeTool> index, CAMShapeTool excluded) : IReadOnlyList<CAMShapeTool>
    {
        internal BoundsIndex<CAMShapeTool> Index => index;

        public int Count => parts.Count;

        public CAMShapeTool this[int position] => parts[position];

        public IEnumerator<CAMShapeTool> GetEnumerator()
        {
            return parts.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        internal IEnumerable<CAMShapeTool> Near(RectangleF area)
        {
            return index.Near(area).Where(part => part.UniqueID != excluded.UniqueID);
        }

        internal static BoundsIndex<CAMShapeTool> CreateIndex(IReadOnlyList<CAMShapeTool> parts)
        {
            // A bottom bevel can reach past the contour it belongs to.
            return new BoundsIndex<CAMShapeTool>(parts, part => part.CAMShapeParam.ClosedShapeInnerObjects
                .Prepend(part.CAMShapeParam.RequireClosedShapeOuterLayer())
                .SelectMany(contour => contour.BottomBevelCloseShape is { } bottom
                    ? new[] { contour.BoundingBox, bottom.BoundingBox } : [contour.BoundingBox]));
        }
    }
}
