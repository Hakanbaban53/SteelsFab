using SteelsCAM.Pipe.Geometry;
using System;
using System.IO;
using System.Linq;
using System.Numerics;
using Avalonia;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using SteelsCAM.Data.Storage;
using Xunit;
using Vector = Avalonia.Vector;

namespace SteelsCAM.Tests
{
    /// <summary>Scene rendering tests.</summary>
    public sealed class SceneRenderingTests
    {
        /// <summary>Overlapping solid surfaces preserve occlusion per sample.</summary>
        [Fact]
        public void OverlappingSolidSurfacesPreserveOcclusionPerSample()
        {
            const int size = 16;
            ViewportProjection projection = new(new Vector3(0, 0, 5), -Vector3.UnitZ, Vector3.UnitY,
                new Size(size, size), 45, size, .5, 20);
            SceneMaterial red = SceneMaterial.Emissive(Avalonia.Media.Colors.Red);
            SceneMaterial blue = SceneMaterial.Emissive(Avalonia.Media.Colors.Blue);
            SceneMeshInstance background = Quad(0, 0, red);
            SceneMeshInstance foreground = Quad(-.55f, .45f, blue);
            SceneRasterizer renderer = new();
            uint[] pixels = new uint[size * size];

            renderer.Draw(size, size, size, pixels, projection, [background, foreground], [], default);
            Assert.Equal(0xffff0000u, pixels[(5 * size) + 7]);
            Assert.Equal(0xff800080u, pixels[(5 * size) + 8]);
            Assert.Equal(0xff0000ffu, pixels[(5 * size) + 9]);

            uint[] reversed = new uint[pixels.Length];
            renderer.Draw(size, size, size, reversed, projection, [foreground, background], [], default);
            Assert.Equal(pixels, reversed);

            static SceneMeshInstance Quad(float left, float right, SceneMaterial material)
            {
                SceneMesh mesh = new([new(-5, -5, left), new(5, -5, right),
                    new(5, 5, right), new(-5, 5, left)], [], [0, 1, 2, 0, 2, 3]);
                return new SceneMeshInstance(mesh, Matrix4x4.Identity, material, null);
            }
        }

        /// <summary>Gpu projection matches the existing camera.</summary>
        [Theory]
        [InlineData(0, 1)]
        [InlineData(0, 1.25)]
        [InlineData(0, 1.5)]
        [InlineData(0, 1.75)]
        [InlineData(0, 2)]
        [InlineData(700, 1)]
        [InlineData(700, 1.25)]
        [InlineData(700, 1.5)]
        [InlineData(700, 1.75)]
        [InlineData(700, 2)]
        public void GpuProjectionMatchesTheExistingCamera(double orthographicWidth, double scale)
        {
            ViewportCamera camera = new(new(80, 140, 850), new(-55, -125, -800), Vector3.UnitY,
                OrthographicWidth: orthographicWidth, Near: .125, Far: 2400);
            PixelSize pixels = GlSceneControl.FramebufferSize(new Size(801.15, 602.75), scale);
            ViewportProjection cpu = camera.Projection(pixels.ToSize(1));
            SceneProjection gpu = cpu.ToSceneProjection();

            foreach (Vector3 point in new Vector3[] { Vector3.Zero, new(65, 100, 20), new(-320, -110, 210) })
            {
                Assert.True(cpu.TryProject(point, out Point expected));
                Vector4 clip = Vector4.Transform(new Vector4(point, 1), gpu.WorldToClip);
                Assert.InRange(Math.Abs(expected.X - (((clip.X / clip.W) + 1) * pixels.Width / 2)), 0, .001);
                Assert.InRange(Math.Abs(expected.Y - ((1 - (clip.Y / clip.W)) * pixels.Height / 2)), 0, .001);
            }

            Vector4 near = Vector4.Transform(new Vector4(camera.Position + (Vector3.Normalize(camera.Look) * .125f), 1), gpu.WorldToClip);
            Assert.InRange(near.Z / near.W, -1.002f, -.998f);
            Vector4 far = Vector4.Transform(new Vector4(camera.Position + (Vector3.Normalize(camera.Look) * 2400), 1), gpu.WorldToClip);
            Assert.InRange(far.Z / far.W, .9999f, 1.0001f);
        }

        /// <summary>Stroke depth bias keeps the endpoint on the near plane.</summary>
        [Theory]
        [InlineData(0)]
        [InlineData(200)]
        public void StrokeDepthBiasKeepsTheEndpointOnTheNearPlane(double orthographicWidth)
        {
            ViewportProjection projection = new(Vector3.Zero, Vector3.UnitZ, Vector3.UnitY,
                new Size(801, 603), 45, orthographicWidth, 1, 100);
            Vector3[] corners = new Vector3[4];

            Assert.True(projection.TryStroke(new Vector3(0, 0, .5f), new Vector3(1, 0, 2), 1.5, .001, corners));
            Assert.Equal(1f, projection.ViewPoint(corners[0]).Z);
            Assert.Equal(1f, projection.ViewPoint(corners[1]).Z);
            Assert.True(projection.ViewPoint(corners[2]).Z > 1f);
            Assert.False(projection.TryStroke(new Vector3(0, 0, .5f), new Vector3(1, 0, .5f), 1.5, .001, corners));
        }

