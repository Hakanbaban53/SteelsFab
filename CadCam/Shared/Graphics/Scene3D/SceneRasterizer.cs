using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Avalonia;

namespace SteelsCAM.CadCam.Shared.Graphics.Scene3D
{
    internal sealed record SceneMesh(Vector3[] Vertices, Vector3[] Normals, int[] Triangles,
        Vector3[]? QuadFacingNormals = null);

    internal readonly record struct SceneMaterial(Vector3 Diffuse, Vector3 Emission, Vector3 Specular, float Shininess,
        float PipeBrightness = 0)
    {
        internal static SceneMaterial Emissive(Avalonia.Media.Color color)
        {
            return new(default, LinearRgb(color), default, 0);
        }

        internal static Vector3 LinearRgb(Avalonia.Media.Color color)
        {
            return new Vector3(ToLinear(color.R), ToLinear(color.G), ToLinear(color.B));

            static float ToLinear(byte component)
            {
                float value = component / 255f;
                return value <= 0.04045f ? value / 12.92f : MathF.Pow((value + 0.055f) / 1.055f, 2.4f);
            }
        }
    }

    internal readonly record struct SceneMeshInstance(SceneMesh Mesh, Matrix4x4 Transform,
        SceneMaterial? Front, SceneMaterial? Back, bool IncludeInFit = true, bool RetainBuffer = false,
        object? DynamicBufferOwner = null);

    internal readonly record struct SceneLight(Vector3 Direction, Vector3 Color);

    internal sealed class SceneRasterizer
    {
        private const int SamplesPerPixel = 4;
        private float[] depthBuffer = [];
        private uint[] colorBuffer = [];

        internal void ReleaseBuffers()
        {
            depthBuffer = [];
            colorBuffer = [];
        }

        internal void Draw(int width, int height, int stride, Span<uint> pixels, ViewportProjection projection,
            IReadOnlyList<SceneMeshInstance> meshes, IReadOnlyList<SceneLight> lights, Vector3 ambient)
        {
            int sampleCount = checked(width * height * SamplesPerPixel);
            if (depthBuffer.Length < sampleCount)
            {
                depthBuffer = new float[sampleCount];
                colorBuffer = new uint[sampleCount];
            }
            Span<float> depths = depthBuffer.AsSpan(0, sampleCount);
            Span<uint> colors = colorBuffer.AsSpan(0, sampleCount);
            depths.Fill(float.NegativeInfinity);
            colors.Clear();
            pixels.Clear();

            foreach (SceneMeshInstance instance in meshes)
            {
                DrawMesh(width, height, colors, depths, projection, instance, lights, ambient);
            }

            int sample = 0;
            for (int y = 0; y < height; y++)
            {
                Span<uint> row = pixels.Slice(y * stride, width);
                for (int x = 0; x < width; x++, sample += SamplesPerPixel)
                {
                    row[x] = Resolve(colors[sample], colors[sample + 1], colors[sample + 2], colors[sample + 3]);
                }
            }
        }

        private static uint Resolve(uint a, uint b, uint c, uint d)
        {
            if (a == b && a == c && a == d)
            {
                return a;
            }

            // Each sample is already premultiplied, including the transparent background.
            const uint mask = 0x00ff00ff;
            uint rb = (((a & mask) + (b & mask) + (c & mask) + (d & mask) + 0x00020002) >> 2) & mask;
            uint ag = ((((a >> 8) & mask) + ((b >> 8) & mask) + ((c >> 8) & mask) + ((d >> 8) & mask) + 0x00020002) >> 2) & mask;
            return rb | (ag << 8);
        }

