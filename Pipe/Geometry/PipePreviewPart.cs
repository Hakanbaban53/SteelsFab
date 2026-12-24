using System;
using System.Collections.Generic;
using System.Numerics;

namespace SteelsCAM.Pipe.Geometry
{
    internal sealed class PipePreviewPart
    {
        private const int Sides = 72;
        private readonly Vector3[] start;
        private readonly Vector3[]? end;
        private readonly Vector3[]? innerStart;
        private readonly Vector3[]? innerEnd;
        private readonly Vector3[]? normals;
        private readonly Vector3 startNormal;
        private readonly Vector3 endNormal;
        private readonly IReadOnlyList<PipeSurfaceQuad>? cutSurface;
        private readonly IReadOnlyList<Vector3[]>? cutEdges;
        private readonly IReadOnlyList<Vector3[]>? wireLines;
        private readonly IReadOnlyList<PipeSurfaceGuide>? surfaceGuides;
        private readonly bool sharedJoint;
        private readonly Vector3[]? opening;
        internal int SelectionKey { get; }
        internal int MaterialIndex { get; }

        internal PipePreviewPart(Vector3 start, Vector3 end, float startRadius, float endRadius,
            float thickness, int color, bool plate = false, Vector3? startPlane = null, Vector3? endPlane = null,
            Func<Vector3, Vector3>? attach = null, int selectionKey = -1, PipeCylinderShell? shell = null,
            bool sharedJoint = false, Func<Vector3, Vector3>? adjustEnd = null)
        {
            MaterialIndex = color;
            cutSurface = shell?.SurfaceQuads;
            cutEdges = shell?.OpeningEdges;
            wireLines = shell?.WireLines;
            this.sharedJoint = sharedJoint;
            SelectionKey = selectionKey < 0 ? color : selectionKey;
            Vector3 axis = Vector3.Normalize(end - start);
            Vector3 across = RadialBase(axis);
            Vector3 around = Vector3.Cross(axis, across);
            if (plate)
            {
                this.start = [ start - (across * startRadius), end - (across * endRadius),
                    end + (across * endRadius), start + (across * startRadius) ];
                startNormal = around;
                return;
            }

            this.start = Ring(start, startRadius, startPlane, attach);
            this.end = Ring(end, endRadius, endPlane, adjustEnd);
            startNormal = Outward(startPlane, -axis);
            endNormal = Outward(endPlane, axis);
            if (thickness > 0)
            {
                innerStart = Ring(start, Math.Max(0, startRadius - thickness), startPlane, attach);
                innerEnd = Ring(end, Math.Max(0, endRadius - thickness), endPlane, adjustEnd);
            }
            surfaceGuides = shell?.SurfaceGuides ?? CreateSurfaceGuides(this.start, this.end);
            float slope = (startRadius - endRadius) / (end - start).Length();
            normals = new Vector3[Sides];
            for (int i = 0; i < Sides; i++)
            {
                normals[i] = Vector3.Normalize(Radial(i) + (axis * slope));
            }

            Vector3 Radial(int index)
            {
                double angle = 2 * Math.PI * index / Sides;
                return (across * (float)Math.Cos(angle)) + (around * (float)Math.Sin(angle));
            }

            Vector3[] Ring(Vector3 center, float radius, Vector3? plane, Func<Vector3, Vector3>? adjust)
            {
                Vector3[] points = new Vector3[Sides];
                float divisor = plane.HasValue ? Vector3.Dot(axis, plane.Value) : 0;
                for (int i = 0; i < Sides; i++)
                {
                    Vector3 offset = Radial(i) * radius;
                    if (plane.HasValue && Math.Abs(divisor) > 1e-5f)
                    {
                        offset -= axis * (Vector3.Dot(offset, plane.Value) / divisor);
                    }

                    Vector3 point = center + offset;
                    points[i] = adjust is null ? point : adjust(point);
                }
                return points;
            }

            static Vector3 Outward(Vector3? plane, Vector3 fallback)
            {
                if (!plane.HasValue || plane.Value.LengthSquared() < 1e-8f)
                {
                    return fallback;
                }

                Vector3 normal = Vector3.Normalize(plane.Value);
                return Vector3.Dot(normal, fallback) >= 0 ? normal : -normal;
            }
        }

        internal static Vector3 RadialBase(Vector3 axis)
        {
            return Vector3.Normalize(Vector3.Cross(axis, Math.Abs(axis.Z) < .85f ? Vector3.UnitZ : Vector3.UnitY));
        }

        private PipePreviewPart(Vector3[] perimeter, Vector3[] opening, Vector3 normal)
        {
            start = perimeter;
            this.opening = opening;
            startNormal = normal;
        }

        private PipePreviewPart(Vector3[] perimeter, IReadOnlyList<PipeSurfaceQuad> surface,
            IReadOnlyList<Vector3[]> edges, int material)
        {
            start = perimeter;
            cutSurface = surface;
            cutEdges = edges;
            MaterialIndex = SelectionKey = material;
        }

        internal static PipePreviewPart OpenPlate(Vector3 start, Vector3 end, float halfWidth, int material,
            IReadOnlyList<PipePreviewBranch> branches)
        {
            PipePlateShell mesh = new(start, end, halfWidth, branches);
            return new PipePreviewPart(mesh.Perimeter, mesh.SurfaceQuads, mesh.OpeningEdges, material);
        }

