using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;
using SteelsCAM.Data;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class PlatformDirectoryTests
{
    [Theory]
    [InlineData(@"C:\jobs\plate.v2.DXF", "plate.v2")]
    [InlineData("/tmp/nesting jobs/plate.v2.DXF", "plate.v2")]
    [InlineData("/tmp/nesting jobs/plate", "plate")]
    [InlineData("/tmp/nesting jobs/plate.unrecognized", "plate.unrecognized")]
    public void ExportNameHandlesWindowsAndUnixPaths(string path, string expected)
    {
        Assert.Equal(expected, FileManager.GetFileNameWithoutExtension(path));
    }

    [Fact]
    public void ExcelSummariesUseTheSelectedDirectory()
    {
        var directory = Directory.CreateTempSubdirectory("steelscam-excel-summary-");
        try
        {
            string logoPath = Path.Combine(directory.FullName, "logo.png");
            File.WriteAllBytes(logoPath, Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+aFrkAAAAASUVORK5CYII="));
            var report = new NestingReport
            {
                Headers = [new NestingReportHeader { LogoPath = logoPath }],
                Content = []
            };
            var settings = PdfExportSettings.GetDefaultPdfExportSettings();
            settings.SymbolBetweenFileNameAndNumber = "-";
            string output = Directory.CreateDirectory(Path.Combine(directory.FullName, "reports")).FullName;
            string workbook = Path.Combine(output, "nesting.xlsx");
            var exporter = new ExcelReportHelper();

            Assert.True(exporter.CreateSheetForPartSummaryOnly(workbook, report, settings, settings));
            Assert.True(exporter.CreateSheetForBevelPartSummaryOnly(workbook, report, settings, settings));

            foreach (string name in new[] { "nesting-JobSummary.xlsx", "nesting-BevelSummary.xlsx" })
            {
                using var summary = SpreadsheetDocument.Open(Path.Combine(output, name), isEditable: false);
                Assert.NotNull(summary.WorkbookPart);
            }
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("DXF")]
    [InlineData("GCode")]
    [InlineData("ESSI")]
    public void DefaultExportDirectoryUsesTheUserProfile(string format)
    {
        Assert.Equal(Path.Combine(ApplicationPaths.ProfileRoot, "Temp", format),
            ApplicationPaths.DefaultOutputDirectory(format));
    }

    [Fact]
    public void OutputDirectoryCreatesAnExplicitPathAndFallsBackWhenItCannotUseThePath()
    {
        var directory = Directory.CreateTempSubdirectory("steelscam-job-folder-");
        try
        {
            string output = Path.Combine(directory.FullName, "jobs");
            Assert.Equal(output, ApplicationPaths.EnsureUserDirectory(output));
            Assert.True(Directory.Exists(output));

            string file = Path.Combine(directory.FullName, "not-a-directory");
            File.WriteAllText(file, "fixture");
            string fallback = ApplicationPaths.EnsureUserDirectory(file);
            Assert.Equal(fallback, ApplicationPaths.EnsureUserDirectory(string.Empty));
            Assert.True(Directory.Exists(fallback));
            Assert.Equal("fixture", File.ReadAllText(file));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
