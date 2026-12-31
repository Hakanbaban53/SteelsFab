using System;
using System.IO;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.CAM.Sheets
{
    /// <summary>Atomic stock persistence and one-way legacy XML migration.</summary>
    internal static class StockJson
    {
        internal static string JsonPath(string legacyPath)
        {
            return Path.ChangeExtension(legacyPath, ".json");
        }

        internal static StockFile? Load(string legacyPath)
        {
            string jsonPath = JsonPath(legacyPath);
            if (File.Exists(jsonPath))
            {
                try
                {
                    using FileStream stream = File.OpenRead(jsonPath);
                    StockFile file = JsonSerializer.Deserialize(stream, StockJsonContext.Default.StockFile)
                        ?? throw new InvalidDataException("The stock JSON root is null.");
                    Validate(file);
                    return file;
                }
                catch (Exception exception) when (exception is JsonException or ArgumentException or NullReferenceException or InvalidDataException)
                {
                    throw InvalidFile(jsonPath, exception);
                }
            }

            if (!File.Exists(legacyPath))
            {
                return null;
            }

            StockFile migrated;
            try
            {
                migrated = LegacyStockXml.Read(legacyPath);
                Validate(migrated);
            }
            catch (Exception exception) when (exception is ArgumentException or NullReferenceException or InvalidDataException)
            {
                throw InvalidFile(legacyPath, exception);
            }
            // Never overwrite a previous backup. The source XML is also retained unchanged.
            string backup = legacyPath + ".bak";
            if (!File.Exists(backup))
            {
                File.Copy(legacyPath, backup);
            }
            Save(migrated, jsonPath);
            return migrated;
        }

        internal static void Save(StockFile file, string path)
        {
            Validate(file);
            string fullPath = Path.GetFullPath(path);
            _ = Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            string temporary = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (FileStream stream = new(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    JsonSerializer.Serialize(stream, file, StockJsonContext.Default.StockFile);
                    stream.Flush(flushToDisk: true);
                }
                File.Move(temporary, fullPath, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporary))
                {
                    File.Delete(temporary);
                }
            }
        }

        private static InvalidDataException InvalidFile(string path, Exception inner)
        {
            return new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                LocalizedText.GetRequired("Stock.InvalidFile"), path), inner);
        }

        private static void Validate(StockFile file)
        {
            if (file.Version != 1 || file.StockSheetInfos == null)
            {
                throw new InvalidDataException("Unsupported or incomplete stock file.");
            }
            // Validate conversions before publishing a migrated file or changing the live manager.
            foreach (StockFileSheet sheet in file.StockSheetInfos)
            {
                _ = sheet.ToSheet();
            }
        }
    }

    [JsonSourceGenerationOptions(WriteIndented = true, AllowDuplicateProperties = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow)]
    [JsonSerializable(typeof(StockFile))]
    internal sealed partial class StockJsonContext : JsonSerializerContext
    {
    }
}
