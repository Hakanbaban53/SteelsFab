using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class GenerateESSICommand : BaseCommand
    {
        private CamCanvas camCanvas;

        private static string string_0 = string.Empty;

        [field: CompilerGenerated]
        public string ExportDirectory
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string ExportFileNameOnly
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

        [field: CompilerGenerated]
        public bool ExportEssiOnly
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DisableMouseMove();
            camCanvas = (CamCanvas)CurrentCanvas;
            if (camCanvas.ToolPath.Count < 2)
            {
                Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
                _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            else
            {
                if (!ExportHelper.IsValidToExport(camCanvas))
                {
                    return;
                }
                if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME"), StringComparison.Ordinal))
                {
                    string text = Path.GetExtension(camCanvas.FileName).ToUpperInvariant();
                    if (text == camCanvas.GetUIMessage("ESSI_FILE_EXT"))
                    {
                        Method3();
                    }
                }
                else if (ExportEssiOnly)
                {
                    method_1();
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
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            Configuration configuration = Configuration.GetConfiguration();
            string fileNamePrefix = configuration.PdfExportSettings.FileNamePrefix;
            int fileCounter = configuration.PdfExportSettings.FileCounter;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.ESSI);
            bool flag = fileNameSuggestion.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals(ExportFileNameOnly.Trim().ToUpper(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal);
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            StockHelper.UpdateSheetStock(camCanvas, bool0: false);
            List<string> list = Method2(exportDirectory, exportFileNameOnly);
            camCanvas.DataModel.RemoveSelectedObjects();
            CamCanvas.SetFitToScreen();
            string name = camCanvas.SelectedPanel.Name;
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
            bool reportSaved = ReportHelper.CreateSheetReport(name, string_, camCanvas, list, configuration.PdfExportSettings, configuration.ExcelExportSettings);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage(reportSaved ? "FILES_SAVED" : "MPG_SAVED_PDF_FAILED"),
                string.Empty, MessageBoxButtons.Ok, reportSaved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void method_1()
        {
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            _ = Configuration.GetConfiguration();
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            StockHelper.UpdateSheetStock(camCanvas, bool0: false);
            _ = Method2(exportDirectory, exportFileNameOnly);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private List<string> Method2(string string_3, string string_4)
        {
            Configuration configuration_0 = Configuration.GetConfiguration();
            camCanvas.SaveShapesToMultiSheetDirectory();
            configuration_0.RoundESSI = false;
            string string_5 = configuration_0.PdfExportSettings.FileNamePrefix;
            int int_0 = configuration_0.PdfExportSettings.FileCounter;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration_0, CommonEnums.FileExtension.ESSI);
            bool bool_0 = fileNameSuggestion.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals(string_4.Trim().ToUpper(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal);
            string[] string_6 = new string[camCanvas.MultiSheetFileNames.Count];
            SheetHelper.ExecuteOnSheetsInSquence(camCanvas, (wpfcamCanvas_0, sheetInfo_0, num, flag) =>
            {
                wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
                wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
                camCanvas.RebuildCanvasGeometry();
                string text = Path.Combine(string_3, $"{string_4}.mpg");
                if (bool_0)
                {
                    int_0++;
                    text = Path.Combine(string_3, $"{string_5}{int_0}.mpg".Trim()).Trim();
                }
                else if (flag)
                {
                    string arg = (num + 1).ToString(System.Globalization.CultureInfo.CurrentCulture);
                    text = Path.Combine(string_3, $"{string_4}-{arg}.mpg");
                }
                else
                {
                    text = Path.Combine(string_3, $"{string_4}.mpg");
                }
                if (configuration_0.RoundESSI)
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
                wpfcamCanvas_0.DataModel.ActiveLayer.AddObject([.. sheetInfo_0.ActiveLayer.Objects]);
                wpfcamCanvas_0.DataModel.InformerLayer.AddObject([.. sheetInfo_0.InformerLayer.Objects]);
                wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
                wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
                camCanvas.RebuildCanvasGeometry();
            }, bool0: true);
            if (bool_0 && configuration_0.PdfExportSettings.FileCounter == int_0)
            {
                configuration_0.PdfExportSettings.FileCounter++;
            }
            else
            {
                configuration_0.PdfExportSettings.FileCounter = int_0;
            }
            Configuration.Save(configuration_0);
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

        private void Method4(string string_3)
        {
            GenerateESSICommand generateESSICommand = new()
            {
                CurrentCanvas = camCanvas
            };
            generateESSICommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string_3);
        }

        private void Method5(string string_3)
        {
            GenerateESSICommand generateESSICommand = new()
            {
                CurrentCanvas = camCanvas
            };
            generateESSICommand.GenerateEssiCodeAsPerV6OrV7(string_3);
        }

        public void GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string string3)
        {
            camCanvas ??= (CamCanvas)CurrentCanvas;
            if (camCanvas.ToolPath.Count <= 0 || camCanvas.CurrentSheetReplicateCount == 0)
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
            if (camCanvas.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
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
            IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
            for (int i = 0; i < leadPointsForExport.Count; i++)
            {
                LeadPoint leadPoint = leadPointsForExport[i];
                if (leadPoint.DrawObjects == null || leadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                if (leadPoint is RemnantLeadPoint)
                {
                    LeadPoint leadPoint2 = leadPoint;
                    RemnantTool remnantTool = (RemnantTool)leadPoint2.DrawObjects.First();
                    _ = stringBuilder.AppendLine("5");
                    unitPoint = new UnitPoint(double_, double_2);
                    _ = stringBuilder.AppendLine(Smethod0(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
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
                    _ = stringBuilder.AppendLine(Smethod0(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
                    _ = stringBuilder.AppendLine("8");
                    continue;
                }
                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
                _ = stringBuilder.AppendLine("5");
                unitPoint = new UnitPoint(double_, double_2);
                _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                _ = stringBuilder.AppendLine("6");
                _ = leadPoint.OperationMode == CommonEnums.eOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                    {
                        UnitPoint unitPoint_2 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                        UnitPoint unitPoint_3 = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = stringBuilder.AppendLine(Smethod0(unitPoint_2, ref unitPoint, ref double_, ref double_2) + Smethod1(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + "+");
                    }
                    else
                    {
                        _ = stringBuilder.AppendLine(Smethod0(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                    }
                }
                else
                {
                    UnitPoint unitPoint_4 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                    {
                        UnitPoint unitPoint_5 = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = stringBuilder.AppendLine(Smethod0(unitPoint_4, ref unitPoint, ref double_, ref double_2) + Smethod1(leadPoint.LeadInArcCenterPoint, ref unitPoint_5) + "+");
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
                        case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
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
                                    UnitPoint unitPoint_9 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    _ = stringBuilder.AppendLine(Smethod0(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod1(curveTool.CurveParam.CenterPoint, ref unitPoint_9) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+"));
                                }
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint unitPoint_7 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                _ = stringBuilder.AppendLine(Smethod0(unitPoint_7, ref unitPoint, ref double_, ref double_2));
                                UnitPoint unitPoint_8 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder.AppendLine(Smethod1(unitPoint_, ref unitPoint_) + Smethod1(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+"));
                                unitPoint = Smethod2(unitPoint_8);
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!Smethod3(arcTool.ArcParam.StartPoint, unitPoint))
                                {
                                    _ = stringBuilder.AppendLine(Smethod0(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2));
                                }
                                UnitPoint unitPoint_6 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder.AppendLine(Smethod0(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod1(arcTool.ArcParam.CenterPoint, ref unitPoint_6) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+"));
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
                if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
                {
                    _ = stringBuilder.AppendLine("10");
                    continue;
                }
                if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                    {
                        UnitPoint unitPoint_10 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                        if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                        {
                            if (!Smethod3(unitPoint_10, unitPoint))
                            {
                                _ = stringBuilder.AppendLine(Smethod0(unitPoint_10, ref unitPoint, ref double_, ref double_2));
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
                else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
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
            using Stream stream = new FileStream(string3, FileMode.Create);
            if (File.Exists(string3))
            {
                using StreamWriter streamWriter = new(stream);
                streamWriter.Write(stringBuilder.ToString());
                streamWriter.Close();
            }
            stream.Close();
        }

        private static string Smethod0(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, ref double double_0, ref double double_1)
        {
            UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
            unitPoint_2 = unitPoint_1;
            double num = unitPoint.XWhole.Round(1);
            double num2 = unitPoint.YWhole.Round(1);
            double num3 = num * 10.0;
            double num4 = num2 * 10.0;
            double_0 += num;
            double_1 += num2;
            return ((num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture)) + ((num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture));
        }

        private static string Smethod1(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2)
        {
            UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
            unitPoint_2 = Smethod2(unitPoint_1);
            double num = unitPoint.XWhole.Round(1);
            double num2 = unitPoint.YWhole.Round(1);
            double num3 = num * 10.0;
            double num4 = num2 * 10.0;
            return ((num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture)) + ((num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture));
        }

        private static UnitPoint Smethod2(UnitPoint unitPoint_1)
        {
            return new UnitPoint(Math.Round(unitPoint_1.X, 1), Math.Round(unitPoint_1.Y, 1));
        }

        private static bool Smethod3(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
            double num = Smethod4(unitPoint.X);
            double num2 = Smethod4(unitPoint.Y);
            return num == 0.0 && num2 == 0.0;
        }

        private static double Smethod4(double double_0)
        {
            return Math.Round(double_0, 1) * 10.0;
        }

        private static string Smethod5(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2)
        {
            UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
            unitPoint_2 = unitPoint_1;
            double x = unitPoint.X;
            double y = unitPoint.Y;
            double num = x * 10.0;
            double num2 = y * 10.0;
            string text = num.DecimalPlaceNoRounding(5);
            string text2 = num2.DecimalPlaceNoRounding(5);
            return ((num >= 0.0) ? ("+" + text) : text) + ((num2 >= 0.0) ? ("+" + text2) : text2);
        }

        private static string Smethod6(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, ref double double_0, ref double double_1)
        {
            UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
            unitPoint_2 = unitPoint_1;
            double x = unitPoint.X;
            double y = unitPoint.Y;
            double num = x * 10.0;
            double num2 = y * 10.0;
            double_0 += x;
            double_1 += y;
            string text = num.DecimalPlaceNoRounding(5);
            string text2 = num2.DecimalPlaceNoRounding(5);
            return ((num >= 0.0) ? ("+" + text) : text) + ((num2 >= 0.0) ? ("+" + text2) : text2);
        }

        private static bool Smethod7(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return unitPoint_1.EqualsInPrecision(unitPoint_2, CommonConstants.EssiPrecision);
        }

        private static void Smethod8(ref StringBuilder stringBuilder_0, string string_3)
        {
            if (!string.IsNullOrEmpty(string_3) && !string.IsNullOrWhiteSpace(string_3))
            {
                _ = stringBuilder_0.AppendLine(string_3);
            }
        }

        public void GenerateEssiCodeAsPerV6OrV7(string string3)
        {
            if (Method15())
            {
                Method6(string3);
            }
            else
            {
                Method7(string3);
            }
        }

        private void Method6(string string_3)
        {
            camCanvas ??= (CamCanvas)CurrentCanvas;
            if (camCanvas.ToolPath.Count <= 0 || camCanvas.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder stringBuilder_ = new();
            StringBuilder stringBuilder = new();
            StringBuilder stringBuilder_2 = new();
            StringBuilder stringBuilder2 = new();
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
            if (camCanvas.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder_.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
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
            if (dataSet == null || dataSet.Tables.Count == 0)
            {
                return;
            }
            double num = dataSet.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
            double double_3 = -1.0;
            double double_4 = num;
            IReadOnlyList<LeadPoint> list = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
            if (list != null && list.Count > 0)
            {
                Smethod9(double_3, double_4, ref stringBuilder_);
            }
            LeadPoint? leadPoint = null;
            for (int i = 0; i < list.Count; i++)
            {
                LeadPoint leadPoint2 = list[i];
                if (leadPoint2.DrawObjects.IsNullOrEmpty())
                {
                    continue;
                }

                double double_5 = 0.0;
                if (leadPoint2.CamShape != null)
                {
                    _ = stringBuilder_.AppendLine("3");
                    _ = stringBuilder_.AppendLine(leadPoint2.CamShape.Id);
                    _ = stringBuilder_.AppendLine("4");
                }
                BevelCuttingType bevelCuttingType = leadPoint2.Type;
                string empty2;
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    if (leadPoint2 is RemnantLeadPoint)
                    {
                        LeadPoint leadPoint3 = leadPoint2;
                        RemnantTool remnantTool = (RemnantTool)leadPoint3.DrawObjects.First();
                        unitPoint = new UnitPoint(double_, double_2);
                        _ = stringBuilder.AppendLine("5");
                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint3.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                        _ = stringBuilder2.AppendLine("6");
                        Method9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                        _ = stringBuilder.AppendLine("7");
                        UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                        for (int j = 0; j < polylinePoints.Length; j++)
                        {
                            if (!Smethod3(polylinePoints[j], unitPoint))
                            {
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
                            }
                        }
                        if (!Smethod7(leadPoint3.LeadOutPoint, unitPoint))
                        {
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint3.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
                        }
                        _ = stringBuilder2.AppendLine("8");
                        Method9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                        continue;
                    }
                    bool flag2 = false;
                    CloseShapeTool? closeShapeTool = leadPoint2.OriginalDrawObject as CloseShapeTool;
                    if (closeShapeTool.IsOuterShape)
                    {
                        flag2 = LeadPoint.Smethod5(leadPoint2.DrawObjects);
                    }
                    if (!flag2)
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
                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                        _ = stringBuilder2.AppendLine("6");
                        Method9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                        _ = leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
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
                                if (leadPoint2.LeadInObject != null && leadPoint2.LeadInObject.ShapeParam.Bevel != null)
                                {
                                    double cAxisStartAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                                    _ = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
                                    text2 = Smethod12(leadPoint2.LeadInObject, cAxisStartAngle, bevelCuttingType);
                                    if (string.IsNullOrEmpty(text2))
                                    {
                                        text2 = text;
                                    }
                                }
                                Smethod8(ref stringBuilder_2, text2);
                            }
                        }
                        UnitPoint unitPoint_2 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                        BevelCuttingType bevelCuttingType_ = BevelCuttingType.Side;
                        double double_6 = 0.0;
                        IDrawObject? leadInObject = leadPoint2.LeadInObject;
                        IDrawObject? drawObject2 = null;
                        BevelCuttingType bevelCuttingType_2 = BevelCuttingType.Side;
                        double double_7 = 0.0;
                        if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                            {
                                if (Method14(leadPoint2.LeadInObject))
                                {
                                    UnitPoint unitPoint_3 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty2 = Smethod13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
                                    _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_3) + "+" + empty2);
                                }
                            }
                            else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
                            {
                                empty2 = Smethod13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (Method14(leadPoint2.LeadInObject))
                            {
                                UnitPoint unitPoint_4 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty2 = Smethod13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
                                _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_4) + "+" + empty2);
                            }
                        }
                        else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty2 = Smethod13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                        List<IDrawObject> list_ = leadPoint2.DrawObjects;
                        ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
                        double double_8 = 0.0;
                        if (leadPoint2.LeadInObject.ShapeParam.Bevel != null)
                        {
                            double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                            double_8 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
                        }
                        if (leadPoint2 is MicroJointLeadPoint)
                        {
                            _ = (leadPoint2.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                        }
                        if (leadPoint2 is LastCutEdgeLeadPoint)
                        {
                            _ = (leadPoint2.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                        }
                        bool flag4 = false;
                        for (int k = 0; k < list_.Count; k++)
                        {
                            IDrawObject drawObject3 = list_[k];
                            string value6 = string.Empty;
                            bevelCuttingType = BevelCuttingType.Side;
                            if (k > 0)
                            {
                                drawObject2 = list_[k - 1];
                                bevelCuttingType_2 = BevelCuttingType.Side;
                                double_7 = 0.0;
                                if (flag && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                {
                                    if (drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                    {
                                        if (k + 1 < list_.Count && drawObject2.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            if (drawObject3.ObjectType != CommonEnums.eShape.Line)
                                            {
                                                value6 = "78";
                                            }
                                            else
                                            {
                                                IDrawObject drawObject4 = list_[k + 1];
                                                if (drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                                {
                                                    LineParameter? lineParameter = drawObject2.ShapeParam as LineParameter;
                                                    LineParameter? lineParameter2 = drawObject3.ShapeParam as LineParameter;
                                                    LineParameter? lineParameter3 = drawObject4.ShapeParam as LineParameter;
                                                    if (!lineParameter2.Angle.EqualsInPrecision4(lineParameter.Angle) && !lineParameter2.Angle.EqualsInPrecision4(lineParameter3.Angle))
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
                                if (drawObject2 != null && drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    flag4 = true;
                                }
                                else
                                {
                                    flag4 = false;
                                    if (drawObject3.ShapeParam.Bevel != null)
                                    {
                                        double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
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
                            switch (drawObject3)
                            {
                                case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                                    {
                                        CurveTool curveTool = curve;
                                        if (!Smethod7(curveTool.CurveParam.StartPoint, unitPoint))
                                        {
                                            empty2 = Smethod13(curveTool.CurveParam.StartPoint, unitPoint, drawObject2, ref double_7, bevelCuttingType_2);
                                            _ = stringBuilder_2.AppendLine(Smethod6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (flag4)
                                            {
                                                flag4 = false;
                                                if (drawObject3.ShapeParam.Bevel != null)
                                                {
                                                    double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
                                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value6);
                                            }
                                        }
                                        UnitPoint unitPoint_7 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = Smethod10(curveTool, double_8, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        continue;
                                    }
                                case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                                    {
                                        CircleTool circleTool = circle;
                                        UnitPoint unitPoint_6 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                                        if (!Smethod7(unitPoint_6, unitPoint))
                                        {
                                            empty2 = Smethod14(circleTool.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                            _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_6, ref unitPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint unitPoint2 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = Smethod13(unitPoint2, unitPoint2, circleTool, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
                                        unitPoint = unitPoint2;
                                        continue;
                                    }
                                case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                                    {
                                        ArcTool arcTool = arc;
                                        if (!Smethod7(arcTool.ArcParam.StartPoint, unitPoint))
                                        {
                                            empty2 = Smethod13(arcTool.ArcParam.StartPoint, unitPoint, drawObject2, ref double_7, bevelCuttingType_2);
                                            _ = stringBuilder_2.AppendLine(Smethod6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (flag4)
                                            {
                                                flag4 = false;
                                                if (drawObject3.ShapeParam.Bevel != null)
                                                {
                                                    double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
                                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value6);
                                            }
                                        }
                                        UnitPoint unitPoint_5 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = Smethod10(arcTool, double_8, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (Smethod7(polylinePoints2[l], unitPoint))
                                {
                                    continue;
                                }
                                empty2 = l == 0 && drawObject2 != null
                                    ? Smethod14(drawObject2.ShapeParam.Bevel, ref double_7, bevelCuttingType_2)
                                    : (l <= 0) ? string_0 : Smethod14(drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints2[l], ref unitPoint, ref double_, ref double_2) + empty2);
                                if (!flag4)
                                {
                                    continue;
                                }
                                flag4 = false;
                                if (drawObject3.ShapeParam.Bevel != null)
                                {
                                    double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                    if (double_4 > 0.0)
                                    {
                                        double_3 = double_4;
                                    }
                                }
                                else
                                {
                                    double_4 = num;
                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                    if (double_4 > 0.0)
                                    {
                                        double_3 = double_4;
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
                            {
                                _ = stringBuilder_2.AppendLine(value6);
                            }
                            if (k == list_.Count - 1 && !Smethod7(polylinePoints2[^1], unitPoint))
                            {
                                if (drawObject3.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
                                {
                                    bevelCuttingType = (drawObject3.ShapeParam.Bevel.TopHeight > 0.0) ? BevelCuttingType.Top : BevelCuttingType.Bottom;
                                    double_5 = drawObject3.ShapeParam.Bevel.CAxisEndAngle;
                                }
                                empty2 = Smethod14(drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints2[^1], ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
                        {
                            _ = stringBuilder2.AppendLine("10");
                        }
                        else
                        {
                            if (leadPoint2 is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                            {
                                UnitPoint unitPoint_8 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape;
                                if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                                {
                                    if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                                    {
                                        if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                        {
                                            if (!Smethod7(unitPoint_8, unitPoint))
                                            {
                                                empty2 = Smethod14(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                                _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
                                            }
                                            UnitPoint unitPoint_9 = new()
                                            {
                                                X = unitPoint.XWhole,
                                                Y = unitPoint.YWhole
                                            };
                                            empty2 = Smethod13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
                                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
                                        }
                                    }
                                    else if (leadPoint2.LeadOutLength > 0.0)
                                    {
                                        empty2 = Smethod13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                    }
                                }
                                else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                                {
                                    if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                    {
                                        if (!Smethod7(unitPoint_8, unitPoint))
                                        {
                                            empty2 = Smethod14(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                            _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint unitPoint_10 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty2 = Smethod13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
                                    }
                                }
                                else if (leadPoint2.LeadOutLength > 0.0)
                                {
                                    empty2 = Smethod13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
                                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                            }
                            _ = stringBuilder2.AppendLine("8");
                        }
                        Method9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                    }
                    else
                    {
                        if (leadPoint2.LeadInObject.ShapeParam.Bevel != null && !leadPoint2.LeadInObject.ShapeParam.Bevel.IsTemp)
                        {
                            double_4 = leadPoint2.LeadInObject.ShapeParam.Bevel.FeedRate;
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
                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                        IBevel? bevel = (leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel;
                        if (bevel != null && leadPoint2.IsBevelPiercing)
                        {
                            double cAxisStartAngle2 = bevel.CAxisStartAngle;
                            double num2 = (bevelCuttingType == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                            string text3 = (cAxisStartAngle2 >= 0.0) ? ("+" + cAxisStartAngle2) : cAxisStartAngle2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string text4 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string value7 = "+0+0#" + text3 + text4.ToString();
                            _ = stringBuilder_2.AppendLine(value7);
                        }
                        _ = stringBuilder2.AppendLine("6");
                        Method9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                        _ = leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("77");
                        }

                        UnitPoint unitPoint_11 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                        double num3;
                        double num4;
                        double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                        double double_9 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
                        string empty3;
                        if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                            {
                                if (Method14(leadPoint2.LeadInObject))
                                {
                                    UnitPoint unitPoint_12 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty3 = Smethod17(leadPoint2.LeadInObject, double_5, bevelCuttingType);
                                    empty2 = Smethod15(leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty3);
                                    _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_12) + "+" + empty2);
                                }
                            }
                            else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
                            {
                                empty3 = Smethod17(leadPoint2.LeadInObject, double_5, bevelCuttingType);
                                empty2 = Smethod15(leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
                                Smethod8(ref stringBuilder_2, empty3);
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (Method14(leadPoint2.LeadInObject))
                            {
                                UnitPoint unitPoint_13 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty3 = Smethod17(leadPoint2.LeadInObject, double_5, bevelCuttingType);
                                empty2 = Smethod15(leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
                                Smethod8(ref stringBuilder_2, empty3);
                                _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_13) + "+" + empty2);
                            }
                        }
                        else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty3 = Smethod17(leadPoint2.LeadInObject, double_5, bevelCuttingType);
                            empty2 = Smethod15(leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
                            Smethod8(ref stringBuilder_2, empty3);
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                        List<IDrawObject> drawObjects = leadPoint2.DrawObjects;
                        bool flag5 = false;
                        bool bool_ = true;
                        List<IDrawObject> middleLoopObjects = LoopHelper.GetMiddleLoopObjects(drawObjects);
                        if (middleLoopObjects.IsNullOrEmpty())
                        {
                            bool_ = false;
                        }
                        IDrawObject? drawObject5 = null;
                        bool flag6 = false;
                        for (int m = 0; m < drawObjects.Count; m++)
                        {
                            IDrawObject drawObject6 = drawObjects[m];
                            num3 = double_5;
                            num4 = double_9;
                            double_5 = drawObject6.ShapeParam.Bevel.CAxisStartAngle;
                            double_9 = drawObject6.ShapeParam.Bevel.CAxisEndAngle;
                            string value8 = string.Empty;
                            if (m > 0)
                            {
                                drawObject5 = drawObjects[m - 1];
                                if (flag && drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                {
                                    if (drawObject6.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                    {
                                        if (m + 1 < drawObjects.Count && drawObject5.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            if (drawObject6.ObjectType != CommonEnums.eShape.Line)
                                            {
                                                value8 = "78";
                                            }
                                            else
                                            {
                                                IDrawObject drawObject7 = drawObjects[m + 1];
                                                if (drawObject7.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                                {
                                                    LineParameter? lineParameter4 = drawObject5.ShapeParam as LineParameter;
                                                    LineParameter? lineParameter5 = drawObject6.ShapeParam as LineParameter;
                                                    LineParameter? lineParameter6 = drawObject7.ShapeParam as LineParameter;
                                                    if (!lineParameter5.Angle.EqualsInPrecision4(lineParameter4.Angle) && !lineParameter5.Angle.EqualsInPrecision4(lineParameter6.Angle))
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
                                if (drawObject5 != null && drawObject5.ObjectType == CommonEnums.eShape.Line)
                                {
                                    flag6 = true;
                                }
                                else
                                {
                                    flag6 = false;
                                    if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                                    {
                                        double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                        Smethod9(double_3, double_4, ref stringBuilder_2);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    else
                                    {
                                        double_4 = num;
                                        Smethod9(double_3, double_4, ref stringBuilder_2);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                }
                            }
                            switch (drawObject6)
                            {
                                case CurveTool curve2 when curve2.ObjectType == CommonEnums.eShape.Curve:
                                    {
                                        CurveTool curveTool2 = curve2;
                                        if (!Smethod7(curveTool2.CurveParam.StartPoint, unitPoint))
                                        {
                                            if (drawObject5 == null && m == 0)
                                            {
                                                empty3 = Smethod17(leadPoint2.LeadInObject, num3, bevelCuttingType);
                                                empty2 = Smethod18(leadPoint2.LeadInObject, num4, bevelCuttingType);
                                                Smethod8(ref stringBuilder_2, empty3);
                                                _ = stringBuilder_2.AppendLine(Smethod6(curveTool2.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                                if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value8);
                                                }
                                            }
                                            else
                                            {
                                                if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
                                                {
                                                    double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
                                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                empty3 = Smethod17(drawObject5, num3, bevelCuttingType);
                                                empty2 = Smethod18(drawObject5, num4, bevelCuttingType);
                                                Smethod8(ref stringBuilder_2, empty3);
                                                if (flag5 = Smethod20(drawObject5, middleLoopObjects, bool_))
                                                {
                                                    _ = stringBuilder_2.AppendLine(value4);
                                                }
                                                _ = stringBuilder_2.AppendLine(Smethod6(curveTool2.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                                if (flag5)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value5);
                                                }
                                                if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value8);
                                                }
                                            }
                                        }
                                        if (flag6)
                                        {
                                            flag6 = false;
                                            if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                                            {
                                                double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                                Smethod9(double_3, double_4, ref stringBuilder_2);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                            else
                                            {
                                                double_4 = num;
                                                Smethod9(double_3, double_4, ref stringBuilder_2);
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
                                        empty3 = Smethod17(curveTool2, double_5, bevelCuttingType);
                                        empty2 = Smethod18(curveTool2, double_9, bevelCuttingType);
                                        Smethod8(ref stringBuilder_2, empty3);
                                        if (flag5 = Smethod20(curveTool2, middleLoopObjects, bool_))
                                        {
                                            _ = stringBuilder_2.AppendLine(value4);
                                        }
                                        _ = stringBuilder_2.AppendLine(Smethod6(curveTool2.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(curveTool2.CurveParam.CenterPoint, ref unitPoint_15) + ((curveTool2.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        if (flag5)
                                        {
                                            flag5 = false;
                                            _ = stringBuilder_2.AppendLine(value5);
                                        }
                                        continue;
                                    }
                                case CircleTool circle2 when circle2.ObjectType == CommonEnums.eShape.Circle:
                                    {
                                        CircleTool circleTool2 = circle2;
                                        unitPoint_11 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                                        empty3 = Smethod17(circleTool2, double_5, bevelCuttingType);
                                        empty2 = Smethod19(circleTool2.ShapeParam.Bevel, double_9, bevelCuttingType);
                                        Smethod8(ref stringBuilder_2, empty3);
                                        _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + empty2);
                                        UnitPoint unitPoint3 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = Smethod17(circleTool2, double_5, bevelCuttingType);
                                        empty2 = Smethod18(circleTool2, double_9, bevelCuttingType);
                                        Smethod8(ref stringBuilder_2, empty3);
                                        _ = stringBuilder_2.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool2.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
                                        unitPoint = unitPoint3;
                                        continue;
                                    }
                                case ArcTool arc2 when arc2.ObjectType == CommonEnums.eShape.Arc:
                                    {
                                        ArcTool arcTool2 = arc2;
                                        if (!Smethod7(arcTool2.ArcParam.StartPoint, unitPoint))
                                        {
                                            if (drawObject5 == null && m == 0)
                                            {
                                                empty3 = Smethod17(leadPoint2.LeadInObject, num3, bevelCuttingType);
                                                empty2 = Smethod18(leadPoint2.LeadInObject, num4, bevelCuttingType);
                                                Smethod8(ref stringBuilder_2, empty3);
                                                _ = stringBuilder_2.AppendLine(Smethod6(arcTool2.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                                if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value8);
                                                }
                                            }
                                            else
                                            {
                                                if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
                                                {
                                                    double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
                                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                    Smethod9(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                empty3 = Smethod17(drawObject5, num3, bevelCuttingType);
                                                empty2 = Smethod18(drawObject5, num4, bevelCuttingType);
                                                Smethod8(ref stringBuilder_2, empty3);
                                                if (flag5 = Smethod20(drawObject5, middleLoopObjects, bool_))
                                                {
                                                    _ = stringBuilder_2.AppendLine(value4);
                                                }
                                                _ = stringBuilder_2.AppendLine(Smethod6(arcTool2.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                                if (flag5)
                                                {
                                                    _ = stringBuilder_.AppendLine(value5);
                                                }
                                                if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value8);
                                                }
                                            }
                                        }
                                        if (flag6)
                                        {
                                            flag6 = false;
                                            if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                                            {
                                                double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                                Smethod9(double_3, double_4, ref stringBuilder_2);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                            else
                                            {
                                                double_4 = num;
                                                Smethod9(double_3, double_4, ref stringBuilder_2);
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
                                        empty3 = Smethod17(arcTool2, double_5, bevelCuttingType);
                                        empty2 = Smethod18(arcTool2, double_9, bevelCuttingType);
                                        Smethod8(ref stringBuilder_2, empty3);
                                        if (flag5 = Smethod20(arcTool2, middleLoopObjects, bool_))
                                        {
                                            _ = stringBuilder_2.AppendLine(value4);
                                        }
                                        _ = stringBuilder_2.AppendLine(Smethod6(arcTool2.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(arcTool2.ArcParam.CenterPoint, ref unitPoint_14) + ((arcTool2.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        if (flag5)
                                        {
                                            flag5 = false;
                                            _ = stringBuilder_2.AppendLine(value5);
                                        }
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] polylinePoints3 = drawObject6.GetPolylinePoints(isAllPoints: true);
                            for (int n = 0; n < polylinePoints3.Length - 1; n++)
                            {
                                if (Smethod7(polylinePoints3[n], unitPoint))
                                {
                                    continue;
                                }
                                if (n == 0)
                                {
                                    if (drawObject5 == null)
                                    {
                                        empty3 = Smethod17(leadPoint2.LeadInObject, num3, bevelCuttingType);
                                        empty2 = Smethod18(leadPoint2.LeadInObject, num4, bevelCuttingType);
                                        Smethod8(ref stringBuilder_2, empty3);
                                    }
                                    else
                                    {
                                        if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
                                        {
                                            double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
                                            Smethod9(double_3, double_4, ref stringBuilder_2);
                                            if (double_4 > 0.0)
                                            {
                                                double_3 = double_4;
                                            }
                                        }
                                        else
                                        {
                                            double_4 = num;
                                            Smethod9(double_3, double_4, ref stringBuilder_2);
                                            if (double_4 > 0.0)
                                            {
                                                double_3 = double_4;
                                            }
                                        }
                                        empty3 = Smethod17(drawObject5, num3, bevelCuttingType);
                                        empty2 = Smethod18(drawObject5, num4, bevelCuttingType);
                                        Smethod8(ref stringBuilder_2, empty3);
                                        if (flag5 = Smethod20(drawObject5, middleLoopObjects, bool_))
                                        {
                                            _ = stringBuilder_2.AppendLine(value4);
                                        }
                                    }
                                }
                                else
                                {
                                    if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                                    {
                                        double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                        Smethod9(double_3, double_4, ref stringBuilder_2);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    else
                                    {
                                        double_4 = num;
                                        Smethod9(double_3, double_4, ref stringBuilder_2);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    empty3 = Smethod17(drawObject6, num3, bevelCuttingType);
                                    empty2 = Smethod19(drawObject6.ShapeParam.Bevel, num4, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty3);
                                    if (flag5 = Smethod20(drawObject6, middleLoopObjects, bool_))
                                    {
                                        _ = stringBuilder_2.AppendLine(value4);
                                    }
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints3[n], ref unitPoint, ref double_, ref double_2) + empty2);
                                if (flag5)
                                {
                                    flag5 = false;
                                    _ = stringBuilder_.AppendLine(value5);
                                }
                            }
                            if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
                            {
                                _ = stringBuilder_2.AppendLine(value8);
                            }
                            if (m != drawObjects.Count - 1 || Smethod7(polylinePoints3[^1], unitPoint))
                            {
                                continue;
                            }
                            if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                            {
                                double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                Smethod9(double_3, double_4, ref stringBuilder_2);
                                if (double_4 > 0.0)
                                {
                                    double_3 = double_4;
                                }
                            }
                            else
                            {
                                double_4 = num;
                                Smethod9(double_3, double_4, ref stringBuilder_2);
                                if (double_4 > 0.0)
                                {
                                    double_3 = double_4;
                                }
                            }
                            empty2 = Smethod19(drawObject6.ShapeParam.Bevel, double_9, bevelCuttingType);
                            empty3 = Smethod17(drawObject6, double_5, bevelCuttingType);
                            Smethod8(ref stringBuilder_2, empty3);
                            if (flag5 = Smethod20(drawObject6, middleLoopObjects, bool_))
                            {
                                _ = stringBuilder_2.AppendLine(value4);
                            }
                            _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints3[^1], ref unitPoint, ref double_, ref double_2) + empty2);
                            if (flag5)
                            {
                                flag5 = false;
                                _ = stringBuilder_2.AppendLine(value5);
                            }
                        }
                        if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
                        {
                            _ = stringBuilder2.AppendLine("10");
                        }
                        else
                        {
                            UnitPoint unitPoint_16 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape;
                            double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
                            double_9 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
                            if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                            {
                                if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                                {
                                    if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                    {
                                        if (!Smethod7(unitPoint_16, unitPoint))
                                        {
                                            empty2 = Smethod16(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                            _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint unitPoint_17 = new()
                                        {
                                            X = unitPoint.XWhole,
                                            Y = unitPoint.YWhole
                                        };
                                        empty3 = Smethod17(leadPoint2.LeadOutObject, double_5, bevelCuttingType);
                                        empty2 = Smethod15(leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
                                        Smethod8(ref stringBuilder_2, empty3);
                                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_17) + "+" + empty2);
                                    }
                                }
                                else if (leadPoint2.LeadOutLength > 0.0)
                                {
                                    empty3 = Smethod17(leadPoint2.LeadOutObject, double_5, bevelCuttingType);
                                    empty2 = Smethod15(leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty3);
                                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                            }
                            else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                            {
                                if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                {
                                    if (!Smethod7(unitPoint_16, unitPoint))
                                    {
                                        empty2 = Smethod16(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_18 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty3 = Smethod17(leadPoint2.LeadOutObject, double_5, bevelCuttingType);
                                    empty2 = Smethod15(leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty3);
                                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_18) + "+" + empty2);
                                }
                            }
                            else if (leadPoint2.LeadOutLength > 0.0)
                            {
                                empty3 = Smethod17(leadPoint2.LeadOutObject, double_5, bevelCuttingType);
                                empty2 = Smethod15(leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
                                Smethod8(ref stringBuilder_2, empty3);
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                            _ = stringBuilder2.AppendLine("8");
                        }
                        Method9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                    }
                }
                else
                {
                    double_4 = leadPoint2.DrawObjects.First().ShapeParam.Bevel.FeedRate;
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
                    empty2 = Smethod14(new BevelVGroove(), ref double_5, bevelCuttingType);
                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                    IBevel bevel2 = (leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel;
                    if (bevel2 != null && leadPoint2.IsBevelPiercing)
                    {
                        double cAxisStartAngle3 = bevel2.CAxisStartAngle;
                        double num5 = (bevelCuttingType == BevelCuttingType.Top) ? bevel2.TopAngle : bevel2.BottomAngle;
                        string text5 = (cAxisStartAngle3 >= 0.0) ? ("+" + cAxisStartAngle3) : cAxisStartAngle3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                        string text6 = (num5 >= 0.0) ? ("+" + num5) : num5.ToString(System.Globalization.CultureInfo.CurrentCulture);
                        string value9 = "+0+0#" + text5 + text6.ToString();
                        _ = stringBuilder_2.AppendLine(value9);
                    }
                    _ = stringBuilder2.AppendLine("6");
                    Method9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                    _ = leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = stringBuilder.AppendLine("77");
                    }

                    UnitPoint unitPoint_19 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                    double num6;
                    double num7;
                    double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                    double double_10 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
                    string empty4;
                    if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (Method14(leadPoint2.LeadInObject))
                            {
                                UnitPoint unitPoint_20 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty4 = Smethod12(leadPoint2.LeadInObject, double_5, bevelCuttingType);
                                empty2 = Smethod13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
                                Smethod8(ref stringBuilder_2, empty4);
                                _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_20) + "+" + empty2);
                            }
                        }
                        else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
                        {
                            empty4 = Smethod12(leadPoint2.LeadInObject, double_5, bevelCuttingType);
                            empty2 = Smethod13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
                            Smethod8(ref stringBuilder_2, empty4);
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                    {
                        if (Method14(leadPoint2.LeadInObject))
                        {
                            UnitPoint unitPoint_21 = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            empty4 = Smethod12(leadPoint2.LeadInObject, double_5, bevelCuttingType);
                            empty2 = Smethod13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
                            Smethod8(ref stringBuilder_2, empty4);
                            _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_21) + "+" + empty2);
                        }
                    }
                    else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
                    {
                        empty4 = Smethod12(leadPoint2.LeadInObject, double_5, bevelCuttingType);
                        empty2 = Smethod13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
                        Smethod8(ref stringBuilder_2, empty4);
                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                    }
                    List<IDrawObject> drawObjects2 = leadPoint2.DrawObjects;
                    bool flag7;
                    bool bool_2 = true;
                    List<IDrawObject> middleLoopObjects2 = LoopHelper.GetMiddleLoopObjects(drawObjects2);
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
                        double_5 = drawObject9.ShapeParam.Bevel.CAxisStartAngle;
                        double_10 = drawObject9.ShapeParam.Bevel.CAxisEndAngle;
                        string value10 = string.Empty;
                        if (num8 > 0)
                        {
                            drawObject8 = drawObjects2[num8 - 1];
                            if (flag && drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                            {
                                if (drawObject9.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                {
                                    if (num8 + 1 < drawObjects2.Count && drawObject8.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        if (drawObject9.ObjectType != CommonEnums.eShape.Line)
                                        {
                                            value10 = "78";
                                        }
                                        else
                                        {
                                            IDrawObject drawObject10 = drawObjects2[num8 + 1];
                                            if (drawObject10.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                            {
                                                LineParameter? lineParameter7 = drawObject8.ShapeParam as LineParameter;
                                                LineParameter? lineParameter8 = drawObject9.ShapeParam as LineParameter;
                                                LineParameter? lineParameter9 = drawObject10.ShapeParam as LineParameter;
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
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.eShape.Curve:
                                {
                                    CurveTool curveTool3 = curve3;
                                    if (!Smethod7(curveTool3.CurveParam.StartPoint, unitPoint))
                                    {
                                        if (drawObject8 == null && num8 == 0)
                                        {
                                            empty4 = Smethod12(leadPoint2.LeadInObject, num6, bevelCuttingType);
                                            empty2 = Smethod10(leadPoint2.LeadInObject, num7, bevelCuttingType);
                                            Smethod8(ref stringBuilder_2, empty4);
                                            _ = stringBuilder_2.AppendLine(Smethod6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value10);
                                            }
                                        }
                                        else
                                        {
                                            empty4 = Smethod12(drawObject8, num6, bevelCuttingType);
                                            empty2 = Smethod10(drawObject8, num7, bevelCuttingType);
                                            Smethod8(ref stringBuilder_2, empty4);
                                            if (flag7 = Smethod20(drawObject8, middleLoopObjects2, bool_2))
                                            {
                                                _ = stringBuilder_2.AppendLine(value4);
                                            }
                                            _ = stringBuilder_2.AppendLine(Smethod6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (flag7)
                                            {
                                                _ = stringBuilder_2.AppendLine(value5);
                                            }
                                            if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value10);
                                            }
                                        }
                                    }
                                    UnitPoint unitPoint_23 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = Smethod12(curveTool3, double_5, bevelCuttingType);
                                    empty2 = Smethod10(curveTool3, double_10, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty4);
                                    if (flag7 = Smethod20(curveTool3, middleLoopObjects2, bool_2))
                                    {
                                        _ = stringBuilder_2.AppendLine(value4);
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(curveTool3.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(curveTool3.CurveParam.CenterPoint, ref unitPoint_23) + ((curveTool3.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    if (flag7)
                                    {
                                        _ = stringBuilder_2.AppendLine(value5);
                                    }
                                    continue;
                                }
                            case CircleTool circle3 when circle3.ObjectType == CommonEnums.eShape.Circle:
                                {
                                    CircleTool circleTool3 = circle3;
                                    unitPoint_19 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                                    empty4 = Smethod12(circleTool3, double_5, bevelCuttingType);
                                    empty2 = Smethod11(circleTool3.ShapeParam.Bevel, double_10, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty4);
                                    _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + empty2);
                                    UnitPoint unitPoint4 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = Smethod12(circleTool3, double_5, bevelCuttingType);
                                    empty2 = Smethod10(circleTool3, double_10, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty4);
                                    _ = stringBuilder_2.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool3.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
                                    unitPoint = unitPoint4;
                                    continue;
                                }
                            case ArcTool arc3 when arc3.ObjectType == CommonEnums.eShape.Arc:
                                {
                                    ArcTool arcTool3 = arc3;
                                    if (!Smethod7(arcTool3.ArcParam.StartPoint, unitPoint))
                                    {
                                        if (drawObject8 == null && num8 == 0)
                                        {
                                            empty4 = Smethod12(leadPoint2.LeadInObject, num6, bevelCuttingType);
                                            empty2 = Smethod10(leadPoint2.LeadInObject, num7, bevelCuttingType);
                                            Smethod8(ref stringBuilder_2, empty4);
                                            _ = stringBuilder_2.AppendLine(Smethod6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value10);
                                            }
                                        }
                                        else
                                        {
                                            empty4 = Smethod12(drawObject8, num6, bevelCuttingType);
                                            empty2 = Smethod10(drawObject8, num7, bevelCuttingType);
                                            Smethod8(ref stringBuilder_2, empty4);
                                            if (flag7 = Smethod20(drawObject8, middleLoopObjects2, bool_2))
                                            {
                                                _ = stringBuilder_2.AppendLine(value4);
                                            }
                                            _ = stringBuilder_2.AppendLine(Smethod6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                            if (flag7)
                                            {
                                                _ = stringBuilder_2.AppendLine(value5);
                                            }
                                            if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value10);
                                            }
                                        }
                                    }
                                    UnitPoint unitPoint_22 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = Smethod12(arcTool3, double_5, bevelCuttingType);
                                    empty2 = Smethod10(arcTool3, double_10, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty4);
                                    if (flag7 = Smethod20(arcTool3, middleLoopObjects2, bool_2))
                                    {
                                        _ = stringBuilder_2.AppendLine(value4);
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(arcTool3.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(arcTool3.ArcParam.CenterPoint, ref unitPoint_22) + ((arcTool3.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    if (flag7)
                                    {
                                        _ = stringBuilder_2.AppendLine(value5);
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
                                empty4 = Smethod12(drawObject9, num6, bevelCuttingType);
                                empty2 = Smethod11(drawObject9.ShapeParam.Bevel, num7, bevelCuttingType);
                                Smethod8(ref stringBuilder_2, empty4);
                                if (flag7 = Smethod20(drawObject8, middleLoopObjects2, bool_2))
                                {
                                    _ = stringBuilder_2.AppendLine(value4);
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints4[num9], ref unitPoint, ref double_, ref double_2) + empty2);
                                if (flag7)
                                {
                                    _ = stringBuilder_2.AppendLine(value5);
                                }
                            }
                            else
                            {
                                empty4 = Smethod12(drawObject8, num6, bevelCuttingType);
                                empty2 = Smethod11(drawObject8.ShapeParam.Bevel, num7, bevelCuttingType);
                                Smethod8(ref stringBuilder_2, empty4);
                                if (flag7 = Smethod20(drawObject8, middleLoopObjects2, bool_2))
                                {
                                    _ = stringBuilder_2.AppendLine(value4);
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints4[num9], ref unitPoint, ref double_, ref double_2) + empty2);
                                if (flag7)
                                {
                                    _ = stringBuilder_2.AppendLine(value5);
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder_2.AppendLine(value10);
                        }
                        if (num8 == drawObjects2.Count - 1 && !Smethod7(polylinePoints4[^1], unitPoint))
                        {
                            empty2 = Smethod11(drawObject9.ShapeParam.Bevel, double_10, bevelCuttingType);
                            empty4 = Smethod12(drawObject9, double_5, bevelCuttingType);
                            Smethod8(ref stringBuilder_2, empty4);
                            if (flag7 = Smethod20(drawObject9, middleLoopObjects2, bool_2))
                            {
                                _ = stringBuilder_2.AppendLine(value4);
                            }
                            _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints4[^1], ref unitPoint, ref double_, ref double_2) + empty2);
                            if (flag7)
                            {
                                _ = stringBuilder_2.AppendLine(value5);
                            }
                        }
                    }
                    if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
                    {
                        _ = stringBuilder2.AppendLine("10");
                    }
                    else
                    {
                        UnitPoint unitPoint_24 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape;
                        double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
                        double_10 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
                        if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                            {
                                if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                {
                                    if (!Smethod7(unitPoint_24, unitPoint))
                                    {
                                        empty2 = Smethod14(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_25 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    empty4 = Smethod12(leadPoint2.LeadOutObject, double_5, bevelCuttingType);
                                    empty2 = Smethod13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
                                    Smethod8(ref stringBuilder_2, empty4);
                                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_25) + "+" + empty2);
                                }
                            }
                            else if (leadPoint2.LeadOutLength > 0.0)
                            {
                                empty4 = Smethod12(leadPoint2.LeadOutObject, double_5, bevelCuttingType);
                                empty2 = Smethod13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
                                Smethod8(ref stringBuilder_2, empty4);
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                            {
                                if (!Smethod7(unitPoint_24, unitPoint))
                                {
                                    empty2 = Smethod14(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                    _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_26 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                empty4 = Smethod12(leadPoint2.LeadOutObject, double_5, bevelCuttingType);
                                empty2 = Smethod13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
                                Smethod8(ref stringBuilder_2, empty4);
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_26) + "+" + empty2);
                            }
                        }
                        else if (leadPoint2.LeadOutLength > 0.0)
                        {
                            empty4 = Smethod12(leadPoint2.LeadOutObject, double_5, bevelCuttingType);
                            empty2 = Smethod13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
                            Smethod8(ref stringBuilder_2, empty4);
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                        _ = stringBuilder2.AppendLine("8");
                    }
                    Method9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                }
                leadPoint = leadPoint2;
            }
            Method10(string_3, stringBuilder_);
        }

        private void Method7(string string_3)
        {
            camCanvas ??= (CamCanvas)CurrentCanvas;
            if (camCanvas.ToolPath.Count <= 0 || camCanvas.CurrentSheetReplicateCount == 0)
            {
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            StringBuilder stringBuilder = new();
            StringBuilder stringBuilder2 = new();
            StringBuilder stringBuilder3 = new();
            StringBuilder stringBuilder4 = new();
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
            if (camCanvas.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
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
            IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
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
                    _ = stringBuilder.AppendLine(leadPoint.CamShape.Id);
                    _ = stringBuilder.AppendLine("4");
                }
                if (leadPoint is RemnantLeadPoint)
                {
                    LeadPoint leadPoint2 = leadPoint;
                    RemnantTool remnantTool = (RemnantTool)leadPoint2.DrawObjects.First();
                    unitPoint = new UnitPoint(double_, double_2);
                    _ = stringBuilder2.AppendLine("5");
                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                    _ = stringBuilder4.AppendLine("6");
                    Method9(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                    _ = stringBuilder2.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!Smethod3(polylinePoints[j], unitPoint))
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
                        }
                    }
                    if (!Smethod7(leadPoint2.LeadOutPoint, unitPoint))
                    {
                        _ = stringBuilder3.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
                    }
                    _ = stringBuilder4.AppendLine("8");
                    Method9(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                    continue;
                }
                _ = leadPoint.OriginalDrawObject;
                unitPoint = new UnitPoint(double_, double_2);
                _ = stringBuilder2.AppendLine("5");
                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
                _ = stringBuilder4.AppendLine("6");
                Method9(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                _ = leadPoint.OperationMode == CommonEnums.eOperationMode.Marking
                    ? stringBuilder2.AppendLine("9")
                    : stringBuilder2.AppendLine("7");
                UnitPoint unitPoint_2 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                    {
                        if (Method14(leadPoint.LeadInObject))
                        {
                            UnitPoint unitPoint_3 = new()
                            {
                                X = unitPoint.XWhole,
                                Y = unitPoint.YWhole
                            };
                            _ = stringBuilder3.AppendLine(Smethod6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + "+" + empty2);
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                    {
                        _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                    }
                }
                else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                {
                    if (Method14(leadPoint.LeadInObject))
                    {
                        UnitPoint unitPoint_4 = new()
                        {
                            X = unitPoint.XWhole,
                            Y = unitPoint.YWhole
                        };
                        _ = stringBuilder3.AppendLine(Smethod6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadInArcCenterPoint, ref unitPoint_4) + "+" + empty2);
                    }
                }
                else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
                {
                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                }
                List<IDrawObject> list_ = leadPoint.DrawObjects;
                ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
                if (leadPoint is MicroJointLeadPoint)
                {
                    _ = (leadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                }
                if (leadPoint is LastCutEdgeLeadPoint)
                {
                    _ = (leadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                }
                for (int k = 0; k < list_.Count; k++)
                {
                    IDrawObject drawObject = list_[k];
                    if (k > 0)
                    {
                        _ = list_[k - 1];
                    }
                    switch (drawObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                if (!Smethod7(curveTool.CurveParam.StartPoint, unitPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_7 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder3.AppendLine(Smethod6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint unitPoint_6 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                if (!Smethod7(unitPoint_6, unitPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(unitPoint_6, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint2 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder3.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
                                unitPoint = unitPoint2;
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!Smethod7(arcTool.ArcParam.StartPoint, unitPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_5 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder3.AppendLine(Smethod6(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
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
                            _ = stringBuilder3.AppendLine(Smethod6(polylinePoints2[l], ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    if (k == list_.Count - 1 && !Smethod7(polylinePoints2[^1], unitPoint))
                    {
                        _ = stringBuilder3.AppendLine(Smethod6(polylinePoints2[^1], ref unitPoint, ref double_, ref double_2) + empty2);
                    }
                }
                if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
                {
                    _ = stringBuilder4.AppendLine("10");
                }
                else
                {
                    if (leadPoint is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                    {
                        UnitPoint unitPoint_8 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                        if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                            {
                                if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                                {
                                    if (!Smethod7(unitPoint_8, unitPoint))
                                    {
                                        _ = stringBuilder3.AppendLine(Smethod6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_9 = new()
                                    {
                                        X = unitPoint.XWhole,
                                        Y = unitPoint.YWhole
                                    };
                                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!Smethod7(unitPoint_8, unitPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_10 = new()
                                {
                                    X = unitPoint.XWhole,
                                    Y = unitPoint.YWhole
                                };
                                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    _ = stringBuilder4.AppendLine("8");
                }
                Method9(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
            }
            Method10(string_3, stringBuilder);
        }

        private static void Method9(StringBuilder stringBuilder_0, StringBuilder stringBuilder_1, StringBuilder stringBuilder_2, StringBuilder stringBuilder_3)
        {
            if (stringBuilder_1.IsNullOrEmpty())
            {
                _ = stringBuilder_0.Clear();
                _ = stringBuilder_2.Clear();
                return;
            }
            if (!stringBuilder_0.IsNullOrEmpty())
            {
                _ = stringBuilder_3.AppendLine(stringBuilder_0.ToString().Trim());
                _ = stringBuilder_0.Clear();
            }
            _ = stringBuilder_3.AppendLine(stringBuilder_1.ToString().Trim());
            if (!stringBuilder_2.IsNullOrEmpty())
            {
                _ = stringBuilder_3.AppendLine(stringBuilder_2.ToString().Trim());
                _ = stringBuilder_2.Clear();
            }
            _ = stringBuilder_1.Clear();
        }

        private static void Method10(string string_3, StringBuilder stringBuilder_0)
        {
            if (string.IsNullOrEmpty(string_3) || stringBuilder_0.IsNullOrEmpty())
            {
                return;
            }
            using Stream stream = new FileStream(string_3, FileMode.Create);
            if (File.Exists(string_3))
            {
                using StreamWriter streamWriter = new(stream);
                streamWriter.Write(stringBuilder_0.ToString());
                streamWriter.Close();
            }
            stream.Close();
        }

        private static void Smethod9(double double_0, double double_1, ref StringBuilder stringBuilder_0)
        {
            if (double_1 != double_0 && !(double_1 < 1.0))
            {
                _ = stringBuilder_0.AppendLine("39");
                _ = stringBuilder_0.AppendLine(double_1.ToString(System.Globalization.CultureInfo.CurrentCulture));
            }
        }

        private static string Smethod10(IDrawObject idrawObject_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                string result = string_0;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double num = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                if (bevel != null && num != 0.0)
                {
                    double num2 = idrawObject_0 is CircleTool
                        ? double_1
                        : idrawObject_0 is ArcTool ? double_1 : (idrawObject_0 is not CurveTool) ? double_1 : double_1;
                    double num3 = num;
                    string text = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    string text2 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    result = "#" + text + text2.ToString();
                }
                return result;
            }
            return string_0;
        }

        private static string Smethod11(IBevel ibevel_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
            {
                double num = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
                string result = string_0;
                if (ibevel_0 != null && num != 0.0)
                {
                    double num2 = double_1;
                    double num3 = num;
                    string text = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    string text2 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    result = "#" + text + text2.ToString();
                }
                return result;
            }
            return string_0;
        }

        private static string Smethod12(IDrawObject idrawObject_0, double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                string text = "+0+0";
                string text2 = string_0;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double num = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                if (bevel != null && num != 0.0)
                {
                    double num2 = idrawObject_0 is CircleTool
                        ? double_0
                        : idrawObject_0 is ArcTool ? double_0 : (idrawObject_0 is not CurveTool) ? double_0 : double_0;
                    double num3 = num;
                    string text3 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    string text4 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    text2 = "#" + text3 + text4.ToString();
                }
                return !string.IsNullOrEmpty(text2) ? text + text2 : text2;
            }
            return string.Empty;
        }

        private static string Smethod13(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IDrawObject idrawObject_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                string result = string_0;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double num = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                if (bevel != null && num != 0.0)
                {
                    double num2;
                    if (idrawObject_0 is CircleTool)
                    {
                        _ = double_0 + 360.0;
                    }
                    else if (idrawObject_0 is ArcTool)
                    {
                        double endAngle = (idrawObject_0.ShapeParam as ArcParameter).EndAngle;
                        _ = double_0 + endAngle;
                    }
                    else if (idrawObject_0 is CurveTool)
                    {
                        double endAngle2 = (idrawObject_0.ShapeParam as CurveParameter).EndAngle;
                        _ = double_0 + endAngle2;
                    }
                    else
                    {
                        num2 = LineHelper.LineAngle(unitPoint_2, unitPoint_1);
                        if (bevelCuttingType_0 == BevelCuttingType.Top)
                        {
                            _ = (num2 + 180.0) % 360.0;
                        }
                        else
                        {
                        }
                    }
                    num2 = double_0;
                    double num3 = num;
                    string text = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    string text2 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    result = "#" + text + text2.ToString();
                }
                return result;
            }
            return string_0;
        }

        private static string Smethod14(IBevel ibevel_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
            {
                double num = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
                string result = string_0;
                if (ibevel_0 != null && num != 0.0)
                {
                    double num2 = double_0;
                    double num3 = num;
                    string text = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    string text2 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    result = "#" + text + text2.ToString();
                }
                return result;
            }
            return string_0;
        }

        private static string Smethod15(IDrawObject idrawObject_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
            {
                if (idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
                {
                    double num = 0.0;
                    string text = "+" + double_0;
                    string text2 = "+" + num;
                    return "#" + text + text2.ToString();
                }
                BevelCuttingType transitType = LeadPoint.GetTransitType(idrawObject_0);
                if (transitType == BevelCuttingType.Side)
                {
                    return string_0;
                }
                bevelCuttingType_0 = transitType;
                string result = string_0;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double num2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                if (bevel != null && num2 != 0.0)
                {
                    double num3 = double_0;
                    double num4 = num2;
                    string text3 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    string text4 = (num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    result = "#" + text3 + text4.ToString();
                }
                return result;
            }
            return string_0;
        }

        private static string Smethod16(IBevel? ibevel_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (ibevel_0 == null)
            {
                return string_0;
            }
            if (ibevel_0.TopAngle == 0.0 && ibevel_0.TopHeight == 0.0 && ibevel_0.BottomAngle == 0.0 && ibevel_0.BottomHeight == 0.0)
            {
                double num = 0.0;
                string text = "+" + double_0;
                string text2 = "+" + num;
                return "#" + text + text2.ToString();
            }
            BevelCuttingType transitType = LeadPoint.GetTransitType(ibevel_0);
            if (transitType == BevelCuttingType.Side)
            {
                return string_0;
            }
            bevelCuttingType_0 = transitType;
            double num2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
            string result = string_0;
            if (ibevel_0 != null && num2 != 0.0)
            {
                double num3 = double_0;
                double num4 = num2;
                string text3 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                string text4 = (num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture);
                result = "#" + text3 + text4.ToString();
            }
            return result;
        }

        private static string Smethod17(IDrawObject idrawObject_0, double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
            {
                string text = "+0+0";
                string result = text + string_0;
                if (idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
                {
                    double num = 0.0;
                    string text2 = "+" + double_0;
                    string text3 = "+" + num;
                    string text4 = "#" + text2 + text3.ToString();
                    return text + text4;
                }
                BevelCuttingType transitType = LeadPoint.GetTransitType(idrawObject_0);
                if (transitType == BevelCuttingType.Side)
                {
                    return result;
                }
                bevelCuttingType_0 = transitType;
                string text5 = string_0;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double num2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                if (bevel != null && num2 != 0.0)
                {
                    double num3 = idrawObject_0 is CircleTool
                        ? double_0
                        : idrawObject_0 is ArcTool ? double_0 : (idrawObject_0 is not CurveTool) ? double_0 : double_0;
                    double num4 = num2;
                    string text6 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    string text7 = (num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    text5 = "#" + text6 + text7.ToString();
                }
                return !string.IsNullOrEmpty(text5) ? text + text5 : text5;
            }
            return string.Empty;
        }

        private static string Smethod18(IDrawObject idrawObject_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
            {
                if (idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
                {
                    double num = 0.0;
                    string text = "+" + double_1;
                    string text2 = "+" + num;
                    return "#" + text + text2.ToString();
                }
                BevelCuttingType transitType = LeadPoint.GetTransitType(idrawObject_0);
                if (transitType == BevelCuttingType.Side)
                {
                    return string_0;
                }
                bevelCuttingType_0 = transitType;
                string result = string_0;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double num2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                if (bevel != null && num2 != 0.0)
                {
                    double num3 = idrawObject_0 is CircleTool
                        ? double_1
                        : idrawObject_0 is ArcTool ? double_1 : (idrawObject_0 is not CurveTool) ? double_1 : double_1;
                    double num4 = num2;
                    string text3 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    string text4 = (num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    result = "#" + text3 + text4.ToString();
                }
                return result;
            }
            return string_0;
        }

        private static string Smethod19(IBevel? ibevel_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (ibevel_0 == null)
            {
                return string_0;
            }
            if (ibevel_0.TopAngle == 0.0 && ibevel_0.TopHeight == 0.0 && ibevel_0.BottomAngle == 0.0 && ibevel_0.BottomHeight == 0.0)
            {
                double num = 0.0;
                string text = "+" + double_1;
                string text2 = "+" + num;
                return "#" + text + text2.ToString();
            }
            BevelCuttingType transitType = LeadPoint.GetTransitType(ibevel_0);
            if (transitType == BevelCuttingType.Side)
            {
                return string_0;
            }
            bevelCuttingType_0 = transitType;
            double num2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
            string result = string_0;
            if (ibevel_0 != null && num2 != 0.0)
            {
                double num3 = double_1;
                double num4 = num2;
                string text3 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                string text4 = (num4 >= 0.0) ? ("+" + num4) : num4.ToString(System.Globalization.CultureInfo.CurrentCulture);
                result = "#" + text3 + text4.ToString();
            }
            return result;
        }

        private static bool Smethod20(IDrawObject idrawObject_0, List<IDrawObject> list_0, bool bool_5)
        {
            return bool_5 && idrawObject_0 != null && list_0 != null && list_0.Contains(idrawObject_0);
        }

        private static bool Method14(IDrawObject? idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return false;
            }
            double num = ShapeHelper.Smethod86(idrawObject_0);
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
