using System;
using System.Diagnostics;
using System.IO;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class ShellShortcutTests
    {
        [Fact]
        public void WindowsShortcutResolvesTheShellTargetWithoutTheDynamicBinder()
        {
            if (!OperatingSystem.IsWindows())
            {
                return;
            }

            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-shortcut-");
            try
            {
                string target = Path.Combine(directory.FullName, "çizim-ölçü.dxf");
                string link = Path.Combine(directory.FullName, "drawing.lnk");
                File.WriteAllText(target, "shell link target");
                // WScript is only the fixture producer. The application reader uses
                // generated COM interop, including when the app is NativeAOT.
                ProcessStartInfo start = new("powershell.exe")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                start.Environment["STEELSFAB_TEST_TARGET"] = target;
                start.Environment["STEELSFAB_TEST_LINK"] = link;
                start.ArgumentList.Add("-NoProfile");
                start.ArgumentList.Add("-NonInteractive");
                start.ArgumentList.Add("-Command");
                start.ArgumentList.Add("$s = New-Object -ComObject WScript.Shell; $l = $s.CreateShortcut($env:STEELSFAB_TEST_LINK); $l.TargetPath = $env:STEELSFAB_TEST_TARGET; $l.Save()");
                using Process process = Process.Start(start)!;
                process.WaitForExit();
                Assert.Equal(0, process.ExitCode);
                Assert.Equal(target, ShellShortcutReader.ReadTarget(link));
                Assert.Null(ShellShortcutReader.ReadTarget(target));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
