using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CommonResources;
using SteelsFab.Data;
using Avalonia.Media.Imaging;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal static class ReportHelper
    {
        internal static NumberFormatInfo GetReportCurrencyFormat(string cultureName)
        {
            NumberFormatInfo format = new CultureInfo(cultureName).NumberFormat;
            format.CurrencyDecimalSeparator = ".";
            format.CurrencyGroupSeparator = ",";
            return format;
        }

        private class ShortIdMap
        {
            private int int_0;

            private readonly Dictionary<string, string> dictionary_0;

            public ShortIdMap()
            {
                int_0 = 1;
                dictionary_0 = [];
            }

            public string Method0(string string_0)
            {
                if (dictionary_0.TryGetValue(string_0, out string? value))
                {
                    return value;
                }
                value = int_0.ToString(CultureInfo.CurrentCulture);
                dictionary_0.Add(string_0, value);
                int_0++;
                return value;
            }
        }

        private class ReportMaterialInfo
        {
            public required string String_0 { get; set; }

            public double MaterialDensity { get; set; }

            public double MaterialThickness { get; set; }

            public required string MaterialTypeName { get; set; }

            public required string MaterialName { get; set; }

            public double CuttingSpeed { get; set; }

            public double Double_0 { get; set; }

            public double Double_1 { get; set; }

            public double Double_2 { get; set; }
        }

        private static readonly ResourceManager resourceManager = CustomResourceManager.PDFResourceManager();

        private static double Smethod0(string machineName)
        {
            double result = 0.0;
            switch (machineName.Trim().ToUpperInvariant())
            {
                case "PLASMA":
                case "PLASMA 400AMP":
                case "PLASMA 460AMP":
                case "GRATING":
                    result = 0.3;
                    break;
                case "OXYGEN":
                    result = 2.0;
                    break;
                case "FIB210":
                case "FIB3000":
                    result = 0.1;
                    break;
                default:
                    break;
            }
            return result;
        }

        private static double Smethod1(string machineName, string materialName)
        {
            double result = 6350.0;
            switch (machineName.Trim().ToUpperInvariant())
            {
                case "FIB210":
                case "FIB3000":
                    {
                        double num = Smethod2(materialName);
                        if (num > 0.0)
                        {
                            result = num;
                        }
                        break;
                    }
                default:
                    break;
            }
            return result;
        }

        private static double Smethod2(string materialName)
        {
            string value = "MILDSTEEL".ToUpperInvariant();
            string value2 = "GALVANIZED".ToUpperInvariant();
            string value3 = "STAINLESS".ToUpperInvariant();
            string value4 = "ALUMINUM".ToUpperInvariant();
            string text = materialName.ToUpperInvariant();
            return text.Contains(value2, StringComparison.Ordinal)
                ? 5000.0
                : text.Contains(value3, StringComparison.Ordinal) ? 7000.0 : text.Contains(value4, StringComparison.Ordinal) ? 7000.0 : text.Contains(value, StringComparison.Ordinal) ? 5500.0 : 0.0;
        }

        internal static bool CanReportSheet(int copies, int toolPathPointCount)
        {
            return copies != 0 && toolPathPointCount >= 2;
        }

        internal static DataRow? GetFirstCatalogRow(DataSet dataSet)
        {
            ArgumentNullException.ThrowIfNull(dataSet);
            return dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0 ? dataSet.Tables[0].Rows[0] : null;
        }

        public static bool CreateSheetReport(string name, string reportPath, CamCanvas wpfcamCanvas0, IReadOnlyList<string?> list0, PdfExportSettings pdfExportSettings0, PdfExportSettings pdfExportSettings1, bool bool0 = false, Func<int, string>? func44 = null)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(pdfExportSettings0);
            ArgumentNullException.ThrowIfNull(pdfExportSettings1);
            if (wpfcamCanvas0.SelectedPanel is not { } selectedPanel)
            {
                return false;
            }
            bool result = false;
            try
            {
                Configuration configuration = Configuration.GetConfiguration();
                List<NestingReportSheet> nestingReportSheets = [];
                List<NestingReportHeader> headers = [];
                ShortIdMap class2542_0 = new();
                List<CAMShapeTool> camShapes = [];
                _ = SheetHelper.SaveSheet(wpfcamCanvas0, selectedPanel.Name);
                SheetHelper.ExecuteOnSheetsInSquence(wpfcamCanvas0, (wPFCamCanvas, sheetInfo_0, int_0, flag) =>
                {
                    if (CanReportSheet(sheetInfo_0.ReplicationCount, sheetInfo_0.ToolPath.Count))
                    {
                        if (flag)
                        {
                            SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wPFCamCanvas);
                        }
                        string machineName;
                        DataRow? material;
                        DataRow? thickness;
                        int materialTypeId;
                        double totalPartsWeight = 0.0;
                        double cuttingLength = 0.0;
                        if (sheetInfo_0.StockSheetId < 0)
                        {
                            DataRow? machine = GetFirstCatalogRow(MachineMaster.FetchByMachineID(configuration.MachineId));
                            if (machine is null)
                            {
                                return;
                            }
                            machineName = machine.Field<string>("MachineType") ?? string.Empty;
                            material = GetFirstCatalogRow(MaterialMaster.FetchByMaterialID(configuration.MaterialId));
                            thickness = GetFirstCatalogRow(MaterialThickness.FetchByMaterialThicknessID(configuration.MaterialThicknessId));
                            materialTypeId = configuration.MaterialTypeId;
                        }
                        else
                        {
                            StockSheetInfo? stockSheetInfo = StockManager.Current.StockSheetInfos.FirstOrDefault(stockSheetInfo_0 => stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId);
                            if (stockSheetInfo == null)
                            {
                                return;
                            }
                            thickness = GetFirstCatalogRow(MaterialThickness.FetchByMaterialThicknessID(stockSheetInfo.MaterialThicknessId));
                            if (thickness is null)
                            {
                                return;
                            }
                            machineName = stockSheetInfo.MachineName ?? string.Empty;
                            material = GetFirstCatalogRow(MaterialMaster.FetchByMaterialID(stockSheetInfo.MaterialId));
                            materialTypeId = thickness["MaterialTypeId"].ConvertToInt32Safe();
                        }
                        DataRow? materialType = GetFirstCatalogRow(MaterialType.FetchByMaterialTypeID(materialTypeId));
                        if (material is null || thickness is null || materialType is null)
                        {
                            return;
                        }
                        string materialName = material.Field<string>("MaterialName") ?? string.Empty;
                        string materialTypeName = materialType.Field<string>("MaterialTypeName") ?? string.Empty;
                        double materialThickness = thickness["Thickness"].ConvertToDoubleSafe();
                        double rapidSpeed = Smethod1(machineName, materialName);
                        NestingReportHeader item = new()
                        {
                            MachineName = machineName,
                            SheetHeight = wPFCamCanvas.MCanvasSize.Height,
                            SheetWidth = wPFCamCanvas.MCanvasSize.Width,
                            SheetMaterial = materialName,
                            SheetAmperage = materialTypeName,
                            CustomerName = wPFCamCanvas.ConfigurationSettings.PdfExportSettings.CustomerName,
                            SheetThickness = materialThickness.ToString(CultureInfo.CurrentCulture),
                            FileName = Path.GetFileNameWithoutExtension(reportPath),
                            LogoPath = pdfExportSettings0.CustomerLogo,
                            Repeats = wPFCamCanvas.CurrentSheetReplicateCount
                        };
                        headers.Add(item);
                        double num2 = 15000.0;
                        if (configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
                        {
                            rapidSpeed *= 0.03937;
                            num2 *= 0.03937;
                        }
                        ReportMaterialInfo class2543_ = new()
                        {
                            String_0 = machineName,
                            MaterialDensity = material["MaterialDensity"].ConvertToDoubleSafe(),
                            MaterialThickness = materialThickness,
                            MaterialName = materialName,
                            MaterialTypeName = materialTypeName,
                            CuttingSpeed = thickness["CuttingSpeed"].ConvertToDoubleSafe(),
                            Double_0 = Smethod0(machineName),
                            Double_1 = rapidSpeed,
                            Double_2 = num2
                        };
                        string essiFileName = int_0 < list0.Count ? Path.GetFileName(list0[int_0]) ?? string.Empty : string.Empty;
                        Smethod4(wPFCamCanvas, configuration, class2543_, nestingReportSheets, ref totalPartsWeight, ref cuttingLength, wpfcamCanvas0.GetCurrentCamShapes(), class2542_0, bool0 ? pdfExportSettings1 : pdfExportSettings0, sheetInfo_0, essiFileName);
                        camShapes.AddRange(wpfcamCanvas0.GetCurrentCamShapes());
                    }
                }, (wPFCamCanvas, sheetInfo_0, int_0) =>
                {
                    if (sheetInfo_0.ReplicationCount != 0)
                    {
                        SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wPFCamCanvas);
                        CamCanvas.SetFitToScreen();
                        wPFCamCanvas.DoInvalidate();
                        if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
                        {
                            Avalonia.Threading.Dispatcher.UIThread.RunJobs(Avalonia.Threading.DispatcherPriority.Render);
                        }
                    }
                });
                List<PartInfo>? list = Smethod3(wpfcamCanvas0, camShapes);
                if (list is { Count: > 0 } && nestingReportSheets.LastOrDefault() is NestingReportSheet nestingReportSheet)
                {
                    nestingReportSheet.BevelSummary = list;
                }
                if (bool0)
                {
                    ExcelReportHelper excelReportHelper = new();
                    string path = reportPath;
                    bool bool_1 = wpfcamCanvas0.MultiSheetFileNames.Count > 1;
                    result = pdfExportSettings1.SavePdfSeparately ? excelReportHelper.CreateSheetPlanSheetBySheet(path, new NestingReport
                    {
                        Headers = headers,
                        Content = nestingReportSheets
                    }, pdfExportSettings1, bool_1, pdfExportSettings0) : excelReportHelper.CreateSheetPlan(path, new NestingReport
                    {
                        Headers = headers,
                        Content = nestingReportSheets
                    }, pdfExportSettings1);
                }
                else if (configuration.PdfExportSettings.SavePdfSeparately)
                {
                    bool bool_2 = wpfcamCanvas0.MultiSheetFileNames.Count > 1;
                    result = PdfHelper.SavePdfSheetBySheet(reportPath, new NestingReport
                    {
                        Headers = headers,
                        Content = nestingReportSheets
                    }, pdfExportSettings0, bool_2, func44);
                }
                else
                {
                    result = PdfHelper.CreateSheetPlan(reportPath, new NestingReport
                    {
                        Headers = headers,
                        Content = nestingReportSheets
                    }, pdfExportSettings0);
                }
            }
            catch (IOException)
            {
                throw;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("Pdf report generation fail", exception_);
                _ = SheetHelper.LoadSheetToCanvas(name, wpfcamCanvas0);
            }
            return result;
        }

        public static string AppendWeightV2(string string2, CommonEnums.EMeasurementUnit eMeasurementUnit0)
        {
            return eMeasurementUnit0 == CommonEnums.EMeasurementUnit.INCH ? Smethod46(string2, "Lb") : Smethod46(string2, "Kg");
        }

        public static string AppendTime(TimeSpan timeSpan0)
        {
            double num = timeSpan0.Seconds + (timeSpan0.Milliseconds / 1000.0);
            return $"{CalculateHoursFrom(timeSpan0):d2}:{timeSpan0.Minutes:d2}:{Convert.ToInt32(num.Round()):d2}";
        }

        public static string AppendTime(TimeSpan timeSpan0, bool bool0)
        {
            return bool0 ? AppendTime(timeSpan0) : $"{CalculateHoursFrom(timeSpan0):d2}:{timeSpan0.Minutes:d2}:{timeSpan0.Seconds:d2}";
        }

        public static string CalculateHoursFrom(TimeSpan timeSpan0)
        {
            return timeSpan0.Days > 0
                ? (timeSpan0.Hours + TimeSpan.FromDays(timeSpan0.Days).TotalHours).ToString(CultureInfo.CurrentCulture)
                : timeSpan0.Hours.ToString(CultureInfo.CurrentCulture);
        }

        public static string AppendUnit(string string2)
        {
            return Smethod45(string2, GetReportUnit());
        }

        public static string AppendUnitV2(string string2)
        {
            return Smethod46(string2, GetReportUnit());
        }

        private static string GetReportUnit()
        {
            return Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "inch" : "mm";
        }

        public static TimeSpan GetDisplayTime(TimeSpan timeSpan0)
        {
            double num = timeSpan0.Seconds + (timeSpan0.Milliseconds / 1000.0);
            int seconds = Convert.ToInt32(num.Round());
            return new TimeSpan(timeSpan0.Days, timeSpan0.Hours, timeSpan0.Minutes, seconds);
        }

        private static List<PartInfo>? Smethod3(CamCanvas camCanvas, List<CAMShapeTool> camShapes)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                return null;
            }
            ShortIdMap class2542_ = new();
            try
            {
                List<PartInfo> list = [];
                Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(camShapes, camCanvas);
                foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                {
                    if (item.Key.RealPart is not CAMShapeTool cAMShapeTool)
                    {
                        continue;
                    }
                    RectangleF boundingRectWOThreshold = cAMShapeTool.GetBoundingRectWOThreshold();
                    PartInfo partInfo = new()
                    {
                        StrCirlceDiameters = Smethod44(cAMShapeTool),
                        Name = item.Key.Title,
                        Width = boundingRectWOThreshold.Width.Round(2),
                        Height = boundingRectWOThreshold.Height.Round(2)
                    };
                    Smethod7(item.Key, camShapes, out List<CAMShapeTool> otherCamShapes);
                    List<PartInfo> bevelParts = Smethod5(item.Key, partInfo, otherCamShapes, camCanvas, class2542_);
                    if (!bevelParts.IsNullOrEmpty())
                    {
                        partInfo.BevelParts = bevelParts;
                    }
                    list.Add(partInfo);
                }
                return list;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return null;
        }

        private static void Smethod4(CamCanvas camCanvas, Configuration configuration, ReportMaterialInfo class2543_0, List<NestingReportSheet> nestingReportSheets, ref double totalPartsWeight, ref double cuttingLength, List<CAMShapeTool> camShapes, ShortIdMap class2542_0, PdfExportSettings pdfExportSettings, SheetInfo sheetInfo, string essiFileName)
        {
            double materialDensity = class2543_0.MaterialDensity;
            double materialThickness = class2543_0.MaterialThickness;
            double cuttingSpeed = class2543_0.CuttingSpeed;
            double num = class2543_0.Double_0;
            double num2 = class2543_0.Double_1;
            List<PartInfo> list = [];
            double sheetWeight = SheetHelper.CalculateWeight(camCanvas.Width, camCanvas.Height, materialThickness, materialDensity, configuration.MeasurementUnit);
            List<UsedPortionTool> usedPortions = camCanvas.StockSheetId >= 0 && StockHelper.FindStockSheetInfo(camCanvas.StockSheetId) is StockUsedSheetInfo usedSheet
                ? StockHelper.CreateUsedPortionTools(usedSheet)
                : [.. camCanvas.DataModel.InformerLayer.Objects.OfType<UsedPortionTool>()];
            if (!usedPortions.IsNullOrEmpty())
            {
                List<CloseShapeTool> source = Smethod16([.. usedPortions]);
                double area = source.Sum(closeShape => closeShape.GetNetArea());
                double weight = SheetHelper.CalculateWeight(area, materialThickness, materialDensity, configuration.MeasurementUnit);
                sheetWeight -= weight;
            }
            pdfExportSettings ??= PdfExportSettings.GetDefaultPdfExportSettings();
            Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(camShapes, camCanvas);
            List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool2 => cAMShapeTool2.CAMShapeParam.CommonCutObjects.Count > 0)];
            Dictionary<string, string> dictionary_0 = Smethod17(camCanvas, otherCamShapes);
            List<Utils.PerimeterDetail> perimeterDetails = [];
            List<IPartInfo> partInfos = [];
            TimeSpan timeSpan = TimeSpan.FromSeconds(0.0);
            TimeSpan totalPartCuttingTime = default;
            List<LeadPoint> leadPoints = [.. camCanvas.ToolPath.Skip(1)];
            foreach (KeyValuePair<SinglePartInfo, int> keyValuePair_0 in singlePartInfosFromCamShapes)
            {
                if (keyValuePair_0.Key.RealPart is not CAMShapeTool realPart || keyValuePair_0.Key.Part is not CAMShapeTool part)
                {
                    continue;
                }
                List<CAMShapeTool>? thirdCamShapes = null;
                Dictionary<string, string> dictionary = dictionary_0;
                KeyValuePair<SinglePartInfo, int> keyValuePair = keyValuePair_0;
                if (dictionary.ContainsValue(keyValuePair.Key.Part.Id))
                {
                    thirdCamShapes = [.. otherCamShapes.Where(cAMShapeTool2 => (from keyValuePair8 in dictionary_0.Where(keyValuePair8 =>
                    {
                            string value = keyValuePair8.Value;
                            KeyValuePair<SinglePartInfo, int> keyValuePair9 = keyValuePair_0;
                            return value == keyValuePair9.Key.Part.Id;
                        })
                                                                          select keyValuePair8.Key).Contains(cAMShapeTool2.UniqueID))];
                }
                PartInfo partInfo = new();
                RectangleF boundingRectWOThreshold = realPart.GetBoundingRectWOThreshold();
                KeyValuePair<SinglePartInfo, int> keyValuePair3 = keyValuePair_0;
                partInfo.Name = keyValuePair3.Key.Title;
                int quantity = Utils.CalculateQuantity(camCanvas, part, thirdCamShapes);
                if (pdfExportSettings.ShowOnlyLeadGeneratedParts == false || quantity != 0)
                {
                    KeyValuePair<SinglePartInfo, int> keyValuePair5 = keyValuePair_0;
                    partInfos.Add(keyValuePair5.Key);
                    Utils.PerimeterDetail perimeterDetail = Utils.CalculatePerimeterRealParts(camCanvas, part, thirdCamShapes);
                    perimeterDetails.Add(perimeterDetail);
                    partInfo.Quantity = quantity;
                    partInfo.Width = boundingRectWOThreshold.Width.Round(2);
                    partInfo.Height = boundingRectWOThreshold.Height.Round(2);
                    partInfo.NetWeight = SheetHelper.CalculateWeight(realPart.GetNetArea(), materialThickness, materialDensity, configuration.MeasurementUnit);
                    Utils.PerimeterDetail perimeterDetail_ = new();
                    KeyValuePair<SinglePartInfo, int> keyValuePair7 = keyValuePair_0;
                    partInfo.CuttingTime = Smethod36(camCanvas, keyValuePair7.Key, configuration, camCanvas.ToolPath, class2543_0, out perimeterDetail_);
                    partInfo.Perimeter = Math.Round(perimeterDetail_.CuttingPerimeter, 4);
                    totalPartsWeight += Math.Round(partInfo.NetWeight, 3) * partInfo.Quantity;
                    cuttingLength += perimeterDetail.CuttingPerimeter + perimeterDetail.OpenPerimeter;
                    partInfo.StrCirlceDiameters = Smethod44(realPart);
                    keyValuePair = keyValuePair_0;
                    if (keyValuePair.Key.ExtraInfo != null)
                    {
                        keyValuePair = keyValuePair_0;
                        partInfo.Note = keyValuePair.Key.ExtraInfo.Note;
                        keyValuePair = keyValuePair_0;
                        partInfo.Note1 = keyValuePair.Key.ExtraInfo.Note1;
                    }
                    list.Add(partInfo);
                }
            }
            timeSpan = timeSpan.Add(Smethod19(cuttingSpeed, camCanvas, [.. leadPoints], [.. camShapes]));
            ExtraPerimeter extraPerimeter = Smethod18(leadPoints, camShapes);
            cuttingLength -= extraPerimeter.NotCutEdgesPerimeter;
            cuttingLength -= extraPerimeter.MicroJointPerimeter;
            cuttingLength -= extraPerimeter.CommonIgnoreLinesPerimeter;
            cuttingLength += extraPerimeter.LoopsPerimeter;
            ExtraTime extraTime = Smethod30(cuttingSpeed, extraPerimeter);
            TimeSpan markingTime = TimeSpan.FromMinutes(extraPerimeter.MarkingPerimeter / num2);
            int num7 = 0;
            TimeSpan ts = Smethod38(camCanvas.ToolPath, cuttingSpeed, out int int_);
            num7 = 0 + int_;
            double num8 = num;
            TimeSpan piercingTime = TimeSpan.FromSeconds(num8 * num7);
            TimeSpan leadInLeadOutTime = TimeSpan.Zero;
            if (int_ > 0)
            {
                leadInLeadOutTime = leadInLeadOutTime.Add(ts);
            }
            TimeSpan rapidTraversingTime = Smethod31(configuration.MeasurementUnit, num7, camCanvas);
            timeSpan = timeSpan.Add(Smethod32(cuttingSpeed, camCanvas));
            bool flag = false;
            double num9 = sheetWeight;
            List<RemnantTool>? originalRemnants = camCanvas.RemnantShapes;
            if (originalRemnants.IsNullOrEmpty())
            {
                List<CAMShapeTool> fourthCamShapes = [.. (sheetInfo.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects.OfType<CAMShapeTool>()];
                List<IDrawObject> drawObjects = [.. (IEnumerable<IDrawObject>)camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
                try
                {
                    camCanvas.RemnantShapes = RemnantHelper.CreateAutoRemnantOptimized(fourthCamShapes, drawObjects, new RectangleF(0.0, 0.0, sheetInfo.SheetSize.Width, sheetInfo.SheetSize.Height));
                    flag = true;
                }
                catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                {
                    camCanvas.RemnantShapes = originalRemnants;
                }
            }
            num9 -= Smethod33(configuration.MeasurementUnit, materialThickness, materialDensity, usedPortions, camCanvas);
            double usedWidth = -1.0;
            double usedLength = -1.0;
            for (int index = 0; index < camShapes.Count; index++)
            {
                CAMShapeTool camShape = camShapes[index];
                if (camCanvas.ToolPath.Any(leadPoint => leadPoint is not OriginLeadPoint && leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID))
                {
                    if (camShape.BoundingBox.Right > usedWidth)
                    {
                        usedWidth = camShape.BoundingBox.Right;
                    }
                    if (camShape.BoundingBox.Bottom > usedLength)
                    {
                        usedLength = camShape.BoundingBox.Bottom;
                    }
                }
            }
            string text = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, DateTime.Now.Ticks + ".png");
            try
            {
                Smethod42(camCanvas, text, pdfExportSettings);
            }
            finally
            {
                if (flag)
                {
                    camCanvas.RemnantShapes = originalRemnants;
                }
            }
            List<string> shapesImgFilePaths = Smethod43(partInfos, pdfExportSettings.IsFillColorAllowed, class2542_0);
            double totalWasteWeight = num9 - totalPartsWeight;
            NestingReportSheet nestingReportSheet = new()
            {
                LeftMargin = configuration.SheetTopMargin,
                BottomMargin = configuration.SheetBottomMargin,
                RightMargin = configuration.SheetRightMargin,
                TopMargin = configuration.SheetTopMargin,
                DistanceBetweenShapes = configuration.DistanceBetweenShapes,
                SheetWeight = sheetWeight,
                TotalPartsWeight = totalPartsWeight,
                TotalWasteWeight = totalWasteWeight,
                CuttingLength = cuttingLength,
                MarkingCuttingLength = extraPerimeter.MarkingPerimeter,
                PiercingNo = Smethod34(camCanvas.ToolPath),
                Nesting = text,
                EssiFileName = essiFileName,
                Parts = list,
                SheetHeight = camCanvas.MCanvasSize.Height,
                SheetWidth = camCanvas.MCanvasSize.Width,
                SheetRepeatCount = camCanvas.CurrentSheetReplicateCount,
                UsedLength = usedLength,
                UsedWidth = usedWidth,
                ShapesImgFilePaths = shapesImgFilePaths,
                CuttingSpeed = cuttingSpeed,
                MeasurementUnit = configuration.MeasurementUnit,
                CycleTime = TimeSpan.FromSeconds(3.0),
                PiercingTime = piercingTime,
                LeadInLeadOutTime = leadInLeadOutTime,
                RapidTraversingTime = rapidTraversingTime,
                MarkingTime = markingTime,
                ExtraTime = extraTime,
                TotalCuttingTime = timeSpan,
                TotalPartCuttingTime = totalPartCuttingTime
            };
            NestingReportSheet nestingReportSheet2 = nestingReportSheet;
            if (pdfExportSettings.ShowCuttingCost)
            {
                nestingReportSheet2.CurrencyCulture = ConsumableCostHelper.GetCurrencyCulture();
                nestingReportSheet2.CuttingCost = ConsumableCostHelper.GetCuttingCost(nestingReportSheet2, camCanvas);
                nestingReportSheet2.MetalCost = ConsumableCostHelper.GetMetalCost(nestingReportSheet2);
                nestingReportSheet2.ScrapMetalCost = ConsumableCostHelper.GetScrapMetalCost(totalWasteWeight);
                nestingReportSheet2.TotalCuttingCost = nestingReportSheet2.CuttingCost + nestingReportSheet2.MetalCost + nestingReportSheet2.ScrapMetalCost;
            }
            nestingReportSheets.Add(nestingReportSheet2);
        }

        private static List<PartInfo> Smethod5(SinglePartInfo singlePartInfo, PartInfo partInfo_0, List<CAMShapeTool> camShapes, CamCanvas camCanvas, ShortIdMap class2542_0)
        {
            List<PartInfo> list = [];
            try
            {
                if (Smethod10(singlePartInfo, camShapes, out Dictionary<string, Dictionary<string, List<IBevel>>> dictionary_) && !dictionary_.IsNullOrEmpty())
                {
                    foreach (KeyValuePair<string, Dictionary<string, List<IBevel>>> item in dictionary_)
                    {
                        string key = item.Key;
                        Dictionary<string, List<IBevel>> dictionary = dictionary_[key];
                        if (dictionary.IsNullOrEmpty())
                        {
                            continue;
                        }
                        foreach (KeyValuePair<string, List<IBevel>> item2 in dictionary)
                        {
                            PartInfo partInfo = (PartInfo)partInfo_0.Clone();
                            List<IBevel> value = item2.Value;
                            List<IPartInfo> partInfos = [singlePartInfo];
                            List<IPartInfo> parts = partInfos;
                            List<string> list3 = Smethod43(parts, camCanvas.ConfigurationSettings.IsFillPartsWithColor, class2542_0, "Bevel_");
                            string? imagePath = list3.FirstOrDefault();
                            if (!string.IsNullOrEmpty(imagePath))
                            {
                                partInfo.ShapesImgFilePath = imagePath;
                            }
                            foreach (IBevel bevel in value)
                            {
                                partInfo.Note = !string.IsNullOrEmpty(partInfo.Note) ? $"{partInfo.Note} {Environment.NewLine} {Smethod6(bevel)}" : $"{Smethod6(bevel)}";
                            }
                            list.Add(partInfo);
                        }
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return list;
        }

        private static string Smethod6(IBevel bevel)
        {
            StringBuilder stringBuilder = new();
            if (bevel.TopAngle != 0.0)
            {
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Smethod47("Top_Bevel_Angle"), bevel.TopAngle.ToString(CultureInfo.CurrentCulture)));
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Smethod47("Top_Bevel_Height"), bevel.TopHeight.ToString(CultureInfo.CurrentCulture)));
            }
            if (bevel.SideHeight != 0.0)
            {
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Smethod47("Side_Height"), bevel.SideHeight.ToString(CultureInfo.CurrentCulture)));
            }
            if (bevel.BottomAngle != 0.0)
            {
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Smethod47("Bottom_Bevel_Angle"), bevel.BottomAngle.ToString(CultureInfo.CurrentCulture)));
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Smethod47("Bottom_Bevel_Height"), bevel.BottomHeight.ToString(CultureInfo.CurrentCulture)));
            }
            return stringBuilder.ToString();
        }

        private static void Smethod7(SinglePartInfo singlePartInfo, List<CAMShapeTool> firstCamShapes, out List<CAMShapeTool> secondCamShapes)
        {
            secondCamShapes = [];
            try
            {
                if (!firstCamShapes.IsNullOrEmpty() && singlePartInfo != null)
                {
                    List<CAMShapeTool> source = [.. firstCamShapes.Where(camShape => string.Equals(camShape.Data?.ToString(), singlePartInfo.Data, StringComparison.Ordinal))];
                    List<CAMShapeTool> collection = [.. source.Distinct(new CamShapeEqualityComparer())];
                    secondCamShapes.AddRange(collection);
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static bool CompareShapesForBevel(CAMShapeTool? camshapeTool0, CAMShapeTool camshapeTool1)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                List<IDrawObject> drawingObjects = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                ArgumentNullException.ThrowIfNull(camshapeTool1);
                List<IDrawObject> drawingObjects2 = camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                bool result = Smethod9(drawingObjects, drawingObjects2);
                List<CloseShapeTool> closedShapeInnerObjects = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects;
                List<CloseShapeTool> closedShapeInnerObjects2 = camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects;
                return (closedShapeInnerObjects.IsNullOrEmpty() || closedShapeInnerObjects2.IsNullOrEmpty() || Smethod8(closedShapeInnerObjects, closedShapeInnerObjects2)) && result;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return false;
        }

        private static bool Smethod8(List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes)
        {
            if (!firstCloseShapes.IsNullOrEmpty() && !firstCloseShapes.IsNullOrEmpty())
            {
                try
                {
                    for (int i = 0; i < firstCloseShapes.Count; i++)
                    {
                        CloseShapeTool closeShapeTool_ = firstCloseShapes[i];
                        CloseShapeTool closeShape = secondCloseShapes[i];
                        if (!CompareShapesForBevel(closeShapeTool_, closeShape))
                        {
                            return false;
                        }
                    }
                }
                catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                {
                    ExceptionHelper.LogError(exception_);
                }
                return true;
            }
            return false;
        }

        public static bool CompareShapesForBevel(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ArgumentNullException.ThrowIfNull(firstCloseShape);
            List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
            ArgumentNullException.ThrowIfNull(secondCloseShape);
            List<IDrawObject> drawingObjects2 = secondCloseShape.CloseShapeParam.DrawingObjects;
            return Smethod9(drawingObjects, drawingObjects2);
        }

        private static bool Smethod9(List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            if (secondDrawObjects.Count != firstDrawObjects.Count)
            {
                return false;
            }
            try
            {
                for (int i = 0; i < firstDrawObjects.Count; i++)
                {
                    IDrawObject drawObject = firstDrawObjects[i];
                    IDrawObject otherDrawObject = secondDrawObjects[i];
                    if (!BevelShapeHelper.IsSameBevelData(drawObject.ShapeParam.Bevel, otherDrawObject.ShapeParam.Bevel))
                    {
                        return false;
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return true;
        }

        private static bool Smethod10(SinglePartInfo singlePartInfo, List<CAMShapeTool> camShapes, out Dictionary<string, Dictionary<string, List<IBevel>>> dictionary_0)
        {
            dictionary_0 = [];
            try
            {
                if (camShapes.IsNullOrEmpty() || singlePartInfo == null)
                {
                    return false;
                }
                Dictionary<string, Dictionary<string, List<IBevel>>> dictionary_1 = [];
                List<CAMShapeTool> list = [.. camShapes.Where(camShape => string.Equals(camShape.Data?.ToString(), singlePartInfo.Data, StringComparison.Ordinal))];
                foreach (CAMShapeTool item in list)
                {
                    if (!BevelShapeHelper.HasAnyBevelCloseShape(item))
                    {
                        continue;
                    }
                    if (!dictionary_1.TryGetValue(item.FamilyId, out Dictionary<string, List<IBevel>>? value))
                    {
                        dictionary_1.Add(item.FamilyId, new Dictionary<string, List<IBevel>>
                        {
                            { item.UniqueID, [] }
                        });
                    }
                    else
                    {
                        value?.Add(item.UniqueID, []);
                    }
                    CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                    if (BevelShapeHelper.HasBevelParameters(closedShapeOuterLayer))
                    {
                        (IEnumerable<IBevel> bottomOnly, IEnumerable<IBevel> topOnly, IEnumerable<IBevel> doubleSided) =
                            GroupContourBevels(closedShapeOuterLayer);
                        foreach (IBevel bevel in bottomOnly.Concat(topOnly).Concat(doubleSided))
                        {
                            Smethod13(item.FamilyId, item.UniqueID, [bevel], ref dictionary_1);
                        }
                    }
                    Dictionary<string, List<IBevel>> dictionary2 = Smethod11([.. item.CAMShapeParam.ClosedShapeInnerObjects.Distinct(new CloseShapeEqualityComparer())]);
                    if (dictionary2.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (KeyValuePair<string, List<IBevel>> item5 in dictionary2)
                    {
                        Smethod13(item.FamilyId, item.UniqueID, item5.Value, ref dictionary_1);
                    }
                }
                dictionary_0 = dictionary_1;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return true;
        }

        private static Dictionary<string, List<IBevel>> Smethod11(List<CloseShapeTool> closeShapes)
        {
            Dictionary<string, List<IBevel>> dictionary_ = [];
            foreach (CloseShapeTool item in closeShapes)
            {
                if (!dictionary_.ContainsKey(item.FamilyId))
                {
                    dictionary_.Add(item.FamilyId, []);
                }
                _ = Smethod12(item, ref dictionary_);
            }
            return dictionary_;
        }

        private static Dictionary<string, List<IBevel>> Smethod12(CloseShapeTool closeShape, ref Dictionary<string, List<IBevel>> dictionary_0)
        {
            if (BevelShapeHelper.HasBevelParameters(closeShape))
            {
                (IEnumerable<IBevel> bottomOnly, IEnumerable<IBevel> topOnly, IEnumerable<IBevel> doubleSided) =
                    GroupContourBevels(closeShape);
                string familyId = closeShape.FamilyId;
                List<IBevel> existing = dictionary_0[familyId];
                if (existing.IsNullOrEmpty())
                {
                    foreach (IBevel bevel in bottomOnly.Concat(topOnly).Concat(doubleSided))
                    {
                        Smethod14(familyId, [bevel], ref dictionary_0);
                    }
                }
                else
                {
                    existing.AddRange(bottomOnly);
                    existing.AddRange(topOnly);
                    foreach (IBevel bevel in doubleSided)
                    {
                        Smethod14(familyId, [bevel], ref dictionary_0);
                    }
                }
            }
            return dictionary_0;
        }

        private static (IEnumerable<IBevel> BottomOnly, IEnumerable<IBevel> TopOnly, IEnumerable<IBevel> DoubleSided)
            GroupContourBevels(CloseShapeTool contour)
        {
            List<IBevel> bevels = [];
            foreach (IDrawObject shape in contour.CloseShapeParam.DrawingObjects)
            {
                IShapeParameter parameters = shape.ShapeParam;
                if (parameters.HasBevel())
                {
                    bevels.Add(parameters.Bevel);
                }
            }

            IEnumerable<IBevel> bottomOnly = bevels.Where(bevel => bevel.BottomAngle != 0.0 && bevel.TopAngle == 0.0)
                .GroupBy(bevel => (bevel.BottomAngle, bevel.BottomHeight))
                .Select(group => group.First());
            IEnumerable<IBevel> topOnly = bevels.Where(bevel => bevel.TopAngle != 0.0 && bevel.BottomAngle == 0.0)
                .GroupBy(bevel => (bevel.TopAngle, bevel.TopHeight))
                .Select(group => group.First());
            IEnumerable<IBevel> doubleSided = bevels.Where(bevel => bevel.TopAngle != 0.0 && bevel.BottomAngle != 0.0)
                .GroupBy(bevel => (bevel.TopAngle, bevel.TopHeight, bevel.BottomAngle, bevel.BottomHeight))
                .Select(group => group.First());

            return (bottomOnly, topOnly, doubleSided);
        }

        private static void Smethod13(string familyId, string uniqueID, List<IBevel> bevels, ref Dictionary<string, Dictionary<string, List<IBevel>>> dictionary_0)
        {
            BevelEqualityComparer comparer = new();
            Dictionary<string, List<IBevel>> dictionary = dictionary_0[familyId];
            if (dictionary.IsNullOrEmpty())
            {
                Dictionary<string, List<IBevel>> dictionary2 = new()
                {
                    { uniqueID, [] }
                };
                Dictionary<string, List<IBevel>> value = dictionary2;
                dictionary_0[familyId] = value;
            }
            else
            {
                List<IBevel> list = dictionary[uniqueID];
                list.AddRange(bevels);
                List<IBevel> otherBevels = [.. list.Distinct(comparer)];
                dictionary[uniqueID] = otherBevels;
            }
        }

        private static void Smethod14(string familyId, List<IBevel> bevels, ref Dictionary<string, List<IBevel>> dictionary_0)
        {
            BevelEqualityComparer comparer = new();
            List<IBevel> ienumerable_ = dictionary_0[familyId];
            if (ienumerable_.IsNullOrEmpty())
            {
                dictionary_0[familyId] = bevels;
                return;
            }
            List<IBevel> list = dictionary_0[familyId];
            list.AddRange(bevels);
            List<IBevel> value = [.. list.Distinct(comparer)];
            dictionary_0[familyId] = value;
        }

        private static List<CloseShapeTool> Smethod16(List<UsedPortionTool> usedPortions)
        {
            List<CloseShapeTool> list = [.. usedPortions.Select(usedPortion => usedPortion.CAMShapeParam.RequireClosedShapeOuterLayer())];
            for (int num = 0; num < list.Count - 1; num++)
            {
                for (int index = num + 1; index < list.Count; index++)
                {
                    CloseShapeTool closeShapeTool = list[num];
                    CloseShapeTool secondCloseShape = list[index];
                    ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool, secondCloseShape);
                    if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        continue;
                    }
                    List<List<UnitPoint>> contours = ShapeClippingHelper.Union(closeShapeTool.GetPolylinePoints(isAllPoints: true),
                        secondCloseShape.GetPolylinePoints(isAllPoints: true));
                    List<CloseShapeTool> boundingCloseShapes = CloseShapeTool.CreateCloseShapesFromContours(contours, simplifyTolerance: 1f);
                    CloseShapeTool? closeShape = boundingCloseShapes.FirstOrDefault();
                    if (closeShape != null)
                    {
                        list.RemoveAt(index);
                        list.RemoveAt(num);
                        list.Insert(num, closeShape);
                        num--;
                        index--;
                        if (num < 0)
                        {
                            num = 0;
                        }
                    }
                }
            }
            return list;
        }

        private static Dictionary<string, string> Smethod17(CamCanvas camCanvas, List<CAMShapeTool> camShapes)
        {
            Dictionary<string, string> dictionary = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                List<CAMShapeTool> list = [cAMShapeTool];
                KeyValuePair<SinglePartInfo, int> keyValuePair = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, camCanvas).ToList().FirstOrDefault();
                dictionary.Add(cAMShapeTool.UniqueID, keyValuePair.Key.RequirePart().Id);
            }
            return dictionary;
        }

        private static ExtraPerimeter Smethod18(List<LeadPoint> leadPoints, List<CAMShapeTool> camShapes)
        {
            ExtraPerimeter extraPerimeter = new();
            for (int i = 0; i < leadPoints.Count; i++)
            {
                LeadPoint leadPoint = leadPoints[i];
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                    {
                        extraPerimeter.CommonConsiderLinesPerimeter += Utils.CalculatePerimeter(autoOrderedCommonCutLeadPoint.DrawObjects, CommonEnums.EOperationMode.CommonCutConsider);
                        extraPerimeter.LoopsPerimeter += Utils.CalculatePerimeter(autoOrderedCommonCutLeadPoint.DrawObjects, CommonEnums.EOperationMode.Loop);
                    }
                    if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                    {
                        int commoncutGroupId = autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId;
                        List<CAMShapeTool> list = [.. camShapes.Where(camShape => camShape.CommoncutGroupId == commoncutGroupId)];
                        if (list.IsNullOrEmpty())
                        {
                            continue;
                        }
                        foreach (CAMShapeTool item in list)
                        {
                            CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                            extraPerimeter.CommonIgnoreLinesPerimeter += Utils.CalculatePerimeter(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.EOperationMode.CommoncutIgnore);
                            extraPerimeter.MicroJointPerimeter += Utils.CalculatePerimeter(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.EOperationMode.MicroJoint);
                        }
                    }
                    else
                    {
                        extraPerimeter.CommonIgnoreLinesPerimeter += Utils.CalculatePerimeter(leadPoint.DrawObjects, CommonEnums.EOperationMode.CommoncutIgnore);
                        extraPerimeter.MicroJointPerimeter += Utils.CalculatePerimeter(leadPoint.DrawObjects, CommonEnums.EOperationMode.MicroJoint);
                    }
                }
                else if (leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    if (microJointCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool)
                    {
                        continue;
                    }
                    extraPerimeter.MicroJointPerimeter += Utils.CalculatePerimeter(closeShapeTool.CloseShapeParam.DrawingObjects, CommonEnums.EOperationMode.MicroJoint);
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                    {
                        extraPerimeter.LoopsPerimeter += Utils.CalculatePerimeter(microJointLeadPoint.DrawObjects, CommonEnums.EOperationMode.Loop);
                    }
                }
                else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    if (cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool closeShape)
                    {
                        continue;
                    }
                    extraPerimeter.NotCutEdgesPerimeter += Utils.CalculateNotCutEdgesPerimeter([.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)]);
                    extraPerimeter.MicroJointPerimeter += Utils.CalculatePerimeter(closeShape.CloseShapeParam.DrawingObjects, CommonEnums.EOperationMode.MicroJoint);
                    foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                    {
                        extraPerimeter.CutEdgeCommonCutConsiderLinesPerimeter += Utils.CalculateCutEdgeCommonCutPerimeter(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, CommonEnums.EOperationMode.CommonCutConsider, cutEdgeNotCutEdgeLeadPoint.DrawObjects);
                        extraPerimeter.LoopsPerimeter += Utils.CalculatePerimeter(cutEdgeNotCutEdgeLeadPoint.DrawObjects, CommonEnums.EOperationMode.Loop);
                    }
                }
                else if (leadPoint is MarkingShapeLeadPoint)
                {
                    extraPerimeter.MarkingPerimeter += Utils.CalculatePerimeter(leadPoint.DrawObjects, CommonEnums.EOperationMode.Marking);
                }
                else
                {
                    extraPerimeter.LoopsPerimeter += Utils.CalculatePerimeter(leadPoint.DrawObjects, CommonEnums.EOperationMode.Loop);
                }
            }
            return extraPerimeter;
        }

        private static TimeSpan Smethod19(double cuttingSpeed, CamCanvas camCanvas, List<LeadPoint> leadPoints, List<CAMShapeTool> camShapes)
        {
            TimeSpan result = TimeSpan.Zero;
            List<AutoOrderedCommonCutCloseShapeLeadPoint> list = [.. leadPoints.Where(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>()];
            List<LeadPoint> otherLeadPoints = [.. leadPoints.Except(list)];
            for (int num = 0; num < list.Count; num++)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint otherAutoOrderedCommonCutCloseShapeLeadPoint = list[num];
                List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(camShape => otherAutoOrderedCommonCutCloseShapeLeadPoint.ParticipatedCamShapesUniqueIds.Contains(camShape.UniqueID))];
                if (otherCamShapes.IsNullOrEmpty())
                {
                    continue;
                }
                for (int num2 = 0; num2 < otherCamShapes.Count; num2++)
                {
                    CAMShapeTool cAMShapeTool = otherCamShapes[num2];
                    if (cAMShapeTool == null)
                    {
                        continue;
                    }
                    string? data = cAMShapeTool.Data?.ToString();
                    if (string.IsNullOrEmpty(data))
                    {
                        continue;
                    }
                    IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(data, camCanvas);
                    if (partInfoFromData != null)
                    {
                        TimeSpan timeSpan = TimeSpan.Zero;
                        if (partInfoFromData is SinglePartInfo singlePartInfo)
                        {
                            timeSpan = Smethod20(cuttingSpeed, singlePartInfo);
                        }
                        else if (partInfoFromData is ConnectedPartInfo connectedPartInfo)
                        {
                            timeSpan = Smethod22(cuttingSpeed, connectedPartInfo);
                        }
                        if (!(timeSpan == TimeSpan.Zero))
                        {
                            result = result.Add(TimeSpan.FromSeconds(timeSpan.TotalSeconds.Round()));
                        }
                    }
                }
            }
            for (int num3 = 0; num3 < camShapes.Count; num3++)
            {
                CAMShapeTool cAMShapeTool2 = camShapes[num3];
                if (cAMShapeTool2 == null)
                {
                    continue;
                }
                List<LeadPoint> thirdLeadPoints = Smethod29(cAMShapeTool2, otherLeadPoints);
                if (thirdLeadPoints.IsNullOrEmpty())
                {
                    continue;
                }
                string? data = cAMShapeTool2.Data?.ToString();
                if (string.IsNullOrEmpty(data))
                {
                    continue;
                }
                IPartInfo? partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(data, camCanvas);
                if (partInfoFromData2 == null)
                {
                    continue;
                }
                TimeSpan timeSpan2 = TimeSpan.Zero;
                if (partInfoFromData2 is SinglePartInfo singlePartInfo2)
                {
                    timeSpan2 = Smethod21(cuttingSpeed, singlePartInfo2, thirdLeadPoints);
                }
                else if (partInfoFromData2 is ConnectedPartInfo connectedPartInfo2)
                {
                    timeSpan2 = Smethod23(cuttingSpeed, connectedPartInfo2, thirdLeadPoints);
                }
                if (!(timeSpan2 == TimeSpan.Zero))
                {
                    result = result.Add(TimeSpan.FromSeconds(timeSpan2.TotalSeconds.Round()));
                    thirdLeadPoints.ForEach(leadPoint_0 =>
                    {
                        _ = otherLeadPoints.Remove(leadPoint_0);
                    });
                }
            }
            return result;
        }

        private static TimeSpan Smethod20(double cuttingSpeed, SinglePartInfo singlePartInfo)
        {
            return singlePartInfo.RealPart is CAMShapeTool camShape
                ? Smethod27(CommonEnums.EOperationMode.Cutting, cuttingSpeed, camShape.CAMShapeParam.ClosedShapeOuterLayer)
                : TimeSpan.Zero;
        }

        private static TimeSpan Smethod21(double cuttingSpeed, SinglePartInfo singlePartInfo, List<LeadPoint> leadPoints)
        {
            TimeSpan result = TimeSpan.Zero;
            if (singlePartInfo.RealPart is not CAMShapeTool camshapeTool_)
            {
                return result;
            }
            for (int i = 0; i < leadPoints.Count; i++)
            {
                LeadPoint leadPoint = leadPoints[i];
                if (leadPoint is not OuterCloseShapeLeadPoint and not InnerCloseShapeLeadPoint and not MicroJointCloseShapeLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint and not BevelCloseShapeLeadPoint)
                {
                    if (leadPoint is OpenShapeLeadPoint)
                    {
                        TimeSpan timeSpan = Smethod25(CommonEnums.EOperationMode.OpenShape, cuttingSpeed, leadPoint, camshapeTool_);
                        if (timeSpan != TimeSpan.Zero)
                        {
                            result = result.Add(timeSpan);
                        }
                    }
                }
                else
                {
                    TimeSpan timeSpan2 = Smethod25(CommonEnums.EOperationMode.Cutting, cuttingSpeed, leadPoint, camshapeTool_);
                    if (timeSpan2 != TimeSpan.Zero)
                    {
                        result = result.Add(timeSpan2);
                    }
                }
            }
            return result;
        }

        private static TimeSpan Smethod22(double cuttingSpeed, ConnectedPartInfo connectedPartInfo)
        {
            TimeSpan result = TimeSpan.Zero;
            foreach (KeyValuePair<IPartInfo, int> parentPart in connectedPartInfo.RequireParentParts())
            {
                if (parentPart.Key is SinglePartInfo singlePart)
                {
                    TimeSpan timeSpan = Smethod20(cuttingSpeed, singlePart);
                    if (timeSpan != TimeSpan.Zero)
                    {
                        result += TimeSpan.FromSeconds(timeSpan.TotalSeconds * parentPart.Value);
                    }
                }
            }
            return result;
        }

        private static TimeSpan Smethod23(double cuttingSpeed, ConnectedPartInfo connectedPartInfo, List<LeadPoint> leadPoints)
        {
            TimeSpan result = TimeSpan.Zero;
            List<CAMShapeTool> camShapes = [.. connectedPartInfo.RequireParentParts().Keys.OfType<SinglePartInfo>().Select(part => part.RealPart).OfType<CAMShapeTool>()];
            for (int num = 0; num < leadPoints.Count; num++)
            {
                LeadPoint leadPoint = leadPoints[num];
                if (leadPoint is InnerCloseShapeLeadPoint)
                {
                    TimeSpan timeSpan = Smethod24(CommonEnums.EOperationMode.Cutting, cuttingSpeed, leadPoint, camShapes);
                    if (timeSpan != TimeSpan.Zero)
                    {
                        result = result.Add(timeSpan);
                    }
                    continue;
                }
                if (leadPoint is OpenShapeLeadPoint)
                {
                    TimeSpan timeSpan2 = Smethod24(CommonEnums.EOperationMode.OpenShape, cuttingSpeed, leadPoint, camShapes);
                    if (timeSpan2 != TimeSpan.Zero)
                    {
                        result = result.Add(timeSpan2);
                    }
                    continue;
                }
                if (leadPoint is not OuterCloseShapeLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    if (leadPoint is not MicroJointCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        continue;
                    }
                    if (leadPoint.IsOuterLead)
                    {
                        result += Smethod22(cuttingSpeed, connectedPartInfo);
                    }
                    else
                    {
                        TimeSpan timeSpan4 = Smethod24(CommonEnums.EOperationMode.Cutting, cuttingSpeed, leadPoint, camShapes);
                        if (timeSpan4 != TimeSpan.Zero)
                        {
                            result = result.Add(timeSpan4);
                        }
                    }
                    continue;
                }
                result += Smethod22(cuttingSpeed, connectedPartInfo);
            }
            return result;
        }

        private static TimeSpan Smethod24(CommonEnums.EOperationMode eOperationMode, double cuttingSpeed, LeadPoint leadPoint, List<CAMShapeTool> camShapes)
        {
            int num = 0;
            TimeSpan timeSpan;
            while (true)
            {
                if (num < camShapes.Count)
                {
                    timeSpan = Smethod25(eOperationMode, cuttingSpeed, leadPoint, camShapes[num]);
                    if (!(timeSpan == TimeSpan.Zero))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return TimeSpan.Zero;
            }
            return timeSpan;
        }

        private static TimeSpan Smethod25(CommonEnums.EOperationMode eOperationMode, double cuttingSpeed, LeadPoint leadPoint, CAMShapeTool camShape)
        {
            _ = Configuration.GetConfiguration();
            CloseShapeTool? closeShapeTool_ = Smethod28(leadPoint.OriginalDrawObject as CloseShapeTool, camShape);
            ExportEssiCommand generateEssiCommandV = new();
            if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                TimeSpan zero = TimeSpan.Zero;
                {
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        if (bevelLeadPoint.DrawObjects.FirstOrDefault()?.ShapeParam.Bevel is not IBevel bevel)
                        {
                            continue;
                        }
                        double sheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevel, leadPoint.Type, leadPoint.GetCuttingSequence());
                        double num = leadPoint.Type == BevelCuttingType.Bottom ? bevel.BottomAngle : bevel.TopAngle;
                        double bevelCuttingSpeed = BevelOffset.GetBevelCuttingSpeed(num, sheetThicknessBasedOnCurrentCuttingSequence);
                        cuttingSpeed = bevelCuttingSpeed;
                        closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(bevelLeadPoint.DrawObjects);
                        zero += Smethod27(eOperationMode, cuttingSpeed, closeShapeTool_);
                    }
                    return zero;
                }
            }
            IShapeParameter? shape = leadPoint.DrawObjects.FirstOrDefault()?.ShapeParam;
            if (shape is not null && shape.HasBevel())
            {
                double sheetThicknessBasedOnCurrentCuttingSequence2 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(shape.Bevel, leadPoint.Type, leadPoint.GetCuttingSequence());
                if (generateEssiCommandV.MaterialThicknessDetails == null)
                {
                    generateEssiCommandV.LoadMaterialThicknessDetails();
                }
                double bevelCuttingSpeedForSide = generateEssiCommandV.GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence2);
                cuttingSpeed = bevelCuttingSpeedForSide;
            }
            return Smethod27(eOperationMode, cuttingSpeed, closeShapeTool_);
        }

        private static TimeSpan Smethod27(CommonEnums.EOperationMode eOperationMode, double cuttingSpeed, CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return TimeSpan.Zero;
            }
            double num = Utils.CalculatePerimeter(closeShape.CloseShapeParam.DrawingObjects, eOperationMode);
            return TimeSpan.FromMinutes(num / cuttingSpeed);
        }

        private static CloseShapeTool? Smethod28(CloseShapeTool? closeShape, CAMShapeTool camShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            CAMShapeParameter cAMShapeParam = camShape.CAMShapeParam;
            if (closeShape.IsOuterShape && closeShape.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape && closeShape.FamilyId == cAMShapeParam.RequireClosedShapeOuterLayer().FamilyId)
            {
                return cAMShapeParam.ClosedShapeOuterLayer;
            }
            if (!closeShape.IsOuterShape && closeShape.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)
            {
                for (int i = 0; i < cAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    if (cAMShapeParam.ClosedShapeInnerObjects[i].FamilyId == closeShape.FamilyId)
                    {
                        return cAMShapeParam.ClosedShapeInnerObjects[i];
                    }
                }
            }
            if (closeShape.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
            {
                for (int j = 0; j < cAMShapeParam.OpenShapes.Count; j++)
                {
                    if (cAMShapeParam.OpenShapes[j].FamilyId == closeShape.FamilyId)
                    {
                        return cAMShapeParam.OpenShapes[j];
                    }
                }
            }
            return null;
        }

        private static List<LeadPoint> Smethod29(CAMShapeTool camShape, List<LeadPoint> leadPoints)
        {
            return [.. leadPoints.Where(leadPoint => leadPoint.CamShape != null && leadPoint.CamShape == camShape)];
        }

        private static ExtraTime Smethod30(double cuttingSpeed, ExtraPerimeter extraPerimeter)
        {
            ExtraTime extraTime = new()
            {
                NotCutEdgesCuttingTime = TimeSpan.FromMinutes(extraPerimeter.NotCutEdgesPerimeter / cuttingSpeed),
                LoopsCuttingTime = TimeSpan.FromMinutes(extraPerimeter.LoopsPerimeter / cuttingSpeed),
                MicroJointCuttingTime = TimeSpan.FromMinutes(extraPerimeter.MicroJointPerimeter / cuttingSpeed),
                CommonIgnoreLinesCuttingTime = TimeSpan.FromMinutes(extraPerimeter.CommonIgnoreLinesPerimeter / cuttingSpeed),
                CommonConsiderLinesCuttingTime = TimeSpan.FromMinutes(extraPerimeter.CommonConsiderLinesPerimeter / cuttingSpeed),
                CutEdgeCommonConsiderLinesCuttingTime = TimeSpan.FromMinutes(extraPerimeter.CutEdgeCommonCutConsiderLinesPerimeter / cuttingSpeed)
            };
            extraTime.CommonConsiderLinesCuttingTime = extraTime.CommonConsiderLinesCuttingTime.Add(extraTime.CutEdgeCommonConsiderLinesCuttingTime);
            return extraTime;
        }

        private static TimeSpan Smethod31(CommonEnums.EMeasurementUnit eMeasurementUnit, double double_2, CamCanvas camCanvas)
        {
            double num = 15000.0;
            if (eMeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
            {
                num *= 0.03937;
            }
            TimeSpan timeSpan = TimeSpan.FromMinutes(Smethod40(camCanvas.OriginPoint, camCanvas.ToolPath) / num);
            int num2 = camCanvas.ToolPath.Count(leadPoint => leadPoint.GetType() == typeof(MarkingShapeLeadPoint));
            TimeSpan ts = TimeSpan.FromSeconds((double_2 + 1.0) * 1.2 * 2.0);
            TimeSpan ts2 = TimeSpan.FromSeconds(num2 * 1.2 * 2.0);
            return timeSpan.Add(ts).Add(ts2);
        }

        private static TimeSpan Smethod32(double cuttingSpeed, CamCanvas camCanvas)
        {
            TimeSpan result = TimeSpan.FromSeconds(0.0);
            if (camCanvas.RemnantShapes.IsNullOrEmpty())
            {
                return result;
            }
            for (int i = 0; i < camCanvas.RemnantShapes.Count; i++)
            {
                RemnantTool remnantTool = camCanvas.RemnantShapes[i];
                if (remnantTool == null || !remnantTool.IsValidRemnant)
                {
                    continue;
                }
                double num = Utils.CalculatePerimeter(remnantTool);
                result = result.Add(TimeSpan.FromSeconds(num / cuttingSpeed));
                LeadPoint? leadPoint = camCanvas.ToolPath.FindLeadPoint(remnantTool);
                if (leadPoint != null)
                {
                    int leadPointIndex = camCanvas.ToolPath.IndexOf(leadPoint);
                    if (leadPointIndex >= 0)
                    {
                        UnitPoint leadOutPoint = camCanvas.ToolPath[leadPointIndex - 1].LeadOutPoint;
                        UnitPoint leadInPoint = leadPoint.LeadInPoint;
                        double distance = PointHelper.Distance(leadOutPoint, leadInPoint);
                        double value = distance / (15000.0 * CommonConstants.MMScan) * 60.0;
                        result = result.Add(TimeSpan.FromSeconds(value));
                    }
                }
            }
            return result;
        }

        private static double Smethod33(CommonEnums.EMeasurementUnit eMeasurementUnit, double materialThickness, double materialDensity, List<UsedPortionTool> usedPortions, CamCanvas camCanvas)
        {
            double num = 0.0;
            if (camCanvas.RemnantShapes == null)
            {
                return num;
            }
            List<RemnantHelper.RemnantCandidate>? list = RemnantHelper.Smethod19(camCanvas.CanvasRect, [.. camCanvas.GetCamShapes()], camCanvas.RemnantShapes, usedPortions);
            if (list.IsNullOrEmpty())
            {
                return num;
            }
            for (int i = 0; i < list.Count; i++)
            {
                RemnantHelper.RemnantCandidate @class = list[i];
                if (@class == null || @class.CloseShapeTool_0 == null)
                {
                    continue;
                }
                using SkiaSharp.SKPath geometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(@class.CloseShapeTool_0));
                for (int j = 0; j < usedPortions.Count; j++)
                {
                    UsedPortionTool usedPortionTool = usedPortions[j];
                    if (usedPortionTool != null)
                    {
                        using SkiaSharp.SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(usedPortionTool));
                        ShapeClippingHelper.Exclude(geometry, cut);
                    }
                }
                if (!geometry.IsEmpty)
                {
                    double area = ShapeClippingHelper.GetArea(geometry);
                    double weight = SheetHelper.CalculateWeight(area, materialThickness, materialDensity, eMeasurementUnit);
                    num += weight;
                }
            }
            return num;
        }

        private static int Smethod34(ToolPath toolPath)
        {
            List<LeadPoint> list = [.. toolPath.Skip(1)];
            List<LeadPoint> leadPoints = [.. list.Where(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint)];
            int num = Enumerable.Count(list, leadPoint_0 => leadPoint_0.GetType() == typeof(MarkingShapeLeadPoint));
            int num2 = list.Count - leadPoints.Count - num;
            foreach (LeadPoint item in leadPoints)
            {
                if (item is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    num2 += autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count;
                }
                else if (item is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    num2 += microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count;
                }
                else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    num2 += cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count;
                }
            }
            return num2;
        }

        private static TimeSpan Smethod36(CamCanvas camCanvas, SinglePartInfo singlePartInfo, Configuration configuration, ToolPath toolPath, ReportMaterialInfo class2543_0, out Utils.PerimeterDetail perimeterDetail)
        {
            double num = class2543_0.Double_0;
            double cuttingSpeed = class2543_0.CuttingSpeed;
            double num2 = class2543_0.Double_1;
            double double_ = class2543_0.Double_2;
            if (singlePartInfo.Part is not CAMShapeTool camShape || singlePartInfo.RealPart is not CAMShapeTool realPart)
            {
                perimeterDetail = new Utils.PerimeterDetail();
                return TimeSpan.Zero;
            }
            List<LeadPoint> list = toolPath.Skip(1).ToList().FindAll(leadPoint_0 =>
                leadPoint_0.CamShape is CAMShapeTool leadCamShape &&
                (leadCamShape.Id == camShape.Id || string.Equals(leadCamShape.Data?.ToString(), camShape.Data?.ToString(), StringComparison.Ordinal)));
            List<LeadPoint>? leadPoints = null;
            if (list.Count > 0 && list[0].CamShape is CAMShapeTool otherCamShape)
            {
                List<LeadPoint> all = list.FindAll(leadPoint_0 => leadPoint_0.RequireCamShape().UniqueID == otherCamShape.UniqueID);
                leadPoints = [];
                foreach (LeadPoint item in all)
                {
                    if (item is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint2)
                    {
                        leadPoints.AddRange(microJointCloseShapeLeadPoint2.MicroJointLeadPoints);
                    }
                    else if (item is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint2)
                    {
                        leadPoints.AddRange(autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints);
                    }
                    else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint2)
                    {
                        leadPoints.AddRange(cutEdgeNotCutEdgeCloseShapeLeadPoint2.CutEdgeNotCutEdgeLeadPoints);
                    }
                    else
                    {
                        leadPoints.Add(item);
                    }
                }
            }
            int num3 = leadPoints?.Where(leadPoint_0 => leadPoint_0 is not MarkingShapeLeadPoint and not OpenShapeLeadPoint).Count() ?? (camShape.CAMShapeParam.ClosedShapeInnerObjects.Count + 1);
            double num4 = configuration.DefaultLeadSettings.IsInnerLeadInAsArcSelected ? configuration.DefaultLeadSettings.InnerLeadInArcLength : configuration.DefaultLeadSettings.InnerLeadInLength;
            double num5 = configuration.DefaultLeadSettings.IsInnerLeadOutAsArcSelected ? configuration.DefaultLeadSettings.InnerLeadOutArcLength : configuration.DefaultLeadSettings.InnerLeadOutLength;
            double num6 = configuration.DefaultLeadSettings.IsOuterLeadInAsArcSelected ? configuration.DefaultLeadSettings.OuterLeadInArcLength : configuration.DefaultLeadSettings.OuterLeadInLength;
            double num7 = configuration.DefaultLeadSettings.IsOuterLeadOutAsArcSelected ? configuration.DefaultLeadSettings.OuterLeadOutArcLength : configuration.DefaultLeadSettings.OuterLeadOutLength;
            double num8 = num4 + num5 + num6 + num7;
            TimeSpan ts = TimeSpan.FromSeconds((num * num3) + (num8 / cuttingSpeed * 60.0));
            TimeSpan timeSpan = TimeSpan.FromMinutes(0.0);
            if (leadPoints == null || leadPoints.Count == 0)
            {
                List<ConnectedPartInfo> connectedPartInfoFromSinglePart = PartPanelHelper.GetConnectedPartInfoFromSinglePart(camCanvas, singlePartInfo);
                List<LeadPoint> otherLeadPoints = [];
                connectedPartInfoFromSinglePart.ForEach(connectedPartInfo =>
                {
                    otherLeadPoints.AddRange([.. from leadPoint_0 in toolPath.Skip(1).ToList()
                                     where leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().Id == connectedPartInfo.RequirePart().Id
                                     select leadPoint_0]);
                });
                if (otherLeadPoints.Count == 0)
                {
                    List<LeadPoint> thirdLeadPoints = [.. toolPath.Where(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)];
                    if (thirdLeadPoints == null || thirdLeadPoints.Count == 0)
                    {
                        perimeterDetail = new Utils.PerimeterDetail();
                        return default;
                    }
                    bool flag = false;
                    foreach (LeadPoint otherLeadPoint in thirdLeadPoints)
                    {
                        if (otherLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && (autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails == null || autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails.Any(keyValuePair_0 => keyValuePair_0.Key == camShape.Id)))
                        {
                            flag = true;
                            leadPoints ??= [];
                            leadPoints.AddRange(autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints);
                        }
                    }
                    if (!flag)
                    {
                        perimeterDetail = new Utils.PerimeterDetail();
                        return default;
                    }
                }
                else
                {
                    leadPoints = otherLeadPoints;
                }
            }
            if (leadPoints is not { Count: > 0 })
            {
                perimeterDetail = new Utils.PerimeterDetail();
                return TimeSpan.Zero;
            }
            perimeterDetail = Utils.GetCamShapePerimeter(realPart);
            LeadPoint leadPoint = leadPoints[0];
            UnitPoint leadInPoint = leadPoint.LeadInPoint;
            timeSpan = TimeSpan.FromMinutes(Smethod41(leadInPoint, leadPoints) / double_);
            double markingPerimeter = perimeterDetail.MarkingPerimeter;
            TimeSpan ts2 = TimeSpan.FromMinutes(markingPerimeter / num2);
            double openPerimeter = perimeterDetail.OpenPerimeter;
            TimeSpan ts3 = TimeSpan.FromMinutes(openPerimeter / cuttingSpeed);
            return TimeSpan.FromMinutes(perimeterDetail.CuttingPerimeter / cuttingSpeed).Add(ts).Add(timeSpan)
                .Add(ts2)
                .Add(ts3);
        }

        private static TimeSpan Smethod38(ToolPath toolPath, double cuttingSpeed, out int int_0)
        {
            double num = 0.0;
            int_0 = 0;
            int num2 = 0;
            TimeSpan result = TimeSpan.Zero;
            ExportEssiCommand generateEssiCommandV = new();
            List<LeadPoint> list = [.. from leadPoint_0 in toolPath.Skip(1)
                                    where leadPoint_0.GetType() != typeof(MarkingShapeLeadPoint)
                                    select leadPoint_0];
            if (list == null)
            {
                return result;
            }
            foreach (LeadPoint item in list)
            {
                double perimeter = 0.0;
                if (item is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint3)
                {
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint3.MicroJointLeadPoints)
                    {
                        if (microJointLeadPoint.LeadInObject != null)
                        {
                            perimeter = Utils.CalculatePerimeter(microJointLeadPoint.LeadInObject);
                            num += perimeter;
                        }
                        if (microJointLeadPoint.LeadOutObject != null)
                        {
                            perimeter += Utils.CalculatePerimeter(microJointLeadPoint.LeadOutObject);
                            num += perimeter;
                        }
                        num2++;
                    }
                    double value = perimeter / cuttingSpeed * 60.0;
                    TimeSpan ts = TimeSpan.FromSeconds(value);
                    result = result.Add(ts);
                    continue;
                }
                if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint3)
                {
                    foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint3.CutEdgeNotCutEdgeLeadPoints)
                    {
                        if (cutEdgeNotCutEdgeLeadPoint.LeadInObject != null)
                        {
                            perimeter = Utils.CalculatePerimeter(cutEdgeNotCutEdgeLeadPoint.LeadInObject);
                            num += perimeter;
                        }
                        if (cutEdgeNotCutEdgeLeadPoint.LeadOutObject != null)
                        {
                            perimeter += Utils.CalculatePerimeter(cutEdgeNotCutEdgeLeadPoint.LeadOutObject);
                            num += perimeter;
                        }
                        num2++;
                    }
                    double value2 = perimeter / cuttingSpeed * 60.0;
                    TimeSpan ts2 = TimeSpan.FromSeconds(value2);
                    result = result.Add(ts2);
                    continue;
                }
                if (item is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint3)
                {
                    foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints)
                    {
                        if (autoOrderedCommonCutLeadPoint.LeadInObject != null)
                        {
                            perimeter = Utils.CalculatePerimeter(autoOrderedCommonCutLeadPoint.LeadInObject);
                            num += perimeter;
                        }
                        if (autoOrderedCommonCutLeadPoint.LeadOutObject != null)
                        {
                            perimeter += Utils.CalculatePerimeter(autoOrderedCommonCutLeadPoint.LeadOutObject);
                            num += perimeter;
                        }
                        num2++;
                    }
                    double value3 = perimeter / cuttingSpeed * 60.0;
                    TimeSpan ts3 = TimeSpan.FromSeconds(value3);
                    result = result.Add(ts3);
                    continue;
                }
                if (item.GetType() == typeof(OpenShapeLeadPoint))
                {
                    num2++;
                    continue;
                }
                if (item is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        if (bevelLeadPoint.DrawObjects.FirstOrDefault()?.ShapeParam.Bevel is not IBevel bevel)
                        {
                            continue;
                        }
                        perimeter = 0.0;
                        if (bevelLeadPoint.LeadInObject != null)
                        {
                            perimeter = Utils.CalculatePerimeter(bevelLeadPoint.LeadInObject);
                        }
                        if (bevelLeadPoint.LeadOutObject != null)
                        {
                            perimeter += Utils.CalculatePerimeter(bevelLeadPoint.LeadOutObject);
                        }
                        num += perimeter;
                        double sheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevel, item.Type, item.GetCuttingSequence());
                        double num4 = bevelLeadPoint.Type == BevelCuttingType.Bottom ? bevel.BottomAngle : bevel.TopAngle;
                        double bevelCuttingSpeed = BevelOffset.GetBevelCuttingSpeed(num4, sheetThicknessBasedOnCurrentCuttingSequence);
                        double value4 = perimeter / bevelCuttingSpeed * 60.0;
                        TimeSpan ts4 = TimeSpan.FromSeconds(value4);
                        result = result.Add(ts4);
                        num2++;
                    }
                    continue;
                }
                perimeter = 0.0;
                if (item.LeadInObject != null)
                {
                    perimeter = Utils.CalculatePerimeter(item.LeadInObject);
                    num += perimeter;
                }
                if (item.LeadOutObject != null)
                {
                    perimeter += Utils.CalculatePerimeter(item.LeadOutObject);
                    num += perimeter;
                }
                IShapeParameter? shape = item.DrawObjects.FirstOrDefault()?.ShapeParam;
                if (shape is not null && shape.HasBevel())
                {
                    double sheetThicknessBasedOnCurrentCuttingSequence2 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(shape.Bevel, item.Type, item.GetCuttingSequence());
                    if (generateEssiCommandV.MaterialThicknessDetails == null)
                    {
                        generateEssiCommandV.LoadMaterialThicknessDetails();
                    }
                    double bevelCuttingSpeedForSide = generateEssiCommandV.GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence2);
                    double value5 = perimeter / bevelCuttingSpeedForSide * 60.0;
                    TimeSpan ts5 = TimeSpan.FromSeconds(value5);
                    result = result.Add(ts5);
                }
                else
                {
                    double value6 = perimeter / cuttingSpeed * 60.0;
                    TimeSpan ts6 = TimeSpan.FromSeconds(value6);
                    result = result.Add(ts6);
                }
                num2++;
            }
            int_0 = num2;
            return result;
        }

        private static double Smethod40(UnitPoint unitPoint, ToolPath toolPath)
        {
            List<LeadPoint> list_ = [.. toolPath.Skip(1)];
            return Smethod41(unitPoint, list_);
        }

        private static double Smethod41(UnitPoint unitPoint, List<LeadPoint> leadPoints)
        {
            double num = 0.0;
            UnitPoint firstUnitPoint = unitPoint;
            foreach (LeadPoint item in leadPoints)
            {
                if (item is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    if (item is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        continue;
                    }
                    if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                    {
                        foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                        {
                            num += PointHelper.Distance(firstUnitPoint, autoOrderedCommonCutLeadPoint.LeadInPoint);
                            firstUnitPoint = autoOrderedCommonCutLeadPoint.LeadOutPoint;
                        }
                        continue;
                    }
                }
                else
                {
                    if (item is MicroJointCloseShapeLeadPoint)
                    {
                        if (item is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                        {
                            continue;
                        }
                        foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                        {
                            num += PointHelper.Distance(firstUnitPoint, microJointLeadPoint.LeadInPoint);
                            firstUnitPoint = microJointLeadPoint.LeadOutPoint;
                        }
                        continue;
                    }
                    if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        if (item is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            continue;
                        }
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            num += PointHelper.Distance(firstUnitPoint, cutEdgeNotCutEdgeLeadPoint.LeadInPoint);
                            firstUnitPoint = cutEdgeNotCutEdgeLeadPoint.LeadOutPoint;
                        }
                        continue;
                    }
                    if (item is BevelCloseShapeLeadPoint)
                    {
                        if (item is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                        {
                            continue;
                        }
                        foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                        {
                            num += PointHelper.Distance(firstUnitPoint, bevelLeadPoint.LeadInPoint);
                            firstUnitPoint = bevelLeadPoint.LeadOutPoint;
                        }
                        continue;
                    }
                }
                num += PointHelper.Distance(firstUnitPoint, item.LeadInPoint);
                firstUnitPoint = item.LeadOutPoint;
            }
            return num;
        }

        private static void Smethod42(CamCanvas canvas, string path, PdfExportSettings settings)
        {
            Configuration configuration = Configuration.GetConfiguration();
            SizeF sheetSize = new(configuration.SheetWidth, configuration.SheetHeight);
            using Bitmap bitmap = StaticCanvas.GetBitmapImageFromCamShapesForPdf(canvas,
                new Avalonia.Size(1270, 530), sheetSize, settings, showDimensions: true);
            bitmap.Save(path, new JpegBitmapEncoderOptions { Quality = 90 });
        }

        private static List<string> Smethod43(List<IPartInfo> parts, bool fill,
            ShortIdMap indices, string? filePrefix = null)
        {
            List<string> paths = [];
            foreach (CAMShapeTool part in parts.Select(info => info.Part).Cast<CAMShapeTool>())
            {
                string name = filePrefix + indices.Method0(part.Id);
                string path = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, name + ".png");
                using Bitmap bitmap = StaticCanvas.GetBitmapImageFromCamShapeForPdf(part, new Avalonia.PixelSize(50, 50), fill);
                bitmap.Save(path, new JpegBitmapEncoderOptions { Quality = 90 });
                paths.Add(path);
            }
            return paths;
        }

        private static string Smethod44(CAMShapeTool camShape)
        {
            string text = string.Empty;
            if (camShape != null && camShape.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.ClosedShapeOuterLayer;
                UnitPoint unitPoint = closedShapeOuterLayer.CenterOfGravityPoint;
                if (closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count == 1 && closedShapeOuterLayer.CloseShapeParam.DrawingObjects[0] is CircleTool circleTool)
                {
                    text = "Ø" + (circleTool.CircleParam.Radius * 2.0).Round(2) + " ";
                    unitPoint = circleTool.CircleParam.CenterPoint;
                }
                List<CircleTool> source = [.. camShape.CAMShapeParam.ClosedShapeInnerObjects.SelectMany(closeShape => closeShape.CloseShapeParam.DrawingObjects).OfType<CircleTool>()];
                List<double> list = [.. (from circleTool_0 in source
                                     orderby PointHelper.Distance(unitPoint, circleTool_0.CircleParam.CenterPoint, bool0: true) descending
                                     select (circleTool_0.CircleParam.Radius * 2.0).Round(2)).Distinct()];
                return list.Count > 0
                    ? text + list.Select(double_2 => "Ø" + double_2).Aggregate((string_2, string_3) => string_2 + " " + string_3)
                    : text;
            }
            return text;
        }

        private static string Smethod45(string string_2, string string_3)
        {
            return string.Concat(string_2, " " + string_3);
        }

        private static string Smethod46(string string_2, string string_3)
        {
            return string.Concat(string_2, " (" + string_3 + ")");
        }

        private static string? Smethod47(string string_2)
        {
            return resourceManager.GetString(string_2, Thread.CurrentThread.CurrentUICulture);
        }

        internal static PdfHelper.NestedSheetSummary GetJobSummary(NestingReport nestingReport0)
        {
            PdfHelper.NestedSheetSummary nestedSheetSummary = new();
            double num = 0.0;
            TimeSpan totalPartCuttingTime = default;
            double num2 = 0.0;
            TimeSpan totalPiercingTime = default;
            TimeSpan totalLeadInOutTime = default;
            TimeSpan totalRapidTraverseTime = default;
            double totalCuttingPathLength = 0.0;
            TimeSpan totalExraCuttingLoopTime = default;
            TimeSpan totalExraCuttingMicroJointTime = default;
            TimeSpan totalExraCuttingCommonLinesTime = default;
            TimeSpan totalExraCuttingMarkingTime = default;
            TimeSpan totalCuttingTime = default;
            ArgumentNullException.ThrowIfNull(nestingReport0);
            for (int i = 0; i < nestingReport0.Content.Count; i++)
            {
                NestingReportSheet nestingReportSheet = nestingReport0.Content[i];
                double num4 = nestingReportSheet.TotalPartsWeight.Round(2);
                double num5 = nestingReportSheet.TotalWasteWeight.Round(2);
                double num6 = num4;
                double num7 = num5;
                double num8 = nestingReportSheet.SheetWeight.Round(2) - num6 - num7;
                double num9 = num6 + num8 + num7;
                nestedSheetSummary.TotalSheetsPiericing += nestingReportSheet.PiercingNo * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalWasteSheetsWeight += num5 * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalSheetsWeight += num9 * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalReusableSheetsWeight += num8 * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalUsedSheets += nestingReportSheet.SheetRepeatCount;
                num += nestingReportSheet.TotalPartsWeight.Round(2) * nestingReportSheet.SheetRepeatCount;
                num2 += nestingReportSheet.CuttingLength * nestingReportSheet.SheetRepeatCount;
                totalCuttingPathLength += nestingReportSheet.CuttingLength * nestingReportSheet.SheetRepeatCount;
                double value = nestingReportSheet.TotalCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.MicroJointCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
                TimeSpan timeSpan_ = TimeSpan.FromSeconds(value);
                nestedSheetSummary.TotalMarkingCuttingLength += nestingReportSheet.MarkingCuttingLength * nestingReportSheet.SheetRepeatCount;
                DisplayTimeDetails displayTimeDetails = new(nestingReportSheet.PiercingTime, nestingReportSheet.LeadInLeadOutTime, timeSpan_, nestingReportSheet.RapidTraversingTime, nestingReportSheet.ExtraTime.LoopsCuttingTime, nestingReportSheet.ExtraTime.MicroJointCuttingTime, nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet.MarkingTime);
                TimeSpan timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalPartCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalPartCuttingTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalPiercingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalPiercingTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalLeadInOutTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalLeadInOutTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalRapidTraverseTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalRapidTraverseTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalCuttingTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalMarkingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalExraCuttingMarkingTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalLoopsCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalExraCuttingLoopTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalMicroJointCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalExraCuttingMicroJointTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalCommoncutLinesCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalExraCuttingCommonLinesTime += timeSpan;
            }
            nestedSheetSummary.TotalPartCuttingTime = totalPartCuttingTime;
            nestedSheetSummary.TotalPartsWeight = num;
            nestedSheetSummary.TotalLeadInOutTime = totalLeadInOutTime;
            nestedSheetSummary.TotalPiercingTime = totalPiercingTime;
            nestedSheetSummary.TotalRapidTraverseTime = totalRapidTraverseTime;
            nestedSheetSummary.TotalCuttingPathLength = totalCuttingPathLength;
            nestedSheetSummary.TotalExraCuttingLoopTime = totalExraCuttingLoopTime;
            nestedSheetSummary.TotalExraCuttingMicroJointTime = totalExraCuttingMicroJointTime;
            nestedSheetSummary.TotalExraCuttingMarkingTime = totalExraCuttingMarkingTime;
            nestedSheetSummary.TotalExraCuttingCommonLinesTime = totalExraCuttingCommonLinesTime;
            nestedSheetSummary.TotalCuttingTime = totalCuttingTime;
            return nestedSheetSummary;
        }

    }
}
