using System;
using System.Linq;
using System.Numerics;
using Android.Util;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Avalonia.Threading;
using Silk.NET.OpenGLES;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SteelsFab.Data.Storage;

namespace SteelsFab.AndroidGraphics;

internal sealed class GraphicsProbeView : Grid
{
    private static readonly SceneMeshInstance Sheet = Quad(3, 0, Colors.Blue);
    private static readonly SceneMeshInstance[] Completed =
        Enumerable.Repeat(Quad(.5f, 1, Colors.Red), 64).ToArray();
    private static readonly SceneStroke Stroke = new(new SceneSegments([new(-2, 0, .1f), new(2, 0, .1f)]),
        default, Vector3.One, 2, 0);

    private readonly SceneSurface software = new() { Background = Brushes.Black, ShowCoordinateSystem = false };
    private readonly OpenGlProbe openGl = new();
    private TopLevel topLevel;
    private int activation;
    private (int Activation, PixelSize Size, double Scale) softwareCheck;

    public GraphicsProbeView()
    {
        RowDefinitions = new RowDefinitions("*,*");
        Children.Add(openGl);
        SetRow(software, 1);
        Children.Add(software);

        software.Meshes.Add(Sheet);
        software.Strokes.Add(Stroke);
        software.StrokeInsertionIndex = 1;
        software.CompletedMeshes = Completed;
        software.SizeChanged += (_, _) => CheckSoftware();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        topLevel = TopLevel.GetTopLevel(this);
        if (topLevel != null)
            topLevel.ScalingChanged += ScalingChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (topLevel != null)
            topLevel.ScalingChanged -= ScalingChanged;
        topLevel = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void ScalingChanged(object sender, EventArgs e) =>
        Dispatcher.UIThread.Post(CheckSoftware, DispatcherPriority.Loaded);

    internal void Refresh(int nextActivation)
    {
        activation = nextActivation;
        openGl.Refresh(nextActivation);
        Dispatcher.UIThread.Post(CheckSoftware, DispatcherPriority.Loaded);
    }

    private unsafe void CheckSoftware()
    {
        if (activation == 0 || software.Bounds.Width <= 0 || software.Bounds.Height <= 0)
            return;
        var top = TopLevel.GetTopLevel(software);
        var camera = Camera(top);
        software.Pose = camera;
        software.UpdateFrame();
        if (software.Frame is not { } image)
            return;

        var size = image.PixelSize;
        double scale = top?.RenderScaling ?? 1;
        var check = (activation, size, scale);
        if (check == softwareCheck)
            return;

        using var buffer = image.Lock();
        int stride = buffer.RowBytes / sizeof(uint);
        var pixels = new ReadOnlySpan<uint>(buffer.Address.ToPointer(), checked(stride * size.Height));
        if (pixels[size.Height / 2 * stride + size.Width / 2] != 0xffff0000u ||
            pixels[size.Height / 4 * stride + size.Width / 4] != 0xff0000ffu ||
            pixels[size.Height / 2 * stride + size.Width / 4] != 0xffffffffu)
            throw new InvalidOperationException("The CPU probe did not render the expected sheet, stroke and trace colors.");
        softwareCheck = check;
        Verified("cpu", activation, size, scale, camera.OrthographicWidth > 0);
    }

    private static ViewportCamera Camera(TopLevel top)
    {
        bool landscape = top != null && top.ClientSize.Width > top.ClientSize.Height;
        return new ViewportCamera(new(0, 0, 5), -Vector3.UnitZ, Vector3.UnitY, OrthographicWidth: landscape ? 4 : 0);
    }

    private static SceneMeshInstance Quad(float halfWidth, float depth, Color color)
    {
        var material = SceneMaterial.Emissive(color);
        return new SceneMeshInstance(new SceneMesh(
            [new(-halfWidth, -halfWidth, depth), new(halfWidth, -halfWidth, depth),
                new(halfWidth, halfWidth, depth), new(-halfWidth, halfWidth, depth)], [], [0, 1, 2, 0, 2, 3]),
            Matrix4x4.Identity, material, material);
    }

    private static void Verified(string backend, int activation, PixelSize size, double scale, bool orthographic)
    {
        var camera = orthographic ? "orthographic" : "perspective";
        Log.Info(GraphicsProbeApp.Tag, FormattableString.Invariant(
            $"verified {backend} activation={activation} pixels={size.Width}x{size.Height} scale={scale} camera={camera}"));
    }

    private sealed class OpenGlProbe : OpenGlControlBase
    {
        private GL api;
        private GlSceneRenderer renderer;
        private int activation;
        private (int Activation, PixelSize Size, double Scale) verified;

        internal void Refresh(int nextActivation)
        {
            activation = nextActivation;
            RequestNextFrameRendering();
        }

        protected override void OnOpenGlInit(GlInterface gl)
        {
            var version = GlVersion;
            if (version.Type != GlProfileType.OpenGLES || version.Major < 3)
                throw new NotSupportedException($"Expected OpenGL ES 3 or newer, received {gl.Version}.");

            api = GlSceneRenderer.Bind(gl);
            renderer = new GlSceneRenderer(api);
            try
            {
                renderer.Initialize(embedded: true, gl);
                verified = default;
                var glsl = api.GetStringS(StringName.ShadingLanguageVersion);
                var policy = GlSceneControl.Rejection(SceneRenderingMode.Automatic, true, version.Major, version.Minor, glsl, gl.Renderer);
                Log.Info(GraphicsProbeApp.Tag, $"EGL GL={gl.Version}, GLSL={glsl}, renderer={gl.Renderer}, automatic={policy ?? "GPU"}");
            }
            catch
            {
                renderer.Dispose();
                renderer = null;
                throw;
            }
        }

        protected override unsafe void OnOpenGlRender(GlInterface gl, int framebuffer)
        {
            if (renderer == null)
                throw new InvalidOperationException("The Android OpenGL renderer was unavailable.");
            var top = TopLevel.GetTopLevel(this);
            double scale = top?.RenderScaling ?? 1;
            var size = GlSceneControl.FramebufferSize(Bounds.Size, scale);
            var camera = Camera(top);
            renderer.Draw((uint)framebuffer, size,
                new SceneFrame(camera.Projection(size.ToSize(1)).ToSceneProjection(),
                    [Sheet], [], default, [Stroke], 1, (float)scale,
                    CompletedMeshes: Completed));

            var check = (activation, size, scale);
            if (activation == 0 || size.Width <= 1 || size.Height <= 1 || check == verified)
                return;

            byte* pixel = stackalloc byte[4];
            api.ReadPixels(size.Width / 2, size.Height / 2, 1, 1, PixelFormat.Rgba, PixelType.UnsignedByte, pixel);
            if (pixel[0] != 255 || pixel[1] != 0 || pixel[2] != 0 || pixel[3] != 255)
                throw new InvalidOperationException("The EGL probe did not render an opaque red completed trace over the sheet.");
            api.ReadPixels(size.Width / 4, size.Height / 4, 1, 1, PixelFormat.Rgba, PixelType.UnsignedByte, pixel);
            if (pixel[0] != 0 || pixel[1] != 0 || pixel[2] != 255 || pixel[3] != 255)
                throw new InvalidOperationException("The EGL probe did not render the blue sheet around the trace.");
            api.ReadPixels(size.Width / 4, size.Height / 2, 1, 1, PixelFormat.Rgba, PixelType.UnsignedByte, pixel);
            if (pixel[0] != 255 || pixel[1] != 255 || pixel[2] != 255 || pixel[3] != 255)
                throw new InvalidOperationException("The EGL probe did not render the white stroke beside the trace.");

            verified = check;
            Verified("egl", activation, size, scale, camera.OrthographicWidth > 0);
        }

        protected override void OnOpenGlDeinit(GlInterface gl)
        {
            renderer?.ReleaseResources();
            renderer = null;
            Log.Info(GraphicsProbeApp.Tag, $"cleanup egl activation={activation}");
        }

        protected override void OnOpenGlLost()
        {
            renderer?.Dispose();
            renderer = null;
            Log.Info(GraphicsProbeApp.Tag, $"lost egl activation={activation}");
        }
    }
}
