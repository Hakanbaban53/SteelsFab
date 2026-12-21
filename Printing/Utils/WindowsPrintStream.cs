using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Versioning;

namespace SteelsCAM.Printing.Utils
{
    [SupportedOSPlatform("windows")]
    internal sealed partial class WindowsPrintStream : IDisposable
    {
        internal nint Pointer { get; private set; }
        internal IStream Value { get; }

        private WindowsPrintStream(nint streamPointer)
        {
            Pointer = streamPointer;
            try
            {
                Value = (IStream)Marshal.GetObjectForIUnknown(Pointer);
            }
            catch
            {
                _ = Marshal.Release(Pointer);
                throw;
            }
        }

        internal WindowsPrintStream(byte[]? input = null) : this(OpenMemoryStream())
        {
            try
            {
                if (input is not null)
                {
                    Value.Write(input, input.Length, 0);
                    Value.Seek(0, (int)SeekOrigin.Begin, 0);
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal WindowsPrintStream(string path) : this(OpenFileStream(path))
        {
        }

        private static nint OpenMemoryStream()
        {
            Marshal.ThrowExceptionForHR(CreateStreamOnHGlobal(0, true, out nint stream));
            return stream;
        }

        private static nint OpenFileStream(string path)
        {
            const uint createAndWrite = 0x1011;
            Marshal.ThrowExceptionForHR(SHCreateStreamOnFileEx(path, createAndWrite, 0, true, 0, out nint stream));
            return stream;
        }

        internal unsafe byte[] ToArray()
        {
            Value.Stat(out STATSTG info, 1);
            byte[] bytes = new byte[checked((int)info.cbSize)];
            Value.Seek(0, (int)SeekOrigin.Begin, 0);
            int read = 0;
            Value.Read(bytes, bytes.Length, (nint)(&read));
            return read != bytes.Length ? throw new EndOfStreamException() : bytes;
        }

        public void Dispose()
        {
            if (Pointer != 0)
            {
                try
                {
                    _ = Marshal.ReleaseComObject(Value);
                }
                finally
                {
                    _ = Marshal.Release(Pointer);
                    Pointer = 0;
                }
            }
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("ole32.dll")]
        private static partial int CreateStreamOnHGlobal(nint memory, [MarshalAs(UnmanagedType.Bool)] bool freeOnRelease, out nint stream);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("shlwapi.dll", StringMarshalling = StringMarshalling.Utf16)]
        private static partial int SHCreateStreamOnFileEx(string path, uint mode, uint attributes,
            [MarshalAs(UnmanagedType.Bool)] bool create, nint template, out nint stream);
    }
}
