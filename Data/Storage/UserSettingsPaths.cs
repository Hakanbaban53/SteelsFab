using System;
using System.IO;

namespace SteelsCAM.Data.Storage;

public enum SettingsProfile
{
    Application,
    Cad,
    Cam,
    Pipe,
    Simulator
}

public static class UserSettingsPaths
{
    public static string ProfileRoot { get; } = GetProfileRoot();

    public static string MaterialDirectory => Path.Combine(ProfileRoot, "Materials");
    public static string LegacyConsumableCosts => Path.Combine(ProfileRoot, "Data", "ConsumableCosts.xml");

    public static string LegacyConfiguration(SettingsProfile profile) => Path.Combine(ProfileRoot, profile switch
    {
        SettingsProfile.Application => "AppConfigSetting.xml",
        SettingsProfile.Cad => "CadConfigSetting.xml",
        SettingsProfile.Cam => "CamConfigSetting.xml",
        SettingsProfile.Pipe => "PipeConfigSetting.xml",
        SettingsProfile.Simulator => "SimulatorConfigSetting.xml",
        _ => throw new ArgumentOutOfRangeException(nameof(profile))
    });

    private static string GetProfileRoot()
    {
        string isolatedProfile = Environment.GetEnvironmentVariable("STEELSCAM_PROFILE_ROOT");
        return string.IsNullOrWhiteSpace(isolatedProfile)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ProductIdentity.ProfileName, "Profile")
            : Path.GetFullPath(isolatedProfile);
    }
}
