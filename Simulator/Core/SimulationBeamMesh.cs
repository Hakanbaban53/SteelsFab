using System;
using System.Numerics;

namespace SteelsCAM.Simulator.Core
{
    internal static class SimulationBeamMesh
    {
        internal static (Vector3[] Positions, int[] Triangles) Create()
        {
            const int sections = 36;
            Vector3[] vertices = new Vector3[sections * 2];
            int[] triangles = new int[sections * 6];
            for (int section = 0; section < sections; section++)
            {
                double angle = Math.Tau * section / sections;
                float x = (float)(Math.Cos(angle) / 2);
                float z = (float)(Math.Sin(angle) / 2);
                int lower = section * 2;
                int upper = lower + 1;
                int nextLower = (lower + 2) % vertices.Length;
                int nextUpper = nextLower + 1;
                vertices[lower] = new Vector3(x, -1, z);
                vertices[upper] = new Vector3(x, 0, z);

                int index = section * 6;
                triangles[index] = lower;
                triangles[index + 1] = upper;
                triangles[index + 2] = nextLower;
                triangles[index + 3] = nextLower;
                triangles[index + 4] = upper;
                triangles[index + 5] = nextUpper;
            }
            return (vertices, triangles);
        }
    }
}
