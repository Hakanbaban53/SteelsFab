using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.IO;
using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using RectangleF = System.Drawing.RectangleF;

namespace SteelsFab.CadCam.Shared.Rendering
{
    internal class DrawingCanvasSurface : Control
    {
        public delegate void DelOnRender(CanvasRenderTarget renderTarget, Bitmaps bitmaps);
        public delegate void DelegateOnRenderTargetChanged(CanvasRenderTarget renderTarget);
        public delegate void PanCompletedEventHandler(object sender, bool viewChanged);

        public class Bitmaps
        {
            public Bitmap? ActiveLayerBitmap { get; set; }
            public Bitmap? TemporaryLayerBitmap { get; set; }
            public Bitmap? TemporaryLayerBitmapShadow { get; set; }

            internal void DisposeAll()
            {
                ActiveLayerBitmap?.Dispose();
                TemporaryLayerBitmap?.Dispose();
                TemporaryLayerBitmapShadow?.Dispose();
                ActiveLayerBitmap = null;
                TemporaryLayerBitmap = null;
                TemporaryLayerBitmapShadow = null;
            }
        }

        private Matrix3x2 viewTransform = Matrix3x2.Identity;
        private Vector2 panTranslation;
        private Vector2 lastPointer;
        private bool hasPointer;
        private bool hasInitialView;
        private Matrix3x2? defaultView;
        private Graphics.Geometry.RectangleF? pendingFit;
        private bool isReadyForRendering;
        private Cursor? canvasCursor;
        private CommonEnums.CursorType currentCursorType = CommonEnums.CursorType.DefaultArrow;
        private DateTime lastRenderErrorUtc;
        private readonly SolidColorBrush backgroundBrush = new(Colors.Transparent);

        public System.Drawing.Size ClientSize { get; private set; }
        private static bool isCamInitialized;
        public static bool DisableResize { get; internal set; }
        public string? AppMode { get; set; }
        public Bitmap? PanImage { get; set; }
        public RectangleF PanRect { get; set; }
        public bool IsPanning { get; set; }
        public Vector2 MousePoint { get; private set; }
        public Bitmaps LayerBitmaps { get; } = new();
        public RectangleF ViewPort { get; set; }
        public CanvasRenderTarget CanvasRenderTarget { get; } = new(screen: true);
        public bool IsReverseZoom { get; set; }
        internal Color BackgroundColor
        {
            get => backgroundBrush.Color;
            set => backgroundBrush.Color = value;
        }
        internal bool FocusOnPointerEntry { get; set; } = true;
        internal KeyModifiers InputModifiers { get; set; }

        public bool IsReadyForRendering
        {
            get => isReadyForRendering;
            set
            {
                if (isReadyForRendering == value)
                {
                    return;
                }

                isReadyForRendering = value;
                if (value)
                {
                    DoInvalidate();
                }
            }
        }

        internal float ViewScale => CanvasViewport.IsValidScale(viewTransform.M11) ? viewTransform.M11 : 1f;

        public event DelOnRender? RenderFrame;
        public event EventHandler? OnMouseMoveHandle;
        public event EventHandler? OnMouseWheelHandle;
        public event EventHandler? OnMouseLeftDown;

        internal PointerPressedEventArgs? CurrentPointerPress { get; private set; }
        private readonly TwoFingerGesture touchGesture = new();
        private readonly DispatcherTimer touchLongPressTimer;
        private IPointer? pendingTouchPointer;
        private Vector2 pendingTouchPosition;
        private Vector2 aimPosition;
        private int pendingTouchClickCount;
        private bool touchLongPressTriggered;
        private Vector2 touchPressPosition;
        /// <summary>How far a finger rolls while it taps, in device pixels.</summary>
        private float TouchMoveThreshold => 10 * CanvasRenderTarget.Density;
        private Vector2 touchGrabOffset;
        internal Func<bool>? TouchContextMenuAllowed { get; set; }
        internal Action? TouchContextMenuRequested { get; set; }

