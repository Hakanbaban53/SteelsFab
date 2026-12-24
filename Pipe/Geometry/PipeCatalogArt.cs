using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;

namespace SteelsCAM.Pipe.Geometry
{
    internal static class PipeCatalogArt
    {
        internal static PipePreviewPart[] Drawing(int template)
        {
            return PipeTemplateModel.Build(template, PipeDrawingDefaults.Dimensions(template),
                template == 9 ? PipeDrawingDefaults.VesselBranches() : [],
                []);
        }

        internal const int Width = 480;
        internal const int Height = 248;
        internal const float IsometricElevation = 24;
        internal const float IsometricAzimuth = 32;

        internal static int[] Render(PipePreviewPart[] model, bool dark)
        {
            return Draw(new Raster(Width, Height), model, dark, Camera(IsometricElevation, IsometricAzimuth));
        }

        internal static (Vector3 Right, Vector3 Up, Vector3 Eye) Camera(double inclination, double rotation)
        {
            double elevation = inclination * Math.PI / 180;
            double azimuth = rotation * Math.PI / 180;
            float cosA = (float)Math.Cos(azimuth);
            float sinA = (float)Math.Sin(azimuth);
            float cosE = (float)Math.Cos(elevation);
            float sinE = (float)Math.Sin(elevation);
            return (new Vector3(cosA, 0, sinA), new Vector3(sinA * sinE, cosE, -cosA * sinE),
                new Vector3(-sinA * cosE, sinE, cosA * cosE));
        }

        internal static Vector3 PreviewLight((Vector3 Right, Vector3 Up, Vector3 Eye) camera)
        {
            return Vector3.Normalize((-.45f * camera.Right) + (.75f * camera.Up) + camera.Eye);
        }

        internal readonly record struct PreviewLines(Color Outline, Color Edge, Color Guide, Color Reference, Color ReferenceOutline, float Dpi)
        {
            internal float GuideWidth => Dpi;
            internal float EdgeWidth(bool highlighted)
            {
                return (highlighted ? 2.5f : 1.35f) * Dpi;
            }
        }

        internal static Matrix4x4 FitProjection(IReadOnlyList<PipePreviewPart> model,
            (Vector3 Right, Vector3 Up, Vector3 Eye) camera, int width, int height, float zoom = 1,
            float panX = 0, float panY = 0, (Vector3 Center, float Radius)? assembly = null,
            float horizontalMargin = 86, float verticalMargin = 34)
        {
            (Vector3 right, Vector3 up, Vector3 eye) = camera;
            float scale;
            Vector2 center;
            if (assembly is { } frame)
            {
                center = ToView(frame.Center);
                int size = Math.Min(width, height);
                scale = Math.Max(1, size - (2 * Math.Min(22, size / 8))) / (2 * frame.Radius) * zoom;
            }
            else
            {
                Vector2[] points = [.. model.SelectMany(part => part.Vertices).Select(ToView)];
                float minX = points.Min(point => point.X);
                float maxX = points.Max(point => point.X);
                float minY = points.Min(point => point.Y);
                float maxY = points.Max(point => point.Y);
                scale = Math.Min(Math.Max(1, width - horizontalMargin) / Math.Max(1e-7f, maxX - minX),
                    Math.Max(1, height - verticalMargin) / Math.Max(1e-7f, maxY - minY)) * zoom;
                center = new Vector2((maxX + minX) / 2, (maxY + minY) / 2);
            }

            return new Matrix4x4(
                right.X * scale, -up.X * scale, eye.X * scale, 0,
                right.Y * scale, -up.Y * scale, eye.Y * scale, 0,
                right.Z * scale, -up.Z * scale, eye.Z * scale, 0,
                (width * .5f) + panX - (center.X * scale), (height * .5f) + panY + (center.Y * scale), 0, 1);

            Vector2 ToView(Vector3 point)
            {
                return new(Vector3.Dot(right, point), Vector3.Dot(up, point));
            }
        }

