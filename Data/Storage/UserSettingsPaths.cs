using System;
using System.IO;

namespace SteelsFab.Data.Storage
{
    /// <summary>Identifies the application or workspace that owns a settings file.</summary>
    public enum SettingsProfile
    {
        /// <summary>Settings shared by the application.</summary>
        Application,
        /// <summary>Settings for the CAD workspace.</summary>
        Cad,
        /// <summary>Settings for the CAM workspace.</summary>
        Cam,
        /// <summary>Settings for the pipe development workspace.</summary>
        Pipe,
        /// <summary>Settings used by the standalone simulator.</summary>
        Simulator
    }

    /// <summary>Resolves the profile paths used by persistent user settings.</summary>
    public static class UserSettingsPaths
    {
        /// <summary>Gets the path to the saved theme preference.</summary>
        public static string ThemePreference => Path.Combine(ApplicationPaths.ProfileRoot, "appearance.mode");
        /// <summary>Gets the path to the saved 3D rendering preference.</summary>
        public static string SceneRenderingPreference => Path.Combine(ApplicationPaths.ProfileRoot, "rendering3d.mode");
        /// <summary>Gets the path to the saved workspace tab.</summary>
        public static string WorkspaceTabPreference => Path.Combine(ApplicationPaths.ProfileRoot, "workspace.tab");
        /// <summary>Gets the path to the saved update preference.</summary>
        public static string UpdatePreference => Path.Combine(ApplicationPaths.ProfileRoot, "updates.json");
        /// <summary>Gets the path used by the legacy consumable cost file.</summary>
        public static string LegacyConsumableCosts => Path.Combine(ApplicationPaths.ProfileDataDirectory, "ConsumableCosts.xml");
        /// <summary>Gets the path used by the legacy sheet stock file.</summary>
        public static string LegacySheetStock => Path.Combine(ApplicationPaths.CreateProfileDataDirectory(), "StockManagment.xml");

        /// <summary>Gets the legacy configuration path for the specified profile.</summary>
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