        internal static PipePreviewPart SurfaceAround(PipePreviewPart pipe, Vector3 center, Vector3 normal)
        {
            Vector3[] opening = pipe.end ?? throw new InvalidOperationException("A flat plate has no opening to surround.");
            Vector3 across = Vector3.Normalize(opening[0] - center);
            Vector3 along = Vector3.Cross(normal, across);
            float extentX = 0;
            float extentY = 0;
            foreach (Vector3 point in opening)
            {
                extentX = Math.Max(extentX, Math.Abs(Vector3.Dot(point - center, across)));
                extentY = Math.Max(extentY, Math.Abs(Vector3.Dot(point - center, along)));
            }
            Vector3[] perimeter = new Vector3[Sides];
            for (int i = 0; i < Sides; i++)
            {
                Vector3 offset = opening[i] - center;
                float distance = Math.Max(Math.Abs(Vector3.Dot(offset, across)) / extentX,
                    Math.Abs(Vector3.Dot(offset, along)) / extentY);
                perimeter[i] = center + (offset * (1.5f / distance));
            }
            return new PipePreviewPart(perimeter, opening, normal);
        }

        internal IEnumerable<Vector3> Vertices
        {
            get
            {
                foreach (Vector3 point in start)
                {
                    yield return point;
                }

                if (end != null)
                {
                    foreach (Vector3 point in end)
                    {
                        yield return point;
                    }
                }
            }
        }

        internal IEnumerable<PipeSurfaceQuad> SurfaceQuads()
        {
            if (cutSurface != null)
            {
                foreach (PipeSurfaceQuad strip in cutSurface)
                {
                    yield return strip;
                }

                if (innerStart != null)
                {
                    foreach (PipeSurfaceQuad rim in EndRims())
                    {
                        yield return rim;
                    }
                }

                yield break;
            }
            if (opening != null)
            {
                for (int i = 0; i < Sides; i++)
                {
                    int next = (i + 1) % Sides;
                    yield return new PipeSurfaceQuad(start[i], opening[i], opening[next], start[next], startNormal, startNormal);
                }
                yield break;
            }
            if (end == null || normals == null)
            {
                yield return new PipeSurfaceQuad(start[0], start[1], start[2], start[3], startNormal, startNormal);
                yield break;
            }

            for (int i = 0; i < Sides; i++)
            {
                int next = (i + 1) % Sides;
                yield return new PipeSurfaceQuad(start[i], end[i], end[next], start[next], normals[i], normals[next]);
                if (innerStart != null && innerEnd != null)
                {
                    yield return new PipeSurfaceQuad(innerStart[i], innerEnd[i], innerEnd[next], innerStart[next], -normals[i], -normals[next], interior: true);
                }
            }
            if (innerStart != null)
            {
                foreach (PipeSurfaceQuad rim in EndRims())
                {
                    yield return rim;
                }
            }
        }

        private IEnumerable<PipeSurfaceQuad> EndRims()
        {
            if (end == null || innerStart == null || innerEnd == null)
            {
                yield break;
            }

            for (int i = 0; i < Sides; i++)
            {
                int next = (i + 1) % Sides;
                if (!sharedJoint)
                {
                    yield return new PipeSurfaceQuad(start[i], innerStart[i], innerStart[next], start[next], startNormal, startNormal);
                }

                yield return new PipeSurfaceQuad(end[i], innerEnd[i], innerEnd[next], end[next], endNormal, endNormal);
            }
        }

        internal IEnumerable<Vector3[]> RimLoops(bool includeInnerRims = true)
        {
            if (!sharedJoint)
            {
                yield return start;
            }

            if (opening != null)
            {
                yield return opening;
            }

            if (end != null)
            {
                yield return end;
            }

            if (innerStart != null && innerEnd != null && includeInnerRims)
            {
                if (!sharedJoint)
                {
                    yield return innerStart;
                }

                yield return innerEnd;
            }
        }

        internal IReadOnlyList<Vector3[]> OpeningEdges => cutEdges ?? [];

        internal IEnumerable<(Vector3 Start, Vector3 End)> WireSegments()
        {
            if (end == null)
            {
                yield break;
            }

            if (wireLines != null)
            {
                foreach (Vector3[] segment in wireLines)
                {
                    yield return (segment[0], segment[1]);
                }

                yield break;
            }

            for (int i = 0; i < Sides; i += Sides / 8)
            {
                yield return (start[i], end[i]);
            }
        }

        internal IReadOnlyList<PipeSurfaceGuide> SurfaceGuides => surfaceGuides ?? [];

        private static PipeSurfaceGuide[] CreateSurfaceGuides(Vector3[] start, Vector3[] end)
        {
            PipeSurfaceGuide[] guides = new PipeSurfaceGuide[4];
            for (int i = 0; i < guides.Length; i++)
            {
                int index = i * Sides / guides.Length;
                guides[i] = new PipeSurfaceGuide(start[index], end[index], i == 3);
            }
            return guides;
        }
    }

    internal readonly struct PipeSurfaceQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normalAB, Vector3 normalCD, bool interior = false)
    {
        internal readonly Vector3 A = a;
        internal readonly Vector3 B = b;
        internal readonly Vector3 C = c;
        internal readonly Vector3 D = d;
        internal readonly Vector3 NormalAB = normalAB;
        internal readonly Vector3 NormalCD = normalCD;
        internal readonly bool Interior = interior;
    }

    internal readonly struct PipeSurfaceGuide(Vector3 start, Vector3 end, bool reference)
    {
        internal readonly Vector3 Start = start;
        internal readonly Vector3 End = end;
        internal readonly bool Reference = reference;
    }
}
