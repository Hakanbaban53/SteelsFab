using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Threading;
using SteelsCAM.CadCam.WPFCustomControlsLib.BusyIndicator.Implementation;

namespace SteelsCAM.CadCam.Directx2D;

public class BusyIndicatorManager : IBusyIndicatorManager<BusyIndicator>, IBusyIndicator
{
	[CompilerGenerated]
	private sealed class Class2337
	{
		public BusyIndicatorManager busyIndicatorManager_0;

		public bool bool_0;

		public void method_0()
		{
			busyIndicatorManager_0.BusyIndicator.SetCurrentValue(BusyIndicator.IsBusyProperty, bool_0);
			if (!busyIndicatorManager_0.BusyIndicator.IsBusy)
			{
				busyIndicatorManager_0.BusyIndicator.ProgressValue = 0.0;
			}
		}
	}

	private EventHandler eventHandler_0;

	[CompilerGenerated]
	private bool bool_0;

	public bool IsBusy
	{
		get
		{
			return BusyIndicator.IsBusy;
		}
		set
		{
			BusyIndicator.Dispatcher.EnsureUIThread(() =>
			{
				BusyIndicator.SetCurrentValue(BusyIndicator.IsBusyProperty, value);
				if (!BusyIndicator.IsBusy)
				{
					BusyIndicator.ProgressValue = 0.0;
				}
			}, DispatcherPriority.Send);
		}
	}

	public bool ShowElapsedTime
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public event EventHandler OnCancel
	{
		add
		{
			method_2(eventHandler_0);
			method_0(value);
		}
		remove
		{
			method_1(value);
		}
	}

	[SpecialName]
	private void method_0(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	private void method_1(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public BusyIndicatorManager(BusyIndicator busyIndicator_0)
	{
		BusyIndicator = busyIndicator_0;
	}

	public void SetTitle(string text)
	{
		BusyIndicator.ProgressMessageTitle = text;
	}

	public void SetMessage(string text)
	{
		BusyIndicator.ProgressMessageContent = text;
	}

	public void SetProgress(int percentCompleted)
	{
		BusyIndicator.ProgressPercentage = percentCompleted;
	}

	public void Reset()
	{
		BusyIndicator.ProgressPercentage = 0.0;
		method_2(eventHandler_0);
	}

	public void Cancel()
	{
		if (eventHandler_0 != null)
		{
			eventHandler_0(this, new EventArgs());
		}
	}

	private void method_2(EventHandler eventHandler_1)
	{
		if (eventHandler_1 != null)
		{
			Delegate[] invocationList = eventHandler_1.GetInvocationList();
			foreach (Delegate obj in invocationList)
			{
				eventHandler_1 = (EventHandler)Delegate.Remove(eventHandler_1, obj as EventHandler);
			}
		}
	}
}
