using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.Storage;
using System.IO;
using Avalonia.Media;
using ProtoBuf;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Appearance profile tests.</summary>
    public sealed class AppearanceProfileTests
    {
        /// <summary>Drawing colors round trip with existing profile fields.</summary>
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void DrawingColorsRoundTripWithExistingProfileFields(bool legacy)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-drawing-colors-");
            try
            {
                string path = Path.Combine(directory.FullName, "AppConfigSetting.xml");
                LegacyDrawingColors oldSettings = new()
                {
                    Background = "Snow",
                    Drawing = "#80123456"
                };
                if (legacy)
                {
                    using FileStream output = File.Create(path);
                    output.Write("PB"u8);
                    Serializer.Serialize(output, oldSettings);
                }
                else
                {
                    ConfigurationOverrides.Save(path, oldSettings, new LegacyDrawingColors());
                }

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
                LegacyDrawingColors legacyView = ConfigurationOverrides.Load(path, () => new LegacyDrawingColors());
                Assert.Equal("#00563412", legacyView.Drawing);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [ProtoContract]
        private sealed class LegacyDrawingColors
        {
            [ProtoMember(7)] public string Background { get; set; } = null!;
            [ProtoMember(8)] public string Drawing { get; set; } = null!;
        }

        /// <summary>Isolated profile theme round trips and falls back to system.</summary>
        [Fact]
        public void IsolatedProfileThemeRoundTripsAndFallsBackToSystem()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-appearance-profile-");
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
