using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;

[TemplatePart(Name = "PART_Presenter", Type = typeof(Class2336))]
public class ZoomControl : ContentControl
{
	public delegate void MeasurementChangedEvent(object sender, EventArgs e);

	public delegate void ZoomingChangedEvent(object sender, EventArgs e);

	private const string PART_Presenter = "PART_Presenter";

	private const string PART_GrdMain = "PART_GrdMain";

	private const string PART_ContentBottom = "PART_ContentBottom";

	private const string PART_ContentLeft = "PART_ContentLeft";

	private const double double_0 = 0.001;

	public Action<ZoomControl, int> CalculateScaleFactorOnMouseWheel;

	public static readonly DependencyProperty RulerSizeProperty;

	public static readonly DependencyProperty HideZoomProperty;

	public static readonly DependencyProperty AnimationLengthProperty;

	public static readonly DependencyProperty MaxZoomDeltaProperty;

	public static readonly DependencyProperty MaxZoomProperty;

	public static readonly DependencyProperty MinZoomProperty;

	public static readonly DependencyProperty ModeProperty;

	public static readonly DependencyProperty ZoomPercentageProperty;

	public static readonly DependencyProperty ZoomCanvasProperty;

	public static readonly DependencyProperty ScaleByFactorProperty;

	public static readonly DependencyProperty ModifierModeProperty;

	public static readonly DependencyProperty TranslateXProperty;

	public static readonly DependencyProperty TranslateYProperty;

	public static readonly DependencyProperty ZoomBoxBackgroundProperty;

	public static readonly DependencyProperty ZoomBoxBorderBrushProperty;

	public static readonly DependencyProperty ZoomBoxBorderThicknessProperty;

	public static readonly DependencyProperty ZoomBoxOpacityProperty;

	public static readonly DependencyProperty ZoomBoxProperty;

	public static readonly DependencyProperty ZoomDeltaMultiplierProperty;

	public static readonly DependencyProperty ZoomProperty;

	public static readonly DependencyProperty LastMouseLocationProperty;

	public static readonly DependencyProperty ScaleTransformProperty;

	public static readonly DependencyProperty CurrentTransformProperty;

	public static DependencyProperty TranslateTransformProperty;

	public static DependencyProperty BottomRulerProperty;

	public static DependencyProperty LeftRulerProperty;

	public static DependencyProperty FitToWindowOffsetProperty;

	private Point point_0;

	private Class2336 class2336_0;

	private ScaleTransform scaleTransform_0;

	private Vector vector_0;

	private TransformGroup transformGroup_0;

	private TranslateTransform translateTransform_0;

	private int int_0;

	private bool bool_0;

	private MeasurementChangedEvent measurementChangedEvent_0;

	private ZoomingChangedEvent zoomingChangedEvent_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private double double_2;

	public double RulerSize
	{
		get
		{
			return (double)GetValue(RulerSizeProperty);
		}
		set
		{
			SetValue(RulerSizeProperty, value);
		}
	}

	public double ScaleByFactor
	{
		get
		{
			return (double)GetValue(ScaleByFactorProperty);
		}
		set
		{
			SetValue(ScaleByFactorProperty, value);
		}
	}

	public double MeasurementFactor
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	public WPFCommonCanvas ZoomCanvas
	{
		get
		{
			return (WPFCommonCanvas)GetValue(ZoomCanvasProperty);
		}
		set
		{
			SetValue(ZoomCanvasProperty, value);
		}
	}

	public double ZoomPercentage
	{
		get
		{
			return (double)GetValue(ZoomPercentageProperty);
		}
		set
		{
			SetValue(ZoomPercentageProperty, value);
		}
	}

	public Brush ZoomBoxBackground
	{
		get
		{
			return (Brush)GetValue(ZoomBoxBackgroundProperty);
		}
		set
		{
			SetValue(ZoomBoxBackgroundProperty, value);
		}
	}

	public Brush ZoomBoxBorderBrush
	{
		get
		{
			return (Brush)GetValue(ZoomBoxBorderBrushProperty);
		}
		set
		{
			SetValue(ZoomBoxBorderBrushProperty, value);
		}
	}

	public Thickness ZoomBoxBorderThickness
	{
		get
		{
			return (Thickness)GetValue(ZoomBoxBorderThicknessProperty);
		}
		set
		{
			SetValue(ZoomBoxBorderThicknessProperty, value);
		}
	}

	public double ZoomBoxOpacity
	{
		get
		{
			return (double)GetValue(ZoomBoxOpacityProperty);
		}
		set
		{
			SetValue(ZoomBoxOpacityProperty, value);
		}
	}

	public Rect ZoomBox
	{
		get
		{
			return (Rect)GetValue(ZoomBoxProperty);
		}
		set
		{
			SetValue(ZoomBoxProperty, value);
		}
	}

	public Point OrigoPosition => new Point(ActualWidth / 2.0, ActualHeight / 2.0);

	public double TranslateX
	{
		get
		{
			return (double)GetValue(TranslateXProperty);
		}
		set
		{
			BeginAnimation(TranslateXProperty, null);
			SetValue(TranslateXProperty, value);
		}
	}

