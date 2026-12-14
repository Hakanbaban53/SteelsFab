using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.DialogWindow;

public class DialogWindow : ContentControl
{
	private const int int_0 = 3;

	private const int int_1 = 3;

	private Grid grid_0;

	private TranslateTransform translateTransform_0 = new TranslateTransform();

	private bool bool_0;

	private bool bool_1;

	private Point point_0;

	private Point point_1;

	private Thumb thumb_0;

	private FrameworkElement frameworkElement_0;

	private Rectangle rectangle_0 = new Rectangle();

	private Canvas canvas_0 = new Canvas();

	private bool bool_2;

	public static readonly DependencyProperty CaptionProperty;

	public static readonly DependencyProperty CaptionForegroundProperty;

	public static readonly DependencyProperty CloseButtonStyleProperty;

	public static readonly DependencyProperty CloseButtonVisibilityProperty;

	private bool? nullable_0;

	public static readonly DependencyProperty DesignerWindowStateProperty;

	public static readonly DependencyProperty FocusedElementProperty;

	public static readonly DependencyProperty IsModalProperty;

	public static readonly DependencyProperty LeftProperty;

	public static readonly DependencyProperty OverlayBrushProperty;

	public static readonly DependencyProperty OverlayOpacityProperty;

	public static readonly DependencyProperty TopProperty;

	public static readonly DependencyProperty WindowBackgroundProperty;

	public static readonly DependencyProperty WindowBorderBrushProperty;

	public static readonly DependencyProperty WindowOpacityProperty;

	public static readonly DependencyProperty WindowStartupLocationProperty;

	public static readonly DependencyProperty WindowStateProperty;

	public static readonly DependencyProperty IsAllowsTransparencyProperty;

	private EventHandler eventHandler_0;

	private EventHandler<CancelEventArgs> eventHandler_1;

	[CompilerGenerated]
	private Window window_0;

	[CompilerGenerated]
	private Grid grid_1;

	[CompilerGenerated]
	private Thumb thumb_1;

	[CompilerGenerated]
	private Button button_0;

	[CompilerGenerated]
	private Button button_1;

	[CompilerGenerated]
	private Button button_2;

	protected Window Container
	{
		[CompilerGenerated]
		get
		{
			return window_0;
		}
		[CompilerGenerated]
		private set
		{
			window_0 = value;
		}
	}

	internal Grid WindowRoot
	{
		[CompilerGenerated]
		get
		{
			return grid_1;
		}
		[CompilerGenerated]
		private set
		{
			grid_1 = value;
		}
	}

	internal Thumb DragWidget
	{
		[CompilerGenerated]
		get
		{
			return thumb_1;
		}
		[CompilerGenerated]
		private set
		{
			thumb_1 = value;
		}
	}

	internal Button MinimizeButton
	{
		[CompilerGenerated]
		get
		{
			return button_0;
		}
		[CompilerGenerated]
		private set
		{
			button_0 = value;
		}
	}

	internal Button MaximizeButton
	{
		[CompilerGenerated]
		get
		{
			return button_1;
		}
		[CompilerGenerated]
		private set
		{
			button_1 = value;
		}
	}

	internal Button CloseButton
	{
		[CompilerGenerated]
		get
		{
			return button_2;
		}
		[CompilerGenerated]
		private set
		{
			button_2 = value;
		}
	}

	public object Caption
	{
		get
		{
			return GetValue(CaptionProperty);
		}
		set
		{
			SetValue(CaptionProperty, value);
		}
	}

	public Brush CaptionForeground
	{
		get
		{
			return (Brush)GetValue(CaptionForegroundProperty);
		}
		set
		{
			SetValue(CaptionForegroundProperty, value);
		}
	}

	public Style CloseButtonStyle
	{
		get
		{
			return (Style)GetValue(CloseButtonStyleProperty);
		}
		set
		{
			SetValue(CloseButtonStyleProperty, value);
		}
	}

	public Visibility CloseButtonVisibility
	{
		get
		{
			return (Visibility)GetValue(CloseButtonVisibilityProperty);
		}
		set
		{
			SetValue(CloseButtonVisibilityProperty, value);
		}
	}

	[TypeConverter(typeof(NullableBoolConverter))]
	public bool? DialogResult
	{
		get
		{
			return nullable_0;
		}
		set
		{
			if (nullable_0 != value)
			{
				nullable_0 = value;
				Close();
			}
		}
	}

	public WindowState DesignerWindowState
	{
		get
		{
			return (WindowState)GetValue(DesignerWindowStateProperty);
		}
		set
		{
			SetValue(DesignerWindowStateProperty, value);
		}
	}

