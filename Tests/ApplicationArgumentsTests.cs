using System;
using System.Diagnostics;
using System.IO;
using SteelsFab.Data;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class ApplicationArgumentsTests
    {
        private static readonly string[] ExpectedUninstallArguments = ["/x", "{01234567-89AB-CDEF-0123-456789ABCDEF}"];

        [Fact]
        public void DesktopRecognizesDrawingVerificationAndLegacyUninstall()
        {
            const string drawing = "Drawing With Spaces.dxf";
            const string activation = "file:///activated.dxf";
            DesktopArguments verification = DesktopArguments.Parse(["--verify-startup", drawing], activation);
            Assert.True(verification.VerifyStartup);
            Assert.Equal(drawing, verification.DrawingPath);
            Assert.Equal(drawing, DesktopArguments.Parse([drawing], null).DrawingPath);
            Assert.EndsWith("activated.dxf", DesktopArguments.Parse([drawing], activation).DrawingPath, StringComparison.Ordinal);

            DesktopArguments uninstall = DesktopArguments.Parse(["/U={01234567-89AB-CDEF-0123-456789ABCDEF}"], null);
            Assert.Equal(ExpectedUninstallArguments, uninstall.CreateUninstallStartInfo().ArgumentList);
            Assert.Null(DesktopArguments.Parse(["/u="], null).UninstallProduct);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void SimulatorLaunchArgumentsRoundTrip(bool temporary)
        {
            string path = Path.Combine("Folder With Spaces", temporary ? "temporary job.cca" : "example job.mpg");
            SimulatorArguments requested = new(path, "tr-TR", temporary, OpenFilePicker: false);
            ProcessStartInfo start = requested.CreateStartInfo();
            Assert.Equal(ApplicationPaths.SimulatorExecutable, start.FileName);
            Assert.Equal(requested, SimulatorArguments.Parse([.. start.ArgumentList]));
        }

        [Fact]
        public void SimulatorSupportsStandaloneAndLegacyInvocations()
        {
            Assert.True(SimulatorArguments.Parse([]).OpenFilePicker);
            Assert.Equal("job.mpg", SimulatorArguments.Parse(["job.mpg"]).JobPath);
            SimulatorArguments legacy = SimulatorArguments.Parse(["filepath", "job.mpg", "ownerpid", "123", "ownerstart", "456"]);
            Assert.Equal(new SimulatorArguments("job.mpg", "en-US", IsTemporaryJob: false, OpenFilePicker: false), legacy);
            Assert.Null(SimulatorArguments.Parse(["currentculture", "tr-TR", "filepath"]).JobPath);
        }
    }
}
