using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Threading;

namespace SteelsCAM.Simulator.Core
{
    internal abstract unsafe partial class SimulationAudioOutput : IDisposable
    {
        internal const int BlockSize = SimulationSoundBank.SampleRate / 100;
        private const int BlockBytes = BlockSize * sizeof(short);
        internal static Func<SimulationAudioOutput>? AndroidOutputFactory { private get; set; }

        internal static SimulationAudioOutput Open()
        {
            if (OperatingSystem.IsWindows())
            {
                return new WindowsOutput();
            }

            if (OperatingSystem.IsMacOS())
            {
                return new MacOutput();
            }

            if (OperatingSystem.IsAndroid() && AndroidOutputFactory is { } open)
            {
                return open();
            }

            if (OperatingSystem.IsLinux())
            {
                return new PulseOutput();
            }

            const string unavailable = "Simulation audio is unavailable on this platform.";
            throw new InvalidOperationException(unavailable);
        }

        internal abstract void Write(ReadOnlySpan<short> samples, CancellationToken stop);
        public abstract void Dispose();

        private static void Check(int status)
        {
            if (status != 0)
            {
                throw new InvalidOperationException($"The simulation audio device returned error {status}.");
            }
        }

        private static void Wait(AutoResetEvent ready, CancellationToken stop)
        {
            stop.ThrowIfCancellationRequested();
            _ = ready.WaitOne(25);
        }

        private sealed partial class WindowsOutput : SimulationAudioOutput
        {
            private const uint Done = 1;
            private const uint Prepared = 2;
            private readonly AutoResetEvent ready = new(false);
            private readonly Header** headers = (Header**)NativeMemory.AllocZeroed(2, (nuint)sizeof(Header*));
            private readonly nint device;
            private int next;
            private int submitted;

            internal WindowsOutput()
            {
                try
                {
                    WaveFormat format = new()
                    {
                        Format = 1,
                        Channels = 1,
                        Rate = SimulationSoundBank.SampleRate,
                        BytesPerSecond = SimulationSoundBank.SampleRate * sizeof(short),
                        Alignment = sizeof(short),
                        BitsPerSample = 16
                    };
                    Check(waveOutOpen(out device, uint.MaxValue, in format, ready.SafeWaitHandle.DangerousGetHandle(), 0, 0x50000));
                    for (int i = 0; i < 2; i++)
                    {
                        Header* header = headers[i] = (Header*)NativeMemory.AllocZeroed((nuint)sizeof(Header));
                        header->Data = (short*)NativeMemory.Alloc(BlockBytes);
                        header->Length = BlockBytes;
                        Check(waveOutPrepareHeader(device, header, (uint)sizeof(Header)));
                    }
                }
                catch
                {
                    Dispose();
                    throw;
                }
            }

            internal override void Write(ReadOnlySpan<short> samples, CancellationToken stop)
            {
                Header* header = headers[next];
                while (submitted == 2 && (Volatile.Read(ref header->Flags) & Done) == 0)
                {
                    Wait(ready, stop);
                }

                samples.CopyTo(new Span<short>(header->Data, BlockSize));
                Check(waveOutWrite(device, header, (uint)sizeof(Header)));
                submitted = Math.Min(2, submitted + 1);
                next = 1 - next;
            }

            public override void Dispose()
            {
                Release();
                ready.Dispose();
                GC.SuppressFinalize(this);
            }

            ~WindowsOutput()
            {
                Release();
            }

            private void Release()
            {
                if (device != 0)
                {
                    _ = waveOutReset(device);
                }

                for (int i = 0; i < 2; i++)
                {
                    Header* header = headers[i];
                    if (header == null)
                    {
                        continue;
                    }

                    if ((header->Flags & Prepared) != 0)
                    {
                        _ = waveOutUnprepareHeader(device, header, (uint)sizeof(Header));
                    }

                    NativeMemory.Free(header->Data);
                    NativeMemory.Free(header);
                }
                NativeMemory.Free(headers);
                if (device != 0)
                {
                    _ = waveOutClose(device);
                }
            }

            [StructLayout(LayoutKind.Sequential, Pack = 2)]
            private struct WaveFormat
            {
                public ushort Format, Channels;
                public uint Rate, BytesPerSecond;
                public ushort Alignment, BitsPerSample, ExtraSize;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct Header
            {
                public short* Data;
                public uint Length, BytesRecorded;
                public nuint User;
                public uint Flags, Loops;
                public nint Next, Reserved;
            }

            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [LibraryImport("winmm.dll")]
            private static partial int waveOutOpen(out nint device, uint id, in WaveFormat format, nint callback, nint instance, uint flags);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [LibraryImport("winmm.dll")]
            private static partial int waveOutPrepareHeader(nint device, Header* header, uint size);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [LibraryImport("winmm.dll")]
            private static partial int waveOutUnprepareHeader(nint device, Header* header, uint size);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [LibraryImport("winmm.dll")]
            private static partial int waveOutWrite(nint device, Header* header, uint size);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [LibraryImport("winmm.dll")]
            private static partial int waveOutReset(nint device);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [LibraryImport("winmm.dll")]
            private static partial int waveOutClose(nint device);
        }

