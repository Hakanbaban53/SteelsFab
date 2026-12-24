using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Common.PolygonManipulation;
using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam.Shared.Graphics.Geometry
{
    internal static class FPSimplifyHelper
    {
        public static List<PolyLineTool> Simplify(IReadOnlyList<PolyLineTool> list0, float float0)
        {
            List<PolyLineTool> list = [];
            System.ArgumentNullException.ThrowIfNull(list0);
            foreach (PolyLineTool item in list0)
            {
                Vertices vertices =
                [
                    .. item.PolyLineParam.PolylinePoints.ConvertAll(unitPoint_0 => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)),
                ];
                Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, float0);
                list.Add(PolyLineTool.GetPolyLine([.. vertices2.ConvertAll(vector2_0 => new UnitPoint(vector2_0.X, vector2_0.Y))]));
            }
            return list;
        }

        public static IEnumerable<UnitPoint> Simplify(List<UnitPoint> list0, float float0)
        {
            System.ArgumentNullException.ThrowIfNull(list0);
            Vertices vertices =
            [
                .. list0.ConvertAll(unitPoint_0 => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)),
            ];
            Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, float0);
            return vertices2.ConvertAll(vector2_0 => new UnitPoint(vector2_0.X, vector2_0.Y));
        }

        public static PolyLineTool Simplify(List<IDrawObject> list0, float float0)
        {
            Vertices vertices_0 = [];
            System.ArgumentNullException.ThrowIfNull(list0);
            list0.ForEach(idrawObject_0 =>
            {
                vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll(unitPoint_0 => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
            });
            Vertices vertices = SimplifyTools.DouglasPeuckerSimplify(vertices_0, float0);
            return PolyLineTool.GetPolyLine([.. vertices.ConvertAll(vector2_0 => new UnitPoint(vector2_0.X, vector2_0.Y))]);
        }

        public static CloseShapeTool? Simplify(CloseShapeTool closeShapeTool0, float float0)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> list2 = [];
            System.ArgumentNullException.ThrowIfNull(closeShapeTool0);
            foreach (IDrawObject drawingObject in closeShapeTool0.CloseShapeParam.DrawingObjects)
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
                else if (drawingObject is ArcTool or CurveTool)
                {
                    if (list2.Count > 0)
                    {
                        list.Add(Simplify(list2, float0));
                    }
                    list.Add(drawingObject);
                    list2.Clear();
                }
            }
            return CloseShapeTool.CreateCloseShapeFromShapes(list);
        }

    }
}
