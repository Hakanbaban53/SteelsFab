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
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;

public class FixSizedRulerControl : FrameworkElement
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

	public delegate void HooverValueEvent(object sender, HooverValueEventArgs e);

	private bool bool_0 = LicenseManager.UsageMode == LicenseUsageMode.Designtime;

	private int int_0;

	private bool bool_1;

	private bool bool_2;

	private int int_1 = 1;

	private int int_2 = -1;

	private BitmapImage bitmapImage_0;

	private BitmapSource bitmapSource_0;

	private int int_3 = 3;

	private float float_0 = 96f;

	private ScaleModeChangedEvent scaleModeChangedEvent_0;

	private HooverValueEvent hooverValueEvent_0;

	public static DependencyProperty ScaleModeProperty;

	public static DependencyProperty IsMouseTrackingOnProperty;

	public static DependencyProperty MiddleMarkFactorProperty;

	public static DependencyProperty DivisionMarkFactorProperty;

	public static DependencyProperty NumberOfDivisionsProperty;

	public static DependencyProperty MajorIntervalProperty;

	public static DependencyProperty StartValueProperty;

	public static DependencyProperty ActualSizeProperty;

	public static DependencyProperty IsVerticalNumbersProperty;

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

	public static DependencyProperty FixedVRulerTransformerConverterProperty;

	private object object_0 = new object();

	private Transform transform_0;

	[CompilerGenerated]
	private int int_4;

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

	[Description("How many divisions should be shown between each major interval")]
	[Category("Ruler")]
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

	[Category("Ruler")]
	[Description("The height or width of this control multiplied by the reciprocal of this number will be used to compute the height of the non-middle division marks.")]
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

	[Description("The height or width of this control multiplied by the reciprocal of this number will be used to compute the height of the middle division mark.")]
	[Category("Ruler")]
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

	[Description("TRUE if a line is displayed to track the current position of the mouse and events are generated as the mouse moves.")]
	[Category("Ruler")]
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

	[Category("Ruler")]
	[Description("")]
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

	[Description("A factor between 0.1 and 10 by which the displayed scale will be zoomed.")]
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

	public FixedVRulerTransformConverter FixedVRulerTransformer
	{
		get
		{
			return (FixedVRulerTransformConverter)GetValue(FixedVRulerTransformerConverterProperty);
		}
		set
		{
			SetValue(FixedVRulerTransformerConverterProperty, value);
		}
	}

	public int MaxDrawVal
	{
		[CompilerGenerated]
		get
		{
			return int_4;
		}
		[CompilerGenerated]
		set
		{
			int_4 = value;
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

	public event HooverValueEvent HooverValue
	{
		add
		{
			HooverValueEvent hooverValueEvent = hooverValueEvent_0;
			HooverValueEvent hooverValueEvent2;
			do
			{
				hooverValueEvent2 = hooverValueEvent;
				HooverValueEvent value2 = (HooverValueEvent)Delegate.Combine(hooverValueEvent2, value);
				hooverValueEvent = Interlocked.CompareExchange(ref hooverValueEvent_0, value2, hooverValueEvent2);
			}
			while ((object)hooverValueEvent != hooverValueEvent2);
		}
		remove
		{
			HooverValueEvent hooverValueEvent = hooverValueEvent_0;
			HooverValueEvent hooverValueEvent2;
			do
			{
				hooverValueEvent2 = hooverValueEvent;
				HooverValueEvent value2 = (HooverValueEvent)Delegate.Remove(hooverValueEvent2, value);
				hooverValueEvent = Interlocked.CompareExchange(ref hooverValueEvent_0, value2, hooverValueEvent2);
			}
			while ((object)hooverValueEvent != hooverValueEvent2);
		}
	}

	private void method_0()
	{
		if (ZoomFactor < 0.1)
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

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is FixSizedRulerControl fixSizedRulerControl)
		{
			fixSizedRulerControl.method_1(dependencyPropertyChangedEventArgs_0);
		}
	}

	private static void smethod_1(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		FixSizedRulerControl fixSizedRulerControl = (FixSizedRulerControl)dependencyObject_0;
		fixSizedRulerControl.int_0 = fixSizedRulerControl.method_3(fixSizedRulerControl.ScaleMode) * (int)dependencyPropertyChangedEventArgs_0.NewValue / fixSizedRulerControl.method_2(fixSizedRulerControl.ScaleMode);
	}

	private static void smethod_2(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		FixSizedRulerControl fixSizedRulerControl = (FixSizedRulerControl)dependencyObject_0;
		enumScaleMode enumScaleMode_ = (enumScaleMode)dependencyPropertyChangedEventArgs_0.OldValue;
		if (fixSizedRulerControl.MajorInterval == fixSizedRulerControl.method_2(enumScaleMode_))
		{
			fixSizedRulerControl.int_0 = fixSizedRulerControl.method_3((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue);
			fixSizedRulerControl.MajorInterval = fixSizedRulerControl.method_2((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue);
		}
		if (fixSizedRulerControl.scaleModeChangedEvent_0 != null)
		{
			fixSizedRulerControl.scaleModeChangedEvent_0(dependencyObject_0, new ScaleModeChangedEventArgs((enumScaleMode)dependencyPropertyChangedEventArgs_0.NewValue));
		}
	}

	private void method_1(DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (!((double)dependencyPropertyChangedEventArgs_0.NewValue < 0.01))
		{
			method_0();
		}
	}

	private static bool smethod_3(object object_1)
	{
		return (double)object_1 >= 0.01;
	}

	private static bool smethod_4(object object_1)
	{
		return (int)object_1 > 0;
	}

	private static bool smethod_5(object object_1)
	{
		return (int)object_1 > 0;
	}

	private static bool smethod_6(object object_1)
	{
		return (int)object_1 > 0;
	}

	private static bool smethod_7(object object_1)
	{
		return (int)object_1 > 0;
	}

	static FixSizedRulerControl()
	{
		ScaleModeProperty = DependencyProperty.Register("ScaleMode", typeof(enumScaleMode), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(enumScaleMode.smPixels, FrameworkPropertyMetadataOptions.AffectsRender, smethod_2));
		IsMouseTrackingOnProperty = DependencyProperty.Register("IsMouseTrackingOn", typeof(bool), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
		MiddleMarkFactorProperty = DependencyProperty.Register("MiddleMarkFactor", typeof(int), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(3, FrameworkPropertyMetadataOptions.AffectsRender), smethod_7);
		DivisionMarkFactorProperty = DependencyProperty.Register("DivisionMarkFactor", typeof(int), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(5, FrameworkPropertyMetadataOptions.AffectsRender), smethod_6);
		NumberOfDivisionsProperty = DependencyProperty.Register("NumberOfDivisions", typeof(int), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(10, FrameworkPropertyMetadataOptions.AffectsRender), smethod_5);
		MajorIntervalProperty = DependencyProperty.Register("MajorInterval", typeof(int), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(100, FrameworkPropertyMetadataOptions.AffectsRender, smethod_1), smethod_4);
		StartValueProperty = DependencyProperty.Register("StartValue", typeof(double), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(-151.0, FrameworkPropertyMetadataOptions.AffectsRender));
		ActualSizeProperty = DependencyProperty.Register("ActualSize", typeof(bool), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
		IsVerticalNumbersProperty = DependencyProperty.Register("IsVerticalNumbers", typeof(bool), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
		RulerAlignmentProperty = DependencyProperty.Register("RulerAlignment", typeof(enumRulerAlignment), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(enumRulerAlignment.raBottomOrRight, FrameworkPropertyMetadataOptions.AffectsRender));
		ZoomCanvasProperty = DependencyProperty.Register("ZoomCanvas", typeof(UIElement), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(enumOrientation), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(enumOrientation.orHorizontal, FrameworkPropertyMetadataOptions.AffectsRender));
		BackColorProperty = DependencyProperty.Register("BackColor", typeof(Color), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(Colors.White, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));
		ForeColorProperty = DependencyProperty.Register("ForeColor", typeof(Color), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));
		TrackLineColorProperty = DependencyProperty.Register("TrackLineColor", typeof(Color), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(Colors.Red, FrameworkPropertyMetadataOptions.AffectsRender, OnPaletteChanged));
		FontFamilyProperty = DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(SystemFonts.CaptionFontFamily, FrameworkPropertyMetadataOptions.AffectsRender));
		FontSizeProperty = DependencyProperty.Register("FontSize", typeof(double), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(12.0, FrameworkPropertyMetadataOptions.AffectsRender));
		MouseTrackLineProperty = DependencyProperty.Register("MouseTrackLine", typeof(double), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(-1000.0, FrameworkPropertyMetadataOptions.AffectsRender));
		ZoomFactorProperty = DependencyProperty.Register("ZoomFactor", typeof(double), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender, smethod_0), smethod_3);
		FixedVRulerTransformerConverterProperty = DependencyProperty.Register("FixedVRulerTransformer", typeof(FixedVRulerTransformConverter), typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(new FixedVRulerTransformConverter()));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FixSizedRulerControl), new FrameworkPropertyMetadata(typeof(FixSizedRulerControl)));
	}

	public FixSizedRulerControl()
	{
		float_0 = 96f;
		int_0 = 100;
		IsVisibleChanged += FixSizedRulerControl_IsVisibleChanged;
	}

	private void FixSizedRulerControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
		{
			ForceRulerReDraw();
			InvalidateVisual();
		}
	}

	public double PixelToScaleValue(int int_5)
	{
		return method_4(int_5);
	}

	public int ScaleValueToPixel(double double_0)
	{
		return method_5(double_0);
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
		if (enumScaleMode_0 == enumScaleMode.smPixels)
		{
			return Convert.ToInt32((double)num * ZoomFactor);
		}
		return Convert.ToInt32((double)num * ZoomFactor * (ActualSize ? ((double)float_0 / 480.0) : 0.2));
	}

	private double method_4(int int_5)
	{
		if (int_5 < 0)
		{
			return 0.0;
		}
		double num = ((double)int_5 - (double)method_6()) / (double)int_0 * (double)MajorInterval;
		return num + StartValue;
	}

	[Description("May not return zero even when a -ve scale number is given as the returned value needs to allow for the border thickness")]
	private int method_5(double double_0)
	{
		double num = double_0 - StartValue;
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

	public void RenderTrackLine(DrawingContext drawingContext_0)
	{
	}

	public void ForceRulerReDraw()
	{
		bitmapSource_0 = null;
	}

	public void NewDrawControl(DrawingContext drawingContext_0)
	{
		double num = ((Orientation == enumOrientation.orHorizontal) ? ZoomFactor : 1.0);
		double num2 = ((Orientation == enumOrientation.orVertical) ? ZoomFactor : 1.0);
		if (bitmapSource_0 == null)
		{
			bitmapSource_0 = CreateBitmap((int)(Width * num), (int)(Height * num2), 96.0, DrawRuler);
		}
		drawingContext_0.DrawImage(bitmapSource_0, new Rect(0.0, 0.0, Width * num, Height * num2));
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
			FormattedText formattedText = method_10("(0,0)");
			formattedText.SetFontWeight(FontWeights.Medium);
			Point origin = new Point(Width - formattedText.Width - 4.0, num4 + 2.0);
			drawingContext_0.DrawText(formattedText, origin);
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
				SolidColorBrush brush = new SolidColorBrush(TrackLineColor);
				drawingContext_0.DrawLine(new Pen(brush, 1.0), new Point(num6, 0.0), new Point(num6, num4));
				SolidColorBrush solidColorBrush = new SolidColorBrush(TrackLineColor);
				solidColorBrush.Opacity = 0.1;
				drawingContext_0.DrawRectangle(solidColorBrush, new Pen(brush, 0.0), new Rect(new Size(num6, Height)));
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
			SolidColorBrush brush2 = new SolidColorBrush(TrackLineColor);
			drawingContext_0.DrawLine(new Pen(brush2, 1.0), new Point(0.0, num6), new Point(Width, num6));
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(TrackLineColor);
			solidColorBrush2.Opacity = 0.1;
			drawingContext_0.DrawRectangle(solidColorBrush2, new Pen(brush2, 0.0), new Rect(new Point(0.0, num6), new Point(Width, num4)));
		}
	}

	private double method_7(Transform transform_1, double double_0)
	{
		Point inPoint = new Point(0.0, double_0);
		transform_1.TryTransform(inPoint, out var result);
		return result.Y;
	}

	private Point method_8(Transform transform_1, Point point_0)
	{
		transform_1.TryTransform(point_0, out var result);
		return result;
	}

	public void DrawRuler(DrawingContext drawingContext_0)
	{
		VisualTreeHelper.GetParent(this);
		if (Width < 1.0 || !(Height >= 1.0))
		{
			return;
		}
		int num = 0;
		try
		{
			method_0();
			Point point;
			if (Orientation == enumOrientation.orHorizontal)
			{
				point = PointFromScreen(ZoomCanvas.PointToScreen(new Point(0.0, 0.0)));
				double offsetY = PointToScreen(new Point(0.0, 0.0)).X - PointToScreen(new Point(0.0, 0.0)).X;
				point.Offset(0.0, offsetY);
			}
			else
			{
				point = PointFromScreen(ZoomCanvas.PointToScreen(new Point(0.0, 0.0)));
				double offsetY2 = PointToScreen(new Point(0.0, 0.0)).Y - PointToScreen(new Point(0.0, 0.0)).Y;
				point.Offset(0.0, offsetY2);
			}
			double num2 = Width * ((Orientation == enumOrientation.orHorizontal) ? ZoomFactor : 1.0);
			double num3 = Height * ((Orientation == enumOrientation.orVertical) ? ZoomFactor : 1.0);
			Pen pen = new Pen(new SolidColorBrush(ForeColor), 1.0);
			drawingContext_0.DrawRectangle(new SolidColorBrush(BackColor), pen, new Rect(0.0, 0.0, num2, num3));
			drawingContext_0.DrawRectangle(null, pen, new Rect(0.0, 0.0, num2, num3));
			if (Orientation == enumOrientation.orHorizontal)
			{
				StartValue = 0.0 - point.X;
			}
			else
			{
				StartValue = point.Y - Height;
			}
			int num4;
			if (StartValue >= 0.0)
			{
				num4 = Convert.ToInt32(StartValue * (double)int_0 / (double)MajorInterval);
				num = Convert.ToInt32(Math.Ceiling(Math.Abs(StartValue)));
			}
			else
			{
				double num5 = Math.Ceiling(Math.Abs(StartValue)) - Math.Abs(StartValue);
				num4 = Convert.ToInt32(num5 * (double)int_0 / (double)MajorInterval);
				num = Convert.ToInt32(Math.Ceiling(Math.Abs(StartValue)));
			}
			int num6 = int_0;
			int num7 = method_6();
			int num8 = (int)((Orientation == enumOrientation.orHorizontal) ? num2 : num3);
			num8 = ((Orientation != enumOrientation.orVertical) ? ((int)num2) : ((int)num3));
			if (Orientation == enumOrientation.orHorizontal)
			{
				int num9 = num7;
				if (StartValue < 0.0)
				{
					num9 = (int)StartValue - num6;
				}
				for (int i = num9; i <= num8 + num6; i += num6)
				{
					int num10 = int_0;
					int num11 = i + (int)StartValue;
					num6 = (num11 - num7) % int_0;
					if (num6 == 0)
					{
						if (RulerAlignment != enumRulerAlignment.raMiddle)
						{
							int int_ = (num11 - num7) / int_0 * MajorInterval;
							method_12(drawingContext_0, int_, i);
						}
						num10 = int_0;
					}
					else
					{
						num10 = int_0 - num6;
					}
					num6 = num10;
					int num12 = 0;
					for (int j = 0; j < NumberOfDivisions; j++)
					{
						int num13 = Convert.ToInt32(Math.Round((double)Math.Abs(int_0 - num12) / (double)(NumberOfDivisions - j), 0));
						num12 += num13;
						if (num12 >= int_0 - num10)
						{
							num13 = num12 + i - Math.Abs(int_0 - num10);
							bool flag2;
							bool flag = (flag2 = ((NumberOfDivisions & 1) == 0) & (j + 1 == NumberOfDivisions / 2));
							bool flag4;
							bool flag3 = (flag4 = j + 1 == NumberOfDivisions) & (RulerAlignment == enumRulerAlignment.raMiddle);
							bool flag5 = !flag2 & !flag3;
							if (flag)
							{
								method_9(drawingContext_0, num13, this.int_3);
							}
							else if (!flag4 && flag5)
							{
								method_9(drawingContext_0, num13, DivisionMarkFactor);
							}
						}
					}
				}
				return;
			}
			if (StartValue >= 0.0)
			{
				int num14 = num7 - num6;
				if (StartValue < 0.0)
				{
					num14 = (int)StartValue - num6;
				}
				for (int num15 = num8; num15 >= num14; num15 -= num6)
				{
					int num16 = int_0;
					int num17 = num15 - (int)StartValue;
					num6 = (num8 - num17) % int_0;
					if (num6 == 0)
					{
						if (RulerAlignment != enumRulerAlignment.raMiddle)
						{
							int int_2 = (num8 - num17) / int_0 * MajorInterval;
							method_11(drawingContext_0, int_2, num15);
						}
						num16 = int_0;
					}
					else
					{
						num16 = int_0 - Math.Abs(num6);
					}
					num6 = num16;
					int num18 = 0;
					for (int k = 0; k < NumberOfDivisions; k++)
					{
						int num19 = Convert.ToInt32(Math.Round((double)(int_0 - num18) / (double)(NumberOfDivisions - k), 0));
						num18 += num19;
						if (num18 >= int_0 - num16)
						{
							num19 = num18 + num15 - (int_0 - num16);
							bool flag7;
							bool flag6 = (flag7 = ((NumberOfDivisions & 1) == 0) & (k + 1 == NumberOfDivisions / 2));
							bool flag9;
							bool flag8 = (flag9 = k + 1 == NumberOfDivisions) & (RulerAlignment == enumRulerAlignment.raMiddle);
							bool flag10 = !flag7 & !flag8;
							if (flag6)
							{
								method_9(drawingContext_0, num19, this.int_3);
							}
							else if (!flag9 && flag10)
							{
								method_9(drawingContext_0, num19, DivisionMarkFactor);
							}
						}
					}
				}
				return;
			}
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			num8 -= num;
			int num20 = 0;
			int num21 = num8;
			while ((double)num21 >= StartValue - (double)num6)
			{
				int num22 = int_0;
				int num23 = num21;
				num6 = (num8 - num23) % int_0;
				if (num6 == 0)
				{
					if (RulerAlignment != enumRulerAlignment.raMiddle)
					{
						list2.Add(num21);
						int int_3 = num20 * MajorInterval;
						method_11(drawingContext_0, int_3, num21);
						num20++;
					}
					num22 = int_0;
				}
				else
				{
					num22 = int_0 - Math.Abs(num6);
				}
				num6 = num22;
				int item = (num23 - num7) / int_0 * MajorInterval;
				if (num21 >= num7)
				{
					list.Add(item);
				}
				int num24 = 0;
				for (int l = 0; l < NumberOfDivisions; l++)
				{
					int num25 = Convert.ToInt32(Math.Round((double)(int_0 - num24) / (double)(NumberOfDivisions - l), 0));
					num24 += num25;
					if (num24 >= int_0 - num22)
					{
						num25 = num24 + num21 - (int_0 - num22);
						bool flag12;
						bool flag11 = (flag12 = ((NumberOfDivisions & 1) == 0) & (l + 1 == NumberOfDivisions / 2));
						bool flag14;
						bool flag13 = (flag14 = l + 1 == NumberOfDivisions) & (RulerAlignment == enumRulerAlignment.raMiddle);
						bool flag15 = !flag12 & !flag13;
						if (flag11)
						{
							method_9(drawingContext_0, num25, this.int_3);
						}
						else if (!flag14 && flag15)
						{
							method_9(drawingContext_0, num25, DivisionMarkFactor);
						}
					}
				}
				num21 -= num6;
			}
			list2.Sort();
			if (!(StartValue < 0.0))
			{
				return;
			}
			num8 = (int)Height;
			num7 = num8 + num6 - num;
			num20 = -1;
			for (int m = num7; m <= num8; m += num6)
			{
				int num26 = int_0;
				int num27 = m + num4;
				num6 = (num27 - num7) % int_0;
				if (num6 == 0)
				{
					if (RulerAlignment != enumRulerAlignment.raMiddle)
					{
						int num28 = num20 * MajorInterval;
						method_11(drawingContext_0, -num28, m);
						num20--;
					}
					num26 = int_0;
				}
				else
				{
					num26 = int_0 - Math.Abs(num6);
				}
				num6 = num26;
				int num29 = 0;
				for (int n = 0; n < NumberOfDivisions; n++)
				{
					int num30 = Convert.ToInt32(Math.Round((double)(int_0 - num29) / (double)(NumberOfDivisions - n), 0));
					num29 += num30;
					if (num29 >= int_0 - num26)
					{
						num30 = num29 + m - (int_0 - num26);
						bool flag17;
						bool flag16 = (flag17 = ((NumberOfDivisions & 1) == 0) & (n + 1 == NumberOfDivisions / 2));
						bool flag19;
						bool flag18 = (flag19 = n + 1 == NumberOfDivisions) & (RulerAlignment == enumRulerAlignment.raMiddle);
						bool flag20 = !flag17 & !flag18;
						if (flag16)
						{
							method_9(drawingContext_0, num30, this.int_3);
						}
						else if (!flag19 && flag20)
						{
							method_9(drawingContext_0, num30, DivisionMarkFactor);
						}
					}
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public BitmapSource CreateBitmap(int int_5, int int_6, double double_0, Action<DrawingContext> action_0)
	{
		try
		{
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext obj = drawingVisual.RenderOpen())
			{
				action_0(obj);
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(int_5, int_6, double_0, double_0, PixelFormats.Default);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private void method_9(DrawingContext drawingContext_0, int int_5, int int_6)
	{
		int num = 0;
		int num2 = 0;
		if (Orientation == enumOrientation.orHorizontal)
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = 0;
				num2 = (int)(Height / (double)int_6);
				break;
			case enumRulerAlignment.raMiddle:
				num = (int)((Height - Height / (double)int_6) / 2.0 - 1.0);
				num2 = (int)((double)num + Height / (double)int_6);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = (int)(Height - Height / (double)int_6);
				num2 = (int)Height;
				break;
			}
			Line(drawingContext_0, int_5, num, int_5, num2);
		}
		else
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = 0;
				num2 = (int)(Width / (double)int_6);
				break;
			case enumRulerAlignment.raMiddle:
				num = (int)((Width - Width / (double)int_6) / 2.0 - 1.0);
				num2 = (int)((double)num + Width / (double)int_6);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = (int)(Width - Width / (double)int_6);
				num2 = (int)Width;
				break;
			}
			Line(drawingContext_0, num, int_5, num2, int_5);
		}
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

	private void method_11(DrawingContext drawingContext_0, int int_5, int int_6)
	{
		FormattedText formattedText = method_10(int_5.ToString());
		double num = 2.0;
		double num2 = (double)int_6 - formattedText.Height / 2.0;
		double num3 = 0.0;
		double num4 = Width;
		Size size = new Size(formattedText.Width, formattedText.Height);
		int num5 = 2;
		switch (RulerAlignment)
		{
		case enumRulerAlignment.raTopOrLeft:
			num = (int)(Width - size.Width - (double)num5);
			num3 = 0.0;
			num4 = num - (double)num5;
			break;
		case enumRulerAlignment.raMiddle:
			num = (int)(Width / 2.0 - size.Width / 2.0);
			num3 = num + size.Width + (double)num5;
			num4 = size.Width - (double)num5;
			break;
		case enumRulerAlignment.raBottomOrRight:
			num3 = Width;
			num4 = size.Width + (double)(num5 * 3);
			num = num5;
			break;
		}
		if ((double)int_5 == Height)
		{
			Point origin = new Point(num, num2 + formattedText.Height / 2.0);
			drawingContext_0.DrawText(formattedText, origin);
		}
		else if (int_5 != 0)
		{
			Point origin2 = new Point(num, num2);
			drawingContext_0.DrawText(formattedText, origin2);
		}
		Line(drawingContext_0, (int)num3, int_6, (int)num4, int_6, Colors.Gray);
	}

	private void method_12(DrawingContext drawingContext_0, int int_5, int int_6)
	{
		FormattedText formattedText = method_10(int_5.ToString());
		Size size = new Size(formattedText.Width, formattedText.Height);
		double num = (double)int_6 - size.Width / 2.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = Height;
		switch (RulerAlignment)
		{
		case enumRulerAlignment.raTopOrLeft:
			num2 = Height - size.Height;
			num3 = 0.0;
			num4 = num2;
			break;
		case enumRulerAlignment.raMiddle:
			num3 = size.Height;
			num4 = Height - 2.0;
			break;
		case enumRulerAlignment.raBottomOrRight:
			num3 = size.Height;
			num4 = Height;
			num2 = 0.0;
			break;
		}
		if ((double)int_5 == Width)
		{
			Point origin = new Point(num - formattedText.Width / 2.0, num2);
			drawingContext_0.DrawText(formattedText, origin);
		}
		else if (int_5 != 0)
		{
			Point origin2 = new Point(num, num2);
			drawingContext_0.DrawText(formattedText, origin2);
		}
		Line(drawingContext_0, int_6, (int)num3, int_6, (int)num4, Colors.Gray);
	}

	private void method_13(DrawingContext drawingContext_0, int int_5, int int_6, int int_7)
	{
		FormattedText formattedText = new FormattedText(int_5.ToString(), CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily.ToString()), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
		Size size = (IsVerticalNumbers ? new Size(formattedText.Height, formattedText.Width) : new Size(formattedText.Width, formattedText.Height));
		int num = 0;
		int num2 = 0;
		Point origin;
		if (Orientation == enumOrientation.orHorizontal)
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = int_6 + int_7 - (int)size.Width - 2;
				num2 = (int)(Height - 2.0 - (double)(int)size.Height);
				break;
			case enumRulerAlignment.raMiddle:
				num = int_6 + int_7 - (int)size.Width / 2;
				num2 = (int)((Height - (double)(int)size.Height) / 2.0 - 2.0);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = int_6 + int_7 - (int)size.Width - 2;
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
				num2 = int_6 - int_7 + (int)size.Height + 2;
				break;
			case enumRulerAlignment.raMiddle:
				num = (int)((Width - (double)(int)size.Width) / 2.0 - 1.0);
				num2 = int_6 - int_7 + (int)size.Height / 2;
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = 2;
				num2 = int_6 - int_7 - (int)size.Height - 2;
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

	private void method_14(DrawingContext drawingContext_0, int int_5, int int_6, int int_7, bool bool_3)
	{
		FormattedText formattedText = new FormattedText(int_5.ToString(), CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface(FontFamily.ToString()), FontSize, new SolidColorBrush(ForeColor), VisualTreeHelper.GetDpi(this).PixelsPerDip);
		Size size = (IsVerticalNumbers ? new Size(formattedText.Height, formattedText.Width) : new Size(formattedText.Width, formattedText.Height));
		float num = 0f;
		float num2 = 0f;
		Point origin;
		if (Orientation == enumOrientation.orHorizontal)
		{
			switch (RulerAlignment)
			{
			case enumRulerAlignment.raTopOrLeft:
				num = int_6 + int_7 - (int)size.Width - 2;
				num2 = 2f;
				break;
			case enumRulerAlignment.raMiddle:
				num = int_6 + int_7 - (int)size.Width / 2;
				num2 = (float)((Height - (double)(int)size.Height) / 2.0 - 2.0);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = int_6 + int_7 - (int)size.Width - 2;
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
				num2 = (float)((double)(int_6 - int_7) + size.Height + 2.0);
				break;
			case enumRulerAlignment.raMiddle:
				num = (float)((Width - (double)(int)size.Width) / 2.0 - 1.0);
				num2 = (float)((double)(int_6 - int_7) + size.Height / 2.0);
				break;
			case enumRulerAlignment.raBottomOrRight:
				num = 2f;
				num2 = ((!bool_3) ? ((float)((double)(int_6 - int_7) + size.Height + 2.0)) : ((float)((double)int_6 - size.Height - 2.0)));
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

	private void Line(DrawingContext drawingContext_0, int int_5, int int_6, int int_7, int int_8)
	{
		Pen pen = new Pen(new SolidColorBrush(ForeColor), 0.6);
		Point point = new Point(int_5, int_6);
		Point point2 = new Point(int_7, int_8);
		drawingContext_0.DrawLine(pen, point, point2);
	}

	private void Line(DrawingContext drawingContext_0, int int_5, int int_6, int int_7, int int_8, Color color_0)
	{
		Pen pen = new Pen(new SolidColorBrush(color_0), 0.6);
		Point point = new Point(int_5, int_6);
		Point point2 = new Point(int_7, int_8);
		drawingContext_0.DrawLine(pen, point, point2);
	}

	private static void OnPaletteChanged(DependencyObject source, DependencyPropertyChangedEventArgs args)
	{
		var ruler = (FixSizedRulerControl)source;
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
			double num = method_7(transform_0, Width);
			translateTransform.X = 0.0 - num;
		}
		if (transform_0 == null)
		{
			return;
		}
		lock (object_0)
		{
			drawingContext.PushTransform(transform_0);
			NewDrawControl(drawingContext);
			drawingContext.Pop();
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		ForceRulerReDraw();
		InvalidateVisual();
	}
}
