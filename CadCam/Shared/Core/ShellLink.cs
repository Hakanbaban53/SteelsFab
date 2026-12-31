using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Versioning;

namespace SteelsFab.CadCam.Shared.Core
{
    /// <summary>Reads the shell's resolved target without the runtime COM binder.</summary>
    [SupportedOSPlatform("windows")]
    internal static unsafe partial class ShellLink
    {
        private static readonly Guid ClassId = new("00021401-0000-0000-C000-000000000046");
        private static readonly Guid InterfaceId = new("000214F9-0000-0000-C000-000000000046");

        internal static string ReadTarget(string path)
        {
            Marshal.ThrowExceptionForHR(CoCreateInstance(ClassId, IntPtr.Zero, 1, InterfaceId, out IntPtr instance));
            try
            {
                IShellLinkW link = ComInterfaceMarshaller<IShellLinkW>.ConvertToManaged((void*)instance)
                    ?? throw new InvalidOperationException("The shell link could not be opened.");
                ((IPersistFile)link).Load(path, 0);
                char[] target = new char[32768];
                fixed (char* buffer = target)
                {
                    link.GetPath(buffer, target.Length, IntPtr.Zero, 0);
                    return new string(buffer);
                }
            }
            finally
            {
                // ConvertToManaged owns a separate reference through ComWrappers.
                _ = Marshal.Release(instance);
            }
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("ole32.dll")]
        private static partial int CoCreateInstance(in Guid classId, IntPtr outer, uint context, in Guid interfaceId, out IntPtr instance);

        // Only the prefix of each imported COM vtable used by the reader is needed.
        [GeneratedComInterface]
        [Guid("000214F9-0000-0000-C000-000000000046")]
        internal partial interface IShellLinkW
        {
            void GetPath(char* path, int maxPath, IntPtr findData, uint flags);
        }

        [GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
        [Guid("0000010B-0000-0000-C000-000000000046")]
        internal partial interface IPersistFile
        {
            void GetClassId(out Guid classId);
            [PreserveSig]
            int IsDirty();
            void Load(string path, uint mode);
        }
    }
}
