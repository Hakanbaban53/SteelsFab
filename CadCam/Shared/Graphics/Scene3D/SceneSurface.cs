using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using SteelsFab.CadCam.Shared.Core;
using Vector = Avalonia.Vector;

namespace SteelsFab.CadCam.Shared.Graphics.Scene3D
{
    /// <summary>Displays a 3D scene and handles camera navigation.</summary>
    internal sealed class SceneSurface : SceneView
    {
        /// <summary>Defines the background brush for the scene.</summary>
        public static readonly StyledProperty<IBrush?> BackgroundProperty =
            Panel.BackgroundProperty.AddOwner<SceneSurface>();

        private readonly SceneRasterizer rasterizer = new();
        private readonly ViewportInteraction interaction;
        private readonly TwoFingerGesture touchGesture = new();
        private readonly List<SceneMeshInstance> lastMeshes = [];
        private readonly List<SceneLight> lastLights = [];
        private readonly List<SceneStroke> lastStrokes = [];
        private SceneMeshInstance[] gpuMeshes = [];
        private SceneLight[] gpuLights = [];
        private SceneStroke[] gpuStrokes = [];
        private int lastStrokeInsertionIndex;
        private ReadOnlyMemory<SceneMeshInstance> lastCompletedMeshes;
        private ReadOnlyMemory<SceneMeshInstance> lastContourMeshes;
        private bool backendChanged;
        private double lastScale;
        private ViewportProjection cpuStrokeProjection;
        private float cpuStrokeScale;
        private readonly List<(SceneStroke Stroke, SceneMeshInstance? Mesh)> cpuStrokeCache = [];
        private readonly List<SceneMeshInstance> cpuMeshes = [];
        private object? lastBufferScope;
        private ViewportProjection lastProjection;
        private Vector3 lastAmbient;
        private ViewportCamera pose = new(new(0, 0, 10), new(0, 0, -10), new(0, 1, 1));
        private static readonly ImmutablePen TargetPen = new(Brushes.Gray.ToImmutable(), 1);
        private static readonly ImmutablePen SelectionPen = new(Brushes.DodgerBlue.ToImmutable(), 1, DashStyle.Dash.ToImmutable());
        private Rect? selection;
        private SceneOverlay overlay;
        private (string Text, Vector3 Position)[] labels = [];

        private readonly record struct SceneOverlay(ViewportCamera Camera, ViewportProjection Projection,
            bool ShowTarget, bool ShowAxes, bool ShowCube, Color LabelColor);

        static SceneSurface()
        {
            AffectsRender<SceneSurface>(BackgroundProperty);
        }

        /// <summary>Initializes the scene and its camera controls.</summary>
        public SceneSurface()
        {
            Focusable = true;
            ClipToBounds = true;
            interaction = new ViewportInteraction(() => Pose, value => Pose = value, () => ViewSize,
                () => InsertTraceMeshes(lastMeshes, lastStrokeInsertionIndex, lastCompletedMeshes, lastContourMeshes),
                ZoomExtents, SetSelection);
        }

        internal Size ViewSize => Bounds.Size;
        /// <summary>Gets or sets the brush behind the scene.</summary>
        public IBrush? Background
        {
            get => GetValue(BackgroundProperty);
            set => SetValue(BackgroundProperty, value);
        }

        internal List<SceneMeshInstance> Meshes { get; } = [];
        internal List<SceneLight> Lights { get; } = [];
        internal List<SceneStroke> Strokes { get; } = [];
        internal int StrokeInsertionIndex { get; set; }
        internal ReadOnlyMemory<SceneMeshInstance> CompletedMeshes { get; set; }
        internal ReadOnlyMemory<SceneMeshInstance> ContourMeshes { get; set; }
        internal object? BufferScope { get; set; }
        internal Vector3 AmbientLight { get; set; }
        internal Color CoordinateSystemLabelForeground { get; set; } = Colors.Black;
        internal bool ShowCoordinateSystem { get; set; } = true;
        internal bool ShowCameraTarget { get; set; }
        internal (string Text, Vector3 Position)[] SceneLabels { get; set; } = [];
        internal event EventHandler? CameraChanged;

