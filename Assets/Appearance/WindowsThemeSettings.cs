using System;
using System.IO;
using System.Runtime.Versioning;
using System.Security;
using SteelsCAM.Branding;
using Microsoft.Win32;

namespace SteelsCAM.Appearance
{
    [SupportedOSPlatform("windows")]
    internal static class WindowsThemeSettings
    {
        private static readonly string PreferenceKey = $@"Software\{ProductBuildMetadata.Get("ApplicationProfileName")}\Appearance";

        internal static object ReadMode()
        {
            try
            {
                using RegistryKey key = Registry.CurrentUser.OpenSubKey(PreferenceKey);
                return key?.GetValue("Mode");
            }
            catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
            {
                return null;
            }
        }

        internal static void SaveMode(string mode)
        {
            using RegistryKey key = Registry.CurrentUser.CreateSubKey(PreferenceKey);
            if (key == null)
            {
                throw new IOException("The appearance preference could not be opened.");
            }

            key.SetValue("Mode", mode, RegistryValueKind.String);
        }
    }
}
