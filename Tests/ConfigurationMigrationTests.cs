using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Storage;
using SteelsFab.Simulator.Core;
using Xunit;
using Avalonia.Media;
using SteelsFab.Data;

namespace SteelsFab.Tests
{
    public sealed class ConfigurationMigrationTests
    {
        private static string Fixture(string file)
        {
            return Path.Combine(AppContext.BaseDirectory, "Fixtures", "Settings", file);
        }

        [Fact]
        public void OriginalV1EverySettingTypeMigratesWithBackupAndSurvivesReload()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-migration-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "config.xml");
                string path = Path.ChangeExtension(legacy, ".overrides.json");
                byte[] original = File.ReadAllBytes(Fixture("configuration.overrides.json"));
                File.WriteAllBytes(path, original);
                using JsonDocument expected = JsonDocument.Parse(File.ReadAllBytes(Fixture("configuration.expected.json")));

                Configuration value = ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults);
                AssertSettings(expected.RootElement, value);
                Assert.Equal(original, File.ReadAllBytes(path + ".v1.bak"));
                using (JsonDocument migrated = JsonDocument.Parse(File.ReadAllBytes(path)))
                {
                    Assert.Equal(2, migrated.RootElement.GetProperty("Version").GetInt32());
                    Assert.False(migrated.RootElement.TryGetProperty("UnmigratedValues", out _));
                    Assert.All(migrated.RootElement.GetProperty("Values").EnumerateObject(),
                        setting => Assert.True(setting.Value.ValueKind is JsonValueKind.Object or JsonValueKind.Null));
                }
                ConfigurationOverrides.Save(legacy, value, Configuration.CreateApplicationDefaults());
                AssertSettings(expected.RootElement, ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults));
                Assert.Equal(original, File.ReadAllBytes(path + ".v1.bak"));
                Assert.False(File.Exists(path + ".v1.bak.1"));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void OriginalPreJsonProtobufEverySettingTypeMigratesAndKeepsOriginal()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-pb-migration-");
            try
            {
                string path = Path.Combine(directory.FullName, "config.xml");
                byte[] original = File.ReadAllBytes(Fixture("configuration.pb"));
                File.WriteAllBytes(path, original);
                Configuration value = ConfigurationOverrides.Load(path, Configuration.CreateApplicationDefaults);
                using JsonDocument expected = JsonDocument.Parse(File.ReadAllBytes(Fixture("configuration.pb.expected.json")));
                AssertSettings(expected.RootElement, value);
                Assert.Equal(original, File.ReadAllBytes(path));
                Assert.Equal(original, File.ReadAllBytes(path + ".legacy.bak"));
                AssertSettings(expected.RootElement, ConfigurationOverrides.Load(path, Configuration.CreateApplicationDefaults));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void CorruptAndUnknownV1ValuesArePreservedWhileGoodValuesLoad()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-partial-migration-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "config.xml");
                string path = Path.ChangeExtension(legacy, ".overrides.json");
                File.WriteAllText(path, """{"Version":1,"Values":{"101":"CiFtaWdyYXRpb24gVMO8cmvDp2UgInZhbHVlIiDkvaDlpb0=","102":"not base64!","999":"CAE=","75":null,"86":"CP///////////wE="}}""");
                byte[] original = File.ReadAllBytes(path);
                Configuration value = ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults);
                Assert.Equal("migration Türkçe \"value\" 你好", value.OutputFilePrefix);
                Assert.Equal(Configuration.CreateApplicationDefaults().ShapesDisplayCount, value.ShapesDisplayCount);
                Assert.Equal(-1, value.ZoomFactor);
                using (JsonDocument migrated = JsonDocument.Parse(File.ReadAllBytes(path)))
                {
                    JsonElement failed = migrated.RootElement.GetProperty("UnmigratedValues");
                    Assert.Equal("not base64!", failed.GetProperty("102").GetString());
                    Assert.Equal("CAE=", failed.GetProperty("999").GetString());
                }
                value.ShapesDisplayCount = 17;
                ConfigurationOverrides.Save(legacy, value, Configuration.CreateApplicationDefaults());
                Assert.Equal(17, ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults).ShapesDisplayCount);
                using JsonDocument saved = JsonDocument.Parse(File.ReadAllBytes(path));
                Assert.Equal("not base64!", saved.RootElement.GetProperty("UnmigratedValues").GetProperty("102").GetString());
                Assert.Equal(original, File.ReadAllBytes(path + ".v1.bak"));
                string[] logs = Directory.GetFiles(ApplicationPaths.CreateLogsDirectory());
                Assert.Contains(logs, log => File.ReadAllText(log).Contains($"'102' from '{path}'", StringComparison.Ordinal));
                Assert.Contains(logs, log => File.ReadAllText(log).Contains($"'999' from '{path}'", StringComparison.Ordinal));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void BadV2ValueDoesNotPreventOtherSettingsAndIsNotOverwritten()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-bad-v2-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "config.xml");
                string path = Path.ChangeExtension(legacy, ".overrides.json");
                File.Copy(Fixture("colors.overrides.json"), path);
                Configuration value = ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults);
                JsonObject document = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
                document["Values"]!["102"] = "not a graph record";
                File.WriteAllText(path, document.ToJsonString());
                value = ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults);
                Assert.Equal(Colors.Snow, value.BackgroundColor);
                value.OutputFilePrefix = "another good setting";
                ConfigurationOverrides.Save(legacy, value, Configuration.CreateApplicationDefaults());
                JsonObject saved = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
                Assert.Equal("not a graph record", saved["Values"]!["102"]!.GetValue<string>());
                Assert.Equal("another good setting", ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults).OutputFilePrefix);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void OriginalConsumableCostsMigrateWithoutLosingAnyPrice(bool protobuf)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-cost-migration-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "cost.xml");
                File.Copy(Fixture(protobuf ? "cost.pb" : "cost.overrides.json"),
                    protobuf ? legacy : Path.ChangeExtension(legacy, ".overrides.json"));
                ConsumableCostInfo value = ConfigurationOverrides.Load(legacy, () => new ConsumableCostInfo());
                Assert.Equal("migration Türkçe \"value\" 你好", value.Currency);
                foreach (DrawingMember member in DrawingJson.Members(typeof(ConsumableCostInfo)).Where(member => member.Type == typeof(double)))
                {
                    Assert.Equal(23.75, member.Get(value));
                }
                ConfigurationOverrides.Save(legacy, value, new ConsumableCostInfo());
                Assert.Equal(23.75, ConfigurationOverrides.Load(legacy, () => new ConsumableCostInfo()).TorchPrice);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void OriginalSimulatorPreferencesUseRegisteredStaticAccessor(bool protobuf)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-audio-migration-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "audio.xml");
                File.Copy(Fixture(protobuf ? "audio.pb" : "audio.overrides.json"),
                    protobuf ? legacy : Path.ChangeExtension(legacy, ".overrides.json"));
                SimulationPlaybackPreferences value = ConfigurationOverrides.Load(legacy, () => new SimulationPlaybackPreferences());
                Assert.True(value.IsMute);
                value.IsMute = false;
                ConfigurationOverrides.Save(legacy, value, new SimulationPlaybackPreferences());
                Assert.False(ConfigurationOverrides.Load(legacy, () => new SimulationPlaybackPreferences()).IsMute);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData("""{"Values":{}}""")]
        [InlineData("""{"Version":99,"Values":{}}""")]
        [InlineData("""{"Version":2,"Values":[]}""")]
        public void UnsupportedDocumentsAreNotReplaced(string contents)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-version-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "config.xml");
                string path = Path.ChangeExtension(legacy, ".overrides.json");
                File.WriteAllText(path, contents);
                _ = Assert.Throws<InvalidDataException>(() => ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults));
                Assert.Equal(contents, File.ReadAllText(path));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void LegacyXmlPricesReadEveryFieldAndContinueAfterOneInvalidValue()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-xml-costs-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "cost.xml");
                File.WriteAllText(legacy, """
                    <ConsumableCostInfo>
                    <Currency>TRY</Currency><TorchPrice>1.5</TorchPrice><SwirlRingPrice>2.5</SwirlRingPrice>
                    <GasRingPrice>3.5</GasRingPrice><ShieldCapPrice>4.5</ShieldCapPrice><NozzlePrice>5.5</NozzlePrice>
                    <ElectrodePrice>6.5</ElectrodePrice><ShieldPrice>7.5</ShieldPrice><Electric>8.5</Electric>
                    <GasLiterPrice>9.5</GasLiterPrice><OperatorPrice>10.5</OperatorPrice><MetalPerKGPrice>11.5</MetalPerKGPrice>
                    </ConsumableCostInfo>
                    """);
                ConsumableCostInfo value = ConfigurationOverrides.Load(legacy, () => new ConsumableCostInfo(), ConfigurationOverrides.ReadLegacyPrices);
                Assert.Equal("TRY", value.Currency);
                foreach (DrawingMember member in DrawingJson.Members(typeof(ConsumableCostInfo)).Where(member => member.Type == typeof(double)))
                {
                    Assert.Equal(member.Tag - .5, member.Get(value));
                }
                File.WriteAllText(legacy, """<ConsumableCostInfo><TorchPrice>bad</TorchPrice><NozzlePrice>1.25</NozzlePrice></ConsumableCostInfo>""");
                ConsumableCostInfo partial = ConfigurationOverrides.ReadLegacyPrices(legacy);
                Assert.Equal(0, partial.TorchPrice);
                Assert.Equal(1.25, partial.NozzlePrice);
                File.WriteAllText(legacy, """<!DOCTYPE x [<!ENTITY external SYSTEM "file:///etc/passwd">]><ConsumableCostInfo><Currency>&external;</Currency></ConsumableCostInfo>""");
                _ = Assert.Throws<System.Xml.XmlException>(() => ConfigurationOverrides.ReadLegacyPrices(legacy));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void FailedBackupNeverRewritesSourceOrDiscardsLoadedValues()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-backup-failure-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "config.xml");
                string path = Path.ChangeExtension(legacy, ".overrides.json");
                File.Copy(Fixture("colors.overrides.json"), path);
                byte[] original = File.ReadAllBytes(path);
                _ = Directory.CreateDirectory(path + ".v1.bak");
                Configuration value = ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults);
                Assert.Equal(Colors.Snow, value.BackgroundColor);
                Assert.Equal(original, File.ReadAllBytes(path));
                _ = Assert.ThrowsAny<IOException>(() => ConfigurationOverrides.Save(legacy, value, Configuration.CreateApplicationDefaults()));
                Assert.Equal(original, File.ReadAllBytes(path));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void V2PreservesExplicitEmptyListsNullAndZeroValues()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-json-values-");
            try
            {
                string legacy = Path.Combine(directory.FullName, "config.xml");
                Configuration value = ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults);
                value.LastNestingShapes = [];
                value.LastExportFormat = null;
                value.ExportFileNumber = long.MinValue;
                value.ShapesDisplayCount = 0;
                value.OutputFilePrefix = null;
                ConfigurationOverrides.Save(legacy, value, Configuration.CreateApplicationDefaults());
                Configuration loaded = ConfigurationOverrides.Load(legacy, Configuration.CreateApplicationDefaults);
                Assert.NotNull(loaded.LastNestingShapes);
                Assert.Empty(loaded.LastNestingShapes);
                Assert.Null(loaded.LastExportFormat);
                Assert.Null(loaded.OutputFilePrefix);
                Assert.Equal(long.MinValue, loaded.ExportFileNumber);
                Assert.Equal(0, loaded.ShapesDisplayCount);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        private static void AssertSettings(JsonElement expected, object? actual, string scope = "")
        {
            switch (expected.ValueKind)
            {
                case JsonValueKind.Null:
                    Assert.Null(actual);
                    return;
                case JsonValueKind.String:
                    Assert.Equal(expected.GetString(), actual);
                    return;
                case JsonValueKind.True:
                case JsonValueKind.False:
                    Assert.True(Equals(expected.GetBoolean(), actual), $"Setting {scope}: expected {expected.GetBoolean()}, actual {actual}.");
                    return;
                case JsonValueKind.Number:
                    Assert.Equal(expected.GetDouble(), Convert.ToDouble(actual, CultureInfo.InvariantCulture));
                    return;
                case JsonValueKind.Array:
                    object?[] items = [.. Assert.IsType<IEnumerable>(actual, exactMatch: false).Cast<object?>()];
                    Assert.Equal(expected.GetArrayLength(), items.Length);
                    for (int index = 0; index < items.Length; index++)
                    {
                        AssertSettings(expected[index], items[index], scope + "[" + index.ToString(CultureInfo.InvariantCulture) + "]");
                    }
                    return;
                case JsonValueKind.Object:
                    Assert.NotNull(actual);
                    IReadOnlyList<DrawingMember> members = DrawingJson.Members(actual.GetType());
                    Assert.Equal(expected.EnumerateObject().Count(), members.Count);
                    foreach (DrawingMember member in members)
                    {
                        AssertSettings(expected.GetProperty(member.Tag.ToString(CultureInfo.InvariantCulture)), member.Get(actual),
                            scope + "." + member.Tag.ToString(CultureInfo.InvariantCulture));
                    }
                    return;
                case JsonValueKind.Undefined:
                default:
                    Assert.Fail("Unexpected fixture JSON.");
                    return;
            }
        }
    }
}
