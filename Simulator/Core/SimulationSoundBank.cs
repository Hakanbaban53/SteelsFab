using System;
using System.Buffers.Binary;

namespace SteelsCAM.Simulator;

internal static class SimulationSoundBank
{
	internal enum Voice { Traverse, Gas, PlasmaIgnition, Plasma, PlasmaPierce, Laser, LaserPierce }
	internal const int SampleRate = 24000;

	internal static short[] Create(Voice voice)
	{
		bool oneShot = voice is Voice.PlasmaIgnition or Voice.PlasmaPierce or Voice.LaserPierce;
		byte[] impact = voice is Voice.PlasmaPierce or Voice.LaserPierce ? LoadPierceImpact() : [];
		double impactLevel = voice == Voice.PlasmaPierce ? .68 : .38;
		int samples = voice == Voice.PlasmaIgnition ? SampleRate * 13 / 100 : oneShot ? SampleRate * 2 : SampleRate * 3;
		int crossfade = oneShot ? 0 : SampleRate / 16;
		var wave = new double[samples + crossfade];
		var random = new Random(814 + (int)voice);
		double low = 0;
		double mid = 0;
		double high = 0;
		double crackle = 0;
		for (int i = 0; i < wave.Length; i++)
		{
			double time = i / (double)SampleRate;
			double noise = 2 * random.NextDouble() - 1;
			low += .025 * (noise - low);
			mid += .19 * (noise - mid);
			high += .62 * (noise - high);
			crackle = random.NextDouble() < .0018 ? .25 + random.NextDouble() * .4 : crackle * .972;
			double midBand = mid - low;
			double hiss = high - mid;
			double plasma = .58 * midBand + .22 * hiss + .25 * crackle * hiss;
			double laser = .11 * midBand + .29 * hiss + .065 * crackle * hiss;
			double ignition = (1 - Math.Exp(-time * 310)) * Math.Exp(-time * 39);
			double pierceAttack = (1 - Math.Exp(-time * 90)) * Math.Exp(-time * 11);
			double pierceTail = (1 - Math.Exp(-time * 24)) * Math.Exp(-time * 1.7);
			wave[i] = voice switch
			{
				Voice.Traverse => .025 * Tone(145, time) + .023 * Tone(290, time) + .19 * low + .065 * midBand,
				Voice.Gas => .48 * hiss + .13 * midBand,
				Voice.PlasmaIgnition => ignition * (.68 * hiss + .34 * midBand + .1 * Tone(460, time)),
				Voice.Plasma => plasma,
				Voice.PlasmaPierce => pierceAttack * (.60 * midBand + .30 * hiss + .12 * low)
					+ pierceTail * (.25 * midBand + .34 * hiss + .38 * crackle * hiss),
				Voice.Laser => laser,
				Voice.LaserPierce => pierceAttack * (.18 * midBand + .32 * hiss)
					+ pierceTail * (.08 * midBand + .25 * hiss),
				_ => 0
			};
			if (i < impact.Length / sizeof(short))
				wave[i] += impactLevel * BinaryPrimitives.ReadInt16LittleEndian(impact.AsSpan(i * sizeof(short))) / short.MaxValue;
			if (oneShot)
				wave[i] *= Math.Min(1, (samples / (double)SampleRate - time) * 80);
		}
		var buffer = new short[samples];
		for (int i = 0; i < samples; i++)
		{
			double value = wave[i + crossfade];
			if (i >= samples - crossfade)
			{
				int frame = i - (samples - crossfade);
				double blend = (frame + 1) / (double)crossfade;
				value = value * (1 - blend) + wave[frame] * blend;
			}
			buffer[i] = (short)(Math.Tanh(value) * short.MaxValue);
		}
		return buffer;

		static double Tone(double frequency, double time) => Math.Sin(2 * Math.PI * frequency * time);
	}

	private static byte[] LoadPierceImpact()
	{
		// RuntimeAssets/Media/blastingsound.mp3 converted to 24 kHz mono, signed 16-bit little-endian PCM.
		using var stream = typeof(SimulationSoundBank).Assembly.GetManifestResourceStream("SteelsCAM.Simulator.PierceImpact.pcm");
		var pcm = new byte[stream.Length];
		stream.ReadExactly(pcm);
		return pcm;
	}
}
