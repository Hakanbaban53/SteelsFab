using System;
using System.IO;
using System.Runtime.InteropServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static partial class MostRecentlyUsedList
    {
        private const uint SHARD_PATHW = 3;

        public static void AddToRecentCategory(string path)
        {
            if (OperatingSystem.IsWindows() && File.Exists(path) && !FileManager.IsObsoleteDrawingPath(path)
                && !string.Equals(Path.GetExtension(path), ".nest", StringComparison.OrdinalIgnoreCase))
            {
                SHAddToRecentDocs(SHARD_PATHW, Path.GetFullPath(path));
            }
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("shell32.dll", StringMarshalling = StringMarshalling.Utf16)]
        private static partial void SHAddToRecentDocs(uint flags, string path);
    }
}
