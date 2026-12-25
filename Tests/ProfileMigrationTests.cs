using System.IO;
using SteelsFab.Data;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class ProfileMigrationTests
    {
        [Fact]
        public void CopiesTheEarlierProfileAndLeavesItInPlace()
        {
            DirectoryInfo root = Directory.CreateTempSubdirectory("steelsfab-profile-");
            try
            {
                string original = Path.Combine(root.FullName, "original");
                string current = Path.Combine(root.FullName, "current");
                Write(original, "SETTINGS", "print.xml");
                Write(original, "Profile", "workspace.tab");
                Write(original, "Profile", "ImportedParts", "part.dxf");
                Write(original, "Profile", "Temp", "log.txt");
                Write(original, "Profile", "BaseRoot", "instance", "sheet.cca");

                Assert.Equal(current, ProfileMigration.Adopt(original, current));

                Assert.True(File.Exists(Path.Combine(current, "SETTINGS", "print.xml")));
                Assert.True(File.Exists(Path.Combine(current, "Profile", "workspace.tab")));
                Assert.True(File.Exists(Path.Combine(current, "Profile", "ImportedParts", "part.dxf")));
                Assert.False(Directory.Exists(Path.Combine(current, "Profile", "Temp")));
                Assert.False(Directory.Exists(Path.Combine(current, "Profile", "BaseRoot")));
                Assert.True(File.Exists(Path.Combine(original, "Profile", "ImportedParts", "part.dxf")));
                Assert.Equal(2, root.GetDirectories().Length);
            }
            finally
            {
                root.Delete(recursive: true);
            }
        }

        [Fact]
        public void KeepsAnExistingCurrentProfile()
        {
            DirectoryInfo root = Directory.CreateTempSubdirectory("steelsfab-profile-");
            try
            {
                string original = Path.Combine(root.FullName, "original");
                string current = Path.Combine(root.FullName, "current");
                Write(original, "Profile", "workspace.tab");
                Write(current, "Profile", "appearance.mode");

                Assert.Equal(current, ProfileMigration.Adopt(original, current));

                Assert.False(File.Exists(Path.Combine(current, "Profile", "workspace.tab")));
            }
            finally
            {
                root.Delete(recursive: true);
            }
        }

        [Fact]
        public void CreatesNothingWithoutAnEarlierProfile()
        {
            DirectoryInfo root = Directory.CreateTempSubdirectory("steelsfab-profile-");
            try
            {
                string current = Path.Combine(root.FullName, "current");

                Assert.Equal(current, ProfileMigration.Adopt(Path.Combine(root.FullName, "original"), current));

                Assert.Empty(root.GetDirectories());
            }
            finally
            {
                root.Delete(recursive: true);
            }
        }

        private static void Write(params string[] parts)
        {
            string path = Path.Combine(parts);
            _ = Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "value");
        }
    }
}
