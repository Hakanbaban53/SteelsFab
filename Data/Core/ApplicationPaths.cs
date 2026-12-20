using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using CommonHelpers;

namespace SteelsCAM.Data
{
    public static class ApplicationPaths
    {
        private const string GalleryName = "MyGallery";
        private const string TempName = "Temp";
        private static readonly string profileOverride = Environment.GetEnvironmentVariable("STEELSCAM_PROFILE_ROOT");
        private static readonly string localProductDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify),
            ProductIdentity.ProfileName);
        private static readonly object instanceLock = new();
        private static string instanceDirectory;

        public static bool HasProfileOverride { get; } = !string.IsNullOrWhiteSpace(profileOverride);
        public static string ProfileRoot { get; } = Path.GetFullPath(HasProfileOverride
            ? profileOverride : Path.Combine(localProductDirectory, "Profile"));

        public static string InstallationDirectory => AppContext.BaseDirectory;
        public static string SimulatorExecutable => Path.Combine(InstallationDirectory, "Simulator", ProductIdentity.SimulatorExecutable);
        public static string StandardPartsDirectory => Path.Combine(
            OperatingSystem.IsAndroid() ? ProfileRoot : InstallationDirectory, "StandardParts");
        public static string StandardPartImagesDirectory => Path.Combine(StandardPartsDirectory, "ImageStandardPart");
        public static string ReportLogo => Path.Combine(InstallationDirectory, "Images", "logo-128.png");
        public static string WindowsInstallerExecutable => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "msiexec.exe");
        public static string LegacyUninstallGalleryDirectory => Path.GetFullPath(GalleryName);

        public static string MyGalleryDirectory
        {
            get
            {
                string legacy = Path.Combine(InstallationDirectory, GalleryName);
                return Directory.Exists(legacy) ? legacy : Path.Combine(ProfileRoot, GalleryName);
            }
        }

        public static string ProfileDataDirectory => Path.Combine(ProfileRoot, "Data");
        public static string LogsDirectory => Path.Combine(ProfileRoot, TempName, "Logs");
        public static string MaterialDirectory => Path.Combine(ProfileRoot, "Materials");
        public static string PrintSettingsDirectory => Directory.CreateDirectory(Path.Combine(
            HasProfileOverride ? ProfileRoot : localProductDirectory, "SETTINGS")).FullName;
        public static string ReportDataDirectory => CreateProfileDirectory("PdfReportData");
        public static string SheetStockDirectory => CreateProfileDirectory("SheetStockHolding");
        public static string SimulationDirectory => CreateProfileDirectory(TempName, "Simulation");
        public static string TempSheetStocksDirectory(string name)
        {
            return CreateProfileDirectory(TempName, name);
        }

        public static string CreateProfileDataDirectory()
        {
            return Directory.CreateDirectory(ProfileDataDirectory).FullName;
        }

        public static string CreateLogsDirectory()
        {
            return Directory.CreateDirectory(LogsDirectory).FullName;
        }

        public static string DefaultOutputDirectory(string name)
        {
            return Path.Combine(ProfileRoot, TempName, name);
        }

        private static string InstancesRoot => Path.Combine(ProfileRoot, "BaseRoot");
        public static string MultiSheetDirectory => CreateInstanceDirectory("MultiSheet");
        public static string GroupPartsDirectory => CreateInstanceDirectory(TempName, "GroupParts");
        public static string TempStandardPartsDirectory => CreateInstanceDirectory(TempName, "StandardPart");
        public static string TempPreviewImagesDirectory => CreateInstanceDirectory(TempName, "PartPreviewImages");

        public static string InstanceDirectory
        {
            get
            {
                lock (instanceLock)
                {
                    if (!Directory.Exists(instanceDirectory))
                    {
                        instanceDirectory = Directory.CreateDirectory(Path.Combine(InstancesRoot, ProductIdentity.Name + Guid.NewGuid())).FullName;
                    }

                    return instanceDirectory;
                }
            }
        }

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

        public static string EnsureUserDirectory(string directory)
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

        public static string InstanceNameForTemporaryFile(string path)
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

        public static void DeleteUnusedInstanceDirectories(IReadOnlySet<string> retainedInstances)
        {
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
                    if (Mutex.TryOpenExisting(name, out Mutex mutex))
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

        private static string CreateProfileDirectory(params string[] parts)
        {
            return Directory.CreateDirectory(Path.Combine(ProfileRoot, Path.Combine(parts))).FullName;
        }

        private static string CreateInstanceDirectory(params string[] parts)
        {
            return Directory.CreateDirectory(Path.Combine(InstanceDirectory, Path.Combine(parts))).FullName;
        }
    }
}
