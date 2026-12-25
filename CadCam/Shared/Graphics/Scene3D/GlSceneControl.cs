using System;
using System.Diagnostics;
using System.IO;
using System.Globalization;
using System.Security;
using Avalonia;
using Avalonia.Controls;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Avalonia.Threading;
using Silk.NET.OpenGLES;
using SteelsFab.Data;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam.Shared.Graphics.Scene3D
{
    internal sealed class GlSceneControl(SceneRenderingMode mode, string viewName) : OpenGlControlBase, IDisposable
    {
        private GlSceneRenderer? renderer;
        private SceneFrame? frame;
        private IDisposable? startupTimeout;
        private bool active;
        private bool failed;
        private string context = "Avalonia compositor";
        internal string? RendererName { get; private set; }
        internal int SampleCount => renderer?.SampleCount ?? 0;
        internal event Action<bool, string?>? RenderingChanged;
        internal event Action? FrameDrawn;

        internal void Submit(SceneFrame next)
        {
            if (failed)
            {
                return;
            }

            frame = next;
            Refresh();
        }

        internal void Refresh()
        {
            if (failed || frame == null || !IsDrawable)
            {
                return;
            }

            if (!active)
            {
                WatchStartup();
            }

            RequestNextFrameRendering();
        }

        private bool IsDrawable => IsEffectivelyVisible && TopLevel.GetTopLevel(this) is not Window { WindowState: WindowState.Minimized };

        private void WatchStartup()
        {
            startupTimeout ??= DispatcherTimer.RunOnce(() =>
            {
                if (IsDrawable && frame != null)
                {
                    Fallback("ContextUnavailable", "Avalonia did not deliver a usable OpenGL frame.");
                }
                else
                {
                    StopTimeout();
                }
            }, TimeSpan.FromSeconds(4));
        }

        private void StopTimeout()
        {
            startupTimeout?.Dispose();
            startupTimeout = null;
        }

        protected override void OnOpenGlInit(GlInterface gl)
        {
            if (failed)
            {
                return;
            }

            try
            {
                GlVersion version = GlVersion;
                bool embedded = version.Type == GlProfileType.OpenGLES;
                RendererName = gl.Renderer;
                context = $"Avalonia {version.Type}, GL {gl.Version}, GL_VENDOR={gl.Vendor}, GL_RENDERER={RendererName}";
                GL api = GlSceneRenderer.Bind(gl);
                renderer = new GlSceneRenderer(api);
                string? shadingLanguage = api.GetStringS(StringName.ShadingLanguageVersion);
                context += $", GLSL {shadingLanguage}";
                // Avalonia's profile can describe the requested context. Drivers may
                // return a newer compatible context, such as GL 3.3 for a 3.2 request.
                int major = api.GetInteger(GLEnum.MajorVersion);
                int minor = api.GetInteger(GLEnum.MinorVersion);
                string? reason = Rejection(mode, embedded, major, minor, shadingLanguage, RendererName);
                if (reason != null)
                {
                    renderer.ReleaseResources();
                    renderer = null;
                    Fallback(reason, "The context does not meet the 3D rendering preference or profile requirements.");
                    return;
                }
                renderer.Initialize(embedded, gl);
            }
            catch (Exception error) when (error is InvalidOperationException or NotSupportedException or IOException or EntryPointNotFoundException)
            {
                renderer?.ReleaseResources();
                renderer = null;
                Fallback("InitializationFailed", error.ToString());
            }
        }

        internal static string? Rejection(SceneRenderingMode mode, bool embedded, int major, int minor, string? glsl, string? renderer)
        {
            return mode == SceneRenderingMode.Cpu
                ? "CpuSelected"
                : major < 3 || (!embedded && major == 3 && minor < 3) || !SupportsShaderVersion(embedded, glsl)
                ? "UnsupportedProfile"
                : IsSoftwareRenderer(renderer) ? "SoftwareContext" : null;
        }

        private static bool SupportsShaderVersion(bool embedded, string? version)
        {
            if (string.IsNullOrWhiteSpace(version))
            {
                return false;
            }

            string[] parts = version.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                if (double.TryParse(part, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double number))
                {
                    return number >= (embedded ? 3 : 3.3);
                }
            }
            return false;
        }

        // OpenGlControlBase uses truncation when allocating the compositor framebuffer.
        internal static PixelSize FramebufferSize(Size bounds, double scaling)
        {
            return new(Math.Max(1, (int)(bounds.Width * scaling)), Math.Max(1, (int)(bounds.Height * scaling)));
        }

        private static bool IsSoftwareRenderer(string? renderer)
        {
            if (renderer == null)
            {
                return false;
            }

            ReadOnlySpan<string> names = ["llvmpipe", "softpipe", "swrast", "SwiftShader", "Microsoft Basic Render", "WARP", "GDI Generic", "Software Rasterizer"];
            foreach (string name in names)
            {
                if (renderer.Contains(name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        protected override void OnOpenGlRender(GlInterface gl, int framebuffer)
        {
            if (failed || renderer == null || frame == null || !IsDrawable)
            {
                return;
            }

            double scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            PixelSize size = FramebufferSize(Bounds.Size, scale);
            try
            {
                renderer.Draw((uint)framebuffer, size, frame);
                FrameDrawn?.Invoke();
                if (active)
                {
                    return;
                }

                active = true;
                StopTimeout();
                Log(mode, viewName, "GPU", $"{context}, first frame {size}");
                Report(true, null);
            }
            catch (Exception error) when (error is InvalidOperationException or NotSupportedException or EntryPointNotFoundException)
            {
                Fallback("FrameFailed", error.ToString());
            }
        }

        private void Fallback(string reason, string detail)
        {
            active = false;
            failed = true;
            StopTimeout();
            Log(mode, viewName, "CPU", $"{context}, {reason}: {detail}");
            Report(false, reason);
        }

        private void Report(bool gpu, string? reason)
        {
            Dispatcher.UIThread.Post(() => RenderingChanged?.Invoke(gpu, reason));
        }

        protected override void OnOpenGlDeinit(GlInterface gl)
        {
            try
            {
                renderer?.ReleaseResources();
            }
            finally
            {
                renderer = null;
            }
        }

        protected override void OnOpenGlLost()
        {
            renderer?.Dispose();
            renderer = null;
            active = false;
            Log(mode, viewName, "CPU", $"{context}, OpenGL context was lost. Awaiting Avalonia recreation.");
            Report(false, null);
            WatchStartup();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            StopTimeout();
            base.OnDetachedFromVisualTree(e);
            frame = null;
        }

        internal static void Log(SceneRenderingMode mode, string view, string path, string detail)
        {
            string message = $"3D {view}: requested={mode}, active={path}; {detail}";
            Trace.WriteLine(message);
            try
            {
                string log = Path.Combine(ApplicationPaths.CreateLogsDirectory(), $"rendering3d-{Environment.ProcessId}.log");
                File.AppendAllText(log, $"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or SecurityException)
            {
                Trace.TraceWarning($"Unable to write the 3D rendering log: {error.Message}");
            }
        }

        public void Dispose()
        {
            // Detaching invokes OnOpenGlDeinit with the context current. If it was lost,
            // only release the managed bindings here.
            failed = true;
            frame = null;
            StopTimeout();
            renderer?.Dispose();
            renderer = null;
        }
    }
}
