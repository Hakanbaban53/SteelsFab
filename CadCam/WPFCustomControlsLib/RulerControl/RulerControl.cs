using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.Directx2D;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;

public class RulerControl : FrameworkElement
{
	public class ScaleModeChangedEventArgs : EventArgs
	{
		public enumScaleMode Mode;

		public ScaleModeChangedEventArgs(enumScaleMode enumScaleMode_0)
		{
			Mode = enumScaleMode_0;
		}
	}

	public delegate void ScaleModeChangedEvent(object sender, ScaleModeChangedEventArgs e);

	private int int_0;

	private int int_1 = 1;

	private BitmapSource bitmapSource_0;

	private PathGeometry pathGeometry_0;

	private int int_2 = 3;

	private float float_0 = 96f;

	private ScaleModeChangedEvent scaleModeChangedEvent_0;

	public static DependencyProperty ScaleModeProperty = DependencyProperty.Register("ScaleMode", typeof(enumScaleMode), typeof(RulerControl), new FrameworkPropertyMetadata(enumScaleMode.smPixels, FrameworkPropertyMetadataOptions.AffectsRender, smethod_3));

	public static DependencyProperty IsMouseTrackingOnProperty = DependencyProperty.Register("IsMouseTrackingOn", typeof(bool), typeof(RulerControl), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty MiddleMarkFactorProperty = DependencyProperty.Register("MiddleMarkFactor", typeof(int), typeof(RulerControl), new FrameworkPropertyMetadata(3, FrameworkPropertyMetadataOptions.AffectsRender), smethod_8);

	public static DependencyProperty DivisionMarkFactorProperty = DependencyProperty.Register("DivisionMarkFactor", typeof(int), typeof(RulerControl), new FrameworkPropertyMetadata(5, FrameworkPropertyMetadataOptions.AffectsRender), smethod_7);

	public static DependencyProperty NumberOfDivisionsProperty = DependencyProperty.Register("NumberOfDivisions", typeof(int), typeof(RulerControl), new FrameworkPropertyMetadata(10, FrameworkPropertyMetadataOptions.AffectsRender), smethod_6);

	public static DependencyProperty MajorIntervalProperty = DependencyProperty.Register("MajorInterval", typeof(int), typeof(RulerControl), new FrameworkPropertyMetadata(100, FrameworkPropertyMetadataOptions.AffectsRender, smethod_2), smethod_5);

	public static DependencyProperty StartValueProperty = DependencyProperty.Register("StartValue", typeof(double), typeof(RulerControl), new FrameworkPropertyMetadata(-151.0, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty ActualSizeProperty = DependencyProperty.Register("ActualSize", typeof(bool), typeof(RulerControl), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty IsVerticalNumbersProperty = DependencyProperty.Register("IsVerticalNumbers", typeof(bool), typeof(RulerControl), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty RulerAlignmentProperty = DependencyProperty.Register("RulerAlignment", typeof(enumRulerAlignment), typeof(RulerControl), new FrameworkPropertyMetadata(enumRulerAlignment.raBottomOrRight, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty ZoomCanvasProperty = DependencyProperty.Register("ZoomCanvas", typeof(UIElement), typeof(RulerControl), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(enumOrientation), typeof(RulerControl), new FrameworkPropertyMetadata(enumOrientation.orHorizontal, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty BackColorProperty = DependencyProperty.Register("BackColor", typeof(Color), typeof(RulerControl), new FrameworkPropertyMetadata(Colors.White, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));

	public static DependencyProperty ForeColorProperty = DependencyProperty.Register("ForeColor", typeof(Color), typeof(RulerControl), new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));

	public static DependencyProperty TrackLineColorProperty = DependencyProperty.Register("TrackLineColor", typeof(Color), typeof(RulerControl), new FrameworkPropertyMetadata(Colors.Red, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));

	public static DependencyProperty FontFamilyProperty = DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(RulerControl), new FrameworkPropertyMetadata(SystemFonts.CaptionFontFamily, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty FontSizeProperty = DependencyProperty.Register("FontSize", typeof(double), typeof(RulerControl), new FrameworkPropertyMetadata(12.0, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty MouseTrackLineProperty = DependencyProperty.Register("MouseTrackLine", typeof(double), typeof(RulerControl), new FrameworkPropertyMetadata(-1000.0, FrameworkPropertyMetadataOptions.AffectsRender));

	public static DependencyProperty ZoomFactorProperty = DependencyProperty.Register("ZoomFactor", typeof(double), typeof(RulerControl), new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender, smethod_1, smethod_0));

	private Brush brush_0;

	private Brush brush_1;

	private Pen pen_0;

	private Pen pen_1;

	private double double_0;

	private bool bool_0;

	private Rect rect_0 = Rect.Empty;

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

	internal WPFCanvasDirect2D DrawingCanvas { get; set; }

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

	[Description("Horizontal or vertical layout")]
	[Category("Ruler")]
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

	[Description("A value from which the ruler marking should be shown.  Default is zero.")]
	[Category("Ruler")]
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
			if (MajorInterval == method_2(scaleMode))
			{
				int_0 = method_3(ScaleMode);
				MajorInterval = method_2(ScaleMode);
			}
			if (scaleModeChangedEvent_0 != null)
			{
				scaleModeChangedEvent_0(this, new ScaleModeChangedEventArgs(value));
			}
		}
	}

	[Category("Ruler")]
	[Description("The value of the major interval.  When displaying inches, 1 is a typical value.  When displaying Points, 36 or 72 might good values.")]
	public int MajorInterval
	{
		get
		{
			return (int)GetValue(MajorIntervalProperty);
		}
		set
		{
			SetValue(MajorIntervalProperty, value);
			int_0 = method_3(ScaleMode) * value / method_2(ScaleMode);
		}
	}

	[Category("Ruler")]
	[Description("How many divisions should be shown between each major interval")]
	public int NumberOfDivisions
	{
		get
		{
			return (int)GetValue(NumberOfDivisionsProperty);
		}
		set
		{
			SetValue(NumberOfDivisionsProperty, value);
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
	[Description("The height or width of this control multiplied by the reciprocal of this number will be used to compute the height of the middle division mark.")]
	public int MiddleMarkFactor
	{
		get
		{
			return (int)GetValue(FrameworkElement.MinWidthProperty);
		}
		set
		{
			SetValue(MiddleMarkFactorProperty, value);
		}
	}

	[Category("Ruler")]
	[Description("The value of the current mouse position expressed in unit of the scale set (centimetres, inches, etc.")]
	public double ScaleValue => method_4(int_1);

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

	[Category("Ruler")]
	[Description("Return the mouse position as number of pixels from the top or left of the control.  -1 means that the mouse is positioned before or after the control.")]
	public int MouseLocation => int_1;

	[Description("The color used to draw track line on the ruler")]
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

	[Description("")]
	[Category("Ruler")]
	public bool IsVerticalNumbers
	{
		get
		{
			return (bool)GetValue(IsVerticalNumbersProperty);
		}
		set
		{
			SetValue(IsVerticalNumbersProperty, value);
		}
	}

	[Description("A factor between 0.001 and 10 by which the displayed scale will be zoomed.")]
	[DefaultValue(0.1)]
	[Category("Ruler")]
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

	[Description("True if the ruler measurement is to be based on the systems pixels per inch figure")]
	[Category("Ruler")]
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

	private void method_0()
	{
		if (ZoomFactor == 0.01)
		{
			MajorInterval = 10000;
		}
		else if (ZoomFactor < 0.1)
		{
			MajorInterval = 5000;
		}
		else if (ZoomFactor < 0.4 && ZoomFactor >= 0.1)
		{
			MajorInterval = 500;
		}
		else if (ZoomFactor > 1.0 && ZoomFactor <= 3.0)
		{
			MajorInterval = 50;
		}
		else if (ZoomFactor > 3.0 && ZoomFactor <= 40.0)
		{
			MajorInterval = 10;
		}
		else if (ZoomFactor > 40.0)
		{
			MajorInterval = 1;
		}
		else
		{
			MajorInterval = 100;
		}
	}

	private static object smethod_0(DependencyObject dependencyObject_0, object object_0)
	{
		double num = (double)object_0;
		if (num < 0.001)
		{
			return 0.001;
		}
		return num;
	}

	private static void smethod_1(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is RulerControl rulerControl)
		{
			rulerControl.method_1(dependencyPropertyChangedEventArgs_0);
		}
	}

	private static void smethod_2(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		RulerControl rulerControl = (RulerControl)dependencyObject_0;
		rulerControl.int_0 = rulerControl.method_3(rulerControl.ScaleMode) * (int)dependencyPropertyChangedEventArgs_0.NewValue / rulerControl.method_2(rulerControl.ScaleMode);
	}

	private static void smethod_3(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		RulerControl rulerControl = (RulerControl)dependencyObject_0;
		enumScaleMode enumScaleMode_ = (enumScaleMode)dependencyPropertyChangedEventArgs_0.OldValue;
		if (rulerControl.MajorInterval == rulerControl.method_2(enumScaleMode_))
		{
			rulerControl.int_0 = rulerControl.method_3((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue);
			rulerControl.MajorInterval = rulerControl.method_2((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue);
		}
		if (rulerControl.scaleModeChangedEvent_0 != null)
		{
			rulerControl.scaleModeChangedEvent_0(dependencyObject_0, new ScaleModeChangedEventArgs((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue));
		}
	}

	private void method_1(DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (!((double)dependencyPropertyChangedEventArgs_0.NewValue < 0.01))
		{
			method_0();
		}
	}

	private static bool smethod_4(object object_0)
	{
		return (double)object_0 >= 0.01;
	}

	private static bool smethod_5(object object_0)
	{
		return (int)object_0 > 0;
	}

	private static bool smethod_6(object object_0)
	{
		return (int)object_0 > 0;
	}

	private static bool smethod_7(object object_0)
	{
		return (int)object_0 > 0;
	}

	private static bool smethod_8(object object_0)
	{
		return (int)object_0 > 0;
	}

	public RulerControl()
	{
		float_0 = 96f;
		int_0 = 100;
		IsVisibleChanged += RulerControl_IsVisibleChanged;
	}

	private void RulerControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
		{
			ForceRulerReDraw();
			InvalidateVisual();
		}
	}

	public double PixelToScaleValue(int int_3)
	{
		return method_4(int_3);
	}

	public int ScaleValueToPixel(double double_1)
	{
		return method_5(double_1);
	}

	private int method_2(enumScaleMode enumScaleMode_0)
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

	private int method_3(enumScaleMode enumScaleMode_0)
	{
		int num = 100;
		switch (enumScaleMode_0)
		{
		case enumScaleMode.smPoints:
			num = 660;
			break;
		case enumScaleMode.smPixels:
			num = 100;
			break;
		case enumScaleMode.smCentimetres:
			num = 262;
			break;
		case enumScaleMode.smInches:
			num = 660;
			break;
		case enumScaleMode.smMillimetres:
			num = 27;
			break;
		}
		double num2 = 0.0;
		num2 = ((enumScaleMode_0 != enumScaleMode.smPixels) ? ((double)num * ZoomFactor * (ActualSize ? ((double)float_0 / 480.0) : 0.2)) : ((double)num * ZoomFactor));
		if (num2 > 2147483647.0)
		{
			num2 = 2147483647.0;
		}
		return (int)num2;
	}

	private double method_4(int int_3)
	{
		if (int_3 < 0)
		{
			return 0.0;
		}
		double num = ((double)int_3 - (double)method_6()) / (double)int_0 * (double)MajorInterval;
		return num + StartValue;
	}

	[Description("May not return zero even when a -ve scale number is given as the returned value needs to allow for the border thickness")]
	private int method_5(double double_1)
	{
		double num = double_1 - StartValue;
		if (num < 0.0)
		{
			return method_6();
		}
		int num2 = Convert.ToInt32(num / (double)MajorInterval * (double)int_0);
		return num2 + method_6();
	}

	private int method_6()
	{
		return 0;
	}

	public void ForceRulerReDraw()
	{
		bitmapSource_0 = null;
	}

	public void NewDrawControl(DrawingContext drawingContext)
	{
		NewDrawControlDx(drawingContext);
	}

	public void NewDrawControlDx(DrawingContext drawingContext)
	{
		if (double.IsNaN(Width) || double.IsNaN(Height) || Width == 0.0 || Height == 0.0)
		{
			return;
		}
		if (bitmapSource_0 == null)
		{
			bitmapSource_0 = CreateBitmap((int)Width, (int)Height, 96.0, DrawRuler);
		}
		drawingContext.DrawImage(bitmapSource_0, new Rect(0.0, 0.0, Width, Height));
		if (!IsMouseTrackingOn || pathGeometry_0 == null || DrawingCanvas is not { } canvas)
		{
			return;
		}

		bool horizontal = Orientation == enumOrientation.orHorizontal;
		UnitPoint mouse = canvas.MousePoint;
		Point origin = canvas.PointToScreen(new Point());
		Point pointer = canvas.PointToScreen(new Point(mouse.X, mouse.Y));
		var bounds = pathGeometry_0.Bounds;
		var band = RulerTracking.GetBand(new Avalonia.Rect(bounds.X, bounds.Y, bounds.Width, bounds.Height), Orientation,
			horizontal ? origin.X + Height : origin.Y,
			horizontal ? pointer.X + Height : pointer.Y);
		if (band.Width <= 0 || band.Height <= 0)
		{
			return;
		}
		if (pen_0 == null)
		{
			CreateTrackingBrushes();
		}
		bool negative = (horizontal ? mouse.X : mouse.Y) < 0.0;
		drawingContext.PushClip(pathGeometry_0);
		drawingContext.DrawRectangle(negative ? brush_1 : brush_0, negative ? pen_1 : pen_0,
			new Rect(band.X, band.Y, band.Width, band.Height));
		drawingContext.Pop();
	}

	private void CreateTrackingBrushes()
	{
		(brush_0, pen_0) = CreateTrackingBrush(CanvasTheme.Ink(TrackLineColor, BackColor));
		(brush_1, pen_1) = CreateTrackingBrush(CanvasTheme.Ink(Colors.Blue, BackColor));
	}

	private static (Brush, Pen) CreateTrackingBrush(Color color)
	{
		var fill = new SolidColorBrush(color) { Opacity = 0.1 };
		fill.Freeze();
		var outline = new Pen(new SolidColorBrush(color), 1.0);
		outline.Freeze();
		return (fill, outline);
	}

	public void NewDrawControl_16_Jun_2017(DrawingContext drawingContext_0)
	{
		if (double.IsNaN(Width) || double.IsNaN(Height) || Width == 0.0 || Height == 0.0)
		{
			return;
		}
		if (bitmapSource_0 == null)
		{
			bitmapSource_0 = CreateBitmap((int)Width, (int)Height, 96.0, DrawRuler);
		}
		drawingContext_0.DrawImage(bitmapSource_0, new Rect(0.0, 0.0, Width, Height));
		if (!IsMouseTrackingOn || DrawingCanvas == null)
		{
			return;
		}
		UIElement uIElement = (UIElement)Parent;
		PathGeometry geometry = null;
		PathGeometry pathGeometry = null;
		if (Orientation == enumOrientation.orHorizontal)
		{
			double num = ((ScaleMode == enumScaleMode.smCentimetres) ? DipHelper.CmToDip(MouseTrackLine) : DipHelper.InchToDip(MouseTrackLine));
			num += uIElement.PointToScreen(new Point(0.0, 0.0)).X - PointToScreen(new Point(0.0, 0.0)).X;
			Point point = new Point(num, 0.0);
			Point point2 = new Point(num, Height);
			if (DrawingCanvas.MousePoint.X > 0.0)
			{
				PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
				pathSegmentCollection.Add(new LineSegment(new Point(double_0, 0.0), isStroked: false));
				pathSegmentCollection.Add(new LineSegment(point, isStroked: false));
				pathSegmentCollection.Add(new LineSegment(point2, isStroked: true));
				PathFigure item = new PathFigure(new Point(double_0, Height), pathSegmentCollection, closed: true);
				List<PathFigure> list = new List<PathFigure>();
				list.Add(item);
				geometry = new PathGeometry(list);
			}
			if (DrawingCanvas.MousePoint.X < 0.0)
			{
				if (!bool_0 && double_0 == 0.0)
				{
					double_0 = Width;
				}
				Point point3 = new Point(double_0, 0.0);
				Point point4 = new Point(double_0, Height);
				PathSegmentCollection pathSegmentCollection2 = new PathSegmentCollection();
				pathSegmentCollection2.Add(new LineSegment(new Point(num, 0.0), isStroked: false));
				pathSegmentCollection2.Add(new LineSegment(point3, isStroked: false));
				pathSegmentCollection2.Add(new LineSegment(point4, isStroked: true));
				PathFigure item2 = new PathFigure(new Point(num, Height), pathSegmentCollection2, closed: true);
				List<PathFigure> list2 = new List<PathFigure>();
				list2.Add(item2);
				pathGeometry = new PathGeometry(list2);
			}
		}
		else
		{
			double num = ((ScaleMode == enumScaleMode.smCentimetres) ? DipHelper.CmToDip(MouseTrackLine) : DipHelper.InchToDip(MouseTrackLine));
			num += uIElement.PointToScreen(new Point(0.0, 0.0)).Y - PointToScreen(new Point(0.0, 0.0)).Y;
			Point point = new Point(0.0, num);
			Point point2 = new Point(Width, num);
			if (DrawingCanvas.MousePoint.Y > 0.0)
			{
				PathSegmentCollection pathSegmentCollection3 = new PathSegmentCollection();
				pathSegmentCollection3.Add(new LineSegment(point, isStroked: false));
				pathSegmentCollection3.Add(new LineSegment(point2, isStroked: true));
				pathSegmentCollection3.Add(new LineSegment(new Point(Width, double_0), isStroked: false));
				PathFigure item3 = new PathFigure(new Point(0.0, double_0), pathSegmentCollection3, closed: true);
				List<PathFigure> list3 = new List<PathFigure>();
				list3.Add(item3);
				geometry = new PathGeometry(list3);
			}
			if (DrawingCanvas.MousePoint.Y < 0.0)
			{
				double y = double_0;
				new Point(0.0, y);
				new Point(Width, y);
				PathSegmentCollection pathSegmentCollection4 = new PathSegmentCollection();
				pathSegmentCollection4.Add(new LineSegment(point, isStroked: false));
				pathSegmentCollection4.Add(new LineSegment(point2, isStroked: true));
				pathSegmentCollection4.Add(new LineSegment(new Point(Width, double_0), isStroked: false));
				PathFigure item4 = new PathFigure(new Point(0.0, double_0), pathSegmentCollection4, closed: true);
				List<PathFigure> list4 = new List<PathFigure>();
				list4.Add(item4);
				pathGeometry = new PathGeometry(list4);
			}
		}
		if (pathGeometry_0 != null)
		{
			CombinedGeometry geometry2 = new CombinedGeometry(GeometryCombineMode.Intersect, pathGeometry_0, geometry);
			SolidColorBrush brush = new SolidColorBrush(TrackLineColor);
			SolidColorBrush solidColorBrush = new SolidColorBrush(TrackLineColor);
			solidColorBrush.Opacity = 0.1;
			drawingContext_0.DrawGeometry(solidColorBrush, new Pen(brush, 1.0), geometry2);
			if (pathGeometry != null)
			{
				SolidColorBrush solidColorBrush2 = new SolidColorBrush(CanvasTheme.Ink(Colors.Blue, BackColor));
				solidColorBrush2.Opacity = 0.1;
				CombinedGeometry geometry3 = new CombinedGeometry(GeometryCombineMode.Intersect, pathGeometry_0, pathGeometry);
				drawingContext_0.DrawGeometry(solidColorBrush2, new Pen(Brushes.Blue, 1.0), geometry3);
			}
		}
	}

	public void DrawRuler_Back_17Nov2016(DrawingContext drawingContext_0)
	{
		bool_0 = false;
		double_0 = ((Orientation == enumOrientation.orHorizontal) ? 0.0 : Height);
		UIElement uIElement = (UIElement)Parent;
		if (PresentationSource.FromVisual(uIElement) == null || PresentationSource.FromVisual(ZoomCanvas) == null || Width < 1.0 || !(Height >= 1.0))
		{
			return;
		}
		int num = 0;
		try
		{
			method_0();
			int num2 = 0;
			int num3 = (int)ActualWidth;
			Point point4;
			if (Orientation == enumOrientation.orHorizontal)
			{
				Point point = PointToScreen(new Point(0.0, 0.0));
				Point point2 = ZoomCanvas.PointFromScreen(point);
				uIElement.PointFromScreen(point2);
				double num4 = Math.Floor(point2.X);
				_ = ZoomCanvas.PointToScreen(new Point(num4 + 1.0, 0.0)).X;
				_ = ZoomCanvas.PointToScreen(new Point(num4, 0.0)).X;
				num2 = ((!(num4 < 0.0)) ? (num4 - num4 % 10.0).ConvertToInt32Safe() : (num4 + (10.0 - num4 % 10.0)).ConvertToInt32Safe());
				int num5 = Math.Ceiling(ZoomCanvas.PointFromScreen(new Point(ActualWidth + point.X, 0.0)).X).ConvertToInt32Safe();
				num3 = num5 + (10 - num5 % 10);
				Point point3 = point2;
				point4 = uIElement.PointFromScreen(ZoomCanvas.PointToScreen(point3));
				double offsetY = uIElement.PointToScreen(point3).X - PointToScreen(point3).X;
				point4.Offset(0.0, offsetY);
			}
			else
			{
				point4 = uIElement.PointFromScreen(ZoomCanvas.PointToScreen(new Point(0.0, 0.0)));
				double offsetY2 = uIElement.PointToScreen(new Point(0.0, 0.0)).Y - PointToScreen(new Point(0.0, 0.0)).Y;
				point4.Offset(0.0, offsetY2);
			}
			Pen pen = new Pen(new SolidColorBrush(ForeColor), 1.0);
			if (Orientation == enumOrientation.orHorizontal)
			{
				PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
				pathSegmentCollection.Add(new LineSegment(new Point(Width, 0.0), isStroked: true));
				pathSegmentCollection.Add(new LineSegment(new Point(Width, Height), isStroked: true));
				pathSegmentCollection.Add(new LineSegment(new Point(0.0, Height), isStroked: true));
				PathFigure item = new PathFigure(new Point(Height, 0.0), pathSegmentCollection, closed: true);
				pathGeometry_0 = new PathGeometry(new List<PathFigure> { item });
				StartValue = 0.0 - point4.X;
			}
			else
			{
				PathSegmentCollection pathSegmentCollection2 = new PathSegmentCollection();
				pathSegmentCollection2.Add(new LineSegment(new Point(Width, 0.0), isStroked: true));
				pathSegmentCollection2.Add(new LineSegment(new Point(Width, Height - Width), isStroked: true));
				pathSegmentCollection2.Add(new LineSegment(new Point(0.0, Height), isStroked: true));
				PathFigure item2 = new PathFigure(new Point(0.0, 0.0), pathSegmentCollection2, closed: true);
				pathGeometry_0 = new PathGeometry(new List<PathFigure> { item2 });
				StartValue = point4.Y - Height;
			}
			drawingContext_0.DrawGeometry(new SolidColorBrush(BackColor), pen, pathGeometry_0);
			int num6;
			if (StartValue >= 0.0)
			{
				num6 = Convert.ToInt32(StartValue * (double)int_0 / (double)MajorInterval);
				num = Convert.ToInt32(Math.Ceiling(Math.Abs(StartValue)));
			}
			else
			{
				double num7 = Math.Ceiling(Math.Abs(StartValue)) - Math.Abs(StartValue);
				num6 = Convert.ToInt32(num7 * (double)int_0 / (double)MajorInterval);
				num = Convert.ToInt32(Math.Ceiling(Math.Abs(StartValue)));
			}
			int num8 = int_0;
			int num9 = method_6();
			int num10 = (int)((Orientation == enumOrientation.orHorizontal) ? Width : Height);
			num10 = ((Orientation != enumOrientation.orVertical) ? ((int)ActualWidth) : ((int)ActualHeight));
			if (Orientation == enumOrientation.orHorizontal)
			{
				double num11 = (double)MajorInterval / 10.0;
				int num12 = MajorInterval / 2;
				for (double num13 = num2 - MajorInterval; num13 <= (double)num3; num13 += num11)
				{
					double x = uIElement.PointFromScreen(ZoomCanvas.PointToScreen(new Point(num13, 0.0))).X;
					if (num13 % (double)MajorInterval == 0.0)
					{
						int int_ = num13.ConvertToInt32Safe();
						method_19(drawingContext_0, int_, x, pathGeometry_0);
					}
					else if (num13 % (double)num12 == 0.0)
					{
						method_20(drawingContext_0, x, this.int_2);
					}
					else
					{
						method_20(drawingContext_0, x, DivisionMarkFactor);
					}
				}
				return;
			}
			if (StartValue >= 0.0)
			{
				int num14 = num9 - num8;
				if (StartValue < 0.0)
				{
					num14 = (int)StartValue - num8;
				}
				for (int num15 = num10; num15 >= num14; num15 -= num8)
				{
					int num16 = num15 - (int)StartValue;
					num8 = (num10 - num16) % int_0;
					if (num8 == 0 && RulerAlignment != enumRulerAlignment.raMiddle)
					{
						if (Orientation == enumOrientation.orHorizontal)
						{
							Line(drawingContext_0, num15, 0, num15, (int)Height);
						}
						else
						{
							int int_2 = (num10 - num16) / int_0 * MajorInterval;
							method_12(drawingContext_0, int_2, num15, pathGeometry_0);
						}
					}
					num8 = int_0 - Math.Abs(num8);
					method_8(drawingContext_0, pathGeometry_0, num15, num8);
				}
				return;
			}
			num10 -= num;
			int num17 = 0;
			int num18 = num10;
			while ((double)num18 >= StartValue - (double)num8)
			{
				int num19 = num18;
				num8 = (num10 - num19) % int_0;
				if (num8 == 0 && RulerAlignment != enumRulerAlignment.raMiddle)
				{
					int int_3 = num17 * MajorInterval;
					method_12(drawingContext_0, int_3, num18, pathGeometry_0);
					num17++;
				}
				num8 = int_0 - Math.Abs(num8);
				method_8(drawingContext_0, pathGeometry_0, num18, num8);
				num18 -= num8;
			}
			if (!(StartValue < 0.0))
			{
				return;
			}
			num17 = -1;
			num10 = (int)Height;
			num9 = num10 + num8 - num;
			for (int i = num9; i <= num10; i += num8)
			{
				int num20 = i + num6;
				num8 = (num20 - num9) % int_0;
				if (num8 == 0 && RulerAlignment != enumRulerAlignment.raMiddle)
				{
					int int_4 = num17 * MajorInterval;
					method_12(drawingContext_0, int_4, i, pathGeometry_0);
					num17--;
				}
				num8 = int_0 - Math.Abs(num8);
				method_8(drawingContext_0, pathGeometry_0, i, num8);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public void DrawRuler_Back15June2017(DrawingContext drawingContext_0)
	{
		rect_0 = Rect.Empty;
		bool_0 = false;
		double_0 = ((Orientation == enumOrientation.orHorizontal) ? 0.0 : Height);
		UIElement uIElement = (UIElement)Parent;
		if (uIElement == null || PresentationSource.FromVisual(uIElement) == null || PresentationSource.FromVisual(ZoomCanvas) == null || Width < 1.0 || !(Height >= 1.0))
		{
			return;
		}
		try
		{
			method_0();
			_ = ActualWidth;
			int num = 0;
			int num2 = 0;
			double num3 = (double)MajorInterval / 10.0;
			Point point = PointToScreen(new Point(0.0, 0.0));
			Point point2 = ZoomCanvas.PointFromScreen(point);
			Point point4;
			if (Orientation == enumOrientation.orHorizontal)
			{
				double num4 = Math.Floor(point2.X);
				_ = ZoomCanvas.PointToScreen(new Point(num4 + 1.0, 0.0)).X;
				_ = ZoomCanvas.PointToScreen(new Point(num4, 0.0)).X;
				if (num4 < 0.0)
				{
					(num4 + (num3 - num4 % num3)).ConvertToInt32Safe();
				}
				else
				{
					(num4 - num4 % num3).ConvertToInt32Safe();
				}
				int num5 = Math.Ceiling(ZoomCanvas.PointFromScreen(new Point(ActualWidth + point.X, 0.0)).X).ConvertToInt32Safe();
				Math.Ceiling((double)num5 + (num3 - (double)num5 % num3)).ConvertToInt32Safe();
				Point point3 = point2;
				point4 = uIElement.PointFromScreen(ZoomCanvas.PointToScreen(point3));
				double offsetY = uIElement.PointToScreen(point3).X - PointToScreen(point3).X;
				point4.Offset(0.0, offsetY);
			}
			else
			{
				double num6 = Math.Floor(point2.Y);
				_ = ZoomCanvas.PointToScreen(new Point(0.0, num6 + 1.0)).Y;
				_ = ZoomCanvas.PointToScreen(new Point(0.0, num6)).Y;
				num = ((!(num6 < 0.0)) ? (num6 - num6 % num3).ConvertToInt32Safe() : (num6 + (num3 - num6 % num3)).ConvertToInt32Safe());
				int num7 = Math.Ceiling(ZoomCanvas.PointFromScreen(new Point(0.0, ActualHeight + point.Y)).Y).ConvertToInt32Safe();
				num2 = Math.Ceiling((double)num7 + (num3 - (double)num7 % num3)).ConvertToInt32Safe();
				Point point5 = point2;
				point4 = uIElement.PointFromScreen(ZoomCanvas.PointToScreen(point5));
				double offsetY2 = uIElement.PointToScreen(point5).Y - PointToScreen(point5).Y;
				point4.Offset(0.0, offsetY2);
			}
			Pen pen = new Pen(new SolidColorBrush(ForeColor), 1.0);
			if (Orientation == enumOrientation.orHorizontal)
			{
				PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
				pathSegmentCollection.Add(new LineSegment(new Point(Width, 0.0), isStroked: true));
				pathSegmentCollection.Add(new LineSegment(new Point(Width, Height), isStroked: true));
				pathSegmentCollection.Add(new LineSegment(new Point(0.0, Height), isStroked: true));
				PathFigure item = new PathFigure(new Point(Height, 0.0), pathSegmentCollection, closed: true);
				pathGeometry_0 = new PathGeometry(new List<PathFigure> { item });
				StartValue = 0.0 - point4.X;
			}
			else
			{
				PathSegmentCollection pathSegmentCollection2 = new PathSegmentCollection();
				pathSegmentCollection2.Add(new LineSegment(new Point(Width, 0.0), isStroked: true));
				pathSegmentCollection2.Add(new LineSegment(new Point(Width, Height - Width), isStroked: true));
				pathSegmentCollection2.Add(new LineSegment(new Point(0.0, Height), isStroked: true));
				PathFigure item2 = new PathFigure(new Point(0.0, 0.0), pathSegmentCollection2, closed: true);
				pathGeometry_0 = new PathGeometry(new List<PathFigure> { item2 });
				StartValue = point4.Y - Height;
			}
			drawingContext_0.DrawGeometry(new SolidColorBrush(BackColor), pen, pathGeometry_0);
			if (StartValue >= 0.0)
			{
				Convert.ToInt32(StartValue * (double)int_0 / (double)MajorInterval);
				Convert.ToInt32(Math.Ceiling(Math.Abs(StartValue)));
			}
			else
			{
				double num8 = Math.Ceiling(Math.Abs(StartValue)) - Math.Abs(StartValue);
				Convert.ToInt32(num8 * (double)int_0 / (double)MajorInterval);
				Convert.ToInt32(Math.Ceiling(Math.Abs(StartValue)));
			}
			method_6();
			if (Orientation != enumOrientation.orHorizontal)
			{
				_ = Height;
			}
			else
			{
				_ = Width;
			}
			if (Orientation == enumOrientation.orVertical)
			{
				_ = ActualHeight;
			}
			else
			{
				_ = ActualWidth;
			}
			if (Orientation == enumOrientation.orHorizontal)
			{
				return;
			}
			int num9 = MajorInterval / 2;
			double num10;
			for (num10 = num - MajorInterval; num10 <= (double)num2; num10 += num3)
			{
				num10 = num10.RoundToThreePrecision();
				double y = uIElement.PointFromScreen(ZoomCanvas.PointToScreen(new Point(0.0, num10))).Y;
				if (num10 % (double)MajorInterval == 0.0)
				{
					int num11 = num10.ConvertToInt32Safe();
					method_17(drawingContext_0, -num11, y, pathGeometry_0);
				}
				else if (num10 % (double)num9 == 0.0)
				{
					method_21(drawingContext_0, pathGeometry_0, y, int_2);
				}
				else
				{
					method_21(drawingContext_0, pathGeometry_0, y, DivisionMarkFactor);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public void DrawRuler(DrawingContext drawingContext_0)
	{
		rect_0 = Rect.Empty;
		bool_0 = false;
		double_0 = ((Orientation == enumOrientation.orHorizontal) ? 0.0 : Height);
		UIElement uIElement = (UIElement)Parent;
		if (uIElement == null || PresentationSource.FromVisual(uIElement) == null || DrawingCanvas is not { IsLoaded: true } wPFCanvasDirect2D || PresentationSource.FromVisual(ZoomCanvas) == null || Width < 1.0 || !(Height >= 1.0))
		{
			return;
		}
		try
		{
			method_0();
			int num = 0;
			int num2 = (int)ActualWidth;
			int num3 = 0;
			int num4 = 0;
			double num5 = (double)MajorInterval / 10.0;
			Point point_ = new Point(0.0, 0.0);
			Point point = wPFCanvasDirect2D.PointFromScreen(point_);
			Point point3;
			if (Orientation == enumOrientation.orHorizontal)
			{
				double num6 = Math.Floor(point.X);
				_ = wPFCanvasDirect2D.PointToScreen(new Point(num6 + 1.0, 0.0)).X;
				_ = wPFCanvasDirect2D.PointToScreen(new Point(num6, 0.0)).X;
				num = ((!(num6 < 0.0)) ? (num6 - num6 % num5).ConvertToInt32Safe() : (num6 + (num5 - num6 % num5)).ConvertToInt32Safe());
				int num7 = Math.Ceiling(wPFCanvasDirect2D.PointFromScreen(new Point(ActualWidth + point_.X, 0.0)).X).ConvertToInt32Safe();
				num2 = Math.Ceiling((double)num7 + (num5 - (double)num7 % num5)).ConvertToInt32Safe();
				Point point2 = point;
				point3 = uIElement.PointFromScreen(ZoomCanvas.PointToScreen(point2));
				double offsetY = uIElement.PointToScreen(point2).X - PointToScreen(point2).X;
				point3.Offset(0.0, offsetY);
			}
			else
			{
				double num8 = Math.Floor(wPFCanvasDirect2D.PointFromScreen(new Point(0.0, ActualHeight)).Y);
				_ = wPFCanvasDirect2D.PointToScreen(new Point(0.0, num8 + 1.0)).X;
				_ = wPFCanvasDirect2D.PointToScreen(new Point(0.0, num8)).X;
				num3 = ((!(num8 < 0.0)) ? (num8 - num8 % num5).ConvertToInt32Safe() : (num8 + (num5 - num8 % num5)).ConvertToInt32Safe());
				double num9 = Math.Ceiling(point.Y);
				num4 = Math.Ceiling(num9 + (num5 - num9 % num5)).ConvertToInt32Safe();
				Point point4 = point;
				point3 = uIElement.PointFromScreen(ZoomCanvas.PointToScreen(point4));
				double offsetY2 = uIElement.PointToScreen(point4).Y - PointToScreen(point4).Y;
				point3.Offset(0.0, offsetY2);
			}
			Pen pen = new Pen(new SolidColorBrush(ForeColor), 1.0);
			if (Orientation == enumOrientation.orHorizontal)
			{
				PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
				pathSegmentCollection.Add(new LineSegment(new Point(Width, 0.0), isStroked: true));
				pathSegmentCollection.Add(new LineSegment(new Point(Width, Height), isStroked: true));
				pathSegmentCollection.Add(new LineSegment(new Point(0.0, Height), isStroked: true));
				PathFigure item = new PathFigure(new Point(Height, 0.0), pathSegmentCollection, closed: true);
				pathGeometry_0 = new PathGeometry(new List<PathFigure> { item });
				StartValue = 0.0 - point3.X;
			}
			else
			{
				PathSegmentCollection pathSegmentCollection2 = new PathSegmentCollection();
				pathSegmentCollection2.Add(new LineSegment(new Point(Width, 0.0), isStroked: true));
				pathSegmentCollection2.Add(new LineSegment(new Point(Width, Height - Width), isStroked: true));
				pathSegmentCollection2.Add(new LineSegment(new Point(0.0, Height), isStroked: true));
				PathFigure item2 = new PathFigure(new Point(0.0, 0.0), pathSegmentCollection2, closed: true);
				pathGeometry_0 = new PathGeometry(new List<PathFigure> { item2 });
				StartValue = point3.Y - Height;
			}
			drawingContext_0.DrawGeometry(new SolidColorBrush(BackColor), pen, pathGeometry_0);
			if (Orientation != enumOrientation.orHorizontal)
			{
				_ = Height;
			}
			else
			{
				_ = Width;
			}
			if (Orientation == enumOrientation.orVertical)
			{
				_ = ActualHeight;
			}
			else
			{
				_ = ActualWidth;
			}
			if (Orientation == enumOrientation.orHorizontal)
			{
				int num10 = MajorInterval / 2;
				double num11;
				for (num11 = num - MajorInterval; num11 <= (double)num2; num11 += num5)
				{
					num11 = num11.RoundToThreePrecision();
					double x = wPFCanvasDirect2D.PointToScreen(new Point((int)num11, 0.0)).X;
					if (num11 % (double)MajorInterval == 0.0)
					{
						int int_ = num11.ConvertToInt32Safe();
						method_19(drawingContext_0, int_, x + ActualHeight, pathGeometry_0);
					}
					else if (num11 % (double)num10 == 0.0)
					{
						method_21(drawingContext_0, pathGeometry_0, x + ActualHeight, this.int_2);
					}
					else
					{
						method_21(drawingContext_0, pathGeometry_0, x + ActualHeight, DivisionMarkFactor);
					}
				}
				return;
			}
			int num12 = MajorInterval / 2;
			double num13;
			for (num13 = num3 - MajorInterval; num13 <= (double)num4; num13 += num5)
			{
				num13 = num13.RoundToThreePrecision();
				double y = wPFCanvasDirect2D.PointToScreen(new Point(0.0, (int)num13)).Y;
				if (num13 % (double)MajorInterval == 0.0)
				{
					int int_2 = num13.ConvertToInt32Safe();
					method_17(drawingContext_0, int_2, y, pathGeometry_0);
				}
				else if (num13 % (double)num12 == 0.0)
				{
					method_21(drawingContext_0, pathGeometry_0, y, this.int_2);
				}
				else
				{
					method_21(drawingContext_0, pathGeometry_0, y, DivisionMarkFactor);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_8(DrawingContext drawingContext_0, Geometry geometry_0, int int_3, int int_4)
	{
		int num = 0;
		for (int i = 0; i < NumberOfDivisions; i++)
		{
			int num2 = Convert.ToInt32(Math.Round((double)(int_0 - num) / (double)(NumberOfDivisions - i), 0));
			num += num2;
			if (num < int_0 - int_4)
			{
				continue;
			}
			num2 = num + int_3 - (int_0 - int_4);
			if ((Orientation != enumOrientation.orHorizontal) ? geometry_0.FillContains(new Point(Width, num2)) : geometry_0.FillContains(new Point(num2, 0.0)))
			{
				bool flag2;
				bool flag = (flag2 = ((NumberOfDivisions & 1) == 0) & (i + 1 == NumberOfDivisions / 2));
				bool flag4;
				bool flag3 = (flag4 = i + 1 == NumberOfDivisions) & (RulerAlignment == enumRulerAlignment.raMiddle);
				bool flag5 = !flag2 & !flag3;
				if (flag)
				{
					method_9(drawingContext_0, num2, int_2);
				}
				else if (flag5 && !flag4)
				{
					method_9(drawingContext_0, num2, DivisionMarkFactor);
				}
			}
		}
	}

	public BitmapSource CreateBitmap(int int_3, int int_4, double double_1, Action<DrawingContext> action_0)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext obj = drawingVisual.RenderOpen())
		{
			action_0(obj);
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(int_3, int_4, double_1, double_1, PixelFormats.Default);
		renderTargetBitmap.Render(drawingVisual);
		return renderTargetBitmap;
	}

	private void method_9(DrawingContext drawingContext_0, int int_3, int int_4)
	{
		int num = 0;
		int num2 = 0;
		if (Orientation == enumOrientation.orHorizontal)
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = 0;
				num2 = (int)(Height / (double)int_4);
				break;
			case enumRulerAlignment.raMiddle:
				num = (int)((Height - Height / (double)int_4) / 2.0 - 1.0);
				num2 = (int)((double)num + Height / (double)int_4);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = (int)(Height - Height / (double)int_4);
				num2 = (int)Height;
				break;
			}
			Line(drawingContext_0, int_3, num, int_3, num2);
		}
		else
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = 0;
				num2 = (int)(Width / (double)int_4);
				break;
			case enumRulerAlignment.raMiddle:
				num = (int)((Width - Width / (double)int_4) / 2.0 - 1.0);
				num2 = (int)((double)num + Width / (double)int_4);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = (int)(Width - Width / (double)int_4);
				num2 = (int)Width;
				break;
			}
			Line(drawingContext_0, num, int_3, num2, int_3);
		}
	}

	private void method_10(DrawingContext drawingContext_0, int int_3, int int_4, int int_5)
	{
		FormattedText formattedText = new FormattedText(int_3.ToString(), CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily.ToString()), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
		Point origin = new Point(50.0, (double)int_4 - formattedText.Height / 2.0);
		drawingContext_0.DrawText(formattedText, origin);
	}

	private void method_11(int int_3, int int_4, out int int_5, out int int_6, out int int_7, out int int_8)
	{
		int num = 0;
		int num2 = 0;
		if (Orientation == enumOrientation.orHorizontal)
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = 0;
				num2 = (int)(Height / (double)int_4);
				break;
			case enumRulerAlignment.raMiddle:
				num = (int)((Height - Height / (double)int_4) / 2.0 - 1.0);
				num2 = (int)((double)num + Height / (double)int_4);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = (int)(Height - Height / (double)int_4);
				num2 = (int)Height;
				break;
			}
			int_5 = int_3;
			int_6 = num;
			int_7 = int_3;
			int_8 = num2;
		}
		else
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = 0;
				num2 = (int)(Width / (double)int_4);
				break;
			case enumRulerAlignment.raMiddle:
				num = (int)((Width - Width / (double)int_4) / 2.0 - 1.0);
				num2 = (int)((double)num + Width / (double)int_4);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = (int)(Width - Width / (double)int_4);
				num2 = (int)Width;
				break;
			}
			int_5 = num;
			int_6 = int_3;
			int_7 = num2;
			int_8 = int_3;
		}
	}

	private void method_12(DrawingContext drawingContext_0, int int_3, int int_4, PathGeometry pathGeometry_1)
	{
		if (int_3 == 0)
		{
			double_0 = int_4;
		}
		FormattedText formattedText = new FormattedText(int_3.ToString(), CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily.ToString()), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
		double num = 2.0;
		double y = (double)int_4 - formattedText.Height / 2.0;
		double num2 = 0.0;
		double num3 = Width;
		Size size = new Size(formattedText.Width, formattedText.Height);
		int num4 = 2;
		switch (RulerAlignment)
		{
		case enumRulerAlignment.raTopOrLeft:
			num = (int)(Width - size.Width - (double)num4);
			num2 = 0.0;
			num3 = num - (double)num4;
			break;
		case enumRulerAlignment.raMiddle:
			num = (int)(Width / 2.0 - size.Width / 2.0);
			num2 = num + size.Width + (double)num4;
			num3 = size.Width - (double)num4;
			break;
		case enumRulerAlignment.raBottomOrRight:
			num2 = Width;
			num3 = size.Width + (double)(num4 * 3);
			num = num4;
			break;
		}
		Point origin = new Point(num, y);
		if (pathGeometry_1.FillContains(formattedText.BuildGeometry(origin)))
		{
			drawingContext_0.DrawText(formattedText, origin);
		}
		if (pathGeometry_1.FillContains(new Point(num2, int_4)) && pathGeometry_1.FillContains(new Point(num3, int_4)))
		{
			Line(drawingContext_0, (int)num2, int_4, (int)num3, int_4, Colors.Gray);
		}
	}

	private void method_13(DrawingContext drawingContext_0, int int_3, int int_4, PathGeometry pathGeometry_1)
	{
		if (int_3 == 0)
		{
			double_0 = int_4;
		}
		if (int_3 > 0)
		{
			bool_0 = true;
		}
		FormattedText formattedText = new FormattedText(int_3.ToString(), CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily.ToString()), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
		Size size = new Size(formattedText.Width, formattedText.Height);
		double x = (double)int_4 - size.Width / 2.0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = Height;
		switch (RulerAlignment)
		{
		case enumRulerAlignment.raTopOrLeft:
			num = Height - size.Height;
			num2 = 0.0;
			num3 = num;
			break;
		case enumRulerAlignment.raMiddle:
			num2 = size.Height;
			num3 = Height - 2.0;
			break;
		case enumRulerAlignment.raBottomOrRight:
			num2 = size.Height;
			num3 = Height;
			num = 0.0;
			break;
		}
		Point origin = new Point(x, num);
		if (pathGeometry_1.FillContains(formattedText.BuildGeometry(origin)))
		{
			drawingContext_0.DrawText(formattedText, origin);
		}
		if (pathGeometry_1.FillContains(new Point(int_4, num2)) && pathGeometry_1.FillContains(new Point(int_4, num3)))
		{
			Line(drawingContext_0, int_4, (int)num2, int_4, (int)num3, Colors.Gray);
		}
	}

	private void method_14(DrawingContext drawingContext_0, int int_3, int int_4, int int_5)
	{
		try
		{
			FormattedText formattedText = new FormattedText(int_3.ToString(), CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily.ToString()), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
			Size size = (IsVerticalNumbers ? new Size(formattedText.Height, formattedText.Width) : new Size(formattedText.Width, formattedText.Height));
			int num = 0;
			int num2 = 0;
			Point origin;
			if (Orientation == enumOrientation.orHorizontal)
			{
				switch (RulerAlignment)
				{
				case enumRulerAlignment.raTopOrLeft:
					num = int_4 + int_5 - (int)size.Width - 2;
					num2 = (int)(Height - 2.0 - (double)(int)size.Height);
					break;
				case enumRulerAlignment.raMiddle:
					num = int_4 + int_5 - (int)size.Width / 2;
					num2 = (int)((Height - (double)(int)size.Height) / 2.0 - 2.0);
					break;
				case enumRulerAlignment.raBottomOrRight:
					num = int_4 + int_5 - (int)size.Width - 2;
					num2 = 2;
					break;
				}
				origin = new Point(num, num2);
			}
			else
			{
				switch (RulerAlignment)
				{
				case enumRulerAlignment.raTopOrLeft:
					num = (int)(Width - 2.0 - (double)(int)size.Width);
					num2 = int_4 - int_5 + (int)size.Height + 2;
					break;
				case enumRulerAlignment.raMiddle:
					num = (int)((Width - (double)(int)size.Width) / 2.0 - 1.0);
					num2 = int_4 - int_5 + (int)size.Height / 2;
					break;
				case enumRulerAlignment.raBottomOrRight:
					num = 2;
					num2 = int_4 - int_5;
					break;
				}
				origin = new Point(num, num2);
			}
			if (IsVerticalNumbers)
			{
				Point point = new Point(origin.X + size.Width, origin.Y + size.Height / 4.0);
				RotateTransform rotateTransform = new RotateTransform(90.0);
				rotateTransform.CenterX = point.X;
				rotateTransform.CenterY = point.Y;
				RotateTransform transform = rotateTransform;
				drawingContext_0.PushTransform(transform);
				drawingContext_0.DrawText(formattedText, origin);
				drawingContext_0.Pop();
			}
			else
			{
				drawingContext_0.DrawText(formattedText, origin);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_15(DrawingContext drawingContext_0, int int_3, int int_4, int int_5, bool bool_1)
	{
		FormattedText formattedText = new FormattedText(int_3.ToString(), CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily.ToString()), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
		Size size = (IsVerticalNumbers ? new Size(formattedText.Height, formattedText.Width) : new Size(formattedText.Width, formattedText.Height));
		float num = 0f;
		float num2 = 0f;
		Point origin;
		if (Orientation == enumOrientation.orHorizontal)
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = int_4 + int_5 - (int)size.Width - 2;
				num2 = 2f;
				break;
			case enumRulerAlignment.raMiddle:
				num = int_4 + int_5 - (int)size.Width / 2;
				num2 = (float)((Height - (double)(int)size.Height) / 2.0 - 2.0);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = int_4 + int_5 - (int)size.Width - 2;
				num2 = (float)(Height - 2.0 - (double)(int)size.Height);
				break;
			}
			origin = new Point(num, num2);
		}
		else
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = (float)(Width - 2.0 - size.Width);
				num2 = (float)((double)(int_4 - int_5) + size.Height + 2.0);
				break;
			case enumRulerAlignment.raMiddle:
				num = (float)((Width - (double)(int)size.Width) / 2.0 - 1.0);
				num2 = (float)((double)(int_4 - int_5) + size.Height / 2.0);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = 2f;
				num2 = ((!bool_1) ? ((float)((double)(int_4 - int_5) + size.Height + 2.0)) : ((float)((double)int_4 - size.Height - 2.0)));
				break;
			}
			origin = new Point(num, num2);
		}
		if (IsVerticalNumbers)
		{
			Point point = new Point(origin.X + size.Width, origin.Y + size.Height / 4.0);
			RotateTransform rotateTransform = new RotateTransform(90.0);
			rotateTransform.CenterX = point.X;
			rotateTransform.CenterY = point.Y;
			RotateTransform transform = rotateTransform;
			drawingContext_0.PushTransform(transform);
			drawingContext_0.DrawText(formattedText, origin);
			drawingContext_0.Pop();
		}
		else
		{
			drawingContext_0.DrawText(formattedText, origin);
		}
	}

	private int Offset()
	{
		return 0;
	}

	private void Line(DrawingContext drawingContext_0, int int_3, int int_4, int int_5, int int_6)
	{
		Pen pen = new Pen(new SolidColorBrush(ForeColor), 0.6);
		Point point = new Point(int_3, int_4);
		Point point2 = new Point(int_5, int_6);
		drawingContext_0.DrawLine(pen, point, point2);
	}

	private void Line(DrawingContext drawingContext_0, int int_3, int int_4, int int_5, int int_6, Color color_0)
	{
		Pen pen = new Pen(new SolidColorBrush(color_0), 0.6);
		Point point = new Point(int_3, int_4);
		Point point2 = new Point(int_5, int_6);
		drawingContext_0.DrawLine(pen, point, point2);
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

	private FormattedText method_16(int int_3)
	{
		return new FormattedText(int_3.ToString(), CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily, FontStyles.Normal, FontWeights.Thin, FontStretches.Normal), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
	}

	private void method_17(DrawingContext drawingContext_0, int int_3, double double_1, PathGeometry pathGeometry_1)
	{
		if (int_3 == 0)
		{
			double_0 = double_1;
		}
		FormattedText formattedText = method_16(int_3);
		double num = 2.0;
		double y = double_1 - formattedText.Height / 2.0;
		double num2 = 0.0;
		double num3 = Width;
		Size size = new Size(formattedText.Width, formattedText.Height);
		int num4 = 2;
		switch (RulerAlignment)
		{
		case enumRulerAlignment.raTopOrLeft:
			num = Width - size.Width - (double)num4;
			num2 = 0.0;
			num3 = num - (double)num4;
			break;
		case enumRulerAlignment.raMiddle:
			num = Width / 2.0 - size.Width / 2.0;
			num2 = num + size.Width + (double)num4;
			num3 = size.Width - (double)num4;
			break;
		case enumRulerAlignment.raBottomOrRight:
			num2 = Width;
			num3 = size.Width + (double)(num4 * 3);
			num = num4;
			break;
		}
		Point origin = new Point(num, y);
		if (pathGeometry_1.FillContains(formattedText.BuildGeometry(origin)))
		{
			drawingContext_0.DrawText(formattedText, origin);
		}
		else
		{
			num2 = formattedText.Height;
			num3 = Width;
		}
		if (pathGeometry_1.FillContains(new Point(num2, double_1)) && pathGeometry_1.FillContains(new Point(num3, double_1)))
		{
			Line(drawingContext_0, num2, double_1, num3, double_1, Colors.Gray);
		}
	}

	private bool method_18(Rect rect_1)
	{
		if (rect_0.IsEmpty)
		{
			return false;
		}
		return rect_0.IntersectsWith(rect_1);
	}

	private void method_19(DrawingContext drawingContext_0, int int_3, double double_1, PathGeometry pathGeometry_1)
	{
		if (int_3 == 0)
		{
			double_0 = double_1;
		}
		if (int_3 > 0)
		{
			bool_0 = true;
		}
		FormattedText formattedText = method_16(int_3);
		Size size = new Size(formattedText.Width, formattedText.Height);
		double x = double_1 - size.Width / 2.0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = Height;
		switch (RulerAlignment)
		{
		case enumRulerAlignment.raTopOrLeft:
			num = Height - size.Height;
			num2 = 0.0;
			num3 = num;
			break;
		case enumRulerAlignment.raMiddle:
			num2 = size.Height;
			num3 = Height - 2.0;
			break;
		case enumRulerAlignment.raBottomOrRight:
			num2 = size.Height;
			num3 = Height;
			num = 0.0;
			break;
		}
		Point origin = new Point(x, num);
		Geometry geometry = formattedText.BuildGeometry(origin);
		if (!method_18(geometry.Bounds) && pathGeometry_1.FillContains(geometry))
		{
			drawingContext_0.DrawText(formattedText, origin);
			rect_0 = geometry.Bounds;
			rect_0.Inflate(4.0, 4.0);
		}
		if (pathGeometry_1.FillContains(new Point(double_1, num2)) && pathGeometry_1.FillContains(new Point(double_1, num3)))
		{
			Line(drawingContext_0, double_1, num2, double_1, num3, Colors.Gray);
		}
	}

	private void Line(DrawingContext drawingContext_0, double double_1, double double_2, double double_3, double double_4, Color color_0)
	{
		Pen pen = new Pen(new SolidColorBrush(color_0), 0.6);
		Point point = new Point(double_1, double_2);
		Point point2 = new Point(double_3, double_4);
		drawingContext_0.DrawLine(pen, point, point2);
	}

	private void Line(DrawingContext drawingContext_0, double double_1, double double_2, double double_3, double double_4)
	{
		Line(drawingContext_0, double_1, double_2, double_3, double_4, ForeColor);
	}

	private void method_20(DrawingContext drawingContext_0, double double_1, int int_3)
	{
		double num = 0.0;
		double num2 = 0.0;
		if (Orientation == enumOrientation.orHorizontal)
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = 0.0;
				num2 = Height / (double)int_3;
				break;
			case enumRulerAlignment.raMiddle:
				num = (Height - Height / (double)int_3) / 2.0 - 1.0;
				num2 = num + Height / (double)int_3;
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = Height - Height / (double)int_3;
				num2 = Height;
				break;
			}
			Line(drawingContext_0, double_1, num, double_1, num2);
		}
		else
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = 0.0;
				num2 = Width / (double)int_3;
				break;
			case enumRulerAlignment.raMiddle:
				num = (Width - Width / (double)int_3) / 2.0 - 1.0;
				num2 = num + Width / (double)int_3;
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = Width - Width / (double)int_3;
				num2 = Width;
				break;
			}
			Line(drawingContext_0, num, double_1, num2, double_1);
		}
	}

	private void method_21(DrawingContext drawingContext_0, Geometry geometry_0, double double_1, int int_3)
	{
		if ((Orientation != enumOrientation.orHorizontal) ? geometry_0.FillContains(new Point(Width, double_1)) : geometry_0.FillContains(new Point(double_1, 0.0)))
		{
			method_20(drawingContext_0, double_1, int_3);
		}
	}

	private static void OnPaletteChanged(DependencyObject source, DependencyPropertyChangedEventArgs args)
	{
		var ruler = (RulerControl)source;
		ruler.ForceRulerReDraw();
		ruler.pen_0 = null;
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		try
		{
			NewDrawControlDx(drawingContext);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		ForceRulerReDraw();
		InvalidateVisual();
	}

	public void UpdateRuler()
	{
		InvalidateVisual();
	}
}
