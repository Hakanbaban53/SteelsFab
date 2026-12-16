using System.IO;
using SteelsCAM.CadCam;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class PlatformDirectoryTests
{
    [Fact]
    public void NestedJobDirectoryCreatesAnExplicitPathAndFallsBackWhenItCannotUseThePath()
    {
        var directory = Directory.CreateTempSubdirectory("steelscam-job-folder-");
        try
        {
            string output = Path.Combine(directory.FullName, "jobs");
            Assert.Equal(output, ApplicationExtensions.NestedJobsDirectory(output));
            Assert.True(Directory.Exists(output));

            string file = Path.Combine(directory.FullName, "not-a-directory");
            File.WriteAllText(file, "fixture");
            string fallback = ApplicationExtensions.NestedJobsDirectory(file);
            Assert.Equal(fallback, ApplicationExtensions.NestedJobsDirectory(string.Empty));
            Assert.True(Directory.Exists(fallback));
            Assert.Equal("fixture", File.ReadAllText(file));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
