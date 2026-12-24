using SteelsCAM.Pipe.Geometry;
using System.Collections.Generic;
using System.Numerics;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using RasterColor = System.Drawing.Color;

namespace SteelsCAM.Pipe.Editors
{
    internal sealed class PipeGpuPreview
    {
        private readonly Part[] parts;
        private readonly List<SceneStroke> strokes = [];
        private readonly List<SceneMeshInstance> meshes = [];
        private SceneMeshInstance[] meshFrame = [];
        private SceneStroke[] strokeFrame = [];
        private (bool Dark, bool Wireframe, bool Guides, int Selected, PipeCatalogArt.PreviewLines Palette)? style;
        private float lastDepthOffset;

        private sealed class Part(PipePreviewPart source)
        {
            internal readonly int Material = source.MaterialIndex;
            internal readonly int SelectionKey = source.SelectionKey;
            internal readonly (SceneMesh? Exterior, SceneMesh? Interior) Shell = MakeShell(source);
            internal readonly SceneSegments Rims = RimsAndOpenings(source, false);
            internal readonly SceneSegments AllRims = RimsAndOpenings(source, true);
            internal readonly SceneSegments Wire = new(Endpoints(source.WireSegments()));
            internal readonly SceneSegments Guides = MakeGuides(source, false);
            internal readonly SceneSegments References = MakeGuides(source, true);
        }

        internal PipeGpuPreview(IReadOnlyList<PipePreviewPart> model)
        {
            parts = new Part[model.Count];
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = new Part(model[i]);
            }
        }

        internal SceneFrame Frame(SceneProjection projection, float depthOffset, Vector3 light, bool dark,
            bool wireframe, bool guides, int selected, PipeCatalogArt.PreviewLines palette)
        {
            (bool dark, bool wireframe, bool guides, int selected, PipeCatalogArt.PreviewLines palette) next = (dark, wireframe, guides, selected, palette);
            if (style != next || lastDepthOffset != depthOffset)
            {
                bool materialChanged = style == null || style.Value.Dark != dark || style.Value.Wireframe != wireframe;
                strokes.Clear();
                if (materialChanged)
                {
                    meshes.Clear();
                }

                foreach (Part part in parts)
                {
                    RasterColor metal = PipeCatalogArt.Metal(part.Material, dark);
                    if (materialChanged && !wireframe)
                    {
                        AddSurface(part.Shell.Exterior, metal, 1);
                        AddSurface(part.Shell.Interior, metal, .56f);
                    }
                    bool highlighted = selected >= 0 && part.SelectionKey == selected;
                    RasterColor rim = highlighted ? palette.Outline : wireframe ? metal : palette.Edge;
                    float width = palette.EdgeWidth(highlighted);
                    AddStroke(wireframe || highlighted ? part.AllRims : part.Rims, rim, width);
                    if (wireframe)
                    {
                        AddStroke(part.Wire, rim, width);
                    }
                }
                if (guides && !wireframe)
                {
                    float dpi = palette.GuideWidth;
                    foreach (Part part in parts)
                    {
                        AddStroke(part.References, palette.ReferenceOutline, 2 * dpi, dpi);
                        AddStroke(part.References, palette.Reference, dpi, dpi);
                        AddStroke(part.Guides, palette.Guide, dpi);
                    }
                }
                if (materialChanged)
                {
                    meshFrame = [.. meshes];
                }

                strokeFrame = [.. strokes];
                style = next;
                lastDepthOffset = depthOffset;
            }

            return new SceneFrame(projection, meshFrame, [new SceneLight(light, Vector3.One)], default,
                strokeFrame, meshFrame.Length, BufferScope: this);

            void AddStroke(SceneSegments segments, RasterColor color, float width, float dash = 0)
            {
                if (segments.Endpoints.Length > 0)
                {
                    strokes.Add(new SceneStroke(segments, default, Rgb(color), width, depthOffset, dash, WriteDepth: false, RetainBuffer: true));
                }
            }

            void AddSurface(SceneMesh? mesh, RasterColor color, float brightness)
            {
                if (mesh == null)
                {
                    return;
                }

                SceneMaterial material = new(Rgb(color), default, default, 0, brightness);
                meshes.Add(new SceneMeshInstance(mesh, Matrix4x4.Identity, material, material, RetainBuffer: true));
            }
        }

        private static (SceneMesh? Exterior, SceneMesh? Interior) MakeShell(PipePreviewPart part)
        {
            List<PipeSurfaceQuad> exterior = [];
            List<PipeSurfaceQuad> interior = [];
            foreach (PipeSurfaceQuad quad in part.SurfaceQuads())
            {
                (quad.Interior ? interior : exterior).Add(quad);
            }

            return (Mesh(exterior), Mesh(interior));

            static SceneMesh? Mesh(List<PipeSurfaceQuad> quads)
            {
                if (quads.Count == 0)
                {
                    return null;
                }

                Vector3[] vertices = new Vector3[4 * quads.Count];
                Vector3[] normals = new Vector3[vertices.Length];
                Vector3[] facing = new Vector3[vertices.Length];
                int[] indices = new int[6 * quads.Count];
                for (int i = 0; i < quads.Count; i++)
                {
                    PipeSurfaceQuad quad = quads[i];
                    int v = i * 4;
                    vertices[v] = quad.A;
                    vertices[v + 1] = quad.B;
                    vertices[v + 2] = quad.C;
                    vertices[v + 3] = quad.D;
                    normals[v] = normals[v + 1] = quad.NormalAB;
                    normals[v + 2] = normals[v + 3] = quad.NormalCD;
                    facing[v] = facing[v + 1] = facing[v + 2] = facing[v + 3] = quad.NormalAB + quad.NormalCD;
                    int t = i * 6;
                    indices[t] = indices[t + 3] = v;
                    indices[t + 1] = v + 1;
                    indices[t + 2] = indices[t + 4] = v + 2;
                    indices[t + 5] = v + 3;
                }
                return new SceneMesh(vertices, normals, indices, facing);
            }
        }

        private static SceneSegments RimsAndOpenings(PipePreviewPart part, bool includeRims)
        {
            List<Vector3> endpoints = [];
            foreach (Vector3[] loop in part.RimLoops(includeRims))
            {
                Vector3 previous = loop[^1];
                foreach (Vector3 point in loop)
                {
                    endpoints.Add(previous);
                    endpoints.Add(point);
                    previous = point;
                }
            }
            foreach (Vector3[] edge in part.OpeningEdges)
            {
                endpoints.Add(edge[0]);
                endpoints.Add(edge[1]);
            }
            return new SceneSegments([.. endpoints]);
        }

        private static SceneSegments MakeGuides(PipePreviewPart part, bool reference)
        {
            List<Vector3> endpoints = [];
            foreach (PipeSurfaceGuide guide in part.SurfaceGuides)
            {
                if (guide.Reference == reference)
                {
                    endpoints.Add(guide.Start);
                    endpoints.Add(guide.End);
                }
            }
            return new SceneSegments([.. endpoints]);
        }

        private static Vector3[] Endpoints(IEnumerable<(Vector3 Start, Vector3 End)> segments)
        {
            List<Vector3> endpoints = [];
            foreach ((Vector3 start, Vector3 end) in segments)
            {
                endpoints.Add(start);
                endpoints.Add(end);
            }
            return [.. endpoints];
        }

        private static Vector3 Rgb(RasterColor color)
        {
            return new Vector3(color.R, color.G, color.B) / 255;
        }
    }
}