	public FrameworkElement FocusedElement
	{
		get
		{
			return (FrameworkElement)GetValue(FocusedElementProperty);
		}
		set
		{
			SetValue(FocusedElementProperty, value);
		}
	}

	public bool IsModal
	{
		get
		{
			return (bool)GetValue(IsModalProperty);
		}
		set
		{
			SetValue(IsModalProperty, value);
		}
	}

	public double Left
	{
		get
		{
			return (double)GetValue(LeftProperty);
		}
		set
		{
			SetValue(LeftProperty, value);
		}
	}

	public Brush OverlayBrush
	{
		get
		{
			return (Brush)GetValue(OverlayBrushProperty);
		}
		set
		{
			SetValue(OverlayBrushProperty, value);
		}
	}

	public double OverlayOpacity
	{
		get
		{
			return (double)GetValue(OverlayOpacityProperty);
		}
		set
		{
			SetValue(OverlayOpacityProperty, value);
		}
	}

	public double Top
	{
		get
		{
			return (double)GetValue(TopProperty);
		}
		set
		{
			SetValue(TopProperty, value);
		}
	}

	public Brush WindowBackground
	{
		get
		{
			return (Brush)GetValue(WindowBackgroundProperty);
		}
		set
		{
			SetValue(WindowBackgroundProperty, value);
		}
	}

	public Brush WindowBorderBrush
	{
		get
		{
			return (Brush)GetValue(WindowBorderBrushProperty);
		}
		set
		{
			SetValue(WindowBorderBrushProperty, value);
		}
	}

	public double WindowOpacity
	{
		get
		{
			return (double)GetValue(WindowOpacityProperty);
		}
		set
		{
			SetValue(WindowOpacityProperty, value);
		}
	}

	public WindowStartupLocation WindowStartupLocation
	{
		get
		{
			return (WindowStartupLocation)GetValue(WindowStartupLocationProperty);
		}
		set
		{
			SetValue(WindowStartupLocationProperty, value);
		}
	}

	public WindowState WindowState
	{
		get
		{
			return (WindowState)GetValue(WindowStateProperty);
		}
		set
		{
			SetValue(WindowStateProperty, value);
		}
	}

	public bool IsAllowsTransparency
	{
		get
		{
			return (bool)GetValue(IsAllowsTransparencyProperty);
		}
		set
		{
			SetValue(IsAllowsTransparencyProperty, value);
		}
	}

