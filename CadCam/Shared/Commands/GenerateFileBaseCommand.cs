using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Sheets;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal abstract class GenerateFileBaseCommand : BaseCommand
    {

        private Func<CamCanvas, CommonEnums.FileExtension, SheetInfo, string>? func_0;

        [field: CompilerGenerated]
        public string? ExportDirectory
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? ExportFileNameOnly
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsQuickExport
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private string? currentFileExtension;

        public string CurrentFileExtension
        {
            get => currentFileExtension ?? throw new UnreachableException("CurrentFileExtension has no value.");
            set => currentFileExtension = value;
        }

        [field: CompilerGenerated]
        public int ExistingCounter
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public void SetFileNameUsingDialogMethod(Func<CamCanvas, CommonEnums.FileExtension, SheetInfo, string> func1)
        {
            func_0 = func1;
        }

        protected string GenerateFileNameToSave(CamCanvas wpfcamCanvas0, string? string3, int int1, bool bool4, string string4, SheetInfo sheetInfo0)
        {
            string empty = string.Empty;
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            if (wpfcamCanvas0.ConfigurationSettings.PdfExportSettings.IsAddNumberCounterForFileName && func_0 != null)
            {
                ArgumentNullException.ThrowIfNull(string4);
                empty = Path.Combine(ExportDirectory ?? throw new UnreachableException("ExportDirectory has no value."), string.Format(CultureInfo.CurrentCulture, "{0}.{1}", Method0(wpfcamCanvas0.ConfigurationSettings.PdfExportSettings, string3, int1, bool4), string4.Trim(".".ToCharArray())));
            }
            else if (int1 == 0)
            {
                ArgumentNullException.ThrowIfNull(string4);
                empty = Path.Combine(ExportDirectory ?? throw new UnreachableException("ExportDirectory has no value."), string.Format(CultureInfo.CurrentCulture, "{0}.{1}", string3, string4.Trim(".".ToCharArray())));
            }
            else
            {
                ArgumentNullException.ThrowIfNull(string4);
                empty = (func_0 ?? throw new UnreachableException("func_0 has no value."))(wpfcamCanvas0, Method_1(string4), sheetInfo0);
                if (string.IsNullOrEmpty(empty))
                {
                    return string.Empty;
                }
                ExportDirectory = Path.GetDirectoryName(empty);
            }
            return empty;
        }

        private string? Method0(PdfExportSettings pdfExportSettings_0, string? string_3, int int_1, bool bool_4)
        {
            int existingCounter = ExistingCounter;
            if (existingCounter > 0)
            {
                ExistingCounter++;
            }
            return FormatExportStem(pdfExportSettings_0, string_3, int_1, bool_4, existingCounter);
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

        protected static void UpdateFileCounterV7(string string3, int int1, Configuration configuration0, bool bool4)
        {
            ArgumentNullException.ThrowIfNull(configuration0);
            PdfExportSettings pdfExportSettings = configuration0.PdfExportSettings;
            if (pdfExportSettings.IsAddNumberCounterForFileName)
            {
                if (pdfExportSettings.IsExcludeFirstFileFromCounting || (int1 == 1 && !Path.GetFileNameWithoutExtension(string3).Equals(pdfExportSettings.FileCounterV7.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)))
                {
                    int1--;
                }
                configuration0.PdfExportSettings.FileCounterV7 += int1;
                if (bool4)
                {
                    Configuration.Save(configuration0);
                    Configuration.ReadAndUpdateLastJobConfig();
                }
            }
        }

        private static CommonEnums.FileExtension Method_1(string string_3)
        {
            return string_3.ToUpperInvariant() switch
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
