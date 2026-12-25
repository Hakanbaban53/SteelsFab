using SteelsFab.Simulator.Core;
using System;
using System.Threading;
using Android.Media;

namespace SteelsFab.Simulator.Mobile
{
    internal sealed class AndroidAudioOutput : SimulationAudioOutput
    {
        private readonly AudioTrack track;
        private readonly short[] buffer = new short[BlockSize];

        internal AndroidAudioOutput()
        {
            int rate = SimulationSoundBank.SampleRate;
            int minimum = AudioTrack.GetMinBufferSize(rate, ChannelOut.Mono, Encoding.Pcm16bit);
            if (minimum <= 0)
            {
                throw new InvalidOperationException($"Android reported an invalid audio buffer size ({minimum}).");
            }

            using AudioFormat.Builder formatBuilder = new();
            _ = formatBuilder.SetSampleRate(rate);
            _ = formatBuilder.SetChannelMask(ChannelOut.Mono);
            _ = formatBuilder.SetEncoding(Encoding.Pcm16bit);
            using AudioFormat format = formatBuilder.Build() ?? throw new InvalidOperationException("Android did not create the audio format.");
            using AudioAttributes.Builder attributesBuilder = new();
            _ = attributesBuilder.SetUsage(AudioUsageKind.Media);
            _ = attributesBuilder.SetContentType(AudioContentType.Sonification);
            using AudioAttributes attributes = attributesBuilder.Build() ?? throw new InvalidOperationException("Android did not create the audio attributes.");
            using AudioTrack.Builder trackBuilder = new();
            try
            {
                _ = trackBuilder.SetAudioFormat(format);
                _ = trackBuilder.SetAudioAttributes(attributes);
                _ = trackBuilder.SetTransferMode(AudioTrackMode.Stream);
                _ = trackBuilder.SetBufferSizeInBytes(Math.Max(minimum, 3 * BlockSize * sizeof(short)));
                track = trackBuilder.Build() ?? throw new InvalidOperationException("Android did not create the audio track.");
                track.Play();
            }
            catch (Java.Lang.IllegalStateException exception)
            {
                Dispose();
                throw new InvalidOperationException("Android could not start the simulation audio track.", exception);
            }
        }

        internal override void Write(ReadOnlySpan<short> samples, CancellationToken stop)
        {
            samples.CopyTo(buffer);
            int written = 0;
            while (written < samples.Length)
            {
                stop.ThrowIfCancellationRequested();
                int count = track.Write(buffer, written, samples.Length - written, WriteMode.Blocking);
                if (count <= 0)
                {
                    throw new InvalidOperationException($"Android audio did not accept samples ({count}).");
                }

                written += count;
            }
        }

        public override void Dispose()
        {
            track?.Release();
            track?.Dispose();
        }
    }
}
