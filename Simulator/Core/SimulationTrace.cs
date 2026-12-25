using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using Vector = Avalonia.Vector;

namespace SteelsFab.Simulator.Core
{
    internal static class SimulationTrace
    {
        internal static SceneMesh BuildPiercingMesh(UnitPoint center, Vector offset, double traceHeight,
            double unitsPerMillimeter, double kerf, double width)
        {
            UnitPoint[] ring = CircleHelper.SampleCircle(center, .75 * kerf, 120);
            Array.Resize(ref ring, ring.Length + 1);
            ring[^1] = ring[0];
            // The marker overlaps the entry cut. Give its triangles a separate depth.
            return BuildMesh([ring], offset, traceHeight + (.02 * unitsPerMillimeter), width);
        }

        internal static SceneMesh BuildMesh(IEnumerable<UnitPoint[]> paths, Vector offset, double height, double width, double fraction = 1)
        {
            return ToMesh(BuildGeometry(paths, offset, width, fraction), height);
        }

        // Slices of one motion share the same corner as the complete motion, even
        // when the preceding nonzero segment is outside the slice.
        internal static SceneMesh BuildPathSlice(UnitPoint[] path, Vector offset, double height, double width,
            int firstSegment, double limit)
        {
            return ToMesh(BuildGeometry([path], offset, width, 0, firstSegment, limit), height);
        }

        private static SceneMesh ToMesh((List<Point> Positions, List<int> Triangles) geometry, double height)
        {
            (List<Point> positions, List<int> triangles) = geometry;
            Vector3[] vertices = new Vector3[positions.Count];
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = new Vector3((float)positions[i].X, (float)positions[i].Y, (float)height);
            }

            return new SceneMesh(vertices, [], [.. triangles]);
        }

        internal static (List<Point> Positions, List<int> Triangles) BuildGeometry(
            IEnumerable<UnitPoint[]> paths, Vector offset, double width, double fraction)
        {
            return BuildGeometry(paths, offset, width, fraction, 0, null);
        }

        private static (List<Point> Positions, List<int> Triangles) BuildGeometry(
            IEnumerable<UnitPoint[]> paths, Vector offset, double width, double fraction, int firstSegment, double? sliceLimit)
        {
            List<Point> positions = [];
            List<int> triangles = [];
            Point previousEnd = default;
            int lastPair = -1;
            fraction = Math.Clamp(fraction, 0, 1);
            foreach (UnitPoint[] path in paths)
            {
                if (path.Length < 2)
                {
                    continue;
                }

                double limit = sliceLimit ?? ((path.Length - 1) * fraction);
                if (firstSegment > 0 && firstSegment < limit)
                {
                    for (int index = firstSegment - 1; index >= 0; index--)
                    {
                        Point end = Project(path[index + 1]);
                        Vector direction = end - Project(path[index]);
                        if (direction.SquaredLength < 1e-16)
                        {
                            continue;
                        }

                        Vector normal = Normal(direction);
                        lastPair = positions.Count;
                        previousEnd = end;
                        positions.Add(end + normal);
                        positions.Add(end - normal);
                        break;
                    }
                }
                int firstPair = positions.Count;
                for (int segment = firstSegment; segment < limit; segment++)
                {
                    Point start = Project(path[segment]);
                    Point end = Project(path[segment + 1]);
                    Vector direction = end - start;
                    if (direction.SquaredLength < 1e-16)
                    {
                        continue;
                    }

                    if (segment + 1 > limit)
                    {
                        end = start + (direction * (limit - segment));
                    }

                    Vector normal = Normal(direction);
                    int index = positions.Count;
                    positions.Add(start + normal);
                    positions.Add(start - normal);
                    positions.Add(end + normal);
                    positions.Add(end - normal);
                    AddQuad(index, index + 1, index + 2, index + 3);
                    Vector gap = previousEnd - start;
                    if (lastPair >= 0 && gap.SquaredLength < 1e-12)
                    {
                        AddQuad(lastPair, lastPair + 1, index, index + 1);
                    }

                    lastPair = index + 2;
                    previousEnd = end;
                }
                if (lastPair > firstPair + 2 && fraction == 1 && Project(path[0]) == previousEnd)
                {
                    AddQuad(lastPair, lastPair + 1, firstPair, firstPair + 1);
                }
            }
            return (positions, triangles);

            Point Project(UnitPoint point)
            {
                return new Point(point.X, point.Y) + offset;
            }

            Vector Normal(Vector direction)
            {
                return new Vector(-direction.Y, direction.X) * (width * 0.5 / direction.Length);
            }

            void AddQuad(int a, int b, int c, int d)
            {
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
                triangles.Add(b);
                triangles.Add(d);
                triangles.Add(c);
            }
        }
    }
}
