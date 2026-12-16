using System;
using System.Collections.Generic;
using System.Threading;
using CommonHelpers;

namespace SteelsCAM.Simulator;

internal readonly record struct SimulationAudioCue(PlaybackSound Phase, TimeSpan Start, TimeSpan End)
{
	internal static SimulationAudioCue[] FromTimeline(IReadOnlyList<TimelineStep> steps)
	{
		var cues = new List<SimulationAudioCue>();
		foreach (var step in steps)
		{
			if (step.Phase is not (PlaybackSound.Cutting or PlaybackSound.Piercing))
				continue;

			var cue = new SimulationAudioCue(step.Phase, step.Start, step.End);
			if (cue.Phase == PlaybackSound.Cutting && cues.Count > 0
				&& cues[^1].Phase == cue.Phase && cues[^1].End == cue.Start)
				cues[^1] = cues[^1] with { End = cue.End };
			else
				cues.Add(cue);
		}
		return cues.ToArray();
	}
}

internal sealed class SimulationAudioRenderer
{
	private const int PierceAttack = SimulationSoundBank.SampleRate * 3 / 2000;
	private const int PierceRelease = SimulationSoundBank.SampleRate / 200;
	private const int CutAttack = SimulationSoundBank.SampleRate * 3 / 1000;
	private const int CutRelease = SimulationSoundBank.SampleRate * 6 / 1000;
	private SimulationAudioCue? activeCue;
	private int sampleIndex;
	private double attack;
	private double attackRemaining;
	private double release;
	private double level;

	internal void Reset() => activeCue = null;

	internal void Render(Span<short> buffer, ReadOnlySpan<SimulationAudioCue> cues,
		TimeSpan position, double speed, double volume)
	{
		buffer.Clear();
		double ticks = position.Ticks;
		double ticksPerSample = speed * TimeSpan.TicksPerSecond / SimulationSoundBank.SampleRate;
		int low = 0;
		int high = cues.Length;
		while (low < high)
		{
			int middle = low + (high - low) / 2;
			if (ticks < cues[middle].End.Ticks)
				high = middle;
			else
				low = middle + 1;
		}

		int cueIndex = low;
		for (int frame = 0; frame < buffer.Length && cueIndex < cues.Length; frame++, ticks += ticksPerSample)
		{
			while (cueIndex < cues.Length && ticks >= cues[cueIndex].End.Ticks)
				cueIndex++;
			if (cueIndex == cues.Length)
				break;

			var cue = cues[cueIndex];
			if (ticks < cue.Start.Ticks)
			{
				Reset();
				continue;
			}

			bool piercing = cue.Phase == PlaybackSound.Piercing;
			var samples = piercing ? SimulationSoundBank.Pierce : SimulationSoundBank.Cut;
			if (cue != activeCue)
			{
				activeCue = cue;
				double offset = (ticks - cue.Start.Ticks) / ticksPerSample;
				double length = (cue.End.Ticks - cue.Start.Ticks) / ticksPerSample;
				sampleIndex = piercing ? (int)Math.Min(offset, samples.Length) : 0;
				attack = Math.Clamp(length * .15, 1, piercing ? PierceAttack : CutAttack);
				release = Math.Clamp(length * .2, 1, piercing ? PierceRelease : CutRelease);
				// Give short contours enough level to read independently of the pierce transient.
				level = piercing ? 1 : 1.12 + .52 * (1 - Math.Clamp(length / (SimulationSoundBank.SampleRate * .35), 0, 1));
				attackRemaining = attack;
			}
			if (sampleIndex >= samples.Length)
				continue;

			double remaining = (cue.End.Ticks - ticks) / ticksPerSample;
			double fadeIn = 1 - attackRemaining / (double)attack;
			double fadeOut = Math.Min(1, remaining / release);
			buffer[frame] = (short)(samples[sampleIndex++] * fadeIn * fadeOut * volume * level);
			attackRemaining = Math.Max(0, attackRemaining - 1);
			if (!piercing && sampleIndex == samples.Length)
				sampleIndex = 0;
		}
		if (cueIndex == cues.Length)
			Reset();
	}
}

internal sealed class SimulationAudioMixer(SimulationPlaybackClock clock) : IDisposable
{
	private readonly CancellationTokenSource stop = new();
	private readonly object gate = new();
	private readonly SimulationAudioRenderer renderer = new();
	private SimulationAudioCue[] cues = [];
	private bool playing;
	private bool started;
	private bool closed;
	private double volume;

	internal void SetTimeline(IReadOnlyList<TimelineStep> steps)
	{
		var next = SimulationAudioCue.FromTimeline(steps);
		lock (gate)
		{
			cues = next;
			renderer.Reset();
		}
	}

	internal double Volume
	{
		set { lock (gate) volume = Math.Clamp(value, 0, 1); }
	}

	internal void SetPlaying(bool value)
	{
		lock (gate)
		{
			playing = value;
			if (!value)
				renderer.Reset();
			if (closed || started || !value || cues.Length == 0)
				return;
			started = true;
			new Thread(Play) { IsBackground = true, Name = "Simulation audio" }.Start();
		}
	}

	private void Play()
	{
		try
		{
			using var output = SimulationAudioOutput.Open();
			var buffer = new short[SimulationAudioOutput.BlockSize];
			while (!stop.IsCancellationRequested)
			{
				lock (gate)
				{
					var (time, speed, running) = clock.Snapshot();
					if (playing && running)
						renderer.Render(buffer, cues, time, speed, volume);
					else
						Array.Clear(buffer);
				}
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
		lock (gate)
		{
			closed = true;
			stop.Cancel();
		}
	}
}
