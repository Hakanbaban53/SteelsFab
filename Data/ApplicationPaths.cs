using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsFab.Data.CommonHelpers;

namespace SteelsFab.Data
{
    /// <summary>Resolves installation, profile, and per-instance file locations.</summary>
    public static class ApplicationPaths
    {
        private const string GalleryName = "MyGallery";
        private const string TempName = "Temp";
        private static readonly string? profileOverride = Environment.GetEnvironmentVariable("STEELSFAB_PROFILE_ROOT");
        private static readonly string localProductDirectory = ResolveLocalProductDirectory();
        private static readonly object instanceLock = new();
        private static string? instanceDirectory;

        /// <summary>Reports whether the application was given an explicit profile directory.</summary>
        public static bool HasProfileOverride { get; } = !string.IsNullOrWhiteSpace(profileOverride);
        /// <summary>Gets the absolute path to the active profile.</summary>
        public static string ProfileRoot { get; } = Path.GetFullPath(string.IsNullOrWhiteSpace(profileOverride)
            ? Path.Combine(localProductDirectory, "Profile") : profileOverride);

        /// <summary>Gets the directory containing the running application.</summary>
        public static string InstallationDirectory => AppContext.BaseDirectory;
        /// <summary>Gets the path to the packaged simulator executable.</summary>
        public static string SimulatorExecutable => Path.Combine(InstallationDirectory, "Simulator", ProductIdentity.SimulatorExecutable);
        /// <summary>Gets the directory containing the standard part catalog.</summary>
        public static string StandardPartsDirectory => Path.Combine(
            OperatingSystem.IsAndroid() ? ProfileRoot : InstallationDirectory, "StandardParts");
        /// <summary>Gets the directory containing standard part thumbnails.</summary>
        public static string StandardPartImagesDirectory => Path.Combine(StandardPartsDirectory, "ImageStandardPart");
        /// <summary>Gets the path to the report logo shipped with the application.</summary>
        public static string ReportLogo => Path.Combine(
            OperatingSystem.IsAndroid() ? ProfileRoot : InstallationDirectory, "Images", "logo-128.png");
        /// <summary>Gets the path to Windows Installer.</summary>
        public static string WindowsInstallerExecutable => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "msiexec.exe");
        /// <summary>Gets the gallery location expected by the legacy uninstaller.</summary>
        public static string LegacyUninstallGalleryDirectory => Path.GetFullPath(GalleryName);

        /// <summary>Gets the legacy gallery if present, or the gallery directory in the current profile.</summary>
        public static string MyGalleryDirectory
        {
            get
            {
                string legacy = Path.Combine(InstallationDirectory, GalleryName);
                return Directory.Exists(legacy) ? legacy : Path.Combine(ProfileRoot, GalleryName);
            }
        }

        /// <summary>Gets the profile directory used for application settings.</summary>
        public static string ProfileDataDirectory => Path.Combine(ProfileRoot, "Data");
        /// <summary>Gets the profile directory for application logs.</summary>
        public static string LogsDirectory => Path.Combine(ProfileRoot, TempName, "Logs");
        /// <summary>Gets the profile directory for material catalog overrides.</summary>
        public static string MaterialDirectory => Path.Combine(ProfileRoot, "Materials");
        /// <summary>Creates and returns the directory for print settings.</summary>
        public static string PrintSettingsDirectory => Directory.CreateDirectory(Path.Combine(
            HasProfileOverride ? ProfileRoot : localProductDirectory, "SETTINGS")).FullName;
        /// <summary>Creates and returns the profile directory for report data.</summary>
        public static string ReportDataDirectory => CreateProfileDirectory("PdfReportData");
        /// <summary>Creates and returns the profile directory for sheet stock.</summary>
        public static string SheetStockDirectory => CreateProfileDirectory("SheetStockHolding");
        /// <summary>Creates and returns the profile directory for temporary simulation jobs.</summary>
        public static string SimulationDirectory => CreateProfileDirectory(TempName, "Simulation");
        /// <summary>Creates and returns the temporary directory for a sheet stock operation.</summary>
        public static string TempSheetStocksDirectory(string name)
        {
            return CreateProfileDirectory(TempName, name);
        }

        /// <summary>Creates and returns the application settings directory.</summary>
        public static string CreateProfileDataDirectory()
        {
            return Directory.CreateDirectory(ProfileDataDirectory).FullName;
        }

