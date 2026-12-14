using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;
using AvaloniaBitmap = Avalonia.Media.Imaging.RenderTargetBitmap;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;

public class FixSizedRulerControlV7 : FrameworkElement
{
	public class ScaleModeChangedEventArgs : EventArgs
	{
		public enumScaleMode Mode;

		public ScaleModeChangedEventArgs(enumScaleMode enumScaleMode_0)
		{
			Mode = enumScaleMode_0;
		}
	}

	public class HooverValueEventArgs : EventArgs
	{
		public double Value;

		public HooverValueEventArgs(double double_0)
		{
			Value = double_0;
		}
	}

	public delegate void ScaleModeChangedEvent(object sender, ScaleModeChangedEventArgs e);

	private int int_0;

	private BitmapSource bitmapSource_0;

	private object object_0 = new object();

	private Transform transform_0;

	private bool bool_0 = LicenseManager.UsageMode == LicenseUsageMode.Designtime;

	private float float_0 = 96f;

	public static readonly DependencyProperty OriginOffsetProperty;

	public static DependencyProperty ScaleModeProperty;

	public static DependencyProperty IsMouseTrackingOnProperty;

	public static DependencyProperty DivisionMarkFactorProperty;

	public static DependencyProperty MajorIntervalProperty;

	public static DependencyProperty StartValueProperty;

	public static DependencyProperty ActualSizeProperty;

	public static DependencyProperty RulerAlignmentProperty;

	public static DependencyProperty ZoomCanvasProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static DependencyProperty BackColorProperty;

	public static DependencyProperty ForeColorProperty;

	public static DependencyProperty TrackLineColorProperty;

	public static DependencyProperty FontFamilyProperty;

	public static DependencyProperty FontSizeProperty;

	public static DependencyProperty MouseTrackLineProperty;

	public static DependencyProperty ZoomFactorProperty;

	private ScaleModeChangedEvent scaleModeChangedEvent_0;

	private double double_0;

	private double double_1;

	private double double_2;

	private bool _ShowZeroMark => OriginOffset != 0.0;

	public double OriginOffset
	{
		get
		{
			return (double)GetValue(OriginOffsetProperty);
		}
		set
		{
			SetValue(OriginOffsetProperty, value);
		}
	}

	public double MouseTrackLine
	{
		get
		{
			return (double)GetValue(MouseTrackLineProperty);
		}
		set
		{
			SetValue(MouseTrackLineProperty, value);
		}
	}

	public UIElement ZoomCanvas
	{
		get
		{
			return (UIElement)GetValue(ZoomCanvasProperty);
		}
		set
		{
			SetValue(ZoomCanvasProperty, value);
		}
	}

	[Category("Ruler")]
	[Description("Horizontal or vertical layout")]
	public enumOrientation Orientation
	{
		get
		{
			return (enumOrientation)GetValue(OrientationProperty);
		}
		set
		{
			SetValue(OrientationProperty, value);
		}
	}

	[Category("Ruler")]
	[Description("A value from which the ruler marking should be shown.  Default is zero.")]
	public double StartValue
	{
		get
		{
			return (double)GetValue(StartValueProperty);
		}
		set
		{
			SetValue(StartValueProperty, value);
		}
	}

	[Category("Ruler")]
	[Description("The scale to use")]
	public enumScaleMode ScaleMode
	{
		get
		{
			return (enumScaleMode)GetValue(ScaleModeProperty);
		}
		set
		{
			enumScaleMode scaleMode = ScaleMode;
			SetValue(ScaleModeProperty, value);
			if (MajorInterval == method_1(scaleMode))
			{
				int_0 = method_2(ScaleMode);
				MajorInterval = method_1(ScaleMode);
			}
			if (scaleModeChangedEvent_0 != null)
			{
				scaleModeChangedEvent_0(this, new ScaleModeChangedEventArgs(value));
			}
		}
	}