	public double TranslateY
	{
		get
		{
			return (double)GetValue(TranslateYProperty);
		}
		set
		{
			BeginAnimation(TranslateYProperty, null);
			SetValue(TranslateYProperty, value);
		}
	}

	public TimeSpan AnimationLength
	{
		get
		{
			return (TimeSpan)GetValue(AnimationLengthProperty);
		}
		set
		{
			SetValue(AnimationLengthProperty, value);
		}
	}

	public double MinZoom
	{
		get
		{
			return (double)GetValue(MinZoomProperty);
		}
		set
		{
			SetValue(MinZoomProperty, value);
		}
	}

	public double MaxZoom
	{
		get
		{
			return (double)GetValue(MaxZoomProperty);
		}
		set
		{
			SetValue(MaxZoomProperty, value);
		}
	}

	public double MaxZoomDelta
	{
		get
		{
			return (double)GetValue(MaxZoomDeltaProperty);
		}
		set
		{
			SetValue(MaxZoomDeltaProperty, value);
		}
	}

	public double ZoomDeltaMultiplier
	{
		get
		{
			return (double)GetValue(ZoomDeltaMultiplierProperty);
		}
		set
		{
			SetValue(ZoomDeltaMultiplierProperty, value);
		}
	}

	public Point LastMouseLocation
	{
		get
		{
			return (Point)GetValue(LastMouseLocationProperty);
		}
		set
		{
			SetValue(LastMouseLocationProperty, value);
		}
	}

	public double Zoom
	{
		get
		{
			return (double)GetValue(ZoomProperty);
		}
		set
		{
			if (value != (double)GetValue(ZoomProperty))
			{
				BeginAnimation(ZoomProperty, null);
				SetValue(ZoomProperty, value);
			}
		}
	}

	private Class2336 Presenter
	{
		get
		{
			return class2336_0;
		}
		set
		{
			class2336_0 = value;
			if (class2336_0 != null)
			{
				transformGroup_0 = new TransformGroup();
				scaleTransform_0 = new ScaleTransform();
				translateTransform_0 = new TranslateTransform();
				class2336_0.RenderTransformOrigin = new Point(0.5, 0.5);
				CurrentTransform = new TransformGroup();
				CurrentTransform.Children.Add(scaleTransform_0);
				CurrentTransform.Children.Add(translateTransform_0);
			}
		}
	}

	public ZoomViewModifierMode ModifierMode
	{
		get
		{
			return (ZoomViewModifierMode)GetValue(ModifierModeProperty);
		}
		set
		{
			SetValue(ModifierModeProperty, value);
		}
	}

	public ZoomControlModes Mode
	{
		get
		{
			return (ZoomControlModes)GetValue(ModeProperty);
		}
		set
		{
			SetValue(ModeProperty, value);
		}
	}

	public ScaleTransform ScaleTransform
	{
		get
		{
			return GetValue(ScaleTransformProperty) as ScaleTransform;
		}
		set
		{
			SetValue(ScaleTransformProperty, value);
		}
	}

	public TranslateTransform TranslateTransform
	{
		get
		{
			return GetValue(TranslateTransformProperty) as TranslateTransform;
		}
		set
		{
			SetValue(TranslateTransformProperty, value);
		}
	}

	public TransformGroup CurrentTransform
	{
		get
		{
			return GetValue(CurrentTransformProperty) as TransformGroup;
		}
		set
		{
			SetValue(CurrentTransformProperty, value);
		}
	}

	public object BottomRuler
	{
		get
		{
			return GetValue(BottomRulerProperty);
		}
		set
		{
			SetValue(BottomRulerProperty, value);
		}
	}

	public object LeftRuler
	{
		get
		{
			return GetValue(LeftRulerProperty);
		}
		set
		{
			SetValue(LeftRulerProperty, value);
		}
	}

	public Size FitToWindowOffset
	{
		get
		{
			return (Size)GetValue(FitToWindowOffsetProperty);
		}
		set
		{
			SetValue(FitToWindowOffsetProperty, value);
		}
	}

	public double HitWidth
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	public event MeasurementChangedEvent MeasurementChanged
	{
		add
		{
			MeasurementChangedEvent measurementChangedEvent = measurementChangedEvent_0;
			MeasurementChangedEvent measurementChangedEvent2;
			do
			{
				measurementChangedEvent2 = measurementChangedEvent;
				MeasurementChangedEvent value2 = (MeasurementChangedEvent)Delegate.Combine(measurementChangedEvent2, value);
				measurementChangedEvent = Interlocked.CompareExchange(ref measurementChangedEvent_0, value2, measurementChangedEvent2);
			}
			while ((object)measurementChangedEvent != measurementChangedEvent2);
		}
		remove
		{
			MeasurementChangedEvent measurementChangedEvent = measurementChangedEvent_0;
			MeasurementChangedEvent measurementChangedEvent2;
			do
			{
				measurementChangedEvent2 = measurementChangedEvent;
				MeasurementChangedEvent value2 = (MeasurementChangedEvent)Delegate.Remove(measurementChangedEvent2, value);
				measurementChangedEvent = Interlocked.CompareExchange(ref measurementChangedEvent_0, value2, measurementChangedEvent2);
			}
			while ((object)measurementChangedEvent != measurementChangedEvent2);
		}
	}