        private static void DrawMesh(int width, int height, Span<uint> pixels, Span<float> depths,
            ViewportProjection projection, SceneMeshInstance instance, IReadOnlyList<SceneLight> lights, Vector3 ambient)
        {
            SceneMesh mesh = instance.Mesh;
            Matrix4x4 matrix = instance.Transform;
            bool hasInverse = Matrix4x4.Invert(matrix, out Matrix4x4 inverse);
            bool vertexNormals = mesh.Normals.Length == mesh.Vertices.Length && hasInverse;
            Matrix4x4 normalMatrix = Matrix4x4.Transpose(inverse);
            Span<ClipVertex> polygon = stackalloc ClipVertex[6];
            Span<ClipVertex> clipped = stackalloc ClipVertex[6];

            for (int index = 2; index < mesh.Triangles.Length; index += 3)
            {
                int i0 = mesh.Triangles[index - 2];
                int i1 = mesh.Triangles[index - 1];
                int i2 = mesh.Triangles[index];
                Vector3 a = Vector3.Transform(mesh.Vertices[i0], matrix);
                Vector3 b = Vector3.Transform(mesh.Vertices[i1], matrix);
                Vector3 c = Vector3.Transform(mesh.Vertices[i2], matrix);
                Vector3 normal = Vector3.Cross(b - a, c - a);
                if (normal.LengthSquared() <= 0)
                {
                    continue;
                }

                Vector3 view = projection.DirectionToCamera(a);
                bool front = Vector3.Dot(view, normal) > 0;
                if ((front ? instance.Front : instance.Back) is not SceneMaterial surface)
                {
                    continue;
                }

                Vector3 aView = projection.ViewPoint(a);
                Vector3 bView = projection.ViewPoint(b);
                Vector3 cView = projection.ViewPoint(c);
                if (aView.Z < projection.NearPlane && bView.Z < projection.NearPlane && cView.Z < projection.NearPlane)
                {
                    continue;
                }

                float side = front ? 1 : -1;
                normal = Vector3.Normalize(normal) * side;
                polygon[0] = new ClipVertex(aView, ColorAt(a, i0));
                polygon[1] = new ClipVertex(bView, ColorAt(b, i1));
                polygon[2] = new ClipVertex(cView, ColorAt(c, i2));
                uint solidColor = polygon[0].Color == polygon[1].Color && polygon[0].Color == polygon[2].Color
                    ? Bgra(polygon[0].Color) : 0;

                int count = Clip(polygon[..3], clipped, projection.NearPlane, near: true);
                if (count < 3)
                {
                    continue;
                }

                ReadOnlySpan<ClipVertex> visible = clipped[..count];
                if (float.IsFinite(projection.FarPlane))
                {
                    count = Clip(visible, polygon, projection.FarPlane, near: false);
                    visible = polygon[..count];
                }
                if (count < 3)
                {
                    continue;
                }

                ScreenVertex first = ScreenVertex.From(visible[0], projection);
                ScreenVertex second = ScreenVertex.From(visible[1], projection);
                for (int i = 2; i < count; i++)
                {
                    ScreenVertex third = ScreenVertex.From(visible[i], projection);
                    DrawTriangle(width, height, pixels, depths, first, second, third, projection.Perspective, solidColor);
                    second = third;
                }

                Vector3 ColorAt(Vector3 position, int vertexIndex)
                {
                    Vector3 n = vertexNormals ? Vector3.TransformNormal(mesh.Normals[vertexIndex], normalMatrix) * side : normal;
                    if (vertexNormals)
                    {
                        n = n.LengthSquared() > 0 ? Vector3.Normalize(n) : normal;
                    }

                    return Shade(surface, n, projection.DirectionToCamera(position), lights, ambient);
                }
            }
        }

        private static Vector3 Shade(SceneMaterial surface, Vector3 normal, Vector3 toCamera,
            IReadOnlyList<SceneLight> lights, Vector3 ambient)
        {
            Vector3 diffuse = ambient;
            Vector3 specular = Vector3.Zero;
            bool hasSpecular = surface.Shininess > 0 && surface.Specular != Vector3.Zero;
            if (hasSpecular)
            {
                toCamera = Vector3.Normalize(toCamera);
            }

            foreach (SceneLight light in lights)
            {
                float intensity = Vector3.Dot(normal, light.Direction);
                if (intensity <= 0)
                {
                    continue;
                }

                diffuse += light.Color * intensity;
                if (hasSpecular)
                {
                    Vector3 halfway = Vector3.Normalize(light.Direction + toCamera);
                    float highlight = MathF.Max(0, Vector3.Dot(normal, halfway));
                    specular += light.Color * MathF.Pow(highlight, surface.Shininess);
                }
            }

            return Vector3.Min((surface.Diffuse * diffuse) + surface.Emission + (surface.Specular * specular), Vector3.One);
        }

