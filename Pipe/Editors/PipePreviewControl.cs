using SteelsCAM.Pipe.Geometry;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Styling;
using SteelsCAM.Appearance;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using RasterColor = System.Drawing.Color;

namespace SteelsCAM.Pipe.Editors
{
    internal sealed class PipePreviewControl : SceneView
    {
        private static readonly Cursor OrbitCursor = new(StandardCursorType.Hand);
        private static readonly Cursor PanCursor = new(StandardCursorType.SizeAll);
        internal const float IsometricElevation = PipeCatalogArt.IsometricElevation;
        internal const float IsometricAzimuth = PipeCatalogArt.IsometricAzimuth;
        internal IReadOnlyList<PipePreviewPart> Model { get; private set; } = [];
        private Vector3 center;
        private float radius = 1;
        private float zoom = 1;
        private readonly TwoFingerGesture touchGesture = new();
        private Vector2 pan;
        private Point dragFrom;
        private IPointer? dragPointer;
        private PointerUpdateKind dragButton;
        private bool wireframe;
        private WriteableBitmap? frame;
        private PipeCatalogArt.Raster? raster;
        private PipeGpuPreview? gpuModel;
        private PreviewState? submitted;
        private PreviewState? rasterized;

        private readonly record struct PreviewState(PixelSize Size, float Dpi, float Pitch, float Yaw, float Zoom,
            Vector2 Pan, int Selected, bool Wireframe, bool Guides, bool Dark);
        internal int HighlightedPart { get; private set; } = -1;
        internal event Action? OrbitChanged;
        internal event Action? ViewChanged;

        internal float Elevation { get; private set; } = IsometricElevation;
        internal float Azimuth { get; private set; } = IsometricAzimuth;
        internal bool ShowOrientation { get; private set; } = true;

        internal PipePreviewControl()
        {
            Name = "glControl1";
            AutomationProperties.SetAutomationId(this, Name);
            AutomationProperties.SetName(this, PipeEditorText.PipeText("3DAssemblyView"));
            ClipToBounds = true;
            Focusable = true;
            ActualThemeVariantChanged += (_, _) => InvalidatePreview();
            SizeChanged += (_, _) => InvalidateSceneOverlay();
        }

        internal void SetModel(params PipePreviewPart[] model)
        {
            bool firstModel = Model.Count == 0;
            Model = model;
            gpuModel = null;
            submitted = null;
            rasterized = null;
            if (model.Length == 0)
            {
                SubmitGpuFrame(new SceneFrame(default, [], [], default, [], 0));
            }

            (center, radius) = PipeTemplateModel.GetFrame(model);
            if (firstModel)
            {
                Fit();
            }
            else
            {
                InvalidatePreview();
            }
        }

        internal void SetView(float elevation, float azimuth)
        {
            float nextPitch = (float)Math.IEEERemainder(elevation, 360);
            float nextYaw = (float)Math.IEEERemainder(azimuth, 360);
            if (Elevation == nextPitch && Azimuth == nextYaw)
            {
                return;
            }

            Elevation = nextPitch;
            Azimuth = nextYaw;
            ViewChanged?.Invoke();
            InvalidatePreview();
        }

        internal void SetOrientation(bool value)
        {
            if (ShowOrientation == value)
            {
                return;
            }

            ShowOrientation = value;
            InvalidatePreview();
        }

        internal void SetWireframe(bool value)
        {
            wireframe = value;
            InvalidatePreview();
        }

        internal void Highlight(int part)
        {
            if (HighlightedPart == part)
            {
                return;
            }

            HighlightedPart = part;
            InvalidatePreview();
        }

        internal void Fit()
        {
            zoom = 1;
            pan = Vector2.Zero;
            InvalidatePreview();
        }

        public override void Render(DrawingContext context)
        {
            Rect bounds = new(Bounds.Size);
            if (IsSceneDisposed || bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            bool dark = ActualThemeVariant == ThemeVariant.Dark;
            ThemeColors colors = new(dark);
            context.FillRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(PipeCatalogCard.ColorFromRgb(dark ? 0x213042u : 0xE5EFFAu), 0),
                    new GradientStop(PipeCatalogCard.ColorFromRgb(colors.Canvas), 1)
                }
            }, bounds);
            if (Model.Count == 0)
            {
                return;
            }