        internal void AddDefaultLights()
        {
            Lights.Add(new SceneLight(Vector3.Normalize(new Vector3(1, 1, 1)), LightColor(180)));
            Lights.Add(new SceneLight(Vector3.Normalize(new Vector3(-1, 1, 0.1f)), LightColor(120)));
            Lights.Add(new SceneLight(Vector3.Normalize(new Vector3(-0.1f, -1, 1)), LightColor(60)));
            Lights.Add(new SceneLight(Vector3.Normalize(new Vector3(-0.1f, -0.1f, -1)), LightColor(50)));
            AmbientLight = LightColor(30);

            static Vector3 LightColor(byte level)
            {
                return SceneMaterial.LinearRgb(Color.FromRgb(level, level, level));
            }
        }

        internal void AddMesh(SceneMesh mesh, SceneMaterial material)
        {
            Meshes.Add(new SceneMeshInstance(mesh, Matrix4x4.Identity, material, material));
        }

        internal ViewportCamera Pose
        {
            get => pose;
            set
            {
                if (pose == value)
                {
                    return;
                }

                pose = value;
                CameraChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        internal bool ShowViewCube
        {
            get => interaction.ShowViewCube;
            set => interaction.ShowViewCube = value;
        }

        internal bool IsRotationEnabled
        {
            get => interaction.IsRotationEnabled;
            set => interaction.IsRotationEnabled = value;
        }

        internal bool Orthographic
        {
            get => Pose.OrthographicWidth > 0;
            set
            {
                if (Orthographic != value)
                {
                    Pose = Pose with
                    {
                        OrthographicWidth = value ? Math.Max(1e-6, 2 * Pose.Look.Length() * Math.Tan(Pose.FieldOfView * Math.PI / 360)) : 0
                    };
                }
            }
        }

        internal void ZoomExtents()
        {
            Vector3 min = new(float.PositiveInfinity);
            Vector3 max = new(float.NegativeInfinity);
            foreach (SceneMeshInstance instance in InsertTraceMeshes(Meshes, StrokeInsertionIndex, CompletedMeshes, ContourMeshes))
            {
                if (!instance.IncludeInFit)
                {
                    continue;
                }

                foreach (Vector3 vertex in instance.Mesh.Vertices)
                {
                    Vector3 point = Vector3.Transform(vertex, instance.Transform);
                    min = Vector3.Min(min, point);
                    max = Vector3.Max(max, point);
                }
            }
            if (min.X <= max.X)
            {
                Pose = Pose.Fit((min + max) / 2, (max - min).Length() / 2, ViewSize);
            }
        }

        internal void Zoom(double delta)
        {
            Pose = Pose.Zoom(delta, Pose.Target);
        }

        internal void RememberInitialPose()
        {
            interaction.RememberInitialPose();
        }

        /// <inheritdoc/>
        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            base.OnPointerWheelChanged(e);
            double delta = Configuration.GetConfiguration().IsReverseZoom ? -e.Delta.Y : e.Delta.Y;
            interaction.ZoomAt(e.GetPosition(this), -delta * .12);
            e.Handled = true;
        }

        /// <inheritdoc/>
        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            base.OnPointerPressed(e);
            _ = Focus(NavigationMethod.Pointer);
            bool touch = e.Pointer.Type == PointerType.Touch;
            if (touch)
            {
                touchGesture.Press(this, e);
                if (touchGesture.IsClaimed)
                {
                    interaction.CancelDrag();
                    e.Handled = true;
                    return;
                }
            }

            MouseButton button = e.GetCurrentPoint(this).Properties.PointerUpdateKind.GetMouseButton();
            if (!interaction.Press(e.GetPosition(this), button, e.KeyModifiers, e.ClickCount, touch))
            {
                return;
            }

            if (interaction.IsDragging)
            {
                e.Pointer.Capture(this);
            }

            e.Handled = true;
        }

