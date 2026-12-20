using System;
using System.IO;

namespace SteelsCAM.Data.Storage
{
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
        public static string ThemePreference => Path.Combine(ApplicationPaths.ProfileRoot, "appearance.mode");
        public static string SceneRenderingPreference => Path.Combine(ApplicationPaths.ProfileRoot, "rendering3d.mode");
        public static string WorkspaceTabPreference => Path.Combine(ApplicationPaths.ProfileRoot, "workspace.tab");
        public static string LegacyConsumableCosts => Path.Combine(ApplicationPaths.ProfileDataDirectory, "ConsumableCosts.xml");
        public static string LegacySheetStock => Path.Combine(ApplicationPaths.CreateProfileDataDirectory(), "StockManagment.xml");

        public static string LegacyConfiguration(SettingsProfile profile)
        {
            return Path.Combine(ApplicationPaths.ProfileRoot, profile switch
            {
                SettingsProfile.Application => "AppConfigSetting.xml",
                SettingsProfile.Cad => "CadConfigSetting.xml",
                SettingsProfile.Cam => "CamConfigSetting.xml",
                SettingsProfile.Pipe => "PipeConfigSetting.xml",
                SettingsProfile.Simulator => "SimulatorConfigSetting.xml",
                _ => throw new ArgumentOutOfRangeException(nameof(profile))
            });
        }
    }
}
