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
            SheetHelper.ExecuteOnSheetsInSquence(Workspace, (camCanvas, sheetInfo, num, flag) =>
            {
                camCanvas.CurrentSheetReplicateCount = sheetInfo.ReplicationCount;
                camCanvas.ToolPath = sheetInfo.ToolPath;
                camCanvas.LoadRemnantFromSheetInfo(sheetInfo);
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
            }, (otherCamCanvas, otherSheetInfo, num) =>
            {
                otherCamCanvas.ClearAll();
                otherCamCanvas.DataModel.ActiveLayer.AddObject([.. otherSheetInfo.ActiveLayer?.Objects ?? throw new InvalidOperationException("The sheet has no ActiveLayer.")]);
                otherCamCanvas.DataModel.InformerLayer.AddObject([.. otherSheetInfo.InformerLayer?.Objects ?? throw new InvalidOperationException("The sheet has no InformerLayer.")]);
                otherCamCanvas.CurrentSheetReplicateCount = otherSheetInfo.ReplicationCount;
                otherCamCanvas.ToolPath = otherSheetInfo.ToolPath;
                otherCamCanvas.LoadRemnantFromSheetInfo(otherSheetInfo);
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
                    UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < otherPolylinePoints.Length - 1; l++)
                    {
                        if (!IsSameRoundedPoint(otherPolylinePoints[l], unitPoint))
                        {
                            _ = stringBuilder.AppendLine(FormatRoundedMove(otherPolylinePoints[l], ref unitPoint, ref penX, ref penY));
                        }
                    }
                    if (k == drawingObjects.Count - 1 && !IsSameRoundedPoint(otherPolylinePoints[^1], unitPoint))
                    {
                        _ = stringBuilder.AppendLine(FormatRoundedMove(otherPolylinePoints[^1], ref unitPoint, ref penX, ref penY));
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
            StringBuilder secondStringBuilder = new();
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
            _ = secondStringBuilder.AppendLine("3");
            _ = secondStringBuilder.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = secondStringBuilder.AppendFormat(System.Globalization.CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
            _ = secondStringBuilder.AppendLine();
            _ = secondStringBuilder.AppendLine(value);
            _ = secondStringBuilder.AppendLine(materialTypeName);
            _ = secondStringBuilder.AppendLine(thicknessText);
            _ = secondStringBuilder.AppendLine(empty);
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = secondStringBuilder.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = secondStringBuilder.AppendLine("4");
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
                AppendCuttingSpeedChange(lastSpeed, speed, ref secondStringBuilder);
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
                    _ = secondStringBuilder.AppendLine("3");
                    _ = secondStringBuilder.AppendLine(otherLeadPoint.RequireCamShape().Id);
                    _ = secondStringBuilder.AppendLine("4");
                }
                BevelCuttingType bevelCuttingType = otherLeadPoint.Type;
                string otherEmpty;
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    if (otherLeadPoint is RemnantLeadPoint)
                    {
                        LeadPoint thirdLeadPoint = otherLeadPoint;
                        RemnantTool remnantTool = (RemnantTool)thirdLeadPoint.DrawObjects.First();
                        unitPoint = new UnitPoint(penX, penY);
                        _ = stringBuilder.AppendLine("5");
                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                        _ = thirdStringBuilder.AppendLine("6");
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, secondStringBuilder);
                        _ = stringBuilder.AppendLine("7");
                        UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                        for (int j = 0; j < polylinePoints.Length; j++)
                        {
                            if (!IsSameRoundedPoint(polylinePoints[j], unitPoint))
                            {
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(polylinePoints[j], ref unitPoint, ref penX, ref penY));
                            }
                        }
                        if (!IsSamePoint(thirdLeadPoint.LeadOutPoint, unitPoint))
                        {
                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY));
                        }
                        _ = thirdStringBuilder.AppendLine("8");
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, secondStringBuilder);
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
                        AppendCuttingSpeedChange(lastSpeed, speed, ref secondStringBuilder);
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
                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                        _ = thirdStringBuilder.AppendLine("6");
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, secondStringBuilder);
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
                        double otherAzimuth = 0.0;
                        IDrawObject? leadInObject = otherLeadPoint.LeadInObject;
                        IDrawObject? edge = null;
                        BevelCuttingType cut = BevelCuttingType.Side;
                        double secondAzimuth = 0.0;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (ExportEssiCommand.HasLength(otherLeadPoint.LeadInObject))
                                {
                                    UnitPoint secondUnitPoint = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    otherEmpty = FormatEdgeBevel(leadInObject, otherAzimuth, side);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadInArcCenterPoint, ref secondUnitPoint) + "+" + otherEmpty);
                                }
                            }
                            else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                            {
                                otherEmpty = FormatEdgeBevel(leadInObject, otherAzimuth, side);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                            }
                        }
                        else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (ExportEssiCommand.HasLength(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint otherSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                otherEmpty = FormatEdgeBevel(leadInObject, otherAzimuth, side);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadInArcCenterPoint, ref otherSecondUnitPoint) + "+" + otherEmpty);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            otherEmpty = FormatEdgeBevel(leadInObject, otherAzimuth, side);
                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                        }
                        List<IDrawObject> otherDrawObjects = otherLeadPoint.DrawObjects;
                        ShapeHelper.ArrangeShapesInStartEndFormat(ref otherDrawObjects);
                        double thirdAzimuth = 0.0;
                        if (otherLeadPoint.LeadInObject?.ShapeParam.Bevel is { } leadInBevel)
                        {
                            azimuth = leadInBevel.CAxisStartAngle;
                            thirdAzimuth = leadInBevel.CAxisEndAngle;
                        }
                        bool needsBevelReset = false;
                        for (int k = 0; k < otherDrawObjects.Count; k++)
                        {
                            IDrawObject otherDrawObject = otherDrawObjects[k];
                            string kerfCode = string.Empty;
                            bevelCuttingType = BevelCuttingType.Side;
                            if (k > 0)
                            {
                                edge = otherDrawObjects[k - 1];
                                cut = BevelCuttingType.Side;
                                secondAzimuth = 0.0;
                                if (flag && edge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                    {
                                        if (k + 1 < otherDrawObjects.Count && edge.ObjectType == CommonEnums.EShape.Line)
                                        {
                                            if (otherDrawObject.ObjectType != CommonEnums.EShape.Line)
                                            {
                                                kerfCode = "78";
                                            }
                                            else
                                            {
                                                IDrawObject thirdDrawObject = otherDrawObjects[k + 1];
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
                                        AppendCuttingSpeedChange(lastSpeed, speed, ref secondStringBuilder);
                                        if (speed > 0.0)
                                        {
                                            lastSpeed = speed;
                                        }
                                    }
                                    else
                                    {
                                        speed = num;
                                        AppendCuttingSpeedChange(lastSpeed, speed, ref secondStringBuilder);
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
                                            otherEmpty = FormatEdgeBevel(edge, secondAzimuth, cut);
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(curveTool.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                        otherEmpty = FormatEdgeBevel(curveTool, thirdAzimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(curveTool.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(curveTool.CurveParam.CenterPoint, ref thirdSecondUnitPoint) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + otherEmpty);
                                        continue;
                                    }
                                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                                    {
                                        CircleTool circleTool = circle;
                                        UnitPoint otherFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                        if (!IsSamePoint(otherFirstUnitPoint, unitPoint))
                                        {
                                            otherEmpty = FormatBevelAxes(circleTool.ShapeParam.Bevel, azimuth, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                        }
                                        UnitPoint otherUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        otherEmpty = FormatEdgeBevel(circleTool, azimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatOffset(center, ref center) + ExportEssiCommand.FormatOffset(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + otherEmpty);
                                        unitPoint = otherUnitPoint;
                                        continue;
                                    }
                                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                                    {
                                        ArcTool arcTool = arc;
                                        if (!IsSamePoint(arcTool.ArcParam.StartPoint, unitPoint))
                                        {
                                            otherEmpty = FormatEdgeBevel(edge, secondAzimuth, cut);
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(arcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                        otherEmpty = FormatEdgeBevel(arcTool, thirdAzimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(arcTool.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(arcTool.ArcParam.CenterPoint, ref fourthSecondUnitPoint) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + otherEmpty);
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] otherPolylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < otherPolylinePoints.Length - 1; l++)
                            {
                                if (IsSamePoint(otherPolylinePoints[l], unitPoint))
                                {
                                    continue;
                                }
                                otherEmpty = l == 0 && edge != null
                                    ? FormatBevelAxes(edge.ShapeParam.Bevel, secondAzimuth, cut)
                                    : (l <= 0) ? fallback : FormatBevelAxes(otherDrawObject.ShapeParam.Bevel, azimuth, bevelCuttingType);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherPolylinePoints[l], ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                            if (k == otherDrawObjects.Count - 1 && !IsSamePoint(otherPolylinePoints[^1], unitPoint))
                            {
                                IBevel? moveBevel = otherDrawObject.ShapeParam.Bevel;
                                if (otherDrawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel && moveBevel != null)
                                {
                                    bevelCuttingType = moveBevel.TopHeight > 0.0 ? BevelCuttingType.Top : BevelCuttingType.Bottom;
                                    azimuth = moveBevel.CAxisEndAngle;
                                }
                                otherEmpty = FormatBevelAxes(moveBevel, azimuth, bevelCuttingType);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherPolylinePoints[^1], ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                                otherEmpty = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth, bevelCuttingType);
                                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                            }
                                            UnitPoint current = new()
                                            {
                                                X = unitPoint.XWhole,
                                                Y = unitPoint.YWhole
                                            };
                                            otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadOutArcCenterPoint, ref current) + "+" + otherEmpty);
                                        }
                                    }
                                    else if (otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                    }
                                }
                                else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                {
                                    if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        if (!IsSamePoint(thirdFirstUnitPoint, unitPoint))
                                        {
                                            otherEmpty = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                        }
                                        UnitPoint otherCurrent = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadOutArcCenterPoint, ref otherCurrent) + "+" + otherEmpty);
                                    }
                                }
                                else if (otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                }
                            }
                            _ = thirdStringBuilder.AppendLine("8");
                        }
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, secondStringBuilder);
                    }
                    else
                    {
                        IDrawObject leadIn = otherLeadPoint.RequireLeadInObject();
                        if (leadIn.ShapeParam.Bevel is { IsTemp: false } fixedBevel)
                        {
                            speed = fixedBevel.FeedRate;
                            AppendCuttingSpeedChange(lastSpeed, speed, ref secondStringBuilder);
                            if (speed > 0.0)
                            {
                                lastSpeed = speed;
                            }
                        }
                        else
                        {
                            speed = num;
                            AppendCuttingSpeedChange(lastSpeed, speed, ref secondStringBuilder);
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
                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                        IBevel? bevel = otherLeadPoint.LeadInLength == 0.0 ? otherLeadPoint.DrawObjects[0].ShapeParam.Bevel : otherLeadPoint.LeadInObject?.ShapeParam.Bevel;
                        if (bevel != null && otherLeadPoint.IsBevelPiercing)
                        {
                            double otherCAxisStartAngle = bevel.CAxisStartAngle;
                            double bottomAngle = bevel.BottomAngle;
                            string cAxisText = (otherCAxisStartAngle >= 0.0) ? ("+" + otherCAxisStartAngle) : otherCAxisStartAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string bevelAngleText = (bottomAngle >= 0.0) ? ("+" + bottomAngle) : bottomAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string bevelMoveLine = "+0+0#" + cAxisText + bevelAngleText.ToString();
                            _ = otherStringBuilder.AppendLine(bevelMoveLine);
                        }
                        _ = thirdStringBuilder.AppendLine("6");
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, secondStringBuilder);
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
                        string secondEmpty;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (ExportEssiCommand.HasLength(otherLeadPoint.LeadInObject))
                                {
                                    UnitPoint thirdCurrent = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadInObject, azimuth);
                                    otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadInObject, cAxisEndAngle);
                                    AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(fourthFirstUnitPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadInArcCenterPoint, ref thirdCurrent) + "+" + otherEmpty);
                                }
                            }
                            else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                            {
                                secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadInObject, azimuth);
                                otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadInObject, cAxisEndAngle);
                                AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                            }
                        }
                        else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (ExportEssiCommand.HasLength(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint fourthCurrent = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadInObject, azimuth);
                                otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadInObject, cAxisEndAngle);
                                AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(fourthFirstUnitPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadInArcCenterPoint, ref fourthCurrent) + "+" + otherEmpty);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadInObject, azimuth);
                            otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadInObject, cAxisEndAngle);
                            AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                                IDrawObject secondDrawObject = drawObjects[m + 1];
                                                if (secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                                {
                                                    LineParameter fourthLineParameter = (LineParameter)otherEdge.ShapeParam;
                                                    LineParameter secondLineParameter = (LineParameter)fourthDrawObject.ShapeParam;
                                                    LineParameter fifthLineParameter = (LineParameter)secondDrawObject.ShapeParam;
                                                    if (!secondLineParameter.Angle.EqualsInPrecision4(fourthLineParameter.Angle) && !secondLineParameter.Angle.EqualsInPrecision4(fifthLineParameter.Angle))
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
                                case CurveTool otherCurve when otherCurve.ObjectType == CommonEnums.EShape.Curve:
                                    {
                                        CurveTool thirdEdge = otherCurve;
                                        if (!IsSamePoint(thirdEdge.CurveParam.StartPoint, unitPoint))
                                        {
                                            if (otherEdge == null && m == 0)
                                            {
                                                secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadInObject, stationaryAzimuth);
                                                otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadInObject, edgeAzimuth);
                                                AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdEdge.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                                secondEmpty = FormatStationaryTransition(otherEdge, stationaryAzimuth);
                                                otherEmpty = FormatEdgeTransition(otherEdge, edgeAzimuth);
                                                AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                                if (isMiddleLoop = IsEnabledAndListed(otherEdge, middleLoopObjects, enabled))
                                                {
                                                    _ = otherStringBuilder.AppendLine(torchOnCode);
                                                }
                                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdEdge.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                        UnitPoint secondCurrent = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        secondEmpty = FormatStationaryTransition(thirdEdge, azimuth);
                                        otherEmpty = FormatEdgeTransition(thirdEdge, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                        if (isMiddleLoop = IsEnabledAndListed(thirdEdge, middleLoopObjects, enabled))
                                        {
                                            _ = otherStringBuilder.AppendLine(torchOnCode);
                                        }
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdEdge.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(thirdEdge.CurveParam.CenterPoint, ref secondCurrent) + ((thirdEdge.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + otherEmpty);
                                        if (isMiddleLoop)
                                        {
                                            isMiddleLoop = false;
                                            _ = otherStringBuilder.AppendLine(torchOffCode);
                                        }
                                        continue;
                                    }
                                case CircleTool otherCircle when otherCircle.ObjectType == CommonEnums.EShape.Circle:
                                    {
                                        CircleTool fourthEdge = otherCircle;
                                        fourthFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                        secondEmpty = FormatStationaryTransition(fourthEdge, azimuth);
                                        otherEmpty = FormatTransition(fourthEdge.ShapeParam.Bevel, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(fourthFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                        UnitPoint thirdUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        secondEmpty = FormatStationaryTransition(fourthEdge, azimuth);
                                        otherEmpty = FormatEdgeTransition(fourthEdge, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatOffset(center, ref center) + ExportEssiCommand.FormatOffset(fourthEdge.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + otherEmpty);
                                        unitPoint = thirdUnitPoint;
                                        continue;
                                    }
                                case ArcTool otherArc when otherArc.ObjectType == CommonEnums.EShape.Arc:
                                    {
                                        ArcTool otherArcTool = otherArc;
                                        if (!IsSamePoint(otherArcTool.ArcParam.StartPoint, unitPoint))
                                        {
                                            if (otherEdge == null && m == 0)
                                            {
                                                secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadInObject, stationaryAzimuth);
                                                otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadInObject, edgeAzimuth);
                                                AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherArcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                                secondEmpty = FormatStationaryTransition(otherEdge, stationaryAzimuth);
                                                otherEmpty = FormatEdgeTransition(otherEdge, edgeAzimuth);
                                                AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                                if (isMiddleLoop = IsEnabledAndListed(otherEdge, middleLoopObjects, enabled))
                                                {
                                                    _ = otherStringBuilder.AppendLine(torchOnCode);
                                                }
                                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherArcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                                if (isMiddleLoop)
                                                {
                                                    _ = secondStringBuilder.AppendLine(torchOffCode);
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
                                        UnitPoint fifthCurrent = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        secondEmpty = FormatStationaryTransition(otherArcTool, azimuth);
                                        otherEmpty = FormatEdgeTransition(otherArcTool, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                        if (isMiddleLoop = IsEnabledAndListed(otherArcTool, middleLoopObjects, enabled))
                                        {
                                            _ = otherStringBuilder.AppendLine(torchOnCode);
                                        }
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherArcTool.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherArcTool.ArcParam.CenterPoint, ref fifthCurrent) + ((otherArcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + otherEmpty);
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
                            UnitPoint[] secondPolylinePoints = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            for (int n = 0; n < secondPolylinePoints.Length - 1; n++)
                            {
                                if (IsSamePoint(secondPolylinePoints[n], unitPoint))
                                {
                                    continue;
                                }
                                if (n == 0)
                                {
                                    if (otherEdge == null)
                                    {
                                        secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadInObject, stationaryAzimuth);
                                        otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadInObject, edgeAzimuth);
                                        AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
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
                                        secondEmpty = FormatStationaryTransition(otherEdge, stationaryAzimuth);
                                        otherEmpty = FormatEdgeTransition(otherEdge, edgeAzimuth);
                                        AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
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
                                    secondEmpty = FormatStationaryTransition(fourthDrawObject, stationaryAzimuth);
                                    otherEmpty = FormatTransition(fourthDrawObject.ShapeParam.Bevel, edgeAzimuth);
                                    AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                    if (isMiddleLoop = IsEnabledAndListed(fourthDrawObject, middleLoopObjects, enabled))
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOnCode);
                                    }
                                }
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(secondPolylinePoints[n], ref unitPoint, ref penX, ref penY) + otherEmpty);
                                if (isMiddleLoop)
                                {
                                    isMiddleLoop = false;
                                    _ = secondStringBuilder.AppendLine(torchOffCode);
                                }
                            }
                            if (!string.IsNullOrEmpty(middleKerfCode) && configuration.BevelSetting.HeightControl)
                            {
                                _ = otherStringBuilder.AppendLine(middleKerfCode);
                            }
                            if (m != drawObjects.Count - 1 || IsSamePoint(secondPolylinePoints[^1], unitPoint))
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
                            otherEmpty = FormatTransition(fourthDrawObject.ShapeParam.Bevel, cAxisEndAngle);
                            secondEmpty = FormatStationaryTransition(fourthDrawObject, azimuth);
                            AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                            if (isMiddleLoop = IsEnabledAndListed(fourthDrawObject, middleLoopObjects, enabled))
                            {
                                _ = otherStringBuilder.AppendLine(torchOnCode);
                            }
                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(secondPolylinePoints[^1], ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                            UnitPoint secondFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LoPointOnShape : otherLeadPoint.LiloPointOnShape;
                            IBevel leadOutAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadOutObject);
                            azimuth = leadOutAxes.CAxisStartAngle;
                            cAxisEndAngle = leadOutAxes.CAxisEndAngle;
                            if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                            {
                                if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                {
                                    if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        if (!IsSamePoint(secondFirstUnitPoint, unitPoint))
                                        {
                                            otherEmpty = FormatTransition(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth);
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(secondFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                        }
                                        UnitPoint sixthCurrent = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadOutObject, azimuth);
                                        otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadOutObject, cAxisEndAngle);
                                        AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadOutArcCenterPoint, ref sixthCurrent) + "+" + otherEmpty);
                                    }
                                }
                                else if (otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadOutObject, azimuth);
                                    otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadOutObject, cAxisEndAngle);
                                    AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                }
                            }
                            else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(secondFirstUnitPoint, unitPoint))
                                    {
                                        otherEmpty = FormatTransition(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(secondFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                    }
                                    UnitPoint seventhCurrent = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadOutObject, azimuth);
                                    otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadOutObject, cAxisEndAngle);
                                    AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadOutArcCenterPoint, ref seventhCurrent) + "+" + otherEmpty);
                                }
                            }
                            else if (otherLeadPoint.LeadOutLength > 0.0)
                            {
                                secondEmpty = FormatStationaryTransition(otherLeadPoint.LeadOutObject, azimuth);
                                otherEmpty = FormatEdgeTransition(otherLeadPoint.LeadOutObject, cAxisEndAngle);
                                AppendIfNotBlank(ref otherStringBuilder, secondEmpty);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                            }
                            _ = thirdStringBuilder.AppendLine("8");
                        }
                        AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, secondStringBuilder);
                    }
                }
                else
                {
                    speed = EssiHelper.RequireBevel(otherLeadPoint.DrawObjects[0]).FeedRate;
                    AppendCuttingSpeedChange(lastSpeed, speed, ref secondStringBuilder);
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
                    otherEmpty = FormatBevelAxes(new BevelVGroove(), azimuth, bevelCuttingType);
                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                    IBevel? otherBevel = otherLeadPoint.LeadInLength == 0.0 ? otherLeadPoint.DrawObjects[0].ShapeParam.Bevel : otherLeadPoint.LeadInObject?.ShapeParam.Bevel;
                    if (otherBevel != null && otherLeadPoint.IsBevelPiercing)
                    {
                        double secondCAxisStartAngle = otherBevel.CAxisStartAngle;
                        double bevelAngle = (bevelCuttingType == BevelCuttingType.Top) ? otherBevel.TopAngle : otherBevel.BottomAngle;
                        string middleCAxisText = (secondCAxisStartAngle >= 0.0) ? ("+" + secondCAxisStartAngle) : secondCAxisStartAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                        string middleBevelAngleText = (bevelAngle >= 0.0) ? ("+" + bevelAngle) : bevelAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                        string middleBevelMoveLine = "+0+0#" + middleCAxisText + middleBevelAngleText.ToString();
                        _ = otherStringBuilder.AppendLine(middleBevelMoveLine);
                    }
                    _ = thirdStringBuilder.AppendLine("6");
                    AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, secondStringBuilder);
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
                    double otherCAxisEndAngle = leadInAxes.CAxisEndAngle;
                    string thirdEmpty;
                    if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (ExportEssiCommand.HasLength(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint eighthCurrent = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadInObject, azimuth, bevelCuttingType);
                                otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadInObject, otherCAxisEndAngle, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(target, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadInArcCenterPoint, ref eighthCurrent) + "+" + otherEmpty);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadInObject, azimuth, bevelCuttingType);
                            otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadInObject, otherCAxisEndAngle, bevelCuttingType);
                            AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                        }
                    }
                    else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        if (ExportEssiCommand.HasLength(otherLeadPoint.LeadInObject))
                        {
                            UnitPoint ninthCurrent = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadInObject, azimuth, bevelCuttingType);
                            otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadInObject, otherCAxisEndAngle, bevelCuttingType);
                            AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(target, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadInArcCenterPoint, ref ninthCurrent) + "+" + otherEmpty);
                        }
                    }
                    else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                    {
                        thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadInObject, azimuth, bevelCuttingType);
                        otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadInObject, otherCAxisEndAngle, bevelCuttingType);
                        AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                    }
                    List<IDrawObject> secondDrawObjects = otherLeadPoint.DrawObjects;
                    bool isMiddleEdge;
                    bool otherEnabled = true;
                    List<IDrawObject>? otherMiddleLoopObjects = LoopHelper.GetMiddleLoopObjects(secondDrawObjects);
                    if (otherMiddleLoopObjects.IsNullOrEmpty())
                    {
                        otherEnabled = false;
                    }
                    IDrawObject? fifthDrawObject = null;
                    for (int index = 0; index < secondDrawObjects.Count; index++)
                    {
                        IDrawObject sixthDrawObject = secondDrawObjects[index];
                        stationaryBevelAzimuth = azimuth;
                        edgeBevelAzimuth = otherCAxisEndAngle;
                        IBevel edgeAxes = EssiHelper.RequireBevel(sixthDrawObject);
                        azimuth = edgeAxes.CAxisStartAngle;
                        otherCAxisEndAngle = edgeAxes.CAxisEndAngle;
                        string edgeKerfCode = string.Empty;
                        if (index > 0)
                        {
                            fifthDrawObject = secondDrawObjects[index - 1];
                            if (flag && fifthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                            {
                                if (sixthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (index + 1 < secondDrawObjects.Count && fifthDrawObject.ObjectType == CommonEnums.EShape.Line)
                                    {
                                        if (sixthDrawObject.ObjectType != CommonEnums.EShape.Line)
                                        {
                                            edgeKerfCode = "78";
                                        }
                                        else
                                        {
                                            IDrawObject seventhDrawObject = secondDrawObjects[index + 1];
                                            if (seventhDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                            {
                                                LineParameter sixthLineParameter = (LineParameter)fifthDrawObject.ShapeParam;
                                                LineParameter seventhLineParameter = (LineParameter)sixthDrawObject.ShapeParam;
                                                LineParameter eighthLineParameter = (LineParameter)seventhDrawObject.ShapeParam;
                                                if (!seventhLineParameter.Angle.EqualsInPrecision4(sixthLineParameter.Angle) && !seventhLineParameter.Angle.EqualsInPrecision4(eighthLineParameter.Angle))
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
                        switch (sixthDrawObject)
                        {
                            case CurveTool secondCurve when secondCurve.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    CurveTool otherCurveTool = secondCurve;
                                    if (!IsSamePoint(otherCurveTool.CurveParam.StartPoint, unitPoint))
                                    {
                                        if (fifthDrawObject == null && index == 0)
                                        {
                                            thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadInObject, stationaryBevelAzimuth, bevelCuttingType);
                                            otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadInObject, edgeBevelAzimuth, bevelCuttingType);
                                            AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherCurveTool.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                            if (!string.IsNullOrEmpty(edgeKerfCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(edgeKerfCode);
                                            }
                                        }
                                        else
                                        {
                                            thirdEmpty = FormatStationaryBevel(fifthDrawObject, stationaryBevelAzimuth, bevelCuttingType);
                                            otherEmpty = FormatEdgeBevel(fifthDrawObject, edgeBevelAzimuth, bevelCuttingType);
                                            AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                            if (isMiddleEdge = IsEnabledAndListed(fifthDrawObject, otherMiddleLoopObjects, otherEnabled))
                                            {
                                                _ = otherStringBuilder.AppendLine(torchOnCode);
                                            }
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherCurveTool.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                    UnitPoint tenthCurrent = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    thirdEmpty = FormatStationaryBevel(otherCurveTool, azimuth, bevelCuttingType);
                                    otherEmpty = FormatEdgeBevel(otherCurveTool, otherCAxisEndAngle, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                    if (isMiddleEdge = IsEnabledAndListed(otherCurveTool, otherMiddleLoopObjects, otherEnabled))
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOnCode);
                                    }
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherCurveTool.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherCurveTool.CurveParam.CenterPoint, ref tenthCurrent) + ((otherCurveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + otherEmpty);
                                    if (isMiddleEdge)
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOffCode);
                                    }
                                    continue;
                                }
                            case CircleTool secondCircle when secondCircle.ObjectType == CommonEnums.EShape.Circle:
                                {
                                    CircleTool otherCircleTool = secondCircle;
                                    target = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                    thirdEmpty = FormatStationaryBevel(otherCircleTool, azimuth, bevelCuttingType);
                                    otherEmpty = FormatBevelAxes(otherCircleTool.ShapeParam.Bevel, otherCAxisEndAngle, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(target, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                    UnitPoint fourthUnitPoint = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    thirdEmpty = FormatStationaryBevel(otherCircleTool, azimuth, bevelCuttingType);
                                    otherEmpty = FormatEdgeBevel(otherCircleTool, otherCAxisEndAngle, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatOffset(center, ref center) + ExportEssiCommand.FormatOffset(otherCircleTool.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + otherEmpty);
                                    unitPoint = fourthUnitPoint;
                                    continue;
                                }
                            case ArcTool secondArc when secondArc.ObjectType == CommonEnums.EShape.Arc:
                                {
                                    ArcTool secondArcTool = secondArc;
                                    if (!IsSamePoint(secondArcTool.ArcParam.StartPoint, unitPoint))
                                    {
                                        if (fifthDrawObject == null && index == 0)
                                        {
                                            thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadInObject, stationaryBevelAzimuth, bevelCuttingType);
                                            otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadInObject, edgeBevelAzimuth, bevelCuttingType);
                                            AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(secondArcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                            if (!string.IsNullOrEmpty(edgeKerfCode) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(edgeKerfCode);
                                            }
                                        }
                                        else
                                        {
                                            thirdEmpty = FormatStationaryBevel(fifthDrawObject, stationaryBevelAzimuth, bevelCuttingType);
                                            otherEmpty = FormatEdgeBevel(fifthDrawObject, edgeBevelAzimuth, bevelCuttingType);
                                            AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                            if (isMiddleEdge = IsEnabledAndListed(fifthDrawObject, otherMiddleLoopObjects, otherEnabled))
                                            {
                                                _ = otherStringBuilder.AppendLine(torchOnCode);
                                            }
                                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(secondArcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                    UnitPoint eleventhCurrent = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    thirdEmpty = FormatStationaryBevel(secondArcTool, azimuth, bevelCuttingType);
                                    otherEmpty = FormatEdgeBevel(secondArcTool, otherCAxisEndAngle, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                    if (isMiddleEdge = IsEnabledAndListed(secondArcTool, otherMiddleLoopObjects, otherEnabled))
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOnCode);
                                    }
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(secondArcTool.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(secondArcTool.ArcParam.CenterPoint, ref eleventhCurrent) + ((secondArcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + otherEmpty);
                                    if (isMiddleEdge)
                                    {
                                        _ = otherStringBuilder.AppendLine(torchOffCode);
                                    }
                                    continue;
                                }
                            default:
                                break;
                        }
                        UnitPoint[] thirdPolylinePoints = sixthDrawObject.GetPolylinePoints(isAllPoints: true);
                        for (int pointIndex = 0; pointIndex < thirdPolylinePoints.Length - 1; pointIndex++)
                        {
                            if (IsSamePoint(thirdPolylinePoints[pointIndex], unitPoint))
                            {
                                continue;
                            }
                            if (fifthDrawObject == null && index == 0)
                            {
                                thirdEmpty = FormatStationaryBevel(sixthDrawObject, stationaryBevelAzimuth, bevelCuttingType);
                                otherEmpty = FormatBevelAxes(sixthDrawObject.ShapeParam.Bevel, edgeBevelAzimuth, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                if (isMiddleEdge = IsEnabledAndListed(fifthDrawObject, otherMiddleLoopObjects, otherEnabled))
                                {
                                    _ = otherStringBuilder.AppendLine(torchOnCode);
                                }
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdPolylinePoints[pointIndex], ref unitPoint, ref penX, ref penY) + otherEmpty);
                                if (isMiddleEdge)
                                {
                                    _ = otherStringBuilder.AppendLine(torchOffCode);
                                }
                            }
                            else
                            {
                                thirdEmpty = FormatStationaryBevel(fifthDrawObject, stationaryBevelAzimuth, bevelCuttingType);
                                otherEmpty = FormatBevelAxes(fifthDrawObject?.ShapeParam.Bevel, edgeBevelAzimuth, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                if (isMiddleEdge = IsEnabledAndListed(fifthDrawObject, otherMiddleLoopObjects, otherEnabled))
                                {
                                    _ = otherStringBuilder.AppendLine(torchOnCode);
                                }
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdPolylinePoints[pointIndex], ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                        if (index == secondDrawObjects.Count - 1 && !IsSamePoint(thirdPolylinePoints[^1], unitPoint))
                        {
                            otherEmpty = FormatBevelAxes(sixthDrawObject.ShapeParam.Bevel, otherCAxisEndAngle, bevelCuttingType);
                            thirdEmpty = FormatStationaryBevel(sixthDrawObject, azimuth, bevelCuttingType);
                            AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                            if (isMiddleEdge = IsEnabledAndListed(sixthDrawObject, otherMiddleLoopObjects, otherEnabled))
                            {
                                _ = otherStringBuilder.AppendLine(torchOnCode);
                            }
                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdPolylinePoints[^1], ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                        UnitPoint fifthFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LoPointOnShape : otherLeadPoint.LiloPointOnShape;
                        IBevel leadOutAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadOutObject);
                        azimuth = leadOutAxes.CAxisStartAngle;
                        otherCAxisEndAngle = leadOutAxes.CAxisEndAngle;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    if (!IsSamePoint(fifthFirstUnitPoint, unitPoint))
                                    {
                                        otherEmpty = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(fifthFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                    }
                                    UnitPoint twelfthCurrent = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                    otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadOutObject, otherCAxisEndAngle, bevelCuttingType);
                                    AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadOutArcCenterPoint, ref twelfthCurrent) + "+" + otherEmpty);
                                }
                            }
                            else if (otherLeadPoint.LeadOutLength > 0.0)
                            {
                                thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadOutObject, otherCAxisEndAngle, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                            }
                        }
                        else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                            {
                                if (!IsSamePoint(fifthFirstUnitPoint, unitPoint))
                                {
                                    otherEmpty = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, azimuth, bevelCuttingType);
                                    _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(fifthFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                }
                                UnitPoint current11 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                                otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadOutObject, otherCAxisEndAngle, bevelCuttingType);
                                AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                                _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(otherLeadPoint.LeadOutArcCenterPoint, ref current11) + "+" + otherEmpty);
                            }
                        }
                        else if (otherLeadPoint.LeadOutLength > 0.0)
                        {
                            thirdEmpty = FormatStationaryBevel(otherLeadPoint.LeadOutObject, azimuth, bevelCuttingType);
                            otherEmpty = FormatEdgeBevel(otherLeadPoint.LeadOutObject, otherCAxisEndAngle, bevelCuttingType);
                            AppendIfNotBlank(ref otherStringBuilder, thirdEmpty);
                            _ = otherStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                        }
                        _ = thirdStringBuilder.AppendLine("8");
                    }
                    AppendCutBlock(stringBuilder, otherStringBuilder, thirdStringBuilder, secondStringBuilder);
                }
                leadPoint = otherLeadPoint;
            }
            WriteProgramFile(fileName, secondStringBuilder);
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
            string otherEmpty = string.Empty;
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
                    _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
                    _ = thirdStringBuilder.AppendLine("6");
                    AppendCutBlock(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
                    _ = firstStringBuilder.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!IsSameRoundedPoint(polylinePoints[j], unitPoint))
                        {
                            _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(polylinePoints[j], ref unitPoint, ref penX, ref penY));
                        }
                    }
                    if (!IsSamePoint(otherLeadPoint.LeadOutPoint, unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherLeadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY));
                    }
                    _ = thirdStringBuilder.AppendLine("8");
                    AppendCutBlock(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
                    continue;
                }
                _ = leadPoint.OriginalDrawObject;
                unitPoint = new UnitPoint(penX, penY);
                _ = firstStringBuilder.AppendLine("5");
                _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY));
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
                        if (ExportEssiCommand.HasLength(leadPoint.LeadInObject))
                        {
                            UnitPoint secondUnitPoint = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(leadPoint.LeadInArcCenterPoint, ref secondUnitPoint) + "+" + otherEmpty);
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                    }
                }
                else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                {
                    if (ExportEssiCommand.HasLength(leadPoint.LeadInObject))
                    {
                        UnitPoint otherSecondUnitPoint = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(firstUnitPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(leadPoint.LeadInArcCenterPoint, ref otherSecondUnitPoint) + "+" + otherEmpty);
                    }
                }
                else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                {
                    _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(leadPoint.LeadInPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                    _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(curveTool.CurveParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                }
                                UnitPoint thirdSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(curveTool.CurveParam.EndPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(curveTool.CurveParam.CenterPoint, ref thirdSecondUnitPoint) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + otherEmpty);
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint otherFirstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                if (!IsSamePoint(otherFirstUnitPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                }
                                UnitPoint otherUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatOffset(center, ref center) + ExportEssiCommand.FormatOffset(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + otherEmpty);
                                unitPoint = otherUnitPoint;
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!IsSamePoint(arcTool.ArcParam.StartPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(arcTool.ArcParam.StartPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                }
                                UnitPoint fourthSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(arcTool.ArcParam.EndPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(arcTool.ArcParam.CenterPoint, ref fourthSecondUnitPoint) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + otherEmpty);
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < otherPolylinePoints.Length - 1; l++)
                    {
                        if (!IsSamePoint(otherPolylinePoints[l], unitPoint))
                        {
                            _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherPolylinePoints[l], ref unitPoint, ref penX, ref penY) + otherEmpty);
                        }
                    }
                    if (k == drawObjects.Count - 1 && !IsSamePoint(otherPolylinePoints[^1], unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(otherPolylinePoints[^1], ref unitPoint, ref penX, ref penY) + otherEmpty);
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
                                        _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                    }
                                    UnitPoint current = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(leadPoint.LeadOutArcCenterPoint, ref current) + "+" + otherEmpty);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!IsSamePoint(thirdFirstUnitPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(thirdFirstUnitPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                                }
                                UnitPoint otherCurrent = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + ExportEssiCommand.FormatOffset(leadPoint.LeadOutArcCenterPoint, ref otherCurrent) + "+" + otherEmpty);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            _ = secondStringBuilder.AppendLine(ExportEssiCommand.FormatMove(leadPoint.LeadOutPoint, ref unitPoint, ref penX, ref penY) + otherEmpty);
                        }
                    }
                    _ = thirdStringBuilder.AppendLine("8");
                }
                AppendCutBlock(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
            }
            WriteProgramFile(fileName, stringBuilder);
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

        private bool HasBevelShapes()
        {
            return (CurrentCanvas as CamCanvas)?.GetCurrentCamShapes()?.Exists(shape => shape != null && BevelShapeHelper.HasAnyBevelCloseShape(shape)) == true;
        }
    }
}