        internal static int[] Draw(Raster renderer, IReadOnlyList<PipePreviewPart> model, bool dark,
            (Vector3 Right, Vector3 Up, Vector3 Eye) camera, float zoom = 1, float panX = 0, float panY = 0,
            int selected = -1, bool wireframe = false, bool guides = false,
            (Vector3 Center, float Radius)? assembly = null, PreviewLines? preview = null, Matrix4x4? projection = null)
        {
            renderer.Clear();
            Vector3 eye = camera.Eye;
            Vector3 light = preview.HasValue ? PreviewLight(camera) : Vector3.Normalize(new Vector3(-.45f, .8f, .75f));
            Vector3 half = Vector3.Normalize(light + eye);
            if (model.Count == 0)
            {
                return renderer.Pixels;
            }

            Matrix4x4 transform = projection ?? FitProjection(model, camera, renderer.Width, renderer.Height, zoom, panX, panY, assembly);

            // Resolve which surface is in front at each pixel. The order of the
            // parts is immaterial, including at saddles and overlapping cutouts.
            foreach (PipePreviewPart part in model)
            {
                if (wireframe)
                {
                    break;
                }

                Color metal = Metal(part.MaterialIndex, dark);
                Vector3 material = new(metal.R, metal.G, metal.B);
                foreach (PipeSurfaceQuad quad in part.SurfaceQuads())
                {
                    bool back = Vector3.Dot(quad.NormalAB + quad.NormalCD, eye) < 0;
                    float brightness = quad.Interior || back ? .56f : 1f;
                    Vector3 shadeAB = Shade(material, back ? -quad.NormalAB : quad.NormalAB, brightness);
                    Vector3 shadeCD = Shade(material, back ? -quad.NormalCD : quad.NormalCD, brightness);
                    Vector3 a = Project(quad.A);
                    Vector3 b = Project(quad.B);
                    Vector3 c = Project(quad.C);
                    Vector3 d = Project(quad.D);
                    renderer.Fill(a, b, c, shadeAB, shadeAB, shadeCD);
                    renderer.Fill(a, c, d, shadeAB, shadeCD, shadeCD);
                }
            }

            foreach (PipePreviewPart part in model)
            {
                Color metal = Metal(part.MaterialIndex, dark);
                bool highlighted = selected >= 0 && part.SelectionKey == selected;
                int rim = preview is { } palette
                    ? (highlighted ? palette.Outline : wireframe ? metal : palette.Edge).ToArgb()
                    : Pack(new Vector3(metal.R, metal.G, metal.B) * (dark ? .88f : .66f));
                float thickness = preview?.EdgeWidth(highlighted) ?? (highlighted ? 2.5f : 1.35f);
                foreach (Vector3[] loop in part.RimLoops(!preview.HasValue || wireframe || highlighted))
                {
                    Vector3 previous = Project(loop[^1]);
                    foreach (Vector3 point in loop)
                    {
                        Vector3 next = Project(point);
                        renderer.Stroke(previous, next, rim, thickness);
                        previous = next;
                    }
                }
                foreach (Vector3[] edge in part.OpeningEdges)
                {
                    renderer.Stroke(Project(edge[0]), Project(edge[1]), rim, thickness);
                }

                if (wireframe)
                {
                    foreach ((Vector3 start, Vector3 end) in part.WireSegments())
                    {
                        renderer.Stroke(Project(start), Project(end), rim, thickness);
                    }
                }
            }
            if (guides && !wireframe && preview is { } guidePalette)
            {
                float dpi = guidePalette.GuideWidth;
                foreach (PipeSurfaceGuide guide in model.SelectMany(part => part.SurfaceGuides))
                {
                    Vector3 start = Project(guide.Start);
                    Vector3 end = Project(guide.End);
                    if (guide.Reference)
                    {
                        renderer.Stroke(start, end, guidePalette.ReferenceOutline.ToArgb(), 2 * dpi, dpi);
                        renderer.Stroke(start, end, guidePalette.Reference.ToArgb(), dpi, dpi);
                    }
                    else
                    {
                        renderer.Stroke(start, end, guidePalette.Guide.ToArgb(), dpi);
                    }
                }
            }
            return renderer.Pixels;

            Vector3 Project(Vector3 point)
            {
                return Vector3.Transform(point, transform);
            }

            Vector3 Shade(Vector3 material, Vector3 normal, float brightness)
            {
                float diffuse = Math.Max(0, Vector3.Dot(normal, light));
                float reflection = (float)Math.Pow(Math.Max(0, Vector3.Dot(normal, half)), 20);
                return ((material * (.48f + (diffuse * .62f))) + new Vector3(reflection * 54)) * brightness;
            }
        }

        internal static Color Metal(int index, bool dark)
        {
            return index switch
            {
                1 => dark ? Color.FromArgb(105, 177, 220) : Color.FromArgb(60, 125, 172),
                2 => dark ? Color.FromArgb(111, 189, 171) : Color.FromArgb(53, 132, 118),
                3 => dark ? Color.FromArgb(226, 171, 118) : Color.FromArgb(169, 107, 56),
                4 => dark ? Color.FromArgb(177, 160, 209) : Color.FromArgb(119, 102, 158),
                _ => dark ? Color.FromArgb(163, 188, 213) : Color.FromArgb(99, 133, 161)
            };
        }

