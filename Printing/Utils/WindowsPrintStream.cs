using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Versioning;

namespace SteelsCAM.Printing.Utils
{
    [SupportedOSPlatform("windows")]
    internal sealed class WindowsPrintStream : System.IDisposable
    {
        internal IStream Value { get; }

        internal WindowsPrintStream(byte[] input = null)
        {
            Marshal.ThrowExceptionForHR(CreateStreamOnHGlobal(0, true, out IStream stream));
            Value = stream;
            try
            {
                if (input != null)
                {
                    stream.Write(input, input.Length, 0);
                    stream.Seek(0, (int)System.IO.SeekOrigin.Begin, 0);
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal WindowsPrintStream(string path)
        {
            const uint createAndWrite = 0x1011;
            Marshal.ThrowExceptionForHR(SHCreateStreamOnFileEx(path, createAndWrite, 0, true, null, out IStream stream));
            Value = stream;
        }

        internal unsafe byte[] ToArray()
        {
            Value.Stat(out STATSTG info, 1);
            byte[] bytes = new byte[checked((int)info.cbSize)];
            Value.Seek(0, (int)System.IO.SeekOrigin.Begin, 0);
            int read = 0;
            Value.Read(bytes, bytes.Length, (nint)(&read));
            if (read != bytes.Length)
            {
                throw new System.IO.EndOfStreamException();
            }

            return bytes;
        }

        public void Dispose() => Marshal.ReleaseComObject(Value);

        [DllImport("ole32.dll", ExactSpelling = true)]
        private static extern int CreateStreamOnHGlobal(nint memory, [MarshalAs(UnmanagedType.Bool)] bool freeOnRelease, out IStream stream);

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SHCreateStreamOnFileEx(string path, uint mode, uint attributes,
            [MarshalAs(UnmanagedType.Bool)] bool create, IStream template, out IStream stream);
    }
}
