using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal static class PartSelectionHelper
    {
        public static void HandleRectangleSelectionWithEdges(IReadOnlyList<IDrawObject> firstDrawObjects, RectangleF rectangleF, ref List<IDrawObject> secondDrawObjects)
        {
            System.ArgumentNullException.ThrowIfNull(firstDrawObjects);
            for (int i = 0; i < firstDrawObjects.Count; i++)
            {
                IDrawObject otherDrawObject = firstDrawObjects[i];
                if (!otherDrawObject.GetBoundingRect().IntersectsWith(rectangleF))
                {
                    continue;
                }
                Envelope envelope = new(rectangleF.X, rectangleF.Y, rectangleF.Right, rectangleF.Bottom);
                Envelope otherEnvelope = otherDrawObject.GetEnvelope();
                if (RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelope(otherDrawObject, envelope) || envelope.Contains(otherEnvelope))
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
