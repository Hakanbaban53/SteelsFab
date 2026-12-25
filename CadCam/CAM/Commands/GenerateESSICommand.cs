using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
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

        private static string string_0 = string.Empty;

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
                        Method3();
                    }
                }
                else if (ExportEssiOnly)
                {
                    ExportProgramOnly();
                }
                else
                {
                    Method0();
                }
                CurrentCanvas.EnableMouseMove();
            }
        }

        private void Method0()
        {
            Workspace.MCommandHelper.HandleCancelMove();
            Configuration configuration = Configuration.GetConfiguration();
            string fileNamePrefix = configuration.PdfExportSettings.FileNamePrefix;
            int fileCounter = configuration.PdfExportSettings.FileCounter;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.ESSI);
            bool flag = fileNameSuggestion.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals(ExportFileNameOnly.Trim().ToUpper(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal);
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            StockHelper.UpdateSheetStock(Workspace, bool0: false);
            List<string> list = Method2(exportDirectory, exportFileNameOnly);
            Workspace.DataModel.RemoveSelectedObjects();
            CamCanvas.SetFitToScreen();
            string name = Workspace.SelectedPanel?.Name ?? Workspace.CurrentSheetName;
            string string_ = Path.Combine(exportDirectory, FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + ".pdf");
            if (flag)
            {
                fileCounter++;
                string_ = Path.Combine(exportDirectory, $"{fileNamePrefix}{fileCounter}.pdf".Trim()).Trim();
            }
            else if (list.Count > 1)
            {
                string_ = Path.Combine(exportDirectory, FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + "-1.pdf");
            }
            bool reportSaved = ReportHelper.CreateSheetReport(name, string_, Workspace, list, configuration.PdfExportSettings, configuration.ExcelExportSettings);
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
            StockHelper.UpdateSheetStock(Workspace, bool0: false);
            _ = Method2(exportDirectory, exportFileNameOnly);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private List<string> Method2(string exportDirectory, string exportFileNameOnly)
        {
            Configuration configuration = Configuration.GetConfiguration();
            Workspace.SaveShapesToMultiSheetDirectory();
            configuration.RoundESSI = false;
            string fileNamePrefix = configuration.PdfExportSettings.FileNamePrefix;
            int fileCounter = configuration.PdfExportSettings.FileCounter;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.ESSI);
            bool bool_0 = fileNameSuggestion.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals(exportFileNameOnly.Trim().ToUpper(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal);
            string[] string_6 = new string[Workspace.MultiSheetFileNames.Count];
            SheetHelper.ExecuteOnSheetsInSquence(Workspace, (wpfcamCanvas_0, sheetInfo_0, num, flag) =>
            {
                wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
                wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
                Workspace.RebuildCanvasGeometry();
                string text = Path.Combine(exportDirectory, $"{exportFileNameOnly}.mpg");
                if (bool_0)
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
                    Method4(text);
                }
                else
                {
                    Method5(text);
                }
                string_6[num] = text;
            }, (wpfcamCanvas_0, sheetInfo_0, num) =>
            {
                wpfcamCanvas_0.ClearAll();
                wpfcamCanvas_0.DataModel.ActiveLayer.AddObject([.. sheetInfo_0.ActiveLayer?.Objects ?? throw new InvalidOperationException("The sheet has no ActiveLayer.")]);
                wpfcamCanvas_0.DataModel.InformerLayer.AddObject([.. sheetInfo_0.InformerLayer?.Objects ?? throw new InvalidOperationException("The sheet has no InformerLayer.")]);
                wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
                wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
                Workspace.RebuildCanvasGeometry();
            }, bool0: true);
            if (bool_0 && configuration.PdfExportSettings.FileCounter == fileCounter)
            {
                configuration.PdfExportSettings.FileCounter++;
            }
            else
            {
                configuration.PdfExportSettings.FileCounter = fileCounter;
            }
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            return [.. string_6];
        }

        private void Method3()
        {
            Configuration configuration = Configuration.GetConfiguration();
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            string string_ = Path.Combine(exportDirectory, exportFileNameOnly);
            if (configuration.RoundESSI)
            {
                Method4(string_);
            }
            else
            {
                Method5(string_);
            }
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void Method4(string fileName)
        {
            GenerateESSICommand generateESSICommand = new()
            {
                CurrentCanvas = Workspace
            };
            generateESSICommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(fileName);
        }

        private void Method5(string fileName)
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
            string value2 = string.Empty;
            string value3 = string.Empty;
            if (configuration.MaterialId > 0)
            {
                value = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                value2 = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                value3 = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            _ = stringBuilder.AppendLine("3");
            _ = stringBuilder.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = stringBuilder.AppendFormat(System.Globalization.CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(value);
            _ = stringBuilder.AppendLine(value2);
            _ = stringBuilder.AppendLine(value3);
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = stringBuilder.AppendLine("4");
            UnitPoint unitPoint_ = new()
            {
                X = 0.0,
                Y = 0.0
            };
            UnitPoint unitPoint = new()
            {
                X = 0.0,
                Y = 0.0
            };
            double double_ = 0.0;
            double double_2 = 0.0;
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
                    unitPoint = new UnitPoint(double_, double_2);
                    _ = stringBuilder.AppendLine(Smethod0(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                    _ = stringBuilder.AppendLine("6");
                    _ = stringBuilder.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!Smethod3(polylinePoints[j], unitPoint))
                        {
                            _ = stringBuilder.AppendLine(Smethod0(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
                        }
                    }
                    _ = stringBuilder.AppendLine(Smethod0(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
                    _ = stringBuilder.AppendLine("8");
                    continue;
                }
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
                if (closeShapeTool is null)
                {
                    continue;
                }
                _ = stringBuilder.AppendLine("5");
                unitPoint = new UnitPoint(double_, double_2);
                _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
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
                        _ = stringBuilder.AppendLine(Smethod0(firstUnitPoint, ref unitPoint, ref double_, ref double_2) + Smethod1(leadPoint.LeadInArcCenterPoint, ref secondUnitPoint) + "+");
                    }
                    else
                    {
                        _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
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
                        _ = stringBuilder.AppendLine(Smethod0(otherFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + Smethod1(leadPoint.LeadInArcCenterPoint, ref otherSecondUnitPoint) + "+");
                    }
                    else
                    {
                        _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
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
                                double num2 = Math.PI * 2.0 * curveTool.CurveParam.Radius * (num / 360.0);
                                if (!(num2 < 0.01))
                                {
                                    if (!Smethod3(curveTool.CurveParam.StartPoint, unitPoint))
                                    {
                                        _ = stringBuilder.AppendLine(Smethod0(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2));
                                    }
                                    UnitPoint thirdSecondUnitPoint = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    _ = stringBuilder.AppendLine(Smethod0(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod1(curveTool.CurveParam.CenterPoint, ref thirdSecondUnitPoint) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+"));
                                }
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint thirdFirstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                _ = stringBuilder.AppendLine(Smethod0(thirdFirstUnitPoint, ref unitPoint, ref double_, ref double_2));
                                UnitPoint otherUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder.AppendLine(Smethod1(unitPoint_, ref unitPoint_) + Smethod1(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+"));
                                unitPoint = Smethod2(otherUnitPoint);
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!Smethod3(arcTool.ArcParam.StartPoint, unitPoint))
                                {
                                    _ = stringBuilder.AppendLine(Smethod0(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2));
                                }
                                UnitPoint fourthSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder.AppendLine(Smethod0(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod1(arcTool.ArcParam.CenterPoint, ref fourthSecondUnitPoint) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+"));
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < polylinePoints2.Length - 1; l++)
                    {
                        if (!Smethod3(polylinePoints2[l], unitPoint))
                        {
                            _ = stringBuilder.AppendLine(Smethod0(polylinePoints2[l], ref unitPoint, ref double_, ref double_2));
                        }
                    }
                    if (k == drawingObjects.Count - 1 && !Smethod3(polylinePoints2[^1], unitPoint))
                    {
                        _ = stringBuilder.AppendLine(Smethod0(polylinePoints2[^1], ref unitPoint, ref double_, ref double_2));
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
                            if (!Smethod3(fourthFirstUnitPoint, unitPoint))
                            {
                                _ = stringBuilder.AppendLine(Smethod0(fourthFirstUnitPoint, ref unitPoint, ref double_, ref double_2));
                            }
                            UnitPoint unitPoint_11 = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod1(leadPoint.LeadOutArcCenterPoint, ref unitPoint_11) + "+");
                        }
                    }
                    else if (leadPoint.LeadOutLength > 0.0)
                    {
                        _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
                    }
                }
                else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                {
                    UnitPoint unitPoint_12 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                    if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                    {
                        if (!Smethod3(unitPoint_12, unitPoint))
                        {
                            _ = stringBuilder.AppendLine(Smethod0(unitPoint_12, ref unitPoint, ref double_, ref double_2));
                        }
                        UnitPoint unitPoint_13 = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod1(leadPoint.LeadOutArcCenterPoint, ref unitPoint_13) + "+");
                    }
                }
                else if (leadPoint.LeadOutLength > 0.0)
                {
                    _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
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

        private static string Smethod0(UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, ref double double_0, ref double double_1)
        {
            UnitPoint unitPoint = firstUnitPoint - secondUnitPoint;
            secondUnitPoint = firstUnitPoint;
            double num = unitPoint.XWhole.Round(1);
            double num2 = unitPoint.YWhole.Round(1);
            double num3 = num * 10.0;
            double num4 = num2 * 10.0;
            double_0 += num;
            double_1 += num2;
            return ((num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture)) + ((num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture));
        }

        private static string Smethod1(UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = firstUnitPoint - secondUnitPoint;
            secondUnitPoint = Smethod2(firstUnitPoint);
            double num = unitPoint.XWhole.Round(1);
            double num2 = unitPoint.YWhole.Round(1);
            double num3 = num * 10.0;
            double num4 = num2 * 10.0;
            return ((num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture)) + ((num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture));
        }

        private static UnitPoint Smethod2(UnitPoint unitPoint)
        {
            return new UnitPoint(Math.Round(unitPoint.X, 1), Math.Round(unitPoint.Y, 1));
        }

        private static bool Smethod3(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = firstUnitPoint - secondUnitPoint;
            double num = Smethod4(unitPoint.X);
            double num2 = Smethod4(unitPoint.Y);
            return num == 0.0 && num2 == 0.0;
        }

        private static double Smethod4(double double_0)
        {
            return Math.Round(double_0, 1) * 10.0;
        }

        private static string Smethod5(UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = firstUnitPoint - secondUnitPoint;
            secondUnitPoint = firstUnitPoint;
            double x = unitPoint.X;
            double y = unitPoint.Y;
            double num = x * 10.0;
            double num2 = y * 10.0;
            string text = num.DecimalPlaceNoRounding();
            string text2 = num2.DecimalPlaceNoRounding();
            return ((num >= 0.0) ? ("+" + text) : text) + ((num2 >= 0.0) ? ("+" + text2) : text2);
        }

        private static string Smethod6(UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, ref double double_0, ref double double_1)
        {
            UnitPoint unitPoint = firstUnitPoint - secondUnitPoint;
            secondUnitPoint = firstUnitPoint;
            double x = unitPoint.X;
            double y = unitPoint.Y;
            double num = x * 10.0;
            double num2 = y * 10.0;
            double_0 += x;
            double_1 += y;
            string text = num.DecimalPlaceNoRounding();
            string text2 = num2.DecimalPlaceNoRounding();
            return ((num >= 0.0) ? ("+" + text) : text) + ((num2 >= 0.0) ? ("+" + text2) : text2);
        }

        private static bool Smethod7(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return firstUnitPoint.EqualsInPrecision(secondUnitPoint, CommonConstants.EssiPrecision);
        }

        private static void Smethod8(ref StringBuilder stringBuilder, string string_3)
        {
            if (!string.IsNullOrEmpty(string_3) && !string.IsNullOrWhiteSpace(string_3))
            {
                _ = stringBuilder.AppendLine(string_3);
            }
        }

        public void GenerateEssiCodeAsPerV6OrV7(string fileName)
        {
            if (Method15())
            {
                Method6(fileName);
            }
            else
            {
                Method7(fileName);
            }
        }

        private void Method6(string fileName)
        {
            if (Workspace.ToolPath.Count <= 0 || Workspace.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder stringBuilder_ = new();
            StringBuilder stringBuilder = new();
            StringBuilder otherStringBuilder = new();
            StringBuilder thirdStringBuilder = new();
            string value = string.Empty;
            string value2 = string.Empty;
            string value3 = string.Empty;
            if (configuration.MaterialId > 0)
            {
                value = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                value2 = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                value3 = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string empty = configuration.CuttingOffset.ToString(System.Globalization.CultureInfo.CurrentCulture);
            _ = stringBuilder_.AppendLine("3");
            _ = stringBuilder_.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = stringBuilder_.AppendFormat(System.Globalization.CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
            _ = stringBuilder_.AppendLine();
            _ = stringBuilder_.AppendLine(value);
            _ = stringBuilder_.AppendLine(value2);
            _ = stringBuilder_.AppendLine(value3);
            _ = stringBuilder_.AppendLine(empty);
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder_.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = stringBuilder_.AppendLine("4");
            UnitPoint unitPoint_ = new()
            {
                X = 0.0,
                Y = 0.0
            };
            UnitPoint unitPoint = new()
            {
                X = 0.0,
                Y = 0.0
            };
            double double_ = 0.0;
            double double_2 = 0.0;
            string value4 = "88";
            string value5 = "89";
            bool flag = false;
            string_0 = "#+0+0";
            DataSet dataSet = MaterialThickness.FetchByMaterialThicknessID(configuration.MaterialThicknessId);
            if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
            {
                return;
            }
            double num = dataSet.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
            double double_3 = -1.0;
            double double_4 = num;
            IReadOnlyList<LeadPoint> list = LeadHelper.GetLeadPointsForExport(Workspace.ToolPath);
            if (list.Count > 0)
            {
                Smethod9(double_3, double_4, ref stringBuilder_);
            }
            LeadPoint? leadPoint = null;
            for (int i = 0; i < list.Count; i++)
            {
                LeadPoint otherLeadPoint = list[i];
                if (otherLeadPoint.DrawObjects.IsNullOrEmpty())
                {
                    continue;
                }

                double double_5 = 0.0;
                if (otherLeadPoint.CamShape != null)
                {
                    _ = stringBuilder_.AppendLine("3");
                    _ = stringBuilder_.AppendLine(otherLeadPoint.RequireCamShape().Id);
                    _ = stringBuilder_.AppendLine("4");
                }
                BevelCuttingType bevelCuttingType = otherLeadPoint.Type;
                string empty2;
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    if (otherLeadPoint is RemnantLeadPoint)
                    {
                        LeadPoint thirdLeadPoint = otherLeadPoint;
                        RemnantTool remnantTool = (RemnantTool)thirdLeadPoint.DrawObjects.First();
                        unitPoint = new UnitPoint(double_, double_2);
                        _ = stringBuilder.AppendLine("5");
                        _ = otherStringBuilder.AppendLine(Smethod6(thirdLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                        _ = thirdStringBuilder.AppendLine("6");
                        Method9(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder_);
                        _ = stringBuilder.AppendLine("7");
                        UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                        for (int j = 0; j < polylinePoints.Length; j++)
                        {
                            if (!Smethod3(polylinePoints[j], unitPoint))
                            {
                                _ = otherStringBuilder.AppendLine(Smethod6(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
                            }
                        }
                        if (!Smethod7(thirdLeadPoint.LeadOutPoint, unitPoint))
                        {
                            _ = otherStringBuilder.AppendLine(Smethod6(thirdLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
                        }
                        _ = thirdStringBuilder.AppendLine("8");
                        Method9(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder_);
                        continue;
                    }
                    bool hasSideAndBevelTransition = false;
                    if (otherLeadPoint.OriginalDrawObject is CloseShapeTool { IsOuterShape: true })
                    {
                        hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(otherLeadPoint.DrawObjects);
                    }
                    if (!hasSideAndBevelTransition)
                    {
                        double_4 = num;
                        Smethod9(double_3, double_4, ref stringBuilder_);
                        if (double_4 > 0.0)
                        {
                            double_3 = double_4;
                        }
                        unitPoint = new UnitPoint(double_, double_2);
                        _ = stringBuilder.AppendLine("5");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("78");
                        }
                        _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                        _ = thirdStringBuilder.AppendLine("6");
                        Method9(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder_);
                        _ = otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("77");
                        }
                        if (leadPoint != null)
                        {
                            bool flag3 = false;
                            if (leadPoint.Type != BevelCuttingType.Side)
                            {
                                flag3 = true;
                            }
                            else
                            {
                                IDrawObject? drawObject = leadPoint.DrawObjects.LastOrDefault();
                                if (drawObject != null && LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                                {
                                    flag3 = true;
                                }
                            }
                            if (flag3)
                            {
                                string text = "+0+0#+0+0";
                                string text2 = text;
                                if (otherLeadPoint.LeadInObject is { } stationaryLeadIn && stationaryLeadIn.ShapeParam.Bevel is { } stationaryBevel)
                                {
                                    double cAxisStartAngle = stationaryBevel.CAxisStartAngle;
                                    _ = stationaryBevel.CAxisEndAngle;
                                    text2 = FormatStationaryBevel(stationaryLeadIn, cAxisStartAngle, bevelCuttingType);
                                    if (string.IsNullOrEmpty(text2))
                                    {
                                        text2 = text;
                                    }
                                }
                                Smethod8(ref otherStringBuilder, text2);
                            }
                        }
                        UnitPoint firstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                        BevelCuttingType bevelCuttingType_ = BevelCuttingType.Side;
                        double double_6 = 0.0;
                        IDrawObject? leadInObject = otherLeadPoint.LeadInObject;
                        IDrawObject? edge = null;
                        BevelCuttingType cut = BevelCuttingType.Side;
                        double double_7 = 0.0;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (Method14(otherLeadPoint.LeadInObject))
                                {
                                    UnitPoint secondUnitPoint = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty2 = FormatEdgeBevel(leadInObject, double_6, bevelCuttingType_);
                                    _ = otherStringBuilder.AppendLine(Smethod6(firstUnitPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadInArcCenterPoint, ref secondUnitPoint) + "+" + empty2);
                                }
                            }
                            else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                            {
                                empty2 = FormatEdgeBevel(leadInObject, double_6, bevelCuttingType_);
                                _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (Method14(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint otherSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty2 = FormatEdgeBevel(leadInObject, double_6, bevelCuttingType_);
                                _ = otherStringBuilder.AppendLine(Smethod6(firstUnitPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadInArcCenterPoint, ref otherSecondUnitPoint) + "+" + empty2);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty2 = FormatEdgeBevel(leadInObject, double_6, bevelCuttingType_);
                            _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                        List<IDrawObject> list_ = otherLeadPoint.DrawObjects;
                        ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
                        double double_8 = 0.0;
                        if (otherLeadPoint.LeadInObject?.ShapeParam.Bevel is { } leadInBevel)
                        {
                            double_5 = leadInBevel.CAxisStartAngle;
                            double_8 = leadInBevel.CAxisEndAngle;
                        }
                        bool flag4 = false;
                        for (int k = 0; k < list_.Count; k++)
                        {
                            IDrawObject otherDrawObject = list_[k];
                            string value6 = string.Empty;
                            bevelCuttingType = BevelCuttingType.Side;
                            if (k > 0)
                            {
                                edge = list_[k - 1];
                                cut = BevelCuttingType.Side;
                                double_7 = 0.0;
                                if (flag && edge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                    {
                                        if (k + 1 < list_.Count && edge.ObjectType == CommonEnums.EShape.Line)
                                        {
                                            if (otherDrawObject.ObjectType != CommonEnums.EShape.Line)
                                            {
                                                value6 = "78";
                                            }
                                            else
                                            {
                                                IDrawObject thirdDrawObject = list_[k + 1];
                                                if (thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                                {
                                                    LineParameter lineParameter = (LineParameter)edge.ShapeParam;
                                                    LineParameter otherLineParameter = (LineParameter)otherDrawObject.ShapeParam;
                                                    LineParameter thirdLineParameter = (LineParameter)thirdDrawObject.ShapeParam;
                                                    if (!otherLineParameter.Angle.EqualsInPrecision4(lineParameter.Angle) && !otherLineParameter.Angle.EqualsInPrecision4(thirdLineParameter.Angle))
                                                    {
                                                        value6 = "78";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        value6 = "77";
                                    }
                                }
                                if (edge != null && edge.ObjectType == CommonEnums.EShape.Line)
                                {
                                    flag4 = true;
                                }
                                else
                                {
                                    flag4 = false;
                                    if (otherDrawObject.ShapeParam.Bevel != null)
                                    {
                                        double_4 = otherDrawObject.ShapeParam.Bevel.FeedRate;
                                        Smethod9(double_3, double_4, ref stringBuilder_);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    else
                                    {
                                        double_4 = num;
                                        Smethod9(double_3, double_4, ref stringBuilder_);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                }
                            }
                            switch (otherDrawObject)
                            {
                                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                                    {
                                        CurveTool curveTool = curve;
                                        if (!Smethod7(curveTool.CurveParam.StartPoint, unitPoint))
                                        {
                                            empty2 = FormatEdgeBevel(edge, double_7, cut);
                                            _ = otherStringBuilder.AppendLine(Smethod6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (flag4)
                                            {
                                                flag4 = false;
                                                if (otherDrawObject.ShapeParam.Bevel != null)
                                                {
                                                    double_4 = otherDrawObject.ShapeParam.Bevel.FeedRate;
                                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(value6);
                                            }
                                        }
                                        UnitPoint thirdSecondUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = FormatEdgeBevel(curveTool, double_8, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(Smethod6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(curveTool.CurveParam.CenterPoint, ref thirdSecondUnitPoint) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        continue;
                                    }
                                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                                    {
                                        CircleTool circleTool = circle;
                                        UnitPoint otherFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                        if (!Smethod7(otherFirstUnitPoint, unitPoint))
                                        {
                                            empty2 = FormatBevelAxes(circleTool.ShapeParam.Bevel, double_5, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(Smethod6(otherFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint otherUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = FormatEdgeBevel(circleTool, double_5, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + empty2);
                                        unitPoint = otherUnitPoint;
                                        continue;
                                    }
                                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                                    {
                                        ArcTool arcTool = arc;
                                        if (!Smethod7(arcTool.ArcParam.StartPoint, unitPoint))
                                        {
                                            empty2 = FormatEdgeBevel(edge, double_7, cut);
                                            _ = otherStringBuilder.AppendLine(Smethod6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (flag4)
                                            {
                                                flag4 = false;
                                                if (otherDrawObject.ShapeParam.Bevel != null)
                                                {
                                                    double_4 = otherDrawObject.ShapeParam.Bevel.FeedRate;
                                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(value6);
                                            }
                                        }
                                        UnitPoint fourthSecondUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = FormatEdgeBevel(arcTool, double_8, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(Smethod6(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(arcTool.ArcParam.CenterPoint, ref fourthSecondUnitPoint) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] polylinePoints2 = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (Smethod7(polylinePoints2[l], unitPoint))
                                {
                                    continue;
                                }
                                empty2 = l == 0 && edge != null
                                    ? FormatBevelAxes(edge.ShapeParam.Bevel, double_7, cut)
                                    : (l <= 0) ? string_0 : FormatBevelAxes(otherDrawObject.ShapeParam.Bevel, double_5, bevelCuttingType);
                                _ = otherStringBuilder.AppendLine(Smethod6(polylinePoints2[l], ref unitPoint, ref double_, ref double_2) + empty2);
                                if (!flag4)
                                {
                                    continue;
                                }
                                flag4 = false;
                                if (otherDrawObject.ShapeParam.Bevel != null)
                                {
                                    double_4 = otherDrawObject.ShapeParam.Bevel.FeedRate;
                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                    if (double_4 > 0.0)
                                    {
                                        double_3 = double_4;
                                    }
                                }
                                else
                                {
                                    double_4 = num;
                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                    if (double_4 > 0.0)
                                    {
                                        double_3 = double_4;
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
                            {
                                _ = otherStringBuilder.AppendLine(value6);
                            }
                            if (k == list_.Count - 1 && !Smethod7(polylinePoints2[^1], unitPoint))
                            {
                                IBevel? moveBevel = otherDrawObject.ShapeParam.Bevel;
                                if (otherDrawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel && moveBevel != null)
                                {
                                    bevelCuttingType = moveBevel.TopHeight > 0.0 ? BevelCuttingType.Top : BevelCuttingType.Bottom;
                                    double_5 = moveBevel.CAxisEndAngle;
                                }
                                empty2 = FormatBevelAxes(moveBevel, double_5, bevelCuttingType);
                                _ = otherStringBuilder.AppendLine(Smethod6(polylinePoints2[^1], ref unitPoint, ref double_, ref double_2) + empty2);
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
                                            if (!Smethod7(thirdFirstUnitPoint, unitPoint))
                                            {
                                                empty2 = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, double_5, bevelCuttingType);
                                                _ = otherStringBuilder.AppendLine(Smethod6(thirdFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            }
                                            UnitPoint unitPoint_9 = new()
                                            {
                                                X = unitPoint.XWhole,
                                                Y = unitPoint.YWhole
                                            };
                                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, double_5, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
                                        }
                                    }
                                    else if (otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, double_5, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                    }
                                }
                                else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                {
                                    if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        if (!Smethod7(thirdFirstUnitPoint, unitPoint))
                                        {
                                            empty2 = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, double_5, bevelCuttingType);
                                            _ = otherStringBuilder.AppendLine(Smethod6(thirdFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint unitPoint_10 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, double_5, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
                                    }
                                }
                                else if (otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, double_5, bevelCuttingType);
                                    _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                            }
                            _ = thirdStringBuilder.AppendLine("8");
                        }
                        Method9(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder_);
                    }
                    else
                    {
                        IDrawObject leadIn = otherLeadPoint.RequireLeadInObject();
                        if (leadIn.ShapeParam.Bevel is { IsTemp: false } fixedBevel)
                        {
                            double_4 = fixedBevel.FeedRate;
                            Smethod9(double_3, double_4, ref stringBuilder_);
                            if (double_4 > 0.0)
                            {
                                double_3 = double_4;
                            }
                        }
                        else
                        {
                            double_4 = num;
                            Smethod9(double_3, double_4, ref stringBuilder_);
                            if (double_4 > 0.0)
                            {
                                double_3 = double_4;
                            }
                        }
                        unitPoint = new UnitPoint(double_, double_2);
                        _ = stringBuilder.AppendLine("5");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("78");
                        }
                        _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                        IBevel? bevel = otherLeadPoint.LeadInLength == 0.0 ? otherLeadPoint.DrawObjects[0].ShapeParam.Bevel : otherLeadPoint.LeadInObject?.ShapeParam.Bevel;
                        if (bevel != null && otherLeadPoint.IsBevelPiercing)
                        {
                            double cAxisStartAngle2 = bevel.CAxisStartAngle;
                            double bottomAngle = bevel.BottomAngle;
                            string text3 = (cAxisStartAngle2 >= 0.0) ? ("+" + cAxisStartAngle2) : cAxisStartAngle2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string text4 = (bottomAngle >= 0.0) ? ("+" + bottomAngle) : bottomAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string value7 = "+0+0#" + text3 + text4.ToString();
                            _ = otherStringBuilder.AppendLine(value7);
                        }
                        _ = thirdStringBuilder.AppendLine("6");
                        Method9(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder_);
                        _ = otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("77");
                        }

                        UnitPoint fourthFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                        double num3;
                        double num4;
                        IBevel leadInAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadInObject);
                        double_5 = leadInAxes.CAxisStartAngle;
                        double double_9 = leadInAxes.CAxisEndAngle;
                        string empty3;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (Method14(otherLeadPoint.LeadInObject))
                                {
                                    UnitPoint unitPoint_12 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, double_5);
                                    empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, double_9);
                                    Smethod8(ref otherStringBuilder, empty3);
                                    _ = otherStringBuilder.AppendLine(Smethod6(fourthFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadInArcCenterPoint, ref unitPoint_12) + "+" + empty2);
                                }
                            }
                            else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                            {
                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, double_5);
                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, double_9);
                                Smethod8(ref otherStringBuilder, empty3);
                                _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (Method14(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint unitPoint_13 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, double_5);
                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, double_9);
                                Smethod8(ref otherStringBuilder, empty3);
                                _ = otherStringBuilder.AppendLine(Smethod6(fourthFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadInArcCenterPoint, ref unitPoint_13) + "+" + empty2);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, double_5);
                            empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, double_9);
                            Smethod8(ref otherStringBuilder, empty3);
                            _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                        List<IDrawObject> drawObjects = otherLeadPoint.DrawObjects;
                        bool flag5 = false;
                        bool bool_ = true;
                        List<IDrawObject>? middleLoopObjects = LoopHelper.GetMiddleLoopObjects(drawObjects);
                        if (middleLoopObjects.IsNullOrEmpty())
                        {
                            bool_ = false;
                        }
                        IDrawObject? otherEdge = null;
                        bool flag6 = false;
                        for (int m = 0; m < drawObjects.Count; m++)
                        {
                            IDrawObject fourthDrawObject = drawObjects[m];
                            num3 = double_5;
                            num4 = double_9;
                            IBevel edgeAxes = EssiHelper.RequireBevel(fourthDrawObject);
                            double_5 = edgeAxes.CAxisStartAngle;
                            double_9 = edgeAxes.CAxisEndAngle;
                            string value8 = string.Empty;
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
                                                value8 = "78";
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
                                                        value8 = "78";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        value8 = "77";
                                    }
                                }
                                if (otherEdge != null && otherEdge.ObjectType == CommonEnums.EShape.Line)
                                {
                                    flag6 = true;
                                }
                                else
                                {
                                    flag6 = false;
                                    if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                                    {
                                        double_4 = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                        Smethod9(double_3, double_4, ref otherStringBuilder);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    else
                                    {
                                        double_4 = num;
                                        Smethod9(double_3, double_4, ref otherStringBuilder);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                }
                            }
                            switch (fourthDrawObject)
                            {
                                case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                    {
                                        CurveTool thirdEdge = curve2;
                                        if (!Smethod7(thirdEdge.CurveParam.StartPoint, unitPoint))
                                        {
                                            if (otherEdge == null && m == 0)
                                            {
                                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, num3);
                                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, num4);
                                                Smethod8(ref otherStringBuilder, empty3);
                                                _ = otherStringBuilder.AppendLine(Smethod6(thirdEdge.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                                if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = otherStringBuilder.AppendLine(value8);
                                                }
                                            }
                                            else
                                            {
                                                if (otherEdge?.ShapeParam.Bevel is { IsTemp: false })
                                                {
                                                    double_4 = otherEdge.ShapeParam.Bevel.FeedRate;
                                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                empty3 = FormatStationaryTransition(otherEdge, num3);
                                                empty2 = FormatEdgeTransition(otherEdge, num4);
                                                Smethod8(ref otherStringBuilder, empty3);
                                                if (flag5 = Smethod20(otherEdge, middleLoopObjects, bool_))
                                                {
                                                    _ = otherStringBuilder.AppendLine(value4);
                                                }
                                                _ = otherStringBuilder.AppendLine(Smethod6(thirdEdge.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                                if (flag5)
                                                {
                                                    _ = otherStringBuilder.AppendLine(value5);
                                                }
                                                if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = otherStringBuilder.AppendLine(value8);
                                                }
                                            }
                                        }
                                        if (flag6)
                                        {
                                            flag6 = false;
                                            if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                                            {
                                                double_4 = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                                Smethod9(double_3, double_4, ref otherStringBuilder);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                            else
                                            {
                                                double_4 = num;
                                                Smethod9(double_3, double_4, ref otherStringBuilder);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                        }
                                        UnitPoint unitPoint_15 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = FormatStationaryTransition(thirdEdge, double_5);
                                        empty2 = FormatEdgeTransition(thirdEdge, double_9);
                                        Smethod8(ref otherStringBuilder, empty3);
                                        if (flag5 = Smethod20(thirdEdge, middleLoopObjects, bool_))
                                        {
                                            _ = otherStringBuilder.AppendLine(value4);
                                        }
                                        _ = otherStringBuilder.AppendLine(Smethod6(thirdEdge.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(thirdEdge.CurveParam.CenterPoint, ref unitPoint_15) + ((thirdEdge.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        if (flag5)
                                        {
                                            flag5 = false;
                                            _ = otherStringBuilder.AppendLine(value5);
                                        }
                                        continue;
                                    }
                                case CircleTool circle2 when circle2.ObjectType == CommonEnums.EShape.Circle:
                                    {
                                        CircleTool fourthEdge = circle2;
                                        fourthFirstUnitPoint = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                        empty3 = FormatStationaryTransition(fourthEdge, double_5);
                                        empty2 = FormatTransition(fourthEdge.ShapeParam.Bevel, double_9);
                                        Smethod8(ref otherStringBuilder, empty3);
                                        _ = otherStringBuilder.AppendLine(Smethod6(fourthFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                        UnitPoint thirdUnitPoint = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = FormatStationaryTransition(fourthEdge, double_5);
                                        empty2 = FormatEdgeTransition(fourthEdge, double_9);
                                        Smethod8(ref otherStringBuilder, empty3);
                                        _ = otherStringBuilder.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(fourthEdge.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + empty2);
                                        unitPoint = thirdUnitPoint;
                                        continue;
                                    }
                                case ArcTool arc2 when arc2.ObjectType == CommonEnums.EShape.Arc:
                                    {
                                        ArcTool arcTool2 = arc2;
                                        if (!Smethod7(arcTool2.ArcParam.StartPoint, unitPoint))
                                        {
                                            if (otherEdge == null && m == 0)
                                            {
                                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, num3);
                                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, num4);
                                                Smethod8(ref otherStringBuilder, empty3);
                                                _ = otherStringBuilder.AppendLine(Smethod6(arcTool2.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                                if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = otherStringBuilder.AppendLine(value8);
                                                }
                                            }
                                            else
                                            {
                                                if (otherEdge?.ShapeParam.Bevel is { IsTemp: false })
                                                {
                                                    double_4 = otherEdge.ShapeParam.Bevel.FeedRate;
                                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                    Smethod9(double_3, double_4, ref otherStringBuilder);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                empty3 = FormatStationaryTransition(otherEdge, num3);
                                                empty2 = FormatEdgeTransition(otherEdge, num4);
                                                Smethod8(ref otherStringBuilder, empty3);
                                                if (flag5 = Smethod20(otherEdge, middleLoopObjects, bool_))
                                                {
                                                    _ = otherStringBuilder.AppendLine(value4);
                                                }
                                                _ = otherStringBuilder.AppendLine(Smethod6(arcTool2.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                                if (flag5)
                                                {
                                                    _ = stringBuilder_.AppendLine(value5);
                                                }
                                                if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = otherStringBuilder.AppendLine(value8);
                                                }
                                            }
                                        }
                                        if (flag6)
                                        {
                                            flag6 = false;
                                            if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                                            {
                                                double_4 = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                                Smethod9(double_3, double_4, ref otherStringBuilder);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                            else
                                            {
                                                double_4 = num;
                                                Smethod9(double_3, double_4, ref otherStringBuilder);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                        }
                                        UnitPoint unitPoint_14 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = FormatStationaryTransition(arcTool2, double_5);
                                        empty2 = FormatEdgeTransition(arcTool2, double_9);
                                        Smethod8(ref otherStringBuilder, empty3);
                                        if (flag5 = Smethod20(arcTool2, middleLoopObjects, bool_))
                                        {
                                            _ = otherStringBuilder.AppendLine(value4);
                                        }
                                        _ = otherStringBuilder.AppendLine(Smethod6(arcTool2.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(arcTool2.ArcParam.CenterPoint, ref unitPoint_14) + ((arcTool2.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        if (flag5)
                                        {
                                            flag5 = false;
                                            _ = otherStringBuilder.AppendLine(value5);
                                        }
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] polylinePoints3 = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            for (int n = 0; n < polylinePoints3.Length - 1; n++)
                            {
                                if (Smethod7(polylinePoints3[n], unitPoint))
                                {
                                    continue;
                                }
                                if (n == 0)
                                {
                                    if (otherEdge == null)
                                    {
                                        empty3 = FormatStationaryTransition(otherLeadPoint.LeadInObject, num3);
                                        empty2 = FormatEdgeTransition(otherLeadPoint.LeadInObject, num4);
                                        Smethod8(ref otherStringBuilder, empty3);
                                    }
                                    else
                                    {
                                        if (otherEdge.ShapeParam.Bevel is { IsTemp: false })
                                        {
                                            double_4 = otherEdge.ShapeParam.Bevel.FeedRate;
                                            Smethod9(double_3, double_4, ref otherStringBuilder);
                                            if (double_4 > 0.0)
                                            {
                                                double_3 = double_4;
                                            }
                                        }
                                        else
                                        {
                                            double_4 = num;
                                            Smethod9(double_3, double_4, ref otherStringBuilder);
                                            if (double_4 > 0.0)
                                            {
                                                double_3 = double_4;
                                            }
                                        }
                                        empty3 = FormatStationaryTransition(otherEdge, num3);
                                        empty2 = FormatEdgeTransition(otherEdge, num4);
                                        Smethod8(ref otherStringBuilder, empty3);
                                        if (flag5 = Smethod20(otherEdge, middleLoopObjects, bool_))
                                        {
                                            _ = otherStringBuilder.AppendLine(value4);
                                        }
                                    }
                                }
                                else
                                {
                                    if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                                    {
                                        double_4 = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                        Smethod9(double_3, double_4, ref otherStringBuilder);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    else
                                    {
                                        double_4 = num;
                                        Smethod9(double_3, double_4, ref otherStringBuilder);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    empty3 = FormatStationaryTransition(fourthDrawObject, num3);
                                    empty2 = FormatTransition(fourthDrawObject.ShapeParam.Bevel, num4);
                                    Smethod8(ref otherStringBuilder, empty3);
                                    if (flag5 = Smethod20(fourthDrawObject, middleLoopObjects, bool_))
                                    {
                                        _ = otherStringBuilder.AppendLine(value4);
                                    }
                                }
                                _ = otherStringBuilder.AppendLine(Smethod6(polylinePoints3[n], ref unitPoint, ref double_, ref double_2) + empty2);
                                if (flag5)
                                {
                                    flag5 = false;
                                    _ = stringBuilder_.AppendLine(value5);
                                }
                            }
                            if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                            {
                                _ = otherStringBuilder.AppendLine(value8);
                            }
                            if (m != drawObjects.Count - 1 || Smethod7(polylinePoints3[^1], unitPoint))
                            {
                                continue;
                            }
                            if (fourthDrawObject.ShapeParam.Bevel != null && !fourthDrawObject.ShapeParam.Bevel.IsTemp)
                            {
                                double_4 = fourthDrawObject.ShapeParam.Bevel.FeedRate;
                                Smethod9(double_3, double_4, ref otherStringBuilder);
                                if (double_4 > 0.0)
                                {
                                    double_3 = double_4;
                                }
                            }
                            else
                            {
                                double_4 = num;
                                Smethod9(double_3, double_4, ref otherStringBuilder);
                                if (double_4 > 0.0)
                                {
                                    double_3 = double_4;
                                }
                            }
                            empty2 = FormatTransition(fourthDrawObject.ShapeParam.Bevel, double_9);
                            empty3 = FormatStationaryTransition(fourthDrawObject, double_5);
                            Smethod8(ref otherStringBuilder, empty3);
                            if (flag5 = Smethod20(fourthDrawObject, middleLoopObjects, bool_))
                            {
                                _ = otherStringBuilder.AppendLine(value4);
                            }
                            _ = otherStringBuilder.AppendLine(Smethod6(polylinePoints3[^1], ref unitPoint, ref double_, ref double_2) + empty2);
                            if (flag5)
                            {
                                flag5 = false;
                                _ = otherStringBuilder.AppendLine(value5);
                            }
                        }
                        if (otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                        {
                            _ = thirdStringBuilder.AppendLine("10");
                        }
                        else
                        {
                            UnitPoint unitPoint_16 = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LoPointOnShape : otherLeadPoint.LiloPointOnShape;
                            IBevel leadOutAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadOutObject);
                            double_5 = leadOutAxes.CAxisStartAngle;
                            double_9 = leadOutAxes.CAxisEndAngle;
                            if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                            {
                                if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                                {
                                    if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                    {
                                        if (!Smethod7(unitPoint_16, unitPoint))
                                        {
                                            empty2 = FormatTransition(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, double_5);
                                            _ = otherStringBuilder.AppendLine(Smethod6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint unitPoint_17 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = FormatStationaryTransition(otherLeadPoint.LeadOutObject, double_5);
                                        empty2 = FormatEdgeTransition(otherLeadPoint.LeadOutObject, double_9);
                                        Smethod8(ref otherStringBuilder, empty3);
                                        _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadOutArcCenterPoint, ref unitPoint_17) + "+" + empty2);
                                    }
                                }
                                else if (otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    empty3 = FormatStationaryTransition(otherLeadPoint.LeadOutObject, double_5);
                                    empty2 = FormatEdgeTransition(otherLeadPoint.LeadOutObject, double_9);
                                    Smethod8(ref otherStringBuilder, empty3);
                                    _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                            }
                            else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    if (!Smethod7(unitPoint_16, unitPoint))
                                    {
                                        empty2 = FormatTransition(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, double_5);
                                        _ = otherStringBuilder.AppendLine(Smethod6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_18 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty3 = FormatStationaryTransition(otherLeadPoint.LeadOutObject, double_5);
                                    empty2 = FormatEdgeTransition(otherLeadPoint.LeadOutObject, double_9);
                                    Smethod8(ref otherStringBuilder, empty3);
                                    _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadOutArcCenterPoint, ref unitPoint_18) + "+" + empty2);
                                }
                            }
                            else if (otherLeadPoint.LeadOutLength > 0.0)
                            {
                                empty3 = FormatStationaryTransition(otherLeadPoint.LeadOutObject, double_5);
                                empty2 = FormatEdgeTransition(otherLeadPoint.LeadOutObject, double_9);
                                Smethod8(ref otherStringBuilder, empty3);
                                _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                            _ = thirdStringBuilder.AppendLine("8");
                        }
                        Method9(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder_);
                    }
                }
                else
                {
                    double_4 = EssiHelper.RequireBevel(otherLeadPoint.DrawObjects[0]).FeedRate;
                    Smethod9(double_3, double_4, ref stringBuilder_);
                    if (double_4 > 0.0)
                    {
                        double_3 = double_4;
                    }
                    unitPoint = new UnitPoint(double_, double_2);
                    _ = stringBuilder.AppendLine("5");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = stringBuilder.AppendLine("78");
                    }
                    empty2 = FormatBevelAxes(new BevelVGroove(), double_5, bevelCuttingType);
                    _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                    IBevel? bevel2 = otherLeadPoint.LeadInLength == 0.0 ? otherLeadPoint.DrawObjects[0].ShapeParam.Bevel : otherLeadPoint.LeadInObject?.ShapeParam.Bevel;
                    if (bevel2 != null && otherLeadPoint.IsBevelPiercing)
                    {
                        double cAxisStartAngle3 = bevel2.CAxisStartAngle;
                        double num5 = (bevelCuttingType == BevelCuttingType.Top) ? bevel2.TopAngle : bevel2.BottomAngle;
                        string text5 = (cAxisStartAngle3 >= 0.0) ? ("+" + cAxisStartAngle3) : cAxisStartAngle3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                        string text6 = (num5 >= 0.0) ? ("+" + num5) : num5.ToString(System.Globalization.CultureInfo.CurrentCulture);
                        string value9 = "+0+0#" + text5 + text6.ToString();
                        _ = otherStringBuilder.AppendLine(value9);
                    }
                    _ = thirdStringBuilder.AppendLine("6");
                    Method9(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder_);
                    _ = otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = stringBuilder.AppendLine("77");
                    }

                    UnitPoint unitPoint_19 = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                    double num6;
                    double num7;
                    IBevel leadInAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadInObject);
                    double_5 = leadInAxes.CAxisStartAngle;
                    double double_10 = leadInAxes.CAxisEndAngle;
                    string empty4;
                    if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (Method14(otherLeadPoint.LeadInObject))
                            {
                                UnitPoint unitPoint_20 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, double_5, bevelCuttingType);
                                empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, double_10, bevelCuttingType);
                                Smethod8(ref otherStringBuilder, empty4);
                                _ = otherStringBuilder.AppendLine(Smethod6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadInArcCenterPoint, ref unitPoint_20) + "+" + empty2);
                            }
                        }
                        else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, double_5, bevelCuttingType);
                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, double_10, bevelCuttingType);
                            Smethod8(ref otherStringBuilder, empty4);
                            _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    else if (otherLeadPoint.IsLeadInAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        if (Method14(otherLeadPoint.LeadInObject))
                        {
                            UnitPoint unitPoint_21 = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, double_5, bevelCuttingType);
                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, double_10, bevelCuttingType);
                            Smethod8(ref otherStringBuilder, empty4);
                            _ = otherStringBuilder.AppendLine(Smethod6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadInArcCenterPoint, ref unitPoint_21) + "+" + empty2);
                        }
                    }
                    else if (!otherLeadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                    {
                        empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, double_5, bevelCuttingType);
                        empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, double_10, bevelCuttingType);
                        Smethod8(ref otherStringBuilder, empty4);
                        _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                    }
                    List<IDrawObject> drawObjects2 = otherLeadPoint.DrawObjects;
                    bool flag7;
                    bool bool_2 = true;
                    List<IDrawObject>? middleLoopObjects2 = LoopHelper.GetMiddleLoopObjects(drawObjects2);
                    if (middleLoopObjects2.IsNullOrEmpty())
                    {
                        bool_2 = false;
                    }
                    IDrawObject? drawObject8 = null;
                    for (int num8 = 0; num8 < drawObjects2.Count; num8++)
                    {
                        IDrawObject drawObject9 = drawObjects2[num8];
                        num6 = double_5;
                        num7 = double_10;
                        IBevel edgeAxes = EssiHelper.RequireBevel(drawObject9);
                        double_5 = edgeAxes.CAxisStartAngle;
                        double_10 = edgeAxes.CAxisEndAngle;
                        string value10 = string.Empty;
                        if (num8 > 0)
                        {
                            drawObject8 = drawObjects2[num8 - 1];
                            if (flag && drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                            {
                                if (drawObject9.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                {
                                    if (num8 + 1 < drawObjects2.Count && drawObject8.ObjectType == CommonEnums.EShape.Line)
                                    {
                                        if (drawObject9.ObjectType != CommonEnums.EShape.Line)
                                        {
                                            value10 = "78";
                                        }
                                        else
                                        {
                                            IDrawObject drawObject10 = drawObjects2[num8 + 1];
                                            if (drawObject10.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                                            {
                                                LineParameter lineParameter7 = (LineParameter)drawObject8.ShapeParam;
                                                LineParameter lineParameter8 = (LineParameter)drawObject9.ShapeParam;
                                                LineParameter lineParameter9 = (LineParameter)drawObject10.ShapeParam;
                                                if (!lineParameter8.Angle.EqualsInPrecision4(lineParameter7.Angle) && !lineParameter8.Angle.EqualsInPrecision4(lineParameter9.Angle))
                                                {
                                                    value10 = "78";
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    value10 = "77";
                                }
                            }
                        }
                        switch (drawObject9)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    CurveTool curveTool3 = curve3;
                                    if (!Smethod7(curveTool3.CurveParam.StartPoint, unitPoint))
                                    {
                                        if (drawObject8 == null && num8 == 0)
                                        {
                                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, num6, bevelCuttingType);
                                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, num7, bevelCuttingType);
                                            Smethod8(ref otherStringBuilder, empty4);
                                            _ = otherStringBuilder.AppendLine(Smethod6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(value10);
                                            }
                                        }
                                        else
                                        {
                                            empty4 = FormatStationaryBevel(drawObject8, num6, bevelCuttingType);
                                            empty2 = FormatEdgeBevel(drawObject8, num7, bevelCuttingType);
                                            Smethod8(ref otherStringBuilder, empty4);
                                            if (flag7 = Smethod20(drawObject8, middleLoopObjects2, bool_2))
                                            {
                                                _ = otherStringBuilder.AppendLine(value4);
                                            }
                                            _ = otherStringBuilder.AppendLine(Smethod6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (flag7)
                                            {
                                                _ = otherStringBuilder.AppendLine(value5);
                                            }
                                            if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(value10);
                                            }
                                        }
                                    }
                                    UnitPoint unitPoint_23 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = FormatStationaryBevel(curveTool3, double_5, bevelCuttingType);
                                    empty2 = FormatEdgeBevel(curveTool3, double_10, bevelCuttingType);
                                    Smethod8(ref otherStringBuilder, empty4);
                                    if (flag7 = Smethod20(curveTool3, middleLoopObjects2, bool_2))
                                    {
                                        _ = otherStringBuilder.AppendLine(value4);
                                    }
                                    _ = otherStringBuilder.AppendLine(Smethod6(curveTool3.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(curveTool3.CurveParam.CenterPoint, ref unitPoint_23) + ((curveTool3.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    if (flag7)
                                    {
                                        _ = otherStringBuilder.AppendLine(value5);
                                    }
                                    continue;
                                }
                            case CircleTool circle3 when circle3.ObjectType == CommonEnums.EShape.Circle:
                                {
                                    CircleTool circleTool3 = circle3;
                                    unitPoint_19 = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LiPointOnShape : otherLeadPoint.LiloPointOnShape;
                                    empty4 = FormatStationaryBevel(circleTool3, double_5, bevelCuttingType);
                                    empty2 = FormatBevelAxes(circleTool3.ShapeParam.Bevel, double_10, bevelCuttingType);
                                    Smethod8(ref otherStringBuilder, empty4);
                                    _ = otherStringBuilder.AppendLine(Smethod6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + empty2);
                                    UnitPoint fourthUnitPoint = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = FormatStationaryBevel(circleTool3, double_5, bevelCuttingType);
                                    empty2 = FormatEdgeBevel(circleTool3, double_10, bevelCuttingType);
                                    Smethod8(ref otherStringBuilder, empty4);
                                    _ = otherStringBuilder.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool3.CircleParam.CenterPoint, ref unitPoint) + ((otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + empty2);
                                    unitPoint = fourthUnitPoint;
                                    continue;
                                }
                            case ArcTool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc:
                                {
                                    ArcTool arcTool3 = arc3;
                                    if (!Smethod7(arcTool3.ArcParam.StartPoint, unitPoint))
                                    {
                                        if (drawObject8 == null && num8 == 0)
                                        {
                                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadInObject, num6, bevelCuttingType);
                                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadInObject, num7, bevelCuttingType);
                                            Smethod8(ref otherStringBuilder, empty4);
                                            _ = otherStringBuilder.AppendLine(Smethod6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(value10);
                                            }
                                        }
                                        else
                                        {
                                            empty4 = FormatStationaryBevel(drawObject8, num6, bevelCuttingType);
                                            empty2 = FormatEdgeBevel(drawObject8, num7, bevelCuttingType);
                                            Smethod8(ref otherStringBuilder, empty4);
                                            if (flag7 = Smethod20(drawObject8, middleLoopObjects2, bool_2))
                                            {
                                                _ = otherStringBuilder.AppendLine(value4);
                                            }
                                            _ = otherStringBuilder.AppendLine(Smethod6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (flag7)
                                            {
                                                _ = otherStringBuilder.AppendLine(value5);
                                            }
                                            if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = otherStringBuilder.AppendLine(value10);
                                            }
                                        }
                                    }
                                    UnitPoint unitPoint_22 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = FormatStationaryBevel(arcTool3, double_5, bevelCuttingType);
                                    empty2 = FormatEdgeBevel(arcTool3, double_10, bevelCuttingType);
                                    Smethod8(ref otherStringBuilder, empty4);
                                    if (flag7 = Smethod20(arcTool3, middleLoopObjects2, bool_2))
                                    {
                                        _ = otherStringBuilder.AppendLine(value4);
                                    }
                                    _ = otherStringBuilder.AppendLine(Smethod6(arcTool3.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(arcTool3.ArcParam.CenterPoint, ref unitPoint_22) + ((arcTool3.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    if (flag7)
                                    {
                                        _ = otherStringBuilder.AppendLine(value5);
                                    }
                                    continue;
                                }
                            default:
                                break;
                        }
                        UnitPoint[] polylinePoints4 = drawObject9.GetPolylinePoints(isAllPoints: true);
                        for (int num9 = 0; num9 < polylinePoints4.Length - 1; num9++)
                        {
                            if (Smethod7(polylinePoints4[num9], unitPoint))
                            {
                                continue;
                            }
                            if (drawObject8 == null && num8 == 0)
                            {
                                empty4 = FormatStationaryBevel(drawObject9, num6, bevelCuttingType);
                                empty2 = FormatBevelAxes(drawObject9.ShapeParam.Bevel, num7, bevelCuttingType);
                                Smethod8(ref otherStringBuilder, empty4);
                                if (flag7 = Smethod20(drawObject8, middleLoopObjects2, bool_2))
                                {
                                    _ = otherStringBuilder.AppendLine(value4);
                                }
                                _ = otherStringBuilder.AppendLine(Smethod6(polylinePoints4[num9], ref unitPoint, ref double_, ref double_2) + empty2);
                                if (flag7)
                                {
                                    _ = otherStringBuilder.AppendLine(value5);
                                }
                            }
                            else
                            {
                                empty4 = FormatStationaryBevel(drawObject8, num6, bevelCuttingType);
                                empty2 = FormatBevelAxes(drawObject8?.ShapeParam.Bevel, num7, bevelCuttingType);
                                Smethod8(ref otherStringBuilder, empty4);
                                if (flag7 = Smethod20(drawObject8, middleLoopObjects2, bool_2))
                                {
                                    _ = otherStringBuilder.AppendLine(value4);
                                }
                                _ = otherStringBuilder.AppendLine(Smethod6(polylinePoints4[num9], ref unitPoint, ref double_, ref double_2) + empty2);
                                if (flag7)
                                {
                                    _ = otherStringBuilder.AppendLine(value5);
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                        {
                            _ = otherStringBuilder.AppendLine(value10);
                        }
                        if (num8 == drawObjects2.Count - 1 && !Smethod7(polylinePoints4[^1], unitPoint))
                        {
                            empty2 = FormatBevelAxes(drawObject9.ShapeParam.Bevel, double_10, bevelCuttingType);
                            empty4 = FormatStationaryBevel(drawObject9, double_5, bevelCuttingType);
                            Smethod8(ref otherStringBuilder, empty4);
                            if (flag7 = Smethod20(drawObject9, middleLoopObjects2, bool_2))
                            {
                                _ = otherStringBuilder.AppendLine(value4);
                            }
                            _ = otherStringBuilder.AppendLine(Smethod6(polylinePoints4[^1], ref unitPoint, ref double_, ref double_2) + empty2);
                            if (flag7)
                            {
                                _ = otherStringBuilder.AppendLine(value5);
                            }
                        }
                    }
                    if (otherLeadPoint.OperationMode == CommonEnums.EOperationMode.Marking)
                    {
                        _ = thirdStringBuilder.AppendLine("10");
                    }
                    else
                    {
                        UnitPoint unitPoint_24 = otherLeadPoint.IsLiloPointOnShapeDifferent ? otherLeadPoint.LoPointOnShape : otherLeadPoint.LiloPointOnShape;
                        IBevel leadOutAxes = EssiHelper.RequireBevel(otherLeadPoint.LeadOutObject);
                        double_5 = leadOutAxes.CAxisStartAngle;
                        double_10 = leadOutAxes.CAxisEndAngle;
                        if (otherLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                            {
                                if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                                {
                                    if (!Smethod7(unitPoint_24, unitPoint))
                                    {
                                        empty2 = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, double_5, bevelCuttingType);
                                        _ = otherStringBuilder.AppendLine(Smethod6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_25 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = FormatStationaryBevel(otherLeadPoint.LeadOutObject, double_5, bevelCuttingType);
                                    empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, double_10, bevelCuttingType);
                                    Smethod8(ref otherStringBuilder, empty4);
                                    _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadOutArcCenterPoint, ref unitPoint_25) + "+" + empty2);
                                }
                            }
                            else if (otherLeadPoint.LeadOutLength > 0.0)
                            {
                                empty4 = FormatStationaryBevel(otherLeadPoint.LeadOutObject, double_5, bevelCuttingType);
                                empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, double_10, bevelCuttingType);
                                Smethod8(ref otherStringBuilder, empty4);
                                _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (otherLeadPoint.IsLeadOutAsArcSelected && otherLeadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (otherLeadPoint.LeadOutRadius > 0.0 && otherLeadPoint.LeadOutLength > 0.0)
                            {
                                if (!Smethod7(unitPoint_24, unitPoint))
                                {
                                    empty2 = FormatBevelAxes(otherLeadPoint.RequireLeadOutObject().ShapeParam.Bevel, double_5, bevelCuttingType);
                                    _ = otherStringBuilder.AppendLine(Smethod6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_26 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty4 = FormatStationaryBevel(otherLeadPoint.LeadOutObject, double_5, bevelCuttingType);
                                empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, double_10, bevelCuttingType);
                                Smethod8(ref otherStringBuilder, empty4);
                                _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(otherLeadPoint.LeadOutArcCenterPoint, ref unitPoint_26) + "+" + empty2);
                            }
                        }
                        else if (otherLeadPoint.LeadOutLength > 0.0)
                        {
                            empty4 = FormatStationaryBevel(otherLeadPoint.LeadOutObject, double_5, bevelCuttingType);
                            empty2 = FormatEdgeBevel(otherLeadPoint.LeadOutObject, double_10, bevelCuttingType);
                            Smethod8(ref otherStringBuilder, empty4);
                            _ = otherStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                        _ = thirdStringBuilder.AppendLine("8");
                    }
                    Method9(stringBuilder, otherStringBuilder, thirdStringBuilder, stringBuilder_);
                }
                leadPoint = otherLeadPoint;
            }
            Method10(fileName, stringBuilder_);
        }

        private void Method7(string fileName)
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
            string value2 = string.Empty;
            string value3 = string.Empty;
            if (configuration.MaterialId > 0)
            {
                value = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                value2 = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                value3 = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string empty = configuration.CuttingOffset.ToString(System.Globalization.CultureInfo.CurrentCulture);
            _ = stringBuilder.AppendLine("3");
            _ = stringBuilder.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = stringBuilder.AppendFormat(System.Globalization.CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(value);
            _ = stringBuilder.AppendLine(value2);
            _ = stringBuilder.AppendLine(value3);
            _ = stringBuilder.AppendLine(empty);
            if (Workspace.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder.AppendLine("Repeat by " + Workspace.CurrentSheetReplicateCount + " times");
            }
            _ = stringBuilder.AppendLine("4");
            UnitPoint unitPoint_ = new()
            {
                X = 0.0,
                Y = 0.0
            };
            UnitPoint unitPoint = new()
            {
                X = 0.0,
                Y = 0.0
            };
            double double_ = 0.0;
            double double_2 = 0.0;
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
                    unitPoint = new UnitPoint(double_, double_2);
                    _ = firstStringBuilder.AppendLine("5");
                    _ = secondStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                    _ = thirdStringBuilder.AppendLine("6");
                    Method9(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
                    _ = firstStringBuilder.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!Smethod3(polylinePoints[j], unitPoint))
                        {
                            _ = secondStringBuilder.AppendLine(Smethod6(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
                        }
                    }
                    if (!Smethod7(otherLeadPoint.LeadOutPoint, unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(Smethod6(otherLeadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
                    }
                    _ = thirdStringBuilder.AppendLine("8");
                    Method9(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
                    continue;
                }
                _ = leadPoint.OriginalDrawObject;
                unitPoint = new UnitPoint(double_, double_2);
                _ = firstStringBuilder.AppendLine("5");
                _ = secondStringBuilder.AppendLine(Smethod6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                _ = thirdStringBuilder.AppendLine("6");
                Method9(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
                _ = leadPoint.OperationMode == CommonEnums.EOperationMode.Marking
                    ? firstStringBuilder.AppendLine("9")
                    : firstStringBuilder.AppendLine("7");
                UnitPoint firstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                    {
                        if (Method14(leadPoint.LeadInObject))
                        {
                            UnitPoint secondUnitPoint = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            _ = secondStringBuilder.AppendLine(Smethod6(firstUnitPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadInArcCenterPoint, ref secondUnitPoint) + "+" + empty2);
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(Smethod6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                    }
                }
                else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                {
                    if (Method14(leadPoint.LeadInObject))
                    {
                        UnitPoint otherSecondUnitPoint = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = secondStringBuilder.AppendLine(Smethod6(firstUnitPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadInArcCenterPoint, ref otherSecondUnitPoint) + "+" + empty2);
                    }
                }
                else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                {
                    _ = secondStringBuilder.AppendLine(Smethod6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                }
                List<IDrawObject> list_ = leadPoint.DrawObjects;
                ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
                for (int k = 0; k < list_.Count; k++)
                {
                    IDrawObject drawObject = list_[k];
                    if (k > 0)
                    {
                        _ = list_[k - 1];
                    }
                    switch (drawObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                if (!Smethod7(curveTool.CurveParam.StartPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(Smethod6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint thirdSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(Smethod6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(curveTool.CurveParam.CenterPoint, ref thirdSecondUnitPoint) + ((curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint otherFirstUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                if (!Smethod7(otherFirstUnitPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(Smethod6(otherFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint otherUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW) ? "-" : "+") + empty2);
                                unitPoint = otherUnitPoint;
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!Smethod7(arcTool.ArcParam.StartPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(Smethod6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint fourthSecondUnitPoint = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(Smethod6(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(arcTool.ArcParam.CenterPoint, ref fourthSecondUnitPoint) + ((arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCW) ? "-" : "+") + empty2);
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < polylinePoints2.Length - 1; l++)
                    {
                        if (!Smethod7(polylinePoints2[l], unitPoint))
                        {
                            _ = secondStringBuilder.AppendLine(Smethod6(polylinePoints2[l], ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    if (k == list_.Count - 1 && !Smethod7(polylinePoints2[^1], unitPoint))
                    {
                        _ = secondStringBuilder.AppendLine(Smethod6(polylinePoints2[^1], ref unitPoint, ref double_, ref double_2) + empty2);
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
                                    if (!Smethod7(thirdFirstUnitPoint, unitPoint))
                                    {
                                        _ = secondStringBuilder.AppendLine(Smethod6(thirdFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_9 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    _ = secondStringBuilder.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                _ = secondStringBuilder.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.EOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!Smethod7(thirdFirstUnitPoint, unitPoint))
                                {
                                    _ = secondStringBuilder.AppendLine(Smethod6(thirdFirstUnitPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_10 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = secondStringBuilder.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            _ = secondStringBuilder.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    _ = thirdStringBuilder.AppendLine("8");
                }
                Method9(firstStringBuilder, secondStringBuilder, thirdStringBuilder, stringBuilder);
            }
            Method10(fileName, stringBuilder);
        }

        private static void Method9(StringBuilder firstStringBuilder, StringBuilder secondStringBuilder, StringBuilder thirdStringBuilder, StringBuilder fourthStringBuilder)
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

        private static void Method10(string fileName, StringBuilder stringBuilder)
        {
            if (string.IsNullOrEmpty(fileName) || stringBuilder.IsNullOrEmpty())
            {
                return;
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

        private static void Smethod9(double double_0, double double_1, ref StringBuilder stringBuilder)
        {
            if (double_1 != double_0 && !(double_1 < 1.0))
            {
                _ = stringBuilder.AppendLine("39");
                _ = stringBuilder.AppendLine(double_1.ToString(System.Globalization.CultureInfo.CurrentCulture));
            }
        }

        private static string FormatEdgeBevel(IDrawObject? edge, double azimuth, BevelCuttingType cut)
        {
            return FormatBevelAxes(edge?.ShapeParam.Bevel, azimuth, cut);
        }

        private static string FormatBevelAxes(IBevel? bevel, double azimuth, BevelCuttingType cut)
        {
            return EssiHelper.FormatBevel(bevel, azimuth, cut, string_0);
        }

        private static string FormatStationaryBevel(IDrawObject? edge, double azimuth, BevelCuttingType cut)
        {
            return EssiHelper.FormatStationaryBevel(edge?.ShapeParam.Bevel, azimuth, cut, string_0);
        }

        private static string FormatStationaryTransition(IDrawObject? edge, double azimuth)
        {
            return EssiHelper.FormatStationaryTransition(edge?.ShapeParam.Bevel, azimuth, string_0, includeZeroTilt: false);
        }

        private static string FormatEdgeTransition(IDrawObject? edge, double azimuth)
        {
            return FormatTransition(edge?.ShapeParam.Bevel, azimuth);
        }

        private static string FormatTransition(IBevel? bevel, double azimuth)
        {
            return EssiHelper.FormatTransition(bevel, azimuth, string_0);
        }

        private static bool Smethod20(IDrawObject? drawObject, List<IDrawObject>? drawObjects, bool bool_5)
        {
            return bool_5 && drawObject != null && drawObjects != null && drawObjects.Contains(drawObject);
        }

        private static bool Method14(IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return false;
            }
            double num = ShapeHelper.GetShapeLength(drawObject);
            return num != -1.0 && !num.EqualsInPrecision4(0.0);
        }

        private bool Method15()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return false;
            }
            List<CAMShapeTool> currentCamShapes = wPFCamCanvas.GetCurrentCamShapes();
            if (currentCamShapes == null)
            {
                return false;
            }
            int num = 0;
            while (true)
            {
                if (num < currentCamShapes.Count)
                {
                    CAMShapeTool cAMShapeTool = currentCamShapes[num];
                    if (cAMShapeTool != null && BevelShapeHelper.HasAnyBevelCloseShape(cAMShapeTool))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return false;
            }
            return true;
        }

    }
}