        /// <summary>True while a finger aims a point: it lands where the finger lifts, not where it touched down.</summary>
        internal Func<bool>? TouchPlacesOnRelease { get; set; }

        /// <summary>Raised before a tap, which unlike a drag never moves anything.</summary>
        internal Action? TouchTapping { get; set; }

        /// <summary>Raised when a finger left the drawing, so nothing is under the pointer any more.</summary>
        internal Action? TouchLifted { get; set; }

        /// <summary>Finds what a finger meant within the given distance, since it is wider than a line; otherwise returns the same place.</summary>
        internal Func<Vector2, float, Vector2>? TouchAim { get; set; }

        /// <summary>
        /// Whether a finger that starts moving drags at once what it pressed, instead of acting when it lifts. It is told whether the
        /// finger rested first, which is how a point is aimed.
        /// </summary>
        internal Func<bool, bool>? TouchDrags { get; set; }

        /// <summary>Finds the handle a finger is about to pull; null when it is on none.</summary>
        internal Func<Vector2, Vector2?>? TouchGrabs { get; set; }

        /// <summary>Whether the finger took hold of something, instead of drawing a selection box.</summary>
        internal Func<bool>? TouchHolds { get; set; }

        /// <summary>A second finger joined, so what was being dragged goes back.</summary>
        internal Action? TouchDragCanceled { get; set; }

        /// <summary>Whether a finger holds what it drags.</summary>
        internal bool IsDraggingByTouch { get; private set; }

        private bool touchMoved;
        private long touchPressedAt;
        private const int TouchRestMilliseconds = 350;
        public event EventHandler? OnMouseMiddleDown;
        public event EventHandler? OnMouseRightDown;
        public event EventHandler? OnMouseLeftUp;
        public event EventHandler? OnMouseRightUp;
        public event PanCompletedEventHandler? OnMouseMiddleUp;
        public event EventHandler? OnMouseLeftDownDoubleClick;
        public event EventHandler? OnMouseMiddleDownDoubleClick;
        public event DelegateOnRenderTargetChanged? OnRenderTargetChanged;
        public event DelegateOnRenderTargetChanged? OnFrameBuffersReleased;

        public DrawingCanvasSurface()
        {
            Focusable = true;
            ClipToBounds = true;
            touchLongPressTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(650)
            };
            touchLongPressTimer.Tick += TouchLongPressTimer_Tick;
            SizeChanged += (_, e) => SetClientSize(e.NewSize);
            Unloaded += (_, _) =>
            {
                CancelTouchLongPress();
                touchGesture.Cancel();
                pendingTouchPointer = null;
                ReleaseFrameBuffers();
            };
        }

        private void TouchLongPressTimer_Tick(object? sender, EventArgs e)
        {
            touchLongPressTimer.Stop();
            if (pendingTouchPointer == null || touchGesture.IsClaimed || TouchContextMenuRequested == null || TouchContextMenuAllowed?.Invoke() != true)
            {
                return;
            }

            touchLongPressTriggered = true;
            MousePoint = GetCanvasPointFromScreenPoint(AimTouch(pendingTouchPosition));
            TouchContextMenuRequested?.Invoke();
        }

        private Vector2 AimTouch(Vector2 position)
        {
            float reach = (float)(16 * (TopLevel.GetTopLevel(this)?.RenderScaling ?? 1));
            return TouchAim?.Invoke(position, reach) ?? position;
        }

        private void CancelTouchDrag()
        {
            if (IsDraggingByTouch)
            {
                IsDraggingByTouch = false;
                TouchDragCanceled?.Invoke();
            }
        }