	public event ZoomingChangedEvent ZoomingChanged
	{
		add
		{
			ZoomingChangedEvent zoomingChangedEvent = zoomingChangedEvent_0;
			ZoomingChangedEvent zoomingChangedEvent2;
			do
			{
				zoomingChangedEvent2 = zoomingChangedEvent;
				ZoomingChangedEvent value2 = (ZoomingChangedEvent)Delegate.Combine(zoomingChangedEvent2, value);
				zoomingChangedEvent = Interlocked.CompareExchange(ref zoomingChangedEvent_0, value2, zoomingChangedEvent2);
			}
			while ((object)zoomingChangedEvent != zoomingChangedEvent2);
		}
		remove
		{
			ZoomingChangedEvent zoomingChangedEvent = zoomingChangedEvent_0;
			ZoomingChangedEvent zoomingChangedEvent2;
			do
			{
				zoomingChangedEvent2 = zoomingChangedEvent;
				ZoomingChangedEvent value2 = (ZoomingChangedEvent)Delegate.Remove(zoomingChangedEvent2, value);
				zoomingChangedEvent = Interlocked.CompareExchange(ref zoomingChangedEvent_0, value2, zoomingChangedEvent2);
			}
			while ((object)zoomingChangedEvent != zoomingChangedEvent2);
		}
	}

	private static object smethod_0(DependencyObject dependencyObject_0, object object_0)
	{
		ZoomControl zoomControl = dependencyObject_0 as ZoomControl;
		double num = 0.1;
		double num2 = zoomControl.MaxZoom * 100.0;
		double num3 = (double)object_0;
		if (num3 < num)
		{
			return num;
		}
		if (num3 > num2)
		{
			return num2;
		}
		return num3;
	}

	private static void smethod_1(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
	}

	private static void smethod_2(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		ZoomControl zoomControl = (ZoomControl)dependencyObject_0;
		switch ((ZoomControlModes)dependencyPropertyChangedEventArgs_0.NewValue)
		{
		default:
			throw new ArgumentOutOfRangeException();
		case ZoomControlModes.Fill:
			if (!(zoomControl.ZoomCanvas is WPFCadCanvas))
			{
				zoomControl.method_12();
			}
			break;
		case ZoomControlModes.Original:
			zoomControl.method_8();
			break;
		case ZoomControlModes.Custom:
			break;
		}
	}

	private static object smethod_3(DependencyObject dependencyObject_0, object object_0)
	{
		ZoomControl zoomControl = dependencyObject_0 as ZoomControl;
		double num = (double)object_0;
		if (num > zoomControl.MaxZoom)
		{
			return zoomControl.MaxZoom;
		}
		return num;
	}

