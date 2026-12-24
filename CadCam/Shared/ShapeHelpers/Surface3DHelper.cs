using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using Point = Avalonia.Point;
using System.Numerics;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using NetTopologySuite;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using NetTopologySuite.Triangulate.Polygon;

namespace SteelsCAM.CadCam.Shared.ShapeHelpers
{
    internal static class Surface3DHelper
    {
        internal static SceneMesh? CreateSurface(IReadOnlyList<Point> outer,
            IReadOnlyList<IReadOnlyList<Point>> holes, double elevation)
        {
            try
            {
                GeometryFactory factory = NtsGeometryServices.Instance.CreateGeometryFactory();
                LinearRing? shell = CreateRing(factory, outer);
                if (shell == null)
                {
                    return null;
                }
                List<LinearRing> holeRings = [];
                foreach (IReadOnlyList<Point> inner in holes)
                {
                    if (inner.Count == 0)
                    {
                        break;
                    }
                    LinearRing? hole = CreateRing(factory, inner);
                    if (hole == null)
                    {
                        return null;
                    }
                    holeRings.Add(hole);
                }
                Polygon polygon = factory.CreatePolygon(shell, [.. holeRings]);
                Geometry triangles = ConstrainedDelaunayTriangulator.Triangulate(polygon);

                float z = (float)elevation;
                List<Vector3> positions = [];
                Dictionary<(double X, double Y), int> vertexIndices = [];
                List<int> indices = new(triangles.NumGeometries * 3);
                for (int i = 0; i < triangles.NumGeometries; i++)
                {
                    Coordinate[] corners = triangles.GetGeometryN(i).Coordinates;
                    if (Orientation.Index(corners[0], corners[1], corners[2]) == OrientationIndex.Clockwise)
                    {
                        (corners[1], corners[2]) = (corners[2], corners[1]);
                    }
                    for (int corner = 0; corner < 3; corner++)
                    {
                        (double X, double Y) key = (corners[corner].X, corners[corner].Y);
                        if (!vertexIndices.TryGetValue(key, out int index))
                        {
                            index = positions.Count;
                            vertexIndices.Add(key, index);
                            positions.Add(new Vector3((float)key.X, (float)key.Y, z));
                        }
                        indices.Add(index);
                    }
                }
                return new SceneMesh([.. positions], [], [.. indices]);
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or TopologyException)
            {
                ExceptionHelper.LogError(exception);
                return null;
            }
        }

        private static LinearRing? CreateRing(GeometryFactory factory, IReadOnlyList<Point> points)
        {
            CoordinateList coordinates = new(points.Count + 1);
            foreach (Point point in points)
            {
                _ = coordinates.Add(new Coordinate(point.X, point.Y), allowRepeated: false);
            }
            coordinates.CloseRing();
            return coordinates.Count < 4 ? null : factory.CreateLinearRing(coordinates.ToCoordinateArray());
        }
    }
}
