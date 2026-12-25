using System;
using System.Diagnostics;
using System.IO;

namespace SteelsFab.Data
{
    /// <summary>Builds the platform installer process for a verified downloaded update.</summary>
    public static class UpdateInstaller
    {
        /// <summary>Creates the installer command for the specified package and platform target.</summary>
        public static ProcessStartInfo CreateStartInfo(string packagePath, string target)
        {
            ArgumentNullException.ThrowIfNull(packagePath);

            return !File.Exists(packagePath)
                ? throw new FileNotFoundException("The verified update package is missing.", packagePath)
                : target is null
                ? throw new ArgumentNullException(nameof(target))
                : target switch
                {
                    "windows-x64" or "windows-arm64" => CreateWindowsStartInfo(packagePath),
                    "windows-x64-msi" or "windows-arm64-msi" => CreateMsiStartInfo(packagePath),
                    "linux-x64" or "linux-arm64" or "linux-x64-deb" or "linux-arm64-deb" => CreateLinuxStartInfo(packagePath, "deb"),
                    "linux-x64-rpm" or "linux-arm64-rpm" => CreateLinuxStartInfo(packagePath, "rpm"),
                    "linux-x64-pacman" or "linux-arm64-pacman" => CreateLinuxStartInfo(packagePath, "pacman"),
                    "macos-x64" or "macos-arm64" => CreateMacOsStartInfo(packagePath),
                    _ => throw new ArgumentException("No desktop installer exists for the update target.", nameof(target))
                };
        }

        private static ProcessStartInfo CreateWindowsStartInfo(string packagePath)
        {
            return !packagePath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                ? throw new InvalidDataException("The Windows update package must be an .exe installer.")
                : new ProcessStartInfo(packagePath, "/SILENT /CLOSEAPPLICATIONS /RESTARTAPPLICATIONS")
                {
                    UseShellExecute = true
                };
        }

        private static ProcessStartInfo CreateMsiStartInfo(string packagePath)
        {
            if (!packagePath.EndsWith(".msi", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("The Windows update package must be an .msi installer.");
            }

            ProcessStartInfo startInfo = new("msiexec") { UseShellExecute = false };
            startInfo.ArgumentList.Add("/i");
            startInfo.ArgumentList.Add(packagePath);
            startInfo.ArgumentList.Add("/qn");
            startInfo.ArgumentList.Add("/norestart");
            return startInfo;
        }

        private static ProcessStartInfo CreateLinuxStartInfo(string packagePath, string packageFormat)
        {
            string suffix = packageFormat switch
            {
                "deb" => ".deb",
                "rpm" => ".rpm",
                "pacman" => ".pkg.tar.zst",
                _ => throw new ArgumentOutOfRangeException(nameof(packageFormat))
            };
            if (!packagePath.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException($"The Linux update package must be a {suffix} installer.");
            }

            ProcessStartInfo startInfo = new("pkexec") { UseShellExecute = false };
            if (packageFormat == "deb")
            {
                startInfo.ArgumentList.Add("dpkg");
                startInfo.ArgumentList.Add("--install");
            }
            else if (packageFormat == "rpm")
            {
                startInfo.ArgumentList.Add("rpm");
                startInfo.ArgumentList.Add("-U");
                startInfo.ArgumentList.Add("--oldpackage");
            }
            else
            {
                startInfo.ArgumentList.Add("pacman");
                startInfo.ArgumentList.Add("-U");
                startInfo.ArgumentList.Add("--noconfirm");
            }
            startInfo.ArgumentList.Add(packagePath);
            return startInfo;
        }

        private static ProcessStartInfo CreateMacOsStartInfo(string packagePath)
        {
            if (!packagePath.EndsWith(".pkg", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("The macOS update package must be a .pkg installer.");
            }

            ProcessStartInfo startInfo = new("open") { UseShellExecute = false };
            startInfo.ArgumentList.Add(packagePath);
            return startInfo;
        }
    }
}
