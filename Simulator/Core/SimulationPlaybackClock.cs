using System;

namespace SteelsFab.Simulator.Core
{
    internal sealed class SimulationPlaybackClock(TimeProvider timeProvider)
    {
        private readonly object gate = new();
        private TimeSpan position;
        private long? started;
        private double speed = 1;
        private TimeSpan duration = TimeSpan.MaxValue;

        internal TimeSpan Duration
        {
            get
            {
                lock (gate)
                {
                    return duration;
                }
            }
            set
            {
                lock (gate)
                {
                    duration = value;
                }
            }
        }

        internal TimeSpan Position => Snapshot().Position;

        internal (TimeSpan Position, double Speed, bool Running) Snapshot()
        {
            lock (gate)
            {
                return (PositionAt(timeProvider.GetTimestamp()), speed, started.HasValue);
            }
        }

        internal void Pause()
        {
            lock (gate)
            {
                position = PositionAt(timeProvider.GetTimestamp());
                started = null;
            }
        }

        internal void Resume()
        {
            lock (gate)
            {
                started ??= timeProvider.GetTimestamp();
            }
        }

        internal void Seek(TimeSpan time)
        {
            lock (gate)
            {
                position = time;
                started = null;
            }
        }

        internal void SetSpeed(double multiplier)
        {
            lock (gate)
            {
                long now = timeProvider.GetTimestamp();
                position = PositionAt(now);
                if (started.HasValue)
                {
                    started = now;
                }

                speed = multiplier;
            }
        }

        private TimeSpan PositionAt(long now)
        {
            if (started is not { } start)
            {
                return position;
            }

            long ticks = timeProvider.GetElapsedTime(start, now).Ticks;
            if (ticks == 0)
            {
                return position;
            }

            double elapsedTicks = ticks * speed;
            return elapsedTicks >= (duration - position).Ticks ? duration : position + TimeSpan.FromTicks((long)elapsedTicks);
        }
    }
}
