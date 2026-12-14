using System;
using System.Windows.Threading;

namespace SteelsCAM.CadCam;

public static class AsyncHelper
{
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
