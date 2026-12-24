using System.IO;
using SteelsCAM.Data.Storage;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Workspace tab preference tests.</summary>
    public sealed class WorkspaceTabPreferenceTests
    {
        /// <summary>Missing or invalid preference falls back to cad.</summary>
        [Fact]
        public void MissingOrInvalidPreferenceFallsBackToCad()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-workspace-tab-");
            try
            {
                string path = Path.Combine(directory.FullName, "missing");
                Assert.Equal(0, WorkspaceTabPreference.Read(path));
                File.WriteAllText(path, "invalid");
                Assert.Equal(0, WorkspaceTabPreference.Read(path));
                File.WriteAllText(path, "99");
                Assert.Equal(2, WorkspaceTabPreference.Read(path));
                File.WriteAllText(path, "-1");
                Assert.Equal(0, WorkspaceTabPreference.Read(path));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Saves and reopens the selected tab atomically.</summary>
        [Fact]
        public void SavesAndReopensTheSelectedTabAtomically()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-workspace-tab-");
            try
            {
                string path = Path.Combine(directory.FullName, "workspace.tab");
                WorkspaceTabPreference.Save(path, 2);
                Assert.Equal(2, WorkspaceTabPreference.Read(path));
                WorkspaceTabPreference.Save(path, 1);
                Assert.Equal("1", File.ReadAllText(path).Trim());
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
