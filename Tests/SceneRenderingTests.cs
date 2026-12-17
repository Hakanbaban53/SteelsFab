using System;
using System.IO;
using System.Linq;
using System.Numerics;
using Avalonia;
using SteelsCAM.CadCam.Scene3D;
using SteelsCAM.Data.Storage;
using SteelsCAM.Pipe;
using Xunit;
using Vector = Avalonia.Vector;

namespace SteelsCAM.Tests;

public sealed class SceneRenderingTests
{
    [Fact]
    public void OverlappingSolidSurfacesPreserveOcclusionPerSample()
    {
        const int size = 16;
        var projection = new ViewportProjection(new Vector3(0, 0, 5), -Vector3.UnitZ, Vector3.UnitY,
            new Size(size, size), 45, size, .5, 20);
        var red = SceneMaterial.Emissive(Avalonia.Media.Colors.Red);
        var blue = SceneMaterial.Emissive(Avalonia.Media.Colors.Blue);
        var background = Quad(0, 0, red);
        var foreground = Quad(-.55f, .45f, blue);
        var renderer = new SceneRasterizer();
        uint[] pixels = new uint[size * size];

        renderer.Draw(size, size, size, pixels, projection, [background, foreground], [], default);
        Assert.Equal(0xffff0000u, pixels[5 * size + 7]);
        Assert.Equal(0xff800080u, pixels[5 * size + 8]);
        Assert.Equal(0xff0000ffu, pixels[5 * size + 9]);

        uint[] reversed = new uint[pixels.Length];
        renderer.Draw(size, size, size, reversed, projection, [foreground, background], [], default);
        Assert.Equal(pixels, reversed);

        static SceneMeshInstance Quad(float left, float right, SceneMaterial material)
        {
            var mesh = new SceneMesh([new(-5, -5, left), new(5, -5, right),
                new(5, 5, right), new(-5, 5, left)], [], [0, 1, 2, 0, 2, 3]);
            return new SceneMeshInstance(mesh, Matrix4x4.Identity, material, null);
        }
    }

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
        var camera = new ViewportCamera(new(80, 140, 850), new(-55, -125, -800), Vector3.UnitY,
            OrthographicWidth: orthographicWidth, Near: .125, Far: 2400);
        var pixels = GlSceneControl.FramebufferSize(new Size(801.15, 602.75), scale);
        var cpu = camera.Projection(pixels.ToSize(1));
        var gpu = cpu.ToSceneProjection();

        foreach (var point in new Vector3[] { Vector3.Zero, new(65, 100, 20), new(-320, -110, 210) })
        {
            Assert.True(cpu.TryProject(point, out var expected));
            var clip = Vector4.Transform(new Vector4(point, 1), gpu.WorldToClip);
            Assert.InRange(Math.Abs(expected.X - (clip.X / clip.W + 1) * pixels.Width / 2), 0, .001);
            Assert.InRange(Math.Abs(expected.Y - (1 - clip.Y / clip.W) * pixels.Height / 2), 0, .001);
        }

