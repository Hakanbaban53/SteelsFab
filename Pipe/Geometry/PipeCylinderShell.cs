using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace SteelsFab.Pipe.Geometry
{
    internal readonly struct PipePreviewBranch(Vector3 origin, Vector3 axis, float length, float radius, float wall, int material, int key)
    {
        internal readonly Vector3 Origin = origin;
        internal readonly Vector3 Axis = axis;
        internal readonly float Length = length;
        internal readonly float Radius = radius;
        internal readonly float Wall = wall;
        internal readonly int Material = material;
        internal readonly int Key = key;
    }

    internal sealed class PipeCylinderShell
    {
        private readonly List<PipeSurfaceQuad> surfaces = [];
        private readonly List<Vector3[]> openingEdges = [];
        private readonly List<Vector3[]> wireLines = [];
        private readonly List<PipeSurfaceGuide> surfaceGuides = [];
        internal IReadOnlyList<PipeSurfaceGuide> SurfaceGuides => surfaceGuides;
        internal IReadOnlyList<PipeSurfaceQuad> SurfaceQuads => surfaces;
        internal IReadOnlyList<Vector3[]> OpeningEdges => openingEdges;
        internal IReadOnlyList<Vector3[]> WireLines => wireLines;

        internal PipeCylinderShell(Vector3 start, Vector3 end, float radius, float wall,
            IReadOnlyList<PipePreviewBranch> branches, bool crossing, Func<Vector3, float>? firstStation = null,
            Func<Vector3, float>? lastStation = null)
        {
            Vector3 axis = Vector3.Normalize(end - start);
            float length = (end - start).Length();
            Vector3 across = PipePreviewPart.RadialBase(axis);
            Vector3 around = Vector3.Cross(axis, across);
            AddLayer(radius, interior: false);
            if (wall > 0)
            {
                AddLayer(radius - wall, interior: true);
            }

            void AddLayer(double layerRadius, bool interior)
            {
                List<Opening> cuts = [];
                foreach (PipePreviewBranch branch in branches)
                {
                    Vector3 direction = Vector3.Normalize(branch.Axis);
                    float alignment = Vector3.Dot(axis, direction);
                    Vector3 lateral = direction - (axis * alignment);
                    float sine = lateral.Length();
                    if (sine < 1e-5f)
                    {
                        continue;
                    }

                    Vector3 facing = lateral / sine;
                    cuts.Add(new Opening(start, axis, across, around, layerRadius, branch, facing, sine, alignment, crossing));
                    if (crossing)
                    {
                        cuts.Add(new Opening(start, axis, across, around, layerRadius, branch, -facing, -sine, alignment, true));
                    }
                }

                const int subdivisions = 360;
                double[] divisions = [.. Enumerable.Range(0, subdivisions + 1).Select(i => RadialVesselCut.Revolution * i / subdivisions)
                    .Concat(cuts.SelectMany(cut => cut.AngularSamples()))
                    .Distinct().OrderBy(angle => angle)];
                List<(Opening Cut, double Start)> active = new(cuts.Count);
                for (int i = 1; i < divisions.Length; i++)
                {
                    double before = divisions[i - 1];
                    double after = divisions[i];
                    double middle = (before + after) * .5;
                    if (after - before < 1e-9)
                    {
                        continue;
                    }

                    active.Clear();
                    foreach (Opening cut in cuts)
                    {
                        if (cut.TryGetStart(middle, length, out double station))
                        {
                            active.Add((cut, station));
                        }
                    }
                    active.Sort((left, right) => left.Start.CompareTo(right.Start));
                    Vector3 radialBefore = (across * (float)Math.Cos(before)) + (around * (float)Math.Sin(before));
                    Vector3 radialAfter = (across * (float)Math.Cos(after)) + (around * (float)Math.Sin(after));
                    double previousBefore = firstStation?.Invoke(start + (radialBefore * (float)layerRadius)) ?? 0;
                    double previousAfter = firstStation?.Invoke(start + (radialAfter * (float)layerRadius)) ?? 0;
                    double limitBefore = lastStation?.Invoke(start + (radialBefore * (float)layerRadius)) ?? length;
                    double limitAfter = lastStation?.Invoke(start + (radialAfter * (float)layerRadius)) ?? length;
                    foreach ((Opening cut, double _) in active)
                    {
                        (double Start, double End) = cut.SpanAt(before, length);
                        (double Start, double End) right = cut.SpanAt(after, length);
                        AddStrip(Start, right.Start);
                        previousBefore = Math.Max(previousBefore, End);
                        previousAfter = Math.Max(previousAfter, right.End);
                    }
                    AddStrip(limitBefore, limitAfter);

                    void AddStrip(double nextBefore, double nextAfter)
                    {
                        double endBefore = Math.Min(limitBefore, Math.Max(previousBefore, nextBefore));
                        double endAfter = Math.Min(limitAfter, Math.Max(previousAfter, nextAfter));
                        if (endBefore <= previousBefore && endAfter <= previousAfter)
                        {
                            return;
                        }

                        Vector3 a = Point(endBefore, radialBefore);
                        Vector3 b = Point(Math.Min(previousBefore, limitBefore), radialBefore);
                        Vector3 c = Point(Math.Min(previousAfter, limitAfter), radialAfter);
                        Vector3 d = Point(endAfter, radialAfter);
                        if (interior)
                        {
                            surfaces.Add(new PipeSurfaceQuad(b, a, d, c, -radialBefore, -radialAfter, interior: true));
                        }
                        else
                        {
                            surfaces.Add(new PipeSurfaceQuad(a, b, c, d, radialBefore, radialAfter));
                        }

                        if (!interior && Math.Abs(Math.IEEERemainder(before, Math.PI / 4)) < 1e-9 && endBefore > previousBefore)
                        {
                            wireLines.Add([a, b]);
                            if (Math.Abs(Math.IEEERemainder(before, Math.PI / 2)) < 1e-9)
                            {
                                surfaceGuides.Add(new PipeSurfaceGuide(a, b, Math.Abs(before - (Math.PI * 1.5)) < 1e-9));
                            }
                        }
                        if (previousBefore > 0 || previousAfter > 0)
                        {
                            openingEdges.Add([b, c]);
                        }

                        if (endBefore < limitBefore || endAfter < limitAfter)
                        {
                            openingEdges.Add([a, d]);
                        }
                    }
                }

                Vector3 Point(double station, Vector3 radial)
                {
                    return start + (axis * (float)station) + (radial * (float)layerRadius);
                }
            }
        }

        private sealed class Opening
        {
            private readonly double radius;
            private readonly double branchRadius;
            private readonly double branchLength;
            private readonly double station;
            private readonly double slope;
            private readonly double halfScale;
            private readonly double offset;
            private readonly double azimuth;
            private readonly double from;
            private readonly double to;
            private readonly double alignment;
            private readonly double endDistanceAtOrigin;
            private readonly double radialProjection;
            private readonly bool limitByLength;

            internal Opening(Vector3 start, Vector3 axis, Vector3 across, Vector3 around, double radius,
                PipePreviewBranch branch, Vector3 facing, double signedSine, double alignment, bool limitByLength)
            {
                this.radius = radius;
                this.alignment = alignment;
                this.limitByLength = limitByLength;
                branchRadius = branch.Radius;
                branchLength = branch.Length;
                radialProjection = signedSine;
                Vector3 delta = branch.Origin - start;
                slope = alignment / signedSine;
                station = Vector3.Dot(delta, axis) - (Vector3.Dot(delta, facing) * slope);
                halfScale = 1 / Math.Abs(signedSine);
                offset = Vector3.Dot(delta, Vector3.Cross(axis, facing));
                azimuth = Math.Atan2(Vector3.Dot(facing, around), Vector3.Dot(facing, across));
                endDistanceAtOrigin = -Vector3.Dot(delta, Vector3.Normalize(branch.Axis));
                from = Math.Asin(Clamp((offset - branchRadius) / radius, -1, 1));
                to = Math.Asin(Clamp((offset + branchRadius) / radius, -1, 1));
            }

            internal IEnumerable<double> AngularSamples()
            {
                if (from == to)
                {
                    yield break;
                }

                const int subdivisions = 36;
                for (int i = 0; i <= subdivisions; i++)
                {
                    yield return RadialVesselCut.Normalize(azimuth + from + ((to - from) * i / subdivisions));
                }
            }

            internal bool TryGetStart(double angle, double bodyLength, out double start)
            {
                double relative = RelativeAngle(angle);
                start = 0;
                if (relative <= from || relative >= to)
                {
                    return false;
                }

                (double Start, double End) = SpanAt(angle, bodyLength);
                start = Start;
                return End > Start;
            }

            internal (double Start, double End) SpanAt(double angle, double bodyLength)
            {
                double relative = Clamp(RelativeAngle(angle), from, to);
                double radial = radius * Math.Cos(relative);
                double sideways = (radius * Math.Sin(relative)) - offset;
                double middle = station + (radial * slope);
                double half = Math.Sqrt(Math.Max(0, (branchRadius * branchRadius) - (sideways * sideways))) * halfScale;
                double low = middle - half;
                double high = middle + half;
                if (limitByLength)
                {
                    double axial = endDistanceAtOrigin + (radial * radialProjection);
                    if (Math.Abs(alignment) > 1e-6)
                    {
                        double near = -axial / alignment;
                        double far = (branchLength - axial) / alignment;
                        low = Math.Max(low, Math.Min(near, far));
                        high = Math.Min(high, Math.Max(near, far));
                    }
                    else if (axial < 0 || axial > branchLength)
                    {
                        high = low = middle;
                    }
                }
                low = Clamp(low, 0, bodyLength);
                high = Clamp(high, 0, bodyLength);
                return (low, Math.Max(low, high));
            }

            private double RelativeAngle(double angle)
            {
                return Math.IEEERemainder(angle - azimuth, RadialVesselCut.Revolution);
            }
        }

        private static double Clamp(double value, double minimum, double maximum)
        {
            return Math.Min(maximum, Math.Max(minimum, value));
        }
    }
}
