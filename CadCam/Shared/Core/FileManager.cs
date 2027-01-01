using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class FileManager
    {
        public static void CheckDirectoryExistsOrCreate(string multiSheetDirectory)
        {
            if (!Directory.Exists(multiSheetDirectory))
            {
                _ = Directory.CreateDirectory(multiSheetDirectory);
            }
        }

        public static FileInfo[] GetFiles(string folderPath, string searchPattern)
        {
            DirectoryInfo directoryInfo = new(folderPath);
            return directoryInfo.GetFiles(searchPattern);
        }

        public static void DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        public static void DeleteFiles(string folderPath)
        {
            try
            {
                if (!Directory.Exists(folderPath))
                {
                    return;
                }
                FileInfo[] files = GetFiles(folderPath, "*.*");
                FileInfo[] array = files;
                foreach (FileInfo fileInfo in array)
                {
                    try
                    {
                        fileInfo.Delete();
                    }
                    catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                    {
                    }
                }
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
        }

        public static Dictionary<CommonEnums.FileExtension, string>? GetFilters(params CommonEnums.FileExtension[]? fileExtension)
        {
            if (fileExtension == null)
            {
                return null;
            }
            _ = fileExtension.Select(result => result).ToList();
            Dictionary<CommonEnums.FileExtension, string> dictionary = [];
            foreach (CommonEnums.FileExtension item in fileExtension.ToList())
            {
                switch (item)
                {
                    case CommonEnums.FileExtension.DXF:
                        dictionary.Add(item, string.Format(System.Globalization.CultureInfo.CurrentCulture, "DXF Files {0} (*{0})", ".DXF"));
                        break;
                    case CommonEnums.FileExtension.ESSI:
                        dictionary.Add(item, string.Format(System.Globalization.CultureInfo.CurrentCulture, "ESSI Files {0} (*{0})", ".MPG"));
                        break;
                    case CommonEnums.FileExtension.ESSIPDF:
                        dictionary.Add(item, string.Format(System.Globalization.CultureInfo.CurrentCulture, "ESSI & PDF Files {0} (*{0})", ".MPG"));
                        break;
                    case CommonEnums.FileExtension.PDF:
                        dictionary.Add(item, string.Format(System.Globalization.CultureInfo.CurrentCulture, "PDF Files {0} (*{0})", ".PDF"));
                        break;
                    case CommonEnums.FileExtension.XPS:
                        dictionary.Add(item, "XPS (*.xps)");
                        break;
                    case CommonEnums.FileExtension.PRN:
                        dictionary.Add(item, "PRN (*.prn)");
                        break;
                    case CommonEnums.FileExtension.XyGCode:
                        dictionary.Add(item, Localization.LocalizedText.GetRequired("Program.XyPreview"));
                        break;
                    case CommonEnums.FileExtension.GCODE:
                        dictionary.Add(item, Localization.LocalizedText.GetRequired("Program.AjanCam"));
                        break;
                    case CommonEnums.FileExtension.EXCEL:
                        dictionary.Add(item, string.Format(System.Globalization.CultureInfo.CurrentCulture, "Excel Files {0} (*{0})", ".XLSX"));
                        break;
                    case CommonEnums.FileExtension.CCA:
                        dictionary.Add(item, string.Format(System.Globalization.CultureInfo.CurrentCulture, "Nested Files {0} (*{0})", ".NEST"));
                        break;
                    case CommonEnums.FileExtension.CAM:
                        dictionary.Add(item, string.Format(System.Globalization.CultureInfo.CurrentCulture, "CAM Files {0} (*{0})", ".CCM"));
                        break;
                    case CommonEnums.FileExtension.IMAGE:
                        dictionary.Add(item, "IMAGE Files (*.jpg|*.gif|*.png|*.bmp))");
                        break;
                    case CommonEnums.FileExtension.NC:
                        dictionary.Add(item, Localization.LocalizedText.GetRequired("Program.AjanNc"));
                        break;
                    case CommonEnums.FileExtension.LXD:
                        dictionary.Add(item, string.Format(System.Globalization.CultureInfo.CurrentCulture, "LXD Files {0} (*{0})", ".LXD"));
                        break;
                    case CommonEnums.FileExtension.PIPE:
                    case CommonEnums.FileExtension.LegacyCca:
                        // Obsolete user drawing formats are never offered by a picker.
                        break;
                    case CommonEnums.FileExtension.Zip:
                        dictionary.Add(item, Localization.LocalizedText.GetRequired("FileDialog.ZipArchive"));
                        break;
                    case CommonEnums.FileExtension.LogoImage:
                        dictionary.Add(item, "*.jpeg, *.png, *.jpg, *.gif");
                        break;
                    default:
                        break;
                }
            }
            return dictionary;
        }

        public static string GetFileExtension(CommonEnums.FileExtension fileExtension)
        {
            return fileExtension switch
            {
                CommonEnums.FileExtension.DXF => ".DXF",
                CommonEnums.FileExtension.ESSI => ".MPG",
                CommonEnums.FileExtension.ESSIPDF => ".MPG",
                CommonEnums.FileExtension.PDF => ".PDF",
                CommonEnums.FileExtension.XPS => ".xps",
                CommonEnums.FileExtension.PRN => ".prn",
                CommonEnums.FileExtension.GCODE => ".CAM",
                CommonEnums.FileExtension.XyGCode => CommonConstants.FileExtension.XyGCode,
                CommonEnums.FileExtension.EXCEL => ".XLSX",
                CommonEnums.FileExtension.CCA => ".NEST",
                CommonEnums.FileExtension.CAM => ".CCM",
                CommonEnums.FileExtension.IMAGE => ".jpg|*.gif|*.png|*.bmp",
                CommonEnums.FileExtension.PIPE => ".PIPE",
                CommonEnums.FileExtension.NC => ".NC",
                CommonEnums.FileExtension.LXD => ".LXD",
                CommonEnums.FileExtension.LegacyCca => ".CCA",
                CommonEnums.FileExtension.Zip => ".zip",
                CommonEnums.FileExtension.LogoImage => ".jpeg|*.png|*.jpg|*.gif",
                _ => string.Empty,
            };
        }

        public static string GetFileExtension(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return string.Empty;
            }
            int num = fileName.LastIndexOf('.', StringComparison.Ordinal);
            return num < 0 ? string.Empty : fileName[num..];
        }

        public static string GetFileNameWithoutExtension(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return string.Empty;
            }
            int separator = filePath.LastIndexOfAny(['/', '\\']);
            return RemoveKnownExtension(filePath[(separator + 1)..]);
        }

        private static string RemoveKnownExtension(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return fileName;
            }
            string fileExtension = GetFileExtension(fileName);
            if (string.IsNullOrEmpty(fileExtension))
            {
                return fileName;
            }
            IReadOnlyList<string> allExtensions = CommonConstants.FileExtension.GetAllExtensions();
            return allExtensions != null && allExtensions.Count != 0
                ? allExtensions.Any(text => string.Equals(text.Trim(), fileExtension.Trim(), StringComparison.OrdinalIgnoreCase))
                    ? Path.GetFileNameWithoutExtension(fileName)
                    : fileName
                : fileName;
        }

        public static string GetSearchPattern(CommonEnums.FileExtension otherFileExtension)
        {
            string fileExtension = GetFileExtension(otherFileExtension);
            return $"*{fileExtension}";
        }

        public static string? SelectFile(params CommonEnums.FileExtension[] types)
        {
            ArgumentNullException.ThrowIfNull(types);
            if (types.Length == 0)
            {
                return null;
            }

            Configuration configuration = Configuration.GetConfiguration();
            using OpenFileDialogWithPreview dialog = new(configuration.OpenFileDialogFolderPath, allowMultiple: false, types);
            return dialog.OpenForSelection() ? dialog.SelectedFiles[0] : null;
        }

        public static string? SelectSaveFile(string? initialDirectory, string fileName, params CommonEnums.FileExtension[] types)
        {
            return SelectSaveFile(null, null, initialDirectory, fileName, types);
        }

        public static string? SelectSaveFile(Window? owner, string? title, string? initialDirectory, string fileName,
            params CommonEnums.FileExtension[] types)
        {
            ArgumentNullException.ThrowIfNull(types);
            if (types.Length == 0)
            {
                return null;
            }

            using SaveFileDialogWithPreview dialog = new(CommonEnums.EApplicationMode.CAD, types)
            {
                SelectPathOnly = true,
                InitialDirectory = initialDirectory,
                FileName = fileName
            };
            if (title != null)
            {
                dialog.Resources["TitleSave"] = title;
            }

            return dialog.ShowForSave(owner) ? dialog.GetFilePath() : null;
        }

        /// <summary>
        /// The DXF file a drawing is written to. A file that is already there keeps the letter case of its extension,
        /// because plate.dxf and plate.DXF are two files on Linux.
        /// </summary>
        internal static string GetDxfPath(string path)
        {
            bool isDxf = ".DXF".Equals(Path.GetExtension(path), StringComparison.OrdinalIgnoreCase);
            string fallback = isDxf ? path : Path.ChangeExtension(path, ".DXF");
            return new[] { fallback, Path.ChangeExtension(path, ".DXF"), Path.ChangeExtension(path, ".dxf") }.FirstOrDefault(File.Exists, fallback);
        }

        internal static bool IsObsoleteDrawingPath(string? path)
        {
            return Path.GetExtension(path)?.ToUpperInvariant() is ".CCA" or ".PIPE";
        }

        internal static void RejectObsoleteDrawing(string path)
        {
            if (IsObsoleteDrawingPath(path))
            {
                throw new InvalidDataException(Localization.LocalizedText.GetRequired("Drawing.ObsoleteCadFormat"));
            }
        }

        internal static bool HasSupportedExtension(string path, CommonEnums.FileExtension[] types)
        {
            if (IsObsoleteDrawingPath(path))
            {
                return false;
            }

            string extension = Path.GetExtension(path);
            return types.Any(type => GetSearchPattern(type).Split('|')
                .Any(pattern => string.Equals(pattern.TrimStart('*'), extension, StringComparison.OrdinalIgnoreCase)));
        }

        public static string GetFileNameSuggestion(Configuration configuration, CommonEnums.FileExtension fileExtension)
        {
            if (fileExtension is not CommonEnums.FileExtension.ESSIPDF and not CommonEnums.FileExtension.ESSI and not CommonEnums.FileExtension.PDF and not CommonEnums.FileExtension.NC)
            {
                return string.Empty;
            }

            ArgumentNullException.ThrowIfNull(configuration);
            return BuildNumberedFileName(configuration.PdfExportSettings.FileNamePrefix, configuration.PdfExportSettings.FileCounter);
        }

        private static string BuildNumberedFileName(string fileNamePrefix, int fileCounter)
        {
            return $"{fileNamePrefix.Trim()}{fileCounter + 1}".Trim();
        }

    }
}
