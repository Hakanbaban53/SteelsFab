using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class RTreeExternalSearchMethods
    {
        public static bool IsDrawObjectIntersectsWithEnvelope(IDrawObject idrawObject0, Envelope envelope0, bool bool0 = false)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(envelope0);
                List<IDrawObject> list =
                [
                    LineTool.GetLine(new LineParameter(new UnitPoint(envelope0.X1, envelope0.Y1), new UnitPoint(envelope0.X2, envelope0.Y1))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(envelope0.X2, envelope0.Y1), new UnitPoint(envelope0.X2, envelope0.Y2))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(envelope0.X2, envelope0.Y2), new UnitPoint(envelope0.X1, envelope0.Y2))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(envelope0.X1, envelope0.Y2), new UnitPoint(envelope0.X1, envelope0.Y1))),
                ];
                List<IDrawObject> list2;
                if (idrawObject0 is CAMShapeTool cAMShape)
                {
                    List<IDrawObject> drawingObjects = cAMShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                    list2 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
                    if (bool0)
                    {
                        List<CloseShapeTool> closedShapeInnerObjects = cAMShape.CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool item in closedShapeInnerObjects)
                        {
                            list2.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(item.CloseShapeParam.DrawingObjects));
                        }
                    }
                }
                else
                {
                    List<IDrawObject> list3 = [idrawObject0];
                    list2 = ShapeHelper.ConvertShapesToLinesAndCurves(list3);
                }
                foreach (IDrawObject item2 in list)
                {
                    foreach (IDrawObject item3 in list2)
                    {
                        CollisionStatus? collisionStatus = IntersectionHelper.CheckIntersection(item3, item2);
                        if (collisionStatus is null)
                        {
                            continue;
                        }
                        if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.Intersection)
                        {
                            if (bool0 && envelope0.Method_1(item3.GetEnvelope()))
                            {
                                return true;
                            }
                            continue;
                        }
                        return true;
                    }
                }
                return false;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return false;
            }
        }

        public static bool IsDrawObjectIntersectsWithEnvelopeForSelection(IDrawObject idrawObject0, Envelope envelope0, bool bool0 = false)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(envelope0);
                List<IDrawObject> list =
                [
                    LineTool.GetLine(new LineParameter(new UnitPoint(envelope0.X1, envelope0.Y1), new UnitPoint(envelope0.X2, envelope0.Y1))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(envelope0.X2, envelope0.Y1), new UnitPoint(envelope0.X2, envelope0.Y2))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(envelope0.X2, envelope0.Y2), new UnitPoint(envelope0.X1, envelope0.Y2))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(envelope0.X1, envelope0.Y2), new UnitPoint(envelope0.X1, envelope0.Y1))),
                ];
                List<IDrawObject> list2;
                if (idrawObject0 is CAMShapeTool cAMShape2)
                {
                    List<IDrawObject> drawingObjects = cAMShape2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                    list2 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects, bool0: true);
                    if (bool0)
                    {
                        List<CloseShapeTool> closedShapeInnerObjects = cAMShape2.CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool item in closedShapeInnerObjects)
                        {
                            list2.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(item.CloseShapeParam.DrawingObjects, bool0: true));
                        }
                    }
                }
                else
                {
                    List<IDrawObject> list3 = [idrawObject0];
                    list2 = ShapeHelper.ConvertShapesToLinesAndCurves(list3, bool0: true);
                }
                foreach (IDrawObject item2 in list)
                {
                    foreach (IDrawObject item3 in list2)
                    {
                        CollisionStatus? collisionStatus = IntersectionHelper.CheckIntersection(item3, item2);
                        if (collisionStatus?.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return false;
            }
        }
    }
}
