using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class RTreeExternalSearchMethods
    {
        public static bool IsDrawObjectIntersectsWithEnvelope(IDrawObject idrawObject_0, Envelope envelope_0, bool bool_0 = false)
        {
            try
            {
                List<IDrawObject> list = new();
                list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(envelope_0.X1, envelope_0.Y1), new UnitPoint(envelope_0.X2, envelope_0.Y1))));
                list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(envelope_0.X2, envelope_0.Y1), new UnitPoint(envelope_0.X2, envelope_0.Y2))));
                list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(envelope_0.X2, envelope_0.Y2), new UnitPoint(envelope_0.X1, envelope_0.Y2))));
                list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(envelope_0.X1, envelope_0.Y2), new UnitPoint(envelope_0.X1, envelope_0.Y1))));
                List<IDrawObject> list2;
                if (idrawObject_0 is CAMShapeTool)
                {
                    List<IDrawObject> drawingObjects = (idrawObject_0 as CAMShapeTool).CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                    list2 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
                    if (bool_0)
                    {
                        List<CloseShapeTool> closedShapeInnerObjects = (idrawObject_0 as CAMShapeTool).CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool item in closedShapeInnerObjects)
                        {
                            list2.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(item.CloseShapeParam.DrawingObjects));
                        }
                    }
                }
                else
                {
                    List<IDrawObject> list3 = new();
                    list3.Add(idrawObject_0);
                    list2 = ShapeHelper.ConvertShapesToLinesAndCurves(list3);
                }
                foreach (IDrawObject item2 in list)
                {
                    foreach (IDrawObject item3 in list2)
                    {
                        CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(item3, item2);
                        if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.Intersection)
                        {
                            if (bool_0 && envelope_0.method_1(item3.GetEnvelope()))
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
            catch
            {
                return false;
            }
        }

        public static bool IsDrawObjectIntersectsWithEnvelopeForSelection(IDrawObject idrawObject_0, Envelope envelope_0, bool bool_0 = false)
        {
            try
            {
                List<IDrawObject> list = new();
                list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(envelope_0.X1, envelope_0.Y1), new UnitPoint(envelope_0.X2, envelope_0.Y1))));
                list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(envelope_0.X2, envelope_0.Y1), new UnitPoint(envelope_0.X2, envelope_0.Y2))));
                list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(envelope_0.X2, envelope_0.Y2), new UnitPoint(envelope_0.X1, envelope_0.Y2))));
                list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(envelope_0.X1, envelope_0.Y2), new UnitPoint(envelope_0.X1, envelope_0.Y1))));
                List<IDrawObject> list2;
                if (idrawObject_0 is CAMShapeTool)
                {
                    List<IDrawObject> drawingObjects = (idrawObject_0 as CAMShapeTool).CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                    list2 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects, bool_0: true);
                    if (bool_0)
                    {
                        List<CloseShapeTool> closedShapeInnerObjects = (idrawObject_0 as CAMShapeTool).CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool item in closedShapeInnerObjects)
                        {
                            list2.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(item.CloseShapeParam.DrawingObjects, bool_0: true));
                        }
                    }
                }
                else
                {
                    List<IDrawObject> list3 = new();
                    list3.Add(idrawObject_0);
                    list2 = ShapeHelper.ConvertShapesToLinesAndCurves(list3, bool_0: true);
                }
                foreach (IDrawObject item2 in list)
                {
                    foreach (IDrawObject item3 in list2)
                    {
                        CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(item3, item2);
                        if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
