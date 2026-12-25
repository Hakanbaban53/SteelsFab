using System;
using System.IO;
using System.Runtime.Versioning;
using System.Security;
using SteelsFab.Branding;
using Microsoft.Win32;

namespace SteelsFab.Appearance
{
    [SupportedOSPlatform("windows")]
    internal static class WindowsThemeSettings
    {
        private static readonly string PreferenceKey = $@"Software\{ProductBuildMetadata.Get("ApplicationProfileName")}\Appearance";
        // The choice saved while the product was called SteelsCAM applies until a new one is saved.
        private const string OriginalPreferenceKey = @"Software\SteelsCAM\Appearance";

        internal static object? ReadMode()
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(PreferenceKey)
                    ?? Registry.CurrentUser.OpenSubKey(OriginalPreferenceKey);
                return key?.GetValue("Mode");
            }
            catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
            {
                return null;
            }
        }

        internal static void SaveMode(string mode)
        {
            using RegistryKey key = Registry.CurrentUser.CreateSubKey(PreferenceKey) ?? throw new IOException("The appearance preference could not be opened.");
            key.SetValue("Mode", mode, RegistryValueKind.String);
        }
    }
}
