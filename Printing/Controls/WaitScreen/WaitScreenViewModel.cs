using System;
using System.Threading;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using SteelsCAM.Printing.Extensions;
using SteelsCAM.Printing.Resources;
using SteelsCAM.Printing.ViewModels;

namespace SteelsCAM.Printing.Controls.WaitScreen;

public class WaitScreenViewModel : AViewModel, IWaitScreenViewModel, IViewModel
{
	private Window _waitScreenWindow;

	private readonly Dispatcher _dispatcher;

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(WaitScreenViewModel));

	private bool _isShown;

	private bool _isLoaded;

	private readonly System.Timers.Timer _hideTimer;

	protected Window WaitScreenWindow
	{
		get
		{
			if (_waitScreenWindow == null)
			{
				if (((UserControl)View).Parent != null)
				{
					((Window)((UserControl)View).Parent).Content = null;
				}
				_waitScreenWindow = new Window
				{
					AllowsTransparency = true,
					Content = (View as UIElement),
					WindowStyle = WindowStyle.None,
					ShowInTaskbar = false,
					Background = new SolidColorBrush(Colors.Transparent),
					Padding = new Thickness(0.0),
					Margin = new Thickness(0.0),
					WindowState = WindowState.Normal,
					WindowStartupLocation = WindowStartupLocation.CenterOwner,
					SizeToContent = SizeToContent.WidthAndHeight
				};
			}
			return _waitScreenWindow;
		}
	}

	public bool Enabled { get; set; }

	public string Message
	{
		get
		{
			return (string)GetValue(MessageProperty);
		}
		set
		{
			SetValue(MessageProperty, value);
		}
	}

	public bool DisableParent { get; set; }

	public object Initiator { get; set; }

	public WaitScreenViewModel(IWaitScreenView view)
		: base(view)
	{
		if (Application.Current != null)
		{
			_dispatcher = Application.Current.Dispatcher;
		}
		_hideTimer = new System.Timers.Timer();
		_hideTimer.Elapsed += HideTimerElapsed;
		_hideTimer.Interval = 300.0;
		_hideTimer.Enabled = false;
		Enabled = true;
		((UserControl)view).Loaded += WaitScreenPresenterLoaded;
	}

	private void WaitScreenPresenterLoaded(object sender, RoutedEventArgs e)
	{
		_isLoaded = true;
	}

	public void HideNow()
	{
		HideWaitScreenHandler();
	}

	private void HideTimerElapsed(object sender, ElapsedEventArgs e)
	{
		_hideTimer.Stop();
		if (_dispatcher != null)
		{
			_dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(HideWaitScreenHandler));
		}
	}

	private void HideWaitScreenHandler()
	{
		if (((UserControl)View).Parent != null)
		{
			((Window)((UserControl)View).Parent).Content = null;
		}
		_isShown = false;
		WaitScreenWindow.Close();
		if (DisableParent && Application.Current != null && Application.Current != null && Application.Current.MainWindow != null)
		{
			Application.Current.EnableWindow();
		}
		_waitScreenWindow = null;
	}

	public bool Show()
	{
		return Show(StringTable.WaitScreenMessage, disableParent: true);
	}

	public bool Show(string message)
	{
		return Show(message, disableParent: true);
	}

	private void ShowWaitScreenHandler()
	{
		if (_isShown)
		{
			_hideTimer.Stop();
			return;
		}
		_isShown = true;
		WaitScreenWindow.Owner = ApplicationExtention.MainWindow;
		WaitScreenWindow.Show();
		if (DisableParent && Application.Current != null)
		{
			Application.Current.DisableWindow(0.9);
		}
	}

	public bool Hide()
	{
		if (!_isShown)
		{
			return false;
		}
		if (Initiator != null)
		{
			return false;
		}
		_hideTimer.Start();
		return true;
	}

	public bool Show(string message, bool disableParent)
	{
		if (_isShown)
		{
			return false;
		}
		Message = message;
		DisableParent = disableParent;
		if (Enabled && _dispatcher != null)
		{
			_dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(ShowWaitScreenHandler));
			Block(loaded: true);
		}
		return true;
	}

	private void Block(bool loaded)
	{
		if (Application.Current != null)
		{
			do
			{
				bool flag = true;
				Application.Current.DoEvents();
				Thread.Sleep(5);
			}
			while (_isLoaded != loaded);
		}
	}
}