        private void CancelTouchLongPress()
        {
            touchLongPressTimer.Stop();
            touchLongPressTriggered = false;
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
            Rect bounds = new(Bounds.Size);
            ArgumentNullException.ThrowIfNull(context);
            context.FillRectangle(backgroundBrush, bounds);
            SetClientSize(bounds.Size);
            if (!PrepareFrame())
            {
                return;
            }

            PixelSize size = CanvasRenderTarget.Size;
            // The frame is in device pixels; a scale made from the rounded-up size would resample every cached bitmap.
            double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            using DrawingContext.PushedState transform = context.PushTransform(Matrix.CreateScale(1 / scaling, 1 / scaling));
            try
            {
                CanvasRenderTarget.RenderFrame(context, DrawScene);
                if (IsAimingByTouch)
                {
                    DrawLoupe(context, size);
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                DateTime now = DateTime.UtcNow;
                if (now - lastRenderErrorUtc >= TimeSpan.FromSeconds(1))
                {
                    lastRenderErrorUtc = now;
                    ExceptionHelper.LogError(error);
                }
            }
        }

        /// <summary>True while a finger is down and will place a point where it lifts.</summary>
        internal bool IsAimingByTouch => pendingTouchPointer != null && !touchGesture.IsClaimed && !touchLongPressTriggered && TouchPlacesOnRelease?.Invoke() == true;

        /// <summary>Whether a finger, not a mouse, pressed the drawing last.</summary>
        internal bool IsTouchInput { get; private set; }

        /// <summary>How far from a small handle a finger still grabs it, in drawing units; zero for a mouse.</summary>
        internal double TouchReach => IsTouchInput ? 20 * (TopLevel.GetTopLevel(this)?.RenderScaling ?? 1) / ViewScale : 0;

        /// <summary>How much of the top is covered by the values being typed, which the enlarged view stays below.</summary>
        internal Func<double>? CoveredTop { get; set; }

        internal const double LoupeRadius = 56;

        /// <summary>
        /// The middle of the enlarged view: just above the finger, or beside it where there is no room above, on the left
        /// first because most people point with the right hand.
        /// </summary>
        internal static Point PlaceLoupe(Point finger, Size frame, double coveredTop)
        {
            const double edge = LoupeRadius + 8;
            const double reach = LoupeRadius + 44;
            double top = coveredTop + edge;
            if (finger.Y - reach >= top)
            {
                return new Point(Math.Clamp(finger.X, edge, Math.Max(edge, frame.Width - edge)), finger.Y - reach);
            }

            double x = finger.X - reach >= edge ? finger.X - reach : finger.X + reach;
            return new Point(x, Math.Clamp(finger.Y - (LoupeRadius / 2), top, Math.Max(top, frame.Height - edge)));
        }

        /// <summary>Shows what the finger covers, enlarged, beside the finger.</summary>
        private void DrawLoupe(DrawingContext context, PixelSize frame)
        {
            double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            double radius = LoupeRadius * scaling;
            Point finger = new(aimPosition.X, aimPosition.Y);
            Point center = PlaceLoupe(finger / scaling, new Size(frame.Width / scaling, frame.Height / scaling), CoveredTop?.Invoke() ?? 0) * scaling;
            EllipseGeometry lens = new(new Rect(center.X - radius, center.Y - radius, 2 * radius, 2 * radius));

            using (context.PushGeometryClip(lens))
            {
                context.FillRectangle(backgroundBrush, lens.Rect);
                using DrawingContext.PushedState zoom = context.PushTransform(
                    Matrix.CreateTranslation(-finger.X, -finger.Y) * Matrix.CreateScale(2, 2) * Matrix.CreateTranslation(center.X, center.Y));
                CanvasRenderTarget.RenderFrame(context, DrawScene);
            }

            Pen aim = new(Brushes.IndianRed, scaling);
            context.DrawLine(aim, new Point(center.X - radius, center.Y), new Point(center.X + radius, center.Y));
            context.DrawLine(aim, new Point(center.X, center.Y - radius), new Point(center.X, center.Y + radius));
            context.DrawGeometry(null, new Pen(Brushes.DimGray, 2 * scaling), lens);
        }

        private void SetClientSize(Size size)
        {
            double scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            ClientSize = new System.Drawing.Size((int)Math.Ceiling(size.Width * scale), (int)Math.Ceiling(size.Height * scale));
            CanvasRenderTarget.Density = (float)scale;
        }

        private void DrawScene()
        {
            RenderFrame?.Invoke(CanvasRenderTarget, LayerBitmaps);
        }

        private bool PrepareFrame()
        {
            if (!IsReadyForRendering || Design.IsDesignMode || (AppMode == "CAM" && !isCamInitialized))
            {
                return false;
            }

            System.Drawing.Size size = ClientSize;
            if (size.Width <= 0 || size.Height <= 0)
            {
                return false;
            }

            if (pendingFit is { } fitBounds)
            {
                SetFitToWindow(fitBounds);
            }

            PixelSize pixelSize = new(size.Width, size.Height);
            if (CanvasRenderTarget.Size == pixelSize || (CanvasRenderTarget.IsReady && DisableResize))
            {
                return true;
            }

            ReleaseFrameBuffers();
            CanvasRenderTarget.Resize(pixelSize);
            if (!hasInitialView)
            {
                SetDefaultTransform();
            }

            _ = UpdateViewPort();
            OnRenderTargetChanged?.Invoke(CanvasRenderTarget);
            return true;
        }

        private void ReleaseFrameBuffers()
        {
            OnFrameBuffersReleased?.Invoke(CanvasRenderTarget);
            if (CanvasRenderTarget.HasDisplayBrush)
            {
                CanvasRenderTarget.DisplayBrush.DisplayColor.PartFillBrushes.Clear();
            }

            LayerBitmaps.DisposeAll();
            PanImage?.Dispose();
            PanImage = null;
            CanvasRenderTarget.Resize(default);
        }

        protected override void OnPointerEntered(PointerEventArgs e)
        {
            base.OnPointerEntered(e);
            ArgumentNullException.ThrowIfNull(e);
            InputModifiers = e.KeyModifiers;
            if (FocusOnPointerEntry && !IsFocused)
            {
                _ = Focus();
            }
        }

        private Vector2 GetPointer(PointerEventArgs e)
        {
            InputModifiers = e.KeyModifiers;
            Point position = e.GetPosition(this);
            double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            return new Vector2((float)(position.X * scaling), (float)(position.Y * scaling));
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            ArgumentNullException.ThrowIfNull(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                if (touchGesture.Move(this, e, TransformTouchViewport))
                {
                    CancelTouchLongPress();
                }
                else
                {
                    Vector2 pointer = GetPointer(e);
                    if (pendingTouchPointer == e.Pointer && Vector2.Distance(pointer, touchPressPosition) > TouchMoveThreshold)
                    {
                        CancelTouchLongPress();
                        if (!touchMoved)
                        {
                            touchMoved = true;
                            bool rested = Environment.TickCount64 - touchPressedAt > TouchRestMilliseconds;
                            if (TouchDrags?.Invoke(rested) == true)
                            {
                                Vector2 grabbed = TouchGrabs?.Invoke(touchPressPosition) ?? AimTouch(touchPressPosition);
                                IsDraggingByTouch = PressPointer(grabbed, MouseButton.Left, 1, () => { });
                                // The finger seldom meets what it takes hold of; that must not jump under the finger.
                                touchGrabOffset = TouchHolds?.Invoke() == true ? grabbed - touchPressPosition : Vector2.Zero;
                            }
                        }
                    }

                    _ = MovePointer(IsDraggingByTouch ? pointer + touchGrabOffset : pointer, false);
                    if (pendingTouchPointer == e.Pointer)
                    {
                        aimPosition = pointer;
                        InvalidateVisual();
                    }
                }
                e.Handled = true;
                return;
            }
            if (MovePointer(GetPointer(e), e.GetCurrentPoint(this).Properties.IsMiddleButtonPressed))
            {
                e.Handled = true;
            }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            ArgumentNullException.ThrowIfNull(e);
            IsTouchInput = e.Pointer.Type == PointerType.Touch;
            if (IsTouchInput)
            {
                touchGesture.Press(this, e);
                if (!touchGesture.IsClaimed)
                {
                    // Delay the single-touch click until release. This prevents the first
                    // finger of a two-finger pan or pinch from creating a CAD point.
                    pendingTouchPointer = e.Pointer;
                    pendingTouchPosition = GetPointer(e);
                    touchPressPosition = pendingTouchPosition;
                    aimPosition = pendingTouchPosition;
                    InvalidateVisual();
                    pendingTouchClickCount = e.ClickCount;
                    touchLongPressTriggered = false;
                    touchMoved = false;
                    touchPressedAt = Environment.TickCount64;
                    if (TouchContextMenuRequested != null && TouchContextMenuAllowed?.Invoke() == true)
                    {
                        touchLongPressTimer.Start();
                    }
                }
                else
                {
                    CancelTouchLongPress();
                    CancelTouchDrag();
                    pendingTouchPointer = null;
                }
                e.Handled = true;
                return;
            }
            MouseButton button = e.GetCurrentPoint(this).Properties.PointerUpdateKind switch
            {
                PointerUpdateKind.LeftButtonPressed => MouseButton.Left,
                PointerUpdateKind.MiddleButtonPressed => MouseButton.Middle,
                PointerUpdateKind.RightButtonPressed => MouseButton.Right,
                PointerUpdateKind.XButton1Pressed
                    or PointerUpdateKind.XButton2Pressed
                    or PointerUpdateKind.LeftButtonReleased
                    or PointerUpdateKind.MiddleButtonReleased
                    or PointerUpdateKind.RightButtonReleased
                    or PointerUpdateKind.XButton1Released
                    or PointerUpdateKind.XButton2Released
                    or PointerUpdateKind.Other => MouseButton.None,
                _ => MouseButton.None,
            };
            PointerPressedEventArgs? previous = CurrentPointerPress;
            CurrentPointerPress = e;
            try
            {
                if (PressPointer(GetPointer(e), button, e.ClickCount, () => e.Pointer.Capture(this)))
                {
                    e.Handled = true;
                }
            }
            finally
            {
                CurrentPointerPress = previous;
            }
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            ArgumentNullException.ThrowIfNull(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                // Releasing the capture below raises OnPointerCaptureLost, which forgets the pending tap.
                bool dragged = IsDraggingByTouch;
                IsDraggingByTouch = false;
                bool tapped = !dragged && !touchGesture.IsClaimed && !touchLongPressTriggered && pendingTouchPointer == e.Pointer;
                CancelTouchLongPress();
                touchGesture.Release(e.Pointer);
                if (e.Pointer.Captured == this)
                {
                    e.Pointer.Capture(null);
                }

                if (dragged)
                {
                    _ = ReleasePointer(GetPointer(e) + touchGrabOffset, MouseButton.Left, () => { });
                }
                else if (tapped)
                {
                    PointerPressedEventArgs? previousPress = CurrentPointerPress;
                    CurrentPointerPress = null;
                    try
                    {
                        Vector2 lifted = GetPointer(e);
                        bool places = TouchPlacesOnRelease?.Invoke() == true;
                        Vector2 landing = places ? lifted : AimTouch(pendingTouchPosition);
                        // A finger rolls a little while it taps; only a real move ends somewhere else.
                        if (!places && Vector2.Distance(lifted, pendingTouchPosition) <= TouchMoveThreshold)
                        {
                            TouchTapping?.Invoke();
                            lifted = landing;
                        }

                        if (places)
                        {
                            // A quick tap has not moved; the preview still has to reach the point that is placed.
                            _ = MovePointer(landing, false);
                        }

                        _ = PressPointer(landing, MouseButton.Left, pendingTouchClickCount, () => { });
                        _ = ReleasePointer(lifted, MouseButton.Left, () => { });
                    }
                    finally
                    {
                        CurrentPointerPress = previousPress;
                        pendingTouchPointer = null;
                    }
                }
                pendingTouchPointer = null;
                TouchLifted?.Invoke();
                InvalidateVisual();
                e.Handled = true;
                return;
            }
            MouseButton button = e.GetCurrentPoint(this).Properties.PointerUpdateKind switch
            {
                PointerUpdateKind.LeftButtonReleased => MouseButton.Left,
                PointerUpdateKind.MiddleButtonReleased => MouseButton.Middle,
                PointerUpdateKind.RightButtonReleased => MouseButton.Right,
                PointerUpdateKind.LeftButtonPressed
                    or PointerUpdateKind.MiddleButtonPressed
                    or PointerUpdateKind.RightButtonPressed
                    or PointerUpdateKind.XButton1Pressed
                    or PointerUpdateKind.XButton2Pressed
                    or PointerUpdateKind.XButton1Released
                    or PointerUpdateKind.XButton2Released
                    or PointerUpdateKind.Other => MouseButton.None,
                _ => MouseButton.None,
            };
            if (ReleasePointer(GetPointer(e), button, () =>
            {
                if (e.Pointer.Captured == this)
                {
                    e.Pointer.Capture(null);
                }
            }))
            {
                e.Handled = true;
            }
        }

        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            ArgumentNullException.ThrowIfNull(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                CancelTouchLongPress();
                CancelTouchDrag();
                // Only this finger left. The other one still belongs to the zoom and must not start dragging shapes.
                touchGesture.Release(e.Pointer);
                if (pendingTouchPointer == e.Pointer)
                {
                    pendingTouchPointer = null;
                    InvalidateVisual();
                }

                return;
            }
            LosePointerCapture();
        }

