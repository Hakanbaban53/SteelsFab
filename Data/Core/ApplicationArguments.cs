using System;
using System.Diagnostics;
using System.Linq;

namespace SteelsCAM.Data
{
    public sealed record DesktopArguments(string DrawingPath, bool VerifyStartup, string UninstallProduct)
    {
        private const string UninstallPrefix = "/u=";

        public static DesktopArguments Parse(string[] args)
        {
            return Parse(args, Environment.GetEnvironmentVariable("ClickOnce_ActivationUri"));
        }

        public static DesktopArguments Parse(string[] args, string activationUri)
        {
            if (args is ["--verify-startup", var drawing])
            {
                return new DesktopArguments(drawing, true, null);
            }

            string uninstall = args.FirstOrDefault(arg => arg.StartsWith(UninstallPrefix, StringComparison.OrdinalIgnoreCase))?[UninstallPrefix.Length..];
            string path = Uri.TryCreate(activationUri, UriKind.Absolute, out Uri activation)
                ? activation.LocalPath : args.FirstOrDefault();
            return new DesktopArguments(path, false, string.IsNullOrWhiteSpace(uninstall) ? null : uninstall);
        }

        public ProcessStartInfo CreateUninstallStartInfo()
        {
            return new ProcessStartInfo(ApplicationPaths.WindowsInstallerExecutable)
            {
                ArgumentList = { "/x", UninstallProduct }
            };
        }

        public static DesktopArguments Parse(string[] args, Uri activationUri)
        {
            throw new NotImplementedException();
        }
    }

    public sealed record SimulatorArguments(string JobPath, string InterfaceCulture, bool IsTemporaryJob, bool OpenFilePicker)
    {
        private const string CultureOption = "currentculture";
        private const string FileOption = "filepath";
        private const string TemporaryJobOption = "temporaryjob";

        public static SimulatorArguments Parse(string[] args)
        {
            string culture = GetOption(args, CultureOption) ?? "en-US";
            if (args.Length <= 1)
            {
                return new SimulatorArguments(args.FirstOrDefault(), culture, false, args.Length == 0);
            }

            string temporaryJob = GetOption(args, TemporaryJobOption);
            return new SimulatorArguments(temporaryJob ?? GetOption(args, FileOption), culture, temporaryJob != null, false);
        }

        public ProcessStartInfo CreateStartInfo()
        {
            return new ProcessStartInfo(ApplicationPaths.SimulatorExecutable)
            {
                ArgumentList = { CultureOption, InterfaceCulture, IsTemporaryJob ? TemporaryJobOption : FileOption, JobPath }
            };
        }

        private static string GetOption(string[] args, string option)
        {
            int index = Array.IndexOf(args, option);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }
    }
}
