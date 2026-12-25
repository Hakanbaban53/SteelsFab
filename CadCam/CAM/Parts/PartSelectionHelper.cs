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
                IDrawObject otherDrawObject = firstDrawObjects[i];
                if (!otherDrawObject.GetBoundingRect().IntersectsWith(rectangleF0))
                {
                    continue;
                }
                Envelope envelope = new(rectangleF0.X, rectangleF0.Y, rectangleF0.Right, rectangleF0.Bottom);
                Envelope envelope2 = otherDrawObject.GetEnvelope();
                if (RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelope(otherDrawObject, envelope) || envelope.Contains(envelope2))
                {
                    System.ArgumentNullException.ThrowIfNull(secondDrawObjects);
                    if (!secondDrawObjects.Any(drawObject => drawObject.Id == otherDrawObject.Id))
                    {
                        secondDrawObjects.Add(otherDrawObject);
                    }
                    else
                    {
                        _ = secondDrawObjects.Remove(otherDrawObject);
                    }
                }
            }
        }
    }
}