	static ZoomControl()
	{
		RulerSizeProperty = DependencyProperty.Register("RulerSize", typeof(double), typeof(ZoomControl));
		HideZoomProperty = DependencyProperty.Register("HideZoom", typeof(Visibility), typeof(ZoomControl), new UIPropertyMetadata(Visibility.Visible));
		AnimationLengthProperty = DependencyProperty.Register("AnimationLength", typeof(TimeSpan), typeof(ZoomControl), new UIPropertyMetadata(TimeSpan.FromMilliseconds(500.0)));
		MaxZoomDeltaProperty = DependencyProperty.Register("MaxZoomDelta", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(5.0));
		MaxZoomProperty = DependencyProperty.Register("MaxZoom", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(100.0));
		MinZoomProperty = DependencyProperty.Register("MinZoom", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(0.01));
		ModeProperty = DependencyProperty.Register("Mode", typeof(ZoomControlModes), typeof(ZoomControl), new UIPropertyMetadata(ZoomControlModes.Custom, smethod_2));
		ZoomPercentageProperty = DependencyProperty.Register("ZoomPercentage", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(100.0, smethod_8, smethod_0));
		ZoomCanvasProperty = DependencyProperty.Register("ZoomCanvas", typeof(WPFCommonCanvas), typeof(ZoomControl), new UIPropertyMetadata(null, smethod_1));
		ScaleByFactorProperty = DependencyProperty.Register("ScaleByFactor", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(0.05));
		ModifierModeProperty = DependencyProperty.Register("ModifierMode", typeof(ZoomViewModifierMode), typeof(ZoomControl), new UIPropertyMetadata(ZoomViewModifierMode.None));
		TranslateXProperty = DependencyProperty.Register("TranslateX", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(0.0, smethod_6, smethod_4));
		TranslateYProperty = DependencyProperty.Register("TranslateY", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(0.0, smethod_7, smethod_5));
		ZoomBoxBackgroundProperty = DependencyProperty.Register("ZoomBoxBackground", typeof(Brush), typeof(ZoomControl), new UIPropertyMetadata(null));
		ZoomBoxBorderBrushProperty = DependencyProperty.Register("ZoomBoxBorderBrush", typeof(Brush), typeof(ZoomControl), new UIPropertyMetadata(null));
		ZoomBoxBorderThicknessProperty = DependencyProperty.Register("ZoomBoxBorderThickness", typeof(Thickness), typeof(ZoomControl), new UIPropertyMetadata(null));
		ZoomBoxOpacityProperty = DependencyProperty.Register("ZoomBoxOpacity", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(0.5));
		ZoomBoxProperty = DependencyProperty.Register("ZoomBox", typeof(Rect), typeof(ZoomControl), new UIPropertyMetadata(default(Rect)));
		ZoomDeltaMultiplierProperty = DependencyProperty.Register("ZoomDeltaMultiplier", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(100.0));
		ZoomProperty = DependencyProperty.Register("Zoom", typeof(double), typeof(ZoomControl), new UIPropertyMetadata(1.0, smethod_9, smethod_3));
		LastMouseLocationProperty = DependencyProperty.Register("LastMouseLocation", typeof(Point), typeof(ZoomControl), new UIPropertyMetadata(null));
		ScaleTransformProperty = DependencyProperty.Register("ScaleTransform", typeof(ScaleTransform), typeof(ZoomControl), new UIPropertyMetadata(new ScaleTransform(0.0, 0.0)));
		CurrentTransformProperty = DependencyProperty.Register("CurrentTransform", typeof(TransformGroup), typeof(ZoomControl), new UIPropertyMetadata(new TransformGroup()));
		TranslateTransformProperty = DependencyProperty.Register("TranslateTransform", typeof(TranslateTransform), typeof(ZoomControl), new UIPropertyMetadata(new TranslateTransform(0.0, 0.0)));
		BottomRulerProperty = DependencyProperty.Register("BottomRuler", typeof(object), typeof(ZoomControl), new UIPropertyMetadata(null));
		LeftRulerProperty = DependencyProperty.Register("LeftRuler", typeof(object), typeof(ZoomControl), new UIPropertyMetadata(null));
		FitToWindowOffsetProperty = DependencyProperty.Register("FitToWindowOffset", typeof(Size), typeof(ZoomControl), new UIPropertyMetadata(default(Size)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ZoomControl), new FrameworkPropertyMetadata(typeof(ZoomControl)));
	}

	public ZoomControl()
	{
		PreviewMouseWheel += ZoomControl_PreviewMouseWheel;
		PreviewMouseDown += ZoomControl_PreviewMouseDown;
		MouseDown += ZoomControl_MouseDown;
		MouseUp += ZoomControl_MouseUp;
		HitWidth = 4.0;
		MeasurementFactor = 1.0;
	}

	private static object smethod_4(DependencyObject dependencyObject_0, object object_0)
	{
		ZoomControl zoomControl = (ZoomControl)dependencyObject_0;
		return zoomControl.method_0((double)object_0, zoomControl.Zoom);
	}

	private double method_0(double double_3, double double_4)
	{
		if (class2336_0 == null)
		{
			return 0.0;
		}
		return method_2(double_3, double_4, class2336_0.Size_0.Width, class2336_0.DesiredSize.Width, ActualWidth);
	}

	private static object smethod_5(DependencyObject dependencyObject_0, object object_0)
	{
		ZoomControl zoomControl = (ZoomControl)dependencyObject_0;
		return zoomControl.method_1((double)object_0, zoomControl.Zoom);
	}

	private double method_1(double double_3, double double_4)
	{
		if (class2336_0 == null)
		{
			return 0.0;
		}
		return method_2(double_3, double_4, class2336_0.Size_0.Height, class2336_0.DesiredSize.Height, ActualHeight);
	}

	private double method_2(double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		return double_3;
	}

	private void ZoomControl_MouseUp(object sender, MouseButtonEventArgs e)
	{
		switch (ModifierMode)
		{
		default:
			throw new ArgumentOutOfRangeException();
		case ZoomViewModifierMode.None:
			if (ZoomCanvas != null)
			{
				ZoomCanvas.OnMouseLeftButtonUp(this, e);
			}
			break;
		case ZoomViewModifierMode.ZoomBox:
			ZoomTo(ZoomBox);
			break;
		case ZoomViewModifierMode.Pan:
		case ZoomViewModifierMode.ZoomIn:
		case ZoomViewModifierMode.ZoomOut:
			break;
		}
		ModifierMode = ZoomViewModifierMode.None;
		PreviewMouseMove -= ZoomControl_PreviewMouseMove;
		ReleaseMouseCapture();
	}

	public void ZoomTo(Rect rect_0)
	{
		double double_ = Math.Min(ActualWidth / rect_0.Width, ActualHeight / rect_0.Height);
		method_4(point_2: new Point(rect_0.X + rect_0.Width / 2.0, rect_0.Y + rect_0.Height / 2.0), double_3: double_, point_1: OrigoPosition, point_3: OrigoPosition);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (ModifierMode == ZoomViewModifierMode.None && ZoomCanvas != null)
		{
			ZoomCanvas.OnMouseMove(this, e);
		}
	}

