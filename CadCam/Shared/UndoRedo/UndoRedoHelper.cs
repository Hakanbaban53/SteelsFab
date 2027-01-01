using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal static class UndoRedoHelper
    {
        internal static CAMShapeTool? FindCamShape(IModel model, string camShapeUniqId)
        {
            return model.DrawingObjects.Find(drawObject => drawObject is CAMShapeTool camShapeTool && camShapeTool.UniqueID.Equals(camShapeUniqId, StringComparison.OrdinalIgnoreCase)) as CAMShapeTool;
        }

        internal static CloseShapeTool? FindCloseShape(IModel model, string camShapeUniqId, string closeShapeId)
        {
            CAMShapeParameter? part = FindCamShape(model, camShapeUniqId)?.CAMShapeParam;
            return part == null ? null
                : part.RequireClosedShapeOuterLayer().Id == closeShapeId ? part.ClosedShapeOuterLayer
                : part.ClosedShapeInnerObjects.Find(contour => contour.Id == closeShapeId)
                    ?? part.MarkingShapes.Find(contour => contour.Id == closeShapeId)
                    ?? part.OpenShapes.Find(contour => contour.Id == closeShapeId);
        }

        public static UnitPoint GetPointToEdit(IShapeParameter shapeParameter, int pointToEdit)
        {
            if (pointToEdit >= 0)
            {
                if (shapeParameter is ArcParameter arcParameter)
                {
                    return GetArcEditPoint(arcParameter, pointToEdit);
                }
                if (shapeParameter is Arc3Parameter arc3Parameter)
                {
                    return GetArc3EditPoint(arc3Parameter, pointToEdit);
                }
                if (shapeParameter is CircleParameter circleParameter)
                {
                    return circleParameter.CenterPoint.Add(new UnitPoint(circleParameter.Radius, 0.0));
                }
                if (shapeParameter is RectangleParameter rectangleParameter)
                {
                    return GetRectangleEditPoint(rectangleParameter, pointToEdit);
                }
                if (shapeParameter is EllipseParameter ellipseParameter)
                {
                    return GetEllipseEditPoint(ellipseParameter, pointToEdit);
                }
                ArgumentNullException.ThrowIfNull(shapeParameter);
                if (shapeParameter.Points.Length > pointToEdit)
                {
                    return shapeParameter.Points[pointToEdit];
                }
            }
            return UnitPoint.Empty;
        }

        private static UnitPoint GetArcEditPoint(ArcParameter arcParameter, int pointToChange)
        {
            return pointToChange switch
            {
                1 => new UnitPoint(arcParameter.CenterPoint.Add(new UnitPoint(arcParameter.Radius, 0.0))),
                2 => arcParameter.StartPoint,
                3 => arcParameter.EndPoint,
                _ => UnitPoint.Empty,
            };
        }

        private static UnitPoint GetArc3EditPoint(Arc3Parameter arc3Parameter, int pointToChange)
        {
            if (arc3Parameter.IsArc2())
            {
                switch (pointToChange)
                {
                    case 0:
                        return arc3Parameter.P1;
                    case 1:
                        return arc3Parameter.P3;
                    case 2:
                    case 3:
                        return arc3Parameter.P2;
                    default:
                        break;
                }
            }
            else
            {
                switch (pointToChange)
                {
                    case 0:
                        return arc3Parameter.P1;
                    case 1:
                        return arc3Parameter.P2;
                    case 2:
                    case 3:
                        return arc3Parameter.P3;
                    default:
                        break;
                }
            }
            return UnitPoint.Empty;
        }

        private static UnitPoint GetRectangleEditPoint(RectangleParameter rectParameter, int pointtochange)
        {
            return pointtochange switch
            {
                0 => rectParameter.StartPoint,
                1 or 2 => rectParameter.EndPoint,
                3 => rectParameter.SecondPoint,
                4 => rectParameter.FirstPoint,
                _ => UnitPoint.Empty,
            };
        }

        private static UnitPoint GetEllipseEditPoint(EllipseParameter ellipseParameter, int pointToChange)
        {
            return pointToChange switch
            {
                2 or 3 => ellipseParameter.Points[1],
                4 => ellipseParameter.Points[2],
                _ => UnitPoint.Empty,
            };
        }

        public static UndoRedoBunch? GetShapeChangesInUndoRedoBunch(IReadOnlyList<IDrawObject> firstDrawObjects, IReadOnlyList<IDrawObject> secondDrawObjects)
        {
            List<IUndoRedoBase> list = [];
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            if (firstDrawObjects.Count != secondDrawObjects.Count)
            {
                return null;
            }
            for (int i = 0; i < firstDrawObjects.Count; i++)
            {
                if (firstDrawObjects[i] is LineTool && secondDrawObjects[i] is LineTool)
                {
                    if (firstDrawObjects[i] is LineTool lineTool && secondDrawObjects[i] is LineTool line)
                    {
                        if (!lineTool.LineParam.StartPoint.Equals(line.LineParam.StartPoint))
                        {
                            list.Add(new UndoRedoNodeMove(lineTool.Id, 0, lineTool.LineParam.StartPoint, line.LineParam.StartPoint));
                        }
                        if (!lineTool.LineParam.EndPoint.Equals(line.LineParam.EndPoint))
                        {
                            list.Add(new UndoRedoNodeMove(lineTool.Id, 1, lineTool.LineParam.EndPoint, line.LineParam.EndPoint));
                        }
                    }
                }
                else if (firstDrawObjects[i] is ArcTool && secondDrawObjects[i] is ArcTool)
                {
                    if (firstDrawObjects[i] is ArcTool arcTool && secondDrawObjects[i] is ArcTool otherArcTool)
                    {
                        if (!arcTool.ArcParam.StartPoint.Equals(otherArcTool.ArcParam.StartPoint))
                        {
                            list.Add(new UndoRedoNodeMove(arcTool.Id, 2, arcTool.ArcParam.StartPoint, otherArcTool.ArcParam.StartPoint));
                        }
                        if (!arcTool.ArcParam.EndPoint.Equals(otherArcTool.ArcParam.EndPoint))
                        {
                            list.Add(new UndoRedoNodeMove(arcTool.Id, 3, arcTool.ArcParam.EndPoint, otherArcTool.ArcParam.EndPoint));
                        }
                    }
                }
                else
                {
                    if (firstDrawObjects[i] is not Arc3Tool || secondDrawObjects[i] is not Arc3Tool)
                    {
                        continue;
                    }
                    if (firstDrawObjects[i] is Arc3Tool arc3Tool && secondDrawObjects[i] is Arc3Tool arc3Tool2)
                    {
                        if (!arc3Tool.Arc3Param.P1.Equals(arc3Tool2.Arc3Param.P1))
                        {
                            list.Add(new UndoRedoNodeMove(arc3Tool.Id, 0, arc3Tool.Arc3Param.P1, arc3Tool2.Arc3Param.P1));
                        }
                        int pointToEdit = (!arc3Tool.Arc3Param.IsArc2()) ? 1 : 2;
                        if (!arc3Tool.Arc3Param.P2.Equals(arc3Tool2.Arc3Param.P2))
                        {
                            list.Add(new UndoRedoNodeMove(arc3Tool.Id, pointToEdit, arc3Tool.Arc3Param.P2, arc3Tool2.Arc3Param.P2));
                        }
                        int arcPointIndex = arc3Tool.Arc3Param.IsArc2() ? 1 : 2;
                        if (!arc3Tool.Arc3Param.P3.Equals(arc3Tool2.Arc3Param.P3))
                        {
                            list.Add(new UndoRedoNodeMove(arc3Tool.Id, arcPointIndex, arc3Tool.Arc3Param.P3, arc3Tool2.Arc3Param.P3));
                        }
                    }
                }
            }
            return list.Count <= 0 ? null : new UndoRedoBunch(list);
        }

    }
}
