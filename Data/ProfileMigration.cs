using System;
using System.IO;

namespace SteelsFab.Data
{
    /// <summary>Brings the settings saved under the earlier product name to the current one.</summary>
    internal static class ProfileMigration
    {
        /// <summary>
        /// Returns the product directory to use. The original is copied and left in place, because saved jobs
        /// hold absolute paths into it. It stays in use if the copy fails.
        /// </summary>
        internal static string Adopt(string original, string current)
        {
            if (Directory.Exists(current) || !Directory.Exists(original))
            {
                return current;
            }

            // The copy is moved into place only when complete, so an interrupted one is never read.
            string staging = current + "." + Guid.NewGuid().ToString("N");
            try
            {
                Copy(new DirectoryInfo(original), staging, string.Empty);
                Directory.Move(staging, current);
                return current;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Nothing is logged here: the log directory is inside the directory being resolved.
                if (Directory.Exists(staging))
                {
                    Directory.Delete(staging, recursive: true);
                }

                return Directory.Exists(current) ? current : original;
            }
        }

        private static void Copy(DirectoryInfo source, string destination, string relative)
        {
            _ = Directory.CreateDirectory(destination);
            foreach (FileInfo file in source.EnumerateFiles())
            {
                _ = file.CopyTo(Path.Combine(destination, file.Name));
            }

            foreach (DirectoryInfo directory in source.EnumerateDirectories())
            {
                string name = Path.Combine(relative, directory.Name);
                // Temporary files and per-instance working directories belong to sessions that have ended.
                if (name != Path.Combine("Profile", "Temp") && name != Path.Combine("Profile", "BaseRoot"))
                {
                    Copy(directory, Path.Combine(destination, directory.Name), name);
                }
            }
        }
    }
}
