using System;
using System.Collections.Generic;
using System.Numerics;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;

namespace SteelsCAM.Simulator.Core
{
    internal static class SimulationSheetMesh
    {
        internal enum Face { Front, Back, Left, Right, Top, Bottom }

        internal readonly record struct Vertex(double X, double Y, double Z);

        internal static IReadOnlyList<int> Indices { get; } = Array.AsReadOnly([2, 1, 0, 0, 3, 2]);

        internal static SceneMesh Create(double width, double height, double thickness)
        {
            Face[] faces = Enum.GetValues<Face>();
            Vector3[] vertices = new Vector3[4 * faces.Length];
            Vector3[] normals = new Vector3[vertices.Length];
            int[] triangles = new int[Indices.Count * faces.Length];
            for (int faceIndex = 0; faceIndex < faces.Length; faceIndex++)
            {
                (Vertex[] positions, Vertex normal) = CreateFace(width, height, thickness, faces[faceIndex]);
                int start = faceIndex * positions.Length;
                for (int i = 0; i < positions.Length; i++)
                {
                    Vertex position = positions[i];
                    vertices[start + i] = new Vector3((float)position.X, (float)position.Y, (float)position.Z);
                    normals[start + i] = new Vector3((float)normal.X, (float)normal.Y, (float)normal.Z);
                }
                for (int i = 0; i < Indices.Count; i++)
                {
                    triangles[(faceIndex * Indices.Count) + i] = start + Indices[i];
                }
            }
            return new SceneMesh(vertices, normals, triangles);
        }

        internal static (Vertex[] Positions, Vertex Normal) CreateFace(double width, double height, double thickness, Face face)
        {
            double x = width / 2;
            double y = height / 2;
            double z = thickness / 2;
            return face switch
            {
                Face.Front => ([new(x, y, -z), new(x, -y, -z), new(x, -y, z), new(x, y, z)], new(1, 0, 0)),
                Face.Back => ([new(-x, -y, -z), new(-x, y, -z), new(-x, y, z), new(-x, -y, z)], new(-1, 0, 0)),
                Face.Left => ([new(x, -y, -z), new(-x, -y, -z), new(-x, -y, z), new(x, -y, z)], new(0, -1, 0)),
                Face.Right => ([new(-x, y, -z), new(x, y, -z), new(x, y, z), new(-x, y, z)], new(0, 1, 0)),
                Face.Top => ([new(x, -y, z), new(-x, -y, z), new(-x, y, z), new(x, y, z)], new(0, 0, 1)),
                Face.Bottom => ([new(-x, -y, -z), new(x, -y, -z), new(x, y, -z), new(-x, y, -z)], new(0, 0, -1)),
                _ => throw new ArgumentOutOfRangeException(nameof(face))
            };
        }
    }
}
