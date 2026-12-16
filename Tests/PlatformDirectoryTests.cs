using System.IO;
using SteelsCAM.Data;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class PlatformDirectoryTests
{
    [Theory]
    [InlineData("DXF")]
    [InlineData("GCode")]
    [InlineData("ESSI")]
    public void DefaultExportDirectoryUsesTheUserProfile(string format)
    {
        Assert.Equal(Path.Combine(ApplicationPaths.ProfileRoot, "Temp", format),
            ApplicationPaths.DefaultOutputDirectory(format));
    }

    [Fact]
    public void OutputDirectoryCreatesAnExplicitPathAndFallsBackWhenItCannotUseThePath()
    {
        var directory = Directory.CreateTempSubdirectory("steelscam-job-folder-");
        try
        {
            string output = Path.Combine(directory.FullName, "jobs");
            Assert.Equal(output, ApplicationPaths.EnsureUserDirectory(output));
            Assert.True(Directory.Exists(output));

            string file = Path.Combine(directory.FullName, "not-a-directory");
            File.WriteAllText(file, "fixture");
            string fallback = ApplicationPaths.EnsureUserDirectory(file);
            Assert.Equal(fallback, ApplicationPaths.EnsureUserDirectory(string.Empty));
            Assert.True(Directory.Exists(fallback));
            Assert.Equal("fixture", File.ReadAllText(file));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
