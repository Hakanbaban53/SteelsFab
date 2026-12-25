using SteelsFab.CadCam.CAM.Nesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SteelsFab.Data;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ApplicationExtensions
    {
        private static int baseIndex = 1000;

        public static Avalonia.Controls.Window? BaseOwner { get; set; }

        public static string SheetStockHoldingDirectory()
        {
            Configuration configuration = Configuration.GetConfiguration();
            return configuration.SheetStockHoldingDirectoryPath;
        }

        public static string GetUniqueGroupPartFileName()
        {
            return Path.Combine(ApplicationPaths.GroupPartsDirectory, GetNextBaseIndex() + ".CCA");
        }

        public static string GetUniqueTmpGroupPartFileName(string suffix)
        {
            return Path.Combine(ApplicationPaths.GroupPartsDirectory, GetNextBaseIndex() + suffix);
        }

        public static string GetUniqueTmpStandardPartFileName()
        {
            return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, GetNextBaseIndex() + ".CCA");
        }

        public static string GetUniqueTmpStandardPartFileNameWithPrefix(string prefix)
        {
            return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, $"{prefix}-{GetNextBaseIndex()}.CCA");
        }

        public static string GetUniqueTmpStandardPartFileName(string suffix)
        {
            return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, GetNextBaseIndex() + suffix);
        }

        public static string GetSimulationFileName()
        {
            return Path.Combine(ApplicationPaths.SimulationDirectory, $"Simulation-{Utils.GetCurrentTimeStamp()}-{Guid.NewGuid():N}.CCA");
        }

        internal static bool IsTemporarySimulationJob(string path)
        {
            if (string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path))
            {
                return false;
            }

            string name = Path.GetFileNameWithoutExtension(path);
            return name.StartsWith("Simulation-", StringComparison.Ordinal)
                && Guid.TryParseExact(name[(name.LastIndexOf('-', StringComparison.Ordinal) + 1)..], "N", out _)
                && Path.GetExtension(path).Equals(".CCA", StringComparison.OrdinalIgnoreCase) && string.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), ApplicationPaths.SimulationDirectory,
                OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }

        internal static void DeleteTemporarySimulationJob(string path)
        {
            try
            {
                if (IsTemporarySimulationJob(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(ex);
            }
        }

        public static int GetNextBaseIndex()
        {
            baseIndex++;
            return baseIndex;
        }

        public static void SetBaseIndex(int value)
        {
            baseIndex = value;
        }

        public static void AddToDictionaryToIncrease<T>(this Dictionary<T, int> dictionary, T key, int value) where T : notnull
        {
            ArgumentNullException.ThrowIfNull(dictionary);
            if (!dictionary.TryAdd(key, value))
            {
                dictionary[key] += value;
            }
        }

        public static void DeleteInstanceBaseDirectory()
        {
            HashSet<string> retained = new(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
            List<NestingShape>? shapes = Configuration.GetConfiguration().LastNestingShapes;
            if (shapes != null)
            {
                try
                {
                    foreach (NestingShape shape in shapes)
                    {
                        string? instance = ApplicationPaths.InstanceNameForTemporaryFile(shape.ShapeFilePath);
                        if (instance != null)
                        {
                            _ = retained.Add(instance);
                        }
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
            ApplicationPaths.DeleteUnusedInstanceDirectories(retained);
        }

        public static List<string> ToList(this StringBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            return [.. builder.ToString().Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)];
        }
    }
}
