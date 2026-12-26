using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.Data;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class GenerateESSICommand : BaseCommand
    {
        private CamCanvas Workspace => (CamCanvas)CurrentCanvas;

        private static string fallback = string.Empty;

        public string ExportDirectory { get; set; } = string.Empty;

        public string ExportFileNameOnly { get; set; } = string.Empty;

        public bool IsQuickExport { get; set; }

        public bool ExportEssiOnly { get; set; }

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
                        ExportToCurrentFile();
                    }
                }
                else if (ExportEssiOnly)
                {
                    ExportProgramOnly();
                }
                else
                {
                    ExportProgramWithReport();
                }
                CurrentCanvas.EnableMouseMove();
            }
        }

        private void ExportProgramWithReport()
        {
            Workspace.MCommandHelper.HandleCancelMove();
            Configuration configuration = Configuration.GetConfiguration();
            string fileNamePrefix = configuration.PdfExportSettings.FileNamePrefix;
            int fileCounter = configuration.PdfExportSettings.FileCounter;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.ESSI);
            bool usesSuggestedName = fileNameSuggestion.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals(ExportFileNameOnly.Trim().ToUpper(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal);
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            StockHelper.UpdateSheetStock(Workspace, currentSheetOnly: false);
            List<string> list = SaveSheetPrograms(exportDirectory, exportFileNameOnly);
            Workspace.DataModel.RemoveSelectedObjects();
            CamCanvas.SetFitToScreen();
            string name = Workspace.SelectedPanel?.Name ?? Workspace.CurrentSheetName;
            string reportPath = Path.Combine(exportDirectory, FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + ".pdf");
            if (usesSuggestedName)
            {
                fileCounter++;
                reportPath = Path.Combine(exportDirectory, $"{fileNamePrefix}{fileCounter}.pdf".Trim()).Trim();
            }
            else if (list.Count > 1)
            {
                reportPath = Path.Combine(exportDirectory, FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + "-1.pdf");
            }
            bool reportSaved = ReportHelper.CreateSheetReport(name, reportPath, Workspace, list, configuration.PdfExportSettings, configuration.ExcelExportSettings);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage(reportSaved ? "FILES_SAVED" : "MPG_SAVED_PDF_FAILED"),
                string.Empty, MessageBoxButtons.Ok, reportSaved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void ExportProgramOnly()
        {
            Workspace.MCommandHelper.HandleCancelMove();
            _ = Configuration.GetConfiguration();
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            StockHelper.UpdateSheetStock(Workspace, currentSheetOnly: false);
            _ = SaveSheetPrograms(exportDirectory, exportFileNameOnly);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private List<string> SaveSheetPrograms(string exportDirectory, string exportFileNameOnly)
        {
            Configuration configuration = Configuration.GetConfiguration();
            Workspace.SaveShapesToMultiSheetDirectory();
            configuration.RoundESSI = false;
            string fileNamePrefix = configuration.PdfExportSettings.FileNamePrefix;
            int fileCounter = configuration.PdfExportSettings.FileCounter;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.ESSI);
            bool usesSuggestedName = fileNameSuggestion.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals(exportFileNameOnly.Trim().ToUpper(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal);
            string[] savedFiles = new string[Workspace.MultiSheetFileNames.Count];
            SheetHelper.ExecuteOnSheetsInSquence(Workspace, (camCanvas2, sheetInfo, num, flag) =>
            {
                camCanvas2.CurrentSheetReplicateCount = sheetInfo.ReplicationCount;
                camCanvas2.ToolPath = sheetInfo.ToolPath;
                camCanvas2.LoadRemnantFromSheetInfo(sheetInfo);
                Workspace.RebuildCanvasGeometry();
                string text = Path.Combine(exportDirectory, $"{exportFileNameOnly}.mpg");
                if (usesSuggestedName)
                {
                    fileCounter++;
                    text = Path.Combine(exportDirectory, $"{fileNamePrefix}{fileCounter}.mpg".Trim()).Trim();
                }
                else if (flag)
                {
                    string arg = (num + 1).ToString(System.Globalization.CultureInfo.CurrentCulture);
                    text = Path.Combine(exportDirectory, $"{exportFileNameOnly}-{arg}.mpg");
                }
                else
                {
                    text = Path.Combine(exportDirectory, $"{exportFileNameOnly}.mpg");
                }
                if (configuration.RoundESSI)
                {
                    WriteRoundedProgram(text);
                }
                else
                {
                    WriteProgram(text);
                }
                savedFiles[num] = text;
            }, (camCanvas3, sheetInfo2, num) =>
            {
                camCanvas3.ClearAll();
                camCanvas3.DataModel.ActiveLayer.AddObject([.. sheetInfo2.ActiveLayer?.Objects ?? throw new InvalidOperationException("The sheet has no ActiveLayer.")]);
                camCanvas3.DataModel.InformerLayer.AddObject([.. sheetInfo2.InformerLayer?.Objects ?? throw new InvalidOperationException("The sheet has no InformerLayer.")]);
                camCanvas3.CurrentSheetReplicateCount = sheetInfo2.ReplicationCount;
                camCanvas3.ToolPath = sheetInfo2.ToolPath;
                camCanvas3.LoadRemnantFromSheetInfo(sheetInfo2);
                Workspace.RebuildCanvasGeometry();
            }, isSequential: true);
            if (usesSuggestedName && configuration.PdfExportSettings.FileCounter == fileCounter)
            {
                configuration.PdfExportSettings.FileCounter++;
            }
            else
            {
                configuration.PdfExportSettings.FileCounter = fileCounter;
            }
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            return [.. savedFiles];
        }

        private void ExportToCurrentFile()
        {
            Configuration configuration = Configuration.GetConfiguration();
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            string filePath = Path.Combine(exportDirectory, exportFileNameOnly);
            if (configuration.RoundESSI)
            {
                WriteRoundedProgram(filePath);
            }
            else
            {
                WriteProgram(filePath);
            }
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void WriteRoundedProgram(string fileName)
        {
            GenerateESSICommand generateESSICommand = new()
            {
                CurrentCanvas = Workspace
            };
            generateESSICommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(fileName);
        }

        private void WriteProgram(string fileName)
        {
            GenerateESSICommand generateESSICommand = new()
            {
                CurrentCanvas = Workspace
            };
            generateESSICommand.GenerateEssiCodeAsPerV6OrV7(fileName);
        }

        public void GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string fileName)
        {
            if (Workspace.ToolPath.Count <= 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder stringBuilder = new();
            string value = string.Empty;
            string materialTypeName = string.Empty;
            string thicknessText = string.Empty;
            if (configuration.MaterialId > 0)
            {
                value = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                materialTypeName = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                thicknessText = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            _ = stringBuilder.AppendLine("3");
            _ = stringBuilder.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = stringBuilder.AppendFormat(System.Globalization.CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(value);
            _ = stringBuilder.AppendLine(materialTypeName);
            _ = stringBuilder.AppendLine(thicknessText);
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = stringBuilder.AppendLine("4");
            UnitPoint center = new()
            {
                X = 0.0,
                Y = 0.0
            };
            UnitPoint unitPoint = new()
            {
                X = 0.0,
                Y = 0.0
            };
            double penX = 0.0;
            double penY = 0.0;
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
                    LeadPoint otherLeadPoint = leadPoint;
                    RemnantTool remnantTool = (RemnantTool)otherLeadPoint.DrawObjects.First();
                    _ = stringBuilder.AppendLine("5");
                    unitPoint = new UnitPoint(penX, penY);
                    _ = stringBuilder.AppendLine(FormatRoundedMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                    _ = stringBuilder.AppendLine("6");
                    _ = stringBuilder.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!IsSameRoundedPoint(polylinePoints[j], unitPoint))
                        {
                            _ = stringBuilder.AppendLine(FormatRoundedMove(polylinePoints[j], ref unitPoint, ref penX, ref penY));
                        }
                    }
                    _ = stringBuilder.AppendLine(FormatRoundedMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY));
                    _ = stringBuilder.AppendLine("8");
                    continue;
                }
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
                if (closeShapeTool is null)
                {
                    continue;
                }
                _ = stringBuilder.AppendLine("5");
                unitPoint = new UnitPoint(penX, penY);
                _ = stringBuilder.AppendLine(FormatRoundedMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                _ = stringBuilder.AppendLine("6");
                _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        UnitPoint firstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                        UnitPoint secondUnitPoint = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = stringBuilder.AppendLine(FormatRoundedMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + FormatRoundedArcCenter(leadPoint.LeadInArcCenterPoint, ref secondUnitPoint) + "+");
                    }
                    else
                    {
                        _ = stringBuilder.AppendLine(FormatRoundedMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                    }
                }
                else
                {
                    UnitPoint otherFirstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        UnitPoint otherSecondUnitPoint = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = stringBuilder.AppendLine(FormatRoundedMove(otherFirstUnitPoint, ref unitPoint, ref penX, ref penY) + FormatRoundedArcCenter(leadPoint.LeadInArcCenterPoint, ref otherSecondUnitPoint) + "+");
                    }
                    else
                    {
                        _ = stringBuilder.AppendLine(FormatRoundedMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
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
                                double num = Math.Abs(curveTool.CurveParam.SweepAngle);
                                double arcLength = Math.PI * 2.0 * curveTool.CurveParam.Radius * (num / 360.0);
                                if (!(arcLength < 0.01))
                                {
                                    if (!IsSameRoundedPoint(curveTool.CurveParam.StartPoint, unitPoint))
                                    {
                                        _ = stringBuilder.AppendLine(FormatRoundedMove(curveTool.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY));
                                    }
                                    UnitPoint thirdSecondUnitPoint = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    _ = stringBuilder.AppendLine(FormatRoundedMove(curveTool.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatRoundedArcCenter(curveTool.CurveParam.CenterPoint, ref thirdSecondUnitPoint) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+"));
                                }
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint thirdFirstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                _ = stringBuilder.AppendLine(FormatRoundedMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY));
                                UnitPoint otherUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder.AppendLine(FormatRoundedArcCenter(center, ref center) + FormatRoundedArcCenter(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+"));
                                unitPoint = RoundToTenth(otherUnitPoint);
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!IsSameRoundedPoint(arcTool.ArcParam.StartPoint, unitPoint))
                                {
                                    _ = stringBuilder.AppendLine(FormatRoundedMove(arcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY));
                                }
                                UnitPoint fourthSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder.AppendLine(FormatRoundedMove(arcTool.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatRoundedArcCenter(arcTool.ArcParam.CenterPoint, ref fourthSecondUnitPoint) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+"));
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < polylinePoints2.Length - 1; l++)
                    {
                        if (!IsSameRoundedPoint(polylinePoints2[l], unitPoint))
                        {
                            _ = stringBuilder.AppendLine(FormatRoundedMove(polylinePoints2[l], ref unitPoint, ref penX, ref penY));
                        }
                    }
                    if (k == drawingObjects.Count - 1 && !IsSameRoundedPoint(polylinePoints2[^1], unitPoint))
                    {
                        _ = stringBuilder.AppendLine(FormatRoundedMove(polylinePoints2[^1], ref unitPoint, ref penX, ref penY));
                    }
                }
                if (leadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                {
                    _ = stringBuilder.AppendLine("10");
                    continue;
                }
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        UnitPoint fourthFirstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                        if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                        {
                            if (!IsSameRoundedPoint(fourthFirstUnitPoint, unitPoint))
                            {
                                _ = stringBuilder.AppendLine(FormatRoundedMove(fourthFirstUnitPoint, ref unitPoint, ref penX, ref penY));
                            }
                            UnitPoint current = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            _ = stringBuilder.AppendLine(FormatRoundedMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatRoundedArcCenter(leadPoint.LeadOutArcCenterPoint, ref current) + "+");
                        }
                    }
                    else if (leadPoint.LeadOutLength > 0.0)
                    {
                        _ = stringBuilder.AppendLine(FormatRoundedMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY));
                    }
                }
                else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                {
                    UnitPoint thirdUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                    if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                    {
                        if (!IsSameRoundedPoint(thirdUnitPoint, unitPoint))
                        {
                            _ = stringBuilder.AppendLine(FormatRoundedMove(thirdUnitPoint, ref unitPoint, ref penX, ref penY));
                        }
                        UnitPoint otherCurrent = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = stringBuilder.AppendLine(FormatRoundedMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatRoundedArcCenter(leadPoint.LeadOutArcCenterPoint, ref otherCurrent) + "+");
                    }
                }
                else if (leadPoint.LeadOutLength > 0.0)
                {
                    _ = stringBuilder.AppendLine(FormatRoundedMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY));
                }
                _ = stringBuilder.AppendLine("8");
            }
            using Stream stream = new FileStream(fileName, FileMode.Create);
            if (File.Exists(fileName))
            {
                using StreamWriter streamWriter = new(stream);
                streamWriter.Write(stringBuilder.ToString());
                streamWriter.Close();
            }
            stream.Close();
        }

        private static string FormatRoundedMove(UnitPoint target, ref UnitPoint current, ref double totalX, ref double totalY)
        {
            UnitPoint unitPoint = target - current;
            current = target;
            double num = unitPoint.XWhole.Round(1);
            double roundedY = unitPoint.YWhole.Round(1);
            double scaledX = num * 10.0;
            double scaledY = roundedY * 10.0;
            totalX += num;
            totalY += roundedY;
            return ((scaledX >= 0.0) ? ("+" + scaledX) : scaledX.ToString(System.Globalization.CultureInfo.CurrentCulture)) + ((scaledY >= 0.0) ? ("+" + scaledY) : scaledY.ToString(System.Globalization.CultureInfo.CurrentCulture));
        }

        private static string FormatRoundedArcCenter(UnitPoint center, ref UnitPoint current)
        {
            UnitPoint unitPoint = center - current;
            current = RoundToTenth(center);
            double num = unitPoint.XWhole.Round(1);
            double roundedY = unitPoint.YWhole.Round(1);
            double scaledX = num * 10.0;
            double scaledY = roundedY * 10.0;
            return ((scaledX >= 0.0) ? ("+" + scaledX) : scaledX.ToString(System.Globalization.CultureInfo.CurrentCulture)) + ((scaledY >= 0.0) ? ("+" + scaledY) : scaledY.ToString(System.Globalization.CultureInfo.CurrentCulture));
        }

        private static UnitPoint RoundToTenth(UnitPoint unitPoint)
        {
            return new UnitPoint(Math.Round(unitPoint.X, 1), Math.Round(unitPoint.Y, 1));
        }

        private static bool IsSameRoundedPoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = firstUnitPoint - secondUnitPoint;
            double num = ToRoundedUnits(unitPoint.X);
            double roundedY = ToRoundedUnits(unitPoint.Y);
            return num == 0.0 && roundedY == 0.0;
        }

        private static double ToRoundedUnits(double value)
        {
            return Math.Round(value, 1) * 10.0;
        }

        private static string FormatArcCenter(UnitPoint center, ref UnitPoint current)
        {
            UnitPoint unitPoint = center - current;
            current = center;
            double x = unitPoint.X;
            double y = unitPoint.Y;
            double num = x * 10.0;
            double scaledY = y * 10.0;
            string text = num.DecimalPlaceNoRounding();
            string yText = scaledY.DecimalPlaceNoRounding();
            return ((num >= 0.0) ? ("+" + text) : text) + ((scaledY >= 0.0) ? ("+" + yText) : yText);
        }

        private static string FormatMove(UnitPoint target, ref UnitPoint current, ref double totalX, ref double totalY)
        {
            UnitPoint unitPoint = target - current;
            current = target;
            double x = unitPoint.X;
            double y = unitPoint.Y;
            double num = x * 10.0;
            double scaledY = y * 10.0;
            totalX += x;
            totalY += y;
            string text = num.DecimalPlaceNoRounding();
            string yText = scaledY.DecimalPlaceNoRounding();
            return ((num >= 0.0) ? ("+" + text) : text) + ((scaledY >= 0.0) ? ("+" + yText) : yText);
        }

        private static bool IsSamePoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return firstUnitPoint.EqualsInPrecision(secondUnitPoint, CommonConstants.EssiPrecision);
        }

        private static void AppendIfNotBlank(ref StringBuilder stringBuilder, string line)
        {
            if (!string.IsNullOrEmpty(line) && !string.IsNullOrWhiteSpace(line))
            {
                _ = stringBuilder.AppendLine(line);
            }
        }

        public void GenerateEssiCodeAsPerV6OrV7(string fileName)
        {
            if (HasBevelShapes())
            {
                WriteBevelProgram(fileName);
            }
            else
            {
                WriteStraightProgram(fileName);
            }
        }

        private void WriteBevelProgram(string fileName)
        {
            if (Workspace.ToolPath.Count <= 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder stringBuilder2 = new();
            StringBuilder stringBuilder = new();
            StringBuilder otherStringBuilder = new();
            StringBuilder thirdStringBuilder = new();
            string value = string.Empty;
            string materialTypeName = string.Empty;
            string thicknessText = string.Empty;
            if (configuration.MaterialId > 0)
            {
                value = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                materialTypeName = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                thicknessText = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string empty = configuration.CuttingOffset.ToString(System.Globalization.CultureInfo.CurrentCulture);
            _ = stringBuilder2.AppendLine("3");
            _ = stringBuilder2.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = stringBuilder2.AppendFormat(System.Globalization.CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
            _ = stringBuilder2.AppendLine();
            _ = stringBuilder2.AppendLine(value);
            _ = stringBuilder2.AppendLine(materialTypeName);
            _ = stringBuilder2.AppendLine(thicknessText);
            _ = stringBuilder2.AppendLine(empty);
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder2.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = stringBuilder2.AppendLine("4");
            UnitPoint center = new()
            {
                X = 0.0,
                Y = 0.0
            };
            UnitPoint unitPoint = new()
            {
                X = 0.0,
                Y = 0.0
            };
            double penX = 0.0;
            double penY = 0.0;
            string torchOnCode = "88";
            string torchOffCode = "89";
            bool flag = false;
            fallback = "#+0+0";
            DataSet dataSet = MaterialThickness.FetchByMaterialThicknessID(configuration.MaterialThicknessId);
            if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
            {
                return;
            }
            double num = dataSet.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
            double lastSpeed = -1.0;
            double speed = num;
            IReadOnlyList<LeadPoint> list = LeadHelper.GetLeadPointsForExport(Workspace.ToolPath);
            if (list.Count > 0)
            {
                AppendCuttingSpeedChange(lastSpeed, speed, ref stringBuilder2);
            }
            LeadPoint? leadPoint = null;
            for (int i = 0; i < list.Count; i++)
            {
                LeadPoint otherLeadPoint = list[i];
                if (otherLeadPoint.DrawObjects.IsNullOrEmpty())
                {
                    continue;
                }

                double azimuth = 0.0;
                if (otherLeadPoint.CamShape != null)
                {
                    _ = stringBuilder2.AppendLine("3");
                    _ = stringBuilder2.AppendLine(otherLeadPoint.RequireCamShape().Id);
                    _ = stringBuilder2.AppendLine("4");
                }
                BevelCuttingType bevelCuttingType = otherLeadPoint.Type;
                string empty2;
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    if (otherLeadPoint is RemnantLeadPoint)
                    {
                        LeadPoint thirdLeadPoint = otherLeadPoint;
                        RemnantTool remnantTool = (RemnantTool)thirdLeadPoint.DrawObjects.First();
                        unitPoint = new UnitPoint(penX, penY);
                        _ = stringBuilder.AppendLine("5");
                        _ = otherStringBuilder.AppendLine(FormatMove(thirdLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                        _ = thirdStringBuilder.AppendLine("6");
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder2);
                        _ = stringBuilder.AppendLine("7");
                        UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                        for (int j = 0; j < polylinePoints.Length; j++)
                        {
                            if (!IsSameRoundedPoint(polylinePoints[j], unitPoint))
                            {
                                _ = otherStringBuilder.AppendLine(FormatMove(polylinePoints[j], ref unitPoint, ref penX, ref penY));
                            }
                        }
                        if (!IsSamePoint(thirdLeadPoint.LeadOutPoint, unitPoint))
                        {
                            _ = otherStringBuilder.AppendLine(FormatMove(thirdLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY));
                        }
                        _ = thirdStringBuilder.AppendLine("8");
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder2);
                        continue;
                    }
                    bool hasSideAndBevelTransition = false;
                    if (otherLeadPoint.OriginalDrawObject is CloseShapeTool { IsOuterShape: true })
                    {
                        hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(otherLeadPoint.DrawObjects);
                    }
                    if (!hasSideAndBevelTransition)
                    {
                        speed = num;
                        AppendCuttingSpeedChange(lastSpeed, speed, ref stringBuilder2);
                        if (speed > 0.0)
                        {
                            lastSpeed = speed;
                        }
                        unitPoint = new UnitPoint(penX, penY);
                        _ = stringBuilder.AppendLine("5");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("78");
                        }
                        _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                        _ = thirdStringBuilder.AppendLine("6");
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder2);
                        _ = otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("77");
                        }
                        if (leadPoint != null)
                        {
                            bool hasMiddleLoop = false;
                            if (leadPoint.Type != BevelCuttingType.Side)
                            {
                                hasMiddleLoop = true;
                            }
                            else
                            {
                                IDrawObject? drawObject = leadPoint.DrawObjects.LastOrDefault();
                                if (drawObject != null && LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                                {
                                    hasMiddleLoop = true;
                                }
                            }
                            if (hasMiddleLoop)
                            {
                                string text = "+0+0#+0+0";
                                string line = text;
                                if (otherLeadPoint.LeadInObject is { } stationaryLeadIn && stationaryLeadIn.ShapeParam.Bevel is { } stationaryBevel)
                                {
                                    double cAxisStartAngle = stationaryBevel.CAxisStartAngle;
                                    _ = stationaryBevel.CAxisEndAngle;
                                    line = FormatStationaryBevel(stationaryLeadIn, cAxisStartAngle, bevelCuttingType);
                                    if (string.IsNullOrEmpty(line))
                                    {
                                        line = text;
                                    }
                                }
                                AppendIfNotBlank(ref otherStringBuilder, line);
                            }
                        }
                        UnitPoint firstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                        BevelCuttingType side = BevelCuttingType.Side;
                        double azimuth2 = 0.0;
                        IDrawObject? leadInObject = otherLeadPoint.LeadInObject;
                        IDrawObject? edge = null;
                        BevelCuttingType cut = BevelCuttingType.Side;
                        double azimuth3 = 0.0;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (HasLength(otherLeadPoint.LeadInObject))
                                {
                                    UnitPoint secondUnitPoint = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty2 = FormatEdgeBevel(leadInObject, azimuth2, side);
                                    _ = otherStringBuilder.AppendLine(FormatMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadInArcCenterPoint, ref secondUnitPoint) + "+" + empty2);
                                }
                            }
                            else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                            {
                                empty2 = FormatEdgeBevel(leadInObject, azimuth2, side);
                                _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                            }
                        }
                        else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (HasLength(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint otherSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty2 = FormatEdgeBevel(leadInObject, azimuth2, side);
                                _ = otherStringBuilder.AppendLine(FormatMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadInArcCenterPoint, ref otherSecondUnitPoint) + "+" + empty2);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty2 = FormatEdgeBevel(leadInObject, azimuth2, side);
                            _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                        }
                        List<IDrawObject> drawObjects7 = otherLeadPoint.DrawObjects;
                        ShapeHelper.ArrangeShapesInStartEndFormat(ref drawObjects7);
                        double azimuth4 = 0.0;
                        if (otherLeadPoint.LeadInObject?.ShapeParam.Bevel is { } leadInBevel)
                        {
                            azimuth = leadInBevel.CAxisStartAngle;
                            azimuth4 = leadInBevel.CAxisEndAngle;
                        }
                        bool needsBevelReset = false;
                        for (int k = 0; k < drawObjects7.Count; k++)
                        {
                            IDrawObject otherDrawObject = drawObjects7[k];
                            string kerfCode = string.Empty;
                            bevelCuttingType = BevelCuttingType.Side;
                            if (k > 0)
                            {
                                edge = drawObjects7[k - 1];
                                cut = BevelCuttingType.Side;
                                azimuth3 = 0.0;
                                if (flag && edge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                    {
                                        if (k + 1 < drawObjects7.Count && edge.ObjectType == CommonEnums.EShape.Line)
                                        {
                                            if (otherDrawObject.ObjectType != CommonEnums.EShape.Line)
                                            {
                                                kerfCode = "78";
                                            }
                                            else
                                            {
                                                IDrawObject thirdDrawObject = drawObjects7[k + 1];
                                                if (thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                                {
                                                    LineParameter lineParameter = (LineParameter)edge.ShapeParam;
                                                    LineParameter otherLineParameter = (LineParameter)otherDrawObject.ShapeParam;
                                                    LineParameter thirdLineParameter = (LineParameter)thirdDrawObject.ShapeParam;
                                                    if (!otherLineParameter.Angle.EqualsInPrecision4(lineParameter.Angle) && !otherLineParameter.Angle.EqualsInPrecision4(thirdLineParameter.Angle))
                                                    {
                                                        kerfCode = "78";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        kerfCode = "77";
                                    }
                                }
                                if (edge != null && edge.ObjectType == CommonEnums.EShape.Line)
                                {
                                    needsBevelReset = true;
                                }
                                else
                                {
                                    needsBevelReset = false;
                                    if (otherDrawObject.ShapeParam.Bevel != null)
                                    {
                                        speed = otherDrawObject.ShapeParam.Bevel.FeedRate;
                                        AppendCuttingSpeedChange(lastSpeed, speed, ref stringBuilder2);
                                        if (speed > 0.0)
                                        {
                                            lastSpeed = speed;
                                        }
                                    }
                                    else
                                    {
                                        speed = num;
                                        AppendCuttingSpeedChange(lastSpeed, speed, ref stringBuilder2);
                                        if (speed > 0.0)
                                        {
                                            lastSpeed = speed;
                                        }
                                    }
                                }
                            }
                            switch (otherDrawObject)
                            {
                                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                                    {
                                        CurveTool curveTool = curve;
                                        if (!IsSamePoint(curveTool.CurveParam.StartPoint, unitPoint))
                                        {
                                            empty2 = FormatEdgeBevel(edge, azimuth3, cut);
                                            _ = otherStringBuilder.AppendLine(FormatMove(curveTool.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                            if (needsBevelReset)
                                            {
                                                needsBevelReset = false;
                                                if (otherDrawObject.ShapeParam.Bevel != null)
                                                {
                                                    speed = otherDrawObject.ShapeParam.Bevel.FeedRate;
                                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                    if (speed > 0.0)
                                                    {
                                                        lastSpeed = speed;
                                                    }
                                                }
                                                else
                                                {
                                                    speed = num;
                                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                    if (speed > 0.0)
                                                    {
                                                        lastSpeed = speed;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(kerfCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(kerfCode);
                                            }
                                        }
                                        UnitPoint thirdSecondUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = FormatEdgeBevel(curveTool, azimuth4, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(FormatMove(curveTool.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(curveTool.CurveParam.CenterPoint, ref thirdSecondUnitPoint) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        continue;
                                    }
                                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                                    {
                                        CircleTool circleTool = circle;
                                        UnitPoint otherFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                        if (!IsSamePoint(otherFirstUnitPoint, unitPoint))
                                        {
                                            empty2 = FormatBevelAxes(circleTool.ShapeParam.Bevel, azimuth, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(FormatMove(otherFirstUnitPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                        }
                                        UnitPoint otherUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = FormatEdgeBevel(circleTool, azimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(FormatArcCenter(center, ref center) + FormatArcCenter(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + empty2);
                                        unitPoint = otherUnitPoint;
                                        continue;
                                    }
                                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                                    {
                                        ArcTool arcTool = arc;
                                        if (!IsSamePoint(arcTool.ArcParam.StartPoint, unitPoint))
                                        {
                                            empty2 = FormatEdgeBevel(edge, azimuth3, cut);
                                            _ = otherStringBuilder.AppendLine(FormatMove(arcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                            if (needsBevelReset)
                                            {
                                                needsBevelReset = false;
                                                if (otherDrawObject.ShapeParam.Bevel != null)
                                                {
                                                    speed = otherDrawObject.ShapeParam.Bevel.FeedRate;
                                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                    if (speed > 0.0)
                                                    {
                                                        lastSpeed = speed;
                                                    }
                                                }
                                                else
                                                {
                                                    speed = num;
                                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                    if (speed > 0.0)
                                                    {
                                                        lastSpeed = speed;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(kerfCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(kerfCode);
                                            }
                                        }
                                        UnitPoint fourthSecondUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = FormatEdgeBevel(arcTool, azimuth4, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(FormatMove(arcTool.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(arcTool.ArcParam.CenterPoint, ref fourthSecondUnitPoint) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] polylinePoints2 = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (IsSamePoint(polylinePoints2[l], unitPoint))
                                {
                                    continue;
                                }
                                empty2 = l == 0 && edge != null
                                    ? FormatBevelAxes(edge.ShapeParam.Bevel, azimuth3, cut)
                                    : (l <= 0) ? fallback : FormatBevelAxes(otherDrawObject.ShapeParam.Bevel, azimuth, bevelCuttingType);
                                _ = otherStringBuilder.AppendLine(FormatMove(polylinePoints2[l], ref unitPoint, ref penX, ref penY) + empty2);
                                if (!needsBevelReset)
                                {
                                    continue;
                                }
                                needsBevelReset = false;
                                if (otherDrawObject.ShapeParam.Bevel != null)
                                {
                                    speed = otherDrawObject.ShapeParam.Bevel.FeedRate;
                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                    if (speed > 0.0)
                                    {
                                        lastSpeed = speed;
                                    }
                                }
                                else
                                {
                                    speed = num;
                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                    if (speed > 0.0)
                                    {
                                        lastSpeed = speed;
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(kerfCode) && configuration.BevelSetting.HeightControl)
                            {
                                _ = otherStringBuilder.AppendLine(kerfCode);
                            }
                            if (k == drawObjects7.Count - 1 && !IsSamePoint(polylinePoints2[^1], unitPoint))
                            {
                                IBevel? moveBevel = otherDrawObject.ShapeParam.Bevel;
                                if (otherDrawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel && moveBevel != null)
                                {
                                    bevelCuttingType = moveBevel.TopHeight > 0.0 ? BevelCuttingType.Top : BevelCuttingType.Bottom;
                                    azimuth = moveBevel.CAxisEndAngle;
                                }
                                empty2 = FormatBevelAxes(moveBevel, azimuth, bevelCuttingType);
                                _ = otherStringBuilder.AppendLine(FormatMove(polylinePoints2[^1], ref unitPoint, ref penX, ref penY) + empty2);
                            }
                        }
                        if (otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                        {
                            _ = thirdStringBuilder.AppendLine("10");
                        }
                        else
                        {
                            if (otherLeadPoint is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                            {
                                UnitPoint thirdFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LoPointOnShape : otherLeadPoint.LiloPointOnShape;
                                if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                                {
                                    if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                    {
                                        if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                        {
                                            if (!IsSamePoint(thirdFirstUnitPoint, unitPoint))
                                            {
                                                empty2 = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth, bevelCuttingType);
                                                _ = otherStringBuilder.AppendLine(FormatMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                            }
                                            UnitPoint current = new()
                                            {
                                                X = unitPoint.XWhole,
                                                Y = unitPoint.YWhole
                                            };
                                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadOutArcCenterPoint, ref current) + "+" + empty2);
                                        }
                                    }
                                    else if (otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                    }
                                }
                                else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                {
                                    if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        if (!IsSamePoint(thirdFirstUnitPoint, unitPoint))
                                        {
                                            empty2 = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(FormatMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                        }
                                        UnitPoint otherCurrent = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadOutArcCenterPoint, ref otherCurrent) + "+" + empty2);
                                    }
                                }
                                else if (otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                    _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                }
                            }
                            _ = thirdStringBuilder.AppendLine("8");
                        }
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder2);
                    }
                    else
                    {
                        IDrawObject leadIn = otherLeadPoint.RequireLeadInObject();
                        if (leadIn.ShapeParam.Bevel is { IsTemp: false } fixedBevel)
                        {
                            speed = fixedBevel.FeedRate;
                            AppendCuttingSpeedChange(lastSpeed, speed, ref stringBuilder2);
                            if (speed > 0.0)
                            {
                                lastSpeed = speed;
                            }
                        }
                        else
                        {
                            speed = num;
                            AppendCuttingSpeedChange(lastSpeed, speed, ref stringBuilder2);
                            if (speed > 0.0)
                            {
                                lastSpeed = speed;
                            }
                        }
                        unitPoint = new UnitPoint(penX, penY);
                        _ = stringBuilder.AppendLine("5");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("78");
                        }
                        _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                        IBevel? bevel = otherLeadPoint.LeadInLength == 0.0 ? otherLeadPoint.DrawObjects[0].ShapeParam.Bevel : otherLeadPoint.LeadInObject?.ShapeParam.Bevel;
                        if (bevel != null && otherLeadPoint.IsBevelPiercing)
                        {
                            double cAxisStartAngle2 = bevel.CAxisStartAngle;
                            double bottomAngle = bevel.BottomAngle;
                            string cAxisText = (cAxisStartAngle2 >= 0.0) ? ("+" + cAxisStartAngle2) : cAxisStartAngle2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string bevelAngleText = (bottomAngle >= 0.0) ? ("+" + bottomAngle) : bottomAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string bevelMoveLine = "+0+0#" + cAxisText + bevelAngleText.ToString();
                            _ = otherStringBuilder.AppendLine(bevelMoveLine);
                        }
                        _ = thirdStringBuilder.AppendLine("6");
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder2);
                        _ = otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("77");
                        }

                        UnitPoint fourthFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                        double stationaryAzimuth;
                        double edgeAzimuth;
                        IBevel leadInAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadInObject);
                        azimuth = leadInAxes.CAxisStartAngle;
                        double cAxisEndAngle = leadInAxes.CAxisEndAngle;
                        string empty3;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (HasLength(otherLeadPoint.LeadInObject))
                                {
                                    UnitPoint thirdCurrent = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, azimuth);
                                    empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, cAxisEndAngle);
                                    AppendIfNotBlank(ref otherStringBuilder, empty3);
                                    _ = otherStringBuilder.AppendLine(FormatMove(fourthFirstUnitPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadInArcCenterPoint, ref thirdCurrent) + "+" + empty2);
                                }
                            }
                            else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                            {
                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, azimuth);
                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, cAxisEndAngle);
                                AppendIfNotBlank(ref otherStringBuilder, empty3);
                                _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                            }
                        }
                        else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (HasLength(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint fourthCurrent = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, azimuth);
                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, cAxisEndAngle);
                                AppendIfNotBlank(ref otherStringBuilder, empty3);
                                _ = otherStringBuilder.AppendLine(FormatMove(fourthFirstUnitPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadInArcCenterPoint, ref fourthCurrent) + "+" + empty2);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, azimuth);
                            empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, cAxisEndAngle);
                            AppendIfNotBlank(ref otherStringBuilder, empty3);
                            _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                        }
                        List<IDrawObject> drawObjects = otherLeadPoint.DrawObjects;
                        bool isMiddleLoop = false;
                        bool enabled = true;
                        List<IDrawObject>? middleLoopObjects = LoopHelper.GetMiddleLoopObjects(drawObjects);
                        if (middleLoopObjects.IsNullOrEmpty())
                        {
                            enabled = false;
                        }
                        IDrawObject? otherEdge = null;
                        bool isBevelActive = false;
                        for (int m = 0; m < drawObjects.Count; m++)
                        {
                            IDrawObject fourthDrawObject = drawObjects[m];
                            stationaryAzimuth = azimuth;
                            edgeAzimuth = cAxisEndAngle;
                            IBevel edgeAxes = EssiHelper.RequireBevel(fourthDrawObject);
                            azimuth = edgeAxes.CAxisStartAngle;
                            cAxisEndAngle = edgeAxes.CAxisEndAngle;
                            string middleKerfCode = string.Empty;
                            if (m > 0)
                            {
                                otherEdge = drawObjects[m - 1];
                                if (flag && otherEdge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (fourthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                    {
                                        if (m + 1 < drawObjects.Count && otherEdge.ObjectType == CommonEnums.EShape.Line)
                                        {
                                            if (fourthDrawObject.ObjectType != CommonEnums.EShape.Line)
                                            {
                                                middleKerfCode = "78";
                                            }
                                            else
                                            {
                                                IDrawObject drawObject7 = drawObjects[m + 1];
                                                if (drawObject7.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                                {
                                                    LineParameter fourthLineParameter = (LineParameter)otherEdge.ShapeParam;
                                                    LineParameter lineParameter5 = (LineParameter)fourthDrawObject.ShapeParam;
                                                    LineParameter lineParameter6 = (LineParameter)drawObject7.ShapeParam;
                                                    if (!lineParameter5.Angle.EqualsInPrecision4(fourthLineParameter.Angle) && !lineParameter5.Angle.EqualsInPrecision4(lineParameter6.Angle))
                                                    {
                                                        middleKerfCode = "78";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        middleKerfCode = "77";
                                    }
                                }
                                if (otherEdge != null && otherEdge.ObjectType == CommonEnums.EShape.Line)
                                {
                                    isBevelActive = true;
                                }
                                else
                                {
                                    isBevelActive = false;
                                    if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                                    {
                                        speed = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                        AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                        if (speed > 0.0)
                                        {
                                            lastSpeed = speed;
                                        }
                                    }
                                    else
                                    {
                                        speed = num;
                                        AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                        if (speed > 0.0)
                                        {
                                            lastSpeed = speed;
                                        }
                                    }
                                }
                            }
                            switch (fourthDrawObject)
                            {
                                case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                    {
                                        CurveTool thirdEdge = curve2;
                                        if (!IsSamePoint(thirdEdge.CurveParam.StartPoint, unitPoint))
                                        {
                                            if (otherEdge == null && m == 0)
                                            {
                                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, stationaryAzimuth);
                                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, edgeAzimuth);
                                                AppendIfNotBlank(ref otherStringBuilder, empty3);
                                                _ = otherStringBuilder.AppendLine(FormatMove(thirdEdge.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                                if (!string.IsNullOrEmpty(middleKerfCode) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = otherStringBuilder.AppendLine(middleKerfCode);
                                                }
                                            }
                                            else
                                            {
                                                if (otherEdge?.ShapeParam.Bevel is { IsTemp: false })
                                                {
                                                    speed = otherEdge.ShapeParam.Bevel.FeedRate;
                                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                    if (speed > 0.0)
                                                    {
                                                        lastSpeed = speed;
                                                    }
                                                }
                                                else
                                                {
                                                    speed = num;
                                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                    if (speed > 0.0)
                                                    {
                                                        lastSpeed = speed;
                                                    }
                                                }
                                                empty3 = FormatStationaryTransition(otherEdge, stationaryAzimuth);
                                                empty2 = FormatEdgeTransition(otherEdge, edgeAzimuth);
                                                AppendIfNotBlank(ref otherStringBuilder, empty3);
                                                if (isMiddleLoop = IsEnabledAndListed(otherEdge, middleLoopObjects, enabled))
                                                {
                                                    _ = otherStringBuilder.AppendLine(torchOnCode);
                                                }
                                                _ = otherStringBuilder.AppendLine(FormatMove(thirdEdge.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                                if (isMiddleLoop)
                                                {
                                                    _ = otherStringBuilder.AppendLine(torchOffCode);
                                                }
                                                if (!string.IsNullOrEmpty(middleKerfCode) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = otherStringBuilder.AppendLine(middleKerfCode);
                                                }
                                            }
                                        }
                                        if (isBevelActive)
                                        {
                                            isBevelActive = false;
                                            if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                                            {
                                                speed = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                                AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                if (speed > 0.0)
                                                {
                                                    lastSpeed = speed;
                                                }
                                            }
                                            else
                                            {
                                                speed = num;
                                                AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                if (speed > 0.0)
                                                {
                                                    lastSpeed = speed;
                                                }
                                            }
                                        }
                                        UnitPoint current2 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = FormatStationaryTransition(thirdEdge, azimuth);
                                        empty2 = FormatEdgeTransition(thirdEdge, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, empty3);
                                        if (isMiddleLoop = IsEnabledAndListed(thirdEdge, middleLoopObjects, enabled))
                                        {
                                            _ = otherStringBuilder.AppendLine(torchOnCode);
                                        }
                                        _ = otherStringBuilder.AppendLine(FormatMove(thirdEdge.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(thirdEdge.CurveParam.CenterPoint, ref current2) + ((thirdEdge.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        if (isMiddleLoop)
                                        {
                                            isMiddleLoop = false;
                                            _ = otherStringBuilder.AppendLine(torchOffCode);
                                        }
                                        continue;
                                    }
                                case CircleTool circle2 when circle2.ObjectType == CommonEnums.EShape.Circle:
                                    {
                                        CircleTool fourthEdge = circle2;
                                        fourthFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                        empty3 = FormatStationaryTransition(fourthEdge, azimuth);
                                        empty2 = FormatTransition(fourthEdge.ShapeParam.Bevel, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, empty3);
                                        _ = otherStringBuilder.AppendLine(FormatMove(fourthFirstUnitPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                        UnitPoint thirdUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = FormatStationaryTransition(fourthEdge, azimuth);
                                        empty2 = FormatEdgeTransition(fourthEdge, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, empty3);
                                        _ = otherStringBuilder.AppendLine(FormatArcCenter(center, ref center) + FormatArcCenter(fourthEdge.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + empty2);
                                        unitPoint = thirdUnitPoint;
                                        continue;
                                    }
                                case ArcTool arc2 when arc2.ObjectType == CommonEnums.EShape.Arc:
                                    {
                                        ArcTool arcTool2 = arc2;
                                        if (!IsSamePoint(arcTool2.ArcParam.StartPoint, unitPoint))
                                        {
                                            if (otherEdge == null && m == 0)
                                            {
                                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, stationaryAzimuth);
                                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, edgeAzimuth);
                                                AppendIfNotBlank(ref otherStringBuilder, empty3);
                                                _ = otherStringBuilder.AppendLine(FormatMove(arcTool2.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                                if (!string.IsNullOrEmpty(middleKerfCode) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = otherStringBuilder.AppendLine(middleKerfCode);
                                                }
                                            }
                                            else
                                            {
                                                if (otherEdge?.ShapeParam.Bevel is { IsTemp: false })
                                                {
                                                    speed = otherEdge.ShapeParam.Bevel.FeedRate;
                                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                    if (speed > 0.0)
                                                    {
                                                        lastSpeed = speed;
                                                    }
                                                }
                                                else
                                                {
                                                    speed = num;
                                                    AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                    if (speed > 0.0)
                                                    {
                                                        lastSpeed = speed;
                                                    }
                                                }
                                                empty3 = FormatStationaryTransition(otherEdge, stationaryAzimuth);
                                                empty2 = FormatEdgeTransition(otherEdge, edgeAzimuth);
                                                AppendIfNotBlank(ref otherStringBuilder, empty3);
                                                if (isMiddleLoop = IsEnabledAndListed(otherEdge, middleLoopObjects, enabled))
                                                {
                                                    _ = otherStringBuilder.AppendLine(torchOnCode);
                                                }
                                                _ = otherStringBuilder.AppendLine(FormatMove(arcTool2.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                                if (isMiddleLoop)
                                                {
                                                    _ = stringBuilder2.AppendLine(torchOffCode);
                                                }
                                                if (!string.IsNullOrEmpty(middleKerfCode) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = otherStringBuilder.AppendLine(middleKerfCode);
                                                }
                                            }
                                        }
                                        if (isBevelActive)
                                        {
                                            isBevelActive = false;
                                            if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                                            {
                                                speed = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                                AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                if (speed > 0.0)
                                                {
                                                    lastSpeed = speed;
                                                }
                                            }
                                            else
                                            {
                                                speed = num;
                                                AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                                if (speed > 0.0)
                                                {
                                                    lastSpeed = speed;
                                                }
                                            }
                                        }
                                        UnitPoint current3 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = FormatStationaryTransition(arcTool2, azimuth);
                                        empty2 = FormatEdgeTransition(arcTool2, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, empty3);
                                        if (isMiddleLoop = IsEnabledAndListed(arcTool2, middleLoopObjects, enabled))
                                        {
                                            _ = otherStringBuilder.AppendLine(torchOnCode);
                                        }
                                        _ = otherStringBuilder.AppendLine(FormatMove(arcTool2.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(arcTool2.ArcParam.CenterPoint, ref current3) + ((arcTool2.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        if (isMiddleLoop)
                                        {
                                            isMiddleLoop = false;
                                            _ = otherStringBuilder.AppendLine(torchOffCode);
                                        }
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] polylinePoints3 = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            for (int n = 0; n < polylinePoints3.Length - 1; n++)
                            {
                                if (IsSamePoint(polylinePoints3[n], unitPoint))
                                {
                                    continue;
                                }
                                if (n == 0)
                                {
                                    if (otherEdge == null)
                                    {
                                        empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, stationaryAzimuth);
                                        empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, edgeAzimuth);
                                        AppendIfNotBlank(ref otherStringBuilder, empty3);
                                    }
                                    else
                                    {
                                        if (otherEdge.ShapeParam.Bevel is { IsTemp: false })
                                        {
                                            speed = otherEdge.ShapeParam.Bevel.FeedRate;
                                            AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                            if (speed > 0.0)
                                            {
                                                lastSpeed = speed;
                                            }
                                        }
                                        else
                                        {
                                            speed = num;
                                            AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                            if (speed > 0.0)
                                            {
                                                lastSpeed = speed;
                                            }
                                        }
                                        empty3 = FormatStationaryTransition(otherEdge, stationaryAzimuth);
                                        empty2 = FormatEdgeTransition(otherEdge, edgeAzimuth);
                                        AppendIfNotBlank(ref otherStringBuilder, empty3);
                                        if (isMiddleLoop = IsEnabledAndListed(otherEdge, middleLoopObjects, enabled))
                                        {
                                            _ = otherStringBuilder.AppendLine(torchOnCode);
                                        }
                                    }
                                }
                                else
                                {
                                    if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                                    {
                                        speed = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                        AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                        if (speed > 0.0)
                                        {
                                            lastSpeed = speed;
                                        }
                                    }
                                    else
                                    {
                                        speed = num;
                                        AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                        if (speed > 0.0)
                                        {
                                            lastSpeed = speed;
                                        }
                                    }
                                    empty3 = FormatStationaryTransition(fourthDrawObject, stationaryAzimuth);
                                    empty2 = FormatTransition(fourthDrawObject.ShapeParam.Bevel, edgeAzimuth);
                                    AppendIfNotBlank(ref otherStringBuilder, empty3);
                                    if (isMiddleLoop = IsEnabledAndListed(fourthDrawObject, middleLoopObjects, enabled))
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOnCode);
                                    }
                                }
                                _ = otherStringBuilder.AppendLine(FormatMove(polylinePoints3[n], ref unitPoint, ref penX, ref penY) + empty2);
                                if (isMiddleLoop)
                                {
                                    isMiddleLoop = false;
                                    _ = stringBuilder2.AppendLine(torchOffCode);
                                }
                            }
                            if (!string.IsNullOrEmpty(middleKerfCode) && configuration.BevelSetting.HeightControl)
                            {
                                _ = otherStringBuilder.AppendLine(middleKerfCode);
                            }
                            if (m != drawObjects.Count - 1 || IsSamePoint(polylinePoints3[^1], unitPoint))
                            {
                                continue;
                            }
                            if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                            {
                                speed = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                if (speed > 0.0)
                                {
                                    lastSpeed = speed;
                                }
                            }
                            else
                            {
                                speed = num;
                                AppendCuttingSpeedChange(lastSpeed, speed, ref otherStringBuilder);
                                if (speed > 0.0)
                                {
                                    lastSpeed = speed;
                                }
                            }
                            empty2 = FormatTransition(fourthDrawObject.ShapeParam.Bevel, cAxisEndAngle);
                            empty3 = FormatStationaryTransition(fourthDrawObject, azimuth);
                            AppendIfNotBlank(ref otherStringBuilder, empty3);
                            if (isMiddleLoop = IsEnabledAndListed(fourthDrawObject, middleLoopObjects, enabled))
                            {
                                _ = otherStringBuilder.AppendLine(torchOnCode);
                            }
                            _ = otherStringBuilder.AppendLine(FormatMove(polylinePoints3[^1], ref unitPoint, ref penX, ref penY) + empty2);
                            if (isMiddleLoop)
                            {
                                isMiddleLoop = false;
                                _ = otherStringBuilder.AppendLine(torchOffCode);
                            }
                        }
                        if (otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                        {
                            _ = thirdStringBuilder.AppendLine("10");
                        }
                        else
                        {
                            UnitPoint firstUnitPoint2 = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LoPointOnShape : otherLeadPoint.LiloPointOnShape;
                            IBevel leadOutAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadOutObject);
                            azimuth = leadOutAxes.CAxisStartAngle;
                            cAxisEndAngle = leadOutAxes.CAxisEndAngle;
                            if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                            {
                                if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                {
                                    if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        if (!IsSamePoint(firstUnitPoint2, unitPoint))
                                        {
                                            empty2 = FormatTransition(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth);
                                            _ = otherStringBuilder.AppendLine(FormatMove(firstUnitPoint2, ref unitPoint, ref penX, ref penY) + empty2);
                                        }
                                        UnitPoint current4 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = FormatStationaryTransition(otherLeadPoint.LeadOutObject, azimuth);
                                        empty2 = FormatEdgeTransition(otherLeadPoint.LeadOutObject, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, empty3);
                                        _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadOutArcCenterPoint, ref current4) + "+" + empty2);
                                    }
                                }
                                else if (otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    empty3 = FormatStationaryTransition(otherLeadPoint.LeadOutObject, azimuth);
                                    empty2 = FormatEdgeTransition(otherLeadPoint.LeadOutObject, cAxisEndAngle);
                                    AppendIfNotBlank(ref otherStringBuilder, empty3);
                                    _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                }
                            }
                            else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(firstUnitPoint2, unitPoint))
                                    {
                                        empty2 = FormatTransition(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth);
                                        _ = otherStringBuilder.AppendLine(FormatMove(firstUnitPoint2, ref unitPoint, ref penX, ref penY) + empty2);
                                    }
                                    UnitPoint current5 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty3 = FormatStationaryTransition(otherLeadPoint.LeadOutObject, azimuth);
                                    empty2 = FormatEdgeTransition(otherLeadPoint.LeadOutObject, cAxisEndAngle);
                                    AppendIfNotBlank(ref otherStringBuilder, empty3);
                                    _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadOutArcCenterPoint, ref current5) + "+" + empty2);
                                }
                            }
                            else if (otherLeadPoint.LeadOutLength > 0.0)
                            {
                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadOutObject, azimuth);
                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadOutObject, cAxisEndAngle);
                                AppendIfNotBlank(ref otherStringBuilder, empty3);
                                _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + empty2);
                            }
                            _ = thirdStringBuilder.AppendLine("8");
                        }
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder2);
                    }
                }
                else
                {
                    speed = EssiHelper.RequireBevel(otherLeadPoint.DrawObjects[0]).FeedRate;
                    AppendCuttingSpeedChange(lastSpeed, speed, ref stringBuilder2);
                    if (speed > 0.0)
                    {
                        lastSpeed = speed;
                    }
                    unitPoint = new UnitPoint(penX, penY);
                    _ = stringBuilder.AppendLine("5");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = stringBuilder.AppendLine("78");
                    }
                    empty2 = FormatBevelAxes(new BevelVGroove(), azimuth, bevelCuttingType);
                    _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                    IBevel? bevel2 = otherLeadPoint.LeadInLength == 0.0 ? otherLeadPoint.DrawObjects[0].ShapeParam.Bevel : otherLeadPoint.LeadInObject?.ShapeParam.Bevel;
                    if (bevel2 != null && otherLeadPoint.IsBevelPiercing)
                    {
                        double cAxisStartAngle3 = bevel2.CAxisStartAngle;
                        double bevelAngle = (bevelCuttingType == BevelCuttingType.Top) ? bevel2.TopAngle : bevel2.BottomAngle;
                        string middleCAxisText = (cAxisStartAngle3 >= 0.0) ? ("+" + cAxisStartAngle3) : cAxisStartAngle3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                        string middleBevelAngleText = (bevelAngle >= 0.0) ? ("+" + bevelAngle) : bevelAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                        string middleBevelMoveLine = "+0+0#" + middleCAxisText + middleBevelAngleText.ToString();
                        _ = otherStringBuilder.AppendLine(middleBevelMoveLine);
                    }
                    _ = thirdStringBuilder.AppendLine("6");
                    AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder2);
                    _ = otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = stringBuilder.AppendLine("77");
                    }

                    UnitPoint target = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                    double stationaryBevelAzimuth;
                    double edgeBevelAzimuth;
                    IBevel leadInAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadInObject);
                    azimuth = leadInAxes.CAxisStartAngle;
                    double cAxisEndAngle2 = leadInAxes.CAxisEndAngle;
                    string empty4;
                    if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (HasLength(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint current6 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, azimuth, bevelCuttingType);
                                empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, cAxisEndAngle2, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, empty4);
                                _ = otherStringBuilder.AppendLine(FormatMove(target, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadInArcCenterPoint, ref current6) + "+" + empty2);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, azimuth, bevelCuttingType);
                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, cAxisEndAngle2, bevelCuttingType);
                            AppendIfNotBlank(ref otherStringBuilder, empty4);
                            _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                        }
                    }
                    else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        if (HasLength(otherLeadPoint.LeadInObject))
                        {
                            UnitPoint current7 = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, azimuth, bevelCuttingType);
                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, cAxisEndAngle2, bevelCuttingType);
                            AppendIfNotBlank(ref otherStringBuilder, empty4);
                            _ = otherStringBuilder.AppendLine(FormatMove(target, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadInArcCenterPoint, ref current7) + "+" + empty2);
                        }
                    }
                    else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                    {
                        empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, azimuth, bevelCuttingType);
                        empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, cAxisEndAngle2, bevelCuttingType);
                        AppendIfNotBlank(ref otherStringBuilder, empty4);
                        _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                    }
                    List<IDrawObject> drawObjects2 = otherLeadPoint.DrawObjects;
                    bool isMiddleEdge;
                    bool enabled2 = true;
                    List<IDrawObject>? middleLoopObjects2 = LoopHelper.GetMiddleLoopObjects(drawObjects2);
                    if (middleLoopObjects2.IsNullOrEmpty())
                    {
                        enabled2 = false;
                    }
                    IDrawObject? drawObject8 = null;
                    for (int index = 0; index < drawObjects2.Count; index++)
                    {
                        IDrawObject drawObject9 = drawObjects2[index];
                        stationaryBevelAzimuth = azimuth;
                        edgeBevelAzimuth = cAxisEndAngle2;
                        IBevel edgeAxes = EssiHelper.RequireBevel(drawObject9);
                        azimuth = edgeAxes.CAxisStartAngle;
                        cAxisEndAngle2 = edgeAxes.CAxisEndAngle;
                        string edgeKerfCode = string.Empty;
                        if (index > 0)
                        {
                            drawObject8 = drawObjects2[index - 1];
                            if (flag && drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                            {
                                if (drawObject9.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (index + 1 < drawObjects2.Count && drawObject8.ObjectType == CommonEnums.EShape.Line)
                                    {
                                        if (drawObject9.ObjectType != CommonEnums.EShape.Line)
                                        {
                                            edgeKerfCode = "78";
                                        }
                                        else
                                        {
                                            IDrawObject drawObject10 = drawObjects2[index + 1];
                                            if (drawObject10.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                            {
                                                LineParameter lineParameter7 = (LineParameter)drawObject8.ShapeParam;
                                                LineParameter lineParameter8 = (LineParameter)drawObject9.ShapeParam;
                                                LineParameter lineParameter9 = (LineParameter)drawObject10.ShapeParam;
                                                if (!lineParameter8.Angle.EqualsInPrecision4(lineParameter7.Angle) && !lineParameter8.Angle.EqualsInPrecision4(lineParameter9.Angle))
                                                {
                                                    edgeKerfCode = "78";
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    edgeKerfCode = "77";
                                }
                            }
                        }
                        switch (drawObject9)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    CurveTool curveTool3 = curve3;
                                    if (!IsSamePoint(curveTool3.CurveParam.StartPoint, unitPoint))
                                    {
                                        if (drawObject8 == null && index == 0)
                                        {
                                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, stationaryBevelAzimuth, bevelCuttingType);
                                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, edgeBevelAzimuth, bevelCuttingType);
                                            AppendIfNotBlank(ref otherStringBuilder, empty4);
                                            _ = otherStringBuilder.AppendLine(FormatMove(curveTool3.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                            if (!string.IsNullOrEmpty(edgeKerfCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(edgeKerfCode);
                                            }
                                        }
                                        else
                                        {
                                            empty4 = FormatStationaryBevel(drawObject8, stationaryBevelAzimuth, bevelCuttingType);
                                            empty2 = FormatEdgeBevel(drawObject8, edgeBevelAzimuth, bevelCuttingType);
                                            AppendIfNotBlank(ref otherStringBuilder, empty4);
                                            if (isMiddleEdge = IsEnabledAndListed(drawObject8, middleLoopObjects2, enabled2))
                                            {
                                                _ = otherStringBuilder.AppendLine(torchOnCode);
                                            }
                                            _ = otherStringBuilder.AppendLine(FormatMove(curveTool3.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                            if (isMiddleEdge)
                                            {
                                                _ = otherStringBuilder.AppendLine(torchOffCode);
                                            }
                                            if (!string.IsNullOrEmpty(edgeKerfCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(edgeKerfCode);
                                            }
                                        }
                                    }
                                    UnitPoint current8 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = FormatStationaryBevel(curveTool3, azimuth, bevelCuttingType);
                                    empty2 = FormatEdgeBevel(curveTool3, cAxisEndAngle2, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, empty4);
                                    if (isMiddleEdge = IsEnabledAndListed(curveTool3, middleLoopObjects2, enabled2))
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOnCode);
                                    }
                                    _ = otherStringBuilder.AppendLine(FormatMove(curveTool3.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(curveTool3.CurveParam.CenterPoint, ref current8) + ((curveTool3.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    if (isMiddleEdge)
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOffCode);
                                    }
                                    continue;
                                }
                            case CircleTool circle3 when circle3.ObjectType == CommonEnums.EShape.Circle:
                                {
                                    CircleTool circleTool3 = circle3;
                                    target = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                    empty4 = FormatStationaryBevel(circleTool3, azimuth, bevelCuttingType);
                                    empty2 = FormatBevelAxes(circleTool3.ShapeParam.Bevel, cAxisEndAngle2, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, empty4);
                                    _ = otherStringBuilder.AppendLine(FormatMove(target, ref unitPoint, ref penX, ref penY) + empty2);
                                    UnitPoint fourthUnitPoint = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = FormatStationaryBevel(circleTool3, azimuth, bevelCuttingType);
                                    empty2 = FormatEdgeBevel(circleTool3, cAxisEndAngle2, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, empty4);
                                    _ = otherStringBuilder.AppendLine(FormatArcCenter(center, ref center) + FormatArcCenter(circleTool3.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + empty2);
                                    unitPoint = fourthUnitPoint;
                                    continue;
                                }
                            case ArcTool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc:
                                {
                                    ArcTool arcTool3 = arc3;
                                    if (!IsSamePoint(arcTool3.ArcParam.StartPoint, unitPoint))
                                    {
                                        if (drawObject8 == null && index == 0)
                                        {
                                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, stationaryBevelAzimuth, bevelCuttingType);
                                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, edgeBevelAzimuth, bevelCuttingType);
                                            AppendIfNotBlank(ref otherStringBuilder, empty4);
                                            _ = otherStringBuilder.AppendLine(FormatMove(arcTool3.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                            if (!string.IsNullOrEmpty(edgeKerfCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(edgeKerfCode);
                                            }
                                        }
                                        else
                                        {
                                            empty4 = FormatStationaryBevel(drawObject8, stationaryBevelAzimuth, bevelCuttingType);
                                            empty2 = FormatEdgeBevel(drawObject8, edgeBevelAzimuth, bevelCuttingType);
                                            AppendIfNotBlank(ref otherStringBuilder, empty4);
                                            if (isMiddleEdge = IsEnabledAndListed(drawObject8, middleLoopObjects2, enabled2))
                                            {
                                                _ = otherStringBuilder.AppendLine(torchOnCode);
                                            }
                                            _ = otherStringBuilder.AppendLine(FormatMove(arcTool3.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                            if (isMiddleEdge)
                                            {
                                                _ = otherStringBuilder.AppendLine(torchOffCode);
                                            }
                                            if (!string.IsNullOrEmpty(edgeKerfCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(edgeKerfCode);
                                            }
                                        }
                                    }
                                    UnitPoint current9 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = FormatStationaryBevel(arcTool3, azimuth, bevelCuttingType);
                                    empty2 = FormatEdgeBevel(arcTool3, cAxisEndAngle2, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, empty4);
                                    if (isMiddleEdge = IsEnabledAndListed(arcTool3, middleLoopObjects2, enabled2))
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOnCode);
                                    }
                                    _ = otherStringBuilder.AppendLine(FormatMove(arcTool3.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(arcTool3.ArcParam.CenterPoint, ref current9) + ((arcTool3.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    if (isMiddleEdge)
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOffCode);
                                    }
                                    continue;
                                }
                            default:
                                break;
                        }
                        UnitPoint[] polylinePoints4 = drawObject9.GetPolylinePoints(isAllPoints: true);
                        for (int pointIndex = 0; pointIndex < polylinePoints4.Length - 1; pointIndex++)
                        {
                            if (IsSamePoint(polylinePoints4[pointIndex], unitPoint))
                            {
                                continue;
                            }
                            if (drawObject8 == null && index == 0)
                            {
                                empty4 = FormatStationaryBevel(drawObject9, stationaryBevelAzimuth, bevelCuttingType);
                                empty2 = FormatBevelAxes(drawObject9.ShapeParam.Bevel, edgeBevelAzimuth, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, empty4);
                                if (isMiddleEdge = IsEnabledAndListed(drawObject8, middleLoopObjects2, enabled2))
                                {
                                    _ = otherStringBuilder.AppendLine(torchOnCode);
                                }
                                _ = otherStringBuilder.AppendLine(FormatMove(polylinePoints4[pointIndex], ref unitPoint, ref penX, ref penY) + empty2);
                                if (isMiddleEdge)
                                {
                                    _ = otherStringBuilder.AppendLine(torchOffCode);
                                }
                            }
                            else
                            {
                                empty4 = FormatStationaryBevel(drawObject8, stationaryBevelAzimuth, bevelCuttingType);
                                empty2 = FormatBevelAxes(drawObject8?.ShapeParam.Bevel, edgeBevelAzimuth, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, empty4);
                                if (isMiddleEdge = IsEnabledAndListed(drawObject8, middleLoopObjects2, enabled2))
                                {
                                    _ = otherStringBuilder.AppendLine(torchOnCode);
                                }
                                _ = otherStringBuilder.AppendLine(FormatMove(polylinePoints4[pointIndex], ref unitPoint, ref penX, ref penY) + empty2);
                                if (isMiddleEdge)
                                {
                                    _ = otherStringBuilder.AppendLine(torchOffCode);
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(edgeKerfCode) && configuration.BevelSetting.HeightControl)
                        {
                            _ = otherStringBuilder.AppendLine(edgeKerfCode);
                        }
                        if (index == drawObjects2.Count - 1 && !IsSamePoint(polylinePoints4[^1], unitPoint))
                        {
                            empty2 = FormatBevelAxes(drawObject9.ShapeParam.Bevel, cAxisEndAngle2, bevelCuttingType);
                            empty4 = FormatStationaryBevel(drawObject9, azimuth, bevelCuttingType);
                            AppendIfNotBlank(ref otherStringBuilder, empty4);
                            if (isMiddleEdge = IsEnabledAndListed(drawObject9, middleLoopObjects2, enabled2))
                            {
                                _ = otherStringBuilder.AppendLine(torchOnCode);
                            }
                            _ = otherStringBuilder.AppendLine(FormatMove(polylinePoints4[^1], ref unitPoint, ref penX, ref penY) + empty2);
                            if (isMiddleEdge)
                            {
                                _ = otherStringBuilder.AppendLine(torchOffCode);
                            }
                        }
                    }
                    if (otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                    {
                        _ = thirdStringBuilder.AppendLine("10");
                    }
                    else
                    {
                        UnitPoint firstUnitPoint3 = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LoPointOnShape : otherLeadPoint.LiloPointOnShape;
                        IBevel leadOutAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadOutObject);
                        azimuth = leadOutAxes.CAxisStartAngle;
                        cAxisEndAngle2 = leadOutAxes.CAxisEndAngle;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(firstUnitPoint3, unitPoint))
                                    {
                                        empty2 = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(FormatMove(firstUnitPoint3, ref unitPoint, ref penX, ref penY) + empty2);
                                    }
                                    UnitPoint current10 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = FormatStationaryBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                    empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, cAxisEndAngle2, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, empty4);
                                    _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadOutArcCenterPoint, ref current10) + "+" + empty2);
                                }
                            }
                            else if (otherLeadPoint.LeadOutLength > 0.0)
                            {
                                empty4 = FormatStationaryBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, cAxisEndAngle2, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, empty4);
                                _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + empty2);
                            }
                        }
                        else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                            {
                                if (!IsSamePoint(firstUnitPoint3, unitPoint))
                                {
                                    empty2 = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth, bevelCuttingType);
                                    _ = otherStringBuilder.AppendLine(FormatMove(firstUnitPoint3, ref unitPoint, ref penX, ref penY) + empty2);
                                }
                                UnitPoint current11 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty4 = FormatStationaryBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, cAxisEndAngle2, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, empty4);
                                _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(otherLeadPoint.LeadOutArcCenterPoint, ref current11) + "+" + empty2);
                            }
                        }
                        else if (otherLeadPoint.LeadOutLength > 0.0)
                        {
                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, cAxisEndAngle2, bevelCuttingType);
                            AppendIfNotBlank(ref otherStringBuilder, empty4);
                            _ = otherStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + empty2);
                        }
                        _ = thirdStringBuilder.AppendLine("8");
                    }
                    AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder2);
                }
                leadPoint = otherLeadPoint;
            }
            WriteProgramFile(fileName, stringBuilder2);
        }

        private void WriteStraightProgram(string fileName)
        {
            if (Workspace.ToolPath.Count <= 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder stringBuilder = new();
            StringBuilder firstStringBuilder = new();
            StringBuilder secondStringBuilder = new();
            StringBuilder thirdStringBuilder = new();
            string value = string.Empty;
            string materialTypeName = string.Empty;
            string thicknessText = string.Empty;
            if (configuration.MaterialId > 0)
            {
                value = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                materialTypeName = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                thicknessText = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string empty = configuration.CuttingOffset.ToString(System.Globalization.CultureInfo.CurrentCulture);
            _ = stringBuilder.AppendLine("3");
            _ = stringBuilder.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = stringBuilder.AppendFormat(System.Globalization.CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(value);
            _ = stringBuilder.AppendLine(materialTypeName);
            _ = stringBuilder.AppendLine(thicknessText);
            _ = stringBuilder.AppendLine(empty);
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = stringBuilder.AppendLine("4");
            UnitPoint center = new()
            {
                X = 0.0,
                Y = 0.0
            };
            UnitPoint unitPoint = new()
            {
                X = 0.0,
                Y = 0.0
            };
            double penX = 0.0;
            double penY = 0.0;
            IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(Workspace.ToolPath);
            string empty2 = string.Empty;
            for (int i = 0; i < leadPointsForExport.Count; i++)
            {
                LeadPoint leadPoint = leadPointsForExport[i];
                if (leadPoint.DrawObjects == null || leadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                if (leadPoint.CamShape != null)
                {
                    _ = stringBuilder.AppendLine("3");
                    _ = stringBuilder.AppendLine(leadPoint.RequireCamShape().Id);
                    _ = stringBuilder.AppendLine("4");
                }
                if (leadPoint is RemnantLeadPoint)
                {
                    LeadPoint otherLeadPoint = leadPoint;
                    RemnantTool remnantTool = (RemnantTool)otherLeadPoint.DrawObjects.First();
                    unitPoint = new UnitPoint(penX, penY);
                    _ = firstStringBuilder.AppendLine("5");
                    _ = secondStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                    _ = thirdStringBuilder.AppendLine("6");
                    AppendCutBlock(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
                    _ = firstStringBuilder.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!IsSameRoundedPoint(polylinePoints[j], unitPoint))
                        {
                            _ = secondStringBuilder.AppendLine(FormatMove(polylinePoints[j], ref unitPoint, ref penX, ref penY));
                        }
                    }
                    if (!IsSamePoint(otherLeadPoint.LeadOutPoint, unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY));
                    }
                    _ = thirdStringBuilder.AppendLine("8");
                    AppendCutBlock(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
                    continue;
                }
                _ = leadPoint.OriginalDrawObject;
                unitPoint = new UnitPoint(penX, penY);
                _ = firstStringBuilder.AppendLine("5");
                _ = secondStringBuilder.AppendLine(FormatMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                _ = thirdStringBuilder.AppendLine("6");
                AppendCutBlock(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
                _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking
                    ? firstStringBuilder.AppendLine("9")
                    : firstStringBuilder.AppendLine("7");
                UnitPoint firstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        if (HasLength(leadPoint.LeadInObject))
                        {
                            UnitPoint secondUnitPoint = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            _ = secondStringBuilder.AppendLine(FormatMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(leadPoint.LeadInArcCenterPoint, ref secondUnitPoint) + "+" + empty2);
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(FormatMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                    }
                }
                else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                {
                    if (HasLength(leadPoint.LeadInObject))
                    {
                        UnitPoint otherSecondUnitPoint = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = secondStringBuilder.AppendLine(FormatMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(leadPoint.LeadInArcCenterPoint, ref otherSecondUnitPoint) + "+" + empty2);
                    }
                }
                else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                {
                    _ = secondStringBuilder.AppendLine(FormatMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + empty2);
                }
                List<IDrawObject> drawObjects = leadPoint.DrawObjects;
                ShapeHelper.ArrangeShapesInStartEndFormat(ref drawObjects);
                for (int k = 0; k < drawObjects.Count; k++)
                {
                    IDrawObject drawObject = drawObjects[k];
                    if (k > 0)
                    {
                        _ = drawObjects[k - 1];
                    }
                    switch (drawObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                if (!IsSamePoint(curveTool.CurveParam.StartPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(FormatMove(curveTool.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                }
                                UnitPoint thirdSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(FormatMove(curveTool.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(curveTool.CurveParam.CenterPoint, ref thirdSecondUnitPoint) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint otherFirstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                if (!IsSamePoint(otherFirstUnitPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(FormatMove(otherFirstUnitPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                }
                                UnitPoint otherUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(FormatArcCenter(center, ref center) + FormatArcCenter(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + empty2);
                                unitPoint = otherUnitPoint;
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!IsSamePoint(arcTool.ArcParam.StartPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(FormatMove(arcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                }
                                UnitPoint fourthSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(FormatMove(arcTool.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(arcTool.ArcParam.CenterPoint, ref fourthSecondUnitPoint) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < polylinePoints2.Length - 1; l++)
                    {
                        if (!IsSamePoint(polylinePoints2[l], unitPoint))
                        {
                            _ = secondStringBuilder.AppendLine(FormatMove(polylinePoints2[l], ref unitPoint, ref penX, ref penY) + empty2);
                        }
                    }
                    if (k == drawObjects.Count - 1 && !IsSamePoint(polylinePoints2[^1], unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(FormatMove(polylinePoints2[^1], ref unitPoint, ref penX, ref penY) + empty2);
                    }
                }
                if (leadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                {
                    _ = thirdStringBuilder.AppendLine("10");
                }
                else
                {
                    if (leadPoint is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                    {
                        UnitPoint thirdFirstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                        if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(thirdFirstUnitPoint, unitPoint))
                                    {
                                        _ = secondStringBuilder.AppendLine(FormatMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                    }
                                    UnitPoint current = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    _ = secondStringBuilder.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(leadPoint.LeadOutArcCenterPoint, ref current) + "+" + empty2);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                _ = secondStringBuilder.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + empty2);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!IsSamePoint(thirdFirstUnitPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(FormatMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY) + empty2);
                                }
                                UnitPoint otherCurrent = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + FormatArcCenter(leadPoint.LeadOutArcCenterPoint, ref otherCurrent) + "+" + empty2);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            _ = secondStringBuilder.AppendLine(FormatMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + empty2);
                        }
                    }
                    _ = thirdStringBuilder.AppendLine("8");
                }
                AppendCutBlock(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
            }
            WriteProgramFile(fileName, stringBuilder);
        }

        private static void AppendCutBlock(StringBuilder firstStringBuilder, StringBuilder secondStringBuilder, StringBuilder thirdStringBuilder, StringBuilder fourthStringBuilder)
        {
            if (secondStringBuilder.IsNullOrEmpty())
            {
                _ = firstStringBuilder.Clear();
                _ = thirdStringBuilder.Clear();
                return;
            }
            if (!firstStringBuilder.IsNullOrEmpty())
            {
                _ = fourthStringBuilder.AppendLine(firstStringBuilder.ToString().Trim());
                _ = firstStringBuilder.Clear();
            }
            _ = fourthStringBuilder.AppendLine(secondStringBuilder.ToString().Trim());
            if (!thirdStringBuilder.IsNullOrEmpty())
            {
                _ = fourthStringBuilder.AppendLine(thirdStringBuilder.ToString().Trim());
                _ = thirdStringBuilder.Clear();
            }
            _ = secondStringBuilder.Clear();
        }

        private static void WriteProgramFile(string fileName, StringBuilder stringBuilder)
        {
            if (string.IsNullOrEmpty(fileName) || stringBuilder.IsNullOrEmpty())
            {
                return;
            }
            File.WriteAllText(fileName, stringBuilder.ToString());
        }

        private static void AppendCuttingSpeedChange(double previousSpeed, double speed, ref StringBuilder stringBuilder)
        {
            if (speed != previousSpeed && !(speed < 1.0))
            {
                _ = stringBuilder.AppendLine("39");
                _ = stringBuilder.AppendLine(speed.ToString(System.Globalization.CultureInfo.CurrentCulture));
            }
        }

        private static string FormatEdgeBevel(IDrawObject? edge, double azimuth, BevelCuttingType cut)
        {
            return FormatBevelAxes(edge?.ShapeParam.Bevel, azimuth, cut);
        }

        private static string FormatBevelAxes(IBevel? bevel, double azimuth, BevelCuttingType cut)
        {
            return EssiHelper.FormatBevel(bevel, azimuth, cut, fallback);
        }

        private static string FormatStationaryBevel(IDrawObject? edge, double azimuth, BevelCuttingType cut)
        {
            return EssiHelper.FormatStationaryBevel(edge?.ShapeParam.Bevel, azimuth, cut, fallback);
        }

        private static string FormatStationaryTransition(IDrawObject? edge, double azimuth)
        {
            return EssiHelper.FormatStationaryTransition(edge?.ShapeParam.Bevel, azimuth, fallback, includeZeroTilt: false);
        }

        private static string FormatEdgeTransition(IDrawObject? edge, double azimuth)
        {
            return FormatTransition(edge?.ShapeParam.Bevel, azimuth);
        }

        private static string FormatTransition(IBevel? bevel, double azimuth)
        {
            return EssiHelper.FormatTransition(bevel, azimuth, fallback);
        }

        private static bool IsEnabledAndListed(IDrawObject? drawObject, List<IDrawObject>? drawObjects, bool enabled)
        {
            return enabled && drawObject != null && drawObjects != null && drawObjects.Contains(drawObject);
        }

        private static bool HasLength(IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return false;
            }
            double num = ShapeHelper.GetShapeLength(drawObject);
            return num != -1.0 && !num.EqualsInPrecision4(0.0);
        }

        private bool HasBevelShapes()
        {
            return (CurrentCanvas as CamCanvas)?.GetCurrentCamShapes()?.Exists(shape => shape != null && BevelShapeHelper.HasAnyBevelCloseShape(shape)) == true;
        }

    }
}