        private static int Clip(ReadOnlySpan<ClipVertex> input, Span<ClipVertex> output, float plane, bool near)
        {
            int count = 0;
            ClipVertex previous = input[^1];
            bool previousInside = near ? previous.Position.Z >= plane : previous.Position.Z <= plane;
            foreach (ClipVertex current in input)
            {
                bool currentInside = near ? current.Position.Z >= plane : current.Position.Z <= plane;
                if (currentInside != previousInside)
                {
                    ClipVertex inside = currentInside ? current : previous;
                    ClipVertex outside = currentInside ? previous : current;
                    float fraction = (plane - outside.Position.Z) / (inside.Position.Z - outside.Position.Z);
                    Vector3 position = Vector3.Lerp(outside.Position, inside.Position, fraction);
                    position.Z = plane;
                    output[count++] = new ClipVertex(position, Vector3.Lerp(outside.Color, inside.Color, fraction));
                }
                if (currentInside)
                {
                    output[count++] = current;
                }

                previous = current;
                previousInside = currentInside;
            }
            return count;
        }

        private static void DrawTriangle(int width, int height, Span<uint> colors, Span<float> depths,
            ScreenVertex a, ScreenVertex b, ScreenVertex c, bool perspective, uint solidColor)
        {
            double area = new TriangleEdge(a, b).At(c.X, c.Y);
            if (!double.IsFinite(area) || Math.Abs(area) < 1e-5)
            {
                return;
            }

            if (area < 0)
            {
                (b, c) = (c, b);
                area = -area;
            }

            int left = (int)Math.Clamp(Math.Floor(Math.Min(a.X, Math.Min(b.X, c.X))), 0, width);
            int right = (int)Math.Clamp(Math.Floor(Math.Max(a.X, Math.Max(b.X, c.X))), -1, width - 1);
            int top = (int)Math.Clamp(Math.Floor(Math.Min(a.Y, Math.Min(b.Y, c.Y))), 0, height);
            int bottom = (int)Math.Clamp(Math.Floor(Math.Max(a.Y, Math.Max(b.Y, c.Y))), -1, height - 1);
            if (left > right || top > bottom)
            {
                return;
            }

            TriangleEdge bc = new(b, c);
            TriangleEdge ca = new(c, a);
            TriangleEdge ab = new(a, b);
            ReadOnlySpan<(double X, double Y)> offsets = [(.375, .125), (.875, .375), (.125, .625), (.625, .875)];
            Span<(double A, double B, double C, double Depth)> samples = stackalloc (double, double, double, double)[SamplesPerPixel];
            double invArea = 1 / area;
            for (int i = 0; i < SamplesPerPixel; i++)
            {
                (double x, double y) = offsets[i];
                double wa = (bc.X * x) + (bc.Y * y);
                double wb = (ca.X * x) + (ca.Y * y);
                double wc = (ab.X * x) + (ab.Y * y);
                samples[i] = (wa, wb, wc, ((wa * a.Depth) + (wb * b.Depth) + (wc * c.Depth)) * invArea);
            }
            double minA = Minimum(bc);
            double minB = Minimum(ca);
            double minC = Minimum(ab);
            double maxA = Maximum(bc);
            double maxB = Maximum(ca);
            double maxC = Maximum(ab);
            bool vectorizeSolidPixels = Vector128.IsHardwareAccelerated && solidColor != 0;
            Vector128<uint> solidSamples = Vector128.Create(solidColor);
            Vector128<double> depthOffsetsLow = Vector128.Create(samples[0].Depth, samples[1].Depth);
            Vector128<double> depthOffsetsHigh = Vector128.Create(samples[2].Depth, samples[3].Depth);
            ref uint firstColor = ref MemoryMarshal.GetReference(colors);
            ref float firstDepth = ref MemoryMarshal.GetReference(depths);

            for (int y = top; y <= bottom; y++)
            {
                double wa = bc.At(left, y);
                double wb = ca.At(left, y);
                double wc = ab.At(left, y);
                int destination = ((y * width) + left) * SamplesPerPixel;
                for (int x = left; x <= right; x++, destination += SamplesPerPixel, wa += bc.X, wb += ca.X, wc += ab.X)
                {
                    if (wa + maxA < 0 || wb + maxB < 0 || wc + maxC < 0)
                    {
                        continue;
                    }

                    bool full = wa + minA > 0 && wb + minB > 0 && wc + minC > 0;
                    double depthAtCorner = ((wa * a.Depth) + (wb * b.Depth) + (wc * c.Depth)) * invArea;
                    if (vectorizeSolidPixels && full)
                    {
                        Vector128<double> corner = Vector128.Create(depthAtCorner);
                        Vector128<float> candidate = Vector128.Narrow(corner + depthOffsetsLow, corner + depthOffsetsHigh);
                        nuint offset = (nuint)destination;
                        Vector128<float> oldDepth = Vector128.LoadUnsafe(ref firstDepth, offset);
                        Vector128<float> pass = ~Vector128.LessThanOrEqual(candidate, oldDepth);
                        if (pass.AsUInt32() != Vector128<uint>.Zero)
                        {
                            Vector128<uint> oldColor = Vector128.LoadUnsafe(ref firstColor, offset);
                            Vector128.ConditionalSelect(pass, candidate, oldDepth).StoreUnsafe(ref firstDepth, offset);
                            Vector128.ConditionalSelect(pass.AsUInt32(), solidSamples, oldColor).StoreUnsafe(ref firstColor, offset);
                        }
                        continue;
                    }

                    uint pixel = solidColor;
                    for (int i = 0; i < SamplesPerPixel; i++)
                    {
                        (double A, double B, double C, double Depth) = samples[i];
                        float depth = (float)(depthAtCorner + Depth);
                        int index = destination + i;
                        if (depth <= depths[index])
                        {
                            continue;
                        }

                        if (!full && !(bc.Contains(wa + A) && ca.Contains(wb + B) && ab.Contains(wc + C)))
                        {
                            continue;
                        }

                        depths[index] = depth;
                        if (pixel == 0)
                        {
                            double offsetA = full ? (bc.X + bc.Y) / 2 : A;
                            double offsetB = full ? (ca.X + ca.Y) / 2 : B;
                            double offsetC = full ? (ab.X + ab.Y) / 2 : C;
                            double denominator = perspective
                                ? ((wa + offsetA) * a.Depth) + ((wb + offsetB) * b.Depth) + ((wc + offsetC) * c.Depth) : area;
                            Vector3 rgb = ((float)((wa + offsetA) / denominator) * a.Color)
                                + ((float)((wb + offsetB) / denominator) * b.Color) + ((float)((wc + offsetC) / denominator) * c.Color);
                            colors[index] = Bgra(rgb);
                            if (full)
                            {
                                pixel = colors[index];
                            }
                        }
                        else
                        {
                            colors[index] = pixel;
                        }
                    }
                }
            }

            static double Minimum(TriangleEdge edge)
            {
                return Math.Min(0, edge.X) + Math.Min(0, edge.Y);
            }

            static double Maximum(TriangleEdge edge)
            {
                return Math.Max(0, edge.X) + Math.Max(0, edge.Y);
            }
        }

