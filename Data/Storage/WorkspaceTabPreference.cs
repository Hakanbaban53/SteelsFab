using System;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace SteelsCAM.Data.Storage
{
    public static class WorkspaceTabPreference
    {
        private const int FirstTab = 0;
        private const int LastTab = 2;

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