        private sealed partial class PulseOutput : SimulationAudioOutput
        {
            private const string Library = "libpulse-simple.so.0";
            private readonly nint stream;

            internal PulseOutput()
            {
                SampleSpec format = new() { Format = BitConverter.IsLittleEndian ? 3 : 4, Rate = SimulationSoundBank.SampleRate, Channels = 1 };
                BufferAttributes attributes = new() { Maximum = uint.MaxValue, Length = BlockBytes * 3, Minimum = BlockBytes, FragmentSize = uint.MaxValue };
                stream = pa_simple_new(0, Data.ProductIdentity.Name, 1, 0, "Simulation", in format, 0, in attributes, out int error);
                if (stream == 0)
                {
                    throw new InvalidOperationException($"The simulation could not open a PulseAudio playback stream ({error}).");
                }
            }

            internal override void Write(ReadOnlySpan<short> samples, CancellationToken stop)
            {
                stop.ThrowIfCancellationRequested();
                fixed (short* buffer = samples)
                {
                    if (pa_simple_write(stream, buffer, BlockBytes, out int error) < 0)
                    {
                        Check(error == 0 ? -1 : error);
                    }
                }
            }

            public override void Dispose()
            {
                pa_simple_free(stream);
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct SampleSpec
            {
                public int Format;
                public uint Rate;
                public byte Channels;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct BufferAttributes
            {
                public uint Maximum, Length, Prebuffer, Minimum, FragmentSize;
            }

            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
            private static partial nint pa_simple_new(nint server, string client, int direction, nint device, string stream,
                in SampleSpec format, nint channelMap, in BufferAttributes attributes, out int error);

            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport(Library)]
            private static partial int pa_simple_write(nint stream, short* data, nuint bytes, out int error);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport(Library)]
            private static partial void pa_simple_free(nint stream);
        }

        private sealed partial class MacOutput : SimulationAudioOutput
        {
            private const string Library = "/System/Library/Frameworks/AudioToolbox.framework/AudioToolbox";
            private readonly ConcurrentQueue<nint> buffers = new();
            private readonly AutoResetEvent ready = new(false);
            private readonly OutputCallback callback;
            private readonly nint queue;
            private int submitted;

            internal MacOutput()
            {
                callback = BufferFinished;
                try
                {
                    StreamFormat format = new()
                    {
                        Rate = SimulationSoundBank.SampleRate,
                        Format = 0x6c70636d,
                        Flags = 12,
                        BytesPerPacket = sizeof(short),
                        FramesPerPacket = 1,
                        BytesPerFrame = sizeof(short),
                        Channels = 1,
                        BitsPerChannel = 16
                    };
                    Check(AudioQueueNewOutput(in format, callback, 0, 0, 0, 0, out queue));
                    for (int i = 0; i < 2; i++)
                    {
                        Check(AudioQueueAllocateBuffer(queue, BlockBytes, out nint buffer));
                        buffers.Enqueue(buffer);
                    }
                }
                catch
                {
                    Dispose();
                    throw;
                }
            }

            private void BufferFinished(nint user, nint output, nint buffer)
            {
                buffers.Enqueue(buffer);
                _ = ready.Set();
            }

            internal override void Write(ReadOnlySpan<short> samples, CancellationToken stop)
            {
                nint address;
                while (!buffers.TryDequeue(out address))
                {
                    Wait(ready, stop);
                }

                QueueBuffer* buffer = (QueueBuffer*)address;
                samples.CopyTo(new Span<short>(buffer->Data, BlockSize));
                buffer->Size = BlockBytes;
                Check(AudioQueueEnqueueBuffer(queue, address, 0, 0));
                if (submitted < 2 && ++submitted == 2)
                {
                    Check(AudioQueueStart(queue, 0));
                }
            }

            public override void Dispose()
            {
                if (queue != 0)
                {
                    _ = AudioQueueDispose(queue, true);
                }

                ready.Dispose();
            }

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void OutputCallback(nint user, nint queue, nint buffer);

            [StructLayout(LayoutKind.Sequential)]
            private struct StreamFormat
            {
                public double Rate;
                public uint Format, Flags, BytesPerPacket, FramesPerPacket, BytesPerFrame, Channels, BitsPerChannel, Reserved;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct QueueBuffer
            {
                public uint Capacity;
                public short* Data;
                public uint Size;
            }

            [LibraryImport(Library)]
            private static partial int AudioQueueNewOutput(in StreamFormat format, OutputCallback callback, nint user,
                nint runLoop, nint mode, uint flags, out nint queue);

            [LibraryImport(Library)]
            private static partial int AudioQueueAllocateBuffer(nint queue, uint bytes, out nint buffer);
            [LibraryImport(Library)]
            private static partial int AudioQueueEnqueueBuffer(nint queue, nint buffer, uint count, nint packets);
            [LibraryImport(Library)]
            private static partial int AudioQueueStart(nint queue, nint time);
            [LibraryImport(Library)]
            private static partial int AudioQueueDispose(nint queue, [MarshalAs(UnmanagedType.I1)] bool immediate);
        }
    }
}
