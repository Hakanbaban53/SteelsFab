using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.BusyIndicator.Implementation;

[StyleTypedProperty(Property = "OverlayStyle", StyleTargetType = typeof(Rectangle))]
[StyleTypedProperty(Property = "ProgressBarStyle", StyleTargetType = typeof(ProgressBar))]
public class BusyIndicator : ContentControl
{
	private readonly DispatcherTimer dispatcherTimer_0 = new DispatcherTimer();

	private DispatcherTimer dispatcherTimer_1 = new DispatcherTimer();

	private Stopwatch stopwatch_0;

	private Grid grid_0;

	private ContentPresenter contentPresenter_0;

	private TranslateTransform translateTransform_0;

	private Point point_0;

	private Vector vector_0;

	private static readonly DependencyPropertyKey IsProgressVisiblePropertyKey = DependencyProperty.RegisterReadOnly(
		nameof(IsProgressVisible), typeof(bool), typeof(BusyIndicator), new PropertyMetadata(false));

	public static readonly DependencyProperty IsProgressVisibleProperty = IsProgressVisiblePropertyKey.DependencyProperty;

	public static readonly DependencyProperty IsBusyProperty;

	public static readonly DependencyProperty BusyContentProperty;

	public static readonly DependencyProperty BusyContentTemplateProperty;

	public static readonly DependencyProperty DisplayAfterProperty;

	public static readonly DependencyProperty OverlayStyleProperty;

	public static readonly DependencyProperty ProgressBarStyleProperty;

	public static readonly DependencyProperty MessageTitleProperty;

	public static readonly DependencyProperty MessageContentProperty;

	public static readonly DependencyProperty ProgressValueProperty;

	public static readonly DependencyProperty ElapsedTimeProperty;

	public static readonly DependencyProperty ElapsedTimeHeaderProperty;

	public static readonly DependencyProperty ButtonsContentTemplateProperty;

	public static readonly DependencyProperty ElapsedTimeVisibilityProperty;

	public static readonly DependencyProperty IsIndeterminateProperty;

	public static readonly DependencyProperty CanMoveBusyContentProperty;


	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	public bool IsProgressVisible => (bool)GetValue(IsProgressVisibleProperty);

	public bool IsBusy
	{
		get
		{
			return (bool)GetValue(IsBusyProperty);
		}
		set
		{
			SetValue(IsBusyProperty, value);
		}
	}

	public object BusyContent
	{
		get
		{
			return GetValue(BusyContentProperty);
		}
		set
		{
			SetValue(BusyContentProperty, value);
		}
	}

