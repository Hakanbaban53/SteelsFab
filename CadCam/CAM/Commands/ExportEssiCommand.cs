using System.Diagnostics.CodeAnalysis;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.Data;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ExportEssiCommand : GenerateFileBaseCommand
    {

        private CamCanvas Workspace => (CamCanvas)CurrentCanvas;

        public bool ExportEssiOnly { get; set; }

        public DataTable? MaterialThicknessDetails { get; set; }

        /// <summary>Takes the written files instead of the plain saved message.</summary>
        internal Action<IReadOnlyList<string>, int>? OutputWritten { get; init; }

        public ExportEssiCommand()
        {
            CurrentFileExtension = ".MPG".ToLower(CultureInfo.CurrentCulture)[1..];
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DisableMouseMove();
            if (Workspace.ToolPath.Count < 2)
            {
                Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
                _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            else
            {
                if (!ExportHelper.IsValidToExport(Workspace))
                {
                    return;
                }
                if (ExportEssiOnly)
                {
                    ExportSheets();
                }
                else
                {
                    ExportSheetsWithReport();
                }
                CurrentCanvas.EnableMouseMove();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas canvas && canvas.ToolPath.Count > 1;
        }

        private void ExportSheetsWithReport()
        {
            Workspace.MCommandHelper.HandleCancelMove();
            Configuration configuration = Configuration.GetConfiguration();
            string? exportDirectory = ExportDirectory;
            string? exportFileNameOnly = ExportFileNameOnly;
            StockHelper.UpdateSheetStock(Workspace, currentSheetOnly: false);
            List<string> savedFiles = SaveEverySheet(exportFileNameOnly);
            if (!savedFiles.All(fileName => string.IsNullOrEmpty(fileName)))
            {
                Workspace.DataModel.RemoveSelectedObjects();
                CamCanvas.SetFitToScreen();
                string name = Workspace.SelectedPanel?.Name ?? Workspace.CurrentSheetName;
                exportFileNameOnly = savedFiles.First(fileName => !string.IsNullOrEmpty(fileName));
                string reportPath = Path.Combine(exportDirectory ?? throw new UnreachableException("ExportDirectory has no value."), FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + ".pdf");
                bool reportSaved = ReportHelper.CreateSheetReport(name, reportPath, Workspace, savedFiles, configuration.PdfExportSettings, configuration.ExcelExportSettings);
                if (reportSaved)
                {
                    ReportSaved([.. savedFiles.Where(file => !string.IsNullOrEmpty(file)), reportPath]);
                    return;
                }

                _ = DialogHelper.ShowMessage(CurrentCanvas.GetOwnerWindow(), CommonFunction.GetUIMessage("MPG_SAVED_PDF_FAILED"),
                    string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
            }
        }

        private void ExportSheets()
        {
            Workspace.MCommandHelper.HandleCancelMove();
            _ = Configuration.GetConfiguration();
            string? exportFileNameOnly = ExportFileNameOnly;
            ReportSaved([.. SaveEverySheet(exportFileNameOnly).Where(file => !string.IsNullOrEmpty(file))]);
        }

        private void ReportSaved(IReadOnlyList<string> files)
        {
            if (OutputWritten != null && files.Count > 0)
            {
                OutputWritten(files, 0);
                return;
            }

            _ = DialogHelper.ShowMessage(CurrentCanvas.GetOwnerWindow(), CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty,
                MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private List<string> SaveEverySheet(string? suggestedName)
        {
            Configuration configuration = Configuration.GetConfiguration();
            Workspace.SaveShapesToMultiSheetDirectory();
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.ESSI);
            _ = fileNameSuggestion.ToUpper(CultureInfo.CurrentCulture).Equals((suggestedName ?? throw new UnreachableException("ExportFileNameOnly has no value.")).Trim().ToUpper(CultureInfo.CurrentCulture), StringComparison.Ordinal);
            string[] savedFiles = new string[Workspace.MultiSheetFileNames.Count];
            string fileName = string.Empty;
            SheetHelper.ExecuteOnSheetsInSquence(Workspace, (canvas, sheet, sheetIndex, loadSheet) =>
            {
                if (loadSheet)
                {
                    SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
                    Workspace.RebuildCanvasGeometry();
                }
                fileName = GenerateFileNameToSave(canvas, suggestedName, sheetIndex, loadSheet, CurrentFileExtension.ToLower(CultureInfo.CurrentCulture), sheet);
                if (!string.IsNullOrEmpty(fileName))
                {
                    ExportDirectory = Path.GetDirectoryName(fileName) ?? string.Empty;
                    GenerateEssiCodeAsPerV6OrV7(fileName);
                }
                savedFiles[sheetIndex] = fileName;
            }, (canvas, sheet, restoredIndex) =>
            {
                canvas.ClearAll();
                SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
                Workspace.RebuildCanvasGeometry();
            }, isSequential: true);
            UpdateFileCounterV7(fileName, savedFiles.Length, configuration, isSheetExport: false);
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            return [.. savedFiles];
        }

        public void GenerateEssiCodeAsPerV6OrV7(string path)
        {
            if (Workspace.ToolPath.Count == 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }

            StringBuilder program = StartProgram();
            if (Workspace.GetCurrentCamShapes().Exists(part => BevelShapeHelper.HasAnyBevelCloseShape(part)))
            {
                WriteBevelProgram(path, program);
                return;
            }

            bool isPipe = ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam;
            new PlainProgramWriter(program, Workspace.OriginPoint, isPipe)
                .Write(LeadHelper.GetLeadPointsForExport(Workspace.ToolPath));
            if (isPipe)
            {
                SavePipeProgram(path, program);
            }
            else
            {
                SaveProgram(path, string.Join(Environment.NewLine, RoundSmallMoves(program.ToList())));
            }
        }

        private StringBuilder StartProgram()
        {
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder program = new();
            _ = program.AppendLine("3");
            _ = program.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = program.AppendLine(CultureInfo.CurrentCulture, $"Sheet {configuration.SheetWidth}X{configuration.SheetHeight}");
            _ = program.AppendLine(configuration.MaterialId > 0
                ? MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId) : string.Empty);
            _ = program.AppendLine(configuration.MaterialTypeId > 0
                ? MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId) : string.Empty);
            _ = program.AppendLine("+" + (configuration.MaterialThicknessId > 0
                ? MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId) : string.Empty));
            _ = program.AppendLine(CultureInfo.CurrentCulture, $"+{configuration.CuttingOffset}");
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = program.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = program.AppendLine(CultureInfo.CurrentCulture, $"Origin {Workspace.OriginPoint.X}|{Workspace.OriginPoint.Y}");
            _ = program.AppendLine("4");
            return program;
        }

        private void WriteBevelProgram(string path, StringBuilder program)
        {
            LoadMaterialThicknessDetails();
            DataSet dataSet = MaterialThickness.FetchByMaterialThicknessID(Configuration.GetConfiguration().MaterialThicknessId);
            if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
            {
                return;
            }

            double materialCuttingSpeed = dataSet.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
            new BevelProgramWriter(program, Workspace.OriginPoint, materialCuttingSpeed, GetBevelCuttingSpeedForSide)
                .Write(LeadHelper.GetLeadPointsForExport(Workspace.ToolPath));
            SaveProgram(path, string.Join(Environment.NewLine, PrepareAxisProgram(program)));
        }

        private static void SavePipeProgram(string path, StringBuilder program)
        {
            IReadOnlyList<string> lines = ESSIImportExport.ResolvedESSIFileDAngleData(program);
            if (lines.IsNullOrEmpty())
            {
                SaveProgram(path, program.ToString());
                return;
            }

            lines = ESSIImportExport.SetCAngleForSideVerticalLines(ESSIImportExport.ProcessXAndYInterpolation(lines));
            string interpolated = string.Join(Environment.NewLine, lines);
            if (ESSIImportExport.IsDebugFile(path))
            {
                SaveProgram(ESSIImportExport.GenerateFileNameWithoutDebug(path), interpolated);
                SaveProgram(path, program.ToString());
            }
            else
            {
                SaveProgram(path, interpolated);
            }
        }

        private static void SaveProgram(string path, string program)
        {
            if (!string.IsNullOrEmpty(path) && program.Length > 0)
            {
                File.WriteAllText(path, program);
            }
        }

        public void LoadMaterialThicknessDetails()
        {
            try
            {
                DataSet dataSet = MaterialThickness.FetchByMaterialTypeID(Configuration.GetConfiguration().MaterialTypeId);
                if (dataSet != null && dataSet.Tables.Count != 0)
                {
                    MaterialThicknessDetails = dataSet.Tables[0].DefaultView.ToTable("dsMaterialTThicknessDetails", false, "MaterialThicknessId", "Thickness", "Offset", "CuttingSpeed");
                    MaterialThicknessDetails.DefaultView.Sort = "Thickness ASC";
                    MaterialThicknessDetails = MaterialThicknessDetails.DefaultView.ToTable();
                }
            }
            catch (Exception exception) when (exception is DataException or ArgumentException or IOException or
                UnauthorizedAccessException or JsonException or InvalidOperationException)
            {
                ExceptionHelper.LogError(exception);
            }
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public double GetBevelCuttingSpeedForSide(double thickness)
        {
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
            {
                DataRow[] rows = MaterialThicknessDetails.Select("Thickness >= " + thickness.ToString(CultureInfo.InvariantCulture));
                return rows != null && rows.Length != 0
                    ? rows.First()["CuttingSpeed"].ConvertToDoubleSafe()
                    : MaterialThicknessDetails.Rows[^1]["CuttingSpeed"].ConvertToDoubleSafe();
            }
            return -1.0;
        }

        public static void TestsimulationFile(string sourcePath)
        {
            try
            {
                StringBuilder program = new();
                using (StreamReader streamReader = new(sourcePath))
                {
                    _ = program.Append(streamReader.ReadToEnd());
                }
                List<string> lines = PrepareAxisProgram(program);
                if (lines.Count == 0)
                {
                    return;
                }
                string? directoryName = Path.GetDirectoryName(sourcePath);
                string targetName = Path.GetFileNameWithoutExtension(sourcePath) + "_Modified_" + DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff", CultureInfo.CurrentCulture) + ".mpg";
                string targetPath = Path.Combine(directoryName ?? string.Empty, targetName);
                SaveProgram(targetPath, string.Join(Environment.NewLine, lines));
                _ = Common.ShowMessage(string.Format(CultureInfo.CurrentCulture, Localization.LocalizedText.GetRequired("Diagnostics.SavedFile"), targetPath));
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or
                ArgumentException or FormatException or InvalidDataException or InvalidOperationException)
            {
                ExceptionHelper.LogError(exception);
            }
        }

        internal static List<string> PrepareAxisProgram(StringBuilder program)
        {
            List<string> lines = SplitProgramLines(program);
            lines = RoundSmallMoves(lines);
            lines = SmoothCAxisMoves(lines);
            return RemoveRedundantAngleResets(lines);
        }

        private static List<string> RemoveRedundantAngleResets(List<string> lines)
        {
            if (lines.IsNullOrEmpty())
            {
                return lines;
            }
            List<string> list = [];
            for (int i = 0; i < lines.Count; i++)
            {
                string text = lines[i];
                if (text.Contains('#', StringComparison.Ordinal))
                {
                    string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                    if (array.Length <= 1)
                    {
                        continue;
                    }
                    List<string> line = ESSIImportExport.ReadLine(array[0]);
                    if (line.Count < 2)
                    {
                        return lines;
                    }
                    _ = double.TryParse(line[0], out double result);
                    _ = double.TryParse(line[1], out double secondValue);
                    if (result == 0.0 && secondValue == 0.0)
                    {
                        if (line.Count > 2)
                        {
                            list.Add(text);
                        }
                        else if (i + 1 >= lines.Count || !(lines[i + 1].Trim() == "8"))
                        {
                            list.Add(text);
                        }
                    }
                    else
                    {
                        list.Add(text);
                    }
                }
                else
                {
                    list.Add(text);
                }
            }
            return list;
        }

        private static List<string> SplitProgramLines(StringBuilder program)
        {
            List<string> list = program.ToList();
            if (list.IsNullOrEmpty())
            {
                return list;
            }
            List<string> programLines = [];
            for (int i = 0; i < list.Count; i++)
            {
                string text = list[i];
                if (text.Contains('#', StringComparison.Ordinal))
                {
                    string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                    double num;
                    if (array.Length > 1)
                    {
                        num = ESSIImportExport.ExtractDAngleFromEssiCode(array[1]);
                        if (num == 0.0)
                        {
                            string item = $"{array[0]}#+0+0";
                            programLines.Add(item);
                        }
                        else
                        {
                            programLines.Add(text);
                        }
                    }
                }
                else
                {
                    programLines.Add(text);
                }
            }
            return programLines;
        }

        private static List<string> RoundSmallMoves(List<string> lines)
        {
            if (lines.IsNullOrEmpty())
            {
                return lines;
            }
            double essiCodeXYTolerance = Configuration.GetConfiguration().EssiCodeXYTolerance;
            List<string> list = [];
            for (int i = 0; i < lines.Count; i++)
            {
                string text = lines[i];
                if (text.Contains('#', StringComparison.Ordinal))
                {
                    string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                    if (array.Length <= 1)
                    {
                        continue;
                    }
                    List<string> line = ESSIImportExport.ReadLine(array[0]);
                    if (line.Count < 2)
                    {
                        return lines;
                    }
                    _ = double.TryParse(line[0], out double result);
                    _ = double.TryParse(line[1], out double tilt);
                    string empty = (array.Length > 1) ? array[1] : string.Empty;
                    bool flag = Math.Abs(result) > 0.0 && Math.Abs(result) < essiCodeXYTolerance;
                    bool tiltIsSmall = Math.Abs(tilt) > 0.0 && Math.Abs(tilt) < essiCodeXYTolerance;
                    if (!flag && !tiltIsSmall)
                    {
                        list.Add(text);
                        continue;
                    }
                    if (tiltIsSmall)
                    {
                        tilt = 0.0;
                    }
                    if (flag)
                    {
                        result = 0.0;
                    }
                    if (line.Count > 2)
                    {
                        list.Add(text);
                        continue;
                    }
                    string formattedStringV = ESSIImportExport.GetFormattedStringV1(result, tilt, empty);
                    list.Add(formattedStringV);
                    continue;
                }
                if (text is not ['-' or '+', ..])
                {
                    list.Add(text);
                    continue;
                }
                List<string> moveValues = ESSIImportExport.ReadLine(text);
                if (moveValues.Count > 1)
                {
                    _ = double.TryParse(moveValues[0], out double result);
                    _ = double.TryParse(moveValues[1], out double secondMove);
                    bool isFirstSmall = Math.Abs(result) > 0.0 && Math.Abs(result) < essiCodeXYTolerance;
                    bool isSecondSmall = Math.Abs(secondMove) > 0.0 && Math.Abs(secondMove) < essiCodeXYTolerance;
                    if (!isFirstSmall && !isSecondSmall)
                    {
                        list.Add(text);
                        continue;
                    }
                    if (isSecondSmall)
                    {
                        secondMove = 0.0;
                    }
                    if (isFirstSmall)
                    {
                        result = 0.0;
                    }
                    if (moveValues.Count > 2)
                    {
                        list.Add(text);
                        continue;
                    }
                    string otherFormattedStringV = ESSIImportExport.GetFormattedStringV1(result, secondMove, string.Empty);
                    list.Add(otherFormattedStringV);
                }
                else
                {
                    list.Add(text);
                }
            }
            return list;
        }

        private static List<string> SmoothCAxisMoves(List<string> lines)
        {
            if (lines.IsNullOrEmpty())
            {
                return lines;
            }
            _ = new List<Dictionary<int, double>>();
            List<List<CAngleData>> list = [];
            List<string> otherLines = [.. lines];
            for (int i = 0; i < lines.Count; i++)
            {
                string text = lines[i];
                if (!(text.Trim() == "7"))
                {
                    continue;
                }
                List<CAngleData> cAngleDatas = [];
                CAngleData? cAngleData = null;
                CAngleData otherCAngleData = FindCAngleBefore(lines, i);
                cAngleDatas.Add(otherCAngleData);
                while (text.Trim() != "8")
                {
                    i++;
                    if (i >= lines.Count)
                    {
                        throw new InvalidDataException();
                    }
                    text = lines[i];
                    if (!text.Contains('#', StringComparison.Ordinal))
                    {
                        continue;
                    }
                    string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                    double num;
                    if (array.Length > 1)
                    {
                        CAngleData secondCAngleData = new()
                        {
                            Index = i
                        };
                        CAngleData thirdCAngleData = secondCAngleData;
                        num = ESSIImportExport.ExtractCAngleFromEssiCode(array[1]);
                        string[] moveParts = array[0].Split(['+', '-'], StringSplitOptions.RemoveEmptyEntries);
                        switch (moveParts.Length)
                        {
                            case 4:
                                thirdCAngleData.StartAngle = cAngleData?.EndAngle ?? otherCAngleData.EndAngle;
                                thirdCAngleData.EndAngle = num;
                                thirdCAngleData.IsArc = true;
                                break;
                            case 2:
                                thirdCAngleData.StartAngle = num;
                                thirdCAngleData.EndAngle = num;
                                thirdCAngleData.IsArc = false;
                                break;
                            default:
                                break;
                        }
                        cAngleDatas.Add(thirdCAngleData);
                        cAngleData = thirdCAngleData;
                    }
                }
                list.Add(cAngleDatas);
            }
            if (CAngleProcessor.Process(list))
            {
                foreach (List<CAngleData> item in list)
                {
                    foreach (CAngleData angle in item)
                    {
                        if (angle.IsChanged)
                        {
                            ApplyCAngle(otherLines, angle);
                        }
                    }
                    if (item.Count > 1 && item[0].EndAngle != item[1].StartAngle)
                    {
                        item[0].StartAngle = item[1].StartAngle;
                        item[0].EndAngle = item[0].StartAngle;
                        ApplyCAngle(otherLines, item[0]);
                    }
                }
            }
            return otherLines;
        }

        private static void ApplyCAngle(List<string> lines, CAngleData angle)
        {
            int index = angle.Index;
            if (index != -1)
            {
                double endAngle = angle.EndAngle;
                string text = lines[index];
                string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                string prefix = (array.Length > 1) ? array[0] : string.Empty;
                List<string> list = ESSIImportExport.ReadLine(array[0]);
                bool flag = list.Count > 2;
                double num = 999.0;
                if (array.Length > 1)
                {
                    num = ESSIImportExport.ExtractDAngleFromEssiCode(array[1]);
                }
                if (flag)
                {
                    _ = string.Concat(prefix.Skip(2));
                }
                string arg = (endAngle >= 0.0) ? ("+" + endAngle) : endAngle.ToString(CultureInfo.CurrentCulture);
                string arg2 = (num >= 0.0) ? ("+" + num) : num.ToString(CultureInfo.CurrentCulture);
                text = $"{prefix}#{arg}{arg2}";
                lines[index] = text;
            }
        }

        private static CAngleData FindCAngleBefore(List<string> lines, int contourStart)
        {
            CAngleData cAngleData = new()
            {
                Index = -1
            };
            int num = contourStart - 1;
            while (num >= 0)
            {
                string text = lines[num];
                if (!(text.Trim() == "6"))
                {
                    num--;
                    continue;
                }
                while (text.Trim() != "5")
                {
                    num--;
                    if (num < 0)
                    {
                        break;
                    }
                    text = lines[num];
                    if (text.Contains('#', StringComparison.Ordinal))
                    {
                        string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                        if (array.Length > 1)
                        {
                            cAngleData.Index = num;
                            double endAngle = cAngleData.StartAngle = ESSIImportExport.ExtractCAngleFromEssiCode(array[1]);
                            cAngleData.EndAngle = endAngle;
                            cAngleData.IsArc = false;
                            break;
                        }
                    }
                }
                break;
            }
            return cAngleData;
        }

        internal static bool LimitTilt => ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam;

    }
}
