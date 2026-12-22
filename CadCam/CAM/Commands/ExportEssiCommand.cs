using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ImportExport;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ExportEssiCommand : GenerateFileBaseCommand
    {

        private CamCanvas camCanvas;

        private static string string_3 = string.Empty;

        [field: CompilerGenerated]
        public bool ExportEssiOnly
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public DataTable MaterialThicknessDetails
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
                        Method5();
                    }
                }
                else if (ExportEssiOnly)
                {
                    Method3();
                }
                else
                {
                    Method2();
                }
                CurrentCanvas.EnableMouseMove();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is not null and CamCanvas && (CurrentCanvas as CamCanvas).ToolPath.Count > 1;
        }

        private void Method2()
        {
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            Configuration configuration = Configuration.GetConfiguration();
            _ = configuration.PdfExportSettings.FileNamePrefix;
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            StockHelper.UpdateSheetStock(camCanvas, bool0: false);
            List<string> list = Method4(exportFileNameOnly);
            if (!list.All(string_4 => string.IsNullOrEmpty(string_4)))
            {
                camCanvas.DataModel.RemoveSelectedObjects();
                CamCanvas.SetFitToScreen();
                string name = camCanvas.SelectedPanel.Name;
                exportFileNameOnly = list.First(string_4 => !string.IsNullOrEmpty(string_4));
                string text = Path.Combine(exportDirectory, FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + ".pdf");
                bool reportSaved = ReportHelper.CreateSheetReport(name, text, camCanvas, list, configuration.PdfExportSettings, configuration.ExcelExportSettings);
                Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
                _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage(reportSaved ? "FILES_SAVED" : "MPG_SAVED_PDF_FAILED"),
                    string.Empty, MessageBoxButtons.Ok, reportSaved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
        }

        private void Method3()
        {
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            _ = Configuration.GetConfiguration();
            _ = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            _ = Method4(exportFileNameOnly);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private List<string> Method4(string string_5)
        {
            Configuration configuration_0 = Configuration.GetConfiguration();
            camCanvas.SaveShapesToMultiSheetDirectory();
            configuration_0.RoundESSI = false;
            _ = configuration_0.PdfExportSettings.FileNamePrefix;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration_0, CommonEnums.FileExtension.ESSI);
            _ = fileNameSuggestion.ToUpper(CultureInfo.CurrentCulture).Equals(string_5.Trim().ToUpper(CultureInfo.CurrentCulture), StringComparison.Ordinal);
            string[] string_6 = new string[camCanvas.MultiSheetFileNames.Count];
            string string_7 = string.Empty;
            SheetHelper.ExecuteOnSheetsInSquence(camCanvas, (wpfcamCanvas_0, sheetInfo_0, int_0, bool_0) =>
            {
                if (bool_0)
                {
                    SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
                    camCanvas.RebuildCanvasGeometry();
                }
                string_7 = GenerateFileNameToSave(wpfcamCanvas_0, string_5, int_0, bool_0, CurrentFileExtension.ToLower(CultureInfo.CurrentCulture), sheetInfo_0);
                if (!string.IsNullOrEmpty(string_7))
                {
                    ExportDirectory = Path.GetDirectoryName(string_7);
                    if (configuration_0.RoundESSI)
                    {
                        Method6(string_7);
                    }
                    else
                    {
                        Method7(string_7);
                    }
                }
                string_6[int_0] = string_7;
            }, (wpfcamCanvas_0, sheetInfo_0, int_1) =>
            {
                wpfcamCanvas_0.ClearAll();
                SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
                camCanvas.RebuildCanvasGeometry();
            }, bool0: true);
            UpdateFileCounterV7(string_7, string_6.Length, configuration_0, bool4: false);
            Configuration.Save(configuration_0);
            Configuration.ReadAndUpdateLastJobConfig();
            return [.. string_6];
        }

        private void Method5()
        {
            Configuration configuration = Configuration.GetConfiguration();
            string exportDirectory = ExportDirectory;
            string exportFileNameOnly = ExportFileNameOnly;
            string string_ = Path.Combine(exportDirectory, exportFileNameOnly);
            if (configuration.RoundESSI)
            {
                Method6(string_);
            }
            else
            {
                Method7(string_);
            }
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void Method6(string string_4)
        {
            ExportEssiCommand generateEssiCommandV = new()
            {
                CurrentCanvas = camCanvas
            };
            generateEssiCommandV.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string_4);
        }

        private void Method7(string string_4)
        {
            ExportEssiCommand generateEssiCommandV = new()
            {
                CurrentCanvas = camCanvas
            };
            generateEssiCommandV.GenerateEssiCodeAsPerV6OrV7(string_4);
        }

        public void GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string string4)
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
            _ = stringBuilder.AppendFormat(CultureInfo.CurrentCulture, "Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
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
            using Stream stream = new FileStream(string4, FileMode.Create);
            if (File.Exists(string4))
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
            return ((num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture)) + ((num4 >= 0.0) ? ("+" + num4) : num4.ToString(CultureInfo.CurrentCulture));
        }

        private static string Smethod1(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2)
        {
            UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
            unitPoint_2 = Smethod2(unitPoint_1);
            double num = unitPoint.XWhole.Round(1);
            double num2 = unitPoint.YWhole.Round(1);
            double num3 = num * 10.0;
            double num4 = num2 * 10.0;
            return ((num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture)) + ((num4 >= 0.0) ? ("+" + num4) : num4.ToString(CultureInfo.CurrentCulture));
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

        private static void Smethod8()
        {
        }

        private static bool Smethod9(ref StringBuilder stringBuilder_0, string string_4)
        {
            if (!string.IsNullOrEmpty(string_4) && !string.IsNullOrWhiteSpace(string_4))
            {
                string text = "+0+0#+0+0";
                if (string_4 == text)
                {
                    return false;
                }
                _ = stringBuilder_0.AppendLine(string_4);
                return true;
            }
            return false;
        }

        private static string Smethod10(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
            {
                if (double_0 == double_1)
                {
                    return string.Empty;
                }
                string text = "+0+0";
                string result = text + string_3;
                if (idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
                {
                    double num = 0.0;
                    string text2 = "+" + double_1;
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
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double double_2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                double_2 = Smethod25(double_2);
                double num2 = double_1;
                double num3 = double_2;
                string text6 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                string text7 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture);
                string text5 = "#" + text6 + text7.ToString();
                return !string.IsNullOrEmpty(text5) ? text + text5 : text5;
            }
            return string.Empty;
        }

        private static string Smethod11(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                if (double_0 == double_1)
                {
                    return string.Empty;
                }
                double num = 1.2;
                if (Math.Abs(double_0 - double_1) <= num)
                {
                    return string.Empty;
                }
                string text = "+0+0";
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double double_2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                double_2 = Smethod25(double_2);
                if (double_2 == 0.0)
                {
                    double_1 = double_0;
                }
                double num2 = double_1;
                double num3 = double_2;
                string text3 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                string text4 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture);
                string text2 = "#" + text3 + text4.ToString();
                return !string.IsNullOrEmpty(text2) ? text + text2 : text2;
            }
            return string.Empty;
        }

        public void GenerateEssiCodeAsPerV6OrV7(string string4)
        {
            if (Method31())
            {
                Method8(string4);
            }
            else
            {
                Method20(string4);
            }
        }

        public void GetMaterialThicknessDetails()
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
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public double GetBevelCuttingSpeedForSide(double double0, Configuration configuration0)
        {
            if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
            {
                DataRow[] array = MaterialThicknessDetails.Select("Thickness >= " + double0.ToString(CultureInfo.InvariantCulture));
                return array != null && array.Length != 0
                    ? array.First()["CuttingSpeed"].ConvertToDoubleSafe()
                    : MaterialThicknessDetails.Rows[^1]["CuttingSpeed"].ConvertToDoubleSafe();
            }
            return -1.0;
        }

        private void Method8(string string_4)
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
            string string_5 = string.Empty;
            string string_6 = string.Empty;
            string string_7 = string.Empty;
            if (configuration.MaterialId > 0)
            {
                string_5 = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                string_6 = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                string_7 = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string empty = configuration.CuttingOffset.ToString(CultureInfo.CurrentCulture);
            Method23(stringBuilder_, configuration.SheetWidth, configuration.SheetHeight, string_5, string_6, string_7, empty);
            UnitPoint unitPoint_ = camCanvas.OriginPoint;
            UnitPoint originPoint = camCanvas.OriginPoint;
            double double_ = camCanvas.OriginPoint.X;
            double double_2 = camCanvas.OriginPoint.Y;
            string value = "88";
            string value2 = "89";
            bool flag = false;
            string_3 = "#+0+0";
            if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
            {
                string_3 = string.Format(CultureInfo.CurrentCulture, "#{0}+0", (configuration.PipeCAxis < 0.0) ? configuration.PipeCAxis.ToString(CultureInfo.CurrentCulture) : ("+" + configuration.PipeCAxis));
            }

            GetMaterialThicknessDetails();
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
                Smethod12(double_3, double_4, ref stringBuilder_);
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
                    _ = stringBuilder_.AppendLine(CultureInfo.CurrentCulture, $"{leadPoint2.CamShape.Id}|{leadPoint2.CamShape.UniqueID}");
                    _ = stringBuilder_.AppendLine("4");
                }
                List<BevelCuttingType> list_ = Smethod28(leadPoint2);
                BevelCuttingType bevelCuttingType = leadPoint2.Type;
                string empty2;
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    if (leadPoint2 is RemnantLeadPoint)
                    {
                        LeadPoint leadPoint3 = leadPoint2;
                        RemnantTool remnantTool = (RemnantTool)leadPoint3.DrawObjects.First();
                        originPoint = new UnitPoint(double_, double_2);
                        _ = stringBuilder.AppendLine("5");
                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint3.LeadInPoint, ref originPoint, ref double_, ref double_2));
                        _ = stringBuilder2.AppendLine("6");
                        Method25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                        _ = stringBuilder.AppendLine("7");
                        UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                        for (int j = 0; j < polylinePoints.Length; j++)
                        {
                            if (!Smethod3(polylinePoints[j], originPoint))
                            {
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints[j], ref originPoint, ref double_, ref double_2));
                            }
                        }
                        if (!Smethod7(leadPoint3.LeadOutPoint, originPoint))
                        {
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint3.LeadOutPoint, ref originPoint, ref double_, ref double_2));
                        }
                        _ = stringBuilder2.AppendLine("8");
                        Method25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                        continue;
                    }
                    _ = leadPoint2.OriginalDrawObject;
                    if (!LeadPoint.Smethod5(leadPoint2.DrawObjects))
                    {
                        if (leadPoint2.DrawObjects.First().ShapeParam.HasBevel())
                        {
                            double sheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(leadPoint2.DrawObjects.First().ShapeParam.Bevel, bevelCuttingType, list_);
                            double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence, configuration);
                        }
                        else
                        {
                            double_4 = num;
                        }
                        Smethod12(double_3, double_4, ref stringBuilder_);
                        if (double_4 > 0.0)
                        {
                            double_3 = double_4;
                        }
                        originPoint = new UnitPoint(double_, double_2);
                        _ = stringBuilder.AppendLine("5");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("78");
                        }
                        string text = Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2);
                        string text2 = Smethod16(leadPoint2.LeadInObject, bevelCuttingType);
                        _ = stringBuilder_2.AppendLine(text + text2);
                        _ = stringBuilder2.AppendLine("6");
                        Method25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                        _ = leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("77");
                        }
                        if (leadPoint != null)
                        {
                            bool flag2 = false;
                            if (leadPoint.Type != BevelCuttingType.Side)
                            {
                                flag2 = true;
                            }
                            else
                            {
                                IDrawObject? drawObject = leadPoint.DrawObjects.LastOrDefault();
                                if (drawObject != null && LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                                {
                                    flag2 = true;
                                }
                            }
                            if (flag2)
                            {
                                if (leadPoint2.LeadInObject != null && leadPoint2.LeadInObject.ShapeParam.Bevel != null)
                                {
                                    double cAxisStartAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                                    _ = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
                                    _ = Smethod17(leadPoint2.LeadInObject, cAxisStartAngle, bevelCuttingType);
                                }
                                Smethod8();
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
                                if (Method30(leadPoint2.LeadInObject))
                                {
                                    UnitPoint unitPoint_3 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    empty2 = Smethod18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
                                    ArcParameter? arcParameter = leadPoint2.LeadInObject.ShapeParam as ArcParameter;
                                    _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_2, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_3) + ((arcParameter.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                }
                            }
                            else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
                            {
                                empty2 = Smethod18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (Method30(leadPoint2.LeadInObject))
                            {
                                UnitPoint unitPoint_4 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                empty2 = Smethod18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
                                ArcParameter? arcParameter2 = leadPoint2.LeadInObject.ShapeParam as ArcParameter;
                                _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_2, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_4) + ((arcParameter2.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                            }
                        }
                        else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
                        {
                            empty2 = Smethod18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                        }
                        List<IDrawObject> list_2 = leadPoint2.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint2);
                        ShapeHelper.ArrangeShapesInStartEndFormat(ref list_2);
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
                        bool flag3 = false;
                        for (int k = 0; k < list_2.Count; k++)
                        {
                            IDrawObject drawObject3 = list_2[k];
                            string value3 = string.Empty;
                            bevelCuttingType = BevelCuttingType.Side;
                            if (k > 0)
                            {
                                drawObject2 = list_2[k - 1];
                                bevelCuttingType_2 = BevelCuttingType.Side;
                                double_7 = 0.0;
                                if (flag && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                {
                                    if (drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                    {
                                        if (k + 1 < list_2.Count && drawObject2.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            if (drawObject3.ObjectType != CommonEnums.eShape.Line)
                                            {
                                                value3 = "78";
                                            }
                                            else
                                            {
                                                IDrawObject drawObject4 = list_2[k + 1];
                                                if (drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                                {
                                                    LineParameter? lineParameter = drawObject2.ShapeParam as LineParameter;
                                                    LineParameter? lineParameter2 = drawObject3.ShapeParam as LineParameter;
                                                    LineParameter? lineParameter3 = drawObject4.ShapeParam as LineParameter;
                                                    if (!lineParameter2.Angle.EqualsInPrecision4(lineParameter.Angle) && !lineParameter2.Angle.EqualsInPrecision4(lineParameter3.Angle))
                                                    {
                                                        value3 = "78";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        value3 = "77";
                                    }
                                }
                                if (drawObject2 != null && drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    flag3 = true;
                                }
                                else
                                {
                                    flag3 = false;
                                    if (drawObject3.ShapeParam.Bevel != null)
                                    {
                                        if (drawObject3.ShapeParam.Bevel.FeedRate == 0.0)
                                        {
                                            double sheetThicknessBasedOnCurrentCuttingSequence2 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
                                            double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence2, configuration);
                                        }
                                        else
                                        {
                                            double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
                                        }
                                        Smethod12(double_3, double_4, ref stringBuilder_2);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    else
                                    {
                                        if (drawObject3.ShapeParam.HasBevel())
                                        {
                                            double sheetThicknessBasedOnCurrentCuttingSequence3 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
                                            double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence3, configuration);
                                        }
                                        else
                                        {
                                            double_4 = num;
                                        }
                                        Smethod12(double_3, double_4, ref stringBuilder_);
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
                                        if (!Smethod7(curveTool.CurveParam.StartPoint, originPoint))
                                        {
                                            empty2 = Smethod18(curveTool.CurveParam.StartPoint, originPoint, drawObject2, ref double_7, bevelCuttingType_2);
                                            _ = stringBuilder_2.AppendLine(Smethod6(curveTool.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                            if (flag3)
                                            {
                                                flag3 = false;
                                                if (drawObject3.ShapeParam.Bevel != null)
                                                {
                                                    double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    if (drawObject3.ShapeParam.HasBevel())
                                                    {
                                                        double sheetThicknessBasedOnCurrentCuttingSequence5 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
                                                        double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence5, configuration);
                                                    }
                                                    else
                                                    {
                                                        double_4 = num;
                                                    }
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value3);
                                            }
                                        }
                                        UnitPoint unitPoint_7 = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        empty2 = Smethod13(curveTool, double_8, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(curveTool.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        continue;
                                    }
                                case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                                    {
                                        CircleTool circleTool = circle;
                                        UnitPoint unitPoint_6 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                                        if (!Smethod7(unitPoint_6, originPoint))
                                        {
                                            empty2 = Smethod19(circleTool.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                            _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_6, ref originPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint unitPoint = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        empty2 = Smethod18(unitPoint, unitPoint, circleTool, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
                                        originPoint = unitPoint;
                                        continue;
                                    }
                                case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                                    {
                                        ArcTool arcTool = arc;
                                        if (!Smethod7(arcTool.ArcParam.StartPoint, originPoint))
                                        {
                                            empty2 = Smethod18(arcTool.ArcParam.StartPoint, originPoint, drawObject2, ref double_7, bevelCuttingType_2);
                                            _ = stringBuilder_2.AppendLine(Smethod6(arcTool.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                            if (flag3)
                                            {
                                                flag3 = false;
                                                if (drawObject3.ShapeParam.Bevel != null)
                                                {
                                                    double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    if (drawObject3.ShapeParam.HasBevel())
                                                    {
                                                        double sheetThicknessBasedOnCurrentCuttingSequence4 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
                                                        double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence4, configuration);
                                                    }
                                                    else
                                                    {
                                                        double_4 = num;
                                                    }
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value3);
                                            }
                                        }
                                        UnitPoint unitPoint_5 = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        empty2 = Smethod13(arcTool, double_8, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(arcTool.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (Smethod7(polylinePoints2[l], originPoint))
                                {
                                    continue;
                                }
                                empty2 = l == 0 && drawObject2 != null
                                    ? Smethod19(drawObject2.ShapeParam.Bevel, ref double_7, bevelCuttingType_2)
                                    : (l <= 0) ? string_3 : Smethod19(drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints2[l], ref originPoint, ref double_, ref double_2) + empty2);
                                if (!flag3)
                                {
                                    continue;
                                }
                                flag3 = false;
                                if (drawObject3.ShapeParam.Bevel != null)
                                {
                                    if (drawObject3.ShapeParam.Bevel.FeedRate == 0.0)
                                    {
                                        double sheetThicknessBasedOnCurrentCuttingSequence6 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
                                        double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence6, configuration);
                                    }
                                    else
                                    {
                                        double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
                                    }
                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                    if (double_4 > 0.0)
                                    {
                                        double_3 = double_4;
                                    }
                                }
                                else
                                {
                                    if (drawObject3.ShapeParam.HasBevel())
                                    {
                                        double sheetThicknessBasedOnCurrentCuttingSequence7 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
                                        double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence7, configuration);
                                    }
                                    else
                                    {
                                        double_4 = num;
                                    }
                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                    if (double_4 > 0.0)
                                    {
                                        double_3 = double_4;
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
                            {
                                _ = stringBuilder_2.AppendLine(value3);
                            }
                            if (k == list_2.Count - 1 && !Smethod7(polylinePoints2[^1], originPoint))
                            {
                                if (drawObject3.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
                                {
                                    bevelCuttingType = (drawObject3.ShapeParam.Bevel.TopHeight > 0.0) ? BevelCuttingType.Top : BevelCuttingType.Bottom;
                                    double_5 = drawObject3.ShapeParam.Bevel.CAxisEndAngle;
                                }
                                empty2 = Smethod19(drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints2[^1], ref originPoint, ref double_, ref double_2) + empty2);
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
                                            if (!Smethod7(unitPoint_8, originPoint))
                                            {
                                                empty2 = Smethod19(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                                _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
                                            }
                                            UnitPoint unitPoint_9 = new()
                                            {
                                                X = originPoint.XWhole,
                                                Y = originPoint.YWhole
                                            };
                                            empty2 = Smethod18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
                                            ArcParameter? arcParameter3 = leadPoint2.LeadOutObject.ShapeParam as ArcParameter;
                                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_9) + ((arcParameter3.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        }
                                    }
                                    else if (leadPoint2.LeadOutLength > 0.0)
                                    {
                                        empty2 = Smethod18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                    }
                                }
                                else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                                {
                                    if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                    {
                                        if (!Smethod7(unitPoint_8, originPoint))
                                        {
                                            empty2 = Smethod19(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                            _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint unitPoint_10 = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        empty2 = Smethod18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
                                        ArcParameter? arcParameter4 = leadPoint2.LeadOutObject.ShapeParam as ArcParameter;
                                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_10) + ((arcParameter4.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    }
                                }
                                else if (leadPoint2.LeadOutLength > 0.0)
                                {
                                    empty2 = Smethod18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
                                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                }
                            }
                            _ = stringBuilder2.AppendLine("8");
                        }
                        Method25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                    }
                    else
                    {
                        if (leadPoint2.LeadInObject.ShapeParam.Bevel != null && !leadPoint2.LeadInObject.ShapeParam.Bevel.IsTemp)
                        {
                            double_4 = leadPoint2.LeadInObject.ShapeParam.Bevel.FeedRate;
                            Smethod12(double_3, double_4, ref stringBuilder_);
                            if (double_4 > 0.0)
                            {
                                double_3 = double_4;
                            }
                        }
                        else
                        {
                            if (leadPoint2.LeadInObject.ShapeParam.HasBevel())
                            {
                                double sheetThicknessBasedOnCurrentCuttingSequence8 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(leadPoint2.LeadInObject.ShapeParam.Bevel, bevelCuttingType, list_);
                                double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence8, configuration);
                            }
                            else
                            {
                                double_4 = num;
                            }
                            Smethod12(double_3, double_4, ref stringBuilder_);
                            if (double_4 > 0.0)
                            {
                                double_3 = double_4;
                            }
                        }
                        originPoint = new UnitPoint(double_, double_2);
                        _ = stringBuilder.AppendLine("5");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("78");
                        }

                        _ = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                        double double_9 = (leadPoint2.LeadInObject.ShapeParam.Bevel == null) ? 0.0 : leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                        string text5 = Smethod20(leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + text5);
                        IBevel? bevel = (leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel;
                        if (bevel != null && leadPoint2.IsBevelPiercing)
                        {
                            double cAxisStartAngle2 = bevel.CAxisStartAngle;
                            double num2 = (bevelCuttingType == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                            string text6 = (cAxisStartAngle2 >= 0.0) ? ("+" + cAxisStartAngle2) : cAxisStartAngle2.ToString(CultureInfo.CurrentCulture);
                            string text7 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                            string value4 = "+0+0#" + text6 + text7.ToString();
                            _ = stringBuilder_2.AppendLine(value4);
                        }
                        _ = stringBuilder2.AppendLine("6");
                        Method25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                        _ = leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                        if (configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder.AppendLine("77");
                        }

                        UnitPoint unitPoint_12 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                        double num3;
                        double num4;
                        double num5;
                        double_5 = (leadPoint2.LeadInObject.ShapeParam.Bevel == null) ? 0.0 : leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                        double double_10 = (leadPoint2.LeadInObject.ShapeParam.Bevel == null) ? 0.0 : leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
                        num5 = double_5;
                        string empty3;
                        if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                            {
                                if (Method30(leadPoint2.LeadInObject))
                                {
                                    UnitPoint unitPoint_13 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    empty3 = Smethod10(leadPoint2.LeadInObject, num5, double_5, bevelCuttingType);
                                    empty2 = Smethod20(leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty3))
                                    {
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_12, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_13) + "+" + empty2);
                                    num5 = double_10;
                                }
                            }
                            else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
                            {
                                empty3 = Smethod10(leadPoint2.LeadInObject, num5, double_5, bevelCuttingType);
                                empty2 = Smethod20(leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
                                Smethod8();
                                if (Smethod9(ref stringBuilder_2, empty3))
                                {
                                    num5 = double_10;
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (Method30(leadPoint2.LeadInObject))
                            {
                                UnitPoint unitPoint_14 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                empty3 = Smethod10(leadPoint2.LeadInObject, num5, double_5, bevelCuttingType);
                                empty2 = Smethod20(leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
                                Smethod8();
                                if (Smethod9(ref stringBuilder_2, empty3))
                                {
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_12, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_14) + "+" + empty2);
                                num5 = double_10;
                            }
                        }
                        else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
                        {
                            empty3 = Smethod10(leadPoint2.LeadInObject, num5, double_5, bevelCuttingType);
                            empty2 = Smethod20(leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
                            Smethod8();
                            if (Smethod9(ref stringBuilder_2, empty3))
                            {
                                num5 = double_10;
                            }
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                        }
                        List<IDrawObject> leadPointDrawingBasedOnCuttingDirection = leadPoint2.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint2);
                        bool flag4 = false;
                        bool bool_ = true;
                        List<IDrawObject> middleLoopObjects = LoopHelper.GetMiddleLoopObjects(leadPointDrawingBasedOnCuttingDirection);
                        if (middleLoopObjects.IsNullOrEmpty())
                        {
                            bool_ = false;
                        }
                        IDrawObject? drawObject5 = null;
                        bool flag5 = false;
                        for (int m = 0; m < leadPointDrawingBasedOnCuttingDirection.Count; m++)
                        {
                            IDrawObject drawObject6 = leadPointDrawingBasedOnCuttingDirection[m];
                            if (drawObject6.ShapeParam.HasBevel())
                            {
                                num3 = double_5;
                                num4 = double_10;
                                double_5 = drawObject6.ShapeParam.Bevel.CAxisStartAngle;
                                double_10 = drawObject6.ShapeParam.Bevel.CAxisEndAngle;
                                _ = drawObject6.ShapeParam.Bevel.TopAngle > 0.0 ? drawObject6.ShapeParam.Bevel.TopAngle : drawObject6.ShapeParam.Bevel.BottomAngle;
                            }
                            else
                            {
                                num3 = double_5;
                                num4 = double_10;
                            }
                            string value5 = string.Empty;
                            if (m > 0)
                            {
                                drawObject5 = leadPointDrawingBasedOnCuttingDirection[m - 1];
                                if (flag && drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                {
                                    if (drawObject6.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                    {
                                        if (m + 1 < leadPointDrawingBasedOnCuttingDirection.Count && drawObject5.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            if (drawObject6.ObjectType != CommonEnums.eShape.Line)
                                            {
                                                value5 = "78";
                                            }
                                            else
                                            {
                                                IDrawObject drawObject7 = leadPointDrawingBasedOnCuttingDirection[m + 1];
                                                if (drawObject7.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                                {
                                                    LineParameter? lineParameter4 = drawObject5.ShapeParam as LineParameter;
                                                    LineParameter? lineParameter5 = drawObject6.ShapeParam as LineParameter;
                                                    LineParameter? lineParameter6 = drawObject7.ShapeParam as LineParameter;
                                                    if (!lineParameter5.Angle.EqualsInPrecision4(lineParameter4.Angle) && !lineParameter5.Angle.EqualsInPrecision4(lineParameter6.Angle))
                                                    {
                                                        value5 = "78";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        value5 = "77";
                                    }
                                }
                                if (drawObject5 != null && drawObject5.ObjectType == CommonEnums.eShape.Line)
                                {
                                    flag5 = true;
                                }
                                else
                                {
                                    flag5 = false;
                                    if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                                    {
                                        double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                        Smethod12(double_3, double_4, ref stringBuilder_2);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    else
                                    {
                                        if (drawObject6.ShapeParam.HasBevel())
                                        {
                                            double sheetThicknessBasedOnCurrentCuttingSequence9 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
                                            double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence9, configuration);
                                        }
                                        else
                                        {
                                            double_4 = num;
                                        }
                                        Smethod12(double_3, double_4, ref stringBuilder_2);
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
                                        if (!Smethod7(curveTool2.CurveParam.StartPoint, originPoint))
                                        {
                                            if (drawObject5 == null && m == 0)
                                            {
                                                empty3 = Smethod10(leadPoint2.LeadInObject, num5, num3, bevelCuttingType);
                                                empty2 = Smethod23(leadPoint2.LeadInObject, num4, bevelCuttingType);
                                                Smethod8();
                                                if (Smethod9(ref stringBuilder_2, empty3))
                                                {
                                                    num5 = num4;
                                                }
                                                _ = stringBuilder_2.AppendLine(Smethod6(curveTool2.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                                if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value5);
                                                }
                                            }
                                            else
                                            {
                                                if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
                                                {
                                                    double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    if (drawObject5.ShapeParam.HasBevel())
                                                    {
                                                        double sheetThicknessBasedOnCurrentCuttingSequence12 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject5.ShapeParam.Bevel, bevelCuttingType, list_);
                                                        double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence12, configuration);
                                                    }
                                                    else
                                                    {
                                                        double_4 = num;
                                                    }
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                empty3 = Smethod10(drawObject5, num5, num3, bevelCuttingType);
                                                empty2 = Smethod23(drawObject5, num4, bevelCuttingType);
                                                Smethod8();
                                                if (Smethod9(ref stringBuilder_2, empty3))
                                                {
                                                    num5 = num4;
                                                }
                                                if (flag4 = Smethod26(drawObject5, middleLoopObjects, bool_))
                                                {
                                                    _ = stringBuilder_2.AppendLine(value);
                                                }
                                                _ = stringBuilder_2.AppendLine(Smethod6(curveTool2.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                                if (flag4)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value2);
                                                }
                                                if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value5);
                                                }
                                            }
                                        }
                                        if (flag5)
                                        {
                                            flag5 = false;
                                            if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                                            {
                                                double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                                Smethod12(double_3, double_4, ref stringBuilder_2);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                            else
                                            {
                                                if (drawObject6.ShapeParam.HasBevel())
                                                {
                                                    double sheetThicknessBasedOnCurrentCuttingSequence13 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
                                                    double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence13, configuration);
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                }
                                                Smethod12(double_3, double_4, ref stringBuilder_2);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                        }
                                        UnitPoint unitPoint_16 = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        empty3 = Smethod10(curveTool2, num5, double_5, bevelCuttingType);
                                        empty2 = Smethod23(curveTool2, double_10, bevelCuttingType);
                                        Smethod8();
                                        if (Smethod9(ref stringBuilder_2, empty3))
                                        {
                                        }
                                        if (flag4 = Smethod26(curveTool2, middleLoopObjects, bool_))
                                        {
                                            _ = stringBuilder_2.AppendLine(value);
                                        }
                                        _ = stringBuilder_2.AppendLine(Smethod6(curveTool2.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(curveTool2.CurveParam.CenterPoint, ref unitPoint_16) + ((curveTool2.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        num5 = double_10;
                                        if (flag4)
                                        {
                                            flag4 = false;
                                            _ = stringBuilder_2.AppendLine(value2);
                                        }
                                        continue;
                                    }
                                case CircleTool circle2 when circle2.ObjectType == CommonEnums.eShape.Circle:
                                    {
                                        CircleTool circleTool2 = circle2;
                                        unitPoint_12 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                                        empty3 = Smethod10(circleTool2, num5, double_5, bevelCuttingType);
                                        empty2 = Smethod24(circleTool2.ShapeParam.Bevel, double_10, bevelCuttingType);
                                        Smethod8();
                                        if (Smethod9(ref stringBuilder_2, empty3))
                                        {
                                            num5 = double_10;
                                        }
                                        _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_12, ref originPoint, ref double_, ref double_2) + empty2);
                                        UnitPoint unitPoint2 = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        empty3 = Smethod10(circleTool2, num5, double_5, bevelCuttingType);
                                        empty2 = Smethod23(circleTool2, double_10, bevelCuttingType);
                                        Smethod8();
                                        if (Smethod9(ref stringBuilder_2, empty3))
                                        {
                                        }
                                        _ = stringBuilder_2.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool2.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
                                        num5 = double_10;
                                        originPoint = unitPoint2;
                                        continue;
                                    }
                                case ArcTool arc2 when arc2.ObjectType == CommonEnums.eShape.Arc:
                                    {
                                        ArcTool arcTool2 = arc2;
                                        if (!Smethod7(arcTool2.ArcParam.StartPoint, originPoint))
                                        {
                                            if (drawObject5 == null && m == 0)
                                            {
                                                empty3 = Smethod10(leadPoint2.LeadInObject, num5, num3, bevelCuttingType);
                                                empty2 = Smethod23(leadPoint2.LeadInObject, num4, bevelCuttingType);
                                                Smethod8();
                                                if (Smethod9(ref stringBuilder_2, empty3))
                                                {
                                                    num5 = num4;
                                                }
                                                _ = stringBuilder_2.AppendLine(Smethod6(arcTool2.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                                if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value5);
                                                }
                                            }
                                            else
                                            {
                                                if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
                                                {
                                                    double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                else
                                                {
                                                    if (drawObject5.ShapeParam.HasBevel())
                                                    {
                                                        double sheetThicknessBasedOnCurrentCuttingSequence10 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject5.ShapeParam.Bevel, bevelCuttingType, list_);
                                                        double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence10, configuration);
                                                    }
                                                    else
                                                    {
                                                        double_4 = num;
                                                    }
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                                empty3 = Smethod10(drawObject5, num5, num3, bevelCuttingType);
                                                empty2 = Smethod23(drawObject5, num4, bevelCuttingType);
                                                Smethod8();
                                                if (Smethod9(ref stringBuilder_2, empty3))
                                                {
                                                    num5 = num4;
                                                }
                                                if (flag4 = Smethod26(drawObject5, middleLoopObjects, bool_))
                                                {
                                                    _ = stringBuilder_2.AppendLine(value);
                                                }
                                                _ = stringBuilder_2.AppendLine(Smethod6(arcTool2.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                                if (flag4)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value2);
                                                }
                                                if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
                                                {
                                                    _ = stringBuilder_2.AppendLine(value5);
                                                }
                                            }
                                        }
                                        if (flag5)
                                        {
                                            flag5 = false;
                                            if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                                            {
                                                double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                                Smethod12(double_3, double_4, ref stringBuilder_2);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                            else
                                            {
                                                if (drawObject6.ShapeParam.HasBevel())
                                                {
                                                    double sheetThicknessBasedOnCurrentCuttingSequence11 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
                                                    double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence11, configuration);
                                                }
                                                else
                                                {
                                                    double_4 = num;
                                                }
                                                Smethod12(double_3, double_4, ref stringBuilder_2);
                                                if (double_4 > 0.0)
                                                {
                                                    double_3 = double_4;
                                                }
                                            }
                                        }
                                        UnitPoint unitPoint_15 = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        empty3 = Smethod10(arcTool2, num5, double_5, bevelCuttingType);
                                        empty2 = Smethod23(arcTool2, double_10, bevelCuttingType);
                                        Smethod8();
                                        if (Smethod9(ref stringBuilder_2, empty3))
                                        {
                                        }
                                        if (flag4 = Smethod26(arcTool2, middleLoopObjects, bool_))
                                        {
                                            _ = stringBuilder_2.AppendLine(value);
                                        }
                                        _ = stringBuilder_2.AppendLine(Smethod6(arcTool2.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(arcTool2.ArcParam.CenterPoint, ref unitPoint_15) + ((arcTool2.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                        num5 = double_10;
                                        if (flag4)
                                        {
                                            flag4 = false;
                                            _ = stringBuilder_2.AppendLine(value2);
                                        }
                                        continue;
                                    }
                                default:
                                    break;
                            }
                            UnitPoint[] polylinePoints3 = drawObject6.GetPolylinePoints(isAllPoints: true);
                            for (int n = 0; n < polylinePoints3.Length - 1; n++)
                            {
                                if (Smethod7(polylinePoints3[n], originPoint))
                                {
                                    continue;
                                }
                                if (n == 0)
                                {
                                    if (drawObject5 == null)
                                    {
                                        empty3 = Smethod10(leadPoint2.LeadInObject, num5, num3, bevelCuttingType);
                                        empty2 = Smethod23(leadPoint2.LeadInObject, num4, bevelCuttingType);
                                        Smethod8();
                                        if (Smethod9(ref stringBuilder_2, empty3))
                                        {
                                            num5 = num4;
                                        }
                                    }
                                    else
                                    {
                                        if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
                                        {
                                            double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
                                            Smethod12(double_3, double_4, ref stringBuilder_2);
                                            if (double_4 > 0.0)
                                            {
                                                double_3 = double_4;
                                            }
                                        }
                                        else
                                        {
                                            if (drawObject5.ShapeParam.HasBevel())
                                            {
                                                double sheetThicknessBasedOnCurrentCuttingSequence14 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject5.ShapeParam.Bevel, bevelCuttingType, list_);
                                                double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence14, configuration);
                                            }
                                            else
                                            {
                                                double_4 = num;
                                            }
                                            Smethod12(double_3, double_4, ref stringBuilder_2);
                                            if (double_4 > 0.0)
                                            {
                                                double_3 = double_4;
                                            }
                                        }
                                        empty3 = Smethod10(drawObject5, num5, num3, bevelCuttingType);
                                        empty2 = Smethod23(drawObject5, num4, bevelCuttingType);
                                        Smethod8();
                                        if (Smethod9(ref stringBuilder_2, empty3))
                                        {
                                            num5 = num4;
                                        }
                                        if (flag4 = Smethod26(drawObject5, middleLoopObjects, bool_))
                                        {
                                            _ = stringBuilder_2.AppendLine(value);
                                        }
                                    }
                                }
                                else
                                {
                                    if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                                    {
                                        double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                        Smethod12(double_3, double_4, ref stringBuilder_2);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    else
                                    {
                                        if (drawObject6.ShapeParam.HasBevel())
                                        {
                                            double sheetThicknessBasedOnCurrentCuttingSequence15 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
                                            double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence15, configuration);
                                        }
                                        else
                                        {
                                            double_4 = num;
                                        }
                                        Smethod12(double_3, double_4, ref stringBuilder_2);
                                        if (double_4 > 0.0)
                                        {
                                            double_3 = double_4;
                                        }
                                    }
                                    empty3 = Smethod10(drawObject6, num5, num3, bevelCuttingType);
                                    empty2 = Smethod24(drawObject6.ShapeParam.Bevel, num4, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty3))
                                    {
                                        num5 = num4;
                                    }
                                    if (flag4 = Smethod26(drawObject6, middleLoopObjects, bool_))
                                    {
                                        _ = stringBuilder_2.AppendLine(value);
                                    }
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints3[n], ref originPoint, ref double_, ref double_2) + empty2);
                                if (flag4)
                                {
                                    flag4 = false;
                                    _ = stringBuilder_2.AppendLine(value2);
                                }
                            }
                            if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
                            {
                                _ = stringBuilder_2.AppendLine(value5);
                            }
                            if (m != leadPointDrawingBasedOnCuttingDirection.Count - 1 || Smethod7(polylinePoints3[^1], originPoint))
                            {
                                continue;
                            }
                            if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
                            {
                                double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
                                Smethod12(double_3, double_4, ref stringBuilder_2);
                                if (double_4 > 0.0)
                                {
                                    double_3 = double_4;
                                }
                            }
                            else
                            {
                                if (drawObject6.ShapeParam.HasBevel())
                                {
                                    double sheetThicknessBasedOnCurrentCuttingSequence16 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
                                    double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence16, configuration);
                                }
                                else
                                {
                                    double_4 = num;
                                }
                                Smethod12(double_3, double_4, ref stringBuilder_2);
                                if (double_4 > 0.0)
                                {
                                    double_3 = double_4;
                                }
                            }
                            empty2 = Smethod24(drawObject6.ShapeParam.Bevel, double_10, bevelCuttingType);
                            empty3 = Smethod10(drawObject6, num5, double_5, bevelCuttingType);
                            Smethod8();
                            if (Smethod9(ref stringBuilder_2, empty3))
                            {
                                num5 = double_10;
                            }
                            if (flag4 = Smethod26(drawObject6, middleLoopObjects, bool_))
                            {
                                _ = stringBuilder_2.AppendLine(value);
                            }
                            _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints3[^1], ref originPoint, ref double_, ref double_2) + empty2);
                            if (flag4)
                            {
                                flag4 = false;
                                _ = stringBuilder_2.AppendLine(value2);
                            }
                        }
                        if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
                        {
                            _ = stringBuilder2.AppendLine("10");
                        }
                        else
                        {
                            UnitPoint unitPoint_17 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape;
                            if (leadPoint2.LeadOutObject.ShapeParam.HasBevel())
                            {
                                double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
                                double_10 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
                            }
                            if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                            {
                                if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                                {
                                    if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                    {
                                        if (!Smethod7(unitPoint_17, originPoint))
                                        {
                                            empty2 = Smethod21(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                            _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_17, ref originPoint, ref double_, ref double_2) + empty2);
                                        }
                                        UnitPoint unitPoint_18 = new()
                                        {
                                            X = originPoint.XWhole,
                                            Y = originPoint.YWhole
                                        };
                                        empty3 = Smethod10(leadPoint2.LeadOutObject, num5, double_5, bevelCuttingType);
                                        empty2 = Smethod20(leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
                                        Smethod8();
                                        if (Smethod9(ref stringBuilder_2, empty3))
                                        {
                                        }
                                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_18) + "+" + empty2);
                                    }
                                }
                                else if (leadPoint2.LeadOutLength > 0.0)
                                {
                                    empty3 = Smethod10(leadPoint2.LeadOutObject, num5, double_5, bevelCuttingType);
                                    empty2 = Smethod20(leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty3))
                                    {
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                }
                            }
                            else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                            {
                                if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                {
                                    if (!Smethod7(unitPoint_17, originPoint))
                                    {
                                        empty2 = Smethod21(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_17, ref originPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_19 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    empty3 = Smethod10(leadPoint2.LeadOutObject, num5, double_5, bevelCuttingType);
                                    empty2 = Smethod20(leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty3))
                                    {
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_19) + "+" + empty2);
                                }
                            }
                            else if (leadPoint2.LeadOutLength > 0.0)
                            {
                                empty3 = Smethod10(leadPoint2.LeadOutObject, num5, double_5, bevelCuttingType);
                                empty2 = Smethod20(leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
                                Smethod8();
                                if (Smethod9(ref stringBuilder_2, empty3))
                                {
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
                            }
                            _ = stringBuilder2.AppendLine("8");
                        }
                        Method25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                    }
                }
                else
                {
                    bool flag6 = false;
                    double sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(leadPoint2.DrawObjects.First().ShapeParam.Bevel, bevelCuttingType, list_);
                    double double_11 = (bevelCuttingType == BevelCuttingType.Bottom) ? leadPoint2.DrawObjects.First().ShapeParam.Bevel.BottomAngle : leadPoint2.DrawObjects.First().ShapeParam.Bevel.TopAngle;
                    double_4 = BevelOffset.GetBevelCuttingSpeed(double_11, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
                    Smethod12(double_3, double_4, ref stringBuilder_);
                    if (double_4 > 0.0)
                    {
                        double_3 = double_4;
                    }
                    originPoint = new UnitPoint(double_, double_2);
                    _ = stringBuilder.AppendLine("5");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = stringBuilder.AppendLine("78");
                    }
                    double double_12 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                    empty2 = Smethod19(leadPoint2.LeadInObject.ShapeParam.Bevel, ref double_12, bevelCuttingType);
                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                    IBevel bevel2 = (leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel;
                    if (bevel2 != null && leadPoint2.IsBevelPiercing)
                    {
                        double cAxisStartAngle3 = bevel2.CAxisStartAngle;
                        double num6 = (bevelCuttingType == BevelCuttingType.Top) ? bevel2.TopAngle : bevel2.BottomAngle;
                        string text8 = (cAxisStartAngle3 >= 0.0) ? ("+" + cAxisStartAngle3) : cAxisStartAngle3.ToString(CultureInfo.CurrentCulture);
                        string text9 = (num6 >= 0.0) ? ("+" + num6) : num6.ToString(CultureInfo.CurrentCulture);
                        string value6 = "+0+0#" + text8 + text9.ToString();
                        _ = stringBuilder_2.AppendLine(value6);
                    }
                    _ = stringBuilder2.AppendLine("6");
                    Method25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                    _ = leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking ? stringBuilder.AppendLine("9") : stringBuilder.AppendLine("7");
                    if (configuration.BevelSetting.HeightControl)
                    {
                        _ = stringBuilder.AppendLine("77");
                    }

                    UnitPoint unitPoint_20 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                    double num7;
                    double num8;
                    double num9;
                    double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                    double double_13 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
                    num9 = double_5;
                    string empty4;
                    if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (Method30(leadPoint2.LeadInObject))
                            {
                                UnitPoint unitPoint_21 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                empty4 = Smethod11(leadPoint2.LeadInObject, num9, double_5, bevelCuttingType);
                                empty2 = Smethod18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_13, bevelCuttingType);
                                Smethod8();
                                if (Smethod9(ref stringBuilder_2, empty4))
                                {
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_20, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_21) + "+" + empty2);
                                num9 = double_13;
                            }
                        }
                        else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
                        {
                            empty4 = Smethod11(leadPoint2.LeadInObject, num9, double_5, bevelCuttingType);
                            empty2 = Smethod18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_13, bevelCuttingType);
                            Smethod8();
                            if (Smethod9(ref stringBuilder_2, empty4))
                            {
                                num9 = double_13;
                            }
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                    {
                        if (Method30(leadPoint2.LeadInObject))
                        {
                            UnitPoint unitPoint_22 = new()
                            {
                                X = originPoint.XWhole,
                                Y = originPoint.YWhole
                            };
                            empty4 = Smethod11(leadPoint2.LeadInObject, num9, double_5, bevelCuttingType);
                            empty2 = Smethod18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_13, bevelCuttingType);
                            Smethod8();
                            if (Smethod9(ref stringBuilder_2, empty4))
                            {
                            }
                            _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_20, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_22) + "+" + empty2);
                            num9 = double_13;
                        }
                    }
                    else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
                    {
                        empty4 = Smethod11(leadPoint2.LeadInObject, num9, double_5, bevelCuttingType);
                        empty2 = Smethod18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_13, bevelCuttingType);
                        Smethod8();
                        if (Smethod9(ref stringBuilder_2, empty4))
                        {
                            num9 = double_13;
                        }
                        _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                    }
                    List<IDrawObject> leadPointDrawingBasedOnCuttingDirection2 = leadPoint2.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint2);
                    bool flag7;
                    bool bool_2 = true;
                    List<IDrawObject> middleLoopObjects2 = LoopHelper.GetMiddleLoopObjects(leadPointDrawingBasedOnCuttingDirection2);
                    if (middleLoopObjects2.IsNullOrEmpty())
                    {
                        bool_2 = false;
                    }
                    IDrawObject? drawObject8 = null;
                    for (int num10 = 0; num10 < leadPointDrawingBasedOnCuttingDirection2.Count; num10++)
                    {
                        IDrawObject drawObject9 = leadPointDrawingBasedOnCuttingDirection2[num10];
                        num7 = double_5;
                        num8 = double_13;
                        double double_14 = (bevelCuttingType == BevelCuttingType.Top) ? drawObject9.ShapeParam.Bevel.TopAngle : drawObject9.ShapeParam.Bevel.BottomAngle;
                        double_5 = drawObject9.ShapeParam.Bevel.CAxisStartAngle;
                        double_13 = drawObject9.ShapeParam.Bevel.CAxisEndAngle;
                        string value7 = string.Empty;
                        if (num10 > 0)
                        {
                            drawObject8 = leadPointDrawingBasedOnCuttingDirection2[num10 - 1];
                            if (flag && drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                            {
                                if (drawObject9.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                {
                                    if (num10 + 1 < leadPointDrawingBasedOnCuttingDirection2.Count && drawObject8.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        if (drawObject9.ObjectType != CommonEnums.eShape.Line)
                                        {
                                            value7 = "78";
                                        }
                                        else
                                        {
                                            IDrawObject drawObject10 = leadPointDrawingBasedOnCuttingDirection2[num10 + 1];
                                            if (drawObject10.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                                            {
                                                LineParameter? lineParameter7 = drawObject8.ShapeParam as LineParameter;
                                                LineParameter? lineParameter8 = drawObject9.ShapeParam as LineParameter;
                                                LineParameter? lineParameter9 = drawObject10.ShapeParam as LineParameter;
                                                if (!lineParameter8.Angle.EqualsInPrecision4(lineParameter7.Angle) && !lineParameter8.Angle.EqualsInPrecision4(lineParameter9.Angle))
                                                {
                                                    value7 = "78";
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    value7 = "77";
                                }
                            }
                            if (drawObject8 != null && drawObject8.ObjectType == CommonEnums.eShape.Line)
                            {
                                flag6 = true;
                            }
                            else
                            {
                                flag6 = false;
                                if (drawObject9.ShapeParam.HasBevel())
                                {
                                    sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
                                    double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                    if (double_4 > 0.0)
                                    {
                                        double_3 = double_4;
                                    }
                                }
                            }
                        }
                        switch (drawObject9)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.eShape.Curve:
                                {
                                    CurveTool curveTool3 = curve3;
                                    if (!Smethod7(curveTool3.CurveParam.StartPoint, originPoint))
                                    {
                                        if (drawObject8 == null && num10 == 0)
                                        {
                                            empty4 = Smethod11(leadPoint2.LeadInObject, num9, num7, bevelCuttingType);
                                            empty2 = Smethod13(leadPoint2.LeadInObject, num8, bevelCuttingType);
                                            Smethod8();
                                            if (Smethod9(ref stringBuilder_2, empty4))
                                            {
                                                num9 = num8;
                                            }
                                            _ = stringBuilder_2.AppendLine(Smethod6(curveTool3.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                            if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value7);
                                            }
                                        }
                                        else
                                        {
                                            if (flag6)
                                            {
                                                flag6 = false;
                                                if (drawObject9.ShapeParam.HasBevel())
                                                {
                                                    sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
                                                    double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                            }
                                            empty4 = Smethod11(drawObject8, num9, num7, bevelCuttingType);
                                            empty2 = Smethod13(drawObject8, num8, bevelCuttingType);
                                            Smethod8();
                                            if (Smethod9(ref stringBuilder_2, empty4))
                                            {
                                                num9 = num8;
                                            }
                                            if (flag7 = Smethod26(drawObject8, middleLoopObjects2, bool_2))
                                            {
                                                _ = stringBuilder_2.AppendLine(value);
                                            }
                                            _ = stringBuilder_2.AppendLine(Smethod6(curveTool3.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                            if (flag7)
                                            {
                                                _ = stringBuilder_2.AppendLine(value2);
                                            }
                                            if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value7);
                                            }
                                        }
                                    }
                                    if (flag6)
                                    {
                                        flag6 = false;
                                        if (drawObject9.ShapeParam.HasBevel())
                                        {
                                            sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
                                            double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
                                            Smethod12(double_3, double_4, ref stringBuilder_2);
                                            if (double_4 > 0.0)
                                            {
                                                double_3 = double_4;
                                            }
                                        }
                                    }
                                    UnitPoint unitPoint_24 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    empty4 = Smethod11(curveTool3, num9, double_5, bevelCuttingType);
                                    empty2 = Smethod13(curveTool3, double_13, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty4))
                                    {
                                    }
                                    if (flag7 = Smethod26(curveTool3, middleLoopObjects2, bool_2))
                                    {
                                        _ = stringBuilder_2.AppendLine(value);
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(curveTool3.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(curveTool3.CurveParam.CenterPoint, ref unitPoint_24) + ((curveTool3.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    num9 = double_13;
                                    if (flag7)
                                    {
                                        _ = stringBuilder_2.AppendLine(value2);
                                    }
                                    continue;
                                }
                            case CircleTool circle3 when circle3.ObjectType == CommonEnums.eShape.Circle:
                                {
                                    CircleTool circleTool3 = circle3;
                                    unitPoint_20 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape;
                                    empty4 = Smethod11(circleTool3, num9, double_5, bevelCuttingType);
                                    empty2 = Smethod14(circleTool3.ShapeParam.Bevel, double_13, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty4))
                                    {
                                        num9 = double_13;
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_20, ref originPoint, ref double_, ref double_2) + empty2);
                                    UnitPoint unitPoint3 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    empty4 = Smethod11(circleTool3, num9, double_5, bevelCuttingType);
                                    empty2 = Smethod13(circleTool3, double_13, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty4))
                                    {
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool3.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
                                    num9 = double_13;
                                    originPoint = unitPoint3;
                                    continue;
                                }
                            case ArcTool arc3 when arc3.ObjectType == CommonEnums.eShape.Arc:
                                {
                                    ArcTool arcTool3 = arc3;
                                    if (!Smethod7(arcTool3.ArcParam.StartPoint, originPoint))
                                    {
                                        if (drawObject8 == null && num10 == 0)
                                        {
                                            empty4 = Smethod11(leadPoint2.LeadInObject, num9, num7, bevelCuttingType);
                                            empty2 = Smethod13(leadPoint2.LeadInObject, num8, bevelCuttingType);
                                            Smethod8();
                                            if (Smethod9(ref stringBuilder_2, empty4))
                                            {
                                                num9 = num8;
                                            }
                                            _ = stringBuilder_2.AppendLine(Smethod6(arcTool3.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                            if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value7);
                                            }
                                        }
                                        else
                                        {
                                            if (flag6)
                                            {
                                                flag6 = false;
                                                if (drawObject9.ShapeParam.HasBevel())
                                                {
                                                    sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
                                                    double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
                                                    Smethod12(double_3, double_4, ref stringBuilder_2);
                                                    if (double_4 > 0.0)
                                                    {
                                                        double_3 = double_4;
                                                    }
                                                }
                                            }
                                            empty4 = Smethod11(drawObject8, num9, num7, bevelCuttingType);
                                            empty2 = Smethod13(drawObject8, num8, bevelCuttingType);
                                            Smethod8();
                                            if (Smethod9(ref stringBuilder_2, empty4))
                                            {
                                                num9 = num8;
                                            }
                                            if (flag7 = Smethod26(drawObject8, middleLoopObjects2, bool_2))
                                            {
                                                _ = stringBuilder_2.AppendLine(value);
                                            }
                                            _ = stringBuilder_2.AppendLine(Smethod6(arcTool3.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                            if (flag7)
                                            {
                                                _ = stringBuilder_2.AppendLine(value2);
                                            }
                                            if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
                                            {
                                                _ = stringBuilder_2.AppendLine(value7);
                                            }
                                        }
                                    }
                                    if (flag6)
                                    {
                                        flag6 = false;
                                        if (drawObject9.ShapeParam.HasBevel())
                                        {
                                            sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
                                            double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
                                            Smethod12(double_3, double_4, ref stringBuilder_2);
                                            if (double_4 > 0.0)
                                            {
                                                double_3 = double_4;
                                            }
                                        }
                                    }
                                    UnitPoint unitPoint_23 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    empty4 = Smethod11(arcTool3, num9, double_5, bevelCuttingType);
                                    empty2 = Smethod13(arcTool3, double_13, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty4))
                                    {
                                    }
                                    if (flag7 = Smethod26(arcTool3, middleLoopObjects2, bool_2))
                                    {
                                        _ = stringBuilder_2.AppendLine(value);
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(arcTool3.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(arcTool3.ArcParam.CenterPoint, ref unitPoint_23) + ((arcTool3.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                    num9 = double_13;
                                    if (flag7)
                                    {
                                        _ = stringBuilder_2.AppendLine(value2);
                                    }
                                    continue;
                                }
                            default:
                                break;
                        }
                        UnitPoint[] polylinePoints4 = drawObject9.GetPolylinePoints(isAllPoints: true);
                        for (int num11 = 0; num11 < polylinePoints4.Length - 1; num11++)
                        {
                            if (Smethod7(polylinePoints4[num11], originPoint))
                            {
                                continue;
                            }
                            if (drawObject8 == null && num10 == 0)
                            {
                                empty4 = Smethod11(drawObject9, num9, num7, bevelCuttingType);
                                empty2 = Smethod14(drawObject9.ShapeParam.Bevel, num8, bevelCuttingType);
                                Smethod8();
                                if (Smethod9(ref stringBuilder_2, empty4))
                                {
                                    num9 = num8;
                                }
                                if (flag7 = Smethod26(drawObject8, middleLoopObjects2, bool_2))
                                {
                                    _ = stringBuilder_2.AppendLine(value);
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints4[num11], ref originPoint, ref double_, ref double_2) + empty2);
                                if (flag7)
                                {
                                    _ = stringBuilder_2.AppendLine(value2);
                                }
                            }
                            else
                            {
                                empty4 = Smethod11(drawObject8, num9, num7, bevelCuttingType);
                                empty2 = Smethod14(drawObject8.ShapeParam.Bevel, num8, bevelCuttingType);
                                Smethod8();
                                if (Smethod9(ref stringBuilder_2, empty4))
                                {
                                    num9 = num8;
                                }
                                if (flag7 = Smethod26(drawObject8, middleLoopObjects2, bool_2))
                                {
                                    _ = stringBuilder_2.AppendLine(value);
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints4[num11], ref originPoint, ref double_, ref double_2) + empty2);
                                if (flag7)
                                {
                                    _ = stringBuilder_2.AppendLine(value2);
                                }
                            }
                            if (!flag6)
                            {
                                continue;
                            }
                            flag6 = false;
                            if (drawObject9.ShapeParam.HasBevel())
                            {
                                sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
                                double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
                                Smethod12(double_3, double_4, ref stringBuilder_2);
                                if (double_4 > 0.0)
                                {
                                    double_3 = double_4;
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
                        {
                            _ = stringBuilder_2.AppendLine(value7);
                        }
                        if (num10 != leadPointDrawingBasedOnCuttingDirection2.Count - 1 || Smethod7(polylinePoints4[^1], originPoint))
                        {
                            continue;
                        }
                        if (flag6)
                        {
                            flag6 = false;
                            if (drawObject9.ShapeParam.HasBevel())
                            {
                                sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
                                double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
                                Smethod12(double_3, double_4, ref stringBuilder_2);
                                if (double_4 > 0.0)
                                {
                                    double_3 = double_4;
                                }
                            }
                        }
                        empty2 = Smethod14(drawObject9.ShapeParam.Bevel, double_13, bevelCuttingType);
                        empty4 = Smethod11(drawObject9, num9, double_5, bevelCuttingType);
                        Smethod8();
                        if (Smethod9(ref stringBuilder_2, empty4))
                        {
                            num9 = double_13;
                        }
                        if (flag7 = Smethod26(drawObject9, middleLoopObjects2, bool_2))
                        {
                            _ = stringBuilder_2.AppendLine(value);
                        }
                        _ = stringBuilder_2.AppendLine(Smethod6(polylinePoints4[^1], ref originPoint, ref double_, ref double_2) + empty2);
                        if (flag7)
                        {
                            _ = stringBuilder_2.AppendLine(value2);
                        }
                    }
                    if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
                    {
                        _ = stringBuilder2.AppendLine("10");
                    }
                    else
                    {
                        UnitPoint unitPoint_25 = leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape;
                        double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
                        double_13 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
                        if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                            {
                                if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                                {
                                    if (!Smethod7(unitPoint_25, originPoint))
                                    {
                                        empty2 = Smethod19(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                        _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_25, ref originPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_26 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    empty4 = Smethod11(leadPoint2.LeadOutObject, num9, double_5, bevelCuttingType);
                                    empty2 = Smethod18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_13, bevelCuttingType);
                                    Smethod8();
                                    if (Smethod9(ref stringBuilder_2, empty4))
                                    {
                                    }
                                    _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_26) + "+" + empty2);
                                }
                            }
                            else if (leadPoint2.LeadOutLength > 0.0)
                            {
                                empty4 = Smethod11(leadPoint2.LeadOutObject, num9, double_5, bevelCuttingType);
                                empty2 = Smethod18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_13, bevelCuttingType);
                                Smethod8();
                                if (Smethod9(ref stringBuilder_2, empty4))
                                {
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
                            {
                                if (!Smethod7(unitPoint_25, originPoint))
                                {
                                    empty2 = Smethod19(leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
                                    _ = stringBuilder_2.AppendLine(Smethod6(unitPoint_25, ref originPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_27 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                empty4 = Smethod11(leadPoint2.LeadOutObject, num9, double_5, bevelCuttingType);
                                empty2 = Smethod18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_13, bevelCuttingType);
                                Smethod8();
                                if (Smethod9(ref stringBuilder_2, empty4))
                                {
                                }
                                _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_27) + "+" + empty2);
                            }
                        }
                        else if (leadPoint2.LeadOutLength > 0.0)
                        {
                            empty4 = Smethod11(leadPoint2.LeadOutObject, num9, double_5, bevelCuttingType);
                            empty2 = Smethod18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_13, bevelCuttingType);
                            Smethod8();
                            if (Smethod9(ref stringBuilder_2, empty4))
                            {
                            }
                            _ = stringBuilder_2.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
                        }
                        _ = stringBuilder2.AppendLine("8");
                    }
                    Method25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
                }
                leadPoint = leadPoint2;
            }
            List<string>? list_3 = method_12(stringBuilder_);
            list_3 = Method13(list_3);
            list_3 = Method14(list_3);
            list_3 = Method11(list_3);
            string value8 = string.Join(Environment.NewLine, list_3.ToArray());
            StringBuilder stringBuilder_3 = new(value8);
            Method26(string_4, stringBuilder_3);
        }

        public static void TestsimulationFile(string string4)
        {
            try
            {
                StringBuilder stringBuilder = new();
                using (StreamReader streamReader = new(string4))
                {
                    _ = stringBuilder.Append(streamReader.ReadToEnd());
                }
                List<string>? list_ = method_12(stringBuilder);
                list_ = Method13(list_);
                list_ = Method14(list_);
                list_ = Method11(list_);
                string value = string.Join(Environment.NewLine, list_.ToArray());
                StringBuilder stringBuilder_ = new(value);
                string? directoryName = Path.GetDirectoryName(string4);
                string path = Path.GetFileNameWithoutExtension(string4) + "_Modified_" + DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff", CultureInfo.CurrentCulture) + ".mpg";
                string text = Path.Combine(directoryName, path);
                Method26(text, stringBuilder_);
                _ = Common.ShowMessage(string.Format(CultureInfo.CurrentCulture, Localization.LocalizedText.GetRequired("Diagnostics.SavedFile"), text));
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static List<string>? Method11(List<string> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            try
            {
                List<string> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    string text = list_0[i];
                    double result = 0.0;
                    double result2 = 0.0;
                    if (text.Contains('#', StringComparison.Ordinal))
                    {
                        string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                        if (array.Length <= 1)
                        {
                            continue;
                        }
                        List<string> list2 = ESSIImportExport.ReadLine(array[0]);
                        _ = double.TryParse(list2[0], out result);
                        _ = double.TryParse(list2[1], out result2);
                        if (result == 0.0 && result2 == 0.0)
                        {
                            if (list2.Count > 2)
                            {
                                list.Add(text);
                            }
                            else if (i + 1 >= list_0.Count || !(list_0[i + 1].Trim() == "8"))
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
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return list_0;
            }
        }

        private static List<string>? method_12(StringBuilder stringBuilder_0)
        {
            List<string> list = stringBuilder_0.ToList();
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            List<string> list2 = [];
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
                            list2.Add(item);
                        }
                        else
                        {
                            list2.Add(text);
                        }
                    }
                }
                else
                {
                    list2.Add(text);
                }
            }
            return list2;
        }

        private static List<string>? Method13(List<string> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            double essiCodeXYTolerance = Configuration.GetConfiguration().EssiCodeXYTolerance;
            try
            {
                List<string> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    string text = list_0[i];
                    double result = 0.0;
                    double result2 = 0.0;
                    if (text.Contains('#', StringComparison.Ordinal))
                    {
                        string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                        if (array.Length <= 1)
                        {
                            continue;
                        }
                        List<string> list2 = ESSIImportExport.ReadLine(array[0]);
                        _ = double.TryParse(list2[0], out result);
                        _ = double.TryParse(list2[1], out result2);
                        string text2 = (array.Length > 1) ? array[1] : string.Empty;
                        bool flag = Math.Abs(result) > 0.0 && Math.Abs(result) < essiCodeXYTolerance;
                        bool flag2 = Math.Abs(result2) > 0.0 && Math.Abs(result2) < essiCodeXYTolerance;
                        if (!flag && !flag2)
                        {
                            list.Add(text);
                            continue;
                        }
                        if (flag2)
                        {
                            result2 = 0.0;
                        }
                        if (flag)
                        {
                            result = 0.0;
                        }
                        if (list2.Count > 2)
                        {
                            list.Add(text);
                            continue;
                        }
                        string formattedStringV = ESSIImportExport.GetFormattedStringV1(result, result2, text2);
                        list.Add(formattedStringV);
                        continue;
                    }
                    if (!text.StartsWith("-") && !text.StartsWith("+"))
                    {
                        list.Add(text);
                        continue;
                    }
                    List<string> list3 = ESSIImportExport.ReadLine(text);
                    if (list3 != null && list3.Count > 1)
                    {
                        _ = double.TryParse(list3[0], out result);
                        _ = double.TryParse(list3[1], out result2);
                        bool flag3 = Math.Abs(result) > 0.0 && Math.Abs(result) < essiCodeXYTolerance;
                        bool flag4 = Math.Abs(result2) > 0.0 && Math.Abs(result2) < essiCodeXYTolerance;
                        if (!flag3 && !flag4)
                        {
                            list.Add(text);
                            continue;
                        }
                        if (flag4)
                        {
                            result2 = 0.0;
                        }
                        if (flag3)
                        {
                            result = 0.0;
                        }
                        if (list3.Count > 2)
                        {
                            list.Add(text);
                            continue;
                        }
                        string formattedStringV2 = ESSIImportExport.GetFormattedStringV1(result, result2, string.Empty);
                        list.Add(formattedStringV2);
                    }
                    else
                    {
                        list.Add(text);
                    }
                }
                return list;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return list_0;
            }
        }

        private static List<string>? Method14(List<string> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            _ = new List<Dictionary<int, double>>();
            List<List<CAngleData>> list = [];
            List<string> list2 = [.. list_0];
            for (int i = 0; i < list_0.Count; i++)
            {
                string text = list_0[i];
                if (!(text.Trim() == "7"))
                {
                    continue;
                }
                List<CAngleData> list3 = [];
                CAngleData? cAngleData = null;
                CAngleData cAngleData2 = Method16(list_0, i);
                list3.Add(cAngleData2);
                while (text.Trim() != "8")
                {
                    i++;
                    text = list_0[i];
                    if (i >= list_0.Count)
                    {
                        break;
                    }
                    if (!text.Contains('#', StringComparison.Ordinal))
                    {
                        continue;
                    }
                    string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                    double num;
                    if (array.Length > 1)
                    {
                        CAngleData cAngleData3 = new()
                        {
                            Index = i
                        };
                        CAngleData cAngleData4 = cAngleData3;
                        num = ESSIImportExport.ExtractCAngleFromEssiCode(array[1]);
                        string[] array2 = array[0].Split(['+', '-'], StringSplitOptions.RemoveEmptyEntries);
                        switch (array2.Length)
                        {
                            case 4:
                                cAngleData4.StartAngle = cAngleData?.EndAngle ?? cAngleData2.EndAngle;
                                cAngleData4.EndAngle = num;
                                cAngleData4.IsArc = true;
                                break;
                            case 2:
                                cAngleData4.StartAngle = num;
                                cAngleData4.EndAngle = num;
                                cAngleData4.IsArc = false;
                                break;
                            default:
                                break;
                        }
                        list3.Add(cAngleData4);
                        cAngleData = cAngleData4;
                    }
                }
                list.Add(list3);
            }
            if (CAngleProcessor.Process(list))
            {
                foreach (List<CAngleData> item in list)
                {
                    foreach (CAngleData item2 in item)
                    {
                        if (item2.IsChanged)
                        {
                            Method15(list2, item2);
                        }
                    }
                    if (item.Count > 1 && item[0].EndAngle != item[1].StartAngle)
                    {
                        item[0].StartAngle = item[1].StartAngle;
                        item[0].EndAngle = item[0].StartAngle;
                        Method15(list2, item[0]);
                    }
                }
            }
            return list2;
        }

        private static void Method15(List<string> list_0, CAngleData cangleData_0)
        {
            int index = cangleData_0.Index;
            if (index != -1)
            {
                double endAngle = cangleData_0.EndAngle;
                string text = list_0[index];
                string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                string text2 = (array.Length > 1) ? array[0] : string.Empty;
                List<string> list = ESSIImportExport.ReadLine(array[0]);
                bool flag = list.Count > 2;
                double num = 999.0;
                if (array.Length > 1)
                {
                    num = ESSIImportExport.ExtractDAngleFromEssiCode(array[1]);
                }
                if (flag)
                {
                    _ = string.Concat(text2.Skip(2));
                }
                string arg = (endAngle >= 0.0) ? ("+" + endAngle) : endAngle.ToString(CultureInfo.CurrentCulture);
                string arg2 = (num >= 0.0) ? ("+" + num) : num.ToString(CultureInfo.CurrentCulture);
                text = $"{text2}#{arg}{arg2}";
                list_0[index] = text;
            }
        }

        private static CAngleData Method16(List<string> list_0, int int_1)
        {
            CAngleData cAngleData = new()
            {
                Index = -1
            };
            int num = int_1 - 1;
            while (num >= 0)
            {
                string text = list_0[num];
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
                    text = list_0[num];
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

        private void Method20(string string_4)
        {
            if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
            {
                Method21(string_4);
                return;
            }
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
            string string_5 = string.Empty;
            string string_6 = string.Empty;
            string string_7 = string.Empty;
            if (configuration.MaterialId > 0)
            {
                string_5 = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                string_6 = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                string_7 = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string empty = configuration.CuttingOffset.ToString(CultureInfo.CurrentCulture);
            Method23(stringBuilder, configuration.SheetWidth, configuration.SheetHeight, string_5, string_6, string_7, empty);
            UnitPoint unitPoint_ = camCanvas.OriginPoint;
            UnitPoint originPoint = camCanvas.OriginPoint;
            double double_ = camCanvas.OriginPoint.X;
            double double_2 = camCanvas.OriginPoint.Y;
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
                    _ = stringBuilder.AppendLine(CultureInfo.CurrentCulture, $"{leadPoint.CamShape.Id}|{leadPoint.CamShape.UniqueID}");
                    _ = stringBuilder.AppendLine("4");
                }
                if (leadPoint is RemnantLeadPoint)
                {
                    LeadPoint leadPoint2 = leadPoint;
                    RemnantTool remnantTool = (RemnantTool)leadPoint2.DrawObjects.First();
                    originPoint = new UnitPoint(double_, double_2);
                    _ = stringBuilder2.AppendLine("5");
                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2));
                    _ = stringBuilder4.AppendLine("6");
                    Method25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                    _ = stringBuilder2.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!Smethod3(polylinePoints[j], originPoint))
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(polylinePoints[j], ref originPoint, ref double_, ref double_2));
                        }
                    }
                    if (!Smethod7(leadPoint2.LeadOutPoint, originPoint))
                    {
                        _ = stringBuilder3.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2));
                    }
                    _ = stringBuilder4.AppendLine("8");
                    Method25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                    continue;
                }
                _ = leadPoint.OriginalDrawObject;
                originPoint = new UnitPoint(double_, double_2);
                _ = stringBuilder2.AppendLine("5");
                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2));
                _ = stringBuilder4.AppendLine("6");
                Method25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                _ = leadPoint.OperationMode == CommonEnums.eOperationMode.Marking
                    ? stringBuilder2.AppendLine("9")
                    : stringBuilder2.AppendLine("7");
                UnitPoint unitPoint_2 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                    {
                        if (Method30(leadPoint.LeadInObject))
                        {
                            UnitPoint unitPoint_3 = new()
                            {
                                X = originPoint.XWhole,
                                Y = originPoint.YWhole
                            };
                            ArcParameter? arcParameter = leadPoint.LeadInObject.ShapeParam as ArcParameter;
                            _ = stringBuilder3.AppendLine(Smethod6(unitPoint_2, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + ((arcParameter.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                    {
                        _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                    }
                }
                else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                {
                    if (Method30(leadPoint.LeadInObject))
                    {
                        UnitPoint unitPoint_4 = new()
                        {
                            X = originPoint.XWhole,
                            Y = originPoint.YWhole
                        };
                        ArcParameter? arcParameter2 = leadPoint.LeadInObject.ShapeParam as ArcParameter;
                        _ = stringBuilder3.AppendLine(Smethod6(unitPoint_2, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadInArcCenterPoint, ref unitPoint_4) + ((arcParameter2.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                    }
                }
                else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                {
                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
                }
                List<IDrawObject> list_ = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint);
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
                                if (!Smethod7(curveTool.CurveParam.StartPoint, originPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(curveTool.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_7 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = stringBuilder3.AppendLine(Smethod6(curveTool.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint unitPoint_6 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                if (!Smethod7(unitPoint_6, originPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(unitPoint_6, ref originPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = stringBuilder3.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
                                originPoint = unitPoint;
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!Smethod7(arcTool.ArcParam.StartPoint, originPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(arcTool.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_5 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = stringBuilder3.AppendLine(Smethod6(arcTool.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < polylinePoints2.Length - 1; l++)
                    {
                        if (!Smethod7(polylinePoints2[l], originPoint))
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(polylinePoints2[l], ref originPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    if (k == list_.Count - 1 && !Smethod7(polylinePoints2[^1], originPoint))
                    {
                        _ = stringBuilder3.AppendLine(Smethod6(polylinePoints2[^1], ref originPoint, ref double_, ref double_2) + empty2);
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
                                    if (!Smethod7(unitPoint_8, originPoint))
                                    {
                                        _ = stringBuilder3.AppendLine(Smethod6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
                                    }
                                    UnitPoint unitPoint_9 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    ArcParameter? arcParameter3 = leadPoint.LeadOutObject.ShapeParam as ArcParameter;
                                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + ((arcParameter3.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!Smethod7(unitPoint_8, originPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
                                }
                                UnitPoint unitPoint_10 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                ArcParameter? arcParameter4 = leadPoint.LeadOutObject.ShapeParam as ArcParameter;
                                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + ((arcParameter4.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
                        }
                    }
                    _ = stringBuilder4.AppendLine("8");
                }
                Method25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
            }
            List<string>? list_2 = stringBuilder.ToList();
            list_2 = Method13(list_2);
            string value = string.Join(Environment.NewLine, list_2.ToArray());
            StringBuilder stringBuilder_ = new(value);
            Method26(string_4, stringBuilder_);
        }

        private void Method21(string string_4)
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
            string string_5 = string.Empty;
            string string_6 = string.Empty;
            string string_7 = string.Empty;
            if (configuration.MaterialId > 0)
            {
                string_5 = MaterialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
            }
            if (configuration.MaterialTypeId > 0)
            {
                string_6 = MaterialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
            }
            if (configuration.MaterialThicknessId > 0)
            {
                string_7 = MaterialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
            }
            string empty = configuration.CuttingOffset.ToString(CultureInfo.CurrentCulture);
            Method23(stringBuilder, configuration.SheetWidth, configuration.SheetHeight, string_5, string_6, string_7, empty);
            UnitPoint unitPoint_ = camCanvas.OriginPoint;
            UnitPoint originPoint = camCanvas.OriginPoint;
            double double_ = camCanvas.OriginPoint.X;
            double double_2 = camCanvas.OriginPoint.Y;
            IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
            string text = string.Empty;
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
                    originPoint = new UnitPoint(double_, double_2);
                    _ = stringBuilder2.AppendLine("5");
                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2));
                    _ = stringBuilder4.AppendLine("6");
                    Method25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                    _ = stringBuilder2.AppendLine("7");
                    UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
                    for (int j = 0; j < polylinePoints.Length; j++)
                    {
                        if (!Smethod3(polylinePoints[j], originPoint))
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(polylinePoints[j], ref originPoint, ref double_, ref double_2));
                        }
                    }
                    if (!Smethod7(leadPoint2.LeadOutPoint, originPoint))
                    {
                        _ = stringBuilder3.AppendLine(Smethod6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2));
                    }
                    _ = stringBuilder4.AppendLine("8");
                    Method25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                    continue;
                }
                _ = leadPoint.OriginalDrawObject;
                originPoint = new UnitPoint(double_, double_2);
                _ = stringBuilder2.AppendLine("5");
                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2));
                _ = stringBuilder4.AppendLine("6");
                Method25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
                _ = leadPoint.OperationMode == CommonEnums.eOperationMode.Marking
                    ? stringBuilder2.AppendLine("9")
                    : stringBuilder2.AppendLine("7");
                UnitPoint unitPoint_2 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                IDrawObject drawObject;
                if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                    {
                        if (Method30(leadPoint.LeadInObject))
                        {
                            UnitPoint unitPoint_3 = new()
                            {
                                X = originPoint.XWhole,
                                Y = originPoint.YWhole
                            };
                            ArcParameter? arcParameter = leadPoint.LeadInObject.ShapeParam as ArcParameter;
                            _ = stringBuilder3.AppendLine(Smethod6(unitPoint_2, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + ((arcParameter.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
                        }
                    }
                    else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                    {
                        _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2) + text);
                    }
                }
                else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                {
                    if (Method30(leadPoint.LeadInObject))
                    {
                        UnitPoint unitPoint_4 = new()
                        {
                            X = originPoint.XWhole,
                            Y = originPoint.YWhole
                        };
                        ArcParameter? arcParameter2 = leadPoint.LeadInObject.ShapeParam as ArcParameter;
                        _ = stringBuilder3.AppendLine(Smethod6(unitPoint_2, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadInArcCenterPoint, ref unitPoint_4) + ((arcParameter2.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
                    }
                }
                else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
                {
                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2) + text);
                }
                List<IDrawObject> list_ = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint);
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
                    IDrawObject drawObject2 = list_[k];
                    if (k > 0)
                    {
                        drawObject = list_[k - 1];
                        text = Method22(drawObject);
                    }
                    switch (drawObject2)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                if (!Smethod7(curveTool.CurveParam.StartPoint, originPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(curveTool.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + text);
                                }
                                UnitPoint unitPoint_7 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                text = Method22(drawObject2);
                                _ = stringBuilder3.AppendLine(Smethod6(curveTool.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
                                continue;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                            {
                                CircleTool circleTool = circle;
                                UnitPoint unitPoint_6 = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                                if (!Smethod7(unitPoint_6, originPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(unitPoint_6, ref originPoint, ref double_, ref double_2) + text);
                                }
                                UnitPoint unitPoint = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                _ = stringBuilder3.AppendLine(Smethod5(unitPoint_, ref unitPoint_) + Smethod5(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + text);
                                originPoint = unitPoint;
                                continue;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                            {
                                ArcTool arcTool = arc;
                                if (!Smethod7(arcTool.ArcParam.StartPoint, originPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(arcTool.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + text);
                                }
                                UnitPoint unitPoint_5 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                text = Method22(drawObject2);
                                _ = stringBuilder3.AppendLine(Smethod6(arcTool.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + Smethod5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
                                continue;
                            }
                        default:
                            break;
                    }
                    UnitPoint[] polylinePoints2 = drawObject2.GetPolylinePoints(isAllPoints: true);
                    for (int l = 0; l < polylinePoints2.Length - 1; l++)
                    {
                        if (!Smethod7(polylinePoints2[l], originPoint))
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(polylinePoints2[l], ref originPoint, ref double_, ref double_2) + text);
                        }
                    }
                    if (k == list_.Count - 1)
                    {
                        text = Method22(drawObject2);
                        if (!Smethod7(polylinePoints2[^1], originPoint))
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(polylinePoints2[^1], ref originPoint, ref double_, ref double_2) + text);
                        }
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
                                    if (!Smethod7(unitPoint_8, originPoint))
                                    {
                                        _ = stringBuilder3.AppendLine(Smethod6(unitPoint_8, ref originPoint, ref double_, ref double_2) + text);
                                    }
                                    UnitPoint unitPoint_9 = new()
                                    {
                                        X = originPoint.XWhole,
                                        Y = originPoint.YWhole
                                    };
                                    ArcParameter? arcParameter3 = leadPoint.LeadOutObject.ShapeParam as ArcParameter;
                                    _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + ((arcParameter3.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
                                }
                            }
                            else if (leadPoint.LeadOutLength > 0.0)
                            {
                                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + text);
                            }
                        }
                        else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
                        {
                            if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
                            {
                                if (!Smethod7(unitPoint_8, originPoint))
                                {
                                    _ = stringBuilder3.AppendLine(Smethod6(unitPoint_8, ref originPoint, ref double_, ref double_2) + text);
                                }
                                UnitPoint unitPoint_10 = new()
                                {
                                    X = originPoint.XWhole,
                                    Y = originPoint.YWhole
                                };
                                ArcParameter? arcParameter4 = leadPoint.LeadOutObject.ShapeParam as ArcParameter;
                                _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + Smethod5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + ((arcParameter4.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
                            }
                        }
                        else if (leadPoint.LeadOutLength > 0.0)
                        {
                            _ = stringBuilder3.AppendLine(Smethod6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + text);
                        }
                    }
                    _ = stringBuilder4.AppendLine("8");
                }
                Method25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
            }
            IReadOnlyList<string> list = ESSIImportExport.ResolvedESSIFileDAngleData(stringBuilder);
            if (!list.IsNullOrEmpty())
            {
                List<string> cAngleForSideVerticalLines = ESSIImportExport.ProcessXAndYInterpolation(list);
                cAngleForSideVerticalLines = ESSIImportExport.SetCAngleForSideVerticalLines(cAngleForSideVerticalLines);
                string value = string.Join(Environment.NewLine, cAngleForSideVerticalLines.ToArray());
                StringBuilder stringBuilder_ = new(value);
                if (ESSIImportExport.IsDebugFile(string_4))
                {
                    string string_8 = ESSIImportExport.GenerateFileNameWithoutDebug(string_4);
                    Method26(string_8, stringBuilder_);
                    Method26(string_4, stringBuilder);
                }
                else
                {
                    Method26(string_4, stringBuilder_);
                }
            }
            else
            {
                Method26(string_4, stringBuilder);
            }
        }

        private static string Method22(IDrawObject idrawObject_0)
        {
            int num = 0;
            double num2 = BevelDAngleRange.ValidateDAngle(idrawObject_0.ShapeParam.DAngle);
            string text = "+" + num;
            string text2 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
            return "#" + text + text2;
        }

        private void Method23(StringBuilder stringBuilder_0, double double_0, double double_1, string string_4, string string_5, string string_6, string string_7)
        {
            _ = stringBuilder_0.AppendLine("3");
            _ = stringBuilder_0.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
            _ = stringBuilder_0.AppendFormat(CultureInfo.CurrentCulture, "Sheet {0}X{1}", double_0, double_1);
            _ = stringBuilder_0.AppendLine();
            _ = stringBuilder_0.AppendLine(string_4);
            _ = stringBuilder_0.AppendLine(string_5);
            _ = stringBuilder_0.AppendLine(CultureInfo.CurrentCulture, $"+{string_6}");
            _ = stringBuilder_0.AppendLine(CultureInfo.CurrentCulture, $"+{string_7}");
            if (camCanvas.CurrentSheetReplicateCount > 1)
            {
                _ = stringBuilder_0.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
            }
            _ = stringBuilder_0.AppendLine(CultureInfo.CurrentCulture, $"Origin {camCanvas.OriginPoint.X}|{camCanvas.OriginPoint.Y}");
            _ = stringBuilder_0.AppendLine("4");
        }

        private static void Method25(StringBuilder stringBuilder_0, StringBuilder stringBuilder_1, StringBuilder stringBuilder_2, StringBuilder stringBuilder_3)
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

        private static void Method26(string string_4, StringBuilder stringBuilder_0)
        {
            if (string.IsNullOrEmpty(string_4) || stringBuilder_0.IsNullOrEmpty())
            {
                return;
            }
            using Stream stream = new FileStream(string_4, FileMode.Create);
            if (File.Exists(string_4))
            {
                using StreamWriter streamWriter = new(stream);
                streamWriter.Write(stringBuilder_0.ToString());
                streamWriter.Close();
            }
            stream.Close();
        }

        private static void Smethod12(double double_0, double double_1, ref StringBuilder stringBuilder_0)
        {
            if (double_1 != double_0 && !(double_1 < 1.0))
            {
                _ = stringBuilder_0.AppendLine("39");
                _ = stringBuilder_0.AppendLine(double_1.ToString(CultureInfo.CurrentCulture));
            }
        }

        private static string Smethod13(IDrawObject idrawObject_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                string result = string_3;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double double_2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                double_2 = Smethod25(double_2);
                if (bevel != null && double_2 != 0.0)
                {
                    double num = idrawObject_0 is CircleTool
                        ? double_1
                        : idrawObject_0 is ArcTool ? double_1 : (idrawObject_0 is not CurveTool) ? double_1 : double_1;
                    double num2 = double_2;
                    string text = (num >= 0.0) ? ("+" + num) : num.ToString(CultureInfo.CurrentCulture);
                    string text2 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                    result = "#" + text + text2.ToString();
                }
                return result;
            }
            return string_3;
        }

        private static string Smethod14(IBevel ibevel_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
            {
                double double_2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
                double_2 = Smethod25(double_2);
                string result = string_3;
                if (ibevel_0 != null && double_2 != 0.0)
                {
                    double num = double_1;
                    double num2 = double_2;
                    string text = (num >= 0.0) ? ("+" + num) : num.ToString(CultureInfo.CurrentCulture);
                    string text2 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                    result = "#" + text + text2.ToString();
                }
                return result;
            }
            return string_3;
        }

        private static string Smethod15(IDrawObject idrawObject_0, double double_0, BevelCuttingType bevelCuttingType_0)
        {
            string result = string.Empty;
            if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
            {
                double num = double_0;
                double dAngle = idrawObject_0.ShapeParam.DAngle;
                dAngle = BevelDAngleRange.ValidateDAngle(dAngle);
                string text = (num >= 0.0) ? ("+" + num) : num.ToString(CultureInfo.CurrentCulture);
                string text2 = (dAngle >= 0.0) ? ("+" + dAngle) : dAngle.ToString(CultureInfo.CurrentCulture);
                return "#" + text + text2.ToString();
            }
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double num2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                if (bevel != null && num2 != 0.0)
                {
                    double num3 = idrawObject_0 is CircleTool
                        ? double_0
                        : idrawObject_0 is ArcTool ? double_0 : (idrawObject_0 is not CurveTool) ? double_0 : double_0;
                    double num4 = num2;
                    string text3 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture);
                    string text4 = (num4 >= 0.0) ? ("+" + num4) : num4.ToString(CultureInfo.CurrentCulture);
                    result = "#" + text3 + text4.ToString();
                }
                return result;
            }
            return string.Empty;
        }

        private static string Smethod16(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0)
        {
            string text = "#+0+0";
            string text2 = text;
            if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
            {
                double pipeCAxis = Configuration.GetConfiguration().PipeCAxis;
                text2 = Smethod15(idrawObject_0, pipeCAxis, bevelCuttingType_0);
                if (string.IsNullOrEmpty(text2))
                {
                    text2 = text;
                }
            }
            else if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
            {
                double cAxisStartAngle = idrawObject_0.ShapeParam.Bevel.CAxisStartAngle;
                _ = idrawObject_0.ShapeParam.Bevel.CAxisEndAngle;
                text2 = Smethod15(idrawObject_0, cAxisStartAngle, bevelCuttingType_0);
                if (string.IsNullOrEmpty(text2))
                {
                    text2 = text;
                }
            }
            return text2;
        }

        private static string Smethod17(IDrawObject idrawObject_0, double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                string text = "+0+0";
                string text2 = string_3;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double double_2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                double_2 = Smethod25(double_2);
                if (bevel != null && double_2 != 0.0)
                {
                    double num = idrawObject_0 is CircleTool
                        ? double_0
                        : idrawObject_0 is ArcTool ? double_0 : (idrawObject_0 is not CurveTool) ? double_0 : double_0;
                    double num2 = double_2;
                    string text3 = (num >= 0.0) ? ("+" + num) : num.ToString(CultureInfo.CurrentCulture);
                    string text4 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                    text2 = "#" + text3 + text4.ToString();
                }
                return !string.IsNullOrEmpty(text2) ? text + text2 : text2;
            }
            return string.Empty;
        }

        private static string Smethod18(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IDrawObject idrawObject_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                string result = string_3;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double double_1 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                double_1 = Smethod25(double_1);
                if (bevel != null && double_1 != 0.0)
                {
                    double num;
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
                        num = LineHelper.LineAngle(unitPoint_2, unitPoint_1);
                        if (bevelCuttingType_0 == BevelCuttingType.Top)
                        {
                            _ = (num + 180.0) % 360.0;
                        }
                        else
                        {
                        }
                    }
                    num = double_0;
                    double num2 = double_1;
                    string text = (num >= 0.0) ? ("+" + num) : num.ToString(CultureInfo.CurrentCulture);
                    string text2 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                    result = "#" + text + text2.ToString();
                }
                return result;
            }
            return string_3;
        }

        private static string Smethod19(IBevel ibevel_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
            {
                double_0 = Configuration.GetConfiguration().PipeCAxis;
                double num = double_0;
                int num2 = 0;
                string text2 = (num >= 0.0) ? ("+" + num) : num.ToString(CultureInfo.CurrentCulture);
                string text3 = (num2 >= 0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                return "#" + text2 + text3.ToString();
            }
            if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
            {
                double double_1 = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
                double_1 = Smethod25(double_1);
                string result = string_3;
                if (ibevel_0 != null && double_1 != 0.0)
                {
                    double num3 = double_0;
                    double num4 = double_1;
                    string text4 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture);
                    string text5 = (num4 >= 0.0) ? ("+" + num4) : num4.ToString(CultureInfo.CurrentCulture);
                    result = "#" + text4 + text5.ToString();
                }
                return result;
            }
            return string_3;
        }

        private static string Smethod20(IDrawObject idrawObject_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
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
                    return string_3;
                }
                bevelCuttingType_0 = transitType;
                string result = string_3;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double double_1 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                double_1 = Smethod25(double_1);
                if (bevel != null && double_1 != 0.0)
                {
                    double num2 = double_0;
                    double num3 = double_1;
                    string text3 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                    string text4 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture);
                    result = "#" + text3 + text4.ToString();
                }
                return result;
            }
            return string_3;
        }

        private static string Smethod21(IBevel? ibevel_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (ibevel_0 == null)
            {
                return string_3;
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
                return string_3;
            }
            bevelCuttingType_0 = transitType;
            double double_1 = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
            double_1 = Smethod25(double_1);
            string result = string_3;
            if (ibevel_0 != null && double_1 != 0.0)
            {
                double num2 = double_0;
                double num3 = double_1;
                string text3 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                string text4 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture);
                result = "#" + text3 + text4.ToString();
            }
            return result;
        }

        private static string Smethod23(IDrawObject idrawObject_0, double double_1, BevelCuttingType bevelCuttingType_0)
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
                    return string_3;
                }
                bevelCuttingType_0 = transitType;
                string result = string_3;
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                double double_2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle;
                double_2 = Smethod25(double_2);
                if (bevel != null && double_2 != 0.0)
                {
                    double num2 = idrawObject_0 is CircleTool
                        ? double_1
                        : idrawObject_0 is ArcTool ? double_1 : (idrawObject_0 is not CurveTool) ? double_1 : double_1;
                    double num3 = double_2;
                    string text3 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                    string text4 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture);
                    result = "#" + text3 + text4.ToString();
                }
                return result;
            }
            return string_3;
        }

        private static string Smethod24(IBevel? ibevel_0, double double_1, BevelCuttingType bevelCuttingType_0)
        {
            if (ibevel_0 == null)
            {
                return string_3;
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
                return string_3;
            }
            bevelCuttingType_0 = transitType;
            double double_2 = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
            double_2 = Smethod25(double_2);
            string result = string_3;
            if (ibevel_0 != null && double_2 != 0.0)
            {
                double num2 = double_1;
                double num3 = double_2;
                string text3 = (num2 >= 0.0) ? ("+" + num2) : num2.ToString(CultureInfo.CurrentCulture);
                string text4 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(CultureInfo.CurrentCulture);
                result = "#" + text3 + text4.ToString();
            }
            return result;
        }

        private static double Smethod25(double double_0)
        {
            return ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam)
                ? BevelDAngleRange.ValidateDAngle(double_0)
                : double_0;
        }

        private static bool Smethod26(IDrawObject idrawObject_0, List<IDrawObject> list_0, bool bool_5)
        {
            return bool_5 && idrawObject_0 != null && list_0 != null && list_0.Contains(idrawObject_0);
        }

        private static bool Method30(IDrawObject? idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return false;
            }
            double num = ShapeHelper.Smethod86(idrawObject_0);
            return num != -1.0 && !num.EqualsInPrecision4(0.0);
        }

        private bool Method31()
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

        private static List<BevelCuttingType> Smethod28(LeadPoint leadPoint_0)
        {
            return leadPoint_0.GetCuttingSequence();
        }

    }
}
