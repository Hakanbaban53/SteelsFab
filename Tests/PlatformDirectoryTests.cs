using SteelsFab.CadCam.Shared.ImportExport;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using PdfSharp.Pdf.IO;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.Data;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class PlatformDirectoryTests
    {
        /// <summary>Verifies lookup in both empty and populated material catalog results.</summary>
        [Fact]
        public void ReportCatalogLookupHandlesMissingTablesAndRows()
        {
            using DataSet catalog = new();
            Assert.Null(ReportHelper.GetFirstCatalogRow(catalog));

            DataTable table = catalog.Tables.Add("MachineMaster");
            _ = table.Columns.Add("MachineType", typeof(string));
            Assert.Null(ReportHelper.GetFirstCatalogRow(catalog));

            DataRow firstRow = table.Rows.Add("PLASMA");
            _ = table.Rows.Add("OXYGEN");
            Assert.Same(firstRow, ReportHelper.GetFirstCatalogRow(catalog));
        }

        /// <summary>Verifies selection of the saved region and the fallback for invalid settings.</summary>
        [Theory]
        [InlineData(null, "en-US")]
        [InlineData("", "en-US")]
        [InlineData("not@a@culture", "en-US")]
        [InlineData("tr-TR", "tr-TR")]
        public void ReportCurrencyUsesTheSavedRegionOrTheDefault(string? savedCurrency, string expected)
        {
            Assert.Equal(expected, ConsumableCostHelper.ResolveCurrencyCulture(savedCurrency));
        }

        /// <summary>Verifies that a legacy cost file can be loaded, edited, and reopened.</summary>
        [Fact]
        public void ConsumableCostsReadLegacyXmlAndRoundTripOverrides()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-consumable-costs-");
            try
            {
                string path = Path.Combine(directory.FullName, "ConsumableCost.xml");
                File.WriteAllText(path, "<ConsumableCostInfo><Currency>tr-TR</Currency><TorchPrice>12.5</TorchPrice></ConsumableCostInfo>");

                ConsumableCostInfo prices = ConsumableCostHelper.LoadPrices(path);
                Assert.Equal("tr-TR", prices.Currency);
                Assert.Equal(12.5, prices.TorchPrice);

                prices.TorchPrice = 20.5;
                ConsumableCostHelper.SavePrices(path, prices);

                ConsumableCostInfo reloaded = ConsumableCostHelper.LoadPrices(path);
                Assert.Equal("tr-TR", reloaded.Currency);
                Assert.Equal(20.5, reloaded.TorchPrice);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData(@"C:\jobs\plate.v2.DXF", "plate.v2")]
        [InlineData("/tmp/nesting jobs/plate.v2.DXF", "plate.v2")]
        [InlineData("/tmp/nesting jobs/plate", "plate")]
        [InlineData("/tmp/nesting jobs/plate.v2.GcOdE", "plate.v2")]
        [InlineData("/tmp/nesting jobs/plate.unrecognized", "plate.unrecognized")]
        public void ExportNameHandlesWindowsAndUnixPaths(string path, string expected)
        {
            Assert.Equal(expected, FileManager.GetFileNameWithoutExtension(path));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ReportCleanupRemovesGeneratedImagesAfterMissingFiles(bool includeSheetImage)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-report-images-");
            try
            {
                string missing = Path.Combine(directory.FullName, "missing.png");
                string sheetImage = Path.Combine(directory.FullName, "sheet.png");
                string partImage = Path.Combine(directory.FullName, "part.png");
                string barcode = Path.Combine(directory.FullName, "barcode.bmp");
                File.WriteAllText(sheetImage, string.Empty);
                File.WriteAllText(partImage, string.Empty);
                File.WriteAllText(barcode, string.Empty);
                NestingReportSheet sheet = new()
                {
                    Nesting = sheetImage,
                    ShapesImgFilePaths = [missing, partImage]
                };
                sheet.BarcodeImgFilePaths.AddRange([missing, barcode]);
                NestingReport report = new() { Content = [sheet] };

                report.DeletePreviewFiles(includeSheetImage);
                report.DeletePreviewFiles(includeSheetImage);

                Assert.Equal(!includeSheetImage, File.Exists(sheetImage));
                Assert.False(File.Exists(partImage));
                Assert.False(File.Exists(barcode));
                Assert.Empty(sheet.BarcodeImgFilePaths);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Verifies that report export prefixes survive a settings round trip.</summary>
        [Theory]
        [InlineData("")]
        [InlineData("Nesting-")]
        public void PdfExportSettingsPreserveTheFileNamePrefix(string prefix)
        {
            PdfExportSettings settings = PdfExportSettings.GetDefaultPdfExportSettings();
            settings.FileNamePrefix = prefix;

            Assert.Equal(prefix, settings.FileNamePrefix);
            using MemoryStream stream = new();
            DrawingJson.Serialize(stream, settings);
            stream.Position = 0;
            Assert.Equal(prefix, DrawingJson.Deserialize<PdfExportSettings>(stream).FileNamePrefix);
        }

        [Fact]
        public void ExcelSummariesUseTheSelectedDirectory()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-excel-summary-");
            try
            {
                string logoPath = Path.Combine(directory.FullName, "logo.png");
                File.WriteAllBytes(logoPath, Convert.FromBase64String(
                    "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+aFrkAAAAASUVORK5CYII="));
                NestingReport report = new()
                {
                    Headers = [new NestingReportHeader { LogoPath = logoPath }],
                    Content = []
                };
                PdfExportSettings settings = PdfExportSettings.GetDefaultPdfExportSettings();
                settings.SymbolBetweenFileNameAndNumber = "-";
                string output = Directory.CreateDirectory(Path.Combine(directory.FullName, "reports")).FullName;
                string workbook = Path.Combine(output, "nesting.xlsx");
                ExcelReportHelper exporter = new();

                Assert.True(exporter.CreateSheetForPartSummaryOnly(workbook, report, settings, settings));
                Assert.True(exporter.CreateSheetForBevelPartSummaryOnly(workbook, report, settings));

                foreach (string name in new[] { "nesting-JobSummary.xlsx", "nesting-BevelSummary.xlsx" })
                {
                    using SpreadsheetDocument summary = SpreadsheetDocument.Open(Path.Combine(output, name), isEditable: false);
                    Assert.NotNull(summary.WorkbookPart);
                }
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void ExcelExportKeepsTheExistingWorkbookWhenAnImageCannotBeOpened()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-excel-image-");
            try
            {
                string path = Path.Combine(directory.FullName, "nesting.xlsx");
                PdfExportSettings settings = PdfExportSettings.GetDefaultPdfExportSettings();
                ExcelReportHelper exporter = new();
                Assert.True(exporter.CreateSheetPlan(path, new NestingReport(), settings));
                byte[] original = File.ReadAllBytes(path);

                NestingReport report = new()
                {
                    Headers = [new NestingReportHeader { LogoPath = Path.Combine(directory.FullName, "missing.png") }]
                };
                _ = Assert.Throws<FileNotFoundException>(() => exporter.CreateSheetPlan(path, report, settings));

                Assert.Equal(original, File.ReadAllBytes(path));
                _ = Assert.Single(directory.EnumerateFiles());
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void ExcelStockReportStoresNumbersUsingTheWorkbookFormat()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-excel-stock-");
            CultureInfo originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
                string path = Path.Combine(directory.FullName, "stock.xlsx");
                ReportStockSheet entry = new()
                {
                    Code = "M1",
                    MachineName = "Table",
                    MaterialName = "Steel",
                    MaterialThickness = 2.5,
                    Width = 4.25,
                    Height = 3.75,
                    Quantity = 2,
                    Cost = 1.2
                };
                string[] columns = ["Code", "Machine", "Material", "Thickness", "Length", "Width", "Quantity",
                    "TotalWeight", "UnitPrice", "TotalPrice", "Date", "UserNote", "Block"];
                Dictionary<string, string> headers = columns.ToDictionary(key => key, StringComparer.Ordinal);
                Assert.True(ExcelStockSheetReportHelper.CreateSheetPlan(path, [entry], headers));

                using SpreadsheetDocument report = SpreadsheetDocument.Open(path, isEditable: false);
                WorkbookPart workbook = Assert.IsType<WorkbookPart>(report.WorkbookPart);
                WorksheetPart worksheetPart = Assert.Single(workbook.WorksheetParts);
                Worksheet worksheet = Assert.IsType<Worksheet>(worksheetPart.Worksheet);
                Cell[] values = [.. worksheet.Descendants<Cell>().Where(cell => cell.DataType?.Value == CellValues.Number)];
                Assert.Equal(["1", "2.5", "4.25", "3.75", "2", "5", "1.2", "6"],
                    values.Select(cell => cell.CellValue?.InnerText));
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
                directory.Delete(recursive: true);
            }
        }

        private sealed class ReportStockSheet : StockSheetInfo
        {
            protected override double ComputeWeight()
            {
                return 2.5;
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task PdfSheetReportReopensWithOrWithoutSeparateFiles(bool separate)
        {
            // Report fonts come from the Avalonia font manager, which needs a running application.
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-pdf-sheet-");
                try
                {
                    string preview = Path.Combine(directory.FullName, "preview.png");
                    File.WriteAllBytes(preview, Convert.FromBase64String(
                        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+aFrkAAAAASUVORK5CYII="));
                    string path = Path.Combine(directory.FullName, "nesting.pdf");
                    NestingReport report = new()
                    {
                        Headers = [new NestingReportHeader { SheetWidth = 100, SheetHeight = 200, Repeats = 1 }],
                        Content = [new NestingReportSheet { Nesting = preview, EssiFileName = "nesting.mpg", SheetWeight = 1 }]
                    };
                    PdfExportSettings settings = PdfExportSettings.GetDefaultPdfExportSettings();
                    settings.SavePdfSeparately = separate;

                    Assert.True(separate ? PdfHelper.SavePdfSheetBySheet(path, report, settings, false, null)
                        : PdfHelper.CreateSheetPlan(path, report, settings));
                    using PdfSharp.Pdf.PdfDocument document = PdfReader.Open(path, PdfDocumentOpenMode.Import);
                    Assert.NotEmpty(document.Pages);
                    Assert.False(File.Exists(preview));
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false, ".PDF", "nesting-1.PDF", 2, 2)]
        [InlineData(true, ".pdf", "nesting-1-2.pdf", 2, 2)]
        [InlineData(true, ".xlsx", "nesting-1-2.xlsx", 2, 2)]
        [InlineData(true, ".pdf", "nesting-1-3.pdf", 2, 1)]
        [InlineData(true, ".xlsx", "nesting-1-1.xlsx", 1, 2)]
        public void NumberedReportChecksOnlyNamesItWillWrite(bool separate, string extension, string existingName,
            int reportSheetCount, int expectedNumber)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-numbered-report-");
            try
            {
                PdfExportSettings settings = PdfExportSettings.GetDefaultPdfExportSettings();
                settings.FileCounterV7 = 1;
                settings.SymbolBetweenFileNameAndNumber = "-";
                settings.SavePdfSeparately = separate;
                string requestedPath = Path.Combine(directory.FullName, "nesting" + extension);
                File.WriteAllText(requestedPath, "original report");
                string occupiedPath = Path.Combine(directory.FullName, existingName);
                File.WriteAllText(occupiedPath, "existing numbered report");

                string nextPath = SaveCamFileCommand.FindNumberedReportPath(requestedPath, settings, settings,
                    reportSheetCount, multipleSheets: true);

                Assert.Equal(Path.Combine(directory.FullName, $"nesting-{expectedNumber}{extension}"), nextPath);
                Assert.Equal("original report", File.ReadAllText(requestedPath));
                Assert.Equal("existing numbered report", File.ReadAllText(occupiedPath));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData("plate.dxf", "plate.dxf")]
        [InlineData("plate.DXF", "plate.DXF")]
        [InlineData("plate.dxf", "plate")]
        [InlineData("plate.DXF", "plate")]
        public void SavingADrawingWritesTheFileThatWasOpened(string existing, string saved)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-case-");
            try
            {
                string opened = Path.Combine(directory.FullName, existing);
                File.WriteAllText(opened, "before");

                string target = FileManager.GetDxfPath(Path.Combine(directory.FullName, saved));
                File.WriteAllText(target, "after");

                Assert.Equal("after", File.ReadAllText(opened));
                _ = Assert.Single(directory.GetFiles());
                Assert.Equal(Path.Combine(directory.FullName, "new.DXF"), FileManager.GetDxfPath(Path.Combine(directory.FullName, "new")));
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
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-job-folder-");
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
}
