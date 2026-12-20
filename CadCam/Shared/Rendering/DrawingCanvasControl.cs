using RectangleF = System.Drawing.RectangleF;
using Vector2 = System.Numerics.Vector2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.Rendering;

public class DrawingCanvasControl : UserControl
{
	public delegate void delegateOnMeasurementChange();

	public delegate void delOnMouseMoveHanldle(object sender, EventArgs e);

	protected bool _IsBitmapRefreshRequired;

	private UnitPoint unitPoint_0 = new UnitPoint(0.0, 0.0);

	private delegateOnMeasurementChange delegateOnMeasurementChange_0;

	private delOnMouseMoveHanldle delOnMouseMoveHanldle_0;

	internal Action OpenContextMenu { get; set; }

	public static readonly StyledProperty<CommonCanvas> CurrentCanvasProperty =
		AvaloniaProperty.Register<DrawingCanvasControl, CommonCanvas>(nameof(CurrentCanvas));

	public static readonly StyledProperty<UnitPoint> MousePointProperty =
		AvaloniaProperty.Register<DrawingCanvasControl, UnitPoint>(nameof(MousePoint));

	[CompilerGenerated]
	private UnitPoint unitPoint_1;

	[CompilerGenerated]
	private DrawingCanvasSurface canvasDirect2D_0;

	[CompilerGenerated]
	private Vector2 vector2_0;

	[CompilerGenerated]
	private Vector2 vector2_1;

	[CompilerGenerated]
	private Vector2 vector2_2;

	public CommonCanvas CurrentCanvas
	{
		get
		{
			return GetValue(CurrentCanvasProperty);
		}
		set
		{
			SetValue(CurrentCanvasProperty, value);
		}
	}

	public UnitPoint MousePoint
	{
		get
		{
			return GetValue(MousePointProperty);
		}
		set
		{
			SetValue(MousePointProperty, value);
		}
	}

