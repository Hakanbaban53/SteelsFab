using System;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace SteelsFab.Data.Storage
{
    /// <summary>Persists the workspace tab selected on application exit.</summary>
    public static class WorkspaceTabPreference
    {
        private const int FirstTab = 0;
        private const int LastTab = 2;

        /// <summary>Reads the saved workspace tab index, if a preference exists.</summary>
        public static int Read()
        {
            return Read(UserSettingsPaths.WorkspaceTabPreference);
        }

        internal static int Read(string path)
        {
            try
            {
                using StreamReader reader = new(AtomicUserFile.OpenRead(path));
                return Normalize(int.TryParse(reader.ReadToEnd().Trim(), out int selected) ? selected : FirstTab);
            }
            catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
            {
                return FirstTab;
            }
            catch (Exception error) when (error is IOException or SecurityException or UnauthorizedAccessException)
            {
                Trace.TraceWarning($"Unable to read the workspace tab preference: {error.Message}");
                return FirstTab;
            }
        }

        /// <summary>Saves the selected workspace tab index.</summary>
        public static void Save(int selectedTab)
        {
            Save(UserSettingsPaths.WorkspaceTabPreference, selectedTab);
        }

        internal static void Save(string path, int selectedTab)
        {
            AtomicUserFile.Update(path, () => AtomicUserFile.Replace(path, stream =>
            {
                using StreamWriter writer = new(stream, leaveOpen: true);
                writer.WriteLine(Normalize(selectedTab));
            }));
        }

        private static int Normalize(int selectedTab)
        {
            return Math.Clamp(selectedTab, FirstTab, LastTab);
        }
    }
}
