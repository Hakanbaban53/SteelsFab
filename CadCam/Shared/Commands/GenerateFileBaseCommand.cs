using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public abstract class GenerateFileBaseCommand : BaseCommand
    {

        private Func<CamCanvas, CommonEnums.FileExtension, SheetInfo, string> func_0;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private bool bool_3;

        [CompilerGenerated]
        private string string_2;

        [CompilerGenerated]
        private int int_0;

        public string ExportDirectory
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public string ExportFileNameOnly
        {
            [CompilerGenerated]
            get
            {
                return string_1;
            }
            [CompilerGenerated]
            set
            {
                string_1 = value;
            }
        }

        public bool IsQuickExport
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        public string CurrentFileExtension
        {
            [CompilerGenerated]
            get
            {
                return string_2;
            }
            [CompilerGenerated]
            set
            {
                string_2 = value;
            }
        }

        public int ExistingCounter
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public void SetFileNameUsingDialogMethod(Func<CamCanvas, CommonEnums.FileExtension, SheetInfo, string> func_1)
        {
            func_0 = func_1;
        }

        protected string GenerateFileNameToSave(CamCanvas wpfcamCanvas_0, string string_3, int int_1, bool bool_4, string string_4, SheetInfo sheetInfo_0)
        {
            string empty = string.Empty;
            if (wpfcamCanvas_0.ConfigurationSettings.PdfExportSettings.IsAddNumberCounterForFileName && func_0 != null)
            {
                empty = Path.Combine(ExportDirectory, string.Format("{0}.{1}", method_0(wpfcamCanvas_0.ConfigurationSettings.PdfExportSettings, string_3, int_1, bool_4), string_4.Trim(".".ToCharArray())));
            }
            else if (int_1 == 0)
            {
                empty = Path.Combine(ExportDirectory, string.Format("{0}.{1}", string_3, string_4.Trim(".".ToCharArray())));
            }
            else
            {
                empty = func_0(wpfcamCanvas_0, method_1(string_4), sheetInfo_0);
                if (string.IsNullOrEmpty(empty))
                {
                    return string.Empty;
                }
                ExportDirectory = Path.GetDirectoryName(empty);
            }
            return empty;
        }

        private string method_0(PdfExportSettings pdfExportSettings_0, string string_3, int int_1, bool bool_4)
        {
            int existingCounter = ExistingCounter;
            if (existingCounter > 0)
            {
                ExistingCounter++;
            }
            return FormatExportStem(pdfExportSettings_0, string_3, int_1, bool_4, existingCounter);
        }

        internal static string FormatExportStem(PdfExportSettings settings, string stem, int sheetIndex, bool multipleSheets, int existingCounter = 0)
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

        protected void UpdateFileCounterV7(string string_3, int int_1, Configuration configuration_0, bool bool_4)
        {
            PdfExportSettings pdfExportSettings = configuration_0.PdfExportSettings;
            if (pdfExportSettings.IsAddNumberCounterForFileName)
            {
                if (pdfExportSettings.IsExcludeFirstFileFromCounting || (int_1 == 1 && !Path.GetFileNameWithoutExtension(string_3).Equals(pdfExportSettings.FileCounterV7.ToString(CultureInfo.InvariantCulture))))
                {
                    int_1--;
                }
                configuration_0.PdfExportSettings.FileCounterV7 += int_1;
                if (bool_4)
                {
                    Configuration.Save(configuration_0);
                    Configuration.ReadAndUpdateLastJobConfig();
                }
            }
        }

        private CommonEnums.FileExtension method_1(string string_3)
        {
            switch (string_3.ToLowerInvariant())
            {
                case "dxf":
                    return CommonEnums.FileExtension.DXF;
                case "gcode":
                    return CommonEnums.FileExtension.XyGCode;
                case "cam":
                    return CommonEnums.FileExtension.GCODE;
                case "essi":
                    return CommonEnums.FileExtension.ESSI;
                case "pdf":
                    return CommonEnums.FileExtension.PDF;
                case ".nc":
                case "nc":
                    return CommonEnums.FileExtension.NC;
                case "lxd":
                case ".lxd":
                    return CommonEnums.FileExtension.LXD;
                default:
                    return CommonEnums.FileExtension.ESSI_PDF;
            }
        }
    }
}
