using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using SteelsCAM.CadCam;

namespace AudioPlayerLib;

public class AudioPlayer : DispatcherObject
{
	[CompilerGenerated]
	private sealed class Class2231
	{
		public AudioPlayer audioPlayer_0;

		public double double_0;

		public void method_0()
		{
			audioPlayer_0.m_player.Volume = double_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2232
	{
		public TimeSpan timeSpan_0;

		public AudioPlayer audioPlayer_0;

		public void method_0()
		{
			timeSpan_0 = audioPlayer_0.m_player.Position;
		}
	}

	[CompilerGenerated]
	private sealed class Class2233
	{
		public AudioPlayer audioPlayer_0;

		public TimeSpan timeSpan_0;

		public void method_0()
		{
			audioPlayer_0.m_player.Position = timeSpan_0;
		}
	}

	protected readonly MediaPlayer m_player = new MediaPlayer();

	private bool bool_0;

	private double double_0;

	private Duration? nullable_0 = null;

	private EventHandler<EventArgs> eventHandler_0;

	private DispatcherTimer dispatcherTimer_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private bool bool_2;

	public bool IsPlaying
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		private set
		{
			bool_1 = value;
		}
	}

	public bool IsLooped
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	public double Volume
	{
		get
		{
			return double_0;
		}
		set
		{
			Class2235.class2235_0.method_6(() =>
			{
				m_player.Volume = value;
			});
			double_0 = value;
		}
	}

	public Duration Length
	{
		get
		{
			if (!nullable_0.HasValue)
			{
				Class2235.class2235_0.method_6(() =>
				{
					nullable_0 = m_player.NaturalDuration;
				});
			}
			return nullable_0.Value;
		}
	}

	public TimeSpan Position
	{
		get
		{
			TimeSpan timeSpan_0 = default;
			Class2235.class2235_0.method_6(() =>
			{
				timeSpan_0 = m_player.Position;
			});
			return timeSpan_0;
		}
		set
		{
			Class2235.class2235_0.method_6(() =>
			{
				m_player.Position = value;
			});
		}
	}

	public event EventHandler<EventArgs> PlaybackEnded
	{
		add
		{
			EventHandler<EventArgs> eventHandler = eventHandler_0;
			EventHandler<EventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<EventArgs> value2 = (EventHandler<EventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<EventArgs> eventHandler = eventHandler_0;
			EventHandler<EventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<EventArgs> value2 = (EventHandler<EventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public AudioPlayer(string string_0, bool bool_3 = false)
	{
		m_player = Class2235.class2235_0.method_1(string_0);
		method_0(bool_3);
	}

	public AudioPlayer(Assembly assembly_0, string string_0, string string_1, bool bool_3 = false)
	{
		m_player = Class2235.class2235_0.method_2(assembly_0, string_0, string_1);
		method_0(bool_3);
	}

	private void method_0(bool bool_3)
	{
		IsLooped = bool_3;
		IsPlaying = false;
		Class2235.class2235_0.method_6(() =>
		{
			Volume = 1.0;
		});
	}

	private void dispatcherTimer_0_Tick(object sender, EventArgs e)
	{
		if (bool_0)
		{
			return;
		}
		dispatcherTimer_0.Stop();
		if (IsLooped)
		{
			bool_0 = true;
			Class2235.class2235_0.method_7(() =>
			{
				m_player.Stop();
				m_player.Play();
			});
			dispatcherTimer_0.Start();
			bool_0 = false;
		}
		else
		{
			method_1();
		}
	}

	public void Play()
	{
		try
		{
			if (dispatcherTimer_0 == null)
			{
				dispatcherTimer_0 = new DispatcherTimer();
				if (Length.HasTimeSpan)
				{
					dispatcherTimer_0.Interval = Length.TimeSpan;
				}
				else
				{
					dispatcherTimer_0.Interval = TimeSpan.Zero;
				}
				dispatcherTimer_0.Tick += dispatcherTimer_0_Tick;
			}
			dispatcherTimer_0.Stop();
			bool_0 = true;
			Class2235.class2235_0.method_6(() =>
			{
				m_player.Stop();
				m_player.Play();
			});
			bool_0 = false;
			dispatcherTimer_0.Start();
			IsPlaying = true;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public void Stop()
	{
		if (IsPlaying)
		{
			dispatcherTimer_0.Stop();
			bool_0 = true;
			Class2235.class2235_0.method_6(() =>
			{
				m_player.Stop();
			});
			bool_0 = false;
			method_1();
		}
	}

	public void CloseMediaPlayer()
	{
		Stop();
		Class2235.class2235_0.method_5(bool_0: true);
	}

	private void method_1()
	{
		IsPlaying = false;
		if (eventHandler_0 == null)
		{
			return;
		}
		if (Dispatcher.CheckAccess())
		{
			eventHandler_0(this, EventArgs.Empty);
			return;
		}
		Dispatcher.BeginInvoke((Action)(() =>
		{
			eventHandler_0(this, EventArgs.Empty);
		}));
	}

	[CompilerGenerated]
	private void method_2()
	{
		nullable_0 = m_player.NaturalDuration;
	}

	[CompilerGenerated]
	private void method_3()
	{
		Volume = 1.0;
	}

	[CompilerGenerated]
	private void method_4()
	{
		m_player.Stop();
		m_player.Play();
	}

	[CompilerGenerated]
	private void method_5()
	{
		m_player.Stop();
		m_player.Play();
	}

	[CompilerGenerated]
	private void method_6()
	{
		m_player.Stop();
	}

	[CompilerGenerated]
	private void method_7()
	{
		eventHandler_0(this, EventArgs.Empty);
	}
}
