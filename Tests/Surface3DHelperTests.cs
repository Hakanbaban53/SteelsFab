using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Surface3 d helper tests.</summary>
    public sealed class Surface3DHelperTests
    {
        /// <summary>Square with hole covers exactly the material area.</summary>
        [Fact]
        public void SquareWithHoleCoversExactlyTheMaterialArea()
        {
            SceneMesh? mesh = Surface3DHelper.CreateSurface(
                Square(0, 0, 100),
                [Square(40, 40, 20)],
                elevation: 7);

            Assert.NotNull(mesh);
            Assert.Equal(9600, TotalArea(mesh), 6);
            Assert.All(mesh.Vertices, vertex => Assert.Equal(7f, vertex.Z));
            Assert.DoesNotContain(mesh.Triangles, index => index < 0 || index >= mesh.Vertices.Length);
        }

        /// <summary>Concave plate with two holes covers exactly the material area.</summary>
        [Fact]
        public void ConcavePlateWithTwoHolesCoversExactlyTheMaterialArea()
        {
            List<Point> lShape =
            [
                new(0, 0), new(200, 0), new(200, 80), new(80, 80), new(80, 200), new(0, 200)
            ];

            SceneMesh? mesh = Surface3DHelper.CreateSurface(lShape, [Square(10, 10, 30), Square(120, 20, 40)], elevation: 0);

            Assert.NotNull(mesh);
            double expected = (200 * 80) + (80 * 120) - (30 * 30) - (40 * 40);
            Assert.Equal(expected, TotalArea(mesh), 6);
            AssertNoTriangleCoversHoleCentre(mesh, new Vector2(25, 25), new Vector2(140, 40));
        }

        /// <summary>Every triangle faces the same way as the drawing.</summary>
        [Fact]
        public void EveryTriangleFacesTheSameWayAsTheDrawing()
        {
            SceneMesh? mesh = Surface3DHelper.CreateSurface(Square(0, 0, 100), [Square(40, 40, 20)], elevation: 0);

            Assert.NotNull(mesh);
            for (int i = 0; i < mesh.Triangles.Length; i += 3)
            {
                Vector3 a = mesh.Vertices[mesh.Triangles[i]];
                Vector3 b = mesh.Vertices[mesh.Triangles[i + 1]];
                Vector3 c = mesh.Vertices[mesh.Triangles[i + 2]];
                float signedArea = ((b.X - a.X) * (c.Y - a.Y)) - ((c.X - a.X) * (b.Y - a.Y));
                Assert.True(signedArea > 0, $"Triangle {i / 3} is not counter-clockwise");
            }
        }

        /// <summary>Plate without holes is triangulated.</summary>
        [Fact]
        public void PlateWithoutHolesIsTriangulated()
        {
            SceneMesh? mesh = Surface3DHelper.CreateSurface(Square(5, 5, 50), [], elevation: 0);

            Assert.NotNull(mesh);
            Assert.Equal(2500, TotalArea(mesh), 6);
        }

        /// <summary>A contour with only two distinct points does not produce a mesh.</summary>
        [Fact]
        public void AContourWithOnlyTwoDistinctPointsDoesNotProduceAMesh()
        {
            Point first = new(0, 0);
            Point second = new(2, 0);
            Assert.Null(Surface3DHelper.CreateSurface([first, first, second, second, first], [], 0));
        }

        private static List<Point> Square(double x, double y, double size)
        {
            return [new(x, y), new(x + size, y), new(x + size, y + size), new(x, y + size)];
        }

        private static double TotalArea(SceneMesh mesh)
        {
            double area = 0;
            for (int i = 0; i < mesh.Triangles.Length; i += 3)
            {
                Vector3 a = mesh.Vertices[mesh.Triangles[i]];
                Vector3 b = mesh.Vertices[mesh.Triangles[i + 1]];
                Vector3 c = mesh.Vertices[mesh.Triangles[i + 2]];
                area += Math.Abs(((b.X - a.X) * (c.Y - a.Y)) - ((c.X - a.X) * (b.Y - a.Y))) / 2.0;
            }
            return area;
        }

        private static void AssertNoTriangleCoversHoleCentre(SceneMesh mesh, params Vector2[] centres)
        {
            for (int i = 0; i < mesh.Triangles.Length; i += 3)
            {
                Vector3 a = mesh.Vertices[mesh.Triangles[i]];
                Vector3 b = mesh.Vertices[mesh.Triangles[i + 1]];
                Vector3 c = mesh.Vertices[mesh.Triangles[i + 2]];
                foreach (Vector2 p in centres)
                {
                    Assert.False(Contains(a, b, c, p), $"Triangle {i / 3} covers the hole at {p}");
                }
            }
        }

        private static bool Contains(Vector3 a, Vector3 b, Vector3 c, Vector2 p)
        {
            static float Side(Vector2 p1, Vector3 p2, Vector3 p3)
            {
                return ((p1.X - p3.X) * (p2.Y - p3.Y)) - ((p2.X - p3.X) * (p1.Y - p3.Y));
            }

            float d1 = Side(p, a, b);
            float d2 = Side(p, b, c);
            float d3 = Side(p, c, a);
            bool negative = d1 < 0 || d2 < 0 || d3 < 0;
            bool positive = d1 > 0 || d2 > 0 || d3 > 0;
            return !(negative && positive);
        }
    }
}