        private void TransformTouchViewport(Point from, Point to, double factor)
        {
            if (!IsReadyForRendering || !CanvasRenderTarget.IsReady)
            {
                return;
            }

            float scale = (float)(TopLevel.GetTopLevel(this)?.RenderScaling ?? 1);
            SetViewTransform(CanvasViewport.ScaleAt(CanvasRenderTarget.Transform,
                new Vector2((float)from.X, (float)from.Y) * scale,
                new Vector2((float)to.X, (float)to.Y) * scale, (float)factor));
            MousePoint = GetCanvasPointFromScreenPoint(new Vector2((float)to.X, (float)to.Y) * scale);
            OnMouseWheelHandle?.Invoke(this, EventArgs.Empty);
            DoInvalidate();
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            base.OnPointerWheelChanged(e);
            if (ScrollPointer(GetPointer(e), e.Delta.Y))
            {
                e.Handled = true;
            }
        }

        internal bool MovePointer(Vector2 position, bool middlePressed)
        {
            if (!IsReadyForRendering || !CanvasRenderTarget.IsReady || (hasPointer && position == lastPointer))
            {
                return false;
            }

            if (IsPanning && middlePressed)
            {
                Matrix3x2 transform = CanvasRenderTarget.Transform;
                panTranslation += position - lastPointer;
                transform.Translation = panTranslation;
                CanvasRenderTarget.Transform = transform;
                DoInvalidate();
            }
            lastPointer = position;
            hasPointer = true;
            MousePoint = GetCanvasPointFromScreenPoint(position);
            OnMouseMoveHandle?.Invoke(this, EventArgs.Empty);
            return true;
        }

