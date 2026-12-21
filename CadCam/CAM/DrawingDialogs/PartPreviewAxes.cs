using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Avalonia.Media;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal static class PartPreviewAxes
    {
        private static readonly SceneMesh Cube = CreateCube();

        internal static void Update(SceneSurface surface, Vector3 origin, Vector3 x, Vector3 y, Vector3 z,
            float diameter, Color center)
        {
            SceneMaterial material = SceneMaterial.Emissive(center);
            Matrix4x4 transform = Matrix4x4.CreateScale(diameter * 1.6f) * Matrix4x4.CreateTranslation(origin);
            surface.Meshes.Add(new SceneMeshInstance(Cube, transform, material, material));
            AddAxis(x, Color.FromRgb(219, 102, 120));
            AddAxis(y, Color.FromRgb(70, 164, 121));
            AddAxis(z, Color.FromRgb(89, 150, 220));

            void AddAxis(Vector3 tip, Color color)
            {
                surface.AddMesh(Arrow(origin, tip, diameter), new SceneMaterial(SceneMaterial.LinearRgb(color), default, default, 0));
            }
        }

        private static SceneMesh CreateCube()
        {
            Vector3[] positions = new Vector3[8];
            for (int i = 0; i < positions.Length; i++)
            {
                positions[i] = new Vector3((i & 1) == 0 ? -0.5f : 0.5f, (i & 2) == 0 ? -0.5f : 0.5f, (i & 4) == 0 ? -0.5f : 0.5f);
            }

            return new SceneMesh(positions, [], [0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6,
                0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5]);
        }

        private static SceneMesh Arrow(Vector3 origin, Vector3 tip, float diameter)
        {
            List<Vector3> positions = [];
            Vector3 direction = tip - origin;
            if (direction.LengthSquared() == 0 || diameter <= 0)
            {
                return new SceneMesh([], [], []);
            }

            float length = direction.Length();
            direction /= length;
            Vector3 other = Math.Abs(direction.Z) > 0.9 ? Vector3.UnitY : Vector3.UnitZ;
            Vector3 right = Vector3.Normalize(Vector3.Cross(other, direction));
            Vector3 up = Vector3.Cross(direction, right);
            Vector3 shoulder = tip - (direction * Math.Min(diameter * 3, length));
            const int segments = 36;
            for (int i = 0; i < segments; i++)
            {
                double angle = Math.Tau * i / segments;
                Vector3 radial = (((float)Math.Cos(angle) * right) + ((float)Math.Sin(angle) * up)) * (diameter / 2);
                double nextAngle = Math.Tau * (i + 1) / segments;
                Vector3 next = (((float)Math.Cos(nextAngle) * right) + ((float)Math.Sin(nextAngle) * up)) * (diameter / 2);
                Triangle(origin + radial, origin + next, shoulder + radial);
                Triangle(shoulder + radial, origin + next, shoulder + next);
                Triangle(shoulder + (2 * radial), shoulder + (2 * next), tip);
                Triangle(shoulder + radial, shoulder + next, shoulder + (2 * radial));
                Triangle(shoulder + (2 * radial), shoulder + next, shoulder + (2 * next));
            }
            return new SceneMesh([.. positions], [], [.. Enumerable.Range(0, positions.Count)]);

            void Triangle(Vector3 a, Vector3 b, Vector3 c)
            {
                positions.Add(a);
                positions.Add(b);
                positions.Add(c);
            }
        }
    }
}
