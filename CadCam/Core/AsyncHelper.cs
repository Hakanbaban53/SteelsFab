using System;
#if WINDOWS
using System.Windows.Threading;
#else
using Avalonia.Threading;
#endif
using AvaloniaDispatcher = Avalonia.Threading.Dispatcher;
using AvaloniaDispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace SteelsCAM.CadCam;

public static class AsyncHelper
{
	internal static void EnsureUIThread(this AvaloniaDispatcher dispatcher, Action action,
		AvaloniaDispatcherPriority? priority = null)
	{
		if (!dispatcher.CheckAccess())
			dispatcher.Post(action, priority ?? AvaloniaDispatcherPriority.Normal);
		else if (priority is { } requestedPriority)
			dispatcher.Invoke(action, requestedPriority);
		else
			action();
	}

	internal static void EnsureUIThreadSync(this AvaloniaDispatcher dispatcher, Action action)
	{
		EnsureUIThreadSync(dispatcher, action, AvaloniaDispatcherPriority.Background);
	}

	internal static void EnsureUIThreadRenderSync(this AvaloniaDispatcher dispatcher, Action action)
	{
		EnsureUIThreadSync(dispatcher, action, AvaloniaDispatcherPriority.Render);
	}

	private static void EnsureUIThreadSync(AvaloniaDispatcher dispatcher, Action action, AvaloniaDispatcherPriority priority)
	{
		if (dispatcher.CheckAccess())
			action();
		else
			dispatcher.Invoke(action, priority);
	}

	public static void EnsureUIThread(this Dispatcher dispatcher_0, Action action_0)
	{
		if (!dispatcher_0.CheckAccess())
		{
			dispatcher_0.BeginInvoke(action_0);
		}
		else
		{
			action_0();
		}
	}

	public static void EnsureUIThread(this Dispatcher dispatcher_0, Action action_0, DispatcherPriority dispatcherPriority_0)
	{
		if (!dispatcher_0.CheckAccess())
		{
			dispatcher_0.BeginInvoke(action_0, dispatcherPriority_0);
		}
		else
		{
			dispatcher_0.Invoke(action_0, dispatcherPriority_0);
		}
	}

	public static void EnsureUIThreadSync(this Dispatcher dispatcher_0, Action action_0)
	{
		if (!dispatcher_0.CheckAccess())
		{
			dispatcher_0.Invoke(action_0, DispatcherPriority.Background);
		}
		else
		{
			action_0();
		}
	}

	public static void EnsureUIThreadRenderSync(this Dispatcher dispatcher_0, Action action_0)
	{
		if (!dispatcher_0.CheckAccess())
		{
			dispatcher_0.Invoke(action_0, DispatcherPriority.Render);
		}
		else
		{
			action_0();
		}
	}

	public static void EnsureUIThreadSend(this Dispatcher dispatcher_0, Action action_0)
	{
		if (!dispatcher_0.CheckAccess())
		{
			dispatcher_0.Invoke(action_0, DispatcherPriority.Send);
		}
		else
		{
			action_0();
		}
	}
}
