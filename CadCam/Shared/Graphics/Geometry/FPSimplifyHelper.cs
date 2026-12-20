using System.Collections.Generic;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Common.PolygonManipulation;
using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam.CAMHelper
{
    public class FPSimplifyHelper
    {
        public static List<PolyLineTool> Simplify(List<PolyLineTool> list_0, float float_0)
        {
            List<PolyLineTool> list = new();
            foreach (PolyLineTool item in list_0)
            {
                Vertices vertices = new();
                vertices.AddRange(item.PolyLineParam.PolylinePoints.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
                Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, float_0);
                list.Add(PolyLineTool.GetPolyLine(vertices2.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray()));
            }
            return list;
        }

        public static IEnumerable<UnitPoint> Simplify(List<UnitPoint> list_0, float float_0)
        {
            Vertices vertices = new();
            vertices.AddRange(list_0.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
            Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, float_0);
            return vertices2.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
        }

        public static PolyLineTool Simplify(List<IDrawObject> list_0, float float_0)
        {
            Vertices vertices_0 = new();
            list_0.ForEach((IDrawObject idrawObject_0) =>
            {
                vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
            });
            Vertices vertices = SimplifyTools.DouglasPeuckerSimplify(vertices_0, float_0);
            return PolyLineTool.GetPolyLine(vertices.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray());
        }

        public static CloseShapeTool Simplify(CloseShapeTool closeShapeTool_0, float float_0)
        {
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject is CircleTool)
                {
                    continue;
                }
                if (drawingObject is LineTool)
                {
                    list2.Add(drawingObject);
                }
                else if (drawingObject is PolyLineTool)
                {
                    list2.Add(drawingObject);
                }
                else if (drawingObject is ArcTool || drawingObject is CurveTool)
                {
                    if (list2.Count > 0)
                    {
                        list.Add(Simplify(list2, float_0));
                    }
                    list.Add(drawingObject);
                    list2.Clear();
                }
            }
            return CloseShapeTool.CreateCloseShapeFromShapes(list);
        }

    }
}