	private void ZoomControl_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		switch (ModifierMode)
		{
		default:
			throw new ArgumentOutOfRangeException();
		case ZoomViewModifierMode.None:
			break;
		case ZoomViewModifierMode.Pan:
		{
			Vector vector = vector_0 + (e.GetPosition(this) - point_0);
			TranslateX = vector.X;
			TranslateY = vector.Y;
			if (!LastMouseLocation.Equals(new Point(0.0, 0.0)))
			{
				Vector vector2 = vector_0 + (e.GetPosition(this) - LastMouseLocation);
				LastMouseLocation = new Point(vector2.X, vector2.Y);
			}
			Mode = ZoomControlModes.Custom;
			if (measurementChangedEvent_0 != null)
			{
				measurementChangedEvent_0(this, e);
			}
			break;
		}
		case ZoomViewModifierMode.ZoomIn:
			RaiseZoomingChangedEvent(this, e);
			break;
		case ZoomViewModifierMode.ZoomOut:
			RaiseZoomingChangedEvent(this, e);
			break;
		case ZoomViewModifierMode.ZoomBox:
		{
			Point position = e.GetPosition(this);
			double x = Math.Min(point_0.X, position.X);
			double y = Math.Min(point_0.Y, position.Y);
			double width = Math.Abs(point_0.X - position.X);
			double height = Math.Abs(point_0.Y - position.Y);
			ZoomBox = new Rect(x, y, width, height);
			break;
		}
		}
	}

	private void ZoomControl_MouseDown(object sender, MouseButtonEventArgs e)
	{
		method_3(e, bool_1: false);
	}

	private void ZoomControl_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
	}

	private void method_3(MouseButtonEventArgs mouseButtonEventArgs_0, bool bool_1)
	{
		if (mouseButtonEventArgs_0.ChangedButton == MouseButton.Left)
		{
			if (ZoomCanvas != null)
			{
				ZoomCanvas.OnMouseLeftButtonDown(this, mouseButtonEventArgs_0);
			}
		}
		else if (mouseButtonEventArgs_0.ChangedButton == MouseButton.Right && ZoomCanvas != null)
		{
			if (ZoomCanvas.OnMouseRightButtonDown(this, mouseButtonEventArgs_0))
			{
				ReleaseMouseCapture();
			}
		}
		else
		{
			if (mouseButtonEventArgs_0.ChangedButton != MouseButton.Middle)
			{
				return;
			}
			if (mouseButtonEventArgs_0.ClickCount > 1)
			{
				if (ZoomCanvas is WPFCadCanvas)
				{
					WPFCadCanvas wPFCadCanvas = ZoomCanvas as WPFCadCanvas;
					List<IDrawObject> objectsForFitToWindow = wPFCadCanvas.GetObjectsForFitToWindow();
					RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle(objectsForFitToWindow);
					if (fullBoundingRectangle.IsZero)
					{
						fullBoundingRectangle.Inflate(ActualWidth / 2.0, ActualHeight / 2.0);
					}
					Rect rect_ = new Rect(fullBoundingRectangle.Left, 0.0 - fullBoundingRectangle.Bottom, fullBoundingRectangle.Width, fullBoundingRectangle.Height);
					SetPresenterSize(new Size(rect_.Width, rect_.Height));
					InvalidateVisual();
					Mode = ZoomControlModes.Fill;
					ZoomToFill(rect_);
				}
				else
				{
					if (ZoomCanvas is WPFCamCanvas)
					{
						SetPresenterSize(new Size(ZoomCanvas.Width, ZoomCanvas.Height));
						ZoomToFill();
					}
					ZoomToFill();
				}
			}
			else
			{
				ModifierMode = ZoomViewModifierMode.Pan;
				point_0 = mouseButtonEventArgs_0.GetPosition(this);
				vector_0 = new Vector(TranslateX, TranslateY);
				Mouse.Capture(this);
				PreviewMouseMove += ZoomControl_PreviewMouseMove;
				if (ZoomCanvas != null && (ZoomCanvas is WPFCadCanvas || ZoomCanvas is WPFCamCanvas) && ZoomCanvas.HideCursorImage != null)
				{
					ZoomCanvas.HideCursorImage();
				}
			}
		}
	}

	private static void smethod_6(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		ZoomControl zoomControl = (ZoomControl)dependencyObject_0;
		if (zoomControl.translateTransform_0 != null)
		{
			zoomControl.translateTransform_0.X = (double)dependencyPropertyChangedEventArgs_0.NewValue;
			zoomControl.TranslateTransform = zoomControl.translateTransform_0;
			if (!zoomControl.bool_0)
			{
				zoomControl.Mode = ZoomControlModes.Custom;
			}
		}
	}

	private static void smethod_7(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		ZoomControl zoomControl = (ZoomControl)dependencyObject_0;
		if (zoomControl.translateTransform_0 != null)
		{
			zoomControl.translateTransform_0.Y = (double)dependencyPropertyChangedEventArgs_0.NewValue;
			zoomControl.TranslateTransform = zoomControl.translateTransform_0;
			if (!zoomControl.bool_0)
			{
				zoomControl.Mode = ZoomControlModes.Custom;
			}
		}
	}

	private static void smethod_8(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		ZoomControl zoomControl = (ZoomControl)dependencyObject_0;
		if (zoomControl.scaleTransform_0 == null)
		{
			return;
		}
		double num = Math.Round((double)dependencyPropertyChangedEventArgs_0.NewValue / 100.0, 2);
		double num2 = Math.Round((double)dependencyPropertyChangedEventArgs_0.OldValue / 100.0, 2);
		if (Math.Round(zoomControl.Zoom, 2) != num)
		{
			Point point = new Point(zoomControl.ActualWidth / 2.0, zoomControl.ActualHeight / 2.0);
			Point point2 = new Point(zoomControl.ActualWidth / 2.0, zoomControl.ActualHeight / 2.0);
			Point point3 = point;
			if (!zoomControl.LastMouseLocation.Equals(new Point(0.0, 0.0)))
			{
				point = zoomControl.LastMouseLocation;
				point3 = zoomControl.LastMouseLocation;
			}
			double num3 = num2;
			double num4 = num;
			Vector vector = new Vector(zoomControl.TranslateX, zoomControl.TranslateY);
			Vector vector2 = point - point2;
			Vector vector3 = point3 - point2;
			Vector vector4 = (vector2 - vector) / num3;
			Vector vector5 = vector4 * num4 + vector;
			Vector vector6 = vector3 - vector5;
			double double_ = zoomControl.method_0(zoomControl.TranslateX + vector6.X, num4);
			double double_2 = zoomControl.method_1(zoomControl.TranslateY + vector6.Y, num4);
			zoomControl.Zoom = Math.Round(num, 2);
			zoomControl.method_6(num4, double_, double_2);
			zoomControl.Mode = ZoomControlModes.Custom;
		}
	}

	private static void smethod_9(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		ZoomControl zoomControl = (ZoomControl)dependencyObject_0;
		if (zoomControl.scaleTransform_0 != null)
		{
			double num = (double)dependencyPropertyChangedEventArgs_0.NewValue;
			zoomControl.scaleTransform_0.ScaleX = num;
			zoomControl.scaleTransform_0.ScaleY = num;
			zoomControl.ScaleTransform = new ScaleTransform(num, num, zoomControl.scaleTransform_0.CenterX, zoomControl.scaleTransform_0.CenterY);
			if (!zoomControl.bool_0)
			{
				double num2 = (double)dependencyPropertyChangedEventArgs_0.NewValue / (double)dependencyPropertyChangedEventArgs_0.OldValue;
				zoomControl.TranslateX *= num2;
				zoomControl.TranslateY *= num2;
				zoomControl.Mode = ZoomControlModes.Custom;
			}
			if (Math.Round(num, 1) != zoomControl.ZoomPercentage / 100.0)
			{
				zoomControl.SetValue(ZoomPercentageProperty, zoomControl.Zoom * 100.0);
			}
			zoomControl.method_5();
			zoomControl.RaiseZoomingChangedEvent(zoomControl, null);
			if (zoomControl.measurementChangedEvent_0 != null)
			{
				zoomControl.measurementChangedEvent_0(zoomControl, new EventArgs());
			}
		}
	}

	public void DoZoomByMeasurementFactor(Point point_1, double double_3)
	{
		MeasurementFactor *= double_3;
		Point point = new Point(ActualWidth / 2.0, ActualHeight / 2.0);
		double zoom = Zoom;
		double value = zoom * double_3;
		value = Math.Round(value, 1);
		Vector vector = new Vector(TranslateX, TranslateY);
		Vector vector2 = point_1 - point;
		Vector vector3 = point_1 - point;
		Vector vector4 = (vector2 - vector) / zoom;
		Vector vector5 = vector4 * value + vector;
		Vector vector6 = vector3 - vector5;
		double double_4 = method_0(TranslateX + vector6.X, value);
		double double_5 = method_1(TranslateY + vector6.Y, value);
		method_6(value, double_4, double_5);
		Mode = ZoomControlModes.Custom;
		if (measurementChangedEvent_0 != null)
		{
			measurementChangedEvent_0(this, new EventArgs());
		}
	}

	private void ZoomControl_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta == 0)
		{
			return;
		}
		if (CalculateScaleFactorOnMouseWheel != null)
		{
			CalculateScaleFactorOnMouseWheel(this, e.Delta);
		}
		if (ModifierMode == ZoomViewModifierMode.None)
		{
			e.Handled = true;
			Point point_ = new Point(ActualWidth / 2.0, ActualHeight / 2.0);
			Point point = (LastMouseLocation = e.GetPosition(this));
			double num = (0.0 - (double)(Math.Abs(e.Delta) / e.Delta) * ScaleByFactor) * 10.0;
			if (ZoomCanvas.ConfigurationSettings.IsReverseZoom)
			{
				num = 0.0 - num;
			}
			double double_ = Math.Max(1.0 / MaxZoomDelta, Math.Min(MaxZoomDelta, num / 10000.0 * ZoomDeltaMultiplier + 1.0));
			method_4(double_, point_, point, point);
			if (measurementChangedEvent_0 != null)
			{
				measurementChangedEvent_0(this, new EventArgs());
			}
		}
	}

	private void method_4(double double_3, Point point_1, Point point_2, Point point_3)
	{
		double zoom = Zoom;
		double_3 = ((double_3 > 1.0) ? (zoom + ScaleByFactor) : (zoom - ScaleByFactor));
		double val = double_3;
		val = Math.Max(MinZoom, Math.Min(MaxZoom, val));
		val = Math.Round(val, 2);
		Vector vector = new Vector(TranslateX, TranslateY);
		Vector vector2 = point_2 - point_1;
		Vector vector3 = point_3 - point_1;
		Vector vector4 = (vector2 - vector) / zoom;
		Vector vector5 = vector4 * val + vector;
		Vector vector6 = vector3 - vector5;
		double double_4 = method_0(TranslateX + vector6.X, val);
		double double_5 = method_1(TranslateY + vector6.Y, val);
		method_6(val, double_4, double_5);
		Mode = ZoomControlModes.Custom;
	}

	private void method_5()
	{
		if (ScaleTransform.Inverse is Transform transform)
		{
			HitWidth = transform.TransformBounds(new Rect(0.0, 0.0, 4.0, 0.0)).Width;
		}
	}

	public double GetSnapHitWidth()
	{
		if (ScaleTransform.Inverse is Transform transform)
		{
			return transform.TransformBounds(new Rect(0.0, 0.0, 7.0, 0.0)).Width;
		}
		return 7.0;
	}

	private void method_6(double double_3, double double_4, double double_5)
	{
		bool_0 = true;
		Duration duration_ = new Duration(AnimationLength);
		method_7(TranslateXProperty, double_4, duration_);
		method_7(TranslateYProperty, double_5, duration_);
		method_7(ZoomProperty, double_3, duration_);
		SetValue(ZoomPercentageProperty, Zoom * 100.0);
	}

	private void method_7(DependencyProperty dependencyProperty_0, double double_3, Duration duration_0)
	{
		if (!double.IsNaN(double_3) && !double.IsInfinity(double_3))
		{
			DoubleAnimation doubleAnimation = new DoubleAnimation(double_3, duration_0);
			if (dependencyProperty_0 == ZoomProperty)
			{
				int_0++;
				doubleAnimation.Completed += (object sender, EventArgs e) =>
				{
					int_0--;
					if (int_0 > 0)
					{
						if (measurementChangedEvent_0 != null)
						{
							measurementChangedEvent_0(this, e);
						}
						SetValue(ZoomPercentageProperty, Zoom * 100.0);
					}
					else
					{
						double zoom = Zoom;
						BeginAnimation(ZoomProperty, null);
						SetValue(ZoomProperty, zoom);
						SetValue(ZoomPercentageProperty, zoom * 100.0);
						bool_0 = false;
						if (measurementChangedEvent_0 != null)
						{
							measurementChangedEvent_0(this, e);
						}
					}
				};
			}
			BeginAnimation(dependencyProperty_0, doubleAnimation, HandoffBehavior.Compose);
		}
		else if (dependencyProperty_0 == ZoomProperty)
		{
			bool_0 = false;
		}
	}

	public void ZoomToOriginal()
	{
		Mode = ZoomControlModes.Original;
	}

	private void method_8()
	{
		if (class2336_0 != null)
		{
			Vector vector = method_9();
			method_6(1.0, vector.X, vector.Y);
		}
	}

	private Vector method_9()
	{
		if (class2336_0 == null)
		{
			return new Vector(0.0, 0.0);
		}
		double num = class2336_0.Size_0.Width - class2336_0.DesiredSize.Width;
		double num2 = class2336_0.Size_0.Height - class2336_0.DesiredSize.Height;
		double x = (0.0 - num) / 2.0;
		double y = (0.0 - num2) / 2.0;
		int num3 = 0;
		if (ZoomCanvas is WPFCamCanvas)
		{
			y = (0.0 - num2) / 2.0 + class2336_0.Size_0.Height + (double)num3;
		}
		return new Vector(x, y);
	}

	private Vector method_10(double double_3)
	{
		if (class2336_0 == null)
		{
			return new Vector(0.0, 0.0);
		}
		double num = FitToWindowOffset.Width / double_3;
		double num2 = FitToWindowOffset.Height / double_3;
		if (double.IsNaN(num))
		{
			num = 0.0;
		}
		if (double.IsNaN(num2))
		{
			num2 = 0.0;
		}
		double num3 = class2336_0.Size_0.Width - num - class2336_0.DesiredSize.Width;
		double num4 = class2336_0.Size_0.Height + num2 - class2336_0.DesiredSize.Height;
		double x = (0.0 - num3) / 2.0;
		double y = (0.0 - num4) / 2.0;
		if (ZoomCanvas is WPFCamCanvas)
		{
			y = (0.0 - num4) / 2.0 + class2336_0.Size_0.Height;
		}
		return new Vector(x, y);
	}

	public void ZoomToFill()
	{
		Mode = ZoomControlModes.Fill;
		if (!(ZoomCanvas is WPFCadCanvas))
		{
			method_12();
		}
	}

	public void SetPresenterSize(Size size_0)
	{
		class2336_0.Size_0 = size_0;
	}

	public void ZoomToFill(Rect rect_0)
	{
		Mode = ZoomControlModes.Fill;
		method_11(rect_0);
	}

	private void method_11(Rect rect_0)
	{
		if (class2336_0 != null)
		{
			double num = Math.Min(ActualWidth / rect_0.Width, ActualHeight / rect_0.Height);
			Point point = class2336_0.TranslatePoint(rect_0.TopLeft, ZoomCanvas);
			Vector vector = method_9();
			Vector vector2 = new Point(vector.X, vector.Y) - point;
			vector = vector2;
			num -= num * 0.1;
			num = method_13(num);
			method_6(num, vector.X * num, vector.Y * num);
		}
	}

	private void method_12()
	{
		if (class2336_0 != null)
		{
			double num = Math.Min((ActualWidth - FitToWindowOffset.Width) / class2336_0.Size_0.Width, (ActualHeight - FitToWindowOffset.Height) / class2336_0.Size_0.Height);
			num *= 10.0;
			num = Math.Floor(num);
			num /= 10.0;
			if (num < 0.1)
			{
				num = 0.1;
			}
			Vector vector = method_10(num);
			method_6(num, vector.X * num, vector.Y * num);
		}
	}

	private double method_13(double double_3)
	{
		double num = 0.001;
		if (double_3 < num)
		{
			return num;
		}
		if (double_3 > MaxZoom)
		{
			return MaxZoom;
		}
		return double_3;
	}

	public void RaiseZoomingChangedEvent(object sender, EventArgs e)
	{
		if (zoomingChangedEvent_0 != null)
		{
			zoomingChangedEvent_0(sender, e);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Presenter = GetTemplateChild("PART_Presenter") as Class2336;
		if (Presenter != null)
		{
			Presenter.SizeChanged += (object sender, SizeChangedEventArgs e) =>
			{
				if (Mode == ZoomControlModes.Fill)
				{
					if (!(ZoomCanvas is WPFCadCanvas))
					{
						method_12();
					}
				}
				else if (e.HeightChanged)
				{
					double num = e.PreviousSize.Height - e.NewSize.Height;
					translateTransform_0.Y -= num * ((Zoom + 1.0) / 2.0);
					TranslateTransform = translateTransform_0;
					TranslateY = translateTransform_0.Y;
				}
			};
			Presenter.method_0((object object_0, Size size_0) =>
			{
				if (Mode == ZoomControlModes.Fill && !(ZoomCanvas is WPFCadCanvas))
				{
					method_12();
				}
			});
		}
		method_14();
		ZoomToFill();
	}

	private void method_14()
	{
		if (ZoomCanvas is WPFCamCanvas)
		{
			method_15(GetTemplateChild("PART_ContentLeft") as Class2336);
			method_15(GetTemplateChild("PART_ContentBottom") as Class2336);
			if (BottomRuler != null && BottomRuler is FixSizedRulerControlV7)
			{
				(BottomRuler as FixSizedRulerControlV7).Margin = new Thickness(0.0, RulerSize, 0.0, 0.0);
			}
		}
	}

	private void method_15(Class2336 class2336_1)
	{
		if (class2336_1 != null)
		{
			class2336_1.Margin = new Thickness(0.0, 0.0 - RulerSize, 0.0, 0.0);
		}
	}

	[CompilerGenerated]
	private void method_16(object sender, EventArgs e)
	{
		int_0--;
		if (int_0 > 0)
		{
			if (measurementChangedEvent_0 != null)
			{
				measurementChangedEvent_0(this, e);
			}
			SetValue(ZoomPercentageProperty, Zoom * 100.0);
			return;
		}
		double zoom = Zoom;
		BeginAnimation(ZoomProperty, null);
		SetValue(ZoomProperty, zoom);
		SetValue(ZoomPercentageProperty, zoom * 100.0);
		bool_0 = false;
		if (measurementChangedEvent_0 != null)
		{
			measurementChangedEvent_0(this, e);
		}
	}

	[CompilerGenerated]
	private void method_17(object sender, SizeChangedEventArgs e)
	{
		if (Mode == ZoomControlModes.Fill)
		{
			if (!(ZoomCanvas is WPFCadCanvas))
			{
				method_12();
			}
		}
		else if (e.HeightChanged)
		{
			double num = e.PreviousSize.Height - e.NewSize.Height;
			translateTransform_0.Y -= num * ((Zoom + 1.0) / 2.0);
			TranslateTransform = translateTransform_0;
			TranslateY = translateTransform_0.Y;
		}
	}

	[CompilerGenerated]
	private void method_18(object object_0, Size size_0)
	{
		if (Mode == ZoomControlModes.Fill && !(ZoomCanvas is WPFCadCanvas))
		{
			method_12();
		}
	}
}