        var near = Vector4.Transform(new Vector4(camera.Position + Vector3.Normalize(camera.Look) * .125f, 1), gpu.WorldToClip);
        Assert.InRange(near.Z / near.W, -1.002f, -.998f);
        var far = Vector4.Transform(new Vector4(camera.Position + Vector3.Normalize(camera.Look) * 2400, 1), gpu.WorldToClip);
        Assert.InRange(far.Z / far.W, .9999f, 1.0001f);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(200)]
    public void StrokeDepthBiasKeepsTheEndpointOnTheNearPlane(double orthographicWidth)
    {
        var projection = new ViewportProjection(Vector3.Zero, Vector3.UnitZ, Vector3.UnitY,
            new Size(801, 603), 45, orthographicWidth, 1, 100);
        var corners = new Vector3[4];

        Assert.True(projection.TryStroke(new Vector3(0, 0, .5f), new Vector3(1, 0, 2), 1.5, .001, corners));
        Assert.Equal(1f, projection.ViewPoint(corners[0]).Z);
        Assert.Equal(1f, projection.ViewPoint(corners[1]).Z);
        Assert.True(projection.ViewPoint(corners[2]).Z > 1f);
        Assert.False(projection.TryStroke(new Vector3(0, 0, .5f), new Vector3(1, 0, .5f), 1.5, .001, corners));
    }

    [Theory]
    [InlineData(1, 801, 603)]
    [InlineData(1.25, 1001, 754)]
    [InlineData(1.5, 1202, 904)]
    [InlineData(1.75, 1402, 1055)]
    [InlineData(2, 1603, 1206)]
    public void FractionalScaleUsesTheFramebufferAndScalesPipeStrokesOnce(double scale, int width, int height)
    {
        var size = GlSceneControl.FramebufferSize(new Size(801.5, 603.25), scale);
        Assert.Equal(new PixelSize(width, height), size);
        var style = new PipeCatalogArt.PreviewLines(default, default, default, default, default, (float)scale);
        Assert.Equal(1.35f * (float)scale, style.EdgeWidth(false));
        Assert.Equal(2.5f * (float)scale, style.EdgeWidth(true));
        Assert.Equal((float)scale, style.GuideWidth);

        var camera = new ViewportCamera(new(0, 0, 10), -Vector3.UnitZ, Vector3.UnitY, OrthographicWidth: 40);
        var projection = camera.Projection(size.ToSize(1));
        var stroke = new SceneStroke(new SceneSegments([Vector3.Zero, Vector3.UnitX]), default, Vector3.One, 1.35f, 0);
        var strokeMesh = SceneSurface.BuildCpuStroke(projection, stroke, (float)scale);
        Assert.NotNull(strokeMesh);
        Assert.True(projection.TryProject(strokeMesh.Value.Mesh.Vertices[0], out var top));
        Assert.True(projection.TryProject(strokeMesh.Value.Mesh.Vertices[1], out var bottom));
        Vector pixelWidth = bottom - top;
        Assert.InRange(Math.Abs(pixelWidth.Length - style.EdgeWidth(false)), 0, .001);
    }

    [Fact]
    public void CachedMeshesFollowStrokesAndPrecedeTheMovingTrace()
    {
        var layers = Enumerable.Range(1, 5)
            .Select(i => new SceneMeshInstance(null, Matrix4x4.CreateTranslation(i, 0, 0), null, null)).ToArray();
        var meshOrder = new SceneMeshSequence([layers[0], layers[1], layers[4]], 2,
            layers.AsMemory(2, 1), layers.AsMemory(3, 1));

        Assert.Equal(layers, meshOrder);
        Assert.Equal(layers[^1], meshOrder[^1]);
    }

    [Fact]
    public void PerspectiveDepthRetainsTheCutTraceSeparationAtLongRange()
    {
        var camera = new ViewportCamera(new(80, -900, 3800), new(-80, 900, -3800), Vector3.UnitY);
        var projection = camera.Projection(new Size(1300, 760)).ToSceneProjection();
        var sheet = Vector4.Transform(new Vector4(0, 0, .25f, 1), projection.WorldToClip);
        var trace = Vector4.Transform(new Vector4(0, 0, .35f, 1), projection.WorldToClip);

        Assert.Equal(sheet.Z / sheet.W, trace.Z / trace.W);
        Assert.True(projection.PerspectiveDepthScale / trace.W > projection.PerspectiveDepthScale / sheet.W);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(800)]
    public void LiftedSheetStrokeStaysVisibleAndIsOccludedByTheTorch(double orthographicWidth)
    {
        const int size = 40;
        var projection = new ViewportCamera(new(0, 0, 1000), -Vector3.UnitZ, Vector3.UnitY,
            OrthographicWidth: orthographicWidth).Projection(new Size(size, size));
        var sheet = Quad(350, 0, SceneMaterial.Emissive(Avalonia.Media.Colors.Blue));
        var torch = Quad(40, .5f, SceneMaterial.Emissive(Avalonia.Media.Colors.Red));
        var outline = new SceneStroke(new SceneSegments([new(-300, 0, .01f), new(300, 0, .01f)]),
            default, Vector3.One, 2, 0);
        var renderer = new SceneRasterizer();
        var pixels = new uint[size * size];

        var stroke = SceneSurface.BuildCpuStroke(projection, outline).Value;
        renderer.Draw(size, size, size, pixels, projection, [torch, sheet, stroke], [], default);
        Assert.Equal(0xffff0000u, pixels[20 * size + 20]);
        Assert.Equal(0xffffffffu, pixels[20 * size + 10]);

        var biasedStroke = SceneSurface.BuildCpuStroke(projection, outline with { DepthOffset = .0001f }).Value;
        renderer.Draw(size, size, size, pixels, projection, [torch, sheet, biasedStroke], [], default);
        Assert.Equal(0xffffffffu, pixels[20 * size + 20]);

        static SceneMeshInstance Quad(float half, float z, SceneMaterial material) =>
            new(new SceneMesh([new(-half, -half, z), new(half, -half, z), new(half, half, z), new(-half, half, z)],
                [], [0, 1, 2, 0, 2, 3]), Matrix4x4.Identity, material, material);
    }

    [Fact]
    public void PipeClipCoordinatesPreserveFitPanAndDepthOrdering()
    {
        var model = PipeCatalogArt.Drawing(1);
        var camera = PipeCatalogArt.Camera(37, -27);
        var size = new PixelSize(1040, 680);
        var fit = PipeCatalogArt.FitProjection(model, camera, size.Width, size.Height, 1.45f, 31, -27);
        var projection = SceneProjection.FromScreen(fit, size, camera.Eye, 10000);
        var position = model[0].Vertices.First();
        var expected = Vector3.Transform(position, fit);
        var clip = Vector4.Transform(new Vector4(position, 1), projection.WorldToClip);
        var front = Vector4.Transform(new Vector4(position + camera.Eye, 1), projection.WorldToClip);
        Assert.InRange(Math.Abs(expected.X - (clip.X + 1) * size.Width / 2), 0, .001);
        Assert.InRange(Math.Abs(expected.Y - (1 - clip.Y) * size.Height / 2), 0, .001);
        Assert.True(front.Z < clip.Z);
    }

    [Theory]
    [InlineData(SceneRenderingMode.Automatic, true, 3, 0, "OpenGL ES GLSL ES 3.00", "ANGLE (Intel)", null)]
    [InlineData(SceneRenderingMode.Automatic, true, 3, 0, "OpenGL ES GLSL ES 3.00", "ANGLE (Microsoft Basic Render Driver)", "SoftwareContext")]
    [InlineData(SceneRenderingMode.Automatic, false, 4, 6, "4.60", "llvmpipe", "SoftwareContext")]
    [InlineData(SceneRenderingMode.Gpu, false, 4, 6, "4.60", "llvmpipe", "SoftwareContext")]
    [InlineData(SceneRenderingMode.Gpu, false, 3, 2, "1.50", "Intel", "UnsupportedProfile")]
    [InlineData(SceneRenderingMode.Gpu, true, 3, 0, "OpenGL ES GLSL ES 1.00", "Intel", "UnsupportedProfile")]
    [InlineData(SceneRenderingMode.Cpu, false, 4, 6, "4.60", "Intel", "CpuSelected")]
    public void RenderingModeValidatesProfilesAndSoftwareProviders(SceneRenderingMode mode, bool embedded,
        int major, int minor, string glsl, string renderer, string reason) =>
        Assert.Equal(reason, GlSceneControl.Rejection(mode, embedded, major, minor, glsl, renderer));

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
