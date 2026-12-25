using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal static class PartSelectionHelper
    {
        public static void HandleRectangleSelectionWithEdges(IReadOnlyList<IDrawObject> list0, RectangleF rectangleF0, ref List<IDrawObject> list1)
        {
            System.ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject idrawObject_0 = list0[i];
                if (!idrawObject_0.GetBoundingRect().IntersectsWith(rectangleF0))
                {
                    continue;
                }
                Envelope envelope = new(rectangleF0.X, rectangleF0.Y, rectangleF0.Right, rectangleF0.Bottom);
                Envelope envelope2 = idrawObject_0.GetEnvelope();
                if (RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelope(idrawObject_0, envelope) || envelope.Method_1(envelope2))
                {
                    System.ArgumentNullException.ThrowIfNull(list1);
                    if (!list1.Any(drawObject => drawObject.Id == idrawObject_0.Id))
                    {
                        list1.Add(idrawObject_0);
                    }
                    else
                    {
                        _ = list1.Remove(idrawObject_0);
                    }
                }
            }
        }
    }
}
