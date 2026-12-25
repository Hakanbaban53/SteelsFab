using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal static class PartSelectionHelper
    {
        public static void HandleRectangleSelectionWithEdges(IReadOnlyList<IDrawObject> firstDrawObjects, RectangleF rectangleF0, ref List<IDrawObject> secondDrawObjects)
        {
            System.ArgumentNullException.ThrowIfNull(firstDrawObjects);
            for (int i = 0; i < firstDrawObjects.Count; i++)
            {
                IDrawObject idrawObject_0 = firstDrawObjects[i];
                if (!idrawObject_0.GetBoundingRect().IntersectsWith(rectangleF0))
                {
                    continue;
                }
                Envelope envelope = new(rectangleF0.X, rectangleF0.Y, rectangleF0.Right, rectangleF0.Bottom);
                Envelope envelope2 = idrawObject_0.GetEnvelope();
                if (RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelope(idrawObject_0, envelope) || envelope.Contains(envelope2))
                {
                    System.ArgumentNullException.ThrowIfNull(secondDrawObjects);
                    if (!secondDrawObjects.Any(drawObject => drawObject.Id == idrawObject_0.Id))
                    {
                        secondDrawObjects.Add(idrawObject_0);
                    }
                    else
                    {
                        _ = secondDrawObjects.Remove(idrawObject_0);
                    }
                }
            }
        }
    }
}
