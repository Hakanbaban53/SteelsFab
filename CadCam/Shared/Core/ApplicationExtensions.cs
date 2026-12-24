using SteelsCAM.CadCam.CAM.Nesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class ApplicationExtensions
    {
        private static int int_0 = 1000;

        [field: CompilerGenerated]
        public static Avalonia.Controls.Window? BaseOwner
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static string SheetStockHoldingDirectory()
        {
            Configuration configuration = Configuration.GetConfiguration();
            return configuration.SheetStockHoldingDirectoryPath;
        }

        public static string GetUniqueGroupPartFileName()
        {
            return Path.Combine(ApplicationPaths.GroupPartsDirectory, GetNextBaseIndex() + ".CCA");
        }

        public static string GetUniqueTmpGroupPartFileName(string string6)
        {
            return Path.Combine(ApplicationPaths.GroupPartsDirectory, GetNextBaseIndex() + string6);
        }

        public static string GetUniqueTmpStandardPartFileName()
        {
            return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, GetNextBaseIndex() + ".CCA");
        }

        public static string GetUniqueTmpStandardPartFileNameWithPrefix(string string6)
        {
            return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, $"{string6}-{GetNextBaseIndex()}.CCA");
        }

        public static string GetUniqueTmpStandardPartFileName(string string6)
        {
            return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, GetNextBaseIndex() + string6);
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
            int_0++;
            return int_0;
        }

        public static void SetBaseIndex(int int1)
        {
            int_0 = int1;
        }

        public static void AddToDictionaryToIncrease<T>(this Dictionary<T, int> dictionary0, T gparam0, int int1) where T : notnull
        {
            ArgumentNullException.ThrowIfNull(dictionary0);
            if (!dictionary0.TryAdd(gparam0, int1))
            {
                dictionary0[gparam0] += int1;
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

        public static List<string> ToList(this StringBuilder stringBuilder0)
        {
            ArgumentNullException.ThrowIfNull(stringBuilder0);
            return [.. stringBuilder0.ToString().Split([Environment.NewLine], StringSplitOptions.RemoveEmptyEntries)];
        }
    }
}