            double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            float dpi = (float)scaling;
            PixelSize size = GlSceneControl.FramebufferSize(bounds.Size, scaling);
            (Vector3 Right, Vector3 Up, Vector3 Eye) camera = PipeCatalogArt.Camera(Elevation, Azimuth);
            PipeCatalogArt.PreviewLines lines = new(
                RasterColor.FromArgb(unchecked((int)(0xFF000000u | colors.Text))),
                RasterColor.FromArgb(unchecked((int)(0xFF000000u | colors.Muted))),
                dark ? RasterColor.FromArgb(80, 110, 135) : RasterColor.FromArgb(201, 219, 232),
                RasterColor.FromArgb(255, 202, 119), RasterColor.FromArgb(62, 39, 18), dpi);
            PreviewState state = new(size, dpi, Elevation, Azimuth, zoom, pan, HighlightedPart, wireframe, ShowOrientation, dark);
            if (CanSubmitGpuFrame && submitted != state)
            {
                Matrix4x4 transform = PipeCatalogArt.FitProjection(Model, camera, size.Width, size.Height,
                    zoom, pan.X * dpi, pan.Y * dpi, (center, radius));
                float depthScale = new Vector3(transform.M13, transform.M23, transform.M33).Length();
                float depthExtent = Math.Max(1, ((center.Length() + radius) * depthScale) + 1);
                SceneProjection projection = SceneProjection.FromScreen(transform, size, camera.Eye, depthExtent);
                Vector3 light = PipeCatalogArt.PreviewLight(camera);
                gpuModel ??= new PipeGpuPreview(Model);
                SubmitGpuFrame(gpuModel.Frame(projection, .35f / depthExtent, light, dark,
                    wireframe, ShowOrientation, HighlightedPart, lines));
                submitted = state;
            }

            if (!IsGpuActive)
            {
                if (frame?.PixelSize != size || raster == null)
                {
                    ReleaseBitmap();
                    frame = new WriteableBitmap(size, new Avalonia.Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
                    raster = new PipeCatalogArt.Raster(size.Width, size.Height);
                }
                if (rasterized != state)
                {
                    int[] pixels = PipeCatalogArt.Draw(raster, Model, dark, camera, zoom, pan.X * dpi, pan.Y * dpi,
                        HighlightedPart, wireframe, ShowOrientation, (center, radius), lines);
                    using ILockedFramebuffer buffer = frame.Lock();
                    for (int y = 0; y < size.Height; y++)
                    {
                        Marshal.Copy(pixels, y * size.Width, buffer.Address + (y * buffer.RowBytes), size.Width);
                    }

                    rasterized = state;
                    RecordCpuDraw();
                }
                context.DrawImage(frame, bounds);
            }
        }

        protected override void RenderSceneOverlay(DrawingContext context)
        {
            if (ShowOrientation && Model.Count > 0)
            {
                (Vector3 Right, Vector3 Up, _) = PipeCatalogArt.Camera(Elevation, Azimuth);
                DrawOrientationAxes(context, Right, Up, new ThemeColors(ActualThemeVariant == ThemeVariant.Dark));
            }
        }

        protected override void OnRenderingChanged()
        {
            if (IsGpuActive)
            {
                ReleaseBitmap();
            }

            InvalidatePreview();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            ReleaseBitmap();
            gpuModel = null;
            submitted = null;
        }

        private void InvalidatePreview()
        {
            InvalidateVisual();
            InvalidateSceneOverlay();
        }

        private void ReleaseBitmap()
        {
            frame?.Dispose();
            frame = null;
            raster = null;
            rasterized = null;
        }