        /// <summary>Fractional scale uses the framebuffer and scales pipe strokes once.</summary>
        [Theory]
        [InlineData(1, 801, 603)]
        [InlineData(1.25, 1001, 754)]
        [InlineData(1.5, 1202, 904)]
        [InlineData(1.75, 1402, 1055)]
        [InlineData(2, 1603, 1206)]
        public void FractionalScaleUsesTheFramebufferAndScalesPipeStrokesOnce(double scale, int width, int height)
        {
            PixelSize size = GlSceneControl.FramebufferSize(new Size(801.5, 603.25), scale);
            Assert.Equal(new PixelSize(width, height), size);
            PipeCatalogArt.PreviewLines style = new(default, default, default, default, default, (float)scale);
            Assert.Equal(1.35f * (float)scale, style.EdgeWidth(false));
            Assert.Equal(2.5f * (float)scale, style.EdgeWidth(true));
            Assert.Equal((float)scale, style.GuideWidth);

            ViewportCamera camera = new(new(0, 0, 10), -Vector3.UnitZ, Vector3.UnitY, OrthographicWidth: 40);
            ViewportProjection projection = camera.Projection(size.ToSize(1));
            SceneStroke stroke = new(new SceneSegments([Vector3.Zero, Vector3.UnitX]), default, Vector3.One, 1.35f, 0);
            SceneMeshInstance? strokeMesh = SceneSurface.BuildCpuStroke(projection, stroke, (float)scale);
            _ = Assert.NotNull(strokeMesh);
            Assert.True(projection.TryProject(strokeMesh.Value.Mesh.Vertices[0], out Point top));
            Assert.True(projection.TryProject(strokeMesh.Value.Mesh.Vertices[1], out Point bottom));
            Vector pixelWidth = bottom - top;
            Assert.InRange(Math.Abs(pixelWidth.Length - style.EdgeWidth(false)), 0, .001);
        }

        /// <summary>Cached meshes follow strokes and precede the moving trace.</summary>
        [Fact]
        public void CachedMeshesFollowStrokesAndPrecedeTheMovingTrace()
        {
            SceneMeshInstance[] layers = [.. Enumerable.Range(1, 5).Select(i => new SceneMeshInstance(null!, Matrix4x4.CreateTranslation(i, 0, 0), null, null))];
            SceneMeshSequence meshOrder = new([layers[0], layers[1], layers[4]], 2,
                layers.AsMemory(2, 1), layers.AsMemory(3, 1));

            Assert.Equal(layers, meshOrder);
            Assert.Equal(layers[^1], meshOrder[^1]);
        }

        /// <summary>Perspective depth retains the cut trace separation at long range.</summary>
        [Fact]
        public void PerspectiveDepthRetainsTheCutTraceSeparationAtLongRange()
        {
            ViewportCamera camera = new(new(80, -900, 3800), new(-80, 900, -3800), Vector3.UnitY);
            SceneProjection projection = camera.Projection(new Size(1300, 760)).ToSceneProjection();
            Vector4 sheet = Vector4.Transform(new Vector4(0, 0, .25f, 1), projection.WorldToClip);
            Vector4 trace = Vector4.Transform(new Vector4(0, 0, .35f, 1), projection.WorldToClip);

            Assert.Equal(sheet.Z / sheet.W, trace.Z / trace.W);
            Assert.True(projection.PerspectiveDepthScale / trace.W > projection.PerspectiveDepthScale / sheet.W);
        }

