using System;

namespace SteelsCAM.Simulator;

internal sealed class SimulationPlaybackClock(TimeProvider timeProvider)
{
	private TimeSpan position;
	private long? started;
	private double speed = 1;
	internal TimeSpan Duration { get; set; } = TimeSpan.MaxValue;

	internal TimeSpan Position => PositionAt(timeProvider.GetTimestamp());

	internal void Pause()
	{
		position = Position;
		started = null;
	}

	internal void Resume() => started ??= timeProvider.GetTimestamp();

	internal void Seek(TimeSpan time)
	{
		position = time;
		started = null;
	}

	internal void SetSpeed(double multiplier)
	{
		long now = timeProvider.GetTimestamp();
		position = PositionAt(now);
		if (started.HasValue)
			started = now;
		speed = multiplier;
	}

	private TimeSpan PositionAt(long now)
	{
		if (started is not { } start)
			return position;
		long ticks = timeProvider.GetElapsedTime(start, now).Ticks;
		if (ticks == 0)
			return position;
		double elapsedTicks = ticks * speed;
		return elapsedTicks >= (Duration - position).Ticks ? Duration : position + TimeSpan.FromTicks((long)elapsedTicks);
	}
}
