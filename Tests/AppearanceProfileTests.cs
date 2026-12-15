using System.IO;
using SteelsCAM.CadCam;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class AppearanceProfileTests
{
    [Fact]
    public void ThemePreferenceRoundTripsAndFallsBackToSystem()
    {
        var directory = Directory.CreateTempSubdirectory("steelscam-appearance-profile-");
        try
        {
            string path = Path.Combine(directory.FullName, "appearance.mode");
            Assert.Equal(AppThemeMode.System, AppTheme.ReadMode(path));

            AppTheme.SaveMode(path, AppThemeMode.Dark);
            Assert.Equal(AppThemeMode.Dark, AppTheme.ReadMode(path));
            AppTheme.SaveMode(path, AppThemeMode.Light);
            Assert.Equal(AppThemeMode.Light, AppTheme.ReadMode(path));

            File.WriteAllText(path, "unrecognized");
            Assert.Equal(AppThemeMode.System, AppTheme.ReadMode(path));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