        internal bool PressPointer(Vector2 position, MouseButton button, int clickCount, Action capture)
        {
            if (!IsReadyForRendering || !CanvasRenderTarget.IsReady)
            {
                return false;
            }

            MousePoint = GetCanvasPointFromScreenPoint(position);
            switch (button)
            {
                case MouseButton.Middle:
                    if (clickCount == 1)
                    {
                        lastPointer = position;
                        hasPointer = true;
                        IsPanning = true;
                        capture();
                        OnMouseMiddleDown?.Invoke(this, EventArgs.Empty);
                    }
                    else if (clickCount == 2)
                    {
                        OnMouseMiddleDownDoubleClick?.Invoke(this, EventArgs.Empty);
                    }
                    break;
                case MouseButton.Right:
                    OnMouseRightDown?.Invoke(this, EventArgs.Empty);
                    break;
                case MouseButton.Left:
                    EventHandler? onDown = clickCount > 1 ? OnMouseLeftDownDoubleClick : OnMouseLeftDown;
                    onDown?.Invoke(this, EventArgs.Empty);
                    break;
                case MouseButton.None:
                case MouseButton.XButton1:
                case MouseButton.XButton2:
                default:
                    break;
            }
            return true;
        }

        internal bool ReleasePointer(Vector2 position, MouseButton button, Action release)
        {
            if (!IsReadyForRendering)
            {
                return false;
            }

            MousePoint = GetCanvasPointFromScreenPoint(position);
            switch (button)
            {
                case MouseButton.Middle:
                    FinishPan();
                    release();
                    break;
                case MouseButton.Right:
                    OnMouseRightUp?.Invoke(this, EventArgs.Empty);
                    break;
                case MouseButton.Left:
                    OnMouseLeftUp?.Invoke(this, EventArgs.Empty);
                    break;
                case MouseButton.None:
                case MouseButton.XButton1:
                case MouseButton.XButton2:
                default:
                    break;
            }
            return true;
        }

