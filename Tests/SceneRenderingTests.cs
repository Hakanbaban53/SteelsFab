using System;
using System.IO;
using System.Linq;
using System.Numerics;
using Avalonia;
using SteelsCAM.CadCam.Scene3D;
using SteelsCAM.Data.Storage;
using SteelsCAM.Pipe;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class SceneRenderingTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(0, 1.5)]
    [InlineData(700, 1)]
    [InlineData(700, 1.5)]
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