        /// <summary>Creates and returns the log directory.</summary>
        public static string CreateLogsDirectory()
        {
            return Directory.CreateDirectory(LogsDirectory).FullName;
        }

        /// <summary>Gets the default output path for a feature without creating it.</summary>
        public static string DefaultOutputDirectory(string name)
        {
            return Path.Combine(ProfileRoot, TempName, name);
        }

        private static string InstancesRoot => Path.Combine(ProfileRoot, "BaseRoot");
        /// <summary>Creates and returns the working directory for multi-sheet jobs.</summary>
        public static string MultiSheetDirectory => CreateInstanceDirectory("MultiSheet");
        /// <summary>Creates and returns the working directory for grouped parts.</summary>
        public static string GroupPartsDirectory => CreateInstanceDirectory(TempName, "GroupParts");
        /// <summary>Creates and returns the staging directory for standard parts.</summary>
        public static string TempStandardPartsDirectory => CreateInstanceDirectory(TempName, "StandardPart");
        /// <summary>Creates and returns the staging directory for part previews.</summary>
        public static string TempPreviewImagesDirectory => CreateInstanceDirectory(TempName, "PartPreviewImages");

        /// <summary>Gets the working directory assigned to this application instance.</summary>
        public static string InstanceDirectory
        {
            get
            {
                lock (instanceLock)
                {
                    if (instanceDirectory is null || !Directory.Exists(instanceDirectory))
                    {
                        instanceDirectory = Directory.CreateDirectory(Path.Combine(InstancesRoot, ProductIdentity.Name + Guid.NewGuid())).FullName;
                    }

                    return instanceDirectory;
                }
            }
        }

        /// <summary>Gets the existing desktop or home directory, with the profile as a fallback.</summary>
        public static string DefaultUserDirectory()
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            if (Directory.Exists(desktop))
            {
                return desktop;
            }

            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return Directory.Exists(home) ? home : Directory.CreateDirectory(ProfileRoot).FullName;
        }

        /// <summary>Creates the requested user directory or returns the platform default if creation fails.</summary>
        public static string EnsureUserDirectory(string? directory)
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                return DefaultUserDirectory();
            }

            try
            {
                _ = Directory.CreateDirectory(directory);
                return directory;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                return DefaultUserDirectory();
            }
        }

        /// <summary>Finds the owning instance name for a file staged under an instance Temp directory.</summary>
        public static string? InstanceNameForTemporaryFile(string? path)
        {
            if (string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path))
            {
                return null;
            }

            string relative = Path.GetRelativePath(InstancesRoot, path);
            string[] parts = relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return !Path.IsPathRooted(relative) && parts.Length >= 3 && parts[0] != ".." &&
                string.Equals(parts[1], TempName, comparison) ? parts[0] : null;
        }

        /// <summary>Removes instance directories whose application has exited and whose files are no longer retained.</summary>
        public static void DeleteUnusedInstanceDirectories(IReadOnlySet<string> retainedInstances)
        {
            ArgumentNullException.ThrowIfNull(retainedInstances);

            if (!Directory.Exists(instanceDirectory))
            {
                return;
            }

            foreach (string directory in Directory.EnumerateDirectories(InstancesRoot))
            {
                string name = Path.GetFileName(directory);
                if (retainedInstances.Contains(name))
                {
                    continue;
                }

                try
                {
                    if (Mutex.TryOpenExisting(name, out Mutex? mutex))
                    {
                        mutex.Dispose();
                    }
                    else
                    {
                        Directory.Delete(directory, recursive: true);
                    }
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or WaitHandleCannotBeOpenedException)
                {
                    ExceptionHelper.LogError(exception);
                }
            }
        }

        private static string ResolveLocalProductDirectory()
        {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify);
            string current = Path.Combine(local, ProductIdentity.ProfileName);
            return string.IsNullOrWhiteSpace(profileOverride)
                ? ProfileMigration.Adopt(Path.Combine(local, "SteelsCAM"), current) : current;
        }

        private static string CreateProfileDirectory(params string[] parts)
        {
            return Directory.CreateDirectory(Path.Combine([ProfileRoot, .. parts])).FullName;
        }

        private static string CreateInstanceDirectory(params string[] parts)
        {
            return Directory.CreateDirectory(Path.Combine([InstanceDirectory, .. parts])).FullName;
        }
    }
}