        private static int Pack(Vector3 color)
        {
            return unchecked((int)0xff000000) | (Channel(color.X) << 16) | (Channel(color.Y) << 8) | Channel(color.Z);
        }

        private static int Channel(float value)
        {
            return Math.Min(255, Math.Max(0, (int)value));
        }

        internal sealed class Raster
        {
            private readonly float[] depth;

            internal Raster(int width, int height)
            {
                Width = width;
                Height = height;
                depth = new float[checked(width * height)];
                Pixels = new int[depth.Length];
            }

            internal int Width { get; }
            internal int Height { get; }
            internal int[] Pixels { get; }

            internal void Clear()
            {
                Array.Fill(depth, float.NegativeInfinity);
                Array.Clear(Pixels);
            }

            internal void Fill(Vector3 a, Vector3 b, Vector3 c, Vector3 shadeA, Vector3 shadeB, Vector3 shadeC)
            {
                Vector3 ab = b - a;
                Vector3 ac = c - a;
                float area = (ab.X * ac.Y) - (ab.Y * ac.X);
                if (Math.Abs(area) < 1e-5f)
                {
                    return;
                }

                int left = Math.Max(0, (int)Math.Floor(Math.Min(a.X, Math.Min(b.X, c.X))));
                int right = Math.Min(Width - 1, (int)Math.Ceiling(Math.Max(a.X, Math.Max(b.X, c.X))));
                int top = Math.Max(0, (int)Math.Floor(Math.Min(a.Y, Math.Min(b.Y, c.Y))));
                int bottom = Math.Min(Height - 1, (int)Math.Ceiling(Math.Max(a.Y, Math.Max(b.Y, c.Y))));
                float invArea = 1 / area;
                Vector3 shadeAB = shadeB - shadeA;
                Vector3 shadeAC = shadeC - shadeA;
                for (int y = top; y <= bottom; y++)
                {
                    float dy = y + .5f - a.Y;
                    int index = (y * Width) + left;
                    for (int x = left; x <= right; x++, index++)
                    {
                        float dx = x + .5f - a.X;
                        float u = ((dx * ac.Y) - (dy * ac.X)) * invArea;
                        float v = ((ab.X * dy) - (ab.Y * dx)) * invArea;
                        if (u < -1e-5f || v < -1e-5f || u + v > 1.00001f)
                        {
                            continue;
                        }

                        float z = a.Z + (u * ab.Z) + (v * ac.Z);
                        if (z <= depth[index])
                        {
                            continue;
                        }

                        depth[index] = z;
                        Pixels[index] = Pack(shadeA + (u * shadeAB) + (v * shadeAC));
                    }
                }
            }

            internal void Stroke(Vector3 a, Vector3 b, int color, float thickness, float dashScale = 0)
            {
                Vector3 delta = b - a;
                bool horizontal = Math.Abs(delta.X) >= Math.Abs(delta.Y);
                int steps = Math.Max(1, (int)Math.Ceiling(horizontal ? Math.Abs(delta.X) : Math.Abs(delta.Y)));
                float first = 0;
                float last = 1;
                if (!Clip(a.X, delta.X, Width, ref first, ref last) || !Clip(a.Y, delta.Y, Height, ref first, ref last))
                {
                    return;
                }

                int count = (int)Math.Round(thickness, MidpointRounding.AwayFromZero);
                int firstOffset = -count / 2;
                for (int step = Math.Max(0, (int)(first * steps)); step <= Math.Min(steps, Math.Ceiling(last * steps)); step++)
                {
                    if (dashScale > 0 && (int)(step / dashScale) % 8 >= 6)
                    {
                        continue;
                    }

                    Vector3 point = a + (delta * (step / (float)steps));
                    int x = (int)Math.Floor(point.X);
                    int y = (int)Math.Floor(point.Y);
                    for (int offset = firstOffset; offset < firstOffset + count; offset++)
                    {
                        int px = horizontal ? x : x + offset;
                        int py = horizontal ? y + offset : y;
                        if ((uint)px >= (uint)Width || (uint)py >= (uint)Height)
                        {
                            continue;
                        }

                        int index = (py * Width) + px;
                        if (point.Z + .7f >= depth[index])
                        {
                            Pixels[index] = color;
                        }
                    }
                }
            }

            private static bool Clip(float start, float delta, int size, ref float first, ref float last)
            {
                if (delta == 0)
                {
                    return start >= 0 && start < size;
                }

                float begin = -start / delta;
                float end = (size - start) / delta;
                first = Math.Max(first, Math.Min(begin, end));
                last = Math.Min(last, Math.Max(begin, end));
                return first <= last;
            }
        }
    }
}
