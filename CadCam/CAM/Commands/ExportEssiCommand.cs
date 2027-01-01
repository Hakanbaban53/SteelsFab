using System.Diagnostics.CodeAnalysis;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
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
using SteelsFab.CadCam.CAM.Toolpaths;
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
            configuration.RoundESSI = false;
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
                    if (configuration.RoundESSI)
                    {
                        SaveRounded(fileName);
                    }
                    else
                    {
                        SaveAsV6OrV7(fileName);
                    }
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

        private void SaveRounded(string path)
        {
            ExportEssiCommand exporter = new()
            {
                CurrentCanvas = Workspace
            };
            exporter.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(path);
        }

        private void SaveAsV6OrV7(string path)
        {
            ExportEssiCommand exporter = new()
            {
                CurrentCanvas = Workspace
            };
            exporter.GenerateEssiCodeAsPerV6OrV7(path);
        }

        public void GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string path)
        {
            if (Workspace.ToolPath.Count <= 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder program = new();
            string materialName = string.Empty;
            string materialTypeName = string.Empty;
            string thicknessName = string.Empty;
            if (configuration.MaterialId > 0)
            {
                materialName = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                materialTypeName = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                thicknessName = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            _ = program.AppendLine("3");
            _ = program.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = program.AppendFormat(CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
            _ = program.AppendLine();
            _ = program.AppendLine(materialName);
            _ = program.AppendLine(materialTypeName);
            _ = program.AppendLine(thicknessName);
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = program.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = program.AppendLine("4");
            UnitPoint samePoint = new()
            {
                X = 0.0,
                Y = 0.0
            };
            UnitPoint current = new()
            {
                X = 0.0,
                Y = 0.0
            };
            double positionX = 0.0;
            double positionY = 0.0;
            IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(Workspace.ToolPath);
            for (int i = 0; i < leadPointsForExport.Count; i++)
            {
                LeadPoint leadPoint = leadPointsForExport[i];
                if (leadPoint.DrawObjects == null || leadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                if (leadPoint is RemnantLeadPoint)
                {
                    LeadPoint remnantLead = leadPoint;
                    RemnantTool remnantTool = (RemnantTool)remnantLead.DrawObjects.First();
                    _ = program.AppendLine("5");
                    current = new UnitPoint(positionX, positionY);
                    _ = program.AppendLine(FormatRoundedMove(remnantLead.LeadInPoint, ref current, ref positionX, ref positionY));
                    _ = program.AppendLine("6");
                    _ = program.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!IsSameRoundedPoint(polylinePoints[j], current))
                        {
                            _ = program.AppendLine(FormatRoundedMove(polylinePoints[j], ref current, ref positionX, ref positionY));
                        }
                    }
                    _ = program.AppendLine(FormatRoundedMove(remnantLead.LeadOutPoint, ref current, ref positionX, ref positionY));
                    _ = program.AppendLine("8");
                    continue;
                }
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
                if (closeShapeTool is null)
                {
                    continue;
                }
                _ = program.AppendLine("5");
                current = new UnitPoint(positionX, positionY);
                _ = program.AppendLine(FormatRoundedMove(leadPoint.LeadInPoint, ref current, ref positionX, ref positionY));
                _ = program.AppendLine("6");
                _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? program.AppendLine("9") : program.AppendLine("7");
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        UnitPoint ccwContourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                        UnitPoint ccwArcStart = new()
                        {
                            X = current.XWhole,
                            Y = current.YWhole
                        };
                        _ = program.AppendLine(FormatRoundedMove(ccwContourStart, ref current, ref positionX, ref positionY) + FormatRoundedOffset(leadPoint.LeadInArcCenterPoint, ref ccwArcStart) + "+");
                    }
                    else
                    {
                        _ = program.AppendLine(FormatRoundedMove(leadPoint.LeadInPoint, ref current, ref positionX, ref positionY));
                    }
                }
                else
                {
                    UnitPoint cwContourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        UnitPoint cwArcStart = new()
                        {
                            X = current.XWhole,
                            Y = current.YWhole
                        };
                        _ = program.AppendLine(FormatRoundedMove(cwContourStart, ref current, ref positionX, ref positionY) + FormatRoundedOffset(leadPoint.LeadInArcCenterPoint, ref cwArcStart) + "+");
                    }
                    else
                    {
                        _ = program.AppendLine(FormatRoundedMove(leadPoint.LeadInPoint, ref current, ref positionX, ref positionY));
                    }
                }
                List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
                for (int k = 0; k < drawingObjects.Count; k++)
                {
                    IDrawObject drawObject = drawingObjects[k];
                    switch (drawObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                double sweepDegrees = Math.Abs(curveTool.CurveParam.SweepAngle);
                                double curveLength = Math.PI * 2.0 * curveTool.CurveParam.Radius * (sweepDegrees / 360.0);
                                if (!(curveLength < 0.01))
                                {
                                    if (!IsSameRoundedPoint(curveTool.CurveParam.StartPoint, current))
                                    {
                                        _ = program.AppendLine(FormatRoundedMove(curveTool.CurveParam.StartPoint, ref current, ref positionX, ref positionY));
                                    }
                                    UnitPoint curveStart = new()
                                    {
                                        X = current.XWhole,
                                        Y = current.YWhole
                                    };
                                    _ = program.AppendLine(FormatRoundedMove(curveTool.CurveParam.EndPoint, ref current, ref positionX, ref positionY) + FormatRoundedOffset(curveTool.CurveParam.CenterPoint, ref curveStart) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+"));
                                }
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint circleStartPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                _ = program.AppendLine(FormatRoundedMove(circleStartPoint, ref current, ref positionX, ref positionY));
                                UnitPoint circleStart = new()
                                {
                                    X = current.XWhole,
                                    Y = current.YWhole
                                };
                                _ = program.AppendLine(FormatRoundedOffset(samePoint, ref samePoint) + FormatRoundedOffset(circleTool.CircleParam.CenterPoint, ref current) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+"));
                                current = RoundPoint(circleStart);
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!IsSameRoundedPoint(arcTool.ArcParam.StartPoint, current))
                                {
                                    _ = program.AppendLine(FormatRoundedMove(arcTool.ArcParam.StartPoint, ref current, ref positionX, ref positionY));
                                }
                                UnitPoint arcStart = new()
                                {
                                    X = current.XWhole,
                                    Y = current.YWhole
                                };
                                _ = program.AppendLine(FormatRoundedMove(arcTool.ArcParam.EndPoint, ref current, ref positionX, ref positionY) + FormatRoundedOffset(arcTool.ArcParam.CenterPoint, ref arcStart) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+"));
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < otherPolylinePoints.Length - 1; l++)
                    {
                        if (!IsSameRoundedPoint(otherPolylinePoints[l], current))
                        {
                            _ = program.AppendLine(FormatRoundedMove(otherPolylinePoints[l], ref current, ref positionX, ref positionY));
                        }
                    }
                    if (k == drawingObjects.Count - 1 && !IsSameRoundedPoint(otherPolylinePoints[^1], current))
                    {
                        _ = program.AppendLine(FormatRoundedMove(otherPolylinePoints[^1], ref current, ref positionX, ref positionY));
                    }
                }
                if (leadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                {
                    _ = program.AppendLine("10");
                    continue;
                }
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        UnitPoint ccwContourEnd = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                        if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                        {
                            if (!IsSameRoundedPoint(ccwContourEnd, current))
                            {
                                _ = program.AppendLine(FormatRoundedMove(ccwContourEnd, ref current, ref positionX, ref positionY));
                            }
                            UnitPoint ccwLeadOutStart = new()
                            {
                                X = current.XWhole,
                                Y = current.YWhole
                            };
                            _ = program.AppendLine(FormatRoundedMove(leadPoint.LeadOutPoint, ref current, ref positionX, ref positionY) + FormatRoundedOffset(leadPoint.LeadOutArcCenterPoint, ref ccwLeadOutStart) + "+");
                        }
                    }
                    else if (leadPoint.LeadOutLength > 0.0)
                    {
                        _ = program.AppendLine(FormatRoundedMove(leadPoint.LeadOutPoint, ref current, ref positionX, ref positionY));
                    }
                }
                else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                {
                    UnitPoint cwContourEnd = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                    if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                    {
                        if (!IsSameRoundedPoint(cwContourEnd, current))
                        {
                            _ = program.AppendLine(FormatRoundedMove(cwContourEnd, ref current, ref positionX, ref positionY));
                        }
                        UnitPoint cwLeadOutStart = new()
                        {
                            X = current.XWhole,
                            Y = current.YWhole
                        };
                        _ = program.AppendLine(FormatRoundedMove(leadPoint.LeadOutPoint, ref current, ref positionX, ref positionY) + FormatRoundedOffset(leadPoint.LeadOutArcCenterPoint, ref cwLeadOutStart) + "+");
                    }
                }
                else if (leadPoint.LeadOutLength > 0.0)
                {
                    _ = program.AppendLine(FormatRoundedMove(leadPoint.LeadOutPoint, ref current, ref positionX, ref positionY));
                }
                _ = program.AppendLine("8");
            }
            using Stream stream = new FileStream(path, FileMode.Create);
            if (File.Exists(path))
            {
                using StreamWriter streamWriter = new(stream);
                streamWriter.Write(program.ToString());
                streamWriter.Close();
            }
            stream.Close();
        }

        private static string FormatRoundedMove(UnitPoint target, ref UnitPoint current, ref double positionX, ref double positionY)
        {
            UnitPoint move = target - current;
            current = target;
            double x = move.XWhole.Round(1);
            double y = move.YWhole.Round(1);
            double essiX = x * 10.0;
            double essiY = y * 10.0;
            positionX += x;
            positionY += y;
            return ((essiX >= 0.0) ? ("+" + essiX) : essiX.ToString(CultureInfo.CurrentCulture)) + ((essiY >= 0.0) ? ("+" + essiY) : essiY.ToString(CultureInfo.CurrentCulture));
        }

        private static string FormatRoundedOffset(UnitPoint center, ref UnitPoint start)
        {
            UnitPoint offset = center - start;
            start = RoundPoint(center);
            double x = offset.XWhole.Round(1);
            double y = offset.YWhole.Round(1);
            double essiX = x * 10.0;
            double essiY = y * 10.0;
            return ((essiX >= 0.0) ? ("+" + essiX) : essiX.ToString(CultureInfo.CurrentCulture)) + ((essiY >= 0.0) ? ("+" + essiY) : essiY.ToString(CultureInfo.CurrentCulture));
        }

        private static UnitPoint RoundPoint(UnitPoint point)
        {
            return new UnitPoint(Math.Round(point.X, 1), Math.Round(point.Y, 1));
        }

        internal static bool IsSameRoundedPoint(UnitPoint first, UnitPoint second)
        {
            UnitPoint difference = first - second;
            double x = ToRoundedEssiUnits(difference.X);
            double y = ToRoundedEssiUnits(difference.Y);
            return x == 0.0 && y == 0.0;
        }

        private static double ToRoundedEssiUnits(double value)
        {
            return Math.Round(value, 1) * 10.0;
        }

        internal static string FormatOffset(UnitPoint target, ref UnitPoint current)
        {
            UnitPoint move = target - current;
            current = target;
            double x = move.X;
            double y = move.Y;
            double essiX = x * 10.0;
            double essiY = y * 10.0;
            string xText = essiX.DecimalPlaceNoRounding();
            string yText = essiY.DecimalPlaceNoRounding();
            return ((essiX >= 0.0) ? ("+" + xText) : xText) + ((essiY >= 0.0) ? ("+" + yText) : yText);
        }

        internal static string FormatMove(UnitPoint target, ref UnitPoint current, ref double positionX, ref double positionY)
        {
            UnitPoint move = target - current;
            current = target;
            double x = move.X;
            double y = move.Y;
            double essiX = x * 10.0;
            double essiY = y * 10.0;
            positionX += x;
            positionY += y;
            string xText = essiX.DecimalPlaceNoRounding();
            string yText = essiY.DecimalPlaceNoRounding();
            return ((essiX >= 0.0) ? ("+" + xText) : xText) + ((essiY >= 0.0) ? ("+" + yText) : yText);
        }

        internal static bool IsSamePoint(UnitPoint first, UnitPoint second)
        {
            return first.EqualsInPrecision(second, CommonConstants.EssiPrecision);
        }

        public void GenerateEssiCodeAsPerV6OrV7(string path)
        {
            if (HasBevelShapes())
            {
                WriteBevelProgram(path);
            }
            else
            {
                WriteFlatProgram(path);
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

        private void WriteBevelProgram(string path)
        {
            if (Workspace.ToolPath.Count <= 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder program = new();
            string materialName = string.Empty;
            string materialTypeName = string.Empty;
            string thicknessName = string.Empty;
            if (configuration.MaterialId > 0)
            {
                materialName = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                materialTypeName = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                thicknessName = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string cuttingOffset = configuration.CuttingOffset.ToString(CultureInfo.CurrentCulture);
            AppendHeader(program, configuration.SheetWidth, configuration.SheetHeight, materialName, materialTypeName, thicknessName, cuttingOffset);
            LoadMaterialThicknessDetails();
            DataSet dataSet = MaterialThickness.FetchByMaterialThicknessID(configuration.MaterialThicknessId);
            if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
            {
                return;
            }
            double materialCuttingSpeed = dataSet.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
            new BevelProgramWriter(program, Workspace.OriginPoint, materialCuttingSpeed, GetBevelCuttingSpeedForSide)
                .Write(LeadHelper.GetLeadPointsForExport(Workspace.ToolPath));
            List<string> preparedLines = PrepareAxisProgram(program);
            if (preparedLines.Count == 0)
            {
                return;
            }
            string preparedText = string.Join(Environment.NewLine, preparedLines);
            StringBuilder preparedProgram = new(preparedText);
            SaveProgram(path, preparedProgram);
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
                string preparedText = string.Join(Environment.NewLine, lines);
                StringBuilder preparedProgram = new(preparedText);
                string? directoryName = Path.GetDirectoryName(sourcePath);
                string targetName = Path.GetFileNameWithoutExtension(sourcePath) + "_Modified_" + DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff", CultureInfo.CurrentCulture) + ".mpg";
                string targetPath = Path.Combine(directoryName ?? string.Empty, targetName);
                SaveProgram(targetPath, preparedProgram);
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

        private void WriteFlatProgram(string path)
        {
            if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
            {
                WritePipeProgram(path);
                return;
            }
            if (Workspace.ToolPath.Count <= 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder program = new();
            StringBuilder leadHeader = new();
            StringBuilder leadBody = new();
            StringBuilder leadFooter = new();
            string materialName = string.Empty;
            string materialTypeName = string.Empty;
            string thicknessName = string.Empty;
            if (configuration.MaterialId > 0)
            {
                materialName = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                materialTypeName = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                thicknessName = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string cuttingOffset = configuration.CuttingOffset.ToString(CultureInfo.CurrentCulture);
            AppendHeader(program, configuration.SheetWidth, configuration.SheetHeight, materialName, materialTypeName, thicknessName, cuttingOffset);
            UnitPoint samePoint = Workspace.OriginPoint;
            UnitPoint originPoint = Workspace.OriginPoint;
            double positionX = Workspace.OriginPoint.X;
            double positionY = Workspace.OriginPoint.Y;
            IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(Workspace.ToolPath);
            string axes = string.Empty;
            for (int i = 0; i < leadPointsForExport.Count; i++)
            {
                LeadPoint leadPoint = leadPointsForExport[i];
                if (leadPoint.DrawObjects == null || leadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                if (leadPoint.CamShape != null)
                {
                    _ = program.AppendLine("3");
                    _ = program.AppendLine(CultureInfo.CurrentCulture, $"{leadPoint.RequireCamShape().Id}|{leadPoint.RequireCamShape().UniqueID}");
                    _ = program.AppendLine("4");
                }
                if (leadPoint is RemnantLeadPoint)
                {
                    LeadPoint remnantLead = leadPoint;
                    RemnantTool remnantTool = (RemnantTool)remnantLead.DrawObjects.First();
                    originPoint = new UnitPoint(positionX, positionY);
                    _ = leadHeader.AppendLine("5");
                    _ = leadBody.AppendLine(FormatMove(remnantLead.LeadInPoint, ref originPoint, ref positionX, ref positionY));
                    _ = leadFooter.AppendLine("6");
                    AppendCutBlock(leadHeader, leadBody, leadFooter, program);
                    _ = leadHeader.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!IsSameRoundedPoint(polylinePoints[j], originPoint))
                        {
                            _ = leadBody.AppendLine(FormatMove(polylinePoints[j], ref originPoint, ref positionX, ref positionY));
                        }
                    }
                    if (!IsSamePoint(remnantLead.LeadOutPoint, originPoint))
                    {
                        _ = leadBody.AppendLine(FormatMove(remnantLead.LeadOutPoint, ref originPoint, ref positionX, ref positionY));
                    }
                    _ = leadFooter.AppendLine("8");
                    AppendCutBlock(leadHeader, leadBody, leadFooter, program);
                    continue;
                }
                originPoint = new UnitPoint(positionX, positionY);
                _ = leadHeader.AppendLine("5");
                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY));
                _ = leadFooter.AppendLine("6");
                AppendCutBlock(leadHeader, leadBody, leadFooter, program);
                _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking
                    ? leadHeader.AppendLine("9")
                    : leadHeader.AppendLine("7");
                UnitPoint contourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        if (HasLength(leadPoint.LeadInObject))
                        {
                            UnitPoint ccwArcStart = new()
                            {
                                X = originPoint.XWhole,
                                Y = originPoint.YWhole
                            };
                            _ = leadBody.AppendLine(FormatMove(contourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref ccwArcStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadInObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                    {
                        _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                    }
                }
                else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                {
                    if (HasLength(leadPoint.LeadInObject))
                    {
                        UnitPoint cwArcStart = new()
                        {
                            X = originPoint.XWhole,
                            Y = originPoint.YWhole
                        };
                        _ = leadBody.AppendLine(FormatMove(contourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref cwArcStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadInObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                    }
                }
                else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                {
                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                }
                List<IDrawObject> edges = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint)
                            ?? throw new LeadPointFailedException();
                ShapeHelper.ArrangeShapesInStartEndFormat(ref edges);
                for (int k = 0; k < edges.Count; k++)
                {
                    IDrawObject drawObject = edges[k];
                    if (k > 0)
                    {
                        _ = edges[k - 1];
                    }
                    switch (drawObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                if (!IsSamePoint(curveTool.CurveParam.StartPoint, originPoint))
                                {
                                    _ = leadBody.AppendLine(FormatMove(curveTool.CurveParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint curveStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = leadBody.AppendLine(FormatMove(curveTool.CurveParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(curveTool.CurveParam.CenterPoint, ref curveStart) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint circleStartPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                if (!IsSamePoint(circleStartPoint, originPoint))
                                {
                                    _ = leadBody.AppendLine(FormatMove(circleStartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint circleStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = leadBody.AppendLine(FormatOffset(samePoint, ref samePoint) + FormatOffset(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + axes);
                                originPoint = circleStart;
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!IsSamePoint(arcTool.ArcParam.StartPoint, originPoint))
                                {
                                    _ = leadBody.AppendLine(FormatMove(arcTool.ArcParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint arcStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = leadBody.AppendLine(FormatMove(arcTool.ArcParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(arcTool.ArcParam.CenterPoint, ref arcStart) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < otherPolylinePoints.Length - 1; l++)
                    {
                        if (!IsSamePoint(otherPolylinePoints[l], originPoint))
                        {
                            _ = leadBody.AppendLine(FormatMove(otherPolylinePoints[l], ref originPoint, ref positionX, ref positionY) + axes);
                        }
                    }
                    if (k == edges.Count - 1 && !IsSamePoint(otherPolylinePoints[^1], originPoint))
                    {
                        _ = leadBody.AppendLine(FormatMove(otherPolylinePoints[^1], ref originPoint, ref positionX, ref positionY) + axes);
                    }
                }
                if (leadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                {
                    _ = leadFooter.AppendLine("10");
                }
                else
                {
                    if (leadPoint is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                    {
                        UnitPoint contourEnd = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                        if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(contourEnd, originPoint))
                                    {
                                        _ = leadBody.AppendLine(FormatMove(contourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                    }
                                    UnitPoint ccwLeadOutStart = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref ccwLeadOutStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadOutObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!IsSamePoint(contourEnd, originPoint))
                                {
                                    _ = leadBody.AppendLine(FormatMove(contourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint cwLeadOutStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref cwLeadOutStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadOutObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                        }
                    }
                    _ = leadFooter.AppendLine("8");
                }
                AppendCutBlock(leadHeader, leadBody, leadFooter, program);
            }
            List<string>? lines = program.ToList();
            lines = RoundSmallMoves(lines);
            string roundedText = string.Join(Environment.NewLine, lines.ToArray());
            StringBuilder roundedProgram = new(roundedText);
            SaveProgram(path, roundedProgram);
        }

        private void WritePipeProgram(string path)
        {
            if (Workspace.ToolPath.Count <= 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder program = new();
            StringBuilder leadHeader = new();
            StringBuilder leadBody = new();
            StringBuilder leadFooter = new();
            string materialName = string.Empty;
            string materialTypeName = string.Empty;
            string thicknessName = string.Empty;
            if (configuration.MaterialId > 0)
            {
                materialName = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                materialTypeName = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                thicknessName = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string cuttingOffset = configuration.CuttingOffset.ToString(CultureInfo.CurrentCulture);
            AppendHeader(program, configuration.SheetWidth, configuration.SheetHeight, materialName, materialTypeName, thicknessName, cuttingOffset);
            UnitPoint samePoint = Workspace.OriginPoint;
            UnitPoint originPoint = Workspace.OriginPoint;
            double positionX = Workspace.OriginPoint.X;
            double positionY = Workspace.OriginPoint.Y;
            IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(Workspace.ToolPath);
            string axes = string.Empty;
            for (int i = 0; i < leadPointsForExport.Count; i++)
            {
                LeadPoint leadPoint = leadPointsForExport[i];
                if (leadPoint.DrawObjects == null || leadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                if (leadPoint.CamShape != null)
                {
                    _ = program.AppendLine("3");
                    _ = program.AppendLine(leadPoint.RequireCamShape().Id);
                    _ = program.AppendLine("4");
                }
                if (leadPoint is RemnantLeadPoint)
                {
                    LeadPoint remnantLead = leadPoint;
                    RemnantTool remnantTool = (RemnantTool)remnantLead.DrawObjects.First();
                    originPoint = new UnitPoint(positionX, positionY);
                    _ = leadHeader.AppendLine("5");
                    _ = leadBody.AppendLine(FormatMove(remnantLead.LeadInPoint, ref originPoint, ref positionX, ref positionY));
                    _ = leadFooter.AppendLine("6");
                    AppendCutBlock(leadHeader, leadBody, leadFooter, program);
                    _ = leadHeader.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!IsSameRoundedPoint(polylinePoints[j], originPoint))
                        {
                            _ = leadBody.AppendLine(FormatMove(polylinePoints[j], ref originPoint, ref positionX, ref positionY));
                        }
                    }
                    if (!IsSamePoint(remnantLead.LeadOutPoint, originPoint))
                    {
                        _ = leadBody.AppendLine(FormatMove(remnantLead.LeadOutPoint, ref originPoint, ref positionX, ref positionY));
                    }
                    _ = leadFooter.AppendLine("8");
                    AppendCutBlock(leadHeader, leadBody, leadFooter, program);
                    continue;
                }
                originPoint = new UnitPoint(positionX, positionY);
                _ = leadHeader.AppendLine("5");
                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY));
                _ = leadFooter.AppendLine("6");
                AppendCutBlock(leadHeader, leadBody, leadFooter, program);
                _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking
                    ? leadHeader.AppendLine("9")
                    : leadHeader.AppendLine("7");
                UnitPoint contourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                IDrawObject drawObject;
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        if (HasLength(leadPoint.LeadInObject))
                        {
                            UnitPoint ccwArcStart = new()
                            {
                                X = originPoint.XWhole,
                                Y = originPoint.YWhole
                            };
                            _ = leadBody.AppendLine(FormatMove(contourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref ccwArcStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadInObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                    {
                        _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                    }
                }
                else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                {
                    if (HasLength(leadPoint.LeadInObject))
                    {
                        UnitPoint cwArcStart = new()
                        {
                            X = originPoint.XWhole,
                            Y = originPoint.YWhole
                        };
                        _ = leadBody.AppendLine(FormatMove(contourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref cwArcStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadInObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                    }
                }
                else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                {
                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                }
                List<IDrawObject> edges = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint)
                            ?? throw new LeadPointFailedException();
                ShapeHelper.ArrangeShapesInStartEndFormat(ref edges);
                for (int k = 0; k < edges.Count; k++)
                {
                    IDrawObject currentEdge = edges[k];
                    if (k > 0)
                    {
                        drawObject = edges[k - 1];
                        axes = FormatStraightAxes(drawObject);
                    }
                    switch (currentEdge)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                if (!IsSamePoint(curveTool.CurveParam.StartPoint, originPoint))
                                {
                                    _ = leadBody.AppendLine(FormatMove(curveTool.CurveParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint curveStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                axes = FormatStraightAxes(currentEdge);
                                _ = leadBody.AppendLine(FormatMove(curveTool.CurveParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(curveTool.CurveParam.CenterPoint, ref curveStart) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint circleStartPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                if (!IsSamePoint(circleStartPoint, originPoint))
                                {
                                    _ = leadBody.AppendLine(FormatMove(circleStartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint circleStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = leadBody.AppendLine(FormatOffset(samePoint, ref samePoint) + FormatOffset(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + axes);
                                originPoint = circleStart;
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!IsSamePoint(arcTool.ArcParam.StartPoint, originPoint))
                                {
                                    _ = leadBody.AppendLine(FormatMove(arcTool.ArcParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint arcStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                axes = FormatStraightAxes(currentEdge);
                                _ = leadBody.AppendLine(FormatMove(arcTool.ArcParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(arcTool.ArcParam.CenterPoint, ref arcStart) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] otherPolylinePoints = currentEdge.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < otherPolylinePoints.Length - 1; l++)
                    {
                        if (!IsSamePoint(otherPolylinePoints[l], originPoint))
                        {
                            _ = leadBody.AppendLine(FormatMove(otherPolylinePoints[l], ref originPoint, ref positionX, ref positionY) + axes);
                        }
                    }
                    if (k == edges.Count - 1)
                    {
                        axes = FormatStraightAxes(currentEdge);
                        if (!IsSamePoint(otherPolylinePoints[^1], originPoint))
                        {
                            _ = leadBody.AppendLine(FormatMove(otherPolylinePoints[^1], ref originPoint, ref positionX, ref positionY) + axes);
                        }
                    }
                }
                if (leadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                {
                    _ = leadFooter.AppendLine("10");
                }
                else
                {
                    if (leadPoint is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                    {
                        UnitPoint contourEnd = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                        if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(contourEnd, originPoint))
                                    {
                                        _ = leadBody.AppendLine(FormatMove(contourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                    }
                                    UnitPoint ccwLeadOutStart = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref ccwLeadOutStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadOutObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!IsSamePoint(contourEnd, originPoint))
                                {
                                    _ = leadBody.AppendLine(FormatMove(contourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint cwLeadOutStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref cwLeadOutStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadOutObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                        }
                    }
                    _ = leadFooter.AppendLine("8");
                }
                AppendCutBlock(leadHeader, leadBody, leadFooter, program);
            }
            IReadOnlyList<string> resolvedLines = ESSIImportExport.ResolvedESSIFileDAngleData(program);
            if (!resolvedLines.IsNullOrEmpty())
            {
                List<string> cAngleForSideVerticalLines = ESSIImportExport.ProcessXAndYInterpolation(resolvedLines);
                cAngleForSideVerticalLines = ESSIImportExport.SetCAngleForSideVerticalLines(cAngleForSideVerticalLines);
                string interpolatedText = string.Join(Environment.NewLine, cAngleForSideVerticalLines.ToArray());
                StringBuilder interpolatedProgram = new(interpolatedText);
                if (ESSIImportExport.IsDebugFile(path))
                {
                    string releasePath = ESSIImportExport.GenerateFileNameWithoutDebug(path);
                    SaveProgram(releasePath, interpolatedProgram);
                    SaveProgram(path, program);
                }
                else
                {
                    SaveProgram(path, interpolatedProgram);
                }
            }
            else
            {
                SaveProgram(path, program);
            }
        }

        private static string FormatStraightAxes(IDrawObject edge)
        {
            int cAxis = 0;
            double tilt = BevelDAngleRange.ValidateDAngle(edge.ShapeParam.DAngle);
            string cAxisText = "+" + cAxis;
            string tiltText = (tilt >= 0.0) ? ("+" + tilt) : tilt.ToString(CultureInfo.CurrentCulture);
            return "#" + cAxisText + tiltText;
        }

        private void AppendHeader(StringBuilder program, double width, double height, string materialName, string materialTypeName, string thicknessName, string cuttingOffset)
        {
            _ = program.AppendLine("3");
            _ = program.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = program.AppendFormat(CultureInfo.CurrentCulture, "Sheet {0}X{1}", width, height);
            _ = program.AppendLine();
            _ = program.AppendLine(materialName);
            _ = program.AppendLine(materialTypeName);
            _ = program.AppendLine(CultureInfo.CurrentCulture, $"+{thicknessName}");
            _ = program.AppendLine(CultureInfo.CurrentCulture, $"+{cuttingOffset}");
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = program.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = program.AppendLine(CultureInfo.CurrentCulture, $"Origin {Workspace.OriginPoint.X}|{Workspace.OriginPoint.Y}");
            _ = program.AppendLine("4");
        }

        internal static void AppendCutBlock(StringBuilder leadHeader, StringBuilder leadBody, StringBuilder leadFooter, StringBuilder program)
        {
            if (leadBody.IsNullOrEmpty())
            {
                _ = leadHeader.Clear();
                _ = leadFooter.Clear();
                return;
            }
            if (!leadHeader.IsNullOrEmpty())
            {
                _ = program.AppendLine(leadHeader.ToString().Trim());
                _ = leadHeader.Clear();
            }
            _ = program.AppendLine(leadBody.ToString().Trim());
            if (!leadFooter.IsNullOrEmpty())
            {
                _ = program.AppendLine(leadFooter.ToString().Trim());
                _ = leadFooter.Clear();
            }
            _ = leadBody.Clear();
        }

        private static void SaveProgram(string path, StringBuilder program)
        {
            if (string.IsNullOrEmpty(path) || program.IsNullOrEmpty())
            {
                return;
            }
            using Stream stream = new FileStream(path, FileMode.Create);
            if (File.Exists(path))
            {
                using StreamWriter streamWriter = new(stream);
                streamWriter.Write(program.ToString());
                streamWriter.Close();
            }
            stream.Close();
        }

        internal static bool LimitTilt => ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam;

        internal static bool HasLength(IDrawObject? edge)
        {
            if (edge == null)
            {
                return false;
            }
            double length = ShapeHelper.GetShapeLength(edge);
            return length != -1.0 && !length.EqualsInPrecision4(0.0);
        }

        private bool HasBevelShapes()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return false;
            }
            List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
            if (currentCamShapes == null)
            {
                return false;
            }
            int index = 0;
            while (true)
            {
                if (index < currentCamShapes.Count)
                {
                    CAMShapeTool camShape = currentCamShapes[index];
                    if (camShape != null && BevelShapeHelper.HasAnyBevelCloseShape(camShape))
                    {
                        break;
                    }
                    index++;
                    continue;
                }
                return false;
            }
            return true;
        }
    }
}