	public UnitPoint LastMouseWheelPoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_1;
		}
		[CompilerGenerated]
		private set
		{
			unitPoint_1 = value;
		}
	}

	public UnitPoint SheetOriginPointOffset
	{
		get
		{
			return unitPoint_0;
		}
		set
		{
			unitPoint_0 = value;
		}
	}

	public DrawingCanvasSurface CanvasD2D
	{
		[CompilerGenerated]
		get
		{
			return canvasDirect2D_0;
		}
		[CompilerGenerated]
		private set
		{
			canvasDirect2D_0 = value;
		}
	}

	public Vector2 BitmapTranslation
	{
		[CompilerGenerated]
		get
		{
			return vector2_0;
		}
		[CompilerGenerated]
		set
		{
			vector2_0 = value;
		}
	}

	public Vector2 BitmapScaling
	{
		[CompilerGenerated]
		get
		{
			return vector2_1;
		}
		[CompilerGenerated]
		set
		{
			vector2_1 = value;
		}
	}

	public Vector2 TempLayerBitmapTranslation
	{
		[CompilerGenerated]
		get
		{
			return vector2_2;
		}
		[CompilerGenerated]
		set
		{
			vector2_2 = value;
		}
	}

	public float StrokeWidth => 1f / GetZoomValue();

	public event delegateOnMeasurementChange OnMeasurementChange
	{
		add
		{
			delegateOnMeasurementChange delegateOnMeasurementChange2 = delegateOnMeasurementChange_0;
			delegateOnMeasurementChange delegateOnMeasurementChange3;
			do
			{
				delegateOnMeasurementChange3 = delegateOnMeasurementChange2;
				delegateOnMeasurementChange value2 = (delegateOnMeasurementChange)Delegate.Combine(delegateOnMeasurementChange3, value);
				delegateOnMeasurementChange2 = Interlocked.CompareExchange(ref delegateOnMeasurementChange_0, value2, delegateOnMeasurementChange3);
			}
			while ((object)delegateOnMeasurementChange2 != delegateOnMeasurementChange3);
		}
		remove
		{
			delegateOnMeasurementChange delegateOnMeasurementChange2 = delegateOnMeasurementChange_0;
			delegateOnMeasurementChange delegateOnMeasurementChange3;
			do
			{
				delegateOnMeasurementChange3 = delegateOnMeasurementChange2;
				delegateOnMeasurementChange value2 = (delegateOnMeasurementChange)Delegate.Remove(delegateOnMeasurementChange3, value);
				delegateOnMeasurementChange2 = Interlocked.CompareExchange(ref delegateOnMeasurementChange_0, value2, delegateOnMeasurementChange3);
			}
			while ((object)delegateOnMeasurementChange2 != delegateOnMeasurementChange3);
		}
	}

	public event EventHandler ViewportPanned;

	public event delOnMouseMoveHanldle CustomMouseMove
	{
		add
		{
			delOnMouseMoveHanldle delOnMouseMoveHanldle2 = delOnMouseMoveHanldle_0;
			delOnMouseMoveHanldle delOnMouseMoveHanldle3;
			do
			{
				delOnMouseMoveHanldle3 = delOnMouseMoveHanldle2;
				delOnMouseMoveHanldle value2 = (delOnMouseMoveHanldle)Delegate.Combine(delOnMouseMoveHanldle3, value);
				delOnMouseMoveHanldle2 = Interlocked.CompareExchange(ref delOnMouseMoveHanldle_0, value2, delOnMouseMoveHanldle3);
			}
			while ((object)delOnMouseMoveHanldle2 != delOnMouseMoveHanldle3);
		}
		remove
		{
			delOnMouseMoveHanldle delOnMouseMoveHanldle2 = delOnMouseMoveHanldle_0;
			delOnMouseMoveHanldle delOnMouseMoveHanldle3;
			do
			{
				delOnMouseMoveHanldle3 = delOnMouseMoveHanldle2;
				delOnMouseMoveHanldle value2 = (delOnMouseMoveHanldle)Delegate.Remove(delOnMouseMoveHanldle3, value);
				delOnMouseMoveHanldle2 = Interlocked.CompareExchange(ref delOnMouseMoveHanldle_0, value2, delOnMouseMoveHanldle3);
			}
			while ((object)delOnMouseMoveHanldle2 != delOnMouseMoveHanldle3);
		}
	}

	public DrawingCanvasControl()
	{
		CanvasD2D = new DrawingCanvasSurface();
		CanvasD2D.TouchContextMenuAllowed = () => CurrentCanvas?.CurrentCommand is NoneCommand or SelectCommand;
		CanvasD2D.TouchContextMenuRequested = OpenContextMenuAtPointer;
		Loaded -= DrawingCanvasControl_Loaded;
		Loaded += DrawingCanvasControl_Loaded;
	}

	internal BusyIndicatorManager ProgressOverlay { get; private set; }
	private UcCursorImage cursorOverlay;
	private UcCursorToolTip cursorToolTipOverlay;
	private bool cursorToolTipUpdateQueued;
	private bool cursorToolTipRequestedVisible;
	private Avalonia.Point cursorToolTipRequestedLocation;
	private string cursorToolTipRequestedText;
	private DateTime lastDrawErrorUtc;

	protected void AttachDrawingSurface(Decorator host, BusyIndicatorManager progressOverlay)
	{
		host.Child = CanvasD2D;
		ProgressOverlay = progressOverlay;
		ProgressOverlay.BusyChanged += (_, _) => host.IsEnabled = !ProgressOverlay.IsBusy;
	}

	protected void AttachCursorOverlay(UcCursorImage image, UcCursorToolTip toolTip = null)
	{
		cursorOverlay = image;
		cursorToolTipOverlay = toolTip;
	}

	internal void SetCursorImage(CommonEnums.CursorType type) => cursorOverlay?.SetCursorImage(type);

	internal void ShowCursorImage(UnitPoint position, string text)
	{
		if (cursorOverlay == null)
			return;
		SetCursor(CommonEnums.CursorType.Blank);
		HideCursorToolTip();
		var location = GetCursorLocation(position);
		Canvas.SetLeft(cursorOverlay, location.X - cursorOverlay.Hotspot.X);
		Canvas.SetTop(cursorOverlay, location.Y - cursorOverlay.Hotspot.Y);
		cursorOverlay.SetToolTip(text);
		cursorOverlay.IsVisible = true;
	}

	internal void HideCursorImage()
	{
		if (cursorOverlay == null)
			return;
		cursorOverlay.IsVisible = false;
		SetCursor(CurrentCanvas.GetCursorType());
	}

	internal void ShowCursorToolTip(UnitPoint position, string text)
	{
		if (cursorToolTipOverlay == null || cursorOverlay?.IsVisible == true)
			return;
		var location = GetCursorLocation(position);
		if (cursorToolTipRequestedVisible && cursorToolTipRequestedLocation == location && cursorToolTipRequestedText == text)
			return;
		cursorToolTipRequestedLocation = location;
		cursorToolTipRequestedText = text;
		cursorToolTipRequestedVisible = true;
		QueueCursorToolTipUpdate();
	}

	private void QueueCursorToolTipUpdate()
	{
		if (cursorToolTipUpdateQueued)
			return;

		cursorToolTipUpdateQueued = true;
		Dispatcher.UIThread.Post(() =>
		{
			cursorToolTipUpdateQueued = false;
			if (cursorToolTipOverlay == null)
				return;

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

	private void KeepCursorToolTipInsideCanvas(Avalonia.Point preferredLocation)
	{
		if (cursorToolTipOverlay?.IsVisible != true)
			return;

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

	internal bool IsCursorToolTipVisible => cursorToolTipOverlay?.IsVisible == true;

	protected Avalonia.Point GetCursorLocation(UnitPoint position)
	{
		var point = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)position.X, (float)position.Y));
		double scale = TopLevel.GetTopLevel(CanvasD2D)?.RenderScaling ?? 1;
		return new Avalonia.Point(point.X / scale, point.Y / scale);
	}

	private void DrawingCanvasControl_Loaded(object sender, RoutedEventArgs e)
	{
		CanvasD2D.IsReadyForRendering = false;
		CanvasD2D.RenderFrame -= CanvasD2D_OnRender;
		CanvasD2D.RenderFrame += CanvasD2D_OnRender;
		CanvasD2D.OnMouseLeftDown -= CanvasD2D_OnMouseLeftDown;
		CanvasD2D.OnMouseLeftDown += CanvasD2D_OnMouseLeftDown;
		CanvasD2D.OnMouseMiddleDown -= CanvasD2D_OnMouseMiddleDown;
		CanvasD2D.OnMouseMiddleDown += CanvasD2D_OnMouseMiddleDown;
		CanvasD2D.OnMouseRightDown -= CanvasD2D_OnMouseRightDown;
		CanvasD2D.OnMouseRightDown += CanvasD2D_OnMouseRightDown;
		CanvasD2D.OnMouseLeftDownDoubleClick -= CanvasD2D_OnMouseLeftDownDoubleClick;
		CanvasD2D.OnMouseLeftDownDoubleClick += CanvasD2D_OnMouseLeftDownDoubleClick;
		CanvasD2D.OnMouseMiddleDownDoubleClick -= CanvasD2D_OnMouseMiddleDownDoubleClick;
		CanvasD2D.OnMouseMiddleDownDoubleClick += CanvasD2D_OnMouseMiddleDownDoubleClick;
		CanvasD2D.OnMouseLeftUp -= CanvasD2D_OnMouseLeftUp;
		CanvasD2D.OnMouseLeftUp += CanvasD2D_OnMouseLeftUp;
		CanvasD2D.OnMouseMiddleUp -= CanvasD2D_OnMouseMiddleUp;
		CanvasD2D.OnMouseMiddleUp += CanvasD2D_OnMouseMiddleUp;
		CanvasD2D.OnMouseRightUp -= CanvasD2D_OnMouseRightUp;
		CanvasD2D.OnMouseRightUp += CanvasD2D_OnMouseRightUp;
		CanvasD2D.OnMouseMoveHandle -= CanvasD2D_OnMouseMoveHandle;
		CanvasD2D.OnMouseMoveHandle += CanvasD2D_OnMouseMoveHandle;
		CanvasD2D.OnMouseWheelHandle -= CanvasD2D_OnMouseWheelHandle;
		CanvasD2D.OnMouseWheelHandle += CanvasD2D_OnMouseWheelHandle;
		CanvasD2D.OnFrameBuffersReleased -= CanvasD2D_OnFrameBuffersReleased;
		CanvasD2D.OnFrameBuffersReleased += CanvasD2D_OnFrameBuffersReleased;
		CanvasD2D.OnRenderTargetChanged -= CanvasD2D_OnRenderTargetChanged;
		CanvasD2D.OnRenderTargetChanged += CanvasD2D_OnRenderTargetChanged;
		if (CurrentCanvas != null)
		{
			UpdateSurfaceSettings(CurrentCanvas.ConfigurationSettings);
			CurrentCanvas.DirectXCanvas = this;
		}
		CanvasD2D.IsReadyForRendering = true;
	}

	protected virtual void CanvasD2D_OnFrameBuffersReleased(CanvasRenderTarget renderTarget)
	{
		if (CanvasD2D.PanImage != null)
		{
			CanvasD2D.PanImage.Dispose();
			CanvasD2D.PanImage = null;
		}
	}

	protected virtual void CanvasD2D_OnRenderTargetChanged(CanvasRenderTarget renderTarget)
	{
		_IsBitmapRefreshRequired = true;
	}

	protected virtual void CanvasD2D_OnMouseWheelHandle(object sender, EventArgs e)
	{
		MousePoint = new UnitPoint(CanvasD2D.MousePoint.X, CanvasD2D.MousePoint.Y);
		LastMouseWheelPoint = MousePoint;
		UpdateViewPort();
		if (delegateOnMeasurementChange_0 != null)
		{
			delegateOnMeasurementChange_0();
		}
	}

	protected virtual void CanvasD2D_OnMouseMiddleDownDoubleClick(object sender, EventArgs e)
	{
		FitSurface(CurrentCanvas.GetObjectsForFitToWindow());
		if (delegateOnMeasurementChange_0 != null)
		{
			delegateOnMeasurementChange_0();
		}
		DoInvalidate();
	}

	protected virtual void CanvasD2D_OnMouseLeftDownDoubleClick(object sender, EventArgs e)
	{
		CurrentCanvas.OnMouseLeftButtonDownDoubleClick(UpdatePointerPosition());
	}

	protected virtual void CanvasD2D_OnMouseMoveHandle(object sender, EventArgs e)
	{
		if (CanvasD2D.IsPanning)
		{
			MousePoint = new UnitPoint(CanvasD2D.MousePoint.X, CanvasD2D.MousePoint.Y);
			CanvasD2D.DoInvalidate();
			ViewportPanned?.Invoke(this, EventArgs.Empty);
			return;
		}
		CurrentCanvas.OnMouseMove(UpdatePointerPosition());
		if (delOnMouseMoveHanldle_0 != null)
		{
			delOnMouseMoveHanldle_0(sender, e);
		}
	}

	protected virtual void CanvasD2D_OnMouseMiddleUp(object sender, bool viewChanged)
	{
		UpdateViewPort();
		_IsBitmapRefreshRequired = viewChanged;
		if (delegateOnMeasurementChange_0 != null)
		{
			delegateOnMeasurementChange_0();
		}
	}

	protected virtual void CanvasD2D_OnMouseLeftUp(object sender, EventArgs e)
	{
		var position = UpdatePointerPosition();
		CurrentCanvas.MousePoint = MousePoint;
		CurrentCanvas.OnMouseLeftButtonUp(position);
	}

	protected virtual void CanvasD2D_OnMouseRightDown(object sender, EventArgs e)
	{
		if (CurrentCanvas?.CurrentCommand is ZoomCommand zoom)
		{
			UpdatePointerPosition();
			zoom.Execute(MousePoint, CommandEnums.CommandSenderType.MouseDownRight);
		}
	}

	protected virtual void CanvasD2D_OnMouseRightUp(object sender, EventArgs e)
	{
		if (CurrentCanvas?.CurrentCommand is not ZoomCommand)
			OpenContextMenuAtPointer();
	}

	private void OpenContextMenuAtPointer()
	{
		MousePoint = new UnitPoint(CanvasD2D.MousePoint.X, CanvasD2D.MousePoint.Y);
		if (CurrentCanvas != null)
			CurrentCanvas.MousePoint = MousePoint;
		OpenContextMenu?.Invoke();
	}

	protected virtual void CanvasD2D_OnMouseMiddleDown(object sender, EventArgs e)
	{
	}

	protected virtual void CanvasD2D_OnMouseLeftDown(object sender, EventArgs e)
	{
		var position = UpdatePointerPosition();
		CurrentCanvas.MousePoint = MousePoint;
		CurrentCanvas.OnMouseLeftButtonDown(position);
	}

	protected SteelsCAM.DrawingGeometry.PointF UpdatePointerPosition()
	{
		var position = CanvasD2D.MousePoint;
		MousePoint = new UnitPoint(position.X, position.Y);
		return new SteelsCAM.DrawingGeometry.PointF(position.X, -position.Y);
	}

	protected virtual void CanvasD2D_OnRender(CanvasRenderTarget renderTarget, DrawingCanvasSurface.Bitmaps bitmaps)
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
			CanvasD2D.DoInvalidate();
	}

	protected bool CreateResourcesIfNeeded(CanvasRenderTarget renderTargetD2D_0)
	{
		if (!renderTargetD2D_0.IsReady)
		{
			return false;
		}
		if (CanvasD2D.CanvasRenderTarget.DisplayBrush == null)
		{
			InitializeDisplayBrushes(CurrentCanvas.ConfigurationSettings);
		}
		return true;
	}

	protected void DrawFallbackFrame(CanvasRenderTarget target)
	{
		if (target?.DisplayBrush == null || !target.IsReady)
		{
			return;
		}

		target.Clear(target.DisplayBrush.DisplayColor.BackgroundColor);
		if (CurrentCanvas is CadCanvas)
			target.DrawGrid();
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

	public virtual System.Drawing.Point PointFromScreen(System.Drawing.Point point_0)
	{
		Vector2 canvasPointFromScreenPoint = CanvasD2D.GetCanvasPointFromScreenPoint(new Vector2(point_0.X, point_0.Y));
		return new System.Drawing.Point((int)canvasPointFromScreenPoint.X, (int)canvasPointFromScreenPoint.Y);
	}

	public virtual Avalonia.Point PointFromScreen(Avalonia.Point point_0)
	{
		Vector2 canvasPointFromScreenPoint = CanvasD2D.GetCanvasPointFromScreenPoint(new Vector2((float)point_0.X, (float)point_0.Y));
		return new Avalonia.Point(canvasPointFromScreenPoint.X, canvasPointFromScreenPoint.Y);
	}

	public virtual System.Drawing.Point PointToScreen(System.Drawing.Point point_0)
	{
		Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(point_0.X, point_0.Y));
		return new System.Drawing.Point((int)screenPointFromCanvasPoint.X, (int)screenPointFromCanvasPoint.Y);
	}

	public virtual Avalonia.Point PointToScreen(Avalonia.Point point_0)
	{
		Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)point_0.X, (float)point_0.Y));
		return new Avalonia.Point(screenPointFromCanvasPoint.X, screenPointFromCanvasPoint.Y);
	}

	public virtual void FitToWindow(List<IDrawObject> list_0)
	{
		FitSurface(list_0);
		UpdateViewPort();
		if (delegateOnMeasurementChange_0 != null)
		{
			delegateOnMeasurementChange_0();
		}
	}

	private void FitSurface(List<IDrawObject> objects)
	{
		if (CurrentCanvas is CadCanvas)
			objects = objects.SelectMany(shape => shape.VisibleDxfObjects()).ToList();
		if (objects.Count == 0)
			CanvasD2D.SetDefaultTransform();
		else
			CanvasD2D.SetFitToWindow(ShapeHelpers.RectangleHelper.GetFullBoundingRectangle(objects));
	}

	public virtual void FitToWindow(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		CanvasD2D.SetFitToWindow(rectangleF_0);
		UpdateViewPort();
		if (delegateOnMeasurementChange_0 != null)
		{
			delegateOnMeasurementChange_0();
		}
	}

	public virtual void UpdateFromConfigurationSettings(Configuration configuration_0)
	{
		if (CanvasD2D != null)
		{
			UpdateSurfaceSettings(configuration_0);
			if (CanvasD2D.CanvasRenderTarget.IsReady)
			{
				InitializeDisplayBrushes(configuration_0);
				CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
			}
		}
	}

	private void UpdateSurfaceSettings(Configuration configuration)
	{
		CanvasD2D.IsReverseZoom = configuration.IsReverseZoom;
		var background = CanvasTheme.Background(configuration.BackgroundColor, AppTheme.IsDark);
		CanvasD2D.BackgroundColor = Avalonia.Media.Color.FromRgb(background.R, background.G, background.B);
	}

	private void InitializeDisplayBrushes(Configuration configuration)
	{
		var target = CanvasD2D.CanvasRenderTarget;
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
		foreach (var layer in CurrentCanvas.DataModel.AllCanvasLayers)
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

	public virtual void Zoom(float float_0, float float_1, float float_2 = 40f)
	{
		CanvasD2D.Zoom(float_0, float_1, float_2);
		UpdateViewPort();
		if (delegateOnMeasurementChange_0 != null)
		{
			delegateOnMeasurementChange_0();
		}
		DoInvalidate();
	}

	public void ZoomAt(UnitPoint drawingPoint, bool zoomIn)
	{
		var pointer = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2((float)drawingPoint.X, (float)drawingPoint.Y));
		Zoom(pointer.X, pointer.Y, zoomIn ? 40f : -40f);
	}

	protected RectangleF CalculateViewportForPan(UnitPoint unitPoint_2, out RectangleF rectangleF_0, bool allowRotation = true)
	{
		CanvasD2D.UpdateViewPort();
		RectangleF viewPort = CanvasD2D.ViewPort;
		Vector2 vector = new Vector2((float)unitPoint_2.XWhole, (float)unitPoint_2.YWhole);
		float num = vector.X - viewPort.Width;
		float halfHeight = allowRotation ? viewPort.Width : viewPort.Height;
		float num2 = vector.Y - halfHeight;
		float num3 = vector.X + viewPort.Width;
		float num4 = vector.Y + halfHeight;
		Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(num, num4));
		Vector2 screenPointFromCanvasPoint2 = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(num3, num2));
		float width = Math.Abs(screenPointFromCanvasPoint.X - screenPointFromCanvasPoint2.X);
		float height = Math.Abs(screenPointFromCanvasPoint.Y - screenPointFromCanvasPoint2.Y);
		RectangleF result = new RectangleF(screenPointFromCanvasPoint.X, screenPointFromCanvasPoint.Y, width, height);
		rectangleF_0 = new RectangleF(num, 0f - num4, num3 - num, num4 - num2);
		return result;
	}

	public virtual SteelsCAM.DrawingGeometry.RectangleF GetViewPort()
	{
		RectangleF viewPort = CanvasD2D.ViewPort;
		return new SteelsCAM.DrawingGeometry.RectangleF(viewPort.X, viewPort.Y, viewPort.Width, viewPort.Height);
	}

	protected virtual void UpdateViewPort()
	{
		CanvasD2D.UpdateViewPort();
		CurrentCanvas.ViewPort = GetViewPort();
	}

	protected void DrawSelectionRectangle(CanvasRenderTarget target, float strokeWidth)
	{
		if (CurrentCanvas.SelectionRectangle is not { } selection || selection.EndPoint == UnitPoint.Empty)
			return;
		var colors = target.DisplayBrush.DisplayColor;
		var brush = colors.GetBrush(colors.SelectedObjectColor);
		target.DrawAvaloniaLayer(selection.DrawingBounds.Inflate(strokeWidth),
			context => selection.Draw(context, brush, strokeWidth), Avalonia.Media.EdgeMode.Antialias);
	}

	protected virtual void DrawViewportToTest(CanvasRenderTarget renderTargetD2D_0)
	{
		float num = 1f / renderTargetD2D_0.Transform.M11;
		RectangleF viewPort = CanvasD2D.ViewPort;
		UnitPoint unitPoint = new UnitPoint(viewPort.Left, viewPort.Top);
		UnitPoint unitPoint2 = new UnitPoint(viewPort.Right, viewPort.Bottom);
		Display.Instance.DrawRectangle(renderTargetD2D_0, viewPort.Left, viewPort.Top, viewPort.Width, viewPort.Height, CanvasD2D.CanvasRenderTarget.DisplayBrush.MarkingBrush, num * 10f);
		Display.Instance.DrawLine(renderTargetD2D_0, CanvasD2D.CanvasRenderTarget.DisplayBrush.RulerNegativeBrush, null, num * 10f, unitPoint, new UnitPoint(unitPoint2.X, unitPoint.Y));
		Display.Instance.DrawLine(renderTargetD2D_0, CanvasD2D.CanvasRenderTarget.DisplayBrush.RulerNegativeBrush, null, num * 10f, new UnitPoint(unitPoint2.X, unitPoint.Y), unitPoint2);
		Display.Instance.DrawLine(renderTargetD2D_0, CanvasD2D.CanvasRenderTarget.DisplayBrush.RulerPositiveBrush, null, num * 10f, unitPoint2, new UnitPoint(unitPoint.X, unitPoint2.Y));
		Display.Instance.DrawLine(renderTargetD2D_0, CanvasD2D.CanvasRenderTarget.DisplayBrush.RulerPositiveBrush, null, num * 10f, new UnitPoint(unitPoint.X, unitPoint2.Y), unitPoint);
		Display.Instance.DrawCircle(renderTargetD2D_0, CanvasD2D.CanvasRenderTarget.DisplayBrush.OpenShapeBrush, null, num * 10f, new UnitPoint(viewPort.Left, viewPort.Top), 5f);
		Display.Instance.DrawCircle(renderTargetD2D_0, CanvasD2D.CanvasRenderTarget.DisplayBrush.MarkingBrush, null, num * 10f, new UnitPoint(viewPort.Right, viewPort.Bottom), 5f);
	}

	public void SetCursor(CommonEnums.CursorType cursorType_0)
	{
		CanvasD2D.SetCursor(cursorType_0);
	}

	public virtual void ResetToNew()
	{
	}

	protected RectangleF CalculateViewportForPan_back(out RectangleF rectangleF_0)
	{
		Vector2 canvasPointFromScreenPoint = CanvasD2D.GetCanvasPointFromScreenPoint(Vector2.Zero);
		Vector2 canvasPointFromScreenPoint2 = CanvasD2D.GetCanvasPointFromScreenPoint(new Vector2(CanvasD2D.ClientSize.Width, CanvasD2D.ClientSize.Height));
		float num = Math.Abs(canvasPointFromScreenPoint2.X - canvasPointFromScreenPoint.X);
		float num2 = Math.Abs(canvasPointFromScreenPoint2.Y - canvasPointFromScreenPoint.Y);
		Vector2 mousePoint = CanvasD2D.MousePoint;
		float num3 = Math.Abs(canvasPointFromScreenPoint2.X - mousePoint.X);
		float num4 = Math.Abs(mousePoint.X - canvasPointFromScreenPoint.X);
		float num5 = Math.Abs(canvasPointFromScreenPoint.Y - mousePoint.Y);
		float num6 = Math.Abs(canvasPointFromScreenPoint2.Y - mousePoint.Y);
		Vector2 screenPointFromCanvasPoint = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(canvasPointFromScreenPoint.X - num3, canvasPointFromScreenPoint.Y + num6));
		Vector2 screenPointFromCanvasPoint2 = CanvasD2D.GetScreenPointFromCanvasPoint(new Vector2(canvasPointFromScreenPoint2.X + num4, canvasPointFromScreenPoint2.Y - num5));
		float width = Math.Abs(screenPointFromCanvasPoint.X - screenPointFromCanvasPoint2.X);
		float height = Math.Abs(screenPointFromCanvasPoint.Y - screenPointFromCanvasPoint2.Y);
		RectangleF result = new RectangleF(screenPointFromCanvasPoint.X, screenPointFromCanvasPoint.Y, width, height);
		rectangleF_0 = new RectangleF(canvasPointFromScreenPoint.X - num3, 0f - canvasPointFromScreenPoint2.Y - num2 - num6, num + num4 + num3, num2 + num5 + num6);
		return result;
	}

}