        internal void LosePointerCapture()
        {
            if (IsPanning)
            {
                FinishPan();
            }
        }

        private void FinishPan()
        {
            IsPanning = false;
            viewTransform = CanvasRenderTarget.Transform;
            PanImage?.Dispose();
            PanImage = null;
            bool changed = UpdateViewPort();
            OnMouseMiddleUp?.Invoke(this, changed);
            DoInvalidate();
        }

        internal bool ScrollPointer(Vector2 position, double delta)
        {
            if (!IsReadyForRendering || IsPanning || !CanvasRenderTarget.IsReady)
            {
                return false;
            }

            MousePoint = GetCanvasPointFromScreenPoint(position);
            if (delta != 0)
            {
                Zoom(position.X, position.Y, (float)((IsReverseZoom ? -40 : 40) * delta));
                OnMouseWheelHandle?.Invoke(this, EventArgs.Empty);
                DoInvalidate();
            }
            return true;
        }

        public static void InitializeRendering(DrawingCanvasSurface canvas)
        {
            if (!isCamInitialized)
            {
                isCamInitialized = true;
                canvas?.InitializeRendering();
            }
        }

        public void InitializeRendering()
        {
            DoInvalidate();
        }

        public void DoInvalidate()
        {
            InvalidateVisual();
        }

