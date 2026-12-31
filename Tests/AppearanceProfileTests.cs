using SteelsFab.CadCam;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.Storage;
using System.IO;
using System;
using System.Text.Json;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.ImportExport;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class AppearanceProfileTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void DrawingColorsRoundTripWithExistingProfileFields(bool legacy)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-drawing-colors-");
            try
            {
                string path = Path.Combine(directory.FullName, "AppConfigSetting.xml");
                string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Settings",
                    legacy ? "colors.pb" : "colors.overrides.json");
                File.Copy(fixture, legacy ? path : Path.ChangeExtension(path, ".overrides.json"));

                Configuration configuration = ConfigurationOverrides.Load(path, Configuration.CreateApplicationDefaults);
                DisplayColors palette = new(configuration);
                Assert.Equal(Colors.Snow, palette.BackgroundColor);
                Assert.Equal(Color.FromArgb(128, 18, 52, 86), palette.DrawingColor);
                Assert.Equal(Colors.Blue, palette.SnapPointColor);

                configuration.DrawingColor = Color.FromArgb(0, 86, 52, 18);
                ConfigurationOverrides.Save(path, configuration, Configuration.CreateApplicationDefaults());

                Configuration reloaded = ConfigurationOverrides.Load(path, Configuration.CreateApplicationDefaults);
                Assert.Equal(configuration.DrawingColor, reloaded.DrawingColor);
                Assert.Equal(Colors.Snow, reloaded.BackgroundColor);
                using JsonDocument document = JsonDocument.Parse(File.ReadAllBytes(Path.ChangeExtension(path, ".overrides.json")));
                byte[] stored = System.Text.Encoding.UTF8.GetBytes(document.RootElement.GetProperty("Values").GetProperty("8").GetRawText());
                Assert.Equal("#00563412", DrawingJson.Decode(stored));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void IsolatedProfileThemeRoundTripsAndFallsBackToSystem()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-appearance-profile-");
            try
            {
                string path = Path.Combine(directory.FullName, "appearance.mode");
                Assert.Equal(AppThemeMode.System, AppTheme.ReadMode(path, hasProfileOverride: true));

                AppTheme.SaveMode(path, AppThemeMode.Dark, hasProfileOverride: true);
                Assert.Equal(AppThemeMode.Dark, AppTheme.ReadMode(path, hasProfileOverride: true));
                AppTheme.SaveMode(path, AppThemeMode.Light, hasProfileOverride: true);
                Assert.Equal(AppThemeMode.Light, AppTheme.ReadMode(path, hasProfileOverride: true));

                File.WriteAllText(path, "unrecognized");
                Assert.Equal(AppThemeMode.System, AppTheme.ReadMode(path, hasProfileOverride: true));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