	public DataTemplate BusyContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(BusyContentTemplateProperty);
		}
		set
		{
			SetValue(BusyContentTemplateProperty, value);
		}
	}

	public TimeSpan DisplayAfter
	{
		get
		{
			return (TimeSpan)GetValue(DisplayAfterProperty);
		}
		set
		{
			SetValue(DisplayAfterProperty, value);
		}
	}

	public Style OverlayStyle
	{
		get
		{
			return (Style)GetValue(OverlayStyleProperty);
		}
		set
		{
			SetValue(OverlayStyleProperty, value);
		}
	}

	public Style ProgressBarStyle
	{
		get
		{
			return (Style)GetValue(ProgressBarStyleProperty);
		}
		set
		{
			SetValue(ProgressBarStyleProperty, value);
		}
	}

	public string MessageTitle
	{
		get
		{
			return (string)GetValue(MessageTitleProperty);
		}
		set
		{
			SetValue(MessageTitleProperty, value);
		}
	}

	public string MessageContent
	{
		get
		{
			return (string)GetValue(MessageContentProperty);
		}
		set
		{
			SetValue(MessageContentProperty, value);
		}
	}

	public double ProgressValue
	{
		get
		{
			return (double)GetValue(ProgressValueProperty);
		}
		set
		{
			SetValue(ProgressValueProperty, value);
		}
	}

	public double ProgressPercentage
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public string ProgressMessageContent
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public string ProgressMessageTitle
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public string ElapsedTime
	{
		get
		{
			return (string)GetValue(ElapsedTimeProperty);
		}
		set
		{
			SetValue(ElapsedTimeProperty, value);
		}
	}

	public string ElapsedTimeHeader
	{
		get
		{
			return (string)GetValue(ElapsedTimeHeaderProperty);
		}
		set
		{
			SetValue(ElapsedTimeHeaderProperty, value);
		}
	}

	public DataTemplate ButtonsContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ButtonsContentTemplateProperty);
		}
		set
		{
			SetValue(ButtonsContentTemplateProperty, value);
		}
	}

	public Visibility ElapsedTimeVisibility
	{
		get
		{
			return (Visibility)GetValue(ElapsedTimeVisibilityProperty);
		}
		set
		{
			SetValue(ElapsedTimeVisibilityProperty, value);
		}
	}

	public bool IsIndeterminate
	{
		get
		{
			return (bool)GetValue(IsIndeterminateProperty);
		}
		set
		{
			SetValue(IsIndeterminateProperty, value);
		}
	}

	public bool CanMoveBusyContent
	{
		get
		{
			return (bool)GetValue(CanMoveBusyContentProperty);
		}
		set
		{
			SetValue(CanMoveBusyContentProperty, value);
		}
	}

	static BusyIndicator()
	{
		IsBusyProperty = DependencyProperty.Register("IsBusy", typeof(bool), typeof(BusyIndicator), new PropertyMetadata(false, smethod_0));
		BusyContentProperty = DependencyProperty.Register("BusyContent", typeof(object), typeof(BusyIndicator), new PropertyMetadata(null));
		BusyContentTemplateProperty = DependencyProperty.Register("BusyContentTemplate", typeof(DataTemplate), typeof(BusyIndicator), new PropertyMetadata(null));
		DisplayAfterProperty = DependencyProperty.Register("DisplayAfter", typeof(TimeSpan), typeof(BusyIndicator), new PropertyMetadata(TimeSpan.FromSeconds(0.1)));
		OverlayStyleProperty = DependencyProperty.Register("OverlayStyle", typeof(Style), typeof(BusyIndicator), new PropertyMetadata(null));
		ProgressBarStyleProperty = DependencyProperty.Register("ProgressBarStyle", typeof(Style), typeof(BusyIndicator), new PropertyMetadata(null));
		MessageTitleProperty = DependencyProperty.Register("MessageTitle", typeof(string), typeof(BusyIndicator), new PropertyMetadata(string.Empty));
		MessageContentProperty = DependencyProperty.Register("MessageContent", typeof(string), typeof(BusyIndicator), new PropertyMetadata(string.Empty));
		ProgressValueProperty = DependencyProperty.Register("ProgressValue", typeof(double), typeof(BusyIndicator), new PropertyMetadata(0.0));
		ElapsedTimeProperty = DependencyProperty.Register("ElapsedTime", typeof(string), typeof(BusyIndicator), new PropertyMetadata(string.Empty));
		ElapsedTimeHeaderProperty = DependencyProperty.Register("ElapsedTimeHeader", typeof(string), typeof(BusyIndicator), new PropertyMetadata("Elapsed Time"));
		ButtonsContentTemplateProperty = DependencyProperty.Register("ButtonsContentTemplate", typeof(DataTemplate), typeof(BusyIndicator), new PropertyMetadata(null));
		ElapsedTimeVisibilityProperty = DependencyProperty.Register("ElapsedTimeVisibility", typeof(Visibility), typeof(BusyIndicator), new UIPropertyMetadata(Visibility.Visible));
		IsIndeterminateProperty = DependencyProperty.Register("IsIndeterminate", typeof(bool), typeof(BusyIndicator), new UIPropertyMetadata(false));
		CanMoveBusyContentProperty = DependencyProperty.Register("CanMoveBusyContent", typeof(bool), typeof(BusyIndicator), new UIPropertyMetadata(true));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BusyIndicator), new FrameworkPropertyMetadata(typeof(BusyIndicator)));
	}

	public BusyIndicator()
	{
		dispatcherTimer_0.Tick += dispatcherTimer_0_Tick;
		dispatcherTimer_1.Tick += dispatcherTimer_1_Tick;
		dispatcherTimer_1.Interval = TimeSpan.FromSeconds(1.0);
	}

	private void dispatcherTimer_1_Tick(object sender, EventArgs e)
	{
		UpdateProgressDisplay();
	}

	private void UpdateProgressDisplay()
	{
		ElapsedTime = string.Format("{0} :{1} ", ElapsedTimeHeader, stopwatch_0.Elapsed.ToString("hh\\:mm\\:ss"));
		if (ProgressValue != ProgressPercentage)
		{
			ProgressValue = ProgressPercentage;
		}
		if (ProgressMessageContent != MessageContent)
		{
			MessageContent = ProgressMessageContent;
		}
		if (ProgressMessageTitle != MessageTitle)
		{
			MessageTitle = ProgressMessageTitle;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		grid_0 = (Grid)GetTemplateChild("PART_DialogGrid");
		contentPresenter_0 = (ContentPresenter)GetTemplateChild("busycontent");
		translateTransform_0 = (TranslateTransform)GetTemplateChild("TT_PART_DialogGrid");
		if (grid_0 != null && CanMoveBusyContent)
		{
			grid_0.MouseDown += (object sender, MouseButtonEventArgs e) =>
			{
				point_0 = e.GetPosition(contentPresenter_0);
				vector_0 = new Vector(translateTransform_0.X, translateTransform_0.Y);
				grid_0.CaptureMouse();
			};
			grid_0.MouseMove += (object sender, MouseEventArgs e) =>
			{
				if (grid_0.IsMouseCaptured)
				{
					Vector vector = Point.Subtract(e.GetPosition(contentPresenter_0), point_0);
					translateTransform_0.X = vector_0.X + vector.X;
					translateTransform_0.Y = vector_0.Y + vector.Y;
				}
			};
			grid_0.MouseUp += (object sender, MouseButtonEventArgs e) =>
			{
				grid_0.ReleaseMouseCapture();
			};
		}
		ChangeVisualState(useTransitions: false);
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		((BusyIndicator)dependencyObject_0).OnIsBusyChanged(dependencyPropertyChangedEventArgs_0);
	}

	protected virtual void OnIsBusyChanged(DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (IsBusy)
		{
			if (DisplayAfter.Equals(TimeSpan.Zero))
			{
				SetValue(IsProgressVisiblePropertyKey, true);
			}
			else
			{
				dispatcherTimer_0.Interval = DisplayAfter;
				dispatcherTimer_0.Start();
			}
			stopwatch_0 = Stopwatch.StartNew();
			dispatcherTimer_1.Start();
		}
		else
		{
			dispatcherTimer_0.Stop();
			SetValue(IsProgressVisiblePropertyKey, false);
			dispatcherTimer_1.Stop();
			stopwatch_0?.Stop();
			ElapsedTime = string.Empty;
			ProgressPercentage = 0.0;
			ProgressValue = 0.0;
			ProgressMessageContent = string.Empty;
			MessageContent = string.Empty;
			ProgressMessageTitle = string.Empty;
			MessageTitle = string.Empty;
		}
		ChangeVisualState(useTransitions: true);
	}

	private void dispatcherTimer_0_Tick(object sender, EventArgs e)
	{
		dispatcherTimer_0.Stop();
		UpdateProgressDisplay();
		SetValue(IsProgressVisiblePropertyKey, true);
		ChangeVisualState(useTransitions: true);
	}

	protected virtual void ChangeVisualState(bool useTransitions)
	{
		VisualStateManager.GoToState(this, IsBusy ? "Busy" : "Idle", useTransitions);
		VisualStateManager.GoToState(this, IsProgressVisible ? "Visible" : "Hidden", useTransitions);
	}

	public void Dispose()
	{
		if (dispatcherTimer_1 != null)
		{
			dispatcherTimer_1.Tick -= dispatcherTimer_1_Tick;
			dispatcherTimer_1 = null;
		}
	}

	[CompilerGenerated]
	private void method_0(object sender, MouseButtonEventArgs e)
	{
		point_0 = e.GetPosition(contentPresenter_0);
		vector_0 = new Vector(translateTransform_0.X, translateTransform_0.Y);
		grid_0.CaptureMouse();
	}

	[CompilerGenerated]
	private void method_1(object sender, MouseEventArgs e)
	{
		if (grid_0.IsMouseCaptured)
		{
			Vector vector = Point.Subtract(e.GetPosition(contentPresenter_0), point_0);
			translateTransform_0.X = vector_0.X + vector.X;
			translateTransform_0.Y = vector_0.Y + vector.Y;
		}
	}

	[CompilerGenerated]
	private void method_2(object sender, MouseButtonEventArgs e)
	{
		grid_0.ReleaseMouseCapture();
	}
}
