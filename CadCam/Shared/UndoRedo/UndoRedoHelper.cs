using System.Collections.Generic;

namespace SteelsCAM.CadCam.UndoRedo
{
    public static class UndoRedoHelper
    {
        public static UnitPoint GetPointToEdit(IShapeParameter shapeParameter, int pointToEdit)
        {
            if (pointToEdit >= 0)
            {
                if (shapeParameter is ArcParameter)
                {
                    return GetArcEditPoint(shapeParameter as ArcParameter, pointToEdit);
                }
                if (shapeParameter is Arc3Parameter)
                {
                    return GetArc3EditPoint(shapeParameter as Arc3Parameter, pointToEdit);
                }
                if (shapeParameter is CircleParameter)
                {
                    CircleParameter circleParameter = shapeParameter as CircleParameter;
                    return circleParameter.CenterPoint.Add(new UnitPoint(circleParameter.Radius, 0.0));
                }
                if (shapeParameter is RectangleParameter)
                {
                    return GetRectangleEditPoint(shapeParameter as RectangleParameter, pointToEdit);
                }
                if (shapeParameter is EllipseParameter)
                {
                    return GetEllipseEditPoint(shapeParameter as EllipseParameter, pointToEdit);
                }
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
                }
            }
            return UnitPoint.Empty;
        }

        private static UnitPoint GetRectangleEditPoint(RectangleParameter rectParameter, int pointtochange)
        {
            switch (pointtochange)
            {
                default:
                    return UnitPoint.Empty;
                case 0:
                    return rectParameter.StartPoint;
                case 1:
                case 2:
                    return rectParameter.EndPoint;
                case 3:
                    return rectParameter.SecondPoint;
                case 4:
                    return rectParameter.FirstPoint;
            }
        }

        private static UnitPoint GetEllipseEditPoint(EllipseParameter ellipseParameter, int pointToChange)
        {
            switch (pointToChange)
            {
                default:
                    return UnitPoint.Empty;
                case 2:
                case 3:
                    return ellipseParameter.Points[1];
                case 4:
                    return ellipseParameter.Points[2];
            }
        }

        public static UndoRedoBunch GetShapeChangesInUndoRedoBunch(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            List<IUndoRedoBase> list = new();
            if (list_0.Count != list_1.Count)
            {
                return null;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                if (list_0[i] is LineTool && list_1[i] is LineTool)
                {
                    LineTool lineTool = list_0[i] as LineTool;
                    LineTool lineTool2 = list_1[i] as LineTool;
                    if (lineTool != null && lineTool2 != null)
                    {
                        if (!lineTool.LineParam.StartPoint.Equals(lineTool2.LineParam.StartPoint))
                        {
                            list.Add(new UndoRedoNodeMove(lineTool.Id, 0, lineTool.LineParam.StartPoint, lineTool2.LineParam.StartPoint));
                        }
                        if (!lineTool.LineParam.EndPoint.Equals(lineTool2.LineParam.EndPoint))
                        {
                            list.Add(new UndoRedoNodeMove(lineTool.Id, 1, lineTool.LineParam.EndPoint, lineTool2.LineParam.EndPoint));
                        }
                    }
                }
                else if (list_0[i] is ArcTool && list_1[i] is ArcTool)
                {
                    ArcTool arcTool = list_0[i] as ArcTool;
                    ArcTool arcTool2 = list_1[i] as ArcTool;
                    if (arcTool != null && arcTool2 != null)
                    {
                        if (!arcTool.ArcParam.StartPoint.Equals(arcTool2.ArcParam.StartPoint))
                        {
                            list.Add(new UndoRedoNodeMove(arcTool.Id, 2, arcTool.ArcParam.StartPoint, arcTool2.ArcParam.StartPoint));
                        }
                        if (!arcTool.ArcParam.EndPoint.Equals(arcTool2.ArcParam.EndPoint))
                        {
                            list.Add(new UndoRedoNodeMove(arcTool.Id, 3, arcTool.ArcParam.EndPoint, arcTool2.ArcParam.EndPoint));
                        }
                    }
                }
                else
                {
                    if (!(list_0[i] is Arc3Tool) || !(list_1[i] is Arc3Tool))
                    {
                        continue;
                    }
                    Arc3Tool arc3Tool = list_0[i] as Arc3Tool;
                    Arc3Tool arc3Tool2 = list_1[i] as Arc3Tool;
                    if (arc3Tool != null && arc3Tool2 != null)
                    {
                        if (!arc3Tool.Arc3Param.P1.Equals(arc3Tool2.Arc3Param.P1))
                        {
                            list.Add(new UndoRedoNodeMove(arc3Tool.Id, 0, arc3Tool.Arc3Param.P1, arc3Tool2.Arc3Param.P1));
                        }
                        int int_ = (!arc3Tool.Arc3Param.IsArc2()) ? 1 : 2;
                        if (!arc3Tool.Arc3Param.P2.Equals(arc3Tool2.Arc3Param.P2))
                        {
                            list.Add(new UndoRedoNodeMove(arc3Tool.Id, int_, arc3Tool.Arc3Param.P2, arc3Tool2.Arc3Param.P2));
                        }
                        int int_2 = arc3Tool.Arc3Param.IsArc2() ? 1 : 2;
                        if (!arc3Tool.Arc3Param.P3.Equals(arc3Tool2.Arc3Param.P3))
                        {
                            list.Add(new UndoRedoNodeMove(arc3Tool.Id, int_2, arc3Tool.Arc3Param.P3, arc3Tool2.Arc3Param.P3));
                        }
                    }
                }
            }
            if (list.Count <= 0)
            {
                return null;
            }
            return new UndoRedoBunch(list);
        }

    }
}
