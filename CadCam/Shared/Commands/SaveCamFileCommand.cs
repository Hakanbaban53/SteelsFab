using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.DrawingDialogs;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.CAM.Reports;
using SteelsCAM.CadCam.CAM.Sheets;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal partial class SaveCamFileCommand(CommonEnums.EApplicationMode eApplicationMode1) : BaseCommand
    {
        private string string_0 = "";

        private int int_0;

        public bool WorkspaceOnly { get; set; }

        public bool WorkspaceSaved { get; private set; }

        public Func<string, bool>? SaveNesting { get; set; }

        [field: CompilerGenerated]
        public CommonEnums.EApplicationMode ApplicationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = eApplicationMode1;

        internal bool GCodeOnly { get; init; }
        internal bool ExportCurrentSheetOnly { get; init; }
        internal Action<IReadOnlyList<string>, int>? GCodeWritten { get; init; }

        public override void Execute()
        {
            WorkspaceSaved = false;
            if (CurrentCanvas is CamCanvas canvas)
            {
                Method0(canvas);
            }
        }

        private void Method0(CamCanvas wpfcamCanvas_0)
        {
            if (GCodeOnly && (!wpfcamCanvas_0.IsToolPathCurrent || wpfcamCanvas_0.SelectedPanel == null ||
                ((ExportCurrentSheetOnly || wpfcamCanvas_0.MultiSheetFileNames.Count <= 1) &&
                    wpfcamCanvas_0.ToolPath.Count < 2)))
            {
                _ = Common.ShowMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE", "EXPORT_ERROR", MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (wpfcamCanvas_0.SelectedPanel == null)
            {
                return;
            }

            string initialDirectory = wpfcamCanvas_0.ConfigurationSettings.ExportDirectoryPath;
            if (ApplicationMode == CommonEnums.EApplicationMode.CAD)
            {
                initialDirectory = wpfcamCanvas_0.ConfigurationSettings.OpenFileDialogFolderPath;
            }
            else if (ApplicationMode == CommonEnums.EApplicationMode.CAM)
            {
                initialDirectory = wpfcamCanvas_0.ConfigurationSettings.ExportDirectoryPath;
            }
            string path = "";
            bool exportEssiOnly = false;
            CommonEnums.FileExtension? selectedFormat;
            string text = "";
            if (wpfcamCanvas_0.MultiSheetFileNames.Count <= 1)
            {
                wpfcamCanvas_0.SaveShapesToMultiSheetDirectory();
            }
            int sheetCount = wpfcamCanvas_0.MultiSheetFileNames.Count;
            SheetInfo sheetInfo = SheetHelper.GetSheet(wpfcamCanvas_0);
            if (sheetInfo?.ToolPath != null && sheetInfo.ToolPath.ParentCamCanvas == null)
            {
                sheetInfo.ToolPath.ParentCamCanvas = wpfcamCanvas_0;
            }
            bool blankSheet = sheetCount == 1 && wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count == 0
                && wpfcamCanvas_0.DataModel.DimensionLayer?.Objects.Any() != true
                && wpfcamCanvas_0.RemnantShape == null && wpfcamCanvas_0.RemnantShapes.IsNullOrEmpty();
            List<CommonEnums.FileExtension> formats = GCodeOnly
                ? [CommonEnums.FileExtension.XyGCode, CommonEnums.FileExtension.GCODE, CommonEnums.FileExtension.NC]
                : WorkspaceOnly ? GetSaveFormats(hasToolPath: false, blankSheet: true)
                : GetSaveFormats(wpfcamCanvas_0.ToolPath.Count > 1, blankSheet);
            SaveFileDialogWithPreview saveFileDialogWithPreview = new(ApplicationMode, [.. formats])
            {
                FileName = "",
                InitialDirectory = initialDirectory
            };
            using (SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview)
            {
                if (!ExportCurrentSheetOnly && wpfcamCanvas_0.ConfigurationSettings.PdfExportSettings.IsAddNumberCounterForFileName)
                {
                    saveFileDialogWithPreview2.IsExecuteDefaultConfirmSave = false;
                    saveFileDialogWithPreview2.FuncCustomConfirmSave = ConfirmSave;
                }
                saveFileDialogWithPreview2.SetStockDestination(ApplicationExtensions.SheetStockHoldingDirectory(), blankSheet);
                if (sheetInfo != null)
                {
                    string unit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit == CommonEnums.EMeasurementUnit.MM ? "mm" : "in";
                    saveFileDialogWithPreview2.SetOutputPreview(sheetInfo,
                        $"{sheetInfo.SheetSize.Width:0.###} × {sheetInfo.SheetSize.Height:0.###} {unit}");
                }
                if (!saveFileDialogWithPreview2.ShowForSave())
                {
                    return;
                }
                path = saveFileDialogWithPreview2.GetFilePath();
                selectedFormat = saveFileDialogWithPreview2.SelectedFormat;
                exportEssiOnly = saveFileDialogWithPreview2.ExportEssiOnly;
                text = Path.GetExtension(path).ToUpperInvariant();
                string_0 = Path.GetDirectoryName(path) ?? string.Empty;
            }
            try
            {
                if (text == ".MPG" && ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                {
                    Configuration.GetConfiguration().SelectedEssiFileMethodType = EssiGenerationType.GetEssiGenerationType();
                }
                using OverrideCursor cursor = new(wpfcamCanvas_0);
                switch (text)
                {
                    case ".DXF":
                        {
                            ExportDxfCommand generateDXFCommandV = new()
                            {
                                IsQuickExport = true,
                                ExportDirectory = string_0,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            generateDXFCommandV.SetFileNameUsingDialogMethod(Method7);
                            generateDXFCommandV.ExistingCounter = int_0;
                            wpfcamCanvas_0.SetCommand(generateDXFCommandV);
                            wpfcamCanvas_0.CurrentCommand.Execute();
                            break;
                        }
                    case ".MPG":
                        {
                            ExportEssiCommand generateEssiCommandV = new()
                            {
                                IsQuickExport = false,
                                ExportEssiOnly = exportEssiOnly,
                                ExportDirectory = string_0,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            generateEssiCommandV.SetFileNameUsingDialogMethod(Method7);
                            generateEssiCommandV.ExistingCounter = int_0;
                            wpfcamCanvas_0.SetCommand(generateEssiCommandV);
                            wpfcamCanvas_0.CurrentCommand.Execute();
                            break;
                        }
                    case ".PDF":
                        {
                            ExportCamReportCommand generatePDFCommandV2 = new(ApplicationMode)
                            {
                                IsQuickExport = true,
                                ExportDirectory = string_0,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            wpfcamCanvas_0.SetCommand(generatePDFCommandV2);
                            wpfcamCanvas_0.CurrentCommand.Execute();
                            break;
                        }
                    case ".XLSX":
                        {
                            ExportCamReportCommand generatePDFCommandV = new(ApplicationMode, bool5: true)
                            {
                                IsQuickExport = true,
                                ExportDirectory = string_0,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            wpfcamCanvas_0.SetCommand(generatePDFCommandV);
                            wpfcamCanvas_0.CurrentCommand.Execute();
                            break;
                        }
                    case ".GCODE":
                    case ".CAM":
                    case ".NC":
                        {
                            ExportGCodeCommand generateGCodeCommandV = new()
                            {
                                IsXyPreview = selectedFormat == CommonEnums.FileExtension.XyGCode,
                                OutputWritten = GCodeWritten,
                                CurrentSheetOnly = ExportCurrentSheetOnly,
                                IsQuickExport = true,
                                ExportDirectory = string_0,
                                ExportFileNameOnly = Path.GetFileNameWithoutExtension(path)
                            };
                            generateGCodeCommandV.SetFileNameUsingDialogMethod(Method7);
                            generateGCodeCommandV.ExistingCounter = int_0;
                            generateGCodeCommandV.CurrentFileExtension = Path.GetExtension(path)[1..];
                            wpfcamCanvas_0.SetCommand(generateGCodeCommandV);
                            wpfcamCanvas_0.CurrentCommand.Execute();
                            return;
                        }
                    case ".CCA":
                    case ".NEST":
                        WorkspaceSaved = SaveNesting?.Invoke(Path.GetFileNameWithoutExtension(path)) == true;
                        if (!WorkspaceSaved)
                        {
                            return;
                        }
                        break;
                    case ".LXD":
                        {
                            GenerateLXDCommand generateLXDCommand = new()
                            {
                                IsQuickExport = true,
                                ExportDirectory = string_0,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            generateLXDCommand.SetFileNameUsingDialogMethod(Method7);
                            generateLXDCommand.ExistingCounter = int_0;
                            generateLXDCommand.CurrentFileExtension = text;
                            wpfcamCanvas_0.SetCommand(generateLXDCommand);
                            wpfcamCanvas_0.CurrentCommand.Execute();
                            break;
                        }
                    default:
                        break;
                }
                MostRecentlyUsedList.AddToRecentCategory(path);
                Configuration.Save(wpfcamCanvas_0.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            catch (IOException ex)
            {
                _ = Common.ShowMessage(ex.Message, "EXPORT_ERROR", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            catch (Exception ex2) when (ErrorPolicy.IsRecoverable(ex2))
            {
                ExceptionHelper.LogError(ex2);
                _ = Common.ShowMessage(ex2.Message, "EXPORT_ERROR", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        private bool ConfirmSave(SaveFileDialogWithPreview dialog)
        {
            int_0 = 0;
            if (CurrentCanvas is not CamCanvas canvas)
            {
                return false;
            }

            string filePath = dialog.GetFilePath();
            string extension = Path.GetExtension(filePath).ToUpperInvariant();
            return extension is ".PDF" or ".XLSX"
                ? ConfirmReportSave(dialog, canvas, filePath, extension == ".XLSX")
                : Method2(dialog, canvas.MultiSheetFileNames.Count, filePath, canvas.ConfigurationSettings.PdfExportSettings.SymbolBetweenFileNameAndNumber);
        }

        private static bool ConfirmReportSave(SaveFileDialogWithPreview dialog, CamCanvas canvas, string path, bool excel)
        {
            Configuration settings = canvas.ConfigurationSettings;
            PdfExportSettings naming = settings.PdfExportSettings;
            PdfExportSettings report = excel ? settings.ExcelExportSettings : naming;
            string extension = excel ? ".xlsx" : report.SavePdfSeparately ? ".pdf" : ".PDF";
            path = Path.ChangeExtension(path, extension);
            bool multipleSheets = canvas.MultiSheetFileNames.Count > 1;
            int reportSheetCount = report.SavePdfSeparately ? CountReportSheets(canvas, multipleSheets) : 0;
            string? conflict = FindReportConflict(path, naming, report, reportSheetCount, multipleSheets);
            if (conflict != null)
            {
                switch (AskToReplace(dialog, conflict))
                {
                    case MessageBoxResult.Yes:
                        break;
                    case MessageBoxResult.No:
                        if (!AskForNumberedName(dialog))
                        {
                            return false;
                        }

                        path = FindNumberedReportPath(path, naming, report, reportSheetCount, multipleSheets);
                        break;
                    case MessageBoxResult.None:
                    case MessageBoxResult.Ok:
                    case MessageBoxResult.Cancel:
                    default:
                        return false;
                }
            }
            dialog.SetConfirmedFilePath(path);
            return true;
        }

        private static int CountReportSheets(CamCanvas canvas, bool multipleSheets)
        {
            bool activeSheetIsReportable = ReportHelper.CanReportSheet(canvas.CurrentSheetReplicateCount, canvas.ToolPath.Count);
            if (!multipleSheets)
            {
                return activeSheetIsReportable ? 1 : 0;
            }

            int count = 0;
            foreach (string file in canvas.MultiSheetFileNames)
            {
                if (string.Equals(file, canvas.SelectedPanel?.Name, StringComparison.OrdinalIgnoreCase))
                {
                    if (activeSheetIsReportable)
                    {
                        count++;
                    }
                }
                else if (SheetHelper.LoadSheet(file, out SheetInfo? sheet) && ReportHelper.CanReportSheet(sheet.ReplicationCount, sheet.ToolPath.Count))
                {
                    count++;
                }
            }
            return count;
        }

        internal static string FindNumberedReportPath(string path, PdfExportSettings naming, PdfExportSettings report,
            int reportSheetCount, bool multipleSheets)
        {
            string directory = Path.GetDirectoryName(path) ?? string.Empty;
            string stem = Path.GetFileNameWithoutExtension(path);
            string extension = Path.GetExtension(path);
            for (long number = Math.Max(1, naming.FileCounterV7); ; number++)
            {
                string suffix = number.ToString(CultureInfo.InvariantCulture);
                string candidate = Path.Combine(directory, stem + naming.SymbolBetweenFileNameAndNumber + suffix + extension);
                if (FindReportConflict(candidate, naming, report, reportSheetCount, multipleSheets) == null)
                {
                    return candidate;
                }
            }
        }

        private static string? FindReportConflict(string path, PdfExportSettings naming, PdfExportSettings report,
            int reportSheetCount, bool multipleSheets)
        {
            if (!report.SavePdfSeparately)
            {
                return File.Exists(path) ? path : null;
            }

            if (reportSheetCount == 0)
            {
                return null;
            }

            string directory = Path.GetDirectoryName(path) ?? string.Empty;
            string stem = Path.GetFileNameWithoutExtension(path);
            string extension = Path.GetExtension(path);
            for (int index = 0; index < reportSheetCount; index++)
            {
                string sheetStem = PdfHelper.GenerateFileNameOnly(naming, stem, index, multipleSheets);
                string sheetPath = Path.Combine(directory, sheetStem + extension);
                if (File.Exists(sheetPath))
                {
                    return sheetPath;
                }
            }

            string summaryStem = stem + naming.SymbolBetweenFileNameAndNumber;
            string jobSummary = Path.Combine(directory, summaryStem + "JobSummary" + extension);
            if ((report.ShowTotalCutList || report.ShowTotalJobList) && File.Exists(jobSummary))
            {
                return jobSummary;
            }

            string bevelSummary = Path.Combine(directory, summaryStem + "BevelSummary" + extension);
            return File.Exists(bevelSummary) ? bevelSummary : null;
        }

        private bool Method2(SaveFileDialogWithPreview saveFileDialogWithPreview_0, int int_1, string string_1, string string_2)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_1);
            string extension = Path.GetExtension(string_1);
            string? directoryName = Path.GetDirectoryName(string_1);
            if (string.IsNullOrEmpty(directoryName))
            {
                directoryName = Directory.GetCurrentDirectory();
            }
            bool flag = false;
            PdfExportSettings pdfExportSettings = CurrentCanvas.ConfigurationSettings.PdfExportSettings;
            int fileCounterV = pdfExportSettings.FileCounterV7;
            bool flag2 = int_1 > 1;
            string path = string.Empty;
            for (int i = fileCounterV; i <= fileCounterV + int_1; i++)
            {
                path = !flag2 || pdfExportSettings.IsExcludeFirstFileFromCounting
                    ? Path.Combine(directoryName, $"{fileNameWithoutExtension}{extension}")
                    : (!Path.GetFileNameWithoutExtension(string_1).Equals(pdfExportSettings.FileCounterV7.ToString(CultureInfo.CurrentCulture), StringComparison.Ordinal)) ? Path.Combine(directoryName, $"{fileNameWithoutExtension}{string_2}{i}{extension}") : Path.Combine(directoryName, $"{i}{extension}");
                if (pdfExportSettings.IsAddNumberCounterForFileName && pdfExportSettings.IsExcludeFirstFileFromCounting)
                {
                    path = (i != fileCounterV) ? Path.Combine(directoryName, $"{fileNameWithoutExtension}{string_2}{i - 1}{extension}") : Path.Combine(directoryName, $"{fileNameWithoutExtension}{extension}");
                }
                if (File.Exists(path))
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                return true;
            }
            MessageBoxResult dialogResult = AskToReplace(saveFileDialogWithPreview_0, path);
            if (dialogResult == MessageBoxResult.Yes)
            {
                return true;
            }
            if (dialogResult != MessageBoxResult.No)
            {
                return false;
            }

            if (!AskForNumberedName(saveFileDialogWithPreview_0))
            {
                return false;
            }
            int_0 = FindExistingFileCounter(string_1, string_2);
            return true;
        }

        private static MessageBoxResult AskToReplace(SaveFileDialogWithPreview dialog, string path)
        {
            string name = Path.GetFileName(path);
            string message = $"{name} {dialog.ResourceText("FileAlreadyExists")}{Environment.NewLine}{dialog.ResourceText("DoYouWantToReplaceIt")}";
            return DialogHelper.ShowMessage(dialog, message, dialog.ResourceText("ConfirmSave"),
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        }

        private static bool AskForNumberedName(SaveFileDialogWithPreview dialog)
        {
            return DialogHelper.ShowMessage(dialog, dialog.ResourceText("AddNumberCounterForFileName"),
                        dialog.ResourceText("ConfirmSave"), MessageBoxButtons.YesNo, MessageBoxIcon.Question, noIsCancel: true)
                        == MessageBoxResult.Yes;
        }

        private static int FindExistingFileCounter(string string_1, string string_2)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_1);
            string extension = Path.GetExtension(string_1);
            string? directoryName = Path.GetDirectoryName(string_1);
            if (string.IsNullOrEmpty(directoryName))
            {
                directoryName = Directory.GetCurrentDirectory();
            }
            bool flag = LeadingDigits().IsMatch(fileNameWithoutExtension);
            string text = flag ? $"{string_2}*" : $"{fileNameWithoutExtension}{string_2}*";
            DirectoryInfo directoryInfo = new(directoryName);
            IEnumerable<FileInfo> source = directoryInfo.EnumerateFiles(text + extension, SearchOption.TopDirectoryOnly).OrderByNaturalDescending(fileInfo_0 => fileInfo_0.Name);
            if (flag)
            {
                source = source.Where(fileInfo_0 => LeadingAsciiDigits().IsMatch(Path.GetFileName(fileInfo_0.Name)));
            }
            string[] numberedNames = [.. source.Select(file => Path.GetFileNameWithoutExtension(file.Name)).Where(Method5)];
            if (numberedNames.Length == 0)
            {
                return -1;
            }
            int int_0 = numberedNames[0].Length;
            IEnumerable<string> source4 = numberedNames.Where(text2 => text2.Length == int_0);
            string string_3 = source4.OrderBy(result => result).Last();
            return Method4(string_3, string_2);
        }

        private static int Method4(string string_1, string string_2)
        {
            int result;
            if (!string.IsNullOrEmpty(string_2))
            {
                string s = string_1.Split([.. string_2]).Last();
                _ = int.TryParse(s, out result);
                return result;
            }
            List<char> list = [.. string_1.ToCharArray()];
            string text = string.Empty;
            while (int.TryParse(list.Last().ToString(), out result))
            {
                text += list.Last();
                list.RemoveAt(list.Count - 1);
                if (list.Count == 0)
                {
                    break;
                }
            }
            if (!text.IsNullOrEmpty())
            {
                text = Reverse(text);
                _ = int.TryParse(text, out result);
            }
            return result;
        }

        public static string Reverse(string string1)
        {
            ArgumentNullException.ThrowIfNull(string1);
            char[] array = string1.ToCharArray();
            Array.Reverse(array);
            return new string(array);
        }

        private static bool Method5(string? string_1)
        {
            return string_1 != null && TrailingDigits().IsMatch(string_1);
        }

        [GeneratedRegex(@"^\d+")]
        private static partial Regex LeadingDigits();

        [GeneratedRegex("^[0-9]+")]
        private static partial Regex LeadingAsciiDigits();

        [GeneratedRegex(@"(\d+)$", RegexOptions.CultureInvariant)]
        private static partial Regex TrailingDigits();

        internal static List<CommonEnums.FileExtension> GetSaveFormats(bool hasToolPath, bool blankSheet)
        {
            if (blankSheet)
            {
                return [CommonEnums.FileExtension.CCA];
            }
            if (hasToolPath)
            {
                List<CommonEnums.FileExtension> list =
                [
                    CommonEnums.FileExtension.ESSIPDF,
                    CommonEnums.FileExtension.ESSI,
                    CommonEnums.FileExtension.DXF,
                    CommonEnums.FileExtension.PDF,
                    CommonEnums.FileExtension.XyGCode,
                    CommonEnums.FileExtension.GCODE,
                    CommonEnums.FileExtension.EXCEL,
                    CommonEnums.FileExtension.CCA,
                    CommonEnums.FileExtension.NC,
                    CommonEnums.FileExtension.LXD,
                ];
                return list;
            }
            return [CommonEnums.FileExtension.CCA, CommonEnums.FileExtension.DXF];
        }

        private string Method7(CamCanvas wpfcamCanvas_0, CommonEnums.FileExtension fileExtension_0, SheetInfo sheetInfo_0)
        {
            string initialDirectory = string_0;
            using OverrideCursor cursor = new(wpfcamCanvas_0, Avalonia.Input.StandardCursorType.Arrow);
            string result = string.Empty;
            SaveFileDialogWithPreview saveFileDialogWithPreview = new(ApplicationMode, fileExtension_0)
            {
                FileName = "",
                InitialDirectory = initialDirectory
            };
            using (SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview)
            {
                saveFileDialogWithPreview2.cmbFileTypes.IsEnabled = false;
                if (sheetInfo_0 == null)
                {
                    saveFileDialogWithPreview2.SetOutputPreview(wpfcamCanvas_0);
                }
                else
                {
                    saveFileDialogWithPreview2.SetOutputPreview(sheetInfo_0);
                }
                if (saveFileDialogWithPreview2.ShowForSave())
                {
                    string filePath = saveFileDialogWithPreview2.GetFilePath();
                    string_0 = Path.GetDirectoryName(filePath) ?? string.Empty;
                    result = filePath;
                }
            }
            return result;
        }

    }
}
