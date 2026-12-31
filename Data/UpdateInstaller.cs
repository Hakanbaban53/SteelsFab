using System;
using System.Diagnostics;
using System.IO;

namespace SteelsFab.Data
{
    /// <summary>Tells how Android answered a request to install an update.</summary>
    public enum AndroidInstallResult
    {
        /// <summary>The system installer is open and asks the user.</summary>
        Opened,
        /// <summary>The user has to allow this application to install packages first.</summary>
        PermissionNeeded,
        /// <summary>The package is not a newer version of this application signed with the same key.</summary>
        Refused
    }

    /// <summary>Builds the platform installer process for a verified downloaded update.</summary>
    public static class UpdateInstaller
    {
        /// <summary>Gets or sets the function that hands a package to the Android installer; set by the Android host.</summary>
        public static Func<string, AndroidInstallResult>? AndroidInstaller { get; set; }

        /// <summary>Creates the installer command for the specified package and platform target.</summary>
        /// <param name="packagePath">The verified package.</param>
        /// <param name="target">The release target of the package.</param>
        /// <param name="executable">The program to start again when the installer supports it.</param>
        public static ProcessStartInfo CreateStartInfo(string packagePath, string target, string executable)
        {
            ArgumentNullException.ThrowIfNull(packagePath);
            ArgumentNullException.ThrowIfNull(target);

            return !File.Exists(packagePath)
                ? throw new FileNotFoundException("The verified update package is missing.", packagePath)
                : target switch
                {
                    "windows-x64" or "windows-arm64" => new ProcessStartInfo(packagePath, "/SILENT /CLOSEAPPLICATIONS /RELAUNCH=1")
                    {
                        UseShellExecute = true
                    },
                    "windows-x64-msi" or "windows-arm64-msi" => CreateMsiStartInfo(packagePath, executable),
                    "linux-x64" or "linux-arm64" or "linux-x64-deb" or "linux-arm64-deb"
                        => Create("pkexec", "dpkg", "--install", packagePath),
                    "linux-x64-rpm" or "linux-arm64-rpm" => Create("pkexec", "rpm", "-U", "--oldpackage", packagePath),
                    "linux-x64-pacman" or "linux-arm64-pacman" => Create("pkexec", "pacman", "-U", "--noconfirm", packagePath),
                    "macos-x64" or "macos-arm64" => Create("open", packagePath),
                    _ => throw new ArgumentException("No desktop installer exists for the update target.", nameof(target))
                };
        }

        // Windows Installer cannot start the program itself, so the command prompt does it once the installation succeeds.
        private static ProcessStartInfo CreateMsiStartInfo(string packagePath, string executable)
        {
            return new ProcessStartInfo("cmd.exe",
                $"/c start \"\" /wait msiexec /i \"{packagePath}\" /qb /norestart && start \"\" \"{executable}\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true
            };
        }

        private static ProcessStartInfo Create(string command, params string[] arguments)
        {
            ProcessStartInfo startInfo = new(command) { UseShellExecute = false };
            foreach (string argument in arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }

            return startInfo;
        }
    }
}
