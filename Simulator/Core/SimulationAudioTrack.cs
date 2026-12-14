using System;
using System.Threading;
using CommonHelpers;

namespace SteelsCAM.Simulator;

internal sealed class SimulationAudioTrack(SimulationSoundBank.Voice voice, double trackLevel, bool loop = true)
{
	private readonly short[] samples = SimulationSoundBank.Create(voice);
	private readonly object gate = new();
	private double position;
	private double speed = 1;
	private double masterLevel = 1;
	private double gain;
	private bool requested;
	private bool playing;

	internal bool IsRequested
	{
		get { lock (gate) return requested; }
	}

	internal double Volume
	{
		set { lock (gate) masterLevel = value; }
	}

	internal void SetPlaying(bool play, bool immediate = false, TimeSpan position = default, double speed = 1)
	{
		lock (gate)
		{
			if (!play)
			{
				requested = false;
				if (immediate || !loop)
					Stop();
				return;
			}
			if (requested && (loop || this.speed == speed))
				return;

			requested = true;
			if (!playing || !loop)
				this.position = Math.Max(0, position.TotalSeconds) * SimulationSoundBank.SampleRate;
			this.speed = loop ? 1 : speed;
			gain = loop ? gain : 1;
			playing = this.position < samples.Length;
		}
	}

	internal void Mix(Span<float> output)
	{
		lock (gate)
		{
			if (!playing)
				return;

			double volume = masterLevel * trackLevel;
			double ramp = 1.0 / (SimulationSoundBank.SampleRate * (requested ? .026 : .052));
			for (int i = 0; i < output.Length; i++)
			{
				if (loop)
				{
					gain = requested ? Math.Min(1, gain + ramp) : Math.Max(0, gain - ramp);
					if (!requested && gain == 0)
					{
						Stop();
						break;
					}
				}

				int index = (int)position;
				int next = loop ? (index + 1) % samples.Length : Math.Min(index + 1, samples.Length - 1);
				double sample = samples[index] + (samples[next] - samples[index]) * (position - index);
				output[i] += (float)(sample * volume * gain);
				position += speed;
				if (position < samples.Length)
					continue;
				if (!loop)
				{
					Stop();
					break;
				}
				position %= samples.Length;
			}
		}
	}

	private void Stop()
	{
		gain = 0;
		playing = false;
		position = 0;
	}
}

internal sealed class SimulationAudioMixer(SimulationAudioTrack[] tracks) : IDisposable
{
	private readonly CancellationTokenSource stop = new();
	private bool started;
	private bool closed;

	internal void StartIfNeeded()
	{
		if (closed || started || !Array.Exists(tracks, track => track?.IsRequested == true))
			return;

		started = true;
		new Thread(Play) { IsBackground = true, Name = "Simulation audio" }.Start();
	}

	private void Play()
	{
		try
		{
			using var output = SimulationAudioOutput.Open();
			var mix = new float[SimulationAudioOutput.BlockSize];
			var buffer = new short[mix.Length];
			while (!stop.IsCancellationRequested)
			{
				Array.Clear(mix);
				foreach (var track in tracks)
					track?.Mix(mix);
				for (int i = 0; i < buffer.Length; i++)
					buffer[i] = (short)Math.Clamp(mix[i], short.MinValue, short.MaxValue);
				output.Write(buffer, stop.Token);
			}
		}
		catch (Exception error) when (error is InvalidOperationException or DllNotFoundException or EntryPointNotFoundException)
		{
			ExceptionHelper.LogError(error);
		}
		catch (OperationCanceledException) when (stop.IsCancellationRequested)
		{
		}
	}

	public void Dispose()
	{
		closed = true;
		stop.Cancel();
	}
}
