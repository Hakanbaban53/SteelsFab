using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Point = Avalonia.Point;
using System.Numerics;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using NetTopologySuite;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using NetTopologySuite.Triangulate.Polygon;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static class Surface3DHelper
    {
        public class Surface3DHelperData
        {
            [field: CompilerGenerated]
            public Surface OuterSurface
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<Surface> InnerSurfaces
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double ZValue
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public Surface3DHelperData()
            {
                InnerSurfaces = [];
                OuterSurface = new Surface();
                ZValue = 0.0;
            }

            public Surface3DHelperData(List<Point> list1, List<List<Point>> list2, double double1)
            {
                Action<List<Point>>? action = null;
                InnerSurfaces = [];
                OuterSurface = new Surface();
                OuterSurface.SetPoints(list1);
                action = list_3 =>
                {
                    InnerSurfaces.Add(Surface.Create(list_3));
                };
                ArgumentNullException.ThrowIfNull(list2);
                list2.ForEach(action);
                ZValue = double1;
            }
        }

        public class Surface
        {
            [field: CompilerGenerated]
            public List<Point> Points
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public Surface()
            {
                Points = [];
            }

            public Surface(List<Point> list1)
            {
                Points = list1;
            }

            public void SetPoints(List<Point> list1)
            {
                Points = list1;
            }

            public static Surface Create(List<Point> list1)
            {
                return new Surface(list1);
            }
        }

        internal static SceneMesh? CreateSurface(Surface3DHelperData surface3DHelperData_0)
        {
            try
            {
                GeometryFactory factory = NtsGeometryServices.Instance.CreateGeometryFactory();
                LinearRing shell = CreateRing(factory, surface3DHelperData_0.OuterSurface.Points);
                List<LinearRing> holes = [];
                foreach (Surface innerSurface in surface3DHelperData_0.InnerSurfaces)
                {
                    if (innerSurface.Points.Count == 0)
                    {
                        break;
                    }
                    holes.Add(CreateRing(factory, innerSurface.Points));
                }
                Polygon polygon = factory.CreatePolygon(shell, [.. holes]);
                Geometry triangles = ConstrainedDelaunayTriangulator.Triangulate(polygon);

                float z = (float)surface3DHelperData_0.ZValue;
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
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return null;
            }
        }

        private static LinearRing CreateRing(GeometryFactory factory, List<Point> points)
        {
            Coordinate[] coordinates = new Coordinate[points.Count + 1];
            for (int i = 0; i < points.Count; i++)
            {
                coordinates[i] = new Coordinate(points[i].X, points[i].Y);
            }
            coordinates[points.Count] = coordinates[0].Copy();
            return factory.CreateLinearRing(coordinates);
        }
    }
}
