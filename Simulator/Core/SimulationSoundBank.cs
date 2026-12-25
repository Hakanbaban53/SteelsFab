using System;
using System.Buffers.Binary;
using System.IO;

namespace SteelsFab.Simulator.Core
{
    internal static class SimulationSoundBank
    {
        internal const int SampleRate = 48000;

        // Mono PCM from RuntimeAssets/Media. PierceImpact starts at the material strike.
        // CutLoop uses a steady section with an 80 ms crossfade at the seam.
        internal static readonly short[] Pierce = Load("PierceImpact");
        internal static readonly short[] Cut = Load("CutLoop");

        private static short[] Load(string name)
        {
            using Stream stream = typeof(SimulationSoundBank).Assembly.GetManifestResourceStream($"SteelsFab.Simulator.{name}.pcm")
                ?? throw new InvalidDataException($"The simulator sound '{name}' is missing.");
            byte[] pcm = new byte[stream.Length];
            stream.ReadExactly(pcm);
            short[] samples = new short[pcm.Length / sizeof(short)];
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = BinaryPrimitives.ReadInt16LittleEndian(pcm.AsSpan(i * sizeof(short)));
            }

            return samples;
        }
    }
}
