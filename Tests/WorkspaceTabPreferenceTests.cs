using System.IO;
using SteelsFab.Data.Storage;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class WorkspaceTabPreferenceTests
    {
        [Fact]
        public void MissingOrInvalidPreferenceFallsBackToCad()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-workspace-tab-");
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

        [Fact]
        public void SavesAndReopensTheSelectedTabAtomically()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-workspace-tab-");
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
