using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using RectangleF = System.Drawing.RectangleF;
using Vector2 = System.Numerics.Vector2;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Rendering
{
    internal class DrawingCanvasControl : UserControl
    {
        public delegate void delegateOnMeasurementChange();

        public delegate void CanvasMouseMoveEventHandler(object? sender, EventArgs e);

        protected bool _IsBitmapRefreshRequired;

        private UnitPoint mousePoint = new(0.0, 0.0);

        internal Action? OpenContextMenu { get; set; }

        public static readonly StyledProperty<CommonCanvas> CurrentCanvasProperty =
            AvaloniaProperty.Register<DrawingCanvasControl, CommonCanvas>(nameof(CurrentCanvas));

        public static readonly StyledProperty<UnitPoint> MousePointProperty =
            AvaloniaProperty.Register<DrawingCanvasControl, UnitPoint>(nameof(MousePoint));

        private UnitPoint basePoint;
        private Vector2 otherVector;

        private Vector2 secondVector;

        private Vector2 thirdVector;

        public CommonCanvas CurrentCanvas
        {
            get => GetValue(CurrentCanvasProperty); set => _ = SetValue(CurrentCanvasProperty, value);
        }

        public UnitPoint MousePoint
        {
            get => GetValue(MousePointProperty); set => _ = SetValue(MousePointProperty, value);
        }

        public UnitPoint LastMouseWheelPoint
        {
            get => basePoint;
            private set => basePoint = value;
        }

        public UnitPoint SheetOriginPointOffset
        {
            get => mousePoint; set => mousePoint = value;
        }

        public DrawingCanvasSurface CanvasD2D { get; private set; }

        public Vector2 BitmapTranslation
        {
            get => otherVector;
            set => otherVector = value;
        }

        public Vector2 BitmapScaling
        {
            get => secondVector;
            set => secondVector = value;
        }

        public Vector2 TempLayerBitmapTranslation
        {
            get => thirdVector;
            set => thirdVector = value;
        }

        public event delegateOnMeasurementChange? OnMeasurementChange;

        public event EventHandler? ViewportPanned;

        public event CanvasMouseMoveEventHandler? CustomMouseMove;

        public DrawingCanvasControl()
        {
            CanvasD2D = new DrawingCanvasSurface
            {
                TouchContextMenuAllowed = () => CurrentCanvas?.CurrentCommand is NoneCommand or SelectCommand or MoveCommand { IsOnlyReadied: true },
                TouchContextMenuRequested = HoldTouch,
                TouchAim = AimAtShape,
                TouchTapping = () =>
                {
                    // In CAM a selected part waits to be dragged; a tap on another part selects that one instead.
                    if (CurrentCanvas?.CurrentCommand is MoveCommand { IsOnlyReadied: true })
                    {
                        CurrentCanvas.ReturnToSelecting();
                    }
                },
                TouchDrags = rested => CurrentCanvas is { IsMultiSelecting: true } or CadCanvas { CurrentCommand: SelectCommand or NoneCommand } ||
                    (!rested && CurrentCanvas?.CurrentCommand is DrawCommand { CanDrawByDragging: true }),
                TouchGrabs = GrabHandle,
                TouchHolds = () => CurrentCanvas?.SelectionRectangle == null,
                TouchDragCanceled = GiveUpTouchDrag,
                TouchLifted = () =>
                {
                    // A shape that only lay under the finger would keep looking selected.
                    if (CurrentCanvas is { DataModel: not null, CurrentCommand: SelectCommand or NoneCommand or DrawCommand } canvas)
                    {
                        canvas.DataModel.ClearMouseHoverList();
                        canvas.SnapPoint = null;
                        HideCursorImage();
                        HideCursorToolTip();
                        canvas.DoInvalidate();
                    }
                }
            };
            Loaded -= DrawingCanvasControl_Loaded;
            Loaded += DrawingCanvasControl_Loaded;
        }

        private BusyIndicatorManager? progressOverlay;
        internal BusyIndicatorManager ProgressOverlay => progressOverlay ?? throw new UnreachableException("ProgressOverlay has no value.");
        private UcCursorImage? cursorOverlay;
        private UcCursorToolTip? cursorToolTipOverlay;
        private bool cursorToolTipUpdateQueued;
        protected bool IsCursorToolTipRequested { get; private set; }
        private Point cursorToolTipRequestedLocation;
        private string cursorToolTipRequestedText = string.Empty;
        private DateTime lastDrawErrorUtc;

        protected void AttachDrawingSurface(Decorator host, BusyIndicatorManager progressOverlay)
        {
            ArgumentNullException.ThrowIfNull(host);
            host.Child = CanvasD2D;
            this.progressOverlay = progressOverlay;
            ProgressOverlay.BusyChanged += (_, _) => host.IsEnabled = !ProgressOverlay.IsBusy;
        }

        protected void AttachCursorOverlay(UcCursorImage image, UcCursorToolTip? toolTip = null)
        {
            cursorOverlay = image;
            cursorToolTipOverlay = toolTip;
        }

        internal void SetCursorImage(CommonEnums.CursorType type)
        {
            cursorOverlay?.SetCursorImage(type);
        }

        internal void ShowCursorImage(UnitPoint position, string text)
        {
            if (cursorOverlay == null)
            {
                return;
            }

            SetCursor(CommonEnums.CursorType.Blank);
            HideCursorToolTip();
            Point location = GetCursorLocation(position);
            Canvas.SetLeft(cursorOverlay, location.X - cursorOverlay.Hotspot.X);
            Canvas.SetTop(cursorOverlay, location.Y - cursorOverlay.Hotspot.Y);
            cursorOverlay.SetToolTip(text);
            cursorOverlay.IsVisible = true;
        }

        internal void HideCursorImage()
        {
            if (cursorOverlay == null)
            {
                return;
            }

            cursorOverlay.IsVisible = false;
            SetCursor(CurrentCanvas.GetCursorType());
        }

        internal void ShowCursorToolTip(UnitPoint position, string text)
        {
            if (cursorToolTipOverlay == null || cursorOverlay?.IsVisible == true)
            {
                return;
            }

            Point location = GetCursorLocation(position);
            if (IsCursorToolTipRequested && cursorToolTipRequestedLocation == location && cursorToolTipRequestedText == text)
            {
                return;
            }

            cursorToolTipRequestedLocation = location;
            cursorToolTipRequestedText = text;
            IsCursorToolTipRequested = true;
            QueueCursorToolTipUpdate();
        }

        private void QueueCursorToolTipUpdate()
        {
            if (cursorToolTipUpdateQueued)
            {
                return;
            }

            cursorToolTipUpdateQueued = true;
            Dispatcher.UIThread.Post(() =>
            {
                cursorToolTipUpdateQueued = false;
                if (cursorToolTipOverlay == null)
                {
                    return;
                }

                if (!IsCursorToolTipRequested)
                {
                    cursorToolTipOverlay.IsVisible = false;
                    return;
                }

                Canvas.SetLeft(cursorToolTipOverlay, cursorToolTipRequestedLocation.X);
                Canvas.SetTop(cursorToolTipOverlay, cursorToolTipRequestedLocation.Y);
                cursorToolTipOverlay.SetToolTip(cursorToolTipRequestedText);
                cursorToolTipOverlay.IsVisible = true;
                Dispatcher.UIThread.Post(() => KeepCursorToolTipInsideCanvas(cursorToolTipRequestedLocation), DispatcherPriority.Background);
            }, DispatcherPriority.Background);
        }

        private void KeepCursorToolTipInsideCanvas(Point preferredLocation)
        {
            if (cursorToolTipOverlay?.IsVisible != true)
            {
                return;
            }

            double maxX = Math.Max(0, Bounds.Width - cursorToolTipOverlay.Bounds.Width - 4);
            double maxY = Math.Max(0, Bounds.Height - cursorToolTipOverlay.Bounds.Height - 4);
            Canvas.SetLeft(cursorToolTipOverlay, Math.Clamp(preferredLocation.X, 0, maxX));
            Canvas.SetTop(cursorToolTipOverlay, Math.Clamp(preferredLocation.Y, 0, maxY));
        }

        internal void HideCursorToolTip()
        {
            IsCursorToolTipRequested = false;
            QueueCursorToolTipUpdate();
        }

        protected Point GetCursorLocation(UnitPoint position)
        {
            Vector2 point = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)position.X, (float)position.Y));
            double scale = TopLevel.GetTopLevel(CanvasD2D)?.RenderScaling ?? 1;
            return new Point(point.X / scale, point.Y / scale);
        }

        private void DrawingCanvasControl_Loaded(object? sender, RoutedEventArgs e)
        {
            CanvasD2D.IsReadyForRendering = false;
            CanvasD2D.RenderFrame -= CanvasD2DOnRender;
            CanvasD2D.RenderFrame += CanvasD2DOnRender;
            CanvasD2D.OnMouseLeftDown -= CanvasD2DOnMouseLeftDown;
            CanvasD2D.OnMouseLeftDown += CanvasD2DOnMouseLeftDown;
            CanvasD2D.OnMouseMiddleDown -= CanvasD2DOnMouseMiddleDown;
            CanvasD2D.OnMouseMiddleDown += CanvasD2DOnMouseMiddleDown;
            CanvasD2D.OnMouseRightDown -= CanvasD2DOnMouseRightDown;
            CanvasD2D.OnMouseRightDown += CanvasD2DOnMouseRightDown;
            CanvasD2D.OnMouseLeftDownDoubleClick -= CanvasD2DOnMouseLeftDownDoubleClick;
            CanvasD2D.OnMouseLeftDownDoubleClick += CanvasD2DOnMouseLeftDownDoubleClick;
            CanvasD2D.OnMouseMiddleDownDoubleClick -= CanvasD2DOnMouseMiddleDownDoubleClick;
            CanvasD2D.OnMouseMiddleDownDoubleClick += CanvasD2DOnMouseMiddleDownDoubleClick;
            CanvasD2D.OnMouseLeftUp -= CanvasD2DOnMouseLeftUp;
            CanvasD2D.OnMouseLeftUp += CanvasD2DOnMouseLeftUp;
            CanvasD2D.OnMouseMiddleUp -= CanvasD2DOnMouseMiddleUp;
            CanvasD2D.OnMouseMiddleUp += CanvasD2DOnMouseMiddleUp;
            CanvasD2D.OnMouseRightUp -= CanvasD2DOnMouseRightUp;
            CanvasD2D.OnMouseRightUp += CanvasD2DOnMouseRightUp;
            CanvasD2D.OnMouseMoveHandle -= CanvasD2DOnMouseMoveHandle;
            CanvasD2D.OnMouseMoveHandle += CanvasD2DOnMouseMoveHandle;
            CanvasD2D.OnMouseWheelHandle -= CanvasD2DOnMouseWheelHandle;
            CanvasD2D.OnMouseWheelHandle += CanvasD2DOnMouseWheelHandle;
            CanvasD2D.OnFrameBuffersReleased -= CanvasD2DOnFrameBuffersReleased;
            CanvasD2D.OnFrameBuffersReleased += CanvasD2DOnFrameBuffersReleased;
            CanvasD2D.OnRenderTargetChanged -= CanvasD2DOnRenderTargetChanged;
            CanvasD2D.OnRenderTargetChanged += CanvasD2DOnRenderTargetChanged;
            if (CurrentCanvas != null)
            {
                UpdateSurfaceSettings(CurrentCanvas.ConfigurationSettings);
                CurrentCanvas.DirectXCanvas = this;
            }
            CanvasD2D.IsReadyForRendering = true;
        }

        protected virtual void CanvasD2DOnFrameBuffersReleased(CanvasRenderTarget renderTarget)
        {
            CanvasD2D.PanImage?.Dispose();
            CanvasD2D.PanImage = null;
        }

        protected virtual void CanvasD2DOnRenderTargetChanged(CanvasRenderTarget renderTarget)
        {
            _IsBitmapRefreshRequired = true;
            // Android first shows the workspace a few pixels high when it is opened again, which left the origin at the top of an empty drawing.
            if (CurrentCanvas is CadCanvas { NewDrawingObject: null } canvas && canvas.DataModel.ActiveDrawingObjectCount == 0)
            {
                CanvasD2D.KeepDefaultView();
            }
        }

        protected virtual void CanvasD2DOnMouseWheelHandle(object? sender, EventArgs e)
        {
            MousePoint = new UnitPoint(CanvasD2D.MousePoint.X, CanvasD2D.MousePoint.Y);
            LastMouseWheelPoint = MousePoint;
            UpdateViewPort();
            OnMeasurementChange?.Invoke();
        }

        protected virtual void CanvasD2DOnMouseMiddleDownDoubleClick(object? sender, EventArgs e)
        {
            FitSurface(CurrentCanvas.GetObjectsForFitToWindow());
            OnMeasurementChange?.Invoke();
            DoInvalidate();
        }

        protected virtual void CanvasD2DOnMouseLeftDownDoubleClick(object? sender, EventArgs e)
        {
            CurrentCanvas.OnMouseLeftButtonDownDoubleClick(UpdatePointerPosition());
        }

        protected virtual void CanvasD2DOnMouseMoveHandle(object? sender, EventArgs e)
        {
            if (CanvasD2D.IsPanning)
            {
                MousePoint = new UnitPoint(CanvasD2D.MousePoint.X, CanvasD2D.MousePoint.Y);
                CanvasD2D.DoInvalidate();
                ViewportPanned?.Invoke(this, EventArgs.Empty);
                return;
            }
            CurrentCanvas.OnMouseMove(UpdatePointerPosition());
            CustomMouseMove?.Invoke(sender, e);
        }

        protected virtual void CanvasD2DOnMouseMiddleUp(object sender, bool viewChanged)
        {
            UpdateViewPort();
            _IsBitmapRefreshRequired = viewChanged;
            OnMeasurementChange?.Invoke();
        }

        protected virtual void CanvasD2DOnMouseLeftUp(object? sender, EventArgs e)
        {
            Graphics.Geometry.PointF position = UpdatePointerPosition();
            CurrentCanvas.MousePoint = MousePoint;
            CurrentCanvas.OnMouseLeftButtonUp(position);
        }

        protected virtual void CanvasD2DOnMouseRightDown(object? sender, EventArgs e)
        {
            if (CurrentCanvas?.CurrentCommand is ZoomCommand zoom)
            {
                _ = UpdatePointerPosition();
                zoom.Execute(MousePoint, CommandEnums.CommandSenderType.MouseDownRight);
            }
        }

        protected virtual void CanvasD2DOnMouseRightUp(object? sender, EventArgs e)
        {
            if (CurrentCanvas?.CurrentCommand is not ZoomCommand)
            {
                OpenContextMenuAtPointer();
            }
        }

        private static List<IDrawObject> ShapesUnder(CommonCanvas canvas, UnitPoint point)
        {
            // CAD looks among the shapes under the pointer, which a finger has not moved there.
            canvas.UpdateMouseHoverList(point);
            return [.. canvas.DataModel.GetHitObjects(canvas, point).Where(shape => canvas is not CadCanvas || shape.CanEditInCad)];
        }

        /// <summary>The place nearest to the finger that is on a shape, looked for in growing circles.</summary>
        private Vector2 AimAtShape(Vector2 finger, float reach)
        {
            if (CurrentCanvas is not { } canvas || canvas.CurrentCommand is not (NoneCommand or SelectCommand or MoveCommand { IsOnlyReadied: true }
                or TrimCommand or ExtendCommand or RoundCornerCommand or TwoEdgeCutCommand))
            {
                return finger;
            }

            const int rings = 5;
            const int directions = 16;
            for (int ring = 0; ring <= rings; ring++)
            {
                for (int direction = 0; direction < (ring == 0 ? 1 : directions); direction++)
                {
                    (float sin, float cos) = MathF.SinCos(direction * MathF.Tau / directions);
                    Vector2 place = finger + (new Vector2(cos, sin) * (reach * ring / rings));
                    Vector2 point = CanvasD2D.GetCanvasPointFromScreenPoint(place);
                    if (ShapesUnder(canvas, new UnitPoint(point.X, point.Y)).Count > 0)
                    {
                        return place;
                    }
                }
            }

            return finger;
        }

        private Vector2? GrabHandle(Vector2 finger)
        {
            Vector2 point = CanvasD2D.GetCanvasPointFromScreenPoint(finger);
            return (CurrentCanvas as CadCanvas)?.HandleUnder(new UnitPoint(point.X, point.Y)) is { } handle
                ? CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)handle.XWhole, (float)handle.YWhole))
                : null;
        }

        /// <summary>A finger held on a shape starts selecting several; elsewhere it opens the menu, as a right click does.</summary>
        private void HoldTouch()
        {
            Graphics.Geometry.PointF position = UpdatePointerPosition();
            if (CurrentCanvas is not { IsMultiSelecting: false } canvas ||
                ShapesUnder(canvas, MousePoint) is not { Count: > 0 } hits)
            {
                OpenContextMenuAtPointer();
                return;
            }

            bool held = hits.Any(canvas.DataModel.SelectedObjects.Contains);
            canvas.StartMultiSelect();
            if (!held)
            {
                canvas.OnMouseLeftButtonDown(position);
                canvas.OnMouseLeftButtonUp(position);
            }
        }

        private void GiveUpTouchDrag()
        {
            CurrentCanvas.SelectionRectangle = null;
            (CurrentCanvas as CadCanvas)?.GiveUpDrag();
            CurrentCanvas.DoInvalidate();
        }

        internal void OpenContextMenuAtPointer()
        {
            MousePoint = new UnitPoint(CanvasD2D.MousePoint.X, CanvasD2D.MousePoint.Y);
            if (CurrentCanvas != null)
            {
                CurrentCanvas.MousePoint = MousePoint;
            }

            OpenContextMenu?.Invoke();
        }

        protected virtual void CanvasD2DOnMouseMiddleDown(object? sender, EventArgs e)
        {
        }

        protected virtual void CanvasD2DOnMouseLeftDown(object? sender, EventArgs e)
        {
            Graphics.Geometry.PointF position = UpdatePointerPosition();
            CurrentCanvas.MousePoint = MousePoint;
            CurrentCanvas.OnMouseLeftButtonDown(position);
        }

        protected Graphics.Geometry.PointF UpdatePointerPosition()
        {
            Vector2 position = CanvasD2D.MousePoint;
            MousePoint = new UnitPoint(position.X, position.Y);
            return new Graphics.Geometry.PointF(position.X, -position.Y);
        }

        protected virtual void CanvasD2DOnRender(CanvasRenderTarget renderTarget, DrawingCanvasSurface.Bitmaps bitmaps)
        {
        }

        public void DoInvalidate()
        {
            if (!Dispatcher.UIThread.CheckAccess())
            {
                Dispatcher.UIThread.Post(DoInvalidate);
                return;
            }
            if (CurrentCanvas != null)
            {
                CanvasD2D.DoInvalidate();
            }
        }

        protected bool CreateResourcesIfNeeded(CanvasRenderTarget renderTargetD2D0)
        {
            ArgumentNullException.ThrowIfNull(renderTargetD2D0);
            if (!renderTargetD2D0.IsReady)
            {
                return false;
            }
            if (!CanvasD2D.CanvasRenderTarget.HasDisplayBrush)
            {
                InitializeDisplayBrushes(CurrentCanvas.ConfigurationSettings);
            }
            return true;
        }

        protected void DrawFallbackFrame(CanvasRenderTarget target)
        {
            if (target?.HasDisplayBrush != true || !target.IsReady)
            {
                return;
            }

            target.Clear(target.DisplayBrush.DisplayColor.BackgroundColor);
            if (CurrentCanvas is CadCanvas)
            {
                target.DrawGrid();
            }
        }

        protected void DrawFallbackFrame(CanvasRenderTarget target, Exception error)
        {
            DateTime now = DateTime.UtcNow;
            if (now - lastDrawErrorUtc >= TimeSpan.FromSeconds(1))
            {
                lastDrawErrorUtc = now;
                ExceptionHelper.LogError(error);
            }
            DrawFallbackFrame(target);
        }

        public virtual System.Drawing.Point PointFromScreen(System.Drawing.Point screenPoint)
        {
            Vector2 canvasPointFromScreenPoint = CanvasD2D.GetCanvasPointFromScreenPoint(new Vector2(screenPoint.X, screenPoint.Y));
            return new System.Drawing.Point((int)canvasPointFromScreenPoint.X, (int)canvasPointFromScreenPoint.Y);
        }

        public virtual Point PointFromScreen(Point screenPoint)
        {
            Vector2 canvasPointFromScreenPoint = CanvasD2D.GetCanvasPointFromScreenPoint(new Vector2((float)screenPoint.X, (float)screenPoint.Y));
            return new Point(canvasPointFromScreenPoint.X, canvasPointFromScreenPoint.Y);
        }

        public virtual System.Drawing.Point PointToScreen(System.Drawing.Point canvasPoint)
        {
            Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(canvasPoint.X, canvasPoint.Y));
            return new System.Drawing.Point((int)screenPointFromCanvasPoint.X, (int)screenPointFromCanvasPoint.Y);
        }

        public virtual Point PointToScreen(Point canvasPoint)
        {
            Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)canvasPoint.X, (float)canvasPoint.Y));
            return new Point(screenPointFromCanvasPoint.X, screenPointFromCanvasPoint.Y);
        }

        public virtual void FitToWindow(List<IDrawObject> objects)
        {
            FitSurface(objects);
            UpdateViewPort();
            OnMeasurementChange?.Invoke();
        }

        private void FitSurface(List<IDrawObject> objects)
        {
            if (CurrentCanvas is CadCanvas)
            {
                objects = [.. objects.SelectMany(shape => shape.VisibleDxfObjects())];
            }

            if (objects.Count == 0)
            {
                CanvasD2D.SetDefaultTransform();
            }
            else
            {
                CanvasD2D.SetFitToWindow(ShapeHelpers.RectangleHelper.GetFullBoundingRectangle(objects));
            }
        }

        public virtual void FitToWindow(Graphics.Geometry.RectangleF rectangleF)
        {
            CanvasD2D.SetFitToWindow(rectangleF);
            UpdateViewPort();
            OnMeasurementChange?.Invoke();
        }

        /// <summary>Moves the drawing on the screen without changing its scale.</summary>
        internal void MoveView(Vector2 distance)
        {
            CanvasD2D.MoveView(distance);
            UpdateViewPort();
            OnMeasurementChange?.Invoke();
            DoInvalidate();
        }

        public virtual void UpdateFromConfigurationSettings(Configuration configuration)
        {
            if (CanvasD2D != null)
            {
                ArgumentNullException.ThrowIfNull(configuration);
                UpdateSurfaceSettings(configuration);
                if (CanvasD2D.CanvasRenderTarget.IsReady)
                {
                    InitializeDisplayBrushes(configuration);
                    CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                }
            }
        }

        private void UpdateSurfaceSettings(Configuration configuration)
        {
            CanvasD2D.IsReverseZoom = configuration.IsReverseZoom;
            Color background = CanvasTheme.Background(configuration.BackgroundColor, AppTheme.IsDark);
            CanvasD2D.BackgroundColor = Color.FromRgb(background.R, background.G, background.B);
        }

        private void InitializeDisplayBrushes(Configuration configuration)
        {
            CanvasRenderTarget target = CanvasD2D.CanvasRenderTarget;
            target.InitializeDisplayBrushes(new DisplayColors(configuration, target.UsesScreenColors));
        }

        public void RefreshTheme()
        {
            if (CurrentCanvas?.DataModel == null)
            {
                return;
            }

            UpdateFromConfigurationSettings(CurrentCanvas.ConfigurationSettings);
            _IsBitmapRefreshRequired = true;
            CanvasD2D.PanImage?.Dispose();
            CanvasD2D.PanImage = null;
            foreach (ICanvasLayer layer in CurrentCanvas.DataModel.AllCanvasLayers)
            {
                layer.IsDirty = true;
                layer.IsSelectionDirty = true;
            }
            DoInvalidate();
        }

        public virtual float GetZoomValue()
        {
            // Drawing can temporarily override the viewport transform on the UI thread.
            if (Dispatcher.UIThread.CheckAccess())
            {
                CanvasRenderTarget target = CanvasD2D.CanvasRenderTarget;
                if (target.IsReady)
                {
                    float scale = target.Transform.M11;
                    if (CanvasViewport.IsValidScale(scale))
                    {
                        return scale;
                    }
                }
            }
            return CanvasD2D.ViewScale;
        }

        public virtual void Zoom(float pointerX, float pointerY, float percent = 40f)
        {
            CanvasD2D.Zoom(pointerX, pointerY, percent);
            UpdateViewPort();
            OnMeasurementChange?.Invoke();
            DoInvalidate();
        }

        public void ZoomAt(UnitPoint drawingPoint, bool zoomIn)
        {
            Vector2 pointer = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)drawingPoint.X, (float)drawingPoint.Y));
            Zoom(pointer.X, pointer.Y, zoomIn ? 40f : -40f);
        }

        protected RectangleF CalculateViewportForPan(UnitPoint unitPoint, out RectangleF previewRect, bool allowRotation = true)
        {
            _ = CanvasD2D.UpdateViewPort();
            RectangleF viewPort = CanvasD2D.ViewPort;
            Vector2 vector = new((float)unitPoint.XWhole, (float)unitPoint.YWhole);
            float num = vector.X - viewPort.Width;
            float halfHeight = allowRotation ? viewPort.Width : viewPort.Height;
            float bottom = vector.Y - halfHeight;
            float right = vector.X + viewPort.Width;
            float top = vector.Y + halfHeight;
            Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(num, top));
            Vector2 otherScreenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(right, bottom));
            float width = Math.Abs(screenPointFromCanvasPoint.X - otherScreenPointFromCanvasPoint.X);
            float height = Math.Abs(screenPointFromCanvasPoint.Y - otherScreenPointFromCanvasPoint.Y);
            RectangleF result = new(screenPointFromCanvasPoint.X, screenPointFromCanvasPoint.Y, width, height);
            previewRect = new RectangleF(num, 0f - top, right - num, top - bottom);
            return result;
        }

        public virtual Graphics.Geometry.RectangleF GetViewPort()
        {
            RectangleF viewPort = CanvasD2D.ViewPort;
            return new Graphics.Geometry.RectangleF(viewPort.X, viewPort.Y, viewPort.Width, viewPort.Height);
        }

        protected virtual void UpdateViewPort()
        {
            _ = CanvasD2D.UpdateViewPort();
            CurrentCanvas.ViewPort = GetViewPort();
        }

        protected void DrawSelectionRectangle(CanvasRenderTarget target, float strokeWidth)
        {
            if (CurrentCanvas.SelectionRectangle is not { } selection || selection.EndPoint == UnitPoint.Empty)
            {
                return;
            }

            ArgumentNullException.ThrowIfNull(target);
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            IBrush brush = colors.GetBrush(colors.SelectedObjectColor);
            target.DrawAvaloniaLayer(selection.DrawingBounds.Inflate(strokeWidth),
                context => selection.Draw(context, brush, strokeWidth), EdgeMode.Antialias);
        }

        public void SetCursor(CommonEnums.CursorType cursorType)
        {
            CanvasD2D.SetCursor(cursorType);
        }

        public virtual void ResetToNew()
        {
        }
    }
}
