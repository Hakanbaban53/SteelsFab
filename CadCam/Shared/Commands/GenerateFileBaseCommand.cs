using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Globalization;
using System.IO;
using SteelsFab.CadCam.CAM.Sheets;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal abstract class GenerateFileBaseCommand : BaseCommand
    {

        private Func<CamCanvas, CommonEnums.FileExtension, SheetInfo, string>? callback;

        public string? ExportDirectory { get; set; }

        public string? ExportFileNameOnly { get; set; }

        public bool IsQuickExport { get; set; }

        private string? currentFileExtension;

        public string CurrentFileExtension
        {
            get => currentFileExtension ?? throw new UnreachableException("CurrentFileExtension has no value.");
            set => currentFileExtension = value;
        }

        public int ExistingCounter { get; set; }

        public void SetFileNameUsingDialogMethod(Func<CamCanvas, CommonEnums.FileExtension, SheetInfo, string> func1)
        {
            callback = func1;
        }

        protected string GenerateFileNameToSave(CamCanvas wpfcamCanvas0, string? stem, int sheetIndex, bool isMultiple, string currentFileExtension, SheetInfo sheetInfo0)
        {
            string empty = string.Empty;
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            if (wpfcamCanvas0.ConfigurationSettings.PdfExportSettings.IsAddNumberCounterForFileName && callback != null)
            {
                ArgumentNullException.ThrowIfNull(currentFileExtension);
                empty = Path.Combine(ExportDirectory ?? throw new UnreachableException("ExportDirectory has no value."), string.Format(CultureInfo.CurrentCulture, "{0}.{1}", GetExportFileName(wpfcamCanvas0.ConfigurationSettings.PdfExportSettings, stem, sheetIndex, isMultiple), currentFileExtension.Trim(".".ToCharArray())));
            }
            else if (sheetIndex == 0)
            {
                ArgumentNullException.ThrowIfNull(currentFileExtension);
                empty = Path.Combine(ExportDirectory ?? throw new UnreachableException("ExportDirectory has no value."), string.Format(CultureInfo.CurrentCulture, "{0}.{1}", stem, currentFileExtension.Trim(".".ToCharArray())));
            }
            else
            {
                ArgumentNullException.ThrowIfNull(currentFileExtension);
                empty = (callback ?? throw new UnreachableException("callback has no value."))(wpfcamCanvas0, ParseFileExtension(currentFileExtension), sheetInfo0);
                if (string.IsNullOrEmpty(empty))
                {
                    return string.Empty;
                }
                ExportDirectory = Path.GetDirectoryName(empty);
            }
            return empty;
        }

        private string? GetExportFileName(PdfExportSettings pdfExportSettings, string? stem, int sheetIndex, bool multipleSheets)
        {
            int existingCounter = ExistingCounter;
            if (existingCounter > 0)
            {
                ExistingCounter++;
            }
            return FormatExportStem(pdfExportSettings, stem, sheetIndex, multipleSheets, existingCounter);
        }

        internal static string? FormatExportStem(PdfExportSettings settings, string? stem, int sheetIndex, bool multipleSheets, int existingCounter = 0)
        {
            if (existingCounter == 0 && (!multipleSheets || (sheetIndex == 0 && settings.IsExcludeFirstFileFromCounting)))
            {
                return stem;
            }
            int number = Math.Max(1, settings.FileCounterV7) + sheetIndex;
            if (existingCounter != -1 && settings.IsExcludeFirstFileFromCounting && sheetIndex > 0)
            {
                number--;
            }
            if (existingCounter > 0)
            {
                number = existingCounter + 1;
            }
            string suffix = number.ToString(CultureInfo.InvariantCulture);
            return stem == settings.FileCounterV7.ToString(CultureInfo.InvariantCulture)
                ? suffix
                : stem + settings.SymbolBetweenFileNameAndNumber + suffix;
        }

        protected static void UpdateFileCounterV7(string filePath, int savedCount, Configuration configuration0, bool isSheetExport)
        {
            ArgumentNullException.ThrowIfNull(configuration0);
            PdfExportSettings pdfExportSettings = configuration0.PdfExportSettings;
            if (pdfExportSettings.IsAddNumberCounterForFileName)
            {
                if (pdfExportSettings.IsExcludeFirstFileFromCounting || (savedCount == 1 && !Path.GetFileNameWithoutExtension(filePath).Equals(pdfExportSettings.FileCounterV7.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)))
                {
                    savedCount--;
                }
                configuration0.PdfExportSettings.FileCounterV7 += savedCount;
                if (isSheetExport)
                {
                    Configuration.Save(configuration0);
                    Configuration.ReadAndUpdateLastJobConfig();
                }
            }
        }

        private static CommonEnums.FileExtension ParseFileExtension(string currentFileExtension)
        {
            return currentFileExtension.ToUpperInvariant() switch
            {
                "DXF" => CommonEnums.FileExtension.DXF,
                "GCODE" => CommonEnums.FileExtension.XyGCode,
                "CAM" => CommonEnums.FileExtension.GCODE,
                "ESSI" => CommonEnums.FileExtension.ESSI,
                "PDF" => CommonEnums.FileExtension.PDF,
                ".NC" or "NC" => CommonEnums.FileExtension.NC,
                "LXD" or ".LXD" => CommonEnums.FileExtension.LXD,
                _ => CommonEnums.FileExtension.ESSIPDF,
            };
        }
    }
}
