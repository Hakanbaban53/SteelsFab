using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Prism.Events;
using Unity;

namespace SteelsCAM.Printing.Extensions;

public static class ApplicationExtention
{
	private static Window _mainWindow;

	private static int _priorityCount;

	public static IUnityContainer UnityContainer { get; set; }

	private static IEventAggregator EventAggregator => null;

	public static Window MainWindow
	{
		get
		{
			return GetMainWindow();
		}
		set
		{
			if (DifferentWindow(value))
			{
				ChangeMainWindow(value);
			}
		}
	}

	public static event EventHandler WindowEnabled;

	public static event EventHandler WindowDisabled;

	private static Window GetMainWindow()
	{
		return _mainWindow ?? Application.Current.MainWindow;
	}

	private static void ChangeMainWindow(Window newMainWindow)
	{
		Window window = _mainWindow ?? Application.Current.MainWindow;
		_mainWindow = newMainWindow ?? Application.Current.MainWindow;
		UnsetWindowActivationEventHandlers(window);
		SetWindowActivationEventHandlers(newMainWindow);
		PublishMainWindowChangedEvent(window);
	}

	private static void SetWindowActivationEventHandlers(Window window)
	{
		if (window != null && window != Application.Current.MainWindow)
		{
			window.Activated += WindowActivated;
			window.Deactivated += WindowDeactivated;
		}
	}

	private static void UnsetWindowActivationEventHandlers(Window window)
	{
		if (window != null && window != Application.Current.MainWindow)
		{
			window.Activated += WindowActivated;
			window.Deactivated += WindowDeactivated;
		}
	}

	private static void WindowDeactivated(object sender, EventArgs e)
	{
	}

	private static void WindowActivated(object sender, EventArgs e)
	{
	}

	private static void PublishMainWindowChangedEvent(Window oldMainWindow)
	{
		if (EventAggregator == null)
		{
		}
	}

	private static bool DifferentWindow(Window newMainWindow)
	{
		return _mainWindow != newMainWindow;
	}

	public static void DisableWindow(this Application source)
	{
		source.DisableWindow(0.5);
	}

	public static void DisableWindow(this Application source, double opacity)
	{
		if (ContainsValidWindow(source))
		{
			Window window = MainWindow ?? source.Windows[0];
			DisableWindow(window, opacity);
		}
	}

	private static void DisableWindow(ContentControl window, double opacity)
	{
		window.Focusable = true;
		window.MouseEnter += WindowMouseEnter;
		if (((FrameworkElement)window.Content).IsEnabled)
		{
			((FrameworkElement)window.Content).IsEnabled = false;
			MakeDisabledOpacity(window, opacity);
			PublishMainWindowEnableChangedEven(window, isEnabled: false);
		}
	}

	private static void MakeDisabledOpacity(UIElement window, double opacity)
	{
		window.Opacity = opacity;
	}

	private static void PublishMainWindowEnableChangedEven(ContentControl window, bool isEnabled)
	{
		if (WindowDisabled != null)
		{
			WindowDisabled(window, new EventArgs());
		}
		if (EventAggregator == null)
		{
		}
	}

	private static bool ContainsValidWindow(Application source)
	{
		return source != null && source.Windows.Count > 0;
	}

	private static void WindowMouseEnter(object sender, MouseEventArgs e)
	{
		Keyboard.Focus(sender as UIElement);
	}

	public static void EnableWindow(this Application source)
	{
		if (source == null || source.Windows.Count <= 0)
		{
			return;
		}
		Window window = MainWindow ?? source.Windows[0];
		if (window != null)
		{
			window.MouseEnter -= WindowMouseEnter;
			if (((FrameworkElement)window.Content).IsEnabled)
			{
				return;
			}
			((FrameworkElement)window.Content).IsEnabled = true;
			window.Opacity = 1.0;
		}
		if (WindowEnabled != null)
		{
			WindowEnabled(source, new EventArgs());
		}
		if (EventAggregator == null)
		{
		}
	}

	public static bool IsWindowEnabled(this Application source)
	{
		if (source == null)
		{
			return false;
		}
		bool result = true;
		if (source.Windows.Count > 0)
		{
			Window window = MainWindow ?? source.Windows[0];
			if (window != null)
			{
				result = ((FrameworkElement)window.Content).IsEnabled;
			}
		}
		return result;
	}

	public static void DoEvents(this Application source)
	{
		source?.Dispatcher.Invoke(DispatcherPriority.Background, (ThreadStart)(() =>
		{
		}));
	}

	public static void Wait(this Application source, double miliseconds)
	{
		DateTime now = DateTime.Now;
		while ((DateTime.Now - now).TotalMilliseconds < miliseconds)
		{
			source.DoEvents();
		}
	}

	public static void ResetDoEventsPriority(this Application source)
	{
		_priorityCount = 0;
	}

	public static void DoEvents(this Application source, int priority)
	{
		if (++_priorityCount == priority)
		{
			_priorityCount = 0;
			source.DoEvents();
		}
	}
}