	[Description("The value of the major interval.  When displaying inches, 1 is a typical value.  When displaying Points, 36 or 72 might good values.")]
	[Category("Ruler")]
	public int MajorInterval
	{
		get
		{
			return (int)GetValue(MajorIntervalProperty);
		}
		set
		{
			SetValue(MajorIntervalProperty, value);
			int_0 = method_2(ScaleMode) * value / method_1(ScaleMode);
		}
	}

	[Description("The height or width of this control multiplied by the reciprocal of this number will be used to compute the height of the non-middle division marks.")]
	[Category("Ruler")]
	public int DivisionMarkFactor
	{
		get
		{
			return (int)GetValue(DivisionMarkFactorProperty);
		}
		set
		{
			SetValue(DivisionMarkFactorProperty, value);
		}
	}

	[Category("Ruler")]
	[Description("TRUE if a line is displayed to track the current position of the mouse and events are generated as the mouse moves.")]
	public bool IsMouseTrackingOn
	{
		get
		{
			return (bool)GetValue(IsMouseTrackingOnProperty);
		}
		set
		{
			SetValue(IsMouseTrackingOnProperty, value);
		}
	}

	[Description("The font used to display the division number")]
	public FontFamily FontFamily
	{
		get
		{
			return (FontFamily)GetValue(FontFamilyProperty);
		}
		set
		{
			SetValue(FontFamilyProperty, value);
		}
	}

	public double FontSize
	{
		get
		{
			return (double)GetValue(FontSizeProperty);
		}
		set
		{
			SetValue(FontSizeProperty, value);
		}
	}

	[Description("The color used to lines and numbers on the ruler")]
	[DefaultValue(typeof(Color), "Red")]
	public Color TrackLineColor
	{
		get
		{
			return (Color)GetValue(TrackLineColorProperty);
		}
		set
		{
			SetValue(TrackLineColorProperty, value);
		}
	}

	[Description("The color used to lines and numbers on the ruler")]
	[DefaultValue(typeof(Color), "ControlDarkDark")]
	public Color ForeColor
	{
		get
		{
			return (Color)GetValue(ForeColorProperty);
		}
		set
		{
			SetValue(ForeColorProperty, value);
		}
	}

	[Description("The color used to paint the background of the ruler")]
	[DefaultValue(typeof(Color), "White")]
	public Color BackColor
	{
		get
		{
			return (Color)GetValue(BackColorProperty);
		}
		set
		{
			SetValue(BackColorProperty, value);
		}
	}

	[DefaultValue(0.1)]
	[Category("Ruler")]
	[Description("A factor between 0.1 and 10 by which the displayed scale will be zoomed.")]
	public double ZoomFactor
	{
		get
		{
			return (double)GetValue(ZoomFactorProperty);
		}
		set
		{
			SetValue(ZoomFactorProperty, value);
		}
	}

	[Category("Ruler")]
	[Description("True if the ruler measurement is to be based on the systems pixels per inch figure")]
	public bool ActualSize
	{
		get
		{
			return (bool)GetValue(ActualSizeProperty);
		}
		set
		{
			SetValue(ActualSizeProperty, value);
		}
	}

	[Description("Determines how the ruler markings are displayed")]
	[Category("Ruler")]
	public enumRulerAlignment RulerAlignment
	{
		get
		{
			return (enumRulerAlignment)GetValue(RulerAlignmentProperty);
		}
		set
		{
			SetValue(RulerAlignmentProperty, value);
		}
	}