        /// <summary>Lifted sheet stroke stays visible and is occluded by the torch.</summary>
        [Theory]
        [InlineData(0)]
        [InlineData(800)]
        public void LiftedSheetStrokeStaysVisibleAndIsOccludedByTheTorch(double orthographicWidth)
        {
            const int size = 40;
            ViewportProjection projection = new ViewportCamera(new(0, 0, 1000), -Vector3.UnitZ, Vector3.UnitY,
                OrthographicWidth: orthographicWidth).Projection(new Size(size, size));
            SceneMeshInstance sheet = Quad(350, 0, SceneMaterial.Emissive(Avalonia.Media.Colors.Blue));
            SceneMeshInstance torch = Quad(40, .5f, SceneMaterial.Emissive(Avalonia.Media.Colors.Red));
            SceneStroke outline = new(new SceneSegments([new(-300, 0, .01f), new(300, 0, .01f)]),
                default, Vector3.One, 2, 0);
            SceneRasterizer renderer = new();
            uint[] pixels = new uint[size * size];

            SceneMeshInstance stroke = SceneSurface.BuildCpuStroke(projection, outline)!.Value;
            renderer.Draw(size, size, size, pixels, projection, [torch, sheet, stroke], [], default);
            Assert.Equal(0xffff0000u, pixels[(20 * size) + 20]);
            Assert.Equal(0xffffffffu, pixels[(20 * size) + 10]);

            SceneMeshInstance biasedStroke = SceneSurface.BuildCpuStroke(projection, outline with { DepthOffset = .0001f })!.Value;
            renderer.Draw(size, size, size, pixels, projection, [torch, sheet, biasedStroke], [], default);
            Assert.Equal(0xffffffffu, pixels[(20 * size) + 20]);

            static SceneMeshInstance Quad(float half, float z, SceneMaterial material)
            {
                return new(new SceneMesh([new(-half, -half, z), new(half, -half, z), new(half, half, z), new(-half, half, z)],
                    [], [0, 1, 2, 0, 2, 3]), Matrix4x4.Identity, material, material);
            }
        }

        /// <summary>Pipe clip coordinates preserve fit pan and depth ordering.</summary>
        [Fact]
        public void PipeClipCoordinatesPreserveFitPanAndDepthOrdering()
        {
            PipePreviewPart[] model = PipeCatalogArt.Drawing(1);
            (Vector3 Right, Vector3 Up, Vector3 Eye) camera = PipeCatalogArt.Camera(37, -27);
            PixelSize size = new(1040, 680);
            Matrix4x4 fit = PipeCatalogArt.FitProjection(model, camera, size.Width, size.Height, 1.45f, 31, -27);
            SceneProjection projection = SceneProjection.FromScreen(fit, size, camera.Eye, 10000);
            Vector3 position = model[0].Vertices.First();
            Vector3 expected = Vector3.Transform(position, fit);
            Vector4 clip = Vector4.Transform(new Vector4(position, 1), projection.WorldToClip);
            Vector4 front = Vector4.Transform(new Vector4(position + camera.Eye, 1), projection.WorldToClip);
            Assert.InRange(Math.Abs(expected.X - ((clip.X + 1) * size.Width / 2)), 0, .001);
            Assert.InRange(Math.Abs(expected.Y - ((1 - clip.Y) * size.Height / 2)), 0, .001);
            Assert.True(front.Z < clip.Z);
        }

        /// <summary>Rendering mode validates profiles and software providers.</summary>
        [Theory]
        [InlineData(SceneRenderingMode.Automatic, true, 3, 0, "OpenGL ES GLSL ES 3.00", "ANGLE (Intel)", null)]
        [InlineData(SceneRenderingMode.Automatic, true, 3, 0, "OpenGL ES GLSL ES 3.00", "ANGLE (Microsoft Basic Render Driver)", "SoftwareContext")]
        [InlineData(SceneRenderingMode.Automatic, false, 4, 6, "4.60", "llvmpipe", "SoftwareContext")]
        [InlineData(SceneRenderingMode.Gpu, false, 4, 6, "4.60", "llvmpipe", "SoftwareContext")]
        [InlineData(SceneRenderingMode.Gpu, false, 3, 2, "1.50", "Intel", "UnsupportedProfile")]
        [InlineData(SceneRenderingMode.Gpu, true, 3, 0, "OpenGL ES GLSL ES 1.00", "Intel", "UnsupportedProfile")]
        [InlineData(SceneRenderingMode.Cpu, false, 4, 6, "4.60", "Intel", "CpuSelected")]
        public void RenderingModeValidatesProfilesAndSoftwareProviders(SceneRenderingMode mode, bool embedded,
            int major, int minor, string glsl, string renderer, string? reason)
        {
            Assert.Equal(reason, GlSceneControl.Rejection(mode, embedded, major, minor, glsl, renderer));
        }

        /// <summary>Rendering mode defaults to automatic and round trips for both applications.</summary>
        [Fact]
        public void RenderingModeDefaultsToAutomaticAndRoundTripsForBothApplications()
        {
            string directory = Directory.CreateTempSubdirectory().FullName;
            try
            {
                string path = Path.Combine(directory, "rendering3d.mode");
                Assert.Equal(SceneRenderingMode.Automatic, SceneRenderingPreference.Read(path));
                SceneRenderingPreference.Save(path, SceneRenderingMode.Gpu);
                Assert.Equal(SceneRenderingMode.Gpu, SceneRenderingPreference.Read(path));
                SceneRenderingPreference.Save(path, SceneRenderingMode.Cpu);
                Assert.Equal(SceneRenderingMode.Cpu, SceneRenderingPreference.Read(path));
                File.WriteAllText(path, "unknown");
                Assert.Equal(SceneRenderingMode.Automatic, SceneRenderingPreference.Read(path));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
