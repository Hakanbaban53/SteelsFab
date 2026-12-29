using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using SteelsFab.Appearance;
using SteelsFab.Data;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam
{
    /// <summary>Whether the application follows the system appearance or a chosen one.</summary>
    public enum AppThemeMode
    {
        /// <summary>Follow the operating system.</summary>
        System,
        /// <summary>Always light.</summary>
        Light,
        /// <summary>Always dark.</summary>
        Dark
    }

    /// <summary>The appearance shared by the application windows.</summary>
    public static partial class AppTheme
    {
        private static Application? application;
        private static ResourceDictionary? palette;
        private static readonly IBrush darkStudio = CreateStudio(dark: true);
        private static readonly IBrush lightStudio = CreateStudio(dark: false);

        /// <summary>Raised after the mode or the resulting theme changes.</summary>
        public static event EventHandler? Changed;
        /// <summary>The chosen appearance mode.</summary>
        public static AppThemeMode Mode { get; private set; }
        /// <summary>Whether the theme in effect is dark.</summary>
        public static bool IsDark { get; private set; }

        /// <summary>Reads the saved appearance mode.</summary>
        public static AppThemeMode ReadMode()
        {
            return ReadMode(UserSettingsPaths.ThemePreference, ApplicationPaths.HasProfileOverride);
        }

        internal static AppThemeMode ReadMode(string path, bool hasProfileOverride)
        {
            if (OperatingSystem.IsWindows() && !hasProfileOverride)
            {
                return ParseMode(WindowsThemeSettings.ReadMode());
            }

            try
            {
                using StreamReader reader = new(AtomicUserFile.OpenRead(path));
                return ParseMode(reader.ReadToEnd().Trim());
            }
            catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
            {
                return AppThemeMode.System;
            }
        }

        private static AppThemeMode ParseMode(object? value)
        {
            return value switch
            {
                "Light" => AppThemeMode.Light,
                "Dark" => AppThemeMode.Dark,
                _ => AppThemeMode.System
            };
        }

        internal static void SaveMode(string path, AppThemeMode mode, bool hasProfileOverride)
        {
            if (OperatingSystem.IsWindows() && !hasProfileOverride)
            {
                WindowsThemeSettings.SaveMode(mode.ToString());
                return;
            }

            AtomicUserFile.Update(path, () => AtomicUserFile.Replace(path, stream =>
            {
                using StreamWriter writer = new(stream, leaveOpen: true);
                writer.WriteLine(mode);
            }));
        }

        internal static void Initialize(Application app)
        {
            application = app;
            Mode = ReadMode();
            app.RequestedThemeVariant = GetRequestedVariant(Mode);
            app.ActualThemeVariantChanged += OnThemeChanged;
            OnThemeChanged(null, EventArgs.Empty);
        }

        internal static void Shutdown()
        {
            if (application == null)
            {
                return;
            }

            application.ActualThemeVariantChanged -= OnThemeChanged;
            if (palette != null)
            {
                _ = application.Resources.MergedDictionaries.Remove(palette);
            }
            application = null;
            palette = null;
        }

        internal static void Select(AppThemeMode mode)
        {
            if (Mode == mode)
            {
                return;
            }

            SaveMode(UserSettingsPaths.ThemePreference, mode, ApplicationPaths.HasProfileOverride);

            Mode = mode;
            if (application != null)
            {
                application.RequestedThemeVariant = GetRequestedVariant(mode);
            }
        }

        internal static ThemeVariant GetRequestedVariant(AppThemeMode mode)
        {
            return mode switch
            {
                AppThemeMode.Light => ThemeVariant.Light,
                AppThemeMode.Dark => ThemeVariant.Dark,
                AppThemeMode.System or _ => ThemeVariant.Default
            };
        }

        internal static void ApplyResources(Control control)
        {
            ResourceDictionary resources = palette ?? CreatePalette(IsDark);
            foreach (KeyValuePair<object, object?> resource in resources)
            {
                control.Resources[resource.Key] = resource.Value;
            }
        }

        private static ResourceDictionary CreatePalette(bool dark)
        {
            ResourceDictionary resources = [];
            foreach ((string key, uint color) in new ThemeColors(dark).GetResources())
            {
                resources[key] = new ImmutableSolidColorBrush(Color.FromUInt32(0xff000000u | color));
            }

            resources["ThemeStudio"] = StudioBrush(dark);
            return resources;
        }

        /// <summary>The backdrop of a 3D view. It reaches the edge color at every side, so the panels next to it stand out.</summary>
        internal static IBrush StudioBrush(bool dark)
        {
            return dark ? darkStudio : lightStudio;
        }

        private static ImmutableRadialGradientBrush CreateStudio(bool dark)
        {
            ThemeColors colors = new(dark);
            return new ImmutableRadialGradientBrush(
            [
                new ImmutableGradientStop(0, Color.FromUInt32(0xff000000u | colors.StudioCenter)),
                new ImmutableGradientStop(1, Color.FromUInt32(0xff000000u | colors.StudioEdge))
            ], radiusX: new RelativeScalar(0.55, RelativeUnit.Relative), radiusY: new RelativeScalar(0.55, RelativeUnit.Relative));
        }

        private static void OnThemeChanged(object? sender, EventArgs args)
        {
            if (application is not { } app)
            {
                return;
            }

            bool dark = app.ActualThemeVariant == ThemeVariant.Dark;
            if (palette != null && IsDark == dark)
            {
                return;
            }

            ResourceDictionary next = CreatePalette(dark);
            IList<IResourceProvider> dictionaries = app.Resources.MergedDictionaries;
            if (palette == null)
            {
                dictionaries.Add(next);
            }
            else
            {
                dictionaries[dictionaries.IndexOf(palette)] = next;
            }

            palette = next;
            IsDark = dark;
            Changed?.Invoke(null, EventArgs.Empty);
        }
    }
}