        /// <inheritdoc/>
        protected override void OnPointerMoved(PointerEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            base.OnPointerMoved(e);
            if ((e.Pointer.Type == PointerType.Touch && touchGesture.Move(this, e, interaction.Pinch))
                || interaction.Move(e.GetPosition(this)))
            {
                e.Handled = true;
            }
        }

        /// <inheritdoc/>
        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            base.OnPointerReleased(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                // Losing the capture ends the gesture.
                e.Pointer.Capture(null);
                e.Handled = true;
                return;
            }

            if (e.InitialPressMouseButton is not (MouseButton.Middle or MouseButton.Right) || !interaction.Release(e.GetPosition(this)))
            {
                return;
            }

            e.Pointer.Capture(null);
            e.Handled = true;
        }

        /// <inheritdoc/>
        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            touchGesture.Release(e.Pointer);
            interaction.CancelDrag();
        }

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            base.OnKeyDown(e);
            if (!e.Handled && interaction.HandleKey(e.Key, e.KeyModifiers))
            {
                e.Handled = true;
            }
        }

        /// <inheritdoc/>
        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new SceneSurfaceAutomationPeer(this);
        }

        private sealed class SceneSurfaceAutomationPeer(SceneSurface owner) : ControlAutomationPeer(owner)
        {
            protected override AutomationControlType GetAutomationControlTypeCore()
            {
                return AutomationControlType.Pane;
            }
        }

        internal WriteableBitmap? Frame { get; private set; }

        internal void UpdateFrame()
        {
            if (IsSceneDisposed || !IsEffectivelyVisible || ViewSize.Width <= 0 || ViewSize.Height <= 0)
            {
                return;
            }

            double scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            PixelSize size = GlSceneControl.FramebufferSize(ViewSize, scale);
            ViewportProjection projection = Pose.Projection(new Size(size.Width, size.Height));
            if (!projection.IsValid)
            {
                return;
            }

            bool meshesChanged = !Meshes.SequenceEqual(lastMeshes);
            bool lightsChanged = !Lights.SequenceEqual(lastLights);
            bool strokesChanged = !Strokes.SequenceEqual(lastStrokes);
            bool changed = projection != lastProjection || scale != lastScale || AmbientLight != lastAmbient || meshesChanged ||
                lightsChanged || strokesChanged || StrokeInsertionIndex != lastStrokeInsertionIndex || BufferScope != lastBufferScope ||
                !CompletedMeshes.Equals(lastCompletedMeshes) || !ContourMeshes.Equals(lastContourMeshes);
            if (meshesChanged)
            {
                lastMeshes.Clear();
                lastMeshes.AddRange(Meshes);
                gpuMeshes = CanSubmitGpuFrame ? [.. Meshes] : [];
            }
            if (lightsChanged)
            {
                lastLights.Clear();
                lastLights.AddRange(Lights);
                gpuLights = CanSubmitGpuFrame ? [.. Lights] : [];
            }
            if (strokesChanged)
            {
                lastStrokes.Clear();
                lastStrokes.AddRange(Strokes);
                gpuStrokes = CanSubmitGpuFrame ? [.. Strokes] : [];
            }
            if (CanSubmitGpuFrame && (changed || backendChanged))
            {
                if (backendChanged)
                {
                    gpuMeshes = [.. Meshes];
                    gpuLights = [.. Lights];
                    gpuStrokes = [.. Strokes];
                }
                SubmitGpuFrame(new SceneFrame(projection.ToSceneProjection(), gpuMeshes, gpuLights, AmbientLight,
                    gpuStrokes, StrokeInsertionIndex, (float)scale, BufferScope, CompletedMeshes, ContourMeshes));
            }
            if (!IsGpuActive && (changed || backendChanged || Frame?.PixelSize != size))
            {
                UpdateFrame(size, projection, CpuMeshes(projection, (float)scale), Lights, AmbientLight);
            }

            lastProjection = projection;
            lastScale = scale;
            lastAmbient = AmbientLight;
            lastStrokeInsertionIndex = StrokeInsertionIndex;
            lastCompletedMeshes = CompletedMeshes;
            lastContourMeshes = ContourMeshes;
            lastBufferScope = BufferScope;
            backendChanged = false;
            UpdateOverlays(Pose, Pose.Projection(ViewSize), ShowCameraTarget, ShowCoordinateSystem, ShowViewCube,
                CoordinateSystemLabelForeground, SceneLabels);
        }

        private IReadOnlyList<SceneMeshInstance> CpuMeshes(ViewportProjection projection, float scale)
        {
            if (Strokes.Count == 0)
            {
                return InsertTraceMeshes(Meshes, StrokeInsertionIndex, CompletedMeshes, ContourMeshes);
            }

            if (cpuStrokeProjection != projection || cpuStrokeScale != scale || cpuStrokeCache.Count != Strokes.Count)
            {
                cpuStrokeCache.Clear();
                foreach (SceneStroke stroke in Strokes)
                {
                    cpuStrokeCache.Add((stroke, BuildCpuStroke(projection, stroke, scale)));
                }

                cpuStrokeProjection = projection;
                cpuStrokeScale = scale;
            }
            cpuMeshes.Clear();
            int insertionIndex = StrokeInsertionIndex;
            for (int i = 0; i <= Meshes.Count; i++)
            {
                if (i == StrokeInsertionIndex)
                {
                    for (int j = 0; j < Strokes.Count; j++)
                    {
                        SceneStroke stroke = Strokes[j];
                        (SceneStroke Stroke, SceneMeshInstance? Mesh) cached = cpuStrokeCache[j];
                        if (cached.Stroke != stroke)
                        {
                            cpuStrokeCache[j] = cached = (stroke, BuildCpuStroke(projection, stroke, scale));
                        }

                        if (cached.Mesh is { } mesh)
                        {
                            cpuMeshes.Add(mesh);
                        }
                    }
                    insertionIndex = cpuMeshes.Count;
                }
                if (i < Meshes.Count)
                {
                    cpuMeshes.Add(Meshes[i]);
                }
            }
            return InsertTraceMeshes(cpuMeshes, insertionIndex, CompletedMeshes, ContourMeshes);
        }

        private static IReadOnlyList<SceneMeshInstance> InsertTraceMeshes(IReadOnlyList<SceneMeshInstance> meshes, int index,
            ReadOnlyMemory<SceneMeshInstance> completed, ReadOnlyMemory<SceneMeshInstance> contour)
        {
            return completed.IsEmpty && contour.IsEmpty ? meshes : new SceneMeshSequence(meshes, index, completed, contour);
        }

        internal static SceneMeshInstance? BuildCpuStroke(ViewportProjection projection, SceneStroke stroke, float scale = 1)
        {
            Vector3[] endpoints = stroke.Segments.Endpoints;
            List<Vector3> vertices = new(endpoints.Length * 2);
            List<int> indices = new(endpoints.Length * 3);
            Span<Vector3> corners = stackalloc Vector3[4];
            for (int i = 1; i < endpoints.Length; i += 2)
            {
                if (!projection.TryStroke(endpoints[i - 1] + stroke.Offset, endpoints[i] + stroke.Offset,
                    stroke.Thickness * scale, stroke.DepthOffset, corners))
                {
                    continue;
                }

                int index = vertices.Count;
                indices.Add(index + 2);
                indices.Add(index + 1);
                indices.Add(index);
                indices.Add(index + 2);
                indices.Add(index + 3);
                indices.Add(index + 1);
                foreach (Vector3 corner in corners)
                {
                    vertices.Add(corner);
                }
            }
            if (vertices.Count == 0)
            {
                return null;
            }

            Color color = Color.FromRgb((byte)MathF.Round(stroke.Color.X * 255), (byte)MathF.Round(stroke.Color.Y * 255),
                (byte)MathF.Round(stroke.Color.Z * 255));
            SceneMaterial material = SceneMaterial.Emissive(color);
            return new SceneMeshInstance(new SceneMesh([.. vertices], [], [.. indices]),
                Matrix4x4.Identity, material, material, IncludeInFit: false);
        }

        /// <inheritdoc/>
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            OnRenderingChanged();
        }

        /// <inheritdoc/>
        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            ReleaseBitmap();
            gpuMeshes = [];
            gpuLights = [];
            gpuStrokes = [];
        }

        /// <inheritdoc/>
        protected override void OnRenderingChanged()
        {
            if (IsGpuActive)
            {
                ReleaseBitmap();
                InvalidateVisual();
            }
            else
            {
                backendChanged = true;
            }
            UpdateFrame();
        }

        private unsafe void UpdateFrame(PixelSize size, ViewportProjection projection, IReadOnlyList<SceneMeshInstance> meshes,
            IReadOnlyList<SceneLight> lights, Vector3 ambient)
        {
            if (Frame?.PixelSize != size)
            {
                Frame?.Dispose();
                Frame = new WriteableBitmap(size, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
            }

            using (ILockedFramebuffer buffer = Frame.Lock())
            {
                int stride = buffer.RowBytes / sizeof(uint);
                Span<uint> pixels = new(buffer.Address.ToPointer(), checked(stride * size.Height));
                rasterizer.Draw(size.Width, size.Height, stride, pixels, projection, meshes, lights, ambient);
            }
            RecordCpuDraw();
            InvalidateVisual();
        }

        private void UpdateOverlays(ViewportCamera camera, ViewportProjection projection, bool showTarget,
            bool showAxes, bool showCube, Color labelColor, (string Text, Vector3 Position)[] sceneLabels)
        {
            SceneOverlay next = new(camera, projection, showTarget, showAxes, showCube, labelColor);
            if (next == overlay && labels == sceneLabels)
            {
                return;
            }

            overlay = next;
            labels = sceneLabels;
            InvalidateSceneOverlay();
        }

        internal void SetSelection(Rect? bounds)
        {
            selection = bounds;
            InvalidateSceneOverlay();
        }

        /// <inheritdoc/>
        public override void Render(DrawingContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            base.Render(context);
            Rect bounds = new(Bounds.Size);
            context.FillRectangle(Background ?? Brushes.Transparent, bounds);
            if (!IsGpuActive && Frame != null)
            {
                context.DrawImage(Frame, bounds);
            }
        }

        /// <inheritdoc/>
        protected override void RenderSceneOverlay(DrawingContext context)
        {
            Rect bounds = new(Bounds.Size);
            if (overlay.ShowAxes)
            {
                using DrawingContext.PushedState offset = context.PushTransform(Matrix.CreateTranslation(0, bounds.Height - ViewportGizmos.AxesSize));
                ViewportGizmos.DrawAxes(context, overlay.Camera, overlay.LabelColor);
            }
            if (overlay.ShowCube)
            {
                using DrawingContext.PushedState offset = context.PushTransform(Matrix.CreateTranslation(bounds.Width - ViewportGizmos.CubeSize,
                    bounds.Height - ViewportGizmos.CubeSize));
                ViewportGizmos.DrawCube(context, overlay.Camera);
            }
            if (overlay.ShowTarget)
            {
                Point center = bounds.Center;
                context.DrawLine(TargetPen, center - new Vector(6, 0), center + new Vector(6, 0));
                context.DrawLine(TargetPen, center - new Vector(0, 6), center + new Vector(0, 6));
            }
            foreach ((string text, Vector3 position) in labels)
            {
                if (!overlay.Projection.TryProject(position, out Point point))
                {
                    continue;
                }

                FormattedText caption = new(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                    new Typeface("Segoe UI", weight: FontWeight.SemiBold), 12, new SolidColorBrush(overlay.LabelColor));
                context.DrawText(caption, point - new Vector(caption.Width / 2, caption.Height / 2));
            }
            if (selection is { } rectangle)
            {
                context.DrawRectangle(null, SelectionPen, rectangle);
            }
        }

        private void ReleaseBitmap()
        {
            Frame?.Dispose();
            Frame = null;
            rasterizer.ReleaseBuffers();
            cpuStrokeCache.Clear();
            cpuMeshes.Clear();
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing && !IsSceneDisposed)
            {
                ReleaseBitmap();
            }

            base.Dispose(disposing);
        }
    }
}
