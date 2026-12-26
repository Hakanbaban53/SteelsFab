using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class RTreeExternalSearchMethods
    {
        public static bool IsDrawObjectIntersectsWithEnvelope(IDrawObject drawObject, Envelope area, bool includeInner = false)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(area);
                List<IDrawObject> edges =
                [
                    LineTool.GetLine(new LineParameter(new UnitPoint(area.X1, area.Y1), new UnitPoint(area.X2, area.Y1))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(area.X2, area.Y1), new UnitPoint(area.X2, area.Y2))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(area.X2, area.Y2), new UnitPoint(area.X1, area.Y2))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(area.X1, area.Y2), new UnitPoint(area.X1, area.Y1))),
                ];
                List<IDrawObject> outline;
                if (drawObject is CAMShapeTool cAMShape)
                {
                    List<IDrawObject> drawingObjects = cAMShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                    outline = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
                    if (includeInner)
                    {
                        List<CloseShapeTool> closedShapeInnerObjects = cAMShape.CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool inner in closedShapeInnerObjects)
                        {
                            outline.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(inner.CloseShapeParam.DrawingObjects));
                        }
                    }
                }
                else
                {
                    List<IDrawObject> single = [drawObject];
                    outline = ShapeHelper.ConvertShapesToLinesAndCurves(single);
                }
                foreach (IDrawObject edge in edges)
                {
                    foreach (IDrawObject segment in outline)
                    {
                        CollisionStatus? collisionStatus = IntersectionHelper.CheckIntersection(segment, edge);
                        if (collisionStatus is null)
                        {
                            continue;
                        }
                        if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.Intersection)
                        {
                            if (includeInner && area.Contains(segment.GetEnvelope()))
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

        public static bool IsDrawObjectIntersectsWithEnvelopeForSelection(IDrawObject drawObject, Envelope area, bool includeInner = false)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(area);
                List<IDrawObject> edges =
                [
                    LineTool.GetLine(new LineParameter(new UnitPoint(area.X1, area.Y1), new UnitPoint(area.X2, area.Y1))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(area.X2, area.Y1), new UnitPoint(area.X2, area.Y2))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(area.X2, area.Y2), new UnitPoint(area.X1, area.Y2))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(area.X1, area.Y2), new UnitPoint(area.X1, area.Y1))),
                ];
                List<IDrawObject> outline;
                if (drawObject is CAMShapeTool cAMShape)
                {
                    List<IDrawObject> drawingObjects = cAMShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                    outline = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects, keepArcIds: true);
                    if (includeInner)
                    {
                        List<CloseShapeTool> closedShapeInnerObjects = cAMShape.CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool inner in closedShapeInnerObjects)
                        {
                            outline.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(inner.CloseShapeParam.DrawingObjects, keepArcIds: true));
                        }
                    }
                }
                else
                {
                    List<IDrawObject> single = [drawObject];
                    outline = ShapeHelper.ConvertShapesToLinesAndCurves(single, keepArcIds: true);
                }
                foreach (IDrawObject edge in edges)
                {
                    foreach (IDrawObject segment in outline)
                    {
                        CollisionStatus? collisionStatus = IntersectionHelper.CheckIntersection(segment, edge);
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