        // Opposing edges have opposite coefficients, so adjacent triangles share a consistent edge.
        private readonly record struct TriangleEdge(double X, double Y, double Constant, bool Inclusive)
        {
            internal TriangleEdge(ScreenVertex start, ScreenVertex end) : this(start.Y - end.Y, end.X - start.X,
                (start.X * end.Y) - (end.X * start.Y), start.Y > end.Y || (start.Y == end.Y && start.X < end.X))
            { }

            internal double At(double x, double y)
            {
                return (X * x) + (Y * y) + Constant;
            }

            internal bool Contains(double value)
            {
                return value > 0 || (value == 0 && Inclusive);
            }
        }

        private static uint Bgra(Vector3 color)
        {
            return 0xff000000u | (ToSrgb(color.X) << 16) | (ToSrgb(color.Y) << 8) | ToSrgb(color.Z);
        }

        private static uint ToSrgb(float value)
        {
            value = Math.Clamp(value, 0, 1);
            float srgb = value <= 0.0031308f ? 12.92f * value : (1.055f * MathF.Pow(value, 1f / 2.4f)) - 0.055f;
            return (uint)((srgb * 255) + 0.5f);
        }

        private readonly record struct ClipVertex(Vector3 Position, Vector3 Color);

        private readonly record struct ScreenVertex(double X, double Y, float Depth, Vector3 Color)
        {
            internal static ScreenVertex From(ClipVertex vertex, ViewportProjection projection)
            {
                Point point = projection.ProjectView(vertex.Position);
                float depth = projection.Perspective ? 1 / vertex.Position.Z : -vertex.Position.Z;
                return new ScreenVertex(point.X, point.Y, depth,
                    projection.Perspective ? vertex.Color * depth : vertex.Color);
            }
        }
    }
}
