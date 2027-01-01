using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.CAM.Sheets;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal partial class SaveCamFileCommand(CommonEnums.EApplicationMode applicationMode) : BaseCommand
    {
        private string exportDirectory = "";

        private int existingCounter;

        public bool WorkspaceOnly { get; set; }

        public bool WorkspaceSaved { get; private set; }

        public Func<string, bool>? SaveNesting { get; set; }

        /// <summary>A destination chosen beforehand, for platforms that cannot open the save window.</summary>
        internal (string Path, CommonEnums.FileExtension Format)? Destination { get; init; }

        private int additionalSheetFiles;

        public CommonEnums.EApplicationMode ApplicationMode { get; set; } = applicationMode;

        internal bool ExportCurrentSheetOnly { get; init; }
        internal Action<IReadOnlyList<string>, int>? ProgramsWritten { get; init; }

        public override void Execute()
        {
            WorkspaceSaved = false;
            if (CurrentCanvas is CamCanvas canvas)
            {
                SaveCamFile(canvas);
                // The exports end the save themselves; a saved nesting or a closed window leaves it as the running command.
                if (ReferenceEquals(canvas.CurrentCommand, this))
                {
                    canvas.SetCommand(new NoneCommand());
                }
            }
        }

        private void SaveCamFile(CamCanvas parentCamCanvas)
        {
            if (parentCamCanvas.SelectedPanel == null)
            {
                return;
            }

            string initialDirectory = parentCamCanvas.ConfigurationSettings.ExportDirectoryPath;
            if (ApplicationMode == CommonEnums.EApplicationMode.CAD)
            {
                initialDirectory = parentCamCanvas.ConfigurationSettings.OpenFileDialogFolderPath;
            }
            else if (ApplicationMode == CommonEnums.EApplicationMode.CAM)
            {
                initialDirectory = parentCamCanvas.ConfigurationSettings.ExportDirectoryPath;
            }
            string path = "";
            bool exportEssiOnly = false;
            CommonEnums.FileExtension? selectedFormat;
            string text = "";
            if (parentCamCanvas.MultiSheetFileNames.Count <= 1)
            {
                parentCamCanvas.SaveShapesToMultiSheetDirectory();
            }
            int sheetCount = parentCamCanvas.MultiSheetFileNames.Count;
            SheetInfo sheetInfo = SheetHelper.GetSheet(parentCamCanvas);
            if (sheetInfo?.ToolPath != null && sheetInfo.ToolPath.ParentCamCanvas == null)
            {
                sheetInfo.ToolPath.ParentCamCanvas = parentCamCanvas;
            }
            bool blankSheet = IsBlankSheet(parentCamCanvas);
            List<CommonEnums.FileExtension> formats = WorkspaceOnly ? GetSaveFormats(hasToolPath: false, blankSheet: true)
                : GetSaveFormats(parentCamCanvas.ToolPath.Count > 1, blankSheet);
            if (Destination is { } destination)
            {
                path = destination.Path;
                selectedFormat = destination.Format;
                exportEssiOnly = destination.Format == CommonEnums.FileExtension.ESSI;
                text = Path.GetExtension(path).ToUpperInvariant();
                exportDirectory = Path.GetDirectoryName(path) ?? string.Empty;
            }
            else
            {
                using SaveFileDialogWithPreview otherSaveFileDialogWithPreview = new(ApplicationMode, [.. formats])
                {
                    FileName = "",
                    InitialDirectory = initialDirectory
                };
                if (!ExportCurrentSheetOnly && parentCamCanvas.ConfigurationSettings.PdfExportSettings.IsAddNumberCounterForFileName)
                {
                    otherSaveFileDialogWithPreview.IsExecuteDefaultConfirmSave = false;
                    otherSaveFileDialogWithPreview.FuncCustomConfirmSave = ConfirmSave;
                }
                otherSaveFileDialogWithPreview.SetStockDestination(ApplicationExtensions.SheetStockHoldingDirectory(), blankSheet);
                if (sheetInfo != null)
                {
                    string unit = parentCamCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.EMeasurementUnit.MM ? "mm" : "in";
                    otherSaveFileDialogWithPreview.SetOutputPreview(sheetInfo,
                        $"{sheetInfo.SheetSize.Width:0.###} × {sheetInfo.SheetSize.Height:0.###} {unit}");
                }
                if (!otherSaveFileDialogWithPreview.ShowForSave())
                {
                    return;
                }
                path = otherSaveFileDialogWithPreview.GetFilePath();
                selectedFormat = otherSaveFileDialogWithPreview.SelectedFormat;
                exportEssiOnly = otherSaveFileDialogWithPreview.ExportEssiOnly;
                text = Path.GetExtension(path).ToUpperInvariant();
                exportDirectory = Path.GetDirectoryName(path) ?? string.Empty;
                if (selectedFormat != CommonEnums.FileExtension.CCA)
                {
                    // The next export starts in the folder chosen here.
                    Configuration settings = Configuration.GetConfiguration();
                    settings.ExportDirectoryPath = exportDirectory;
                    Configuration.Save(settings);
                }
            }
            try
            {
                if (text == ".MPG" && ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                {
                    Configuration.GetConfiguration().SelectedEssiFileMethodType = EssiGenerationType.GetEssiGenerationType();
                }
                using OverrideCursor cursor = new(parentCamCanvas);
                switch (text)
                {
                    case ".DXF":
                        {
                            ExportDxfCommand generateDXFCommandV = new()
                            {
                                IsQuickExport = true,
                                ExportDirectory = exportDirectory,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            generateDXFCommandV.SetFileNameUsingDialogMethod(ShowSaveDialog);
                            generateDXFCommandV.ExistingCounter = existingCounter;
                            parentCamCanvas.SetCommand(generateDXFCommandV);
                            parentCamCanvas.CurrentCommand.Execute();
                            break;
                        }
                    case ".MPG":
                        {
                            ExportEssiCommand generateEssiCommandV = new()
                            {
                                OutputWritten = ProgramsWritten,
                                IsQuickExport = false,
                                ExportEssiOnly = exportEssiOnly,
                                ExportDirectory = exportDirectory,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            generateEssiCommandV.SetFileNameUsingDialogMethod(ShowSaveDialog);
                            generateEssiCommandV.ExistingCounter = existingCounter;
                            parentCamCanvas.SetCommand(generateEssiCommandV);
                            parentCamCanvas.CurrentCommand.Execute();
                            break;
                        }
                    case ".PDF":
                        {
                            ExportCamReportCommand otherGeneratePDFCommandV = new(ApplicationMode)
                            {
                                IsQuickExport = true,
                                ExportDirectory = exportDirectory,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path),
                                NameSheetFile = Destination is null ? null : index => NumberedSheetFile(path, index + 1)
                            };
                            parentCamCanvas.SetCommand(otherGeneratePDFCommandV);
                            parentCamCanvas.CurrentCommand.Execute();
                            break;
                        }
                    case ".XLSX":
                        {
                            ExportCamReportCommand generatePDFCommandV = new(ApplicationMode, exportToExcel: true)
                            {
                                IsQuickExport = true,
                                ExportDirectory = exportDirectory,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            parentCamCanvas.SetCommand(generatePDFCommandV);
                            parentCamCanvas.CurrentCommand.Execute();
                            break;
                        }
                    case ".GCODE":
                    case ".CAM":
                    case ".NC":
                        {
                            ExportGCodeCommand generateGCodeCommandV = new()
                            {
                                IsXyPreview = selectedFormat == CommonEnums.FileExtension.XyGCode,
                                OutputWritten = ProgramsWritten,
                                CurrentSheetOnly = ExportCurrentSheetOnly,
                                IsQuickExport = true,
                                ExportDirectory = exportDirectory,
                                ExportFileNameOnly = Path.GetFileNameWithoutExtension(path)
                            };
                            generateGCodeCommandV.SetFileNameUsingDialogMethod(ShowSaveDialog);
                            generateGCodeCommandV.ExistingCounter = existingCounter;
                            generateGCodeCommandV.CurrentFileExtension = Path.GetExtension(path)[1..];
                            parentCamCanvas.SetCommand(generateGCodeCommandV);
                            parentCamCanvas.CurrentCommand.Execute();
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
                                ExportDirectory = exportDirectory,
                                ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path)
                            };
                            generateLXDCommand.SetFileNameUsingDialogMethod(ShowSaveDialog);
                            generateLXDCommand.ExistingCounter = existingCounter;
                            generateLXDCommand.CurrentFileExtension = text;
                            parentCamCanvas.SetCommand(generateLXDCommand);
                            parentCamCanvas.CurrentCommand.Execute();
                            break;
                        }
                    default:
                        break;
                }
                MostRecentlyUsedList.AddToRecentCategory(path);
                Configuration.Save(parentCamCanvas.ConfigurationSettings);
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
            existingCounter = 0;
            if (CurrentCanvas is not CamCanvas canvas)
            {
                return false;
            }

            string filePath = dialog.GetFilePath();
            string extension = Path.GetExtension(filePath).ToUpperInvariant();
            return extension is ".PDF" or ".XLSX"
                ? ConfirmReportSave(dialog, canvas, filePath, extension == ".XLSX")
                : ConfirmOverwrite(dialog, canvas, filePath, canvas.ConfigurationSettings.PdfExportSettings.SymbolBetweenFileNameAndNumber);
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

        private bool ConfirmOverwrite(SaveFileDialogWithPreview saveFileDialogWithPreview, CamCanvas canvas, string filePath, string symbolBetweenFileNameAndNumber)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
            string extension = Path.GetExtension(filePath);
            string? directoryName = Path.GetDirectoryName(filePath);
            if (string.IsNullOrEmpty(directoryName))
            {
                directoryName = Directory.GetCurrentDirectory();
            }
            bool flag = false;
            PdfExportSettings pdfExportSettings = CurrentCanvas.ConfigurationSettings.PdfExportSettings;
            int fileCounterV = pdfExportSettings.FileCounterV7;
            int multiSheetFileNamesCount = canvas.MultiSheetFileNames.Count;
            bool isMultiSheet = multiSheetFileNamesCount > 1;
            bool savesReport = saveFileDialogWithPreview.SelectedFormat == CommonEnums.FileExtension.ESSIPDF;
            string firstPath = string.Empty;
            string path = string.Empty;
            for (int i = fileCounterV; i <= fileCounterV + multiSheetFileNamesCount; i++)
            {
                path = !isMultiSheet || pdfExportSettings.IsExcludeFirstFileFromCounting
                    ? Path.Combine(directoryName, $"{fileNameWithoutExtension}{extension}")
                    : (!Path.GetFileNameWithoutExtension(filePath).Equals(pdfExportSettings.FileCounterV7.ToString(CultureInfo.CurrentCulture), StringComparison.Ordinal)) ? Path.Combine(directoryName, $"{fileNameWithoutExtension}{symbolBetweenFileNameAndNumber}{i}{extension}") : Path.Combine(directoryName, $"{i}{extension}");
                if (pdfExportSettings.IsAddNumberCounterForFileName && pdfExportSettings.IsExcludeFirstFileFromCounting)
                {
                    path = (i != fileCounterV) ? Path.Combine(directoryName, $"{fileNameWithoutExtension}{symbolBetweenFileNameAndNumber}{i - 1}{extension}") : Path.Combine(directoryName, $"{fileNameWithoutExtension}{extension}");
                }
                if (i == fileCounterV)
                {
                    firstPath = path;
                }
                if (File.Exists(path))
                {
                    flag = true;
                    break;
                }
            }
            // The PDF takes its name from the first ESSI file, so it can replace a report even when no ESSI file is there.
            if (!flag && savesReport && FindReportConflict(Path.ChangeExtension(firstPath, ".pdf"), pdfExportSettings, pdfExportSettings,
                CountReportSheets(canvas, isMultiSheet), isMultiSheet) is string report)
            {
                flag = true;
                path = report;
            }
            if (!flag)
            {
                return true;
            }
            MessageBoxResult dialogResult = AskToReplace(saveFileDialogWithPreview, path);
            if (dialogResult == MessageBoxResult.Yes)
            {
                return true;
            }
            if (dialogResult != MessageBoxResult.No)
            {
                return false;
            }

            if (!AskForNumberedName(saveFileDialogWithPreview))
            {
                return false;
            }
            existingCounter = FindExistingFileCounter(filePath, symbolBetweenFileNameAndNumber);
            if (savesReport)
            {
                existingCounter = Math.Max(existingCounter, FindExistingFileCounter(Path.ChangeExtension(filePath, ".pdf"), symbolBetweenFileNameAndNumber));
            }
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

        private static int FindExistingFileCounter(string filePath, string symbolBetweenFileNameAndNumber)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
            string extension = Path.GetExtension(filePath);
            string? directoryName = Path.GetDirectoryName(filePath);
            if (string.IsNullOrEmpty(directoryName))
            {
                directoryName = Directory.GetCurrentDirectory();
            }
            bool flag = LeadingDigits().IsMatch(fileNameWithoutExtension);
            string text = flag ? $"{symbolBetweenFileNameAndNumber}*" : $"{fileNameWithoutExtension}{symbolBetweenFileNameAndNumber}*";
            DirectoryInfo directoryInfo = new(directoryName);
            IEnumerable<FileInfo> source = directoryInfo.EnumerateFiles(text + extension, SearchOption.TopDirectoryOnly).OrderByNaturalDescending(fileInfo => fileInfo.Name);
            if (flag)
            {
                source = source.Where(otherFileInfo => LeadingAsciiDigits().IsMatch(Path.GetFileName(otherFileInfo.Name)));
            }
            string[] numberedNames = [.. source.Select(file => Path.GetFileNameWithoutExtension(file.Name)).Where(HasTrailingDigits)];
            if (numberedNames.Length == 0)
            {
                return -1;
            }
            int length = numberedNames[0].Length;
            IEnumerable<string> otherSource = numberedNames.Where(candidate => candidate.Length == length);
            string lastName = otherSource.OrderBy(result => result).Last();
            return ParseFileNumber(lastName, symbolBetweenFileNameAndNumber);
        }

        private static int ParseFileNumber(string fileName, string symbolBetweenFileNameAndNumber)
        {
            int result;
            if (!string.IsNullOrEmpty(symbolBetweenFileNameAndNumber))
            {
                string s = fileName.Split([.. symbolBetweenFileNameAndNumber]).Last();
                _ = int.TryParse(s, out result);
                return result;
            }
            List<char> list = [.. fileName.ToCharArray()];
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

        public static string Reverse(string text)
        {
            ArgumentNullException.ThrowIfNull(text);
            char[] array = text.ToCharArray();
            Array.Reverse(array);
            return new string(array);
        }

        private static bool HasTrailingDigits(string? text)
        {
            return text != null && TrailingDigits().IsMatch(text);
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

        internal static bool IsBlankSheet(CamCanvas canvas)
        {
            return canvas.MultiSheetFileNames.Count <= 1 && canvas.DataModel.ActiveDrawingObjectCount == 0
                && canvas.DataModel.DimensionLayer?.Objects.Any() != true
                && canvas.RemnantShape == null && canvas.RemnantShapes.IsNullOrEmpty();
        }

        private static string NumberedSheetFile(string path, int number)
        {
            string name = string.Create(System.Globalization.CultureInfo.InvariantCulture,
                $"{Path.GetFileNameWithoutExtension(path)}-{number}{Path.GetExtension(path)}");
            return Path.Combine(Path.GetDirectoryName(path) ?? string.Empty, name);
        }

        private string ShowSaveDialog(CamCanvas camCanvas, CommonEnums.FileExtension fileExtension, SheetInfo sheetInfo)
        {
            if (Destination is { } destination)
            {
                // Sheets after the first are numbered instead of asking for each name.
                return NumberedSheetFile(destination.Path, ++additionalSheetFiles + 1);
            }

            string initialDirectory = exportDirectory;
            using OverrideCursor cursor = new(camCanvas, Avalonia.Input.StandardCursorType.Arrow);
            string result = string.Empty;
            SaveFileDialogWithPreview saveFileDialogWithPreview = new(ApplicationMode, fileExtension)
            {
                FileName = "",
                InitialDirectory = initialDirectory
            };
            using (SaveFileDialogWithPreview otherSaveFileDialogWithPreview = saveFileDialogWithPreview)
            {
                otherSaveFileDialogWithPreview.cmbFileTypes.IsEnabled = false;
                if (sheetInfo == null)
                {
                    otherSaveFileDialogWithPreview.SetOutputPreview(camCanvas);
                }
                else
                {
                    otherSaveFileDialogWithPreview.SetOutputPreview(sheetInfo);
                }
                if (otherSaveFileDialogWithPreview.ShowForSave())
                {
                    string filePath = otherSaveFileDialogWithPreview.GetFilePath();
                    exportDirectory = Path.GetDirectoryName(filePath) ?? string.Empty;
                    result = filePath;
                }
            }
            return result;
        }

    }
}
