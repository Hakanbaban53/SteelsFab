using System;
using System.Collections.Generic;
using System.Threading;
using SteelsCAM.Data.CommonHelpers;

namespace SteelsCAM.Simulator.Core
{
    internal readonly record struct SimulationAudioCue(PlaybackSound Phase, TimeSpan Start, TimeSpan End,
        bool SustainArc = false, TimeSpan? CutStart = null)
    {
        internal static SimulationAudioCue[] FromTimeline(IReadOnlyList<TimelineStep> steps)
        {
            List<SimulationAudioCue> cues = [];
            PlaybackSound previous = PlaybackSound.Silent;
            foreach (TimelineStep step in steps)
            {
                PlaybackSound phase = step.Phase;
                bool sustainArc = phase == PlaybackSound.Piercing && previous == PlaybackSound.Ignition;
                previous = phase;
                bool settling = phase == PlaybackSound.Settling && cues.Count > 0 && cues[^1].SustainArc && cues[^1].End == step.Start;
                if (settling)
                {
                    phase = PlaybackSound.Cutting;
                }

                if (phase is not (PlaybackSound.Cutting or PlaybackSound.Piercing))
                {
                    continue;
                }

                SimulationAudioCue cue = new(phase, step.Start, step.End, sustainArc, settling ? step.End : null);
                if (cue.Phase == PlaybackSound.Cutting && cues.Count > 0
                    && cues[^1].Phase == cue.Phase && cues[^1].End == cue.Start)
                {
                    cues[^1] = cues[^1] with { End = cue.End };
                }
                else
                {
                    cues.Add(cue);
                }
            }
            return [.. cues];
        }
    }

    internal sealed class SimulationAudioRenderer
    {
        private const int PierceAttack = SimulationSoundBank.SampleRate * 3 / 2000;
        private const int PierceRelease = SimulationSoundBank.SampleRate / 200;
        private const int CutAttack = SimulationSoundBank.SampleRate * 3 / 1000;
        private const int CutRelease = SimulationSoundBank.SampleRate * 6 / 1000;
        private const double PiercingArcLevel = .34;
        private SimulationAudioCue? activeCue;
        private int pierceSampleIndex;
        private int cutSampleIndex;
        private bool continuesArc;
        private double attack;
        private double attackRemaining;
        private double release;
        private double level;

        internal void Reset()
        {
            activeCue = null;
        }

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
                int middle = low + ((high - low) / 2);
                if (ticks < cues[middle].End.Ticks)
                {
                    high = middle;
                }
                else
                {
                    low = middle + 1;
                }
            }

            int cueIndex = low;
            for (int frame = 0; frame < buffer.Length && cueIndex < cues.Length; frame++, ticks += ticksPerSample)
            {
                while (cueIndex < cues.Length && ticks >= cues[cueIndex].End.Ticks)
                {
                    cueIndex++;
                }

                if (cueIndex == cues.Length)
                {
                    break;
                }

                SimulationAudioCue cue = cues[cueIndex];
                if (ticks < cue.Start.Ticks)
                {
                    Reset();
                    continue;
                }

                bool piercing = cue.Phase == PlaybackSound.Piercing;
                if (cue != activeCue)
                {
                    continuesArc = !piercing && activeCue is { SustainArc: true } prev && prev.End == cue.Start;
                    if (!continuesArc)
                    {
                        cutSampleIndex = 0;
                    }

                    activeCue = cue;
                    double offset = (ticks - cue.Start.Ticks) / ticksPerSample;
                    double length = (cue.End.Ticks - cue.Start.Ticks) / ticksPerSample;
                    pierceSampleIndex = piercing ? (int)Math.Min(offset, SimulationSoundBank.Pierce.Length) : 0;
                    attack = Math.Clamp(length * .15, 1, piercing ? PierceAttack : CutAttack);
                    release = Math.Clamp(length * .2, 1, piercing ? PierceRelease : CutRelease);
                    // Give short contours enough level to read independently of the pierce transient.
                    double cutLength = (cue.End.Ticks - (cue.CutStart ?? cue.Start).Ticks) / ticksPerSample;
                    level = 1.12 + (.52 * (1 - Math.Clamp(cutLength / (SimulationSoundBank.SampleRate * .35), 0, 1)));
                    attackRemaining = attack;
                }
                double remaining = (cue.End.Ticks - ticks) / ticksPerSample;
                double fadeIn = 1 - (attackRemaining / attack);
                double fadeOut = Math.Min(1, remaining / release);
                double sample;
                if (piercing)
                {
                    short[] strike = SimulationSoundBank.Pierce;
                    sample = pierceSampleIndex < strike.Length ? strike[pierceSampleIndex++] * fadeIn * fadeOut : 0;
                    if (cue.SustainArc)
                    {
                        sample += NextCutSample() * PiercingArcLevel * fadeIn;
                    }
                }
                else
                {
                    double initialLevel = continuesArc ? PiercingArcLevel : 0;
                    sample = NextCutSample() * (initialLevel + ((level - initialLevel) * fadeIn)) * fadeOut;
                }
                buffer[frame] = (short)Math.Clamp(sample * volume, short.MinValue, short.MaxValue);
                attackRemaining = Math.Max(0, attackRemaining - 1);
            }
            if (cueIndex == cues.Length)
            {
                Reset();
            }
        }

        private short NextCutSample()
        {
            short[] samples = SimulationSoundBank.Cut;
            short sample = samples[cutSampleIndex++];
            if (cutSampleIndex == samples.Length)
            {
                cutSampleIndex = 0;
            }

            return sample;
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
            SimulationAudioCue[] next = SimulationAudioCue.FromTimeline(steps);
            lock (gate)
            {
                cues = next;
                renderer.Reset();
            }
        }

        internal double Volume
        {
            set
            {
                lock (gate)
                {
                    volume = Math.Clamp(value, 0, 1);
                }
            }
        }

        internal void SetPlaying(bool value)
        {
            lock (gate)
            {
                playing = value;
                if (!value)
                {
                    renderer.Reset();
                }

                if (closed || started || !value || cues.Length == 0)
                {
                    return;
                }

                started = true;
                CancellationToken token = stop.Token;
                new Thread(() => Play(token)) { IsBackground = true, Name = "Simulation audio" }.Start();
            }
        }

        private void Play(CancellationToken token)
        {
            try
            {
                using SimulationAudioOutput output = SimulationAudioOutput.Open();
                short[] buffer = new short[SimulationAudioOutput.BlockSize];
                while (!token.IsCancellationRequested)
                {
                    lock (gate)
                    {
                        (TimeSpan time, double speed, bool running) = clock.Snapshot();
                        if (playing && running)
                        {
                            renderer.Render(buffer, cues, time, speed, volume);
                        }
                        else
                        {
                            Array.Clear(buffer);
                        }
                    }
                    output.Write(buffer, token);
                }
            }
            catch (Exception error) when (error is InvalidOperationException or DllNotFoundException or EntryPointNotFoundException)
            {
                ExceptionHelper.LogError(error);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
            }
        }

        public void Dispose()
        {
            lock (gate)
            {
                if (closed)
                {
                    return;
                }

                closed = true;
                stop.Cancel();
                stop.Dispose();
            }
        }
    }
}
