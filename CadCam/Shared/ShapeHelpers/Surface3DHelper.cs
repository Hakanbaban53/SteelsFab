using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Point = Avalonia.Point;
using System.Numerics;
using SteelsCAM.CadCam.Scene3D;
using NetTopologySuite;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using NetTopologySuite.Triangulate.Polygon;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class Surface3DHelper
    {
        public class Surface3DHelperData
        {
            [CompilerGenerated]
            private Surface surface_0;

            [CompilerGenerated]
            private List<Surface> list_0;

            [CompilerGenerated]
            private double double_0;

            public Surface OuterSurface
            {
                [CompilerGenerated]
                get
                {
                    return surface_0;
                }
                [CompilerGenerated]
                set
                {
                    surface_0 = value;
                }
            }

            public List<Surface> InnerSurfaces
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public double ZValue
            {
                [CompilerGenerated]
                get
                {
                    return double_0;
                }
                [CompilerGenerated]
                set
                {
                    double_0 = value;
                }
            }

            public Surface3DHelperData()
            {
                InnerSurfaces = new List<Surface>();
                OuterSurface = new Surface();
                ZValue = 0.0;
            }

            public Surface3DHelperData(List<Point> list_1, List<List<Point>> list_2, double double_1)
            {
                Action<List<Point>> action = null;
                InnerSurfaces = new List<Surface>();
                OuterSurface = new Surface();
                OuterSurface.SetPoints(list_1);
                action = (List<Point> list_3) =>
                {
                    InnerSurfaces.Add(Surface.Create(list_3));
                };
                list_2.ForEach(action);
                ZValue = double_1;
            }
        }

        public class Surface
        {
            [CompilerGenerated]
            private List<Point> list_0;

            public List<Point> Points
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public Surface()
            {
                Points = new List<Point>();
            }

            public Surface(List<Point> list_1)
            {
                Points = list_1;
            }

            public void SetPoints(List<Point> list_1)
            {
                Points = list_1;
            }

            public static Surface Create(List<Point> list_1)
            {
                return new Surface(list_1);
            }
        }

        internal SceneMesh CreateSurface(Surface3DHelperData surface3DHelperData_0)
        {
            try
            {
                GeometryFactory factory = NtsGeometryServices.Instance.CreateGeometryFactory();
                LinearRing shell = CreateRing(factory, surface3DHelperData_0.OuterSurface.Points);
                List<LinearRing> holes = new();
                foreach (Surface innerSurface in surface3DHelperData_0.InnerSurfaces)
                {
                    if (innerSurface.Points.Count == 0)
                    {
                        break;
                    }
                    holes.Add(CreateRing(factory, innerSurface.Points));
                }
                Polygon polygon = factory.CreatePolygon(shell, holes.ToArray());
                Geometry triangles = ConstrainedDelaunayTriangulator.Triangulate(polygon);

                float z = (float)surface3DHelperData_0.ZValue;
                List<Vector3> positions = new();
                Dictionary<(double X, double Y), int> vertexIndices = new();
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
                return new SceneMesh(positions.ToArray(), [], indices.ToArray());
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