	public event EventHandler Closed
	{
		add
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CancelEventArgs> Closing
	{
		add
		{
			EventHandler<CancelEventArgs> eventHandler = eventHandler_1;
			EventHandler<CancelEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CancelEventArgs> value2 = (EventHandler<CancelEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<CancelEventArgs> eventHandler = eventHandler_1;
			EventHandler<CancelEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CancelEventArgs> value2 = (EventHandler<CancelEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow dialogWindow)
		{
			dialogWindow.OnDesignerWindowStatePropertyChanged((WindowState)dependencyPropertyChangedEventArgs_0.OldValue, (WindowState)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	protected virtual void OnDesignerWindowStatePropertyChanged(WindowState windowState_0, WindowState windowState_1)
	{
		if (DesignerProperties.GetIsInDesignMode(this))
		{
			Visibility = ((windowState_1 != WindowState.Open) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private static void smethod_1(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow dialogWindow)
		{
			dialogWindow.method_0((bool)dependencyPropertyChangedEventArgs_0.OldValue, (bool)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	private void method_0(bool bool_3, bool bool_4)
	{
		if (bool_4)
		{
			KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
			method_17();
		}
		else
		{
			KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Continue);
			method_18();
		}
	}

	private static void smethod_2(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow dialogWindow)
		{
			dialogWindow.method_1((double)dependencyPropertyChangedEventArgs_0.OldValue, (double)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	private void method_1(double double_0, double double_1)
	{
		Left = method_9();
		method_20(double_1 - double_0, 0.0);
	}

	private static void smethod_3(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow dialogWindow)
		{
			dialogWindow.OnOverlayBrushChanged((Brush)dependencyPropertyChangedEventArgs_0.OldValue, (Brush)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	protected virtual void OnOverlayBrushChanged(Brush brush_0, Brush brush_1)
	{
		rectangle_0.Fill = brush_1;
	}

	private static void smethod_4(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow dialogWindow)
		{
			dialogWindow.OnOverlayOpacityChanged((double)dependencyPropertyChangedEventArgs_0.OldValue, (double)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	protected virtual void OnOverlayOpacityChanged(double double_0, double double_1)
	{
		rectangle_0.Opacity = double_1;
	}

	private static void smethod_5(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow dialogWindow)
		{
			dialogWindow.method_2((double)dependencyPropertyChangedEventArgs_0.OldValue, (double)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	private void method_2(double double_0, double double_1)
	{
		Top = method_10();
		method_20(0.0, double_1 - double_0);
	}

	private static void smethod_6(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow dialogWindow)
		{
			dialogWindow.OnWindowStartupLocationChanged((WindowStartupLocation)dependencyPropertyChangedEventArgs_0.OldValue, (WindowStartupLocation)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	protected virtual void OnWindowStartupLocationChanged(WindowStartupLocation windowStartupLocation_0, WindowStartupLocation windowStartupLocation_1)
	{
	}

	private static void smethod_7(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow dialogWindow)
		{
			dialogWindow.OnWindowStatePropertyChanged((WindowState)dependencyPropertyChangedEventArgs_0.OldValue, (WindowState)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	protected virtual void OnWindowStatePropertyChanged(WindowState windowState_0, WindowState windowState_1)
	{
		if (!DesignerProperties.GetIsInDesignMode(this))
		{
			if (!bool_2)
			{
				method_11(windowState_1);
			}
		}
		else
		{
			Visibility = ((DesignerWindowState != WindowState.Open) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private static void smethod_8(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is DialogWindow { Container: { } container })
		{
			if ((bool)dependencyPropertyChangedEventArgs_0.NewValue)
			{
				container.AllowsTransparency = true;
				container.Background = Brushes.Transparent;
			}
			else
			{
				container.AllowsTransparency = false;
				container.Background = Brushes.White;
			}
		}
	}

	static DialogWindow()
	{
		CaptionProperty = DependencyProperty.Register("Caption", typeof(object), typeof(DialogWindow), new UIPropertyMetadata(string.Empty));
		CaptionForegroundProperty = DependencyProperty.Register("CaptionForeground", typeof(Brush), typeof(DialogWindow), new UIPropertyMetadata(null));
		CloseButtonStyleProperty = DependencyProperty.Register("CloseButtonStyle", typeof(Style), typeof(DialogWindow), new PropertyMetadata(null));
		CloseButtonVisibilityProperty = DependencyProperty.Register("CloseButtonVisibility", typeof(Visibility), typeof(DialogWindow), new PropertyMetadata(Visibility.Visible));
		DesignerWindowStateProperty = DependencyProperty.Register("DesignerWindowState", typeof(WindowState), typeof(DialogWindow), new PropertyMetadata(WindowState.Closed, smethod_0));
		FocusedElementProperty = DependencyProperty.Register("FocusedElement", typeof(FrameworkElement), typeof(DialogWindow), new UIPropertyMetadata(null));
		IsModalProperty = DependencyProperty.Register("IsModal", typeof(bool), typeof(DialogWindow), new UIPropertyMetadata(false, smethod_1));
		LeftProperty = DependencyProperty.Register("Left", typeof(double), typeof(DialogWindow), new PropertyMetadata(0.0, smethod_2));
		OverlayBrushProperty = DependencyProperty.Register("OverlayBrush", typeof(Brush), typeof(DialogWindow), new PropertyMetadata(Brushes.Gray, smethod_3));
		OverlayOpacityProperty = DependencyProperty.Register("OverlayOpacity", typeof(double), typeof(DialogWindow), new PropertyMetadata(0.5, smethod_4));
		TopProperty = DependencyProperty.Register("Top", typeof(double), typeof(DialogWindow), new PropertyMetadata(0.0, smethod_5));
		WindowBackgroundProperty = DependencyProperty.Register("WindowBackground", typeof(Brush), typeof(DialogWindow), new PropertyMetadata(null));
		WindowBorderBrushProperty = DependencyProperty.Register("WindowBorderBrush", typeof(Brush), typeof(DialogWindow), new PropertyMetadata(null));
		WindowOpacityProperty = DependencyProperty.Register("WindowOpacity", typeof(double), typeof(DialogWindow), new PropertyMetadata(null));
		WindowStartupLocationProperty = DependencyProperty.Register("WindowStartupLocation", typeof(WindowStartupLocation), typeof(DialogWindow), new UIPropertyMetadata(WindowStartupLocation.Manual, smethod_6));
		WindowStateProperty = DependencyProperty.Register("WindowState", typeof(WindowState), typeof(DialogWindow), new FrameworkPropertyMetadata(WindowState.Closed, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, smethod_7));
		IsAllowsTransparencyProperty = DependencyProperty.Register("IsAllowsTransparency", typeof(bool), typeof(DialogWindow), new UIPropertyMetadata(true, smethod_8));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DialogWindow), new FrameworkPropertyMetadata(typeof(DialogWindow)));
	}

	public DialogWindow()
	{
		DesignerWindowState = WindowState.Open;
		IsVisibleChanged += DialogWindow_IsVisibleChanged;
		rectangle_0.Fill = OverlayBrush;
		rectangle_0.Opacity = OverlayOpacity;
		if (!DesignerProperties.GetIsInDesignMode(this))
		{
			Container = method_3();
		}
	}

	private Window method_3()
	{
		Window window = new Window();
		if (IsAllowsTransparency)
		{
			window.AllowsTransparency = true;
			window.Background = Brushes.Transparent;
		}
		else
		{
			window.AllowsTransparency = false;
			window.Background = Brushes.White;
		}
		window.Content = this;
		window.Owner = smethod_9();
		if (window.Owner != null)
		{
			window.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
		}
		else
		{
			window.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
		}
		window.ShowInTaskbar = true;
		window.SizeToContent = SizeToContent.WidthAndHeight;
		window.ResizeMode = ResizeMode.NoResize;
		window.WindowStyle = WindowStyle.None;
		return window;
	}

	private static Window smethod_9()
	{
		Window result = null;
		if (Application.Current != null)
		{
			foreach (Window window in Application.Current.Windows)
			{
				if (window.IsActive)
				{
					result = window;
					break;
				}
			}
		}
		return result;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		thumb_0 = (Thumb)GetTemplateChild("PART_DragWidget");
		if (thumb_0 != null)
		{
			thumb_0.DragDelta += (object sender, DragDeltaEventArgs e) =>
			{
				method_19(e);
			};
		}
		CloseButton = (Button)GetTemplateChild("PART_CloseButton");
		if (CloseButton != null)
		{
			CloseButton.Click += (object sender, RoutedEventArgs e) =>
			{
				Close();
			};
		}
		if (BrowserInteropHelper.IsBrowserHosted)
		{
			frameworkElement_0.Loaded += (object sender, RoutedEventArgs e) =>
			{
				method_14();
			};
		}
		grid_0 = GetTemplateChild("Root") as Grid;
		if (grid_0.Resources["FocusVisualStyle"] is Style style)
		{
			Setter item = new Setter(FrameworkElement.DataContextProperty, this);
			style.Setters.Add(item);
			FocusVisualStyle = style;
		}
		grid_0.Children.Add(canvas_0);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		Action method = () =>
		{
			if (FocusedElement != null)
			{
				FocusedElement.Focus();
			}
		};
		Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, method);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
		if (WindowState == WindowState.Open)
		{
			switch (e.Key)
			{
			case Key.Left:
				Left -= 3.0;
				e.Handled = true;
				break;
			case Key.Up:
				Top -= 3.0;
				e.Handled = true;
				break;
			case Key.Right:
				Left += 3.0;
				e.Handled = true;
				break;
			case Key.Down:
				Top += 3.0;
				e.Handled = true;
				break;
			}
		}
	}

	private void DialogWindow_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
		{
			Focus();
		}
	}

	private void method_4(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		Focus();
		thumb_0.CaptureMouse();
		bool_1 = true;
		point_0 = e.GetPosition(null);
		point_1 = new Point(Left, Top);
	}

	private void method_5(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		thumb_0.ReleaseMouseCapture();
		bool_1 = false;
	}

	private void method_6(MouseEventArgs mouseEventArgs_0)
	{
		if (bool_1 && Visibility == Visibility.Visible)
		{
			Point position = mouseEventArgs_0.GetPosition(null);
			Left = point_1.X + (position.X - point_0.X);
			Top = point_1.Y + (position.Y - point_0.Y);
			Point position2 = mouseEventArgs_0.GetPosition(thumb_0);
			if (!(position2.X < 0.0) && !(position2.X > thumb_0.ActualWidth) && !(position2.Y < 0.0) && position2.Y <= thumb_0.ActualHeight)
			{
				point_1 = new Point(Left, Top);
				point_0 = mouseEventArgs_0.GetPosition(Window.GetWindow(this));
			}
		}
	}

	private void method_7(object sender, EventArgs e)
	{
		if (!DesignerProperties.GetIsInDesignMode(this) && !bool_0)
		{
			method_14();
			bool_0 = true;
		}
	}

	private void method_8(object sender, SizeChangedEventArgs e)
	{
		rectangle_0.Height = e.NewSize.Height;
		rectangle_0.Width = e.NewSize.Width;
		Left = method_9();
		Top = method_10();
	}

	private double method_9()
	{
		if (Left < 0.0)
		{
			return 0.0;
		}
		if (frameworkElement_0 != null && Left + WindowRoot.ActualWidth > frameworkElement_0.ActualWidth && frameworkElement_0.ActualWidth != 0.0)
		{
			double num = frameworkElement_0.ActualWidth - WindowRoot.ActualWidth;
			if (!(num < 0.0))
			{
				return num;
			}
			return 0.0;
		}
		return Left;
	}

	private double method_10()
	{
		if (Top < 0.0)
		{
			return 0.0;
		}
		if (frameworkElement_0 != null && Top + WindowRoot.ActualHeight > frameworkElement_0.ActualHeight && frameworkElement_0.ActualHeight != 0.0)
		{
			double num = frameworkElement_0.ActualHeight - WindowRoot.ActualHeight;
			if (!(num < 0.0))
			{
				return num;
			}
			return 0.0;
		}
		return Top;
	}

	private void method_11(WindowState windowState_0)
	{
		switch (windowState_0)
		{
		case WindowState.Closed:
			method_12();
			break;
		case WindowState.Open:
			method_14();
			break;
		}
	}

	private void method_12()
	{
		CancelEventArgs e = new CancelEventArgs();
		OnClosing(e);
		if (!e.Cancel)
		{
			if (!nullable_0.HasValue)
			{
				nullable_0 = false;
			}
			OnClosed(EventArgs.Empty);
		}
		else
		{
			method_13();
		}
	}

	private void method_13()
	{
		nullable_0 = null;
		bool_2 = true;
		WindowState = WindowState.Open;
		bool_2 = false;
	}

	private void method_14()
	{
		nullable_0 = null;
		if (WindowStartupLocation == WindowStartupLocation.Center)
		{
			method_16();
		}
		method_15();
	}

	private void method_15()
	{
		int num = 0;
		if (frameworkElement_0 != null)
		{
			num = (int)frameworkElement_0.GetValue(Panel.ZIndexProperty);
		}
		SetValue(Panel.ZIndexProperty, ++num);
		if (IsModal)
		{
			Panel.SetZIndex(canvas_0, num - 2);
		}
	}

	private void method_16()
	{
		if (frameworkElement_0 != null)
		{
			Left = (frameworkElement_0.ActualWidth - WindowRoot.ActualWidth) / 2.0;
			Top = (frameworkElement_0.ActualHeight - WindowRoot.ActualHeight) / 2.0;
		}
	}

	private void method_17()
	{
		if (!DesignerProperties.GetIsInDesignMode(this))
		{
			if (!canvas_0.Children.Contains(rectangle_0))
			{
				canvas_0.Children.Add(rectangle_0);
			}
			rectangle_0.Visibility = Visibility.Visible;
		}
	}

	private void method_18()
	{
		rectangle_0.Visibility = Visibility.Collapsed;
	}

	private void method_19(DragDeltaEventArgs dragDeltaEventArgs_0)
	{
		double num = 0.0;
		num = ((FlowDirection != FlowDirection.RightToLeft) ? (Container.Left + dragDeltaEventArgs_0.HorizontalChange) : (Container.Left - dragDeltaEventArgs_0.HorizontalChange));
		Container.Left = num;
		Container.Top += dragDeltaEventArgs_0.VerticalChange;
	}

	private void method_20(double double_0, double double_1)
	{
		translateTransform_0.X += double_0;
		translateTransform_0.Y += double_1;
		InvalidateArrange();
	}

	public void Show()
	{
		WindowState = WindowState.Open;
		Container.Show();
	}

	public void ShowDialog()
	{
		WindowState = WindowState.Open;
		Container.ShowDialog();
	}

	public void Close()
	{
		Container.Close();
		WindowState = WindowState.Closed;
	}

	protected virtual void OnClosed(EventArgs eventArgs_0)
	{
		if (eventHandler_0 != null)
		{
			eventHandler_0(this, eventArgs_0);
		}
	}

	protected virtual void OnClosing(CancelEventArgs cancelEventArgs_0)
	{
		if (eventHandler_1 != null)
		{
			eventHandler_1(this, cancelEventArgs_0);
		}
	}

	[CompilerGenerated]
	private void method_21(object sender, DragDeltaEventArgs e)
	{
		method_19(e);
	}

	[CompilerGenerated]
	private void method_22(object sender, RoutedEventArgs e)
	{
		Close();
	}

	[CompilerGenerated]
	private void method_23(object sender, RoutedEventArgs e)
	{
		method_14();
	}

	[CompilerGenerated]
	private void method_24()
	{
		if (FocusedElement != null)
		{
			FocusedElement.Focus();
		}
	}
}