	public event ScaleModeChangedEvent ScaleModeChanged
	{
		add
		{
			ScaleModeChangedEvent scaleModeChangedEvent = scaleModeChangedEvent_0;
			ScaleModeChangedEvent scaleModeChangedEvent2;
			do
			{
				scaleModeChangedEvent2 = scaleModeChangedEvent;
				ScaleModeChangedEvent value2 = (ScaleModeChangedEvent)Delegate.Combine(scaleModeChangedEvent2, value);
				scaleModeChangedEvent = Interlocked.CompareExchange(ref scaleModeChangedEvent_0, value2, scaleModeChangedEvent2);
			}
			while ((object)scaleModeChangedEvent != scaleModeChangedEvent2);
		}
		remove
		{
			ScaleModeChangedEvent scaleModeChangedEvent = scaleModeChangedEvent_0;
			ScaleModeChangedEvent scaleModeChangedEvent2;
			do
			{
				scaleModeChangedEvent2 = scaleModeChangedEvent;
				ScaleModeChangedEvent value2 = (ScaleModeChangedEvent)Delegate.Remove(scaleModeChangedEvent2, value);
				scaleModeChangedEvent = Interlocked.CompareExchange(ref scaleModeChangedEvent_0, value2, scaleModeChangedEvent2);
			}
			while ((object)scaleModeChangedEvent != scaleModeChangedEvent2);
		}
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is FixSizedRulerControlV7 fixSizedRulerControlV)
		{
			fixSizedRulerControlV.method_0(dependencyPropertyChangedEventArgs_0);
		}
	}

	private static void smethod_1(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		FixSizedRulerControlV7 fixSizedRulerControlV = (FixSizedRulerControlV7)dependencyObject_0;
		fixSizedRulerControlV.int_0 = fixSizedRulerControlV.method_2(fixSizedRulerControlV.ScaleMode) * (int)dependencyPropertyChangedEventArgs_0.NewValue / fixSizedRulerControlV.method_1(fixSizedRulerControlV.ScaleMode);
	}

	private static void smethod_2(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		FixSizedRulerControlV7 fixSizedRulerControlV = (FixSizedRulerControlV7)dependencyObject_0;
		enumScaleMode enumScaleMode_ = (enumScaleMode)dependencyPropertyChangedEventArgs_0.OldValue;
		if (fixSizedRulerControlV.MajorInterval == fixSizedRulerControlV.method_1(enumScaleMode_))
		{
			fixSizedRulerControlV.int_0 = fixSizedRulerControlV.method_2((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue);
			fixSizedRulerControlV.MajorInterval = fixSizedRulerControlV.method_1((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue);
		}
		if (fixSizedRulerControlV.scaleModeChangedEvent_0 != null)
		{
			fixSizedRulerControlV.scaleModeChangedEvent_0(dependencyObject_0, new ScaleModeChangedEventArgs((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue));
		}
	}

	private void method_0(DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (!((double)dependencyPropertyChangedEventArgs_0.NewValue < 0.01))
		{
			method_3();
		}
	}

	private static bool smethod_3(object object_1)
	{
		return (double)object_1 >= 0.0;
	}

	private static bool smethod_4(object object_1)
	{
		return (int)object_1 > 0;
	}

	private static bool smethod_5(object object_1)
	{
		return (int)object_1 > 0;
	}

	static FixSizedRulerControlV7()
	{
		OriginOffsetProperty = DependencyProperty.Register("OriginOffset", typeof(double), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
		ScaleModeProperty = DependencyProperty.Register("ScaleMode", typeof(enumScaleMode), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(enumScaleMode.smPixels, FrameworkPropertyMetadataOptions.AffectsRender, smethod_2));
		IsMouseTrackingOnProperty = DependencyProperty.Register("IsMouseTrackingOn", typeof(bool), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
		DivisionMarkFactorProperty = DependencyProperty.Register("DivisionMarkFactor", typeof(int), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(5, FrameworkPropertyMetadataOptions.AffectsRender), smethod_5);
		MajorIntervalProperty = DependencyProperty.Register("MajorInterval", typeof(int), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(100, FrameworkPropertyMetadataOptions.AffectsRender, smethod_1), smethod_4);
		StartValueProperty = DependencyProperty.Register("StartValue", typeof(double), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(-151.0, FrameworkPropertyMetadataOptions.AffectsRender));
		ActualSizeProperty = DependencyProperty.Register("ActualSize", typeof(bool), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
		RulerAlignmentProperty = DependencyProperty.Register("RulerAlignment", typeof(enumRulerAlignment), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(enumRulerAlignment.raBottomOrRight, FrameworkPropertyMetadataOptions.AffectsRender));
		ZoomCanvasProperty = DependencyProperty.Register("ZoomCanvas", typeof(UIElement), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(enumOrientation), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(enumOrientation.orHorizontal, FrameworkPropertyMetadataOptions.AffectsRender));
		BackColorProperty = DependencyProperty.Register("BackColor", typeof(Color), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(Colors.White, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));
		ForeColorProperty = DependencyProperty.Register("ForeColor", typeof(Color), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));
		TrackLineColorProperty = DependencyProperty.Register("TrackLineColor", typeof(Color), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(Colors.Red, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));
		FontFamilyProperty = DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(SystemFonts.CaptionFontFamily, FrameworkPropertyMetadataOptions.AffectsRender));
		FontSizeProperty = DependencyProperty.Register("FontSize", typeof(double), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(12.0, FrameworkPropertyMetadataOptions.AffectsRender));
		MouseTrackLineProperty = DependencyProperty.Register("MouseTrackLine", typeof(double), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(-1000.0, FrameworkPropertyMetadataOptions.AffectsRender));
		ZoomFactorProperty = DependencyProperty.Register("ZoomFactor", typeof(double), typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender, smethod_0), smethod_3);
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FixSizedRulerControlV7), new FrameworkPropertyMetadata(typeof(FixSizedRulerControlV7)));
	}

	public FixSizedRulerControlV7()
	{
		float_0 = 96f;
		int_0 = 100;
		IsVisibleChanged += FixSizedRulerControlV7_IsVisibleChanged;
	}

	private static void OnPaletteChanged(DependencyObject source, DependencyPropertyChangedEventArgs args)
	{
		var ruler = (FixSizedRulerControlV7)source;
		ruler.ForceRulerReDraw();
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		base.OnRender(drawingContext);
		SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl.ZoomControl typedParent = WPFCommon.GetTypedParent<SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl.ZoomControl>(VisualTreeHelper.GetParent(this) as FrameworkElement);
		BindingExpression bindingExpression = GetBindingExpression(ZoomFactorProperty);
		if (bindingExpression == null)
		{
			Binding binding = new Binding("Zoom");
			binding.Source = typedParent;
			binding.Mode = BindingMode.OneWay;
			BindingOperations.SetBinding(this, ZoomFactorProperty, binding);
		}
		if (Orientation == enumOrientation.orHorizontal)
		{
			BindingExpression bindingExpression2 = GetBindingExpression(FrameworkElement.WidthProperty);
			if (bindingExpression2 == null)
			{
				Binding binding2 = new Binding("Width");
				binding2.Source = ZoomCanvas;
				binding2.Mode = BindingMode.OneWay;
				BindingOperations.SetBinding(this, FrameworkElement.WidthProperty, binding2);
			}
		}
		else
		{
			BindingExpression bindingExpression3 = GetBindingExpression(FrameworkElement.HeightProperty);
			if (bindingExpression3 == null)
			{
				Binding binding3 = new Binding("Height");
				binding3.Source = ZoomCanvas;
				binding3.Mode = BindingMode.OneWay;
				BindingOperations.SetBinding(this, FrameworkElement.HeightProperty, binding3);
			}
			BindingExpression bindingExpression4 = GetBindingExpression(UIElement.RenderTransformProperty);
			if (bindingExpression4 == null)
			{
				Binding binding4 = new Binding("Height");
				binding4.Source = ZoomCanvas;
				binding4.Mode = BindingMode.OneWay;
				FixedVRulerTransformConverter converter = new FixedVRulerTransformConverter();
				binding4.Converter = converter;
				binding4.ConverterParameter = Width.ToString();
				BindingOperations.SetBinding(this, UIElement.RenderTransformProperty, binding4);
			}
		}
		transform_0 = typedParent.ScaleTransform.Inverse as Transform;
		if (Orientation == enumOrientation.orVertical && RenderTransform is TranslateTransform translateTransform && transform_0 != null)
		{
			double num = method_4(transform_0, Width);
			translateTransform.X = 0.0 - num;
		}
		if (transform_0 == null)
		{
			return;
		}
		lock (object_0)
		{
			drawingContext.PushTransform(transform_0);
			DrawControl(drawingContext);
			drawingContext.Pop();
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		ForceRulerReDraw();
		InvalidateVisual();
	}

	private void FixSizedRulerControlV7_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
		{
			ForceRulerReDraw();
			InvalidateVisual();
		}
	}

	private int method_1(enumScaleMode enumScaleMode_0)
	{
		int result = 10;
		switch (enumScaleMode_0)
		{
		case enumScaleMode.smPoints:
			result = 72;
			break;
		case enumScaleMode.smPixels:
			result = 100;
			break;
		case enumScaleMode.smCentimetres:
			result = 1;
			break;
		case enumScaleMode.smInches:
			result = 1;
			break;
		case enumScaleMode.smMillimetres:
			result = 1;
			break;
		}
		return result;
	}

	private int method_2(enumScaleMode enumScaleMode_0)
	{
		return 100;
	}

	private void method_3()
	{
		MajorInterval = SheetRulerDrawing.MajorIntervalAtZoom(ZoomFactor);
	}

	public void ForceRulerReDraw()
	{
		bitmapSource_0 = null;
	}

	public void DrawControl(DrawingContext drawingContext_0)
	{
		double num = ((Orientation == enumOrientation.orHorizontal) ? ZoomFactor : 1.0);
		double num2 = ((Orientation == enumOrientation.orVertical) ? ZoomFactor : 1.0);
		bitmapSource_0 ??= CreateWpfRulerBitmap();
		if (bitmapSource_0 != null)
		{
			var bounds = Orientation == enumOrientation.orHorizontal
				? new Rect(double_0, 0.0, double_1, double_2)
				: new Rect(0.0, -double_0, double_1, double_2);
			drawingContext_0.DrawImage(bitmapSource_0, bounds);
		}
		double num3 = Width * num;
		double num4 = Height * num2;
		if (Orientation == enumOrientation.orVertical)
		{
			PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
			double num5 = 0.5;
			Point start = new Point(num5, num4 + num5);
			Point point = new Point(Width - num5, num4 + Width - num5);
			pathSegmentCollection.Add(new LineSegment(new Point(point.X, start.Y), isStroked: true));
			pathSegmentCollection.Add(new LineSegment(point, isStroked: true));
			pathSegmentCollection.Add(new LineSegment(new Point(start.X, point.Y), isStroked: true));
			PathFigure item = new PathFigure(start, pathSegmentCollection, closed: true);
			List<PathFigure> list = new List<PathFigure>();
			list.Add(item);
			PathGeometry geometry = new PathGeometry(list);
			drawingContext_0.DrawGeometry(new SolidColorBrush(BackColor), new Pen(new SolidColorBrush(ForeColor), 1.0), geometry);
			if (!_ShowZeroMark)
			{
				FormattedText formattedText = method_10("(0,0)");
				formattedText.SetFontWeight(FontWeights.Medium);
				Point origin = new Point(Width - formattedText.Width - 4.0, num4 + 2.0);
				drawingContext_0.DrawText(formattedText, origin);
			}
		}
		if (!IsMouseTrackingOn || !(VisualTreeHelper.GetParent(this) is UIElement))
		{
			return;
		}
		double num6;
		if (Orientation == enumOrientation.orHorizontal)
		{
			num6 = ((ScaleMode == enumScaleMode.smCentimetres) ? DipHelper.CmToDip(MouseTrackLine) : DipHelper.InchToDip(MouseTrackLine));
			if (!bool_0)
			{
				num6 += PointToScreen(new Point(0.0, 0.0)).X - PointToScreen(new Point(0.0, 0.0)).X;
			}
			num6 = (transform_0.Inverse as Transform).Transform(new Point(num6, 0.0)).X;
			if (!(num6 > num3) && num6 >= 0.0)
			{
				double num7 = OriginOffset * ZoomFactor;
				Color color = ((num6 < num7) ? CanvasTheme.Ink(Colors.Blue, BackColor) : TrackLineColor);
				Pen pen = new Pen(new SolidColorBrush(color), 1.0);
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				solidColorBrush.Opacity = 0.1;
				SolidColorBrush brush = solidColorBrush;
				Point start2 = new Point(num7, 0.0);
				Point point2 = new Point(num7, Height);
				Point point3 = new Point(num6, Height);
				Point point4 = new Point(num6, 0.0);
				PathSegmentCollection pathSegmentCollection2 = new PathSegmentCollection();
				pathSegmentCollection2.Add(new LineSegment(point2, isStroked: true));
				pathSegmentCollection2.Add(new LineSegment(point3, isStroked: false));
				pathSegmentCollection2.Add(new LineSegment(point4, isStroked: true));
				PathSegmentCollection segments = pathSegmentCollection2;
				drawingContext_0.DrawGeometry(brush, pen, new PathGeometry(new List<PathFigure>
				{
					new PathFigure(start2, segments, closed: true)
				}));
			}
			return;
		}
		num6 = ((ScaleMode == enumScaleMode.smCentimetres) ? DipHelper.CmToDip(MouseTrackLine) : DipHelper.InchToDip(MouseTrackLine));
		if (!bool_0)
		{
			num6 += PointToScreen(new Point(0.0, 0.0)).Y - PointToScreen(new Point(0.0, 0.0)).Y;
		}
		num6 = (transform_0.Inverse as Transform).Transform(new Point(0.0, num6)).Y;
		num6 += num4;
		if (!(num6 > num4) && num6 >= 0.0)
		{
			double num8 = (Height - OriginOffset) * ZoomFactor;
			Color color2 = ((num6 < num8) ? TrackLineColor : CanvasTheme.Ink(Colors.Blue, BackColor));
			Pen pen2 = new Pen(new SolidColorBrush(color2), 1.0);
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(color2);
			solidColorBrush2.Opacity = 0.1;
			SolidColorBrush brush2 = solidColorBrush2;
			Point start3 = new Point(0.0, num8);
			Point point5 = new Point(Width, num8);
			Point point6 = new Point(Width, num6);
			Point point7 = new Point(0.0, num6);
			new Point(0.0, num8);
			PathSegmentCollection pathSegmentCollection3 = new PathSegmentCollection();
			pathSegmentCollection3.Add(new LineSegment(point5, isStroked: true));
			pathSegmentCollection3.Add(new LineSegment(point6, isStroked: false));
			pathSegmentCollection3.Add(new LineSegment(point7, isStroked: true));
			pathSegmentCollection3.Add(new LineSegment(point7, isStroked: false));
			PathSegmentCollection segments2 = pathSegmentCollection3;
			drawingContext_0.DrawGeometry(brush2, pen2, new PathGeometry(new List<PathFigure>
			{
				new PathFigure(start3, segments2, closed: false)
			}));
		}
	}

	private double method_4(Transform transform_1, double double_3)
	{
		Point inPoint = new Point(0.0, double_3);
		transform_1.TryTransform(inPoint, out var result);
		return result.Y;
	}

	private AvaloniaBitmap RenderRulerBitmap()
	{
		if (ZoomCanvas is not SteelsCAM.CadCam.WPFCanvas.WPFCommonCanvas { DirectXCanvas: { CurrentCanvas: { } canvas } host } ||
			!CanvasViewport.IsValidScale((float)ZoomFactor))
		{
			return null;
		}

		var viewport = canvas.ViewPort;
		bool horizontal = Orientation == enumOrientation.orHorizontal;
		if (horizontal ? viewport.Top > 0 : viewport.Left > 0)
			return null;

		double cropX = 0;
		double cropY = 0;
		double width;
		double height;
		if (horizontal)
		{
			var left = host.PointToScreen(new Avalonia.Point(Math.Max(viewport.Left, 0), 0));
			var right = host.PointToScreen(new Avalonia.Point(Math.Min(viewport.Right, canvas.Width), 0));
			cropX = left.X - host.PointToScreen(new Avalonia.Point(0, 0)).X;
			width = right.X - left.X;
			height = Height;
		}
		else
		{
			var top = host.PointToScreen(new Avalonia.Point(0, -Math.Min(viewport.Bottom, canvas.Height)));
			var bottom = host.PointToScreen(new Avalonia.Point(0, -Math.Max(viewport.Top, 0)));
			cropY = host.PointToScreen(new Avalonia.Point(0, -canvas.Height)).Y - top.Y;
			width = Width;
			height = Math.Abs(bottom.Y - top.Y);
		}
		if (!double.IsFinite(width) || !double.IsFinite(height) || width < 0 || height <= 0 ||
			width >= int.MaxValue || height >= int.MaxValue)
		{
			return null;
		}

		var pixelSize = horizontal
			? new Avalonia.PixelSize(Math.Max(1, (int)width), Math.Max(1, (int)height))
			: new Avalonia.PixelSize((int)width, (int)height);
		if (pixelSize.Width <= 0 || pixelSize.Height <= 0)
			return null;

		AvaloniaBitmap bitmap = null;
		try
		{
			method_3();
			var typeface = new Avalonia.Media.Typeface(new Avalonia.Media.FontFamily(FontFamily.Source),
				weight: Avalonia.Media.FontWeight.Thin);
			var ruler = new SheetRulerDrawing(new Avalonia.Size(Width, Height), Orientation, RulerAlignment,
				ZoomFactor, OriginOffset, DivisionMarkFactor, typeface, FontSize,
				Avalonia.Media.Color.FromArgb(BackColor.A, BackColor.R, BackColor.G, BackColor.B),
				Avalonia.Media.Color.FromArgb(ForeColor.A, ForeColor.R, ForeColor.G, ForeColor.B));
			bitmap = new AvaloniaBitmap(pixelSize, new Avalonia.Vector(96, 96));
			using (var context = bitmap.CreateDrawingContext())
			using (context.PushTransform(Avalonia.Matrix.CreateTranslation(-cropX, -cropY)))
				ruler.Draw(context, viewport);

			double_0 = horizontal ? cropX : cropY;
			double_1 = width;
			double_2 = height;
			return bitmap;
		}
		catch (Exception exception)
		{
			bitmap?.Dispose();
			ExceptionHelper.LogError(exception);
			return null;
		}
	}

	private BitmapSource CreateWpfRulerBitmap()
	{
		using var bitmap = RenderRulerBitmap();
		return SteelsCAM.CadCam.WPFCanvas.WPFStaticCanvas.ToWpfBitmap(bitmap);
	}

	public void SetFontSize(CommonEnums.RulerStyle rulerStyle_0)
	{
		if (rulerStyle_0 == CommonEnums.RulerStyle.Thick)
		{
			FontSize = 12.0;
		}
		else
		{
			FontSize = 11.0;
		}
	}

	private FormattedText method_10(string string_0)
	{
		return new FormattedText(string_0, CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily, FontStyles.Normal, FontWeights.Thin, FontStretches.Normal), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
	}
}
