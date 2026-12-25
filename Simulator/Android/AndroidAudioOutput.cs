using SteelsFab.Simulator.Core;
using System;
using System.Threading;
using Android.Media;

namespace SteelsFab.Simulator.Mobile;

internal sealed class AndroidAudioOutput : SimulationAudioOutput
{
	private readonly AudioTrack track;
	private readonly short[] buffer = new short[BlockSize];

	internal AndroidAudioOutput()
	{
		int rate = SimulationSoundBank.SampleRate;
		int minimum = AudioTrack.GetMinBufferSize(rate, ChannelOut.Mono, Encoding.Pcm16bit);
		if (minimum <= 0)
			throw new InvalidOperationException($"Android reported an invalid audio buffer size ({minimum}).");

		using var formatBuilder = new AudioFormat.Builder();
		using var format = formatBuilder.SetSampleRate(rate).SetChannelMask(ChannelOut.Mono).SetEncoding(Encoding.Pcm16bit).Build();
		using var attributesBuilder = new AudioAttributes.Builder();
		using var attributes = attributesBuilder.SetUsage(AudioUsageKind.Media).SetContentType(AudioContentType.Sonification).Build();
		using var trackBuilder = new AudioTrack.Builder();
		try
		{
			track = trackBuilder.SetAudioFormat(format).SetAudioAttributes(attributes).SetTransferMode(AudioTrackMode.Stream)
				.SetBufferSizeInBytes(Math.Max(minimum, 3 * BlockSize * sizeof(short))).Build();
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
				throw new InvalidOperationException($"Android audio did not accept samples ({count}).");
			written += count;
		}
	}

	public override void Dispose()
	{
		track?.Release();
		track?.Dispose();
	}
}
