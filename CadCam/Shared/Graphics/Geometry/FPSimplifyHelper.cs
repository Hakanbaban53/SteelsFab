using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Common.PolygonManipulation;
using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    internal static class FPSimplifyHelper
    {
        public static List<PolyLineTool> Simplify(IReadOnlyList<PolyLineTool> polyLines, float float0)
        {
            List<PolyLineTool> list = [];
            System.ArgumentNullException.ThrowIfNull(polyLines);
            foreach (PolyLineTool item in polyLines)
            {
                Vertices vertices =
                [
                    .. item.PolyLineParam.PolylinePoints.ConvertAll(unitPoint => new Vector2((float)unitPoint.XWhole, (float)unitPoint.YWhole)),
                ];
                Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, float0);
                list.Add(PolyLineTool.GetPolyLine([.. vertices2.ConvertAll(vector2_0 => new UnitPoint(vector2_0.X, vector2_0.Y))]));
            }
            return list;
        }

        public static IEnumerable<UnitPoint> Simplify(List<UnitPoint> unitPoints, float simplifyTolerance)
        {
            System.ArgumentNullException.ThrowIfNull(unitPoints);
            Vertices vertices =
            [
                .. unitPoints.ConvertAll(unitPoint => new Vector2((float)unitPoint.XWhole, (float)unitPoint.YWhole)),
            ];
            Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, simplifyTolerance);
            return vertices2.ConvertAll(vector2_0 => new UnitPoint(vector2_0.X, vector2_0.Y));
        }

        public static PolyLineTool Simplify(List<IDrawObject> drawObjects, float float0)
        {
            Vertices otherVertices = [];
            System.ArgumentNullException.ThrowIfNull(drawObjects);
            drawObjects.ForEach(drawObject =>
            {
                otherVertices.AddRange(drawObject.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll(unitPoint => new Vector2((float)unitPoint.XWhole, (float)unitPoint.YWhole)));
            });
            Vertices vertices = SimplifyTools.DouglasPeuckerSimplify(otherVertices, float0);
            return PolyLineTool.GetPolyLine([.. vertices.ConvertAll(vector2_0 => new UnitPoint(vector2_0.X, vector2_0.Y))]);
        }

        public static CloseShapeTool? Simplify(CloseShapeTool closeShape, float float0)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            System.ArgumentNullException.ThrowIfNull(closeShape);
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject is CircleTool)
                {
                    continue;
                }
                if (drawingObject is LineTool)
                {
                    drawObjects.Add(drawingObject);
                }
                else if (drawingObject is PolyLineTool)
                {
                    drawObjects.Add(drawingObject);
                }
                else if (drawingObject is ArcTool or CurveTool)
                {
                    if (drawObjects.Count > 0)
                    {
                        list.Add(Simplify(drawObjects, float0));
                    }
                    list.Add(drawingObject);
                    drawObjects.Clear();
                }
            }
            return CloseShapeTool.CreateCloseShapeFromShapes(list);
        }

    }
}
