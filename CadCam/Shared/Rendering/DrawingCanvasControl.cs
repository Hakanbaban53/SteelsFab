using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using RectangleF = System.Drawing.RectangleF;
using Vector2 = System.Numerics.Vector2;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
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

        private UnitPoint unitPoint_0 = new(0.0, 0.0);

        private delegateOnMeasurementChange? delegateOnMeasurementChange_0;

        private CanvasMouseMoveEventHandler? delOnMouseMoveHanldle_0;

        internal Action? OpenContextMenu { get; set; }

        public static readonly StyledProperty<CommonCanvas> CurrentCanvasProperty =
            AvaloniaProperty.Register<DrawingCanvasControl, CommonCanvas>(nameof(CurrentCanvas));

        public static readonly StyledProperty<UnitPoint> MousePointProperty =
            AvaloniaProperty.Register<DrawingCanvasControl, UnitPoint>(nameof(MousePoint));

        [CompilerGenerated]
        private UnitPoint unitPoint_1;
        [CompilerGenerated]
        private Vector2 vector2_0;

        [CompilerGenerated]
        private Vector2 vector2_1;

        [CompilerGenerated]
        private Vector2 vector2_2;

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
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
            private set => unitPoint_1 = value;
        }

        public UnitPoint SheetOriginPointOffset
        {
            get => unitPoint_0; set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        public DrawingCanvasSurface CanvasD2D
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        public Vector2 BitmapTranslation
        {
            [CompilerGenerated]
            get => vector2_0; [CompilerGenerated]
            set => vector2_0 = value;
        }

        public Vector2 BitmapScaling
        {
            [CompilerGenerated]
            get => vector2_1; [CompilerGenerated]
            set => vector2_1 = value;
        }

        public Vector2 TempLayerBitmapTranslation
        {
            [CompilerGenerated]
            get => vector2_2; [CompilerGenerated]
            set => vector2_2 = value;
        }

        public float StrokeWidth => 1f / GetZoomValue();

        public event delegateOnMeasurementChange OnMeasurementChange
        {
            add
            {
                delegateOnMeasurementChange? delegateOnMeasurementChange2 = delegateOnMeasurementChange_0;
                delegateOnMeasurementChange? delegateOnMeasurementChange3;
                do
                {
                    delegateOnMeasurementChange3 = delegateOnMeasurementChange2;
                    delegateOnMeasurementChange value2 = (delegateOnMeasurementChange)Delegate.Combine(delegateOnMeasurementChange3, value);
                    delegateOnMeasurementChange2 = Interlocked.CompareExchange(ref delegateOnMeasurementChange_0, value2, delegateOnMeasurementChange3);
                }
                while ((object?)delegateOnMeasurementChange2 != delegateOnMeasurementChange3);
            }
            remove
            {
                delegateOnMeasurementChange? delegateOnMeasurementChange2 = delegateOnMeasurementChange_0;
                delegateOnMeasurementChange? delegateOnMeasurementChange3;
                do
                {
                    delegateOnMeasurementChange3 = delegateOnMeasurementChange2;
                    delegateOnMeasurementChange? value2 = (delegateOnMeasurementChange?)Delegate.Remove(delegateOnMeasurementChange3, value);
                    delegateOnMeasurementChange2 = Interlocked.CompareExchange(ref delegateOnMeasurementChange_0, value2, delegateOnMeasurementChange3);
                }
                while ((object?)delegateOnMeasurementChange2 != delegateOnMeasurementChange3);
            }
        }

        public event EventHandler? ViewportPanned;

        public event CanvasMouseMoveEventHandler CustomMouseMove
        {
            add
            {
                CanvasMouseMoveEventHandler? delOnMouseMoveHanldle2 = delOnMouseMoveHanldle_0;
                CanvasMouseMoveEventHandler? delOnMouseMoveHanldle3;
                do
                {
                    delOnMouseMoveHanldle3 = delOnMouseMoveHanldle2;
                    CanvasMouseMoveEventHandler value2 = (CanvasMouseMoveEventHandler)Delegate.Combine(delOnMouseMoveHanldle3, value);
                    delOnMouseMoveHanldle2 = Interlocked.CompareExchange(ref delOnMouseMoveHanldle_0, value2, delOnMouseMoveHanldle3);
                }
                while ((object?)delOnMouseMoveHanldle2 != delOnMouseMoveHanldle3);
            }
            remove
            {
                CanvasMouseMoveEventHandler? delOnMouseMoveHanldle2 = delOnMouseMoveHanldle_0;
                CanvasMouseMoveEventHandler? delOnMouseMoveHanldle3;
                do
                {
                    delOnMouseMoveHanldle3 = delOnMouseMoveHanldle2;
                    CanvasMouseMoveEventHandler? value2 = (CanvasMouseMoveEventHandler?)Delegate.Remove(delOnMouseMoveHanldle3, value);
                    delOnMouseMoveHanldle2 = Interlocked.CompareExchange(ref delOnMouseMoveHanldle_0, value2, delOnMouseMoveHanldle3);
                }
                while ((object?)delOnMouseMoveHanldle2 != delOnMouseMoveHanldle3);
            }
        }

        public DrawingCanvasControl()
        {
            CanvasD2D = new DrawingCanvasSurface
            {
                TouchContextMenuAllowed = () => CurrentCanvas?.CurrentCommand is NoneCommand or SelectCommand,
                TouchContextMenuRequested = OpenContextMenuAtPointer
            };
            Loaded -= DrawingCanvasControl_Loaded;
            Loaded += DrawingCanvasControl_Loaded;
        }

        private BusyIndicatorManager? progressOverlay;
        internal BusyIndicatorManager ProgressOverlay => progressOverlay ?? throw new UnreachableException("ProgressOverlay has no value.");
        private UcCursorImage? cursorOverlay;
        private UcCursorToolTip? cursorToolTipOverlay;
        private bool cursorToolTipUpdateQueued;
        private bool cursorToolTipRequestedVisible;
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
            if (cursorToolTipRequestedVisible && cursorToolTipRequestedLocation == location && cursorToolTipRequestedText == text)
            {
                return;
            }

            cursorToolTipRequestedLocation = location;
            cursorToolTipRequestedText = text;
            cursorToolTipRequestedVisible = true;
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

                if (!cursorToolTipRequestedVisible)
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
            cursorToolTipRequestedVisible = false;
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
        }

        protected virtual void CanvasD2DOnMouseWheelHandle(object? sender, EventArgs e)
        {
            MousePoint = new UnitPoint(CanvasD2D.MousePoint.X, CanvasD2D.MousePoint.Y);
            LastMouseWheelPoint = MousePoint;
            UpdateViewPort();
            delegateOnMeasurementChange_0?.Invoke();
        }

        protected virtual void CanvasD2DOnMouseMiddleDownDoubleClick(object? sender, EventArgs e)
        {
            FitSurface(CurrentCanvas.GetObjectsForFitToWindow());
            delegateOnMeasurementChange_0?.Invoke();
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
            delOnMouseMoveHanldle_0?.Invoke(sender, e);
        }

        protected virtual void CanvasD2DOnMouseMiddleUp(object sender, bool viewChanged)
        {
            UpdateViewPort();
            _IsBitmapRefreshRequired = viewChanged;
            delegateOnMeasurementChange_0?.Invoke();
        }

        protected virtual void CanvasD2DOnMouseLeftUp(object? sender, EventArgs e)
        {
            SteelsFab.CadCam.Shared.Graphics.Geometry.PointF position = UpdatePointerPosition();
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

        private void OpenContextMenuAtPointer()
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
            SteelsFab.CadCam.Shared.Graphics.Geometry.PointF position = UpdatePointerPosition();
            CurrentCanvas.MousePoint = MousePoint;
            CurrentCanvas.OnMouseLeftButtonDown(position);
        }

        protected SteelsFab.CadCam.Shared.Graphics.Geometry.PointF UpdatePointerPosition()
        {
            Vector2 position = CanvasD2D.MousePoint;
            MousePoint = new UnitPoint(position.X, position.Y);
            return new SteelsFab.CadCam.Shared.Graphics.Geometry.PointF(position.X, -position.Y);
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

        public virtual System.Drawing.Point PointFromScreen(System.Drawing.Point point0)
        {
            Vector2 canvasPointFromScreenPoint = CanvasD2D.GetCanvasPointFromScreenPoint(new Vector2(point0.X, point0.Y));
            return new System.Drawing.Point((int)canvasPointFromScreenPoint.X, (int)canvasPointFromScreenPoint.Y);
        }

        public virtual Point PointFromScreen(Point point0)
        {
            Vector2 canvasPointFromScreenPoint = CanvasD2D.GetCanvasPointFromScreenPoint(new Vector2((float)point0.X, (float)point0.Y));
            return new Point(canvasPointFromScreenPoint.X, canvasPointFromScreenPoint.Y);
        }

        public virtual System.Drawing.Point PointToScreen(System.Drawing.Point point0)
        {
            Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(point0.X, point0.Y));
            return new System.Drawing.Point((int)screenPointFromCanvasPoint.X, (int)screenPointFromCanvasPoint.Y);
        }

        public virtual Point PointToScreen(Point point0)
        {
            Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)point0.X, (float)point0.Y));
            return new Point(screenPointFromCanvasPoint.X, screenPointFromCanvasPoint.Y);
        }

        public virtual void FitToWindow(List<IDrawObject> list0)
        {
            FitSurface(list0);
            UpdateViewPort();
            delegateOnMeasurementChange_0?.Invoke();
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

        public virtual void FitToWindow(SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF rectangleF0)
        {
            CanvasD2D.SetFitToWindow(rectangleF0);
            UpdateViewPort();
            delegateOnMeasurementChange_0?.Invoke();
        }

        public virtual void UpdateFromConfigurationSettings(Configuration configuration0)
        {
            if (CanvasD2D != null)
            {
                ArgumentNullException.ThrowIfNull(configuration0);
                UpdateSurfaceSettings(configuration0);
                if (CanvasD2D.CanvasRenderTarget.IsReady)
                {
                    InitializeDisplayBrushes(configuration0);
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

        public virtual void Zoom(float float0, float float1, float float2 = 40f)
        {
            CanvasD2D.Zoom(float0, float1, float2);
            UpdateViewPort();
            delegateOnMeasurementChange_0?.Invoke();
            DoInvalidate();
        }

        public void ZoomAt(UnitPoint drawingPoint, bool zoomIn)
        {
            Vector2 pointer = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)drawingPoint.X, (float)drawingPoint.Y));
            Zoom(pointer.X, pointer.Y, zoomIn ? 40f : -40f);
        }

        protected RectangleF CalculateViewportForPan(UnitPoint unitPoint2, out RectangleF rectangleF0, bool allowRotation = true)
        {
            _ = CanvasD2D.UpdateViewPort();
            RectangleF viewPort = CanvasD2D.ViewPort;
            Vector2 vector = new((float)unitPoint2.XWhole, (float)unitPoint2.YWhole);
            float num = vector.X - viewPort.Width;
            float halfHeight = allowRotation ? viewPort.Width : viewPort.Height;
            float num2 = vector.Y - halfHeight;
            float num3 = vector.X + viewPort.Width;
            float num4 = vector.Y + halfHeight;
            Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(num, num4));
            Vector2 screenPointFromCanvasPoint2 = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(num3, num2));
            float width = Math.Abs(screenPointFromCanvasPoint.X - screenPointFromCanvasPoint2.X);
            float height = Math.Abs(screenPointFromCanvasPoint.Y - screenPointFromCanvasPoint2.Y);
            RectangleF result = new(screenPointFromCanvasPoint.X, screenPointFromCanvasPoint.Y, width, height);
            rectangleF0 = new RectangleF(num, 0f - num4, num3 - num, num4 - num2);
            return result;
        }

        public virtual SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF GetViewPort()
        {
            RectangleF viewPort = CanvasD2D.ViewPort;
            return new SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF(viewPort.X, viewPort.Y, viewPort.Width, viewPort.Height);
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

        public void SetCursor(CommonEnums.CursorType cursorType0)
        {
            CanvasD2D.SetCursor(cursorType0);
        }

        public virtual void ResetToNew()
        {
        }

    }
}
