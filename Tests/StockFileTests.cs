using System;
using System.IO;
using System.Text.Json;
using SteelsFab.CadCam.CAM.Sheets;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class StockFileTests
    {
        [Fact]
        public void EarlierStockFileMigratesAndReopensEveryField()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-stock-");
            try
            {
                string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Legacy", "stock-sheets.xml");
                string legacy = Path.Combine(directory.FullName, "StockManagment.xml");
                File.Copy(fixture, legacy);
                StockFile stored = StockJson.Load(legacy)!;
                Assert.Equal(2, stored.StockSheetInfos.Count);
                StockFileUsedSheet used = Assert.IsType<StockFileUsedSheet>(stored.StockSheetInfos[1]);
                Assert.Equal(2.5, used.UsedPortionInfo!.UsedSheetPoints[0][0].XWhole);
                Assert.Equal("s", used.RemnantMarkingTexts[0].TextInputParameter!.Text);
                Assert.Equal("INCH", used.RemnantMarkingTexts[0].TextInputParameter!.Units);
                Assert.Equal(5, used.RemainingSheetBoundingBox.ID);
                Assert.Equal(File.ReadAllBytes(fixture), File.ReadAllBytes(legacy));
                Assert.Equal(File.ReadAllBytes(fixture), File.ReadAllBytes(legacy + ".bak"));
                string expected = JsonSerializer.Serialize(stored, StockJsonContext.Default.StockFile);
                StockFile reopened = StockJson.Load(legacy)!;
                Assert.Equal(expected, JsonSerializer.Serialize(reopened, StockJsonContext.Default.StockFile));
                StockManager manager = new();
                foreach (StockFileSheet sheet in reopened.StockSheetInfos)
                {
                    manager.AddStockSheet(sheet.ToSheet());
                }
                StockJson.Save(StockFile.From(manager.StockSheetInfos), StockJson.JsonPath(legacy));
                Assert.Equal(expected, JsonSerializer.Serialize(StockJson.Load(legacy), StockJsonContext.Default.StockFile));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void AllValuesNullListsAndFullPrecisionRoundTrip()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-stock-");
            try
            {
                string path = Path.Combine(directory.FullName, "stock.xml");
                StockFileUsedSheet used = new()
                {
                    StockSheetInfoId = 9,
                    Code = "çelik",
                    MachineId = 4,
                    MachineName = "machine",
                    MaterialId = 12,
                    MaterialName = "material",
                    MaterialThicknessId = 17,
                    MaterialThickness = 1.23456789012345,
                    Height = 20.12,
                    Width = 70.99,
                    Quantity = 13,
                    UserData = "notes < & > Türkçe",
                    IsBlocked = true,
                    Cost = 123.46,
                    Date = new DateTime(2020, 3, 4, 5, 6, 7, DateTimeKind.Utc),
                    MeasurementUnit = "INCH",
                    RemainingSheetWidth = 9.123456789,
                    RemainingSheetHeight = 8.987654321,
                    RemainingSheetBoundingBox = new() { ID = 21, X = 1.234567891, Y = -2.345678912, Width = 3.456789123, Height = 4.567891234 },
                    UsedPortionInfo = new() { UsedSheetPoints = [[new() { XWhole = 1.23456789012345, YWhole = -2.34567890123456 }], []] },
                    RemnantMarkingTextsSpecified = true,
                    RemnantMarkingTexts = [new() { TextInputParameter = new() { Text = "mark", FontHeight = 12.345678901, TextWidth = 22.123456789, SkewAngle = 4.123456789, FontAngle = 89.123456789, VectorTextType = "Continue", Units = "INCH" }, Location = new() { XWhole = 8.123456789123, YWhole = 3.987654321987 } }, new()]
                };
                StockFile file = new() { Version = 1, StockSheetInfos = [used, new StockFileUsedSheet { MachineId = 4, MachineName = "machine", MeasurementUnit = "MM" }, new StockFileUsedSheet { MachineId = 4, MachineName = "machine", MeasurementUnit = "MM", RemnantMarkingTextsSpecified = true }] };
                string expected = JsonSerializer.Serialize(file, StockJsonContext.Default.StockFile);
                StockJson.Save(file, StockJson.JsonPath(path));
                StockFile reopened = StockJson.Load(path)!;
                Assert.Equal(expected, JsonSerializer.Serialize(reopened, StockJsonContext.Default.StockFile));
                StockManager manager = new();
                foreach (StockFileSheet sheet in reopened.StockSheetInfos)
                {
                    manager.AddStockSheet(sheet.ToSheet());
                }
                Assert.Null(Assert.IsType<StockUsedSheetInfo>(manager.StockSheetInfos[1]).RemnantMarkingTexts);
                Assert.Empty(Assert.IsType<StockUsedSheetInfo>(manager.StockSheetInfos[2]).RemnantMarkingTexts!);
                Assert.Equal(expected, JsonSerializer.Serialize(StockFile.From(manager.StockSheetInfos), StockJsonContext.Default.StockFile));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void ExistingBackupIsNeverOverwritten()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-stock-");
            try
            {
                string path = Path.Combine(directory.FullName, "stock.xml");
                File.WriteAllText(path, "<StockManager><StockSheetInfos/></StockManager>");
                File.WriteAllText(path + ".bak", "original backup");
                _ = StockJson.Load(path);
                Assert.Equal("original backup", File.ReadAllText(path + ".bak"));
                Assert.Empty(StockJson.Load(path)!.StockSheetInfos);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData("")]
        [InlineData("<StockManager/>")]
        [InlineData("<StockManager><StockSheetInfos>garbage</StockSheetInfos></StockManager>")]
        [InlineData("<StockManager><StockSheetInfos><StockSheetInfo/></StockSheetInfos></StockManager>")]
        [InlineData("<StockManager><StockSheetInfos><Unknown/></StockSheetInfos></StockManager>")]
        [InlineData("<StockManager><StockSheetInfos><StockSheetInfo><Quantity>broken</Quantity></StockSheetInfo></StockSheetInfos></StockManager>")]
        [InlineData("<StockManager><StockSheetInfos><StockSheetInfo><Unknown>1</Unknown></StockSheetInfo></StockSheetInfos></StockManager>")]
        public void InvalidXmlNeverCreatesJsonOrBackup(string text)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-stock-");
            try
            {
                string path = Path.Combine(directory.FullName, "stock.xml");
                File.WriteAllText(path, text);
                _ = Assert.Throws<InvalidDataException>(() => StockJson.Load(path));
                Assert.Equal(text, File.ReadAllText(path));
                Assert.False(File.Exists(StockJson.JsonPath(path)));
                Assert.False(File.Exists(path + ".bak"));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData("{")]
        [InlineData("{}")]
        [InlineData("{\"Version\":1,\"StockSheetInfos\":[],\"StockSheetInfos\":[]}")]
        [InlineData("{\"Version\":1,\"StockSheetInfos\":[],\"Unknown\":1}")]
        [InlineData("{\"Version\":2,\"StockSheetInfos\":[]}")]
        [InlineData("{\"Version\":1,\"StockSheetInfos\":null}")]
        [InlineData("{\"Version\":1,\"StockSheetInfos\":[null]}")]
        public void InvalidJsonNeverFallsBackToXml(string text)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-stock-");
            try
            {
                string path = Path.Combine(directory.FullName, "stock.xml");
                File.WriteAllText(path, "<StockManager><StockSheetInfos/></StockManager>");
                File.WriteAllText(StockJson.JsonPath(path), text);
                _ = Assert.Throws<InvalidDataException>(() => StockJson.Load(path));
                Assert.Equal(text, File.ReadAllText(StockJson.JsonPath(path)));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void FailedSaveLeavesOriginalAndNoTemporaryFiles()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-stock-");
            try
            {
                string path = Path.Combine(directory.FullName, "stock.json");
                StockFile file = new() { Version = 1, StockSheetInfos = [new StockFileSheet()] };
                StockJson.Save(file, path);
                byte[] original = File.ReadAllBytes(path);
                file.StockSheetInfos[0].Width = double.NaN;
                _ = Assert.Throws<ArgumentException>(() => StockJson.Save(file, path));
                Assert.Equal(original, File.ReadAllBytes(path));
                Assert.Empty(directory.GetFiles("*.tmp"));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
