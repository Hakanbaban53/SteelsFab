using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace SteelsFab.Data
{
    /// <summary>Tells which release package belongs to the running copy, and whether the copy can install it itself.</summary>
    /// <param name="Target">The release target, or an empty string when no package exists for this platform.</param>
    /// <param name="CanInstall">Whether the package can be installed from the application.</param>
    public sealed record UpdateInstallation(string Target, bool CanInstall)
    {
        private static readonly Lazy<UpdateInstallation> CurrentInstallation = new(static () => Detect());

        /// <summary>Gets the installation of this process. The first call may ask the package managers and take a moment.</summary>
        public static UpdateInstallation Current => CurrentInstallation.Value;

        private static UpdateInstallation Detect()
        {
            string? target = Environment.GetEnvironmentVariable("STEELSFAB_UPDATE_TARGET");
            if (!string.IsNullOrWhiteSpace(target))
            {
                return new UpdateInstallation(target, CanInstall: true);
            }

            Architecture machine = RuntimeInformation.ProcessArchitecture;
            string? architecture = machine == Architecture.Arm64 ? "arm64" : machine == Architecture.X64 ? "x64" : null;
            string executable = Environment.ProcessPath ?? string.Empty;
            return architecture == null ? new UpdateInstallation(string.Empty, CanInstall: false)
                : OperatingSystem.IsAndroid() ? ForAndroid(architecture)
                : OperatingSystem.IsWindows() ? ForWindows(architecture, executable,
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), File.Exists)
                : OperatingSystem.IsMacOS() ? ForMacOs(architecture, executable)
                : OperatingSystem.IsLinux() ? ForLinux(architecture, executable, OwnsFile)
                : new UpdateInstallation(string.Empty, CanInstall: false);
        }

        internal static UpdateInstallation ForAndroid(string architecture)
        {
            // Releases carry a single Android package.
            return architecture == "arm64"
                ? new UpdateInstallation("android-arm64", CanInstall: true)
                : new UpdateInstallation(string.Empty, CanInstall: false);
        }

        /// <summary>The setup leaves its uninstaller beside the program; the MSI has a folder of its own.</summary>
        internal static UpdateInstallation ForWindows(string architecture, string executable, string localApplicationData, Func<string, bool> fileExists)
        {
            string directory = Path.GetDirectoryName(executable) ?? string.Empty;
            return fileExists(Path.Combine(directory, "unins000.exe"))
                ? new UpdateInstallation($"windows-{architecture}", CanInstall: true)
                : string.Equals(directory, Path.Combine(localApplicationData, "SteelsFab"), StringComparison.OrdinalIgnoreCase)
                ? new UpdateInstallation($"windows-{architecture}-msi", CanInstall: true)
                : new UpdateInstallation($"windows-{architecture}", CanInstall: false);
        }

        internal static UpdateInstallation ForMacOs(string architecture, string executable)
        {
            return new UpdateInstallation($"macos-{architecture}",
                executable.StartsWith("/Applications/SteelsFab.app/", StringComparison.Ordinal));
        }

        /// <summary>Each package format is installed only over a copy that the same package manager installed.</summary>
        internal static UpdateInstallation ForLinux(string architecture, string executable, Func<string, string, string, bool> ownsFile)
        {
            string? format = ownsFile("pacman", "-Qqo", executable) ? "pacman"
                : ownsFile("dpkg-query", "-S", executable) ? "deb"
                : ownsFile("rpm", "-qf", executable) ? "rpm" : null;
            return new UpdateInstallation($"linux-{architecture}-{format ?? "deb"}", format != null);
        }

        private static bool OwnsFile(string packageManager, string option, string path)
        {
            try
            {
                ProcessStartInfo query = new(packageManager)
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                query.ArgumentList.Add(option);
                query.ArgumentList.Add(path);
                using Process process = Process.Start(query)!;
                if (process.WaitForExit(TimeSpan.FromSeconds(5)))
                {
                    return process.ExitCode == 0;
                }

                process.Kill();
                return false;
            }
            catch (Win32Exception)
            {
                // This package manager is not on the system.
                return false;
            }
        }
    }
}