        public void ForceRenderTargetUpdate()
        {
            ReleaseFrameBuffers();
            DoInvalidate();
        }

        public void Zoom(float positionX, float positionY, float percent = 40f)
        {
            if (CanvasRenderTarget is { IsReady: true } target)
            {
                SetViewTransform(CanvasViewport.Zoom(target.Transform, new Vector2(positionX, positionY), percent));
                _ = UpdateViewPort();
            }
        }

        public bool UpdateViewPort()
        {
            Graphics.Geometry.RectangleF bounds = CanvasRenderTarget is { IsReady: true } target
                ? CanvasViewport.VisibleBounds(target.Transform, ClientSize.Width, ClientSize.Height)
                : default;
            bool result = ViewPort.Location.X != bounds.X || ViewPort.Location.Y != bounds.Y;
            ViewPort = new RectangleF((float)bounds.X, (float)bounds.Y, (float)bounds.Width, (float)bounds.Height);
            return result;
        }

        public void SetFitToWindow(Graphics.Geometry.RectangleF bounds)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                pendingFit = bounds;
                return;
            }
            pendingFit = null;
            if (CanvasViewport.Fit(bounds, ClientSize.Width, ClientSize.Height) is { } transform)
            {
                SetViewTransform(transform);
                _ = UpdateViewPort();
            }
        }

        public void SetDefaultTransform()
        {
            SetDefaultTransform(new Vector2(50f, 50f));
        }

        public void SetDefaultTransform(Vector2 vector)
        {
            pendingFit = null;
            SetViewTransform(Matrix3x2.CreateTranslation(vector.X, ClientSize.Height - vector.Y));
            defaultView = viewTransform;
        }

        /// <summary>Keeps the origin at the bottom after a size change, unless the view was moved or zoomed.</summary>
        internal void KeepDefaultView()
        {
            if (defaultView == viewTransform)
            {
                SetDefaultTransform();
                _ = UpdateViewPort();
            }
        }

        /// <summary>Moves the drawing on the screen without changing its scale.</summary>
        internal void MoveView(Vector2 distance)
        {
            if (CanvasRenderTarget is { IsReady: true } target)
            {
                SetViewTransform(target.Transform * Matrix3x2.CreateTranslation(distance));
                _ = UpdateViewPort();
            }
        }

        private void SetViewTransform(Matrix3x2 transform)
        {
            viewTransform = transform;
            hasInitialView = true;
            panTranslation = new Vector2(transform.M31, transform.M32);
            CanvasRenderTarget.Transform = transform;
        }

        public Vector2 GetCanvasPointFromScreenPoint(Vector2 vector)
        {
            if (CanvasRenderTarget is { IsReady: true } target)
            {
                Vector2 point = CanvasViewport.ToDrawingPoint(target.Transform, new Vector2(vector.X, vector.Y));
                return new Vector2(point.X, point.Y);
            }
            return Vector2.Zero;
        }

        public Vector2 GetScreenPointFromCanvasPoint(Vector2 vector)
        {
            if (CanvasRenderTarget is { IsReady: true } target)
            {
                Vector2 point = CanvasViewport.ToScreenPoint(target.Transform, new Vector2(vector.X, vector.Y));
                return new Vector2(point.X, point.Y);
            }
            return Vector2.Zero;
        }

        public void SetCursor(CommonEnums.CursorType type)
        {
            if (type == CommonEnums.CursorType.HourGlass)
            {
                return;
            }

            if (type == currentCursorType)
            {
                return;
            }

            Cursor next = type switch
            {
                CommonEnums.CursorType.None or CommonEnums.CursorType.Blank => new Cursor(StandardCursorType.None),
                CommonEnums.CursorType.Crosshair => LoadCursor("crosshair84x84.png", new PixelPoint(42, 42)),
                CommonEnums.CursorType.ArrowWithSquare => LoadCursor("selection-arrow.png", new PixelPoint(4, 4)),
                CommonEnums.CursorType.Move => new Cursor(StandardCursorType.SizeAll),
                CommonEnums.CursorType.Hand => new Cursor(StandardCursorType.Hand),
                CommonEnums.CursorType.Rotate => LoadCursor("Rotate32x32.png", new PixelPoint(16, 16)),
                CommonEnums.CursorType.HourGlass
                    or CommonEnums.CursorType.DefaultArrow => new Cursor(StandardCursorType.Arrow),
                _ => new Cursor(StandardCursorType.Arrow),
            };
            Cursor? previous = canvasCursor;
            Cursor = canvasCursor = next;
            previous?.Dispose();
            currentCursorType = type;
        }

        private static Cursor LoadCursor(string name, PixelPoint hotSpot)
        {
            using Stream stream = AssetLoader.Open(new Uri("avares://SteelsFab.CadCam/Cursors/" + name));
            using Bitmap bitmap = new(stream);
            return new Cursor(bitmap, hotSpot);
        }
    }
}
