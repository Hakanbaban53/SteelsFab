using System;
using System.Diagnostics;
using System.Linq;

namespace SteelsCAM.Data
{
    /// <summary>Arguments used to open a drawing, verify startup, or uninstall the Windows installation.</summary>
    /// <param name="DrawingPath">The drawing to open, when supplied.</param>
    /// <param name="VerifyStartup">Whether to exit after confirming the drawing opened.</param>
    /// <param name="UninstallProduct">The Windows Installer product identifier, when supplied.</param>
    public sealed record DesktopArguments(string? DrawingPath, bool VerifyStartup, string? UninstallProduct)
    {
        private const string UninstallPrefix = "/u=";

        /// <summary>Reads the desktop command line and the ClickOnce activation URI.</summary>
        public static DesktopArguments Parse(string[] args)
        {
            return Parse(args, Environment.GetEnvironmentVariable("ClickOnce_ActivationUri"));
        }

        internal static DesktopArguments Parse(string[] args, string? activationUri)
        {
            ArgumentNullException.ThrowIfNull(args);

            if (args is ["--verify-startup", var drawing])
            {
                return new DesktopArguments(drawing, true, null);
            }

            string? uninstall = args.FirstOrDefault(arg => arg.StartsWith(UninstallPrefix, StringComparison.OrdinalIgnoreCase))?[UninstallPrefix.Length..];
            string? path = Uri.TryCreate(activationUri, UriKind.Absolute, out Uri? activation)
                ? activation.LocalPath : args.FirstOrDefault();
            return new DesktopArguments(path, false, string.IsNullOrWhiteSpace(uninstall) ? null : uninstall);
        }

        /// <summary>Creates the Windows Installer command for the specified product.</summary>
        public ProcessStartInfo CreateUninstallStartInfo()
        {
            ArgumentNullException.ThrowIfNull(UninstallProduct);

            return new ProcessStartInfo(ApplicationPaths.WindowsInstallerExecutable)
            {
                ArgumentList = { "/x", UninstallProduct }
            };
        }
    }

    /// <summary>Arguments for displaying a simulation job or opening the standalone file picker.</summary>
    /// <param name="JobPath">The job to open, when supplied.</param>
    /// <param name="InterfaceCulture">The culture name for the simulator UI.</param>
    /// <param name="IsTemporaryJob">Whether the simulator owns the job file and should delete it on close.</param>
    /// <param name="OpenFilePicker">Whether to open the picker on startup.</param>
    public sealed record SimulatorArguments(string? JobPath, string InterfaceCulture, bool IsTemporaryJob, bool OpenFilePicker)
    {
        private const string CultureOption = "currentculture";
        private const string FileOption = "filepath";
        private const string TemporaryJobOption = "temporaryjob";

        /// <summary>Reads the standalone or desktop-launcher simulator command line.</summary>
        public static SimulatorArguments Parse(string[] args)
        {
            ArgumentNullException.ThrowIfNull(args);

            string culture = GetOption(args, CultureOption) ?? "en-US";
            if (args.Length <= 1)
            {
                return new SimulatorArguments(args.FirstOrDefault(), culture, false, args.Length == 0);
            }

            string? temporaryJob = GetOption(args, TemporaryJobOption);
            return new SimulatorArguments(temporaryJob ?? GetOption(args, FileOption), culture, temporaryJob != null, false);
        }

        /// <summary>Creates a desktop command to open the specified simulation job.</summary>
        public ProcessStartInfo CreateStartInfo()
        {
            ArgumentNullException.ThrowIfNull(JobPath);

            return new ProcessStartInfo(ApplicationPaths.SimulatorExecutable)
            {
                ArgumentList = { CultureOption, InterfaceCulture, IsTemporaryJob ? TemporaryJobOption : FileOption, JobPath }
            };
        }

        private static string? GetOption(string[] args, string option)
        {
            int index = Array.IndexOf(args, option);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }
    }
}
