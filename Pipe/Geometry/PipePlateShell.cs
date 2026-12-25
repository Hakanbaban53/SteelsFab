using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace SteelsFab.Pipe.Geometry
{
    internal sealed class PipePlateShell
    {
        private readonly List<PipeSurfaceQuad> surface = [];
        private readonly List<Vector3[]> edges = [];
        internal Vector3[] Perimeter { get; }
        internal IReadOnlyList<PipeSurfaceQuad> SurfaceQuads => surface;
        internal IReadOnlyList<Vector3[]> OpeningEdges => edges;

        // The connection geometry lies in XY. The receiving plate follows its
        // specified axis and spans the perpendicular width in Z.
        internal PipePlateShell(Vector3 start, Vector3 end, float halfWidth, IReadOnlyList<PipePreviewBranch> branches)
        {
            double length = (end - start).Length();
            Vector3 along = Vector3.Normalize(end - start);
            Vector3 normal = Vector3.Cross(Vector3.UnitZ, along);
            Perimeter = [Point(0, -halfWidth), Point(length, -halfWidth), Point(length, halfWidth), Point(0, halfWidth)];
            List<Opening> openings = [];
            foreach (PipePreviewBranch branch in branches)
            {
                float incidence = Vector3.Dot(branch.Axis, normal);
                if (Math.Abs(incidence) < 1e-5f)
                {
                    continue;
                }

                Vector3 offset = branch.Origin - start;
                double distance = -Vector3.Dot(offset, normal) / incidence;
                double station = Vector3.Dot(offset, along) + (Vector3.Dot(branch.Axis, along) * distance);
                openings.Add(new Opening(station, offset.Z, Math.Abs(incidence), Vector3.Dot(branch.Axis, along),
                    branch.Radius, distance, branch.Length));
            }

            openings.Sort((first, second) => first.Station.CompareTo(second.Station));
            double[] slices = [.. openings.SelectMany(OpeningSamples).Append(-halfWidth).Append(halfWidth).Distinct().OrderBy(value => value)];
            for (int i = 1; i < slices.Length; i++)
            {
                double before = slices[i - 1];
                double after = slices[i];
                double middle = (before + after) * .5;
                double startBefore = 0;
                double startAfter = 0;
                foreach (Opening opening in openings)
                {
                    if (!opening.HasSpan(middle, length))
                    {
                        continue;
                    }

                    (double Start, double End) = opening.SpanAt(before, length);
                    (double Start, double End) b = opening.SpanAt(after, length);
                    AddStrip(Start, b.Start);
                    startBefore = Math.Max(startBefore, End);
                    startAfter = Math.Max(startAfter, b.End);
                }
                AddStrip(length, length);

                void AddStrip(double nextBefore, double nextAfter)
                {
                    double endBefore = Math.Max(startBefore, nextBefore);
                    double endAfter = Math.Max(startAfter, nextAfter);
                    if (endBefore <= startBefore && endAfter <= startAfter)
                    {
                        return;
                    }

                    Vector3 a = Point(startBefore, before);
                    Vector3 b = Point(endBefore, before);
                    Vector3 c = Point(endAfter, after);
                    Vector3 d = Point(startAfter, after);
                    surface.Add(new PipeSurfaceQuad(b, a, d, c, normal, normal));
                    if (startBefore > 0 || startAfter > 0)
                    {
                        edges.Add([a, d]);
                    }

                    if (endBefore < length || endAfter < length)
                    {
                        edges.Add([b, c]);
                    }
                }
            }

            IEnumerable<double> OpeningSamples(Opening opening)
            {
                const int steps = 72;
                for (int i = 0; i <= steps; i++)
                {
                    double slice = opening.Side + (opening.Radius * Math.Cos(Math.PI * i / steps));
                    if (slice > -halfWidth && slice < halfWidth)
                    {
                        yield return slice;
                    }
                }
            }

            Vector3 Point(double x, double z)
            {
                return start + (along * (float)x) + (Vector3.UnitZ * (float)z);
            }
        }

        private sealed class Opening(double station, double side, double incidence, double alignment, double radius,
            double centerDistance, double branchLength)
        {
            internal double Station => station;
            internal double Side => side;
            internal double Radius => radius;

            internal bool HasSpan(double slice, double plateLength)
            {
                if (Math.Abs(slice - side) >= radius)
                {
                    return false;
                }

                (double Start, double End) = SpanAt(slice, plateLength);
                return Start < End;
            }

            internal (double Start, double End) SpanAt(double slice, double plateLength)
            {
                double radial = slice - side;
                double half = Math.Sqrt(Math.Max(0, (radius * radius) - (radial * radial))) / incidence;
                double low = station - half;
                double high = station + half;
                if (Math.Abs(alignment) > 1e-6)
                {
                    double near = station - (centerDistance / alignment);
                    double far = station + ((branchLength - centerDistance) / alignment);
                    low = Math.Max(low, Math.Min(near, far));
                    high = Math.Min(high, Math.Max(near, far));
                }
                else if (centerDistance < 0 || centerDistance > branchLength)
                {
                    high = low = station;
                }
                low = Math.Max(0, Math.Min(plateLength, low));
                return (low, Math.Max(low, Math.Min(plateLength, high)));
            }
        }
    }
}
