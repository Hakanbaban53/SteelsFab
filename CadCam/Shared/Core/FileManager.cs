using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam
{
    public class FileManager
    {
        public static void CheckDirectoryExistsOrCreate(string string_0)
        {
            if (!Directory.Exists(string_0))
            {
                Directory.CreateDirectory(string_0);
            }
        }

        public static FileInfo[] GetFiles(string string_0, string string_1)
        {
            DirectoryInfo directoryInfo = new(string_0);
            return directoryInfo.GetFiles(string_1);
        }

        public static void DeleteFile(string string_0)
        {
            try
            {
                if (File.Exists(string_0))
                {
                    File.Delete(string_0);
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void DeleteFiles(string string_0)
        {
            try
            {
                if (!Directory.Exists(string_0))
                {
                    return;
                }
                FileInfo[] files = GetFiles(string_0, "*.*");
                FileInfo[] array = files;
                foreach (FileInfo fileInfo in array)
                {
                    try
                    {
                        fileInfo.Delete();
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        public static Dictionary<CommonEnums.FileExtension, string> GetFilters(params CommonEnums.FileExtension[] fileExtension_0)
        {
            if (fileExtension_0 == null)
            {
                return null;
            }
            fileExtension_0.Select((CommonEnums.FileExtension result) => result).ToList();
            Dictionary<CommonEnums.FileExtension, string> dictionary = new();
            foreach (CommonEnums.FileExtension item in fileExtension_0.ToList())
            {
                switch (item)
                {
                    case CommonEnums.FileExtension.DXF:
                        dictionary.Add(item, string.Format("DXF Files {0} (*{0})", ".DXF"));
                        break;
                    case CommonEnums.FileExtension.ESSI:
                        dictionary.Add(item, string.Format("ESSI Files {0} (*{0})", ".MPG"));
                        break;
                    case CommonEnums.FileExtension.ESSI_PDF:
                        dictionary.Add(item, string.Format("ESSI & PDF Files {0} (*{0})", ".MPG"));
                        break;
                    case CommonEnums.FileExtension.PDF:
                        dictionary.Add(item, string.Format("PDF Files {0} (*{0})", ".PDF"));
                        break;
                    case CommonEnums.FileExtension.XPS:
                        dictionary.Add(item, "XPS (*.xps)");
                        break;
                    case CommonEnums.FileExtension.PRN:
                        dictionary.Add(item, "PRN (*.prn)");
                        break;
                    case CommonEnums.FileExtension.XyGCode:
                        dictionary.Add(item, Localization.LocalizedText.Get("Program.XyPreview"));
                        break;
                    case CommonEnums.FileExtension.GCODE:
                        dictionary.Add(item, Localization.LocalizedText.Get("Program.AjanCam"));
                        break;
                    case CommonEnums.FileExtension.EXCEL:
                        dictionary.Add(item, string.Format("Excel Files {0} (*{0})", ".XLSX"));
                        break;
                    case CommonEnums.FileExtension.CCA:
                        dictionary.Add(item, string.Format("Nested Files {0} (*{0})", ".NEST"));
                        break;
                    case CommonEnums.FileExtension.CAM:
                        dictionary.Add(item, string.Format("CAM Files {0} (*{0})", ".CCM"));
                        break;
                    case CommonEnums.FileExtension.IMAGE:
                        dictionary.Add(item, "IMAGE Files (*.jpg|*.gif|*.png|*.bmp))");
                        break;
                    case CommonEnums.FileExtension.PIPE:
                        dictionary.Add(item, string.Format("Pipe Files {0} (*{0})", ".PIPE"));
                        break;
                    case CommonEnums.FileExtension.NC:
                        dictionary.Add(item, Localization.LocalizedText.Get("Program.AjanNc"));
                        break;
                    case CommonEnums.FileExtension.LXD:
                        dictionary.Add(item, string.Format("LXD Files {0} (*{0})", ".LXD"));
                        break;
                    case CommonEnums.FileExtension.LegacyCca:
                        dictionary.Add(item, Localization.LocalizedText.Get("Messages.CAD_CAM_FILE_FILTER").Split('|', 2)[0].Trim());
                        break;
                    case CommonEnums.FileExtension.Zip:
                        dictionary.Add(item, Localization.LocalizedText.Get("FileDialog.ZipArchive"));
                        break;
                    case CommonEnums.FileExtension.LogoImage:
                        dictionary.Add(item, "*.jpeg, *.png, *.jpg, *.gif");
                        break;
                }
            }
            return dictionary;
        }

        public static string GetFileExtension(CommonEnums.FileExtension fileExtension_0)
        {
            return fileExtension_0 switch
            {
                CommonEnums.FileExtension.DXF => ".DXF",
                CommonEnums.FileExtension.ESSI => ".MPG",
                CommonEnums.FileExtension.ESSI_PDF => ".MPG",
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

        public static string GetFileExtension(string string_0)
        {
            if (string.IsNullOrEmpty(string_0))
            {
                return string.Empty;
            }
            int num = string_0.LastIndexOf('.');
            if (num < 0)
            {
                return string.Empty;
            }
            return string_0.Substring(num);
        }

        public static string GetFileNameWithoutExtension(string string_0)
        {
            if (string.IsNullOrEmpty(string_0))
            {
                return string.Empty;
            }
            int separator = string_0.LastIndexOfAny(['/', '\\']);
            return smethod_0(string_0[(separator + 1)..]);
        }

        private static string smethod_0(string string_0)
        {
            if (string.IsNullOrEmpty(string_0))
            {
                return string_0;
            }
            string string_1 = GetFileExtension(string_0);
            if (string.IsNullOrEmpty(string_1))
            {
                return string_0;
            }
            List<string> allExtensions = CommonConstants.FileExtension.GetAllExtensions();
            if (allExtensions != null && allExtensions.Count != 0)
            {
                if (allExtensions.Any((string text) => text.ToLowerInvariant().Trim() == string_1.ToLowerInvariant().Trim()))
                {
                    return Path.GetFileNameWithoutExtension(string_0);
                }
                return string_0;
            }
            return string_0;
        }

        public static string GetSearchPattern(CommonEnums.FileExtension fileExtension_0)
        {
            string fileExtension = GetFileExtension(fileExtension_0);
            return $"*{fileExtension}";
        }

        public static string SelectFile(params CommonEnums.FileExtension[] types)
        {
            if (types.Length == 0)
            {
                return null;
            }

            Configuration configuration = Configuration.GetConfiguration();
            using OpenFileDialogWithPreview dialog = new(configuration.OpenFileDialogFolderPath, allowMultiple: false, types);
            return dialog.OpenForSelection() ? dialog.SelectedFiles[0] : null;
        }

        public static string SelectSaveFile(string initialDirectory, string fileName, params CommonEnums.FileExtension[] types)
            => SelectSaveFile(null, null, initialDirectory, fileName, types);

        public static string SelectSaveFile(Window owner, string title, string initialDirectory, string fileName,
            params CommonEnums.FileExtension[] types)
        {
            if (types.Length == 0)
            {
                return null;
            }

            using SaveFileDialogWithPreview dialog = new(CommonEnums.eApplicationMode.CAD, types)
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

        internal static bool HasSupportedExtension(string path, CommonEnums.FileExtension[] types)
        {
            string extension = Path.GetExtension(path);
            return types.Any(type => GetSearchPattern(type).Split('|')
                .Any(pattern => string.Equals(pattern.TrimStart('*'), extension, StringComparison.OrdinalIgnoreCase)));
        }

        public static string GetFileNameSuggestion(Configuration configuration_0, CommonEnums.FileExtension fileExtension_0)
        {
            if (fileExtension_0 != CommonEnums.FileExtension.ESSI_PDF && fileExtension_0 != CommonEnums.FileExtension.ESSI && fileExtension_0 != CommonEnums.FileExtension.PDF && fileExtension_0 != CommonEnums.FileExtension.NC)
            {
                return string.Empty;
            }
            return smethod_1(configuration_0.PdfExportSettings.FileNamePrefix, configuration_0.PdfExportSettings.FileCounter);
        }

        private static string smethod_1(string string_0, int int_0)
        {
            return $"{string_0.Trim()}{int_0 + 1}".Trim();
        }

    }
}
