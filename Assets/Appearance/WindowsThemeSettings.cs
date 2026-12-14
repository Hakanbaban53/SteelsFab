using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using SteelsCAM.Branding;
using Microsoft.Win32;

namespace SteelsCAM.Appearance;

[SupportedOSPlatform("windows")]
internal static class WindowsThemeSettings
{
	private static readonly string PreferenceKey = $@"Software\{ProductBuildMetadata.Get("ApplicationProfileName")}\Appearance";
	private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

	internal static object ReadMode(RegistryKey root = null) => ReadRegistry(PreferenceKey, "Mode", root);

	internal static object ReadSystemMode() => ReadRegistry(PersonalizeKey, "AppsUseLightTheme");

	internal static bool ResolveDark(object mode, object appsUseLightTheme) => mode switch
	{
		"Dark" => true,
		"Light" => false,
		_ => appsUseLightTheme is int value && value == 0
	};

	internal static void SaveMode(string mode, RegistryKey root = null)
	{
		using RegistryKey key = (root ?? Registry.CurrentUser).CreateSubKey(PreferenceKey);
		if (key == null)
		{
			throw new IOException("The appearance preference could not be opened.");
		}
		key.SetValue("Mode", mode, RegistryValueKind.String);
	}

	private static object ReadRegistry(string path, string name, RegistryKey root = null)
	{
		try
		{
			using RegistryKey key = (root ?? Registry.CurrentUser).OpenSubKey(path);
			return key?.GetValue(name);
		}
		catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
		{
			return null;
		}
	}

	internal static void SetCaption(IntPtr handle, bool isDark, int background, int foreground)
	{
		if (handle == IntPtr.Zero)
		{
			return;
		}

		const int useImmersiveDarkMode = 20;
		const int captionColor = 35;
		const int textColor = 36;
		int dark = isDark ? 1 : 0;
		DwmSetWindowAttribute(handle, useImmersiveDarkMode, ref dark, sizeof(int));
		DwmSetWindowAttribute(handle, captionColor, ref background, sizeof(int));
		DwmSetWindowAttribute(handle, textColor, ref foreground, sizeof(int));
	}

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(IntPtr handle, int attribute, ref int value, int size);
}
