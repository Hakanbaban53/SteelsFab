using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class PartSelectionHelper
    {
        public static bool IsCommandEligible(ICommand icommand_0)
        {
            if (icommand_0 is CutEdgeNotCutEdgeCommand)
            {
                return true;
            }
            return false;
        }

        public static void ChangeSelectionMode(CommonEnums.SelectionMode selectionMode_0, ICommand icommand_0)
        {
            if (icommand_0 != null && IsCommandEligible(icommand_0))
            {
                smethod_1(selectionMode_0, icommand_0);
            }
        }

        private static void smethod_1(CommonEnums.SelectionMode selectionMode_0, ICommand icommand_0)
        {
            if (icommand_0 is CutEdgeNotCutEdgeCommand)
            {
                (icommand_0 as CutEdgeNotCutEdgeCommand).SetSelectionMode(selectionMode_0);
            }
        }

        public static void HandleRectangleSelectionWithEdges(List<IDrawObject> list_0, RectangleF rectangleF_0, ref List<IDrawObject> list_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject idrawObject_0 = list_0[i];
                if (!idrawObject_0.GetBoundingRect().IntersectsWith(rectangleF_0))
                {
                    continue;
                }
                Envelope envelope = new(rectangleF_0.X, rectangleF_0.Y, rectangleF_0.Right, rectangleF_0.Bottom);
                Envelope envelope2 = idrawObject_0.GetEnvelope();
                if (RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelope(idrawObject_0, envelope) || envelope.method_1(envelope2))
                {
                    if (!list_1.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id))
                    {
                        list_1.Add(idrawObject_0);
                    }
                    else
                    {
                        list_1.Remove(idrawObject_0);
                    }
                }
            }
        }
    }
}
