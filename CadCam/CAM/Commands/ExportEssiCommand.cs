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

        private static string neutralAxes = string.Empty;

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
                if (!Workspace.FileName.Equals(Workspace.GetUIMessage("DEFAULT_FILE_NAME"), StringComparison.Ordinal))
                {
                    string text = Path.GetExtension(Workspace.FileName).ToUpperInvariant();
                    if (text == Workspace.GetUIMessage("ESSI_FILE_EXT"))
                    {
                        ExportCurrentFile();
                    }
                }
                else if (ExportEssiOnly)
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
            _ = configuration.PdfExportSettings.FileNamePrefix;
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
            _ = ExportDirectory;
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
            _ = configuration.PdfExportSettings.FileNamePrefix;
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

        private void ExportCurrentFile()
        {
            Configuration configuration = Configuration.GetConfiguration();
            string exportDirectory = ExportDirectory ?? throw new UnreachableException("ExportDirectory has no value.");
            string exportFileNameOnly = ExportFileNameOnly ?? throw new UnreachableException("ExportFileNameOnly has no value.");
            string path = Path.Combine(exportDirectory, exportFileNameOnly);
            if (configuration.RoundESSI)
            {
                SaveRounded(path);
            }
            else
            {
                SaveAsV6OrV7(path);
            }
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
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

        private static bool IsSameRoundedPoint(UnitPoint first, UnitPoint second)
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

        private static string FormatOffset(UnitPoint target, ref UnitPoint current)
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

        private static string FormatMove(UnitPoint target, ref UnitPoint current, ref double positionX, ref double positionY)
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

        private static bool IsSamePoint(UnitPoint first, UnitPoint second)
        {
            return first.EqualsInPrecision(second, CommonConstants.EssiPrecision);
        }

        private static bool AppendMoveLine(ref StringBuilder program, string line)
        {
            if (!string.IsNullOrEmpty(line) && !string.IsNullOrWhiteSpace(line))
            {
                string noMove = "+0+0#+0+0";
                if (line == noMove)
                {
                    return false;
                }
                _ = program.AppendLine(line);
                return true;
            }
            return false;
        }

        private static string FormatStationaryTransitionChange(IDrawObject? edge, double previousAzimuth, double azimuth)
        {
            return previousAzimuth == azimuth ? string.Empty
                : EssiHelper.FormatStationaryTransition(edge?.ShapeParam.Bevel, azimuth, neutralAxes,
                    includeZeroTilt: true, LimitTilt);
        }

        private static string FormatStationaryBevelChange(IDrawObject? edge, double previousAzimuth,
            double azimuth, BevelCuttingType cut)
        {
            if (edge?.ShapeParam.Bevel is not { } bevel || cut == BevelCuttingType.Side ||
                previousAzimuth == azimuth || Math.Abs(previousAzimuth - azimuth) <= 1.2)
            {
                return string.Empty;
            }

            double tilt = EssiHelper.GetTilt(bevel, cut, LimitTilt);
            return EssiHelper.WithStationaryMove(EssiHelper.FormatAngles(tilt == 0 ? previousAzimuth : azimuth, tilt));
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
            string middleLoopOnCode = "88";
            string middleLoopOffCode = "89";
            bool loopCornerHeightControl = false;
            neutralAxes = "#+0+0";
            if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
            {
                neutralAxes = string.Format(CultureInfo.CurrentCulture, "#{0}+0", (configuration.PipeCAxis < 0.0) ? configuration.PipeCAxis.ToString(CultureInfo.CurrentCulture) : ("+" + configuration.PipeCAxis));
            }

            LoadMaterialThicknessDetails();
            DataSet dataSet = MaterialThickness.FetchByMaterialThicknessID(configuration.MaterialThicknessId);
            if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
            {
                return;
            }
            double materialCuttingSpeed = dataSet.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
            double writtenSpeed = -1.0;
            double cuttingSpeed = materialCuttingSpeed;
            IReadOnlyList<LeadPoint> leadPoints = LeadHelper.GetLeadPointsForExport(Workspace.ToolPath);
            if (leadPoints.Count > 0)
            {
                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref program);
            }
            for (int i = 0; i < leadPoints.Count; i++)
            {
                LeadPoint leadPoint = leadPoints[i];
                if (leadPoint.DrawObjects.IsNullOrEmpty())
                {
                    continue;
                }

                double azimuth = 0.0;
                if (leadPoint.CamShape != null)
                {
                    _ = program.AppendLine("3");
                    _ = program.AppendLine(CultureInfo.CurrentCulture, $"{leadPoint.RequireCamShape().Id}|{leadPoint.RequireCamShape().UniqueID}");
                    _ = program.AppendLine("4");
                }
                List<BevelCuttingType> cuttingSequence = GetCuttingSequence(leadPoint);
                BevelCuttingType bevelCuttingType = leadPoint.Type;
                string axes;
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    if (leadPoint is RemnantLeadPoint)
                    {
                        LeadPoint remnantLead = leadPoint;
                        RemnantTool remnantTool = (RemnantTool)remnantLead.DrawObjects.First();
                        originPoint = new UnitPoint(positionX, positionY);
                        _ = leadHeader.AppendLine("5");
                        _ = leadBody.AppendLine(FormatMove(remnantLead.LeadInPoint, ref originPoint, ref positionX, ref positionY));
                        _ = leadFooter.AppendLine("6");
                        FlushLead(leadHeader, leadBody, leadFooter, program);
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
                        FlushLead(leadHeader, leadBody, leadFooter, program);
                        continue;
                    }
                    _ = leadPoint.OriginalDrawObject;
                    if (!LeadPoint.HasSideAndBevelTransition(leadPoint.DrawObjects))
                    {
                        IBevel? sideBevel = leadPoint.DrawObjects[0].ShapeParam.Bevel;
                        if (sideBevel is { TopHeight: > 0 } or { BottomHeight: > 0 })
                        {
                            double sheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(sideBevel, bevelCuttingType, cuttingSequence);
                            cuttingSpeed = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence);
                        }
                        else
                        {
                            cuttingSpeed = materialCuttingSpeed;
                        }
                        AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref program);
                        if (cuttingSpeed > 0.0)
                        {
                            writtenSpeed = cuttingSpeed;
                        }
                        originPoint = new UnitPoint(positionX, positionY);
                        _ = leadHeader.AppendLine("5");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = leadHeader.AppendLine("78");
                        }
                        string leadInMove = FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY);
                        string leadInAxesText = FormatLeadInAxes(leadPoint.LeadInObject, bevelCuttingType);
                        _ = leadBody.AppendLine(leadInMove + leadInAxesText);
                        _ = leadFooter.AppendLine("6");
                        FlushLead(leadHeader, leadBody, leadFooter, program);
                        _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? leadHeader.AppendLine("9") : leadHeader.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = leadHeader.AppendLine("77");
                        }
                        UnitPoint sideContourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                        BevelCuttingType leadInCut = BevelCuttingType.Side;
                        double leadInAzimuth = 0.0;
                        IDrawObject? leadInObject = leadPoint.LeadInObject;
                        IDrawObject? previousEdge = null;
                        BevelCuttingType previousCut = BevelCuttingType.Side;
                        double previousAzimuth = 0.0;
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
                                    axes = FormatEdgeBevel(leadInObject, leadInAzimuth, leadInCut);
                                    _ = leadBody.AppendLine(FormatMove(sideContourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref ccwArcStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadInObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                }
                            }
                            else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                            {
                                axes = FormatEdgeBevel(leadInObject, leadInAzimuth, leadInCut);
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
                                axes = FormatEdgeBevel(leadInObject, leadInAzimuth, leadInCut);
                                _ = leadBody.AppendLine(FormatMove(sideContourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref cwArcStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadInObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                            }
                        }
                        else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                        {
                            axes = FormatEdgeBevel(leadInObject, leadInAzimuth, leadInCut);
                            _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                        }
                        List<IDrawObject> sideEdges = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint)
                            ?? throw new LeadPointFailedException();
                        ShapeHelper.ArrangeShapesInStartEndFormat(ref sideEdges);
                        double leadOutAzimuth = 0.0;
                        if (leadPoint.LeadInObject?.ShapeParam.Bevel is { } leadInBevel)
                        {
                            azimuth = leadInBevel.CAxisStartAngle;
                            leadOutAzimuth = leadInBevel.CAxisEndAngle;
                        }
                        bool followsLine = false;
                        for (int k = 0; k < sideEdges.Count; k++)
                        {
                            IDrawObject edge = sideEdges[k];
                            string heightControlCode = string.Empty;
                            bevelCuttingType = BevelCuttingType.Side;
                            if (k > 0)
                            {
                                previousEdge = sideEdges[k - 1];
                                previousCut = BevelCuttingType.Side;
                                previousAzimuth = 0.0;
                                if (loopCornerHeightControl && previousEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (edge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                    {
                                        if (k + 1 < sideEdges.Count && previousEdge.ObjectType == CommonEnums.EShape.Line)
                                        {
                                            if (edge.ObjectType != CommonEnums.EShape.Line)
                                            {
                                                heightControlCode = "78";
                                            }
                                            else
                                            {
                                                IDrawObject nextEdge = sideEdges[k + 1];
                                                if (nextEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                                {
                                                    LineParameter lineParameter = (LineParameter)previousEdge.ShapeParam;
                                                    LineParameter otherLineParameter = (LineParameter)edge.ShapeParam;
                                                    LineParameter thirdLineParameter = (LineParameter)nextEdge.ShapeParam;
                                                    if (!otherLineParameter.Angle.EqualsInPrecision4(lineParameter.Angle) && !otherLineParameter.Angle.EqualsInPrecision4(thirdLineParameter.Angle))
                                                    {
                                                        heightControlCode = "78";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        heightControlCode = "77";
                                    }
                                }
                                if (previousEdge != null && previousEdge.ObjectType == CommonEnums.EShape.Line)
                                {
                                    followsLine = true;
                                }
                                else
                                {
                                    followsLine = false;
                                    if (edge.ShapeParam.Bevel != null)
                                    {
                                        if (edge.ShapeParam.Bevel.FeedRate == 0.0)
                                        {
                                            double otherSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(edge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                            cuttingSpeed = GetBevelCuttingSpeedForSide(otherSheetThicknessBasedOnCurrentCuttingSequence);
                                        }
                                        else
                                        {
                                            cuttingSpeed = edge.ShapeParam.Bevel.FeedRate;
                                        }
                                        AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                        if (cuttingSpeed > 0.0)
                                        {
                                            writtenSpeed = cuttingSpeed;
                                        }
                                    }
                                    else
                                    {
                                        if (edge.ShapeParam.HasBevel())
                                        {
                                            double secondSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(edge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                            cuttingSpeed = GetBevelCuttingSpeedForSide(secondSheetThicknessBasedOnCurrentCuttingSequence);
                                        }
                                        else
                                        {
                                            cuttingSpeed = materialCuttingSpeed;
                                        }
                                        AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref program);
                                        if (cuttingSpeed > 0.0)
                                        {
                                            writtenSpeed = cuttingSpeed;
                                        }
                                    }
                                }
                            }
                            switch (edge)
                            {
                                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                                    {
                                        CurveTool curveTool = curve;
                                        if (!IsSamePoint(curveTool.CurveParam.StartPoint, originPoint))
                                        {
                                            axes = FormatEdgeBevel(previousEdge, previousAzimuth, previousCut);
                                            _ = leadBody.AppendLine(FormatMove(curveTool.CurveParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                            if (followsLine)
                                            {
                                                followsLine = false;
                                                if (edge.ShapeParam.Bevel != null)
                                                {
                                                    cuttingSpeed = edge.ShapeParam.Bevel.FeedRate;
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                                else
                                                {
                                                    if (edge.ShapeParam.HasBevel())
                                                    {
                                                        double thirdSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(edge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                                        cuttingSpeed = GetBevelCuttingSpeedForSide(thirdSheetThicknessBasedOnCurrentCuttingSequence);
                                                    }
                                                    else
                                                    {
                                                        cuttingSpeed = materialCuttingSpeed;
                                                    }
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(heightControlCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = leadBody.AppendLine(heightControlCode);
                                            }
                                        }
                                        UnitPoint sideCurveStart = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        axes = FormatEdgeBevel(curveTool, leadOutAzimuth, bevelCuttingType);
                                        _ = leadBody.AppendLine(FormatMove(curveTool.CurveParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(curveTool.CurveParam.CenterPoint, ref sideCurveStart) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                        continue;
                                    }
                                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                                    {
                                        CircleTool circleTool = circle;
                                        UnitPoint sideCircleStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                        if (!IsSamePoint(sideCircleStart, originPoint))
                                        {
                                            axes = FormatBevelAxesAtMove(circleTool.ShapeParam.Bevel, ref azimuth, bevelCuttingType);
                                            _ = leadBody.AppendLine(FormatMove(sideCircleStart, ref originPoint, ref positionX, ref positionY) + axes);
                                        }
                                        UnitPoint unitPoint = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        axes = FormatEdgeBevel(circleTool, azimuth, bevelCuttingType);
                                        _ = leadBody.AppendLine(FormatOffset(samePoint, ref samePoint) + FormatOffset(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + axes);
                                        originPoint = unitPoint;
                                        continue;
                                    }
                                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                                    {
                                        ArcTool arcTool = arc;
                                        if (!IsSamePoint(arcTool.ArcParam.StartPoint, originPoint))
                                        {
                                            axes = FormatEdgeBevel(previousEdge, previousAzimuth, previousCut);
                                            _ = leadBody.AppendLine(FormatMove(arcTool.ArcParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                            if (followsLine)
                                            {
                                                followsLine = false;
                                                if (edge.ShapeParam.Bevel != null)
                                                {
                                                    cuttingSpeed = edge.ShapeParam.Bevel.FeedRate;
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                                else
                                                {
                                                    if (edge.ShapeParam.HasBevel())
                                                    {
                                                        double fourthSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(edge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                                        cuttingSpeed = GetBevelCuttingSpeedForSide(fourthSheetThicknessBasedOnCurrentCuttingSequence);
                                                    }
                                                    else
                                                    {
                                                        cuttingSpeed = materialCuttingSpeed;
                                                    }
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(heightControlCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = leadBody.AppendLine(heightControlCode);
                                            }
                                        }
                                        UnitPoint sideArcStart = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        axes = FormatEdgeBevel(arcTool, leadOutAzimuth, bevelCuttingType);
                                        _ = leadBody.AppendLine(FormatMove(arcTool.ArcParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(arcTool.ArcParam.CenterPoint, ref sideArcStart) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] otherPolylinePoints = edge.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < otherPolylinePoints.Length - 1; l++)
                            {
                                if (IsSamePoint(otherPolylinePoints[l], originPoint))
                                {
                                    continue;
                                }
                                axes = l == 0 && previousEdge != null
                                    ? FormatBevelAxesAtMove(previousEdge.ShapeParam.Bevel, ref previousAzimuth, previousCut)
                                    : (l <= 0) ? neutralAxes : FormatBevelAxesAtMove(edge.ShapeParam.Bevel, ref azimuth, bevelCuttingType);
                                _ = leadBody.AppendLine(FormatMove(otherPolylinePoints[l], ref originPoint, ref positionX, ref positionY) + axes);
                                if (!followsLine)
                                {
                                    continue;
                                }
                                followsLine = false;
                                if (edge.ShapeParam.Bevel != null)
                                {
                                    if (edge.ShapeParam.Bevel.FeedRate == 0.0)
                                    {
                                        double fifthSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(edge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                        cuttingSpeed = GetBevelCuttingSpeedForSide(fifthSheetThicknessBasedOnCurrentCuttingSequence);
                                    }
                                    else
                                    {
                                        cuttingSpeed = edge.ShapeParam.Bevel.FeedRate;
                                    }
                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                    if (cuttingSpeed > 0.0)
                                    {
                                        writtenSpeed = cuttingSpeed;
                                    }
                                }
                                else
                                {
                                    if (edge.ShapeParam.HasBevel())
                                    {
                                        double sixthSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(edge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                        cuttingSpeed = GetBevelCuttingSpeedForSide(sixthSheetThicknessBasedOnCurrentCuttingSequence);
                                    }
                                    else
                                    {
                                        cuttingSpeed = materialCuttingSpeed;
                                    }
                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                    if (cuttingSpeed > 0.0)
                                    {
                                        writtenSpeed = cuttingSpeed;
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(heightControlCode) && configuration.BevelSetting.HeightControl)
                            {
                                _ = leadBody.AppendLine(heightControlCode);
                            }
                            if (k == sideEdges.Count - 1 && !IsSamePoint(otherPolylinePoints[^1], originPoint))
                            {
                                if (edge.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
                                {
                                    IBevel moveBevel = EssiHelper.RequireBevel(edge);
                                    bevelCuttingType = moveBevel.TopHeight > 0.0 ? BevelCuttingType.Top : BevelCuttingType.Bottom;
                                    azimuth = moveBevel.CAxisEndAngle;
                                }
                                axes = FormatBevelAxesAtMove(edge.ShapeParam.Bevel, ref azimuth, bevelCuttingType);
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
                                UnitPoint sideContourEnd = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                                {
                                    if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                    {
                                        if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                        {
                                            if (!IsSamePoint(sideContourEnd, originPoint))
                                            {
                                                axes = FormatBevelAxesAtMove(leadPoint.RequireLeadOutObject().ShapeParam.Bevel, ref azimuth, bevelCuttingType);
                                                _ = leadBody.AppendLine(FormatMove(sideContourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                            }
                                            UnitPoint ccwLeadOutStart = new()
                                            {
                                                X = originPoint.XWhole,
                                                Y = originPoint.YWhole
                                            };
                                            axes = FormatEdgeBevel(leadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                            _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref ccwLeadOutStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadOutObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                        }
                                    }
                                    else if (leadPoint.LeadOutLength > 0.0)
                                    {
                                        axes = FormatEdgeBevel(leadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                        _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                    }
                                }
                                else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                {
                                    if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                    {
                                        if (!IsSamePoint(sideContourEnd, originPoint))
                                        {
                                            axes = FormatBevelAxesAtMove(leadPoint.RequireLeadOutObject().ShapeParam.Bevel, ref azimuth, bevelCuttingType);
                                            _ = leadBody.AppendLine(FormatMove(sideContourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                        }
                                        UnitPoint cwLeadOutStart = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        axes = FormatEdgeBevel(leadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                        _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref cwLeadOutStart) + ((EssiHelper.GetLeadArcDirection(leadPoint.LeadOutObject) == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                    }
                                }
                                else if (leadPoint.LeadOutLength > 0.0)
                                {
                                    axes = FormatEdgeBevel(leadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                            }
                            _ = leadFooter.AppendLine("8");
                        }
                        FlushLead(leadHeader, leadBody, leadFooter, program);
                    }
                    else
                    {
                        IDrawObject leadIn = leadPoint.RequireLeadInObject();
                        if (leadIn.ShapeParam.Bevel is { IsTemp: false } fixedBevel)
                        {
                            cuttingSpeed = fixedBevel.FeedRate;
                            AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref program);
                            if (cuttingSpeed > 0.0)
                            {
                                writtenSpeed = cuttingSpeed;
                            }
                        }
                        else
                        {
                            if (leadIn.ShapeParam.HasBevel())
                            {
                                double seventhSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(leadIn.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                cuttingSpeed = GetBevelCuttingSpeedForSide(seventhSheetThicknessBasedOnCurrentCuttingSequence);
                            }
                            else
                            {
                                cuttingSpeed = materialCuttingSpeed;
                            }
                            AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref program);
                            if (cuttingSpeed > 0.0)
                            {
                                writtenSpeed = cuttingSpeed;
                            }
                        }
                        originPoint = new UnitPoint(positionX, positionY);
                        _ = leadHeader.AppendLine("5");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = leadHeader.AppendLine("78");
                        }

                        _ = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                        double piercingStartAzimuth = leadPoint.LeadInObject?.ShapeParam.Bevel?.CAxisStartAngle ?? 0.0;
                        string piercingAxes = FormatEdgeTransition(leadPoint.LeadInObject, piercingStartAzimuth);
                        _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + piercingAxes);
                        IBevel? bevel = leadPoint.LeadInLength == 0.0 ? leadPoint.DrawObjects[0].ShapeParam.Bevel : leadPoint.LeadInObject?.ShapeParam.Bevel;
                        if (bevel != null && leadPoint.IsBevelPiercing)
                        {
                            double cAxisStartAngle = bevel.CAxisStartAngle;
                            double piercingTilt = bevel.BottomAngle;
                            string piercingAzimuthText = (cAxisStartAngle >= 0.0) ? ("+" + cAxisStartAngle) : cAxisStartAngle.ToString(CultureInfo.CurrentCulture);
                            string piercingTiltText = (piercingTilt >= 0.0) ? ("+" + piercingTilt) : piercingTilt.ToString(CultureInfo.CurrentCulture);
                            string piercingLine = "+0+0#" + piercingAzimuthText + piercingTiltText.ToString();
                            _ = leadBody.AppendLine(piercingLine);
                        }
                        _ = leadFooter.AppendLine("6");
                        FlushLead(leadHeader, leadBody, leadFooter, program);
                        _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? leadHeader.AppendLine("9") : leadHeader.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = leadHeader.AppendLine("77");
                        }

                        UnitPoint contourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                        double previousStartAzimuth;
                        double previousEndAzimuth;
                        double writtenAzimuth;
                        azimuth = leadPoint.LeadInObject?.ShapeParam.Bevel?.CAxisStartAngle ?? 0.0;
                        double endAzimuth = leadPoint.LeadInObject?.ShapeParam.Bevel?.CAxisEndAngle ?? 0.0;
                        writtenAzimuth = azimuth;
                        string turnLine;
                        if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (HasLength(leadPoint.LeadInObject))
                                {
                                    UnitPoint contourCcwArcStart = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    turnLine = FormatStationaryTransitionChange(leadPoint.LeadInObject, writtenAzimuth, azimuth);
                                    axes = FormatEdgeTransition(leadPoint.LeadInObject, endAzimuth);
                                    _ = AppendMoveLine(ref leadBody, turnLine);
                                    _ = leadBody.AppendLine(FormatMove(contourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref contourCcwArcStart) + "+" + axes);
                                    writtenAzimuth = endAzimuth;
                                }
                            }
                            else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                            {
                                turnLine = FormatStationaryTransitionChange(leadPoint.LeadInObject, writtenAzimuth, azimuth);
                                axes = FormatEdgeTransition(leadPoint.LeadInObject, endAzimuth);
                                if (AppendMoveLine(ref leadBody, turnLine))
                                {
                                    writtenAzimuth = endAzimuth;
                                }
                                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                            }
                        }
                        else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (HasLength(leadPoint.LeadInObject))
                            {
                                UnitPoint contourCwArcStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                turnLine = FormatStationaryTransitionChange(leadPoint.LeadInObject, writtenAzimuth, azimuth);
                                axes = FormatEdgeTransition(leadPoint.LeadInObject, endAzimuth);
                                _ = AppendMoveLine(ref leadBody, turnLine);
                                _ = leadBody.AppendLine(FormatMove(contourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref contourCwArcStart) + "+" + axes);
                                writtenAzimuth = endAzimuth;
                            }
                        }
                        else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                        {
                            turnLine = FormatStationaryTransitionChange(leadPoint.LeadInObject, writtenAzimuth, azimuth);
                            axes = FormatEdgeTransition(leadPoint.LeadInObject, endAzimuth);
                            if (AppendMoveLine(ref leadBody, turnLine))
                            {
                                writtenAzimuth = endAzimuth;
                            }
                            _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                        }
                        List<IDrawObject> leadPointDrawingBasedOnCuttingDirection = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint)
                            ?? throw new LeadPointFailedException();
                        bool inMiddleLoop = false;
                        bool hasMiddleLoop = true;
                        List<IDrawObject>? middleLoopObjects = LoopHelper.GetMiddleLoopObjects(leadPointDrawingBasedOnCuttingDirection);
                        if (middleLoopObjects.IsNullOrEmpty())
                        {
                            hasMiddleLoop = false;
                        }
                        IDrawObject? priorEdge = null;
                        bool heightControlOff = false;
                        for (int m = 0; m < leadPointDrawingBasedOnCuttingDirection.Count; m++)
                        {
                            IDrawObject currentEdge = leadPointDrawingBasedOnCuttingDirection[m];
                            if (currentEdge.ShapeParam.HasBevel())
                            {
                                previousStartAzimuth = azimuth;
                                previousEndAzimuth = endAzimuth;
                                IBevel edgeAxes = EssiHelper.RequireBevel(currentEdge);
                                azimuth = edgeAxes.CAxisStartAngle;
                                endAzimuth = edgeAxes.CAxisEndAngle;
                                _ = currentEdge.ShapeParam.Bevel.TopAngle > 0.0 ? currentEdge.ShapeParam.Bevel.TopAngle : currentEdge.ShapeParam.Bevel.BottomAngle;
                            }
                            else
                            {
                                previousStartAzimuth = azimuth;
                                previousEndAzimuth = endAzimuth;
                            }
                            string contourHeightCode = string.Empty;
                            if (m > 0)
                            {
                                priorEdge = leadPointDrawingBasedOnCuttingDirection[m - 1];
                                if (loopCornerHeightControl && priorEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (currentEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                    {
                                        if (m + 1 < leadPointDrawingBasedOnCuttingDirection.Count && priorEdge.ObjectType == CommonEnums.EShape.Line)
                                        {
                                            if (currentEdge.ObjectType != CommonEnums.EShape.Line)
                                            {
                                                contourHeightCode = "78";
                                            }
                                            else
                                            {
                                                IDrawObject followingEdge = leadPointDrawingBasedOnCuttingDirection[m + 1];
                                                if (followingEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                                {
                                                    LineParameter fourthLineParameter = (LineParameter)priorEdge.ShapeParam;
                                                    LineParameter secondLineParameter = (LineParameter)currentEdge.ShapeParam;
                                                    LineParameter fifthLineParameter = (LineParameter)followingEdge.ShapeParam;
                                                    if (!secondLineParameter.Angle.EqualsInPrecision4(fourthLineParameter.Angle) && !secondLineParameter.Angle.EqualsInPrecision4(fifthLineParameter.Angle))
                                                    {
                                                        contourHeightCode = "78";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        contourHeightCode = "77";
                                    }
                                }
                                if (priorEdge != null && priorEdge.ObjectType == CommonEnums.EShape.Line)
                                {
                                    heightControlOff = true;
                                }
                                else
                                {
                                    heightControlOff = false;
                                    if (currentEdge.ShapeParam.Bevel != null && !currentEdge.ShapeParam.Bevel.IsTemp)
                                    {
                                        cuttingSpeed = currentEdge.ShapeParam.Bevel.FeedRate;
                                        AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                        if (cuttingSpeed > 0.0)
                                        {
                                            writtenSpeed = cuttingSpeed;
                                        }
                                    }
                                    else
                                    {
                                        if (currentEdge.ShapeParam.HasBevel())
                                        {
                                            double eighthSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(currentEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                            cuttingSpeed = GetBevelCuttingSpeedForSide(eighthSheetThicknessBasedOnCurrentCuttingSequence);
                                        }
                                        else
                                        {
                                            cuttingSpeed = materialCuttingSpeed;
                                        }
                                        AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                        if (cuttingSpeed > 0.0)
                                        {
                                            writtenSpeed = cuttingSpeed;
                                        }
                                    }
                                }
                            }
                            switch (currentEdge)
                            {
                                case CurveTool otherCurve when otherCurve.ObjectType == CommonEnums.EShape.Curve:
                                    {
                                        CurveTool otherEdge = otherCurve;
                                        if (!IsSamePoint(otherEdge.CurveParam.StartPoint, originPoint))
                                        {
                                            if (priorEdge == null && m == 0)
                                            {
                                                turnLine = FormatStationaryTransitionChange(leadPoint.LeadInObject, writtenAzimuth, previousStartAzimuth);
                                                axes = FormatEdgeTransition(leadPoint.LeadInObject, previousEndAzimuth);
                                                if (AppendMoveLine(ref leadBody, turnLine))
                                                {
                                                    writtenAzimuth = previousEndAzimuth;
                                                }
                                                _ = leadBody.AppendLine(FormatMove(otherEdge.CurveParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                                if (!string.IsNullOrEmpty(contourHeightCode) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = leadBody.AppendLine(contourHeightCode);
                                                }
                                            }
                                            else
                                            {
                                                if (priorEdge?.ShapeParam.Bevel is { IsTemp: false })
                                                {
                                                    cuttingSpeed = priorEdge.ShapeParam.Bevel.FeedRate;
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                                else
                                                {
                                                    if (priorEdge?.ShapeParam.Bevel is { } precedingBevel && (precedingBevel.TopHeight > 0 || precedingBevel.BottomHeight > 0))
                                                    {
                                                        double ninthSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(precedingBevel, bevelCuttingType, cuttingSequence);
                                                        cuttingSpeed = GetBevelCuttingSpeedForSide(ninthSheetThicknessBasedOnCurrentCuttingSequence);
                                                    }
                                                    else
                                                    {
                                                        cuttingSpeed = materialCuttingSpeed;
                                                    }
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                                turnLine = FormatStationaryTransitionChange(priorEdge, writtenAzimuth, previousStartAzimuth);
                                                axes = FormatEdgeTransition(priorEdge, previousEndAzimuth);
                                                if (AppendMoveLine(ref leadBody, turnLine))
                                                {
                                                    writtenAzimuth = previousEndAzimuth;
                                                }
                                                if (inMiddleLoop = IsInMiddleLoop(priorEdge, middleLoopObjects, hasMiddleLoop))
                                                {
                                                    _ = leadBody.AppendLine(middleLoopOnCode);
                                                }
                                                _ = leadBody.AppendLine(FormatMove(otherEdge.CurveParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                                if (inMiddleLoop)
                                                {
                                                    _ = leadBody.AppendLine(middleLoopOffCode);
                                                }
                                                if (!string.IsNullOrEmpty(contourHeightCode) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = leadBody.AppendLine(contourHeightCode);
                                                }
                                            }
                                        }
                                        if (heightControlOff)
                                        {
                                            heightControlOff = false;
                                            if (currentEdge.ShapeParam.Bevel != null && !currentEdge.ShapeParam.Bevel.IsTemp)
                                            {
                                                cuttingSpeed = currentEdge.ShapeParam.Bevel.FeedRate;
                                                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                if (cuttingSpeed > 0.0)
                                                {
                                                    writtenSpeed = cuttingSpeed;
                                                }
                                            }
                                            else
                                            {
                                                if (currentEdge.ShapeParam.HasBevel())
                                                {
                                                    double tenthSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(currentEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                                    cuttingSpeed = GetBevelCuttingSpeedForSide(tenthSheetThicknessBasedOnCurrentCuttingSequence);
                                                }
                                                else
                                                {
                                                    cuttingSpeed = materialCuttingSpeed;
                                                }
                                                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                if (cuttingSpeed > 0.0)
                                                {
                                                    writtenSpeed = cuttingSpeed;
                                                }
                                            }
                                        }
                                        UnitPoint contourCurveStart = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        turnLine = FormatStationaryTransitionChange(otherEdge, writtenAzimuth, azimuth);
                                        axes = FormatEdgeTransition(otherEdge, endAzimuth);
                                        _ = AppendMoveLine(ref leadBody, turnLine);
                                        if (inMiddleLoop = IsInMiddleLoop(otherEdge, middleLoopObjects, hasMiddleLoop))
                                        {
                                            _ = leadBody.AppendLine(middleLoopOnCode);
                                        }
                                        _ = leadBody.AppendLine(FormatMove(otherEdge.CurveParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(otherEdge.CurveParam.CenterPoint, ref contourCurveStart) + ((otherEdge.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                        writtenAzimuth = endAzimuth;
                                        if (inMiddleLoop)
                                        {
                                            inMiddleLoop = false;
                                            _ = leadBody.AppendLine(middleLoopOffCode);
                                        }
                                        continue;
                                    }
                                case CircleTool otherCircle when otherCircle.ObjectType == CommonEnums.EShape.Circle:
                                    {
                                        CircleTool thirdEdge = otherCircle;
                                        contourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                        turnLine = FormatStationaryTransitionChange(thirdEdge, writtenAzimuth, azimuth);
                                        axes = FormatTransition(thirdEdge.ShapeParam.Bevel, endAzimuth);
                                        if (AppendMoveLine(ref leadBody, turnLine))
                                        {
                                            writtenAzimuth = endAzimuth;
                                        }
                                        _ = leadBody.AppendLine(FormatMove(contourStart, ref originPoint, ref positionX, ref positionY) + axes);
                                        UnitPoint contourCircleStart = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        turnLine = FormatStationaryTransitionChange(thirdEdge, writtenAzimuth, azimuth);
                                        axes = FormatEdgeTransition(thirdEdge, endAzimuth);
                                        _ = AppendMoveLine(ref leadBody, turnLine);
                                        _ = leadBody.AppendLine(FormatOffset(samePoint, ref samePoint) + FormatOffset(thirdEdge.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + axes);
                                        writtenAzimuth = endAzimuth;
                                        originPoint = contourCircleStart;
                                        continue;
                                    }
                                case ArcTool otherArc when otherArc.ObjectType == CommonEnums.EShape.Arc:
                                    {
                                        ArcTool otherArcTool = otherArc;
                                        if (!IsSamePoint(otherArcTool.ArcParam.StartPoint, originPoint))
                                        {
                                            if (priorEdge == null && m == 0)
                                            {
                                                turnLine = FormatStationaryTransitionChange(leadPoint.LeadInObject, writtenAzimuth, previousStartAzimuth);
                                                axes = FormatEdgeTransition(leadPoint.LeadInObject, previousEndAzimuth);
                                                if (AppendMoveLine(ref leadBody, turnLine))
                                                {
                                                    writtenAzimuth = previousEndAzimuth;
                                                }
                                                _ = leadBody.AppendLine(FormatMove(otherArcTool.ArcParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                                if (!string.IsNullOrEmpty(contourHeightCode) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = leadBody.AppendLine(contourHeightCode);
                                                }
                                            }
                                            else
                                            {
                                                if (priorEdge?.ShapeParam.Bevel is { IsTemp: false })
                                                {
                                                    cuttingSpeed = priorEdge.ShapeParam.Bevel.FeedRate;
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                                else
                                                {
                                                    if (priorEdge?.ShapeParam.Bevel is { } precedingBevel && (precedingBevel.TopHeight > 0 || precedingBevel.BottomHeight > 0))
                                                    {
                                                        double eleventhSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(precedingBevel, bevelCuttingType, cuttingSequence);
                                                        cuttingSpeed = GetBevelCuttingSpeedForSide(eleventhSheetThicknessBasedOnCurrentCuttingSequence);
                                                    }
                                                    else
                                                    {
                                                        cuttingSpeed = materialCuttingSpeed;
                                                    }
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                                turnLine = FormatStationaryTransitionChange(priorEdge, writtenAzimuth, previousStartAzimuth);
                                                axes = FormatEdgeTransition(priorEdge, previousEndAzimuth);
                                                if (AppendMoveLine(ref leadBody, turnLine))
                                                {
                                                    writtenAzimuth = previousEndAzimuth;
                                                }
                                                if (inMiddleLoop = IsInMiddleLoop(priorEdge, middleLoopObjects, hasMiddleLoop))
                                                {
                                                    _ = leadBody.AppendLine(middleLoopOnCode);
                                                }
                                                _ = leadBody.AppendLine(FormatMove(otherArcTool.ArcParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                                if (inMiddleLoop)
                                                {
                                                    _ = leadBody.AppendLine(middleLoopOffCode);
                                                }
                                                if (!string.IsNullOrEmpty(contourHeightCode) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = leadBody.AppendLine(contourHeightCode);
                                                }
                                            }
                                        }
                                        if (heightControlOff)
                                        {
                                            heightControlOff = false;
                                            if (currentEdge.ShapeParam.Bevel != null && !currentEdge.ShapeParam.Bevel.IsTemp)
                                            {
                                                cuttingSpeed = currentEdge.ShapeParam.Bevel.FeedRate;
                                                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                if (cuttingSpeed > 0.0)
                                                {
                                                    writtenSpeed = cuttingSpeed;
                                                }
                                            }
                                            else
                                            {
                                                if (currentEdge.ShapeParam.HasBevel())
                                                {
                                                    double twelfthSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(currentEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                                    cuttingSpeed = GetBevelCuttingSpeedForSide(twelfthSheetThicknessBasedOnCurrentCuttingSequence);
                                                }
                                                else
                                                {
                                                    cuttingSpeed = materialCuttingSpeed;
                                                }
                                                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                if (cuttingSpeed > 0.0)
                                                {
                                                    writtenSpeed = cuttingSpeed;
                                                }
                                            }
                                        }
                                        UnitPoint contourArcStart = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        turnLine = FormatStationaryTransitionChange(otherArcTool, writtenAzimuth, azimuth);
                                        axes = FormatEdgeTransition(otherArcTool, endAzimuth);
                                        _ = AppendMoveLine(ref leadBody, turnLine);
                                        if (inMiddleLoop = IsInMiddleLoop(otherArcTool, middleLoopObjects, hasMiddleLoop))
                                        {
                                            _ = leadBody.AppendLine(middleLoopOnCode);
                                        }
                                        _ = leadBody.AppendLine(FormatMove(otherArcTool.ArcParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(otherArcTool.ArcParam.CenterPoint, ref contourArcStart) + ((otherArcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                        writtenAzimuth = endAzimuth;
                                        if (inMiddleLoop)
                                        {
                                            inMiddleLoop = false;
                                            _ = leadBody.AppendLine(middleLoopOffCode);
                                        }
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] secondPolylinePoints = currentEdge.GetPolylinePoints(isAllPoints: true);
                            for (int n = 0; n < secondPolylinePoints.Length - 1; n++)
                            {
                                if (IsSamePoint(secondPolylinePoints[n], originPoint))
                                {
                                    continue;
                                }
                                if (n == 0)
                                {
                                    if (priorEdge == null)
                                    {
                                        turnLine = FormatStationaryTransitionChange(leadPoint.LeadInObject, writtenAzimuth, previousStartAzimuth);
                                        axes = FormatEdgeTransition(leadPoint.LeadInObject, previousEndAzimuth);
                                        if (AppendMoveLine(ref leadBody, turnLine))
                                        {
                                            writtenAzimuth = previousEndAzimuth;
                                        }
                                    }
                                    else
                                    {
                                        if (priorEdge.ShapeParam.Bevel is { IsTemp: false })
                                        {
                                            cuttingSpeed = priorEdge.ShapeParam.Bevel.FeedRate;
                                            AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                            if (cuttingSpeed > 0.0)
                                            {
                                                writtenSpeed = cuttingSpeed;
                                            }
                                        }
                                        else
                                        {
                                            if (priorEdge.ShapeParam.Bevel is { } precedingBevel && (precedingBevel.TopHeight > 0 || precedingBevel.BottomHeight > 0))
                                            {
                                                double sheetThicknessBasedOnCurrentCuttingSequence14 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(precedingBevel, bevelCuttingType, cuttingSequence);
                                                cuttingSpeed = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence14);
                                            }
                                            else
                                            {
                                                cuttingSpeed = materialCuttingSpeed;
                                            }
                                            AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                            if (cuttingSpeed > 0.0)
                                            {
                                                writtenSpeed = cuttingSpeed;
                                            }
                                        }
                                        turnLine = FormatStationaryTransitionChange(priorEdge, writtenAzimuth, previousStartAzimuth);
                                        axes = FormatEdgeTransition(priorEdge, previousEndAzimuth);
                                        if (AppendMoveLine(ref leadBody, turnLine))
                                        {
                                            writtenAzimuth = previousEndAzimuth;
                                        }
                                        if (inMiddleLoop = IsInMiddleLoop(priorEdge, middleLoopObjects, hasMiddleLoop))
                                        {
                                            _ = leadBody.AppendLine(middleLoopOnCode);
                                        }
                                    }
                                }
                                else
                                {
                                    if (currentEdge.ShapeParam.Bevel != null && !currentEdge.ShapeParam.Bevel.IsTemp)
                                    {
                                        cuttingSpeed = currentEdge.ShapeParam.Bevel.FeedRate;
                                        AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                        if (cuttingSpeed > 0.0)
                                        {
                                            writtenSpeed = cuttingSpeed;
                                        }
                                    }
                                    else
                                    {
                                        if (currentEdge.ShapeParam.HasBevel())
                                        {
                                            double sheetThicknessBasedOnCurrentCuttingSequence15 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(currentEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                            cuttingSpeed = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence15);
                                        }
                                        else
                                        {
                                            cuttingSpeed = materialCuttingSpeed;
                                        }
                                        AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                        if (cuttingSpeed > 0.0)
                                        {
                                            writtenSpeed = cuttingSpeed;
                                        }
                                    }
                                    turnLine = FormatStationaryTransitionChange(currentEdge, writtenAzimuth, previousStartAzimuth);
                                    axes = FormatTransition(currentEdge.ShapeParam.Bevel, previousEndAzimuth);
                                    if (AppendMoveLine(ref leadBody, turnLine))
                                    {
                                        writtenAzimuth = previousEndAzimuth;
                                    }
                                    if (inMiddleLoop = IsInMiddleLoop(currentEdge, middleLoopObjects, hasMiddleLoop))
                                    {
                                        _ = leadBody.AppendLine(middleLoopOnCode);
                                    }
                                }
                                _ = leadBody.AppendLine(FormatMove(secondPolylinePoints[n], ref originPoint, ref positionX, ref positionY) + axes);
                                if (inMiddleLoop)
                                {
                                    inMiddleLoop = false;
                                    _ = leadBody.AppendLine(middleLoopOffCode);
                                }
                            }
                            if (!string.IsNullOrEmpty(contourHeightCode) && configuration.BevelSetting.HeightControl)
                            {
                                _ = leadBody.AppendLine(contourHeightCode);
                            }
                            if (m != leadPointDrawingBasedOnCuttingDirection.Count - 1 || IsSamePoint(secondPolylinePoints[^1], originPoint))
                            {
                                continue;
                            }
                            if (currentEdge.ShapeParam.Bevel != null && !currentEdge.ShapeParam.Bevel.IsTemp)
                            {
                                cuttingSpeed = currentEdge.ShapeParam.Bevel.FeedRate;
                                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                if (cuttingSpeed > 0.0)
                                {
                                    writtenSpeed = cuttingSpeed;
                                }
                            }
                            else
                            {
                                if (currentEdge.ShapeParam.HasBevel())
                                {
                                    double sheetThicknessBasedOnCurrentCuttingSequence16 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(currentEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                    cuttingSpeed = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence16);
                                }
                                else
                                {
                                    cuttingSpeed = materialCuttingSpeed;
                                }
                                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                if (cuttingSpeed > 0.0)
                                {
                                    writtenSpeed = cuttingSpeed;
                                }
                            }
                            axes = FormatTransition(currentEdge.ShapeParam.Bevel, endAzimuth);
                            turnLine = FormatStationaryTransitionChange(currentEdge, writtenAzimuth, azimuth);
                            if (AppendMoveLine(ref leadBody, turnLine))
                            {
                                writtenAzimuth = endAzimuth;
                            }
                            if (inMiddleLoop = IsInMiddleLoop(currentEdge, middleLoopObjects, hasMiddleLoop))
                            {
                                _ = leadBody.AppendLine(middleLoopOnCode);
                            }
                            _ = leadBody.AppendLine(FormatMove(secondPolylinePoints[^1], ref originPoint, ref positionX, ref positionY) + axes);
                            if (inMiddleLoop)
                            {
                                inMiddleLoop = false;
                                _ = leadBody.AppendLine(middleLoopOffCode);
                            }
                        }
                        if (leadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                        {
                            _ = leadFooter.AppendLine("10");
                        }
                        else
                        {
                            UnitPoint contourEnd = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                            if (leadPoint.RequireLeadOutObject().ShapeParam.HasBevel())
                            {
                                IBevel leadOutAxes = EssiHelper.RequireBevel(leadPoint.LeadOutObject);
                                azimuth = leadOutAxes.CAxisStartAngle;
                                endAzimuth = leadOutAxes.CAxisEndAngle;
                            }
                            if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                            {
                                if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                {
                                    if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                    {
                                        if (!IsSamePoint(contourEnd, originPoint))
                                        {
                                            axes = FormatTransition(leadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth);
                                            _ = leadBody.AppendLine(FormatMove(contourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                        }
                                        UnitPoint contourCcwLeadOutStart = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        turnLine = FormatStationaryTransitionChange(leadPoint.LeadOutObject, writtenAzimuth, azimuth);
                                        axes = FormatEdgeTransition(leadPoint.LeadOutObject, endAzimuth);
                                        _ = AppendMoveLine(ref leadBody, turnLine);
                                        _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref contourCcwLeadOutStart) + "+" + axes);
                                    }
                                }
                                else if (leadPoint.LeadOutLength > 0.0)
                                {
                                    turnLine = FormatStationaryTransitionChange(leadPoint.LeadOutObject, writtenAzimuth, azimuth);
                                    axes = FormatEdgeTransition(leadPoint.LeadOutObject, endAzimuth);
                                    _ = AppendMoveLine(ref leadBody, turnLine);
                                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                            }
                            else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(contourEnd, originPoint))
                                    {
                                        axes = FormatTransition(leadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth);
                                        _ = leadBody.AppendLine(FormatMove(contourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                    }
                                    UnitPoint contourCwLeadOutStart = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    turnLine = FormatStationaryTransitionChange(leadPoint.LeadOutObject, writtenAzimuth, azimuth);
                                    axes = FormatEdgeTransition(leadPoint.LeadOutObject, endAzimuth);
                                    _ = AppendMoveLine(ref leadBody, turnLine);
                                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref contourCwLeadOutStart) + "+" + axes);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                turnLine = FormatStationaryTransitionChange(leadPoint.LeadOutObject, writtenAzimuth, azimuth);
                                axes = FormatEdgeTransition(leadPoint.LeadOutObject, endAzimuth);
                                _ = AppendMoveLine(ref leadBody, turnLine);
                                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                            }
                            _ = leadFooter.AppendLine("8");
                        }
                        FlushLead(leadHeader, leadBody, leadFooter, program);
                    }
                }
                else
                {
                    bool bevelHeightControlOff = false;
                    IBevel contourBevel = EssiHelper.RequireBevel(leadPoint.DrawObjects[0]);
                    double sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(contourBevel, bevelCuttingType, cuttingSequence);
                    double contourTilt = bevelCuttingType == BevelCuttingType.Bottom ? contourBevel.BottomAngle : contourBevel.TopAngle;
                    cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(contourTilt, sheetThicknessBasedOnCurrentCuttingSequence17);
                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref program);
                    if (cuttingSpeed > 0.0)
                    {
                        writtenSpeed = cuttingSpeed;
                    }
                    originPoint = new UnitPoint(positionX, positionY);
                    _ = leadHeader.AppendLine("5");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = leadHeader.AppendLine("78");
                    }
                    double bevelStartAzimuth = EssiHelper.RequireBevel(leadPoint.LeadInObject).CAxisStartAngle;
                    axes = FormatBevelAxesAtMove(leadPoint.RequireLeadInObject().ShapeParam.Bevel, ref bevelStartAzimuth, bevelCuttingType);
                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                    IBevel? otherBevel = leadPoint.LeadInLength == 0.0 ? leadPoint.DrawObjects[0].ShapeParam.Bevel : leadPoint.LeadInObject?.ShapeParam.Bevel;
                    if (otherBevel != null && leadPoint.IsBevelPiercing)
                    {
                        double otherCAxisStartAngle = otherBevel.CAxisStartAngle;
                        double bevelPiercingTilt = (bevelCuttingType == BevelCuttingType.Top) ? otherBevel.TopAngle : otherBevel.BottomAngle;
                        string bevelAzimuthText = (otherCAxisStartAngle >= 0.0) ? ("+" + otherCAxisStartAngle) : otherCAxisStartAngle.ToString(CultureInfo.CurrentCulture);
                        string bevelTiltText = (bevelPiercingTilt >= 0.0) ? ("+" + bevelPiercingTilt) : bevelPiercingTilt.ToString(CultureInfo.CurrentCulture);
                        string bevelPiercingLine = "+0+0#" + bevelAzimuthText + bevelTiltText.ToString();
                        _ = leadBody.AppendLine(bevelPiercingLine);
                    }
                    _ = leadFooter.AppendLine("6");
                    FlushLead(leadHeader, leadBody, leadFooter, program);
                    _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? leadHeader.AppendLine("9") : leadHeader.AppendLine("7");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = leadHeader.AppendLine("77");
                    }

                    UnitPoint bevelContourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                    double bevelPreviousStartAzimuth;
                    double bevelPreviousEndAzimuth;
                    double bevelWrittenAzimuth;
                    IBevel leadInAxes = EssiHelper.RequireBevel(leadPoint.LeadInObject);
                    azimuth = leadInAxes.CAxisStartAngle;
                    double bevelEndAzimuth = leadInAxes.CAxisEndAngle;
                    bevelWrittenAzimuth = azimuth;
                    string bevelTurnLine;
                    if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (HasLength(leadPoint.LeadInObject))
                            {
                                UnitPoint bevelCcwArcStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadInObject, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                                axes = FormatEdgeBevel(leadPoint.LeadInObject, bevelEndAzimuth, bevelCuttingType);
                                _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                                _ = leadBody.AppendLine(FormatMove(bevelContourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref bevelCcwArcStart) + "+" + axes);
                                bevelWrittenAzimuth = bevelEndAzimuth;
                            }
                        }
                        else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                        {
                            bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadInObject, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                            axes = FormatEdgeBevel(leadPoint.LeadInObject, bevelEndAzimuth, bevelCuttingType);
                            if (AppendMoveLine(ref leadBody, bevelTurnLine))
                            {
                                bevelWrittenAzimuth = bevelEndAzimuth;
                            }
                            _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                        }
                    }
                    else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        if (HasLength(leadPoint.LeadInObject))
                        {
                            UnitPoint bevelCwArcStart = new()
                            {
                                X = originPoint.XWhole,
                                Y = originPoint.YWhole
                            };
                            bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadInObject, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                            axes = FormatEdgeBevel(leadPoint.LeadInObject, bevelEndAzimuth, bevelCuttingType);
                            _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                            _ = leadBody.AppendLine(FormatMove(bevelContourStart, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadInArcCenterPoint, ref bevelCwArcStart) + "+" + axes);
                            bevelWrittenAzimuth = bevelEndAzimuth;
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                    {
                        bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadInObject, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                        axes = FormatEdgeBevel(leadPoint.LeadInObject, bevelEndAzimuth, bevelCuttingType);
                        if (AppendMoveLine(ref leadBody, bevelTurnLine))
                        {
                            bevelWrittenAzimuth = bevelEndAzimuth;
                        }
                        _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY) + axes);
                    }
                    List<IDrawObject> otherLeadPointDrawingBasedOnCuttingDirection = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint)
                            ?? throw new LeadPointFailedException();
                    bool bevelInMiddleLoop;
                    bool bevelHasMiddleLoop = true;
                    List<IDrawObject>? otherMiddleLoopObjects = LoopHelper.GetMiddleLoopObjects(otherLeadPointDrawingBasedOnCuttingDirection);
                    if (otherMiddleLoopObjects.IsNullOrEmpty())
                    {
                        bevelHasMiddleLoop = false;
                    }
                    IDrawObject? bevelPreviousEdge = null;
                    for (int edgeIndex = 0; edgeIndex < otherLeadPointDrawingBasedOnCuttingDirection.Count; edgeIndex++)
                    {
                        IDrawObject bevelEdge = otherLeadPointDrawingBasedOnCuttingDirection[edgeIndex];
                        bevelPreviousStartAzimuth = azimuth;
                        bevelPreviousEndAzimuth = bevelEndAzimuth;
                        IBevel edgeAxes = EssiHelper.RequireBevel(bevelEdge);
                        double edgeTilt = bevelCuttingType == BevelCuttingType.Top ? edgeAxes.TopAngle : edgeAxes.BottomAngle;
                        azimuth = edgeAxes.CAxisStartAngle;
                        bevelEndAzimuth = edgeAxes.CAxisEndAngle;
                        string bevelHeightCode = string.Empty;
                        if (edgeIndex > 0)
                        {
                            bevelPreviousEdge = otherLeadPointDrawingBasedOnCuttingDirection[edgeIndex - 1];
                            if (loopCornerHeightControl && bevelPreviousEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                            {
                                if (bevelEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (edgeIndex + 1 < otherLeadPointDrawingBasedOnCuttingDirection.Count && bevelPreviousEdge.ObjectType == CommonEnums.EShape.Line)
                                    {
                                        if (bevelEdge.ObjectType != CommonEnums.EShape.Line)
                                        {
                                            bevelHeightCode = "78";
                                        }
                                        else
                                        {
                                            IDrawObject bevelNextEdge = otherLeadPointDrawingBasedOnCuttingDirection[edgeIndex + 1];
                                            if (bevelNextEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                            {
                                                LineParameter sixthLineParameter = (LineParameter)bevelPreviousEdge.ShapeParam;
                                                LineParameter seventhLineParameter = (LineParameter)bevelEdge.ShapeParam;
                                                LineParameter eighthLineParameter = (LineParameter)bevelNextEdge.ShapeParam;
                                                if (!seventhLineParameter.Angle.EqualsInPrecision4(sixthLineParameter.Angle) && !seventhLineParameter.Angle.EqualsInPrecision4(eighthLineParameter.Angle))
                                                {
                                                    bevelHeightCode = "78";
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    bevelHeightCode = "77";
                                }
                            }
                            if (bevelPreviousEdge != null && bevelPreviousEdge.ObjectType == CommonEnums.EShape.Line)
                            {
                                bevelHeightControlOff = true;
                            }
                            else
                            {
                                bevelHeightControlOff = false;
                                if (bevelEdge.ShapeParam.HasBevel())
                                {
                                    sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                    cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(edgeTilt, sheetThicknessBasedOnCurrentCuttingSequence17);
                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                    if (cuttingSpeed > 0.0)
                                    {
                                        writtenSpeed = cuttingSpeed;
                                    }
                                }
                            }
                        }
                        switch (bevelEdge)
                        {
                            case CurveTool secondCurve when secondCurve.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    CurveTool fourthEdge = secondCurve;
                                    if (!IsSamePoint(fourthEdge.CurveParam.StartPoint, originPoint))
                                    {
                                        if (bevelPreviousEdge == null && edgeIndex == 0)
                                        {
                                            bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadInObject, bevelWrittenAzimuth, bevelPreviousStartAzimuth, bevelCuttingType);
                                            axes = FormatEdgeBevel(leadPoint.LeadInObject, bevelPreviousEndAzimuth, bevelCuttingType);
                                            if (AppendMoveLine(ref leadBody, bevelTurnLine))
                                            {
                                                bevelWrittenAzimuth = bevelPreviousEndAzimuth;
                                            }
                                            _ = leadBody.AppendLine(FormatMove(fourthEdge.CurveParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                            if (!string.IsNullOrEmpty(bevelHeightCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = leadBody.AppendLine(bevelHeightCode);
                                            }
                                        }
                                        else
                                        {
                                            if (bevelHeightControlOff)
                                            {
                                                bevelHeightControlOff = false;
                                                if (bevelEdge.ShapeParam.HasBevel())
                                                {
                                                    sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                                    cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(edgeTilt, sheetThicknessBasedOnCurrentCuttingSequence17);
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                            }
                                            bevelTurnLine = FormatStationaryBevelChange(bevelPreviousEdge, bevelWrittenAzimuth, bevelPreviousStartAzimuth, bevelCuttingType);
                                            axes = FormatEdgeBevel(bevelPreviousEdge, bevelPreviousEndAzimuth, bevelCuttingType);
                                            if (AppendMoveLine(ref leadBody, bevelTurnLine))
                                            {
                                                bevelWrittenAzimuth = bevelPreviousEndAzimuth;
                                            }
                                            if (bevelInMiddleLoop = IsInMiddleLoop(bevelPreviousEdge, otherMiddleLoopObjects, bevelHasMiddleLoop))
                                            {
                                                _ = leadBody.AppendLine(middleLoopOnCode);
                                            }
                                            _ = leadBody.AppendLine(FormatMove(fourthEdge.CurveParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                            if (bevelInMiddleLoop)
                                            {
                                                _ = leadBody.AppendLine(middleLoopOffCode);
                                            }
                                            if (!string.IsNullOrEmpty(bevelHeightCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = leadBody.AppendLine(bevelHeightCode);
                                            }
                                        }
                                    }
                                    if (bevelHeightControlOff)
                                    {
                                        bevelHeightControlOff = false;
                                        if (bevelEdge.ShapeParam.HasBevel())
                                        {
                                            sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                            cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(edgeTilt, sheetThicknessBasedOnCurrentCuttingSequence17);
                                            AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                            if (cuttingSpeed > 0.0)
                                            {
                                                writtenSpeed = cuttingSpeed;
                                            }
                                        }
                                    }
                                    UnitPoint bevelCurveStart = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    bevelTurnLine = FormatStationaryBevelChange(fourthEdge, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                                    axes = FormatEdgeBevel(fourthEdge, bevelEndAzimuth, bevelCuttingType);
                                    _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                                    if (bevelInMiddleLoop = IsInMiddleLoop(fourthEdge, otherMiddleLoopObjects, bevelHasMiddleLoop))
                                    {
                                        _ = leadBody.AppendLine(middleLoopOnCode);
                                    }
                                    _ = leadBody.AppendLine(FormatMove(fourthEdge.CurveParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(fourthEdge.CurveParam.CenterPoint, ref bevelCurveStart) + ((fourthEdge.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                    bevelWrittenAzimuth = bevelEndAzimuth;
                                    if (bevelInMiddleLoop)
                                    {
                                        _ = leadBody.AppendLine(middleLoopOffCode);
                                    }
                                    continue;
                                }
                            case CircleTool secondCircle when secondCircle.ObjectType == CommonEnums.EShape.Circle:
                                {
                                    CircleTool otherCircleTool = secondCircle;
                                    bevelContourStart = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                    bevelTurnLine = FormatStationaryBevelChange(otherCircleTool, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                                    axes = FormatBevelAxes(otherCircleTool.ShapeParam.Bevel, bevelEndAzimuth, bevelCuttingType);
                                    if (AppendMoveLine(ref leadBody, bevelTurnLine))
                                    {
                                        bevelWrittenAzimuth = bevelEndAzimuth;
                                    }
                                    _ = leadBody.AppendLine(FormatMove(bevelContourStart, ref originPoint, ref positionX, ref positionY) + axes);
                                    UnitPoint bevelCircleStart = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    bevelTurnLine = FormatStationaryBevelChange(otherCircleTool, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                                    axes = FormatEdgeBevel(otherCircleTool, bevelEndAzimuth, bevelCuttingType);
                                    _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                                    _ = leadBody.AppendLine(FormatOffset(samePoint, ref samePoint) + FormatOffset(otherCircleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + axes);
                                    bevelWrittenAzimuth = bevelEndAzimuth;
                                    originPoint = bevelCircleStart;
                                    continue;
                                }
                            case ArcTool secondArc when secondArc.ObjectType == CommonEnums.EShape.Arc:
                                {
                                    ArcTool secondArcTool = secondArc;
                                    if (!IsSamePoint(secondArcTool.ArcParam.StartPoint, originPoint))
                                    {
                                        if (bevelPreviousEdge == null && edgeIndex == 0)
                                        {
                                            bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadInObject, bevelWrittenAzimuth, bevelPreviousStartAzimuth, bevelCuttingType);
                                            axes = FormatEdgeBevel(leadPoint.LeadInObject, bevelPreviousEndAzimuth, bevelCuttingType);
                                            if (AppendMoveLine(ref leadBody, bevelTurnLine))
                                            {
                                                bevelWrittenAzimuth = bevelPreviousEndAzimuth;
                                            }
                                            _ = leadBody.AppendLine(FormatMove(secondArcTool.ArcParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                            if (!string.IsNullOrEmpty(bevelHeightCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = leadBody.AppendLine(bevelHeightCode);
                                            }
                                        }
                                        else
                                        {
                                            if (bevelHeightControlOff)
                                            {
                                                bevelHeightControlOff = false;
                                                if (bevelEdge.ShapeParam.HasBevel())
                                                {
                                                    sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                                    cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(edgeTilt, sheetThicknessBasedOnCurrentCuttingSequence17);
                                                    AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                                    if (cuttingSpeed > 0.0)
                                                    {
                                                        writtenSpeed = cuttingSpeed;
                                                    }
                                                }
                                            }
                                            bevelTurnLine = FormatStationaryBevelChange(bevelPreviousEdge, bevelWrittenAzimuth, bevelPreviousStartAzimuth, bevelCuttingType);
                                            axes = FormatEdgeBevel(bevelPreviousEdge, bevelPreviousEndAzimuth, bevelCuttingType);
                                            if (AppendMoveLine(ref leadBody, bevelTurnLine))
                                            {
                                                bevelWrittenAzimuth = bevelPreviousEndAzimuth;
                                            }
                                            if (bevelInMiddleLoop = IsInMiddleLoop(bevelPreviousEdge, otherMiddleLoopObjects, bevelHasMiddleLoop))
                                            {
                                                _ = leadBody.AppendLine(middleLoopOnCode);
                                            }
                                            _ = leadBody.AppendLine(FormatMove(secondArcTool.ArcParam.StartPoint, ref originPoint, ref positionX, ref positionY) + axes);
                                            if (bevelInMiddleLoop)
                                            {
                                                _ = leadBody.AppendLine(middleLoopOffCode);
                                            }
                                            if (!string.IsNullOrEmpty(bevelHeightCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = leadBody.AppendLine(bevelHeightCode);
                                            }
                                        }
                                    }
                                    if (bevelHeightControlOff)
                                    {
                                        bevelHeightControlOff = false;
                                        if (bevelEdge.ShapeParam.HasBevel())
                                        {
                                            sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                            cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(edgeTilt, sheetThicknessBasedOnCurrentCuttingSequence17);
                                            AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                            if (cuttingSpeed > 0.0)
                                            {
                                                writtenSpeed = cuttingSpeed;
                                            }
                                        }
                                    }
                                    UnitPoint bevelArcStart = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    bevelTurnLine = FormatStationaryBevelChange(secondArcTool, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                                    axes = FormatEdgeBevel(secondArcTool, bevelEndAzimuth, bevelCuttingType);
                                    _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                                    if (bevelInMiddleLoop = IsInMiddleLoop(secondArcTool, otherMiddleLoopObjects, bevelHasMiddleLoop))
                                    {
                                        _ = leadBody.AppendLine(middleLoopOnCode);
                                    }
                                    _ = leadBody.AppendLine(FormatMove(secondArcTool.ArcParam.EndPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(secondArcTool.ArcParam.CenterPoint, ref bevelArcStart) + ((secondArcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + axes);
                                    bevelWrittenAzimuth = bevelEndAzimuth;
                                    if (bevelInMiddleLoop)
                                    {
                                        _ = leadBody.AppendLine(middleLoopOffCode);
                                    }
                                    continue;
                                }
                            default:
                                break;
                        }
                        UnitPoint[] thirdPolylinePoints = bevelEdge.GetPolylinePoints(isAllPoints: true);
                        for (int pointIndex = 0; pointIndex < thirdPolylinePoints.Length - 1; pointIndex++)
                        {
                            if (IsSamePoint(thirdPolylinePoints[pointIndex], originPoint))
                            {
                                continue;
                            }
                            if (bevelPreviousEdge == null && edgeIndex == 0)
                            {
                                bevelTurnLine = FormatStationaryBevelChange(bevelEdge, bevelWrittenAzimuth, bevelPreviousStartAzimuth, bevelCuttingType);
                                axes = FormatBevelAxes(bevelEdge.ShapeParam.Bevel, bevelPreviousEndAzimuth, bevelCuttingType);
                                if (AppendMoveLine(ref leadBody, bevelTurnLine))
                                {
                                    bevelWrittenAzimuth = bevelPreviousEndAzimuth;
                                }
                                if (bevelInMiddleLoop = IsInMiddleLoop(bevelPreviousEdge, otherMiddleLoopObjects, bevelHasMiddleLoop))
                                {
                                    _ = leadBody.AppendLine(middleLoopOnCode);
                                }
                                _ = leadBody.AppendLine(FormatMove(thirdPolylinePoints[pointIndex], ref originPoint, ref positionX, ref positionY) + axes);
                                if (bevelInMiddleLoop)
                                {
                                    _ = leadBody.AppendLine(middleLoopOffCode);
                                }
                            }
                            else
                            {
                                bevelTurnLine = FormatStationaryBevelChange(bevelPreviousEdge, bevelWrittenAzimuth, bevelPreviousStartAzimuth, bevelCuttingType);
                                axes = FormatBevelAxes(bevelPreviousEdge?.ShapeParam.Bevel, bevelPreviousEndAzimuth, bevelCuttingType);
                                if (AppendMoveLine(ref leadBody, bevelTurnLine))
                                {
                                    bevelWrittenAzimuth = bevelPreviousEndAzimuth;
                                }
                                if (bevelInMiddleLoop = IsInMiddleLoop(bevelPreviousEdge, otherMiddleLoopObjects, bevelHasMiddleLoop))
                                {
                                    _ = leadBody.AppendLine(middleLoopOnCode);
                                }
                                _ = leadBody.AppendLine(FormatMove(thirdPolylinePoints[pointIndex], ref originPoint, ref positionX, ref positionY) + axes);
                                if (bevelInMiddleLoop)
                                {
                                    _ = leadBody.AppendLine(middleLoopOffCode);
                                }
                            }
                            if (!bevelHeightControlOff)
                            {
                                continue;
                            }
                            bevelHeightControlOff = false;
                            if (bevelEdge.ShapeParam.HasBevel())
                            {
                                sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(edgeTilt, sheetThicknessBasedOnCurrentCuttingSequence17);
                                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                if (cuttingSpeed > 0.0)
                                {
                                    writtenSpeed = cuttingSpeed;
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(bevelHeightCode) && configuration.BevelSetting.HeightControl)
                        {
                            _ = leadBody.AppendLine(bevelHeightCode);
                        }
                        if (edgeIndex != otherLeadPointDrawingBasedOnCuttingDirection.Count - 1 || IsSamePoint(thirdPolylinePoints[^1], originPoint))
                        {
                            continue;
                        }
                        if (bevelHeightControlOff)
                        {
                            bevelHeightControlOff = false;
                            if (bevelEdge.ShapeParam.HasBevel())
                            {
                                sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelEdge.ShapeParam.Bevel, bevelCuttingType, cuttingSequence);
                                cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(edgeTilt, sheetThicknessBasedOnCurrentCuttingSequence17);
                                AppendCuttingSpeed(writtenSpeed, cuttingSpeed, ref leadBody);
                                if (cuttingSpeed > 0.0)
                                {
                                    writtenSpeed = cuttingSpeed;
                                }
                            }
                        }
                        axes = FormatBevelAxes(bevelEdge.ShapeParam.Bevel, bevelEndAzimuth, bevelCuttingType);
                        bevelTurnLine = FormatStationaryBevelChange(bevelEdge, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                        if (AppendMoveLine(ref leadBody, bevelTurnLine))
                        {
                            bevelWrittenAzimuth = bevelEndAzimuth;
                        }
                        if (bevelInMiddleLoop = IsInMiddleLoop(bevelEdge, otherMiddleLoopObjects, bevelHasMiddleLoop))
                        {
                            _ = leadBody.AppendLine(middleLoopOnCode);
                        }
                        _ = leadBody.AppendLine(FormatMove(thirdPolylinePoints[^1], ref originPoint, ref positionX, ref positionY) + axes);
                        if (bevelInMiddleLoop)
                        {
                            _ = leadBody.AppendLine(middleLoopOffCode);
                        }
                    }
                    if (leadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                    {
                        _ = leadFooter.AppendLine("10");
                    }
                    else
                    {
                        UnitPoint bevelContourEnd = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                        IBevel leadOutAxes = EssiHelper.RequireBevel(leadPoint.LeadOutObject);
                        azimuth = leadOutAxes.CAxisStartAngle;
                        bevelEndAzimuth = leadOutAxes.CAxisEndAngle;
                        if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(bevelContourEnd, originPoint))
                                    {
                                        axes = FormatBevelAxesAtMove(leadPoint.RequireLeadOutObject().ShapeParam.Bevel, ref azimuth, bevelCuttingType);
                                        _ = leadBody.AppendLine(FormatMove(bevelContourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                    }
                                    UnitPoint bevelCcwLeadOutStart = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadOutObject, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                                    axes = FormatEdgeBevel(leadPoint.LeadOutObject, bevelEndAzimuth, bevelCuttingType);
                                    _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                                    _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref bevelCcwLeadOutStart) + "+" + axes);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadOutObject, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                                axes = FormatEdgeBevel(leadPoint.LeadOutObject, bevelEndAzimuth, bevelCuttingType);
                                _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!IsSamePoint(bevelContourEnd, originPoint))
                                {
                                    axes = FormatBevelAxesAtMove(leadPoint.RequireLeadOutObject().ShapeParam.Bevel, ref azimuth, bevelCuttingType);
                                    _ = leadBody.AppendLine(FormatMove(bevelContourEnd, ref originPoint, ref positionX, ref positionY) + axes);
                                }
                                UnitPoint bevelCwLeadOutStart = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadOutObject, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                                axes = FormatEdgeBevel(leadPoint.LeadOutObject, bevelEndAzimuth, bevelCuttingType);
                                _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + FormatOffset(leadPoint.LeadOutArcCenterPoint, ref bevelCwLeadOutStart) + "+" + axes);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            bevelTurnLine = FormatStationaryBevelChange(leadPoint.LeadOutObject, bevelWrittenAzimuth, azimuth, bevelCuttingType);
                            axes = FormatEdgeBevel(leadPoint.LeadOutObject, bevelEndAzimuth, bevelCuttingType);
                            _ = AppendMoveLine(ref leadBody, bevelTurnLine);
                            _ = leadBody.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref originPoint, ref positionX, ref positionY) + axes);
                        }
                        _ = leadFooter.AppendLine("8");
                    }
                    FlushLead(leadHeader, leadBody, leadFooter, program);
                }
            }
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
                    FlushLead(leadHeader, leadBody, leadFooter, program);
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
                    FlushLead(leadHeader, leadBody, leadFooter, program);
                    continue;
                }
                _ = leadPoint.OriginalDrawObject;
                originPoint = new UnitPoint(positionX, positionY);
                _ = leadHeader.AppendLine("5");
                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY));
                _ = leadFooter.AppendLine("6");
                FlushLead(leadHeader, leadBody, leadFooter, program);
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
                FlushLead(leadHeader, leadBody, leadFooter, program);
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
                    FlushLead(leadHeader, leadBody, leadFooter, program);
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
                    FlushLead(leadHeader, leadBody, leadFooter, program);
                    continue;
                }
                _ = leadPoint.OriginalDrawObject;
                originPoint = new UnitPoint(positionX, positionY);
                _ = leadHeader.AppendLine("5");
                _ = leadBody.AppendLine(FormatMove(leadPoint.LeadInPoint, ref originPoint, ref positionX, ref positionY));
                _ = leadFooter.AppendLine("6");
                FlushLead(leadHeader, leadBody, leadFooter, program);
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
                FlushLead(leadHeader, leadBody, leadFooter, program);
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

        private static void FlushLead(StringBuilder leadHeader, StringBuilder leadBody, StringBuilder leadFooter, StringBuilder program)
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

        private static void AppendCuttingSpeed(double writtenSpeed, double cuttingSpeed, ref StringBuilder program)
        {
            if (cuttingSpeed != writtenSpeed && !(cuttingSpeed < 1.0))
            {
                _ = program.AppendLine("39");
                _ = program.AppendLine(cuttingSpeed.ToString(CultureInfo.CurrentCulture));
            }
        }

        private static bool LimitTilt => ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam;

        private static string FormatEdgeBevel(IDrawObject? edge, double azimuth, BevelCuttingType cut)
        {
            return FormatBevelAxes(edge?.ShapeParam.Bevel, azimuth, cut);
        }

        private static string FormatBevelAxes(IBevel? bevel, double azimuth, BevelCuttingType cut)
        {
            return EssiHelper.FormatBevel(bevel, azimuth, cut, neutralAxes, LimitTilt);
        }

        private static string FormatLeadInAxes(IDrawObject? edge, BevelCuttingType cut)
        {
            const string neutral = "#+0+0";
            if (LimitTilt)
            {
                return edge == null ? neutral : EssiHelper.FormatAngles(Configuration.GetConfiguration().PipeCAxis,
                    BevelDAngleRange.ValidateDAngle(edge.ShapeParam.DAngle));
            }

            if (edge?.ShapeParam.Bevel is not { } bevel)
            {
                return neutral;
            }
            string suffix = EssiHelper.FormatBevel(bevel, bevel.CAxisStartAngle, cut, string.Empty);
            return suffix.Length == 0 ? neutral : suffix;
        }

        private static string FormatBevelAxesAtMove(IBevel? bevel, ref double azimuth, BevelCuttingType cut)
        {
            if (LimitTilt)
            {
                azimuth = Configuration.GetConfiguration().PipeCAxis;
                return EssiHelper.FormatAngles(azimuth, 0);
            }
            return FormatBevelAxes(bevel, azimuth, cut);
        }

        private static string FormatEdgeTransition(IDrawObject? edge, double azimuth)
        {
            return FormatTransition(edge?.ShapeParam.Bevel, azimuth);
        }

        private static string FormatTransition(IBevel? bevel, double azimuth)
        {
            return EssiHelper.FormatTransition(bevel, azimuth, neutralAxes, LimitTilt);
        }

        private static bool IsInMiddleLoop(IDrawObject? edge, List<IDrawObject>? middleLoopObjects, bool hasMiddleLoop)
        {
            return hasMiddleLoop && edge != null && middleLoopObjects != null && middleLoopObjects.Contains(edge);
        }

        private static bool HasLength(IDrawObject? edge)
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

        private static List<BevelCuttingType> GetCuttingSequence(LeadPoint leadPoint)
        {
            return leadPoint.GetCuttingSequence();
        }

    }
}