        private void DrawOrientationAxes(DrawingContext context, Vector3 right, Vector3 up, ThemeColors colors)
        {
            const float x = 35;
            double y = Bounds.Height - 35;
            const float length = 22;
            const float diskRadius = length * 1.45f;
            context.DrawEllipse(new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Surface)),
                null, new Point(x, y), diskRadius, diskRadius);
            DrawAxis(Vector3.UnitX, colors.Danger, 'X');
            DrawAxis(Vector3.UnitY, colors.Success, 'Y');
            DrawAxis(Vector3.UnitZ, colors.Accent, 'Z');

            void DrawAxis(Vector3 axis, uint color, char label)
            {
                Vector2 direction = new(Vector3.Dot(right, axis), Vector3.Dot(up, axis));
                if (direction.LengthSquared() < 0.012f)
                {
                    return;
                }

                float tipX = x + (direction.X * length);
                double tipY = y - (direction.Y * length);
                Vector2 labelPosition = Vector2.Normalize(direction) * 7;
                float tx = tipX + labelPosition.X;
                double ty = tipY - labelPosition.Y;
                if (Math.Abs(Elevation) < 12 && label != 'Y')
                {
                    ty -= label == 'X' ? -6 : 6;
                }

                const float h = 2.5f;
                Pen pen = new(new SolidColorBrush(PipeCatalogCard.ColorFromRgb(color)), 1.25);
                context.DrawLine(pen, new Point(x, y), new Point(tipX, tipY));
                switch (label)
                {
                    case 'X':
                        Stroke(-h, -h, h, h);
                        Stroke(-h, h, h, -h);
                        break;
                    case 'Y':
                        Stroke(-h, h, 0, 0);
                        Stroke(h, h, 0, 0);
                        Stroke(0, 0, 0, -h);
                        break;
                    default:
                        Stroke(-h, h, h, h);
                        Stroke(h, h, -h, -h);
                        Stroke(-h, -h, h, -h);
                        break;
                }

                void Stroke(float x0, float y0, float x1, float y1)
                {
                    context.DrawLine(pen, new Point(tx + x0, ty - y0), new Point(tx + x1, ty - y1));
                }
            }
        }

        protected override void OnPointerEntered(PointerEventArgs e)
        {
            base.OnPointerEntered(e);
            if (TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is not TextBox)
            {
                _ = Focus(NavigationMethod.Pointer);
            }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                touchGesture.Press(this, e);
                if (touchGesture.IsClaimed)
                {
                    dragPointer?.Capture(null);
                    dragPointer = null;
                    e.Handled = true;
                    return;
                }
            }
            _ = Focus(NavigationMethod.Pointer);
            PointerPoint point = e.GetCurrentPoint(this);
            PointerUpdateKind button = point.Properties.PointerUpdateKind;
            if (button == PointerUpdateKind.LeftButtonPressed && e.ClickCount == 2)
            {
                Fit();
                e.Handled = true;
                return;
            }
            if (e.ClickCount != 1 || button is not (PointerUpdateKind.LeftButtonPressed
                or PointerUpdateKind.MiddleButtonPressed or PointerUpdateKind.RightButtonPressed))
            {
                return;
            }

            dragFrom = point.Position;
            dragButton = button;
            dragPointer = e.Pointer;
            dragPointer.Capture(this);
            Cursor = IsOrbit(e.KeyModifiers) ? OrbitCursor : PanCursor;
            e.Handled = true;
        }

        private bool IsOrbit(KeyModifiers modifiers)
        {
            return dragButton == PointerUpdateKind.LeftButtonPressed && (modifiers & KeyModifiers.Shift) == 0;
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (e.Pointer.Type == PointerType.Touch && touchGesture.IsClaimed)
            {
                _ = touchGesture.Move(this, e, (_, point, factor) => ZoomAt(point, (float)factor));
                e.Handled = true;
                return;
            }
            if (dragPointer != e.Pointer)
            {
                return;
            }

            Point position = e.GetPosition(this);
            float dx = (float)(position.X - dragFrom.X);
            float dy = (float)(position.Y - dragFrom.Y);
            if (IsOrbit(e.KeyModifiers))
            {
                SetView(Elevation + (dy * 0.55f), Azimuth + (dx * 0.55f));
                OrbitChanged?.Invoke();
            }
            else
            {
                pan += new Vector2(dx, dy);
            }
            dragFrom = position;
            InvalidatePreview();
            e.Handled = true;
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                bool claimed = touchGesture.IsClaimed;
                touchGesture.Release(e.Pointer);
                if (claimed)
                {
                    e.Handled = true;
                    return;
                }
            }
            if (dragPointer != e.Pointer)
            {
                return;
            }

            PointerUpdateKind released = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
            if ((dragButton, released) is (PointerUpdateKind.LeftButtonPressed, PointerUpdateKind.LeftButtonReleased)
                or (PointerUpdateKind.MiddleButtonPressed, PointerUpdateKind.MiddleButtonReleased)
                or (PointerUpdateKind.RightButtonPressed, PointerUpdateKind.RightButtonReleased))
            {
                dragPointer.Capture(null);
                e.Handled = true;
            }
        }

        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                touchGesture.Release(e.Pointer);
            }

            dragPointer = null;
            Cursor = null;
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            base.OnPointerWheelChanged(e);
            ZoomAt(e.GetPosition(this), (float)Math.Pow(1.18, e.Delta.Y));
            e.Handled = true;
        }

        private void ZoomAt(Point point, float factor)
        {
            float next = Math.Max(0.15f, Math.Min(30, zoom * factor));
            Point offset = point - new Rect(Bounds.Size).Center;
            Vector2 cursor = new((float)offset.X, (float)offset.Y);
            pan = cursor - ((cursor - pan) * (next / zoom));
            zoom = next;
            InvalidatePreview();
        }

        internal void ZoomBy(float factor)
        {
            ZoomAt(new Rect(Bounds.Size).Center, factor);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Handled || e.KeyModifiers != KeyModifiers.None)
            {
                return;
            }

            if (e.Key == Key.Home)
            {
                Fit();
            }
            else if (e.Key == Key.Left)
            {
                SetView(Elevation, Azimuth - 10);
                OrbitChanged?.Invoke();
            }
            else if (e.Key == Key.Right)
            {
                SetView(Elevation, Azimuth + 10);
                OrbitChanged?.Invoke();
            }
            else if (e.Key == Key.Up)
            {
                SetView(Elevation - 10, Azimuth);
                OrbitChanged?.Invoke();
            }
            else if (e.Key == Key.Down)
            {
                SetView(Elevation + 10, Azimuth);
                OrbitChanged?.Invoke();
            }
            else if (e.Key is Key.Add or Key.OemPlus)
            {
                ZoomBy(1.18f);
            }
            else if (e.Key is Key.Subtract or Key.OemMinus)
            {
                ZoomBy(1 / 1.18f);
            }
            else
            {
                return;
            }
            e.Handled = true;
        }

        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new PreviewPeer(this);
        }

        private sealed class PreviewPeer(PipePreviewControl view) : ControlAutomationPeer(view)
        {
            protected override AutomationControlType GetAutomationControlTypeCore()
            {
                return AutomationControlType.Pane;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !IsSceneDisposed)
            {
                ReleaseBitmap();
                gpuModel = null;
                submitted = null;
            }

            base.Dispose(disposing);
        }
    }
}
